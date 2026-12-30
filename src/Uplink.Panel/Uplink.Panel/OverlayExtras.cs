using System;
using System.IO;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>Small extras for the panels on the game, kept in overlay-extras.json beside the app.</summary>
public sealed record OverlayExtras
{
	/// <summary>A gear on each panel while you're out of the game (Alt+Tab), opening that panel's settings.</summary>
	public bool PanelGears { get; init; } = true;
	/// <summary>The Nav Map's "Nav To" bar: pick a route point or a party member and get a straight line to it.</summary>
	public bool NavToBar { get; init; }
	/// <summary>Heading tape: show the route's points on it, at their bearing.</summary>
	public bool HeadingMarkers { get; init; } = true;
	/// <summary>
	/// Panels / HUD ▸ Monitor size: the screen the panels live on ("3440x1440"), or "" for automatic (Star Citizen's
	/// window when it runs, else your main display). A picked size starts at the game window's top-left corner.
	/// </summary>
	public string ScreenSize { get; init; } = "";

	/// <summary>
	/// The edge buffer (pixels, inboard of the screen's edge): no panel goes in it, panel anchors and paddings (bottom
	/// left, bottom right…) are measured from its inner edge, and party and team markers that are out of view ride in it.
	/// </summary>
	public int EdgeBufferPx { get; init; } = 32;

	/// <summary>
	/// Keep party and team markers in focus: out-of-view markers ride the edge of a smaller box in the middle of the
	/// screen (<see cref="FocusWidthPct"/> × <see cref="FocusHeightPct"/>) instead of the screen's edge.
	/// </summary>
	public bool PartyFocus { get; init; }
	public int FocusWidthPct { get; init; } = 50;
	public int FocusHeightPct { get; init; } = 40;

	/// <summary>
	/// v2.1: how the Co-Driver and Co-Pilot panels look - "instruments" (dark glass in the telemetry theme's tint, the
	/// one coloured edge in the theme's colour) or "classic".
	/// </summary>
	public string PanelLook { get; init; } = "instruments";

	/// <summary>Common monitor sizes to pick from, ultrawides too.</summary>
	public static readonly (int W, int H, string Note)[] CommonSizes =
	{
		(1920, 1080, "Full HD 16:9"), (2560, 1440, "QHD 16:9"), (3840, 2160, "4K 16:9"),
		(1920, 1200, "16:10"), (2560, 1600, "16:10"), (1680, 1050, "16:10"), (1366, 768, "laptop"),
		(2560, 1080, "ultrawide 21:9"), (3440, 1440, "ultrawide 21:9"), (3840, 1600, "ultrawide 24:10"), (5120, 2160, "ultrawide 21:9 5K"),
		(3840, 1080, "super ultrawide 32:9"), (5120, 1440, "super ultrawide 32:9"), (7680, 2160, "super ultrawide 32:9 8K")
	};

	/// <summary>The edge buffer, kept sensible: 0 to 200 px.</summary>
	public int Buffer => Math.Clamp(EdgeBufferPx, 0, 200);

	/// <summary>The picked size, or null for automatic.</summary>
	public (double W, double H)? PickedSize()
	{
		string[] parts = (ScreenSize ?? "").Split('x');
		return parts.Length == 2 && int.TryParse(parts[0], out int w) && int.TryParse(parts[1], out int h) && w >= 640 && h >= 480 ? (w, h) : null;
	}

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "overlay-extras.json");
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
/// What "Nav To" points at, if anything: a point of the route on the game ("route:&lt;point id&gt;") or a party member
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
