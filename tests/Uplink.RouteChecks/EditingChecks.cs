using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Editing;

/// <summary>v2.1 shared map toolbar: the command list and the route editing engine.</summary>
internal static class EditingChecks
{
	public static void Run(Action<bool, string> Check)
	{
		// The command list
		var all = MapCommands.All;
		Check(all.Count >= 55 && all.Select(c => c.Id).Distinct().Count() == all.Count, $"toolbar: {all.Count} commands, each its own id");
		var dupeGlyphs = all.GroupBy(c => c.Glyph).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
		Check(dupeGlyphs.Count == 0, "toolbar: no two commands share an icon " + string.Join(" ", dupeGlyphs));
		var keys = all.Where(c => c.Shortcut != null).SelectMany(c => c.Shortcut!.Split(" / ")).ToList();
		Check(keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() == keys.Count, "toolbar: no two commands share a shortcut");
		Check(all.All(c => c.Name.Length > 0 && c.Description.Length > 10 && MapCommands.Groups.Contains(c.Group) && c.Views != MapViews.None), "toolbar: every command has a name, a description, a group and a view");
		Check(all.All(c => c.Name.Split(' ', '/', '(').Where(w => w.Length > 3 && char.IsLetter(w[0])).All(w => char.IsUpper(w[0]) || w is "from" or "and" or "with")), "toolbar: names in Title Case");
		Check(!all.Any(c => (c.Name + c.Description).Contains("colour", StringComparison.OrdinalIgnoreCase) || (c.Name + c.Description).Contains("centre", StringComparison.OrdinalIgnoreCase)), "toolbar: US spelling");
		Check(MapCommands.For(MapViews.FlightCourse).Any(g => g.Commands.Any(c => c.Id == "planegate")) && !MapCommands.For(MapViews.RouteMap).Any(g => g.Commands.Any(c => c.Id == "planegate")), "toolbar: gates only in Flight Course");
		Check(MapCommands.For(MapViews.RouteMap).Select(g => g.Group).SequenceEqual(MapCommands.Groups.Where(g => g != MapCommands.Course)), "toolbar: the Route Map has every group but Course, in order");
		Check(MapCommands.ForShortcut("ctrl+z", MapViews.RouteMap)?.Id == "undo" && MapCommands.ForShortcut("-", MapViews.Terrain)?.Id == "zoom" && MapCommands.ForShortcut("Ctrl+R", MapViews.FlightCourse) == null, "toolbar: shortcuts find their command, only in its views");

		// The editing engine
		const double R = 295;
		Vec3 P(double lat, double lon, double h = 0) => Geodetic.ToLocal(new Geographic(lat, lon, h), R);
		RouteLayer Make()
		{
			var l = new RouteLayer { Name = "Test", Container = "Daymar" };
			for (int i = 0; i < 5; i++) { var v = P(0, i * 0.01, 10); l.Points.Add(new RoutePoint { Id = l.NewPointId(), Name = "W" + i, X = v.X, Y = v.Y, Z = v.Z }); }
			return l;
		}
		var ed = new RouteEditor(Make(), R);
		var route = ed.Route;
		ed.Select("p2"); ed.Select("p3", add: true);
		Check(ed.SelectedPoints.Select(p => p.Name).SequenceEqual(["W1", "W2"]), "select: click and Shift-click");
		ed.SelectAll();
		Check(ed.Selected.Count == 5, "select all");
		ed.Escape();
		Check(!ed.HasSelection && !ed.CanUndo, "Esc clears the selection; nothing to undo yet");

		ed.Select("p1");
		Check(ed.Erase() == 1 && route.Points.Count == 4 && ed.CanUndo, "erase");
		Check(ed.Undo() && route.Points.Count == 5 && route.Points[0].Name == "W0" && ed.CanRedo, "undo brings it back");
		Check(ed.Redo() && route.Points.Count == 4 && !ed.CanRedo, "redo takes it again");
		ed.Undo();
		route.Points[4].Locked = true;
		ed.SelectAll();
		Check(ed.Erase() == 4 && route.Points.Count == 1 && route.Points[0].Name == "W4", "erase leaves locked points");
		ed.Undo();
		route.Points[4].Locked = false;

		// Copy, cut, paste
		ed.SelectMany(["p1", "p2"]);
		Check(ed.Copy() == 2 && RouteEditor.Clipboard.Count == 2, "copy");
		var (pasted, _) = ed.Paste();
		Check(pasted == 2 && route.Points.Count == 7 && route.Points[5].Name == "W0" && route.Points[5].Id != "p1" && ed.Selected.Count == 2, "paste in place: new ids, the pasted points selected");
		var target = P(1, 1, 10);
		var (placed, _) = ed.Paste(target);
		var a = route.Points[7]; var b = route.Points[8];
		Check(placed == 2 && Vec.Distance(new Vec3(a.X, a.Y, a.Z), target) < 1e-9 && Math.Abs(MapTools.BearingTo(new Vec3(a.X, a.Y, a.Z), new Vec3(b.X, b.Y, b.Z), R).Km - Math.PI * R * 0.01 / 180) < 1e-6, "paste where you click keeps the points' spacing");
		var other = new RouteEditor(new RouteLayer { Name = "Other", Container = "Yela" }, 313);
		Check(other.Paste().Problem != null && other.Paste(P(0, 0)).Count == 2, "paste onto another body needs a click");
		ed.SelectMany(["p1"]);
		int before = route.Points.Count;
		Check(ed.Cut() == 1 && route.Points.Count == before - 1 && RouteEditor.Clipboard.Count == 1, "cut");

		// Move, rotate, set
		ed = new RouteEditor(Make(), R); route = ed.Route;
		ed.SelectMany(["p1", "p2"]);
		Check(ed.Move(0, 100) == 2, "move two points 100 m north");
		var moved = route.Points[0];
		var g = Geodetic.ToGeographic(new Vec3(moved.X, moved.Y, moved.Z), R);
		Check(Math.Abs(MapTools.BearingTo(P(0, 0, 10), new Vec3(moved.X, moved.Y, moved.Z), R).Km - 0.1) < 1e-6 && Math.Abs(g.HeightMetres - 10) < 1e-6, "moved over the ground, height kept");
		ed.Undo();
		ed.SelectMany(["p1", "p3"]);
		var mid = ed.Middle()!.Value;
		Check(ed.Rotate(90) == 2, "rotate two points 90°");
		var r1 = route.Points[0];
		var (rb, rkm) = MapTools.BearingTo(mid, new Vec3(r1.X, r1.Y, r1.Z), R);
		Check(Math.Abs(rkm - Math.PI * R * 0.01 / 180) < 1e-3 && Math.Abs(MapTools.Signed(rb - 0)) < 0.5, "rotated a quarter turn around their middle (west becomes north)");
		ed.SelectMany(["p5"]);
		Check(ed.SetAxis('Z', 123.5) == 1 && route.Points[4].Z == 123.5 && ed.SetAxis('Q', 1) == 0, "set Z");

		// Group, reorder, duplicates, start, finish, types
		ed = new RouteEditor(Make(), R); route = ed.Route;
		ed.SelectMany(["p1", "p4"]);
		Check(ed.Group() && route.Points.First(p => p.Id == "p1").Group.Length > 0 && route.Points.First(p => p.Id == "p1").Group == route.Points.First(p => p.Id == "p4").Group, "group");
		Check(ed.Ungroup() == 1 && route.Points.All(p => p.Group == ""), "ungroup (a group of one dissolves)");
		ed = new RouteEditor(Make(), R); route = ed.Route;
		ed.SelectMany(["p3"]);
		Check(ed.Reorder(-1) == 1 && route.Points[1].Id == "p3", "reorder: up one");
		Check(ed.Reverse() && route.Points[0].Name == "W4", "reorder: reverse the route");
		ed = new RouteEditor(Make(), R); route = ed.Route;
		var dup = route.Points[2].Clone(); dup.Id = "p9"; dup.X += 0.001; route.Points.Insert(3, dup);
		Check(ed.ClearDuplicates(3) == 1 && route.Points.All(p => p.Id != "p9"), "clear duplicates: one 1 m from another goes");
		ed.SelectMany(["p3"]);
		Check(ed.DefineStart() == null && route.Points[0].Id == "p3" && route.Points[0].Icon == "start", "define start: first, with the start icon");
		ed.SelectMany(["p1"]);
		Check(ed.DefineFinish() == null && route.Points[^1].Id == "p1" && route.Points[^1].Icon == "finish", "define finish: last, with the finish icon");
		ed.SelectMany(["p2", "p4"]);
		Check(ed.MakeCheckpoint() == 2 && route.Points.Count(p => p.Icon == "checkpoint") == 2, "make checkpoint: every selected point at once");
		Check(ed.MakeType("rocks") == 2 && ed.MakeType("no-such-icon") == 0, "make type");

		// Attach, detach, regenerate
		ed = new RouteEditor(Make(), R); route = ed.Route;
		var hv = P(0.0002, 0.0201, 10);
		route.Points.Add(new RoutePoint { Id = "h1", Name = "", Icon = "rocks", X = hv.X, Y = hv.Y, Z = hv.Z });
		Check(EditingIcon(route, "h1") && ed.AttachHazards() == 1 && route.Points.First(p => p.Id == "h1").AttachedTo == "p3", "attach: a hazard goes to its nearest waypoint");
		ed.SelectMany(["h1"]);
		Check(ed.Detach() == 1 && route.Points.First(p => p.Id == "h1").AttachedTo == "", "detach");
		route.Points[1].AttachedTo = "gone"; route.Points[2].Group = "g7";
		Check(ed.Regenerate() == 3 && route.Points.First(p => p.Id == "h1").Name.StartsWith("Point ") && route.Points[1].AttachedTo == "" && route.Points[2].Group == "", "regenerate: names, broken links, groups of one");

		// Placing points and shapes
		var spot = ed.SpotFrom(P(0, 0, 10), 90, 500);
		Check(Math.Abs(MapTools.BearingTo(P(0, 0), spot, R).Km - 0.5) < 1e-6 && Math.Abs(MapTools.BearingTo(P(0, 0), spot, R).BearingDeg - 90) < 1e-6, "point from distance and bearing: 500 m east");
		var fromMe = ed.SpotFrom(P(0, 0), 90, 500, BearingFrom.MyHeading, headingDeg: 180);
		Check(Math.Abs(MapTools.BearingTo(P(0, 0), fromMe, R).BearingDeg - 270) < 1e-6, "…measured from my heading (facing south, 90° right is west)");
		Check(Math.Abs(ed.RouteHeadingAt("p1")!.Value - 90) < 1e-6, "…or from the route's direction");
		var line = MapShapes.Line(P(0, 0), P(0, 0.01), 10, R);
		int expect = (int)Math.Ceiling(Math.PI * R * 0.01 / 180 * 1000 / 10) + 1;
		Check(line.Count == expect && Vec.Distance(line[^1], P(0, 0.01)) < 1e-9 && Vec.Distance(line[0], P(0, 0)) < 1e-9, $"line: a point every 10 m, ends included ({line.Count} points over 51 m)");
		var circle = MapShapes.Circle(P(5, 5), 200, 12, R);
		Check(circle.Count == 13 && circle.Take(12).All(c => Math.Abs(MapTools.BearingTo(P(5, 5), c, R).Km - 0.2) < 1e-6), "circle: 12 points 200 m out");
		var arc = MapShapes.Arc(P(5, 5), 100, 0, 90, 4, R);
		Check(arc.Count == 4 && Math.Abs(MapTools.BearingTo(P(5, 5), arc[3], R).BearingDeg - 90) < 1e-6, "arc: a quarter turn in 4 points");
		var rect = MapShapes.Rectangle(P(5, 5), 400, 200, 0, R);
		Check(rect.Count == 5 && Math.Abs(MapTools.AreaKm2(rect.Take(4).ToList(), R) - 0.08) < 0.0005, "rectangle: 400 × 200 m is 0.08 km²");
		Check(Math.Abs(MapTools.AreaKm2(MapShapes.Square(P(5, 5), 300, 45, R).Take(4).ToList(), R) - 0.09) < 0.0005, "square: 300 m sides, turned 45°");
		int n0 = route.Points.Count;
		Check(ed.AddShape(circle, "circle", ShapeMakes.Points, "Ring") == 12 && route.Points.Count == n0 + 12 && route.Points[^1].Name == "Ring 12" && route.Points[^1].HeightGuessed, "a shape as points (the closing point isn't repeated)");
		Check(ed.AddShape(rect, "rectangle", ShapeMakes.Area, "No-go") == 1 && route.Areas.Count == 1 && route.Areas[0].Outline.Count == 5, "a shape as an area");
		var reread = RouteFile.TryRead(RouteFile.Write(route), out var back, out var why) ? back : null;
		Check(reread != null && reread.Areas.Count == 1 && reread.Areas[0].Name == "No-go" && Vec.Distance(reread.Areas[0].Outline[2], rect[2]) < 1e-9, "areas are saved in the route file and read back " + why);
		Check(ed.Undo() && route.Areas.Count == 0 && ed.Undo() && route.Points.Count == n0, "undo takes the area, then the ring");

		// Merge, and a drag kept as an undo step
		ed = new RouteEditor(Make(), R); route = ed.Route;
		var second = Make(); second.Points[1].AttachedTo = second.Points[0].Id;
		Check(ed.MergeIn(second) == 5 && route.Points.Count == 10 && route.Points[6].AttachedTo == route.Points[5].Id && route.Points.Select(p => p.Id).Distinct().Count() == 10, "merge: the other route's points come after, attachments kept");
		var yela = new RouteLayer { Name = "Y", Container = "Yela" }; yela.Points.Add(new RoutePoint { Id = "p1", Name = "x" });
		Check(ed.MergeIn(yela) == -1, "merge: another moon or planet is refused");
		byte[] beforeDrag = RouteFile.Write(route);
		route.Points[0].X += 0.01;
		ed.Remember(beforeDrag);
		Check(ed.Undo() && route.Points[0].X == Make().Points[0].X, "a drag on the map undoes like any change");
	}

	private static bool EditingIcon(RouteLayer l, string id) => RouteEditor.IsHazard(l.Points.First(p => p.Id == id));
}
