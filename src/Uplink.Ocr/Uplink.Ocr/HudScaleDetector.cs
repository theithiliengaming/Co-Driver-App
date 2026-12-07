using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Uplink.Ocr;

public static class HudScaleDetector
{
	public static HudDetectionResult Detect(float[] luma, int width, int height, Func<double, IReadOnlyList<GlyphAtlas>> renderingsNear, double maxScale = 3.0)
	{
		IReadOnlyList<PitchCandidate> readOnlyList = HudPitch.Candidates(luma, width, height, 0.95, maxScale);
		if (readOnlyList.Count == 0)
		{
			return new HudDetectionResult(null, "no repeating pattern of bright columns in the region - is the HUD on screen?", readOnlyList, 0);
		}
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		int decodes = 0;
		foreach (double scale in ScalesToTry(readOnlyList, maxScale))
		{
			if (!list.Any((double t) => Math.Abs(t - scale) < 0.02))
			{
				list.Add(scale);
				if (decodes >= 5000)
				{
					list2.Add($"gave up after {decodes} decodes");
					break;
				}
				HudDetection hudDetection = TryScale(luma, width, height, scale, renderingsNear, ref decodes, out string reason);
				if ((object)hudDetection != null)
				{
					return new HudDetectionResult(hudDetection, $"scale {Fmt(hudDetection.Scale)} (pitch {Fmt(hudDetection.Pitch)} px), CamDir line read as \"{hudDetection.Reading}\"", readOnlyList, decodes);
				}
				list2.Add(Fmt(scale) + ": " + reason);
			}
		}
		return new HudDetectionResult(null, "no candidate scale read as a HUD - " + string.Join("; ", list2), readOnlyList, decodes);
	}

	private static IEnumerable<double> ScalesToTry(IReadOnlyList<PitchCandidate> candidates, double maxScale)
	{
		double floor = candidates[0].Power * 0.5;
		foreach (PitchCandidate item in candidates.Where((PitchCandidate c) => c.Power >= floor))
		{
			yield return Math.Max(1.0, item.Scale);
		}
		for (int k = 2; k <= 3; k++)
		{
			if (candidates[0].Scale * (double)k <= maxScale)
			{
				yield return candidates[0].Scale * (double)k;
			}
		}
	}

	private static HudDetection? TryScale(float[] luma, int w, int h, double scale, Func<double, IReadOnlyList<GlyphAtlas>> renderingsNear, ref int decodes, out string reason)
	{
		IReadOnlyList<GlyphAtlas> readOnlyList = renderingsNear(scale);
		if (readOnlyList.Count == 0)
		{
			reason = "no atlas for this scale";
			return null;
		}
		FontGeometry geometry = readOnlyList[0].Geometry;
		int num = (int)Math.Round(535.0 * scale);
		List<int> list = TextRows(luma, w, h, Math.Max(0, w - num), geometry.AscentAboveBaseline, 7.5 * scale, 3);
		if (list.Count == 0)
		{
			reason = "no line of text found";
			return null;
		}
		List<string> list2 = new List<string>();
		foreach (int item in list)
		{
			if (decodes >= 5000)
			{
				break;
			}
			HudDetection hudDetection = TryRow(luma, w, h, scale, readOnlyList, num, item, ref decodes, out string reason2);
			if ((object)hudDetection != null)
			{
				reason = "";
				return hudDetection;
			}
			list2.Add((list.Count == 1) ? reason2 : $"line at row {item}: {reason2}");
		}
		reason = string.Join("; ", list2);
		return null;
	}

	private static HudDetection? TryRow(float[] luma, int w, int h, double scale, IReadOnlyList<GlyphAtlas> renderings, int boxWidth, int inkTop, ref int decodes, out string reason)
	{
		GlyphAtlas glyphAtlas = renderings[0];
		FontGeometry g = glyphAtlas.Geometry;
		int num = LastInkColumn(luma, w, inkTop, Math.Min(h, inkTop + g.AscentAboveBaseline));
		int num2 = Math.Min(w, num + (int)Math.Round(2.0 * scale));
		int num3 = Math.Max(0, num2 - boxWidth);
		int boxW = num2 - num3;
		int[] baselineRows = new int[4] { 0, -1, 1, -2 }.Select((int d) => inkTop + g.AscentAboveBaseline + d).ToArray();
		double num4 = 7.5 * scale;
		(int, LineDecode)? tuple = BestBand(luma, w, h, num3, boxW, glyphAtlas.WithPitch(num4), baselineRows, 0.25, HasOrientationLiteral, ref decodes);
		if (!tuple.HasValue)
		{
			reason = "no CamDir: or FStop: at any origin, so it is not the orientation line";
			return null;
		}
		GlyphAtlas glyphAtlas2 = ChooseRendering(luma, w, h, num3, boxW, renderings, tuple.Value, num4, ref decodes);
		double num5 = FitPitch(luma, w, h, num3, boxW, glyphAtlas2, tuple.Value, num4, ref decodes);
		GlyphAtlas atlas = glyphAtlas2.WithPitch(num5);
		(int, LineDecode)? tuple2 = BestBand(luma, w, h, num3, boxW, atlas, baselineRows, 0.125, IsCamDir, ref decodes);
		if (!tuple2.HasValue)
		{
			reason = "it does not read as CamDir: at a pitch of " + Fmt(num5) + " px";
			return null;
		}
		(int, LineDecode) value = tuple2.Value;
		int item = value.Item1;
		LineDecode item2 = value.Item2;
		reason = "";
		return new HudDetection(num5 / 7.5, num5, item, item2.Baseline, item2.X0, num3, num2, item2.Text, atlas);
	}

