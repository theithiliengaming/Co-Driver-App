using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>v2.0.5: shapes of boundary.</summary>
public static class BoundaryShapes
{
	/// <summary>A standing surface through flown marks.</summary>
	public const string Wall = "wall";
	/// <summary>Flown marks pulled to one level: a flat outline at a height ("net").</summary>
	public const string Net = "net";
}

/// <summary>v2.0.5: ways a wall is made from its marks.</summary>
public static class WallMethods
{
	/// <summary>Marks anywhere (low, middle, high): the surface is fitted through all of them.</summary>
	public const string Points = "points";
	/// <summary>Marks on the top edge and the bottom edge (others bend the middle).</summary>
	public const string Edges = "edges";
	/// <summary>Marks along the base, standing <see cref="FlightBoundary.HeightM"/> tall (others bend it).</summary>
	public const string Line = "line";
}

/// <summary>v2.0.5: what a boundary asks of the racer.</summary>
public static class BoundaryRules
{
	public const string KeepOut = "keep-out";
	public const string KeepIn = "keep-in";
	public const string StayAbove = "stay-above";
	public const string StayBelow = "stay-below";

	public static string Words(string rule) => rule switch
	{
		KeepIn => "Keep In",
		StayAbove => "Stay Above",
		StayBelow => "Stay Below",
		_ => "Keep Out"
	};

	/// <summary>The rules a shape can have: walls keep you in or out; nets also above or below.</summary>
	public static string[] For(string shape) => shape == BoundaryShapes.Net
		? new[] { StayAbove, StayBelow, KeepIn, KeepOut }
		: new[] { KeepOut, KeepIn };
}

/// <summary>Where a wall's mark sits on it.</summary>
public static class MarkEdges
{
	public const string Top = "top";
	public const string Bottom = "bottom";
	/// <summary>A control point in between (or any mark, for fitted walls and nets).</summary>
	public const string Middle = "";
}

/// <summary>A flown mark of a boundary (km, in the course's frame).</summary>
public sealed class BoundaryMark
{
	public double X { get; set; }
	public double Y { get; set; }
	public double Z { get; set; }
	public string Edge { get; set; } = MarkEdges.Middle;
	public Vec3 At => new(X, Y, Z);
}

/// <summary>
/// v2.0.5: a 3D boundary of a flight course: a wall standing through flown marks, or a net (the marks' outline pulled
/// to one level). Each has its own rule; time out of bounds is logged like ceilings and floors.
/// </summary>
public sealed class FlightBoundary
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string Shape { get; set; } = BoundaryShapes.Wall;
	public string Method { get; set; } = WallMethods.Points;
	public string Rule { get; set; } = BoundaryRules.KeepOut;
	public List<BoundaryMark> Marks { get; set; } = new();
	/// <summary>Line walls: how tall the wall stands above its base marks, metres.</summary>
	public double HeightM { get; set; } = 100;
	/// <summary>A wall whose ends meet: it closes a zone (Keep In: stay inside; Keep Out: stay out).</summary>
	public bool Closed { get; set; }
	/// <summary>Nets: the level, as distance from the body's middle (km). 0: the marks' average.</summary>
	public double LevelKm { get; set; }

	public bool Usable => Shape == BoundaryShapes.Net ? Marks.Count >= 3 : Method == WallMethods.Line ? Marks.Count >= 2 : Marks.Count >= 3;

	/// <summary>The net's level (km from the body's middle).</summary>
	public double Level => LevelKm > 0 ? LevelKm : Marks.Count == 0 ? 0 : Marks.Average(m => Vec.Length(m.At));
}

/// <summary>
/// v2.0.5: boundaries as triangles (km, the course's frame) to draw and to check against, and whether a position is
/// out of bounds. All on a moon or planet: "up" is away from its middle, heights follow the curve.
/// </summary>
public static class BoundaryGeometry
{
	public readonly record struct Tri(Vec3 A, Vec3 B, Vec3 C);

