using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Panel;

/// <summary>
/// The two looks of the app, Co-Driver (ground) and Co-Pilot (flight), as plain choices in one place.
///
/// The rules that keep the two looks from duplicating or looping:
/// 1. The data doesn't know which look is on. Routes, flight courses, Rally decks, runs, terrain and settings each have
///    one store and one folder; both looks read and write the same files.
/// 2. One editor per kind of thing, opened by id from anywhere (a route in the route editor, a course in the course
///    editor), whichever look you came from.
/// 3. Pages never ask "is this Co-Pilot?" - they ask <see cref="Current"/> what to show and in what order. Adding a
///    difference between the looks means adding a choice here, not an if in a page.
/// 4. Dependencies point one way: data and its rules → screens → this file. Nothing below refers back up.
/// 5. Links work across looks: a page one look leaves out of its menu still opens when something links to it.
/// </summary>
public sealed record AppLook
{
	public required string Id { get; init; }
	/// <summary>"Co-Driver" or "Co-Pilot": the title bar, window title, messages.</summary>
	public required string Name { get; init; }
	public required string Logo { get; init; }
	/// <summary>About ▸ Co-Driver and Co-Pilot: who this look is for, in one line.</summary>
	public string For { get; init; } = "";
	/// <summary>About ▸ Co-Driver and Co-Pilot: how a racer uses this look, step by step.</summary>
	public IReadOnlyList<string> HowToUse { get; init; } = Array.Empty<string>();
	public required string Tip { get; init; }

	/// <summary>The left menu, top to bottom (Account and Settings stay at the bottom in both).</summary>
	public required IReadOnlyList<string> Menu { get; init; }

	/// <summary>The tab a page opens on when no tab is asked for (page id → tab id).</summary>
	public IReadOnlyDictionary<string, string> FirstTab { get; init; } = new Dictionary<string, string>();

	/// <summary>Race ▸ Practice: the cards, top to bottom (flight, route, ghost, control).</summary>
	public required IReadOnlyList<string> PracticeCards { get; init; }

	/// <summary>Panels / HUD: the settings sections, top to bottom.</summary>
	public required IReadOnlyList<string> HudSections { get; init; }

	/// <summary>Panels / HUD and the gear lists: these panels first.</summary>
	public IReadOnlyList<string> PanelsFirst { get; init; } = Array.Empty<string>();

	public required string HudBlurb { get; init; }

	/// <summary>The first time this look is picked, these panels are switched on (unless set before).</summary>
	public bool TurnOnFlightPanels { get; init; }

	/// <summary>Words that differ: "route"/"course", "drive"/"fly", "driver"/"pilot", "vehicle"/"ship".</summary>
	public IReadOnlyDictionary<string, string> Words { get; init; } = new Dictionary<string, string>();

	/// <summary>A word in this look (the Co-Driver word is the key).</summary>
	public string Word(string coDriverWord) => Words.TryGetValue(coDriverWord, out string? w) ? w : coDriverWord;

	/// <summary>The panel order for lists: <see cref="PanelsFirst"/> first, the rest as they were.</summary>
	public IEnumerable<T> PanelOrder<T>(IEnumerable<T> panels, Func<T, string> id)
	{
		var list = panels.ToList();
		return list.OrderBy(p => PanelsFirst.ToList().IndexOf(id(p)) is int i && i >= 0 ? i : PanelsFirst.Count).ThenBy(list.IndexOf);
	}

	/// <summary>Arranges built pieces (by key) in this look's order; keys it doesn't name go last, as given.</summary>
	public static IEnumerable<T> InOrder<T>(IReadOnlyList<string> order, IReadOnlyList<(string Key, T Item)> pieces)
	{
		var keys = order.ToList();
		return pieces.OrderBy(p => keys.IndexOf(p.Key) is int i && i >= 0 ? i : keys.Count + pieces.ToList().IndexOf(p)).Select(p => p.Item);
	}

	// ─────────────────────────── the two looks

	/// <summary>Every page either look can open (rule 5).</summary>
	public static readonly IReadOnlyList<string> AllPages = new[] { "home", "telemetry", "race", "teams", "hud", "maps", "tracks", "routes", "activity", "racecontrol", "account", "settings" };

	public static readonly AppLook CoDriver = new()
	{
		Id = AppFlavour.Driver,
		Name = "Co-Driver",
		Logo = "co-driver-logo",
		Tip = "Ground racing: routes, Nav Map, Rally Cards",
		For = "Ground racing - rallies, sprints and endurance runs in rovers, buggies and bikes, where the terrain is the track.",
		HowToUse = new[]
		{
			"Build a route by driving it and marking points, or import one from your event.",
			"Learn it with the Nav Map, turn cards and your own Rally Cards (pace notes you flip with hotkeys).",
			"Practise against your best run or a ghost, then race in a party or an Interstellar event.",
			"Routes opens on My Routes; the HUD puts the route bar, Nav Map and trip meter first."
		},
		Menu = new[] { "home", "telemetry", "race", "teams", "hud", "maps", "tracks", "routes", "activity", "racecontrol" },
		FirstTab = new Dictionary<string, string> { ["routes"] = "myroutes" },
		PracticeCards = new[] { "route", "ghost", "control", "flight" },
		HudSections = new[] { "panels", "gears", "screen", "route", "navto", "heading", "trip", "rally", "flight", "lock" },
		HudBlurb = "What Co-Driver draws over the game: the Game HUD, overlay markers, route bar, Nav Map, race panel, Rally Cards, trip meter, heading tape, Flight HUD, party and team status, and telemetry panels."
	};

	public static readonly AppLook CoPilot = new()
	{
		Id = AppFlavour.Pilot,
		Name = "Co-Pilot",
		Logo = "co-pilot-logo",
		Tip = "Ship racing: flight courses in 3D, gates, ceilings and floors, the heading tape",
		For = "Ship racing - gate courses flown low and fast, with ceilings and floors, where the line through each gate is the track.",
		HowToUse = new[]
		{
			"Build a flight course in 3D: place sphere and plane gates where you are, set the order, laps and height limits.",
			"Fly it with the Flight HUD and heading tape (turned on for you), and telemetry panels for speed, altitude and G.",
			"Practise the course first, then race it in a party or an Interstellar flight event.",
			"Routes opens on Flight courses; the words say course, fly and ship instead of route, drive and vehicle."
		},
		Menu = new[] { "home", "telemetry", "race", "teams", "hud", "maps", "tracks", "routes", "activity", "racecontrol" },
		FirstTab = new Dictionary<string, string> { ["routes"] = "flight" },
		PracticeCards = new[] { "flight", "route", "ghost", "control" },
		HudSections = new[] { "panels", "gears", "screen", "flight", "heading", "route", "navto", "trip", "rally", "lock" },
		PanelsFirst = new[] { "flighthud", "heading" },
		HudBlurb = "What Co-Pilot draws over the game: the Flight HUD and heading tape first, then the Game HUD, overlay markers, route bar, Nav Map, race panel, Rally Cards, trip meter, party and team status, and telemetry panels.",
		TurnOnFlightPanels = true,
		Words = new Dictionary<string, string> { ["route"] = "course", ["Route"] = "Course", ["drive"] = "fly", ["driver"] = "pilot", ["vehicle"] = "ship" }
	};

	public static IReadOnlyList<AppLook> All { get; } = new[] { CoDriver, CoPilot };

	/// <summary>The look in use (saved by <see cref="AppFlavour"/>).</summary>
	public static AppLook Current => AppFlavour.IsPilot ? CoPilot : CoDriver;
}