	private static (int Top, LineDecode Decode)? BestBand(float[] luma, int w, int h, int boxLeft, int boxW, GlyphAtlas atlas, int[] baselineRows, double x0Step, Func<LineDecode, bool> accept, ref int decodes)
	{
		FontGeometry geometry = atlas.Geometry;
		(int, LineDecode)? result = null;
		foreach (int baselineRow in baselineRows)
		{
			if (!Band(geometry, baselineRow, h, out var top, out var baseline))
			{
				continue;
			}
			LineImage image = Image(luma, w, boxLeft, boxW, top, baseline, geometry);
			LineDecoder lineDecoder = new LineDecoder(atlas, HudLine.Orientation, baseline, 0.0);
			for (double num = 0.0; num < atlas.Pitch - 1E-09; num += x0Step)
			{
				LineDecode lineDecode = lineDecoder.Decode(image, num);
				decodes++;
				if (lineDecode.Parsed && accept(lineDecode) && (!result.HasValue || PerSlot(lineDecode) > PerSlot(result.Value.Item2)))
				{
					result = (top, lineDecode);
				}
			}
		}
		return result;
	}

	private static GlyphAtlas ChooseRendering(float[] luma, int w, int h, int boxLeft, int boxW, IReadOnlyList<GlyphAtlas> renderings, (int Top, LineDecode Decode) at, double pitch0, ref int decodes)
	{
		if (renderings.Count == 1)
		{
			return renderings[0];
		}
		int num = at.Top + at.Decode.Baseline;
		GlyphAtlas result = renderings[0];
		double num2 = -1.0 / 0.0;
		foreach (GlyphAtlas rendering in renderings)
		{
			(int, LineDecode)? tuple = BestBand(luma, w, h, boxLeft, boxW, rendering.WithPitch(pitch0), new int[1] { num }, 0.25, (LineDecode _) => true, ref decodes);
			if (tuple.HasValue)
			{
				(int, LineDecode) valueOrDefault = tuple.GetValueOrDefault();
				if (PerSlot(valueOrDefault.Item2) > num2)
				{
					num2 = PerSlot(valueOrDefault.Item2);
					result = rendering;
				}
			}
		}
		return result;
	}

	private static double FitPitch(float[] luma, int w, int h, int boxLeft, int boxW, GlyphAtlas rendering, (int Top, LineDecode Decode) at, double pitch0, ref int decodes)
	{
		FontGeometry geometry = rendering.Geometry;
		LineImage lineImage = Image(luma, w, boxLeft, boxW, at.Top, at.Decode.Baseline, geometry);
		double num = pitch0;
		double num2 = -1.0 / 0.0;
		double num3 = 0.004 * pitch0;
		for (double num4 = pitch0 - num3; num4 <= pitch0 + num3 + 1E-09; num4 += 0.01)
		{
			LineDecoder lineDecoder = new LineDecoder(rendering.WithPitch(num4), HudLine.Orientation, at.Decode.Baseline, 0.0);
			for (double num5 = 0.0; num5 < num4 - 1E-09; num5 += 0.25)
			{
				LineDecode lineDecode = lineDecoder.Decode(lineImage, num5);
				decodes++;
				if (lineDecode.Parsed && PerSlot(lineDecode) > num2)
				{
					num2 = PerSlot(lineDecode);
					num = num4;
				}
			}
		}
		GlyphAtlas atlas = rendering.WithPitch(num);
		List<(LineImage, HudLine, int, double, int)> list = new List<(LineImage, HudLine, int, double, int)>();
		(double, int)? tuple = BestOrigin(atlas, lineImage, HudLine.Orientation, at.Decode.Baseline, ref decodes);
		if (tuple.HasValue)
		{
			(double, int) valueOrDefault = tuple.GetValueOrDefault();
			list.Add((lineImage, HudLine.Orientation, at.Decode.Baseline, valueOrDefault.Item1, valueOrDefault.Item2));
		}
		int num6 = at.Top + at.Decode.Baseline;
		double num7 = num * new HudLayout().LinePitch / 7.5;
		for (int i = 1; i <= 3; i++)
		{
			int baselineRow = num6 + (int)Math.Floor((double)i * num7 + 0.5);
			if (!Band(geometry, baselineRow, h, out var top, out var baseline))
			{
				break;
			}
			LineImage lineImage2 = Image(luma, w, boxLeft, boxW, top, baseline, geometry);
			tuple = BestOrigin(atlas, lineImage2, HudLine.Local, baseline, ref decodes);
			if (tuple.HasValue)
			{
				(double, int) valueOrDefault2 = tuple.GetValueOrDefault();
				list.Add((lineImage2, HudLine.Local, baseline, valueOrDefault2.Item1, valueOrDefault2.Item2));
			}
		}
		if (list.Count == 0)
		{
			return num;
		}
		double result = num;
		double num8 = -1.0 / 0.0;
		for (double num9 = num - 0.01; num9 <= num + 0.01 + 1E-09; num9 += 0.0025)
		{
			GlyphAtlas atlas2 = rendering.WithPitch(num9);
			double num10 = 0.0;
			bool flag = true;
			foreach (var item in list)
			{
				LineDecoder lineDecoder2 = new LineDecoder(atlas2, item.Item2, item.Item3, 0.0);
				double num11 = item.Item4 + (double)item.Item5 * (num - num9);
				double num12 = -1.0 / 0.0;
				for (double num13 = -0.375; num13 <= 0.375000001; num13 += 0.125)
				{
					double num14 = num11 + num13;
					num14 -= Math.Floor(num14 / num9) * num9;
					LineDecode lineDecode2 = lineDecoder2.Decode(item.Item1, num14);
					decodes++;
					if (lineDecode2.Parsed)
					{
						num12 = Math.Max(num12, PerSlot(lineDecode2));
					}
				}
				if (double.IsNegativeInfinity(num12))
				{
					flag = false;
					break;
				}
				num10 += num12;
			}
			if (flag && num10 > num8)
			{
				num8 = num10;
				result = num9;
			}
		}
		return result;
	}

