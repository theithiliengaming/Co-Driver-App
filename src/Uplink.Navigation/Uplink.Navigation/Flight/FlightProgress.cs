using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>Gate and height checks for flight courses. Positions in km; sizes in meters.</summary>
public static class FlightGeometry
{
	/// <summary>
	/// When (0..1 along the move from <paramref name="a"/> to <paramref name="b"/>) the move goes through the gate, or
	/// null. The move between two readings is checked, not just the readings, so a fast ship can't skip a gate.
	/// </summary>
	public static double? Crossing(FlightGate gate, Vec3 a, Vec3 b, bool local)
	{
		return gate.Shape == GateShapes.Plane ? PlaneCrossing(gate, a, b, local) : SphereCrossing(gate.At, gate.RadiusM / 1000.0, a, b);
	}

	/// <summary>The first point of the move inside the ball (0 when it starts inside), or null if it never gets there.</summary>
	public static double? SphereCrossing(Vec3 c, double r, Vec3 a, Vec3 b)
	{
		Vec3 d = Vec.Sub(b, a);
		Vec3 f = Vec.Sub(a, c);
		double dd = Vec.Dot(d, d);
		double fr = Vec.Dot(f, f) - r * r;
		if (fr <= 0) return 0.0;
		if (dd < 1e-18) return null;
		double bq = 2 * Vec.Dot(f, d);
		double disc = bq * bq - 4 * dd * fr;
		if (disc < 0) return null;
		double t = (-bq - Math.Sqrt(disc)) / (2 * dd);
		return t is >= 0 and <= 1 ? t : null;
	}

	/// <summary>The gate's own axes: the way through (normal), across, and up.</summary>
	public static (Vec3 Normal, Vec3 Across, Vec3 Up) PlaneAxes(FlightGate gate, bool local)
	{
		Vec3 up = local ? Vec.Normalise(gate.At) : new Vec3(0, 0, 1);
		Vec3 east = Vec.Normalise(new Vec3(-up.Y, up.X, 0.0));
		if (Vec.Length(east) < 1e-9) east = new Vec3(1, 0, 0);
		Vec3 north = new Vec3(up.Y * east.Z - up.Z * east.Y, up.Z * east.X - up.X * east.Z, up.X * east.Y - up.Y * east.X);
		double h = gate.HeadingDeg * Math.PI / 180.0;
		Vec3 normal = Vec.Add(Vec.Scale(north, Math.Cos(h)), Vec.Scale(east, Math.Sin(h)));
		Vec3 across = Vec.Sub(Vec.Scale(east, Math.Cos(h)), Vec.Scale(north, Math.Sin(h)));
		return (normal, across, up);
	}

	public static double? PlaneCrossing(FlightGate gate, Vec3 a, Vec3 b, bool local)
	{
		var (n, across, up) = PlaneAxes(gate, local);
		double da = Vec.Dot(Vec.Sub(a, gate.At), n);
		double db = Vec.Dot(Vec.Sub(b, gate.At), n);
		bool forward = da < 0 && db >= 0;
		bool back = gate.EitherWay && da > 0 && db <= 0;
		if (!forward && !back) return null;
		double t = da / (da - db);
		Vec3 hit = Vec.Sub(Vec.Add(a, Vec.Scale(Vec.Sub(b, a), t)), gate.At);
		if (Math.Abs(Vec.Dot(hit, across)) * 1000 > gate.WidthM / 2 || Math.Abs(Vec.Dot(hit, up)) * 1000 > gate.HeightM / 2) return null;
		return t;
	}

	/// <summary>
	/// How far outside a height limit a position is, in meters (positive: outside; 0 or less: fine), or null when the
	/// position isn't over the limit's disk. Heights are distance from the body's middle, so "level" follows the curve.
	/// </summary>
	public static double? Outside(HeightLimit limit, Vec3 here)
	{
		double refR = Vec.Length(limit.At);
		double hereR = Vec.Length(here);
		if (refR <= 0 || hereR <= 0) return null;
		double cos = Math.Clamp(Vec.Dot(limit.At, here) / (refR * hereR), -1, 1);
		double along = Math.Acos(cos) * refR * 1000.0; // meters over the ground, at the limit's height
		if (along > limit.RadiusM) return null;
		double level = refR * 1000.0 + limit.OffsetM;
		double alt = hereR * 1000.0;
		return limit.Kind == LimitKinds.Floor ? level - alt : alt - level;
	}
}

/// <summary>One gate passed: when, which entry of the run, which lap.</summary>
public sealed record FlightPassLog(string GateId, string GateName, int Index, int Lap, DateTime Utc, long Ms);

