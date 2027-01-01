using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>Gate shapes for flight courses.</summary>
public static class GateShapes
{
	/// <summary>A flat rectangle standing upright, facing a compass heading.</summary>
	public const string Plane = "plane";
	/// <summary>A ball around a point: pass anywhere through it.</summary>
	public const string Sphere = "sphere";
}

/// <summary>Kinds of height limit.</summary>
public static class LimitKinds
{
	public const string Ceiling = "ceiling";
	public const string Floor = "floor";
}

/// <summary>
/// One gate of a flight course. Position in km, in the course's frame (local to a moon or planet, or global around a
/// station). A gate can be passed several times in a run: the course's steps say when.
/// </summary>
public sealed class FlightGate
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string Shape { get; set; } = GateShapes.Sphere;
	public double X { get; set; }
	public double Y { get; set; }
	public double Z { get; set; }
	/// <summary>Sphere: radius, meters.</summary>
	public double RadiusM { get; set; } = 60;
	/// <summary>Plane: compass heading it faces (the way through), degrees.</summary>
	public double HeadingDeg { get; set; }
	public double WidthM { get; set; } = 150;
	public double HeightM { get; set; } = 100;
	/// <summary>Plane: counts from either side (loops often cross a gate both ways).</summary>
	public bool EitherWay { get; set; } = true;

	public Vec3 At => new Vec3(X, Y, Z);
}

/// <summary>
/// A run of steps passed several times: laps. Steps <see cref="From"/> to <see cref="To"/> (inclusive, 0-based)
/// repeat <see cref="Count"/> times; a lap ends at step <see cref="To"/>.
/// </summary>
public sealed class FlightLaps
{
	public int From { get; set; }
	public int To { get; set; }
	public int Count { get; set; } = 1;
}

/// <summary>
/// A height limit: a flat, level disk at the height of the point it was made from (plus <see cref="OffsetM"/>),
/// reaching <see cref="RadiusM"/> out from it. Ceiling: don't fly above it there; floor: don't fly below it.
/// </summary>
public sealed class HeightLimit
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string Kind { get; set; } = LimitKinds.Ceiling;
	public double X { get; set; }
	public double Y { get; set; }
	public double Z { get; set; }
	public double OffsetM { get; set; }
	public double RadiusM { get; set; } = 1000;

	public Vec3 At => new Vec3(X, Y, Z);
}

/// <summary>v2.0.5: a course's colors in the 3D view, by kind ("#rrggbb"; empty: the usual one).</summary>
public sealed class FlightColours
{
	public string Gate { get; set; } = "";
	public string Ceiling { get; set; } = "";
	public string Floor { get; set; } = "";
	public string Boundary { get; set; } = "";
}

/// <summary>
/// A flight course: gates, the order they're passed in (a gate may appear more than once), an optional lap block,
/// height limits, and how long a racer may be outside a limit before it counts (brief touches don't).
/// </summary>
public sealed class FlightCourse
{
	public const int MaxGates = 100;
	public const int MaxSteps = 200;
	public const int MaxLimits = 50;
	public const int MaxBoundaries = 30;
	public const int MaxMarks = 200;

	public string Name { get; set; } = "";
	/// <summary>"local" (a moon or planet, <see cref="Container"/>) or "global" (in space, e.g. around a station).</summary>
	public string Frame { get; set; } = "local";
	public string Container { get; set; } = "";
	/// <summary>v2.1.4: where the course is, in words - for an Arena Commander map, which all read as "planet".</summary>
	public string Place { get; set; } = "";
	public List<FlightGate> Gates { get; set; } = new();
	/// <summary>Gate ids in the order they're passed; the first is the start, the last the finish.</summary>
	public List<string> Steps { get; set; } = new();
	public FlightLaps? Laps { get; set; }
	public List<HeightLimit> Limits { get; set; } = new();
	/// <summary>v2.0.5: walls and nets made from flown marks, each with its own rule.</summary>
	public List<FlightBoundary> Boundaries { get; set; } = new();
	/// <summary>v2.0.5: colors for the 3D view, one per kind ("#rrggbb"); empty: the usual ones.</summary>
	public FlightColours Colours { get; set; } = new();
	/// <summary>Seconds outside a limit before it's logged.</summary>
	public double GraceSeconds { get; set; } = 3;

	public bool IsLocal => Frame != "global";

	public FlightGate? Gate(string id) => Gates.FirstOrDefault(g => g.Id == id);

