using System;
using System.Collections.Generic;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>
/// The Route Map as a globe: the body seen from far above <c>centre</c>, north up (orthographic). Everything is local to
/// the same body, in km; the globe's own radius is the centre's distance from the body's middle.
/// </summary>
public static class GlobeProjection
{
	/// <summary>Where a point is seen: km right and up of the globe's middle, and whether it is on the side facing you.</summary>
	public static (double Right, double Up, bool Front) Project(Vec3 centre, Vec3 point)
	{
		double r = Vec.Length(centre);
		if (r <= 0) return (0, 0, true);
		Vec3 up = Vec.Scale(centre, 1.0 / r);
		(Vec3 east, Vec3 north) = NavMapProjection.Axes(up);
		return (Vec.Dot(point, east), Vec.Dot(point, north), Vec.Dot(point, up) >= 0.0);
	}

	/// <summary>The spot on the near side at <paramref name="right"/> / <paramref name="up"/> km, at <paramref name="radiusKm"/>; null off the globe.</summary>
	public static Vec3? Unproject(Vec3 centre, double right, double up, double radiusKm)
	{
		double r = Vec.Length(centre), d2 = right * right + up * up;
		if (r <= 0 || d2 > radiusKm * radiusKm) return null;
		Vec3 u = Vec.Scale(centre, 1.0 / r);
		(Vec3 east, Vec3 north) = NavMapProjection.Axes(u);
		return Vec.Add(Vec.Add(Vec.Scale(east, right), Vec.Scale(north, up)), Vec.Scale(u, Math.Sqrt(radiusKm * radiusKm - d2)));
	}

	/// <summary>The way over the ground from <paramref name="a"/> to <paramref name="b"/>, ends included, in steps of at most <paramref name="stepDeg"/>.</summary>
	public static List<Vec3> Arc(Vec3 a, Vec3 b, double stepDeg = 2.0)
	{
		double la = Vec.Length(a), lb = Vec.Length(b);
		if (la <= 0 || lb <= 0) return new List<Vec3> { a, b };
		Vec3 ua = Vec.Scale(a, 1.0 / la), ub = Vec.Scale(b, 1.0 / lb);
		double angle = Math.Acos(Math.Clamp(Vec.Dot(ua, ub), -1.0, 1.0)), sin = Math.Sin(angle);
		int steps = Math.Max(1, (int)Math.Ceiling(angle * 180.0 / Math.PI / stepDeg));
		var list = new List<Vec3>(steps + 1) { a };
		for (int i = 1; i < steps && sin > 1e-9; i++)
		{
			double t = (double)i / steps, r = la + (lb - la) * t;
			list.Add(Vec.Add(Vec.Scale(ua, Math.Sin((1 - t) * angle) / sin * r), Vec.Scale(ub, Math.Sin(t * angle) / sin * r)));
		}
		list.Add(b);
		return list;
	}

	/// <summary>A place at this latitude and longitude (degrees, as the body's own axes have them).</summary>
	public static Vec3 Place(double latDeg, double lonDeg, double radiusKm)
	{
		double la = latDeg * Math.PI / 180.0, lo = lonDeg * Math.PI / 180.0;
		return new Vec3(radiusKm * Math.Cos(la) * Math.Cos(lo), radiusKm * Math.Cos(la) * Math.Sin(lo), radiusKm * Math.Sin(la));
	}
}
