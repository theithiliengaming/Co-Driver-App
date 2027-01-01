using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel;

/// <summary>A route's lap history on this PC: the personal best and the latest laps.</summary>
public sealed record LapHistory
{
	public LapRecord? Best { get; init; }
	public List<LapRecord> Recent { get; init; } = new();
}

/// <summary>
/// v2.1.4 lap practice (owner, 1 Jan 2027): while practicing (Race ▸ Practice), the route on the game is timed lap by lap
/// when it has a start/finish gate. Each lap is kept with its checkpoint splits, the personal best is kept per route
/// (laps/&lt;route id&gt;.json beside the app), and the Race HUD shows the best lap on top and the latest laps under it.
/// Times come from the screen reader's positions only, on this PC.
/// </summary>
public sealed class LapPractice
{
	public const int KeepRecent = 100;
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public LapTimer? Timer { get; private set; }
	private Guid _routeId;
	private DateTime _routeUpdated;
	/// <summary>Laps from before this session (shown under the session's own).</summary>
	public List<LapRecord> Earlier { get; private set; } = new();
	public event Action? Changed;

	private static string Folder => Path.Combine(UserData.Folder, "laps");
	private static string FileFor(Guid id) => Path.Combine(Folder, id.ToString("N") + ".json");

	public static LapHistory Load(Guid routeId)
	{
		try
		{
			string f = FileFor(routeId);
			if (File.Exists(f) && JsonSerializer.Deserialize<LapHistory>(File.ReadAllText(f), Json) is { } h) return h;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new LapHistory();
	}

	private static void Save(Guid routeId, LapHistory h)
	{
		try
		{
			Directory.CreateDirectory(Folder);
			File.WriteAllText(FileFor(routeId), JsonSerializer.Serialize(h, Json));
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>
	/// Follows the route on the game: a new timer when it changes (or its gates do), none when it has no start gate or
	/// practice is off. Then feeds the latest position.
	/// </summary>
	public void Tick(bool practicing, RouteLayer? route, Vec3? local, string? container, DateTime utc)
	{
		LapCircuit? circuit = practicing && route != null ? LapCircuit.From(route) : null;
		if (circuit == null)
		{
			if (Timer != null) { Timer = null; Changed?.Invoke(); }
			return;
		}
		if (Timer == null || route!.Id != _routeId || route.UpdatedUtc != _routeUpdated)
		{
			_routeId = route!.Id;
			_routeUpdated = route.UpdatedUtc;
			LapHistory h = Load(_routeId);
			Earlier = h.Recent.ToList();
			Timer = new LapTimer(circuit, h.Best);
			Timer.LapDone += lap =>
			{
				LapHistory now = Load(_routeId);
				var recent = now.Recent.Append(lap).TakeLast(KeepRecent).ToList();
				LapRecord? best = lap.Valid && (now.Best == null || lap.Ms < now.Best.Ms) ? lap : now.Best;
				Save(_routeId, now with { Best = best, Recent = recent });
				Changed?.Invoke();
			};
			Changed?.Invoke();
		}
		Timer.Feed(local, container, utc);
	}

	public void Break(string why) => Timer?.Break(why);

	/// <summary>The Restart Lap key: the lap under way stops without a time; the next pass through the line starts a new one.</summary>
	public bool Restart()
	{
		if (Timer == null) return false;
		Timer.Break("restarted");
		Changed?.Invoke();
		return true;
	}

	/// <summary>Whether lap timing runs on this route now: by the route's own switch, or by yours.</summary>
	public static bool On(RouteLayer? route) =>
		route != null && (RaceHudSettings.Current.LapMode == "racer" ? RaceHudSettings.Current.LapsOn : route.LapsEnabled);

	/// <summary>Clears the route's saved laps and best (Race ▸ Practice ▸ Reset Laps).</summary>
	public void Reset()
	{
		if (Timer == null) return;
		Save(_routeId, new LapHistory());
		Earlier.Clear();
		Timer = null;
		_routeUpdated = default;
		Changed?.Invoke();
	}
}
