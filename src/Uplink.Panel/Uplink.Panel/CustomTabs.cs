using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>One thing on a custom tab: a telemetry panel (its own live copy) or a HUD panel (moved here from where it was).</summary>
public sealed class CustomTabItem
{
	/// <summary>"telemetry" or "hud".</summary>
	public string Kind { get; set; } = CustomTabs.Telemetry;
	public string Id { get; set; } = "";
}

public sealed class CustomTab
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public List<CustomTabItem> Items { get; set; } = new();
}

/// <summary>
/// Telemetry ▸ Create a Tab (v1.5.3): the racer's own tabs, each a blank board they fill with telemetry panels and HUD panels
/// - live, working as they do anywhere else, and under the same event rules. Saved in custom-tabs.json.
/// <para>A telemetry panel can be on several tabs (each is its own live copy). A HUD panel is one window's content, so it's in
/// one place at a time: putting it on a tab moves it there (its place becomes the tab), and taking it off puts it back on the
/// game.</para>
/// </summary>
public static class CustomTabs
{
	public const string Telemetry = "telemetry";
	public const string Hud = "hud";
	public const string PlacePrefix = "tab:";
	public const int MaxTabs = 8;
	public const int MaxItems = 24;

	/// <summary>The HUD panels a tab can hold (their router ids and names).</summary>
	public static readonly (string Id, string Name)[] HudPanels =
	{
		("hud", "Game HUD"), ("routebar", "Route Bar"), ("navmap", "Nav Map"), ("racepanel", "Race Panel"), ("rallycards", "Rally Cards"),
		("tripmeter", "Trip Meter"), ("heading", "Heading Tape"), ("flighthud", "Flight HUD"), ("speedo", "Speedometer"),
		("party", "Party Status"), ("team", "Team Status")
	};

	private static string FilePath => Path.Combine(global::Uplink.Contracts.UserData.Folder, "custom-tabs.json");
	private static List<CustomTab>? _tabs;

	/// <summary>A tab was made, renamed or deleted (the Telemetry page rebuilds its tab strip).</summary>
	public static event Action? ListChanged;
	/// <summary>A tab's items changed.</summary>
	public static event Action<string>? ItemsChanged;

	public static IReadOnlyList<CustomTab> All => Tabs;

	private static List<CustomTab> Tabs
	{
		get
		{
			if (_tabs != null) return _tabs;
			try { _tabs = File.Exists(FilePath) ? JsonSerializer.Deserialize<List<CustomTab>>(File.ReadAllText(FilePath)) ?? new() : new(); }
			catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { _tabs = new(); }
			return _tabs;
		}
	}

	public static CustomTab? Find(string? id) => Tabs.FirstOrDefault(t => t.Id == id);

	private static void Save()
	{
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Tabs, new JsonSerializerOptions { WriteIndented = true })); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>Previews (--customtab-preview): a "Cockpit" tab with fixed id "demo", two telemetry panels and the speedometer.</summary>
	public static void Preview()
	{
		_tabs = new List<CustomTab> { new CustomTab { Id = "demo", Name = "Cockpit", Items = { new CustomTabItem { Id = "tele-flight" }, new CustomTabItem { Id = "tele-vehicle" }, new CustomTabItem { Kind = Hud, Id = "speedo" } } } };
	}

	public static string? Create(string? name, out string? problem)
	{
		problem = null;
		string clean = (name ?? "").Trim();
		if (clean.Length == 0) clean = "My Tab " + (Tabs.Count + 1);
		if (clean.Length > 24) clean = clean[..24];
		if (Tabs.Count >= MaxTabs) { problem = $"at most {MaxTabs} tabs"; return null; }
		CustomTab tab = new CustomTab { Id = Guid.NewGuid().ToString("N")[..8], Name = clean };
		Tabs.Add(tab);
		Save();
		ListChanged?.Invoke();
		return tab.Id;
	}

	public static void Rename(string id, string name)
	{
		if (Find(id) is not { } tab || string.IsNullOrWhiteSpace(name)) return;
		tab.Name = name.Trim().Length > 24 ? name.Trim()[..24] : name.Trim();
		Save();
		ListChanged?.Invoke();
	}

	/// <summary>Deletes a tab; its HUD panels go back on the game.</summary>
	public static void Delete(string id)
	{
		if (Find(id) is not { } tab) return;
		foreach (CustomTabItem item in tab.Items.Where(i => i.Kind == Hud).ToList()) if (PanelPlaces.Get(item.Id) == PlacePrefix + id) PanelPlaces.Set(item.Id, PanelPlaces.Game);
		Tabs.Remove(tab);
		Save();
		ListChanged?.Invoke();
	}

	public static bool Add(string tabId, string kind, string id)
	{
		if (Find(tabId) is not { } tab || tab.Items.Count >= MaxItems) return false;
		if (tab.Items.Any(i => i.Kind == kind && i.Id == id)) return false;
		if (kind == Hud)
		{
			// One place at a time: take it off any other tab, then move it here.
			foreach (CustomTab other in Tabs.Where(t => t != tab)) other.Items.RemoveAll(i => i.Kind == Hud && i.Id == id);
			PanelPlaces.Set(id, PlacePrefix + tabId);
		}
		tab.Items.Add(new CustomTabItem { Kind = kind, Id = id });
		Save();
		ItemsChanged?.Invoke(tabId);
		return true;
	}

	public static void Remove(string tabId, string kind, string id)
	{
		if (Find(tabId) is not { } tab) return;
		if (tab.Items.RemoveAll(i => i.Kind == kind && i.Id == id) == 0) return;
		if (kind == Hud && PanelPlaces.Get(id) == PlacePrefix + tabId) PanelPlaces.Set(id, PanelPlaces.Game);
		Save();
		ItemsChanged?.Invoke(tabId);
	}

	/// <summary>Moves an item one step earlier (-1) or later (+1) on its tab.</summary>
	public static void Move(string tabId, int index, int step)
	{
		if (Find(tabId) is not { } tab || index < 0 || index >= tab.Items.Count) return;
		int to = Math.Clamp(index + step, 0, tab.Items.Count - 1);
		if (to == index) return;
		CustomTabItem item = tab.Items[index];
		tab.Items.RemoveAt(index);
		tab.Items.Insert(to, item);
		Save();
		ItemsChanged?.Invoke(tabId);
	}

	/// <summary>The panel's place was changed elsewhere (In the App, a window, the game): it's no longer on its tab.</summary>
	public static void PlaceChanged()
	{
		bool changed = false;
		foreach (CustomTab tab in Tabs)
			foreach (CustomTabItem item in tab.Items.Where(i => i.Kind == Hud).ToList())
				if (PanelPlaces.Get(item.Id) != PlacePrefix + tab.Id) { tab.Items.Remove(item); changed = true; ItemsChanged?.Invoke(tab.Id); }
		if (changed) Save();
	}
}
