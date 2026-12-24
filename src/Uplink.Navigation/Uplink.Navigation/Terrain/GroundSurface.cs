using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// The ground map turned into what the viewers show: a height mesh (a grid of heights you can draw as quads) and topo
/// lines (contours). The raw points stay in the local files and are only used to rebuild this. Detail follows the data:
/// a big or dense area gets a coarser mesh, flat ground coarser still, and the contour interval follows the height
/// range. Holes stay holes - nothing is invented beyond filling single missing nodes - unless the caller asks to fill
/// between points (<c>fillM</c>, v1.4.1): then empty nodes with measured ground around them (in at least three of the
/// four directions, within that distance) get a height from it, so a few driven lines become a continuous surface.
/// Nodes filled that way are marked in <see cref="Filled"/>; nothing is ever extended past the edge of the data.
/// </summary>
public sealed class GroundSurface
{
	/// <summary>Spacing of the mesh's nodes (metres).</summary>
	public double StepM { get; }
	public int Columns { get; }
	public int Rows { get; }
	/// <summary>East and north (metres, in the frame) of node [0, 0].</summary>
	public double East0 { get; }
	public double North0 { get; }
	/// <summary>Height of each node (metres, along the frame's up), or NaN where there's no ground data.</summary>
	public double[,] Height { get; }
	/// <summary>Metres between topo lines; every tenth is a major line (1 m lines → a major every 10 m).</summary>
	public double Interval { get; }
	public double Lowest { get; }
	public double Highest { get; }
	public IReadOnlyList<Contour> Contours { get; }
	/// <summary>Nodes whose height was filled in between measured ground (true), rather than measured.</summary>
	public bool[,] Filled { get; }
	/// <summary>How many ground points the mesh was built from.</summary>
	public int Points { get; }

	/// <summary>One stretch of a topo line: two ends (east, north metres) at a height.</summary>
	public readonly record struct Contour(double E1, double N1, double E2, double N2, double Level, bool Major);

	private GroundSurface(double step, int cols, int rows, double e0, double n0, double[,] h, double interval, double lo, double hi, List<Contour> contours, bool[,] filled, int points)
	{
		StepM = step; Columns = cols; Rows = rows; East0 = e0; North0 = n0; Height = h; Interval = interval; Lowest = lo; Highest = hi; Contours = contours;
		Filled = filled; Points = points;
	}

	public double EastOf(int c) => East0 + c * StepM;
	public double NorthOf(int r) => North0 + r * StepM;

	/// <summary>Quads with all four corners known: how much ground the mesh covers.</summary>
	public int Quads
	{
		get
		{
			int n = 0;
			for (int r = 0; r + 1 < Rows; r++)
				for (int c = 0; c + 1 < Columns; c++)
					if (!double.IsNaN(Height[c, r]) && !double.IsNaN(Height[c + 1, r]) && !double.IsNaN(Height[c, r + 1]) && !double.IsNaN(Height[c + 1, r + 1])) n++;
			return n;
		}
	}

