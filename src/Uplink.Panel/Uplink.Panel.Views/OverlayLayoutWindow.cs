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
/// drag its corner to size it. Panels snap to each other and to the screen's edges; two panels that end up edge to edge are
/// joined into one block that moves together (hover the joint and press ✂ to split them again). Hide panels, or add them
/// back from the library. Apply puts the real panels where the preview shows them.
/// </summary>
public sealed class OverlayLayoutWindow : Window
{
	private static OverlayLayoutWindow? _open;

	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Accent = UiTheme.Brush(0xFF03B4C9u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFB347u);

	/// <summary>The preview is the game's screen: it stays dark in the light look too.</summary>
	private static IBrush Fixed(uint argb) => new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromUInt32(argb));

	/// <summary>How close (in game pixels) an edge must come to another to snap to it.</summary>
	private const double SnapPx = 18.0;

	private sealed class Item
	{
		public required OverlayPanel Panel;
		public double X, Y, W, H, Scale, BaseW, BaseH;
		public bool Shown;
		public Border? Box;
	}

	private readonly ShellViewModel _shell;
	private readonly Dictionary<string, Item> _items = new(StringComparer.Ordinal);
	private readonly HashSet<(string, string)> _joins = new();
	private readonly Canvas _canvas = new Canvas { ClipToBounds = true };
	private readonly Border _frame = new Border { BorderThickness = new Thickness(1.0), CornerRadius = new CornerRadius(6.0), ClipToBounds = true };
	private readonly StackPanel _library = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _selected = new StackPanel { Spacing = 8.0 };
	private readonly TextBlock _gameLine = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private (double X, double Y, double W, double H, bool Found) _game;
	/// <summary>The debug text Co-Driver reads (game-relative): no panel may sit on it.</summary>
	private OverlayRect? _zone;
	/// <summary>The panel area: the screen inside the edge buffer. Panels stay in it.</summary>
	private OverlayRect _area;
	private double _k = 0.4;
	private string? _pick;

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
		Title = "Co-Driver · Configure Screen Overlay";
		// Fits small screens too (the preview scales; the side column stays readable).
		Width = Math.Min(1180.0, Math.Max(900.0, screen.W * 0.92));
		Height = Math.Min(760.0, Math.Max(560.0, screen.H * 0.9));
		MinWidth = 900.0;
		MinHeight = 560.0;
		_game = OverlayPanels.Game(shell, screen);
		Load(screen);

		_frame.Background = Fixed(0xFF060C0Eu);
		_frame.BorderBrush = Fixed(0xFF1E3A40u);
		_frame.Child = _canvas;
		_frame.SizeChanged += (object? _, SizeChangedEventArgs _) => Draw();

		Button apply = new Button { Content = "Update Screen", Padding = new Thickness(16.0, 6.0) };
		apply.Classes.Add("accent");
		apply.Click += (object? _, RoutedEventArgs _) => Apply();
		Button revert = new Button { Content = "Undo changes" };
		revert.Click += (object? _, RoutedEventArgs _) => { Load(screen); Draw(); Say("Back to how the panels are on the game now."); };
		Button close = new Button { Content = "Close" };
		close.Click += (object? _, RoutedEventArgs _) => Close();

		StackPanel left = new StackPanel { Spacing = 8.0 };
		left.Children.Add(new TextBlock { Text = "YOUR SCREEN", Classes = { "section" } });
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
		Button onScreen = new Button { Content = "Bring all panels onto the screen" };
		ToolTip.SetTip(onScreen, "Moves any panel that's off the edge back on, keeping its size. Then Update Screen.");
		onScreen.Click += (object? _, RoutedEventArgs _) =>
		{
			int moved = 0;
			foreach (Item i in _items.Values.Where(i => i.Shown))
			{
				double nx = Math.Clamp(i.X, _area.X, Math.Max(_area.X, _area.X + _area.W - i.W)), ny = Math.Clamp(i.Y, _area.Y, Math.Max(_area.Y, _area.Y + _area.H - i.H));
				if (Math.Abs(nx - i.X) < 0.5 && Math.Abs(ny - i.Y) < 0.5) continue;
				i.X = nx; i.Y = ny; moved++;
			}
			Draw();
			Say(moved == 0 ? "Every panel is already on the screen." : $"{moved} panel{(moved == 1 ? "" : "s")} brought back on. Press Update Screen to put them there on the game.");
		};
		left.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = "Monitor size", VerticalAlignment = VerticalAlignment.Center }, size, onScreen } });
		Grid leftGrid = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto,Auto"), Margin = new Thickness(16.0, 14.0, 8.0, 14.0) };
		leftGrid.Children.Add(left);
		Grid.SetRow(_frame, 1);
		_frame.Margin = new Thickness(0.0, 8.0);
		leftGrid.Children.Add(_frame);
		TextBlock help = new TextBlock
		{
			Text = "Drag a panel to move it · drag its corner ◢ to size it · the red box is the debug text Co-Driver reads, so panels are kept off it · panels snap to each other and to the edges · panels that end up edge to edge join into one block (hover the joint and press ✂ to split) · click a panel to select it.",
			FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap
		};
		Grid.SetRow(help, 2);
		leftGrid.Children.Add(help);
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Margin = new Thickness(0.0, 10.0, 0.0, 0.0), Children = { apply, revert, close } };
		StackPanel bottom = new StackPanel { Spacing = 6.0, Children = { buttons, _status } };
		Grid.SetRow(bottom, 3);
		leftGrid.Children.Add(bottom);

		StackPanel right = new StackPanel { Spacing = 14.0, Margin = new Thickness(8.0, 14.0, 16.0, 14.0) };
		right.Children.Add(Card("SELECTED", _selected));
		right.Children.Add(Card("PANEL LIBRARY", _library));
		ScrollViewer rightScroll = new ScrollViewer { Content = right, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };

		Grid root = new Grid { ColumnDefinitions = new ColumnDefinitions("*,300") };
		root.Children.Add(leftGrid);
		Grid.SetColumn(rightScroll, 1);
		root.Children.Add(rightScroll);
		Content = root;
		Opened += (object? _, EventArgs _) => Draw();
	}

	private static Border Card(string title, Control body)
	{
		Border b = RouteBarLook.Panel();
		b.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = title, Classes = { "section" } }, body } };
		return b;
	}

	private void Say(string text) => _status.Text = text;

	// ───────────────────────── model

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
		_joins.Clear();
		foreach (List<string> g in OverlayPanels.LoadGroups())
			for (int i = 0; i < g.Count; i++)
				for (int j = i + 1; j < g.Count; j++)
					if (_items.ContainsKey(g[i]) && _items.ContainsKey(g[j])) _joins.Add(Pair(g[i], g[j]));
		_gameLine.Text = _game.Found
			? $"Star Citizen's window: {_game.W:0} × {_game.H:0}. The preview is to scale."
			: $"Star Citizen isn't running, so this is your main screen ({_game.W:0} × {_game.H:0}). Panels sit relative to the game's window once it runs.";
	}

	private static (string, string) Pair(string a, string b) => string.CompareOrdinal(a, b) < 0 ? (a, b) : (b, a);

	/// <summary>Everything joined to this panel, directly or through others.</summary>
	private HashSet<string> GroupOf(string id)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal) { id };
		var todo = new Stack<string>();
		todo.Push(id);
		while (todo.Count > 0)
		{
			string at = todo.Pop();
			foreach (var (a, b) in _joins)
			{
				string? other = a == at ? b : b == at ? a : null;
				if (other != null && _items.TryGetValue(other, out var it) && it.Shown && seen.Add(other)) todo.Push(other);
			}
		}
		return seen;
	}

	// ───────────────────────── drawing

	private void Draw()
	{
		double fw = _frame.Bounds.Width - 2, fh = _frame.Bounds.Height - 2;
		if (fw < 50 || fh < 50) return;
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
				Child = new TextBlock { Text = "party / team markers in focus", FontSize = 10.0, Foreground = Fixed(0xCCFFFFFFu), Margin = new Thickness(4.0, 2.0) }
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
				Child = new TextBlock { Text = "DEBUG TEXT · keep clear", FontSize = 10.0, Foreground = Fixed(0xFFFFB3BAu), Margin = new Thickness(4.0, 2.0), TextTrimming = TextTrimming.CharacterEllipsis },
				IsHitTestVisible = false
			};
			ToolTip.SetTip(zone, "Co-Driver reads your position from the game's debug text here. Panels can't go on it.");
			Canvas.SetLeft(zone, z.X * _k);
			Canvas.SetTop(zone, z.Y * _k);
			_canvas.Children.Add(zone);
		}
		foreach (Item it in _items.Values.Where(i => i.Shown)) _canvas.Children.Add(BoxFor(it));
		foreach (var (a, b) in _joins.ToList()) if (Joint(a, b) is { } joint) _canvas.Children.Add(joint);
		DrawSide();
	}

	private Border BoxFor(Item it)
	{
		bool picked = it.Panel.Id == _pick;
		bool joined = _joins.Any(j => j.Item1 == it.Panel.Id || j.Item2 == it.Panel.Id);
		string? problem = it.Panel.Problem();
		TextBlock name = new TextBlock { Text = it.Panel.Name, FontWeight = FontWeight.Bold, FontSize = Math.Clamp(13 * _k / 0.45, 9, 14), Foreground = Brushes.White, TextTrimming = TextTrimming.CharacterEllipsis };
		TextBlock size = new TextBlock { Text = $"{it.W:0}×{it.H:0}" + (problem != null ? "  ⚠" : ""), FontSize = 10.0, Foreground = problem != null ? Fixed(0xFFFFB347u) : Fixed(0xAACFE9F5u) };
		if (problem != null) ToolTip.SetTip(size, "Missing: " + problem);
		Border grip = new Border { Width = 12, Height = 12, Background = Fixed(picked ? 0xFFFF914Du : 0xFF03B4C9u), CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Cursor = new Cursor(StandardCursorType.BottomRightCorner) };
		ToolTip.SetTip(grip, "Drag to size the " + it.Panel.Name);
		Grid inner = new Grid();
		inner.Children.Add(new StackPanel { Margin = new Thickness(6.0, 4.0), Spacing = 1.0, Children = { name, size } });
		inner.Children.Add(grip);
		Border box = new Border
		{
			Width = Math.Max(14, it.W * _k),
			Height = Math.Max(14, it.H * _k),
			Background = Fixed(picked ? 0xCC0E3A40u : 0xB00A1618u),
			BorderBrush = Fixed(picked ? 0xFFFF914Du : joined ? 0xFF5CE1E6u : 0xFF03B4C9u),
			BorderThickness = new Thickness(picked ? 2 : 1.5),
			CornerRadius = new CornerRadius(joined ? 0 : 4),
			Cursor = new Cursor(StandardCursorType.SizeAll),
			Child = inner
		};
		Canvas.SetLeft(box, it.X * _k);
		Canvas.SetTop(box, it.Y * _k);
		it.Box = box;
		Drag(box, it, resize: false);
		Drag(grip, it, resize: true);
		box.ContextMenu = PanelMenu(it, joined);
		return box;
	}

	/// <summary>Right-click a panel in the preview (v1.4.2): select it, Del, split it from the panels it's joined to, size it back to 100 %, centre it, remake it on the game.</summary>
	private ContextMenu PanelMenu(Item it, bool joined)
	{
		var items = new List<object>();
		void Add(string header, bool enabled, Action act)
		{
			MenuItem m = new MenuItem { Header = header, IsEnabled = enabled };
			m.Click += (object? _, RoutedEventArgs _) => act();
			items.Add(m);
		}
		items.Add(new MenuItem { Header = it.Panel.Name, IsEnabled = false });
		items.Add(new Separator());
		Add("Select", true, () => { _pick = it.Panel.Id; Draw(); });
		Add("Size 100 %", it.Scale != 1 && it.BaseW > 0, () =>
		{
			it.Scale = 1;
			it.W = it.BaseW;
			it.H = it.BaseH;
			Clamp(it);
			_pick = it.Panel.Id;
			Draw();
			Say($"{it.Panel.Name} back to 100 % - Update Screen to make it so on the game.");
		});
		Add("Centre on Screen", !joined, () =>
		{
			it.X = _area.X + (_area.W - it.W) / 2;
			it.Y = _area.Y + (_area.H - it.H) / 2;
			Clamp(it);
			_pick = it.Panel.Id;
			Draw();
			Say($"{it.Panel.Name} centred - Update Screen to make it so on the game.");
		});
		Add("Split from All", joined, () => { _joins.RemoveWhere(j => j.Item1 == it.Panel.Id || j.Item2 == it.Panel.Id); Draw(); Say($"{it.Panel.Name} is on its own again."); });
		Add("Refresh on the Game", true, () => { OverlayPanels.Refresh(it.Panel.Id); Say($"{it.Panel.Name} remade."); });
		items.Add(new Separator());
		Add("Del", true, () =>
		{
			it.Shown = false;
			_joins.RemoveWhere(j => j.Item1 == it.Panel.Id || j.Item2 == it.Panel.Id);
			if (_pick == it.Panel.Id) _pick = null;
			Draw();
			Say($"{it.Panel.Name} removed - Update Screen to take it off the game.");
		});
		return new ContextMenu { ItemsSource = items };
	}

	/// <summary>The ✂ on a joint between two joined panels (shows on hover).</summary>
	private Control? Joint(string a, string b)
	{
		if (!_items.TryGetValue(a, out var p) || !_items.TryGetValue(b, out var q) || !p.Shown || !q.Shown) return null;
		Point? at = null;
		if (Near(p.X + p.W, q.X)) at = new Point(q.X, Mid(p.Y, p.Y + p.H, q.Y, q.Y + q.H));
		else if (Near(q.X + q.W, p.X)) at = new Point(p.X, Mid(p.Y, p.Y + p.H, q.Y, q.Y + q.H));
		else if (Near(p.Y + p.H, q.Y)) at = new Point(Mid(p.X, p.X + p.W, q.X, q.X + q.W), q.Y);
		else if (Near(q.Y + q.H, p.Y)) at = new Point(Mid(p.X, p.X + p.W, q.X, q.X + q.W), p.Y);
		if (at is not { } pt) return null;
		Button split = new Button { Content = "✂ Split", FontSize = 10.0, Padding = new Thickness(5.0, 1.0), Opacity = 0.35 };
		ToolTip.SetTip(split, $"Split {p.Panel.Name} from {q.Panel.Name}");
		split.PointerEntered += (object? _, PointerEventArgs _) => split.Opacity = 1.0;
		split.PointerExited += (object? _, PointerEventArgs _) => split.Opacity = 0.35;
		split.Click += (object? _, RoutedEventArgs _) =>
		{
			_joins.Remove(Pair(a, b));
			// Nudge the second apart so it is plainly separate.
			if (Near(p.X + p.W, q.X)) q.X += 12; else if (Near(q.X + q.W, p.X)) q.X -= 12;
			else if (Near(p.Y + p.H, q.Y)) q.Y += 12; else q.Y -= 12;
			Clamp(q);
			Draw();
			Say($"{p.Panel.Name} and {q.Panel.Name} are separate again.");
		};
		split.Measure(Size.Infinity);
		Canvas.SetLeft(split, pt.X * _k - split.DesiredSize.Width / 2);
		Canvas.SetTop(split, pt.Y * _k - split.DesiredSize.Height / 2);
		return split;
	}

	private static bool Near(double a, double b) => Math.Abs(a - b) < 1.5;

	private static double Mid(double a0, double a1, double b0, double b1) => (Math.Max(a0, b0) + Math.Min(a1, b1)) / 2;

	// ───────────────────────── dragging, sizing, snapping, joining

	private void Drag(Control handle, Item it, bool resize)
	{
		Point start = default;
		Dictionary<string, (double X, double Y)> from = new();
		double startW = 0;
		bool down = false;
		handle.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed) return;
			e.Handled = true;
			down = true;
			start = e.GetPosition(_canvas);
			from = GroupOf(it.Panel.Id).ToDictionary(id => id, id => (_items[id].X, _items[id].Y));
			startW = it.W;
			e.Pointer.Capture(handle);
			if (_pick != it.Panel.Id) { _pick = it.Panel.Id; DrawSide(); }
		};
		handle.PointerMoved += (object? _, PointerEventArgs e) =>
		{
			if (!down) return;
			Point now = e.GetPosition(_canvas);
			double dx = (now.X - start.X) / _k, dy = (now.Y - start.Y) / _k;
			if (resize)
			{
				double w = Math.Max(40, startW + dx);
				it.Scale = Math.Clamp(w / it.BaseW, it.Panel.MinScale, it.Panel.MaxScale);
				it.W = it.BaseW * it.Scale;
				it.H = it.BaseH * it.Scale;
			}
			else
			{
				foreach (var (id, p) in from) { _items[id].X = p.X + dx; _items[id].Y = p.Y + dy; }
				ClampGroup(from.Keys);
			}
			Place();
		};
		handle.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
		{
			if (!down) return;
			down = false;
			e.Pointer.Capture(null);
			string joinedTo = SnapAndJoin(it);
			bool pushed = KeepOffDebugText(it);
			Draw();
			if (pushed) { Say($"{it.Panel.Name} can't sit on the game's debug text (Co-Driver reads it), so it was moved just off it."); return; }
			Say(joinedTo.Length > 0 ? $"{it.Panel.Name} snapped to {joinedTo} and joined it - they move together now. Hover the joint for ✂ Split."
				: resize ? $"{it.Panel.Name}: {it.Scale * 100:0}% ({it.W:0} × {it.H:0} px)." : $"{it.Panel.Name} moved. Press Update Screen to put it there on the game.");
		};
	}

	/// <summary>
	/// If the dragged panel (and anything joined to it) ends up on the debug text, moves the block the shortest way off it
	/// that stays on the screen. Returns true when it moved.
	/// </summary>
	private bool KeepOffDebugText(Item it)
	{
		if (_zone is not { } z) return false;
		var group = GroupOf(it.Panel.Id).Select(id => _items[id]).Where(i => i.Shown).ToList();
		if (group.Count == 0) return false;
		double minX = group.Min(i => i.X), minY = group.Min(i => i.Y), maxX = group.Max(i => i.X + i.W), maxY = group.Max(i => i.Y + i.H);
		if (!group.Any(i => OverlayPanels.Overlaps(new OverlayRect(i.X, i.Y, i.W, i.H), z))) return false;
		var moves = new List<(double Dx, double Dy)>
		{
			(z.X - maxX, 0), (z.X + z.W - minX, 0), (0, z.Y - maxY), (0, z.Y + z.H - minY)
		};
		var fits = moves.Where(m => minX + m.Dx >= _area.X && maxX + m.Dx <= _area.X + _area.W && minY + m.Dy >= _area.Y && maxY + m.Dy <= _area.Y + _area.H)
			.OrderBy(m => Math.Abs(m.Dx) + Math.Abs(m.Dy)).ToList();
		if (fits.Count == 0) return false;
		var (dx, dy) = fits[0];
		foreach (Item i in group) { i.X += dx; i.Y += dy; }
		return true;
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

	private void ClampGroup(IEnumerable<string> ids)
	{
		var list = ids.Select(id => _items[id]).ToList();
		double minX = list.Min(i => i.X), minY = list.Min(i => i.Y), maxX = list.Max(i => i.X + i.W), maxY = list.Max(i => i.Y + i.H);
		double ax = _area.X, ay = _area.Y, ar = _area.X + _area.W, ab = _area.Y + _area.H;
		double sx = minX < ax ? ax - minX : maxX > ar ? ar - maxX : 0;
		double sy = minY < ay ? ay - minY : maxY > ab ? ab - maxY : 0;
		foreach (Item i in list) { i.X += sx; i.Y += sy; }
	}

	/// <summary>
	/// After a drop: the dragged block's edges snap to the nearest panel edge (or screen edge) within reach. A panel left edge
	/// to edge with another, overlapping along that edge, joins it. Returns the name of what it joined, or "".
	/// </summary>
	private string SnapAndJoin(Item it)
	{
		var group = GroupOf(it.Panel.Id);
		var mine = group.Select(id => _items[id]).ToList();
		var others = _items.Values.Where(o => o.Shown && !group.Contains(o.Panel.Id)).ToList();
		double bestX = SnapPx, bestY = SnapPx, shiftX = 0, shiftY = 0;
		foreach (Item m in mine)
		{
			foreach (Item o in others)
			{
				bool vOverlap = m.Y < o.Y + o.H && o.Y < m.Y + m.H;
				bool hOverlap = m.X < o.X + o.W && o.X < m.X + m.W;
				foreach (double d in new[] { o.X + o.W - m.X, o.X - (m.X + m.W), o.X - m.X, o.X + o.W - (m.X + m.W) })
					if (Math.Abs(d) < bestX && (vOverlap || Math.Abs(m.Y + m.H - o.Y) < SnapPx || Math.Abs(o.Y + o.H - m.Y) < SnapPx)) { bestX = Math.Abs(d); shiftX = d; }
				foreach (double d in new[] { o.Y + o.H - m.Y, o.Y - (m.Y + m.H), o.Y - m.Y, o.Y + o.H - (m.Y + m.H) })
					if (Math.Abs(d) < bestY && (hOverlap || Math.Abs(m.X + m.W - o.X) < SnapPx || Math.Abs(o.X + o.W - m.X) < SnapPx)) { bestY = Math.Abs(d); shiftY = d; }
			}
			foreach (double d in new[] { _area.X - m.X, _area.X + _area.W - (m.X + m.W) }) if (Math.Abs(d) < bestX) { bestX = Math.Abs(d); shiftX = d; }
			foreach (double d in new[] { _area.Y - m.Y, _area.Y + _area.H - (m.Y + m.H) }) if (Math.Abs(d) < bestY) { bestY = Math.Abs(d); shiftY = d; }
		}
		foreach (Item m in mine) { m.X += shiftX; m.Y += shiftY; }
		ClampGroup(group);

		var joined = new List<string>();
		foreach (Item m in mine)
			foreach (Item o in others)
			{
				bool side = (Near(m.X + m.W, o.X) || Near(o.X + o.W, m.X)) && m.Y < o.Y + o.H - 4 && o.Y < m.Y + m.H - 4;
				bool stack = (Near(m.Y + m.H, o.Y) || Near(o.Y + o.H, m.Y)) && m.X < o.X + o.W - 4 && o.X < m.X + m.W - 4;
				if ((side || stack) && _joins.Add(Pair(m.Panel.Id, o.Panel.Id))) joined.Add(o.Panel.Name);
			}
		return string.Join(", ", joined.Distinct());
	}

	// ───────────────────────── side: selected panel, library

	private void DrawSide()
	{
		_selected.Children.Clear();
		if (_pick == null || !_items.TryGetValue(_pick, out var it) || !it.Shown)
		{
			_selected.Children.Add(new TextBlock { Text = "Click a panel in the preview.", Foreground = Muted });
		}
		else
		{
			_selected.Children.Add(new TextBlock { Text = it.Panel.Name, FontSize = 15.0, FontWeight = FontWeight.Bold });
			_selected.Children.Add(new TextBlock { Text = it.Panel.What, FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
			if (it.Panel.Problem() is { } problem) _selected.Children.Add(new TextBlock { Text = "⚠ " + problem, FontSize = 12.0, Foreground = Warn, TextWrapping = TextWrapping.Wrap });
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
			// Label, slider, value: the slider takes what's left, so the % always stays inside the panel.
			Grid sizeRow = new Grid { ColumnDefinitions = new ColumnDefinitions("40,*,Auto") };
			sizeRow.Children.Add(new TextBlock { Text = "Size", VerticalAlignment = VerticalAlignment.Center });
			Grid.SetColumn(size, 1);
			sizeRow.Children.Add(size);
			Grid.SetColumn(sizeText, 2);
			sizeRow.Children.Add(sizeText);
			_selected.Children.Add(sizeRow);
			var joinedWith = _joins.Where(j => j.Item1 == it.Panel.Id || j.Item2 == it.Panel.Id).Select(j => j.Item1 == it.Panel.Id ? j.Item2 : j.Item1).Where(_items.ContainsKey).Select(id => _items[id].Panel.Name).ToList();
			if (joinedWith.Count > 0) _selected.Children.Add(new TextBlock { Text = "Joined with " + string.Join(", ", joinedWith), FontSize = 12.0, Foreground = Accent, TextWrapping = TextWrapping.Wrap });
			WrapPanel acts = new WrapPanel { Orientation = Orientation.Horizontal };
			Button hide = new Button { Content = "Del", Margin = new Thickness(0, 0, 8, 6) };
			ToolTip.SetTip(hide, "Take it off the screen (Update Screen to make it so on the game)");
			hide.Click += (object? _, RoutedEventArgs _) =>
			{
				it.Shown = false;
				_joins.RemoveWhere(j => j.Item1 == it.Panel.Id || j.Item2 == it.Panel.Id);
				_pick = null;
				Draw();
				Say($"{it.Panel.Name} removed - add it back from the library. Update Screen to make it so on the game.");
			};
			acts.Children.Add(hide);
			if (joinedWith.Count > 0)
			{
				Button splitAll = new Button { Content = "✂ Split from all", Margin = new Thickness(0, 0, 8, 6) };
				splitAll.Click += (object? _, RoutedEventArgs _) => { _joins.RemoveWhere(j => j.Item1 == it.Panel.Id || j.Item2 == it.Panel.Id); Draw(); Say($"{it.Panel.Name} is on its own again."); };
				acts.Children.Add(splitAll);
			}
			Button refresh = new Button { Content = "↻ Refresh", Margin = new Thickness(0, 0, 8, 6) };
			ToolTip.SetTip(refresh, "Close and remake this panel on the game");
			refresh.Click += (object? _, RoutedEventArgs _) => { OverlayPanels.Refresh(it.Panel.Id); Say($"{it.Panel.Name} remade."); };
			acts.Children.Add(refresh);
			_selected.Children.Add(acts);
		}

		_library.Children.Clear();
		foreach (Item i in _items.Values)
		{
			// The button first (it stays at the left): Add puts a panel on the preview, Del takes it off (v1.4.2).
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
			Item item = i;
			Button b = new Button { Content = i.Shown ? "Del" : "Add", Width = 56, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 10, 0) };
			ToolTip.SetTip(b, i.Shown ? "Take it off the screen (Update Screen to make it so on the game)" : "Put it on the screen, then drag it where you want it");
			if (!i.Shown) b.Classes.Add("accent");
			b.Click += (object? _, RoutedEventArgs _) =>
			{
				if (item.Shown)
				{
					item.Shown = false;
					_joins.RemoveWhere(j => j.Item1 == item.Panel.Id || j.Item2 == item.Panel.Id);
					if (_pick == item.Panel.Id) _pick = null;
					Draw();
					Say($"{item.Panel.Name} removed - Update Screen to take it off the game.");
					return;
				}
				item.Shown = true;
				Clamp(item);
				_pick = item.Panel.Id;
				Draw();
				Say($"{item.Panel.Name} added - drag it where you want it, then Update Screen.");
			};
			row.Children.Add(b);
			StackPanel words = new StackPanel
			{
				Spacing = 1.0,
				Children =
				{
					new TextBlock { Text = i.Panel.Name + (i.Shown ? " · on screen" : ""), FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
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
		foreach (Item i in _items.Values)
		{
			if (i.Panel.GetShown() != i.Shown) i.Panel.SetShown(i.Shown);
			if (i.Shown) i.Panel.Place(Math.Round(i.X), Math.Round(i.Y), i.Scale);
		}
		// Joins are kept as pairs; the editor works the blocks out from them.
		OverlayPanels.SaveGroups(_joins.Select(j => new List<string> { j.Item1, j.Item2 }).ToList());
		int shown = _items.Values.Count(i => i.Shown);
		Say($"Applied: {shown} panel{(shown == 1 ? "" : "s")} placed on the game" + (_game.Found ? "." : " (they line up with Star Citizen's window when it runs)."));
	}
}
