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
	/// <summary>The panels to offer now: the Dash only while its plugin is on.</summary>
	public static IReadOnlyList<TelemetryPanelInfo> All => Plugins.On(Plugins.Dashes) ? WithDash : Own;

	private static readonly IReadOnlyList<TelemetryPanelInfo> Own = new TelemetryPanelInfo[]
	{
		new("tele-flight", "Flight", "Speed, heading, altitude, height above ground, climb, G, landed, gear and VTOL", "vehicle.state.flight", "At a vehicle's controls"),
		new("tele-vehicle", "Vehicle", "Name, maker, type, health, master mode, lights and doors", "vehicle.state", "At a vehicle's controls"),
		new("tele-assists", "Flight Assists", "Coupled, ESP, gravity compensation, G-Safe, cruise, speed limiter, proximity assist and the rest", "vehicle.state.flight.settings", "At a ship's controls"),
		new("tele-warnings", "Warning Lights", "The ship's annunciator panel: power, weapons, thrusters, shields, cooling, quantum, radar, proximity, hit, missile", "vehicle.state.annunciators", "At a ship's controls"),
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
	private static readonly IReadOnlyList<TelemetryPanelInfo> WithDash = Own.Append(
		new TelemetryPanelInfo(Plugins.DashPanel, "Dash", "A car or truck dashboard showing your vehicle: speed, revs, fuel, hull, shields and warning lamps", "", "")).ToList();

	public static TelemetryPanelInfo? Find(string id) => WithDash.FirstOrDefault(p => p.Id == id);

	/// <summary>Panels hidden from the Telemetry tab's dashboard (shown by default).</summary>
	public List<string> HiddenInApp { get; init; } = new();
	/// <summary>Where each panel sits on the game, and whether it shows there (off by default).</summary>
	public Dictionary<string, GroupPanelPlace> OnGame { get; init; } = new();

	public GroupPanelPlace Place(string id)
	{
		if (OnGame.TryGetValue(id, out GroupPanelPlace? p)) return p;
		if (id == Plugins.DashPanel) return new GroupPanelPlace { Shown = false, Anchor = ScreenAnchor.BottomCentre, PadX = 0, PadY = 20 };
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
				return s with { HiddenInApp = s.HiddenInApp ?? new(), OnGame = s.OnGame ?? new() };
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new TelemetryPanelsSettings();
	}

	public static void Set(TelemetryPanelsSettings settings)
	{
		var clean = settings.OnGame.ToDictionary(kv => kv.Key, kv => kv.Value with
		{
			Scale = Math.Clamp(kv.Value.Scale, kv.Key == Plugins.DashPanel ? 0.4 : 0.6, kv.Key == Plugins.DashPanel ? 5.0 : 2.5),
			PadX = Math.Clamp(kv.Value.PadX, 0, 5000),
			PadY = Math.Clamp(kv.Value.PadY, 0, 5000)
		});
		Current = settings with { OnGame = clean };
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
