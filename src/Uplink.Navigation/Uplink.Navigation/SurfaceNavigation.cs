using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class SurfaceNavigation
{
	public static SurfaceFix Between(Vec3 fromLocalKm, Vec3 toLocalKm, double radiusKm)
	{
		double straightKm = Vec.Distance(fromLocalKm, toLocalKm);
		Geographic geographic = Geodetic.ToGeographic(fromLocalKm, radiusKm);
		Geographic geographic2 = Geodetic.ToGeographic(toLocalKm, radiusKm);
		double num = geographic.LatitudeDegrees * Math.PI / 180.0;
		double num2 = geographic2.LatitudeDegrees * Math.PI / 180.0;
		double num3 = num2 - num;
		double num4 = (geographic2.LongitudeDegrees - geographic.LongitudeDegrees) * Math.PI / 180.0;
		double num5 = Math.Sin(num3 / 2.0) * Math.Sin(num3 / 2.0) + Math.Cos(num) * Math.Cos(num2) * Math.Sin(num4 / 2.0) * Math.Sin(num4 / 2.0);
		double num6 = 2.0 * Math.Atan2(Math.Sqrt(num5), Math.Sqrt(1.0 - num5));
		double surfaceKm = radiusKm * num6;
		double y = Math.Sin(num4) * Math.Cos(num2);
		double x = Math.Cos(num) * Math.Sin(num2) - Math.Sin(num) * Math.Cos(num2) * Math.Cos(num4);
		double headingDegrees = Vec.Normalise360(Math.Atan2(y, x) * 180.0 / Math.PI);
		return new SurfaceFix(straightKm, surfaceKm, headingDegrees, geographic2.HeightMetres - geographic.HeightMetres);
	}

	public static double OpenSpace(Vec3 fromGlobalKm, Vec3 toGlobalKm)
	{
		return Vec.Distance(fromGlobalKm, toGlobalKm);
	}
}
