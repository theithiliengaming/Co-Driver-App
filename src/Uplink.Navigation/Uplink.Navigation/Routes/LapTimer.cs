using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Uplink.Contracts;
using Uplink.Navigation.Flight;

namespace Uplink.Navigation;

/// <summary>One lap: its time, the time at each checkpoint (from the lap's start), and whether every checkpoint was passed in order.</summary>
public sealed record LapRecord
{
	public int Number { get; init; }
	public long Ms { get; init; }
	/// <summary>Time at each checkpoint gate, from the start line, in gate order (null where it was missed).</summary>
	public List<long?> Splits { get; init; } = new();
	public bool Valid { get; init; }
	/// <summary>Why it doesn't count ("missed CP2"), or empty.</summary>
	public string Why { get; init; } = "";
	public DateTime Utc { get; init; }

	/// <summary>Time of each sector: start→CP1, CP1→CP2, …, last CP→finish. Null where a split is missing.</summary>
	public List<long?> Sectors()
	{
		var list = new List<long?>();
		long? prev = 0;
		foreach (long? s in Splits) { list.Add(s is long a && prev is long b ? a - b : null); prev = s; }
		list.Add(prev is long p ? Ms - p : null);
		return list;
	}
}

/// <summary>A route's gates, ready to time: the start/finish line first, then the checkpoints in route order.</summary>
public sealed record LapCircuit(Guid RouteId, string Name, string Container, FlightGate Start, IReadOnlyList<FlightGate> Checkpoints)
{
	/// <summary>
	/// The circuit of a route, or null when it has no start/finish gate. A line with no heading of its own faces along
	/// the route: from the point before it to the point after it (round the loop), so it's crossed in the way you drive.
	/// </summary>
	public static LapCircuit? From(RouteLayer layer)
	{
		var pts = layer.Points.Where(p => p.AttachedTo.Length == 0).ToList();
		int si = pts.FindIndex(p => p.Gate?.Kind == RouteGate.Start);
		if (si < 0 || layer.Container.Length == 0) return null;
		FlightGate Make(int i, string name)
		{
			RoutePoint p = pts[i];
			RouteGate g = p.Gate!;
			var at = new Vec3(p.X, p.Y, p.Z);
			double heading = g.HeadingDeg ?? Along(pts[(i - 1 + pts.Count) % pts.Count], pts[(i + 1) % pts.Count], at);
			return new FlightGate
			{
				Id = p.Id, Name = p.Name.Length > 0 ? p.Name : name,
				Shape = g.Shape == RouteGate.Ring ? GateShapes.Sphere : GateShapes.Plane,
				X = p.X, Y = p.Y, Z = p.Z,
				RadiusM = g.RadiusM, WidthM = g.WidthM, HeightM = g.HeightM,
				HeadingDeg = heading, EitherWay = false
			};
		}
		FlightGate start = Make(si, "Start/Finish");
		var cps = new List<FlightGate>();
		// Checkpoints in driving order from the start line, round the loop.
		for (int k = 1; k < pts.Count; k++)
		{
			int i = (si + k) % pts.Count;
			if (pts[i].Gate?.Kind == RouteGate.Checkpoint) cps.Add(Make(i, "CP" + (cps.Count + 1)));
		}
		return new LapCircuit(layer.Id, layer.Name, layer.Container, start, cps);
	}

	/// <summary>The compass heading at <paramref name="at"/> of the way from one point to another, on the ground there.</summary>
	public static double Along(RoutePoint from, RoutePoint to, Vec3 at)
	{
		var (north, east) = Axes(at);
		Vec3 d = Vec.Sub(new Vec3(to.X, to.Y, to.Z), new Vec3(from.X, from.Y, from.Z));
		double h = Math.Atan2(Vec.Dot(d, east), Vec.Dot(d, north)) * 180 / Math.PI;
		return (h + 360) % 360;
	}

	/// <summary>North and east on the ground at a point (the same axes a plane gate uses).</summary>
	private static (Vec3 North, Vec3 East) Axes(Vec3 at)
	{
		var probe = new FlightGate { X = at.X, Y = at.Y, Z = at.Z, HeadingDeg = 0 };
		var (normal, across, _) = FlightGeometry.PlaneAxes(probe, true);
		return (normal, Vec.Scale(across, 1));
	}
}

