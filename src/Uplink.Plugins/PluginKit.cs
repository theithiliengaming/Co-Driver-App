using Avalonia.Controls;
using Uplink.Telemetry;

namespace Uplink.Plugins;

/// <summary>
/// A plugin of Interstellar Uplink (v2.0 plugin kit). Uplink makes one with its parameterless constructor, calls
/// <see cref="Start"/> once when the plugin is switched on, and <see cref="Stop"/> when it's switched off or Uplink closes.
/// Everything a plugin adds goes through the <see cref="IPluginHost"/> it's given.
/// </summary>
public interface IUplinkPlugin
{
	void Start(IPluginHost host);
	void Stop();
}

/// <summary>
/// What Uplink offers a plugin. Read-only access to the game (position, body, telemetry): a plugin shows things, it
/// never drives the race or the game. Uplink decides what's shown when: an event's panel rules switch plugin panels off
/// like any telemetry panel, and the racer can switch the plugin off.
/// </summary>
public interface IPluginHost
{
	/// <summary>The plugin kit version (1 in v2.0).</summary>
	int Api { get; }
	/// <summary>Uplink's version ("2.0", or "dev" in a development build).</summary>
	string AppVersion { get; }
	/// <summary>The plugin's own folder for its files, in the racer's Uplink folder (made on first use). Stays on this PC.</summary>
	string DataFolder { get; }
	/// <summary>The plugin's own program folder (where plugin.json is), for files it ships with.</summary>
	string PluginFolder { get; }
	/// <summary>What Uplink reads from the game.</summary>
	IPluginReadings Readings { get; }
	/// <summary>Adds a panel: shown in Panels / HUD under the plugin, on the game, in the app, in a window or on a custom tab.</summary>
	void AddPanel(PluginPanel panel);
	/// <summary>The plugin's own settings, shown on its card under Plugins (⚙).</summary>
	void AddSettings(Func<Control> settings);
	/// <summary>
	/// Kit 2 (v2.0, Interstellar's own plugins): this plugin brings one of Uplink's making tool sets - "routes" (Co-Driver:
	/// the route editor, Record a Route, New from Places and Points, Merge, Copy Points), "flight-courses" (Co-Pilot: the
	/// Flight Course editor) or "terrain" (Surveyor: capture, marks, features, mesh shaping, exports). Uplink shows those
	/// tools while the plugin is on. Each set can only come from its own plugin.
	/// </summary>
	void Offer(string toolSet);

	/// <summary>A short message in Uplink's status line.</summary>
	void Say(string message);
	/// <summary>A line in Uplink's log (Settings ▸ Support sends it when the racer asks for help).</summary>
	void Log(string message);
}

/// <summary>What Uplink reads from the game, shared with plugins. All of it stays on the player's PC.</summary>
public interface IPluginReadings
{
	/// <summary>The last position Uplink read (r_DisplayInfo), or null.</summary>
	PluginPosition? Position { get; }
	/// <summary>The latest game telemetry frame (Star Citizen 5.0 and later, when the player switches it on), or null.</summary>
	TelemetrySnapshot? Telemetry { get; }
	/// <summary>Whether the game's telemetry is connected now.</summary>
	bool TelemetryLive { get; }
	/// <summary>Raised on the UI thread each time Uplink reads a new position.</summary>
	event Action<PluginPosition>? Moved;
}

/// <summary>
/// A position Uplink read from the game: kilometres in the moon's or planet's own frame (as routes and tracks use), its
/// container ("OOC_Stanton_2b_Daymar") and name ("Daymar"), the time, and the camera's angles when known.
/// </summary>
public sealed record PluginPosition(double XKm, double YKm, double ZKm, string Container, string Body, DateTime Utc, double? PitchDeg, double? YawDeg, double? RollDeg);

/// <summary>
/// A panel a plugin offers. Its id must start with tele-&lt;plugin id&gt;- (so it's a telemetry panel, and events that switch
/// telemetry panels off switch it off too). Uplink places it on the game, in the app, in a window or on a custom tab, and
/// keeps where the racer put it.
/// </summary>
public sealed class PluginPanel
{
	public required string Id { get; init; }
	public required string Name { get; init; }
	/// <summary>One line on its card in Panels / HUD.</summary>
	public string What { get; init; } = "";
	/// <summary>When it has nothing to show ("At a vehicle's controls").</summary>
	public string Missing { get; init; } = "";
	/// <summary>Size at scale 1, in pixels.</summary>
	public double Width { get; init; } = 320;
	public double Height { get; init; } = 200;
	/// <summary>How small and large the racer can scale it on the game.</summary>
	public double MinScale { get; init; } = 0.6;
	public double MaxScale { get; init; } = 2.5;
	/// <summary>Where it goes on the game the first time it's shown: TopLeft, TopCentre, TopRight, MiddleLeft, MiddleRight, BottomLeft, BottomCentre or BottomRight.</summary>
	public string Anchor { get; init; } = "TopRight";
	/// <summary>
	/// What it's for, so it shows at the right time when panels switch by vehicle: Any (always), Ground (in ground
	/// vehicles), Flight (in ships) or Vehicle (in any vehicle, not on foot). The racer can change it.
	/// </summary>
	public string Use { get; init; } = "Any";
	/// <summary>Makes the panel's view. Called for each place it's shown, on the UI thread.</summary>
	public required Func<Control> View { get; init; }
	/// <summary>Its small picture on its card in Panels / HUD (the view itself when not given).</summary>
	public Func<Control>? Preview { get; init; }
	/// <summary>Its settings beside the panel (⚙), if it has any.</summary>
	public Func<Control>? Settings { get; init; }
}
