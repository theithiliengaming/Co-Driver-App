using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation.Flight;

/// <summary>One turn in a relay: a pilot and how many laps they fly this time up.</summary>
public sealed record RelayStint(string Pilot, int Laps, int Set, bool MakeUp);

/// <summary>Something that happened in a relay, for the log race control and marshals see.</summary>
public sealed record RelayEvent(DateTime Utc, string Pilot, string What);

/// <summary>
/// A team relay, as in the figure-8 relay: each pilot owes <c>sets</c> sets of <c>lapsPerSet</c> laps. The team
/// works through a queue of turns: set 1 for each pilot in order, then set 2, and so on. A pilot flies their turn's
/// laps, leaves the circuit and tags the next pilot (which starts the next turn).
/// <para>
/// A pilot who dies or blows up presses "GO next": the next pilot starts at once. A lap they hadn't finished doesn't
/// count. The laps they still owed from that turn, plus the event's death penalty, go to the back of the queue; their
/// next regular turn is their next set. Example: dies during lap 2 of a set of 6 (1 lap done) → owes 5 at the back, or
/// 7 with a 2-lap penalty. The team is done when the queue is empty.
/// </para>
/// </summary>
public sealed class RelayQueue
{
	private readonly List<RelayStint> _queue = new();

	public RelayQueue(IReadOnlyList<string> pilots, int sets, int lapsPerSet, int deathPenaltyLaps = 0)
	{
		if (pilots.Count == 0) throw new ArgumentException("a relay needs at least one pilot");
		Pilots = pilots.ToList();
		LapsPerSet = Math.Max(1, lapsPerSet);
		DeathPenaltyLaps = Math.Max(0, deathPenaltyLaps);
		for (int set = 1; set <= Math.Max(1, sets); set++)
			foreach (string p in pilots)
				_queue.Add(new RelayStint(p, LapsPerSet, set, false));
	}

	public IReadOnlyList<string> Pilots { get; }
	public int LapsPerSet { get; }
	public int DeathPenaltyLaps { get; }

	/// <summary>The turns still to fly, the current one first.</summary>
	public IReadOnlyList<RelayStint> Queue => _queue;

	public RelayStint? Current => _queue.Count > 0 ? _queue[0] : null;

	/// <summary>Laps finished in the current turn.</summary>
	public int LapsDone { get; private set; }

	/// <summary>The current pilot has flown all of this turn's laps: they leave the circuit and tag the next pilot.</summary>
	public bool TurnLapsDone => Current is { } c && LapsDone >= c.Laps;

	public bool Finished => _queue.Count == 0;

	public List<RelayEvent> Log { get; } = new();

	/// <summary>Laps completed in total, per pilot.</summary>
	public Dictionary<string, int> LapsByPilot { get; } = new();

	/// <summary>Deaths, per pilot.</summary>
	public Dictionary<string, int> DeathsByPilot { get; } = new();

	/// <summary>A lap finished by the current pilot (extra laps beyond the turn don't count).</summary>
	public void LapDone(DateTime utc)
	{
		if (Current is not { } c || LapsDone >= c.Laps) return;
		LapsDone++;
		LapsByPilot[c.Pilot] = LapsByPilot.GetValueOrDefault(c.Pilot) + 1;
		Log.Add(new RelayEvent(utc, c.Pilot, $"lap {LapsDone} of {c.Laps}" + (c.MakeUp ? " (make-up)" : $" (set {c.Set})")));
	}

	/// <summary>The current pilot tagged the next one after flying their laps. Refused (false) if laps are still owed.</summary>
	public bool Tag(DateTime utc)
	{
		if (Current is not { } c || LapsDone < c.Laps) return false;
		Log.Add(new RelayEvent(utc, c.Pilot, "tagged out" + (_queue.Count > 1 ? " - " + _queue[1].Pilot + " goes" : " - team finished")));
		_queue.RemoveAt(0);
		LapsDone = 0;
		return true;
	}

	/// <summary>
	/// The current pilot died or blew up and pressed "GO next": the next pilot goes now. The laps still owed from this
	/// turn (the unfinished lap doesn't count) plus the penalty go to the back of the queue.
	/// </summary>
	public void Died(DateTime utc)
	{
		if (Current is not { } c) return;
		int owed = c.Laps - LapsDone + DeathPenaltyLaps;
		DeathsByPilot[c.Pilot] = DeathsByPilot.GetValueOrDefault(c.Pilot) + 1;
		_queue.RemoveAt(0);
		if (owed > 0) _queue.Add(new RelayStint(c.Pilot, owed, c.Set, true));
		Log.Add(new RelayEvent(utc, c.Pilot, $"died with {LapsDone} of {c.Laps} laps done - owes {owed}" + (DeathPenaltyLaps > 0 ? $" (incl. {DeathPenaltyLaps} penalty)" : "") + " at the back" + (_queue.Count > 0 ? " - " + _queue[0].Pilot + " goes" : "")));
		LapsDone = 0;
	}
}
