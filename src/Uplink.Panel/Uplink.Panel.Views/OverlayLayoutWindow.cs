using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Configure Screen Overlay: the game's screen in miniature with every panel Co-Driver draws on it. Drag a panel to move it,
/// drag its corner to size it. Panels snap to each other and to the screen's edges.
/// <para>Groups (v1.4.3): drop a panel against another panel or a group and they join into a group - side by side they
/// share one height, stacked they share one width. A group moves and sizes as one (drag its ⠿ tab and its corner), can be
/// stacked or side by side, renamed, and has panels added or taken out (right-click, or the Groups list). Dragging a panel
/// out of a group takes it out; dropping it on a group's edge puts it back there - above a row it spans the whole row. A
/// panel is in one group at most. Ctrl+click picks several panels; Ctrl+G groups them, Ctrl+Shift+G ungroups.</para>
/// Apply puts the real panels where the preview shows them.
/// </summary>
public sealed class OverlayLayoutWindow : Window
{
	private static OverlayLayoutWindow? _open;

	/// <summary>Previews (CI): start with a made-up group of the first panels, so the screenshot shows one.</summary>
	public static bool PreviewGroup;

	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Accent = UiTheme.Brush(0xFF03B4C9u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFB347u);

	/// <summary>The preview is the game's screen: it stays dark in the light look too.</summary>
	private static IBrush Fixed(uint argb) => new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromUInt32(argb));

	/// <summary>How close (in game pixels) an edge must come to another to snap to it.</summary>
	private const double SnapPx = 18.0;
	/// <summary>How close a dropped panel must be to a panel or group to join it.</summary>
	private const double JoinPx = 28.0;

	private sealed class Item
	{
		public required OverlayPanel Panel;
		public double X, Y, W, H, Scale, BaseW, BaseH;
		public bool Shown;
		public Border? Box;
		/// <summary>Its group's layout asked for a size outside the panel's range.</summary>
		public bool Clamped;
	}

	private readonly ShellViewModel _shell;
	private readonly Dictionary<string, Item> _items = new(StringComparer.Ordinal);
	private List<OverlayDock> _docks = new();
	private readonly Canvas _canvas = new Canvas { ClipToBounds = true };
	private readonly Border _frame = new Border { BorderThickness = new Thickness(1.0), CornerRadius = new CornerRadius(6.0), ClipToBounds = true };
	private readonly StackPanel _library = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _selected = new StackPanel { Spacing = 8.0 };
	private readonly StackPanel _groups = new StackPanel { Spacing = 12.0 };
	private readonly TextBlock _gameLine = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private (double X, double Y, double W, double H, bool Found) _game;
	/// <summary>The debug text Co-Driver reads (game-relative): no panel may sit on it.</summary>
	private OverlayRect? _zone;
	/// <summary>The panel area: the screen inside the edge buffer. Panels stay in it.</summary>
	private OverlayRect _area;
	private double _k = 0.4;
	private string? _pick;
	/// <summary>Panels picked with Ctrl+click (the primary pick is in it too).</summary>
	private readonly HashSet<string> _picks = new(StringComparer.Ordinal);

	public static void Open(Control from, ShellViewModel shell)
	{
		if (_open != null && _open.IsVisible) { _open.Activate(); return; }
		_open = new OverlayLayoutWindow(shell, PanelList.ScreenOf(from));
		_open.Closed += (object? _, EventArgs _) => _open = null;
		if (TopLevel.GetTopLevel(from) is Window owner) _open.Show(owner);
		else _open.Show();
	}

	public OverlayLayoutWindow(ShellViewModel shell, (double W, double H) screen)
	{
		_shell = shell;
		Title = "Uplink · Configure Screen Overlay";
		// Fits small screens too (the preview scales; the side column stays readable).
		Width = Math.Min(1220.0, Math.Max(900.0, screen.W * 0.92));
		Height = Math.Min(780.0, Math.Max(560.0, screen.H * 0.9));
		MinWidth = 900.0;
		MinHeight = 560.0;
		_game = OverlayPanels.Game(shell, screen);
		Load(screen);

		_frame.Background = Fixed(0xFF060C0Eu);
		_frame.BorderBrush = Fixed(0xFF1E3A40u);
		_frame.Child = _canvas;
		_frame.SizeChanged += (object? _, SizeChangedEventArgs _) => Draw();

		Button apply = Ui.Big(new Button { Content = "Update Screen" });
		apply.Classes.Add("accent");
		apply.Click += (object? _, RoutedEventArgs _) => Apply();
		Button revert = new Button { Content = "Undo Changes" };
		revert.Click += (object? _, RoutedEventArgs _) => { Load(screen); Draw(); Say("Back to how the panels are on the game now."); };
		Button close = new Button { Content = "Close" };
		close.Click += (object? _, RoutedEventArgs _) => Close();

		StackPanel left = new StackPanel { Spacing = 8.0 };
		left.Children.Add(new TextBlock { Text = "Your Screen", Classes = { "section" } });
		left.Children.Add(_gameLine);
		// The screen size to lay out on while the game isn't running: your main display, or a common size.
		ComboBox size = new ComboBox { MinWidth = 230.0 };
		size.Items.Add(new ComboBoxItem { Content = $"Automatic (the game's window, else {screen.W:0} × {screen.H:0})", Tag = "" });
		foreach (var (cw, ch, note) in OverlayExtras.CommonSizes) size.Items.Add(new ComboBoxItem { Content = $"{cw} × {ch}  {note}", Tag = $"{cw}x{ch}" });
		size.SelectedItem = size.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == OverlayExtras.Current.ScreenSize) ?? size.Items[0];
		ToolTip.SetTip(size, "The monitor panels live on (Automatic: the game's window). The same setting as Panels / HUD ▸ Monitor & screen area.");
		size.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (size.SelectedItem is not ComboBoxItem { Tag: string tag }) return;
			OverlayExtras.Set(OverlayExtras.Current with { ScreenSize = tag });
			Load(screen);
			Draw();
			Say(tag.Length == 0 ? "Laying out on your main display." : $"Laying out on {tag.Replace("x", " × ")}.");
		};
		Button onScreen = new Button { Content = "Bring All Panels onto the Screen" };
		ToolTip.SetTip(onScreen, "Moves any panel or group that's off the edge back on, keeping its size. Then Update Screen.");
		onScreen.Click += (object? _, RoutedEventArgs _) =>
		{
			int moved = 0;
			foreach (OverlayDock d in _docks.Where(d => d.Root != null))
			{
				var b = OverlayDocks.Bounds(d, Base);
				double nx = Math.Clamp(b.X, _area.X, Math.Max(_area.X, _area.X + _area.W - b.W)), ny = Math.Clamp(b.Y, _area.Y, Math.Max(_area.Y, _area.Y + _area.H - b.H));
				if (Math.Abs(nx - b.X) < 0.5 && Math.Abs(ny - b.Y) < 0.5) continue;
				d.X += nx - b.X; d.Y += ny - b.Y; moved++;
			}
			foreach (Item i in _items.Values.Where(i => i.Shown && DockOf(i.Panel.Id) == null))
			{
				double nx = Math.Clamp(i.X, _area.X, Math.Max(_area.X, _area.X + _area.W - i.W)), ny = Math.Clamp(i.Y, _area.Y, Math.Max(_area.Y, _area.Y + _area.H - i.H));
				if (Math.Abs(nx - i.X) < 0.5 && Math.Abs(ny - i.Y) < 0.5) continue;
				i.X = nx; i.Y = ny; moved++;
			}
			Draw();
			Say(moved == 0 ? "Every panel is already on the screen." : $"{moved} panel{(moved == 1 ? "" : "s")} or group{(moved == 1 ? "" : "s")} brought back on. Press Update Screen to put them there on the game.");
		};
		left.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = "Monitor size", VerticalAlignment = VerticalAlignment.Center }, size, onScreen } });
		Grid leftGrid = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto,Auto"), Margin = new Thickness(16.0, 16.0, 8.0, 16.0) };
		leftGrid.Children.Add(left);
		Grid.SetRow(_frame, 1);
		_frame.Margin = new Thickness(0.0, 8.0);
		leftGrid.Children.Add(_frame);
		TextBlock help = new TextBlock
		{
			Text = "Drag a panel to move it · drag its corner ◢ to size it · drop a panel against another panel or a group to join them: side by side they share one height, stacked they share one width · drag a group by its ⠿ tab, size it by its corner · drag a panel out of a group to take it out · Ctrl+click picks several: Ctrl+G groups them, Ctrl+Shift+G ungroups · right-click for more · the red box is the debug text Uplink reads, so panels are kept off it.",
			FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap
		};
		Grid.SetRow(help, 2);
		leftGrid.Children.Add(help);
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Margin = new Thickness(0.0, 12.0, 0.0, 0.0), Children = { apply, revert, close } };
		StackPanel bottom = new StackPanel { Spacing = 6.0, Children = { buttons, _status } };
		Grid.SetRow(bottom, 3);
		leftGrid.Children.Add(bottom);

		StackPanel right = new StackPanel { Spacing = 16.0, Margin = new Thickness(8.0, 16.0, 16.0, 16.0) };
		right.Children.Add(Card("Selected", _selected));
		right.Children.Add(Fold.Card("overlay-groups", Card("Groups", _groups)));
		right.Children.Add(Fold.Card("overlay-library", Card("Panel Library", _library)));
		ScrollViewer rightScroll = new ScrollViewer { Content = right, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };

		Grid root = new Grid { ColumnDefinitions = new ColumnDefinitions("*,320") };
		root.Children.Add(leftGrid);
		Grid.SetColumn(rightScroll, 1);
		root.Children.Add(rightScroll);
		Content = root;
		Opened += (object? _, EventArgs _) => Draw();
		KeyDown += (object? _, KeyEventArgs e) =>
		{
			if (e.Source is TextBox) return;
			if (e.Key == Key.G && e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.KeyModifiers.HasFlag(KeyModifiers.Shift)) { Ungroup(_picks.ToList()); e.Handled = true; }
			else if (e.Key == Key.G && e.KeyModifiers.HasFlag(KeyModifiers.Control)) { GroupPicked(); e.Handled = true; }
			else if (e.Key == Key.Escape && _picks.Count > 0) { _picks.Clear(); _pick = null; Draw(); e.Handled = true; }
		};
	}

	private static Border Card(string title, Control body)
	{
		Border b = RouteBarLook.Panel();
		b.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = title, Classes = { "section" } }, body } };
		return b;
	}

	private void Say(string text) => _status.Text = text;

	// ───────────────────────── model

	private (double W, double H) Base(string id) => _items.TryGetValue(id, out var i) ? (i.BaseW, i.BaseH) : (100, 100);

	private OverlayDock? DockOf(string id) => _docks.FirstOrDefault(d => d.Has(id));

	private void Load((double W, double H) screen)
	{
		_game = OverlayPanels.Game(_shell, screen);
		_zone = OverlayPanels.CaptureZone(_shell, _game.W, _game.H);
		_area = OverlayPanels.AreaOf(_game);
		_items.Clear();
		foreach (OverlayPanel p in OverlayPanels.All(_shell, screen).Where(p => p.Placeable))
		{
			OverlayRect r = p.GetRect();
			double scale = Math.Clamp(p.GetScale(), p.MinScale, p.MaxScale);
			_items[p.Id] = new Item
			{
				Panel = p,
				X = r.X, Y = r.Y, W = r.W, H = r.H,
				Scale = scale,
				BaseW = r.W / Math.Max(0.01, scale),
				BaseH = r.H / Math.Max(0.01, scale),
				Shown = p.GetShown()
			};
		}
		var (docks, oldPairs) = OverlayDocks.Load();
		_docks = OverlayDocks.Clean(docks, _items.Keys.ToHashSet());
		// Panels switched off elsewhere leave their group.
		foreach (OverlayDock d in _docks) foreach (string id in d.Panels().ToList()) if (!_items[id].Shown) OverlayDocks.Remove(d, id, Base);
		// Older versions joined panels in pairs: those become groups with the same arrangement.
		if (oldPairs.Count > 0) _docks.AddRange(FromPairs(oldPairs));
		if (PreviewGroup && _docks.Count == 0)
		{
			var first = _items.Values.Where(i => i.Shown).Take(3).ToList();
			if (first.Count >= 2)
			{
				var demo = OverlayDocks.FromPanels(NewId(), "Driving Group", first.Select((i, n) => (i.Panel.Id, _area.X + 40.0, _area.Y + 260.0 + n * 200, i.W, i.H)).ToList(), Base);
				demo.Width = Math.Min(demo.Width, 360);
				demo.X = _area.X + 20;
				demo.Y = _area.Y + _area.H * 0.3;
				_docks.Add(demo);
				Relayout();
				FitDock(demo);
			}
		}
		_picks.Clear();
		_pick = null;
		Relayout();
		_gameLine.Text = _game.Found
			? $"Star Citizen's window: {_game.W:0} × {_game.H:0}. The preview is to scale."
			: $"Star Citizen isn't running, so this is your main screen ({_game.W:0} × {_game.H:0}). Panels sit relative to the game's window once it runs.";
	}

	private IEnumerable<OverlayDock> FromPairs(List<List<string>> pairs)
	{
		var joins = pairs.SelectMany(g => g.Zip(g.Skip(1))).Where(p => _items.ContainsKey(p.First) && _items.ContainsKey(p.Second) && _items[p.First].Shown && _items[p.Second].Shown).ToList();
		var left = joins.SelectMany(p => new[] { p.First, p.Second }).Where(id => DockOf(id) == null).ToHashSet();
		while (left.Count > 0)
		{
			var part = new HashSet<string> { left.First() };
			bool grew = true;
			while (grew)
			{
				grew = false;
				foreach (var (a, b) in joins)
					if (part.Contains(a) ^ part.Contains(b)) { part.Add(a); part.Add(b); grew = true; }
			}
			left.ExceptWith(part);
			if (part.Count < 2) continue;
			var rects = part.Select(id => (id, _items[id].X, _items[id].Y, _items[id].W, _items[id].H)).ToList();
			double minX = rects.Min(r => r.X), minY = rects.Min(r => r.Y), maxX = rects.Max(r => r.X + r.W);
			yield return new OverlayDock { Id = NewId(), Name = "Group " + (_docks.Count + 1), X = minX, Y = minY, Width = maxX - minX, Root = OverlayDocks.Infer(rects) };
		}
	}

	private static string NewId() => Guid.NewGuid().ToString("N")[..8];

	private string NewName()
	{
		for (int n = 1; ; n++) if (_docks.All(d => d.Name != "Group " + n)) return "Group " + n;
	}

	/// <summary>Puts every grouped panel where its group's layout says, at the size it gives (within each panel's range).</summary>
	private void Relayout()
	{
		foreach (Item i in _items.Values) i.Clamped = false;
		foreach (OverlayDock d in _docks.Where(d => d.Root != null))
			foreach (var (id, r) in OverlayDocks.Layout(d, Base))
			{
				Item it = _items[id];
				double want = r.W / Math.Max(1, it.BaseW);
				it.Scale = Math.Clamp(want, it.Panel.MinScale, it.Panel.MaxScale);
				it.Clamped = Math.Abs(want - it.Scale) > 0.01;
				it.X = r.X; it.Y = r.Y; it.W = it.BaseW * it.Scale; it.H = it.BaseH * it.Scale;
			}
	}

	/// <summary>Moves a group back inside the panel area and off the debug text.</summary>
	private void FitDock(OverlayDock d)
	{
		if (d.Root == null) return;
		var b = OverlayDocks.Bounds(d, Base);
		// Bigger than the screen: the whole group shrinks to fit.
		double fit = Math.Min(1, Math.Min(_area.W / Math.Max(1, b.W), _area.H / Math.Max(1, b.H)));
		if (fit < 0.999) { d.Width *= fit; b = OverlayDocks.Bounds(d, Base); }
		double sx = b.X < _area.X ? _area.X - b.X : b.X + b.W > _area.X + _area.W ? _area.X + _area.W - (b.X + b.W) : 0;
		double sy = b.Y < _area.Y ? _area.Y - b.Y : b.Y + b.H > _area.Y + _area.H ? _area.Y + _area.H - (b.Y + b.H) : 0;
		d.X += sx; d.Y += sy;
		Relayout();
		if (KeepOffDebugText(d.Panels().Select(id => _items[id]).ToList()) is var (dx, dy) && (dx != 0 || dy != 0)) { d.X += dx; d.Y += dy; Relayout(); }
	}

	// ───────────────────────── drawing

	private void Draw()
	{
		Relayout();
		double fw = _frame.Bounds.Width - 2, fh = _frame.Bounds.Height - 2;
		if (fw < 50 || fh < 50) { DrawSide(); return; }
		_k = Math.Min(fw / _game.W, fh / _game.H);
		_canvas.Width = _game.W * _k;
		_canvas.Height = _game.H * _k;
		_canvas.HorizontalAlignment = HorizontalAlignment.Center;
		_canvas.VerticalAlignment = VerticalAlignment.Center;
		_canvas.Children.Clear();
		// A faint grid in thirds: where panels anchor.
		for (int i = 1; i < 3; i++)
		{
			_canvas.Children.Add(new Line { StartPoint = new Point(_canvas.Width * i / 3, 0), EndPoint = new Point(_canvas.Width * i / 3, _canvas.Height), Stroke = Fixed(0x22FFFFFFu), StrokeThickness = 1, StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 4, 4 } });
			_canvas.Children.Add(new Line { StartPoint = new Point(0, _canvas.Height * i / 3), EndPoint = new Point(_canvas.Width, _canvas.Height * i / 3), Stroke = Fixed(0x22FFFFFFu), StrokeThickness = 1, StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 4, 4 } });
		}
		// The edge buffer (no panels; out-of-view party and team markers ride here) and, when on, the focus box.
		double bx = _area.X * _k, by = _area.Y * _k, bw = _area.W * _k, bh = _area.H * _k;
		IBrush band = Fixed(0x33FFC870u);
		_canvas.Children.Add(new Border { Width = _canvas.Width, Height = by, Background = band, IsHitTestVisible = false });
		Border bottomBand = new Border { Width = _canvas.Width, Height = Math.Max(0, _canvas.Height - by - bh), Background = band, IsHitTestVisible = false };
		Canvas.SetTop(bottomBand, by + bh);
		_canvas.Children.Add(bottomBand);
		Border leftBand = new Border { Width = bx, Height = bh, Background = band, IsHitTestVisible = false };
		Canvas.SetTop(leftBand, by);
		_canvas.Children.Add(leftBand);
		Border rightBand = new Border { Width = Math.Max(0, _canvas.Width - bx - bw), Height = bh, Background = band, IsHitTestVisible = false };
		Canvas.SetLeft(rightBand, bx + bw);
		Canvas.SetTop(rightBand, by);
		_canvas.Children.Add(rightBand);
		if (OverlayExtras.Current.PartyFocus)
		{
			var f = Uplink.Navigation.ScreenArea.Focus(new Uplink.Navigation.ScreenBox(0, 0, _game.W, _game.H), OverlayExtras.Current.FocusWidthPct, OverlayExtras.Current.FocusHeightPct);
			Border focus = new Border
			{
				Width = f.W * _k, Height = f.H * _k, BorderBrush = Fixed(0xAAFFFFFFu), BorderThickness = new Thickness(1.5), IsHitTestVisible = false,
				Child = new TextBlock { Text = "party / team markers in focus", FontSize = 9.5, Foreground = Fixed(0xCCFFFFFFu), Margin = new Thickness(4.0, 2.0) }
			};
			Canvas.SetLeft(focus, f.X * _k);
			Canvas.SetTop(focus, f.Y * _k);
			_canvas.Children.Add(focus);
		}
		if (_zone is { } z)
		{
			Border zone = new Border
			{
				Width = z.W * _k, Height = z.H * _k,
				Background = Fixed(0x33FF5F6Du),
				BorderBrush = Fixed(0xFFFF5F6Du), BorderThickness = new Thickness(1.5),
				Child = new TextBlock { Text = "DEBUG TEXT · keep clear", FontSize = 9.5, Foreground = Fixed(0xFFFFB3BAu), Margin = new Thickness(4.0, 2.0), TextTrimming = TextTrimming.CharacterEllipsis },
				IsHitTestVisible = false
			};
			ToolTip.SetTip(zone, "Uplink reads your position from the game's debug text here. Panels can't go on it.");
			Canvas.SetLeft(zone, z.X * _k);
			Canvas.SetTop(zone, z.Y * _k);
			_canvas.Children.Add(zone);
		}
		foreach (Item it in _items.Values.Where(i => i.Shown)) _canvas.Children.Add(BoxFor(it));
		foreach (OverlayDock d in _docks.Where(d => d.Root != null)) foreach (Control c in DockChrome(d)) _canvas.Children.Add(c);
		DrawSide();
	}

	private Border BoxFor(Item it)
	{
		bool picked = it.Panel.Id == _pick || _picks.Contains(it.Panel.Id);
		OverlayDock? dock = DockOf(it.Panel.Id);
		bool custom = dock != null && OverlayDocks.LeafOf(dock, it.Panel.Id)?.CustomW is > 0;
		string? problem = it.Panel.Problem();
		TextBlock name = new TextBlock { Text = it.Panel.Name, FontWeight = FontWeight.Bold, FontSize = Math.Clamp(13 * _k / 0.45, 9, 14), Foreground = Brushes.White, TextTrimming = TextTrimming.CharacterEllipsis };
		TextBlock size = new TextBlock { Text = $"{it.W:0}×{it.H:0}" + (custom ? " · own width" : "") + (it.Clamped ? " · at its limit" : "") + (problem != null ? "  ⚠" : ""), FontSize = 9.5, Foreground = problem != null || it.Clamped ? Fixed(0xFFFFB347u) : Fixed(0xAACFE9F5u) };
		if (problem != null) ToolTip.SetTip(size, "Missing: " + problem);
		else if (it.Clamped) ToolTip.SetTip(size, "The group wants this panel bigger or smaller than it can go, so it doesn't quite line up. Size the group, or give the panel its own width (right-click).");
		Border grip = new Border { Width = 12, Height = 12, Background = Fixed(picked ? 0xFFFF914Du : 0xFF03B4C9u), CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Cursor = new Cursor(StandardCursorType.BottomRightCorner) };
		ToolTip.SetTip(grip, dock == null ? "Drag to size the " + it.Panel.Name : custom ? "Drag to set this panel's own width" : "Drag to size the whole group");
		Grid inner = new Grid();
		inner.Children.Add(new StackPanel { Margin = new Thickness(6.0, 4.0), Spacing = 2.0, Children = { name, size } });
		inner.Children.Add(grip);
		Border box = new Border
		{
			Width = Math.Max(14, it.W * _k),
			Height = Math.Max(14, it.H * _k),
			Background = Fixed(picked ? 0xCC0E3A40u : 0xB00A1618u),
			BorderBrush = Fixed(picked ? 0xFFFF914Du : dock != null ? 0xFF5CE1E6u : 0xFF03B4C9u),
			BorderThickness = new Thickness(picked ? 2 : 1.5),
			CornerRadius = new CornerRadius(dock != null ? 0 : 4),
			Cursor = new Cursor(StandardCursorType.SizeAll),
			Child = inner
		};
		Canvas.SetLeft(box, it.X * _k);
		Canvas.SetTop(box, it.Y * _k);
		it.Box = box;
		Drag(box, it, resize: false);
		Drag(grip, it, resize: true);
		box.ContextMenu = PanelMenu(it);
		return box;
	}

	/// <summary>A group's outline, its ⠿ tab (drag to move it, right-click for its menu) and its size corner.</summary>
	private IEnumerable<Control> DockChrome(OverlayDock d)
	{
		var b = OverlayDocks.Bounds(d, Base);
		Border outline = new Border
		{
			Width = b.W * _k + 6, Height = b.H * _k + 6,
			BorderBrush = Fixed(0xCC5CE1E6u), BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(5), IsHitTestVisible = false
		};
		Canvas.SetLeft(outline, b.X * _k - 3);
		Canvas.SetTop(outline, b.Y * _k - 3);
		yield return outline;
		string dir = d.Root!.IsPanel ? "" : d.Root.Dir == OverlayDocks.Horizontal ? " ⇆" : " ⇅";
		Border tab = new Border
		{
			Background = Fixed(0xEE03B4C9u), CornerRadius = new CornerRadius(4, 4, 0, 0), Padding = new Thickness(6, 2),
			Cursor = new Cursor(StandardCursorType.SizeAll),
			Child = new TextBlock { Text = "⠿ " + d.Name + dir, FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Fixed(0xFF061012u) }
		};
		ToolTip.SetTip(tab, $"{d.Name}: drag to move the group · right-click for its menu");
		tab.Measure(Size.Infinity);
		Canvas.SetLeft(tab, b.X * _k - 3);
		Canvas.SetTop(tab, Math.Max(0, b.Y * _k - 3 - tab.DesiredSize.Height));
		DragDock(tab, d, resize: false);
		tab.ContextMenu = DockMenu(d);
		yield return tab;
		Border grip = new Border { Width = 14, Height = 14, Background = Fixed(0xFF5CE1E6u), CornerRadius = new CornerRadius(4), Cursor = new Cursor(StandardCursorType.BottomRightCorner) };
		ToolTip.SetTip(grip, $"Drag to size {d.Name}");
		Canvas.SetLeft(grip, (b.X + b.W) * _k - 4);
		Canvas.SetTop(grip, (b.Y + b.H) * _k - 4);
		DragDock(grip, d, resize: true);
		yield return grip;
	}

	// ───────────────────────── menus

	private static MenuItem MenuOf(string header, bool enabled, Action act, string? gesture = null)
	{
		MenuItem m = new MenuItem { Header = header, IsEnabled = enabled };
		if (gesture != null) m.InputGesture = KeyGesture.Parse(gesture);
		m.Click += (object? _, RoutedEventArgs _) => act();
		return m;
	}

	/// <summary>Right-click a panel in the preview: select it, group or take it out of its group, its own width, size, centre, remake, Del.</summary>
	private ContextMenu PanelMenu(Item it)
	{
		string id = it.Panel.Id;
		OverlayDock? dock = DockOf(id);
		var items = new List<object> { new MenuItem { Header = it.Panel.Name + (dock != null ? " · " + dock.Name : ""), IsEnabled = false }, new Separator() };
		items.Add(MenuOf("Select", true, () => { _pick = id; _picks.Clear(); _picks.Add(id); Draw(); }));
		var picked = _picks.Where(p => _items.TryGetValue(p, out var x) && x.Shown).ToList();
		if (picked.Count >= 2 && picked.Contains(id)) items.Add(MenuOf($"Group the {picked.Count} Picked Panels", true, GroupPicked, "Ctrl+G"));
		if (dock != null)
		{
			DockNode? leaf = OverlayDocks.LeafOf(dock, id);
			items.Add(MenuOf("Remove from Group", true, () => TakeOut(id, nudge: true)));
			if (leaf?.CustomW is > 0) items.Add(MenuOf("Match the Group's Width", true, () => { leaf.CustomW = null; Draw(); Say($"{it.Panel.Name} matches {dock.Name} again."); }));
			else items.Add(MenuOf("Set Custom Width", true, () => { if (leaf != null) leaf.CustomW = Math.Round(it.W); Draw(); Say($"{it.Panel.Name} keeps a width of its own ({it.W:0} px) - drag its corner to change it. Right-click ▸ Match the Group's Width to undo."); }));
			items.Add(MenuOf(dock.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? "Stack the Group" : "Put the Group Side by Side", dock.Root is { IsPanel: false }, () => FlipDock(dock)));
			items.Add(MenuOf("Ungroup " + dock.Name, true, () => Ungroup(new List<string> { id }), "Ctrl+Shift+G"));
		}
		else
		{
			items.Add(MenuOf("Size 100 %", it.Scale != 1 && it.BaseW > 0, () =>
			{
				it.Scale = 1; it.W = it.BaseW; it.H = it.BaseH;
				Clamp(it);
				_pick = id;
				Draw();
				Say($"{it.Panel.Name} back to 100 % - Update Screen to make it so on the game.");
			}));
			items.Add(MenuOf("Centre on Screen", true, () =>
			{
				it.X = _area.X + (_area.W - it.W) / 2;
				it.Y = _area.Y + (_area.H - it.H) / 2;
				Clamp(it);
				_pick = id;
				Draw();
				Say($"{it.Panel.Name} centred - Update Screen to make it so on the game.");
			}));
			if (_docks.Count > 0)
			{
				MenuItem addTo = new MenuItem { Header = "Add to Group" };
				addTo.ItemsSource = _docks.Select(d => MenuOf(d.Name, true, () => AddToDock(d, id))).ToList();
				items.Add(addTo);
			}
			items.Add(MenuOf("New Group with It", true, () => { _picks.Add(id); GroupPicked(); }));
		}
		items.Add(MenuOf("Refresh on the Game", true, () => { OverlayPanels.Refresh(id); Say($"{it.Panel.Name} remade."); }));
		items.Add(new Separator());
		items.Add(MenuOf("Del", true, () => Hide(it)));
		return new ContextMenu { ItemsSource = items };
	}

	private ContextMenu DockMenu(OverlayDock d)
	{
		var items = new List<object>
		{
			new MenuItem { Header = d.Name, IsEnabled = false },
			new Separator(),
			MenuOf(d.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? "Stack Them" : "Side by Side", d.Root is { IsPanel: false }, () => FlipDock(d)),
			MenuOf("Ungroup", true, () => Ungroup(d.Panels().ToList()), "Ctrl+Shift+G")
		};
		return new ContextMenu { ItemsSource = items };
	}

	// ───────────────────────── group actions

	private void Hide(Item it)
	{
		it.Shown = false;
		if (DockOf(it.Panel.Id) is { } d) OverlayDocks.Remove(d, it.Panel.Id, Base);
		_picks.Remove(it.Panel.Id);
		if (_pick == it.Panel.Id) _pick = null;
		Draw();
		Say($"{it.Panel.Name} removed - add it back from the library. Update Screen to take it off the game.");
	}

	/// <summary>Takes a panel out of its group; it stays where it was (nudged clear when asked).</summary>
	private void TakeOut(string id, bool nudge)
	{
		if (DockOf(id) is not { } d) return;
		Item it = _items[id];
		OverlayDocks.Remove(d, id, Base);
		if (nudge)
		{
			var b = OverlayDocks.Bounds(d, Base);
			it.X = b.W > 0 ? b.X + b.W + 16 : it.X + 16;
			Clamp(it);
		}
		Draw();
		Say($"{it.Panel.Name} is out of {d.Name}." + (d.Root == null ? $" {d.Name} is empty now - add panels to it or Ungroup it in the Groups list." : ""));
	}

	private void AddToDock(OverlayDock d, string id)
	{
		Item it = _items[id];
		if (DockOf(id) is { } other && other != d) OverlayDocks.Remove(other, id, Base);
		it.Shown = true;
		if (d.Root == null)
		{
			d.X = it.X; d.Y = it.Y; d.Width = it.W;
			d.Root = DockNode.Leaf(id);
		}
		else OverlayDocks.Insert(d, null, d.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? DockSide.Right : DockSide.Bottom, id, Base);
		FitDock(d);
		_pick = id;
		Draw();
		Say($"{it.Panel.Name} added to {d.Name}. Update Screen to put it there on the game.");
	}

	private void FlipDock(OverlayDock d)
	{
		OverlayDocks.SetDirection(d, d.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? OverlayDocks.Vertical : OverlayDocks.Horizontal, Base);
		FitDock(d);
		Draw();
		Say(d.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? $"{d.Name} is side by side: one height." : $"{d.Name} is stacked: one width.");
	}

	/// <summary>Ctrl+G: the picked panels become one group (taken out of any groups they were in), laid out as they sit on screen.</summary>
	private void GroupPicked()
	{
		var ids = _picks.Where(p => _items.TryGetValue(p, out var x) && x.Shown).ToList();
		if (ids.Count == 0 && _pick != null) ids.Add(_pick);
		if (ids.Count == 0) { Say("Pick panels first: Ctrl+click each one, then Ctrl+G."); return; }
		foreach (string id in ids) if (DockOf(id) is { } d) OverlayDocks.Remove(d, id, Base);
		var dock = OverlayDocks.FromPanels(NewId(), NewName(), ids.Select(id => (id, _items[id].X, _items[id].Y, _items[id].W, _items[id].H)).ToList(), Base);
		_docks.Add(dock);
		FitDock(dock);
		_picks.Clear();
		Draw();
		Say($"{dock.Name}: {string.Join(", ", ids.Select(i => _items[i].Panel.Name))} - {(dock.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? "side by side, one height" : "stacked, one width")}. Rename it in the Groups list.");
	}

	/// <summary>Ctrl+Shift+G: the groups these panels are in come apart; every panel stays where it is.</summary>
	private void Ungroup(List<string> ids)
	{
		var gone = _docks.Where(d => ids.Any(d.Has)).ToList();
		if (gone.Count == 0) { Say("Those panels aren't in a group."); return; }
		Relayout();
		foreach (OverlayDock d in gone) _docks.Remove(d);
		Draw();
		Say($"Ungrouped {string.Join(", ", gone.Select(d => d.Name))}. The panels stay where they are.");
	}

	// ───────────────────────── dragging, sizing, snapping, joining

	private void Drag(Control handle, Item it, bool resize)
	{
		Point start = default;
		double startX = 0, startY = 0, startW = 0, startDockW = 0;
		bool down = false, moved = false;
		OverlayDock? dock = null;
		handle.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed) return;
			e.Handled = true;
			string id = it.Panel.Id;
			if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && !resize)
			{
				// Ctrl+click: add to (or take from) the picked panels; nothing moves.
				if (!_picks.Remove(id)) _picks.Add(id);
				_pick = _picks.Count > 0 ? (_picks.Contains(id) ? id : _picks.First()) : null;
				Draw();
				Say(_picks.Count > 1 ? $"{_picks.Count} panels picked - Ctrl+G groups them." : "Ctrl+click more panels, then Ctrl+G to group them.");
				return;
			}
			down = true;
			moved = false;
			start = e.GetPosition(_canvas);
			startX = it.X; startY = it.Y; startW = it.W;
			dock = DockOf(id);
			startDockW = dock?.Width ?? 0;
			e.Pointer.Capture(handle);
			if (_pick != id || _picks.Count > 1) { _pick = id; _picks.Clear(); _picks.Add(id); DrawSide(); }
		};
		handle.PointerMoved += (object? _, PointerEventArgs e) =>
		{
			if (!down) return;
			Point now = e.GetPosition(_canvas);
			double dx = (now.X - start.X) / _k, dy = (now.Y - start.Y) / _k;
			if (!moved && Math.Abs(dx) + Math.Abs(dy) < 6 / Math.Max(0.05, _k)) return;
			moved = true;
			if (resize)
			{
				if (dock != null && OverlayDocks.LeafOf(dock, it.Panel.Id) is { CustomW: > 0 } own) own.CustomW = Math.Max(30, startW + dx);
				else if (dock != null) dock.Width = Math.Max(40, startDockW * Math.Max(40, startW + dx) / Math.Max(1, startW));
				else
				{
					double w = Math.Max(40, startW + dx);
					it.Scale = Math.Clamp(w / it.BaseW, it.Panel.MinScale, it.Panel.MaxScale);
					it.W = it.BaseW * it.Scale;
					it.H = it.BaseH * it.Scale;
				}
				Relayout();
			}
			else
			{
				// Dragging a panel out of its group takes it out; it carries on as a panel of its own.
				if (dock != null)
				{
					OverlayDocks.Remove(dock, it.Panel.Id, Base);
					Relayout();
					dock = null;
				}
				it.X = startX + dx;
				it.Y = startY + dy;
				Clamp(it);
			}
			Place();
			if (!resize) ShowHints(it);
		};
		handle.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
		{
			if (!down) return;
			down = false;
			e.Pointer.Capture(null);
			if (!moved) { Draw(); return; }
			if (resize)
			{
				if (DockOf(it.Panel.Id) is { } d) FitDock(d);
				Draw();
				Say(DockOf(it.Panel.Id) is { } g ? $"{g.Name}: {OverlayDocks.Bounds(g, Base).W:0} px wide." : $"{it.Panel.Name}: {it.Scale * 100:0}% ({it.W:0} × {it.H:0} px).");
				return;
			}
			string joined = DropPanel(it);
			Draw();
			Say(joined.Length > 0 ? joined : $"{it.Panel.Name} moved. Press Update Screen to put it there on the game.");
		};
	}

	/// <summary>Drag a group by its tab to move it, or its corner to size it.</summary>
	private void DragDock(Control handle, OverlayDock d, bool resize)
	{
		Point start = default;
		double startX = 0, startY = 0, startW = 0, handleX = 0, handleY = 0;
		bool down = false;
		handle.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed) return;
			e.Handled = true;
			down = true;
			start = e.GetPosition(_canvas);
			startX = d.X; startY = d.Y; startW = d.Width;
			handleX = Canvas.GetLeft(handle); handleY = Canvas.GetTop(handle);
			e.Pointer.Capture(handle);
		};
		handle.PointerMoved += (object? _, PointerEventArgs e) =>
		{
			if (!down) return;
			Point now = e.GetPosition(_canvas);
			double dx = (now.X - start.X) / _k, dy = (now.Y - start.Y) / _k;
			if (resize)
			{
				var b = OverlayDocks.Bounds(d, Base);
				double outer = Math.Max(1, b.W);
				d.Width = Math.Max(40, startW * (outer + dx) / outer);
			}
			else { d.X = startX + dx; d.Y = startY + dy; }
			Canvas.SetLeft(handle, handleX + now.X - start.X);
			Canvas.SetTop(handle, handleY + now.Y - start.Y);
			Relayout();
			Place();
		};
		handle.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
		{
			if (!down) return;
			down = false;
			e.Pointer.Capture(null);
			if (!resize) SnapDock(d);
			FitDock(d);
			Draw();
			var b = OverlayDocks.Bounds(d, Base);
			Say(resize ? $"{d.Name}: {b.W:0} × {b.H:0} px." : $"{d.Name} moved. Press Update Screen to put it there on the game.");
		};
	}

	/// <summary>Where a panel dropped now would join: a group's edge or a lone panel's, the nearest within reach; null if none.</summary>
	private (double Dist, OverlayDock? Dock, string? Target, DockSide Side, Item? Solo)? FindJoin(Item it)
	{
		(double Dist, OverlayDock? Dock, string? Target, DockSide Side, Item? Solo)? best = null;
		void Consider(double dist, OverlayDock? dock, string? target, DockSide side, Item? solo)
		{
			if (dist < JoinPx && (best == null || dist < best.Value.Dist)) best = (dist, dock, target, side, solo);
		}
		static bool Overlap(double a0, double a1, double b0, double b1) => Math.Min(a1, b1) - Math.Max(a0, b0) > Math.Min(a1 - a0, b1 - b0) * 0.25;
		void Edges(double x, double y, double w, double h, OverlayDock? dock, Item? solo)
		{
			if (Overlap(it.X, it.X + it.W, x, x + w))
			{
				Consider(Math.Abs(it.Y + it.H - y), dock, null, DockSide.Top, solo);
				Consider(Math.Abs(it.Y - (y + h)), dock, null, DockSide.Bottom, solo);
			}
			if (Overlap(it.Y, it.Y + it.H, y, y + h))
			{
				Consider(Math.Abs(it.X + it.W - x), dock, null, DockSide.Left, solo);
				Consider(Math.Abs(it.X - (x + w)), dock, null, DockSide.Right, solo);
			}
		}
		foreach (OverlayDock d in _docks.Where(d => d.Root != null))
		{
			var b = OverlayDocks.Bounds(d, Base);
			Edges(b.X, b.Y, b.W, b.H, d, null);
		}
		foreach (Item o in _items.Values.Where(o => o.Shown && o != it && DockOf(o.Panel.Id) == null)) Edges(o.X, o.Y, o.W, o.H, null, o);
		return best;
	}

	/// <summary>
	/// A panel dropped: if it's against a group's edge it joins that group there (over a whole row it spans the row; against
	/// one panel of a longer edge it joins just that panel); against a panel of its own, the two become a new group.
	/// Otherwise it just snaps to nearby edges. Returns what happened, or "".
	/// </summary>
	private string DropPanel(Item it)
	{
		ClearHints();
		string id = it.Panel.Id;
		double cx = it.X + it.W / 2, cy = it.Y + it.H / 2;
		static bool Overlap(double a0, double a1, double b0, double b1) => Math.Min(a1, b1) - Math.Max(a0, b0) > Math.Min(a1 - a0, b1 - b0) * 0.25;
		var best = FindJoin(it);
		if (best is not { } hit)
		{
			Snap(it);
			if (KeepOffDebugText(new List<Item> { it }) is var (dx, dy) && (dx != 0 || dy != 0)) { it.X += dx; it.Y += dy; return $"{it.Panel.Name} can't sit on the game's debug text (Uplink reads it), so it was moved just off it."; }
			return "";
		}
		if (hit.Solo is { } solo)
		{
			var dock = new OverlayDock { Id = NewId(), Name = NewName(), X = solo.X, Y = solo.Y, Width = solo.W, Root = DockNode.Leaf(solo.Panel.Id) };
			OverlayDocks.Insert(dock, null, hit.Side, id, Base);
			_docks.Add(dock);
			FitDock(dock);
			return $"{it.Panel.Name} and {solo.Panel.Name} are grouped as {dock.Name}: {(hit.Side is DockSide.Left or DockSide.Right ? "side by side, one height" : "stacked, one width")}.";
		}
		OverlayDock g = hit.Dock!;
		// Against just one panel of a longer edge: join that panel only.
		string? target = null;
		var at = OverlayDocks.Layout(g, Base);
		var b2 = OverlayDocks.Bounds(g, Base);
		var onEdge = at.Where(kv => hit.Side switch
		{
			DockSide.Top => Math.Abs(kv.Value.Y - b2.Y) < 1.5,
			DockSide.Bottom => Math.Abs(kv.Value.Y + kv.Value.H - (b2.Y + b2.H)) < 1.5,
			DockSide.Left => Math.Abs(kv.Value.X - b2.X) < 1.5,
			_ => Math.Abs(kv.Value.X + kv.Value.W - (b2.X + b2.W)) < 1.5
		}).ToList();
		var under = onEdge.Where(kv => hit.Side is DockSide.Top or DockSide.Bottom ? cx >= kv.Value.X && cx <= kv.Value.X + kv.Value.W : cy >= kv.Value.Y && cy <= kv.Value.Y + kv.Value.H).ToList();
		bool spansMore = onEdge.Count(kv => hit.Side is DockSide.Top or DockSide.Bottom ? Overlap(it.X, it.X + it.W, kv.Value.X, kv.Value.X + kv.Value.W) : Overlap(it.Y, it.Y + it.H, kv.Value.Y, kv.Value.Y + kv.Value.H)) > 1;
		if (onEdge.Count > 1 && under.Count == 1 && !spansMore) target = under[0].Key;
		OverlayDocks.Insert(g, target, hit.Side, id, Base);
		FitDock(g);
		string where = target != null ? $"beside {_items[target].Panel.Name}" : hit.Side is DockSide.Top or DockSide.Bottom ? "across the whole group" : "along the whole group";
		return $"{it.Panel.Name} joined {g.Name} {where}. Right-click ▸ Set Custom Width to give it a width of its own.";
	}

	/// <summary>A dropped panel's edges snap to nearby panel and screen edges (no joining).</summary>
	private void Snap(Item m)
	{
		double bestX = SnapPx, bestY = SnapPx, shiftX = 0, shiftY = 0;
		var others = _items.Values.Where(o => o.Shown && o != m).Select(o => (o.X, o.Y, o.W, o.H)).ToList();
		foreach (var (ox, oy, ow, oh) in others)
		{
			foreach (double d in new[] { ox - m.X, ox + ow - (m.X + m.W) }) if (Math.Abs(d) < bestX) { bestX = Math.Abs(d); shiftX = d; }
			foreach (double d in new[] { oy - m.Y, oy + oh - (m.Y + m.H) }) if (Math.Abs(d) < bestY) { bestY = Math.Abs(d); shiftY = d; }
		}
		foreach (double d in new[] { _area.X - m.X, _area.X + _area.W - (m.X + m.W), _game.W / 2 - (m.X + m.W / 2) }) if (Math.Abs(d) < bestX) { bestX = Math.Abs(d); shiftX = d; }
		foreach (double d in new[] { _area.Y - m.Y, _area.Y + _area.H - (m.Y + m.H) }) if (Math.Abs(d) < bestY) { bestY = Math.Abs(d); shiftY = d; }
		m.X += shiftX;
		m.Y += shiftY;
		Clamp(m);
	}

	// ───────────────────────── v2.1: hints while dragging (after IRIS by Niteb1rd): where a panel will join, or the lines it will snap to

	private readonly List<Control> _hints = new();
	private static readonly IBrush HintJoin = Fixed(0xFFFD904Cu);
	private static readonly IBrush HintSnap = Fixed(0xCC5CE1E6u);

	private void ClearHints()
	{
		foreach (Control c in _hints) _canvas.Children.Remove(c);
		_hints.Clear();
	}

	private void Hint(Control c)
	{
		c.IsHitTestVisible = false;
		_hints.Add(c);
		_canvas.Children.Add(c);
	}

	/// <summary>While a panel is dragged: an orange bar on the edge it will join, else dashed lines where it will snap.</summary>
	private void ShowHints(Item it)
	{
		ClearHints();
		if (FindJoin(it) is { } hit)
		{
			var (x, y, w, h) = hit.Solo is { } solo ? (solo.X, solo.Y, solo.W, solo.H) : OverlayDocks.Bounds(hit.Dock!, Base);
			(Point A, Point B) = hit.Side switch
			{
				DockSide.Top => (new Point(x, y), new Point(x + w, y)),
				DockSide.Bottom => (new Point(x, y + h), new Point(x + w, y + h)),
				DockSide.Left => (new Point(x, y), new Point(x, y + h)),
				_ => (new Point(x + w, y), new Point(x + w, y + h))
			};
			Hint(new Line { StartPoint = new Point(A.X * _k, A.Y * _k), EndPoint = new Point(B.X * _k, B.Y * _k), Stroke = HintJoin, StrokeThickness = 4, StrokeLineCap = PenLineCap.Round });
			return;
		}
		// The snap it would make: the same lines Snap() looks at.
		double bestX = SnapPx, bestY = SnapPx;
		double? lineX = null, lineY = null;
		void TryX(double line, double edge) { if (Math.Abs(line - edge) < bestX) { bestX = Math.Abs(line - edge); lineX = line; } }
		void TryY(double line, double edge) { if (Math.Abs(line - edge) < bestY) { bestY = Math.Abs(line - edge); lineY = line; } }
		foreach (Item o in _items.Values.Where(o => o.Shown && o != it))
		{
			TryX(o.X, it.X); TryX(o.X + o.W, it.X + it.W);
			TryY(o.Y, it.Y); TryY(o.Y + o.H, it.Y + it.H);
		}
		TryX(_area.X, it.X); TryX(_area.X + _area.W, it.X + it.W); TryX(_game.W / 2, it.X + it.W / 2);
		TryY(_area.Y, it.Y); TryY(_area.Y + _area.H, it.Y + it.H);
		var dash = new Avalonia.Collections.AvaloniaList<double> { 5, 4 };
		if (lineX is double lx) Hint(new Line { StartPoint = new Point(lx * _k, 0), EndPoint = new Point(lx * _k, _canvas.Height), Stroke = HintSnap, StrokeThickness = 1, StrokeDashArray = dash });
		if (lineY is double ly) Hint(new Line { StartPoint = new Point(0, ly * _k), EndPoint = new Point(_canvas.Width, ly * _k), Stroke = HintSnap, StrokeThickness = 1, StrokeDashArray = dash });
	}

	/// <summary>A moved group snaps its outline to the screen's edges and other panels' edges.</summary>
	private void SnapDock(OverlayDock d)
	{
		var b = OverlayDocks.Bounds(d, Base);
		var mine = d.Panels().ToHashSet();
		double bestX = SnapPx, bestY = SnapPx, shiftX = 0, shiftY = 0;
		foreach (Item o in _items.Values.Where(o => o.Shown && !mine.Contains(o.Panel.Id)))
		{
			foreach (double v in new[] { o.X - b.X, o.X + o.W - (b.X + b.W), o.X + o.W - b.X, o.X - (b.X + b.W) }) if (Math.Abs(v) < bestX) { bestX = Math.Abs(v); shiftX = v; }
			foreach (double v in new[] { o.Y - b.Y, o.Y + o.H - (b.Y + b.H), o.Y + o.H - b.Y, o.Y - (b.Y + b.H) }) if (Math.Abs(v) < bestY) { bestY = Math.Abs(v); shiftY = v; }
		}
		foreach (double v in new[] { _area.X - b.X, _area.X + _area.W - (b.X + b.W) }) if (Math.Abs(v) < bestX) { bestX = Math.Abs(v); shiftX = v; }
		foreach (double v in new[] { _area.Y - b.Y, _area.Y + _area.H - (b.Y + b.H) }) if (Math.Abs(v) < bestY) { bestY = Math.Abs(v); shiftY = v; }
		d.X += shiftX;
		d.Y += shiftY;
	}

	/// <summary>
	/// If these panels (one panel, or a group) end up on the debug text, the shortest move that takes them off it and keeps
	/// them on the screen; (0, 0) when they're clear or can't be moved clear.
	/// </summary>
	private (double Dx, double Dy) KeepOffDebugText(List<Item> group)
	{
		if (_zone is not { } z || group.Count == 0) return (0, 0);
		double minX = group.Min(i => i.X), minY = group.Min(i => i.Y), maxX = group.Max(i => i.X + i.W), maxY = group.Max(i => i.Y + i.H);
		if (!group.Any(i => OverlayPanels.Overlaps(new OverlayRect(i.X, i.Y, i.W, i.H), z))) return (0, 0);
		var moves = new List<(double Dx, double Dy)> { (z.X - maxX, 0), (z.X + z.W - minX, 0), (0, z.Y - maxY), (0, z.Y + z.H - minY) };
		var fits = moves.Where(m => minX + m.Dx >= _area.X && maxX + m.Dx <= _area.X + _area.W && minY + m.Dy >= _area.Y && maxY + m.Dy <= _area.Y + _area.H)
			.OrderBy(m => Math.Abs(m.Dx) + Math.Abs(m.Dy)).ToList();
		return fits.Count == 0 ? (0, 0) : fits[0];
	}

	/// <summary>Moves the boxes to their items' places during a drag (no full redraw).</summary>
	private void Place()
	{
		foreach (Item i in _items.Values.Where(i => i.Shown && i.Box != null))
		{
			Canvas.SetLeft(i.Box!, i.X * _k);
			Canvas.SetTop(i.Box!, i.Y * _k);
			i.Box!.Width = Math.Max(14, i.W * _k);
			i.Box.Height = Math.Max(14, i.H * _k);
		}
	}

	private void Clamp(Item i)
	{
		i.X = Math.Clamp(i.X, _area.X, Math.Max(_area.X, _area.X + _area.W - i.W));
		i.Y = Math.Clamp(i.Y, _area.Y, Math.Max(_area.Y, _area.Y + _area.H - i.H));
	}

	// ───────────────────────── side: selected panel, groups, library

	private void DrawSide()
	{
		_selected.Children.Clear();
		var picked = _picks.Where(p => _items.TryGetValue(p, out var x) && x.Shown).ToList();
		if (picked.Count > 1)
		{
			_selected.Children.Add(new TextBlock { Text = $"{picked.Count} panels picked", FontSize = 15.5, FontWeight = FontWeight.Bold });
			_selected.Children.Add(new TextBlock { Text = string.Join(", ", picked.Select(p => _items[p].Panel.Name)), FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
			Button group = new Button { Content = "Group Them (Ctrl+G)" };
			group.Classes.Add("accent");
			group.Click += (object? _, RoutedEventArgs _) => GroupPicked();
			Button clear = new Button { Content = "Clear Picks" };
			clear.Click += (object? _, RoutedEventArgs _) => { _picks.Clear(); _pick = null; Draw(); };
			_selected.Children.Add(new WrapPanel { Children = { Spaced(group), Spaced(clear) } });
		}
		else if (_pick == null || !_items.TryGetValue(_pick, out var it) || !it.Shown)
		{
			_selected.Children.Add(new TextBlock { Text = "Click a panel in the preview. Ctrl+click to pick several.", Foreground = Muted, TextWrapping = TextWrapping.Wrap });
		}
		else
		{
			OverlayDock? dock = DockOf(it.Panel.Id);
			_selected.Children.Add(new TextBlock { Text = it.Panel.Name, FontSize = 15.5, FontWeight = FontWeight.Bold });
			_selected.Children.Add(new TextBlock { Text = it.Panel.What, FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
			if (it.Panel.Problem() is { } problem) _selected.Children.Add(new TextBlock { Text = "⚠ " + problem, FontSize = 12.0, Foreground = Warn, TextWrapping = TextWrapping.Wrap });
			if (dock == null)
			{
				Slider size = new Slider { Minimum = it.Panel.MinScale * 100, Maximum = it.Panel.MaxScale * 100, Value = it.Scale * 100, HorizontalAlignment = HorizontalAlignment.Stretch };
				TextBlock sizeText = new TextBlock { Text = $"{it.Scale * 100:0}%", VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Right, Width = 46 };
				size.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
				{
					if (e.Property != RangeBase.ValueProperty) return;
					it.Scale = size.Value / 100.0;
					it.W = it.BaseW * it.Scale;
					it.H = it.BaseH * it.Scale;
					Clamp(it);
					sizeText.Text = $"{it.Scale * 100:0}%";
					Place();
				};
				_selected.Children.Add(SliderRow("Size", size, sizeText));
			}
			else
			{
				// In a group, the slider sizes the whole group (the panel follows it).
				var b = OverlayDocks.Bounds(dock, Base);
				Slider width = new Slider { Minimum = 80, Maximum = Math.Max(400, _area.W), Value = Math.Clamp(b.W, 80, Math.Max(400, _area.W)), HorizontalAlignment = HorizontalAlignment.Stretch };
				TextBlock widthText = new TextBlock { Text = $"{b.W:0}", VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Right, Width = 46 };
				width.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
				{
					if (e.Property != RangeBase.ValueProperty) return;
					var now = OverlayDocks.Bounds(dock, Base);
					if (now.W > 0) dock.Width *= width.Value / now.W;
					Relayout();
					widthText.Text = $"{width.Value:0}";
					Place();
				};
				_selected.Children.Add(new TextBlock { Text = $"In {dock.Name} · {(dock.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? "side by side" : "stacked")}" + (OverlayDocks.LeafOf(dock, it.Panel.Id)?.CustomW is > 0 ? " · own width" : ""), FontSize = 12.0, Foreground = Accent, TextWrapping = TextWrapping.Wrap });
				_selected.Children.Add(SliderRow("Group", width, widthText));
			}
			WrapPanel acts = new WrapPanel { Orientation = Orientation.Horizontal };
			Button hide = new Button { Content = "Del" };
			ToolTip.SetTip(hide, "Take it off the screen (Update Screen to make it so on the game)");
			hide.Click += (object? _, RoutedEventArgs _) => Hide(it);
			acts.Children.Add(Spaced(hide));
			if (dock != null)
			{
				Button outOf = new Button { Content = "Remove from Group" };
				string id = it.Panel.Id;
				outOf.Click += (object? _, RoutedEventArgs _) => TakeOut(id, nudge: true);
				acts.Children.Add(Spaced(outOf));
			}
			Button refresh = new Button { Content = "↻ Refresh" };
			ToolTip.SetTip(refresh, "Close and remake this panel on the game");
			refresh.Click += (object? _, RoutedEventArgs _) => { OverlayPanels.Refresh(it.Panel.Id); Say($"{it.Panel.Name} remade."); };
			acts.Children.Add(Spaced(refresh));
			_selected.Children.Add(acts);
		}

		DrawGroups();
		DrawLibrary();
	}

	private static Control Spaced(Control c)
	{
		c.Margin = new Thickness(0, 0, 8, 6);
		return c;
	}

	private static Grid SliderRow(string label, Slider slider, TextBlock value)
	{
		// Label, slider, value: the slider takes what's left, so the value always stays inside the panel.
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("48,*,Auto") };
		row.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });
		Grid.SetColumn(slider, 1);
		row.Children.Add(slider);
		Grid.SetColumn(value, 2);
		row.Children.Add(value);
		return row;
	}

	/// <summary>The Groups list: new group, and each group's name, stacking, panels (Remove first) and Add a Panel.</summary>
	private void DrawGroups()
	{
		_groups.Children.Clear();
		Button make = new Button { Content = _picks.Count > 0 ? "New Group from Picked" : "New Group" };
		make.Classes.Add("accent");
		ToolTip.SetTip(make, "Ctrl+click panels in the preview first to start the group with them, or make an empty one and add panels below.");
		make.Click += (object? _, RoutedEventArgs _) =>
		{
			if (_picks.Count > 0 || _pick != null) { GroupPicked(); return; }
			_docks.Add(new OverlayDock { Id = NewId(), Name = NewName(), X = _area.X + _area.W / 3, Y = _area.Y + _area.H / 3, Width = 300 });
			Draw();
			Say("New empty group - add panels to it below.");
		};
		_groups.Children.Add(new StackPanel { Spacing = 4, Children = { make, new TextBlock { Text = "A group keeps its panels together on the game: stacked they share one width, side by side one height. Each panel can be in one group.", FontSize = 11.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap } } });
		foreach (OverlayDock d in _docks.ToList())
		{
			OverlayDock dock = d;
			StackPanel g = new StackPanel { Spacing = 6.0, Margin = new Thickness(0, 6, 0, 0) };
			TextBox name = new TextBox { Text = d.Name, MaxLength = 40, MinWidth = 150 };
			name.LostFocus += (object? _, RoutedEventArgs _) =>
			{
				string n = (name.Text ?? "").Trim();
				if (n.Length > 0 && n != dock.Name) { dock.Name = n; Draw(); }
			};
			name.KeyDown += (object? _, KeyEventArgs e) => { if (e.Key == Key.Enter) { string n = (name.Text ?? "").Trim(); if (n.Length > 0) { dock.Name = n; Draw(); } } };
			ComboBox stack = new ComboBox { Items = { "Stacked", "Side by Side" }, SelectedIndex = d.Root is { IsPanel: false, Dir: OverlayDocks.Horizontal } ? 1 : 0, IsEnabled = d.Root is { IsPanel: false } };
			stack.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
			{
				string want = stack.SelectedIndex == 1 ? OverlayDocks.Horizontal : OverlayDocks.Vertical;
				if (dock.Root is { IsPanel: false } r && r.Dir != want) FlipDock(dock);
			};
			Button ungroup = new Button { Content = "Ungroup" };
			ungroup.Click += (object? _, RoutedEventArgs _) =>
			{
				if (dock.Root == null) { _docks.Remove(dock); Draw(); Say($"{dock.Name} removed."); return; }
				Ungroup(dock.Panels().ToList());
			};
			g.Children.Add(new WrapPanel { Children = { Spaced(name), Spaced(stack), Spaced(ungroup) } });
			foreach (string pid in d.Panels())
			{
				string id = pid;
				Button remove = new Button { Content = "Remove", FontSize = 11.0, Padding = new Thickness(6, 2) };
				remove.Click += (object? _, RoutedEventArgs _) => TakeOut(id, nudge: true);
				Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
				row.Children.Add(remove);
				TextBlock label = new TextBlock { Text = _items[id].Panel.Name + (OverlayDocks.LeafOf(dock, id)?.CustomW is > 0 ? " · own width" : ""), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
				Grid.SetColumn(label, 1);
				row.Children.Add(label);
				g.Children.Add(row);
			}
			if (d.Root == null) g.Children.Add(new TextBlock { Text = "Empty - add panels below.", FontSize = 11.0, Foreground = Muted });
			ComboBox add = new ComboBox { PlaceholderText = "Add a panel…", MinWidth = 220 };
			var choices = _items.Values.Where(i => !dock.Has(i.Panel.Id)).OrderBy(i => DockOf(i.Panel.Id) != null).ThenBy(i => i.Panel.Name).ToList();
			foreach (Item i in choices) add.Items.Add(i.Panel.Name + (DockOf(i.Panel.Id) is { } other ? $" (from {other.Name})" : !i.Shown ? " (not on screen)" : ""));
			add.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (add.SelectedIndex >= 0) AddToDock(dock, choices[add.SelectedIndex].Panel.Id); };
			g.Children.Add(add);
			_groups.Children.Add(new Border { BorderBrush = Fixed(0x335CE1E6u), BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 4, 0, 0), Child = g });
		}
	}

	private void DrawLibrary()
	{
		_library.Children.Clear();
		foreach (Item i in _items.Values)
		{
			// The button first (it stays at the left): Add puts a panel on the preview, Del takes it off (v1.4.2).
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
			Item item = i;
			Button b = new Button { Content = i.Shown ? "Del" : "Add", Width = 56, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 12, 0) };
			ToolTip.SetTip(b, i.Shown ? "Take it off the screen (Update Screen to make it so on the game)" : "Put it on the screen, then drag it where you want it");
			if (!i.Shown) b.Classes.Add("accent");
			b.Click += (object? _, RoutedEventArgs _) =>
			{
				if (item.Shown) { Hide(item); return; }
				item.Shown = true;
				Clamp(item);
				_pick = item.Panel.Id;
				_picks.Clear();
				_picks.Add(item.Panel.Id);
				Draw();
				Say($"{item.Panel.Name} added - drag it where you want it (against a group to join it), then Update Screen.");
			};
			row.Children.Add(b);
			string where = DockOf(i.Panel.Id) is { } d ? " · in " + d.Name : i.Shown ? " · on screen" : "";
			StackPanel words = new StackPanel
			{
				Spacing = 2.0,
				Children =
				{
					new TextBlock { Text = i.Panel.Name + where, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
					new TextBlock { Text = i.Panel.What, FontSize = 11.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap }
				}
			};
			Grid.SetColumn(words, 1);
			row.Children.Add(words);
			_library.Children.Add(row);
		}
	}

	// ───────────────────────── apply

	private void Apply()
	{
		Relayout();
		foreach (Item i in _items.Values)
		{
			if (i.Panel.GetShown() != i.Shown) i.Panel.SetShown(i.Shown);
			if (i.Shown) i.Panel.Place(Math.Round(i.X), Math.Round(i.Y), i.Scale);
		}
		OverlayDocks.Save(_docks);
		int shown = _items.Values.Count(i => i.Shown);
		int grouped = _docks.Sum(d => d.Panels().Count());
		Say($"Applied: {shown} panel{(shown == 1 ? "" : "s")} placed on the game" + (grouped > 0 ? $", {grouped} of them in {_docks.Count(d => d.Root != null)} group{(_docks.Count(d => d.Root != null) == 1 ? "" : "s")}" : "")
			+ (_game.Found ? "." : " (they line up with Star Citizen's window when it runs)."));
	}
}
