using Uplink.Contracts;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Races;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// Race control during an event: pause (hold the starts, or freeze every clock - a red flag), continue with a 10 s
/// countdown, stop the event, penalties by type, and checking then confirming each driver's result.
/// </summary>
public sealed partial class CoreHub
{
	/// <summary>How long after Continue the clocks run again and the next start comes.</summary>
	public static readonly TimeSpan ResumeLead = TimeSpan.FromSeconds(10);

	/// <summary>
	/// Hold: starts that haven't happened wait; drivers racing carry on. Freeze: the same, and every running clock stops
	/// where it is (drivers must stop; anyone still moving is warned, and it is logged). Freeze can follow a hold.
	/// </summary>
	private string? PauseEvent(RaceEvent ev, string mode, string by, List<Outbound> outbound)
	{
		if (ev.Status != EventStatus.Live || ev.FirstStartUtc == null) return "start the event first";
		if (ev.Stopped) return "the event has been stopped";
		mode = mode == PauseModes.Freeze ? PauseModes.Freeze : PauseModes.Hold;
		if (ev.Paused == mode && ev.ResumeUtc == null) return mode == PauseModes.Freeze ? "already frozen" : "already on hold";
		if (ev.Paused == PauseModes.Freeze && mode == PauseModes.Hold && ev.ResumeUtc == null) return "the event is frozen - Continue lifts it";
		if (ev.LobbyId == null || _lobbies.Find(ev.LobbyId) is not { } lobby) return "the event has not been prepared";
		int held = 0, frozen = 0;
		foreach (var group in lobby.Groups())
		{
			var race = RaceOf(group, lobby.Id);
			if (race.Hold()) held++;
			if (mode == PauseModes.Freeze && race.Freeze(Now)) frozen++;
			outbound.Add(RaceStateMessage(lobby, race));
		}
		foreach (var slot in lobby.Slots.Where(sl => RaceOf(sl.GroupId, lobby.Id).Held)) slot.StartUtc = null;
		ev.Paused = mode;
		ev.PausedUtc = Now;
		ev.ResumeUtc = null;
		_lobbies.Save();
		_events.Save();
		LogEvent(ev, "pause", mode == PauseModes.Freeze
			? $"RED FLAG: every clock frozen ({frozen} racing), {held} start(s) held - by {by}"
			: $"Hold: {held} start(s) held, drivers racing carry on - by {by}");
		outbound.AddRange(RunsOf(lobby));
		return null;
	}

	/// <summary>Continue: in 10 s frozen clocks run again and the held starts carry on (the first in 10 s, then one every gap).</summary>
	private string? ResumeEvent(RaceEvent ev, string by, List<Outbound> outbound)
	{
		if (ev.Paused == null) return "the event isn't paused";
		if (ev.ResumeUtc != null) return "already continuing";
		if (ev.LobbyId == null || _lobbies.Find(ev.LobbyId) is not { } lobby) return "the event has not been prepared";
		var at = Now + ResumeLead;
		var lead = TimeSpan.FromSeconds(Math.Clamp(ev.CountdownSeconds, 3, 600));
		var gap = TimeSpan.FromSeconds(Math.Clamp(ev.StartGapSeconds, 1, 3600));
		foreach (var group in lobby.Groups()) RaceOf(group, lobby.Id).ResumeAt(at);
		if (ev.Type == EventType.Staggered)
		{
			int n = 0;
			foreach (var slot in lobby.Slots.OrderBy(sl => sl.Order))
			{
				var race = RaceOf(slot.GroupId, lobby.Id);
				if (!race.Held) continue;
				slot.StartUtc = at + gap * n++;
				race.ArmStart(slot.StartUtc.Value, lead, Now);
			}
		}
		else if (RaceOf(lobby.Id, lobby.Id) is { Held: true } together)
		{
			together.ArmStart(at, lead, Now);
		}
		var wasFrozen = ev.Paused == PauseModes.Freeze;
		ev.Paused = null;
		ev.PausedUtc = null;
		ev.ResumeUtc = at;
		_lobbies.Save();
		_events.Save();
		LogEvent(ev, "continue", $"Continue: {(wasFrozen ? "clocks run again" : "starts carry on")} at {at:HH:mm:ss} UTC (10 s countdown) - by {by}");
		foreach (var group in lobby.Groups()) outbound.Add(RaceStateMessage(lobby, RaceOf(group, lobby.Id)));
		outbound.AddRange(RunsOf(lobby));
		return null;
	}

