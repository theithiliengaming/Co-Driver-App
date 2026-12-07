using System;

namespace Uplink.Contracts;

public sealed class GateGeometry
{
	private static class Vec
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
			return Math.Sqrt(Dot(v, v));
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
	}

	public string Id { get; }

	public string Name { get; }

	public Vec3 CentreKm { get; }

	public Vec3 Normal { get; }

	public Vec3 Across { get; }

	public Vec3 Up { get; }

	public double WidthM { get; }

	public double HeightM { get; }

	private GateGeometry(string id, string name, Vec3 centreKm, Vec3 normal, Vec3 across, Vec3 up, double widthM, double heightM)
	{
		Id = id;
		Name = name;
		CentreKm = centreKm;
		Normal = normal;
		Across = across;
		Up = up;
		WidthM = widthM;
		HeightM = heightM;
	}

	public static GateGeometry? From(MapPoint point)
	{
		MapGate gate = point.Gate;
		if ((object)gate != null)
		{
			double[] localKm = point.LocalKm;
			if (localKm != null && localKm.Length == 3)
			{
				Vec3 vec = new Vec3(localKm[0], localKm[1], localKm[2]);
				Vec3 up = Vec.Normalise(vec);
				Vec3 v = Vec.Normalise(new Vec3(0.0 - up.Y, up.X, 0.0));
				if (Vec.Length(v) < 1E-09)
				{
					return null;
				}
				Vec3 v2 = new Vec3(up.Y * v.Z - up.Z * v.Y, up.Z * v.X - up.X * v.Z, up.X * v.Y - up.Y * v.X);
				double num = gate.HeadingDeg * Math.PI / 180.0;
				Vec3 normal = Vec.Add(Vec.Scale(v2, Math.Cos(num)), Vec.Scale(v, Math.Sin(num)));
				Vec3 across = Vec.Sub(Vec.Scale(v, Math.Cos(num)), Vec.Scale(v2, Math.Sin(num)));
				return new GateGeometry(point.Id, point.Name, vec, normal, across, up, gate.WidthM, gate.HeightM);
			}
		}
		return null;
	}

	public GateCrossing? Crossed(Vec3 fromKm, DateTime fromUtc, Vec3 toKm, DateTime toUtc)
	{
		double num = Vec.Dot(Vec.Sub(fromKm, CentreKm), Normal);
		double num2 = Vec.Dot(Vec.Sub(toKm, CentreKm), Normal);
		if (!(num < 0.0) || !(num2 >= 0.0))
		{
			return null;
		}
		double num3 = num / (num - num2);
		Vec3 a = Vec.Sub(Vec.Add(fromKm, Vec.Scale(Vec.Sub(toKm, fromKm), num3)), CentreKm);
		double num4 = Vec.Dot(a, Across) * 1000.0;
		double num5 = Vec.Dot(a, Up) * 1000.0;
		if (Math.Abs(num4) > WidthM / 2.0 || Math.Abs(num5) > HeightM / 2.0)
		{
			return null;
		}
		long value = (long)Math.Round((double)(toUtc - fromUtc).Ticks * num3);
		return new GateCrossing(fromUtc.AddTicks(value), num4, num5);
	}
}
