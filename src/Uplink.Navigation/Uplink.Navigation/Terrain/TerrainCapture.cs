using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

// Terrain capture (until Surveyor): fly or drive over ground and keep points on it, then find peaks, valleys and
// canyons, edges and cliffs, and perimeters. Points are body-local kilometres (the same as routes and courses), on
// the ground itself.

/// <summary>Where a layer's ground points came from.</summary>
public enum TerrainSource
{
	/// <summary>Flown: your position minus the game's "height above the ground below" (game telemetry). Stays on your PC.</summary>
	Flown,
	/// <summary>Driven: your own position from r_DisplayInfo while on the ground (minus the vehicle's height). Can be shared.</summary>
	Driven
}

public static class TerrainFeatureKinds
{
	public const string Peak = "peak";
	public const string Valley = "valley";
	public const string Edge = "edge";
	public const string Perimeter = "perimeter";
}

/// <summary>What to look for, and how hard.</summary>
public sealed record TerrainCaptureOptions
{
	public bool Peaks { get; init; } = true;
	/// <summary>Valleys and canyons: the low points between higher ground.</summary>
	public bool Valleys { get; init; } = true;
	/// <summary>Edges and cliffs: sudden steps in the ground.</summary>
	public bool Edges { get; init; } = true;
	/// <summary>The outline you flew or drove (closed when you end near where you started).</summary>
	public bool Perimeter { get; init; }
	/// <summary>How far a peak must rise above, or a valley sink below, the ground on both sides (metres).</summary>
	public double ProminenceM { get; init; } = 15;
	/// <summary>How far to each side a peak or valley is compared with (metres along the track).</summary>
	public double ReachM { get; init; } = 300;
	/// <summary>An edge: the ground steps at least this much (metres)…</summary>
	public double EdgeStepM { get; init; } = 6;
	/// <summary>…and at least this steep (rise over run; 1 = 45°).</summary>
	public double EdgeSlope { get; init; } = 1.0;
	/// <summary>Keep a point at most every this many metres along the track.</summary>
	public double SpacingM { get; init; } = 5;
	/// <summary>Driven: your position is this far above the ground (metres).</summary>
	public double VehicleHeightM { get; init; } = 1.0;
	/// <summary>Flown: heights above the ground beyond this are ignored (metres).</summary>
	public double MaxGroundDistanceM { get; init; } = 3000;
}

/// <summary>Something found in the ground: a point (peak, valley) or a line (edge, perimeter).</summary>
public sealed record TerrainFeature
{
	public string Kind { get; init; } = TerrainFeatureKinds.Peak;
	/// <summary>Body-local km, as [x, y, z] each.</summary>
	public List<double[]> Points { get; init; } = new();
	/// <summary>Distance from the body's middle, metres (subtract the body's radius for a height).</summary>
	public double RadiusM { get; init; }
	/// <summary>How far it rises or sinks against its surroundings, or the step of an edge (metres).</summary>
	public double SizeM { get; init; }
	/// <summary>Length of a line feature (metres).</summary>
	public double LengthM { get; init; }
	public bool Closed { get; init; }
}

/// <summary>A terrain file: ground points from one or more passes, and what was found in them.</summary>
public sealed record TerrainLayer
{
	public string Id { get; init; } = Guid.NewGuid().ToString("N");
	public string Name { get; init; } = "Terrain";
	/// <summary>The body (moon or planet) the points are on.</summary>
	public string Container { get; init; } = "";
	public TerrainSource Source { get; init; }
	public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
	public TerrainCaptureOptions Options { get; init; } = new();
	/// <summary>Ground points: [x, y, z] body-local km, then time (ms from the start).</summary>
	public List<double[]> Samples { get; init; } = new();
	public List<TerrainFeature> Features { get; init; } = new();
	public string Notes { get; init; } = "";

	/// <summary>Only driven terrain can be shared or uploaded: flown terrain comes from game telemetry, which stays on this PC.</summary>
	public bool Shareable => Source == TerrainSource.Driven;
}

/// <summary>Collects ground points while you fly or drive.</summary>
public sealed class TerrainRecorder
{
	private readonly List<double[]> _samples = new();
	private Vec3? _last;
	private long _startMs = -1;

	public TerrainSource Source { get; }
	public string Container { get; }
	public TerrainCaptureOptions Options { get; }
	/// <summary>Why the last reading wasn't kept, or null.</summary>
	public string? Skipped { get; private set; }
	public int Count => _samples.Count;
	public double LengthM { get; private set; }

