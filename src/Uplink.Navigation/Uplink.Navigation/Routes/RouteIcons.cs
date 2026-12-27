using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>
/// An icon a racer can give a route point, drawn in a 16 x 16 box from SVG path data, in layers:
/// <list type="number">
/// <item><see cref="Shape"/>: filled with the point's colour, outlined dark.</item>
/// <item><see cref="Line"/>: line art (road-book style) stroked in the point's colour over a dark halo, so it
/// reads on bright snow and dark rock alike.</item>
/// <item><see cref="Symbol"/>: stroked dark when it sits on the shape, in the point's colour when beside it.</item>
/// <item><see cref="Text"/>: letters in the middle (waypoint letters, DSS, SA...), dark on the shape.</item>
/// </list>
/// </summary>
public sealed record RouteIcon(string Id, string Name)
{
	public string Group { get; init; } = RouteIcons.Waypoints;

	public string? Shape { get; init; }

	public string? Line { get; init; }

	/// <summary>Areas filled dark on top of the shape (the finish flag's checks).</summary>
	public string? Dark { get; init; }

	public string? Symbol { get; init; }

	public bool SymbolOnShape { get; init; } = true;

	public string? Text { get; init; }

	/// <summary>Font size of <see cref="Text"/> in the 16-unit box.</summary>
	public double TextSize { get; init; } = 9.0;

	/// <summary>The colour a point takes when given this icon while it still has the default colour.</summary>
	public string? SuggestedColour { get; init; }
}

public static class RouteIcons
{
	public const string Default = "waypoint";

	public const string Waypoints = "Waypoints";

	public const string Cautions = "Cautions";

	public const string Terrain = "Terrain";

	public const string Directions = "Directions & notes";

	/// <summary>v2.0.1: places in the 'verse - outposts, facilities, forts, stations - for routes made from place lists.</summary>
	public const string Places = "Places";

	public static IReadOnlyList<string> Groups { get; } = [Waypoints, Cautions, Terrain, Directions, Places];

	private const string Circle = "M1.5,8 A6.5,6.5 0 1,1 14.5,8 A6.5,6.5 0 1,1 1.5,8 Z";

	private const string Plate = "M1.5,3.5 L14.5,3.5 Q15.5,3.5 15.5,4.5 L15.5,11.5 Q15.5,12.5 14.5,12.5 L1.5,12.5 Q0.5,12.5 0.5,11.5 L0.5,4.5 Q0.5,3.5 1.5,3.5 Z";

	private const string Red = "#FF4D4D";

