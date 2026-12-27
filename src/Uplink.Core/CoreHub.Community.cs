using Uplink.Contracts;
using Uplink.Core.Community;
using Uplink.Core.Maps;
using Uplink.Core.Races;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// v2.1 Community Tracks (owner, 27 Dec 2026; claude/uplink-community-tracks.md). Staff publish official tracks that anyone
/// can race solo, whenever they like. The racer picks a track, meets its pre-start steps (the server checks spots and zones
/// from their positions; the app vouches for on foot, in a vehicle and ticked boxes), presses Start and gets the countdown;
/// the server times the run from their positions with a race of one, so every community time is verified. Each racer's best
/// goes on the track's leaderboard; a new track record is posted to Discord, shown to followers in the app, and listed on
/// the website.
/// </summary>
public sealed partial class CoreHub
{
	private sealed class CommunitySession
	{
		public required Guid TrackId;
		public required string TrackName;
		public required CommunityTrackSettings Settings;
		public HashSet<int> AppSays = [];
		public Race? Race;
		public DateTime PickedUtc;
		public CommunityRunState? Done;
		public DateTime? DoneUtc;
	}

	private readonly Dictionary<string, CommunitySession> _communityRuns = new(StringComparer.Ordinal);
	private readonly Dictionary<string, PositionUpdate> _lastPosition = new(StringComparer.Ordinal);

	/// <summary>A track's record fell: the track's settings and the new record. The Discord notifier listens.</summary>
	public event Action<CommunityTrackSettings, CommunityAlert>? CommunityRecordSet;

	private static readonly TimeSpan CommunityPositionFresh = TimeSpan.FromSeconds(10);
	private static readonly TimeSpan StepsLast = TimeSpan.FromHours(2);
	private static readonly TimeSpan RunLasts = TimeSpan.FromHours(6);
	private static readonly TimeSpan DoneShown = TimeSpan.FromMinutes(30);

	// ================================================================ requests

