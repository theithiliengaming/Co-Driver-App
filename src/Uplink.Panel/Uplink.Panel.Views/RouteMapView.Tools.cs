using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Editing;

namespace Uplink.Panel.Views;

/// <summary>
/// The Route Map's side of the shared map toolbar (v2.1, owner 27 Dec 2026): every command, run on the route being edited
/// through <see cref="RouteEditor"/> (selection, undo and redo, the clipboard and every edit), plus the tools that take clicks
/// on the map - Measure, Line, Arc, Circle, Square, Rectangle and Paste onto another body - and the view commands.
/// </summary>
public sealed partial class RouteMapView : IMapCommandHost
{
	private MapToolbar? _toolbar;
	private RouteEditor? _ed;
	/// <summary>The tool waiting for clicks on the map ("" = none): select, pan, measure, line, arc, circle, square, rectangle, pasteat.</summary>
	internal string Tool { get; private set; } = "";
	/// <summary>The clicks a tool has collected (Measure's path, Line's first end).</summary>
	internal List<Vec3> ToolPoints { get; } = new();
	internal bool CompassLock { get; private set; }
	private (Vec3 At, DateTime Utc)? _lastMe;
	private double? _heading;

	private static readonly string[] ClickTools = ["select", "pan", "measure", "line", "arc", "circle", "square", "rectangle", "pasteat"];

	/// <summary>The editor for the route being edited (a fresh one when the route changes).</summary>
	internal RouteEditor? Ed
	{
		get
		{
			if (EditingRoute is not { } route) return null;
			if (_ed == null || !ReferenceEquals(_ed.Route, route)) _ed = new RouteEditor(route, RadiusOf(route));
			return _ed;
		}
	}

	/// <summary>The body's radius, near enough: the routes' points' distance from its middle (heights are tiny beside it).</summary>
	private double RadiusOf(RouteLayer? route)
	{
		var pts = (route?.Points ?? new List<RoutePoint>()).Select(p => Vec.Length(new Vec3(p.X, p.Y, p.Z))).Where(r => r > 1).ToList();
		if (pts.Count > 0) return pts.Average();
		return _vm.Latest() is { Local: { } here } ? Vec.Length(here) : 1000;
	}

	internal bool IsPicked(string id) => _ed != null && ReferenceEquals(_ed.Route, EditingRoute) && _ed.Selected.Contains(id);

	internal void Pick(string id, bool add)
	{
		if (Ed is not { } ed) return;
		if (add) ed.Toggle(id); else ed.Select(id);
		SelectedPoint = ed.Selected.Contains(id) ? id : ed.SelectedPoints.LastOrDefault()?.Id;
		Redraw();
	}

	internal void PickMany(IEnumerable<string> ids, bool add)
	{
		if (Ed is not { } ed) return;
		ed.SelectMany(ids, add);
		SelectedPoint = ed.Selected.Count == 1 ? ed.Selected.First() : null;
		Say(ed.Selected.Count == 0 ? "Nothing selected." : $"{ed.Selected.Count} point{(ed.Selected.Count == 1 ? "" : "s")} selected.");
		Redraw();
	}

	/// <summary>A change the editor made: saved (or kept as unsaved) and drawn.</summary>
	private void Changed(string? said = null)
	{
		if (EditingRoute is { } route) _vm.Save(route);
		if (said != null) Say(said);
		Redraw();
	}

	private void Form(ToolForm form) { _editor.Content = form; }
	private void CloseForm() { _editor.Content = null; Redraw(); }

	// ================================================================ IMapCommandHost

	public bool Can(string id)
	{
		bool editing = Ed != null;
		var ed = Ed;
		int picked = ed?.Selected.Count ?? 0;
		return id switch
		{
			"load" or "import" or "fit" or "zoom" or "pan" or "north" or "compass" or "perspective" or "toggle3d" or "measure" or "esc" or "me" or "names" or "lines" => true,
			"export" or "exportas" or "profile" or "overlay" => SelectedRoute != null,
			"save" or "saveas" or "overwrite" or "merge" or "selectall" or "select" or "mark" or "markhere" or "frompoint" or "line" or "arc" or "circle" or "square" or "rectangle" or "dedupe" or "regenerate" or "attach" => editing,
			"undo" => ed?.CanUndo == true,
			"redo" => ed?.CanRedo == true,
			"paste" => editing && RouteEditor.Clipboard.Count > 0,
			"copy" or "cut" or "erase" or "move" or "rotate" or "setx" or "sety" or "setz" or "ungroup" or "reorder" or "checkpoint" or "maketype" or "detach" or "deselect" => picked > 0,
			"group" => picked > 1,
			"edit" or "start" or "finish" => picked == 1,
			"navigateto" => SelectedPoint != null && SelectedRoute != null,
			"record" => Plugins.Makes(Plugins.CoDriver),
			_ => false
		};
	}