/// <summary>A stretch outside a height limit that lasted longer than the grace time.</summary>
public sealed record FlightBreach(string LimitId, string LimitName, string Kind, int Lap, DateTime StartUtc, double Seconds, double WorstM);

/// <summary>
/// Follows a flight course through a run: the gates in order (laps written out; only the next gate in the order
/// counts, so passing a gate early or out of turn does nothing), lap times, and height limits (a breach is logged when
/// it lasts longer than the grace time; brief touches aren't). Used to check runs in the app; the server can use the
/// same rules for events.
/// </summary>
public sealed class FlightProgress
{
	private readonly FlightCourse _course;
	private readonly List<FlightCourse.Pass> _seq;
	private Vec3? _last;
	private DateTime _lastUtc;
	private DateTime? _startUtc;
	private readonly Dictionary<string, (DateTime Since, double Worst)> _out = new();
	// v2.0.5: boundaries - their triangles, time out of bounds, and for open walls the side allowed and the side you're on.
	private readonly Dictionary<string, List<BoundaryGeometry.Tri>> _tris = new();
	private readonly Dictionary<string, (DateTime Since, double Worst)> _outB = new();
	private readonly Dictionary<string, int> _allowed = new(), _side = new();

	public FlightProgress(FlightCourse course)
	{
		_course = course;
		_seq = course.Sequence();
	}

	public IReadOnlyList<FlightCourse.Pass> Sequence => _seq;
	public List<FlightPassLog> Passes { get; } = new();
	public List<FlightBreach> Breaches { get; } = new();
	/// <summary>Index in <see cref="Sequence"/> of the gate to pass next (= Count when finished).</summary>
	public int Next { get; private set; }
	public bool Finished => Next >= _seq.Count;
	public DateTime? StartUtc => _startUtc;
	public FlightCourse.Pass? NextPass => Finished ? null : _seq[Next];

	/// <summary>The lap being flown now (0 before the laps start or after them).</summary>
	public int Lap => Finished ? 0 : _seq[Next].Lap;

	public int LapCount => _course.Laps?.Count ?? 0;

	/// <summary>Live: the limits you're outside right now, with how far (m) and for how long (s).</summary>
	public IEnumerable<(HeightLimit Limit, double ByM, double Seconds)> OutsideNow(DateTime utc) =>
		_out.Select(kv => (_course.Limits.First(l => l.Id == kv.Key), kv.Value.Worst, (utc - kv.Value.Since).TotalSeconds));

	/// <summary>The last reading's distance out of each limit (for the HUD).</summary>
	public List<(HeightLimit Limit, double ByM)> Live { get; } = new();

	/// <summary>Live: the boundaries you're out of bounds of right now, with how far (m) and for how long (s).</summary>
	public IEnumerable<(FlightBoundary Boundary, double ByM, double Seconds)> OutOfBoundsNow(DateTime utc) =>
		_outB.Select(kv => (_course.Boundaries.First(b => b.Id == kv.Key), kv.Value.Worst, (utc - kv.Value.Since).TotalSeconds));

	/// <summary>The last reading's distance out of bounds of each boundary that applies there (negative: inside, that far from it).</summary>
	public List<(FlightBoundary Boundary, double ByM)> LiveBounds { get; } = new();

	/// <summary>Lap times in ms: lap k from the pass that started it to the pass that ended it.</summary>
	public List<long> LapTimes()
	{
		var times = new List<long>();
		DateTime? from = null;
		foreach (FlightPassLog p in Passes)
		{
			FlightCourse.Pass s = _seq[p.Index];
			if (s.StartsLaps) from = p.Utc;
			if (s.EndsLap && from is { } f)
			{
				times.Add((long)(p.Utc - f).TotalMilliseconds);
				from = p.Utc;
			}
		}
		return times;
	}

	/// <summary>Total seconds logged outside limits, per lap (0: outside a lap).</summary>
	public Dictionary<int, double> BreachSecondsByLap() =>
		Breaches.GroupBy(b => b.Lap).ToDictionary(g => g.Key, g => g.Sum(b => b.Seconds));

