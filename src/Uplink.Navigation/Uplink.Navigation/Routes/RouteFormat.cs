using System.Globalization;

namespace Uplink.Navigation;

/// <summary>Short texts for route markers.</summary>
public static class RouteFormat
{
	/// <summary>"850 m", "2.1 km", "14 km"; empty when there is no distance yet.</summary>
	public static string ShortDistance(double? km)
	{
		if (km is not { } d || !double.IsFinite(d) || d < 0) return "";
		if (d < 1.0) return ((int)System.Math.Round(d * 1000.0 / 10.0) * 10).ToString(CultureInfo.InvariantCulture) + " m";
		if (d < 10.0) return d.ToString("0.0", CultureInfo.InvariantCulture) + " km";
		return System.Math.Round(d).ToString("0", CultureInfo.InvariantCulture) + " km";
	}

	/// <summary>The short marker label, kept tight: the point's number, then its distance ("2·900m", "3·2.1km").</summary>
	/// <summary>The point's name with its distance, tight: "Shubin·900m". No name: just the distance.</summary>
	public static string ShortLabel(string name, double? km)
	{
		var distance = ShortDistance(km).Replace(" ", "");
		if (name.Length == 0) return distance;
		return distance.Length == 0 ? name : name + "·" + distance;
	}
}
