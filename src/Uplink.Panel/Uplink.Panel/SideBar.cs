using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>One panel in the Side Bar: which, and how big next to the others (1 = normal).</summary>
public sealed record SideBarItem(string Id, double Size = 1.0);

/// <summary>
/// v2.1.2 Side Bar (owner, 30 Dec 2026): one bar that holds telemetry panels, standing on one edge - upright along the
/// left or right, or across the top or bottom - on the game or on another screen (a tablet, a Xeneon Edge). It keeps
/// its place and length. What's in it changes with what you're doing: at a vehicle's controls it shows your vehicle
/// list (Flight, Fuel & Quantum, ... first and big), on foot your on-foot list (vitals, mission, ...). The panels look
/// the same as anywhere else; the bar only sizes them, and shrinks them all a little when they wouldn't fit.
/// Kept in side-bar.json beside the app.
/// </summary>
public sealed record SideBarSettings
{
	public bool Shown { get; init; }
	/// <summary>-2: on the game (over its window); -1: the last screen that isn't the main one; 0 and up: that screen.</summary>
	public int Screen { get; init; } = -2;
	/// <summary>"left", "right" (upright) or "top", "bottom" (across).</summary>
	public string Edge { get; init; } = "left";
	/// <summary>How much of the edge it takes, in percent, from the middle.</summary>
	public int LengthPct { get; init; } = 100;
	/// <summary>Panel size: 1 = the panels' own size (300 wide).</summary>
	public double Scale { get; init; } = 1.0;
	/// <summary>Space between panels, in pixels: 0 joins them into one frame.</summary>
	public int Gap { get; init; } = 8;
	/// <summary>
	/// One shared column (owner, 30 Dec 2026): every panel's frame takes the bar's width (upright) or height (across), so
	/// the panels nest into one block. A smaller panel keeps its smaller graphics; only its frame fills out.
	/// </summary>
	public bool Match { get; init; } = true;
	/// <summary>Where the group sits along its edge: "start" (top or left), "center" or "end" (bottom or right).</summary>
	public string Align { get; init; } = "start";
	/// <summary>A nudge along the edge, in pixels (+ down or right).</summary>
	public int Offset { get; init; }
	/// <summary>Space from the edge, in pixels.</summary>
	public int Margin { get; init; } = 16;
	public List<SideBarItem> Vehicle { get; init; } = new() { new("tele-i-flight", 1.0), new("tele-i-fuel", 1.0), new("tele-i-ship", 0.75), new("tele-i-mission", 0.75) };
	public List<SideBarItem> OnFoot { get; init; } = new() { new("tele-i-pilot", 1.0), new("tele-i-mission", 1.0), new("tele-game", 0.75) };

	public bool Upright => Edge is "left" or "right";

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "side-bar.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static SideBarSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static SideBarSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<SideBarSettings>(File.ReadAllText(FilePath), Json) is { } s)
				return Clean(s);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new SideBarSettings();
	}

	private static SideBarSettings Clean(SideBarSettings s) => s with
	{
		Edge = s.Edge is "left" or "right" or "top" or "bottom" ? s.Edge : "left",
		LengthPct = Math.Clamp(s.LengthPct, 20, 100),
		Scale = Math.Clamp(s.Scale, 0.5, 2.5),
		Gap = Math.Clamp(s.Gap, 0, 60),
		Margin = Math.Clamp(s.Margin, 0, 400),
		Align = s.Align is "start" or "center" or "end" ? s.Align : "start",
		Offset = Math.Clamp(s.Offset, -4000, 4000),
		Vehicle = (s.Vehicle ?? new()).Where(i => i != null && i.Id != null).Select(i => i.Id == "tele-i-foot" ? i with { Id = "tele-i-pilot" } : i).DistinctBy(i => i.Id).Select(i => i with { Size = Math.Clamp(i.Size, 0.4, 2.0) }).ToList(),
		OnFoot = (s.OnFoot ?? new()).Where(i => i != null && i.Id != null).Select(i => i.Id == "tele-i-foot" ? i with { Id = "tele-i-pilot" } : i).DistinctBy(i => i.Id).Select(i => i with { Size = Math.Clamp(i.Size, 0.4, 2.0) }).ToList()
	};

	public static void Set(SideBarSettings s)
	{
		Current = Clean(s);
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	/// <summary>CI previews: for this run only, not saved.</summary>
	public static void Preview(SideBarSettings s)
	{
		Current = Clean(s);
		Changed?.Invoke();
	}

	/// <summary>
	/// v2.1.3 (owner, 31 Dec 2026): editing the bar where it is, at full size - drag panels to reorder, drag the bar to
	/// an edge. For this run only; the bar shows the list being edited.
	/// </summary>
	public static bool Editing { get; private set; }
	public static bool EditingVehicle { get; private set; } = true;
	public static event Action? EditingChanged;

	public static void SetEditing(bool on, bool? vehicle = null)
	{
		Editing = on;
		if (vehicle is bool v) EditingVehicle = v;
		EditingChanged?.Invoke();
		Changed?.Invoke();
	}

	/// <summary>Sizes a panel can take, smallest first.</summary>
	public static readonly double[] Steps = { 0.55, 0.75, 1.0, 1.25 };

	public static double Step(double size, int by)
	{
		int i = Array.FindIndex(Steps, z => Math.Abs(z - size) < 0.06);
		if (i < 0) i = 2;
		return Steps[Math.Clamp(i + by, 0, Steps.Length - 1)];
	}

	/// <summary>CI: show the on-foot list even with the sample's vehicle.</summary>
	public static bool ForceOnFoot;

	public List<SideBarItem> ListFor(bool vehicle) => vehicle ? Vehicle : OnFoot;

	public SideBarSettings WithList(bool vehicle, List<SideBarItem> list) => vehicle ? this with { Vehicle = list } : this with { OnFoot = list };
}
