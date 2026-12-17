using Uplink.Contracts;
using Uplink.Core.Broadcast;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Races;
using Uplink.Core.Standings;
using Uplink.Protocol;

namespace Uplink.Core;

public sealed partial class CoreHub
{
	/// <summary>Events an overlay can show: live ones, then those finished in the last day.</summary>
	public IReadOnlyList<RaceEvent> BroadcastableEvents()
	{
		lock (_gate)
			return _events.List(true)
				.Where(e => e.Status == EventStatus.Live || (e.Status == EventStatus.Finished && e.FirstStartUtc > Now.AddDays(-1)))
				.ToList();
	}

	public int EventDelaySeconds(string eventId) => _events.Find(eventId)?.BroadcastDelaySeconds ?? 0;

	/// <summary>The broadcast snapshot of one event (null if there is no such event).</summary>
	public BroadcastSnapshot? Broadcast(string eventId)
	{
		lock (_gate)
		{
			var ev = _events.Find(eventId);
			if (ev == null) return null;
			var now = Now;
			var map = ev.Track is { } t ? _maps.Find(t) : null;
			var gates = map?.Gates() ?? [];
			var flat = Flattener.For(gates.Select(g => g.CentreKm).ToList());
			var snapshot = new BroadcastSnapshot
			{
				EventId = ev.Id,
				Name = ev.Name,
				Type = ev.Type.ToString(),
				Status = ev.Status.ToString(),
				SeriesId = ev.SeriesId,
				Vehicle = ev.Vehicle,
				NowUtc = now,
				FirstStartUtc = ev.FirstStartUtc,
				StartGapSeconds = ev.StartGapSeconds,
				CountdownSeconds = ev.CountdownSeconds,
				ClockMs = ev.FirstStartUtc is { } f ? (long)(now - f).TotalMilliseconds : null,
				Track = new BroadcastTrack
				{
					Name = map?.Map.Name,
					Location = map?.Map.Location,
					Checkpoints = gates.Count,
					LengthKm = gates.Count > 1 ? Math.Round(Enumerable.Range(0, gates.Count - 1).Sum(i => Distance(gates[i].CentreKm, gates[i + 1].CentreKm)), 2) : null,
					Path = gates.Select(g => { var (x, y) = flat(g.CentreKm); return new BroadcastPoint(g.Name, x, y); }).ToList()
				}
			};

			var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
			var stored = ev.ResultRaceId == null ? null : _results.Find(ev.ResultRaceId);
			var live = ev.Status == EventStatus.Live && lobby != null;
			snapshot.Drivers = live ? LiveDrivers(ev, lobby!, now, flat)
				: stored != null ? StoredDrivers(stored)
				: ev.StartList().Select((e, i) => new BroadcastDriver { StartOrder = e.StartOrder ?? i + 1, RsiHandle = e.RsiHandle, DisplayName = e.DisplayName, State = "Entered", Online = _online.ContainsKey(e.Uuid) || e.Seats.Any(t => _online.ContainsKey(t.Uuid)) }).ToList();
			Order(snapshot.Drivers, ev.Type);

			snapshot.Entered = snapshot.Drivers.Count;
			snapshot.OnStage = snapshot.Drivers.Count(d => d.State == "Racing");
			snapshot.Finished = snapshot.Drivers.Count(d => d.State == "Finished");
			snapshot.Phase = ev.Status == EventStatus.Finished ? "Finished"
				: ev.FirstStartUtc is not { } first ? "Waiting"
				: now < first ? "Countdown"
				: "Running";
			var next = snapshot.Drivers.Where(d => d.StartsInSeconds > 0).OrderBy(d => d.StartsInSeconds).FirstOrDefault()
				?? (ev.FirstStartUtc == null ? snapshot.Drivers.Where(d => d.State is "Entered" or "Ready").OrderBy(d => d.StartOrder).FirstOrDefault() : null);
			if (next != null)
			{
				if (ev.Type == EventType.Staggered) next.Standby = true;
				snapshot.NextUp = new BroadcastNext { RsiHandle = next.RsiHandle, DisplayName = next.DisplayName, StartOrder = next.StartOrder, StartUtc = next.StartUtc, StartsInSeconds = next.StartsInSeconds, Ready = next.State == "Ready" };
			}
			if (ev.SeriesId != null)
			{
				var (_, rows) = _results.Series(ev.SeriesId);
				snapshot.Season = rows.Take(20).Select(r => new BroadcastSeasonRow(r.Rank, r.RsiHandle, r.DisplayName, r.EventsFinished, r.TotalMs)).ToList();
			}
			return snapshot;
		}
	}

