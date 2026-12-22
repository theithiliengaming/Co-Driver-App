using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// The right-click menu for a route point (v1.4.2), on the Route Map and in Routes ▸ My Routes: the edits you'd expect -
/// move it in the order, duplicate, show or hide, re-log it in the game, copy its position, delete it.
/// </summary>
public static class PointMenu
{
	/// <param name="canChange">False while the route isn't being edited (the Route Map's ✎): changes are then greyed out.</param>
	/// <param name="edit">Opens the point's editor (select it), if the view has one.</param>
	/// <param name="startEditing">Turns editing on for the route (Route Map), if the view has it.</param>
	/// <param name="say">The view's status line.</param>
	public static ContextMenu For(Control owner, RoutesViewModel vm, RouteLayer route, RoutePoint p, bool canChange, Action? edit, Action? startEditing, Action? centre, Action<string> say)
	{
		var items = new List<object>();
		MenuItem Item(string header, bool enabled, Action act)
		{
			MenuItem m = new MenuItem { Header = header, IsEnabled = enabled };
			m.Click += (object? _, RoutedEventArgs _) => act();
			items.Add(m);
			return m;
		}
		void Changed(string what) { vm.Save(route); say(what); }
		int index = route.Points.IndexOf(p);
		// Locked marks keep their place and position (Routes ▸ right-click ▸ Lock Position).
		bool movable = canChange && !p.Locked;

		items.Add(new MenuItem { Header = (p.Name.Length > 0 ? p.Name : "(no name)") + "  ·  point " + (index + 1) + " of " + route.Points.Count, IsEnabled = false });
		items.Add(new Separator());
		if (!canChange && startEditing != null) Item("Edit Route…", true, startEditing);
		if (edit != null) Item(canChange ? "Edit Point…" : "Show Point Details", true, edit);
		if (centre != null) Item("Centre the Map Here", true, centre);
		items.Add(new Separator());
		Item("Move Earlier", movable && index > 0, () => { if (route.Move(p.Id, -1)) Changed($"'{p.Name}' moved earlier."); });
		Item("Move Later", movable && index < route.Points.Count - 1, () => { if (route.Move(p.Id, 1)) Changed($"'{p.Name}' moved later."); });
		Item("Move to Start", movable && index > 0, () => { route.Points.Remove(p); route.Points.Insert(0, p); Changed($"'{p.Name}' is the first point now."); });
		Item("Move to End", movable && index < route.Points.Count - 1, () => { route.Points.Remove(p); route.Points.Add(p); Changed($"'{p.Name}' is the last point now."); });
		items.Add(new Separator());
		Item("Duplicate", canChange && route.Points.Count < RouteLayer.MaxPoints, () =>
		{
			RoutePoint copy = p.Clone();
			copy.Id = route.NewPointId();
			copy.Name = RouteLayer.Trimmed(p.Name + " (copy)");
			route.Points.Insert(route.Points.IndexOf(p) + 1, copy);
			Changed($"'{p.Name}' duplicated (the copy is next in the route).");
		});
		Item(p.Shown ? "Hide" : "Show", canChange, () => { p.Shown = !p.Shown; Changed(p.Shown ? $"'{p.Name}' shown." : $"'{p.Name}' hidden."); });
		Item("Re-log in the Game", movable, () =>
		{
			vm.Store.SetRelog(route.Id, p.Id);
			say("Go to '" + p.Name + "' in the game and press the mark key: it will move there with its real height.");
		});
		Item("Copy Position", true, () =>
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} {1:0.000000} {2:0.000000} {3:0.000000}", route.Container, p.X, p.Y, p.Z);
			_ = TopLevel.GetTopLevel(owner)?.Clipboard?.SetTextAsync(text);
			say("Copied: " + text);
		});
		items.Add(new Separator());
		Item("Delete Point", movable, () =>
		{
			route.Remove(p.Id);
			Changed($"'{p.Name}' deleted.");
		});
		return new ContextMenu { ItemsSource = items };
	}
}
