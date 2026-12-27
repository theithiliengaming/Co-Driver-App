using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>One thing a flight course check found: which gate (or limit), and what's wrong.</summary>
public sealed record CourseWarning(string Kind, string Where, string Message);

/// <summary>A stretch of the course line that comes closer to the ground than the margin.</summary>
public sealed record ClearanceWarning(int FromGate, int ToGate, double AlongKm, double ClearanceM, Vec3 At);

/// <summary>One gate of a suggested racing line: the turn's radius, the bank for it at the speed, and the speed it allows.</summary>
public sealed record LineGate(int Gate, double TurnRadiusM, double BankDeg, double SpeedMs);

/// <summary>
/// v2.1 flight course tools (Co-Pilot): gate checks (drone mission planners), ground clearance (ForeFlight's terrain
/// alerts), the profile under the course, and a suggested racing line with an estimated lap time (sim racing tools).
/// Gates and limits are in the body's own frame (km), as Flight Course saves them.
/// </summary>
public static class FlightChecks
{
	/// <summary>The gates in flying order (the course's steps when it has them, else the gate list).</summary>
	public static List<FlightGate> InOrder(FlightCourse course)
	{
		if (course.Steps.Count == 0) return course.Gates.ToList();
		var byId = course.Gates.ToDictionary(g => g.Id);
		return course.Steps.Where(byId.ContainsKey).Select(id => byId[id]).ToList();
	}

	private static Vec3 At(FlightGate g) => new(g.X, g.Y, g.Z);

	/// <summary>
	/// Checks a course: gates closer together than <paramref name="minApartM"/> (or overlapping), turns sharper than
	/// <paramref name="sharpestTurnDeg"/> between three gates in a row, and ceilings set below floors they overlap.
	/// </summary>
	public static List<CourseWarning> Check(FlightCourse course, double radiusKm, double minApartM = 150, double sharpestTurnDeg = 150)
	{
		var warnings = new List<CourseWarning>();
		List<FlightGate> gates = InOrder(course);
		for (int i = 1; i < gates.Count; i++)
		{
			double apartM = Vec.Distance(At(gates[i - 1]), At(gates[i])) * 1000;
			double reach = Reach(gates[i - 1]) + Reach(gates[i]);
			if (apartM < reach) warnings.Add(new CourseWarning("overlap", $"{gates[i - 1].Name} → {gates[i].Name}", $"these gates overlap ({apartM:0} m apart)"));
			else if (apartM < minApartM) warnings.Add(new CourseWarning("close", $"{gates[i - 1].Name} → {gates[i].Name}", $"only {apartM:0} m apart (less than {minApartM:0} m)"));
		}
		for (int i = 1; i + 1 < gates.Count; i++)
		{
			double a = SurfaceNavigation.Between(At(gates[i - 1]), At(gates[i]), radiusKm).HeadingDegrees;
			double b = SurfaceNavigation.Between(At(gates[i]), At(gates[i + 1]), radiusKm).HeadingDegrees;
			double turn = Math.Abs(MapTools.Signed(b - a));
			if (turn > sharpestTurnDeg) warnings.Add(new CourseWarning("turn", gates[i].Name, $"a {turn:0}° turn: nearly back on itself"));
		}
		var ceilings = course.Limits.Where(l => l.Kind == LimitKinds.Ceiling).ToList();
		foreach (HeightLimit floor in course.Limits.Where(l => l.Kind == LimitKinds.Floor))
			foreach (HeightLimit ceiling in ceilings)
			{
				double apartKm = SurfaceNavigation.Between(new Vec3(floor.X, floor.Y, floor.Z), new Vec3(ceiling.X, ceiling.Y, ceiling.Z), radiusKm).SurfaceKm;
				if (apartKm * 1000 > floor.RadiusM + ceiling.RadiusM) continue;
				double floorH = LimitHeightM(floor, radiusKm), ceilingH = LimitHeightM(ceiling, radiusKm);
				if (ceilingH <= floorH) warnings.Add(new CourseWarning("limits", $"{ceiling.Name} / {floor.Name}", $"the ceiling ({ceilingH:0} m) is below the floor ({floorH:0} m) where they overlap"));
			}
		return warnings;
	}

