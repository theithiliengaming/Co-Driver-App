using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Panels / HUD ▸ ROUTE OVERLAY: which route is on the game (the overlay markers, route bar and Nav Map) - the one open
/// in the Routes editor, one from My Routes, or none - plus Refresh on game, Restart from 1, Compare with, marker
/// brightness and short labels. Routes come from My Routes (Routes page), the one place they're imported and exported.
/// </summary>
public static class RouteOverlayPanel
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);

	public static Control Build(ShellViewModel shell)
	{
		RouteStore store = shell.Routes;
		ComboBox source = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, MaxWidth = 420.0 };
		source.Items.Add(new ComboBoxItem { Content = "Route Map - navigate by the layer ticked NAV", Tag = NavSources.RouteMap });
		source.Items.Add(new ComboBoxItem { Content = "My Routes - pick a route", Tag = NavSources.MyRoutes });
		ToolTip.SetTip(source, "Route Map: the Route Map's layer ticked NAV is your route, and its other shown layers are reference marks. My Routes: one route you pick.");
		ComboBox pick = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, MaxWidth = 420.0, MaxDropDownHeight = 420, PlaceholderText = "pick a route" };
		TextBlock now = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
		TextBlock said = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
		Button openMap = new Button { Content = "Open the Route Map" };
		openMap.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("maps", "routemap");
		Grid listBox = LabelRow("Route", pick);
		StackPanel mapBox = new StackPanel { Spacing = 6.0, Children = { new TextBlock { Text = "Tick NAV on a Route Map layer to navigate by it. The other shown layers are reference marks on the Nav Map, the markers and the heading tape, looking as they do on the Route Map (colored or ghosted, at their opacity).", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap }, openMap } };
		Grid compareRow = new Grid();
		bool filling = false;

		void Fill()
		{
			filling = true;
			try
			{
				RouteMapSettings rm = RouteMapSettings.Current;
				source.SelectedIndex = rm.FromRouteMap ? 0 : 1;
				pick.Items.Clear();
				pick.Items.Add(new ComboBoxItem { Content = "No route on the game", Tag = null });
				foreach (RouteLayer r in store.All) pick.Items.Add(new ComboBoxItem { Content = $"{r.Name}  ·  {Uplink.Navigation.RouteBodies.Where(r)}{r.Points.Count} points", Tag = r.Id });
				Guid? active = store.ActiveId;
				pick.SelectedItem = pick.Items.OfType<ComboBoxItem>().FirstOrDefault(i => Equals(i.Tag, active)) ?? pick.Items[0];
				listBox.IsVisible = !rm.FromRouteMap;
				compareRow.IsVisible = !rm.FromRouteMap;
				mapBox.IsVisible = rm.FromRouteMap;
				RouteLayer? on = active is Guid g ? store.Find(g) : null;
				now.Text = on == null
					? (rm.FromRouteMap ? "Nothing on the game - no Route Map layer is ticked NAV." : "Nothing on the game.")
					: "On the game now: " + on.Name + (rm.FromRouteMap ? " (the Route Map layer ticked NAV)" : "") + (store.OverlayHidden ? " - hidden (Ctrl+Shift+F8)" : "");
				now.Foreground = on == null || store.OverlayHidden ? Warn : Muted;
			}
			finally { filling = false; }
		}

		source.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (filling || (source.SelectedItem as ComboBoxItem)?.Tag is not string src) return;
			RouteMapSettings rm = RouteMapSettings.Current;
			// Switching to the Route Map with nothing ticked NAV: the route on the game now, if it's a layer.
			Guid? nav = rm.NavRoute ?? (store.ActiveId is Guid a && rm.Layers.Any(l => l.RouteId == a) ? a : null);
			RouteMapSettings.Set(rm with { NavSource = src, NavRoute = nav });
			Fill();
		};
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (filling || pick.SelectedItem is not ComboBoxItem item) return;
			RoutesView.PutOnGame(store, item.Tag as Guid?);
			Fill();
		};

		Button refresh = new Button { Content = "↻ Refresh on game" };
		refresh.Classes.Add("accent");
		ToolTip.SetTip(refresh, "Shows your latest route edits (names, notes, icons, order) on the game now: markers, route bar and Nav Map");
		refresh.Click += (object? _, RoutedEventArgs _) =>
		{
			RoutesView.FlushEdits?.Invoke();
			store.RebuildActive();
			OverlayPanels.Refresh("routebar");
			OverlayPanels.Refresh("navmap");
			said.Text = store.Active is { } a ? $"The markers, route bar and Nav Map now show '{a.Name}' as it is." : "Refreshed - there's no route on the game.";
		};
		Button restart = new Button { Content = "Restart from point 1" };
		ToolTip.SetTip(restart, "The NEXT point follows you along the route; this starts it again at the first point (driving through point 1 does the same)");
		restart.Click += (object? _, RoutedEventArgs _) => { shell.Nav.ResetRouteProgress(); said.Text = "Following the route from point 1 again."; };

		ComboBox compare = RouteSettingsPanels.CompareCombo(store, () => RouteMapSettings.Current.OverlayCompare, v => RouteMapSettings.Set(RouteMapSettings.Current with { OverlayCompare = v }));
		compare.HorizontalAlignment = HorizontalAlignment.Stretch;
		compare.MaxWidth = 420.0;
		compareRow.Children.Add(LabelRow("Compare with", compare));
		ToolTip.SetTip(compare, "Show another route's points on the game too (plain markers with names), to see how two routes overlap");

		CheckBox shortLabels = new CheckBox { Content = "Short marker labels", IsChecked = store.ShortLabels };
		ToolTip.SetTip(shortLabels, "On: each marker shows only its name and distance above the icon, and the route bar's Notes panel shows its heading and note. Off: name and details beside each marker.");
		shortLabels.IsCheckedChanged += (object? _, RoutedEventArgs _) => store.SetShortLabels(shortLabels.IsChecked == true);

		Button routes = new Button { Content = "My Routes (import, export, edit)" };
		routes.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("routes");

		StackPanel panel = new StackPanel
		{
			Spacing = 8,
			Children =
			{
				new TextBlock { Text = "Route Overlay", Classes = { "section" } },
				new TextBlock { Text = "The route on the game - its markers, the route bar, the Nav Map and the heading tape - comes from the Route Map (the layer ticked NAV, with the other layers as reference marks) or from My Routes. Edits show straight away; Refresh on game remakes the panels with the latest.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				LabelRow("Navigate from", source),
				listBox,
				mapBox,
				now,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { refresh, restart, routes } },
				said,
				compareRow,
				new TextBlock { Text = "Marker brightness: bright points stand out; the rest of the route is drawn fainter.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				RouteSettingsPanels.Brightness(store),
				shortLabels,
				new TextBlock { Text = "A point's note shows in large type in the route bar's Notes panel from 1.5 km out. The route bar's panels, its keys and where it sits are under ROUTES below.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap }
			}
		};
		Fill();
		Action changed = () => Dispatcher.UIThread.Post(() => { if (!pick.IsDropDownOpen) Fill(); });
		panel.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { store.Changed += changed; RouteMapSettings.Changed += changed; };
		panel.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { store.Changed -= changed; RouteMapSettings.Changed -= changed; };
		return panel;
	}

	/// <summary>A label in a fixed column and a control that fills the rest (and shrinks on a narrow panel).</summary>
	private static Grid LabelRow(string label, Control control)
	{
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("108,*") };
		row.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 8, 0) });
		control.HorizontalAlignment = HorizontalAlignment.Stretch;
		Grid.SetColumn(control, 1);
		row.Children.Add(control);
		return row;
	}
}
