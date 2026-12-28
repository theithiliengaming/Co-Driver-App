using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>A height at a place on the body, in metres above its base radius, or null where Uplink has no ground there.</summary>
public delegate double? GroundHeight(Vec3 localKm);

/// <summary>One sample of a height profile: how far along, the height there, and the ground under it (when known).</summary>
public readonly record struct ProfileSample(double AlongKm, double HeightM, double? GroundM, Vec3 At);

/// <summary>A height profile: its samples, total climb and descent, and the steepest grade (percent) between samples.</summary>
public sealed record HeightProfile(IReadOnlyList<ProfileSample> Samples, double ClimbM, double DescentM, double SteepestGradePct, double LengthKm);

/// <summary>One point of a road book: the leg to it, the distance from the start, the heading to the next point, and the turn there.</summary>
public readonly record struct RoadBookLeg(int Index, double LegKm, double TotalKm, double? HeadingDeg, double? TurnDeg, string TurnWords);

/// <summary>
/// v2.1 map tools (owner, 27 Dec 2026: "lets do all of them"): the working parts of the tools borrowed from onX, Gaia GPS,
/// CalTopo, Google Earth, ForeFlight, Strava and rally road-book apps. Everything works in a moon's or planet's own frame
/// (body-local kilometres, as routes, tracks and r_DisplayInfo use) on a sphere of the body's radius. No game data is
/// needed beyond what Uplink already has; terrain tools take a <see cref="GroundHeight"/> (Surveyor's captured ground).
/// </summary>
public static class MapTools
{
	// ─────────────────────────── measure (Google Earth's Ruler, onX Line and Area)

	/// <summary>Distance over the ground along points, in km (the curve of the body, not straight lines through it).</summary>
	public static double PathKm(IReadOnlyList<Vec3> points, double radiusKm)
	{
		double km = 0;
		for (int i = 1; i < points.Count; i++) km += SurfaceNavigation.Between(points[i - 1], points[i], radiusKm).SurfaceKm;
		return km;
	}

	/// <summary>
	/// The area inside a closed shape on the body, in km² (the line back to the first point is implied), with great-circle
	/// edges: the spherical excess of a fan of triangles from the first point, signed so a shape that bends in still adds up.
	/// Exact from a few metres to a whole hemisphere, poles and the date line included.
	/// </summary>
	public static double AreaKm2(IReadOnlyList<Vec3> points, double radiusKm)
	{
		if (points.Count < 3) return 0;
		Vec3 U(Vec3 p) { double l = Vec.Length(p); return l < 1e-12 ? p : new Vec3(p.X / l, p.Y / l, p.Z / l); }
		Vec3 a = U(points[0]);
		double excess = 0;
		for (int i = 1; i + 1 < points.Count; i++)
		{
			Vec3 b = U(points[i]), c = U(points[i + 1]);
			double triple = a.X * (b.Y * c.Z - b.Z * c.Y) - a.Y * (b.X * c.Z - b.Z * c.X) + a.Z * (b.X * c.Y - b.Y * c.X);
			double ab = a.X * b.X + a.Y * b.Y + a.Z * b.Z, bc = b.X * c.X + b.Y * c.Y + b.Z * c.Z, ca = c.X * a.X + c.Y * a.Y + c.Z * a.Z;
			excess += 2 * Math.Atan2(triple, 1 + ab + bc + ca);
		}
		return Math.Abs(excess) * radiusKm * radiusKm;
	}

	/// <summary>
	/// What Measure shows: from the start to the last point, over the curve of the moon or planet - the distance over the
	/// ground, the straight line through the body (for comparison), the heading to set off on from the start, and the heading
	/// you arrive on (on a sphere these differ over long distances); the whole clicked path; its last leg; and the height
	/// difference start to end.
	/// </summary>
	public sealed record Measurement(double PathKm, double FromStartKm, double ThroughKm, double StartHeadingDeg, double ArriveHeadingDeg,
		double LegKm, double LegHeadingDeg, double ClimbM, double? AreaKm2);

