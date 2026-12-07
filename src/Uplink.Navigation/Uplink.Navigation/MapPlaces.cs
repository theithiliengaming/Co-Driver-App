using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class MapPlaces
{
	public static (IReadOnlyList<MapEditing.Place> Places, int LeftOut) From(IEnumerable<NavPoint> points, string container, ContainerFrame? frame, double? radiusKm = null)
	{
		List<MapEditing.Place> list = new List<MapEditing.Place>();
		int num = 0;
		foreach (NavPoint point in points)
		{
			double[] array;
			object obj;
			switch (point.Frame)
			{
			case NavFrame.Local:
				if (point.Container == container)
				{
					array = new double[3] { point.X, point.Y, point.Z };
					break;
				}
				goto default;
			case NavFrame.LatLon:
				if (point.Container == container)
				{
					double? num2 = ((frame != null) ? new double?(frame.RadiusKm) : radiusKm);
					if (num2.HasValue)
					{
						double valueOrDefault2 = num2.GetValueOrDefault();
						array = Array(Geodetic.ToLocal(new Geographic(point.Latitude, point.Longitude, point.Height), valueOrDefault2));
						break;
					}
				}
				goto default;
			case NavFrame.Global:
				if (frame != null)
				{
					Vec3? vec = NavPoints.LocalAt(point, frame, point.SavedUtc);
					if (vec.HasValue)
					{
						Vec3 valueOrDefault = vec.GetValueOrDefault();
						if (Near(frame, valueOrDefault))
						{
							obj = Array(valueOrDefault);
							goto IL_0109;
						}
					}
					obj = null;
					goto IL_0109;
				}
				goto default;
			default:
				{
					array = null;
					break;
				}
				IL_0109:
				array = (double[])obj;
				break;
			}
			double[] array2 = array;
			if (array2 == null)
			{
				num++;
			}
			else
			{
				list.Add(new MapEditing.Place(point.Name, array2));
			}
		}
		return (Places: list, LeftOut: num);
	}

	public static IReadOnlyList<(string Container, int Places)> Containers(IEnumerable<NavPoint> points)
	{
		List<(string, int)> list = new List<(string, int)>();
		list.AddRange((from g in points.Where((NavPoint p) =>
			{
				NavFrame frame = p.Frame;
				return (uint)(frame - 1) <= 1u && p.Container.Length > 0;
			}).GroupBy((NavPoint p) => p.Container, StringComparer.Ordinal)
			select (Key: g.Key, g.Count()) into c
			orderby c.Item2 descending
			select c).ThenBy(((string Key, int) c) => c.Key, StringComparer.Ordinal));
		return new _003C_003Ez__ReadOnlyList<(string, int)>(list);
	}

	private static double[] Array(Vec3 v)
	{
		return new double[3] { v.X, v.Y, v.Z };
	}

	private static bool Near(ContainerFrame frame, Vec3 local)
	{
		double num = ((frame.OrbitalMarkerRadiusKm > 0.0) ? frame.OrbitalMarkerRadiusKm : (frame.RadiusKm * 2.0));
		if (!(num <= 0.0))
		{
			return Vec.Length(local) <= num;
		}
		return true;
	}
}
