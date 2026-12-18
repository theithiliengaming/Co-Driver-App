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
		RadioButton follow = new RadioButton { GroupName = "routeoverlay", Content = "Follow the route open in the Routes editor" };
		ToolTip.SetTip(follow, "The route on the game is whichever route you open in Routes - handy while building one");
		RadioButton pickOne = new RadioButton { GroupName = "routeoverlay", Content = "A route from My Routes:" };
		RadioButton none = new RadioButton { GroupName = "routeoverlay", Content = "No route on the game" };
		ComboBox pick = new ComboBox { MinWidth = 300.0, MaxDropDownHeight = 420, PlaceholderText = "pick a route" };
		TextBlock now = new TextBlock { FontSize = 12.5, TextWrapping = TextWrapping.Wrap };
		TextBlock said = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
		bool filling = false;

		void Fill()
		{
			filling = true;
			try
			{
				var all = store.All;
				pick.Items.Clear();
				foreach (RouteLayer r in all) pick.Items.Add(new ComboBoxItem { Content = $"{r.Name}  ·  {r.Points.Count} points", Tag = r.Id });
				Guid? active = store.ActiveId;
				pick.SelectedItem = pick.Items.OfType<ComboBoxItem>().FirstOrDefault(i => Equals(i.Tag, active));
				bool follows = RoutesView.FollowsEditor;
				follow.IsChecked = follows;
				pickOne.IsChecked = !follows && active != null;
				none.IsChecked = !follows && active == null;
				pick.IsEnabled = !follows;
				RouteLayer? on = active is Guid g ? store.Find(g) : null;
				now.Text = on == null ? "Nothing on the game." : "On the game now: " + on.Name + (follows ? " (open in the editor)" : "");
				now.Foreground = on == null ? Warn : Muted;
			}
			finally { filling = false; }
		}

		follow.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (filling || follow.IsChecked != true) return;
			RoutesView.FollowsEditor = true;
			if ((RoutesView.EditorRoute ?? store.ActiveId ?? store.All.FirstOrDefault()?.Id) is Guid g) store.SetActive(g);
			Fill();
		};
		pickOne.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (filling || pickOne.IsChecked != true) return;
			RoutesView.PutOnGame(store, (pick.SelectedItem as ComboBoxItem)?.Tag as Guid? ?? store.ActiveId);
			Fill();
		};
		none.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (filling || none.IsChecked != true) return;
			RoutesView.PutOnGame(store, null);
			Fill();
		};
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (filling || (pick.SelectedItem as ComboBoxItem)?.Tag is not Guid id) return;
			RoutesView.PutOnGame(store, id);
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
		compare.MinWidth = 300.0;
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
				new TextBlock { Text = "ROUTE OVERLAY", Classes = { "section" } },
				new TextBlock { Text = "The route on the game: its markers over the game, the route bar and the Nav Map. Routes come from My Routes (Routes page), where they're made, imported and exported; edits there show here, and Refresh on game puts the latest straight on the game.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				follow,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { pickOne, pick } },
				none,
				now,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { refresh, restart, routes } },
				said,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = "Compare with", VerticalAlignment = VerticalAlignment.Center, Width = 100.0 }, compare } },
				new TextBlock { Text = "Marker brightness: bright points stand out; the rest of the route is drawn fainter.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				RouteSettingsPanels.Brightness(store),
				shortLabels,
				new TextBlock { Text = "A point's note shows in large type in the route bar's Notes panel from 1.5 km out. The route bar's panels, its keys and where it sits are under ROUTES below.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap }
			}
		};
		Fill();
		Action changed = () => Dispatcher.UIThread.Post(() => { if (!pick.IsDropDownOpen) Fill(); });
		panel.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { store.Changed += changed; RoutesView.FollowChanged += changed; };
		panel.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { store.Changed -= changed; RoutesView.FollowChanged -= changed; };
		return panel;
	}
}