	private EventReply? CommunityRequest(Racers.Racer racer, EventRequest r, List<Outbound> outbound)
	{
		static EventReply Fail(string error) => new() { Ok = false, Error = error };
		static EventReply Done(string detail) => new() { Ok = true, Detail = detail };
		switch (r.Action)
		{
			case EventRequest.CommunitySave:
			{
				if (!racer.Coordinator) return Fail("only event staff (with a staff key) can set up community tracks");
				if (r.Community is not { } s) return Fail("no settings were sent");
				if (CommunityRules.Problem(s) is { } problem) return Fail(problem);
				if (_maps.Find(s.TrackId) is not { } held || held.Lobby != null) return Fail("that isn't an official track - send it to Race Control ▸ Tracks first");
				if (CheckpointsOf(held, s).Count == 0) return Fail("the track has no gates, and too few points to time a run");
				var was = _community.Settings(s.TrackId);
				s.AddedBy = was?.AddedBy is { Length: > 0 } by ? by : racer.Uuid;
				s.AddedByName = was?.AddedByName is { Length: > 0 } byName ? byName : racer.DisplayName;
				s.UpdatedUtc = Now;
				s.Steps = s.Steps.Select(x => { x.Text = x.Text.Trim(); return x; }).ToList();
				_community.Put(s);
				_log.LogInformation("{Who} saved community track {Track} ({State})", racer.DisplayName, held.Map.Name, s.Published ? "published" : "hidden");
				return Done(s.Published ? $"'{held.Map.Name}' is on the Community Leaderboard" : $"'{held.Map.Name}' is saved (not published yet)");
			}
			case EventRequest.CommunityPick:
			{
				if (r.TrackId is not { } id || _community.Settings(id) is not { } s || (!s.Published && !racer.Coordinator)) return Fail("no such community track");
				if (_maps.Find(id) is not { } held) return Fail("the track is no longer on the server");
				if (_communityRuns.TryGetValue(racer.Uuid, out var on) && on.Race?.Phase is RacePhase.CountingDown or RacePhase.Running && on.Done == null)
					return Fail("you're on a run already - stop it first");
				_communityRuns[racer.Uuid] = new CommunitySession { TrackId = id, TrackName = held.Map.Name, Settings = s, PickedUtc = Now };
				return Done(s.Steps.Count == 0 ? "no steps: press Start when you're ready" : $"{s.Steps.Count} step{(s.Steps.Count == 1 ? "" : "s")} before you can start");
			}
			case EventRequest.CommunitySteps:
			{
				if (!_communityRuns.TryGetValue(racer.Uuid, out var on) || on.Race != null) return Fail("pick a track first");
				on.AppSays = (r.StepsDone ?? []).Where(i => i >= 0 && i < on.Settings.Steps.Count).ToHashSet();
				return Done("noted");
			}
			case EventRequest.CommunityStart:
			{
				if (!_communityRuns.TryGetValue(racer.Uuid, out var on)) return Fail("pick a track first");
				if (on.Race != null) return Fail(on.Done != null ? "that run is over - pick the track again for another" : "you're on the run already");
				if (r.StepsDone != null) on.AppSays = r.StepsDone.Where(i => i >= 0 && i < on.Settings.Steps.Count).ToHashSet();
				var met = StepsMet(racer.Uuid, on);
				int first = met.IndexOf(false);
				if (first >= 0) return Fail("not every step is met: " + on.Settings.Steps[first].Text);
				if (_maps.Find(on.TrackId) is not { } held) return Fail("the track is no longer on the server");
				var race = new Race("community", "community-" + racer.Uuid);
				race.FinishBy = on.Settings.FinishZone != null ? EventClock.EndRacer : EventClock.EndGate;
				var problem = race.Prepare([racer.Uuid], on.TrackName, held, Now, readyAnyTime: true, raceId: $"community-{Now:yyyyMMdd-HHmmss}-{racer.Uuid[..Math.Min(6, racer.Uuid.Length)]}")
					?? race.Ready(racer.Uuid, race.Generation, true)
					?? race.Countdown(on.Settings.CountdownSeconds, Now);
				if (problem != null) return Fail(problem);
				if (held.Gates().Count == 0)
				{
					// A track made from a route: its points after the first are checkpoints, reached within the set radius.
					race.UseGates(CheckpointsOf(held, on.Settings));
					race.ReachKm = on.Settings.CheckpointRadiusM / 1000;
				}
				on.Race = race;
				_log.LogInformation("{Racer} started a community run on {Track}", racer.DisplayName, on.TrackName);
				return Done($"{on.Settings.CountdownSeconds} s to go");
			}
			case EventRequest.CommunityStop:
				return _communityRuns.Remove(racer.Uuid) ? Done("stopped - nothing was kept") : Done("no run");
			case EventRequest.CommunityFollow:
			{
				if (r.TrackId is { } id && _community.Settings(id) == null) return Fail("no such community track");
				_community.Follow(racer.Uuid, r.TrackId, r.On != false);
				return Done(r.On == false ? "alerts off" : r.TrackId == null ? "alerts on for every track's new records" : "following - you'll hear of new records");
			}
		}
		return null;
	}

	// ================================================================ positions and the clock

	/// <summary>Every position from a racer (called under the lock): kept for the steps, and timed when they're on a run.</summary>
	private void CommunityPosition(string uuid, PositionUpdate update)
	{
		_lastPosition[uuid] = update;
		if (!_communityRuns.TryGetValue(uuid, out var on) || on.Race is not { } race || on.Done != null) return;
		race.Observe(update, Now);
		if (race.Phase == RacePhase.Running && race.States.GetValueOrDefault(uuid) == RacerRaceState.Racing && on.Settings.FinishZone is { } zone
			&& update.Set == CoordinateSet.Local && Race.SameContainer(update.Container, race.Map?.Map.Frame.Container)
			&& race.Splits.GetValueOrDefault(uuid)?.Count >= Math.Max(0, race.Gates.Count - 1) && CommunityRules.Inside(zone, update.X, update.Y, update.Z))
		{
			var at = ProtocolTime.FromMicros(update.TUtcMicros);
			race.FinishNow(uuid, at > Now.AddSeconds(5) ? Now : at);
		}
		if (race.States.GetValueOrDefault(uuid) == RacerRaceState.Finished) CommunityFinished(uuid, on);
	}

	/// <summary>Moves community countdowns on, and forgets old ones (called under the lock, with the races' tick).</summary>
	private void CommunityTick(DateTime now)
	{
		foreach (var (uuid, on) in _communityRuns.ToList())
		{
			on.Race?.Tick(now);
			bool stale = on.Done != null ? now - on.DoneUtc > DoneShown
				: on.Race == null ? now - on.PickedUtc > StepsLast
				: now - on.PickedUtc > RunLasts;
			if (stale) _communityRuns.Remove(uuid);
		}
	}

