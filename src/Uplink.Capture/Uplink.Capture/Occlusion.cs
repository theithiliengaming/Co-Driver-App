using System.Collections.Generic;

namespace Uplink.Capture;

public static class Occlusion
{
	public static WindowAbove? FirstCovering(IEnumerable<WindowAbove> above, int x, int y, int width, int height)
	{
		foreach (WindowAbove item in above)
		{
			if (item.Visible && !item.Minimised && !item.Cloaked && !item.ClickThrough && item.Right > x && item.Left < x + width && item.Bottom > y && item.Top < y + height && item.Right > item.Left && item.Bottom > item.Top)
			{
				return item;
			}
		}
		return null;
	}
}
