using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class Vec
{
	public static Vec3 Add(Vec3 a, Vec3 b)
	{
		return new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	}

	public static Vec3 Sub(Vec3 a, Vec3 b)
	{
		return new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	}

	public static Vec3 Scale(Vec3 v, double k)
	{
		return new Vec3(v.X * k, v.Y * k, v.Z * k);
	}

	public static double Dot(Vec3 a, Vec3 b)
	{
		return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
	}

	public static double Length(Vec3 v)
	{
		return Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
	}

	public static double Distance(Vec3 a, Vec3 b)
	{
		return Length(Sub(a, b));
	}

	public static double LengthXY(Vec3 v)
	{
		return Math.Sqrt(v.X * v.X + v.Y * v.Y);
	}

	public static Vec3 Normalise(Vec3 v)
	{
		double num = Length(v);
		if (!(num > 0.0))
		{
			return default;
		}
		return Scale(v, 1.0 / num);
	}

	public static Vec3 RotateZ(Vec3 v, double degrees)
	{
		double num = degrees * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		return new Vec3(v.X * num2 - v.Y * num3, v.X * num3 + v.Y * num2, v.Z);
	}

	public static double Normalise360(double degrees)
	{
		double num = degrees % 360.0;
		if (!(num < 0.0))
		{
			return num;
		}
		return num + 360.0;
	}

	public static double NormaliseSigned(double degrees)
	{
		double num = degrees % 360.0;
		if (num > 180.0)
		{
			num -= 360.0;
		}
		if (num <= -180.0)
		{
			num += 360.0;
		}
		return num;
	}
}
