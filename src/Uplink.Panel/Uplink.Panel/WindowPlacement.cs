using System;
using System.Collections.Generic;

namespace Uplink.Panel;

public sealed record WindowPlacement(int X, int Y, double? Width = null, double? Height = null, bool Maximized = false)
{
	public readonly record struct Area(int X, int Y, int Width, int Height);

	public bool IsReachableOn(IEnumerable<Area> screens)
	{
		int num = (int)Math.Max(120.0, Width ?? 120.0);
		foreach (Area screen in screens)
		{
			int num2 = Math.Max(X, screen.X);
			int num3 = Math.Min(X + num, screen.X + screen.Width);
			int num4 = Math.Max(Y, screen.Y);
			int num5 = Math.Min(Y + 24, screen.Y + screen.Height);
			if (num3 - num2 >= Math.Min(120, num) && num5 - num4 >= 12)
			{
				return true;
			}
		}
		return false;
	}
}
