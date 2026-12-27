using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation.Editing;

/// <summary>The map views that share the one toolbar.</summary>
[Flags]
public enum MapViews
{
	None = 0,
	RouteMap = 1,
	Terrain = 2,
	FlightCourse = 4,
	MyRoutes = 8,
	All = RouteMap | Terrain | FlightCourse | MyRoutes,
	/// <summary>The views that edit a route's points.</summary>
	RouteEditing = RouteMap | Terrain | MyRoutes,
	/// <summary>The views with a map to look at.</summary>
	Maps = RouteMap | Terrain | FlightCourse
}

/// <summary>
/// One toolbar command: its icon (a small glyph), name, one-line description, group, keyboard shortcut (Uplink's window
/// only - never the game) and the views it belongs in.
/// </summary>
public sealed record MapCommand(string Id, string Glyph, string Name, string Description, string Group, string? Shortcut, MapViews Views)
{
	/// <summary>The tooltip's second line: the description, then the shortcut.</summary>
	public string Tip => Shortcut == null ? Description : Description + "  (" + Shortcut + ")";

	public bool In(MapViews view) => (Views & view) != 0;
}

/// <summary>
/// v2.1 (owner, 27 Dec 2026): every map toolbar command, in one list shared by the Route Map, 3D (Terrain), Flight Course
/// and My Routes. Each view shows the commands that belong in it, in the same groups and order with the same icons; one
/// that doesn't apply right now is greyed out. Icons are small (no labels); hovering shows the name and description.
/// </summary>
public static class MapCommands
{
	public const string File = "File", Edit = "Edit", Select = "Select", Draw = "Draw", Transform = "Transform", Route = "Route", Course = "Course", View = "View", Navigate = "Navigate";

	/// <summary>The groups, in toolbar order.</summary>
	public static readonly string[] Groups = [File, Edit, Select, Draw, Transform, Route, Course, View, Navigate];

