using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Uplink.Navigation;

public sealed record RouteColour(string Hex, string Name);

/// <summary>Preset marker colours, and checks for a "#RRGGBB" colour typed in by hand.</summary>
public static class RouteColours
{
	public const string Default = "#7FE3FF";

	public static IReadOnlyList<RouteColour> Presets { get; } =
	[
		new("#7FE3FF", "Cyan"),
		new("#FFB020", "Amber"),
		new("#FF4D4D", "Red"),
		new("#FF8A3D", "Orange"),
		new("#FFE45C", "Yellow"),
		new("#5BE37D", "Green"),
		new("#4D8BFF", "Blue"),
		new("#A97BFF", "Purple"),
		new("#FF6BD6", "Pink"),
		new("#F2F6F8", "White"),
	];

	/// <summary>"#RRGGBB" in upper case, or null when <paramref name="text"/> is not a colour.</summary>
	public static string? Normalise(string? text)
	{
		if (string.IsNullOrWhiteSpace(text)) return null;
		var t = text.Trim();
		if (!t.StartsWith('#')) t = "#" + t;
		if (t.Length != 7) return null;
		for (var i = 1; i < 7; i++)
			if (!Uri.IsHexDigit(t[i])) return null;
		return t.ToUpperInvariant();
	}

	public static (byte R, byte G, byte B) Rgb(string? hex)
	{
		var h = Normalise(hex) ?? Default;
		return (Parse(h, 1), Parse(h, 3), Parse(h, 5));
	}

	public static string NameOf(string? hex)
	{
		var h = Normalise(hex);
		return Presets.FirstOrDefault(p => p.Hex == h)?.Name ?? h ?? "";
	}

	private static byte Parse(string hex, int at) => byte.Parse(hex.AsSpan(at, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
}
