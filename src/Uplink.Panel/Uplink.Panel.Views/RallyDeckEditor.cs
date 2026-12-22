using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.LogicalTree;
using Uplink.Navigation;
using Shape = Avalonia.Controls.Shapes.Path;
using Uplink.Panel.RallyCards;

namespace Uplink.Panel.Views;

/// <summary>
/// Routes ▸ Rally Cards: the racer's own pace-note cards. Pick or make a deck, draw on each white square card with text,
/// pen, marker and icons, reorder the cards, and share decks as .rallydeck files. The race window shows them one at a time.
/// Editing is locked while the racer is ready for, or racing in, an event.
/// </summary>
public sealed class RallyDeckEditor : UserControl
{
	private enum Tool { Select, Text, Pen, Marker, Eraser, Icon }

	private static readonly string[] Palette = { "#111111", "#E0262F", "#FF7A00", "#F2C200", "#1FA35B", "#1F6FE0", "#8A3FD1" };
	private static readonly IBrush Accent = UiTheme.Brush(0xFF03B4C9u);
	private static readonly IBrush Muted = UiTheme.Brush(0xBECFE9F5u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);

	private readonly Func<string?> _lockReason;
	private readonly Action<bool> _showRaceWindow;
	private RallyDeck? _deck;
	private int _card;
	private Tool _tool = Tool.Pen;
	private string _color = "#111111";
	private string _textSize = "L";
	private bool _bold = true;
	private double _penWidth = 8.0;
	private string _line = CardItem.Solid;
	/// <summary>How much a pen line is smoothed when you let go (0 = as drawn).</summary>
	private int _smooth = 2;
	private string _icon = RallyIcons.All[0].Id;
	/// <summary>Turn and flips for the next icon placed (and the see-through preview).</summary>
	private double _iconTurn;
	private bool _iconFlipX;
	private bool _iconFlipY;
	private double _iconSize = 220.0;
	private CardItem? _selected;
	private Point? _dragFrom;
	private readonly Stack<string> _undo = new();
	private readonly Stack<string> _redo = new();

	private readonly ComboBox _decks = new ComboBox { MinWidth = 240.0 };
	private readonly TextBox _name = new TextBox { Width = 220.0, Watermark = "Deck name" };
	private readonly TextBox _for = new TextBox { Width = 220.0, Watermark = "For (track, route or event)" };
	private readonly StackPanel _strip = new StackPanel { Spacing = 6.0 };
	private int _cardDragFrom = -1;
	private readonly RallyCardCanvas _canvas = new RallyCardCanvas { Grid = true };
	private readonly Canvas _overlay = new Canvas();
	private readonly TextBlock _status = new TextBlock { Foreground = Muted, TextWrapping = TextWrapping.Wrap, FontSize = 12.0 };
	private readonly Border _lockNote = new Border { Padding = new Thickness(10.0, 6.0), CornerRadius = new CornerRadius(6.0), Background = UiTheme.Brush(0x3CFF914Du), IsVisible = false };
	private readonly TextBlock _lockText = new TextBlock { TextWrapping = TextWrapping.Wrap };
	private readonly StackPanel _tools = new StackPanel { Spacing = 10.0 };
	private readonly Dictionary<Tool, Button> _toolButtons = new();
	private readonly CheckBox _raceWindow = new CheckBox { Content = "Rally Cards window on the game" };
	private TextBox? _editing;
	private bool _locked;

	/// <summary>The racer's routes, for Auto Generate (a roadbook deck from a route).</summary>
	private readonly Func<IReadOnlyList<Uplink.Navigation.RouteLayer>> _routes;

