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

	public static IReadOnlyList<string> Groups { get; } = [Waypoints, Cautions, Terrain, Directions];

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
	];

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