	/// <summary>A local flat frame at the boundary's middle: (east, north) metres for "where", and height above the middle's level.</summary>
	private readonly record struct Flat(Vec3 Mid, Vec3 Up, Vec3 East, Vec3 North, double R)
	{
		public static Flat At(IEnumerable<Vec3> pts)
		{
			var list = pts.ToList();
			Vec3 mid = new(list.Average(p => p.X), list.Average(p => p.Y), list.Average(p => p.Z));
			Vec3 up = Vec.Normalise(mid);
			Vec3 east = Vec.Normalise(new Vec3(-up.Y, up.X, 0));
			if (Vec.Length(east) < 1e-9) east = new Vec3(1, 0, 0);
			Vec3 north = new(up.Y * east.Z - up.Z * east.Y, up.Z * east.X - up.X * east.Z, up.X * east.Y - up.Y * east.X);
			return new Flat(mid, up, east, north, Vec.Length(mid));
		}
		/// <summary>Where over the ground (m east, m north, along the curve) and height above the middle's level (m).</summary>
		public (double E, double N, double H) Of(Vec3 p)
		{
			double r = Vec.Length(p);
			Vec3 d = Vec.Scale(p, R / r);
			Vec3 off = Vec.Sub(d, Mid);
			return (Vec.Dot(off, East) * 1000, Vec.Dot(off, North) * 1000, (r - R) * 1000);
		}
		public Vec3 Back(double e, double n, double h)
		{
			Vec3 d = Vec.Add(Mid, Vec.Add(Vec.Scale(East, e / 1000), Vec.Scale(North, n / 1000)));
			return Vec.Scale(Vec.Normalise(d), R + h / 1000);
		}
	}

	private static Vec3 Raise(Vec3 p, double metres) => Vec.Scale(p, (Vec.Length(p) + metres / 1000) / Vec.Length(p));

	/// <summary>The boundary's surface as triangles (km). Empty when it hasn't enough marks yet.</summary>
	public static List<Tri> Triangles(FlightBoundary b)
	{
		var tris = new List<Tri>();
		if (!b.Usable) return tris;
		var marks = b.Marks.Select(m => m.At).ToList();
		if (b.Shape == BoundaryShapes.Net)
		{
			double level = b.Level;
			var flat = Flat.At(marks);
			var outline = marks.Select(p => flat.Of(p)).Select(t => (t.E, t.N)).ToList();
			foreach (var (i, j, k) in EarClip(outline))
				tris.Add(new Tri(OnLevel(marks[i], level), OnLevel(marks[j], level), OnLevel(marks[k], level)));
			return tris;
		}
		if (b.Method == WallMethods.Line)
		{
			var path = b.Closed ? marks.Append(marks[0]).ToList() : marks;
			for (int i = 1; i < path.Count; i++)
			{
				Vec3 a = path[i - 1], c = path[i], at = Raise(a, b.HeightM), ct = Raise(c, b.HeightM);
				tris.Add(new Tri(a, c, ct));
				tris.Add(new Tri(a, ct, at));
			}
			return tris;
		}
		// Fitted walls (and edge walls): each mark gets "along the wall" and "height"; the surface is the
		// triangulation of those, through the marks themselves.
		var f = Flat.At(marks);
		var where = marks.Select(p => f.Of(p)).ToList();
		List<(double E, double N)> path2;
		if (b.Method == WallMethods.Edges && b.Marks.Count(m => m.Edge == MarkEdges.Bottom) >= 2)
			path2 = b.Marks.Select((m, i) => (m, i)).Where(x => x.m.Edge == MarkEdges.Bottom).Select(x => (where[x.i].E, where[x.i].N)).ToList();
		else
			path2 = Chain(where.Select(w => (w.E, w.N)).ToList());
		if (b.Closed && path2.Count > 2) path2.Add(path2[0]);
		double total = Length(path2);
		var uv = where.Select(w => (S: Along(path2, w.E, w.N), w.H)).ToList();
		// Scale height to "along" so the triangulation isn't skewed by a long, low wall.
		double hs = Math.Max(1, uv.Max(p => p.H) - uv.Min(p => p.H)), ss = Math.Max(1, total);
		var pts = uv.Select(p => (p.S / ss, p.H / hs)).ToList();
		foreach (var (i, j, k) in Delaunay(pts))
			tris.Add(new Tri(marks[i], marks[j], marks[k]));
		return tris;
	}

	private static Vec3 OnLevel(Vec3 p, double levelKm) => Vec.Scale(Vec.Normalise(p), levelKm);

