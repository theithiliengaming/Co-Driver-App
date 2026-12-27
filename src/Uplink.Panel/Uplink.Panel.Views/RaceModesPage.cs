using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Race: one tab per mode - Navigate, Practice, Lobby, Race. The tabs only change what you see; "Race this mode" makes a tab's
/// mode the one Co-Driver runs in (what it connects to, what the start key does), and that tab then carries the start button.
/// </summary>
public static class RaceModesPage
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);

	public static PageTabs Build(ShellViewModel shell, IEventDeskSource desk)
	{
		PageTabs strip = new PageTabs();
		// v1.5.4: one or two left-aligned columns, so a full-screen window doesn't centre a single strip.
		strip.Add("navigate", "Navigate", () => Scroll(Header(shell, PanelMode.Nav), new[] { MapAndRoute(shell, finish: false) }, new[] { OnTheGame(shell), Readout(shell) }));
		// Co-Pilot: flight course practice first; Co-Driver: the ground route first, flight courses at the bottom.
		// The card order is the look's (AppLook.PracticeCards): Co-Pilot puts flight practice first.
		strip.Add("practice", "Practice", () =>
		{
			// The look's order, the first half in the left column and the rest in the right.
			Control[] cards = AppLook.InOrder(AppLook.Current.PracticeCards, new (string, Control)[]
			{
				("flight", new FlightPracticeCard(shell)),
				("route", MapAndRoute(shell, finish: true)),
				("ghost", new GhostCard(shell)),
				("control", new ControlView { DataContext = shell.Control, Flush = true })
			}).ToArray();
			int half = (cards.Length + 1) / 2;
			return Scroll(Header(shell, PanelMode.Race), cards.Take(half).ToArray(), cards.Skip(half).ToArray());
		});
		strip.Add("lobby", "Lobby", () => Scroll(Header(shell, PanelMode.Lobby), new Control[] { new PartyRaceCard(shell), new ControlView { DataContext = shell.Control, Flush = true } }, new[] { MapAndRoute(shell, finish: false) }));
		strip.Add("event", "Race", () => RaceTab(shell, desk));
		// v2.1: the Interstellar Community Leaderboard - tracks to race solo whenever you like, timed by the server.
		strip.Add("community", "Community Tracks", () => new CommunityTracksView(shell, desk));
		// v1.5: no Industry tab - Race takes every kind of event key (an Industry key opens the Industry join card there).
		return strip;
	}

	/// <summary>The tab of the mode Co-Driver runs in now (Race opens on it).</summary>
	public static string TabOf(PanelMode mode) => mode switch
	{
		PanelMode.Nav => "navigate",
		PanelMode.Race => "practice",
		PanelMode.Lobby => "lobby",
		_ => "event"
	};

	private static Control RaceTab(ShellViewModel shell, IEventDeskSource desk)
	{
		Grid g = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
		Control head = Header(shell, PanelMode.Remote);
		head.Margin = new Thickness(12.0, 12.0, 12.0, 4.0);
		g.Children.Add(head);
		Control events = new EventDeskView(desk, racerOnly: true);
		Grid.SetRow(events, 1);
		g.Children.Add(events);
		return g;
	}

	private static Control Scroll(Control head, Control[] left, Control[] right)
	{
		Control cols = Ui.Columns(new[] { head }, left, right);
		cols.Margin = new Thickness(12.0, 12.0, 12.0, 16.0);
		return new ScrollViewer { Content = cols, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
	}

	// ───────────────────────── the mode card: Race this mode, or the start button

	private static Control Header(ShellViewModel shell, PanelMode mode)
	{
		Border card = RouteBarLook.Panel(Orange);
		TextBlock title = new TextBlock { Text = PanelModes.Name(mode).ToUpperInvariant(), Classes = { "section" } };
		TextBlock about = new TextBlock { Text = PanelModes.Description(mode), TextWrapping = TextWrapping.Wrap, Foreground = Muted, FontSize = 12.0 };
		TextBlock state = new TextBlock { FontSize = 12.0, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap };
		TextBlock refusal = new TextBlock { FontSize = 12.0, Foreground = Orange, TextWrapping = TextWrapping.Wrap, IsVisible = false };

		Button useIt = Ui.Big(new Button { Content = "Race this mode" });
		useIt.Classes.Add("accent");
		useIt.Click += (object? _, RoutedEventArgs _) =>
		{
			string? why = shell.Settings.ModeLock();
			if (why != null) { refusal.Text = why; refusal.IsVisible = true; return; }
			refusal.IsVisible = false;
			ModeChoice? choice = shell.Settings.Modes.FirstOrDefault(c => c.Mode == mode);
			if (choice == null) { refusal.Text = "This mode isn't offered on this Uplink."; refusal.IsVisible = true; return; }
			shell.Settings.SelectedMode = choice;
		};

		TextBlock bigText = new TextBlock { FontSize = 15.5, FontWeight = FontWeight.Bold };
		TextBlock bigDetail = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Opacity = 0.85 };
		Button big = new Button { MinWidth = 220.0, Padding = new Thickness(16.0, 8.0), HorizontalContentAlignment = HorizontalAlignment.Left, Content = new StackPanel { Spacing = 4.0, Children = { bigText, bigDetail } } };
		big.Click += (object? _, RoutedEventArgs _) => shell.PressBigButtonCommand.Execute(null);

		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		StackPanel left = new StackPanel { Spacing = 4.0, Children = { title, about, state, refusal } };
		row.Children.Add(left);
		StackPanel right = new StackPanel { Spacing = 6.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16.0, 0.0, 0.0, 0.0), Children = { useIt, big } };
		Grid.SetColumn(right, 1);
		row.Children.Add(right);
		card.Child = row;

		void Refresh()
		{
			bool current = shell.CurrentMode == mode || (mode == PanelMode.Lobby && shell.Settings.Mode == PanelMode.Lobby);
			useIt.IsVisible = !current;
			big.IsVisible = current;
			state.Text = current ? $"✓ Uplink is racing this mode" : "Uplink is racing " + PanelModes.Name(shell.CurrentMode) + " now - this tab only shows what " + PanelModes.Name(mode) + " offers";
			state.Foreground = current ? Good : Muted;
			if (current)
			{
				bigText.Text = shell.StartText;
				bigDetail.Text = shell.StartDetail;
				big.IsEnabled = !shell.StartIsBusy;
				big.Classes.Set("stop", shell.StartIsStop);
				big.Classes.Set("accent", shell.StartIsConnect);
				big.Classes.Set("primary", !shell.StartIsStop && !shell.StartIsConnect);
			}
		}
		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromMilliseconds(250.0), DispatcherPriority.Background, (object? _, EventArgs _) => Refresh());
		card.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { tick.Start(); Refresh(); };
		card.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Stop();
		return card;
	}

	// ───────────────────────── map, finish and route

	private static Control MapAndRoute(ShellViewModel shell, bool finish)
	{
		Border card = RouteBarLook.Panel();
		StackPanel s = new StackPanel { Spacing = 12.0 };
		s.Children.Add(new TextBlock { Text = "Track & Route", Classes = { "section" } });

		ComboBox map = new ComboBox { MinWidth = 300.0, PlaceholderText = "choose a track", DataContext = shell.Settings };
		map[!ItemsControl.ItemsSourceProperty] = new Binding("NavigationMaps");
		map[!SelectingItemsControl.SelectedItemProperty] = new Binding("SelectedNavigationMap") { Mode = BindingMode.TwoWay };
		map.ItemTemplate = new FuncDataTemplate<NavigationMapChoice>((c, _) => new TextBlock { Text = c == null ? "" : c.Name + (c.Location.Length > 0 ? "  ·  " + c.Location : "") });
		s.Children.Add(Line("Track", map, "Navigation steers to its places. No Track practices anywhere - a flight course needs none, it times your run by its own gates. A server race brings its own track, which wins."));

		if (finish)
		{
			ComboBox end = new ComboBox { MinWidth = 300.0, PlaceholderText = "the track's finish gate", DataContext = shell.Settings };
			end[!ItemsControl.ItemsSourceProperty] = new Binding("RaceFinishes");
			end[!SelectingItemsControl.SelectedItemProperty] = new Binding("SelectedRaceFinish") { Mode = BindingMode.TwoWay };
			s.Children.Add(Line("Finish", end, "Practice: the key starts a countdown and the run; crossing this gate stops the clock."));
		}

		ComboBox route = new ComboBox { MinWidth = 300.0, PlaceholderText = "no route" };
		bool filling = false;
		void FillRoutes()
		{
			filling = true;
			try
			{
				route.Items.Clear();
				route.Items.Add(new ComboBoxItem { Content = "No route", Tag = null });
				foreach (RouteLayer r in shell.Routes.All) route.Items.Add(new ComboBoxItem { Content = $"{r.Name}  ·  {r.ForMapName}  ·  {r.Points.Count} points", Tag = r.Id });
				int at = shell.Routes.ActiveId is { } id ? shell.Routes.All.ToList().FindIndex(r => r.Id == id) + 1 : 0;
				route.SelectedIndex = Math.Max(0, at);
			}
			finally { filling = false; }
		}
		route.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (filling) return;
			Guid? chosen = (route.SelectedItem as ComboBoxItem)?.Tag as Guid?;
			if (chosen != shell.Routes.ActiveId) shell.Routes.SetActive(chosen);
		};
		// Routes made, imported, renamed or deleted on the Routes page show here at once (and whenever the tab is opened).
		void OnRoutes() => Dispatcher.UIThread.Post(() => { if (!route.IsDropDownOpen) FillRoutes(); });
		route.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { shell.Routes.Changed += OnRoutes; FillRoutes(); };
		route.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => shell.Routes.Changed -= OnRoutes;
		Button open = new Button { Content = "My Routes…" };
		open.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("routes", "myroutes");
		StackPanel routeRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { route, open } };
		s.Children.Add(Line("Route", routeRow, "Your own points over the map: the route bar, Nav Map and markers follow it."));
		card.Child = s;
		return card;
	}

	private static Control Line(string label, Control control, string note)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("90,Auto,*") };
		TextBlock l = new TextBlock { Text = label, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
		g.Children.Add(l);
		control.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(control, 1);
		g.Children.Add(control);
		TextBlock n = new TextBlock { Text = note, Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12.0, 0.0, 0.0, 0.0) };
		Grid.SetColumn(n, 2);
		g.Children.Add(n);
		return g;
	}

	// ───────────────────────── Navigate: what is on the game, and the live readout

	private static Control OnTheGame(ShellViewModel shell)
	{
		Border card = RouteBarLook.Panel();
		StackPanel s = new StackPanel { Spacing = 8.0 };
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		head.Children.Add(new TextBlock { Text = "On the Game", Classes = { "section" }, VerticalAlignment = VerticalAlignment.Center });
		Button configure = new Button { Content = "Configure Screen Overlay…" };
		configure.Click += (object? _, RoutedEventArgs _) => OverlayLayoutWindow.Open(configure, shell);
		Grid.SetColumn(configure, 1);
		head.Children.Add(configure);
		s.Children.Add(head);
		s.Children.Add(PanelList.Build(shell, compact: true));
		card.Child = s;
		return card;
	}

	private static Control Readout(ShellViewModel shell)
	{
		Border card = RouteBarLook.Panel();
		ControlViewModel c = shell.Control;
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("110,*") };
		TextBlock[] values = new TextBlock[4];
		string[] labels = { "global", "local", "camera", "container" };
		for (int i = 0; i < 4; i++)
		{
			g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			TextBlock l = new TextBlock { Text = labels[i], Foreground = Muted };
			Grid.SetRow(l, i);
			g.Children.Add(l);
			values[i] = new TextBlock { FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), TextTrimming = TextTrimming.CharacterEllipsis };
			Grid.SetRow(values[i], i);
			Grid.SetColumn(values[i], 1);
			g.Children.Add(values[i]);
		}
		card.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "Live Readout", Classes = { "section" } }, g } };
		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromMilliseconds(250.0), DispatcherPriority.Background, (object? _, EventArgs _) =>
		{
			values[0].Text = c.GlobalText;
			values[1].Text = c.LocalText;
			values[2].Text = c.CameraText;
			values[3].Text = c.ContainerText;
		});
		card.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Start();
		card.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Stop();
		return card;
	}
}