	/// <summary>
	/// Kept to what a Star Citizen ground route needs. The caution marks and waypoint letters follow rally
	/// road-book practice (one to three "!", C / N waypoints, CP), drawn simply.
	/// </summary>
	public static IReadOnlyList<RouteIcon> All { get; } =
	[
		// Waypoints
		new("waypoint", "Waypoint") { Group = Waypoints, Shape = "M8,1 L15,8 L8,15 L1,8 Z" },
		new("checkpoint", "Checkpoint  CP") { Group = Waypoints, Shape = Plate, Text = "CP", TextSize = 7.0, SuggestedColour = "#A97BFF" },
		new("wp-control", "Control waypoint  C") { Group = Waypoints, Shape = Circle, Text = "C", SuggestedColour = "#FFE45C" },
		new("wp-navigation", "Navigation waypoint  N") { Group = Waypoints, Shape = Circle, Text = "N", SuggestedColour = "#FF6BD6" },
		new("start", "Start") { Group = Waypoints, Shape = Circle, Symbol = "M6,4.6 L11.6,8 L6,11.4 Z", SuggestedColour = "#5BE37D" },
		new("finish", "Finish") { Group = Waypoints, Shape = "M3,1.5 L14.5,1.5 L14.5,9.5 L3,9.5 Z", Dark = "M3,1.5 L5.9,1.5 L5.9,5.5 L3,5.5 Z M8.75,1.5 L11.6,1.5 L11.6,5.5 L8.75,5.5 Z M5.9,5.5 L8.75,5.5 L8.75,9.5 L5.9,9.5 Z M11.6,5.5 L14.5,5.5 L14.5,9.5 L11.6,9.5 Z", Symbol = "M3,1 L3,15.2", SymbolOnShape = false, SuggestedColour = "#F2F6F8" },

		// Cautions
		new("caution-1", "Caution  !") { Group = Cautions, Shape = Bars(1), SuggestedColour = "#FFE45C" },
		new("caution-2", "Caution  !!") { Group = Cautions, Shape = Bars(2), SuggestedColour = "#FF8A3D" },
		new("caution-3", "Caution  !!!") { Group = Cautions, Shape = Bars(3), SuggestedColour = Red },
		new("hazard", "Hazard") { Group = Cautions, Shape = "M8,1 L15.5,14.5 L0.5,14.5 Z", Symbol = "M8,5.5 L8,10 M8,11.8 L8,12.6", SuggestedColour = "#FFB020" },
		new("slow", "Slow down") { Group = Cautions, Shape = "M5,0.8 L11,0.8 L15.2,5 L15.2,11 L11,15.2 L5,15.2 L0.8,11 L0.8,5 Z", Symbol = "M5,8 L11,8", SuggestedColour = Red },

		// Terrain
		new("rocks", "Rocks") { Group = Terrain, Shape = "M1,12 A3,3 0 1,1 7,12 A3,3 0 1,1 1,12 Z M7.5,11 A3.75,3.75 0 1,1 15,11 A3.75,3.75 0 1,1 7.5,11 Z M4,5.5 A2.75,2.75 0 1,1 9.5,5.5 A2.75,2.75 0 1,1 4,5.5 Z" },
		new("steep", "Steep slope") { Group = Terrain, Shape = "M0.5,14.5 L15.5,14.5 L15.5,1.5 Z" },
		new("cliff", "Cliff / drop") { Group = Terrain, Shape = "M0.5,2.5 L9.5,2.5 L9.5,14.5 L0.5,14.5 Z", Symbol = "M12.5,4 L12.5,13 M10.5,11 L12.5,13 L14.5,11", SymbolOnShape = false, SuggestedColour = Red },
		new("canyon", "Canyon") { Group = Terrain, Shape = "M0.5,3 L4.5,3 L6.5,13.5 L9.5,13.5 L11.5,3 L15.5,3 L15.5,15 L0.5,15 Z" },
		new("mountain", "Mountain / ridge") { Group = Terrain, Shape = "M0.5,14.5 L5.5,5 L8,9 L11,2.5 L15.5,14.5 Z", Symbol = "M9.6,5.6 L11,2.5 L12.3,6", SymbolOnShape = true },
		new("crest", "Crest (blind)") { Group = Terrain, Line = "M0.8,12.5 C3.5,4 12.5,4 15.2,12.5" },
		new("bump", "Bump") { Group = Terrain, Line = "M0.8,11 L4.5,11 C5,5 11,5 11.5,11 L15.2,11" },
		new("dip", "Dip / ditch") { Group = Terrain, Line = "M0.8,5 L4.5,5 C5,11 11,11 11.5,5 L15.2,5" },
		new("rough", "Rough ground") { Group = Terrain, Line = "M1,12 L3.3,5 L5.6,12 L7.9,5 L10.2,12 L12.5,5 L14.8,12" },
		new("water", "Water / mud") { Group = Terrain, Shape = "M8,1 C10,5 13.5,8 13.5,10.5 A5.5,5.5 0 1,1 2.5,10.5 C2.5,8 6,5 8,1 Z", SuggestedColour = "#4D8BFF" },
		new("jump", "Jump") { Group = Terrain, Shape = "M0.5,14.5 L11,14.5 L11,8 Z", Symbol = "M10,5.5 L14.5,1.5 M11.5,1.5 L14.5,1.5 L14.5,4.5", SymbolOnShape = false },

		// Directions and notes
		new("left", "Turn left") { Group = Directions, Shape = "M0.8,8 L7,1.5 L7,5 L15.2,5 L15.2,11 L7,11 L7,14.5 Z" },
		new("right", "Turn right") { Group = Directions, Shape = "M15.2,8 L9,1.5 L9,5 L0.8,5 L0.8,11 L9,11 L9,14.5 Z" },
		new("flag", "Note") { Group = Directions, Shape = "M2,0.8 L14.5,4.5 L2,8.2 Z", Symbol = "M2,1 L2,15.2", SymbolOnShape = false },
		// Places (v2.0.1): what's on and around a moon or planet, so a route made from a place list reads at a glance.
		new("place-outpost", "Outpost") { Group = Places, Shape = "M1.5,14.5 L1.5,7 L8,1.5 L14.5,7 L14.5,14.5 Z", Symbol = "M6.5,14.5 L6.5,10 L9.5,10 L9.5,14.5", SuggestedColour = "#5FE0A0" },
		new("place-settlement", "Settlement / colony") { Group = Places, Shape = "M0.8,14.5 L0.8,9 L4.6,5.8 L8.4,9 L8.4,14.5 Z M8.4,14.5 L8.4,7 L11.8,4 L15.2,7 L15.2,14.5 Z", SuggestedColour = "#5FE0A0" },
		new("place-derelict", "Derelict / abandoned") { Group = Places, Shape = "M1.5,14.5 L1.5,7 L8,1.5 L14.5,7 L14.5,14.5 Z", Symbol = "M9.5,3.5 L7,7.5 L9,9 L6.5,14", SuggestedColour = "#908C80" },
		new("place-facility", "Facility (underground)") { Group = Places, Shape = "M1,6 L15,6 L15,14.5 L1,14.5 Z", Symbol = "M8,7.8 L8,12.6 M5.8,10.4 L8,12.6 L10.2,10.4", SuggestedColour = "#3DC9D6" },
		new("place-fort", "Fort / military base") { Group = Places, Shape = "M1,15 L1,3.5 L3.8,3.5 L3.8,6 L6.6,6 L6.6,3.5 L9.4,3.5 L9.4,6 L12.2,6 L12.2,3.5 L15,3.5 L15,15 Z", Symbol = "M6.6,15 L6.6,10.5 Q8,9 9.4,10.5 L9.4,15", SuggestedColour = "#FF7700" },
		new("place-security", "Security post") { Group = Places, Shape = "M8,1 L14.5,3.6 L14,9 Q12.6,13 8,15 Q3.4,13 2,9 L1.5,3.6 Z", Symbol = "M8,4.6 L8,11.2", SuggestedColour = "#FF5F6D" },
		new("place-bunker", "Bunker") { Group = Places, Shape = "M1,13.5 Q1,5 8,5 Q15,5 15,13.5 Z", Symbol = "M4.6,10.2 L11.4,10.2", SuggestedColour = "#FD904C" },
		new("place-cave", "Cave") { Group = Places, Shape = "M1,14.5 Q1,2.5 8,2.5 Q15,2.5 15,14.5 Z", Dark = "M5.2,14.5 Q5.2,8 8,8 Q10.8,8 10.8,14.5 Z", SuggestedColour = "#C7C4BA" },
		new("place-wreck", "Wreck") { Group = Places, Line = "M1.5,11 L6.5,7.5 L8.2,9.5 M9.5,7 L14.5,3.5 L12.8,10 Z M3,14 L13,14", SuggestedColour = "#B4AFA1" },
		new("place-station", "Station / asteroid base") { Group = Places, Shape = Circle, Text = "S", SuggestedColour = "#CFE9F5" },
		new("place-landing", "Landing zone / spaceport") { Group = Places, Shape = Circle, Text = "H", SuggestedColour = "#5CE1E6" },
		new("place-reststop", "Rest stop / refuel") { Group = Places, Shape = Circle, Text = "R", SuggestedColour = "#5CE1E6" },
		new("place-depot", "Distribution center / depot") { Group = Places, Shape = "M1.5,4.8 L8,1.5 L14.5,4.8 L14.5,11.2 L8,14.5 L1.5,11.2 Z", Symbol = "M1.5,4.8 L8,8 L14.5,4.8 M8,8 L8,14.5", SuggestedColour = "#FFE55F" },
		new("place-scrapyard", "Scrapyard") { Group = Places, Shape = Plate, Text = "SC", TextSize = 7.0, SuggestedColour = "#B4AFA1" },
		new("place-comm", "Comm array") { Group = Places, Line = "M8,15 L8,6.5 M4.8,15 L8,6.5 L11.2,15 M4.2,4.6 Q8,0.8 11.8,4.6 M5.9,6.2 Q8,4.1 10.1,6.2", SuggestedColour = "#3DC9D6" },
		new("place-racetrack", "Racetrack") { Group = Places, Line = "M4.5,3.5 L11.5,3.5 Q15,3.5 15,8 Q15,12.5 11.5,12.5 L4.5,12.5 Q1,12.5 1,8 Q1,3.5 4.5,3.5 Z", SuggestedColour = "#A97BFF" },
		new("place-jump", "Jump point") { Group = Places, Line = "M8,1.5 A6.5,6.5 0 1,1 1.5,8 M8,4.8 A3.2,3.2 0 1,0 11.2,8", SuggestedColour = "#A97BFF" },
		new("place-mission", "Mission / event area") { Group = Places, Shape = "M8,1 L15,8 L8,15 L1,8 Z", Text = "!", SuggestedColour = "#FFE55F" },
		new("place-wildlife", "Wildlife area") { Group = Places, Shape = Circle, Text = "A", SuggestedColour = "#5FE0A0" },
		new("place-cache", "Cache / point of interest") { Group = Places, Shape = "M8,1.2 L10,6 L14.8,6.4 L11.2,9.6 L12.3,14.5 L8,11.9 L3.7,14.5 L4.8,9.6 L1.2,6.4 L6,6 Z", SuggestedColour = "#FFE55F" },
	];