	/// <summary>
	/// How far out of bounds a position is (metres, positive: out), or null when the boundary doesn't apply there.
	/// <paramref name="side"/> is for open walls: which side is allowed (+1 or -1, from <see cref="SideOf"/>).
	/// </summary>
	public static double? Outside(FlightBoundary b, IReadOnlyList<Tri> tris, Vec3 here, int side)
	{
		if (tris.Count == 0) return null;
		var marks = b.Marks.Select(m => m.At).ToList();
		var f = Flat.At(marks);
		var (e, n, h) = f.Of(here);
		if (b.Shape == BoundaryShapes.Net)
		{
			var outline = marks.Select(p => f.Of(p)).Select(t => (t.E, t.N)).ToList();
			bool inside = Inside(outline, e, n);
			double edge = EdgeDistance(outline, e, n);
			double levelM = (b.Level - f.R) * 1000;
			return b.Rule switch
			{
				BoundaryRules.StayAbove => inside ? levelM - h : null,
				BoundaryRules.StayBelow => inside ? h - levelM : null,
				BoundaryRules.KeepIn => inside ? -edge : edge,
				_ => inside ? edge : -edge
			};
		}
		var (dist, sign) = Nearest(tris, here);
		if (b.Closed)
		{
			var loop = b.Method == WallMethods.Line ? marks.Select(p => f.Of(p)).Select(t => (t.E, t.N)).ToList()
				: Chain(marks.Select(p => f.Of(p)).Select(t => (t.E, t.N)).ToList());
			bool inside = Inside(loop, e, n);
			if (b.Rule == BoundaryRules.KeepIn) return inside ? -dist : dist;
			// Keep Out of a zone: only within the wall's heights.
			double lo = tris.SelectMany(t => new[] { t.A, t.B, t.C }).Min(p => f.Of(p).H), hi = tris.SelectMany(t => new[] { t.A, t.B, t.C }).Max(p => f.Of(p).H);
			return inside && h >= lo && h <= hi ? dist : -dist;
		}
		return side == 0 ? null : sign == side ? -dist : dist;
	}

	/// <summary>How far a point is from the surface, metres.</summary>
	public static double DistanceM(IReadOnlyList<Tri> tris, Vec3 p) => tris.Count == 0 ? double.MaxValue : Nearest(tris, p).Metres;

	/// <summary>Which side of a wall a point is on (+1 / -1), by the nearest triangle's face; 0 when it's on it.</summary>
	public static int SideOf(IReadOnlyList<Tri> tris, Vec3 p) => tris.Count == 0 ? 0 : Nearest(tris, p).Sign;

	/// <summary>True when a move from a to b goes through the surface.</summary>
	public static bool Crosses(IReadOnlyList<Tri> tris, Vec3 a, Vec3 b)
	{
		foreach (Tri t in tris)
			if (SegmentHits(t, a, b)) return true;
		return false;
	}

	private static (double Metres, int Sign) Nearest(IReadOnlyList<Tri> tris, Vec3 p)
	{
		double best = double.MaxValue;
		int sign = 0;
		foreach (Tri t in tris)
		{
			Vec3 q = ClosestOnTri(t, p);
			double d = Vec.Length(Vec.Sub(p, q));
			if (d >= best) continue;
			best = d;
			Vec3 nrm = Cross(Vec.Sub(t.B, t.A), Vec.Sub(t.C, t.A));
			double s = Vec.Dot(nrm, Vec.Sub(p, q));
			// On an edge the offset isn't along the face: use the side of the face's plane.
			if (Math.Abs(s) < 1e-15) s = Vec.Dot(nrm, Vec.Sub(p, t.A));
			sign = s > 0 ? 1 : s < 0 ? -1 : 0;
		}
		return (best * 1000, sign);
	}