	/// <summary>Measures clicked points (at least two) on a body of the given radius; null with fewer.</summary>
	public static Measurement? Measure(IReadOnlyList<Vec3> points, double radiusKm)
	{
		if (points.Count < 2) return null;
		Vec3 start = points[0], end = points[^1];
		SurfaceFix whole = SurfaceNavigation.Between(start, end, radiusKm);
		double arrive = Vec.Normalise360(SurfaceNavigation.Between(end, start, radiusKm).HeadingDegrees + 180);
		var (legHeading, legKm) = BearingTo(points[^2], end, radiusKm);
		return new Measurement(PathKm(points, radiusKm), whole.SurfaceKm, whole.StraightKm, whole.HeadingDegrees, arrive,
			legKm, legHeading, whole.ClimbMetres, points.Count >= 3 ? AreaKm2(points, radiusKm) : null);
	}

	/// <summary>The radius points lie on (their mean distance from the body's middle): the body the clicks are on.</summary>
	public static double? RadiusOf(IEnumerable<Vec3> points)
	{
		var lengths = points.Select(Vec.Length).Where(l => l > 1).ToList();
		return lengths.Count == 0 ? null : lengths.Average();
	}

	/// <summary>A leg drawn as it really runs over the body: <paramref name="steps"/> + 1 points along the great circle.</summary>
	public static List<Vec3> Curve(Vec3 a, Vec3 b, double radiusKm, int steps = 24) =>
		Enumerable.Range(0, Math.Max(1, steps) + 1).Select(i => Along(a, b, (double)i / Math.Max(1, steps), radiusKm)).ToList();

	// ─────────────────────────── bearing and range rings (CalTopo)

	/// <summary>The bearing (0–360°, clockwise from the body's north) and distance over the ground from one point to another.</summary>
	public static (double BearingDeg, double Km) BearingTo(Vec3 from, Vec3 to, double radiusKm)
	{
		SurfaceFix f = SurfaceNavigation.Between(from, to, radiusKm);
		return (f.HeadingDegrees, f.SurfaceKm);
	}

	/// <summary>The point a distance away on a bearing, at the start's height (great-circle travel on the body).</summary>
	public static Vec3 Destination(Vec3 from, double bearingDeg, double km, double radiusKm)
	{
		Geographic g = Geodetic.ToGeographic(from, radiusKm);
		double lat = Rad(g.LatitudeDegrees), lon = Rad(g.LongitudeDegrees), brg = Rad(bearingDeg), d = km / radiusKm;
		double lat2 = Math.Asin(Math.Sin(lat) * Math.Cos(d) + Math.Cos(lat) * Math.Sin(d) * Math.Cos(brg));
		double lon2 = lon + Math.Atan2(Math.Sin(brg) * Math.Sin(d) * Math.Cos(lat), Math.Cos(d) - Math.Sin(lat) * Math.Sin(lat2));
		return Geodetic.ToLocal(new Geographic(Deg(lat2), Deg(lon2), g.HeightMetres), radiusKm);
	}

	/// <summary>A ring of points a distance from a centre (closed: the last point is the first again).</summary>
	public static List<Vec3> Ring(Vec3 centre, double km, double radiusKm, int segments = 72)
	{
		var ring = new List<Vec3>(segments + 1);
		for (int i = 0; i <= segments; i++) ring.Add(Destination(centre, 360.0 * i / segments, km, radiusKm));
		return ring;
	}

	// ─────────────────────────── elevation profile and cross-section (onX, Gaia, Strava, CalTopo)

