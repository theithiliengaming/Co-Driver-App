using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Telemetry;

namespace Uplink.Panel.Views;

/// <summary>
/// Telemetry tab ▸ Dashboard: the telemetry panels in the app (handy on a second screen), and a list to choose which
/// show here and which show on the game as HUD panels.
/// </summary>
public sealed class TelemetryDashboard : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Faint = UiTheme.Brush(0xFF908C80u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	/// <summary>CI: start the dashboard at this panel, so the screenshot shows the ones further down.</summary>
	public static string? PreviewFrom;

	private readonly GameTelemetryHub _hub;
	private readonly WrapPanel _panels = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(16, 0, 16, 16) };
	private readonly List<TelemetryModuleView> _views = new();
	private readonly Ellipse _dot = new Ellipse { Width = 10, Height = 10, VerticalAlignment = VerticalAlignment.Center };
	private readonly TextBlock _status = new TextBlock { FontSize = 13, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
	private readonly DispatcherTimer _tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
	private readonly StackPanel _chooser = new StackPanel { Spacing = 4 };

	public TelemetryDashboard(GameTelemetryHub hub)
	{
		_hub = hub;
		Button panels = new Button { Content = "Panels ▾" };
		ToolTip.SetTip(panels, "Choose which telemetry panels show here and which show on the game");
		panels.Flyout = new Flyout { Content = new ScrollViewer { MaxHeight = 560, Content = _chooser }, Placement = PlacementMode.BottomEdgeAlignedRight };
		Button sample = new Button { Content = "Show a sample" };
		ToolTip.SetTip(sample, "Fill the panels with a made-up frame, to see them without the game. Reconnect goes back to the game.");
		sample.Click += (object? _, RoutedEventArgs _) => _hub.ShowSample();
		// v2.1: Instruments (six panels: rings, icons, themes), or the thirteen panels as Glass (v2.0.8) or Classic.
		string[] looks = { "instruments", "glass", "classic" };
		ComboBox look = new ComboBox { MinWidth = 120 };
		look.Items.Add("Instruments");
		look.Items.Add("Glass");
		look.Items.Add("Classic");
		look.SelectedIndex = Math.Max(0, Array.IndexOf(looks, TelemetryPanelsSettings.Current.Look));
		ToolTip.SetTip(look, "How telemetry panels look, here and on the game. Instruments: six panels of rings, icons and lit tiles on dark glass, in a color theme. Glass and Classic: the thirteen panels of v2.0. Co-Driver and Co-Pilot panels keep their own look.");
		ComboBox theme = new ComboBox { MinWidth = 120 };
		foreach (TelemetryTheme t in TelemetryTheme.All) theme.Items.Add(new ComboBoxItem { Content = t.Name, Tag = t.Name, [ToolTip.TipProperty] = t.Like });
		theme.SelectedIndex = Math.Max(0, TelemetryTheme.All.ToList().FindIndex(t => t.Name == TelemetryTheme.Current.Name));
		theme.IsVisible = TelemetryPanelsSettings.Instruments;
		ToolTip.SetTip(theme, "The Instruments panels' colors. Green, yellow and red mean the same in every theme.");
		theme.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (theme.SelectedItem is ComboBoxItem { Tag: string name } && name != TelemetryPanelsSettings.Current.Theme)
				TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current with { Theme = name });
		};
		look.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			string want = looks[Math.Clamp(look.SelectedIndex, 0, 2)];
			theme.IsVisible = want == "instruments";
			if (want != TelemetryPanelsSettings.Current.Look) { TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current with { Look = want }); _built = ""; Build(); }
		};
		Button retry = new Button { Content = "↻ Reconnect" };
		retry.Click += (object? _, RoutedEventArgs _) => _hub.Reconnect();
		// The status takes the room left and trims itself, so it never runs into the buttons (v2.0.8).
		Grid bar = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Margin = new Thickness(16, 0, 16, 12) };
		_dot.VerticalAlignment = VerticalAlignment.Center;
		_dot.Margin = new Thickness(0, 0, 8, 0);
		bar.Children.Add(_dot);
		_status.Margin = new Thickness(0, 0, 12, 0);
		Grid.SetColumn(_status, 1);
		bar.Children.Add(_status);
		// v2.1.1: Vector inside Flight, on or off.
		CheckBox vector = new CheckBox { Content = "Vector", IsChecked = TelemetryPanelsSettings.Current.ShowVector, IsVisible = TelemetryPanelsSettings.Instruments, VerticalAlignment = VerticalAlignment.Center };
		ToolTip.SetTip(vector, "Vector (your stick, throttle and keys) inside the Flight panel. Off: Flight without it. The Vector panel shows it on its own.");
		vector.IsCheckedChanged += (object? _, Avalonia.Interactivity.RoutedEventArgs _) =>
		{
			if ((vector.IsChecked == true) != TelemetryPanelsSettings.Current.ShowVector)
				TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current with { ShowVector = vector.IsChecked == true });
		};
		look.SelectionChanged += (object? _, SelectionChangedEventArgs _) => vector.IsVisible = look.SelectedIndex == 0;
		// Place the telemetry panels on the game from here too: Configure Screen Overlay, at their real sizes.
		Button place = new Button { Content = "Place on Screen…" };
		ToolTip.SetTip(place, "Configure Screen Overlay: put telemetry panels on the game, move, size and group them with the other panels.");
		place.Click += (object? _, Avalonia.Interactivity.RoutedEventArgs _) => { if (Instruments.Shell is { } shell) OverlayLayoutWindow.Open(this, shell); };
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { new TextBlock { Text = "Look", VerticalAlignment = VerticalAlignment.Center }, look, theme, vector, sample, retry, panels, place } };
		Grid.SetColumn(buttons, 2);
		bar.Children.Add(buttons);
		Grid root = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
		root.Children.Add(bar);
		ScrollViewer scroll = new ScrollViewer { Content = _panels, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
		Grid.SetRow(scroll, 1);
		root.Children.Add(scroll);
		Content = root;
		Build();
		_tick.Tick += (object? _, EventArgs _) => Refresh();
		Action changed = () => Dispatcher.UIThread.Post(Build);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { TelemetryPanelsSettings.Changed += changed; Build(); Refresh(); _tick.Start(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { TelemetryPanelsSettings.Changed -= changed; _tick.Stop(); };
	}

	private string _built = "";

	/// <summary>The panels shown here, and the chooser (in the app / on the game, for each).</summary>
	private void Build()
	{
		TelemetryPanelsSettings s = TelemetryPanelsSettings.Current;
		// The game's own readouts only: plugins' panels (the Dash) live under Panels / HUD with their plugin (owner, 27 Dec).
		List<TelemetryPanelInfo> own = TelemetryPanelsSettings.All.Where(p => PluginRuntime.Panel(p.Id) == null).ToList();
		string shape = string.Join(",", own.Select(p => p.Id + (s.InApp(p.Id) ? "a" : "") + (s.Place(p.Id).Shown ? "g" : "") + s.StyleKey(p.Id, onGame: false)));
		if (shape == _built) return;
		_built = shape;

		_panels.Children.Clear();
		_views.Clear();
		int from = PreviewFrom == null ? 0 : Math.Max(0, own.FindIndex(p => p.Id == PreviewFrom));
		foreach (TelemetryPanelInfo info in own.Skip(from).Where(p => s.InApp(p.Id)))
		{
			TelemetryModuleView v = new TelemetryModuleView(info, onGame: false) { Margin = new Thickness(0, 0, 12, 12), VerticalAlignment = VerticalAlignment.Top };
			_views.Add(v);
			_panels.Children.Add(v);
		}
		if (_views.Count == 0)
			_panels.Children.Add(new TextBlock { Text = "No panels shown here - choose some under Panels ▾.", Foreground = Muted });

		_chooser.Children.Clear();
		// The switches come first so they stay at the left edge; the panel's name follows them.
		bool levels = TelemetryPanelsSettings.Instruments;
		string cols = levels ? "80,90,*,100,86" : "80,90,*";
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions(cols) };
		head.Children.Add(new TextBlock { Text = "In the App", FontSize = 9.5, Foreground = Muted });
		TextBlock onGame = new TextBlock { Text = "On the Game", FontSize = 9.5, Foreground = Muted };
		Grid.SetColumn(onGame, 1);
		head.Children.Add(onGame);
		TextBlock panelHead = new TextBlock { Text = "Panel", FontSize = 9.5, Foreground = Muted };
		Grid.SetColumn(panelHead, 2);
		head.Children.Add(panelHead);
		if (levels)
		{
			TextBlock detailHead = new TextBlock { Text = "Detail", FontSize = 9.5, Foreground = Muted };
			Grid.SetColumn(detailHead, 3);
			head.Children.Add(detailHead);
		}
		_chooser.Children.Add(head);
		foreach (TelemetryPanelInfo info in own)
		{
			string id = info.Id;
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions(cols) };
			if (levels && id.StartsWith("tele-i-", StringComparison.Ordinal))
			{
				// Each panel's level of detail: Labeled (icon, value and label), Icons (icon and value), Graphic.
				ComboBox detail = new ComboBox { Items = { "Labeled", "Icons", "Graphic" }, SelectedIndex = s.LevelOf(id) - 1, MinWidth = 96, FontSize = 12 };
				ToolTip.SetTip(detail, "Labeled: icon, value and label. Icons: icon and value. Graphic: shapes and color, with numbers only where they matter.");
				detail.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
				{
					if (detail.SelectedIndex >= 0 && detail.SelectedIndex + 1 != TelemetryPanelsSettings.Current.LevelOf(id))
						TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current.WithLevel(id, detail.SelectedIndex + 1));
				};
				Grid.SetColumn(detail, 3);
				row.Children.Add(detail);
			}
			// v2.1.3: a panel whose parts can be left out gets a Shows menu (owner: add and remove information).
			if (levels && Instruments.SectionsOf(id) is { Count: > 0 } sections)
			{
				var list = new StackPanel { Spacing = 4, Margin = new Thickness(4) };
				list.Children.Add(new TextBlock { Text = "Show on " + info.Name, FontWeight = FontWeight.SemiBold, FontSize = 12 });
				foreach (var (key, label, source) in sections)
				{
					var box = new CheckBox { Content = label + "  ·  " + source, IsChecked = s.Shows(id, key), FontSize = 12 };
					string k = key;
					box.IsCheckedChanged += (object? _, RoutedEventArgs _) => TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current.WithSection(id, k, box.IsChecked == true));
					list.Children.Add(box);
				}
				list.Children.Add(new TextBlock { Text = "A part whose data isn't there hides by itself: Position needs the screen reader on.", FontSize = 10.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxWidth = 280 });
				if (id == "tele-i-loadout")
				{
					// v2.1.4 (owner): write your on-foot loadout here.
					var kit = new Button { Content = "Player Loadout…", Padding = new Thickness(10, 3), Margin = new Thickness(0, 4, 0, 0) };
					ToolTip.SetTip(kit, "Write your weapons, attachments, crafted bonuses, grenades, pens, gadgets, armor and backpack, as kits. The Loadout panel shows the chosen kit while you're on foot.");
					kit.Click += (_, _) => PlayerLoadoutWindow.Open(TopLevel.GetTopLevel(this) as Window);
					list.Children.Add(kit);
				}
				var shows = new Button { Content = "Shows ▾", FontSize = 12, Padding = new Thickness(8, 2), Margin = new Thickness(6, 0, 0, 0), Flyout = new Flyout { Content = list } };
				ToolTip.SetTip(shows, "Pick which parts of " + info.Name + " show. It's the same on the game, in the Side Bar and on the Touch Deck.");
				Grid.SetColumn(shows, 4);
				row.Children.Add(shows);
			}
			TextBlock name = new TextBlock { Text = info.Name, VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(name, info.What);
			Grid.SetColumn(name, 2);
			row.Children.Add(name);
			CheckBox app = new CheckBox { IsChecked = s.InApp(id), MinWidth = 0.0 };
			app.IsCheckedChanged += (object? _, RoutedEventArgs _) => TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current.WithInApp(id, app.IsChecked == true));
			row.Children.Add(app);
			CheckBox game = new CheckBox { IsChecked = s.Place(id).Shown, MinWidth = 0.0 };
			ToolTip.SetTip(game, "Show " + info.Name + " on the game as a HUD panel. Move and size it in Panels / HUD ▸ Configure Screen Overlay, or drag it when the HUD isn't click-through.");
			game.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
			{
				TelemetryPanelsSettings cur = TelemetryPanelsSettings.Current;
				TelemetryPanelsSettings.Set(cur.WithPlace(id, cur.Place(id) with { Shown = game.IsChecked == true }));
			};
			Grid.SetColumn(game, 1);
			row.Children.Add(game);
			_chooser.Children.Add(row);
		}
		_chooser.Children.Add(new TextBlock
		{
			Text = "On the game they're HUD panels like the others: move and size them in Panels / HUD ▸ Configure Screen Overlay.",
			FontSize = 11,
			Foreground = Muted,
			TextWrapping = TextWrapping.Wrap,
			MaxWidth = levels ? 440 : 340,
			Margin = new Thickness(0, 6, 0, 0)
		});
	}

	private void Refresh()
	{
		TelemetryStatus st = _hub.Status;
		_dot.Fill = st switch
		{
			TelemetryStatus.Connected => Good,
			TelemetryStatus.Sample => Warn,
			TelemetryStatus.Off => Faint,
			TelemetryStatus.WrongPassphrase or TelemetryStatus.Error or TelemetryStatus.NoPassphrase => Bad,
			_ => Warn
		};
		_status.Text = st == TelemetryStatus.Off ? "Game telemetry is off - switch it on under Connection" : _hub.StatusText;
		TelemetryData d = TelemetryData.From(_hub);
		foreach (TelemetryModuleView v in _views) v.Update(d);
	}
}