	private static Vec3 Cross(Vec3 a, Vec3 b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

	private static bool SegmentHits(Tri t, Vec3 a, Vec3 b)
	{
		Vec3 dir = Vec.Sub(b, a), e1 = Vec.Sub(t.B, t.A), e2 = Vec.Sub(t.C, t.A);
		Vec3 pv = Cross(dir, e2);
		double det = Vec.Dot(e1, pv);
		if (Math.Abs(det) < 1e-18) return false;
		Vec3 tv = Vec.Sub(a, t.A);
		double u = Vec.Dot(tv, pv) / det;
		if (u < 0 || u > 1) return false;
		Vec3 qv = Cross(tv, e1);
		double v = Vec.Dot(dir, qv) / det;
		if (v < 0 || u + v > 1) return false;
		double s = Vec.Dot(e2, qv) / det;
		return s >= 0 && s <= 1;
	}

	private static Vec3 ClosestOnTri(Tri t, Vec3 p)
	{
		Vec3 a = t.A, b = t.B, c = t.C;
		Vec3 ab = Vec.Sub(b, a), ac = Vec.Sub(c, a), ap = Vec.Sub(p, a);
		double d1 = Vec.Dot(ab, ap), d2 = Vec.Dot(ac, ap);
		if (d1 <= 0 && d2 <= 0) return a;
		Vec3 bp = Vec.Sub(p, b);
		double d3 = Vec.Dot(ab, bp), d4 = Vec.Dot(ac, bp);
		if (d3 >= 0 && d4 <= d3) return b;
		double vc = d1 * d4 - d3 * d2;
		if (vc <= 0 && d1 >= 0 && d3 <= 0) return Vec.Add(a, Vec.Scale(ab, d1 / (d1 - d3)));
		Vec3 cp = Vec.Sub(p, c);
		double d5 = Vec.Dot(ab, cp), d6 = Vec.Dot(ac, cp);
		if (d6 >= 0 && d5 <= d6) return c;
		double vb = d5 * d2 - d1 * d6;
		if (vb <= 0 && d2 >= 0 && d6 <= 0) return Vec.Add(a, Vec.Scale(ac, d2 / (d2 - d6)));
		double va = d3 * d6 - d5 * d4;
		if (va <= 0 && d4 - d3 >= 0 && d5 - d6 >= 0) return Vec.Add(b, Vec.Scale(Vec.Sub(c, b), (d4 - d3) / (d4 - d3 + (d5 - d6))));
		double den = 1 / (va + vb + vc);
		return Vec.Add(a, Vec.Add(Vec.Scale(ab, vb * den), Vec.Scale(ac, vc * den)));
	}

	/// <summary>Points put in order along the wall: from one end, always to the nearest one left.</summary>
	private static List<(double E, double N)> Chain(List<(double E, double N)> pts)
	{
		if (pts.Count < 3) return pts.ToList();
		// Start at an end: the point farthest from the others' middle along the main direction.
		double me = pts.Average(p => p.E), mn = pts.Average(p => p.N);
		double sxx = pts.Sum(p => (p.E - me) * (p.E - me)), syy = pts.Sum(p => (p.N - mn) * (p.N - mn)), sxy = pts.Sum(p => (p.E - me) * (p.N - mn));
		double ang = 0.5 * Math.Atan2(2 * sxy, sxx - syy);
		var (ux, uy) = (Math.Cos(ang), Math.Sin(ang));
		var left = pts.ToList();
		var at = left.OrderBy(p => (p.E - me) * ux + (p.N - mn) * uy).First();
		var chain = new List<(double E, double N)>();
		while (left.Count > 0)
		{
			left.Remove(at);
			// Marks at the same spot (low and high) are one place along the wall.
			if (chain.Count == 0 || Math.Abs(chain[^1].E - at.E) + Math.Abs(chain[^1].N - at.N) > 0.5) chain.Add(at);
			if (left.Count == 0) break;
			var from = at;
			at = left.OrderBy(p => (p.E - from.E) * (p.E - from.E) + (p.N - from.N) * (p.N - from.N)).First();
		}
		return chain;
	}

	private static double Length(List<(double E, double N)> path)
	{
		double s = 0;
		for (int i = 1; i < path.Count; i++) s += Math.Sqrt(Math.Pow(path[i].E - path[i - 1].E, 2) + Math.Pow(path[i].N - path[i - 1].N, 2));
		return s;
	}

	/// <summary>How far along a path (m) a point's nearest spot on it is.</summary>
	private static double Along(List<(double E, double N)> path, double e, double n)
	{
		if (path.Count == 1) return 0;
		double best = double.MaxValue, at = 0, run = 0;
		for (int i = 1; i < path.Count; i++)
		{
			var (ax, ay) = path[i - 1];
			var (bx, by) = path[i];
			double dx = bx - ax, dy = by - ay, len2 = dx * dx + dy * dy, len = Math.Sqrt(len2);
			double t = len2 <= 0 ? 0 : Math.Clamp(((e - ax) * dx + (n - ay) * dy) / len2, 0, 1);
			double px = ax + t * dx - e, py = ay + t * dy - n, d = px * px + py * py;
			if (d < best) { best = d; at = run + t * len; }
			run += len;
		}
		return at;
	}

	private static bool Inside(List<(double E, double N)> poly, double x, double y)
	{
		bool inside = false;
		for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
			if ((poly[i].N > y) != (poly[j].N > y) && x < (poly[j].E - poly[i].E) * (y - poly[i].N) / (poly[j].N - poly[i].N) + poly[i].E)
				inside = !inside;
		return inside;
	}

	private static double EdgeDistance(List<(double E, double N)> poly, double x, double y)
	{
		double best = double.MaxValue;
		for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
		{
			var (ax, ay) = poly[j];
			var (bx, by) = poly[i];
			double dx = bx - ax, dy = by - ay, len2 = dx * dx + dy * dy;
			double t = len2 <= 0 ? 0 : Math.Clamp(((x - ax) * dx + (y - ay) * dy) / len2, 0, 1);
			best = Math.Min(best, Math.Sqrt(Math.Pow(ax + t * dx - x, 2) + Math.Pow(ay + t * dy - y, 2)));
		}
		return best;
	}

	/// <summary>Triangles filling an outline (in mark order; it may bend in), by cutting off its corners.</summary>
	internal static List<(int, int, int)> EarClip(List<(double E, double N)> poly)
	{
		var result = new List<(int, int, int)>();
		var idx = Enumerable.Range(0, poly.Count).ToList();
		double area = 0;
		for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++) area += poly[j].E * poly[i].N - poly[i].E * poly[j].N;
		if (area < 0) idx.Reverse();
		int guard = 0;
		while (idx.Count > 3 && guard++ < 10000)
		{
			bool cut = false;
			for (int k = 0; k < idx.Count; k++)
			{
				int a = idx[(k + idx.Count - 1) % idx.Count], b = idx[k], c = idx[(k + 1) % idx.Count];
				double cross = (poly[b].E - poly[a].E) * (poly[c].N - poly[a].N) - (poly[b].N - poly[a].N) * (poly[c].E - poly[a].E);
				if (cross <= 0) continue;
				bool any = false;
				foreach (int o in idx)
				{
					if (o == a || o == b || o == c) continue;
					if (InTri(poly[o], poly[a], poly[b], poly[c])) { any = true; break; }
				}
				if (any) continue;
				result.Add((a, b, c));
				idx.RemoveAt(k);
				cut = true;
				break;
			}
			if (!cut) break; // crossed outline: fill what's left as a fan
		}
		for (int k = 1; k + 1 < idx.Count; k++) result.Add((idx[0], idx[k], idx[k + 1]));
		return result;
	}