	/// <summary>
	/// A height profile along points, sampled about every <paramref name="stepKm"/> along each leg. Heights come from the
	/// points themselves (logged in the game); <paramref name="ground"/>, when given, adds the ground under each sample and
	/// is used as the height where <paramref name="useGround"/> is set (a cross-section of the terrain).
	/// </summary>
	public static HeightProfile Profile(IReadOnlyList<Vec3> points, double radiusKm, GroundHeight? ground = null, bool useGround = false, double stepKm = 0.05)
	{
		var samples = new List<ProfileSample>();
		double along = 0;
		for (int i = 0; i < points.Count; i++)
		{
			if (i == 0) { samples.Add(Sample(points[0], 0)); continue; }
			Vec3 a = points[i - 1], b = points[i];
			double legKm = SurfaceNavigation.Between(a, b, radiusKm).SurfaceKm;
			int steps = Math.Max(1, (int)Math.Ceiling(legKm / Math.Max(0.001, stepKm)));
			for (int s = 1; s <= steps; s++) samples.Add(Sample(Along(a, b, (double)s / steps, radiusKm), along + legKm * s / steps));
			along += legKm;
		}
		double climb = 0, descent = 0, steepest = 0;
		for (int i = 1; i < samples.Count; i++)
		{
			double dh = samples[i].HeightM - samples[i - 1].HeightM, dx = (samples[i].AlongKm - samples[i - 1].AlongKm) * 1000;
			if (dh > 0) climb += dh; else descent -= dh;
			if (dx > 0.5) steepest = Math.Max(steepest, Math.Abs(dh) / dx * 100);
		}
		return new HeightProfile(samples, climb, descent, steepest, along);

		ProfileSample Sample(Vec3 at, double km)
		{
			double? g = ground?.Invoke(at);
			double h = useGround && g is { } gh ? gh : (Vec.Length(at) - radiusKm) * 1000;
			return new ProfileSample(km, h, g, at);
		}
	}

	/// <summary>A point a fraction of the way from a to b over the ground (heights blend straight between them).</summary>
	public static Vec3 Along(Vec3 a, Vec3 b, double t, double radiusKm)
	{
		double la = Vec.Length(a), lb = Vec.Length(b);
		if (la < 1e-9 || lb < 1e-9) return new Vec3(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);
		Vec3 ua = new(a.X / la, a.Y / la, a.Z / la), ub = new(b.X / lb, b.Y / lb, b.Z / lb);
		double dot = Math.Clamp(ua.X * ub.X + ua.Y * ub.Y + ua.Z * ub.Z, -1, 1), angle = Math.Acos(dot);
		Vec3 u;
		if (angle < 1e-9) u = ua;
		else
		{
			double s = Math.Sin(angle), wa = Math.Sin((1 - t) * angle) / s, wb = Math.Sin(t * angle) / s;
			u = new Vec3(ua.X * wa + ub.X * wb, ua.Y * wa + ub.Y * wb, ua.Z * wa + ub.Z * wb);
		}
		double r = la + (lb - la) * t;
		return new Vec3(u.X * r, u.Y * r, u.Z * r);
	}

	// ─────────────────────────── line of sight and viewshed (CalTopo)

	/// <summary>
	/// Whether a point can be seen from another over the ground: the straight sight line, sampled about every
	/// <paramref name="stepKm"/>, must stay above the terrain. <paramref name="eyeM"/> lifts the viewer (a marshal's camera).
	/// Where Uplink has no ground, it counts as clear.
	/// </summary>
	public static bool CanSee(Vec3 from, Vec3 to, double radiusKm, GroundHeight ground, double eyeM = 2, double targetM = 1, double stepKm = 0.02)
	{
		Vec3 eye = Lift(from, eyeM / 1000), target = Lift(to, targetM / 1000);
		double km = Vec.Distance(eye, target);
		int steps = Math.Max(2, (int)(km / stepKm));
		for (int s = 1; s < steps; s++)
		{
			double t = (double)s / steps;
			Vec3 p = new(eye.X + (target.X - eye.X) * t, eye.Y + (target.Y - eye.Y) * t, eye.Z + (target.Z - eye.Z) * t);
			if (ground(p) is { } g && (Vec.Length(p) - radiusKm) * 1000 < g) return false;
		}
		return true;
	}