	private List<bool> StepsMet(string uuid, CommunitySession on)
	{
		(double, double, double)? at = null;
		if (_lastPosition.TryGetValue(uuid, out var p) && p.Set == CoordinateSet.Local && Now - ProtocolTime.FromMicros(p.TUtcMicros) < CommunityPositionFresh
			&& Race.SameContainer(p.Container, _maps.Find(on.TrackId)?.Map.Frame.Container))
			at = (p.X, p.Y, p.Z);
		return on.Settings.Steps.Select((s, i) => CommunityRules.Met(s, at, on.AppSays.Contains(i))).ToList();
	}

	private void CommunityFinished(string uuid, CommunitySession on)
	{
		var race = on.Race!;
		if (race.ClockStartOf(uuid) is not { } start || race.Splits.GetValueOrDefault(uuid) is not { Count: > 0 } splits) return;
		var splitsMs = splits.Select(t => (long)Math.Round((t - start).TotalMilliseconds)).ToList();
		var time = new CommunityTime
		{
			Uuid = uuid,
			Name = _racers.Find(uuid)?.DisplayName ?? Name(uuid),
			TimeMs = splitsMs[^1],
			SplitsMs = splitsMs,
			SetUtc = Now,
			Verified = true
		};
		var outcome = _community.Finished(on.TrackId, time);
		on.Done = RunStateOf(uuid, on);
		on.Done.Phase = CommunityRunPhases.Finished;
		on.Done.TimeMs = time.TimeMs;
		on.Done.PersonalBest = outcome.PersonalBest;
		on.Done.TrackRecord = outcome.TrackRecord;
		on.Done.BestMs = outcome.PersonalBest ? time.TimeMs : outcome.PreviousBestMs;
		on.Done.Note = outcome.TrackRecord ? "New track record!" : outcome.PersonalBest ? $"New personal best - {Ordinal(outcome.Rank)} on the board" : "Finished";
		on.DoneUtc = Now;
		_log.LogInformation("{Racer} finished community track {Track} in {Time}{Best}", time.Name, on.TrackName, CommunityRules.Clock(time.TimeMs), outcome.TrackRecord ? " (track record)" : outcome.PersonalBest ? " (personal best)" : "");
		if (outcome.TrackRecord)
		{
			var alert = new CommunityAlert { TrackId = on.TrackId, TrackName = on.TrackName, Name = time.Name, TimeMs = time.TimeMs, PreviousMs = outcome.PreviousRecordMs, SetUtc = Now };
			_community.Alert(alert);
			CommunityRecordSet?.Invoke(on.Settings, alert);
		}
	}

	/// <summary>
	/// What a run is timed on: the track's gates, or for a track made from a route (no gates) its points after the first
	/// (the first is the start spot), each reached within the checkpoint radius.
	/// </summary>
	private static IReadOnlyList<GateGeometry> CheckpointsOf(HeldMap held, CommunityTrackSettings s)
	{
		var gates = held.Gates();
		if (gates.Count > 0) return gates;
		var points = held.Map.Points.Where(p => p.LocalKm is { Length: 3 }).ToList();
		if (points.Count < 2) return [];
		return points.Skip(1)
			.Select(p => GateGeometry.From(new MapPoint(p.Id, p.Name, "gate", p.Mode, p.Show, p.LocalKm, new MapGate(s.CheckpointRadiusM * 2, s.CheckpointRadiusM * 2, 0))))
			.OfType<GateGeometry>().ToList();
	}