/// <summary>Where a lap practice is.</summary>
public enum LapState { Waiting, OnLap }

/// <summary>
/// v2.1.4 lap practice (owner, 1 Jan 2027): drive a route with a start/finish gate round and round. Each time through
/// the start line ends one lap and starts the next; the checkpoint gates between split it into sectors (only the next one
/// in order counts). Keeps every lap of the session, the best, and splits and sectors against your personal best.
/// Positions come from the screen reader only; telemetry is never used to time a lap.
/// </summary>
public sealed class LapTimer
{
	/// <summary>A jump farther than this between two readings (a respawn, a quantum jump) ends the lap without a time.</summary>
	public const double JumpKm = 1.5;

	public LapCircuit Circuit { get; }
	public LapState State { get; private set; }
	public List<LapRecord> Laps { get; } = new();
	/// <summary>Your best lap on this circuit (kept between sessions), or null.</summary>
	public LapRecord? PersonalBest { get; private set; }
	/// <summary>Set when the last finished lap beat the personal best.</summary>
	public bool NewBest { get; private set; }
	public DateTime? LapStartUtc { get; private set; }
	/// <summary>Checkpoint times of the lap under way, from its start.</summary>
	public List<long?> Current { get; } = new();
	/// <summary>The next checkpoint to pass (index into the circuit's checkpoints); equal to their count when only the line is left.</summary>
	public int NextCheckpoint { get; private set; }
	/// <summary>Why the lap under way won't count, or null.</summary>
	public string? Spoiled { get; private set; }
	/// <summary>Why the last lap stopped without a time (a respawn, a jump), shown for a moment.</summary>
	public string? Note { get; private set; }

	private Vec3? _last;
	private DateTime _lastUtc;

	public event Action<LapRecord>? LapDone;

	public LapTimer(LapCircuit circuit, LapRecord? personalBest)
	{
		Circuit = circuit;
		PersonalBest = personalBest;
	}

	/// <summary>The lap under way stops without a time (you died, left the seat, the route changed).</summary>
	public void Break(string why)
	{
		if (State == LapState.OnLap) Note = "Lap stopped: " + why;
		State = LapState.Waiting;
		LapStartUtc = null;
		Current.Clear();
		NextCheckpoint = 0;
		Spoiled = null;
		_last = null;
	}

	/// <summary>One reading: your position on the circuit's moon or planet, and when.</summary>
	/// <summary>
	/// Where in the move (0-1) it went through the gate: a line the right way, or into a ring (a sphere around the point).
	/// A ring counts when you come into it, not while you stay inside, so sitting in the start ring doesn't keep starting laps.
	/// </summary>
	public static double? Through(FlightGate gate, Vec3 from, Vec3 here)
	{
		if (gate.Shape == GateShapes.Sphere && Vec.Distance(from, gate.At) * 1000.0 <= gate.RadiusM) return null;
		return FlightGeometry.Crossing(gate, from, here, true);
	}

