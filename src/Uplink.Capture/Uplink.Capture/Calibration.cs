using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Uplink.Ocr;

namespace Uplink.Capture;

public static class Calibration
{
	public static bool Run(IRoiCapture capture, GlyphAtlas atlas, HudLayout layout, int frames, out string report)
	{
		CalibrationCost cost;
		return Run(capture, atlas, layout, frames, out report, out cost);
	}

	public static bool Run(IRoiCapture capture, GlyphAtlas atlas, HudLayout layout, int frames, out string report, out CalibrationCost cost, IReadOnlyList<int>? baselines = null, Action<string>? progress = null)
	{
		int decodes = 0;
		StringBuilder stringBuilder = new StringBuilder();
		List<(float[], int, int)> list = new List<(float[], int, int)>();
		StringBuilder stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		for (int i = 0; i < frames * 4; i++)
		{
			if (list.Count >= frames)
			{
				break;
			}
			CaptureResult captureResult = capture.Capture(out var bgra);
			if (!captureResult.Ok)
			{
				if (i == 0)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
					handler.AppendLiteral("  capture failed: ");
					handler.AppendFormatted(captureResult.Failure);
					stringBuilder3.AppendLine(ref handler);
				}
				if (capture.IsLive)
				{
					Thread.Sleep(50);
				}
				continue;
			}
			list.Add((LineImage.LumaFromBgra(bgra, captureResult.Stride, 0, 0, captureResult.Width, captureResult.Height), captureResult.Width, captureResult.Height));
			if (progress != null)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(22, 3, invariantCulture);
				handler2.AppendLiteral("frame ");
				handler2.AppendFormatted(list.Count);
				handler2.AppendLiteral(" of ");
				handler2.AppendFormatted(frames);
				handler2.AppendLiteral(" grabbed at ");
				handler2.AppendFormatted(DateTime.Now, "HH:mm:ss.fff");
				progress(string.Create(invariantCulture, ref handler2));
			}
			if (capture.IsLive)
			{
				Thread.Sleep(50);
			}
		}
		if (list.Count == 0)
		{
			report = stringBuilder.Append("  no frames captured").ToString();
			cost = new CalibrationCost(0, list.Count);
			return false;
		}
		List<(float[], int, int)> list2 = list.OrderBy(((float[] Luma, int W, int H) f) => AverageTopRows(f.Luma, f.W)).Take(frames).ToList();
		bool result = true;
		int num = 0;
		HudLine[] allLines = HudLayout.AllLines;
		for (int num2 = 0; num2 < allLines.Length; num2++)
		{
			HudLine line = allLines[num2];
			progress?.Invoke($"searching the grid of the {line.ToString().ToLowerInvariant()} line ({++num} of {HudLayout.AllLines.Length}) on {list2.Count} frames");
			int num3 = layout.YOf(line);
			Dictionary<(int, int, double), int> dictionary = new Dictionary<(int, int, double), int>();
			Dictionary<int, LineDecoder> dictionary2 = (baselines ?? atlas.Geometry.Baselines).ToDictionary((int bl) => bl, (int bl) => new LineDecoder(atlas, line, bl, 0.0));
			foreach (var item in list2)
			{
				(int, int, double) best = default;
				float bestScore = -1f / 0f;
				for (int num4 = Math.Max(0, num3 - 3); num4 <= num3 + 3 && num4 + layout.LineHeight <= item.Item3; num4++)
				{
					float[] array = new float[layout.Width * layout.LineHeight];
					for (int num5 = 0; num5 < layout.LineHeight; num5++)
					{
						Array.Copy(item.Item1, (num4 + num5) * item.Item2, array, num5 * layout.Width, layout.Width);
					}
					if (IsFlat(array))
					{
						continue;
					}
					foreach (int key in dictionary2.Keys)
					{
						LineImage image = LineImage.FromLuma(array, layout.Width, layout.LineHeight, key, atlas.Geometry);
						LineDecoder lineDecoder = dictionary2[key];
						for (double num6 = 0.0; num6 < atlas.Pitch - 1E-09; num6++)
						{
							decodes++;
							LineDecode lineDecode = lineDecoder.Decode(image, num6);
							if (lineDecode.Fields.Count != 0 && lineDecode.Score > bestScore)
							{
								bestScore = lineDecode.Score;
								best = (num4, key, Math.Round(num6, 3));
							}
						}
					}
				}
				if (!float.IsNegativeInfinity(bestScore))
				{
					best = Refine(atlas, layout, item, line, dictionary2[best.Item2], best, ref bestScore, ref decodes);
					dictionary[best] = ((!dictionary.TryGetValue(best, out var value)) ? 1 : (value + 1));
				}
			}
			if (dictionary.Count == 0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(20, 3, stringBuilder2);
				handler.AppendLiteral("  ");
				handler.AppendFormatted(line, -11);
				handler.AppendLiteral(" NOT FOUND in y ");
				handler.AppendFormatted(num3 - 3);
				handler.AppendLiteral("..");
				handler.AppendFormatted(num3 + 3);
				stringBuilder4.AppendLine(ref handler);
				result = false;
				continue;
			}
			KeyValuePair<(int, int, double), int> keyValuePair = dictionary.OrderByDescending((KeyValuePair<(int Y, int Baseline, double X0), int> kv) => kv.Value).First();
			layout.SetY(line, keyValuePair.Key.Item1);
			layout.SetBaseline(line, keyValuePair.Key.Item2);
			layout.SetX0(line, keyValuePair.Key.Item3);
			stringBuilder.AppendLine($"  {line,-11} y={keyValuePair.Key.Item1,2} baseline={keyValuePair.Key.Item2,2} x0={keyValuePair.Key.Item3:0.###}  votes={keyValuePair.Value}/{list2.Count}" + ((keyValuePair.Key.Item1 != num3) ? $"  (config said y={num3})" : ""));
		}
		cost = new CalibrationCost(decodes, list2.Count);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
		handler.AppendLiteral("  ");
		handler.AppendFormatted(decodes);
		handler.AppendLiteral(" decodes over ");
		handler.AppendFormatted(list2.Count);
		handler.AppendLiteral(" frame(s)");
		stringBuilder5.AppendLine(ref handler);
		report = stringBuilder.ToString().TrimEnd();
		return result;
	}

	private static (int Y, int Baseline, double X0) Refine(GlyphAtlas atlas, HudLayout layout, (float[] Luma, int W, int H) frame, HudLine line, LineDecoder dec, (int Y, int Baseline, double X0) best, ref float bestScore, ref int decodes)
	{
		float[] array = new float[layout.Width * layout.LineHeight];
		for (int i = 0; i < layout.LineHeight; i++)
		{
			Array.Copy(frame.Luma, (best.Y + i) * frame.W, array, i * layout.Width, layout.Width);
		}
		LineImage image = LineImage.FromLuma(array, layout.Width, layout.LineHeight, best.Baseline, atlas.Geometry);
		(int, int, double) result = best;
		for (double num = best.X0 - 1.0; num <= best.X0 + 1.0 + 1E-09; num += 0.125)
		{
			if (!(num < 0.0) && !(num >= atlas.Pitch))
			{
				decodes++;
				LineDecode lineDecode = dec.Decode(image, num);
				if (lineDecode.Fields.Count != 0 && lineDecode.Score > bestScore)
				{
					bestScore = lineDecode.Score;
					result = (best.Y, best.Baseline, Math.Round(num, 3));
				}
			}
		}
		return result;
	}

	private static bool IsFlat(float[] band)
	{
		if (band.Length == 0)
		{
			return true;
		}
		float num = band[0];
		float num2 = band[0];
		foreach (float num3 in band)
		{
			if (num3 < num)
			{
				num = num3;
			}
			if (num3 > num2)
			{
				num2 = num3;
			}
		}
		return num2 - num < 8f;
	}

	private static double AverageTopRows(float[] luma, int width)
	{
		int num = Math.Min(width * 2, luma.Length);
		double num2 = 0.0;
		for (int i = 0; i < num; i++)
		{
			num2 += (double)luma[i];
		}
		return num2 / (double)num;
	}
}
