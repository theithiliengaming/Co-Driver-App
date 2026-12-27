using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>
/// A plugin of Interstellar Uplink (v2.0). Uplink holds the libraries (routes, flight courses, tracks, maps, decks) and runs
/// every event with its own race panels; plugins are the tools that make what goes in the libraries (owner, 25 Dec 2026):
/// Co-Driver (ground routes), Co-Pilot (flight courses), Surveyor (maps and terrain), plus Dashes and later Industry.
/// </summary>
public sealed record PluginInfo
{
	public required string Id { get; init; }
	public required string Name { get; init; }
	/// <summary>The part of the name shown in orange ("Co" of Co-Driver).</summary>
	public required string Lead { get; init; }
	public required string Logo { get; init; }
	/// <summary>The ⓘ text: what it's for.</summary>
	public required string About { get; init; }
	/// <summary>Not switched on by default and not listed until it's ready (Industry has its logo already).</summary>
	public bool Ready { get; init; } = true;
	/// <summary>Off until the racer switches it on (extras that no event needs).</summary>
	public bool OptIn { get; init; }
}

/// <summary>
/// Which plugins are on (plugins.json in the Co-Driver folder). For now the plugins are built in; switching one off takes its
/// panels off the game and out of Panels / HUD, and the other plugin's look leads the app (Co-Pilot alone opens on flight).
/// </summary>
public static class Plugins
{
	public const string CoDriver = "codriver";
	public const string CoPilot = "copilot";
	public const string Industry = "industry";
	public const string Dashes = "dashes";
	public const string Surveyor = "surveyor";
	/// <summary>Panels that belong to Uplink itself (telemetry, the Game HUD, party and team status).</summary>
	public const string Uplink = "uplink";

	/// <summary>The plugins built into Uplink.</summary>
	public static readonly IReadOnlyList<PluginInfo> BuiltIn = new[]
	{
		new PluginInfo
		{
			Id = CoDriver, Name = "Co-Driver", Lead = "Co", Logo = "co-driver-logo",
			About = "Makes ground routes: the route editor, Record a Route, New from Places and from Points, CSV import, Merge and Copy Points, the route mark key, and tracks from routes. Adds the Notes and Turn Arrow panels. Your routes stay in My Routes with it off, and Uplink still puts them on the game."
		},
		new PluginInfo
		{
			Id = CoPilot, Name = "Co-Pilot", Lead = "Co", Logo = "co-pilot-logo",
			About = "Makes flight courses: the Flight Course editor with sphere and plane gates, ceilings and floors, and Save to My Routes or as a Track. Adds the Flight HUD panel. Your courses, and routes and tracks made from them, stay with it off."
		},
		new PluginInfo
		{
			Id = Industry, Name = "Industry", Lead = "", Logo = "industry-logo", Ready = false,
			About = "Industry events: salvage, cargo and mining sprints and series, with run logging and standings."
		},
		new PluginInfo
		{
			Id = Surveyor, Name = "Surveyor", Lead = "", Logo = "surveyor-logo", OptIn = true,
			About = "Makes maps of the ground: terrain capture, Map as I Drive, Mark My Location (and its hotkey) with codes and features, the 3D mesh settings, and ground and CAD exports. Uplink still shows your terrain and ground maps in 3D with it off. Later: map sections and the shared map library."
		},
		new PluginInfo
		{
			Id = Dashes, Name = "Dashes", Lead = "", Logo = "dashes-logo", OptIn = true,
			About = "Dashboards styled after real cars and trucks, driven by the game's telemetry: working gauges, warning lamps, an odometer, a backlight and an engine you can hear. Just for fun - no event needs it."
		}
	};

	/// <summary>
	/// Every plugin: the built-in ones, then plugin files Uplink found (v2.0 plugin kit), loaded or refused - a refused one is
	/// listed (so its card says why) but isn't ready, so it can't be switched on.
	/// </summary>
	public static IReadOnlyList<PluginInfo> All => PluginRuntime.Entries.Count == 0 ? BuiltIn
		: BuiltIn.Concat(PluginRuntime.Entries.Where(e => e.Folder != null).Select(e => e.Info).Where(i => BuiltIn.All(b => b.Id != i.Id))).ToList();

	/// <summary>The plugins that can be switched on now.</summary>
	public static IEnumerable<PluginInfo> Ready => All.Where(p => p.Ready);

	public static PluginInfo? Find(string id) => All.FirstOrDefault(p => p.Id == id);

	private static string FilePath => Path.Combine(global::Uplink.Contracts.UserData.Folder, "plugins.json");
	private static HashSet<string>? _off, _on;

	public static event Action? Changed;

	private static HashSet<string> Off
	{
		get
		{
			if (_off != null) return _off;
			try
			{
				_off = File.Exists(FilePath) && JsonSerializer.Deserialize<PluginsFile>(File.ReadAllText(FilePath)) is { } f
					? new HashSet<string>(f.Off ?? new List<string>(), StringComparer.Ordinal)
					: new HashSet<string>(StringComparer.Ordinal);
				_on = File.Exists(FilePath) && JsonSerializer.Deserialize<PluginsFile>(File.ReadAllText(FilePath)) is { On: { } on } ? new HashSet<string>(on, StringComparer.Ordinal) : null;
			}
			catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { _off = new HashSet<string>(StringComparer.Ordinal); }
			return _off;
		}
	}

	private sealed class PluginsFile
	{
		public List<string>? Off { get; set; }
		/// <summary>Opt-in plugins that were switched on.</summary>
		public List<string>? On { get; set; }
		/// <summary>Plugins this PC has been offered already (v2.0: Surveyor is switched on once for racers who already map terrain).</summary>
		public List<string>? Seen { get; set; }
	}