	public void Feed(Vec3 here, DateTime utc)
	{
		if (_last is { } a && utc > _lastUtc && !Finished)
		{
			// One reading can pass more than one gate when they're close: keep checking along the move.
			double from = 0;
			for (int guard = 0; guard < 8 && !Finished; guard++)
			{
				FlightCourse.Pass want = _seq[Next];
				FlightGate? gate = _course.Gate(want.GateId);
				if (gate == null) break;
				Vec3 start = Vec.Add(a, Vec.Scale(Vec.Sub(here, a), from));
				double? t = FlightGeometry.Crossing(gate, start, here, _course.IsLocal);
				if (t is not double tt) break;
				double whole = from + (1 - from) * tt;
				DateTime at = _lastUtc.AddTicks((long)((utc - _lastUtc).Ticks * whole));
				_startUtc ??= at;
				Passes.Add(new FlightPassLog(gate.Id, gate.Name, Next, want.Lap, at, (long)(at - _startUtc.Value).TotalMilliseconds));
				Next++;
				// Leave a sphere before the same gate could count again (the next gate is always another one).
				from = Math.Min(1, whole + 1e-6);
				if (from >= 1) break;
			}
		}
		Heights(here, utc);
		Bounds(here, utc);
		_last = here;
		_lastUtc = utc;
	}

	private void Heights(Vec3 here, DateTime utc)
	{
		Live.Clear();
		if (!_course.IsLocal) return;
		foreach (HeightLimit l in _course.Limits)
		{
			double? by = FlightGeometry.Outside(l, here);
			bool outside = by is > 0;
			if (by is double b) Live.Add((l, b));
			if (outside)
			{
				if (_out.TryGetValue(l.Id, out var o)) _out[l.Id] = (o.Since, Math.Max(o.Worst, by!.Value));
				else _out[l.Id] = (utc, by!.Value);
			}
			else if (_out.Remove(l.Id, out var ended))
			{
				Close(l, ended.Since, utc, ended.Worst);
			}
		}
	}

	private void Bounds(Vec3 here, DateTime utc)
	{
		LiveBounds.Clear();
		if (!_course.IsLocal) return;
		foreach (FlightBoundary b in _course.Boundaries)
		{
			if (!b.Usable) continue;
			if (!_tris.TryGetValue(b.Id, out var tris)) _tris[b.Id] = tris = BoundaryGeometry.Triangles(b);
			double? by;
			if (b.Shape == BoundaryShapes.Wall && !b.Closed)
			{
				// An open wall: don't go through it. The allowed side is the start gate's.
				if (!_allowed.ContainsKey(b.Id))
				{
					Vec3 start = _seq.Count > 0 && _course.Gate(_seq[0].GateId) is { } g ? g.At : here;
					_allowed[b.Id] = BoundaryGeometry.SideOf(tris, start);
				}
				if (!_side.TryGetValue(b.Id, out int side)) side = BoundaryGeometry.SideOf(tris, here);
				else if (_last is Vec3 a && BoundaryGeometry.Crosses(tris, a, here)) side = -side;
				_side[b.Id] = side;
				double dist = BoundaryGeometry.DistanceM(tris, here);
				by = _allowed[b.Id] == 0 || side == 0 ? null : side == _allowed[b.Id] ? -dist : dist;
			}
			else by = BoundaryGeometry.Outside(b, tris, here, 0);
			if (by is double v) LiveBounds.Add((b, v));
			if (by is > 0)
			{
				if (_outB.TryGetValue(b.Id, out var o)) _outB[b.Id] = (o.Since, Math.Max(o.Worst, by!.Value));
				else _outB[b.Id] = (utc, by!.Value);
			}
			else if (_outB.Remove(b.Id, out var ended)) CloseBound(b, ended.Since, utc, ended.Worst);
		}
	}

	private void CloseBound(FlightBoundary b, DateTime since, DateTime until, double worst)
	{
		double seconds = (until - since).TotalSeconds;
		if (seconds >= _course.GraceSeconds)
			Breaches.Add(new FlightBreach(b.Id, b.Name, b.Rule, Lap, since, seconds, worst));
	}

	private void Close(HeightLimit l, DateTime since, DateTime until, double worst)
	{
		double seconds = (until - since).TotalSeconds;
		if (seconds >= _course.GraceSeconds)
			Breaches.Add(new FlightBreach(l.Id, l.Name, l.Kind, Lap, since, seconds, worst));
	}

	/// <summary>At the end of a run: logs any breach still going on.</summary>
	public void End(DateTime utc)
	{
		foreach (var (id, o) in _out.ToList())
			if (_course.Limits.FirstOrDefault(x => x.Id == id) is { } l) Close(l, o.Since, utc, o.Worst);
		_out.Clear();
		foreach (var (id, o) in _outB.ToList())
			if (_course.Boundaries.FirstOrDefault(x => x.Id == id) is { } b) CloseBound(b, o.Since, utc, o.Worst);
		_outB.Clear();
	}
}
