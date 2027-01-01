using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Navigation;

namespace Uplink.Panel;

/// <summary>One telemetry panel: its id, name, what it shows, and the part of the game's frame it needs.</summary>
public sealed record TelemetryPanelInfo(string Id, string Name, string What, string Part, string Missing);

/// <summary>
/// The telemetry panels (Telemetry tab ▸ Dashboard). Each can show in the app (for a second screen) and on the game as a
/// HUD panel. Kept in telemetry-panels.json beside the app.
/// </summary>
public sealed record TelemetryPanelsSettings
{
	/// <summary>The panels to offer now: Uplink's own, then plugins' panels (the Dash, ...) while their plugin is on.</summary>
	public static IReadOnlyList<TelemetryPanelInfo> All => PluginRuntime.Panels.Count == 0 ? OwnNow
		: OwnNow.Concat(PluginRuntime.Panels.Values.Where(p => Plugins.On(p.Plugin)).Select(p => OfPlugin(p.Panel))).ToList();

	private static TelemetryPanelInfo OfPlugin(global::Uplink.Plugins.PluginPanel p) => new(p.Id, p.Name, p.What, "", p.Missing);

	/// <summary>The Instruments look's panels, or the Classic and Glass looks' panels.</summary>
	private static IReadOnlyList<TelemetryPanelInfo> OwnNow => Instruments ? InstrumentPanels : Own;

	/// <summary>
	/// v2.1 Instruments look: six panels in place of thirteen (owner, 29 Dec 2026) - rings, icons and lit tiles on dark
	/// glass, in a color theme, at one of three levels of detail - plus Vector, which can sit in Flight or on its own.
	/// </summary>
	public static readonly IReadOnlyList<TelemetryPanelInfo> InstrumentPanels = new TelemetryPanelInfo[]
	{
		new("tele-i-flight", "Flight", "Speed and boost dial with altitude around it, height above ground, climb, G, heading and flight assists (Vector inside, unless Vector is on as its own panel)", "vehicle.state.flight", "At a vehicle's controls"),
		new("tele-i-vector", "Vector", "Your stick, throttle and keys: forward and back, strafe, up and down, pitch, yaw and roll", "inputs", "With a stick or keys (Telemetry ▸ Inputs)"),
		new("tele-i-compact", "Flight Compact", "One panel for flying: the speed and boost dial with altitude round it, a fuel ring and a health, hunger and thirst ring beside it, then height, climb and G", "vehicle.state.flight", "At a vehicle's controls"),
		new("tele-i-ship", "Ship", "Hull and shield faces around your ship, which systems have power, the warning lights, mode, doors, lights and gear", "vehicle.state", "At a vehicle's controls"),
		new("tele-i-fuel", "Fuel & Quantum", "Hydrogen, quantum fuel and boost in one ring, the quantum spool and calibration, destination, distance and time left", "vehicle.state.flight.instruments", "At a vehicle's controls"),
		new("tele-i-loadout", "Loadout", "In a ship: shields as a quadrant ring, guns as a segmented ring (ready, not ready, no power), missiles by type, decoys and noise. On foot: your own kit from Player Loadout - weapons, magazines, attachments, crafted bonuses, grenades, pens, gadgets, armor and backpack", "actor.state", "Once you're in the universe"),
		new("tele-i-combat", "Combat", "Weapon group, each weapon ready or not, gimbals and stagger, decoys and noise", "weapons", "With weapon controls"),
		new("tele-i-pilot", "Player", "You, on foot or in a seat: name, role and credits; health, oxygen, hunger and thirst in one ring; heart rate and body temperature; the air and whether you need your helmet; where you are and CrimeStat; and - with the screen reader on - your position and the way to Nav To. Pick the parts in Shows", "actor.state", "Once you're in the universe"),
		new("tele-i-mission", "Mission", "The contract you track (objectives ring, time left, what's next) and your recent events", "", ""),
		new("tele-game", "Game & Performance", "Game state and mode; with Game Telemetry Debug Info on: FPS, frame times, VRAM, ping, server FPS, shard", "game", "While the game runs")
	};