	public TerrainRecorder(TerrainSource source, string container, TerrainCaptureOptions options)
	{
		Source = source;
		Container = container;
		Options = options;
	}

	/// <summary>
	/// One reading: where you are (body-local km), on which body, and (flown) the game's height above the ground below,
	/// metres. Returns true when a ground point was kept.
	/// </summary>
	public bool Add(Vec3 hereKm, string container, double? groundDistanceM, long timeMs)
	{
		Skipped = null;
		if (!string.Equals(container, Container, StringComparison.OrdinalIgnoreCase)) { Skipped = "you're not on " + Container; return false; }
		double r = Vec.Length(hereKm);
		if (r < 1e-6) { Skipped = "no position"; return false; }
		Vec3 up = Vec.Scale(hereKm, 1 / r);
		double down;
		if (Source == TerrainSource.Flown)
		{
			if (groundDistanceM is not double g || !double.IsFinite(g) || g < 0) { Skipped = "no height above the ground (is game telemetry on, and are you at a ship's controls?)"; return false; }
			if (g > Options.MaxGroundDistanceM) { Skipped = $"too high above the ground ({g:0} m)"; return false; }
			down = g;
		}
		else down = Options.VehicleHeightM;
		Vec3 ground = Vec.Sub(hereKm, Vec.Scale(up, down / 1000));
		if (_last is Vec3 prev)
		{
			double step = Vec.Length(Vec.Sub(ground, prev)) * 1000;
			if (step < Options.SpacingM) { Skipped = "too close to the last point"; return false; }
			LengthM += step;
		}
		if (_startMs < 0) _startMs = timeMs;
		_samples.Add(new[] { ground.X, ground.Y, ground.Z, timeMs - _startMs });
		_last = ground;
		return true;
	}

	/// <summary>The layer so far, with its features found.</summary>
	public TerrainLayer ToLayer(string name) => TerrainFeatures.WithFeatures(new TerrainLayer
	{
		Name = name,
		Container = Container,
		Source = Source,
		Options = Options,
		Samples = _samples.Select(s => (double[])s.Clone()).ToList()
	});
}

/// <summary>Finds peaks, valleys, edges and the perimeter in a layer's ground points (in the order they were taken).</summary>
public static class TerrainFeatures
{
	public static TerrainLayer WithFeatures(TerrainLayer layer) => layer with { Features = Find(layer.Samples, layer.Options) };

