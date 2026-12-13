using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>
/// The icons a racer can give a route point. Each is drawn in a 16 x 16 box: <see cref="Shape"/> is
/// filled with the point's colour and outlined dark; <see cref="Symbol"/>, when there is one, is
/// stroked on top: dark when it sits on the shape, in the point's colour when it stands beside it.
/// Both are SVG path data.
/// </summary>
public sealed record RouteIcon(string Id, string Name, string Shape, string? Symbol, bool SymbolOnShape = true);

public static class RouteIcons
{
	public const string Default = "waypoint";

	public static IReadOnlyList<RouteIcon> All { get; } =
	[
		new("waypoint", "Waypoint", "M8,1 L15,8 L8,15 L1,8 Z", null),
		new("hazard", "Hazard", "M8,1 L15.5,14.5 L0.5,14.5 Z", "M8,5.5 L8,10 M8,11.8 L8,12.6"),
		new("bump", "Bump", "M0.5,14.5 C4,14.5 4.5,5 8,5 C11.5,5 12,14.5 15.5,14.5 Z", null),
		new("cliff", "Cliff / drop", "M0.5,2.5 L9.5,2.5 L9.5,14.5 L0.5,14.5 Z", "M12.5,4 L12.5,13 M10.5,11 L12.5,13 L14.5,11", SymbolOnShape: false),
		new("rocks", "Rocks", "M1,12 A3,3 0 1,1 7,12 A3,3 0 1,1 1,12 Z M7.5,11 A3.75,3.75 0 1,1 15,11 A3.75,3.75 0 1,1 7.5,11 Z M4,5.5 A2.75,2.75 0 1,1 9.5,5.5 A2.75,2.75 0 1,1 4,5.5 Z", null),
		new("steep", "Steep terrain", "M0.5,14.5 L15.5,14.5 L15.5,1.5 Z", null),
		new("jump", "Jump / crest", "M0.5,14.5 L11,14.5 L11,8 Z", "M10,5.5 L14.5,1.5 M11.5,1.5 L14.5,1.5 L14.5,4.5", SymbolOnShape: false),
		new("slow", "Slow down", "M5,0.8 L11,0.8 L15.2,5 L15.2,11 L11,15.2 L5,15.2 L0.8,11 L0.8,5 Z", "M5,8 L11,8"),
		new("left", "Turn left", "M0.8,8 L7,1.5 L7,5 L15.2,5 L15.2,11 L7,11 L7,14.5 Z", null),
		new("right", "Turn right", "M15.2,8 L9,1.5 L9,5 L0.8,5 L0.8,11 L9,11 L9,14.5 Z", null),
		new("water", "Water / mud", "M8,1 C10,5 13.5,8 13.5,10.5 A5.5,5.5 0 1,1 2.5,10.5 C2.5,8 6,5 8,1 Z", null),
		new("flag", "Line / note", "M2,0.8 L14.5,4.5 L2,8.2 Z", "M2,1 L2,15.2", SymbolOnShape: false),
	];

	public static RouteIcon Find(string? id) =>
		All.FirstOrDefault(i => string.Equals(i.Id, id, StringComparison.OrdinalIgnoreCase)) ?? All[0];

	public static bool IsKnown(string? id) =>
		All.Any(i => string.Equals(i.Id, id, StringComparison.OrdinalIgnoreCase));
}