	/// <summary>How far a gate reaches from its centre (a sphere's radius, or half a plane's width).</summary>
	private static double Reach(FlightGate g) => g.Shape == GateShapes.Sphere ? g.RadiusM : g.WidthM / 2;

	/// <summary>A height limit's height above the body's radius, in metres (its point's height plus its offset).</summary>
	public static double LimitHeightM(HeightLimit l, double radiusKm) => (Vec.Length(new Vec3(l.X, l.Y, l.Z)) - radiusKm) * 1000 + l.OffsetM;

	/// <summary>
	/// Where the straight line between gates comes closer to the ground than <paramref name="marginM"/>, sampled about every
	/// <paramref name="stepKm"/>; one warning per gap between gates, at its lowest point.
	/// </summary>
	public static List<ClearanceWarning> Clearance(FlightCourse course, double radiusKm, GroundHeight ground, double marginM = 30, double stepKm = 0.05)
	{
		var warnings = new List<ClearanceWarning>();
		List<FlightGate> gates = InOrder(course);
		double along = 0;
		for (int i = 1; i < gates.Count; i++)
		{
			Vec3 a = At(gates[i - 1]), b = At(gates[i]);
			double legKm = Vec.Distance(a, b);
			int steps = Math.Max(2, (int)Math.Ceiling(legKm / stepKm));
			ClearanceWarning? worst = null;
			for (int s = 0; s <= steps; s++)
			{
				double t = (double)s / steps;
				Vec3 p = new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);
				if (ground(p) is not { } g) continue;
				double clear = (Vec.Length(p) - radiusKm) * 1000 - g;
				if (clear < marginM && (worst == null || clear < worst.ClearanceM)) worst = new ClearanceWarning(i - 1, i, along + legKm * t, clear, p);
			}
			if (worst != null) warnings.Add(worst);
			along += legKm;
		}
		return warnings;
	}

	/// <summary>The profile under the course: the line's height and the ground beneath it, gate to gate.</summary>
	public static HeightProfile Profile(FlightCourse course, double radiusKm, GroundHeight? ground) =>
		MapTools.Profile(InOrder(course).Select(At).ToList(), radiusKm, ground);

	/// <summary>
	/// A suggested racing line: at each gate the radius of the turn through it (from the circle through the gates before and
	/// after), the bank angle for a coordinated turn at the speed it allows, and that speed - limited by the ship's top
	/// speed and how many g it can pull sideways. Also an estimated lap time, flying each leg at the slower of its two ends.
	/// </summary>
	public static (List<LineGate> Gates, double LapSeconds) RacingLine(FlightCourse course, double topSpeedMs = 220, double maxLateralG = 4, double gravityMs2 = 9.81)
	{
		List<FlightGate> gates = InOrder(course);
		var line = new List<LineGate>();
		for (int i = 0; i < gates.Count; i++)
		{
			double radiusM = i == 0 || i == gates.Count - 1 ? double.PositiveInfinity : TurnRadiusKm(At(gates[i - 1]), At(gates[i]), At(gates[i + 1])) * 1000;
			double speed = Math.Min(topSpeedMs, double.IsInfinity(radiusM) ? topSpeedMs : Math.Sqrt(maxLateralG * gravityMs2 * radiusM));
			double bank = double.IsInfinity(radiusM) ? 0 : Math.Atan(speed * speed / (radiusM * gravityMs2)) * 180 / Math.PI;
			line.Add(new LineGate(i, radiusM, bank, speed));
		}
		double seconds = 0;
		for (int i = 1; i < gates.Count; i++)
			seconds += Vec.Distance(At(gates[i - 1]), At(gates[i])) * 1000 / Math.Max(1, Math.Min(line[i - 1].SpeedMs, line[i].SpeedMs));
		return (line, seconds);
	}

	/// <summary>The radius of the circle through three points, in km (infinite when they're in a line).</summary>
	public static double TurnRadiusKm(Vec3 a, Vec3 b, Vec3 c)
	{
		double ab = Vec.Distance(a, b), bc = Vec.Distance(b, c), ca = Vec.Distance(c, a);
		double s = (ab + bc + ca) / 2, area = Math.Sqrt(Math.Max(0, s * (s - ab) * (s - bc) * (s - ca)));
		return area < 1e-12 ? double.PositiveInfinity : ab * bc * ca / (4 * area);
	}
}
