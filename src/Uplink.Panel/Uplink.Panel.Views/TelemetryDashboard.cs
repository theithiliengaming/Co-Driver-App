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
		// v2.0.8: Classic or Glass (after Spooner Systems), for telemetry panels here and on the game.
		ComboBox look = new ComboBox { MinWidth = 110 };
		look.Items.Add("Classic");
		look.Items.Add("Glass");
		look.SelectedIndex = TelemetryPanelsSettings.Glass ? 1 : 0;
		ToolTip.SetTip(look, "How telemetry panels look, here and on the game. Glass: see-through dark glass with hairline edges (on the game, Windows blurs what's behind). Co-Driver and Co-Pilot panels keep their own look.");
		look.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			string want = look.SelectedIndex == 1 ? "glass" : "classic";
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
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { new TextBlock { Text = "Look", VerticalAlignment = VerticalAlignment.Center }, look, sample, retry, panels } };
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
		string shape = string.Join(",", own.Select(p => p.Id + (s.InApp(p.Id) ? "a" : "") + (s.Place(p.Id).Shown ? "g" : "")));
		if (shape == _built) return;
		_built = shape;

		_panels.Children.Clear();
		_views.Clear();
		foreach (TelemetryPanelInfo info in own.Where(p => s.InApp(p.Id)))
		{
			TelemetryModuleView v = new TelemetryModuleView(info, onGame: false) { Margin = new Thickness(0, 0, 12, 12), VerticalAlignment = VerticalAlignment.Top };
			_views.Add(v);
			_panels.Children.Add(v);
		}
		if (_views.Count == 0)
			_panels.Children.Add(new TextBlock { Text = "No panels shown here - choose some under Panels ▾.", Foreground = Muted });

		_chooser.Children.Clear();
		// The switches come first so they stay at the left edge; the panel's name follows them.
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("80,90,*") };
		head.Children.Add(new TextBlock { Text = "In the App", FontSize = 9.5, Foreground = Muted });
		TextBlock onGame = new TextBlock { Text = "On the Game", FontSize = 9.5, Foreground = Muted };
		Grid.SetColumn(onGame, 1);
		head.Children.Add(onGame);
		TextBlock panelHead = new TextBlock { Text = "Panel", FontSize = 9.5, Foreground = Muted };
		Grid.SetColumn(panelHead, 2);
		head.Children.Add(panelHead);
		_chooser.Children.Add(head);
		foreach (TelemetryPanelInfo info in own)
		{
			string id = info.Id;
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("80,90,*") };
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
			MaxWidth = 340,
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