	public void Feed(Vec3? local, string? container, DateTime utc)
	{
		if (local is not Vec3 here || !string.Equals(container, Circuit.Container, StringComparison.OrdinalIgnoreCase)) { _last = null; return; }
		if (_last is not Vec3 from || utc <= _lastUtc) { _last = here; _lastUtc = utc; return; }
		if (Vec.Distance(from, here) > JumpKm)
		{
			Break("a jump of " + Vec.Distance(from, here).ToString("0.0", CultureInfo.InvariantCulture) + " km between readings");
			_last = here; _lastUtc = utc;
			return;
		}
		DateTime At(double t) => _lastUtc + TimeSpan.FromTicks((long)((utc - _lastUtc).Ticks * t));

		// The next checkpoint first (a fast car can pass it and the line between two readings).
		if (State == LapState.OnLap && NextCheckpoint < Circuit.Checkpoints.Count
			&& Through(Circuit.Checkpoints[NextCheckpoint], from, here) is double tc)
		{
			Current.Add((long)(At(tc) - LapStartUtc!.Value).TotalMilliseconds);
			NextCheckpoint++;
		}
		else if (State == LapState.OnLap && Circuit.Checkpoints.Skip(NextCheckpoint + 1).Select((g, k) => (g, k)).FirstOrDefault(x => Through(x.g, from, here) is double) is { g: not null } skipped)
		{
			// Went through a later checkpoint: the ones before it were missed, so this lap won't count.
			int upTo = NextCheckpoint + 1 + skipped.k;
			for (int i = NextCheckpoint; i < upTo; i++) Current.Add(null);
			Spoiled ??= "missed " + Circuit.Checkpoints[NextCheckpoint].Name;
			double tt = Through(skipped.g, from, here) ?? 1;
			Current.Add((long)(At(tt) - LapStartUtc!.Value).TotalMilliseconds);
			NextCheckpoint = upTo + 1;
		}

		if (Through(Circuit.Start, from, here) is double ts)
		{
			DateTime crossed = At(ts);
			if (State == LapState.OnLap && LapStartUtc is DateTime began)
			{
				while (Current.Count < Circuit.Checkpoints.Count) { Spoiled ??= "missed " + Circuit.Checkpoints[Current.Count].Name; Current.Add(null); }
				var lap = new LapRecord
				{
					Number = Laps.Count + 1,
					Ms = (long)(crossed - began).TotalMilliseconds,
					Splits = Current.ToList(),
					Valid = Spoiled == null,
					Why = Spoiled ?? "",
					Utc = crossed
				};
				Laps.Add(lap);
				NewBest = lap.Valid && (PersonalBest == null || lap.Ms < PersonalBest.Ms);
				if (NewBest) PersonalBest = lap;
				LapDone?.Invoke(lap);
			}
			State = LapState.OnLap;
			LapStartUtc = crossed;
			Current.Clear();
			NextCheckpoint = 0;
			Spoiled = null;
			Note = null;
		}
		_last = here;
		_lastUtc = utc;
	}

	public long? LapMs(DateTime utc) => State == LapState.OnLap && LapStartUtc is DateTime s ? (long)(utc - s).TotalMilliseconds : null;

	/// <summary>The best valid lap of this session, or null.</summary>
	public LapRecord? SessionBest => Laps.Where(l => l.Valid).OrderBy(l => l.Ms).FirstOrDefault();

	/// <summary>At the last checkpoint passed on this lap: its time against the personal best's at the same checkpoint (negative: ahead).</summary>
	public long? LastSplitDelta()
	{
		int i = Current.Count - 1;
		if (i < 0 || Current[i] is not long now || PersonalBest is not { } pb || i >= pb.Splits.Count || pb.Splits[i] is not long then) return null;
		return now - then;
	}

	/// <summary>The best time of each sector across the session and the personal best (the "ideal lap" adds them up).</summary>
	public List<long?> BestSectors()
	{
		var all = Laps.Where(l => l.Valid).Select(l => l.Sectors()).ToList();
		if (PersonalBest != null) all.Add(PersonalBest.Sectors());
		int n = Circuit.Checkpoints.Count + 1;
		var best = new List<long?>();
		for (int i = 0; i < n; i++)
		{
			long? b = null;
			foreach (var s in all) if (i < s.Count && s[i] is long v && (b == null || v < b)) b = v;
			best.Add(b);
		}
		return best;
	}

	/// <summary>A lap time as 00'00"000: minutes, seconds, thousandths.</summary>
	public static string Clock(long ms)
	{
		ms = Math.Max(0, ms);
		return $"{ms / 60000:00}'{ms / 1000 % 60:00}\"{ms % 1000:000}";
	}

	/// <summary>A difference as +0"412 or -1"005 (seconds and thousandths; minutes when it's that big).</summary>
	public static string Delta(long ms)
	{
		string sign = ms < 0 ? "-" : "+";
		long a = Math.Abs(ms);
		return a >= 60000 ? sign + Clock(a) : $"{sign}{a / 1000}\"{a % 1000:000}";
	}
}