	/// <summary>Of the given places, the ones that can be seen from a point (a viewshed over a grid or a route's points).</summary>
	public static List<int> Visible(Vec3 from, IReadOnlyList<Vec3> places, double radiusKm, GroundHeight ground, double eyeM = 2) =>
		Enumerable.Range(0, places.Count).Where(i => CanSee(from, places[i], radiusKm, ground, eyeM)).ToList();

	private static Vec3 Lift(Vec3 p, double km)
	{
		double l = Vec.Length(p);
		return l < 1e-9 ? p : new Vec3(p.X * (l + km) / l, p.Y * (l + km) / l, p.Z * (l + km) / l);
	}

	// ─────────────────────────── slope shading and sun angle (onX, CalTopo, Google Earth)

	/// <summary>Slope in degrees between two ground heights a distance apart.</summary>
	public static double SlopeDeg(double heightA, double heightB, double apartM) => apartM <= 0 ? 0 : Deg(Math.Atan(Math.Abs(heightB - heightA) / apartM));

	/// <summary>Slope shading as onX and CalTopo draw it: green to 15°, yellow to 25°, orange to 35°, red beyond.</summary>
	public static string SlopeColour(double degrees) => degrees switch
	{
		< 15 => "#5FE0A0",
		< 25 => "#FFE55F",
		< 35 => "#FD904C",
		_ => "#FF5F6D"
	};

	/// <summary>
	/// How brightly the sun lights a slope (0 dark to 1 full), for the 3D view's sun slider: the ground's normal in the
	/// body's east-north-up terms, and the sun's direction (azimuth from north, elevation above the horizon).
	/// </summary>
	public static double Sunlight(double normalEast, double normalNorth, double normalUp, double sunAzimuthDeg, double sunElevationDeg)
	{
		double az = Rad(sunAzimuthDeg), el = Rad(sunElevationDeg);
		double sx = Math.Cos(el) * Math.Sin(az), sy = Math.Cos(el) * Math.Cos(az), sz = Math.Sin(el);
		double n = Math.Sqrt(normalEast * normalEast + normalNorth * normalNorth + normalUp * normalUp);
		return n <= 0 ? 0 : Math.Max(0, (normalEast * sx + normalNorth * sy + normalUp * sz) / n);
	}

	// ─────────────────────────── road book (rally navigation apps)

	/// <summary>
	/// The road book of a route: for each point the leg from the last one, the distance from the start, the heading on to
	/// the next point and the turn at this one (degrees right +, left −), in words a co-driver would call.
	/// </summary>
	public static List<RoadBookLeg> RoadBook(IReadOnlyList<Vec3> points, double radiusKm)
	{
		var legs = new List<RoadBookLeg>(points.Count);
		double total = 0;
		double? inHeading = null;
		for (int i = 0; i < points.Count; i++)
		{
			double leg = i == 0 ? 0 : SurfaceNavigation.Between(points[i - 1], points[i], radiusKm).SurfaceKm;
			total += leg;
			double? outHeading = i + 1 < points.Count ? SurfaceNavigation.Between(points[i], points[i + 1], radiusKm).HeadingDegrees : null;
			double? turn = inHeading is { } a && outHeading is { } b ? Signed(b - a) : null;
			legs.Add(new RoadBookLeg(i, leg, total, outHeading, turn, TurnWords(turn)));
			if (i + 1 < points.Count) inHeading = SurfaceNavigation.Between(points[i], points[i + 1], radiusKm).HeadingDegrees;
		}
		return legs;
	}

	/// <summary>A turn in a co-driver's words: "straight", "slight right", "right", "sharp right", "hairpin right".</summary>
	public static string TurnWords(double? turnDeg)
	{
		if (turnDeg is not { } t) return "";
		double a = Math.Abs(t);
		string side = t > 0 ? "right" : "left";
		return a switch
		{
			< 10 => "straight",
			< 35 => "slight " + side,
			< 80 => side,
			< 135 => "sharp " + side,
			_ => "hairpin " + side
		};
	}

