using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>Where a flight practice run is.</summary>
public enum FlightRunState
{
	/// <summary>No course armed.</summary>
	Off,
	/// <summary>Armed: the clock starts when you fly through the start gate.</summary>
	Armed,
	/// <summary>On the clock.</summary>
	Running,
	/// <summary>Through the finish: the time stands.</summary>
	Finished
}

/// <summary>The best run on a course: total, the time at each gate of the run (for splits), and the best lap.</summary>
public sealed class FlightBest
{
	public long TotalMs { get; set; }
	/// <summary>Time at each entry of the run (laps written out), from the start gate.</summary>
	public List<long> Splits { get; set; } = new();
	public long? BestLapMs { get; set; }
	public DateTime Utc { get; set; }
}

/// <summary>The next gate as seen from where you are: how far, how much higher or lower, and its compass bearing.</summary>
public readonly record struct FlightNextGate(string Name, int Number, int Of, double DistanceM, double AboveM, double? BearingDeg);

/// <summary>A height limit you're near or outside: what to show on the HUD.</summary>
public readonly record struct FlightHeightWarning(string Text, bool Outside, double ByM, double Seconds);

/// <summary>
/// Live flight practice (Co-Pilot ▸ Race ▸ Practice): arm a flight course, fly through the start gate to start the clock,
/// through every gate in order (laps written out), and through the finish to stop it. Splits against your best run,
/// lap times, and height limits (outside longer than the course's grace time is logged as a breach).
/// Uses the same rules as checking a recorded run (<see cref="FlightProgress"/>).
/// </summary>
public sealed class FlightPracticeRun
{
	/// <summary>How close to a ceiling or floor before the HUD warns (meters).</summary>
	public const double WarnM = 50;

	public FlightRunState State { get; private set; }
	public FlightCourse? Course { get; private set; }
	public FlightProgress? Progress { get; private set; }
	/// <summary>The best run to race against (splits), or null.</summary>
	public FlightBest? Best { get; private set; }
	public long? FinishMs { get; private set; }
	/// <summary>Set when a run finishes faster than <see cref="Best"/> (or there was none).</summary>
	public bool NewBest { get; private set; }
	/// <summary>Why the last reading couldn't be used (wrong moon or planet, no position), or null.</summary>
	public string? Waiting { get; private set; }
	public Vec3? Here { get; private set; }
	/// <summary>Why this run no longer counts ("you died", from the game's telemetry), or null. A broken run isn't kept as a best.</summary>
	public string? Broken { get; private set; }

	// v2.0.6: the run's track (for Replay) from the moment it's armed, and the player's inputs with it.
	/// <summary>[ms from arming, x, y, z] km, about 5 a second.</summary>
	public List<double[]> Trail { get; } = new();
	/// <summary>Inputs as <see cref="Inputs.InputState.Row"/>, ms from arming, about 20 a second.</summary>
	public List<double[]> InputRows { get; } = new();
	/// <summary>When the track began (the first position after arming).</summary>
	public DateTime? TrailStartUtc { get; private set; }
	private long _lastTrailMs = -1000, _lastInputMs = -1000;
	public const int MaxTrail = 2 * 60 * 60 * 5;

	/// <summary>The player's inputs now, kept with the run while it's armed or under way.</summary>
	public void FeedInput(Inputs.InputState s, DateTime utc)
	{
		if (State is not (FlightRunState.Armed or FlightRunState.Running) || TrailStartUtc is not DateTime start || InputRows.Count >= MaxTrail * 4) return;
		long ms = (long)(utc - start).TotalMilliseconds;
		if (ms < 0 || ms - _lastInputMs < 45) return;
		_lastInputMs = ms;
		InputRows.Add(s.Row(ms));
	}
	public event Action? Changed;

	/// <summary>Marks the run in progress as not counting (it still runs to the finish, so you see the time).</summary>
	public void Break(string why)
	{
		if (State != FlightRunState.Running || Broken != null) return;
		Broken = why;
		Changed?.Invoke();
	}

	public void Arm(FlightCourse course, FlightBest? best)
	{
		Course = course;
		Progress = new FlightProgress(course);
		Best = best;
		FinishMs = null;
		NewBest = false;
		Waiting = null;
		Broken = null;
		Trail.Clear();
		InputRows.Clear();
		TrailStartUtc = null;
		_lastTrailMs = _lastInputMs = -1000;
		State = FlightRunState.Armed;
		Changed?.Invoke();
	}

	/// <summary>Arms the same course again (after a finish or to restart).</summary>
	public void Restart(FlightBest? best)
	{
		if (Course != null) Arm(Course, best);
	}

	public void Stop()
	{
		if (Progress != null && State == FlightRunState.Running) Progress.End(DateTime.UtcNow);
		State = FlightRunState.Off;
		Course = null;
		Progress = null;
		Best = null;
		Waiting = null;
		Broken = null;
		Changed?.Invoke();
	}

