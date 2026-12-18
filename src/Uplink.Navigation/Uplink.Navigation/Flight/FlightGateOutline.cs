using System;
using System.Collections.Generic;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>What one gate or height limit looks like on the game: its outline on the screen.</summary>
public sealed record GateOutline(string Id, string Name, string Kind, IReadOnlyList<ScreenPoint> Points, ScreenPoint Centre, double DistanceKm, bool Next, bool Passed);

/// <summary>
/// Drawing flight-course gates on the game, the cheap way games do it. Timing still uses the real shapes (spheres,
/// planes, height limits); this is only how they look:
/// <list type="bullet">
/// <item>a <b>sphere</b> gate is its outline circle on a flat disc that always faces you, fixed on the gate's middle
/// (a "billboard"), so no 3D sphere is drawn;</item>
/// <item>a <b>plane</b> gate is its real rectangle (width × height, facing its heading);</item>
/// <item>a <b>ceiling or floor</b> is its circle at its height.</item>
/// </list>
/// </summary>
public static class FlightGateOutline
{
	public const int Segments = 40;

	/// <param name="toGlobal">Course coordinates to global, at the reading's time (local courses turn with their body).</param>
	public static IReadOnlyList<ScreenPoint> Sphere(Vec3 centre, double radiusM, Func<Vec3, Vec3> toGlobal, Vec3 cameraGlobal, double pitch, double roll, double yaw, double fov, int w, int h)
	{
		Vec3 c = toGlobal(centre);
		Vec3 d = Vec.Normalise(Vec.Sub(c, cameraGlobal));
		// Two directions across the line of sight: the disc faces you.
		Vec3 helper = Math.Abs(d.Z) < 0.9 ? new Vec3(0, 0, 1) : new Vec3(1, 0, 0);
		Vec3 u = Vec.Normalise(Cross(d, helper));
		Vec3 v = Cross(d, u);
		double r = radiusM / 1000.0;
		var list = new List<ScreenPoint>(Segments + 1);
		for (int i = 0; i <= Segments; i++)
		{
			double a = 2 * Math.PI * i / Segments;
			Vec3 p = Vec.Add(c, Vec.Add(Vec.Scale(u, r * Math.Cos(a)), Vec.Scale(v, r * Math.Sin(a))));
			list.Add(ScreenProjection.Project(cameraGlobal, p, pitch, roll, yaw, fov, w, h));
		}
		return list;
	}

	public static IReadOnlyList<ScreenPoint> Plane(FlightGate gate, bool local, Func<Vec3, Vec3> toGlobal, Vec3 cameraGlobal, double pitch, double roll, double yaw, double fov, int w, int h)
	{
		var (_, across, up) = FlightGeometry.PlaneAxes(gate, local);
		double hw = gate.WidthM / 2000.0, hh = gate.HeightM / 2000.0;
		var corners = new[] { (-hw, -hh), (hw, -hh), (hw, hh), (-hw, hh), (-hw, -hh) };
		var list = new List<ScreenPoint>();
		for (int k = 0; k < corners.Length - 1; k++)
		{
			// Each edge in a few steps, so it bends right when it runs past the side of the view.
			for (int s = 0; s < 8; s++)
			{
				double t = s / 8.0;
				double a = corners[k].Item1 + (corners[k + 1].Item1 - corners[k].Item1) * t;
				double b = corners[k].Item2 + (corners[k + 1].Item2 - corners[k].Item2) * t;
				Vec3 p = Vec.Add(gate.At, Vec.Add(Vec.Scale(across, a), Vec.Scale(up, b)));
				list.Add(ScreenProjection.Project(cameraGlobal, toGlobal(p), pitch, roll, yaw, fov, w, h));
			}
		}
		list.Add(list[0]);
		return list;
	}

	/// <summary>A ceiling or floor: its circle at its height (on a moon or planet).</summary>
	public static IReadOnlyList<ScreenPoint> Limit(HeightLimit limit, Func<Vec3, Vec3> toGlobal, Vec3 cameraGlobal, double pitch, double roll, double yaw, double fov, int w, int h)
	{
		double level = Vec.Length(limit.At) + limit.OffsetM / 1000.0;
		double r = limit.RadiusM / 1000.0;
		var list = new List<ScreenPoint>(Segments * 2 + 1);
		for (int i = 0; i <= Segments * 2; i++)
		{
			double a = 2 * Math.PI * i / (Segments * 2);
			Vec3 p = NavMapProjection.Unproject(limit.At, r * Math.Sin(a), r * Math.Cos(a), level);
			list.Add(ScreenProjection.Project(cameraGlobal, toGlobal(p), pitch, roll, yaw, fov, w, h));
		}
		return list;
	}

	private static Vec3 Cross(Vec3 a, Vec3 b) => new Vec3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
}
