using System;
using System.IO;
using System.Text.Json;
using Uplink.Navigation;

namespace Uplink.Panel;

/// <summary>The race panel on the game (Settings ▸ RACE PANEL), kept in race-hud.json beside the app.</summary>
public sealed record RaceHudSettings
{
	public bool Shown { get; init; } = true;
	public ScreenAnchor Anchor { get; init; } = ScreenAnchor.TopCentre;
	public int PadX { get; init; }
	public int PadY { get; init; } = 170;
	/// <summary>1 = 460 × 150 pixels.</summary>
	public double Scale { get; init; } = 1.0;

	/// <summary>v2.1.4 lap practice: how many of the latest laps the board lists under the best lap (0-15).</summary>
	public int RecentLaps { get; init; } = 5;

	/// <summary>v2.1.4 lap practice: each lap's sector times beside it.</summary>
	public bool LapSectors { get; init; } = true;

	/// <summary>v2.1.4 lap board size: "small" (time, best, last lap), "normal", or "large" (bigger, sectors and ideal lap).</summary>
	public string LapSize { get; init; } = "normal";

	/// <summary>
	/// v2.1.4 who turns lap timing on in practice: "route" (the route's own Lap Timing switch) or "racer" (yours: the
	/// switch here or the Lap Timing key, on any route with a start/finish gate).
	/// </summary>
	public string LapMode { get; init; } = "route";

	/// <summary>v2.1.4: your own lap timing switch, used when <see cref="LapMode"/> is "racer".</summary>
	public bool LapsOn { get; init; } = true;

	/// <summary>v2.1.4 keys (keyboard, mouse or joystick/HOTAS/HOSAS buttons): lap timing on/off, restart the lap, board size.</summary>
	public string LapToggleKey { get; init; } = "";
	public string LapRestartKey { get; init; } = "";
	public string LapSizeKey { get; init; } = "";

	/// <summary>v2.1.4 stopwatch keys (no route needed): Start/Stop, Lap (keep the lap, carry on), Reset.</summary>
	public string StopwatchKey { get; init; } = "";
	public string StopwatchLapKey { get; init; } = "";
	public string StopwatchResetKey { get; init; } = "";

	public static RaceHudSettings Default { get; } = new();

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "race-hud.json");

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true, Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } };

	public static RaceHudSettings Current { get; private set; } = Load();

	public static event Action? Changed;

	private static RaceHudSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<RaceHudSettings>(File.ReadAllText(FilePath), Json) is { } s)
				return s with { Scale = Math.Clamp(s.Scale, 0.5, 3.0), RecentLaps = Math.Clamp(s.RecentLaps, 0, 15), LapSize = s.LapSize is "small" or "large" ? s.LapSize : "normal", LapMode = s.LapMode == "racer" ? "racer" : "route", LapToggleKey = s.LapToggleKey ?? "", LapRestartKey = s.LapRestartKey ?? "", LapSizeKey = s.LapSizeKey ?? "", StopwatchKey = s.StopwatchKey ?? "", StopwatchLapKey = s.StopwatchLapKey ?? "", StopwatchResetKey = s.StopwatchResetKey ?? "" };
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return Default;
	}

	public static void Set(RaceHudSettings settings)
	{
		Current = settings with { Scale = Math.Clamp(settings.Scale, 0.5, 3.0), RecentLaps = Math.Clamp(settings.RecentLaps, 0, 15), LapSize = settings.LapSize is "small" or "large" ? settings.LapSize : "normal", LapMode = settings.LapMode == "racer" ? "racer" : "route" };
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