	// ─────────────────────────── simplify, snap, heatmap (Gaia, Strava)

	/// <summary>
	/// Thins a recorded line to the points that keep its shape within <paramref name="toleranceM"/> (Douglas–Peucker),
	/// always keeping the first and last and any index in <paramref name="keep"/>. Returns the indexes kept, in order.
	/// </summary>
	public static List<int> Simplify(IReadOnlyList<Vec3> points, double toleranceM, ISet<int>? keep = null)
	{
		if (points.Count <= 2) return Enumerable.Range(0, points.Count).ToList();
		var kept = new bool[points.Count];
		kept[0] = kept[^1] = true;
		if (keep != null) foreach (int k in keep) if (k >= 0 && k < points.Count) kept[k] = true;
		var stack = new Stack<(int, int)>();
		// Split at every kept index first, so they're always corners.
		int last = 0;
		for (int i = 1; i < points.Count; i++) if (kept[i]) { stack.Push((last, i)); last = i; }
		double tolKm = toleranceM / 1000;
		while (stack.Count > 0)
		{
			var (a, b) = stack.Pop();
			if (b - a < 2) continue;
			int far = -1;
			double farKm = tolKm;
			for (int i = a + 1; i < b; i++)
			{
				double d = DistanceToSegment(points[i], points[a], points[b]);
				if (d > farKm) { farKm = d; far = i; }
			}
			if (far < 0) continue;
			kept[far] = true;
			stack.Push((a, far));
			stack.Push((far, b));
		}
		return Enumerable.Range(0, points.Count).Where(i => kept[i]).ToList();
	}

	/// <summary>
	/// The nearest place on any of the given lines (driven runs, ghosts) within <paramref name="withinM"/>, or null: where a
	/// new point snaps to while drawing.
	/// </summary>
	public static Vec3? Snap(Vec3 at, IEnumerable<IReadOnlyList<Vec3>> lines, double withinM)
	{
		Vec3? best = null;
		double bestKm = withinM / 1000;
		foreach (var line in lines)
			for (int i = 1; i < line.Count; i++)
			{
				Vec3 p = ClosestOnSegment(at, line[i - 1], line[i]);
				double d = Vec.Distance(at, p);
				if (d <= bestKm) { bestKm = d; best = p; }
			}
		return best;
	}

	/// <summary>
	/// A heatmap of driven lines: how many runs passed through each cell of a grid <paramref name="cellM"/> wide (a run counts
	/// once per cell). Keys are whole cell numbers in the body's frame.
	/// </summary>
	public static Dictionary<(long, long, long), int> Heatmap(IEnumerable<IReadOnlyList<Vec3>> runs, double cellM)
	{
		var cells = new Dictionary<(long, long, long), int>();
		double cellKm = cellM / 1000;
		foreach (var run in runs)
		{
			var seen = new HashSet<(long, long, long)>();
			foreach (Vec3 p in run) seen.Add(((long)Math.Floor(p.X / cellKm), (long)Math.Floor(p.Y / cellKm), (long)Math.Floor(p.Z / cellKm)));
			foreach (var c in seen) cells[c] = cells.TryGetValue(c, out int n) ? n + 1 : 1;
		}
		return cells;
	}

	// ─────────────────────────── segments and leaderboards (Strava)

	/// <summary>
	/// The time a run took over a segment: from passing within <paramref name="gateM"/> of its start to the next pass within
	/// it of its end. Null when the run didn't do both, in that order. Times are the run's own seconds.
	/// </summary>
	public static double? SegmentSeconds(IReadOnlyList<(double Seconds, Vec3 At)> run, Vec3 start, Vec3 end, double gateM = 50)
	{
		double gateKm = gateM / 1000;
		double? from = null;
		foreach (var (t, p) in run)
		{
			if (Vec.Distance(p, start) <= gateKm) from = t; // the last pass through the start before reaching the end
			else if (from != null && Vec.Distance(p, end) <= gateKm) return t - from.Value;
		}
		return null;
	}

