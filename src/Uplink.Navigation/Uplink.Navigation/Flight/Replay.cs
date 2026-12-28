using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>
/// v2.0.5: one racer's recorded run for a replay: positions from the game's display info (r_DisplayInfo), never
/// telemetry - [ms from its start, x, y, z] in km on the moon or planet. Speed and direction are worked out from them.
/// </summary>
public sealed class ReplayTrack
{
	public string Id { get; init; } = "";
	public string Name { get; init; } = "";
	public string Colour { get; init; } = "";
	public List<double[]> Samples { get; init; } = new();
	/// <summary>Moves the whole run in time (ms), e.g. to line runs up at their start gate.</summary>
	public long OffsetMs { get; set; }

	public long FirstMs => Samples.Count == 0 ? 0 : (long)Samples[0][0] + OffsetMs;
	public long LastMs => Samples.Count == 0 ? 0 : (long)Samples[^1][0] + OffsetMs;

	/// <summary>Where it was at replay time <paramref name="ms"/> (between samples), or null before or after the run.</summary>
	public Vec3? At(long ms)
	{
		if (Samples.Count == 0) return null;
		double t = ms - OffsetMs;
		if (t < Samples[0][0] || t > Samples[^1][0]) return null;
		int i = Index(t);
		double[] a = Samples[i], b = Samples[Math.Min(i + 1, Samples.Count - 1)];
		double span = b[0] - a[0], k = span <= 0 ? 0 : (t - a[0]) / span;
		return new Vec3(a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k, a[3] + (b[3] - a[3]) * k);
	}

	/// <summary>
	/// Its velocity (m/s, the course's km axes) at replay time <paramref name="ms"/>, from the positions about
	/// <paramref name="windowMs"/> either side - smooths the steps between display-info readings.
	/// </summary>
	public Vec3? Velocity(long ms, long windowMs = 600)
	{
		if (Samples.Count < 2) return null;
		long lo = Math.Max(FirstMs, ms - windowMs), hi = Math.Min(LastMs, ms + windowMs);
		if (hi - lo < 50 || At(lo) is not Vec3 a || At(hi) is not Vec3 b) return null;
		return Vec.Scale(Vec.Sub(b, a), 1000.0 * 1000.0 / (hi - lo));
	}

	/// <summary>Speed (m/s) at a time, or null.</summary>
	public double? Speed(long ms) => Velocity(ms) is Vec3 v ? Vec.Length(v) : null;

	/// <summary>Turning load in g (how hard the path bends) at a time, from the change in velocity.</summary>
	public double? Load(long ms, long windowMs = 600)
	{
		if (Velocity(ms - windowMs, windowMs) is not Vec3 a || Velocity(ms + windowMs, windowMs) is not Vec3 b) return null;
		return Vec.Length(Vec.Sub(b, a)) / (2 * windowMs / 1000.0) / 9.81;
	}

	private int Index(double t)
	{
		int lo = 0, hi = Samples.Count - 1;
		while (hi - lo > 1)
		{
			int mid = (lo + hi) / 2;
			if (Samples[mid][0] <= t) lo = mid; else hi = mid;
		}
		return lo;
	}
}

/// <summary>Something worth jumping to in a replay.</summary>
public sealed record ReplayMoment(string TrackId, string Kind, long Ms, string Text, double? Metres = null)
{
	public const string Gate = "gate";
	public const string Finish = "finish";
	public const string OutOfBounds = "out";
	public const string Ground = "ground";
}

/// <summary>v2.0.5: works out a replay's moments: gates passed, time out of bounds, and the path going into the ground.</summary>
public static class ReplayAnalysis
{
	/// <summary>
	/// Gates, finish and out-of-bounds stretches (the course's own rules, as in a run check) for one track, in replay time.
	/// </summary>
	public static List<ReplayMoment> Course(ReplayTrack t, FlightCourse c)
	{
		var list = new List<ReplayMoment>();
		if (t.Samples.Count < 2) return list;
		var p = new FlightProgress(c);
		DateTime t0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		foreach (double[] s in t.Samples) p.Feed(new Vec3(s[1], s[2], s[3]), t0.AddMilliseconds(s[0]));
		p.End(t0.AddMilliseconds(t.Samples[^1][0]));
		long Ms(DateTime u) => (long)(u - t0).TotalMilliseconds + t.OffsetMs;
		foreach (FlightPassLog g in p.Passes)
		{
			bool last = g.Index == p.Sequence.Count - 1;
			list.Add(new ReplayMoment(t.Id, last ? ReplayMoment.Finish : ReplayMoment.Gate, Ms(g.Utc), last ? $"Finish {FormatMs(g.Ms)}" : $"{g.GateName} {FormatMs(g.Ms)}"));
		}
		foreach (FlightBreach b in p.Breaches)
			list.Add(new ReplayMoment(t.Id, ReplayMoment.OutOfBounds, Ms(b.StartUtc), $"Out of bounds: {b.LimitName} {b.Seconds:0.0} s", b.WorstM));
		return list.OrderBy(m => m.Ms).ToList();
	}

	/// <summary>
	/// Where the path goes into the ground: below <paramref name="groundRadiusKm"/> (the ground's distance from the
	/// body's middle there, or null where it isn't known) by more than <paramref name="marginM"/>. One moment per dip.
	/// </summary>
	public static List<ReplayMoment> Ground(ReplayTrack t, Func<Vec3, double?> groundRadiusKm, double marginM = 3)
	{
		var list = new List<ReplayMoment>();
		bool under = false;
		double worst = 0;
		long since = 0;
		foreach (double[] s in t.Samples)
		{
			Vec3 at = new(s[1], s[2], s[3]);
			double? g = groundRadiusKm(at);
			double below = g is double r ? (r - Vec.Length(at)) * 1000 : double.NaN;
			bool now = below > marginM;
			if (now && !under) { since = (long)s[0] + t.OffsetMs; worst = below; }
			if (now) worst = Math.Max(worst, below);
			if (!now && under) list.Add(new ReplayMoment(t.Id, ReplayMoment.Ground, since, $"Into the ground ({worst:0} m under)", worst));
			under = now;
		}
		if (under) list.Add(new ReplayMoment(t.Id, ReplayMoment.Ground, since, $"Into the ground ({worst:0} m under)", worst));
		return list;
	}

	/// <summary>
	/// Lines runs up: moves each track so the moment it passed the course's first gate is at 0 (runs that never did
	/// start at 0). Returns each track's start-gate time before the move.
	/// </summary>
	public static void AlignAtStart(IEnumerable<ReplayTrack> tracks, FlightCourse? c)
	{
		foreach (ReplayTrack t in tracks)
		{
			t.OffsetMs = 0;
			long start = t.Samples.Count > 0 ? (long)t.Samples[0][0] : 0;
			if (c != null && Course(t, c).FirstOrDefault(m => m.Kind is ReplayMoment.Gate or ReplayMoment.Finish) is { } first) start = first.Ms;
			t.OffsetMs = -start;
		}
	}

	public static string FormatMs(long ms)
	{
		var t = TimeSpan.FromMilliseconds(Math.Abs(ms));
		return (ms < 0 ? "-" : "") + (t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}.{t.Milliseconds / 100}" : $"{t.Minutes}:{t.Seconds:00}.{t.Milliseconds / 100}");
	}
}