	private static double Apart(Vec3 a, Vec3 b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));

	private static string Ordinal(int n) => n + (n % 100 is 11 or 12 or 13 ? "th" : (n % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" });

	// ================================================================ what racers see

	private CommunityRunState RunStateOf(string uuid, CommunitySession on)
	{
		if (on.Done != null) return on.Done;
		var state = new CommunityRunState { TrackId = on.TrackId, TrackName = on.TrackName, BestMs = _community.BestOf(on.TrackId, uuid)?.TimeMs };
		if (on.Race is not { } race)
		{
			state.Phase = CommunityRunPhases.Steps;
			state.StepsMet = StepsMet(uuid, on);
			int first = state.StepsMet.IndexOf(false);
			state.Note = first < 0 ? "Every step is met - press Start" : on.Settings.Steps[first].Text;
			return state;
		}
		state.StepsMet = on.Settings.Steps.Select(_ => true).ToList();
		state.StartsUtc = race.StartsUtc;
		state.Checkpoints = Math.Max(0, race.Gates.Count - (on.Settings.FinishZone != null ? 1 : 0));
		if (race.ClockStartOf(uuid) is { } start) state.SplitsMs = (race.Splits.GetValueOrDefault(uuid) ?? []).Select(t => (long)Math.Round((t - start).TotalMilliseconds)).ToList();
		state.Phase = race.Phase == RacePhase.Running ? CommunityRunPhases.Running : CommunityRunPhases.Countdown;
		state.Note = state.Phase == CommunityRunPhases.Countdown ? "Get ready" : on.Settings.FinishZone is { } z && state.SplitsMs.Count >= state.Checkpoints ? "Finish: enter " + (z.Name.Length > 0 ? z.Name : "the finish zone") : "Go!";
		return state;
	}

	private CommunityTrackInfo? InfoOf(CommunityTrackSettings s, string? uuid)
	{
		if (_maps.Find(s.TrackId) is not { } held || held.Lobby != null) return null;
		var gates = CheckpointsOf(held, s);
		double km = 0;
		for (int i = 1; i < gates.Count; i++) km += Apart(gates[i - 1].CentreKm, gates[i].CentreKm);
		return new CommunityTrackInfo
		{
			Settings = s,
			Name = held.Map.Name,
			Location = s.Region.Length > 0 ? s.Region : held.Map.Location,
			Container = held.Map.Frame.Container,
			Gates = gates.Count,
			LengthKm = Math.Round(km, 3),
			Board = _community.Board(s.TrackId, CommunityRules.BoardSize),
			Runs = _community.Runs(s.TrackId),
			Racers = _community.Racers(s.TrackId),
			MyBest = uuid == null ? null : _community.BestOf(s.TrackId, uuid),
			Following = uuid != null && _community.Follows(uuid, s.TrackId)
		};
	}

	/// <summary>The community part of a racer's desk.</summary>
	private void CommunityFor(Racers.Racer racer, EventDeskState state)
	{
		state.Community = _community.All.Where(s => s.Published || racer.Coordinator).Select(s => InfoOf(s, racer.Uuid)).OfType<CommunityTrackInfo>()
			.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
		state.MyCommunityRun = _communityRuns.TryGetValue(racer.Uuid, out var on) ? RunStateOf(racer.Uuid, on) : null;
		state.CommunityAlerts = _community.AlertsFor(racer.Uuid);
		state.CommunityAlertsAll = _community.FollowsAll(racer.Uuid);
	}

	/// <summary>GET /api/community/tracks: the published tracks with their top times (for the website).</summary>
	public object CommunityPublic()
	{
		lock (_gate)
			return _community.All.Where(s => s.Published).Select(s => InfoOf(s, null)).OfType<CommunityTrackInfo>().OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).Select(PublicTrack).ToList();
	}

	/// <summary>GET /api/community/tracks/{id}: one published track's whole board; null when there's none.</summary>
	public object? CommunityPublicTrack(Guid id)
	{
		lock (_gate)
		{
			if (_community.Settings(id) is not { Published: true } s || InfoOf(s, null) is not { } info) return null;
			info.Board = _community.Board(id);
			return PublicTrack(info);
		}
	}

	private static object PublicTrack(CommunityTrackInfo t) => new
	{
		id = t.Settings.TrackId,
		name = t.Name,
		location = t.Location,
		container = t.Container,
		raceType = t.Settings.RaceType,
		eventId = t.Settings.EventId,
		prize = t.Settings.Prize.Length > 0 ? t.Settings.Prize : null,
		instructions = t.Settings.Instructions,
		gates = t.Gates,
		lengthKm = t.LengthKm,
		runs = t.Runs,
		racers = t.Racers,
		board = t.Board.Select((b, i) => new { place = i + 1, name = b.Name, timeMs = b.TimeMs, time = CommunityRules.Clock(b.TimeMs), setUtc = b.SetUtc, verified = b.Verified })
	};

	/// <summary>GET /api/community/records: the latest new records, newest first.</summary>
	public object CommunityRecords()
	{
		lock (_gate) return RecentRecords();
	}

	private object RecentRecords() => _community.All.Where(s => s.Published).SelectMany(s => _community.Board(s.TrackId, 1).Select(b => new { trackId = s.TrackId, name = b.Name, timeMs = b.TimeMs, time = CommunityRules.Clock(b.TimeMs), setUtc = b.SetUtc }))
		.OrderByDescending(x => x.setUtc).ToList();
}
