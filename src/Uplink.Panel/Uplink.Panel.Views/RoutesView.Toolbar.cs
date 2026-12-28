using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Editing;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// My Routes on the shared map toolbar (v2.0.2, owner 27 Dec 2026): the same commands, icons and shortcuts as the Route Map,
/// run on the route open in the Current Route Editor. Click a row's number to select it (Shift or Ctrl adds); Select All and
/// De-Select do the rest. Undo and Redo are this page's one history, for typing in rows and toolbar edits alike.
/// </summary>
public sealed partial class RoutesView : IMapCommandHost
{
	private static readonly IBrush PickedRow = UiTheme.Brush(0x33FF8A3Du);
	private readonly HashSet<string> _rowPicks = new(StringComparer.Ordinal);
	private readonly Dictionary<Guid, List<byte[]>> _redo = new();
	private readonly ContentControl _formHost = new ContentControl { Margin = new Thickness(0, 0, 0, 6) };
	private MapToolbar? _toolbar;

	private RouteLayer? OpenRoute => _selected is Guid s ? _vm.Store.Find(s) : null;

	private static double RadiusOf(RouteLayer route, RoutesViewModel vm)
	{
		var lengths = route.Points.Select(p => Vec.Length(new Vec3(p.X, p.Y, p.Z))).Where(r => r > 1).ToList();
		if (lengths.Count > 0) return lengths.Average();
		return vm.Latest() is { Local: { } here } ? Vec.Length(here) : 1000;
	}

	/// <summary>An editor on the open route with this page's selection.</summary>
	private RouteEditor? Editor()
	{
		if (OpenRoute is not { } route) return null;
		_rowPicks.RemoveWhere(id => route.IndexOf(id) < 0);
		var ed = new RouteEditor(route, RadiusOf(route, _vm));
		ed.SelectMany(_rowPicks);
		return ed;
	}

	/// <summary>A toolbar edit happened: keep the editor's selection, save, and draw (Undo picks the change up).</summary>
	private void Done(RouteEditor ed, string said)
	{
		_rowPicks.Clear();
		foreach (var id in ed.Selected) _rowPicks.Add(id);
		_vm.Save(ed.Route);
		Say(said);
		Redraw();
	}