	public static List<TerrainFeature> Find(IReadOnlyList<double[]> samples, TerrainCaptureOptions o)
	{
		var found = new List<TerrainFeature>();
		int n = samples.Count;
		if (n < 3) return found;
		Vec3[] p = samples.Select(s => new Vec3(s[0], s[1], s[2])).ToArray();
		double[] radius = p.Select(v => Vec.Length(v) * 1000).ToArray();
		// Along-track distance (metres, over the ground).
		double[] along = new double[n];
		for (int i = 1; i < n; i++) along[i] = along[i - 1] + Flat(p[i - 1], p[i], radius[i - 1], radius[i]);
		double[] h = Smooth(radius, along, 12);

		if (o.Peaks || o.Valleys)
		{
			var peaks = new List<(int I, double Size)>();
			var valleys = new List<(int I, double Size)>();
			for (int i = 0; i < n; i++)
			{
				int a = i, b = i;
				while (a > 0 && along[i] - along[a - 1] <= o.ReachM) a--;
				while (b < n - 1 && along[b + 1] - along[i] <= o.ReachM) b++;
				if (a == i || b == i) continue; // needs ground on both sides
				double leftMin = double.MaxValue, rightMin = double.MaxValue, leftMax = double.MinValue, rightMax = double.MinValue;
				bool highest = true, lowest = true;
				for (int k = a; k <= b; k++)
				{
					if (k < i) { leftMin = Math.Min(leftMin, h[k]); leftMax = Math.Max(leftMax, h[k]); }
					if (k > i) { rightMin = Math.Min(rightMin, h[k]); rightMax = Math.Max(rightMax, h[k]); }
					if (k != i && h[k] > h[i]) highest = false;
					if (k != i && h[k] < h[i]) lowest = false;
				}
				double rise = h[i] - Math.Max(leftMin, rightMin);
				double sink = Math.Min(leftMax, rightMax) - h[i];
				if (o.Peaks && highest && rise >= o.ProminenceM) peaks.Add((i, rise));
				if (o.Valleys && lowest && sink >= o.ProminenceM) valleys.Add((i, sink));
			}
			foreach (var (i, size) in Spread(peaks, along, o.ReachM / 2))
				found.Add(new TerrainFeature { Kind = TerrainFeatureKinds.Peak, Points = { Xyz(p[i]) }, RadiusM = radius[i], SizeM = Math.Round(size, 1) });
			foreach (var (i, size) in Spread(valleys, along, o.ReachM / 2))
				found.Add(new TerrainFeature { Kind = TerrainFeatureKinds.Valley, Points = { Xyz(p[i]) }, RadiusM = radius[i], SizeM = Math.Round(size, 1) });
		}

		if (o.Edges)
		{
			// A step between two neighbouring points; steps next to each other make one edge line.
			List<int>? run = null;
			double runStep = 0;
			void Close()
			{
				if (run == null) return;
				var pts = run.Select(k => Xyz(Mid(p[k], p[k + 1]))).ToList();
				double len = 0;
				for (int k = 1; k < run.Count; k++) len += Flat(p[run[k - 1]], p[run[k]], radius[run[k - 1]], radius[run[k]]);
				found.Add(new TerrainFeature { Kind = TerrainFeatureKinds.Edge, Points = pts, RadiusM = Math.Max(radius[run[0]], radius[run[0] + 1]), SizeM = Math.Round(runStep, 1), LengthM = Math.Round(len, 1) });
				run = null;
				runStep = 0;
			}
			for (int i = 0; i + 1 < n; i++)
			{
				double step = Math.Abs(radius[i + 1] - radius[i]);
				double flat = Math.Max(0.5, along[i + 1] - along[i]);
				bool edge = step >= o.EdgeStepM && step / flat >= o.EdgeSlope;
				if (edge)
				{
					if (run != null && along[i] - along[run[^1]] > 60) Close();
					run ??= new List<int>();
					run.Add(i);
					runStep = Math.Max(runStep, step);
				}
			}
			Close();
		}

		if (o.Perimeter && n >= 4)
		{
			var pts = new List<double[]>();
			double last = double.MinValue;
			for (int i = 0; i < n; i++)
				if (along[i] - last >= 20 || i == n - 1) { pts.Add(Xyz(p[i])); last = along[i]; }
			double gap = Vec.Length(Vec.Sub(p[0], p[n - 1])) * 1000;
			bool closed = gap <= 300 && along[n - 1] > 3 * gap;
			found.Add(new TerrainFeature { Kind = TerrainFeatureKinds.Perimeter, Points = pts, RadiusM = radius.Average(), LengthM = Math.Round(along[n - 1] + (closed ? gap : 0), 1), Closed = closed });
		}
		return found;
	}

	/// <summary>Ground distance between two points: the chord without the height change.</summary>
	private static double Flat(Vec3 a, Vec3 b, double ra, double rb)
	{
		double chord = Vec.Length(Vec.Sub(a, b)) * 1000;
		double dr = rb - ra;
		return Math.Sqrt(Math.Max(0, chord * chord - dr * dr));
	}

	/// <summary>Average over the points within <paramref name="halfM"/> along the track (evens out single bad readings).</summary>
	private static double[] Smooth(double[] v, double[] along, double halfM)
	{
		double[] o = new double[v.Length];
		int a = 0, b = 0;
		double sum = 0;
		for (int i = 0; i < v.Length; i++)
		{
			while (b < v.Length && along[b] - along[i] <= halfM) { sum += v[b]; b++; }
			while (along[i] - along[a] > halfM) { sum -= v[a]; a++; }
			o[i] = sum / (b - a);
		}
		return o;
	}

	/// <summary>Keeps the biggest of features closer than <paramref name="minApartM"/> along the track.</summary>
	private static IEnumerable<(int I, double Size)> Spread(List<(int I, double Size)> items, double[] along, double minApartM)
	{
		var kept = new List<(int I, double Size)>();
		foreach (var it in items.OrderByDescending(x => x.Size))
			if (kept.All(k => Math.Abs(along[k.I] - along[it.I]) >= minApartM)) kept.Add(it);
		return kept.OrderBy(k => k.I);
	}

	private static Vec3 Mid(Vec3 a, Vec3 b) => new Vec3((a.X + b.X) / 2, (a.Y + b.Y) / 2, (a.Z + b.Z) / 2);
	private static double[] Xyz(Vec3 v) => new[] { v.X, v.Y, v.Z };
}
