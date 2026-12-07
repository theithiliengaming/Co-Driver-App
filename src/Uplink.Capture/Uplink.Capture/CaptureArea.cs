using System;
using System.Collections.Generic;
using Uplink.Ocr;

namespace Uplink.Capture;

public static class CaptureArea
{
	public static ResolvedArea Resolve(HudLayout layout, int windowX, int windowY, int windowWidth, int windowHeight)
	{
		int num = ((layout.OffsetX < 0) ? (windowWidth + layout.OffsetX) : layout.OffsetX);
		string problem = null;
		if (layout.Width <= 0 || layout.Height <= 0)
		{
			problem = $"the box is {layout.Width}x{layout.Height}, which captures nothing";
		}
		else if (num < 0 || num + layout.Width > windowWidth)
		{
			problem = $"x {num}..{num + layout.Width} is outside a window {windowWidth} px wide";
		}
		else if (layout.OffsetY < 0 || layout.OffsetY + layout.Height > windowHeight)
		{
			problem = $"y {layout.OffsetY}..{layout.OffsetY + layout.Height} is outside a window {windowHeight} px tall";
		}
		return new ResolvedArea(windowX + num, windowY + layout.OffsetY, layout.Width, layout.Height, num, problem);
	}

	public static string? ProblemWith(HudLayout layout, HudLine line)
	{
		int num = layout.YOf(line);
		if (num < 0)
		{
			return $"{line} starts at y {num}, above the box";
		}
		if (num + layout.LineHeight > layout.Height)
		{
			return $"{line} runs to y {num + layout.LineHeight}, past the {layout.Height} px box";
		}
		return null;
	}

	public static IReadOnlyList<string> Problems(HudLayout layout, int windowWidth, int windowHeight)
	{
		List<string> list = new List<string>();
		string problem = Resolve(layout, 0, 0, windowWidth, windowHeight).Problem;
		if (problem != null)
		{
			list.Add(problem);
		}
		HudLine[] allLines;
		if (layout.LineHeight <= 0)
		{
			list.Add($"the line height is {layout.LineHeight}, so no line has any rows");
		}
		else
		{
			allLines = HudLayout.AllLines;
			foreach (HudLine line in allLines)
			{
				string text = ProblemWith(layout, line);
				if (text != null)
				{
					list.Add(text);
				}
			}
		}
		allLines = HudLayout.AllLines;
		foreach (HudLine hudLine in allLines)
		{
			HudLine[] allLines2 = HudLayout.AllLines;
			foreach (HudLine hudLine2 in allLines2)
			{
				if (hudLine < hudLine2)
				{
					int num = layout.YOf(hudLine);
					int num2 = layout.YOf(hudLine2);
					if (Math.Abs(num - num2) < layout.LineHeight)
					{
						list.Add($"{hudLine} and {hudLine2} overlap: y {num} and y {num2} are less than {layout.LineHeight} apart");
					}
				}
			}
		}
		return list;
	}
}
