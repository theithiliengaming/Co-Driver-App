using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class MapNavPoints
{
	public static bool IsFromMap(NavPoint point)
	{
		return point.Id.StartsWith("map:", StringComparison.Ordinal);
	}

	public static IReadOnlyList<NavPoint> From(MapDefinition? map)
	{
		if ((object)map == null)
		{
			return Array.Empty<NavPoint>();
		}
		List<NavPoint> list = new List<NavPoint>();
		list.AddRange(from p in map.Points
			where !MapPoints.IsHidden(p)
			select new NavPoint
			{
				Id = $"{"map:"}{map.Id}:{p.Id}",
				Name = p.Name,
				Comment = map.Name,
				Kind = NavPointKind.Target,
				Frame = NavFrame.Local,
				Container = map.Frame.Container,
				X = p.LocalKm[0],
				Y = p.LocalKm[1],
				Z = p.LocalKm[2]
			});
		return new _003C_003Ez__ReadOnlyList<NavPoint>(list);
	}
}