	public string NewId(string prefix)
	{
		var used = Gates.Select(g => g.Id).Concat(Limits.Select(l => l.Id)).Concat(Boundaries.Select(b => b.Id)).ToHashSet(StringComparer.Ordinal);
		for (int i = 1; ; i++)
			if (!used.Contains(prefix + i)) return prefix + i;
	}

	/// <summary>One entry of the run in order, with laps written out: the gate, which step it came from, and its lap (0: not in a lap).</summary>
	public readonly record struct Pass(string GateId, int Step, int Lap, bool EndsLap, bool StartsLaps);

	/// <summary>The whole run in order, laps written out.</summary>
	public List<Pass> Sequence()
	{
		var list = new List<Pass>();
		FlightLaps? laps = LapsOrNull();
		for (int i = 0; i < Steps.Count; i++)
		{
			if (laps != null && i == laps.From)
			{
				for (int lap = 1; lap <= laps.Count; lap++)
					for (int k = laps.From; k <= laps.To; k++)
						list.Add(new Pass(Steps[k], k, lap, k == laps.To, false));
				i = laps.To;
				continue;
			}
			list.Add(new Pass(Steps[i], i, 0, false, laps != null && i == laps.From - 1));
		}
		return list;
	}

	private FlightLaps? LapsOrNull() =>
		Laps is { } l && l.From >= 0 && l.To >= l.From && l.To < Steps.Count && l.Count >= 1 ? l : null;

	/// <summary>What is wrong with the course, or null.</summary>
	public string? Problem()
	{
		if (IsLocal && string.IsNullOrWhiteSpace(Container)) return "a course on a moon or planet needs to know which one";
		if (Gates.Count == 0) return "the course has no gates";
		if (Gates.Count > MaxGates) return $"a course has at most {MaxGates} gates";
		if (Gates.Select(g => g.Id).Distinct().Count() != Gates.Count) return "two gates have the same id";
		if (Steps.Count < 2) return "the course needs at least a start and a finish (two steps)";
		if (Steps.Count > MaxSteps) return $"a course has at most {MaxSteps} steps";
		if (Steps.Any(s => Gate(s) == null)) return "a step names a gate that isn't on the course";
		for (int i = 1; i < Steps.Count; i++)
			if (Steps[i] == Steps[i - 1]) return $"steps {i} and {i + 1} are the same gate twice in a row - put another gate between them";
		foreach (FlightGate g in Gates)
		{
			if (!double.IsFinite(g.X) || !double.IsFinite(g.Y) || !double.IsFinite(g.Z)) return $"gate '{g.Name}' has no position";
			if (g.Shape == GateShapes.Sphere && (!(g.RadiusM >= 5) || g.RadiusM > 5000)) return $"gate '{g.Name}': a sphere is 5 to 5000 m across its radius";
			if (g.Shape == GateShapes.Plane && (!(g.WidthM >= 10) || !(g.HeightM >= 10) || g.WidthM > 5000 || g.HeightM > 5000)) return $"gate '{g.Name}': a plane is 10 to 5000 m wide and tall";
		}
		if (Laps is { } l)
		{
			if (LapsOrNull() == null) return "the laps don't fit the steps (from, to and count)";
			if (l.To == l.From) return "a lap needs at least two steps";
			if (Steps[l.From] == Steps[l.To]) return "a lap can't start and end at the same gate - it ends where the next lap starts (end it one gate earlier)";
			if (l.Count > 100) return "at most 100 laps";
		}
		if (Limits.Count > MaxLimits) return $"a course has at most {MaxLimits} height limits";
		if (Limits.Count > 0 && !IsLocal) return "height limits are for courses on a moon or planet (in space there's no up)";
		if (Boundaries.Count > MaxBoundaries) return $"a course has at most {MaxBoundaries} boundaries";
		if (Boundaries.Any(b => b.Marks.Count > MaxMarks)) return $"a boundary has at most {MaxMarks} marks";
		if (Boundaries.Count > 0 && !IsLocal) return "boundaries are for courses on a moon or planet";
		if (Boundaries.FirstOrDefault(b => !b.Usable) is { } thin) return $"boundary '{thin.Name}' needs more marks ({(thin.Shape == BoundaryShapes.Wall && thin.Method == WallMethods.Line ? 2 : 3)} at least)";
		if (!(GraceSeconds >= 0) || GraceSeconds > 60) return "the grace time is 0 to 60 seconds";
		return null;
	}
}