	private static readonly IReadOnlyList<TelemetryPanelInfo> Own = new TelemetryPanelInfo[]
	{
		new("tele-flight", "Flight", "Speed, heading, altitude, height above ground, climb, G, landed, gear and VTOL", "vehicle.state.flight", "At a vehicle's controls"),
		new("tele-vehicle", "Vehicle", "Name, maker, type, health, master mode, lights and doors", "vehicle.state", "At a vehicle's controls"),
		new("tele-assists", "Flight Assists", "Coupled, ESP, gravity compensation, G-Safe, cruise, speed limiter, proximity assist and the rest", "vehicle.state.flight.settings", "At a ship's controls"),
		new("tele-warnings", "Warning Lights", "The ship's annunciator panel: power, weapons, thrusters, shields, cooling, quantum, radar, proximity, hit, missile", "vehicle.state.annunciators", "At a ship's controls"),
		new("tele-power", "Power & Systems", "The ship's warning lights, which systems have power, shield faces and boost - at a glance", "vehicle.state", "At a vehicle's controls"),
		new("tele-shields", "Shields & Power", "Shield level and faces, and which systems have power", "vehicle.state", "At a vehicle's controls"),
		new("tele-fuel", "Fuel & Boost", "Hydrogen and quantum fuel, boost reserves and output", "vehicle.state.flight.instruments", "At a vehicle's controls"),
		new("tele-quantum", "Quantum Drive", "State, spool, calibration, destination, time and distance left", "vehicle.state.quantum_travel", "At the controls of a ship with a quantum drive"),
		new("tele-weapons", "Weapons", "Active group, each weapon's power and readiness, countermeasures", "weapons", "With weapon controls"),
		new("tele-pilot", "Pilot", "Handle, on foot or seated, role, seat, mode, location, jurisdiction, CrimeStat, credits", "actor.state", "Once you're in the universe"),
		new("tele-vitals", "Vitals", "Health, oxygen, hunger, thirst, body temperature, heart rate, gravity, outside temperature", "actor.vitals", "Once you're in the universe"),
		new("tele-contract", "Contract", "The contract you track: title, giver, current objective, progress, time left", "actor.state.tracked_contract", "While you track a contract"),
		new("tele-game", "Game & Performance", "Game state and mode; with Game Telemetry Debug Info on: FPS, frame times, VRAM, ping, server FPS, shard", "game", "While the game runs"),
		new("tele-events", "Events", "Spawned, died, downed, took or left a seat, respawned", "", "")
	};
	/// <summary>Any telemetry panel, its plugin on or off.</summary>
	public static TelemetryPanelInfo? Find(string id) => Own.FirstOrDefault(p => p.Id == id) ?? InstrumentPanels.FirstOrDefault(p => p.Id == id) ?? (PluginRuntime.Panel(id) is { } pp ? OfPlugin(pp) : null);

	/// <summary>
	/// How telemetry panels look: "instruments" (v2.1, the six panels), "glass" (v2.0.8:
	/// see-through, hairline edges) or "classic".
	/// </summary>
	public string Look { get; init; } = "instruments";
	public static bool Glass => Current.Look == "glass";
	public static bool Instruments => Current.Look == "instruments";

	/// <summary>The Instruments look's color theme (<see cref="TelemetryTheme.All"/>).</summary>
	public string Theme { get; init; } = TelemetryTheme.Base.Name;

	/// <summary>Vector inside Flight (v2.1.1: a switch). Vector as its own panel is the Vector panel.</summary>
	public bool ShowVector { get; init; } = true;

	/// <summary>Each Instruments panel's level of detail: 1 Labeled, 2 Icons, 3 Graphic (1 when not set).</summary>
	public Dictionary<string, int> Levels { get; init; } = new();

	public int LevelOf(string id) => Levels.TryGetValue(id, out int l) && l is >= 1 and <= 3 ? l : 1;

	public TelemetryPanelsSettings WithLevel(string id, int level) =>
		this with { Levels = new Dictionary<string, int>(Levels) { [id] = Math.Clamp(level, 1, 3) } };

	/// <summary>
	/// v2.1.3: the sections a panel leaves out (owner, 31 Dec 2026: "add and remove information"), by panel id.
	/// A section whose data isn't there (no telemetry, or no screen reader) hides by itself as well.
	/// </summary>
	public Dictionary<string, List<string>> HiddenSections { get; init; } = new();

	public bool Shows(string id, string section) => !(HiddenSections.TryGetValue(id, out var l) && l.Contains(section));

	public TelemetryPanelsSettings WithSection(string id, string section, bool show)
	{
		var all = new Dictionary<string, List<string>>(HiddenSections);
		var list = all.TryGetValue(id, out var l) ? new List<string>(l) : new List<string>();
		list.Remove(section);
		if (!show) list.Add(section);
		all[id] = list;
		return this with { HiddenSections = all };
	}

