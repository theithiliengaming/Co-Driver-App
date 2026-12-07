using System;

namespace Uplink.Ocr;

public sealed class LineImage
{
	public int Width { get; }

	public int Height { get; }

	public float[] Luma { get; }

	public float[] Background { get; }

	private LineImage(int w, int h, float[] luma, float[] bg)
	{
		Width = w;
		Height = h;
		Luma = luma;
		Background = bg;
	}

	public static LineImage FromLuma(float[] luma, int w, int h, int baseline, FontGeometry geometry, int smooth = 9)
	{
		return new LineImage(w, h, luma, EstimateBackground(luma, w, h, baseline, geometry, smooth));
	}

	public static float[] LumaFromBgra(ReadOnlySpan<byte> bgra, int stride, int x, int y, int w, int h)
	{
		float[] array = new float[w * h];
		for (int i = 0; i < h; i++)
		{
			int num = (y + i) * stride + x * 4;
			int num2 = i * w;
			int num3 = 0;
			while (num3 < w)
			{
				byte b = bgra[num];
				byte b2 = bgra[num + 1];
				byte b3 = bgra[num + 2];
				byte b4 = ((b > b2) ? b : b2);
				array[num2 + num3] = (int)((b4 > b3) ? b4 : b3);
				num3++;
				num += 4;
			}
		}
		return array;
	}

	public static void LumaFromBgraInto(ReadOnlySpan<byte> bgra, int stride, int x, int y, int w, int h, float[] destination)
	{
		if (destination.Length < w * h)
		{
			throw new ArgumentException($"destination holds {destination.Length} floats, need {w * h}");
		}
		for (int i = 0; i < h; i++)
		{
			int num = (y + i) * stride + x * 4;
			int num2 = i * w;
			int num3 = 0;
			while (num3 < w)
			{
				byte b = bgra[num];
				byte b2 = bgra[num + 1];
				byte b3 = bgra[num + 2];
				byte b4 = ((b > b2) ? b : b2);
				destination[num2 + num3] = (int)((b4 > b3) ? b4 : b3);
				num3++;
				num += 4;
			}
		}
	}

	public static float[] EstimateBackground(float[] luma, int w, int h, int baseline, FontGeometry geometry, int smooth)
	{
		int num = baseline - geometry.AscentAboveBaseline;
		int num2 = baseline + geometry.ShadowBelowBaseline;
		float[] array = new float[w];
		float[] array2 = new float[w];
		bool flag = num > 0;
		bool flag2 = num2 + 1 < h;
		if (flag)
		{
			ColumnMedian(luma, w, 0, Math.Min(num, h), array);
		}
		if (flag2)
		{
			ColumnMedian(luma, w, Math.Max(num2 + 1, 0), h, array2);
		}
		if (!flag && !flag2)
		{
			for (int i = 0; i < w; i++)
			{
				float num3 = 3.4028235E+38f;
				for (int j = 0; j < h; j++)
				{
					num3 = Math.Min(num3, luma[j * w + i]);
				}
				array[i] = (array2[i] = num3);
			}
		}
		else if (!flag)
		{
			Array.Copy(array2, array, w);
		}
		else if (!flag2)
		{
			Array.Copy(array, array2, w);
		}
		if (smooth > 1)
		{
			BoxSmooth(array, smooth);
			BoxSmooth(array2, smooth);
		}
		float[] array3 = new float[w * h];
		for (int k = 0; k < h; k++)
		{
			float num4 = ((h > 1) ? ((float)k / (float)(h - 1)) : 0f);
			int num5 = k * w;
			for (int l = 0; l < w; l++)
			{
				array3[num5 + l] = (1f - num4) * array[l] + num4 * array2[l];
			}
		}
		return array3;
	}

	private static void ColumnMedian(float[] luma, int w, int y0, int y1, float[] outCol)
	{
		int num = y1 - y0;
		float[] array = new float[num];
		for (int i = 0; i < w; i++)
		{
			for (int j = 0; j < num; j++)
			{
				array[j] = luma[(y0 + j) * w + i];
			}
			Array.Sort(array);
			outCol[i] = ((num % 2 == 1) ? array[num / 2] : (0.5f * (array[num / 2 - 1] + array[num / 2])));
		}
	}

	private static void BoxSmooth(float[] a, int k)
	{
		int num = a.Length;
		int num2 = k / 2;
		float[] array = (float[])a.Clone();
		for (int i = 0; i < num; i++)
		{
			float num3 = 0f;
			int num4 = 0;
			for (int j = i - num2; j <= i + num2; j++)
			{
				if (j >= 0 && j < num)
				{
					num3 += array[j];
					num4++;
				}
			}
			a[i] = num3 / (float)num4;
		}
	}
}