	private static bool InTri((double E, double N) p, (double E, double N) a, (double E, double N) b, (double E, double N) c)
	{
		double S((double E, double N) u, (double E, double N) v, (double E, double N) w) => (v.E - u.E) * (w.N - u.N) - (v.N - u.N) * (w.E - u.E);
		double d1 = S(a, b, p), d2 = S(b, c, p), d3 = S(c, a, p);
		return d1 >= 0 && d2 >= 0 && d3 >= 0;
	}

	/// <summary>Delaunay triangles of points in a plane (Bowyer–Watson; boundaries have a few hundred marks at most).</summary>
	internal static List<(int, int, int)> Delaunay(List<(double X, double Y)> pts)
	{
		int n = pts.Count;
		var p = pts.ToList();
		double minX = p.Min(q => q.X), minY = p.Min(q => q.Y), maxX = p.Max(q => q.X), maxY = p.Max(q => q.Y);
		double d = Math.Max(maxX - minX, maxY - minY) * 20 + 1, mx = (minX + maxX) / 2, my = (minY + maxY) / 2;
		p.Add((mx - d, my - d)); p.Add((mx, my + d)); p.Add((mx + d, my - d));
		var tris = new List<(int A, int B, int C)> { (n, n + 1, n + 2) };
		for (int i = 0; i < n; i++)
		{
			var bad = tris.Where(t => InCircle(p, t, p[i])).ToList();
			var edges = new List<(int, int)>();
			foreach (var t in bad)
				foreach (var e in new[] { (t.A, t.B), (t.B, t.C), (t.C, t.A) })
				{
					int shared = bad.Count(o => !o.Equals(t) && Has(o, e.Item1) && Has(o, e.Item2));
					if (shared == 0) edges.Add(e);
				}
			tris.RemoveAll(t => bad.Contains(t));
			foreach (var (a, b) in edges) tris.Add((a, b, i));
		}
		return tris.Where(t => t.A < n && t.B < n && t.C < n).Select(t => (t.A, t.B, t.C)).ToList();
	}

	private static bool Has((int A, int B, int C) t, int v) => t.A == v || t.B == v || t.C == v;

	private static bool InCircle(List<(double X, double Y)> p, (int A, int B, int C) t, (double X, double Y) q)
	{
		var (ax, ay) = (p[t.A].X - q.X, p[t.A].Y - q.Y);
		var (bx, by) = (p[t.B].X - q.X, p[t.B].Y - q.Y);
		var (cx, cy) = (p[t.C].X - q.X, p[t.C].Y - q.Y);
		double det = (ax * ax + ay * ay) * (bx * cy - cx * by) - (bx * bx + by * by) * (ax * cy - cx * ay) + (cx * cx + cy * cy) * (ax * by - bx * ay);
		double orient = (p[t.B].X - p[t.A].X) * (p[t.C].Y - p[t.A].Y) - (p[t.B].Y - p[t.A].Y) * (p[t.C].X - p[t.A].X);
		return orient > 0 ? det > 0 : det < 0;
	}
}