	public bool IsOn(string id) => id switch
	{
		"mark" => AddArmed,
		"compass" => CompassLock,
		"names" => RouteMapSettings.Current.ShowNames,
		"lines" => RouteMapSettings.Current.ShowLines,
		"perspective" => RouteMapSettings.Current.Globe,
		_ => Tool == id && ClickTools.Contains(id)
	};

	public void Run(string id)
	{
		var ed = Ed;
		var route = EditingRoute;
		switch (id)
		{
			// ---------------- File
			case "load": LoadForm(); break;
			case "save": if (route != null) _ = SaveAsync(route, saveAs: false); break;
			case "saveas": if (route != null) SaveAsNewForm(route); break;
			case "overwrite": if (route != null) OverwriteForm(route); break;
			case "import": _ = ImportAsync(); break;
			case "export": case "exportas":
				if (SelectedRoute is { } shown) _ = ExportAsync(shown, id == "exportas");
				break;
			case "merge": if (ed != null) MergeForm(ed); break;
			// ---------------- Edit
			case "undo": if (ed?.Undo() == true) Changed("Undone."); break;
			case "redo": if (ed?.Redo() == true) Changed("Done again."); break;
			case "edit": SelectedPoint = ed?.SelectedPoints.FirstOrDefault()?.Id; Redraw(); break;
			case "copy": Say($"{ed?.Copy() ?? 0} points copied."); break;
			case "cut": { int n = ed?.Cut() ?? 0; Changed($"{n} points cut - Paste puts them back."); break; }
			case "paste":
				if (ed == null) break;
				var (count, problem) = ed.Paste();
				if (problem != null) { SetTool("pasteat"); Say(Cap(problem) + "."); }
				else Changed($"{count} points pasted (selected - Move them, or drag one).");
				break;
			case "erase": { int n = ed?.Erase() ?? 0; SelectedPoint = null; Changed(n == 0 ? "Nothing erased (locked points stay)." : $"{n} points erased - Undo brings them back."); break; }
			case "dedupe":
				if (ed == null) break;
				Form(new ToolForm("Clear Duplicates", "Removes points that sit on top of an earlier one. Locked and attached points stay.", () => { }, CloseForm)
					.Number("Within (m)", 3, 0.1, 500, m => { int n = ed.ClearDuplicates(m); CloseForm(); Changed(n == 0 ? "No duplicates." : $"{n} duplicates cleared."); }));
				break;
			case "reorder": if (ed != null) ReorderForm(ed); break;
			case "esc": Escape(); break;
			// ---------------- Select
			case "select": SetTool(Tool == "select" ? "" : "select"); Say(Tool == "select" ? "Select: click points (Shift adds), or drag a box around them." : "Select tool off."); break;
			case "selectall": ed?.SelectAll(); SelectedPoint = null; Say($"{ed?.Selected.Count ?? 0} points selected."); Redraw(); break;
			case "deselect": ed?.Deselect(); SelectedPoint = null; Redraw(); break;
			case "group": Changed(ed?.Group() == true ? "Grouped - they move together." : "Couldn't group those (attached or locked points can't be)."); break;
			case "ungroup": Changed($"{ed?.Ungroup() ?? 0} points taken out of their groups."); break;
			// ---------------- Draw
			case "mark": _addTool.IsChecked = !(_addTool.IsChecked == true); if (AddArmed) Say("Click the map where the new point goes."); break;
			case "markhere": MarkHere(); break;
			case "frompoint": if (ed != null) FromPointForm(ed); break;
			case "line":
				if (ed != null && ed.Selected.Count == 2) { var two = ed.SelectedPoints; LineForm(ed, V(two[0]), V(two[1])); }
				else { SetTool("line"); Say("Line: click where it starts, then where it ends (or select two points first)."); }
				break;
			case "measure": SetTool("measure"); Say("Measure: click points on the map; the distance, bearing and area show here. Esc ends."); break;
			case "arc": case "circle": case "square": case "rectangle":
				if (ed != null && ed.Selected.Count == 1) ShapeForm(ed, id, V(ed.SelectedPoints[0]));
				else { SetTool(id); Say($"{Cap(MapCommands.Get(id).Name)}: click its center on the map (or select a point to use as the center)."); }
				break;
			// ---------------- Transform
			case "move":
				if (ed == null) break;
				double bearing = 0, metres = 10;
				Form(new ToolForm("Move", $"Moves the {ed.Selected.Count} selected points (and what's attached) over the ground. Heights stay.", () => { int n = ed.Move(bearing, metres); CloseForm(); Changed($"{n} points moved {metres:0.#} m on {bearing:000}°."); }, CloseForm)
					.Number("Bearing (°)", 0, 0, 360, v => bearing = v).Number("Distance (m)", 10, 0.01, 100_000, v => metres = v));
				break;
			case "rotate":
				if (ed == null) break;
				double turn = 90;
				Form(new ToolForm("Rotate", "Turns the selected points around their middle (clockwise seen from above). Heights stay.", () => { int n = ed.Rotate(turn); CloseForm(); Changed($"{n} points turned {turn:0.#}°."); }, CloseForm)
					.Number("Degrees", 90, -360, 360, v => turn = v));
				break;
			case "setx": case "sety": case "setz":
				if (ed == null) break;
				char axis = char.ToUpperInvariant(id[3]);
				var first = ed.SelectedPoints[0];
				double now = axis == 'X' ? first.X : axis == 'Y' ? first.Y : first.Z, value = now;
				Form(new ToolForm($"Set {axis}", $"Sets {axis} (km, in the body's frame as r_DisplayInfo shows it) for the {ed.Selected.Count} selected points.", () => { int n = ed.SetAxis(axis, value); CloseForm(); Changed($"{axis} set on {n} points."); }, CloseForm)
					.Number($"{axis} (km)", now, -1e7, 1e7, v => value = v, "0.######"));
				break;
			// ---------------- Route
			case "record":
				if (TopLevel.GetTopLevel(this) is Window owner)
					new RouteRecorderWindow(_vm, made => { Say($"'{made.Name}' recorded - {made.Points.Count} points."); Redraw(); }).Show(owner);
				break;
			case "start": Changed(ed?.DefineStart() is { } whyStart ? "Not the start: " + whyStart : "Start set: first in the list, with the start icon."); break;
			case "finish": Changed(ed?.DefineFinish() is { } whyFinish ? "Not the finish: " + whyFinish : "Finish set: last in the list, with the finish icon."); break;
			case "checkpoint": Changed($"{ed?.MakeCheckpoint() ?? 0} points made checkpoints."); break;
			case "maketype": if (ed != null) TypeForm(ed); break;
			case "attach": Changed($"{ed?.AttachHazards() ?? 0} hazards attached to their nearest waypoint."); break;
			case "detach": Changed($"{ed?.Detach() ?? 0} points detached."); break;
			case "regenerate": Changed($"Route tidied: {ed?.Regenerate() ?? 0} fixes."); break;
			case "profile": if (SelectedRoute is { } prof) RouteProfileWindow.Open(TopLevel.GetTopLevel(this) as Window, prof, RadiusOf(prof)); break;
			case "overlay":
				if (SelectedRoute is { } onGame)
				{
					_vm.Store.SetActive(onGame.Id);
					_vm.Store.RebuildActive();
					Say($"'{onGame.Name}' sent to the game overlay again.");
				}
				break;
			// ---------------- View
			case "zoom": _map.ZoomBy(MapToolbar.LastKey == "-" ? 0.8 : 1.25); MapToolbar.LastKey = ""; break;
			case "pan": SetTool(Tool == "pan" ? "" : "pan"); Say(Tool == "pan" ? "Pan: drag anywhere moves the map (points won't move)." : "Pan off."); break;
			case "fit": _map.Fit(); break;
			case "me": _map.CentreOnMe(); break;
			case "toggle3d": AppNavigator.Go("maps", "ground"); break;
			case "north": CompassLock = false; _map.Turn = 0; _map.InvalidateVisual(); Say("North is up."); break;
			case "compass":
				CompassLock = !CompassLock;
				if (!CompassLock) { _map.Turn = 0; _map.InvalidateVisual(); }
				Say(CompassLock ? "Compass Lock: the map follows you, turned to the way you're going." : "Compass Lock off - north is up.");
				break;
			case "perspective":
				RouteMapSettings.Set(RouteMapSettings.Current with { Globe = !RouteMapSettings.Current.Globe });
				_map.Fit();
				Say(RouteMapSettings.Current.Globe ? "Globe: the whole moon or planet." : "Flat map. 3D / 2D opens the 3D terrain.");
				break;
			case "names": RouteMapSettings.Set(RouteMapSettings.Current with { ShowNames = !RouteMapSettings.Current.ShowNames }); _map.InvalidateVisual(); break;
			case "lines": RouteMapSettings.Set(RouteMapSettings.Current with { ShowLines = !RouteMapSettings.Current.ShowLines }); _map.InvalidateVisual(); break;
			// ---------------- Navigate
			case "navigateto": NavigateTo(); break;
		}
		_toolbar?.Refresh();
	}