	/// <summary>On unless switched off (Uplink's own panels are always on; plugins not ready yet are off).</summary>
	public static bool On(string id) => id == Uplink || (Find(id) is { Ready: true } p && (p.OptIn ? OptedIn.Contains(id) : !Off.Contains(id)));

	private static HashSet<string> OptedIn { get { _ = Off; return _on ??= new HashSet<string>(StringComparer.Ordinal); } }

	/// <summary>
	/// v2.0: the terrain tools moved into Surveyor, which starts off. A racer who already maps terrain (captures, marks, a
	/// ground map, or Map as I Drive on) finds it switched on after the update, once; switching it off later sticks.
	/// </summary>
	public static void Migrate()
	{
		try
		{
			PluginsFile? f = File.Exists(FilePath) ? JsonSerializer.Deserialize<PluginsFile>(File.ReadAllText(FilePath)) : null;
			if (f?.Seen?.Contains(Surveyor) == true) return;
			string terrain = StorageFolders.TerrainFolder;
			bool maps = GroundMapSettings.Current.MapWhileDriving
				|| (Directory.Exists(terrain) && Directory.EnumerateFiles(terrain, "*.json", SearchOption.AllDirectories).Any());
			if (maps) OptedIn.Add(Surveyor);
			List<string> seen = (f?.Seen ?? new List<string>()).Append(Surveyor).Distinct().OrderBy(x => x).ToList();
			File.WriteAllText(FilePath, JsonSerializer.Serialize(new PluginsFile { Off = Off.OrderBy(x => x).ToList(), On = OptedIn.Count == 0 ? null : OptedIn.OrderBy(x => x).ToList(), Seen = seen }));
			_seen = seen;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
	}

	private static List<string>? _seen;

	public static void Set(string id, bool on)
	{
		if (id == Uplink) return;
		if (Find(id) is { OptIn: true } ? (on ? !OptedIn.Add(id) : !OptedIn.Remove(id)) : (on ? !Off.Remove(id) : !Off.Add(id))) return;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(new PluginsFile { Off = Off.OrderBy(x => x).ToList(), On = OptedIn.Count == 0 ? null : OptedIn.OrderBy(x => x).ToList(), Seen = _seen ?? ReadSeen() })); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	private static List<string>? ReadSeen()
	{
		try { return File.Exists(FilePath) ? JsonSerializer.Deserialize<PluginsFile>(File.ReadAllText(FilePath))?.Seen : null; }
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { return null; }
	}

	/// <summary>The look the app leads with: Co-Pilot when it's the only one of the two on, else Co-Driver.</summary>
	public static string Flavour => !On(CoDriver) && On(CoPilot) ? AppFlavour.Pilot : AppFlavour.Driver;

	/// <summary>The Dashes plugin's panel: a telemetry panel, so an event's telemetry rule covers it.</summary>
	public const string DashPanel = "tele-dash";

	/// <summary>
	/// Which plugin a panel on the game belongs to. The race panels (route bar and position, Nav Map, Rally Cards, trip meter,
	/// speedometer, heading tape) are Uplink's own, so every event works with no plugin on (owner, 21 and 25 Dec 2026).
	/// </summary>
	public static string OfPanel(string panelId) => panelId switch
	{
		// v2.0.1 (owner, 27 Dec): the Nav Map, Rally Cards and the speedometer are Co-Driver's, with the notes and Turn Arrow.
		"notes" or "turn" or "navmap" or "rallycards" or "speedo" => CoDriver,
		"flighthud" => CoPilot,
		DashPanel => Dashes,
		_ => PluginRuntime.PluginOfPanel(panelId) ?? Uplink
	};

	/// <summary>
	/// The order plugin groups are listed in (Panels / HUD, custom tabs, event rules): Uplink's own first, then Co-Driver,
	/// Co-Pilot, Surveyor and Dashes (owner, 27 Dec 2026), then any other plugin.
	/// </summary>
	public static readonly string[] GroupOrder = { Uplink, CoDriver, CoPilot, Surveyor, Dashes };

	/// <summary>Where a plugin's group goes in <see cref="GroupOrder"/> (others after, in their own order).</summary>
	public static int GroupRank(string pluginId) => Array.IndexOf(GroupOrder, pluginId) is var i and >= 0 ? i : GroupOrder.Length;

	/// <summary>Every plugin that offers a panel (one each since v2.0: the shared ones are Uplink's own now).</summary>
	public static IReadOnlyList<string> PluginsOfPanel(string panelId) => new[] { OfPanel(panelId) };

	/// <summary>
	/// Whether a plugin's making tools are on. Uplink asks this before showing them; the things they made stay in the
	/// libraries either way.
	/// </summary>
	public static bool Makes(string pluginId) => On(pluginId) && PluginRuntime.Brings(pluginId);

	/// <summary>What to say where a plugin's tool would be when that plugin is off.</summary>
	public static string OffNote(string pluginId, string what) => On(pluginId) && PluginRuntime.Missing(pluginId) is { } why
		? $"{what} {(what.EndsWith('s') ? "come" : "comes")} with the {Find(pluginId)?.Name ?? pluginId} plugin, which isn't working: {why}."
		: $"{what} {(what.EndsWith('s') ? "are" : "is")} part of the {Find(pluginId)?.Name ?? pluginId} plugin, switched off now. Switch it on under Plugins.";

	/// <summary>Whether a panel's plugin (either one, for a shared panel) is on.</summary>
	public static bool PanelOn(string panelId) => PluginsOfPanel(panelId).Any(On);

	/// <summary>The heading for a group of panels.</summary>
	public static string Title(string id) => id == Uplink ? "Interstellar Uplink" : Find(id)?.Name ?? id;
}
