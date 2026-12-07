using System;

namespace Uplink.Contracts;

public static class MapPoints
{
	public static bool IsHidden(MapPoint point)
	{
		return string.Equals(point.Show, "hidden", StringComparison.OrdinalIgnoreCase);
	}
}