	/// <summary>Stop Event: nothing more is timed. Anyone still racing is DNF, anyone not started DNS. End Event then saves the results.</summary>
	private string? StopEvent(RaceEvent ev, string by, List<Outbound> outbound)
	{
		if (ev.Status != EventStatus.Live || ev.FirstStartUtc == null) return "start the event first";
		if (ev.LobbyId == null || _lobbies.Find(ev.LobbyId) is not { } lobby) return "the event has not been prepared";
		foreach (var group in lobby.Groups())
		{
			var race = RaceOf(group, lobby.Id);
			if (race.Phase != RacePhase.Ended) race.Finish(Now);
			outbound.Add(RaceStateMessage(lobby, race));
		}
		ev.Stopped = true;
		ev.Paused = null;
		ev.PausedUtc = null;
		ev.ResumeUtc = null;
		_events.Save();
		LogEvent(ev, "stop", $"Stop Event: timing stopped - anyone still racing is DNF, anyone not started DNS - by {by}");
		outbound.AddRange(RunsOf(lobby));
		return null;
	}

	/// <summary>True when every start group of a started event has ended (so the event stops by itself).</summary>
	private bool AllDone(RaceEvent ev)
	{
		if (ev.Status != EventStatus.Live || ev.FirstStartUtc == null || ev.LobbyId == null || _lobbies.Find(ev.LobbyId) is not { } lobby) return false;
		var groups = lobby.Groups().ToList();
		return groups.Count > 0 && groups.All(g => _races.TryGetValue(g, out var race) && race.Phase == RacePhase.Ended);
	}

	/// <summary>Sets how many of one penalty type a driver has; their penalty time follows.</summary>
	private string? SetPenaltyCount(RaceEvent ev, EventEntry entry, int index, int count, string by)
	{
		var types = ev.PenaltyTypesOrDefault;
		if (index < 0 || index >= types.Count) return "no such penalty type";
		count = Math.Clamp(count, 0, 99);
		while (entry.PenaltyCounts.Count < types.Count) entry.PenaltyCounts.Add(0);
		long before = TypedPenaltyMs(types, entry.PenaltyCounts);
		int was = entry.PenaltyCounts[index];
		entry.PenaltyCounts[index] = count;
		long after = TypedPenaltyMs(types, entry.PenaltyCounts);
		var total = Math.Max(0, entry.PenaltyMs - before + after) / 1000.0;
		var outcome = RuleOnDriver(ev.Id, entry.Uuid.Length > 0 ? entry.Uuid : entry.RsiHandle, null, total,
			$"{types[index].Name} ({types[index].Seconds} s) × {count}");
		if (!outcome.Ok)
		{
			entry.PenaltyCounts[index] = was;
			return outcome.Message;
		}
		LogEvent(ev, "penalty", $"{types[index].Name} ({types[index].Seconds} s): {was} → {count}, total penalty {total:0.#} s - by {by}", entry.Uuid);
		return null;
	}

	private static long TypedPenaltyMs(List<PenaltyType> types, List<int> counts)
	{
		long ms = 0;
		for (int i = 0; i < types.Count && i < counts.Count; i++) ms += (long)types[i].Seconds * 1000 * counts[i];
		return ms;
	}

	/// <summary>Confirms (or takes back) one driver's verified result.</summary>
	private string? ConfirmDriver(RaceEvent ev, EventEntry entry, bool on, string by)
	{
		if (ev.FirstStartUtc == null && ev.Status != EventStatus.Finished) return "verify once the race is under way";
		entry.Verified = on;
		entry.VerifiedBy = on ? by : null;
		entry.VerifiedUtc = on ? Now : null;
		_events.Save();
		LogEvent(ev, "verified", on ? $"result verified by {by}" : $"verification taken back by {by}", entry.Uuid);
		return null;
	}
}
