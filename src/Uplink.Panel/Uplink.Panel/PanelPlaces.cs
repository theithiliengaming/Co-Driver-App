using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>
/// Where each panel shows (v1.4.3): on the game (the overlay, as before), in the app (the In-App Panels sheet beside every
/// page), or in a window of its own. Saved in panel-places.json. An event in force can narrow it: "In the App Only" moves an
/// overlay panel into the app, "Not Allowed" switches it off everywhere (<see cref="EventPanels.RuleFor"/>).
/// </summary>
public static class PanelPlaces
{
	public const string Game = "game";
	public const string App = "app";
	public const string Window = "window";
	public static readonly string[] All = { Game, App, Window };

	public static string Label(string place) => IsTab(place) ? "On Telemetry ▸ " + (CustomTabs.Find(TabOf(place))?.Name ?? "a tab") : place switch { App => "In the App", Window => "In a Window", _ => "On the Game" };
	public static string Short(string place) => IsTab(place) ? "Tab" : place switch { App => "App", Window => "Window", _ => "Game" };

	/// <summary>A place on one of the racer's own Telemetry tabs (v1.5.3): "tab:" + the tab's id.</summary>
	public static bool IsTab(string? place) => place != null && place.StartsWith(CustomTabs.PlacePrefix, StringComparison.Ordinal);
	public static string TabOf(string place) => place[CustomTabs.PlacePrefix.Length..];
	private static bool Known(string? place) => place != null && (All.Contains(place) || IsTab(place) && CustomTabs.Find(TabOf(place)) != null);

	/// <summary>Panels that can only be drawn over the game (the markers on the game, the route overlay).</summary>
	public static bool GameOnly(string id) => id is "overlay";

	/// <summary>The id a place is kept under: the route bar's parts move together.</summary>
	public static string Key(string id) => id is "position" or "notes" or "turn" ? "routebar" : id;

	private static string FilePath => Path.Combine(global::Uplink.Contracts.UserData.Folder, "panel-places.json");
	private static Dictionary<string, string>? _places;

	public static event Action? Changed;

	private static Dictionary<string, string> Places
	{
		get
		{
			if (_places != null) return _places;
			try
			{
				_places = File.Exists(FilePath) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(FilePath)) ?? new() : new();
			}
			catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { _places = new(); }
			return _places;
		}
	}

	/// <summary>Where the racer put the panel.</summary>
	public static string Get(string id) => !GameOnly(id) && Places.TryGetValue(Key(id), out string? p) && Known(p) ? p : Game;

	public static void Set(string id, string place)
	{
		if (GameOnly(id) || !Known(place) || Get(id) == place) return;
		if (place == Game) Places.Remove(Key(id)); else Places[Key(id)] = place;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Places)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
		// Moved off a tab from somewhere else (the sheet, a window): the tab lets go of it.
		CustomTabs.PlaceChanged();
	}

	/// <summary>
	/// Where the panel actually shows under an event's rule: the racer's place, moved into the app when the event allows it
	/// only there; null when the event doesn't allow it at all.
	/// </summary>
	public static string? Effective(string id, string rule)
	{
		if (rule == EventPanels.None) return null;
		string place = Get(id);
		if (rule == EventPanels.AppOnly) return GameOnly(id) ? null : place == Game ? App : place;
		return place;
	}
}