	/// <summary>
	/// What a panel's look depends on: a change makes it again (the look, the theme, its level; Flight also on whether
	/// Vector is a panel of its own there).
	/// </summary>
	public string StyleKey(string id, bool onGame)
	{
		string key = Look + "|" + Theme + "|" + LevelOf(id);
		if (id == "tele-i-flight") key += !ShowVector ? "|novector" : VectorApart(onGame) ? "|apart" : "|in";
		if (HiddenSections.TryGetValue(id, out var hidden) && hidden.Count > 0) key += "|hide:" + string.Join(",", hidden.OrderBy(x => x, StringComparer.Ordinal));
		return key;
	}

	/// <summary>Vector shows as its own panel (in the app, or on the game), so Flight leaves it out there.</summary>
	public bool VectorApart(bool onGame) => onGame ? Place("tele-i-vector").Shown : InApp("tele-i-vector");

	/// <summary>Panels hidden from the Telemetry tab's dashboard (shown by default).</summary>
	public List<string> HiddenInApp { get; init; } = new();
	/// <summary>Where each panel sits on the game, and whether it shows there (off by default).</summary>
	public Dictionary<string, GroupPanelPlace> OnGame { get; init; } = new();

	public GroupPanelPlace Place(string id)
	{
		if (OnGame.TryGetValue(id, out GroupPanelPlace? p)) return p;
		// A plugin's panel goes where the plugin asks the first time (the Dash: bottom center).
		if (PluginRuntime.Panel(id) is { } pp)
		{
			ScreenAnchor anchor = Enum.TryParse(pp.Anchor.Replace("Center", "Centre"), true, out ScreenAnchor a) ? a : ScreenAnchor.TopRight;
			bool centred = anchor is ScreenAnchor.TopCentre or ScreenAnchor.BottomCentre;
			return new GroupPanelPlace { Shown = false, Anchor = anchor, PadX = centred ? 0 : 30, PadY = anchor is ScreenAnchor.MiddleLeft or ScreenAnchor.MiddleRight ? 0 : 20 };
		}
		int k = InstrumentPanels.ToList().FindIndex(x => x.Id == id);
		if (k >= 0)
			// Instruments: Flight, Vector and Fuel down the left; Ship, Combat, Pilot and Mission down the right.
			return k switch
			{
				0 => new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.TopLeft, PadX = 30, PadY = 120 },
				1 => new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.MiddleLeft, PadX = 30, PadY = 0 },
				3 => new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.BottomLeft, PadX = 30, PadY = 60 },
				2 => new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.TopRight, PadX = 30, PadY = 120 },
				4 => new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.MiddleRight, PadX = 30, PadY = 0 },
				_ => new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.BottomRight, PadX = 30 + (k - 5) * 330, PadY = 60 }
			};
		int i = Math.Max(0, All.ToList().FindIndex(x => x.Id == id));
		// Default places: down the right-hand side, then a second column.
		return new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.TopRight, PadX = 30 + i / 4 * 330, PadY = 120 + i % 4 * 200 };
	}

	public bool InApp(string id) => !HiddenInApp.Contains(id);

	public TelemetryPanelsSettings WithPlace(string id, GroupPanelPlace place) =>
		this with { OnGame = new Dictionary<string, GroupPanelPlace>(OnGame) { [id] = place } };

	public TelemetryPanelsSettings WithInApp(string id, bool show) =>
		this with { HiddenInApp = show ? HiddenInApp.Where(x => x != id).ToList() : HiddenInApp.Append(id).Distinct().ToList() };

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "telemetry-panels.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true, Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } };

	public static TelemetryPanelsSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static TelemetryPanelsSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<TelemetryPanelsSettings>(File.ReadAllText(FilePath), Json) is { } s)
				return s with
				{
					HiddenInApp = s.HiddenInApp ?? new(),
					OnGame = s.OnGame ?? new(),
					Levels = s.Levels ?? new(),
					HiddenSections = s.HiddenSections ?? new(),
					Theme = TelemetryTheme.Named(s.Theme).Name,
					Look = s.Look is "classic" or "glass" or "instruments" ? s.Look : "instruments"
				};
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new TelemetryPanelsSettings();
	}

	public static void Set(TelemetryPanelsSettings settings)
	{
		var clean = settings.OnGame.ToDictionary(kv => kv.Key, kv => kv.Value with
		{
			Scale = Math.Clamp(kv.Value.Scale, PluginRuntime.Panel(kv.Key)?.MinScale ?? 0.6, PluginRuntime.Panel(kv.Key)?.MaxScale ?? 2.5),
			PadX = Math.Clamp(kv.Value.PadX, 0, 5000),
			PadY = Math.Clamp(kv.Value.PadY, 0, 5000)
		});
		Current = settings with { OnGame = clean };
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