	/// <summary>
	/// One position reading. A course on a moon or planet uses the local position on that body; one in space uses the
	/// global position.
	/// </summary>
	public void Feed(Vec3? local, string? container, Vec3? global, DateTime utc)
	{
		if (Course == null || Progress == null || State is FlightRunState.Off or FlightRunState.Finished) return;
		Vec3? at = Course.IsLocal
			? (local != null && string.Equals(container, Course.Container, StringComparison.OrdinalIgnoreCase) ? local : null)
			: global;
		if (at is not Vec3 here)
		{
			Waiting = Course.IsLocal
				? (local == null ? "no position yet (r_DisplayInfo 3 in the game)" : "you're not on this course's moon or planet")
				: "no position in space yet (r_DisplayInfo 3 in the game)";
			Here = null;
			return;
		}
		Waiting = null;
		Here = here;
		TrailStartUtc ??= utc;
		long tms = (long)(utc - TrailStartUtc.Value).TotalMilliseconds;
		if (tms - _lastTrailMs >= 200 && Trail.Count < MaxTrail) { Trail.Add(new[] { (double)tms, here.X, here.Y, here.Z }); _lastTrailMs = tms; }
		int before = Progress.Passes.Count;
		Progress.Feed(here, utc);
		if (State == FlightRunState.Armed && Progress.Passes.Count > 0) State = FlightRunState.Running;
		if (State == FlightRunState.Running && Progress.Finished)
		{
			Progress.End(utc);
			if (tms > _lastTrailMs) { Trail.Add(new[] { (double)tms, here.X, here.Y, here.Z }); _lastTrailMs = tms; }
			FinishMs = Progress.Passes[^1].Ms;
			NewBest = Broken == null && (Best == null || FinishMs < Best.TotalMs);
			State = FlightRunState.Finished;
		}
		if (Progress.Passes.Count != before) Changed?.Invoke();
	}

	/// <summary>The clock: from the start gate to now (or to the finish).</summary>
	public long? ElapsedMs(DateTime utc) => State switch
	{
		FlightRunState.Running when Progress?.StartUtc is { } s => (long)(utc - s).TotalMilliseconds,
		FlightRunState.Finished => FinishMs,
		_ => null
	};

	/// <summary>The latest gate's time against the best run at the same gate (ms, minus is faster), or null.</summary>
	public long? LastDeltaMs()
	{
		if (Progress is not { Passes.Count: > 1 } p || Best == null) return null;
		FlightPassLog last = p.Passes[^1];
		return last.Index < Best.Splits.Count ? last.Ms - Best.Splits[last.Index] : null;
	}

	/// <summary>When the latest gate was passed (for showing its split for a few seconds).</summary>
	public DateTime? LastPassUtc => Progress is { Passes.Count: > 0 } p ? p.Passes[^1].Utc : null;

	/// <summary>The gate to fly through next, from where you are.</summary>
	public FlightNextGate? Next()
	{
		if (Course == null || Progress?.NextPass is not { } pass || Here is not Vec3 here || Course.Gate(pass.GateId) is not { } gate) return null;
		double dist = Vec.Distance(here, gate.At) * 1000.0;
		double above = Course.IsLocal ? (Vec.Length(gate.At) - Vec.Length(here)) * 1000.0 : (gate.Z - here.Z) * 1000.0;
		double? bearing = Course.IsLocal ? NavMapProjection.BearingDeg(here, gate.At) : null;
		string name = gate.Name.Length > 0 ? gate.Name : gate.Id;
		if (pass.Lap > 0) name += $"  (lap {pass.Lap})";
		return new FlightNextGate(name, Progress.Next + 1, Progress.Sequence.Count, dist, above, bearing);
	}

	/// <summary>The most urgent ceiling or floor: outside it (TOO HIGH / TOO LOW), or within <see cref="WarnM"/> of it.</summary>
	public FlightHeightWarning? HeightWarning(DateTime utc)
	{
		if (Progress == null || State is FlightRunState.Off) return null;
		var outside = Progress.OutsideNow(utc).OrderByDescending(o => o.ByM).FirstOrDefault();
		if (outside.Limit != null)
			return new FlightHeightWarning(outside.Limit.Kind == LimitKinds.Floor ? "TOO LOW" : "TOO HIGH", true, outside.ByM, outside.Seconds);
		// v2.0.5: past a boundary.
		var past = Progress.OutOfBoundsNow(utc).OrderByDescending(o => o.ByM).FirstOrDefault();
		if (past.Boundary != null)
			return new FlightHeightWarning("OUT OF BOUNDS", true, past.ByM, past.Seconds);
		var near = Progress.Live.Where(l => l.ByM > -WarnM).OrderByDescending(l => l.ByM).FirstOrDefault();
		if (near.Limit != null)
		{
			double gap = Math.Max(0, -near.ByM);
			return new FlightHeightWarning(near.Limit.Kind == LimitKinds.Floor ? $"FLOOR {gap:0} m below" : $"CEILING {gap:0} m above", false, near.ByM, 0);
		}
		return null;
	}

	/// <summary>The finished run as a best (to keep when it's faster).</summary>
	public FlightBest? AsBest()
	{
		if (State != FlightRunState.Finished || Broken != null || Progress == null || FinishMs is not long total) return null;
		var laps = Progress.LapTimes();
		var splits = new List<long>(Progress.Sequence.Count);
		foreach (FlightPassLog p in Progress.Passes)
		{
			while (splits.Count < p.Index) splits.Add(p.Ms);
			if (splits.Count == p.Index) splits.Add(p.Ms);
		}
		return new FlightBest { TotalMs = total, Splits = splits, BestLapMs = laps.Count > 0 ? laps.Min() : null, Utc = DateTime.UtcNow };
	}

	/// <summary>"1:23.4", "12.3", "-0.8" style.</summary>
	public static string Clock(long ms)
	{
		var t = TimeSpan.FromMilliseconds(Math.Abs(ms));
		string s = t.TotalMinutes >= 1 ? $"{(int)t.TotalMinutes}:{t.Seconds:00}.{t.Milliseconds / 100}" : $"{t.Seconds}.{t.Milliseconds / 100}";
		return ms < 0 ? "-" + s : s;
	}

	public static string Delta(long ms) => (ms <= 0 ? "-" : "+") + Clock(Math.Abs(ms));
}