	/// <summary>
	/// Sends each online racer in a live event their place in the field (real time: it tells them only about
	/// themselves and the driver they are measured against). Called once a second with the fresh snapshot.
	/// </summary>
	public void SendPlaces(BroadcastSnapshot snapshot)
	{
		if (snapshot.Status != "Live" || snapshot.Phase == "Waiting") return;
		var outbound = new List<Outbound>();
		lock (_gate)
		{
			var ev = _events.Find(snapshot.EventId);
			if (ev == null) return;
			var uuids = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (var e in ev.StartList()) uuids.TryAdd(e.RsiHandle, e.Uuid);
			var rows = snapshot.Drivers.Select(d => new PlaceRow(d.RsiHandle, d.DisplayName, d.State, d.Position, d.StartOrder, d.StartsInSeconds,
				d.SplitsMs, d.Checkpoints, d.RemainingKm, d.GapToLeaderMs)).ToList();
			var places = PlaceBoard.Build(snapshot.EventId, snapshot.Name, snapshot.Type, rows, ProtocolTime.ToMicros(Now));
			foreach (var (handle, place) in places)
				if (uuids.TryGetValue(handle, out var uuid) && _online.ContainsKey(uuid))
					outbound.Add(new Outbound(Topics.Place(uuid), place.ToBytes(), Retain: false, Reliable: false));
		}
		Send(outbound);
	}

	private List<BroadcastDriver> LiveDrivers(RaceEvent ev, Lobby lobby, DateTime now, Func<Vec3, (double X, double Y)> flat)
	{
		var rows = new List<(BroadcastDriver Driver, Race Race, string Uuid)>();
		foreach (var (e, i) in ev.StartList().Select((e, i) => (e, i)))
		{
			var race = RaceOf(lobby.GroupFor(e.Uuid), lobby.Id);
			var state = race.States.TryGetValue(e.Uuid, out var st) ? st : RacerRaceState.Entered;
			var start = race.StartsUtc ?? race.PlannedStartUtc ?? lobby.Slots.FirstOrDefault(s => s.Uuid == e.Uuid || s.Members.Contains(e.Uuid))?.StartUtc;
			var clockFrom = race.ClockStartOf(e.Uuid);
			var splits = race.Splits.GetValueOrDefault(e.Uuid) ?? [];
			var progress = race.ProgressOf(e.Uuid);
			var finished = state == RacerRaceState.Finished && splits.Count > 0 && clockFrom != null;
			var d = new BroadcastDriver
			{
				StartOrder = e.StartOrder ?? i + 1,
				RsiHandle = e.RsiHandle,
				DisplayName = string.IsNullOrWhiteSpace(e.DisplayName) ? e.RsiHandle : e.DisplayName,
				State = state switch
				{
					RacerRaceState.Racing when race.Phase == RacePhase.Ended => "DidNotFinish",
					_ => state.ToString()
				},
				StartUtc = start,
				StartsInSeconds = start is { } s1 && s1 > now ? Math.Round((s1 - now).TotalSeconds, 1) : null,
				PenaltyMs = e.PenaltyMs,
				Checkpoints = race.Gates.Count,
				CheckpointsPassed = splits.Count,
				SplitsMs = clockFrom is { } s2 ? splits.Select(x => Math.Max(0, (long)(x - s2).TotalMilliseconds)).ToList() : [],
				ElapsedMs = finished ? (long)(splits[^1] - clockFrom!.Value).TotalMilliseconds + e.PenaltyMs
					: state == RacerRaceState.Racing && clockFrom is { } s3 && now > s3 ? (long)(now - s3).TotalMilliseconds : null,
				ToNextKm = Round(progress.ToNextKm),
				RemainingKm = Round(progress.RemainingKm),
				Progress = progress.CourseKm is > 0 && progress.RemainingKm is { } rem ? Math.Round(Math.Clamp(1 - rem / progress.CourseKm.Value, 0, 1), 4) : finished ? 1 : null,
				SpeedKph = progress.SpeedMps is { } mps ? Math.Round(mps * 3.6, 0) : null,
				Online = _online.ContainsKey(e.Uuid) || e.Seats.Any(t => _online.ContainsKey(t.Uuid))
			};
			if (progress.HereKm is { } here && state == RacerRaceState.Racing)
			{
				var (x, y) = flat(here);
				d.MapX = x;
				d.MapY = y;
			}
			rows.Add((d, race, e.Uuid));
		}

		// Each checkpoint's fastest time so far, for the deltas.
		var best = new Dictionary<int, long>();
		foreach (var d in rows.Select(r => r.Driver))
			for (var i = 0; i < d.SplitsMs.Count; i++)
				best[i] = best.TryGetValue(i, out var b) ? Math.Min(b, d.SplitsMs[i]) : d.SplitsMs[i];
		foreach (var d in rows.Select(r => r.Driver).Where(d => d.SplitsMs.Count > 0))
			d.LastSplitDeltaMs = d.SplitsMs[^1] - best[d.SplitsMs.Count - 1];
		return rows.Select(r => r.Driver).ToList();
	}

