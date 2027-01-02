using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>
/// v2.1.4 (owner, 1 Jan 2027): a stopwatch on its own keys, for racers who'd rather time laps by hand than with gates -
/// no route needed. Start/Stop starts the clock, or stops it and keeps the time as a lap; Lap keeps the time as a lap and
/// carries straight on with the next; Reset clears it all. Runs on the PC's clock from your key presses only (nothing
/// from telemetry, nothing to the game).
/// </summary>
public sealed class LapStopwatch
{
	public bool Running { get; private set; }

	/// <summary>When the lap under way started, while running.</summary>
	public DateTime? LapStartUtc { get; private set; }

	public List<LapRecord> Laps { get; } = new();

	public LapRecord? PersonalBest => Laps.Where(l => l.Valid).OrderBy(l => l.Ms).FirstOrDefault();

	/// <summary>Whether the last lap was the best one yet.</summary>
	public bool NewBest { get; private set; }

	/// <summary>Something to show: running, or stopped with laps kept.</summary>
	public bool Active => Running || Laps.Count > 0;

	public long? LapMs(DateTime utc) => Running && LapStartUtc is DateTime s ? Math.Max(0L, (long)(utc - s).TotalMilliseconds) : null;

	/// <summary>Start, or stop and keep the lap. Returns what happened, for the key's note.</summary>
	public string StartStop(DateTime utc)
	{
		if (!Running)
		{
			Running = true;
			LapStartUtc = utc;
			return "Stopwatch started";
		}
		LapRecord lap = Keep(utc);
		Running = false;
		LapStartUtc = null;
		return "Stopwatch stopped: " + LapTimer.Clock(lap.Ms);
	}

	/// <summary>Keep the time as a lap and go straight on with the next (starts the clock if it isn't running).</summary>
	public string Lap(DateTime utc)
	{
		if (!Running) return StartStop(utc);
		LapRecord lap = Keep(utc);
		LapStartUtc = utc;
		return "Lap " + lap.Number + ": " + LapTimer.Clock(lap.Ms);
	}

	public string Reset()
	{
		Running = false;
		LapStartUtc = null;
		Laps.Clear();
		NewBest = false;
		return "Stopwatch reset";
	}

	private LapRecord Keep(DateTime utc)
	{
		LapRecord? best = PersonalBest;
		var lap = new LapRecord { Number = Laps.Count + 1, Ms = LapMs(utc) ?? 0, Splits = new List<long?>(), Valid = true, Utc = utc };
		Laps.Add(lap);
		NewBest = best == null || lap.Ms < best.Ms;
		return lap;
	}
}
