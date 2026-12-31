using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>One button for the Touch Deck: an icon, a name, what it does, and whether it's lit (on) now.</summary>
public sealed record TouchCommand(string Id, string Icon, string Name, Action Run, Func<bool>? IsOn = null, Func<bool>? Enabled = null, bool Accent = false);

/// <summary>
/// v2.1: the tools of whatever builder is open (Route, Map, 3D Terrain, Course), for the Touch Deck and the floating
/// rail. A builder shows its set while it's on screen and hides it when it goes; the deck shows the latest set shown.
/// </summary>
public static class TouchCommands
{
	private static readonly List<(string Feature, IReadOnlyList<TouchCommand> Commands)> Sets = new();

	public static event Action? Changed;

	/// <summary>The tools of the builder open now, or null.</summary>
	public static (string Feature, IReadOnlyList<TouchCommand> Commands)? Current => Sets.Count == 0 ? null : Sets[^1];

	public static void Show(string feature, IReadOnlyList<TouchCommand> commands)
	{
		Sets.RemoveAll(s => s.Feature == feature);
		Sets.Add((feature, commands));
		Changed?.Invoke();
	}

	public static void Hide(string feature)
	{
		if (Sets.RemoveAll(s => s.Feature == feature) > 0) Changed?.Invoke();
	}

	/// <summary>Shows the set while <paramref name="owner"/> is on screen (attached and visible).</summary>
	public static void While(Avalonia.Controls.Control owner, string feature, Func<IReadOnlyList<TouchCommand>> commands)
	{
		owner.AttachedToVisualTree += (_, _) => { if (owner.IsVisible) Show(feature, commands()); };
		owner.DetachedFromVisualTree += (_, _) => Hide(feature);
		owner.PropertyChanged += (_, e) =>
		{
			if (e.Property != Avalonia.Visual.IsVisibleProperty) return;
			if (owner.IsVisible && owner.IsAttachedToVisualTree()) Show(feature, commands());
			else Hide(feature);
		};
	}

	private static bool IsAttachedToVisualTree(this Avalonia.Controls.Control c) => Avalonia.VisualTree.VisualExtensions.GetVisualRoot(c) != null;
}

/// <summary>
/// The Touch Deck (v2.1, owner 30 Dec 2026): a window of big buttons for a touch screen beside the game - a Xeneon Edge,
/// a touch monitor or a tablet. App tabs open pages in Uplink on its own screen, the open builder's tools, quick commands,
/// and telemetry panels if you like. It never takes focus: the game keeps the keyboard and your hands stay on the stick.
/// Kept in touch-deck.json beside the app.
/// </summary>
public sealed record TouchDeckSettings
{
	public bool Shown { get; init; }
	/// <summary>Which screen it goes on: an index into the screens, or -1 for the last screen that isn't the main one.</summary>
	public int Screen { get; init; } = -1;
	/// <summary>"full" (the whole screen), "bar" (one row) or "column" (one column).</summary>
	public string Shape { get; init; } = "full";
	/// <summary>For a bar or a column: the screen's edge it sits on ("top", "bottom", "left", "right").</summary>
	public string Edge { get; init; } = "bottom";
	/// <summary>Button size: 1 = 64 px.</summary>
	public double Scale { get; init; } = 1.0;
	/// <summary>Names under the icons (off: icons only, the tooltip has the name).</summary>
	public bool Labels { get; init; } = true;
	/// <summary>Telemetry panels shown beside the buttons (ids).</summary>
	public List<string> Panels { get; init; } = new();
	/// <summary>v2.1.3: race pages on the deck - "racer" (Ready, countdown, timer, Finish) and "control" (Race Control, staff).</summary>
	public List<string> Race { get; init; } = new();
	/// <summary>v2.1.3: the event's panels on the deck's racer page, when the event allows them: "turn", "rallycards".</summary>
	public List<string> RacePanels { get; init; } = new();
	/// <summary>Quick commands left out (ids).</summary>
	public List<string> HiddenQuick { get; init; } = new();

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "touch-deck.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static TouchDeckSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static TouchDeckSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<TouchDeckSettings>(File.ReadAllText(FilePath), Json) is { } s)
				return s with
				{
					Panels = s.Panels ?? new(),
					Race = s.Race ?? new(),
					RacePanels = s.RacePanels ?? new(),
					HiddenQuick = s.HiddenQuick ?? new(),
					Shape = s.Shape is "full" or "bar" or "column" ? s.Shape : "full",
					Edge = s.Edge is "top" or "bottom" or "left" or "right" ? s.Edge : "bottom",
					Scale = Math.Clamp(s.Scale, 0.6, 2.5)
				};
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new TouchDeckSettings();
	}

	public static void Set(TouchDeckSettings s)
	{
		Current = s with { Scale = Math.Clamp(s.Scale, 0.6, 2.5) };
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	/// <summary>CI previews: for this run only, not saved (so later screenshots don't get the deck).</summary>
	public static void Preview(TouchDeckSettings s)
	{
		Current = s;
		Changed?.Invoke();
	}

	public TouchDeckSettings WithPanel(string id, bool on) =>
		this with { Panels = on ? Panels.Where(p => p != id).Append(id).ToList() : Panels.Where(p => p != id).ToList() };
}
