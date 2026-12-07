using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel;

public static class MapAnchors
{
	public static string Describe(MapDefinition? map, ContainerIndex? containers, string? zoneLabel, Vec3? local, double? surfaceRadiusKm = null)
	{
		if ((object)map != null && local.HasValue)
		{
			Vec3 valueOrDefault = local.GetValueOrDefault();
			if (!IsInFrame(map, containers, zoneLabel))
			{
				return "";
			}
			MapPoint[] points = map.Points;
			foreach (MapPoint mapPoint in points)
			{
				if (string.Equals(mapPoint.Mode, "distance", StringComparison.OrdinalIgnoreCase) && string.Equals(mapPoint.Show, "always", StringComparison.OrdinalIgnoreCase) && mapPoint.LocalKm.Length >= 3)
				{
					Vec3 toLocalKm = new Vec3(mapPoint.LocalKm[0], mapPoint.LocalKm[1], mapPoint.LocalKm[2]);
					bool flag = surfaceRadiusKm.HasValue && surfaceRadiusKm.GetValueOrDefault() > 0.0;
					double km = (flag ? SurfaceNavigation.Between(valueOrDefault, toLocalKm, surfaceRadiusKm.Value).SurfaceKm : Math.Sqrt(Squared(valueOrDefault.X - toLocalKm.X) + Squared(valueOrDefault.Y - toLocalKm.Y) + Squared(valueOrDefault.Z - toLocalKm.Z)));
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
					handler.AppendFormatted(Name(mapPoint));
					handler.AppendLiteral(": ");
					handler.AppendFormatted(Distance(km));
					handler.AppendFormatted(flag ? " surface" : "");
					return string.Create(invariantCulture, ref handler);
				}
			}
			return "";
		}
		return "";
	}

	private static string Name(MapPoint point)
	{
		string name = point.Name;
		if (name == null || name.Length <= 0)
		{
			return point.Id;
		}
		return name;
	}

	private static string Distance(double km)
	{
		IFormatProvider invariantCulture;
		if (!(km < 1.0))
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 1, invariantCulture);
			handler.AppendFormatted(km, "0.0");
			handler.AppendLiteral(" km");
			return string.Create(provider, ref handler);
		}
		invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider2 = invariantCulture;
		DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(2, 1, invariantCulture);
		handler2.AppendFormatted(km * 1000.0, "0");
		handler2.AppendLiteral(" m");
		return string.Create(provider2, ref handler2);
	}

	private static double Squared(double v)
	{
		return v * v;
	}

	private static bool IsInFrame(MapDefinition map, ContainerIndex? containers, string? zoneLabel)
	{
		if (containers == null || string.IsNullOrWhiteSpace(zoneLabel))
		{
			return false;
		}
		if (containers.TryFind(zoneLabel, out ContainerMatch match, out string _))
		{
			return match.Id == map.Frame.ContainerId;
		}
		return false;
	}
}
