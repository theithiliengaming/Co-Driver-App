using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>A plugin of Interstellar Uplink (v2.0): Co-Driver (ground), Co-Pilot (flight), later Industry and Surveyor.</summary>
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
	/// <summary>Panels that belong to Uplink itself (telemetry, the Game HUD, party and team status).</summary>
	public const string Uplink = "uplink";

	public static readonly IReadOnlyList<PluginInfo> All = new[]
	{
		new PluginInfo
		{
			Id = CoDriver, Name = "Co-Driver", Lead = "Co", Logo = "co-driver-logo",
			About = "Ground racing: rallies, sprints and endurance runs in rovers, buggies and bikes, where the terrain is the track. Routes with notes and turn calls, the route bar, Nav Map, Rally Cards, trip meter and speedometer."
		},
		new PluginInfo
		{
			Id = CoPilot, Name = "Co-Pilot", Lead = "Co", Logo = "co-pilot-logo",
			About = "Ship racing: gate courses flown low and fast, with ceilings and floors, where the line through each gate is the track. Flight courses, the Flight HUD and the heading tape."
		},
		new PluginInfo
		{
			Id = Industry, Name = "Industry", Lead = "", Logo = "industry-logo", Ready = false,
			About = "Industry events: salvage, cargo and mining sprints and series, with run logging and standings."
		}
	};

	/// <summary>The plugins that can be switched on now.</summary>
	public static IEnumerable<PluginInfo> Ready => All.Where(p => p.Ready);

	public static PluginInfo? Find(string id) => All.FirstOrDefault(p => p.Id == id);

	private static string FilePath => Path.Combine(global::Uplink.Contracts.UserData.Folder, "plugins.json");
	private static HashSet<string>? _off;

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
			}
			catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { _off = new HashSet<string>(StringComparer.Ordinal); }
			return _off;
		}
	}

	private sealed class PluginsFile
	{
		public List<string>? Off { get; set; }
	}

	/// <summary>On unless switched off (Uplink's own panels are always on; plugins not ready yet are off).</summary>
	public static bool On(string id) => id == Uplink || (Find(id) is { Ready: true } && !Off.Contains(id));

	public static void Set(string id, bool on)
	{
		if (id == Uplink || (on ? !Off.Remove(id) : !Off.Add(id))) return;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(new PluginsFile { Off = Off.OrderBy(x => x).ToList() })); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	/// <summary>The look the app leads with: Co-Pilot when it's the only one of the two on, else Co-Driver.</summary>
	public static string Flavour => !On(CoDriver) && On(CoPilot) ? AppFlavour.Pilot : AppFlavour.Driver;

	/// <summary>Which plugin a panel on the game belongs to.</summary>
	public static string OfPanel(string panelId) => panelId switch
	{
		"routebar" or "position" or "notes" or "turn" or "navmap" or "rallycards" or "tripmeter" or "speedo" => CoDriver,
		"flighthud" or "heading" => CoPilot,
		_ => Uplink
	};

	/// <summary>
	/// Every plugin that offers a panel. The Nav Map and the heading tape are one panel each (one window, one set of
	/// settings), offered by both Co-Driver and Co-Pilot: listed under both, and on while either plugin is.
	/// </summary>
	public static IReadOnlyList<string> PluginsOfPanel(string panelId) => panelId switch
	{
		"navmap" or "heading" => new[] { CoDriver, CoPilot },
		_ => new[] { OfPanel(panelId) }
	};

	/// <summary>Whether a panel's plugin (either one, for a shared panel) is on.</summary>
	public static bool PanelOn(string panelId) => PluginsOfPanel(panelId).Any(On);

	/// <summary>The heading for a group of panels.</summary>
	public static string Title(string id) => id == Uplink ? "Interstellar Uplink" : Find(id)?.Name ?? id;
}
