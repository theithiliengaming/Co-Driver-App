using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Contracts;

namespace Uplink.Panel;

/// <summary>
/// v2.0 step 4 in the app: the racer's choices (switch by vehicle on or off, and what each panel is for) and the one
/// <see cref="PanelFit"/> the overlay asks each time it draws. Saved in panel-use.json in the racer's Uplink folder.
/// </summary>
public static class VehiclePanels
{
	private sealed class SavedFile
	{
		public bool Switch { get; set; } = true;
		public Dictionary<string, string>? Uses { get; set; }
	}

	private static string FilePath => Path.Combine(UserData.Folder, "panel-use.json");
	private static SavedFile? _saved;
	private static readonly PanelFit Fit = new();

	/// <summary>Something changed what shows: the racer's choices, or the vehicle you're in.</summary>
	public static event Action? Changed;

	private static SavedFile Saved
	{
		get
		{
			if (_saved != null) return _saved;
			try { _saved = File.Exists(FilePath) ? JsonSerializer.Deserialize<SavedFile>(File.ReadAllText(FilePath)) : null; }
			catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { _saved = null; }
			return _saved ??= new SavedFile();
		}
	}

	private static void Save()
	{
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Saved)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	/// <summary>Panels switch by vehicle (on by default). Off: every panel switched on shows all the time, as in v1.x.</summary>
	public static bool Switching
	{
		get => Saved.Switch;
		set { if (Saved.Switch == value) return; Saved.Switch = value; Save(); }
	}

	/// <summary>What a panel is for: the racer's choice, else its default.</summary>
	public static PanelUse UseOf(string panelId) =>
		Saved.Uses != null && Saved.Uses.TryGetValue(panelId, out string? u) && Enum.TryParse(u, out PanelUse use) ? use : DefaultUse(panelId);

	private static PanelUse DefaultUse(string panelId) =>
		PluginRuntime.Panel(panelId) is { } plugin && Enum.TryParse(plugin.Use, true, out PanelUse own) ? own : PanelFit.DefaultUse(panelId);

	public static void SetUse(string panelId, PanelUse use)
	{
		Saved.Uses ??= new Dictionary<string, string>();
		if (use == DefaultUse(panelId)) Saved.Uses.Remove(panelId); else Saved.Uses[panelId] = use.ToString();
		Save();
	}

	/// <summary>Whether a switched-on panel shows now (always true with switching off).</summary>
	public static bool Fits(string panelId) => !Switching || Fit.Fits(UseOf(panelId), Plugins.Flavour);

	/// <summary>Why a switched-on panel is put away now, for its card; null when it shows.</summary>
	public static string? Asleep(string panelId)
	{
		if (Fits(panelId)) return null;
		return UseOf(panelId) switch
		{
			PanelUse.Vehicle => "Put away while you're on foot",
			PanelUse.Ground => Fit.Seated == null ? "Put away: Uplink is leading with flight (Co-Pilot in front)" : "Put away while you're in a ship",
			PanelUse.Flight => Fit.Seated == null ? "Put away: Uplink is leading with ground (Co-Driver in front)" : "Put away while you're in a ground vehicle",
			_ => null
		};
	}

	/// <summary>Where you are now, in words (Panels / HUD).</summary>
	public static string NowWords() => (Fit.OnFoot ? "On foot · " : "") + (Fit.Seated switch
	{
		PanelFit.Kind.Ground => "ground panels (last in a ground vehicle)",
		PanelFit.Kind.Flight => "flight panels (last in a ship)",
		_ => (Fit.Now(Plugins.Flavour) == PanelFit.Kind.Flight ? "flight" : "ground") + " panels (no vehicle seen yet: following the plugin in front)"
	});

	/// <summary>Called by the overlay's clock: takes in the latest telemetry.</summary>
	public static void Tick()
	{
		if (Fit.Observe(GameTelemetryHub.Current?.Latest, DateTime.UtcNow)) Changed?.Invoke();
	}
}