	/// <summary>
	/// Builds the surface from ground points (body-local km) in a frame (origin km and unit axes), within
	/// <paramref name="reachM"/> of the origin, with at most about <paramref name="maxNodes"/> mesh nodes.
	/// </summary>
	/// <param name="stepM">A fixed node spacing (metres) instead of the automatic one; 0 = automatic.</param>
	/// <param name="fillM">Fill empty nodes between measured ground up to this far (metres); 0 = never.</param>
	/// <param name="contourM">A fixed topo interval (metres) instead of the automatic one; 0 = automatic.</param>
	/// <param name="lines">
	/// v1.5.4: feature lines (ridges, valleys, draws, spurs, cliffs) - each a run of points (body-local km) in order. The
	/// ground along each line is taken as the straight-line height between its points, so like points connect along it.
	/// </param>
	/// <param name="shaping">v1.5.4: how the gaps are filled (the sliders); null = as before.</param>
	public static GroundSurface? Build(IEnumerable<Vec3> pointsKm, Vec3 origin, Vec3 east, Vec3 north, Vec3 up, double reachM, double finestM = 10, int maxNodes = 6400,
		double stepM = 0, double fillM = 0, double contourM = 0, IEnumerable<IReadOnlyList<Vec3>>? lines = null, MeshShaping? shaping = null)
	{
		MeshShaping shape = (shaping ?? MeshShaping.Default).Clamped();
		(double E, double N, double Z) Local(Vec3 p) { Vec3 d = Vec.Scale(Vec.Sub(p, origin), 1000); return (Vec.Dot(d, east), Vec.Dot(d, north), Vec.Dot(d, up)); }
		var pts = new List<(double E, double N, double Z)>();
		foreach (Vec3 p in pointsKm)
		{
			var (e, n, z) = Local(p);
			if (Math.Abs(e) > reachM || Math.Abs(n) > reachM) continue;
			pts.Add((e, n, z));
		}
		var featureLines = (lines ?? Enumerable.Empty<IReadOnlyList<Vec3>>())
			.Select(l => l.Select(Local).Where(q => Math.Abs(q.E) <= reachM && Math.Abs(q.N) <= reachM).ToList())
			.Where(l => l.Count >= 2).ToList();
		if (pts.Count + featureLines.Sum(l => l.Count) < 4) return null;
		var bounds = pts.Concat(featureLines.SelectMany(l => l)).ToList();
		double minE = bounds.Min(p => p.E), maxE = bounds.Max(p => p.E), minN = bounds.Min(p => p.N), maxN = bounds.Max(p => p.N);
		double lo = bounds.Min(p => p.Z), hi = bounds.Max(p => p.Z);
		int pointCount = pts.Count;

		// Detail: as fine as the data, but no more nodes than the budget covers; flat ground needs less.
		double area = Math.Max(1, (maxE - minE) * (maxN - minN));
		double step = Math.Max(finestM, Math.Sqrt(area / Math.Max(16, maxNodes)));
		double spanZ = hi - lo;
		if (spanZ < 5) step *= 2;
		if (spanZ < 1.5) step *= 2;
		step = Math.Max(finestM, Nice(step));
		// Never finer than the points are spread (about one point per node) - unless filling between them.
		if (fillM <= 0 && pts.Count > 0) step = Math.Max(step, Math.Sqrt(area / pts.Count) * 0.9);
		if (stepM > 0) step = stepM;
		int cols = (int)Math.Floor((maxE - minE) / step) + 2, rows = (int)Math.Floor((maxN - minN) / step) + 2;
		while ((long)cols * rows > maxNodes * 2L) { step *= 1.25; cols = (int)Math.Floor((maxE - minE) / step) + 2; rows = (int)Math.Floor((maxN - minN) / step) + 2; }
		double e0 = Math.Floor(minE / step) * step, n0 = Math.Floor(minN / step) * step;

		// Each node: the mean height of the points nearest it.
		double[,] sum = new double[cols, rows];
		int[,] count = new int[cols, rows];
		foreach (var (e, n, z) in pts)
		{
			int c = (int)Math.Round((e - e0) / step), r = (int)Math.Round((n - n0) / step);
			if (c < 0 || r < 0 || c >= cols || r >= rows) continue;
			sum[c, r] += z;
			count[c, r]++;
		}
		double[,] h = new double[cols, rows];
		for (int c = 0; c < cols; c++)
			for (int r = 0; r < rows; r++)
				h[c, r] = count[c, r] > 0 ? sum[c, r] / count[c, r] : double.NaN;
		// Fill single holes only (at least three of four neighbours known).
		double[,] filled = (double[,])h.Clone();
		for (int c = 1; c + 1 < cols; c++)
			for (int r = 1; r + 1 < rows; r++)
			{
				if (!double.IsNaN(h[c, r])) continue;
				var around = new[] { h[c - 1, r], h[c + 1, r], h[c, r - 1], h[c, r + 1] }.Where(v => !double.IsNaN(v)).ToList();
				if (around.Count >= 3) filled[c, r] = around.Average();
			}
		h = filled;

		// Feature lines: walk each segment in half-node steps and give the nodes it crosses the line's height (straight
		// between its points). Where measured ground is there too, the two are blended by how closely the mesh follows.
		bool[,] onLine = new bool[cols, rows];
		if (featureLines.Count > 0)
		{
			double[,] lineSum = new double[cols, rows];
			int[,] lineCount = new int[cols, rows];
			foreach (var line in featureLines)
				for (int i = 0; i + 1 < line.Count; i++)
				{
					var (ea, na, za) = line[i];
					var (eb, nb, zb) = line[i + 1];
					double len = Math.Sqrt((eb - ea) * (eb - ea) + (nb - na) * (nb - na));
					int n = Math.Max(1, (int)Math.Ceiling(len / (step * 0.5)));
					for (int k = 0; k <= n; k++)
					{
						double t = (double)k / n;
						int c = (int)Math.Round((ea + (eb - ea) * t - e0) / step), r = (int)Math.Round((na + (nb - na) * t - n0) / step);
						if (c < 0 || r < 0 || c >= cols || r >= rows) continue;
						lineSum[c, r] += za + (zb - za) * t;
						lineCount[c, r]++;
					}
				}
			for (int c = 0; c < cols; c++)
				for (int r = 0; r < rows; r++)
				{
					if (lineCount[c, r] == 0) continue;
					double lz = lineSum[c, r] / lineCount[c, r];
					h[c, r] = count[c, r] > 0 ? h[c, r] * (1 - shape.Follow) + lz * shape.Follow : lz;
					onLine[c, r] = true;
				}
		}

		// Between points: an empty node gets the distance-weighted height of measured nodes within fillM, but only with
		// measured ground on at least three sides - so gaps between lines close up, and nothing grows past the edge.
		bool[,] estimated = new bool[cols, rows];
		if (fillM > 0)
		{
			int k = Math.Max(1, (int)Math.Ceiling(fillM / step));
			double[,] known = (double[,])h.Clone();
			for (int c = 0; c < cols; c++)
				for (int r = 0; r < rows; r++)
				{
					if (!double.IsNaN(known[c, r])) continue;
					double wsum = 0, zsum = 0;
					int sides = 0;
					bool w = false, eS = false, s = false, n = false;
					for (int dc = -k; dc <= k; dc++)
						for (int dr = -k; dr <= k; dr++)
						{
							int cc = c + dc, rr = r + dr;
							if (cc < 0 || rr < 0 || cc >= cols || rr >= rows || double.IsNaN(known[cc, rr])) continue;
							double dist = Math.Sqrt(dc * dc + dr * dr) * step;
							if (dist > fillM || dist == 0) continue;
							// Sharper (a higher power) keeps each point's own height close to it; smoother spreads it. Feature
							// lines count up to twice a measured point, so the ground near them follows them.
							double wt = Math.Pow(dist, -shape.Power) * (onLine[cc, rr] ? 1 + shape.Follow : 1);
							wsum += wt; zsum += wt * known[cc, rr];
							if (dc < 0) w = true; if (dc > 0) eS = true; if (dr < 0) s = true; if (dr > 0) n = true;
						}
					sides = (w ? 1 : 0) + (eS ? 1 : 0) + (s ? 1 : 0) + (n ? 1 : 0);
					if (sides >= shape.SidesNeeded && wsum > 0) { h[c, r] = zsum / wsum; estimated[c, r] = true; }
				}
			// Smoothing: filled nodes only (measured ground and feature lines stay exactly where they are).
			for (int pass = 0; pass < shape.SmoothPasses; pass++)
			{
				double[,] before = (double[,])h.Clone();
				for (int c = 1; c + 1 < cols; c++)
					for (int r = 1; r + 1 < rows; r++)
					{
						if (!estimated[c, r]) continue;
						double total = 0; int used = 0;
						foreach (double v in new[] { before[c - 1, r], before[c + 1, r], before[c, r - 1], before[c, r + 1] })
							if (!double.IsNaN(v)) { total += v; used++; }
						if (used > 0) h[c, r] = 0.5 * before[c, r] + 0.5 * total / used;
					}
			}
		}

		double interval = contourM > 0 ? contourM : ContourInterval(spanZ);
		if (spanZ / interval > 200) interval = Nice(spanZ / 200);
		var contours = new List<Contour>();
		if (spanZ >= interval)
		{
			double first = Math.Ceiling(lo / interval) * interval;
			for (double level = first; level <= hi; level += interval)
			{
				bool major = Math.Abs(Math.Round(level / interval) % 10) < 1e-9;
				March(h, cols, rows, step, e0, n0, level, major, contours);
			}
		}
		return new GroundSurface(step, cols, rows, e0, n0, h, interval, lo, hi, contours, estimated, pointCount);
	}

