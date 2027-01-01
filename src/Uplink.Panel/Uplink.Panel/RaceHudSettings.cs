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

	/// <summary>v2.1.5 lap practice: how many of the latest laps the board lists under the best lap (0-15).</summary>
	public int RecentLaps { get; init; } = 5;

	/// <summary>v2.1.5 lap practice: each lap's sector times beside it.</summary>
	public bool LapSectors { get; init; } = true;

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
				return s with { Scale = Math.Clamp(s.Scale, 0.5, 3.0), RecentLaps = Math.Clamp(s.RecentLaps, 0, 15) };
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return Default;
	}

	public static void Set(RaceHudSettings settings)
	{
		Current = settings with { Scale = Math.Clamp(settings.Scale, 0.5, 3.0), RecentLaps = Math.Clamp(settings.RecentLaps, 0, 15) };
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
