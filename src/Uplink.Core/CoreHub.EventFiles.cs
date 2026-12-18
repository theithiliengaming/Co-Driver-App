using Uplink.Contracts;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Races;
using Uplink.Core.Standings;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// The event record: every action and every checkpoint the server times goes in the event's log, each driver's positions
/// in their trail (EventFiles). Each driver is told, on their own retained topic (racer/&lt;uuid&gt;/run), every checkpoint the
/// server has timed them through - the confirmation their HUD shows.
/// </summary>
public sealed partial class CoreHub
{
	/// <summary>Who is acting through the event desk right now (null: the website or the server itself).</summary>
	private string? _deskActor;

	private RaceEvent? EventOfLobby(Lobby lobby) => lobby.EventId == null ? null : _events.Find(lobby.EventId);

	private string EntryName(RaceEvent ev, string uuid)
	{
		var entry = ev.Entries.FirstOrDefault(e => e.Uuid == uuid);
		if (entry == null && ev.Entries.FirstOrDefault(e => e.Seats.Any(s => s.Uuid == uuid)) is { } team)
			return $"{team.GivenName} · {team.Seats.First(s => s.Uuid == uuid).Name}";
		return entry?.GivenName ?? entry?.RsiHandle ?? Name(uuid);
	}

	private void LogEvent(RaceEvent ev, string kind, string text, string? driverUuid = null, string? by = null, object? data = null) =>
		_files.Log(ev.Id, kind, text, driverUuid == null ? null : EntryName(ev, driverUuid), by ?? _deskActor ?? "server", data, Now);

	/// <summary>A racer was timed through a gate: logged with the crossing, told to them (HUD), and their run sent again.</summary>
	private void CheckpointPassed(Lobby lobby, Race race, string uuid, RaceEvent? ev, List<Outbound> outbound)
	{
		if (race.LastPass is not { } pass || pass.Uuid != uuid) return;
		int number = pass.Gate + 1, of = race.Gates.Count;
		bool finish = number >= of;
		var gate = race.Gates[pass.Gate];
		long splitMs = race.StartsUtc is { } s ? (long)(pass.Crossing.Utc - s).TotalMilliseconds : 0;
		string label = finish ? "FINISH" : $"CP{number}/{of - 1}";
		if (ev != null)
		{
			LogEvent(ev, finish ? "finish" : "checkpoint", $"{label} {gate.Name} at {Elapsed(splitMs)}", uuid, by: "server", data: new
			{
				gate = number,
				of,
				name = gate.Name,
				crossingUtc = pass.Crossing.Utc,
				splitMs,
				acrossM = Math.Round(pass.Crossing.AcrossM, 1),
				upM = Math.Round(pass.Crossing.UpM, 1),
				fromKm = new[] { pass.FromKm.X, pass.FromKm.Y, pass.FromKm.Z },
				toKm = new[] { pass.ToKm.X, pass.ToKm.Y, pass.ToKm.Z }
			});
		}
		outbound.AddRange(Notice(uuid, "cp" + number, finish ? $"FINISH ✓ logged · {Elapsed(splitMs)}" : $"{label} ✓ logged · {Elapsed(splitMs)}", Now));
		if (RunMessage(lobby, race, uuid) is { } run) outbound.Add(run);
	}

