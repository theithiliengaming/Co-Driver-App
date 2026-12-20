using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Uplink.Navigation.Flight;

namespace Uplink.Panel;

/// <summary>The flight HUD on the game and flight practice, kept in flight-hud.json beside the app.</summary>
public sealed record FlightHudSettings
{
	public bool Shown { get; init; }
	public int? WindowX { get; init; }
	public int? WindowY { get; init; }
	public double Scale { get; init; } = 1.0;
	public double Opacity { get; init; } = 0.92;
	/// <summary>Key that arms the flight course again (restart) while you fly.</summary>
	public string RestartKey { get; init; } = "";
	/// <summary>After a finish, arm the course again by itself a few seconds later.</summary>
	public bool AutoRearm { get; init; } = true;
	/// <summary>The flight course last armed for practice (file path).</summary>
	public string? LastCourse { get; init; }
	/// <summary>Draw the course's gates on the game: sphere gates as circles facing you, plane gates as their rectangles.</summary>
	public bool ShowGates { get; init; } = true;
	/// <summary>Draw ceilings and floors as circles at their height too.</summary>
	public bool ShowLimits { get; init; } = true;

	public const double BaseWidth = 380.0;
	public const double BaseHeight = 132.0;

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "flight-hud.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	/// <summary>True when the settings file existed at startup (so Co-Pilot's first-time defaults aren't applied twice).</summary>
	public static bool Saved { get; private set; }
	public static FlightHudSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static FlightHudSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<FlightHudSettings>(File.ReadAllText(FilePath), Json) is { } s) { Saved = true; return Fix(s); }
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new FlightHudSettings();
	}

	private static FlightHudSettings Fix(FlightHudSettings s) => s with
	{
		Scale = double.IsFinite(s.Scale) ? Math.Clamp(s.Scale, 0.6, 3.0) : 1.0,
		Opacity = double.IsFinite(s.Opacity) ? Math.Clamp(s.Opacity, 0.3, 1.0) : 0.92,
		RestartKey = s.RestartKey ?? ""
	};

	public static void Set(FlightHudSettings settings)
	{
		Current = Fix(settings);
		Saved = true;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}

/// <summary>Your best flight practice run on each course (by course name), in flight-bests.json beside the app.</summary>
public static class FlightBests
{
	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "flight-bests.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	private static Dictionary<string, FlightBest>? _all;

	private static Dictionary<string, FlightBest> All()
	{
		if (_all != null) return _all;
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<Dictionary<string, FlightBest>>(File.ReadAllText(FilePath), Json) is { } d)
				return _all = new Dictionary<string, FlightBest>(d, StringComparer.OrdinalIgnoreCase);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return _all = new Dictionary<string, FlightBest>(StringComparer.OrdinalIgnoreCase);
	}

	public static FlightBest? For(string course) => All().GetValueOrDefault(course);

	/// <summary>Keeps the run when it's the course's best. Returns true when it was.</summary>
	public static bool Offer(string course, FlightBest run)
	{
		var all = All();
		if (all.TryGetValue(course, out var old) && old.TotalMs <= run.TotalMs)
		{
			// Not faster overall, but a faster lap still counts as the best lap.
			if (run.BestLapMs is long lap && (old.BestLapMs == null || lap < old.BestLapMs)) { old.BestLapMs = lap; Write(); }
			return false;
		}
		if (old?.BestLapMs is long oldLap && (run.BestLapMs == null || oldLap < run.BestLapMs)) run.BestLapMs = oldLap;
		all[course] = run;
		Write();
		return true;
	}

	public static void Forget(string course)
	{
		if (All().Remove(course)) Write();
	}

	private static void Write()
	{
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(_all, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