	/// <summary>About ten topo lines across the height range, at a round interval (1, 2, 5, 10, 20… m).</summary>
	public static double ContourInterval(double heightRangeM) => Math.Max(1, Nice(Math.Max(heightRangeM, 1) / 10));

	private static double Nice(double v)
	{
		double p = Math.Pow(10, Math.Floor(Math.Log10(Math.Max(v, 1e-9))));
		foreach (double k in new[] { 1.0, 2.0, 2.5, 5.0, 10.0 }) if (k * p >= v - 1e-9) return k * p;
		return 10 * p;
	}

	/// <summary>Marching squares at one level over the squares whose four corners are known.</summary>
	private static void March(double[,] h, int cols, int rows, double step, double e0, double n0, double level, bool major, List<Contour> into)
	{
		for (int c = 0; c + 1 < cols; c++)
			for (int r = 0; r + 1 < rows; r++)
			{
				double a = h[c, r], b = h[c + 1, r], d = h[c, r + 1], e = h[c + 1, r + 1];
				if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(d) || double.IsNaN(e)) continue;
				// Corners: 0 (c,r) 1 (c+1,r) 2 (c+1,r+1) 3 (c,r+1).
				double[] v = { a, b, e, d };
				double[] cx = { c, c + 1, c + 1, c }, cy = { r, r, r + 1, r + 1 };
				int mask = 0;
				for (int k = 0; k < 4; k++) if (v[k] >= level) mask |= 1 << k;
				if (mask == 0 || mask == 15) continue;
				// The edges the line crosses, with where along each.
				var hits = new List<(double X, double Y)>();
				for (int k = 0; k < 4; k++)
				{
					int k2 = (k + 1) % 4;
					bool inA = v[k] >= level, inB = v[k2] >= level;
					if (inA == inB) continue;
					double t = (level - v[k]) / (v[k2] - v[k]);
					hits.Add((cx[k] + (cx[k2] - cx[k]) * t, cy[k] + (cy[k2] - cy[k]) * t));
				}
				void Add((double X, double Y) p, (double X, double Y) q) =>
					into.Add(new Contour(e0 + p.X * step, n0 + p.Y * step, e0 + q.X * step, n0 + q.Y * step, level, major));
				if (hits.Count == 2) Add(hits[0], hits[1]);
				else if (hits.Count == 4)
				{
					// Saddle: the square's middle decides which pairs join.
					bool middleIn = (a + b + d + e) / 4 >= level;
					bool corner0In = (mask & 1) != 0;
					if (middleIn == corner0In) { Add(hits[0], hits[1]); Add(hits[2], hits[3]); }
					else { Add(hits[0], hits[3]); Add(hits[1], hits[2]); }
				}
			}
	}
}
