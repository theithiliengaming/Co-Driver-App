using System;
using System.IO;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>Small extras for the panels on the game, kept in overlay-extras.json beside the app.</summary>
public sealed record OverlayExtras
{
	/// <summary>A gear on each panel while you're out of the game (Alt+Tab), opening that panel's settings.</summary>
	public bool PanelGears { get; init; } = true;
	/// <summary>The Nav Map's "Nav to" bar: pick a route point or a party member and get a straight line to it.</summary>
	public bool NavToBar { get; init; }
	/// <summary>Heading tape: show the route's points on it, at their bearing.</summary>
	public bool HeadingMarkers { get; init; } = true;
	/// <summary>
	/// The screen size panels are laid out on while Star Citizen isn't running ("2560x1440"), or "" for your main
	/// display as Windows reports it. Once the game runs, its own window is used.
	/// </summary>
	public string ScreenSize { get; init; } = "";

	/// <summary>Common screen sizes to pick from.</summary>
	public static readonly (int W, int H)[] CommonSizes =
	{
		(1920, 1080), (2560, 1440), (3840, 2160), (2560, 1080), (3440, 1440), (5120, 1440), (1920, 1200), (2560, 1600), (1680, 1050), (1366, 768)
	};

	/// <summary>The picked size, or null for automatic.</summary>
	public (double W, double H)? PickedSize()
	{
		string[] parts = (ScreenSize ?? "").Split('x');
		return parts.Length == 2 && int.TryParse(parts[0], out int w) && int.TryParse(parts[1], out int h) && w >= 640 && h >= 480 ? (w, h) : null;
	}

	private static string FilePath => Path.Combine(AppContext.BaseDirectory, "overlay-extras.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static OverlayExtras Current { get; private set; } = Load();
	public static event Action? Changed;

	private static OverlayExtras Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<OverlayExtras>(File.ReadAllText(FilePath), Json) is { } s) return s;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new OverlayExtras();
	}

	public static void Set(OverlayExtras extras)
	{
		Current = extras;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(extras, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}

/// <summary>
/// What "Nav to" points at, if anything: a point of the route on the game ("route:&lt;point id&gt;") or a party member
/// ("party:&lt;uuid&gt;"). Kept for this session only.
/// </summary>
public static class NavTo
{
	public static string? Target { get; private set; }
	public static event Action? Changed;

	public static void Set(string? target)
	{
		Target = string.IsNullOrEmpty(target) ? null : target;
		Changed?.Invoke();
	}
}
