using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Uplink.Panel.Interop;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1 Touch Deck (owner, 30 Dec 2026): big buttons for a touch screen beside the game - the Xeneon Edge, a touch
/// monitor or a tablet. App tabs open pages in Uplink on its own screen; the open builder's tools (Route, Map, 3D Terrain,
/// Course) show by themselves; quick commands; telemetry panels above, below or beside if you like. The whole screen,
/// one bar or one column. It never takes focus, so the game keeps the keyboard and your hands stay on the controls.
/// Its buttons act in Uplink only: none sends anything to the game.
/// </summary>
public sealed class TouchDeckWindow : Window
{
	private static readonly (string Page, string Icon, string Name)[] Tabs =
	{
		("home", "home", "Home"), ("race", "flag", "Race"), ("routes", "route", "Routes"), ("maps", "map", "Maps"),
		("tracks", "star", "Tracks"), ("telemetry", "gauge", "Telemetry"), ("hud", "layers", "Panels"), ("teams", "user", "Party"), ("settings", "gear2", "Settings")
	};

	private readonly ShellViewModel _shell;
	private readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromMilliseconds(200) };
	private readonly List<TelemetryModuleView> _panels = new();
	private readonly List<(Border Box, Func<bool>? On, bool Accent)> _lit = new();
	private readonly Dictionary<string, Border> _tabButtons = new();
	private readonly LayoutTransformControl _scaler = new();
	private string _built = "";
	private DeckRace? _race;

	public string Shape { get; private set; } = "";

	public TouchDeckWindow(ShellViewModel shell)
	{
		_shell = shell;
		Title = "Uplink Touch Deck";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		Background = new ImmutableSolidColorBrush(Color.FromRgb(6, 12, 15));
		Content = _scaler;
		Opened += (_, _) => Win32ClickThrough.NoActivate(this);
		_tick.Tick += (_, _) => Refresh();
		Action rebuild = () => Dispatcher.UIThread.Post(() => { _built = ""; Build(); });
		Opened += (_, _) =>
		{
			TouchCommands.Changed += rebuild;
			TouchDeckSettings.Changed += rebuild;
			TelemetryPanelsSettings.Changed += rebuild;
			AppShell.PageShown += OnPage;
			Build();
			_tick.Start();
		};
		Closed += (_, _) =>
		{
			TouchCommands.Changed -= rebuild;
			TouchDeckSettings.Changed -= rebuild;
			TelemetryPanelsSettings.Changed -= rebuild;
			AppShell.PageShown -= OnPage;
			_tick.Stop();
		};
	}

	private void OnPage(string page) => Dispatcher.UIThread.Post(() => PaintTabs(page));

	/// <summary>Puts the deck on its screen: the whole screen, or a bar or column along an edge.</summary>
	public void PlaceOn(Avalonia.Platform.Screen screen, TouchDeckSettings s)
	{
		PixelRect area = screen.WorkingArea;
		double k = screen.Scaling > 0 ? screen.Scaling : 1;
		Shape = s.Shape;
		SizeToContent = SizeToContent.Manual;
		double w = area.Width / k, h = area.Height / k;
		PixelPoint at = area.Position;
		if (s.Shape == "bar")
		{
			double bh = Math.Min(h, DesiredBarThickness(s) + PanelsHeight(s));
			if (s.Edge == "top") at = area.Position; else at = new PixelPoint(area.X, area.Y + (int)((h - bh) * k));
			h = bh;
		}
		else if (s.Shape == "column")
		{
			double cw = Math.Min(w, DesiredBarThickness(s) + (s.Panels.Count > 0 ? 312 : 0));
			if (s.Edge == "right") at = new PixelPoint(area.X + (int)((w - cw) * k), area.Y);
			w = cw;
		}
		if (Math.Abs(Width - w) > 0.5) Width = w;
		if (Math.Abs(Height - h) > 0.5) Height = h;
		if (Position != at) Position = at;
	}

	private static double DesiredBarThickness(TouchDeckSettings s) => (s.Labels ? 92 : 76) * s.Scale + 16;
	private static double PanelsHeight(TouchDeckSettings s) => s.Panels.Count == 0 ? 0 : 420;

	// ───────────────────────── building

	private void Build()
	{
		TouchDeckSettings s = TouchDeckSettings.Current;
		var tools = TouchCommands.Current;
		string shape = s.Shape + "|" + s.Edge + "|" + s.Scale + "|" + s.Labels + "|" + string.Join(",", s.Panels) + "|" + string.Join(",", s.HiddenQuick)
			+ "|" + tools?.Feature + ":" + string.Join(",", tools?.Commands.Select(c => c.Id) ?? Array.Empty<string>()) + "|" + TelemetryPanelsSettings.Current.Theme + TelemetryPanelsSettings.Current.Look
			+ "|" + string.Join(",", s.Race) + ":" + string.Join(",", s.RacePanels);
		if (shape == _built) return;
		_built = shape;
		_lit.Clear();
		_tabButtons.Clear();
		_panels.Clear();
		bool vertical = s.Shape == "column";
		double size = 64 * s.Scale;

		Control tabs = Strip(vertical, Tabs.Select(t =>
		{
			Border b = TouchButton(t.Icon, t.Name, () => AppShell.Current?.Show(t.Page), null, false, s, size);
			_tabButtons[t.Page] = b;
			return (Control)b;
		}));
		var quickList = Quick().Where(q => !s.HiddenQuick.Contains(q.Id)).ToList();
		Control quick = Strip(vertical, quickList.Select(q => (Control)TouchButton(q.Icon, q.Name, q.Run, q.IsOn, q.Accent, s, size)));
		Control toolStrip;
		string feature;
		if (tools is { } t2)
		{
			feature = t2.Feature;
			toolStrip = Strip(vertical, t2.Commands.Select(c => (Control)TouchButton(c.Icon, c.Name, c.Run, c.IsOn, c.Accent, s, size, c.Enabled)));
		}
		else
		{
			feature = "Tools";
			toolStrip = new TextBlock { Text = "Open a builder in Uplink - Routes, Maps, 3D Terrain or a Flight Course - and its tools show here.", Foreground = Muted, FontSize = 13, TextWrapping = TextWrapping.Wrap, MaxWidth = vertical ? size * 1.4 : 520, VerticalAlignment = VerticalAlignment.Center };
		}

		Control panels = PanelsView(s);
		// v2.1.3: the race pages (racer and Race Control), when picked.
		_race = s.Race.Count > 0 ? new DeckRace(_shell, AppShell.Current?.Desk, s) : null;
		Control body;
		if (s.Shape == "full")
		{
			var grid = new StackPanel { Spacing = 12, Margin = new Thickness(14) };
			grid.Children.Add(new WrapPanel { Children = { Section("App", tabs), Section("Quick", quick) } });
			if (_race != null) grid.Children.Add(Section("Race", _race));
			grid.Children.Add(Section(feature, toolStrip));
			if (_panels.Count > 0) grid.Children.Add(panels);
			// No sideways scrolling: the button rows wrap to the screen's width instead.
			body = new ScrollViewer { Content = grid, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
		}
		else
		{
			// One bar or one column: tabs | the builder's name and tools | quick. Panels toward the middle of the screen.
			var line = new StackPanel { Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal, Spacing = 8, Margin = new Thickness(8) };
			line.Children.Add(tabs);
			line.Children.Add(Rule(vertical));
			line.Children.Add(new TextBlock { Text = feature.ToUpperInvariant(), FontSize = 11, FontWeight = FontWeight.SemiBold, LetterSpacing = 1.6, Foreground = AccentBrush, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, TextWrapping = TextWrapping.Wrap, MaxWidth = vertical ? size * 1.3 : 160 });
			line.Children.Add(toolStrip);
			line.Children.Add(Rule(vertical));
			line.Children.Add(quick);
			var scroller = new ScrollViewer
			{
				Content = line,
				HorizontalScrollBarVisibility = vertical ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto,
				VerticalScrollBarVisibility = vertical ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled
			};
			var dock = new DockPanel { LastChildFill = true };
			Dock side = vertical ? (s.Edge == "right" ? Dock.Right : Dock.Left) : (s.Edge == "top" ? Dock.Top : Dock.Bottom);
			DockPanel.SetDock(scroller, side);
			dock.Children.Add(scroller);
			if (_race != null || _panels.Count > 0)
			{
				// Beside the bar: the race pages first, then the panels.
				var side2 = new StackPanel { Spacing = 12, Margin = new Thickness(12) };
				if (_race != null) side2.Children.Add(_race);
				if (_panels.Count > 0) side2.Children.Add(panels);
				dock.Children.Add(new ScrollViewer { Content = side2, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
			}
			body = dock;
		}
		_scaler.Child = body;
		PaintTabs(AppShell.Current?.OpenPage ?? "");
		Refresh();
	}

	private static IBrush Muted => new ImmutableSolidColorBrush(Color.FromUInt32(TelemetryTheme.Muted));
	private static IBrush InstBrush => new ImmutableSolidColorBrush(Color.FromUInt32(TelemetryTheme.Current.Instrument));
	private static IBrush AccentBrush => new ImmutableSolidColorBrush(Color.FromUInt32(TelemetryTheme.Current.Accent));

	private static Control Rule(bool vertical) => new Border
	{
		Width = vertical ? double.NaN : 1,
		Height = vertical ? 1 : double.NaN,
		Margin = vertical ? new Thickness(6, 2) : new Thickness(2, 6),
		Background = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255))
	};

	private static Control Strip(bool vertical, IEnumerable<Control> items)
	{
		if (vertical)
		{
			var col = new StackPanel { Spacing = 6, HorizontalAlignment = HorizontalAlignment.Center };
			foreach (Control c in items) col.Children.Add(c);
			return col;
		}
		var wrap = new WrapPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
		foreach (Control c in items) { c.Margin = new Thickness(0, 0, 6, 6); wrap.Children.Add(c); }
		return wrap;
	}

	private static Control Section(string title, Control inner)
	{
		TelemetryTheme t = TelemetryTheme.Current;
		return new Border
		{
			Background = OverlayGlass.Back(230),
			BorderBrush = new ImmutableSolidColorBrush(Color.FromUInt32(t.Edge)),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(3),
			Padding = new Thickness(12, 10, 6, 6),
			Margin = new Thickness(0, 0, 12, 12),
			Child = new StackPanel
			{
				Spacing = 8,
				Children =
				{
					new StackPanel
					{
						Orientation = Orientation.Horizontal,
						Spacing = 7,
						Children =
						{
							new Border { Width = 3, Height = 12, Background = new ImmutableSolidColorBrush(Color.FromUInt32(t.Accent)) },
							new TextBlock { Text = title.ToUpperInvariant(), FontSize = 11.5, FontWeight = FontWeight.SemiBold, LetterSpacing = 2, Foreground = new ImmutableSolidColorBrush(Color.FromUInt32(t.Title)) }
						}
					},
					inner
				}
			}
		};
	}

	/// <summary>A touch button: an icon, its name under it, lit when on.</summary>
	private Border TouchButton(string icon, string name, Action run, Func<bool>? on, bool accent, TouchDeckSettings s, double size, Func<bool>? enabled = null)
	{
		var content = new StackPanel { Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
		var iv = new IconView(icon, 24 * s.Scale, Brushes.White) { HorizontalAlignment = HorizontalAlignment.Center };
		content.Children.Add(iv);
		if (s.Labels) content.Children.Add(new TextBlock { Text = name.ToUpperInvariant(), FontSize = 9.5 * Math.Max(0.85, s.Scale), FontWeight = FontWeight.SemiBold, LetterSpacing = 0.6, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = size * 1.5 });
		var b = new Border
		{
			MinWidth = size,
			Height = s.Labels ? size + 14 : size,
			Padding = new Thickness(8, 0),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(4),
			Child = content,
			Cursor = new Cursor(StandardCursorType.Hand)
		};
		ToolTip.SetTip(b, name);
		b.PointerPressed += (_, e) =>
		{
			e.Handled = true;
			if (enabled?.Invoke() == false) return;
			b.Opacity = 0.6;
			try { run(); } catch (Exception ex) { _shell.Hud.Acted = name + ": " + ex.Message; }
			Dispatcher.UIThread.Post(Refresh);
		};
		b.PointerReleased += (_, _) => b.Opacity = 1;
		b.PointerCaptureLost += (_, _) => b.Opacity = 1;
		_lit.Add((b, on, accent));
		Paint(b, false, accent);
		b.Tag = enabled;
		return b;
	}

	private static void Paint(Border b, bool on, bool accent)
	{
		Color inst = Color.FromUInt32(TelemetryTheme.Current.Instrument), acc = Color.FromUInt32(TelemetryTheme.Current.Accent);
		Color c = accent ? acc : inst;
		bool off = b.Tag is Func<bool> en && !en();
		b.Background = on ? new ImmutableSolidColorBrush(c) : new SolidColorBrush(Color.FromArgb(14, 255, 255, 255));
		b.BorderBrush = on ? new ImmutableSolidColorBrush(c) : accent ? new ImmutableSolidColorBrush(Color.FromArgb(150, acc.R, acc.G, acc.B)) : new SolidColorBrush(Color.FromArgb(45, 255, 255, 255));
		IBrush fg = on ? new ImmutableSolidColorBrush(Color.FromRgb(8, 18, 20)) : accent ? new ImmutableSolidColorBrush(acc) : Brushes.White;
		if (b.Child is StackPanel sp)
			foreach (Control k in sp.Children)
			{
				if (k is IconView iv) iv.Brush = fg;
				else if (k is TextBlock tb) tb.Foreground = fg;
			}
		b.Opacity = off ? 0.4 : 1;
	}

	private void PaintTabs(string page)
	{
		foreach (var (id, b) in _tabButtons) Paint(b, id == page, false);
	}

	/// <summary>Quick commands: Uplink's own actions (the same as its hotkeys). None of them sends anything to the game.</summary>
	private IEnumerable<TouchCommand> Quick() => new[]
	{
		new TouchCommand("mark", "pin", "Mark Here", _shell.MarkHere, Accent: true),
		new TouchCommand("prev", "exit", "Prev Point", () => _shell.RouteKey(-1)),
		new TouchCommand("next", "cruise", "Next Point", () => _shell.RouteKey(1)),
		new TouchCommand("route", "route", "Route On/Off", () => _shell.RouteKey(0), () => !_shell.Routes.OverlayHidden && _shell.Routes.ActiveId != null),
		new TouchCommand("ready", "check", "Ready", () => _ = _shell.ConfirmReadyAsync()),
		new TouchCommand("mode", "play", "Start / Stop", _shell.ToggleMode),
		new TouchCommand("card-", "undo", "Previous Card", () => _shell.FlipRallyCard(-1)),
		new TouchCommand("card+", "redo", "Next Card", () => _shell.FlipRallyCard(1)),
		new TouchCommand("hud", "flight", "Game HUD", () => _shell.Settings.HudVisible = !_shell.Settings.HudVisible, () => _shell.Settings.HudVisible)
	};

	public static IReadOnlyList<(string Id, string Name)> QuickNames => new[]
	{
		("mark", "Mark Here"), ("prev", "Prev Point"), ("next", "Next Point"), ("route", "Route On/Off"), ("ready", "Ready"),
		("mode", "Start / Stop"), ("card-", "Previous Card"), ("card+", "Next Card"), ("hud", "Game HUD")
	};

	private Control PanelsView(TouchDeckSettings s)
	{
		var wrap = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(12, 12, 0, 0) };
		foreach (string id in s.Panels)
		{
			if (TelemetryPanelsSettings.All.FirstOrDefault(p => p.Id == id) is not { } info) continue;
			var v = new TelemetryModuleView(info, onGame: false) { Margin = new Thickness(0, 0, 12, 12), VerticalAlignment = VerticalAlignment.Top };
			_panels.Add(v);
			wrap.Children.Add(v);
		}
		return new ScrollViewer { Content = wrap, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
	}

	private void Refresh()
	{
		foreach (var (b, on, accent) in _lit) Paint(b, on?.Invoke() == true, accent);
		PaintTabs(AppShell.Current?.OpenPage ?? "");
		_race?.Refresh();
		if (_panels.Count == 0) return;
		TelemetryData d = TelemetryData.From(_shell.Telemetry);
		foreach (TelemetryModuleView v in _panels) v.Update(d);
	}
}