	private static (double X0, int Slots)? BestOrigin(GlyphAtlas atlas, LineImage image, HudLine line, int baseline, ref int decodes)
	{
		LineDecoder lineDecoder = new LineDecoder(atlas, line, baseline, 0.0);
		(double, int, double)? tuple = null;
		for (double num = 0.0; num < atlas.Pitch - 1E-09; num += 0.125)
		{
			LineDecode lineDecode = lineDecoder.Decode(image, num);
			decodes++;
			if (lineDecode.Parsed && (!tuple.HasValue || PerSlot(lineDecode) > tuple.Value.Item3))
			{
				tuple = (num, lineDecode.Slots, PerSlot(lineDecode));
			}
		}
		if (tuple.HasValue)
		{
			(double, int, double) valueOrDefault = tuple.GetValueOrDefault();
			return (valueOrDefault.Item1, valueOrDefault.Item2);
		}
		return null;
	}

	private static double PerSlot(LineDecode r)
	{
		if (r.Slots <= 0)
		{
			return -1.0 / 0.0;
		}
		return (double)r.Score / (double)r.Slots;
	}

	private static bool IsCamDir(LineDecode r)
	{
		if (r.Parsed)
		{
			return r.Variant.StartsWith("camdir=1", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool HasOrientationLiteral(LineDecode r)
	{
		if (r.Parsed)
		{
			if (!r.Variant.Contains("camdir=1", StringComparison.Ordinal))
			{
				return r.Variant.Contains("fstop=1", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	private static bool Band(FontGeometry g, int baselineRow, int height, out int top, out int baseline)
	{
		foreach (int item in g.Baselines.OrderBy((int b) => Math.Abs(b - g.Baselines[g.Baselines.Count / 2])))
		{
			int num = baselineRow - item;
			if (num >= 0 && num + g.CellHeight <= height)
			{
				top = num;
				baseline = item;
				return true;
			}
		}
		top = (baseline = 0);
		return false;
	}

	private static LineImage Image(float[] luma, int w, int left, int boxW, int top, int baseline, FontGeometry g)
	{
		float[] array = new float[boxW * g.CellHeight];
		for (int i = 0; i < g.CellHeight; i++)
		{
			Array.Copy(luma, (top + i) * w + left, array, i * boxW, boxW);
		}
		return LineImage.FromLuma(array, boxW, g.CellHeight, baseline, g);
	}

	private static List<int> TextRows(float[] luma, int w, int h, int fromX, int ascent, double pitch, int max)
	{
		int num = Math.Max(4, (int)((double)(w - fromX) / pitch / 4.0));
		int num2 = Math.Max(2, ascent / 2);
		List<int> list = new List<int>();
		int num3 = 0;
		for (int i = 0; i < h; i++)
		{
			if (list.Count >= max)
			{
				break;
			}
			int num4 = 0;
			for (int j = Math.Max(1, fromX); j < w; j++)
			{
				if (luma[i * w + j] >= 200f && luma[i * w + j - 1] < 200f)
				{
					num4++;
				}
			}
			num3 = ((num4 >= num) ? (num3 + 1) : 0);
			if (num3 == num2)
			{
				list.Add(i - num2 + 1);
			}
		}
		return list;
	}

	private static int LastInkColumn(float[] luma, int w, int y0, int y1)
	{
		for (int num = w - 1; num >= 0; num--)
		{
			for (int i = y0; i < y1; i++)
			{
				if (luma[i * w + num] >= 200f)
				{
					return num;
				}
			}
		}
		return w - 1;
	}

	private static string Fmt(double v)
	{
		return v.ToString("0.####", CultureInfo.InvariantCulture);
	}
}
