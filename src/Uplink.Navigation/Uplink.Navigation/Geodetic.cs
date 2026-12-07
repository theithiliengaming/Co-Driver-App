using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class Geodetic
{
	public static Geographic ToGeographic(Vec3 localKm, double radiusKm)
	{
		double longitudeDegrees = Math.Atan2(localKm.Y, localKm.X) * 180.0 / Math.PI;
		double latitudeDegrees = Math.Atan2(localKm.Z, Vec.LengthXY(localKm)) * 180.0 / Math.PI;
		double num = Vec.Length(localKm) - radiusKm;
		return new Geographic(latitudeDegrees, longitudeDegrees, num * 1000.0);
	}

	public static Vec3 ToLocal(Geographic g, double radiusKm)
	{
		double num = g.LatitudeDegrees * Math.PI / 180.0;
		double num2 = g.LongitudeDegrees * Math.PI / 180.0;
		double num3 = radiusKm + g.HeightMetres / 1000.0;
		return new Vec3(num3 * Math.Cos(num) * Math.Cos(num2), num3 * Math.Cos(num) * Math.Sin(num2), num3 * Math.Sin(num));
	}

	public static bool NearPole(Vec3 localKm, double toleranceKm = 1.0)
	{
		return Vec.LengthXY(localKm) < toleranceKm;
	}
}
