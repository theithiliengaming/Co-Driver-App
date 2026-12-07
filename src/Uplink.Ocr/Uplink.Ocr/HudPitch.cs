using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Ocr;

public static class HudPitch
{
	public static IReadOnlyList<PitchCandidate> Candidates(float[] luma, int width, int height, double minScale = 0.95, double maxScale = 3.0, int count = 4)
	{
		double[] profile = ColumnInk(luma, width, height);
		int num = (int)Math.Floor((maxScale - minScale) / 0.002) + 1;
		double[] power = new double[num];
		for (int i = 0; i < num; i++)
		{
			power[i] = Power(profile, 7.5 * (minScale + (double)i * 0.002));
		}
		List<int> list = new List<int>();
		for (int j = 1; j < num - 1; j++)
		{
			if (power[j] > 0.0 && power[j] >= power[j - 1] && power[j] >= power[j + 1])
			{
				list.Add(j);
			}
		}
		return (from num2 in list.OrderByDescending((int num2) => power[num2]).Take(count)
			select Refine(profile, minScale + (double)num2 * 0.002) into c
			orderby c.Power descending
			select c).ToArray();
	}

	private static PitchCandidate Refine(double[] profile, double scale)
	{
		double scale2 = scale;
		double num = Power(profile, 7.5 * scale);
		for (double num2 = scale - 0.002; num2 <= scale + 0.002 + 1E-12; num2 += 0.0001)
		{
			double num3 = Power(profile, 7.5 * num2);
			if (num3 > num)
			{
				num = num3;
				scale2 = num2;
			}
		}
		return new PitchCandidate(scale2, num);
	}

	private static double[] ColumnInk(float[] luma, int width, int height)
	{
		double[] array = new double[width];
		for (int i = 0; i < height; i++)
		{
			int num = i * width;
			for (int j = 0; j < width; j++)
			{
				if (luma[num + j] >= 200f)
				{
					array[j]++;
				}
			}
		}
		return array;
	}

	public static double Power(double[] profile, double period)
	{
		double num = 0.0;
		foreach (double num2 in profile)
		{
			num += num2;
		}
		num /= (double)profile.Length;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = Math.PI * 2.0 / period;
		for (int j = 0; j < profile.Length; j++)
		{
			double num7 = profile[j] - num;
			(double Sin, double Cos) tuple = Math.SinCos(num6 * (double)j);
			double item = tuple.Sin;
			double item2 = tuple.Cos;
			num3 += num7 * item2;
			num4 -= num7 * item;
			num5 += num7 * num7;
		}
		if (!(num5 > 0.0))
		{
			return 0.0;
		}
		return Math.Sqrt(num3 * num3 + num4 * num4) / Math.Sqrt(num5 * (double)profile.Length);
	}
}