	private static string Elapsed(long ms)
	{
		var t = TimeSpan.FromMilliseconds(Math.Max(0, ms));
		return t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}.{t.Milliseconds / 100}" : $"{(int)t.TotalMinutes}:{t.Seconds:00}.{t.Milliseconds / 100}";
	}

	/// <summary>The racer's own run, from the race they follow now (null when they are in none).</summary>
	private Outbound? RunFor(string uuid)
	{
		foreach (var lobby in _lobbies.Of(uuid))
		{
			var who = RacerIdFor(lobby, uuid); // a team member gets the team's run (sent to every member)
			if (_races.TryGetValue(lobby.GroupFor(who), out var race) && race.Phase != RacePhase.Idle && race.Field.Contains(who))
				return RunMessage(lobby, race, who);
		}
		return null;
	}

	private Outbound? RunMessage(Lobby lobby, Race race, string uuid)
	{
		if (!race.States.TryGetValue(uuid, out var state)) return null;
		var ev = EventOfLobby(lobby);
		var run = new RacerRun
		{
			EventName = ev?.Name ?? race.MatchName ?? lobby.Name,
			GroupId = race.GroupId,
			Phase = race.Phase.ToString(),
			State = state.ToString(),
			StartUtc = race.StartsUtc ?? race.PlannedStartUtc,
			GateCount = race.Gates.Count,
			Order = lobby.Slots.FirstOrDefault(sl => sl.Uuid == uuid || sl.Members.Contains(uuid))?.Order ?? ev?.Entries.FirstOrDefault(e => e.Uuid == uuid)?.StartOrder ?? 0,
			Of = lobby.Slots.Count > 0 ? lobby.Slots.Count : race.Field.Count,
			PenaltyMs = ev?.Entries.FirstOrDefault(e => e.Uuid == uuid)?.PenaltyMs ?? 0,
			ServerUtc = Now,
			FrozenUtc = race.FrozenUtc,
			ResumeUtc = race.ResumeUtc ?? (ev?.ResumeUtc is { } resumeAt && resumeAt > Now ? resumeAt : null),
			MovingUtc = race.MovingSeenUtc(uuid),
			Pause = race.FrozenUtc != null ? PauseModes.Freeze : race.Held ? PauseModes.Hold : null,
			Transponder = ev?.Transponder == true,
			ClockStartUtc = race.ClockStartOf(uuid),
			ClockStartsAt = race.ClockStartGate is int csk && csk < race.Gates.Count ? $"CP{csk + 1} {race.Gates[csk].Name}".Trim() : null,
			FinishBy = race.FinishBy,
			Heat = ev?.HeatStart == true ? ev.Entries.FirstOrDefault(e => e.Uuid == uuid)?.Heat ?? 0 : 0
		};
		if (ev?.Entries.FirstOrDefault(e => e.Uuid == uuid && e.TeamId != null) is { } team)
		{
			run.TeamName = team.GivenName;
			run.TeamMembers = team.Seats.Select(s => $"{s.Name} · {s.Role}").ToList();
			run.DriverName = team.Seats.FirstOrDefault(s => s.Uuid == team.DriverUuid)?.Name;
			run.TeamSeats = team.Seats.Select(s => new TeamSeat { Uuid = s.Uuid, Name = s.Name, Role = s.Role }).ToList();
		}
		var splits = race.Splits.GetValueOrDefault(uuid) ?? [];
		// Transponder events: the stations marshals marked, which may skip one (the splits follow the marks).
		var gates = run.Transponder ? race.MarksOf(uuid).Keys.ToList() : Enumerable.Range(0, splits.Count).ToList();
		for (int k = 0; k < splits.Count && k < gates.Count && gates[k] < race.Gates.Count; k++)
		{
			int i = gates[k];
			run.Passed.Add(new RunGate
			{
				Number = i + 1,
				Name = race.Gates[i].Name,
				AtUtc = splits[k],
				SplitMs = (race.ClockStartOf(uuid) ?? race.StartsUtc) is { } s ? Math.Max(0, (long)(splits[k] - s).TotalMilliseconds) : 0,
				Finish = i == race.Gates.Count - 1
			});
		}
		if (state == RacerRaceState.Finished && run.Passed.Count > 0) run.ElapsedMs = run.Passed[^1].SplitMs + run.PenaltyMs;
		return new Outbound(Topics.Run(uuid), run.ToBytes(), Retain: true, Reliable: true);
	}

	/// <summary>Every driver's run sent again (after a prepare, a start or a ruling).</summary>
	private IEnumerable<Outbound> RunsOf(Lobby lobby)
	{
		foreach (var group in lobby.Groups())
		{
			if (!_races.TryGetValue(group, out var race)) continue;
			foreach (var uuid in race.Field)
				if (RunMessage(lobby, race, uuid) is { } run) yield return run;
		}
	}

	// ================================================================ checks, downloads

	/// <summary>Each linked driver's trail checked against the course.</summary>
	private List<DriverCheck> VerifyEvent(RaceEvent ev)
	{
		var checks = new List<DriverCheck>();
		var map = ev.Track is { } t ? _maps.Find(t) : null;
		var gates = map?.Gates() ?? [];
		var course = map?.Map.Points.Where(p => p.LocalKm is { Length: 3 }).Select(p => new Vec3(p.LocalKm[0], p.LocalKm[1], p.LocalKm[2])).ToList() ?? [];
		var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
		var result = ev.ResultRaceId == null ? null : _results.Find(ev.ResultRaceId);
		foreach (var entry in ev.Entries.Where(e => !e.Withdrawn && e.Uuid.Length > 0))
		{
			List<DateTime>? splits = null;
			DateTime? start = null;
			string state = "Entered";
			if (lobby != null && _races.TryGetValue(lobby.GroupFor(entry.Uuid), out var race) && race.States.TryGetValue(entry.Uuid, out var st))
			{
				splits = race.Splits.GetValueOrDefault(entry.Uuid);
				start = race.StartsUtc;
				state = st.ToString();
			}
			else if (result?.Entries.FirstOrDefault(x => x.Uuid == entry.Uuid) is { } stored && stored.StartUtc is { } s0)
			{
				start = s0;
				splits = stored.SplitsMs.Select(ms => s0.AddMilliseconds(ms)).ToList();
				state = stored.Outcome;
			}
			var check = EventVerify.Check(entry.GivenName ?? entry.RsiHandle, state, gates, course, splits, start, _files.ReadTrail(ev.Id, entry.Uuid));
			if (entry.Disconnected)
				check.Notes.Insert(0, "Disconnected: no Co-Driver, so no trail. The splits are race control's marks from the driver's voice calls - compare them with the driver's recording if anything looks off.");
			checks.Add(check);
		}
		return checks;
	}

	private readonly Dictionary<string, (string EventId, DateTime Expires)> _downloads = new(StringComparer.Ordinal);

	private string NewDownload(RaceEvent ev)
	{
		foreach (var old in _downloads.Where(d => d.Value.Expires < Now).Select(d => d.Key).ToList()) _downloads.Remove(old);
		var token = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
		_downloads[token] = (ev.Id, Now.AddMinutes(10));
		return token;
	}

	/// <summary>GET /api/event-files/{token}: the event's files as a zip (the token works once, for 10 minutes).</summary>
	public (byte[] Zip, string FileName)? EventFilesZip(string token)
	{
		RaceEvent? ev;
		List<DriverCheck> checks;
		RaceResult? result;
		lock (_gate)
		{
			if (!_downloads.Remove(token, out var d) || d.Expires < Now) return null;
			ev = _events.Find(d.EventId);
			if (ev == null) return null;
			checks = VerifyEvent(ev);
			result = ev.ResultRaceId == null ? null : _results.Find(ev.ResultRaceId);
		}
		var json = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web) { WriteIndented = true };
		var safeEvent = new
		{
			ev.Id, ev.Name, type = ev.Type.ToString(), status = ev.Status.ToString(), ev.StartGapSeconds, ev.CountdownSeconds, ev.FirstStartUtc,
			ev.TrackId, coordinator = _racers.Find(ev.CoordinatorUuid)?.DisplayName, ev.Course,
			entries = ev.Entries.Select(e => new { name = e.GivenName ?? e.RsiHandle, linked = e.Uuid.Length > 0, uuid = e.Uuid, e.StartOrder, e.Withdrawn, e.PenaltyMs, e.PenaltyReason })
		};
		var files = new List<(string, byte[])>
		{
			("event.json", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(safeEvent, json)),
			("verification.json", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(checks, json)),
			("drivers.csv", System.Text.Encoding.UTF8.GetBytes("name,uuid,trail\n" + string.Join("\n", ev.Entries.Where(e => e.Uuid.Length > 0)
				.Select(e => $"{(e.GivenName ?? e.RsiHandle).Replace(',', ' ')},{e.Uuid},trails/{e.Uuid}.csv")) + "\n"))
		};
		if (result != null) files.Add(("results.json", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(result, json)));
		var name = new string(ev.Name.Select(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : '_').ToArray()).Trim();
		return (_files.Zip(ev.Id, files), $"{name} {(ev.FirstStartUtc ?? ev.CreatedUtc):yyyy-MM-dd}.zip");
	}
}