	/// <summary>
	/// v2.0.1: the place icon for a place's type as place lists write it ("Outpost", "Underground Facility", "Security
	/// Outpost", "Forward Operating Base", "Fort"...), or null when it isn't a known kind of place. More particular
	/// words are checked first, so a security or derelict outpost gets its own icon.
	/// </summary>
	public static string? ForPlaceType(string? type)
	{
		if (string.IsNullOrWhiteSpace(type)) return null;
		string t = type.ToLowerInvariant();
		bool Has(params string[] words) => words.Any(w => t.Contains(w, StringComparison.Ordinal));
		if (Has("security", "checkpoint post", "prison", "guard")) return "place-security";
		if (Has("derelict", "abandoned", "ruin")) return "place-derelict";
		if (Has("fort", "forward operating", "military", "garrison", "barracks")) return "place-fort";
		if (Has("bunker")) return "place-bunker";
		if (Has("colonial", "colony", "settlement", "village", "town")) return "place-settlement";
		if (Has("rest stop", "reststop", "refuel", "refinery stop")) return "place-reststop";
		if (Has("asteroid base", "asteroidbase", "station", "platform")) return "place-station";
		if (Has("facility", "onyx", "lab", "factory", "mine", "processing")) return "place-facility";
		if (Has("outpost", "farm", "hab")) return "place-outpost";
		if (Has("wreck", "crash", "derelict ship")) return "place-wreck";
		if (Has("cave")) return "place-cave";
		if (Has("racetrack", "race track", "raceway", "circuit")) return "place-racetrack";
		if (Has("comm array", "comm relay", "relay", "array")) return "place-comm";
		if (Has("landing", "spaceport", "port ", "lz")) return "place-landing";
		if (Has("distribution", "depot", "warehouse", "storage")) return "place-depot";
		if (Has("scrap")) return "place-scrapyard";
		if (Has("race", "track")) return "place-racetrack";
		if (Has("jump")) return "place-jump";
		if (Has("mission", "event", "contract")) return "place-mission";
		if (Has("animal", "wildlife", "creature", "valakkar")) return "place-wildlife";
		if (Has("cache", "beacon", "easter", "point of interest") || t == "poi") return "place-cache";
		return null;
	}