	/// <summary>Clicking a row's number selects it; Shift or Ctrl adds it to (or takes it out of) the selection.</summary>
	private void Selectable(Control row, Control handle, string id)
	{
		if (_rowPicks.Contains(id) && row is Avalonia.Controls.Panel panel) panel.Background = PickedRow;
		handle.Cursor = new Cursor(StandardCursorType.Hand);
		handle.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed) return;
			bool add = e.KeyModifiers.HasFlag(KeyModifiers.Shift) || e.KeyModifiers.HasFlag(KeyModifiers.Control);
			if (!add) { bool only = _rowPicks.Count == 1 && _rowPicks.Contains(id); _rowPicks.Clear(); if (!only) _rowPicks.Add(id); }
			else if (!_rowPicks.Remove(id)) _rowPicks.Add(id);
			e.Handled = true;
			Say(_rowPicks.Count == 0 ? "nothing selected" : $"{_rowPicks.Count} selected - the toolbar works on them");
			Redraw();
		};
	}

	private void ShowForm(ToolForm form) => _formHost.Content = form;
	private void CloseForm() => _formHost.Content = null;

	// ================================================================ one history: Undo and Redo

	private void Redo(RouteLayer layer)
	{
		FlushPending();
		if (!_redo.TryGetValue(layer.Id, out var stack) || stack.Count == 0) { Say("nothing to redo"); return; }
		byte[] again = stack[^1];
		stack.RemoveAt(stack.Count - 1);
		if (!RouteFile.TryRead(again, out RouteLayer? back, out string? problem) || back == null) { Say(problem ?? "could not redo"); return; }
		if (!_undo.TryGetValue(layer.Id, out var undo)) _undo[layer.Id] = undo = new List<byte[]>();
		undo.Add(RouteFile.Write(layer));
		Restore(layer, back);
		Say("done again");
	}

	private void Restore(RouteLayer layer, RouteLayer back)
	{
		layer.Name = back.Name;
		layer.ObstaclesAreWaypoints = back.ObstaclesAreWaypoints;
		layer.Points.Clear();
		layer.Points.AddRange(back.Points);
		layer.Areas.Clear();
		layer.Areas.AddRange(back.Areas);
		_pending.Clear();
		_lastBytes = RouteFile.Write(layer);
		_lastBytesFor = layer.Id;
		_vm.Save(layer);
	}

	// ================================================================ IMapCommandHost

	bool IMapCommandHost.Can(string id)
	{
		var route = OpenRoute;
		bool open = route != null;
		int picked = route == null ? 0 : _rowPicks.Count(p => route.IndexOf(p) >= 0);
		return id switch
		{
			"load" or "import" or "esc" or "select" => true,
			"record" => _makes,
			"save" or "saveas" or "overwrite" or "export" or "exportas" or "merge" or "regenerate" or "dedupe" or "selectall" or "markhere" or "frompoint" or "attach" or "profile" or "overlay" or "reorder" => open,
			"undo" => route != null && _undo.TryGetValue(route.Id, out var u) && u.Count > 0,
			"redo" => route != null && _redo.TryGetValue(route.Id, out var r) && r.Count > 0,
			"paste" => open && RouteEditor.Clipboard.Count > 0,
			"copy" or "cut" or "erase" or "move" or "rotate" or "setx" or "sety" or "setz" or "ungroup" or "checkpoint" or "maketype" or "detach" or "deselect" => picked > 0,
			"group" => picked > 1,
			"edit" or "start" or "finish" or "navigateto" => picked == 1,
			_ => false
		};
	}

	bool IMapCommandHost.IsOn(string id) => false;

	/// <summary>What My Routes has (owner: don't show what it can't use). No map here, so no drawing or view tools.</summary>
	private static readonly HashSet<string> MyRoutesCommands = new(StringComparer.Ordinal)
	{
		"load", "save", "saveas", "overwrite", "import", "export", "exportas", "merge",
		"undo", "redo", "copy", "cut", "paste", "erase", "dedupe", "reorder", "esc",
		"selectall", "deselect", "group", "ungroup",
		"markhere", "frompoint",
		"move", "rotate", "setx", "sety", "setz",
		"record", "start", "finish", "checkpoint", "maketype", "attach", "detach", "profile", "regenerate", "overlay",
		"navigateto"
	};

	bool IMapCommandHost.Supports(string id) => MyRoutesCommands.Contains(id);

	void IMapCommandHost.Run(string id)
	{
		var route = OpenRoute;
		var ed = Editor();
		switch (id)
		{
			case "load":
			{
				var all = _vm.Store.All.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
				if (all.Count == 0) { Say("no routes yet - record one, or Import one"); break; }
				int pick = 0;
				ShowForm(new ToolForm("Load", "Opens a route in the Current Route Editor.", () => { CloseForm(); _selected = all[pick].Id; _rowPicks.Clear(); Redraw(); }, CloseForm)
					.Choice("Route", all.Select(r => $"{r.Name} · {NavMapNotes.BodyName(r.Container)}").ToList(), Math.Max(0, all.FindIndex(r => r.Id == _selected)), i => pick = i));
				break;
			}
			case "save": if (route != null) _ = SaveNowAsync(route, saveAs: false); break;
			case "saveas":
				if (route == null) break;
				string copyName = route.Name + " (copy)";
				ShowForm(new ToolForm("Save As", "Saves a copy as a new route with its own name; the original stays as it was.", () =>
				{
					CloseForm();
					var copy = route.Clone();
					copy.Id = Guid.NewGuid();
					copy.Name = RouteLayer.Trimmed(copyName.Length > 0 ? copyName : route.Name + " (copy)");
					_vm.Store.AddUnsaved(copy);
					_selected = copy.Id;
					_ = SaveNowAsync(copy, saveAs: true);
				}, CloseForm).Text("Name", copyName, v => copyName = v));
				break;
			case "overwrite":
			{
				if (route == null) break;
				var others = _vm.Store.All.Where(r => r.Id != route.Id).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
				if (others.Count == 0) { Say("there's no other route to overwrite"); break; }
				int pick = 0;
				ShowForm(new ToolForm("Overwrite", $"Replaces another route's points and areas with '{route.Name}'s. Its name, file and id stay.", () =>
				{
					var target = others[pick];
					CloseForm();
					target.Points.Clear();
					target.Points.AddRange(route.Points.Select(p => p.Clone()));
					target.Areas.Clear();
					target.Areas.AddRange(route.Areas.Select(a => a.Clone()));
					target.Container = route.Container;
					_vm.Save(target);
					Say($"'{target.Name}' overwritten with '{route.Name}'");
					Redraw();
				}, CloseForm).Choice("Overwrite", others.Select(r => r.Name).ToList(), 0, i => pick = i));
				break;
			}
			case "import": _ = ImportViaToolbarAsync(); break;
			case "export": case "exportas": if (route != null) _ = ExportViaToolbarAsync(route, id == "exportas"); break;
			case "merge": if (route != null) OpenMerge(route); break;
			case "undo": if (route != null) Undo(route); break;
			case "redo": if (route != null) Redo(route); break;
			case "edit": if (ed != null) { var only = ed.SelectedPoints[0].Id; _markRows.FirstOrDefault(r => r.Id == only).Row?.BringIntoView(); Say("type in its row - name, icon, color and note"); } break;
			case "copy": Say($"{ed?.Copy() ?? 0} points copied"); break;
			case "cut": if (ed != null) Done(ed, $"{ed.Cut()} points cut - Paste puts them back"); break;
			case "paste":
				if (ed == null) break;
				var (count, problem) = ed.Paste();
				if (problem != null) Say(problem + " - paste on the Route Map, where you can click the spot");
				else Done(ed, $"{count} points pasted at the end (selected)");
				break;
			case "erase": if (ed != null) Done(ed, $"{ed.Erase()} points erased (locked ones stay) - Undo brings them back"); break;
			case "dedupe":
				if (ed == null) break;
				ShowForm(new ToolForm("Clear Duplicates", "Removes points that sit on top of an earlier one. Locked and attached points stay.", () => { }, CloseForm)
					.Number("Within (m)", 3, 0.1, 500, m => { CloseForm(); Done(ed, $"{ed.ClearDuplicates(m)} duplicates cleared"); }));
				break;
			case "reorder":
			{
				if (ed == null) break;
				int how = ed.HasSelection ? 0 : 2;
				double steps = 1;
				ShowForm(new ToolForm("Reorder List", "Moves the selected points up or down, or reverses the whole route. (Dragging a row's handle works too.)", () =>
				{
					CloseForm();
					int n = how switch { 0 => ed.Reorder(-(int)steps), 1 => ed.Reorder((int)steps), _ => ed.Reverse() ? 1 : 0 };
					Done(ed, how == 2 ? "route reversed" : $"{n} points moved");
				}, CloseForm).Choice("Move", new[] { "Up", "Down", "Reverse the Whole Route" }, how, i => how = i).Number("Places", 1, 1, 499, v => steps = v));
				break;
			}
			case "esc": CloseForm(); _rowPicks.Clear(); Say("nothing selected"); Redraw(); break;
			case "select": Say("click a row's number to select it; Shift or Ctrl adds more. Select All takes every point."); break;
			case "selectall": if (route != null) { _rowPicks.Clear(); foreach (var p in route.Points) _rowPicks.Add(p.Id); Say($"{_rowPicks.Count} points selected"); Redraw(); } break;
			case "deselect": _rowPicks.Clear(); Redraw(); break;
			case "group": if (ed != null) Done(ed, ed.Group() ? "grouped - they move together" : "couldn't group those (attached or locked points can't be)"); break;
			case "ungroup": if (ed != null) Done(ed, $"{ed.Ungroup()} points taken out of their groups"); break;
			case "markhere": if (route != null) { Say(_vm.MarkInto(route, null)); Redraw(); } break;
			case "frompoint": if (ed != null) FromPointForm(ed); break;
			case "move":
			{
				if (ed == null) break;
				double bearing = 0, metres = 10;
				ShowForm(new ToolForm("Move", $"Moves the {ed.Selected.Count} selected points (and what's attached) over the ground. Heights stay.", () => { CloseForm(); Done(ed, $"{ed.Move(bearing, metres)} points moved {metres:0.#} m on {bearing:000}°"); }, CloseForm)
					.Number("Bearing (°)", 0, 0, 360, v => bearing = v).Number("Distance (m)", 10, 0.01, 100_000, v => metres = v));
				break;
			}
			case "rotate":
			{
				if (ed == null) break;
				double turn = 90;
				ShowForm(new ToolForm("Rotate", "Turns the selected points around their middle (clockwise seen from above). Heights stay.", () => { CloseForm(); Done(ed, $"{ed.Rotate(turn)} points turned {turn:0.#}°"); }, CloseForm)
					.Number("Degrees", 90, -360, 360, v => turn = v));
				break;
			}
			case "setx": case "sety": case "setz":
			{
				if (ed == null) break;
				char axis = char.ToUpperInvariant(id[3]);
				var first = ed.SelectedPoints[0];
				double value = axis == 'X' ? first.X : axis == 'Y' ? first.Y : first.Z;
				ShowForm(new ToolForm($"Set {axis}", $"Sets {axis} (km, in the body's frame as r_DisplayInfo shows it) for the {ed.Selected.Count} selected points.", () => { CloseForm(); Done(ed, $"{axis} set on {ed.SetAxis(axis, value)} points"); }, CloseForm)
					.Number($"{axis} (km)", value, -1e7, 1e7, v => value = v, "0.######"));
				break;
			}
			case "record": OpenRecorder(); break;
			case "start": if (ed != null) Done(ed, ed.DefineStart() is { } whyStart ? "not the start: " + whyStart : "start set: first in the list, with the start icon"); break;
			case "finish": if (ed != null) Done(ed, ed.DefineFinish() is { } whyFinish ? "not the finish: " + whyFinish : "finish set: last in the list, with the finish icon"); break;
			case "checkpoint": if (ed != null) Done(ed, $"{ed.MakeCheckpoint()} points made checkpoints"); break;
			case "maketype":
			{
				if (ed == null) break;
				var icons = RouteIcons.All.ToList();
				int pick = Math.Max(0, icons.FindIndex(i => i.Id == ed.SelectedPoints[0].Icon));
				ShowForm(new ToolForm("Make Type", $"Gives the {ed.Selected.Count} selected points the same type (icon).", () => { CloseForm(); Done(ed, $"{ed.MakeType(icons[pick].Id)} points made '{icons[pick].Name.Split("  ")[0]}'"); }, CloseForm)
					.Choice("Type", icons.Select(i => $"{i.Group} · {i.Name.Split("  ")[0]}").ToList(), pick, i => pick = i));
				break;
			}
			case "attach": if (ed != null) Done(ed, $"{ed.AttachHazards()} hazards attached to their nearest waypoint"); break;
			case "detach": if (ed != null) Done(ed, $"{ed.Detach()} points detached"); break;
			case "regenerate": if (ed != null) Done(ed, $"route tidied: {ed.Regenerate()} fixes"); break;
			case "profile": if (route != null) RouteProfileWindow.Open(TopLevel.GetTopLevel(this) as Window, route, RadiusOf(route, _vm)); break;
			case "overlay": if (route != null) { MakeOverlay(route.Id); _vm.Store.RebuildActive(); Say($"'{route.Name}' sent to the game overlay again"); } break;
			case "navigateto": if (route != null && ed != null) NavigateTo(route, ed.SelectedPoints[0]); break;
		}
		_toolbar?.Refresh();
	}

	private async System.Threading.Tasks.Task SaveNowAsync(RouteLayer route, bool saveAs)
	{
		var (_, message) = await RouteFiles.SaveAsync(this, _vm.Store, route, saveAs);
		Say(message);
		Redraw();
	}

	private async System.Threading.Tasks.Task ImportViaToolbarAsync()
	{
		var (message, shown) = await RouteFiles.ImportAsync(this, _vm, Editor());
		Say(message);
		if (shown != null) _selected = shown.Id;
		Redraw();
	}

	private async System.Threading.Tasks.Task ExportViaToolbarAsync(RouteLayer route, bool anyFormat) => Say(await RouteFiles.ExportAsync(this, route, RadiusOf(route, _vm), anyFormat));

	private void FromPointForm(RouteEditor ed)
	{
		var start = ed.SelectedPoints.FirstOrDefault();
		int from = start != null ? 0 : 1, reference = 0;
		double bearing = 0, metres = 500;
		string name = "Point";
		ShowForm(new ToolForm("Point from Distance and Bearing", "Adds a point a set distance and bearing away, without going there. The bearing can be true (from north) or from the route's direction at the point.", () =>
		{
			Vec3? origin = from == 0 && start != null ? new Vec3(start.X, start.Y, start.Z) : _vm.Latest()?.Local;
			if (origin is not { } o) { Say("Uplink doesn't know where you are - select a point instead, or turn r_DisplayInfo on"); return; }
			double routeHeading = start != null ? ed.RouteHeadingAt(start.Id) ?? 0 : 0;
			var spot = ed.SpotFrom(o, bearing, metres, reference == 0 ? BearingFrom.North : BearingFrom.Route, 0, routeHeading);
			CloseForm();
			ed.AddPoints(new[] { spot }, name.Length > 0 ? name : "Point");
			Done(ed, $"point added {metres:0.#} m on {bearing:000}° - its height is a guess until re-logged");
		}, CloseForm)
			.Choice("From", start != null ? new[] { $"Selected Point ({start.Name})", "Where I Am" } : new[] { "Where I Am" }, 0, i => from = start != null ? i : 1)
			.Number("Bearing (°)", 0, -360, 360, v => bearing = v)
			.Number("Distance (m)", 500, 0.1, 1_000_000, v => metres = v)
			.Choice("Bearing From", new[] { "North (true)", "The Route's Direction" }, 0, i => reference = i)
			.Text("Name", name, v => name = v));
	}

	/// <summary>Navigate To: the point goes on the game overlay as a one-point route, "Navigate To".</summary>
	private void NavigateTo(RouteLayer from, RoutePoint point)
	{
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
		Say($"navigating to '{point.Name}' - it's on the game overlay (the route '{Name}')");
	}
}