	public RallyDeckEditor(Func<string?> lockReason, Action<bool> showRaceWindow, Func<IReadOnlyList<Uplink.Navigation.RouteLayer>>? routes = null)
	{
		_routes = routes ?? (() => Array.Empty<Uplink.Navigation.RouteLayer>());
		_lockReason = lockReason;
		_showRaceWindow = showRaceWindow;
		Content = Build();
		LoadDecks(RallyCardsSettings.Current.DeckId);
		DispatcherTimer tick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
		tick.Tick += (object? _, EventArgs _) => CheckLock();
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { CheckLock(); tick.Start(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Commit(); tick.Stop(); };
		KeyDown += OnKey;
	}

	// ───────────────────────── layout

	private Control Build()
	{
		// Deck bar.
		Button add = Btn("+ New deck", () => NewDeck());
		Button dup = Btn("Duplicate", () => { if (_deck == null) return; RallyDeck copy = _deck.Clone(); copy.Id = RallyDeck.NewId(); copy.Name += " (copy)"; RallyDeckStore.Save(copy); LoadDecks(copy.Id); });
		Button del = Btn("Delete…", async () => await DeleteDeck());
		Button imp = Btn("Import…", async () => await ImportDeck());
		Button exp = Btn("Export…", async () => await ExportDeck());
		// Edit any of your decks (pick it above), save it, then show it on the game.
		Button save = Btn("Save deck", () => { Commit(); if (_deck == null) return; RallyDeckStore.Save(_deck); Say($"'{_deck.Name}' saved ({_deck.Cards.Count} cards)."); });
		Button use = Btn("Show on game", () =>
		{
			Commit();
			if (_deck == null) return;
			RallyDeckStore.Save(_deck);
			RallyCardsSettings.Set(RallyCardsSettings.Current with { DeckId = _deck.Id, Card = Math.Clamp(_card, 0, Math.Max(0, _deck.Cards.Count - 1)), WindowShown = true });
			_raceWindow.IsChecked = true;
			Say($"'{_deck.Name}' is on the game now, at card {_card + 1}.");
		});
		use.Classes.Add("accent");
		ToolTip.SetTip(use, "Saves this deck and shows it in the Rally Cards window on the game.");
		_decks.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((_decks.SelectedItem as ComboBoxItem)?.Tag is string id && id != _deck?.Id) Open(RallyDeckStore.Find(id));
		};
		_name.LostFocus += (object? _, RoutedEventArgs _) => Rename();
		_for.LostFocus += (object? _, RoutedEventArgs _) => Rename();
		_raceWindow.IsChecked = RallyCardsSettings.Current.WindowShown;
		_raceWindow.IsCheckedChanged += (object? _, RoutedEventArgs _) => _showRaceWindow(_raceWindow.IsChecked == true);
		// Auto Generate: a roadbook deck from one of your recorded routes (pick it from the list).
		Button auto = new Button { Content = "Auto Generate ▾" };
		ToolTip.SetTip(auto, "Make a new deck from a recorded route: a roadbook card per point - distances, heading (CAP), a tulip for each turn and its note - to edit as you like");
		MenuFlyout autoMenu = new MenuFlyout();
		auto.Flyout = autoMenu;
		autoMenu.Opening += (object? _, EventArgs _) =>
		{
			var items = new List<object>();
			foreach (Uplink.Navigation.RouteLayer r in _routes().Where(r => r.Points.Count > 0))
			{
				MenuItem m = new MenuItem { Header = $"{r.Name}  ·  {r.Points.Count} points" };
				Uplink.Navigation.RouteLayer route = r;
				m.Click += (object? _, RoutedEventArgs _) =>
				{
					Commit();
					RallyDeck made = RallyAutoDeck.FromRoute(route);
					RallyDeckStore.Save(made);
					LoadDecks(made.Id);
					Say($"'{made.Name}' made from '{route.Name}': {made.Cards.Count} cards. Edit them as you like.");
				};
				items.Add(m);
			}
			if (items.Count == 0) items.Add(new MenuItem { Header = "No routes with points yet - record one in Routes ▸ My Routes", IsEnabled = false });
			autoMenu.ItemsSource = items;
		};
		WrapPanel deckBar = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in new Control[] { Label("DECK"), _decks, save, use, add, dup, auto, del, imp, exp }) { c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0); deckBar.Children.Add(c); }
		WrapPanel nameBar = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in new Control[] { _name, _for }) { c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0); nameBar.Children.Add(c); }

		// Card strip.
		Button addCard = Btn("+ Card", () => Change(d => { d.Cards.Insert(Math.Min(_card + 1, d.Cards.Count), new RallyCard()); _card = Math.Min(_card + 1, d.Cards.Count - 1); }));
		Button dupCard = Btn("Duplicate", () => Change(d => { if (d.Cards.Count == 0) return; d.Cards.Insert(_card + 1, d.Cards[_card].Clone()); _card++; }));
		Button delCard = Btn("Delete", () => { if (CardLocked(_card)) return; Change(d => { if (d.Cards.Count == 0) return; d.Cards.RemoveAt(_card); _card = Math.Clamp(_card, 0, Math.Max(0, d.Cards.Count - 1)); }); });
		Button up = Btn("▲", () => { if (CardLocked(_card)) return; Change(d => { if (_card <= 0) return; (d.Cards[_card - 1], d.Cards[_card]) = (d.Cards[_card], d.Cards[_card - 1]); _card--; }); });
		Button down = Btn("▼", () => { if (CardLocked(_card)) return; Change(d => { if (_card >= d.Cards.Count - 1) return; (d.Cards[_card + 1], d.Cards[_card]) = (d.Cards[_card], d.Cards[_card + 1]); _card++; }); });
		StackPanel stripButtons = new StackPanel { Spacing = 4.0, Children = { addCard, dupCard, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4.0, Children = { up, down } }, delCard } };
		DockPanel left = new DockPanel { Width = 140.0 };
		DockPanel.SetDock(stripButtons, Dock.Top);
		stripButtons.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
		left.Children.Add(stripButtons);
		left.Children.Add(new ScrollViewer { Content = _strip });

		// The card.
		Grid stage = new Grid { ClipToBounds = true };
		Viewbox box = new Viewbox { Stretch = Stretch.Uniform, Child = new Avalonia.Controls.Panel { Width = 1000.0, Height = 1000.0, Children = { _canvas, _overlay } } };
		_canvas.Width = 1000.0;
		_canvas.Height = 1000.0;
		_overlay.Width = 1000.0;
		_overlay.Height = 1000.0;
		_overlay.Background = Brushes.Transparent;
		_overlay.PointerPressed += OnPress;
		_overlay.PointerMoved += OnMove;
		_overlay.PointerExited += (object? _, PointerEventArgs _) => { _previewAt = null; RefreshPreview(); };
		_overlay.PointerReleased += OnRelease;
		_overlay.PointerWheelChanged += OnWheel;
		_overlay.DoubleTapped += OnDoubleTap;
		_overlay.Cursor = new Cursor(StandardCursorType.Cross);
		stage.Children.Add(box);

		// Tools.
		BuildTools();
		ScrollViewer right = new ScrollViewer { Width = 300.0, Content = _tools };

		Grid body = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };
		body.Children.Add(left);
		stage.Margin = new Thickness(12.0, 0.0);
		Grid.SetColumn(stage, 1);
		body.Children.Add(stage);
		Grid.SetColumn(right, 2);
		body.Children.Add(right);

		_lockNote.Child = _lockText;
		DockPanel page = new DockPanel { Margin = new Thickness(14.0, 0.0, 14.0, 10.0) };
		StackPanel top = new StackPanel { Spacing = 2.0, Children = { deckBar, nameBar, _lockNote } };
		DockPanel.SetDock(top, Dock.Top);
		DockPanel.SetDock(_status, Dock.Bottom);
		page.Children.Add(top);
		page.Children.Add(_status);
		page.Children.Add(body);
		return page;
	}

	private void BuildTools()
	{
		_tools.Children.Clear();
		_tools.Children.Add(Label("TOOL"));
		WrapPanel tools = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach ((Tool tool, string text, string tip) in new[]
		{
			(Tool.Select, "Select", "Click an item to select it; drag to move. Delete removes it; double-click a text box to edit it."),
			(Tool.Text, "Text", "Click the card to add a text box."),
			(Tool.Pen, "Pen", "Draw lines - smoothed as you let go; solid, dashed or dotted (LINE, below). Hold Shift for straight lines in 15° steps."),
			(Tool.Marker, "Marker", "Wide, see-through highlighter. Hold Shift for straight lines in 15° steps."),
			(Tool.Eraser, "Eraser", "Click or drag over items to remove them."),
			(Tool.Icon, "Icon", "Pick an icon below, then click the card to place it. Over the card: Ctrl + wheel sizes it, Shift + wheel steps through the icons.")
		})
		{
			Tool t = tool;
			Button b = new Button { Content = text, Margin = new Thickness(0.0, 0.0, 4.0, 4.0) };
			ToolTip.SetTip(b, tip);
			b.Click += (object? _, RoutedEventArgs _) => { Commit(); _tool = t; _selected = null; PaintTools(); _canvas.InvalidateVisual(); };
			_toolButtons[t] = b;
			tools.Children.Add(b);
		}
		_tools.Children.Add(tools);

		_tools.Children.Add(Label("COLOR"));
		WrapPanel colors = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (string c in Palette)
		{
			string pick = c;
			Border swatch = new Border { Width = 28.0, Height = 28.0, CornerRadius = new CornerRadius(14.0), Margin = new Thickness(0.0, 0.0, 6.0, 6.0), Background = new SolidColorBrush(Color.Parse(c)), BorderThickness = new Thickness(2.0), Cursor = new Cursor(StandardCursorType.Hand), Tag = c };
			swatch.PointerPressed += (object? _, PointerPressedEventArgs e) => { e.Handled = true; SetColor(pick); };
			colors.Children.Add(swatch);
		}
		TextBox custom = new TextBox { Width = 90.0, Watermark = "#RRGGBB" };
		custom.LostFocus += (object? _, RoutedEventArgs _) => { string c = RallyDeckStore.CleanColor(custom.Text); if (custom.Text?.Trim().Length == 7 && c != "#111111" || custom.Text?.Trim().ToUpperInvariant() == "#111111") SetColor(c); };
		colors.Children.Add(custom);
		_tools.Children.Add(colors);

		_tools.Children.Add(Label("TEXT"));
		WrapPanel sizes = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (string size in new[] { "S", "M", "L", "XL" })
		{
			string s = size;
			Button b = new Button { Content = s, Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "size:" + s };
			b.Click += (object? _, RoutedEventArgs _) => { _textSize = s; ApplyToSelected(i => { if (i.Kind == CardItem.Text) i.Size = s; }); PaintTools(); };
			sizes.Children.Add(b);
		}
		Button bold = new Button { Content = "Bold", Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "bold" };
		bold.Click += (object? _, RoutedEventArgs _) => { _bold = !_bold; ApplyToSelected(i => { if (i.Kind == CardItem.Text) i.Bold = _bold; }); PaintTools(); };
		sizes.Children.Add(bold);
		_tools.Children.Add(sizes);

		_tools.Children.Add(Label("PEN WIDTH"));
		WrapPanel widths = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach ((string text, double w) in new[] { ("Thin", 4.0), ("Medium", 8.0), ("Thick", 16.0) })
		{
			double width = w;
			Button b = new Button { Content = text, Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "width:" + w };
			b.Click += (object? _, RoutedEventArgs _) => { _penWidth = width; PaintTools(); };
			widths.Children.Add(b);
		}
		_tools.Children.Add(widths);

		_tools.Children.Add(Label("LINE"));
		WrapPanel lines = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach ((string text, string line) in new[] { ("━ Solid", CardItem.Solid), ("╍ Dashed", CardItem.Dashed), ("┈ Dotted", CardItem.Dotted) })
		{
			string l = line;
			Button b = new Button { Content = text, Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "line:" + line };
			b.Click += (object? _, RoutedEventArgs _) => { _line = l; if (_tool != Tool.Pen) { Commit(); _tool = Tool.Pen; } ApplyToSelected(i => { if (i.Kind == CardItem.Pen) i.Line = l; }); PaintTools(); };
			lines.Children.Add(b);
		}
		_tools.Children.Add(lines);
		WrapPanel smooth = new WrapPanel { Orientation = Orientation.Horizontal };
		smooth.Children.Add(new TextBlock { Text = "Smoothing", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 0.0, 6.0, 4.0), Foreground = Muted, FontSize = 12.0 });
		foreach ((string text, int level) in new[] { ("Off", 0), ("Some", 2), ("Lots", 5) })
		{
			int lv = level;
			Button b = new Button { Content = text, Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "smooth:" + level };
			ToolTip.SetTip(b, "How much a line is evened out when you let go of the mouse");
			b.Click += (object? _, RoutedEventArgs _) => { _smooth = lv; PaintTools(); };
			smooth.Children.Add(b);
		}
		_tools.Children.Add(smooth);

		_tools.Children.Add(Label("ICONS"));
		WrapPanel icons = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (RallyIcons.Icon icon in RallyIcons.All)
		{
			string id = icon.Id;
			Shape glyph = new Shape { Data = Geometry.Parse(icon.Path), Stroke = UiTheme.Text, StrokeThickness = 1.8, StrokeLineCap = PenLineCap.Round, StrokeJoin = PenLineJoin.Round, Width = 24.0, Height = 24.0, Stretch = Stretch.None };
			if (icon.Mirror) glyph.RenderTransform = new ScaleTransform(-1, 1);
			Button b = new Button { Content = glyph, Padding = new Thickness(5.0), Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "icon:" + id };
			ToolTip.SetTip(b, icon.Label);
			b.Click += (object? _, RoutedEventArgs _) => { _icon = id; _tool = Tool.Icon; _selected = null; PaintTools(); };
			icons.Children.Add(b);
		}
		_tools.Children.Add(icons);
		_tools.Children.Add(new TextBlock { Text = "Route marker icons", Foreground = Muted, FontSize = 12.0 });
		WrapPanel markers = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Uplink.Navigation.RouteIcon marker in Uplink.Navigation.RouteIcons.All)
		{
			string id = RallyIcons.MarkerPrefix + marker.Id;
			Button b = new Button { Content = RouteIconControl.Create(marker, new SolidColorBrush(Color.FromRgb(235, 235, 235)), new SolidColorBrush(Color.FromRgb(17, 17, 17)), 22.0), Padding = new Thickness(5.0), Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "icon:" + id };
			ToolTip.SetTip(b, marker.Name + " (the same icon as on your route markers)");
			b.Click += (object? _, RoutedEventArgs _) => { _icon = id; _tool = Tool.Icon; _selected = null; PaintTools(); };
			markers.Children.Add(b);
		}
		_tools.Children.Add(markers);
		WrapPanel turn = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Button b in new[]
		{
			Btn("⟲ Turn left", () => TurnIcon(-45)),
			Btn("⟳ Turn right", () => TurnIcon(45)),
			Btn("⇋ Flip", () => FlipIcon(x: true)),
			Btn("⇵ Flip up/down", () => FlipIcon(x: false))
		})
		{
			b.Margin = new Thickness(0.0, 0.0, 4.0, 4.0);
			turn.Children.Add(b);
		}
		ToolTip.SetTip(turn, "Turns or flips the selected icon, or the next one you place (you see it under the mouse before you click). Keys while placing: R turns, F flips.");
		_tools.Children.Add(turn);
		WrapPanel iconSize = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach ((string text, double size) in new[] { ("Small", 140.0), ("Medium", 220.0), ("Large", 340.0) })
		{
			double s = size;
			Button b = new Button { Content = text, Margin = new Thickness(0.0, 0.0, 4.0, 4.0), Tag = "iconsize:" + size };
			b.Click += (object? _, RoutedEventArgs _) => { _iconSize = s; ApplyToSelected(i => { if (i.Kind == CardItem.Icon) i.W = s; }); PaintTools(); };
			iconSize.Children.Add(b);
		}
		_tools.Children.Add(iconSize);

		_tools.Children.Add(Label("EDIT"));
		WrapPanel edit = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Button b in new[]
		{
			Btn("Undo", Undo), Btn("Redo", Redo),
			Btn("Delete item", () => { if (_selected != null) Change(d => Current(d)?.Items.Remove(_selected!)); _selected = null; }),
			Btn("Clear card", () => Change(d => Current(d)?.Items.Clear()))
		})
		{
			b.Margin = new Thickness(0.0, 0.0, 4.0, 4.0);
			edit.Children.Add(b);
		}
		CheckBox grid = new CheckBox { Content = "Grid while editing", IsChecked = true };
		grid.IsCheckedChanged += (object? _, RoutedEventArgs _) => { _canvas.Grid = grid.IsChecked == true; _canvas.InvalidateVisual(); };
		_tools.Children.Add(edit);
		_tools.Children.Add(grid);

		_tools.Children.Add(Label("ON THE GAME"));
		_tools.Children.Add(new TextBlock { Text = "\"Show on game\" (top bar) puts this deck in the Rally Cards window. The window's on/off, size, opacity and flip keys are under Panels / HUD ▸ Rally Cards.", Foreground = Muted, FontSize = 11.0, TextWrapping = TextWrapping.Wrap });
		PaintTools();
	}

	internal static (bool Ok, string? Problem) SetKey(string key, Func<RallyCardsSettings, string, RallyCardsSettings> change)
	{
		string normalised = "";
		if (key.Length > 0 && !RouteHotkeys.TryNormalise(key, out normalised, out string? problem)) return (false, problem);
		RallyCardsSettings.Set(change(RallyCardsSettings.Current, normalised));
		return (true, null);
	}

	private void TurnIcon(double by)
	{
		if (_selected is { Kind: CardItem.Icon })
		{
			ApplyToSelected(i => i.Rotate = (((i.Rotate + by) % 360) + 360) % 360);
			return;
		}
		_iconTurn = (((_iconTurn + by) % 360) + 360) % 360;
		RefreshPreview();
	}

	private void FlipIcon(bool x)
	{
		if (_selected is { Kind: CardItem.Icon })
		{
			ApplyToSelected(i => { if (x) i.FlipX = !i.FlipX; else i.FlipY = !i.FlipY; });
			return;
		}
		if (x) _iconFlipX = !_iconFlipX; else _iconFlipY = !_iconFlipY;
		RefreshPreview();
	}

	private Point? _previewAt;

	/// <summary>The see-through icon under the mouse while the Icon tool is on.</summary>
	private void RefreshPreview()
	{
		_canvas.Preview = _tool == Tool.Icon && _previewAt is Point p && !_locked ? NewIcon(p) : null;
		_canvas.InvalidateVisual();
	}

	private CardItem NewIcon(Point p) => new CardItem
	{
		Kind = CardItem.Icon, IconId = _icon, Color = _color, W = _iconSize,
		X = p.X - _iconSize / 2, Y = p.Y - _iconSize / 2,
		Rotate = _iconTurn, FlipX = _iconFlipX, FlipY = _iconFlipY
	};

	private void PaintTools()
	{
		foreach ((Tool t, Button b) in _toolButtons) b.Classes.Set("accent", t == _tool);
		foreach (Control c in _tools.GetLogicalDescendants().OfType<Control>())
		{
			if (c is Border { Tag: string color } swatch) swatch.BorderBrush = color == _color ? Accent : Brushes.Transparent;
			if (c is Button { Tag: string tag } b)
				b.Classes.Set("accent", tag == "size:" + _textSize || tag == "bold" && _bold || tag == "width:" + _penWidth || tag == "icon:" + _icon && _tool == Tool.Icon || tag == "iconsize:" + _iconSize || tag == "line:" + _line || tag == "smooth:" + _smooth);
		}
	}

	// ───────────────────────── decks

	private void LoadDecks(string? select)
	{
		IReadOnlyList<RallyDeck> decks = RallyDeckStore.List();
		if (decks.Count == 0)
		{
			RallyDeck first = new RallyDeck { Name = "My first deck", Cards = { new RallyCard() } };
			RallyDeckStore.Save(first);
			decks = new[] { first };
			select = first.Id;
		}
		_decks.Items.Clear();
		foreach (RallyDeck d in decks) _decks.Items.Add(new ComboBoxItem { Content = $"{d.Name}  ·  {d.Cards.Count} cards", Tag = d.Id });
		RallyDeck pick = decks.FirstOrDefault(d => d.Id == select) ?? decks[0];
		_deck = null;
		Open(pick);
		_decks.SelectedIndex = decks.ToList().IndexOf(pick);
	}

	private void Open(RallyDeck? deck)
	{
		Commit();
		if (deck == null) return;
		_deck = deck;
		if (_deck.Cards.Count == 0) _deck.Cards.Add(new RallyCard());
		_card = 0;
		_selected = null;
		_undo.Clear();
		_redo.Clear();
		_name.Text = deck.Name;
		_for.Text = deck.For;
		RallyCardsSettings.Set(RallyCardsSettings.Current with { DeckId = deck.Id, Card = 0 });
		Redraw();
	}

	private void NewDeck()
	{
		RallyDeck deck = new RallyDeck { Name = "Deck " + (RallyDeckStore.List().Count + 1), Cards = { new RallyCard() } };
		RallyDeckStore.Save(deck);
		LoadDecks(deck.Id);
		Say("New deck - give it a name, then draw your first card.");
	}

	private void Rename()
	{
		if (_deck == null || _locked) return;
		string name = string.IsNullOrWhiteSpace(_name.Text) ? _deck.Name : _name.Text.Trim();
		string? @for = string.IsNullOrWhiteSpace(_for.Text) ? null : _for.Text.Trim();
		if (name == _deck.Name && @for == _deck.For) return;
		_deck.Name = name;
		_deck.For = @for;
		RallyDeckStore.Save(_deck);
		string id = _deck.Id;
		LoadDecks(id);
	}

	private async Task DeleteDeck()
	{
		if (_deck == null || _locked) return;
		if (!await Ask($"Delete the deck '{_deck.Name}' and its {_deck.Cards.Count} cards? Export it first if you want a copy.")) return;
		RallyDeckStore.Delete(_deck.Id);
		_deck = null;
		LoadDecks(null);
	}

	private async Task ImportDeck()
	{
		if (TopLevel.GetTopLevel(this) is not { } top) return;
		try
		{
			IReadOnlyList<IStorageFile> files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Import a Rally Cards deck",
				AllowMultiple = false,
				FileTypeFilter = new[] { new FilePickerFileType("Rally Cards deck") { Patterns = new[] { "*" + RallyDeckStore.Extension } } }
			});
			if (files.Count == 0) return;
			await using Stream stream = await files[0].OpenReadAsync();
			if (stream.CanSeek && stream.Length > RallyDeckStore.MaxBytes) { Say(files[0].Name + " is too big to be a deck."); return; }
			using MemoryStream buffer = new MemoryStream();
			await stream.CopyToAsync(buffer);
			(RallyDeck? deck, string? problem) = RallyDeckStore.Import(buffer.ToArray());
			if (deck == null) { Say(files[0].Name + " was not imported: " + problem); return; }
			LoadDecks(deck.Id);
			Say($"'{deck.Name}' imported - {deck.Cards.Count} cards.");
		}
		catch (Exception ex) { Say("Could not import: " + ex.Message); }
	}

	private async Task ExportDeck()
	{
		if (_deck == null || TopLevel.GetTopLevel(this) is not { } top) return;
		Commit();
		try
		{
			IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Export a Rally Cards deck",
				SuggestedFileName = string.Concat(_deck.Name.Select(c => System.IO.Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)) + RallyDeckStore.Extension,
				DefaultExtension = RallyDeckStore.Extension
			});
			if (file == null) return;
			await using Stream stream = await file.OpenWriteAsync();
			stream.SetLength(0L);
			await stream.WriteAsync(RallyDeckStore.Export(_deck));
			Say($"'{_deck.Name}' exported as {file.Name}.");
		}
		catch (Exception ex) { Say("Could not export: " + ex.Message); }
	}

	// ───────────────────────── a card's right-click menu

	private bool CardLocked(int index)
	{
		if (_deck == null || index < 0 || index >= _deck.Cards.Count || !_deck.Cards[index].Locked) return false;
		Say($"Card {index + 1} is locked - right-click it ▸ Unlock first.");
		return true;
	}

	/// <summary>Right-click a card in the list: lock, duplicate, add or insert cards and decks around it, move, delete.</summary>
	private ContextMenu CardMenu(int at)
	{
		var items = new List<object>();
		MenuItem Item(string header, Action act, bool enabled = true)
		{
			MenuItem m = new MenuItem { Header = header, IsEnabled = enabled };
			m.Click += (object? _, RoutedEventArgs _) => act();
			items.Add(m);
			return m;
		}
		bool locked = _deck != null && at < _deck.Cards.Count && _deck.Cards[at].Locked;
		int count = _deck?.Cards.Count ?? 0;
		items.Add(new MenuItem { Header = $"Card {at + 1} of {count}" + (locked ? "  ·  locked" : ""), IsEnabled = false });
		items.Add(new Separator());
		Item(locked ? "Unlock" : "Lock", () => Change(d => { d.Cards[at].Locked = !d.Cards[at].Locked; _card = at; }));
		Item("Duplicate", () => Change(d => { d.Cards.Insert(at + 1, d.Cards[at].Clone()); _card = at + 1; }), count < RallyDeckStore.MaxCards);
		items.Add(new Separator());
		Item("Add New Card Before", () => Change(d => { d.Cards.Insert(at, new RallyCard()); _card = at; }), count < RallyDeckStore.MaxCards);
		Item("Add New Card After", () => Change(d => { d.Cards.Insert(at + 1, new RallyCard()); _card = at + 1; }), count < RallyDeckStore.MaxCards);
		// Insert another deck's cards (copies) before or after this one.
		MenuItem DeckMenu(string header, bool after)
		{
			MenuItem parent = new MenuItem { Header = header };
			var decks = RallyDeckStore.List().Where(d => d.Id != _deck?.Id && d.Cards.Count > 0).ToList();
			if (decks.Count == 0) parent.ItemsSource = new[] { new MenuItem { Header = "No other decks", IsEnabled = false } };
			else parent.ItemsSource = decks.Select(other =>
			{
				MenuItem m = new MenuItem { Header = $"{other.Name}  ·  {other.Cards.Count} cards" };
				m.Click += (object? _, RoutedEventArgs _) =>
				{
					Change(d =>
					{
						int room = RallyDeckStore.MaxCards - d.Cards.Count;
						var copies = other.Cards.Take(Math.Max(0, room)).Select(c => c.Clone()).ToList();
						int where = after ? at + 1 : at;
						d.Cards.InsertRange(where, copies);
						_card = where;
					});
					Say($"'{other.Name}' put in {(after ? "after" : "before")} card {at + 1}.");
				};
				return m;
			}).ToList();
			items.Add(parent);
			return parent;
		}
		DeckMenu("Insert Deck Before", after: false);
		DeckMenu("Insert Deck After", after: true);
		items.Add(new Separator());
		Item("Move to Start", () => Change(d => { RallyCard c = d.Cards[at]; d.Cards.RemoveAt(at); d.Cards.Insert(0, c); _card = 0; }), at > 0 && !locked);
		Item("Move to End", () => Change(d => { RallyCard c = d.Cards[at]; d.Cards.RemoveAt(at); d.Cards.Add(c); _card = d.Cards.Count - 1; }), at < count - 1 && !locked);
		items.Add(new Separator());
		Item("Delete Card", () => Change(d => { d.Cards.RemoveAt(at); _card = Math.Clamp(at, 0, Math.Max(0, d.Cards.Count - 1)); }), !locked);
		return new ContextMenu { ItemsSource = items };
	}

	// ───────────────────────── editing

	private RallyCard? Current(RallyDeck? d) => d == null || d.Cards.Count == 0 ? null : d.Cards[Math.Clamp(_card, 0, d.Cards.Count - 1)];

	/// <summary>Every change goes through here: undo snapshot, save, redraw.</summary>
	private void Change(Action<RallyDeck> change)
	{
		if (_deck == null) return;
		if (_locked) { Say(_lockText.Text ?? "Locked."); return; }
		_undo.Push(JsonSerializer.Serialize(_deck.Cards, RallyDeckStore.Json));
		if (_undo.Count > 60) { string[] keep = _undo.Take(60).Reverse().ToArray(); _undo.Clear(); foreach (string k in keep) _undo.Push(k); }
		_redo.Clear();
		change(_deck);
		if (_deck.Cards.Count == 0) { _deck.Cards.Add(new RallyCard()); _card = 0; }
		Save();
	}

	private void Save()
	{
		if (_deck == null) return;
		RallyDeckStore.Save(_deck);
		RallyCardsSettings.Set(RallyCardsSettings.Current with { DeckId = _deck.Id, Card = _card });
		Redraw();
	}

	private void Undo()
	{
		if (_deck == null || _locked || _undo.Count == 0) return;
		_redo.Push(JsonSerializer.Serialize(_deck.Cards, RallyDeckStore.Json));
		_deck.Cards = JsonSerializer.Deserialize<List<RallyCard>>(_undo.Pop(), RallyDeckStore.Json) ?? new();
		_selected = null;
		_card = Math.Clamp(_card, 0, Math.Max(0, _deck.Cards.Count - 1));
		Save();
	}

	private void Redo()
	{
		if (_deck == null || _locked || _redo.Count == 0) return;
		_undo.Push(JsonSerializer.Serialize(_deck.Cards, RallyDeckStore.Json));
		_deck.Cards = JsonSerializer.Deserialize<List<RallyCard>>(_redo.Pop(), RallyDeckStore.Json) ?? new();
		_selected = null;
		_card = Math.Clamp(_card, 0, Math.Max(0, _deck.Cards.Count - 1));
		Save();
	}

	private void SetColor(string color)
	{
		_color = color;
		ApplyToSelected(i => i.Color = color);
		PaintTools();
	}

	private void ApplyToSelected(Action<CardItem> change)
	{
		if (_selected == null || _deck == null) return;
		CardItem target = _selected;
		Change(d =>
		{
			// The snapshot was taken; find the same item again (it is the same object until undo).
			if (Current(d)?.Items.Contains(target) == true) change(target);
		});
	}

	private void OnPress(object? sender, PointerPressedEventArgs e)
	{
		Focus();
		Point p = e.GetPosition(_overlay);
		RallyCard? card = Current(_deck);
		if (card == null) return;
		if (_locked) { Say(_lockText.Text ?? "Locked."); return; }
		if (card.Locked) { Say($"Card {_card + 1} is locked - right-click it in the list ▸ Unlock to change it."); return; }
		Commit();
		switch (_tool)
		{
			case Tool.Pen:
			case Tool.Marker:
				_shiftAnchor = -1;
				_strokeStraight = false;
				_canvas.Drawing = new CardItem { Kind = _tool == Tool.Pen ? CardItem.Pen : CardItem.Marker, Color = _color, Width = _tool == Tool.Marker ? _penWidth * 4 : _penWidth, Line = _tool == Tool.Pen ? _line : CardItem.Solid, Points = { p.X, p.Y } };
				e.Pointer.Capture(_overlay);
				break;
			case Tool.Eraser:
				Erase(p);
				_dragFrom = p;
				e.Pointer.Capture(_overlay);
				break;
			case Tool.Icon:
			{
				CardItem icon = NewIcon(p);
				Change(_ => card.Items.Add(icon));
				break;
			}
			case Tool.Text:
			{
				CardItem text = new CardItem { Kind = CardItem.Text, Color = _color, Size = _textSize, Bold = _bold, W = Math.Max(200, 1000 - p.X - 20), X = p.X, Y = p.Y, Words = "" };
				StartTextEdit(text, isNew: true);
				break;
			}
			case Tool.Select:
			{
				_selected = card.Items.LastOrDefault(i => RallyCardCanvas.Hits(i, p, 12));
				_canvas.Selected = _selected;
				if (_selected != null)
				{
					_undo.Push(JsonSerializer.Serialize(_deck!.Cards, RallyDeckStore.Json));
					_redo.Clear();
					_dragFrom = p;
					e.Pointer.Capture(_overlay);
				}
				_canvas.InvalidateVisual();
				break;
			}
		}
	}

	/// <summary>While Shift is held on a pen or marker stroke: the index (in Points) of the point the straight line starts from, or -1.</summary>
	private int _shiftAnchor = -1;

	/// <summary>The stroke being drawn used Shift (it has straight, snapped parts).</summary>
	private bool _strokeStraight;

	/// <summary>The point at the cursor's distance from (ax, ay), on the nearest direction that is a whole number of <paramref name="stepDegrees"/>.</summary>
	internal static (double X, double Y) SnapAngle(double ax, double ay, double x, double y, double stepDegrees)
	{
		double dx = x - ax, dy = y - ay, len = Math.Sqrt(dx * dx + dy * dy);
		if (len < 1e-9) return (ax, ay);
		double step = stepDegrees * Math.PI / 180.0;
		double angle = Math.Round(Math.Atan2(dy, dx) / step) * step;
		return (ax + len * Math.Cos(angle), ay + len * Math.Sin(angle));
	}

	private void OnMove(object? sender, PointerEventArgs e)
	{
		Point p = e.GetPosition(_overlay);
		if (_tool == Tool.Icon) { _previewAt = p; RefreshPreview(); }
		else if (_canvas.Preview != null) { _previewAt = null; RefreshPreview(); }
		if (_canvas.Drawing is { } stroke)
		{
			// Shift: a straight line from where Shift went down, at 0°, 15°, 30°… (let go of Shift to draw freehand again).
			if (e.KeyModifiers.HasFlag(KeyModifiers.Shift))
			{
				if (_shiftAnchor < 0 || _shiftAnchor > stroke.Points.Count - 2) _shiftAnchor = stroke.Points.Count - 2;
				_strokeStraight = true;
				double ax = stroke.Points[_shiftAnchor], ay = stroke.Points[_shiftAnchor + 1];
				(double sx, double sy) = SnapAngle(ax, ay, p.X, p.Y, 15.0);
				stroke.Points.RemoveRange(_shiftAnchor + 2, stroke.Points.Count - _shiftAnchor - 2);
				stroke.Points.Add(Math.Clamp(sx, 0, 1000));
				stroke.Points.Add(Math.Clamp(sy, 0, 1000));
				_canvas.InvalidateVisual();
				return;
			}
			if (_shiftAnchor >= 0) _shiftAnchor = -1;
			int n = stroke.Points.Count;
			if (n >= 2 && Math.Abs(stroke.Points[n - 2] - p.X) + Math.Abs(stroke.Points[n - 1] - p.Y) < 3) return;
			if (n / 2 >= RallyDeckStore.MaxPoints) return;
			stroke.Points.Add(Math.Clamp(p.X, 0, 1000));
			stroke.Points.Add(Math.Clamp(p.Y, 0, 1000));
			_canvas.InvalidateVisual();
		}
		else if (_tool == Tool.Eraser && _dragFrom != null) Erase(p);
		else if (_tool == Tool.Select && _selected != null && _dragFrom is { } from)
		{
			double dx = p.X - from.X, dy = p.Y - from.Y;
			_selected.X += dx;
			_selected.Y += dy;
			for (int i = 0; i + 1 < _selected.Points.Count; i += 2) { _selected.Points[i] += dx; _selected.Points[i + 1] += dy; }
			_dragFrom = p;
			_canvas.InvalidateVisual();
		}
	}

	/// <summary>
	/// Over the card with an icon: Ctrl + wheel sizes it (the one under the mouse before you place it, or the selected
	/// icon), Shift + wheel steps through the icons in the order they're listed (top left to bottom right).
	/// </summary>
	private void OnWheel(object? sender, PointerWheelEventArgs e)
	{
		if (_locked) return;
		double d = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X;
		if (d == 0) return;
		bool placing = _tool == Tool.Icon;
		bool iconSelected = _selected is { Kind: CardItem.Icon };
		if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && (placing || iconSelected))
		{
			double factor = d > 0 ? 1.1 : 1 / 1.1;
			if (iconSelected && !placing) ApplyToSelected(i => i.W = Math.Clamp(Math.Round(i.W * factor), 40, 900));
			else
			{
				_iconSize = Math.Clamp(Math.Round(_iconSize * factor), 40, 900);
				RefreshPreview();
				PaintTools();
			}
			Say($"Icon size {(iconSelected && !placing ? _selected!.W : _iconSize):0}");
			e.Handled = true;
		}
		else if (e.KeyModifiers.HasFlag(KeyModifiers.Shift) && (placing || iconSelected))
		{
			List<string> order = RallyIcons.All.Select(i => i.Id).Concat(Uplink.Navigation.RouteIcons.All.Select(m => RallyIcons.MarkerPrefix + m.Id)).ToList();
			string now = iconSelected && !placing ? _selected!.IconId ?? _icon : _icon;
			int at = Math.Max(0, order.IndexOf(now));
			string next = order[((at + (d < 0 ? 1 : -1)) % order.Count + order.Count) % order.Count];
			if (iconSelected && !placing) ApplyToSelected(i => i.IconId = next);
			else
			{
				_icon = next;
				RefreshPreview();
				PaintTools();
			}
			Say("Icon: " + IconName(next));
			e.Handled = true;
		}
	}

	private static string IconName(string id) =>
		RallyIcons.All.FirstOrDefault(i => i.Id == id)?.Label
		?? Uplink.Navigation.RouteIcons.All.FirstOrDefault(m => RallyIcons.MarkerPrefix + m.Id == id)?.Name
		?? id;

	private void OnRelease(object? sender, PointerReleasedEventArgs e)
	{
		if (_canvas.Drawing is { } stroke)
		{
			_canvas.Drawing = null;
			// A stroke with Shift-straight parts keeps its sharp corners (smoothing would round them off).
			if ((stroke.Kind == CardItem.Pen || stroke.Kind == CardItem.Marker) && !_strokeStraight) stroke.Points = CardItem.Smooth(stroke.Points, _smooth);
			RallyCard? card = Current(_deck);
			if (card != null && stroke.Points.Count >= 2) Change(_ => card.Items.Add(stroke));
		}
		else if (_tool == Tool.Select && _selected != null && _dragFrom != null) Save();
		_dragFrom = null;
		e.Pointer.Capture(null);
	}

	private void OnDoubleTap(object? sender, TappedEventArgs e)
	{
		if (_locked || _tool != Tool.Select) return;
		Point p = e.GetPosition(_overlay);
		if (Current(_deck)?.Items.LastOrDefault(i => i.Kind == CardItem.Text && RallyCardCanvas.Hits(i, p, 12)) is { } text) StartTextEdit(text, isNew: false);
	}

	private void Erase(Point p)
	{
		RallyCard? card = Current(_deck);
		CardItem? hit = card?.Items.LastOrDefault(i => RallyCardCanvas.Hits(i, p, 10));
		if (card != null && hit != null) Change(_ => card.Items.Remove(hit));
	}

	/// <summary>A text box typed straight onto the card; Enter on its own line or clicking away finishes it.</summary>
	private void StartTextEdit(CardItem item, bool isNew)
	{
		Commit();
		double s = 1.0;
		TextBox box = new TextBox
		{
			Text = item.Words ?? "",
			AcceptsReturn = true,
			TextWrapping = TextWrapping.Wrap,
			Width = Math.Max(200, item.W),
			FontSize = CardItem.FontUnits(item.Size) * s,
			FontWeight = item.Bold ? FontWeight.Bold : FontWeight.Normal,
			Foreground = new SolidColorBrush(Color.Parse(item.Color)),
			Background = UiTheme.Brush(0xEBFFFFFFu),
			BorderBrush = Accent,
			MaxLength = RallyDeckStore.MaxWords,
			Tag = (item, isNew)
		};
		Canvas.SetLeft(box, item.X);
		Canvas.SetTop(box, item.Y);
		if (!isNew) item.Words = item.Words; // shown in the box while editing
		_overlay.Children.Add(box);
		_editing = box;
		box.LostFocus += (object? _, RoutedEventArgs _) => Commit();
		box.KeyDown += (object? _, KeyEventArgs k) => { if (k.Key == Key.Escape) { k.Handled = true; Commit(); } };
		Dispatcher.UIThread.Post(() => box.Focus());
	}

	/// <summary>Finishes a text box being typed (if any).</summary>
	private void Commit()
	{
		if (_editing is not { Tag: ValueTuple<CardItem, bool> tag } box) return;
		_editing = null;
		_overlay.Children.Remove(box);
		(CardItem item, bool isNew) = tag;
		string words = (box.Text ?? "").TrimEnd();
		RallyCard? card = Current(_deck);
		if (card == null) return;
		if (isNew)
		{
			if (words.Length > 0) { item.Words = words; Change(_ => card.Items.Add(item)); }
		}
		else if (words != item.Words)
		{
			Change(_ => { if (words.Length == 0) card.Items.Remove(item); else item.Words = words; });
		}
	}

	private void OnKey(object? sender, KeyEventArgs e)
	{
		if (_editing != null) return;
		if (e.Key is Key.Delete or Key.Back && _selected != null) { CardItem target = _selected; _selected = null; Change(d => Current(d)?.Items.Remove(target)); e.Handled = true; }
		else if (e.Key == Key.Z && e.KeyModifiers.HasFlag(KeyModifiers.Control)) { Undo(); e.Handled = true; }
		else if (e.Key == Key.Y && e.KeyModifiers.HasFlag(KeyModifiers.Control)) { Redo(); e.Handled = true; }
		else if (e.Key == Key.R && e.KeyModifiers == KeyModifiers.None && (_tool == Tool.Icon || _selected is { Kind: CardItem.Icon })) { TurnIcon(45); e.Handled = true; }
		else if (e.Key == Key.R && e.KeyModifiers == KeyModifiers.Shift && (_tool == Tool.Icon || _selected is { Kind: CardItem.Icon })) { TurnIcon(-45); e.Handled = true; }
		else if (e.Key == Key.F && e.KeyModifiers == KeyModifiers.None && (_tool == Tool.Icon || _selected is { Kind: CardItem.Icon })) { FlipIcon(x: true); e.Handled = true; }
	}

	// ───────────────────────── drawing the page

	private void Redraw()
	{
		RallyCard? card = Current(_deck);
		_canvas.Card = card;
		_canvas.Selected = _selected != null && card?.Items.Contains(_selected) == true ? _selected : null;
		_canvas.InvalidateVisual();
		_strip.Children.Clear();
		if (_deck == null) return;
		for (int i = 0; i < _deck.Cards.Count; i++)
		{
			int at = i;
			RallyCardCanvas thumb = new RallyCardCanvas { Card = _deck.Cards[i], Width = 110.0, Height = 110.0 };
			Border frame = new Border
			{
				BorderBrush = i == _card ? Orange : Brushes.Transparent,
				BorderThickness = new Thickness(2.0),
				CornerRadius = new CornerRadius(6.0),
				Padding = new Thickness(2.0),
				Cursor = new Cursor(StandardCursorType.Hand),
				Child = new Grid { Children = { thumb, new Border { Background = UiTheme.Brush(0xC80A1618u), CornerRadius = new CornerRadius(4.0), Padding = new Thickness(5.0, 1.0), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Child = new TextBlock { Text = (i + 1).ToString(), FontSize = 11.0, Foreground = UiTheme.Text } } } }
			};
			ToolTip.SetTip(frame, "Click to edit · drag up or down to reorder · right-click for more");
			frame.ContextMenu = CardMenu(at);
			if (_deck.Cards[i].Locked)
				((Grid)frame.Child!).Children.Add(new Border { Background = UiTheme.Brush(0xC80A1618u), CornerRadius = new CornerRadius(4.0), Padding = new Thickness(5.0, 1.0), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Child = new TextBlock { Text = "🔒", FontSize = 11.0 } });
			frame.PointerPressed += (object? _, PointerPressedEventArgs e) =>
			{
				// Right-click opens the card's menu; only the left button selects and drags.
				if (!e.GetCurrentPoint(frame).Properties.IsLeftButtonPressed) return;
				Commit();
				_card = at;
				_selected = null;
				_cardDragFrom = at;
				e.Pointer.Capture(frame);
				RallyCardsSettings.Set(RallyCardsSettings.Current with { Card = at });
				// Selection is drawn on release (redrawing now would drop the drag).
				foreach (Control c in _strip.Children) if (c is Border b) b.BorderBrush = b == frame ? Orange : Brushes.Transparent;
				_canvas.Card = Current(_deck);
				_canvas.InvalidateVisual();
			};
			frame.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
			{
				if (e.InitialPressMouseButton != MouseButton.Left) return;
				e.Pointer.Capture(null);
				int from = _cardDragFrom;
				_cardDragFrom = -1;
				double y = e.GetPosition(_strip).Y;
				int to = from;
				for (int k = 0; k < _strip.Children.Count; k++)
				{
					Rect r = _strip.Children[k].Bounds;
					if (y >= r.Top - 3 && y <= r.Bottom + 3) { to = k; break; }
					if (k == _strip.Children.Count - 1 && y > r.Bottom) to = k;
					if (k == 0 && y < r.Top) to = 0;
				}
				if (from >= 0 && to != from && _deck != null && to < _deck.Cards.Count && _deck.Cards[from].Locked)
				{
					Say($"Card {from + 1} is locked - unlock it (right-click) to move it.");
					Redraw();
				}
				else if (from >= 0 && to != from && _deck != null && to < _deck.Cards.Count)
				{
					Change(d => { RallyCard moved = d.Cards[from]; d.Cards.RemoveAt(from); d.Cards.Insert(to, moved); _card = to; });
					Say($"Card {from + 1} moved to {to + 1}.");
				}
				else Redraw();
			};
			_strip.Children.Add(frame);
		}
		Say($"{_deck.Name}: card {_card + 1} of {_deck.Cards.Count}. Saved automatically.");
	}

	private void CheckLock()
	{
		string? reason = _lockReason();
		bool locked = reason != null;
		if (locked == _locked && (!locked || _lockText.Text == reason)) return;
		_locked = locked;
		if (locked) Commit();
		_lockNote.IsVisible = locked;
		_lockText.Text = reason;
		_overlay.Cursor = new Cursor(locked ? StandardCursorType.No : StandardCursorType.Cross);
		_name.IsEnabled = _for.IsEnabled = !locked;
	}

	// ───────────────────────── helpers

	private void Say(string text) => _status.Text = text;

	private static TextBlock Label(string text) => new TextBlock { Text = text, FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Accent, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) };

	private static Button Btn(string text, Action act)
	{
		Button b = new Button { Content = text };
		b.Click += (object? _, RoutedEventArgs _) => act();
		return b;
	}

	private static Button Btn(string text, Func<Task> act)
	{
		Button b = new Button { Content = text };
		b.Click += async (object? _, RoutedEventArgs _) => await act();
		return b;
	}

	private async Task<bool> Ask(string question)
	{
		if (TopLevel.GetTopLevel(this) is not Window owner) return false;
		bool yes = false;
		Window dialog = new Window { Title = "Rally Cards", Width = 440.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		Button ok = new Button { Content = "Yes" };
		ok.Classes.Add("accent");
		Button no = new Button { Content = "No" };
		ok.Click += (object? _, RoutedEventArgs _) => { yes = true; dialog.Close(); };
		no.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		dialog.Content = new StackPanel { Margin = new Thickness(18.0), Spacing = 12.0, Children = { new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap }, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { ok, no } } } };
		await dialog.ShowDialog(owner);
		return yes;
	}
}