	public static RouteIcon Find(string? id) =>
		All.FirstOrDefault(i => string.Equals(i.Id, id, StringComparison.OrdinalIgnoreCase)) ?? All[0];

	public static bool IsKnown(string? id) =>
		All.Any(i => string.Equals(i.Id, id, StringComparison.OrdinalIgnoreCase));

	public static IEnumerable<RouteIcon> InGroup(string group) => All.Where(i => i.Group == group);

	/// <summary>
	/// The colour a point should have after its icon changes from <paramref name="was"/> to <paramref name="now"/>:
	/// the new icon's suggestion when the point still has the default colour or the old icon's suggestion,
	/// otherwise the racer's own choice stays.
	/// </summary>
	public static string ColourAfterChange(string currentColour, RouteIcon was, RouteIcon now)
	{
		var current = RouteColours.Normalise(currentColour) ?? RouteColours.Default;
		var untouched = current == RouteColours.Default || (was.SuggestedColour != null && current == RouteColours.Normalise(was.SuggestedColour));
		if (!untouched) return current;
		return RouteColours.Normalise(now.SuggestedColour) ?? RouteColours.Default;
	}

	/// <summary>One, two or three exclamation marks (bar and dot), side by side.</summary>
	private static string Bars(int count)
	{
		var centres = count switch { 1 => new[] { 8.0 }, 2 => new[] { 5.0, 11.0 }, _ => new[] { 3.0, 8.0, 13.0 } };
		var half = count == 1 ? 1.6 : 1.25;
		var parts = centres.Select(c =>
		{
			string F(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
			return $"M{F(c - half)},1.2 L{F(c + half)},1.2 L{F(c + half * 0.55)},10.4 L{F(c - half * 0.55)},10.4 Z " +
				$"M{F(c - half)},13.2 A{F(half)},{F(half)} 0 1,1 {F(c + half)},13.2 A{F(half)},{F(half)} 0 1,1 {F(c - half)},13.2 Z";
		});
		return string.Join(" ", parts);
	}
}