	private static List<BroadcastDriver> StoredDrivers(RaceResult result) => result.Entries.Select((e, i) => new BroadcastDriver
	{
		Position = e.Position,
		StartOrder = e.StartOrder ?? i + 1,
		RsiHandle = e.RsiHandle,
		DisplayName = string.IsNullOrWhiteSpace(e.DisplayName) ? e.RsiHandle : e.DisplayName,
		State = e.Outcome,
		StartUtc = e.StartUtc,
		ElapsedMs = e.ElapsedMs,
		PenaltyMs = e.PenaltyMs,
		Checkpoints = result.GateCount,
		CheckpointsPassed = e.SplitsMs.Count,
		SplitsMs = e.SplitsMs,
		Progress = e.Outcome == "Finished" ? 1 : null
	}).ToList();

	/// <summary>Sorts the standings and fills in positions and gaps.</summary>
	private static void Order(List<BroadcastDriver> drivers, EventType type)
	{
		static int Group(BroadcastDriver d) => d.State switch
		{
			"Finished" => 0,
			"Racing" => 1,
			"Entered" or "Ready" => 2,
			_ => 3
		};
		var sorted = drivers
			.OrderBy(Group)
			.ThenBy(d => d.State == "Finished" ? d.ElapsedMs ?? long.MaxValue : 0)
			.ThenByDescending(d => d.State == "Racing" ? d.CheckpointsPassed : 0)
			.ThenBy(d => d.State != "Racing" ? 0 : type == EventType.PointToPoint ? d.RemainingKm ?? double.MaxValue : d.LastSplitDeltaMs ?? long.MaxValue)
			.ThenBy(d => d.StartOrder)
			.ToList();
		drivers.Clear();
		drivers.AddRange(sorted);

		var position = 1;
		long? leader = null, previous = null;
		foreach (var d in drivers)
		{
			if (d.State == "Finished" && d.ElapsedMs is { } t)
			{
				d.Position = position++;
				leader ??= t;
				d.GapToLeaderMs = t - leader;
				d.IntervalMs = previous is { } p ? t - p : 0;
				previous = t;
			}
			else if (d.State == "Racing" && type == EventType.PointToPoint)
				d.Position = position++;
			else
				d.Position = null;
		}
	}

	private static double? Round(double? km) => km is { } v ? Math.Round(v, 3) : null;

	private static double Distance(Vec3 a, Vec3 b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));

	/// <summary>Flattens a course onto a map: the plane touching the planet under the middle of the course, x east, y north, km.</summary>
	private static class Flattener
	{
		public static Func<Vec3, (double X, double Y)> For(IReadOnlyList<Vec3> points)
		{
			if (points.Count == 0) return _ => (0, 0);
			var c = new Vec3(points.Average(p => p.X), points.Average(p => p.Y), points.Average(p => p.Z));
			var length = Math.Sqrt(c.X * c.X + c.Y * c.Y + c.Z * c.Z);
			// On a planet "up" is away from its centre; far from any surface (space tracks), use the frame's Z.
			var up = length > 1 ? new Vec3(c.X / length, c.Y / length, c.Z / length) : new Vec3(0, 0, 1);
			var pole = Math.Abs(up.Z) > 0.99 ? new Vec3(0, 1, 0) : new Vec3(0, 0, 1);
			var east = Unit(Cross(pole, up));
			var north = Cross(up, east);
			return p =>
			{
				var d = new Vec3(p.X - c.X, p.Y - c.Y, p.Z - c.Z);
				return (Math.Round(Dot(d, east), 3), Math.Round(Dot(d, north), 3));
			};
		}

		private static Vec3 Cross(Vec3 a, Vec3 b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
		private static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
		private static Vec3 Unit(Vec3 v) { var l = Math.Sqrt(Dot(v, v)); return l == 0 ? new Vec3(1, 0, 0) : new Vec3(v.X / l, v.Y / l, v.Z / l); }
	}
}