	// ─────────────────────────── coordinates and share codes (onX, Gaia)

	/// <summary>Body-local kilometres, as r_DisplayInfo and routes use.</summary>
	public static string LocalWords(Vec3 p) => string.Create(CultureInfo.InvariantCulture, $"{p.X:0.000}, {p.Y:0.000}, {p.Z:0.000} km");

	/// <summary>Latitude, longitude and height above the body's radius.</summary>
	public static string LatLonWords(Vec3 p, double radiusKm)
	{
		Geographic g = Geodetic.ToGeographic(p, radiusKm);
		return string.Create(CultureInfo.InvariantCulture, $"{Math.Abs(g.LatitudeDegrees):0.00000}° {(g.LatitudeDegrees >= 0 ? "N" : "S")}, {Math.Abs(g.LongitudeDegrees):0.00000}° {(g.LongitudeDegrees >= 0 ? "E" : "W")}, {g.HeightMetres:0} m");
	}

	/// <summary>
	/// A short code to share a spot ("send me that cave"): uplink:&lt;body&gt;/&lt;lat&gt;/&lt;lon&gt;/&lt;height m&gt;, readable by
	/// <see cref="ParseShareCode"/> on any radius (it carries latitude and longitude, not raw kilometres).
	/// </summary>
	public static string ShareCode(string body, Vec3 p, double radiusKm)
	{
		Geographic g = Geodetic.ToGeographic(p, radiusKm);
		string b = new string(body.Trim().ToLowerInvariant().Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray());
		return string.Create(CultureInfo.InvariantCulture, $"uplink:{b}/{g.LatitudeDegrees:0.00000}/{g.LongitudeDegrees:0.00000}/{g.HeightMetres:0}");
	}

	/// <summary>Reads a share code: its body and the spot on a body of the given radius; null when it isn't one.</summary>
	public static (string Body, Vec3 At)? ParseShareCode(string? code, double radiusKm)
	{
		if (string.IsNullOrWhiteSpace(code) || !code.Trim().StartsWith("uplink:", StringComparison.OrdinalIgnoreCase)) return null;
		string[] parts = code.Trim()[7..].Split('/');
		if (parts.Length != 4 || parts[0].Length == 0) return null;
		var inv = CultureInfo.InvariantCulture;
		if (!double.TryParse(parts[1], NumberStyles.Float, inv, out double lat) || !double.TryParse(parts[2], NumberStyles.Float, inv, out double lon)
			|| !double.TryParse(parts[3], NumberStyles.Float, inv, out double h) || Math.Abs(lat) > 90 || Math.Abs(lon) > 180) return null;
		return (parts[0], Geodetic.ToLocal(new Geographic(lat, lon, h), radiusKm));
	}

	// ─────────────────────────── shared geometry

	private static double DistanceToSegment(Vec3 p, Vec3 a, Vec3 b) => Vec.Distance(p, ClosestOnSegment(p, a, b));

	private static Vec3 ClosestOnSegment(Vec3 p, Vec3 a, Vec3 b)
	{
		double dx = b.X - a.X, dy = b.Y - a.Y, dz = b.Z - a.Z, len2 = dx * dx + dy * dy + dz * dz;
		if (len2 < 1e-18) return a;
		double t = Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy + (p.Z - a.Z) * dz) / len2, 0, 1);
		return new Vec3(a.X + dx * t, a.Y + dy * t, a.Z + dz * t);
	}

	/// <summary>A heading change folded into −180…180 (positive: to the right).</summary>
	public static double Signed(double deg)
	{
		double d = (deg % 360 + 540) % 360 - 180;
		return d;
	}

	private static double Rad(double deg) => deg * Math.PI / 180;
	private static double Deg(double rad) => rad * 180 / Math.PI;
}