	private static Vec3 V(RoutePoint p) => new(p.X, p.Y, p.Z);

	private static string Cap(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s[1..];

	private void SetTool(string tool)
	{
		Tool = tool;
		ToolPoints.Clear();
		_map.Box = null;
		if (tool.Length > 0) _addTool.IsChecked = false;
		_map.InvalidateVisual();
	}

	/// <summary>Esc: stops the tool, closes a form, drops a pending point and clears the selection.</summary>
	private void Escape()
	{
		SetTool("");
		_addTool.IsChecked = false;
		_editor.Content = null;
		PendingPoint = null;
		Ed?.Escape();
		SelectedPoint = null;
		Say("Esc: tool stopped, nothing selected.");
		Redraw();
	}

	/// <summary>A click on the map while a tool waits for one (at the ground's height there, as near as known).</summary>
	internal void ToolClick(Vec3 at)
	{
		var ed = Ed;
		switch (Tool)
		{
			case "measure":
				ToolPoints.Add(at);
				Say(MeasureWords());
				break;
			case "line":
				ToolPoints.Add(at);
				if (ToolPoints.Count == 2 && ed != null) { var (a, b) = (ToolPoints[0], ToolPoints[1]); SetTool(""); LineForm(ed, a, b); }
				else Say("Line: now click where it ends.");
				break;
			case "arc": case "circle": case "square": case "rectangle":
				if (ed != null) { string shape = Tool; SetTool(""); ShapeForm(ed, shape, at); }
				break;
			case "pasteat":
				if (ed != null) { var (n, problem) = ed.Paste(at); SetTool(""); Changed(problem ?? $"{n} points pasted here (heights are a guess until re-logged)."); }
				break;
		}
		_map.InvalidateVisual();
	}

	/// <summary>
	/// Measure's line: from the start to the last click over the curve of the moon or planet (and, for comparison, straight
	/// through it), the heading to set off on and the heading you arrive on, the height difference, the whole path, its last
	/// leg and the area. The body's size comes from the clicked points themselves.
	/// </summary>
	private string MeasureWords()
	{
		if (ToolPoints.Count < 2) return "Measure: click the next point (from the start, the distance follows the curve of the moon or planet).";
		double r = MapTools.RadiusOf(ToolPoints) ?? RadiusOf(SelectedRoute);
		if (MapTools.Measure(ToolPoints, r) is not { } m) return "";
		string words = $"From the start: {RouteFormat.ShortDistance(m.FromStartKm)} over the ground, heading {m.StartHeadingDeg:000}°";
		if (Math.Abs(MapTools.Signed(m.ArriveHeadingDeg - m.StartHeadingDeg)) >= 0.5) words += $" (arriving on {m.ArriveHeadingDeg:000}°)";
		if (m.FromStartKm - m.ThroughKm >= 0.001) words += $", {RouteFormat.ShortDistance(m.ThroughKm)} straight through";
		if (Math.Abs(m.ClimbM) >= 1) words += $", {(m.ClimbM > 0 ? "up" : "down")} {Math.Abs(m.ClimbM):0} m";
		if (ToolPoints.Count > 2) words += $" · path {RouteFormat.ShortDistance(m.PathKm)} · last leg {RouteFormat.ShortDistance(m.LegKm)} heading {m.LegHeadingDeg:000}°";
		if (m.AreaKm2 is { } area) words += $" · area {area:0.###} km²";
		return words + ". Esc ends.";
	}

	// ================================================================ forms

	private void LoadForm()
	{
		var routes = _vm.Store.All.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
		if (routes.Count == 0) { Say("No routes yet - record one, or Import one."); return; }
		int pick = 0;
		Form(new ToolForm("Load", "Opens a route from My Routes on the map, ready to edit.", () =>
		{
			var chosen = routes[pick];
			CloseForm();
			var rm = RouteMapSettings.Current;
			int at = rm.Layers.FindIndex(l => l.RouteId == chosen.Id);
			if (at < 0)
			{
				var layers = rm.Layers.ToList();
				if (layers.Count >= 5) layers.RemoveAt(layers.Count - 1);
				layers.Insert(0, new RouteMapLayer { RouteId = chosen.Id });
				RouteMapSettings.Set(rm with { Layers = layers, Selected = 0 });
			}
			else RouteMapSettings.Set(rm with { Selected = at });
			Dispatcher.UIThread.Post(async () => { await SetEditing(chosen.Id); _map.Fit(); });
		}, CloseForm).Choice("Route", routes.Select(r => $"{r.Name} · {NavMapNotes.BodyName(r.Container)}").ToList(), 0, i => pick = i));
	}

	private async System.Threading.Tasks.Task SaveAsync(RouteLayer route, bool saveAs)
	{
		var (ok, message) = await RouteFiles.SaveAsync(this, _vm.Store, route, saveAs);
		Say(message, bad: !ok);
		DrawLayers();
	}

	private void SaveAsNewForm(RouteLayer route)
	{
		string name = route.Name + " (copy)";
		Form(new ToolForm("Save As", "Saves a copy as a new route with its own name; the original stays as it was.", () =>
		{
			CloseForm();
			var copy = route.Clone();
			copy.Id = Guid.NewGuid();
			copy.Name = RouteLayer.Trimmed(name.Length > 0 ? name : route.Name + " (copy)");
			copy.UpdatedUtc = DateTime.UtcNow;
			_vm.Store.AddUnsaved(copy);
			Dispatcher.UIThread.Post(async () =>
			{
				await SaveAsync(copy, saveAs: true);
				Load(copy.Id);
			});
		}, CloseForm).Text("Name", name, v => name = v));
	}

	private void Load(Guid id)
	{
		var rm = RouteMapSettings.Current;
		var layers = rm.Layers.ToList();
		if (layers.All(l => l.RouteId != id))
		{
			if (layers.Count >= 5) layers.RemoveAt(layers.Count - 1);
			layers.Insert(0, new RouteMapLayer { RouteId = id });
		}
		RouteMapSettings.Set(rm with { Layers = layers, Selected = layers.FindIndex(l => l.RouteId == id) });
		Dispatcher.UIThread.Post(async () => await SetEditing(id));
	}

	private void OverwriteForm(RouteLayer route)
	{
		var others = _vm.Store.All.Where(r => r.Id != route.Id).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
		if (others.Count == 0) { Say("There's no other route to overwrite."); return; }
		int pick = 0;
		Form(new ToolForm("Overwrite", $"Replaces another route's points and areas with '{route.Name}'s. Its name, file and id stay. This can't be undone from here.", () =>
		{
			var target = others[pick];
			CloseForm();
			target.Points.Clear();
			target.Points.AddRange(route.Points.Select(p => p.Clone()));
			target.Areas.Clear();
			target.Areas.AddRange(route.Areas.Select(a => a.Clone()));
			target.Container = route.Container;
			target.ForMapId = route.ForMapId;
			target.ForMapName = route.ForMapName;
			target.UpdatedUtc = DateTime.UtcNow;
			_vm.Save(target);
			Say($"'{target.Name}' overwritten with '{route.Name}' ({route.Points.Count} points).");
			DrawLayers();
		}, CloseForm).Choice("Overwrite", others.Select(r => r.Name).ToList(), 0, i => pick = i));
	}

	private async System.Threading.Tasks.Task ImportAsync()
	{
		var (message, shown) = await RouteFiles.ImportAsync(this, _vm, Ed);
		Say(message);
		if (shown != null && shown.Id != EditingRoute?.Id) Load(shown.Id);
		Redraw();
	}

	private async System.Threading.Tasks.Task ExportAsync(RouteLayer route, bool anyFormat) => Say(await RouteFiles.ExportAsync(this, route, RadiusOf(route), anyFormat));

	private void MergeForm(RouteEditor ed)
	{
		var others = _vm.Store.All.Where(r => r.Id != ed.Route.Id && (r.Container == ed.Route.Container || r.Container.Length == 0)).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
		if (others.Count == 0) { Say("No other route on this moon or planet to merge in."); return; }
		int pick = 0;
		Form(new ToolForm("Merge", "Adds another route's points (and areas) to the end of this one. The other route stays as it is.", () =>
		{
			var other = others[pick];
			CloseForm();
			int n = ed.MergeIn(other);
			Changed(n < 0 ? "Can't merge that one (another body, or too many points)." : $"{n} points from '{other.Name}' merged in.");
		}, CloseForm).Choice("Route", others.Select(r => r.Name).ToList(), 0, i => pick = i));
	}

	private void ReorderForm(RouteEditor ed)
	{
		int how = 0;
		double steps = 1;
		Form(new ToolForm("Reorder List", "Moves the selected points up or down the list (in the order they're in), or reverses the whole route.", () =>
		{
			CloseForm();
			int n = how switch { 0 => ed.Reorder(-(int)steps), 1 => ed.Reorder((int)steps), _ => ed.Reverse() ? 1 : 0 };
			Changed(how == 2 ? "Route reversed." : $"{n} points moved.");
		}, CloseForm).Choice("Move", new[] { "Up", "Down", "Reverse the Whole Route" }, 0, i => how = i).Number("Places", 1, 1, 499, v => steps = v));
	}

	private void TypeForm(RouteEditor ed)
	{
		var icons = RouteIcons.All.ToList();
		int pick = Math.Max(0, icons.FindIndex(i => i.Id == ed.SelectedPoints[0].Icon));
		Form(new ToolForm("Make Type", $"Gives the {ed.Selected.Count} selected points the same type (icon).", () =>
		{
			CloseForm();
			Changed($"{ed.MakeType(icons[pick].Id)} points made '{icons[pick].Name.Split("  ")[0]}'.");
		}, CloseForm).Choice("Type", icons.Select(i => $"{i.Group} · {i.Name.Split("  ")[0]}").ToList(), pick, i => pick = i));
	}

	private void FromPointForm(RouteEditor ed)
	{
		var start = ed.SelectedPoints.FirstOrDefault();
		bool fromMe = start == null;
		int from = fromMe ? 1 : 0, reference = 0;
		double bearing = 0, metres = 500;
		string name = "Point";
		Form(new ToolForm("Point from Distance and Bearing", "Drops a point a set distance and bearing away, without going there. The bearing can be true (from north), from your heading in the game, or from the route's direction at the point.", () =>
		{
			Vec3? origin = from == 0 && start != null ? V(start) : _vm.Latest()?.Local;
			if (origin is not { } o) { Say("Uplink doesn't know where you are - pick a point instead, or turn r_DisplayInfo on.", bad: true); return; }
			double heading = _heading ?? 0;
			if (reference == 1 && _heading == null) { Say("Your heading isn't known yet - move a little in the game first.", bad: true); return; }
			double routeHeading = start != null ? ed.RouteHeadingAt(start.Id) ?? 0 : 0;
			var spot = ed.SpotFrom(o, bearing, metres, (BearingFrom)reference, heading, routeHeading);
			CloseForm();
			ed.AddPoints(new[] { spot }, name.Length > 0 ? name : "Point");
			SelectedPoint = ed.SelectedPoints.LastOrDefault()?.Id;
			Changed($"Point added {metres:0.#} m on {bearing:000}°{(reference == 0 ? " true" : reference == 1 ? " from your heading" : " from the route")} - its height is a guess until re-logged.");
		}, CloseForm)
			.Choice("From", start != null ? new[] { $"Selected point ({start.Name})", "Where I am" } : new[] { "Where I am" }, 0, i => from = start != null ? i : 1)
			.Number("Bearing (°)", 0, -360, 360, v => bearing = v)
			.Number("Distance (m)", 500, 0.1, 1_000_000, v => metres = v)
			.Choice("Bearing From", new[] { "North (true)", "My Heading", "The Route's Direction" }, 0, i => reference = i)
			.Text("Name", name, v => name = v));
	}

	private void LineForm(RouteEditor ed, Vec3 a, Vec3 b)
	{
		double every = 100;
		string name = "Line";
		Form(new ToolForm("Line", $"Points along the line ({RouteFormat.ShortDistance(MapTools.PathKm(new[] { a, b }, ed.RadiusKm))}), ends included.", () =>
		{
			CloseForm();
			var pts = MapShapes.Line(a, b, every, ed.RadiusKm);
			Changed($"{ed.AddPoints(pts, name)} points along the line.");
		}, CloseForm).Number("Every (m)", 100, 1, 100_000, v => every = v).Text("Name", name, v => name = v));
	}

	private void ShapeForm(RouteEditor ed, string shape, Vec3 centre)
	{
		double size = 100, second = 50, turn = 0, from = 0, to = 180, points = 12;
		int makes = 0;
		string name = Cap(shape);
		var form = new ToolForm(MapCommands.Get(shape).Name, "Points on the route to drive through, or a marked area (a no-go zone or staging area).", () =>
		{
			CloseForm();
			double r = ed.RadiusKm;
			var outline = shape switch
			{
				"circle" => MapShapes.Circle(centre, size, (int)points, r),
				"arc" => MapShapes.Arc(centre, size, from, to, (int)points, r),
				"square" => MapShapes.Square(centre, size, turn, r),
				_ => MapShapes.Rectangle(centre, size, second, turn, r)
			};
			int n = ed.AddShape(outline, shape, makes == 0 ? ShapeMakes.Points : ShapeMakes.Area, name);
			Changed(n == 0 ? "Couldn't add it (too many points or areas)." : makes == 0 ? $"{n} points added ({shape})." : $"Area '{name}' added.");
		}, CloseForm).Choice("Makes", new[] { "Points on the Route", "A Marked Area" }, 0, i => makes = i);
		switch (shape)
		{
			case "circle": form.Number("Radius (m)", 100, 1, 100_000, v => size = v).Number("Points", 12, 3, 360, v => points = v); break;
			case "arc": form.Number("Radius (m)", 100, 1, 100_000, v => size = v).Number("From (°)", 0, -360, 360, v => from = v).Number("To (°)", 180, -360, 360, v => to = v).Number("Points", 12, 2, 360, v => points = v); break;
			case "square": form.Number("Side (m)", 100, 1, 100_000, v => size = v).Number("Turned (°)", 0, -360, 360, v => turn = v); break;
			default: form.Number("Width (m, east-west)", 100, 1, 100_000, v => size = v).Number("Height (m, north-south)", 50, 1, 100_000, v => second = v).Number("Turned (°)", 0, -360, 360, v => turn = v); break;
		}
		Form(form.Text("Name", name, v => name = v));
	}

	// ================================================================ navigate, mark, compass

	/// <summary>Navigate To: the selected point goes on the game overlay as a one-point route, "Navigate To".</summary>
	private void NavigateTo()
	{
		if (SelectedRoute is not { } from || from.Points.FirstOrDefault(p => p.Id == SelectedPoint) is not { } point) return;
		const string Name = "Navigate To";
		var to = _vm.Store.All.FirstOrDefault(r => r.Name == Name && r.Container == from.Container) ?? _vm.Store.Create(Name, from.ForMapId, from.ForMapName, from.Container);
		to.Points.Clear();
		var go = point.Clone();
		go.Id = "p1";
		go.AttachedTo = go.Group = go.TieFrom = go.TieTo = "";
		go.Icon = "finish";
		to.Points.Add(go);
		_vm.Save(to);
		_vm.Store.SetActive(to.Id);
		_vm.ResetProgress();
		Say($"Navigating to '{point.Name}' - it's on the game overlay (the route '{Name}').");
	}

	private void MarkHere()
	{
		if (EditingRoute is not { } route) return;
		byte[] before = RouteFile.Write(route);
		string message = _vm.MarkInto(route, null);
		Ed?.Remember(before);
		Say(message, bad: !message.StartsWith("added", StringComparison.Ordinal));
		Redraw();
	}

	/// <summary>Once a second: your heading from how you've moved, and Compass Lock's turn and follow.</summary>
	private void FollowTick()
	{
		if (_vm.Latest() is { Local: { } here })
		{
			var now = DateTime.UtcNow;
			if (_lastMe is { } was && now - was.Utc < TimeSpan.FromSeconds(10))
			{
				double r = Vec.Length(here);
				var (bearing, km) = MapTools.BearingTo(was.At, here, r);
				if (km * 1000 >= 5) { _heading = bearing; _lastMe = (here, now); }
			}
			else _lastMe = (here, now);
		}
		if (!CompassLock) return;
		if (_heading is { } h) _map.Turn = h;
		_map.CentreOnMe(quiet: true);
	}
}
