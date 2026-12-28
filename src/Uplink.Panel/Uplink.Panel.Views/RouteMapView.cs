using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Maps ▸ Route Map: a big top-down map of your routes in the Nav Map's style. Up to five layers (routes from My Routes),
/// each coloured or ghosted at its own opacity. NAV on a layer makes it the route you navigate by (when the route
/// overlay navigates from the Route Map). ✎ on a layer edits its route: drag a point to move it, click one to edit
/// it, + Point then click (and Confirm) to add one, 📍 to mark where you are. Not editing, clicking a route highlights
/// it. Points placed here get a guessed height until re-logged in the game. Changes wait for 💾 Save.
/// </summary>
public sealed partial class RouteMapView : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	private readonly RoutesViewModel _vm;
	private readonly MapCanvas _map;
	private readonly StackPanel _layers = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _points = new StackPanel { Spacing = 2.0 };
	private readonly TextBlock _pointsTitle = new TextBlock { Classes = { "section" } };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private readonly ContentControl _editor = new ContentControl();
	/// <summary>The layer being edited (its ✎ is on). Edits only happen to this route; one at a time.</summary>
	private Guid? _editing;
	/// <summary>"+ Point" is armed: the next click on the map drops a point there, to confirm.</summary>
	private readonly ToggleButton _addTool = new ToggleButton { Content = "+ Point" };
	private readonly Button _markMe = new Button { Content = "📍 Mark my location" };
	/// <summary>A point dropped with + Point, waiting for Confirm or Cancel.</summary>
	internal Vec3? PendingPoint { get; private set; }
	/// <summary>Not editing: the route clicked on the map, drawn highlighted end to end.</summary>
	internal Guid? Highlight { get; private set; }
	private bool _redrawPosted;

	public RouteMapView(RoutesViewModel vm)
	{
		_vm = vm;
		_map = new MapCanvas(this);

		Button fit = new Button { Content = "Fit" };
		ToolTip.SetTip(fit, "Zoom to show the shown layers");
		fit.Click += (object? _, RoutedEventArgs _) => _map.Fit();
		Button me = new Button { Content = "Me" };
		ToolTip.SetTip(me, "Center on where you are (when you're on this moon or planet)");
		me.Click += (object? _, RoutedEventArgs _) => _map.CentreOnMe();
		ToolTip.SetTip(_addTool, "Then click the map where the point goes; it waits there for you to confirm it");
		_addTool.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (_addTool.IsChecked == true) Say("Click the map where the new point goes.");
			else if (PendingPoint == null) Say("Edit: drag a point to move it, click a point to edit it.");
		};
		ToolTip.SetTip(_markMe, "Adds a point where you are in the game now (on this route's moon or planet)");
		_markMe.Click += (object? _, RoutedEventArgs _) =>
		{
			if (EditingRoute is not { } route) return;
			string message = _vm.MarkInto(route, null);
			Say(message, bad: !message.StartsWith("added", StringComparison.Ordinal));
			Redraw();
		};
		ToggleButton names = new ToggleButton { Content = "Names", IsChecked = RouteMapSettings.Current.ShowNames };
		ToolTip.SetTip(names, "Show each point's name beside its icon");
		names.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			RouteMapSettings.Set(RouteMapSettings.Current with { ShowNames = names.IsChecked == true });
			_map.InvalidateVisual();
		};
		ToggleButton lines = new ToggleButton { Content = "Lines", IsChecked = RouteMapSettings.Current.ShowLines };
		ToolTip.SetTip(lines, "Show the line from point to point; off shows only the points");
		lines.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			RouteMapSettings.Set(RouteMapSettings.Current with { ShowLines = lines.IsChecked == true });
			_map.InvalidateVisual();
		};
		ToggleButton globe = new ToggleButton { Content = "Globe", IsChecked = RouteMapSettings.Current.Globe };
		ToolTip.SetTip(globe, "The whole moon or planet as a globe: drag to turn it, wheel to zoom. Points on the far side are faint.");
		globe.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			RouteMapSettings.Set(RouteMapSettings.Current with { Globe = globe.IsChecked == true });
			_map.Fit();
		};
		// v2.1: the one map toolbar shared with 3D (Terrain), Flight Course and My Routes (small icons; hover for the name,
		// description and shortcut). Shortcuts work while the Route Map has the keyboard.
		_toolbar = new MapToolbar(Uplink.Navigation.Editing.MapViews.RouteMap, this);
		MapToolbar bar = _toolbar;
		_toolbar.ListenTo(this);

		Grid mapArea = new Grid();
		mapArea.Children.Add(new Border { CornerRadius = new CornerRadius(6), ClipToBounds = true, Child = _map });
		_editor.HorizontalAlignment = HorizontalAlignment.Right;
		_editor.VerticalAlignment = VerticalAlignment.Top;
		_editor.Margin = new Thickness(12);
		mapArea.Children.Add(_editor);

		DockPanel left = new DockPanel();
		DockPanel.SetDock(_status, Dock.Bottom);
		_status.Margin = new Thickness(0, 6, 0, 0);
		left.Children.Add(_status);
		left.Children.Add(mapArea);

		Border layersCard = RouteBarLook.Panel();
		layersCard.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Layers", Classes = { "section" } },
				new TextBlock { Text = "Up to 5 routes from My Routes. NAV: the route you navigate by (when Panels / HUD ▸ Route overlay navigates from the Route Map); the other shown layers are reference marks. ✎ Edit route before changing one - only that route can change. Each layer is colored or ghosted, at its own opacity (⚙).", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				_layers
			}
		};
		Border pointsCard = RouteBarLook.Panel();
		pointsCard.Child = new StackPanel { Spacing = 6.0, Children = { _pointsTitle, _points } };
		ScrollViewer side = new ScrollViewer
		{
			Content = new StackPanel { Spacing = 12.0, Children = { layersCard, pointsCard } },
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		};

		// The ribbon runs across the whole panel, above the view and the cards.
		Grid root = new Grid { ColumnDefinitions = new ColumnDefinitions("*,10,320"), RowDefinitions = new RowDefinitions("Auto,*"), Margin = new Thickness(16, 0, 16, 16) };
		Grid.SetColumnSpan(bar, 3);
		root.Children.Add(bar);
		Grid.SetRow(left, 1);
		root.Children.Add(left);
		Grid.SetColumn(side, 2);
		Grid.SetRow(side, 1);
		root.Children.Add(side);
		Content = root;

		Action changed = () => PostRedraw();
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_vm.Store.Changed += changed;
			RouteMapSettings.Changed += changed;
			EnsureLayer();
			Redraw();
			_map.Fit();
			Say("View: drag to pan, wheel to zoom, click a route to highlight it. Press ✎ on a layer to edit its route.");
			ShowTools();
		};
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_vm.Store.Changed -= changed;
			RouteMapSettings.Changed -= changed;
		};
		DispatcherTimer live = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
		live.Tick += (object? _, EventArgs _) => { FollowTick(); if (IsVisible) _map.InvalidateVisual(); };
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => live.Start();
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => live.Stop();
	}

	/// <summary>Editing the selected layer's route (its ✎ is on).</summary>
	internal bool Editing => _editing != null && _editing == SelectedRoute?.Id;

	internal RouteLayer? EditingRoute => _editing is Guid g ? _vm.Store.Find(g) : null;

	internal bool AddArmed => _addTool.IsChecked == true && Editing;

	private void ShowTools()
	{
		_addTool.IsVisible = _markMe.IsVisible = _editing != null;
		if (_editing == null) { _addTool.IsChecked = false; PendingPoint = null; }
	}

	/// <summary>
	/// Starts editing a layer's route (selecting it), or stops. Stopping with unsaved changes asks first: save, discard,
	/// or keep editing.
	/// </summary>
	private async System.Threading.Tasks.Task SetEditing(Guid? route)
	{
		if (_editing == route) return;
		// Changing routes is Co-Driver's (v2.0): with it off, the Route Map shows routes but doesn't edit them.
		if (route != null && !Plugins.Makes(Plugins.CoDriver)) { Say(Plugins.OffNote(Plugins.CoDriver, "Editing routes")); DrawLayers(); return; }
		if (_editing is Guid was && _vm.Store.Find(was) is { } wasRoute && _vm.Store.HasUnsaved(was))
		{
			string choice = await AskLeave(wasRoute);
			if (choice == "keep") { DrawLayers(); return; }
			if (choice == "save")
			{
				var (ok, message) = await RouteFiles.SaveAsync(this, _vm.Store, wasRoute);
				Say(message, bad: !ok);
				if (!ok) { DrawLayers(); return; }
			}
			else Say(RouteFiles.Discard(_vm.Store, wasRoute));
		}
		_editing = route;
		PendingPoint = null;
		_addTool.IsChecked = false;
		if (route is Guid g)
		{
			int at = RouteMapSettings.Current.Layers.FindIndex(l => l.RouteId == g);
			if (at >= 0 && RouteMapSettings.Current.Selected != at) { SelectedPoint = null; Change(s => s with { Selected = at }); }
			Highlight = null;
			Say("Editing '" + (_vm.Store.Find(g)?.Name ?? "") + "': drag a point to move it, click one to edit it, + Point to add one, 📍 to mark where you are. Changes wait for 💾 Save.");
		}
		else Say("View: drag to pan, wheel to zoom, click a route to highlight it.");
		ShowTools();
		Redraw();
	}

	private async System.Threading.Tasks.Task<string> AskLeave(RouteLayer route)
	{
		string choice = "keep";
		Window ask = new Window { Title = "Uplink · Unsaved changes", Width = 420, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		foreach ((string text, string value) in new[] { ("Save", "save"), ("Discard changes", "discard"), ("Keep editing", "keep") })
		{
			Button b = new Button { Content = text };
			if (value == "save") b.Classes.Add("accent");
			string v = value;
			b.Click += (object? _, RoutedEventArgs _) => { choice = v; ask.Close(); };
			buttons.Children.Add(b);
		}
		ask.Content = new StackPanel
		{
			Margin = new Thickness(16),
			Spacing = 16,
			Children =
			{
				new TextBlock { Text = $"You're leaving '{route.Name}' without saving your changes. Are you sure?", TextWrapping = TextWrapping.Wrap },
				buttons
			}
		};
		if (TopLevel.GetTopLevel(this) is Window owner) await ask.ShowDialog(owner);
		else return "save";
		return choice;
	}

	/// <summary>CI preview: a layer being edited, a point selected.</summary>
	public void PreviewSelect(string pointId)
	{
		_editing = SelectedRoute?.Id;
		ShowTools();
		SelectedPoint = pointId;
		Redraw();
	}

	/// <summary>Viewing: highlights a route (and selects its layer), or clears the highlight.</summary>
	/// <summary>Right-click ▸ Edit Route: shows the route's layer, turns editing on for it, and selects the point.</summary>
	internal void EditRoute(Guid route, string point)
	{
		ShowRoute(route, point);
		Dispatcher.UIThread.Post(async () =>
		{
			await SetEditing(route);
			SelectedPoint = point;
			Redraw();
		});
	}

	internal void ShowRoute(Guid? route, string? point)
	{
		Highlight = route;
		SelectedPoint = point;
		if (route is Guid g)
		{
			int at = RouteMapSettings.Current.Layers.FindIndex(l => l.RouteId == g);
			if (at >= 0 && RouteMapSettings.Current.Selected != at) Change(s => s with { Selected = at });
			Say("'" + (_vm.Store.Find(g)?.Name ?? "") + "' highlighted. Press ✎ on its layer to edit it.");
		}
		Redraw();
	}

	/// <summary>Drops a point where + Point was clicked, waiting to be confirmed.</summary>
	internal void Propose(Vec3 at)
	{
		PendingPoint = at;
		_addTool.IsChecked = false;
		SelectedPoint = null;
		Say("New point placed - name it and press Confirm (or Cancel).");
		Redraw();
	}

	internal void Say(string text, bool bad = false)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Muted;
	}

	/// <summary>With no layers yet, start with the route on the game (or the first route).</summary>
	private void EnsureLayer()
	{
		if (RouteMapSettings.Current.Layers.Count > 0) return;
		RouteLayer? first = _vm.Store.Active ?? _vm.Store.All.FirstOrDefault();
		if (first != null) RouteMapSettings.Set(RouteMapSettings.Current with { Layers = new List<RouteMapLayer> { new RouteMapLayer { RouteId = first.Id } }, Selected = 0 });
	}

	/// <summary>The layers that still have a route, top first, with their routes.</summary>
	internal List<(RouteMapLayer Layer, RouteLayer Route, int Index)> Layers()
	{
		var rm = RouteMapSettings.Current;
		var list = new List<(RouteMapLayer, RouteLayer, int)>();
		for (int i = 0; i < rm.Layers.Count; i++)
			if (_vm.Store.Find(rm.Layers[i].RouteId) is { } r) list.Add((rm.Layers[i], r, i));
		return list;
	}

	internal RouteLayer? SelectedRoute => RouteMapSettings.Current.SelectedLayer is { } l ? _vm.Store.Find(l.RouteId) : null;

	internal RoutesViewModel Vm => _vm;

	internal string? SelectedPoint { get; set; }

	private void PostRedraw()
	{
		if (_redrawPosted) return;
		_redrawPosted = true;
		Dispatcher.UIThread.Post(() => { _redrawPosted = false; Redraw(); });
	}

	internal void Redraw()
	{
		DrawLayers();
		DrawPoints();
		DrawEditor();
		_map.InvalidateVisual();
	}

	private static void Change(Func<RouteMapSettings, RouteMapSettings> f) => RouteMapSettings.Set(f(RouteMapSettings.Current));

	private void DrawLayers()
	{
		_layers.Children.Clear();
		var rm = RouteMapSettings.Current;
		for (int i = 0; i < rm.Layers.Count; i++)
		{
			int at = i;
			RouteMapLayer l = rm.Layers[i];
			RouteLayer? route = _vm.Store.Find(l.RouteId);
			bool selected = i == rm.Selected;
			Button pick = new Button { Content = new TextBlock { Text = route?.Name ?? "(route not in My Routes)", FontWeight = selected ? FontWeight.SemiBold : FontWeight.Normal, TextTrimming = TextTrimming.CharacterEllipsis }, Background = Brushes.Transparent, Padding = new Thickness(2, 2), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left };
			ToolTip.SetTip(pick, "Select: show its points in the list");
			pick.Click += async (object? _, RoutedEventArgs _) =>
			{
				// Leaving the route being edited for another one asks about unsaved changes first.
				if (_editing != null && _editing != l.RouteId) { await SetEditing(null); if (_editing != null) return; }
				if (RouteMapSettings.Current.Selected != at) { SelectedPoint = null; Highlight = null; Change(s => s with { Selected = at }); }
			};
			CheckBox nav = new CheckBox { Content = "NAV", IsChecked = rm.NavRoute == l.RouteId, IsEnabled = route != null };
			ToolTip.SetTip(nav, "The route you navigate by (one layer at a time) - when Panels / HUD ▸ Route overlay navigates from the Route Map");
			nav.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
			{
				Guid? want = nav.IsChecked == true ? l.RouteId : (RouteMapSettings.Current.NavRoute == l.RouteId ? null : RouteMapSettings.Current.NavRoute);
				if (want != RouteMapSettings.Current.NavRoute) Change(s => s with { NavRoute = want });
				if (want != null && !RouteMapSettings.Current.FromRouteMap) Say("NAV ticked. To navigate by it, set Panels / HUD ▸ Route overlay ▸ Navigate from to the Route Map.");
			};
			ToggleButton editIt = new ToggleButton { Content = "✎", IsChecked = _editing == l.RouteId, IsEnabled = route != null, IsVisible = Plugins.Makes(Plugins.CoDriver), Padding = new Thickness(6, 2), FontSize = 11 };
			ToolTip.SetTip(editIt, _editing == l.RouteId ? "Stop editing (asks if there are unsaved changes)" : "Edit route: only this route can change while it's on");
			editIt.Click += async (object? _, RoutedEventArgs _) => await SetEditing(editIt.IsChecked == true ? l.RouteId : null);
			Button remove = Small("✕", "Take this layer off the map (the route stays in My Routes)", true, () =>
			{
				if (_editing == l.RouteId) { _editing = null; ShowTools(); }
				Change(s => s with { Layers = s.Layers.Where((_, k) => k != at).ToList(), Selected = s.Selected > at ? s.Selected - 1 : s.Selected, NavRoute = s.NavRoute == l.RouteId ? null : s.NavRoute });
			});
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
			row.Children.Add(pick);
			bool unsaved = route != null && _vm.Store.HasUnsaved(route.Id);
			Button saveIt = Small("💾", unsaved ? "Save this route now (it has unsaved changes)" : "Save this route to its file", route != null, async () =>
			{
				if (route == null) return;
				var (_, message) = await RouteFiles.SaveAsync(this, _vm.Store, route);
				Say(message);
				DrawLayers();
			});
			if (unsaved) saveIt.Classes.Add("accent");
			Button refreshIt = Small("↻", "Refresh: redraw this route here and put its latest version on the game (markers, route bar, Nav Map)", route != null, () =>
			{
				if (route == null) return;
				_vm.Store.RebuildActive();
				OverlayPanels.Refresh("routebar");
				OverlayPanels.Refresh("navmap");
				_map.InvalidateVisual();
				Say(_vm.Store.ActiveId == route.Id ? $"'{route.Name}' refreshed here and on the game." : $"'{route.Name}' refreshed here.");
			});
			StackPanel tools = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2.0, Children = { editIt, saveIt, refreshIt, remove } };
			Grid.SetColumn(tools, 1);
			row.Children.Add(tools);
			CheckBox shown = new CheckBox { IsChecked = l.Shown, Content = "👁" };
			ToolTip.SetTip(shown, "Show this layer");
			shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => Change(s => s with { Layers = s.Layers.Select((x, k) => k == at ? x with { Shown = shown.IsChecked == true } : x).ToList() });
			ToggleButton look = new ToggleButton { Content = l.Ghosted ? "Ghosted" : "Colored", IsChecked = !l.Ghosted, Padding = new Thickness(6, 2), FontSize = 11 };
			ToolTip.SetTip(look, "Colored: in the points' own colors. Ghosted: grey and dashed, to sit back.");
			look.Click += (object? _, RoutedEventArgs _) => Change(s => s with { Layers = s.Layers.Select((x, k) => k == at ? x with { Ghosted = !x.Ghosted } : x).ToList() });
			Slider opacity = new Slider { Minimum = 10, Maximum = 100, Value = l.Opacity * 100, Width = 180 };
			TextBlock opacityText = new TextBlock { Text = $"{l.Opacity * 100:0}%", VerticalAlignment = VerticalAlignment.Center };
			opacity.ValueChanged += (object? _, RangeBaseValueChangedEventArgs e) => opacityText.Text = $"{e.NewValue:0}%";
			opacity.PointerCaptureLost += (object? _, PointerCaptureLostEventArgs _) => Change(s => s with { Layers = s.Layers.Select((x, k) => k == at ? x with { Opacity = Math.Round(opacity.Value) / 100.0 } : x).ToList() });
			Button gear = new Button { Content = "⚙", Padding = new Thickness(6, 2), FontSize = 11 };
			ToolTip.SetTip(gear, "Opacity");
			gear.Flyout = new Flyout { Content = new StackPanel { Spacing = 6, Children = { new TextBlock { Text = "Opacity", FontWeight = FontWeight.SemiBold }, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { opacity, opacityText } } } } };
			StackPanel second = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Margin = new Thickness(4, 0, 0, 0), Children = { nav, shown, look, gear } };
			IBrush edge = _editing == l.RouteId ? UiTheme.Brush(0xFFFF8A3Du) : selected ? UiTheme.Brush(0xFF03B4C9u) : UiTheme.Brush(0x1FCFE9F5u);
			Border frame = new Border { Padding = new Thickness(6, 4), CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(_editing == l.RouteId ? 2 : 1), BorderBrush = edge, Child = new StackPanel { Spacing = 2, Children = { row, second } } };
			_layers.Children.Add(frame);
		}
		if (rm.Layers.Count < RouteMapSettings.MaxLayers)
		{
			ComboBox add = new ComboBox { PlaceholderText = "+ Add a layer (pick a route)", HorizontalAlignment = HorizontalAlignment.Stretch };
			foreach (RouteLayer r in _vm.Store.All.Where(r => rm.Layers.All(l => l.RouteId != r.Id)))
				add.Items.Add(new ComboBoxItem { Content = r.Name + "  ·  " + r.Points.Count, Tag = r.Id });
			add.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
			{
				if ((add.SelectedItem as ComboBoxItem)?.Tag is not Guid id) return;
				Dispatcher.UIThread.Post(() => Change(s => s with { Layers = s.Layers.Append(new RouteMapLayer { RouteId = id }).ToList(), Selected = s.Layers.Count }));
			};
			_layers.Children.Add(add);
		}
		else _layers.Children.Add(new TextBlock { Text = "5 layers is the most.", Foreground = Muted, FontSize = 12.0 });
	}

	private static RouteMapSettings Swap(RouteMapSettings s, int a, int b)
	{
		var list = s.Layers.ToList();
		(list[a], list[b]) = (list[b], list[a]);
		int sel = s.Selected == a ? b : s.Selected == b ? a : s.Selected;
		return s with { Layers = list, Selected = sel };
	}

	private static Button Small(string text, string tip, bool enabled, Action click)
	{
		Button b = new Button { Content = text, Padding = new Thickness(6, 2), IsEnabled = enabled, FontSize = 11 };
		ToolTip.SetTip(b, tip);
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	private void DrawPoints()
	{
		_points.Children.Clear();
		RouteLayer? route = SelectedRoute;
		_pointsTitle.Text = route == null ? "POINTS" : "POINTS · " + route.Name.ToUpperInvariant();
		if (route == null)
		{
			_points.Children.Add(new TextBlock { Text = "Add a layer to see its points here.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
			return;
		}
		for (int i = 0; i < route.Points.Count; i++)
		{
			RoutePoint p = route.Points[i];
			int at = i;
			StackPanel label = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0 };
			label.Children.Add(RouteIconControl.Create(RouteIcons.Find(p.Icon), RouteIconBrush(p.Colour), new SolidColorBrush(Color.FromRgb(17, 17, 17)), 16.0));
			label.Children.Add(new TextBlock { Text = p.Name.Length > 0 ? p.Name : "(no name)", VerticalAlignment = VerticalAlignment.Center, FontWeight = p.Id == SelectedPoint ? FontWeight.Bold : FontWeight.Normal, MaxWidth = 170, TextTrimming = TextTrimming.CharacterEllipsis });
			if (p.HeightGuessed) label.Children.Add(new TextBlock { Text = "~h", Foreground = Muted, FontSize = 11, VerticalAlignment = VerticalAlignment.Center });
			Button pick = new Button { Content = label, Background = Brushes.Transparent, Padding = new Thickness(4, 2), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left };
			if (p.HeightGuessed) ToolTip.SetTip(pick, "Height is a guess - re-log it in the game to make it exact");
			pick.Click += (object? _, RoutedEventArgs _) => { SelectedPoint = p.Id; _map.CentreOn(p); Redraw(); };
			Button up = Small("▲", "Earlier in the route", at > 0 && !p.Locked, () => { route.Move(p.Id, -1); _vm.Save(route); });
			Button down = Small("▼", "Later in the route", at < route.Points.Count - 1 && !p.Locked, () => { route.Move(p.Id, 1); _vm.Save(route); });
			up.IsVisible = down.IsVisible = Editing;
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
			row.Children.Add(pick);
			StackPanel tools = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2.0, VerticalAlignment = VerticalAlignment.Center, Children = { up, down } };
			Grid.SetColumn(tools, 1);
			row.Children.Add(tools);
			_points.Children.Add(row);
		}
		if (route.Points.Count == 0) _points.Children.Add(new TextBlock { Text = "No points yet.", Foreground = Muted, FontSize = 12.0 });
	}

	internal static IBrush RouteIconBrush(string colour)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(colour);
		return new SolidColorBrush(Color.FromRgb(r, g, b));
	}

	/// <summary>The quick edit for the selected point: name, icon, colour, note, shown; re-log, delete.</summary>
	private void DrawEditor()
	{
		// A tool's form (Move, Circle, Merge...) stays until OK, Cancel or Esc.
		if (_editor.Content is ToolForm) return;
		if (PendingPoint is Vec3 pending && EditingRoute is { } into)
		{
			StackPanel nb = new StackPanel { Spacing = 6.0, Width = 260 };
			nb.Children.Add(new TextBlock { Text = "New Point · " + into.Name, FontWeight = FontWeight.Bold, FontSize = 13 });
			TextBox newName = new TextBox { MaxLength = RouteLayer.MaxNameLength, Watermark = "name (optional)" };
			nb.Children.Add(newName);
			nb.Children.Add(new TextBlock { Text = "Its height is guessed from the points around it until you re-log it in the game.", Foreground = Muted, FontSize = 11, TextWrapping = TextWrapping.Wrap });
			Button confirm = new Button { Content = "Confirm" };
			confirm.Classes.Add("accent");
			confirm.Click += (object? _, RoutedEventArgs _) =>
			{
				var (made, message) = _vm.AddOnMap(into, pending);
				if (made != null && RouteLayer.Trimmed(newName.Text ?? "") is { Length: > 0 } n) { made.Name = n; _vm.Save(into); }
				PendingPoint = null;
				SelectedPoint = made?.Id;
				Say(made != null ? message + " - not saved yet (💾)." : message, bad: made == null);
				Redraw();
			};
			Button cancel = new Button { Content = "Cancel" };
			cancel.Click += (object? _, RoutedEventArgs _) => { PendingPoint = null; Say("No point added."); Redraw(); };
			nb.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { confirm, cancel } });
			_editor.Content = new Border { Background = UiTheme.Brush(0xF20A1618u), CornerRadius = new CornerRadius(6), Padding = new Thickness(12), BorderThickness = new Thickness(1), BorderBrush = UiTheme.Brush(0xAAFF8A3Du), Child = nb };
			return;
		}
		RouteLayer? route = SelectedRoute;
		RoutePoint? p = route?.Points.FirstOrDefault(x => x.Id == SelectedPoint);
		if (route == null || p == null)
		{
			_editor.Content = null;
			return;
		}
		bool edit = Editing;
		StackPanel box = new StackPanel { Spacing = 6.0, Width = 260 };
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		head.Children.Add(new TextBlock { Text = edit ? "EDIT POINT" : "POINT", FontWeight = FontWeight.Bold, FontSize = 13 });
		Button close = Small("✕", "Close", true, () => { SelectedPoint = null; Redraw(); });
		Grid.SetColumn(close, 1);
		head.Children.Add(close);
		box.Children.Add(head);
		TextBox name = new TextBox { Text = p.Name, IsReadOnly = !edit, MaxLength = RouteLayer.MaxNameLength, Watermark = "name" };
		name.LostFocus += (object? _, RoutedEventArgs _) =>
		{
			string n = RouteLayer.Trimmed(name.Text ?? "");
			if (n != p.Name) { p.Name = n; _vm.Save(route); }
		};
		box.Children.Add(name);
		if (edit)
		{
			ComboBox icon = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, MaxDropDownHeight = 360 };
			foreach (RouteIcon ic in RouteIcons.All)
			{
				StackPanel item = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { RouteIconControl.Create(ic, RouteIconBrush(p.Colour), new SolidColorBrush(Color.FromRgb(17, 17, 17)), 16.0), new TextBlock { Text = ic.Name } } };
				icon.Items.Add(new ComboBoxItem { Content = item, Tag = ic.Id });
			}
			icon.SelectedIndex = RouteIcons.All.ToList().FindIndex(i => i.Id == p.Icon);
			icon.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
			{
				if ((icon.SelectedItem as ComboBoxItem)?.Tag is string id && id != p.Icon) { p.Icon = id; Dispatcher.UIThread.Post(() => _vm.Save(route)); }
			};
			box.Children.Add(icon);
			WrapPanel colours = new WrapPanel();
			foreach (string c in RouteColours.Presets.Select(x => x.Hex))
			{
				Border sw = new Border { Width = 20, Height = 20, Margin = new Thickness(0, 0, 4, 4), CornerRadius = new CornerRadius(4), Background = RouteIconBrush(c), BorderThickness = new Thickness(2), BorderBrush = string.Equals(c, p.Colour, StringComparison.OrdinalIgnoreCase) ? Brushes.White : Brushes.Transparent, Cursor = new Cursor(StandardCursorType.Hand) };
				string chosen = c;
				sw.PointerPressed += (object? _, PointerPressedEventArgs _) => { p.Colour = chosen; _vm.Save(route); };
				colours.Children.Add(sw);
			}
			box.Children.Add(colours);
		}
		TextBox note = new TextBox { Text = p.Note, IsReadOnly = !edit, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MaxHeight = 90, Watermark = "note" };
		note.LostFocus += (object? _, RoutedEventArgs _) =>
		{
			string n = (note.Text ?? "").Trim();
			if (n.Length > 500) n = n[..500];
			if (n != p.Note) { p.Note = n; _vm.Save(route); }
		};
		box.Children.Add(note);
		double radius = Vec.Length(new Vec3(p.X, p.Y, p.Z));
		box.Children.Add(new TextBlock
		{
			Text = (p.HeightGuessed ? "Height is a guess (from the points around it)." : "Height from the game.") + string.Format(CultureInfo.InvariantCulture, " {0:0.000} km from the middle of the body.", radius),
			Foreground = Muted, FontSize = 11, TextWrapping = TextWrapping.Wrap
		});
		if (edit)
		{
			bool waiting = _vm.Store.Relog is { } rl && rl.Point == p.Id && rl.Layer == route.Id;
			Button relog = new Button { Content = waiting ? "Waiting… press the mark key there" : "Re-log in the game" };
			ToolTip.SetTip(relog, "Fly or drive to this point and press the mark key: the point moves to where you are, with its real height. Click again to cancel.");
			relog.Click += (object? _, RoutedEventArgs _) =>
			{
				if (waiting) { _vm.Store.ClearRelog(); Say("Re-log cancelled."); }
				else { _vm.Store.SetRelog(route.Id, p.Id); Say("Go to '" + p.Name + "' in the game and press the mark key: it will move there with its real height."); }
			};
			CheckBox shown = new CheckBox { Content = "Shown", IsChecked = p.Shown };
			shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => { p.Shown = shown.IsChecked == true; _vm.Save(route); };
			Button delete = new Button { Content = "Delete" };
			delete.Click += (object? _, RoutedEventArgs _) =>
			{
				if (!Equals(delete.Tag, "sure")) { delete.Tag = "sure"; delete.Content = "Really delete?"; return; }
				route.Remove(p.Id);
				SelectedPoint = null;
				_vm.Save(route);
				Say("Deleted.");
			};
			box.Children.Add(relog);
			box.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { shown, delete } });
		}
		_editor.Content = new Border { Background = UiTheme.Brush(0xF20A1618u), CornerRadius = new CornerRadius(6), Padding = new Thickness(12), BorderThickness = new Thickness(1), BorderBrush = UiTheme.Brush(0x5503B4C9u), Child = box };
	}

	/// <summary>The map itself: drawn directly for speed, azimuthal projection about the view's middle, north up.</summary>
	private sealed class MapCanvas : Control
	{
		private readonly RouteMapView _owner;
		private Vec3? _centre;
		private double _k = 60; // pixels per km
		private Point? _press;
		private Point _last;
		private string? _dragPoint;
		private bool _moved;

		private static readonly IBrush Ground = new SolidColorBrush(Color.FromRgb(36, 33, 29));
		private static readonly IBrush GlobeGround = new SolidColorBrush(Color.FromRgb(50, 46, 41));
		private static readonly IPen GlobeEdge = new Pen(new SolidColorBrush(Color.FromArgb(150, 3, 180, 201)), 1.5);
		private static readonly IPen EquatorPen = new Pen(new SolidColorBrush(Color.FromArgb(100, 230, 228, 222)), 1);
		private static readonly IPen GridPen = new Pen(new SolidColorBrush(Color.FromArgb(40, 230, 228, 222)), 1);
		private static readonly IBrush Label = new SolidColorBrush(Color.FromRgb(230, 228, 222));
		private static readonly IBrush Pill = new SolidColorBrush(Color.FromArgb(190, 5, 12, 13));
		private static readonly Color Grey = Color.FromRgb(170, 176, 182);
		private static readonly IBrush Orange = new SolidColorBrush(Color.FromRgb(255, 138, 61));
		private static readonly Typeface Face = new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold);

		public MapCanvas(RouteMapView owner)
		{
			_owner = owner;
			ClipToBounds = true;
			Focusable = true;
			Cursor = new Cursor(StandardCursorType.Cross);
		}

		private string? Container => _owner.SelectedRoute?.Container is { Length: > 0 } c ? c : _owner.Layers().Select(l => l.Route.Container).FirstOrDefault(c => c.Length > 0);

		private IEnumerable<RoutePoint> AllPoints() =>
			_owner.Layers().Where(l => l.Layer.Shown && l.Route.Container == Container).SelectMany(l => l.Route.Points);

		/// <summary>
		/// v2.0.5: the flat map's fixed middle. Flat is a 2D map: it's drawn about this spot, and panning slides the view
		/// over it (the map doesn't bend again round each new middle, as the globe turns). Fit and Center On set it again.
		/// </summary>
		private Vec3? _anchor;
		private Vec3 Anchor => _anchor ??= _centre!.Value;

		/// <summary>Where a spot is on the flat map, km east and north of the view's middle.</summary>
		private (double E, double N) Flat(Vec3 p)
		{
			var (e, n) = NavMapProjection.Project(Anchor, p);
			var (ce, cn) = NavMapProjection.Project(Anchor, _centre!.Value);
			return (e - ce, n - cn);
		}

		/// <summary>The spot km east and north of the view's middle on the flat map.</summary>
		private Vec3 FlatBack(double e, double n, double radius)
		{
			var (ce, cn) = NavMapProjection.Project(Anchor, _centre!.Value);
			return NavMapProjection.Unproject(Anchor, ce + e, cn + n, radius);
		}

		/// <summary>Moves the view's middle; on the flat map the map itself stays put (unless it's gone far from its middle).</summary>
		private void SetCentre(Vec3 c, bool anchor)
		{
			_centre = c;
			double r = Vec.Length(c);
			if (anchor || _anchor is not Vec3 a || r <= 0 || Vec.Distance(a, c) > r * 0.5) _anchor = c;
		}

		private (double X, double Y) Px(Vec3 p)
		{
			(double e, double n) = Globe ? (0, 0) : Flat(p);
			if (Globe) (e, n, _) = GlobeProjection.Project(_centre!.Value, p);
			if (Turn != 0)
			{
				// Compass Lock: the heading points up.
				double t = Turn * Math.PI / 180, c = Math.Cos(t), si = Math.Sin(t);
				(e, n) = (e * c - n * si, e * si + n * c);
			}
			return (Bounds.Width / 2 + e * _k, Bounds.Height / 2 - n * _k);
		}

		private static bool Globe => RouteMapSettings.Current.Globe;

		/// <summary>On the side you see: always on the flat map, the near half on the globe.</summary>
		private bool InFront(Vec3 p) => !Globe || GlobeProjection.Project(_centre!.Value, p).Front;

		/// <summary>The least zoom (px per km): the globe may always be seen whole, however big the body is.</summary>
		private double LeastK => Globe && _centre is Vec3 c && Vec.Length(c) > 0 ? Math.Min(0.5, 80 / Vec.Length(c)) : 0.5;

		/// <summary>
		/// A route's line on the map, in pieces that are each wholly in front or wholly behind. On the globe it follows the
		/// ground from point to point. Empty with Lines off.
		/// </summary>
		private List<(Point A, Point B, bool Front)> LineOf(RouteLayer route)
		{
			var pieces = new List<(Point, Point, bool)>();
			if (!RouteMapSettings.Current.ShowLines) return pieces;
			List<Vec3> way = RouteTies.Waypoints(route).Select(V).ToList();
			for (int i = 1; i < way.Count; i++)
			{
				List<Vec3> run = Globe ? GlobeProjection.Arc(way[i - 1], way[i]) : new List<Vec3> { way[i - 1], way[i] };
				for (int j = 1; j < run.Count; j++)
				{
					var (ax, ay) = Px(run[j - 1]);
					var (bx, by) = Px(run[j]);
					pieces.Add((new Point(ax, ay), new Point(bx, by), InFront(run[j - 1]) && InFront(run[j])));
				}
			}
			return pieces;
		}

		/// <summary>The globe itself: its disc, and lines of latitude and longitude every 30° on the near side (the equator brighter).</summary>
		private void DrawGlobe(DrawingContext ctx)
		{
			double r = Vec.Length(_centre!.Value);
			Point middle = new Point(Bounds.Width / 2, Bounds.Height / 2);
			ctx.DrawEllipse(GlobeGround, GlobeEdge, middle, r * _k, r * _k);
			void Trace(Func<double, Vec3> at, double from, double to, IPen pen)
			{
				for (double d = from; d < to - 1e-6; d += 5)
				{
					Vec3 a = at(d), b = at(d + 5);
					if (!InFront(a) || !InFront(b)) continue;
					var (ax, ay) = Px(a);
					var (bx, by) = Px(b);
					ctx.DrawLine(pen, new Point(ax, ay), new Point(bx, by));
				}
			}
			for (int lat = -60; lat <= 60; lat += 30) Trace(lon => GlobeProjection.Place(lat, lon, r), -180, 180, lat == 0 ? EquatorPen : GridPen);
			for (int lon = -180; lon < 180; lon += 30) Trace(lat => GlobeProjection.Place(lat, lon, r), -90, 90, GridPen);
			foreach ((double lat, string name) in new[] { (90.0, "N"), (-90.0, "S") })
			{
				Vec3 pole = GlobeProjection.Place(lat, 0, r);
				if (!InFront(pole)) continue;
				var (x, y) = Px(pole);
				Text(ctx, name, x - 4, y - 8, 12, new SolidColorBrush(Color.FromRgb(255, 107, 107)));
			}
		}

		private Vec3 At(Point screen, double radius)
		{
			double e = (screen.X - Bounds.Width / 2) / _k, n = -(screen.Y - Bounds.Height / 2) / _k;
			(e, n) = Unturn(e, n);
			if (!Globe) return FlatBack(e, n, radius);
			// Off the globe: the nearest spot on its edge.
			double d = Math.Sqrt(e * e + n * n), most = radius * 0.9999;
			if (d > most) { e *= most / d; n *= most / d; }
			return GlobeProjection.Unproject(_centre!.Value, e, n, radius) ?? _centre!.Value;
		}

		/// <summary>True when the mouse is over the ground: anywhere on the flat map, inside the disc on the globe.</summary>
		private bool OnGround(Point p)
		{
			double e = (p.X - Bounds.Width / 2) / _k, n = (p.Y - Bounds.Height / 2) / _k;
			return !Globe || e * e + n * n <= Vec.Dot(_centre!.Value, _centre!.Value);
		}

		private static Vec3 V(RoutePoint p) => new Vec3(p.X, p.Y, p.Z);

		public void Fit() => Fit(redraw: true);

		/// <param name="redraw">False while drawing: asking for a redraw inside a redraw crashes Avalonia.</param>
		private void Fit(bool redraw)
		{
			var pts = AllPoints().Select(V).ToList();
			if (pts.Count == 0)
			{
				if (_owner.Vm.Latest() is { Local: { } here }) { SetCentre(here, anchor: true); _k = Globe ? GlobeK(here) : 60; }
				if (redraw) InvalidateVisual();
				return;
			}
			double sx = pts.Average(p => p.X), sy = pts.Average(p => p.Y), sz = pts.Average(p => p.Z);
			double r = pts.Average(p => Vec.Length(p));
			double l = Math.Sqrt(sx * sx + sy * sy + sz * sz);
			SetCentre(l > 0 ? new Vec3(sx / l * r, sy / l * r, sz / l * r) : pts[0], anchor: true);
			if (Globe)
			{
				// The whole globe, turned so the points face you.
				_globeFills = true;
				_k = GlobeK(_centre.Value);
				if (redraw) InvalidateVisual();
				return;
			}
			double span = 0.2;
			foreach (Vec3 p in pts)
			{
				(double e, double n) = NavMapProjection.Project(_centre.Value, p);
				span = Math.Max(span, Math.Max(Math.Abs(e), Math.Abs(n)));
			}
			double size = Math.Max(200, Math.Min(Bounds.Width, Bounds.Height));
			_k = Math.Clamp(size * 0.45 / span, 0.5, 20000);
			if (redraw) InvalidateVisual();
		}

		/// <summary>The globe fills the view (and keeps filling it as the window is sized) until you zoom.</summary>
		private bool _globeFills = true;

		private double GlobeK(Vec3 centre) => Math.Max(200, Math.Min(Bounds.Width, Bounds.Height)) * 0.45 / Math.Max(1, Vec.Length(centre));

		public void CentreOnMe(bool quiet = false)
		{
			if (_owner.Vm.Latest() is { Local: { } here } s && (Container == null || s.ContainerClassification == Container)) { SetCentre(here, anchor: false); InvalidateVisual(); }
			else if (!quiet) _owner.Say("No position on this route's moon or planet right now.", bad: true);
		}

		/// <summary>v2.1 Compass Lock: the map turned so this bearing points up (0 = north up).</summary>
		public double Turn { get; set; }

		/// <summary>v2.1 Select: the box being dragged, on screen.</summary>
		internal (Point A, Point B)? Box { get; set; }
		private Point? _boxStart;
		private byte[]? _dragBefore;

		/// <summary>Zoom by a step (the toolbar's Zoom, + and -), about the middle.</summary>
		public void ZoomBy(double factor)
		{
			_k = Math.Clamp(_k * factor, LeastK, 20000);
			_globeFills = false;
			InvalidateVisual();
		}

		/// <summary>Screen offsets (east, north on the map) turned back from Compass Lock's turn.</summary>
		private (double E, double N) Unturn(double e, double n)
		{
			if (Turn == 0) return (e, n);
			double t = Turn * Math.PI / 180, c = Math.Cos(t), s = Math.Sin(t);
			return (e * c + n * s, -e * s + n * c);
		}

		public void CentreOn(RoutePoint p)
		{
			SetCentre(V(p), anchor: false);
			InvalidateVisual();
		}

		public override void Render(DrawingContext ctx)
		{
			double w = Bounds.Width, h = Bounds.Height;
			ctx.FillRectangle(Ground, new Rect(0, 0, w, h));
			if (_centre == null) Fit(redraw: false);
			if (_centre == null)
			{
				Text(ctx, "No points yet. Add a layer (a route with points), or mark a first point in the game.", 16, h / 2 - 8, 13, Label);
				return;
			}
			if (Globe && _globeFills) _k = GlobeK(_centre.Value);
			if (Globe) DrawGlobe(ctx);
			// Grid: a "nice" step of about 120 px.
			double stepKm = Nice(120 / _k);
			double half = Math.Max(w, h) / 2 / _k;
			// v2.0.5: on the flat map the grid is the map's, so it slides with it when you pan.
			var (gce, gcn) = !Globe && Turn == 0 ? NavMapProjection.Project(Anchor, _centre.Value) : (0.0, 0.0);
			double ge = gce - Math.Floor(gce / stepKm) * stepKm, gn = gcn - Math.Floor(gcn / stepKm) * stepKm;
			for (double d = 0; !Globe && d <= half + 2 * stepKm; d += stepKm)
			{
				foreach (double s in d == 0 ? new[] { 0.0 } : new[] { d, -d })
				{
					double x = w / 2 + (s - ge) * _k, y = h / 2 - (s - gn) * _k;
					ctx.DrawLine(GridPen, new Point(x, 0), new Point(x, h));
					ctx.DrawLine(GridPen, new Point(0, y), new Point(w, y));
				}
			}
			string container = Container ?? "";
			RouteLayer? selected = _owner.SelectedRoute;
			// Bottom layers first; the selected layer last (on top) in colour.
			var layers = _owner.Layers().Where(l => l.Layer.Shown && l.Route.Container == container).ToList();
			layers.Reverse();
			Guid? glow = _owner.Editing ? _owner.EditingRoute?.Id : _owner.Highlight;
			foreach (var (layer, route, _) in layers.Where(l => l.Route.Id != selected?.Id).Concat(layers.Where(l => l.Route.Id == selected?.Id)))
			{
				// Each layer coloured (its points' own colours) or ghosted (grey, dashed); the selected one larger.
				bool focus = route.Id == selected?.Id;
				bool sel = !layer.Ghosted;
				using (ctx.PushOpacity(layer.Opacity))
				{
					var line = LineOf(route);
					if (glow == route.Id)
					{
						// Highlighted (clicked, or being edited): the whole string stands out.
						IPen halo = new Pen(new SolidColorBrush(Color.FromArgb(150, 3, 180, 201)), 9, null, PenLineCap.Round, PenLineJoin.Round);
						foreach (var (from, to, front) in line) if (front) ctx.DrawLine(halo, from, to);
					}
					IPen pen = new Pen(new SolidColorBrush(sel ? Color.FromRgb(230, 228, 222) : Grey), focus || glow == route.Id ? 3 : 2, sel ? null : new DashStyle(new double[] { 3, 2 }, 0), PenLineCap.Round, PenLineJoin.Round);
					foreach (var (from, to, front) in line) if (front) ctx.DrawLine(pen, from, to);
					using (ctx.PushOpacity(0.25))
						foreach (var (from, to, front) in line) if (!front) ctx.DrawLine(pen, from, to);
					foreach (RoutePoint p in route.Points.Where(p => p.Shown))
					{
						var (x, y) = Px(V(p));
						if (x < -30 || y < -30 || x > w + 30 || y > h + 30) continue;
						bool front = InFront(V(p));
						using var faint = ctx.PushOpacity(front ? 1.0 : 0.25);
						double size = focus ? 20 : sel ? 17 : 14;
						// With the lines off, a highlighted route's points are ringed instead.
						if (glow == route.Id && !RouteMapSettings.Current.ShowLines)
							ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(150, 3, 180, 201)), 3), new Point(x, y), size / 2 + 3, size / 2 + 3);
						if (focus && p.Id == _owner.SelectedPoint)
							ctx.DrawEllipse(null, new Pen(Orange, 2.5), new Point(x, y), size / 2 + 6, size / 2 + 6);
						else if (focus && _owner.IsPicked(p.Id))
							ctx.DrawEllipse(new SolidColorBrush(Color.FromArgb(50, 255, 138, 61)), new Pen(Orange, 2), new Point(x, y), size / 2 + 5, size / 2 + 5);
						Color colour = sel ? ToColor(p.Colour) : Grey;
						using (ctx.PushTransform(Matrix.CreateScale(size / 16, size / 16) * Matrix.CreateTranslation(x - size / 2, y - size / 2)))
						using (ctx.PushOpacity(sel && p.HeightGuessed ? 0.55 : 1.0))
							RallyCardCanvas.DrawMarker(ctx, RouteIcons.Find(p.Icon), colour);
						if (sel && p.HeightGuessed)
							ctx.DrawEllipse(null, new Pen(Label, 1, new DashStyle(new double[] { 2, 2 }, 0)), new Point(x, y), size / 2 + 3, size / 2 + 3);
						// Names beside the icons: the selected layer's always (Names on), other layers' in grey once zoomed in.
						bool named = p.Name.Length > 0 && front && ((focus && p.Id == _owner.SelectedPoint) || (RouteMapSettings.Current.ShowNames && (sel || focus || Globe || _k > 40)));
						if (named)
						{
							FormattedText t = new FormattedText(p.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Face, sel ? 11 : 10, sel ? Label : new SolidColorBrush(Grey));
							ctx.FillRectangle(Pill, new Rect(x + size / 2 + 3, y - 9, t.Width + 8, 17), 4);
							ctx.DrawText(t, new Point(x + size / 2 + 7, y - 8));
						}
					}
				}
			}
			// v2.1: marked areas (no-go zones, staging areas) on the shown layers.
			foreach (var (layer, route, _) in layers)
				foreach (var area in route.Areas)
				{
					if (area.Outline.Count < 2) continue;
					(byte ar, byte ag, byte ab) = RouteColours.Rgb(area.Colour);
					var geo = new StreamGeometry();
					using (var g = geo.Open())
					{
						var (x0, y0) = Px(area.Outline[0]);
						g.BeginFigure(new Point(x0, y0), true);
						foreach (var c in area.Outline.Skip(1)) { var (cx, cy) = Px(c); g.LineTo(new Point(cx, cy)); }
						g.EndFigure(area.Kind != "arc");
					}
					using (ctx.PushOpacity(layer.Opacity))
						ctx.DrawGeometry(new SolidColorBrush(Color.FromArgb(45, ar, ag, ab)), new Pen(new SolidColorBrush(Color.FromRgb(ar, ag, ab)), 2, new DashStyle(new double[] { 4, 3 }, 0)), geo);
					if (area.Name.Length > 0) { var (lx, ly) = Px(area.Outline[0]); Text(ctx, area.Name, lx + 4, ly - 16, 10.5, Label); }
				}
			// v2.1: a tool's clicks (Measure's path, Line's first end), and the Select box.
			if (_owner.ToolPoints.Count > 0)
			{
				IPen toolPen = new Pen(new SolidColorBrush(Color.FromRgb(255, 212, 95)), 2, new DashStyle(new double[] { 3, 2 }, 0));
				for (int i = 0; i < _owner.ToolPoints.Count; i++)
				{
					var (tx, ty) = Px(_owner.ToolPoints[i]);
					ctx.DrawEllipse(new SolidColorBrush(Color.FromRgb(255, 212, 95)), null, new Point(tx, ty), 4, 4);
					if (i > 0)
					{
						// Drawn over the curve of the body, as it's measured.
						var curve = MapTools.Curve(_owner.ToolPoints[i - 1], _owner.ToolPoints[i], MapTools.RadiusOf(_owner.ToolPoints) ?? Vec.Length(_owner.ToolPoints[i]));
						for (int k = 1; k < curve.Count; k++)
						{
							var (ax, ay) = Px(curve[k - 1]);
							var (bx, by) = Px(curve[k]);
							ctx.DrawLine(toolPen, new Point(ax, ay), new Point(bx, by));
						}
					}
				}
			}
			if (Box is { } box) ctx.DrawRectangle(new SolidColorBrush(Color.FromArgb(40, 61, 201, 214)), new Pen(new SolidColorBrush(Color.FromRgb(61, 201, 214)), 1, new DashStyle(new double[] { 3, 2 }, 0)), new Rect(box.A, box.B));
			// A point dropped with + Point, waiting for Confirm.
			if (_owner.PendingPoint is Vec3 pend)
			{
				var (px, py) = Px(pend);
				ctx.DrawEllipse(new SolidColorBrush(Color.FromArgb(90, 255, 138, 61)), new Pen(Orange, 2.5, new DashStyle(new double[] { 2, 2 }, 0)), new Point(px, py), 11, 11);
				Text(ctx, "NEW", px + 14, py - 8, 11, Orange);
			}
			// You, when on this body.
			if (_owner.Vm.Latest() is { Local: { } here } meNow && meNow.ContainerClassification == container)
			{
				var (x, y) = Px(here);
				using var faint = ctx.PushOpacity(InFront(here) ? 1.0 : 0.3);
				ctx.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 2), new Point(x, y), 7, 7);
			}
			// North arrow and the scale.
			if (!Globe && Turn == 0) Text(ctx, "N ↑", w - 40, 10, 13, new SolidColorBrush(Color.FromRgb(255, 107, 107)));
			else if (!Globe)
			{
				// Compass Lock: where north is now.
				double t = -Turn * Math.PI / 180;
				Point mid = new Point(w - 30, 30), tip = new Point(mid.X + 14 * Math.Sin(t), mid.Y - 14 * Math.Cos(t));
				ctx.DrawLine(new Pen(new SolidColorBrush(Color.FromRgb(255, 107, 107)), 3), mid, tip);
				Text(ctx, "N", tip.X - 4, tip.Y - 16, 12, new SolidColorBrush(Color.FromRgb(255, 107, 107)));
			}
			ctx.FillRectangle(Label, new Rect(16, h - 22, stepKm * _k, 3));
			Text(ctx, RouteFormat.ShortDistance(stepKm), 16, h - 40, 11, Label);
			if (_owner.Editing) Text(ctx, "EDITING · " + (selected?.Name ?? "") + (_owner.AddArmed ? " · click to place a point" : ""), 16, 10, 12, Orange);
		}

		private static double Nice(double km)
		{
			double p = Math.Pow(10, Math.Floor(Math.Log10(Math.Max(km, 1e-6))));
			foreach (double m in new[] { 1, 2, 5, 10 }) if (m * p >= km) return m * p;
			return 10 * p;
		}

		private static Color ToColor(string colour)
		{
			(byte r, byte g, byte b) = RouteColours.Rgb(colour);
			return Color.FromRgb(r, g, b);
		}

		private static void Text(DrawingContext ctx, string s, double x, double y, double size, IBrush brush)
		{
			FormattedText t = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Face, size, brush);
			ctx.DrawText(t, new Point(x, y));
		}

		/// <summary>
		/// Not editing: the shown layer under the mouse - one of its points (within 12 px) or its line (within 8 px) - and
		/// the point, if it was one.
		/// </summary>
		private (Guid Route, string? Point)? HitAny(Point at)
		{
			if (_centre == null) return null;
			string container = Container ?? "";
			var layers = _owner.Layers().Where(l => l.Layer.Shown && l.Route.Container == container).ToList();
			foreach (var (_, route, _) in layers)
				foreach (RoutePoint p in route.Points.Where(p => p.Shown && InFront(V(p))))
				{
					var (x, y) = Px(V(p));
					if (Math.Abs(x - at.X) < 12 && Math.Abs(y - at.Y) < 12) return (route.Id, p.Id);
				}
			foreach (var (_, route, _) in layers)
			{
				foreach (var (from, to, front) in LineOf(route))
					if (front && SegmentDistance(at, from, to) < 8) return (route.Id, null);
			}
			return null;
		}

		private static double SegmentDistance(Point p, Point a, Point b)
		{
			double dx = b.X - a.X, dy = b.Y - a.Y, l2 = dx * dx + dy * dy;
			double t = l2 <= 0 ? 0 : Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / l2, 0, 1);
			double cx = a.X + t * dx - p.X, cy = a.Y + t * dy - p.Y;
			return Math.Sqrt(cx * cx + cy * cy);
		}

		/// <summary>The edited route's point under the mouse (within 12 px), if any.</summary>
		private string? Hit(Point at)
		{
			if (_centre == null || !_owner.Editing || _owner.SelectedRoute is not { } route) return null;
			string? best = null;
			double bestD = 12;
			foreach (RoutePoint p in route.Points.Where(p => p.Shown && InFront(V(p))))
			{
				var (x, y) = Px(V(p));
				double d = Math.Sqrt((x - at.X) * (x - at.X) + (y - at.Y) * (y - at.Y));
				if (d < bestD) { bestD = d; best = p.Id; }
			}
			return best;
		}

		protected override void OnPointerPressed(PointerPressedEventArgs e)
		{
			base.OnPointerPressed(e);
			Focus();
			Point p = e.GetPosition(this);
			_press = p;
			_last = p;
			_moved = false;
			bool left = e.GetCurrentPoint(this).Properties.IsLeftButtonPressed;
			_dragPoint = left && _owner.Editing && _owner.Tool != "pan" ? Hit(p) : null;
			// v2.1 Select: a drag from an empty spot draws a box (instead of panning).
			_boxStart = left && _owner.Editing && _owner.Tool == "select" && _dragPoint == null ? p : null;
			_dragBefore = _dragPoint != null && _owner.SelectedRoute is { } dragRoute ? RouteFile.Write(dragRoute) : null;
			e.Pointer.Capture(this);
		}

		protected override void OnPointerMoved(PointerEventArgs e)
		{
			base.OnPointerMoved(e);
			if (_press is not { } press || _centre == null) return;
			Point p = e.GetPosition(this);
			if (!_moved && Math.Abs(p.X - press.X) + Math.Abs(p.Y - press.Y) < 4) return;
			_moved = true;
			if (_boxStart is { } bs)
			{
				Box = (new Point(Math.Min(bs.X, p.X), Math.Min(bs.Y, p.Y)), new Point(Math.Max(bs.X, p.X), Math.Max(bs.Y, p.Y)));
				InvalidateVisual();
				return;
			}
			if (_dragPoint != null && _owner.SelectedRoute is { } route && route.Points.FirstOrDefault(x => x.Id == _dragPoint) is { Locked: false } pt)
			{
				// Move the point on the map (locked marks stay put), keeping its height (now a guess, as the ground there may differ).
				Vec3 moved = At(p, Vec.Length(V(pt)));
				pt.X = moved.X; pt.Y = moved.Y; pt.Z = moved.Z;
				pt.HeightGuessed = true;
			}
			else
			{
				double r = Vec.Length(_centre.Value);
				var (de, dn) = Unturn(-(p.X - _last.X) / _k, (p.Y - _last.Y) / _k);
				// Globe: drag turns it. Flat: drag slides the map, which doesn't change shape.
				if (Globe) { _centre = NavMapProjection.Unproject(_centre.Value, de, dn, r); _anchor = null; }
				else SetCentre(FlatBack(de, dn, r), anchor: false);
			}
			_last = p;
			InvalidateVisual();
		}

		protected override void OnPointerReleased(PointerReleasedEventArgs e)
		{
			base.OnPointerReleased(e);
			Point p = e.GetPosition(this);
			bool wasPress = _press != null;
			_press = null;
			e.Pointer.Capture(null);
			if (!wasPress || _centre == null) return;
			bool shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
			if (_boxStart != null)
			{
				_boxStart = null;
				if (Box is { } done && _owner.SelectedRoute is { } boxed)
				{
					var rect = new Rect(done.A, done.B);
					_owner.PickMany(boxed.Points.Where(x => x.Shown && InFront(V(x)) && rect.Contains(new Point(Px(V(x)).X, Px(V(x)).Y))).Select(x => x.Id), shift);
				}
				Box = null;
				InvalidateVisual();
				if (_moved) return;
			}
			if (_dragPoint != null && _moved && _owner.SelectedRoute is { } dragged)
			{
				_owner.SelectedPoint = _dragPoint;
				if (_dragBefore != null) _owner.Ed?.Remember(_dragBefore);
				_dragBefore = null;
				_owner.Vm.Save(dragged);
				_owner.Say("Moved. Its height is now a guess until you re-log it in the game.");
				_dragPoint = null;
				return;
			}
			_dragPoint = null;
			// Right-click a point: the edits you'd expect, in a menu (v1.4.2).
			if (!_moved && e.InitialPressMouseButton == MouseButton.Right && HitAny(p) is { Point: string pid } onPoint
				&& _owner.Vm.Store.Find(onPoint.Route) is { } menuRoute && menuRoute.Points.Find(x => x.Id == pid) is { } menuPoint)
			{
				bool canChange = _owner.Editing && _owner.SelectedRoute?.Id == menuRoute.Id;
				ContextMenu menu = PointMenu.For(this, _owner.Vm, menuRoute, menuPoint, canChange,
					edit: () => { _owner.ShowRoute(menuRoute.Id, pid); _owner.SelectedPoint = pid; _owner.Redraw(); },
					startEditing: () => _owner.EditRoute(menuRoute.Id, pid),
					centre: () => { CentreOn(menuPoint); InvalidateVisual(); },
					say: text => _owner.Say(text));
				menu.PlacementTarget = this;
				menu.Placement = Avalonia.Controls.PlacementMode.Pointer;
				menu.Open(this);
				return;
			}
			if (_moved || e.InitialPressMouseButton != MouseButton.Left) return;
			// v2.1: a tool waiting for a click on the map (Measure works without editing).
			if (_owner.Tool is "measure" or "line" or "arc" or "circle" or "square" or "rectangle" or "pasteat" && OnGround(p) && (_owner.Tool == "measure" || _owner.Editing))
			{
				Vec3 flatTool = At(p, Vec.Length(_centre.Value));
				double toolRadius = NavMapProjection.GuessRadius(flatTool, AllPoints().Select(V)) ?? Vec.Length(_centre.Value);
				_owner.ToolClick(At(p, toolRadius));
				return;
			}
			if (!_owner.Editing)
			{
				// Viewing: clicking a route highlights it end to end (and selects its layer); a point shows its details.
				if (HitAny(p) is { } any)
				{
					_owner.ShowRoute(any.Route, any.Point);
					return;
				}
				_owner.ShowRoute(null, null);
				return;
			}
			if (Hit(p) is { } hit)
			{
				// v2.1: click selects, Shift-click adds (or takes it out of) the selection.
				_owner.Pick(hit, shift);
				return;
			}
			// Editing: a click only adds a point with + Point armed, and then it waits to be confirmed.
			if (_owner.AddArmed && OnGround(p))
			{
				Vec3 flat = At(p, Vec.Length(_centre.Value));
				double radius = NavMapProjection.GuessRadius(flat, AllPoints().Select(V)) ?? Vec.Length(_centre.Value);
				_owner.Propose(At(p, radius));
				return;
			}
			if (_owner.SelectedPoint != null || _owner.Ed?.HasSelection == true) { _owner.SelectedPoint = null; _owner.Ed?.Deselect(); _owner.Redraw(); }
		}

		protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
		{
			base.OnPointerWheelChanged(e);
			if (_centre == null) return;
			Point p = e.GetPosition(this);
			double factor = e.Delta.Y > 0 ? 1.25 : 0.8;
			double newK = Math.Clamp(_k * factor, LeastK, 20000);
			if (Globe)
			{
				// The globe grows and shrinks about its middle; drag turns it.
				_k = newK;
				_globeFills = false;
				e.Handled = true;
				InvalidateVisual();
				return;
			}
			// Keep the spot under the mouse where it is.
			double ex = (p.X - Bounds.Width / 2) / _k, ny = -(p.Y - Bounds.Height / 2) / _k;
			double ex2 = (p.X - Bounds.Width / 2) / newK, ny2 = -(p.Y - Bounds.Height / 2) / newK;
			var (we, wn) = Unturn(ex - ex2, ny - ny2);
			SetCentre(FlatBack(we, wn, Vec.Length(_centre.Value)), anchor: false);
			_k = newK;
			e.Handled = true;
			InvalidateVisual();
		}
	}
}
