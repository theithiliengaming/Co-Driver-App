using System;
using System.Collections.Generic;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class ContainerAlignment
{
	public readonly record struct Observation(DateTime Utc, Vec3 GlobalKm, Vec3 LocalKm);

	public static bool CanUse(PositionSample sample, ContainerFrame frame)
	{
		Vec3? global = sample.Global;
		if (global.HasValue)
		{
			Vec3 valueOrDefault = global.GetValueOrDefault();
			global = sample.Local;
			if (global.HasValue)
			{
				Vec3 valueOrDefault2 = global.GetValueOrDefault();
				if (sample.Flags.HasFlag(SampleFlags.LayoutUnresolved))
				{
					return false;
				}
				if (sample.Flags.HasFlag(SampleFlags.NoContainer))
				{
					return false;
				}
				if (sample.Flags.HasFlag(SampleFlags.ZoneChanged))
				{
					return false;
				}
				string containerClassification = sample.ContainerClassification;
				if (containerClassification != null && containerClassification.Length > 0 && !string.Equals(containerClassification, frame.Classification, StringComparison.Ordinal))
				{
					return false;
				}
				if (!frame.FacingKnown)
				{
					return false;
				}
				if (Geodetic.NearPole(valueOrDefault2) || Vec.LengthXY(frame.RelativeKm(valueOrDefault)) < 1.0)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public static Vec3 CentreFrom(Observation o, ContainerFrame frame)
	{
		return Vec.Sub(o.GlobalKm, Vec.RotateZ(o.LocalKm, 0.0 - frame.AngleAt(o.Utc)));
	}

	public static double PhaseOffsetFrom(Observation o, ContainerFrame frame)
	{
		Vec3 vec = frame.RelativeKm(o.GlobalKm);
		return Vec.NormaliseSigned((Math.Atan2(o.LocalKm.Y, o.LocalKm.X) - Math.Atan2(vec.Y, vec.X)) * 180.0 / Math.PI - frame.AngleAt(o.Utc));
	}

	public static double ResidualMetres(Observation o, ContainerFrame frame)
	{
		return Vec.Distance(frame.GlobalToLocal(o.GlobalKm, o.Utc), o.LocalKm) * 1000.0;
	}

	public static AlignmentReport Measure(IReadOnlyList<Observation> window, ContainerFrame frame)
	{
		if (window.Count == 0)
		{
			return default;
		}
		List<Observation> list = new List<Observation>(window.Count);
		foreach (Observation item in window)
		{
			if (!Geodetic.NearPole(item.LocalKm) && !(Vec.LengthXY(frame.RelativeKm(item.GlobalKm)) < 1.0))
			{
				list.Add(item);
			}
		}
		int rejected = window.Count - list.Count;
		if (list.Count == 0)
		{
			return new AlignmentReport(0, 0.0, frame.CentreKm, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, rejected);
		}
		double[] array = new double[list.Count];
		double[] array2 = new double[list.Count];
		double[] array3 = new double[list.Count];
		double[] array4 = new double[list.Count];
		double[] array5 = new double[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = ResidualMetres(list[i], frame);
			array2[i] = PhaseOffsetFrom(list[i], frame);
			Vec3 vec = CentreFrom(list[i], frame);
			array3[i] = vec.X;
			array4[i] = vec.Y;
			array5[i] = vec.Z;
		}
		Vec3 vec2 = new Vec3(Median(array3), Median(array4), Median(array5));
		double centreSpreadMetres = Math.Sqrt(Mad(array3) * Mad(array3) + Mad(array4) * Mad(array4) + Mad(array5) * Mad(array5)) * 1000.0;
		int num = list.Count / 3;
		double centreAgreementMetres = 0.0;
		double driftDegrees = 0.0;
		if (num >= 2)
		{
			Vec3 a = CentreOf(list, 0, num, frame);
			Vec3 b = CentreOf(list, list.Count - num, num, frame);
			centreAgreementMetres = Vec.Distance(a, b) * 1000.0;
			driftDegrees = MedianPhase(list, list.Count - num, num, frame) - MedianPhase(list, 0, num, frame);
		}
		return new AlignmentReport(list.Count, Median(array), vec2, centreSpreadMetres, Vec.Distance(vec2, frame.CentreKm) * 1000.0, Median(array2), Mad(array2), driftDegrees, centreAgreementMetres, rejected);
	}

	private static Vec3 CentreOf(List<Observation> s, int from, int count, ContainerFrame f)
	{
		double[] array = new double[count];
		double[] array2 = new double[count];
		double[] array3 = new double[count];
		for (int i = 0; i < count; i++)
		{
			Vec3 vec = CentreFrom(s[from + i], f);
			array[i] = vec.X;
			array2[i] = vec.Y;
			array3[i] = vec.Z;
		}
		return new Vec3(Median(array), Median(array2), Median(array3));
	}

	private static double MedianPhase(List<Observation> s, int from, int count, ContainerFrame f)
	{
		double[] array = new double[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = PhaseOffsetFrom(s[from + i], f);
		}
		return Median(array);
	}

	internal static double Median(double[] values)
	{
		if (values.Length == 0)
		{
			return 0.0;
		}
		double[] array = (double[])values.Clone();
		Array.Sort(array);
		return array[array.Length / 2];
	}

	internal static double Mad(double[] values)
	{
		if (values.Length == 0)
		{
			return 0.0;
		}
		double num = Median(values);
		double[] array = new double[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			array[i] = Math.Abs(values[i] - num);
		}
		return Median(array);
	}
}