	public static readonly IReadOnlyList<MapCommand> All =
	[
		// File
		new("load", "📂", "Load", "Open a route (or course) from your library", File, "Ctrl+O", MapViews.All),
		new("save", "💾", "Save", "Save the changes to this route", File, "Ctrl+S", MapViews.All),
		new("saveas", "🗐", "Save As", "Save as a new route with its own name, keeping the original", File, "Ctrl+Shift+S", MapViews.All),
		new("overwrite", "⭳", "Overwrite", "Replace another saved route with this one", File, null, MapViews.RouteEditing),
		new("import", "⤓", "Import", "Bring in a route file, a spreadsheet of points, or GPX / KML", File, "Ctrl+I", MapViews.All),
		new("export", "⤒", "Export", "Save this route as a file to share (.route.json)", File, "Ctrl+E", MapViews.All),
		new("exportas", "⇪", "Export As", "Export as another format: GPX, KML, a spreadsheet (CSV) or a track file", File, "Ctrl+Shift+E", MapViews.All),
		new("merge", "⊞", "Merge", "Join other routes into this one", File, null, MapViews.RouteEditing),
		// Edit
		new("undo", "↶", "Undo", "Undo the last change", Edit, "Ctrl+Z", MapViews.All),
		new("redo", "↷", "Redo", "Do again what Undo took back", Edit, "Ctrl+Y", MapViews.All),
		new("edit", "✎", "Edit", "Edit the selected point: name, icon, color, note", Edit, "F2", MapViews.All),
		new("copy", "⎘", "Copy", "Copy the selected points", Edit, "Ctrl+C", MapViews.All),
		new("cut", "✂", "Cut", "Copy the selected points and take them off the route", Edit, "Ctrl+X", MapViews.All),
		new("paste", "📋", "Paste", "Put copied points on this route, at the same place or where you click", Edit, "Ctrl+V", MapViews.All),
		new("erase", "⌫", "Erase", "Take the selected points off the route (locked ones stay)", Edit, "Del", MapViews.All),
		new("dedupe", "⁑", "Clear Duplicates", "Remove points that sit on top of another one (within a few meters)", Edit, null, MapViews.RouteEditing),
		new("reorder", "⇅", "Reorder List", "Move the selected points up or down the list, or reverse the route", Edit, null, MapViews.RouteEditing | MapViews.FlightCourse),
		new("esc", "⎋", "Esc", "Stop the tool you're using and clear the selection", Edit, "Esc", MapViews.All),
		// Select
		new("select", "⬚", "Select", "Click points to select them; drag a box to select many; Shift adds", Select, "S", MapViews.All),
		new("selectall", "▦", "Select All", "Select every point on the route", Select, "Ctrl+A", MapViews.All),
		new("deselect", "⬜", "De-Select", "Clear the selection", Select, "Ctrl+D", MapViews.All),
		new("group", "⊡", "Group", "Make the selected points one group that moves together", Select, "Ctrl+G", MapViews.RouteEditing),
		new("ungroup", "⊟", "Ungroup", "Take the selected points out of their groups", Select, "Ctrl+Shift+G", MapViews.RouteEditing),
		// Draw
		new("mark", "＋", "Mark (Point)", "Click the map to add a point there", Draw, "P", MapViews.Maps),
		new("markhere", "📍", "Mark Here", "Add a point where you are in the game now", Draw, "M", MapViews.All),
		new("frompoint", "⊿", "Point from Distance and Bearing", "Add a point a set distance and bearing from another point (or from you), without going there; the bearing can follow north, your heading or the route", Draw, "B", MapViews.All),
		new("line", "╱", "Line", "Points along a line between two points, a set distance apart", Draw, "L", MapViews.Maps),
		new("measure", "⟷", "Measure", "Distance and bearing between points, a path's length, or an area", Draw, "D", MapViews.Maps),
		new("arc", "◠", "Arc", "An arc of points (or an area) around a center", Draw, "A", MapViews.Maps),
		new("circle", "◯", "Circle", "A circle of points, or a round area, around a center", Draw, "C", MapViews.Maps),
		new("square", "□", "Square", "A square of points, or a square area", Draw, "Q", MapViews.Maps),
		new("rectangle", "▭", "Rectangle", "A rectangle of points, or a rectangular area", Draw, "R", MapViews.Maps),
		// Transform
		new("move", "✥", "Move", "Move the selected points by a distance and bearing (heights stay)", Transform, "G", MapViews.All),
		new("rotate", "⟳", "Rotate", "Turn the selected points around their middle", Transform, "T", MapViews.All),
		new("setx", "Ⓧ", "Set X", "Set the X (km) of the selected points", Transform, "Alt+X", MapViews.All),
		new("sety", "Ⓨ", "Set Y", "Set the Y (km) of the selected points", Transform, "Alt+Y", MapViews.All),
		new("setz", "Ⓩ", "Set Z", "Set the Z (km) of the selected points", Transform, "Alt+Z", MapViews.All),
		// Route
		new("record", "●", "Record Route", "Record a route as you drive or fly: a point every so often", Route, "Ctrl+R", MapViews.RouteEditing),
		new("start", "▶", "Define Start", "Make the selected point the start (first in the list)", Route, null, MapViews.RouteEditing),
		new("finish", "🏁", "Define Finish", "Make the selected point the finish (last in the list)", Route, null, MapViews.RouteEditing),
		new("checkpoint", "Ⓒ", "Make Checkpoint", "Make every selected point a checkpoint", Route, null, MapViews.RouteEditing),
		new("maketype", "🏷", "Make Type", "Give every selected point the same type (icon) at once", Route, null, MapViews.RouteEditing),
		new("attach", "🔗", "Attach Hazards", "Attach the selected hazards and obstacles to their nearest waypoint", Route, null, MapViews.RouteEditing),
		new("detach", "⛓", "Detach", "Detach the selected points from their waypoint", Route, null, MapViews.RouteEditing),
		new("profile", "📈", "Route Profile", "The route's height profile: climbs, descents and the steepest part", Route, null, MapViews.All),
		new("regenerate", "♻", "Regenerate Route", "Tidy the route: number unnamed points, mend broken links, drop empty groups", Route, null, MapViews.RouteEditing),
		new("overlay", "⟲", "Refresh on Overlay", "Send this route to the game overlay again", Route, "F5", MapViews.All),
		// Course (flight)
		new("planegate", "▯", "Plane Gate", "A flat gate to fly through", Course, null, MapViews.FlightCourse),
		new("spheregate", "◉", "Spherical Gate", "A sphere gate: fly into it from any side", Course, null, MapViews.FlightCourse),
		new("ceiling", "⌃", "Ceiling", "A height limit to stay under", Course, null, MapViews.FlightCourse),
		new("floor", "⌄", "Floor", "A height limit to stay above", Course, null, MapViews.FlightCourse),
		// View
		new("zoom", "🔍", "Zoom", "Zoom in (wheel up or +) and out (wheel down or -)", View, "+ / -", MapViews.Maps),
		new("pan", "✋", "Pan", "Drag the map to move it", View, "H", MapViews.Maps),
		new("fit", "⤢", "Zoom Fit", "Fit everything shown in the view", View, "F", MapViews.Maps),
		new("toggle3d", "◩", "3D / 2D", "Switch between the flat map and the 3D view", View, "V", MapViews.Maps),
		new("north", "⬆", "Align North", "Turn the view so north is up", View, "N", MapViews.Maps),
		new("compass", "🧭", "Compass Lock", "Keep the map turned to your heading as you go (for navigating)", View, "K", MapViews.Maps),
		new("me", "◎", "Center on Me", "Center the map on where you are in the game", View, "Home", MapViews.Maps),
		new("names", "Aa", "Show Names", "Show each point's name beside its icon", View, null, MapViews.Maps),
		new("lines", "⋯", "Show Lines", "Show the line from point to point; off shows only the points", View, null, MapViews.Maps),
		new("perspective", "🌐", "Map Perspective", "The 3D terrain, a height map, or the whole globe", View, null, MapViews.Maps),
		// Navigate
		new("navigateto", "➤", "Navigate To", "Navigate to a point or place: it goes on the game overlay", Navigate, null, MapViews.All),
	];

	private static readonly Dictionary<string, MapCommand> ById = All.ToDictionary(c => c.Id, StringComparer.Ordinal);

	public static MapCommand Get(string id) => ById[id];

	public static bool TryGet(string id, out MapCommand command) => ById.TryGetValue(id, out command!);

	/// <summary>A view's commands, grouped in toolbar order.</summary>
	public static IEnumerable<(string Group, List<MapCommand> Commands)> For(MapViews view) =>
		Groups.Select(g => (g, All.Where(c => c.Group == g && c.In(view)).ToList())).Where(x => x.Item2.Count > 0);

	/// <summary>The command a key press means (e.g. "Ctrl+Z"), within a view.</summary>
	public static MapCommand? ForShortcut(string keys, MapViews view) =>
		All.FirstOrDefault(c => c.In(view) && c.Shortcut != null && c.Shortcut.Split(" / ").Any(s => string.Equals(s.Trim(), keys, StringComparison.OrdinalIgnoreCase)));
}
