using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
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
/// Routes ▸ My Routes (v1.5 layout): the Route List on the left (blue = picked, orange = on the game), the Current Route
/// Editor in the middle (one row per mark, attached hazards indented under it, drag ≡ to reorder) and a live Route Map
/// Previewer on the right. Route Overlay Settings sits on top.
/// </summary>
public sealed partial class RoutesView
{
	private static readonly IBrush Teal = UiTheme.Brush(0xFF1E9EA6u);
	private static readonly IBrush TealEdge = UiTheme.Brush(0xFF33D1DAu);
	private static readonly IBrush PickBlue = UiTheme.Brush(0xFF2F7FE0u);
	private static readonly IBrush ActiveOrange = UiTheme.Brush(0xFFFF8A3Du);
	private static readonly IBrush DangerRed = UiTheme.Brush(0xFFE5484Du);
	private static readonly IBrush SaveGreen = UiTheme.Brush(0xFF3DDC84u);
	private static readonly IBrush LightBlue = UiTheme.Brush(0xFFCFE9F5u);
	private static readonly IBrush Ink = UiTheme.Brush(0xFF0B1418u);
	private static readonly IBrush Well = UiTheme.Brush(0xFF3A4046u);
	private static readonly IBrush RuleLine = UiTheme.Brush(0x33FFFFFFu);
	private static readonly IBrush ToggleOff = UiTheme.Brush(0xFF5A6066u);
	private static readonly IBrush[] GroupBrushes =
	{
		UiTheme.Brush(0xFFA97BFFu), UiTheme.Brush(0xFFFFE45Cu), UiTheme.Brush(0xFF3DDC84u), UiTheme.Brush(0xFFFF6FB5u), UiTheme.Brush(0xFF5CB8FFu)
	};

	/// <summary>The route picked in the Route List (blue); Edit → opens it in the editor.</summary>
	private Guid? _picked;

	private readonly StackPanel _list = new StackPanel { Spacing = 4.0 };
	private readonly Dictionary<Guid, Border> _bars = new Dictionary<Guid, Border>();
	private string _listShape = "";

	private readonly StackPanel _editorHead = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _rows = new StackPanel();
	private readonly Canvas _dropLayer = new Canvas { IsHitTestVisible = false };
	private readonly Border _dropLine = new Border { Height = 3.0, CornerRadius = new CornerRadius(1.5), IsVisible = false };
	private readonly List<(string Id, Control Row)> _markRows = new List<(string, Control)>();
	private TextBlock? _countText;
	/// <summary>
	/// Co-Driver's making tools are on (v2.0): New Route, Record, from Places and Points, the editor, Merge and Copy Points.
	/// With Co-Driver off, My Routes is Uplink's library: list, import, export, put on the game, send to Race Control.
	/// </summary>
	private readonly bool _makes = Plugins.Makes(Plugins.CoDriver);
	private TextBlock? _saveState;
	private RoutePreviewCanvas? _previewMap;

	/// <summary>Sort list by: a view only - the driving order changes only by dragging. Kept while Co-Driver runs.</summary>
	private static string _sort = "order";

	private string? _dragId;
	private string? _dropBefore;
	private bool _dropOk;

	private readonly Dictionary<Guid, List<byte[]>> _undo = new Dictionary<Guid, List<byte[]>>();
	private byte[]? _lastBytes;
	private Guid? _lastBytesFor;
	private bool _confirmClear;
	private Control? _overlayPanel;

	// ───────────────────────── layout

	private Control Layout()
	{
		Button overlaySettings = MakeButton("Route Overlay Settings", (object? _, RoutedEventArgs _) => OpenOverlaySettings());
		overlaySettings.Background = LightBlue;
		overlaySettings.Foreground = Ink;
		overlaySettings.HorizontalAlignment = HorizontalAlignment.Center;
		overlaySettings.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
		ToolTip.SetTip(overlaySettings, "Which route is on the game (the Route List's orange route), comparing routes, the mark key, and the route overlay's look");

		// The editor never grows past 640 (a wide window gives the room to the previewer); on a small window both shrink.
		// v1.5: the Route List is as wide as you drag it (its right edge, from 260 px up); the editor and the map make room.
		ColumnDefinitions columns = new ColumnDefinitions("260,14,3*,14,2*");
		columns[0].Width = new GridLength(Math.Max(MinListWidth, _listWidth));
		columns[0].MinWidth = MinListWidth;
		columns[2].MaxWidth = 640.0;
		columns[2].MinWidth = 480.0;
		columns[4].MinWidth = 240.0;
		Grid grid = new Grid
		{
			ColumnDefinitions = columns,
			RowDefinitions = new RowDefinitions("Auto,*"),
			Margin = new Thickness(16.0, 4.0, 16.0, 16.0)
		};
		Grid.SetColumnSpan(overlaySettings, 5);
		grid.Children.Add(overlaySettings);
		Control left = RouteListCard();
		Grid.SetRow(left, 1);
		grid.Children.Add(left);
		Control splitter = ListSplitter(grid, columns);
		Grid.SetRow(splitter, 1);
		Grid.SetColumn(splitter, 1);
		grid.Children.Add(splitter);
		Control editor = EditorCard();
		Grid.SetRow(editor, 1);
		Grid.SetColumn(editor, 2);
		grid.Children.Add(editor);
		Control preview = PreviewCard();
		Grid.SetRow(preview, 1);
		Grid.SetColumn(preview, 4);
		grid.Children.Add(preview);
		// A window too narrow for all three columns scrolls sideways instead of cutting the editor off. The grid gets the
		// window's width (at least what the columns need), so the star columns share real room instead of growing to their content.
		ScrollViewer scroller = new ScrollViewer { Content = grid, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled };
		// The grid's own margin (16 each side) comes on top of its width, so it gets the window's width less those 32 -
		// otherwise the Route Map Previewer on the right was always cut off by 32 pixels (owner, 27 Dec).
		void Fit(double width) => grid.Width = Math.Max(width - grid.Margin.Left - grid.Margin.Right, columns[0].Width.Value + 14.0 + 480.0 + 14.0 + 240.0 + 28.0);
		scroller.SizeChanged += (object? _, SizeChangedEventArgs e) => { Fit(e.NewSize.Width); FitTools(); };
		// v2.0.2 (owner, 27 Dec): on a narrow window the page scrolls sideways and the editor card is wider than what shows;
		// the toolbar wraps to the part of the card you can see, so it never runs past the panel.
		void FitTools()
		{
			if (_toolbar == null || editor.TranslatePoint(new Point(0.0, 0.0), scroller) is not { } at) return;
			double seen = scroller.Viewport.Width - Math.Max(0.0, at.X) - 28.0;
			_toolbar.MaxWidth = Math.Max(220.0, Math.Min(seen, Math.Max(220.0, editor.Bounds.Width - 28.0)));
		}
		scroller.ScrollChanged += (object? _, ScrollChangedEventArgs _) => FitTools();
		editor.SizeChanged += (object? _, SizeChangedEventArgs _) => FitTools();
		_refit = () => Fit(scroller.Bounds.Width);
		return scroller;
	}

	private const double MinListWidth = 260.0;
	private static double _listWidth = RouteListWidth.Load();
	private Action? _refit;

	/// <summary>The Route List's right edge: drag it to widen the list (never below 260 px); the editor and the map shrink.</summary>
	private Control ListSplitter(Grid grid, ColumnDefinitions columns)
	{
		Border grip = new Border { Width = 4.0, CornerRadius = new CornerRadius(2.0), Background = RuleLine, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Stretch, Margin = new Thickness(0.0, 40.0) };
		Border hit = new Border { Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.SizeWestEast), Child = grip };
		ToolTip.SetTip(hit, "Drag to make the Route List wider or narrower (double-click: back to its narrowest)");
		double? startX = null;
		double startWidth = 0.0;
		hit.PointerEntered += (object? _, PointerEventArgs _) => grip.Background = Teal;
		hit.PointerExited += (object? _, PointerEventArgs _) => { if (startX == null) grip.Background = RuleLine; };
		hit.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (e.ClickCount == 2) { SetListWidth(columns, MinListWidth); RouteListWidth.Save(_listWidth); e.Handled = true; return; }
			startX = e.GetPosition(grid).X;
			startWidth = columns[0].ActualWidth;
			e.Pointer.Capture(hit);
			e.Handled = true;
		};
		hit.PointerMoved += (object? _, PointerEventArgs e) =>
		{
			if (startX is not double x0) return;
			// The most it can take: what's left once the editor (480) and the map (240) have their least.
			double most = Math.Max(MinListWidth, grid.Bounds.Width - 28.0 - 28.0 - 480.0 - 240.0);
			SetListWidth(columns, Math.Clamp(startWidth + e.GetPosition(grid).X - x0, MinListWidth, most));
		};
		hit.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
		{
			if (startX == null) return;
			startX = null;
			grip.Background = RuleLine;
			e.Pointer.Capture(null);
			RouteListWidth.Save(_listWidth);
		};
		return hit;
	}

	private void SetListWidth(ColumnDefinitions columns, double width)
	{
		_listWidth = width;
		columns[0].Width = new GridLength(width);
		_refit?.Invoke();
	}

	private static TextBlock CardTitle(string text) => new TextBlock { Text = text, FontSize = 13.0, FontWeight = FontWeight.Bold };

	// ───────────────────────── Route List

	private Control RouteListCard()
	{
		StackPanel inner = new StackPanel { Spacing = 8.0 };
		inner.Children.Add(CardTitle("Route List"));
		Border well = new Border
		{
			Background = Well,
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(6.0),
			Height = 300.0,
			Child = new ScrollViewer { Content = _list, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }
		};
		ContextMenu wellMenu = new ContextMenu
		{
			ItemsSource = _makes ? new object[]
			{
				MenuItem("New Route", true, NewRouteNow),
				MenuItem("New Route from Places…", true, () => OpenFromPlaces(null)),
				MenuItem("New Route from Points…", true, () => OpenNewFromPoints(null)),
				MenuItem("Record a Route…", true, OpenRecorder),
				MenuItem("Import…", true, () => _ = ImportAsync())
			} : new object[] { MenuItem("Import…", true, () => _ = ImportAsync()) }
		};
		well.ContextMenu = wellMenu;
		inner.Children.Add(well);
		WrapPanel buttons = new WrapPanel { Orientation = Orientation.Horizontal };
		Button import = MakeButton("Import", (object? _, RoutedEventArgs _) => _ = ImportAsync());
		ToolTip.SetTip(import, "Add a route file to the list (it stays where it is; saves go back to it)");
		Button export = MakeButton("Export", (object? _, RoutedEventArgs _) =>
		{
			if (PickedLayer() is { } layer) { FlushPending(); _ = ExportAsync(layer); }
			else Say("pick a route in the list first");
		});
		ToolTip.SetTip(export, "Save the picked route as a file to share or keep");
		Button exportPoints = MakeButton("Export Points", (object? _, RoutedEventArgs _) =>
		{
			if (PickedLayer() is { } layer) OpenExportPoints(layer);
			else Say("pick a route in the list first");
		});
		ToolTip.SetTip(exportPoints, "Tick some of the picked route's points and save just those as a route file");
		Button fromPoints = MakeButton("New from Points…", (object? _, RoutedEventArgs _) => OpenNewFromPoints(PickedLayer()));
		ToolTip.SetTip(fromPoints, "A new route made of points you tick in your routes (all on one moon or planet), with everything about them");
		Button edit = MakeButton("Edit →", (object? _, RoutedEventArgs _) => EditPicked());
		edit.Background = ActiveOrange;
		edit.Foreground = Ink;
		edit.FontWeight = FontWeight.SemiBold;
		ToolTip.SetTip(edit, "Open the picked (blue) route in the Current Route Editor");
		foreach (Button b in _makes ? new[] { import, export, exportPoints, fromPoints, edit } : new[] { import, export, exportPoints })
		{
			b.FontSize = 12.0;
			b.Padding = new Thickness(8.0, 2.0);
			b.Margin = new Thickness(0.0, 0.0, 6.0, 6.0);
			buttons.Children.Add(b);
		}
		inner.Children.Add(buttons);
		inner.Children.Add(Hint("Click a route to pick it (blue). Double-click a route to put it on the game (orange). Right-click a route for more."));
		Border card = RouteBarLook.Panel();
		card.VerticalAlignment = VerticalAlignment.Top;
		card.Child = inner;
		return card;
	}

	private RouteLayer? PickedLayer() => _picked is Guid id ? _vm.Store.Find(id) : null;

	/// <summary>The list, rebuilt only when a route is added, removed, renamed, saved or put on the game.</summary>
	private void FillList(IReadOnlyList<RouteLayer> all)
	{
		string shape = string.Join("|", all.Select(l => $"{l.Id}:{l.Name}:{l.Points.Count}:{_vm.Store.ActiveId == l.Id}:{_vm.Store.HasUnsaved(l.Id)}:{_vm.Store.FileOf(l.Id) != null}:{_vm.Store.IsMissing(l.Id)}"));
		if (shape != _listShape)
		{
			_listShape = shape;
			_routeIds.Clear();
			_bars.Clear();
			_list.Children.Clear();
			if (all.Count == 0) _list.Children.Add(new TextBlock { Text = "No routes yet - New Route, Record or Import.", FontSize = 12.0, Foreground = DimBrush, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4.0) });
			foreach (RouteLayer layer in all)
			{
				_routeIds.Add(layer.Id);
				Border bar = RouteBar(layer);
				_bars[layer.Id] = bar;
				_list.Children.Add(bar);
			}
		}
		RestyleList();
	}

	private Border RouteBar(RouteLayer layer)
	{
		Guid id = layer.Id;
		string state = _vm.Store.IsMissing(id) ? "file missing" : _vm.Store.FileOf(id) == null ? "not saved yet" : _vm.Store.HasUnsaved(id) ? "unsaved" : "";
		TextBlock name = new TextBlock { Text = layer.Name, FontSize = 12.0, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
		TextBlock count = new TextBlock { Text = layer.Points.Count.ToString(CultureInfo.InvariantCulture) + (state.Length > 0 ? " · " + state : ""), FontSize = 11.0, Opacity = 0.8, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6.0, 0.0, 0.0, 0.0) };
		DockPanel dock = new DockPanel();
		DockPanel.SetDock(count, Dock.Right);
		dock.Children.Add(count);
		dock.Children.Add(name);
		Border bar = new Border
		{
			CornerRadius = new CornerRadius(Ui.RadiusInner),
			Padding = new Thickness(8.0, 6.0),
			BorderThickness = new Thickness(2.0),
			Child = dock,
			Cursor = new Cursor(StandardCursorType.Hand)
		};
		bar.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			PointerPointProperties props = e.GetCurrentPoint(bar).Properties;
			if (props.IsLeftButtonPressed)
			{
				Pick(id);
				if (e.ClickCount >= 2) PutOnOverlay(id);
				e.Handled = true;
			}
			else if (props.IsRightButtonPressed) Pick(id);
		};
		bar.ContextMenu = RouteMenu(id);
		return bar;
	}

	/// <summary>Colors the bars without rebuilding them: orange on the game, blue picked, teal the rest.</summary>
	private void RestyleList()
	{
		foreach (var (id, bar) in _bars)
		{
			bool active = _vm.Store.ActiveId == id, picked = _picked == id, editing = _selected == id;
			bar.Background = active ? ActiveOrange : picked ? PickBlue : Teal;
			bar.BorderBrush = active && picked ? PickBlue : Brushes.Transparent;
			IBrush fg = active ? Ink : Brushes.White;
			if (bar.Child is DockPanel d)
				foreach (Control c in d.Children)
					if (c is TextBlock t) { t.Foreground = fg; if (t.Opacity == 1.0) t.FontWeight = editing ? FontWeight.Bold : FontWeight.Normal; }
			ToolTip.SetTip(bar, (active ? "On the game. " : "") + (editing ? "Open in the editor. " : "") + "Double-click to put it on the game; right-click for more.");
		}
	}

	private void Pick(Guid id)
	{
		_picked = id;
		RestyleList();
	}

	/// <summary>Edit →: the picked route goes into the Current Route Editor.</summary>
	private void EditPicked()
	{
		if (_picked is not Guid id || _vm.Store.Find(id) is not { } layer) { Say("pick a route in the list first"); return; }
		if (_selected == id) { Say("'" + layer.Name + "' is already in the editor"); return; }
		FlushPending();
		_selected = id;
		_confirmClear = false;
		_confirmDelete = false;
		_confirmDiscard = false;
		Say("'" + layer.Name + "' is open in the editor");
		Redraw();
	}

	/// <summary>Double-click: this route is the one on the game (the Route List is where the overlay's route is chosen).</summary>
	private void PutOnOverlay(Guid id)
	{
		if (_vm.Store.Find(id) is not { } layer) return;
		_overlayFollowsEditor = false;
		WriteFollows(false);
		if (_vm.Store.OverlayHidden) _vm.Store.SetOverlayHidden(false);
		MakeOverlay(id);
		Say("'" + layer.Name + "' is on the game now");
	}

	private ContextMenu RouteMenu(Guid id)
	{
		RouteLayer? L() => _vm.Store.Find(id);
		void With(Action<RouteLayer> act) { if (L() is { } l) act(l); }
		var items = new List<object>
		{
			MenuItem("Edit in the Current Route Editor", _makes, () => { Pick(id); EditPicked(); }),
			MenuItem("Put on the Game (active)", true, () => PutOnOverlay(id)),
			MenuItem("Take off the Game", true, () => { if (_vm.Store.ActiveId == id) { _overlayFollowsEditor = false; WriteFollows(false); _vm.Store.SetActive(null); Say("no route on the game"); } }),
			MenuItem("Rename…", true, () => With(l => _ = RenameAsync(l))),
			new Separator(),
			MenuItem("Export…", true, () => With(l => { FlushPending(); _ = ExportAsync(l); })),
			MenuItem("Export Points…", true, () => With(OpenExportPoints)),
			// v2.1: only event staff (with a staff key) send routes to Race Control; the track shows up in Race Control ▸ Tracks.
			MenuItem(_vm.IsStaff() ? "Send to Race Control as a Track" : "Send to Race Control as a Track (Staff Key Needed)", _vm.IsStaff(), () => With(l => { FlushPending(); _ = SendTrackAsync(l); })),
			MenuItem("Save as a Track File…", true, () => With(l => { FlushPending(); _ = ExportTrackAsync(l); })),
			new Separator(),
			MenuItem("Merge with Other Routes…", true, () => With(OpenMerge)),
			MenuItem("Copy Points from Another Route…", true, () => With(OpenCopyPoints)),
			MenuItem("Add a Finish at the Start", true, () => With(l =>
			{
				if (!l.FinishAtStart()) { Say("nothing to copy, or the route is full"); return; }
				_vm.Save(l);
				Say("Finish added at the start's spot: the route starts and finishes there");
			})),
			MenuItem("Show All Points", true, () => With(l => SetAllShown(l, shown: true))),
			MenuItem("Hide All Points", true, () => With(l => SetAllShown(l, shown: false))),
			new Separator(),
			MenuItem("New Route", true, NewRouteNow),
			MenuItem("New Route from Places…", true, () => OpenFromPlaces(null)),
			MenuItem("New Route from These Points…", true, () => OpenNewFromPoints(L())),
			MenuItem("Record a Route…", true, OpenRecorder),
			new Separator(),
			MenuItem("Remove from My Routes", true, () => With(l => _ = UnlinkAsync(l))),
			MenuItem("Delete Route File…", true, () => With(l => _ = DeleteAsync(l)))
		};
		if (!_makes)
		{
			// Co-Driver off: no making or changing routes, just the library (and a way to switch it on).
			string[] making = { "Edit in the Current Route Editor", "Merge with Other Routes…", "Copy Points from Another Route…", "New Route", "New Route from Places…", "New Route from These Points…", "Record a Route…" };
			items.RemoveAll(i => i is MenuItem m && making.Contains(m.Header as string));
			for (int i = items.Count - 1; i > 0; i--) if (items[i] is Separator && items[i - 1] is Separator) items.RemoveAt(i);
			items.Add(new Separator());
			items.Add(MenuItem("Switch On Co-Driver (Make and Edit Routes)", true, () => Plugins.Set(Plugins.CoDriver, true)));
		}
		return new ContextMenu { ItemsSource = items };
	}

	private static MenuItem MenuItem(string header, bool enabled, Action act)
	{
		MenuItem m = new MenuItem { Header = header, IsEnabled = enabled };
		m.Click += (object? _, RoutedEventArgs _) => act();
		return m;
	}

	private void NewRouteNow()
	{
		RouteLayer layer = _vm.NewRoute();
		_selected = layer.Id;
		_picked = layer.Id;
		Say("'" + layer.Name + "' made - go to a spot and press Mark Here (or the mark key).");
		Redraw();
	}

	private void OpenRecorder()
	{
		if (Host is not { } host) return;
		new RouteRecorderWindow(_vm, (RouteLayer made) =>
		{
			_selected = made.Id;
			_picked = made.Id;
			Say("'" + made.Name + "' recorded - " + made.Points.Count + " points. Set icons, colors and notes in the editor.");
			Redraw();
		}).Show(host);
	}

	private async Task RenameAsync(RouteLayer layer)
	{
		string? name = await AskText("Rename route", "New name for '" + layer.Name + "'", layer.Name);
		if (name == null || RouteLayer.Trimmed(name).Length == 0 || RouteLayer.Trimmed(name) == layer.Name) return;
		layer.Name = RouteLayer.Trimmed(name);
		_vm.Save(layer);
		Say("renamed to '" + layer.Name + "'");
	}

	private async Task UnlinkAsync(RouteLayer layer)
	{
		if (_vm.Store.HasUnsaved(layer.Id) && !await Confirm("'" + layer.Name + "' has unsaved changes. Take it off My Routes and drop them?", "Remove")) return;
		string? file = _vm.Store.FileOf(layer.Id);
		_vm.Store.Unlink(layer.Id);
		Say(file != null ? $"'{layer.Name}' taken off My Routes - its file is still at {file}" : $"'{layer.Name}' removed (it was never saved)");
	}

	private async Task DeleteAsync(RouteLayer layer)
	{
		if (!await Confirm("Delete '" + layer.Name + "' and its file? This can't be undone.", "Delete")) return;
		Say(_vm.Store.Delete(layer.Id, out string problem) ? ("'" + layer.Name + "' deleted, file and all") : problem);
	}

	private async Task<bool> Confirm(string text, string yes)
	{
		if (Host is not { } host) return false;
		bool ok = false;
		Window ask = new Window { Title = "Uplink · My Routes", Width = 420.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		Button go = new Button { Content = yes };
		go.Classes.Add("accent");
		go.Click += (object? _, RoutedEventArgs _) => { ok = true; ask.Close(); };
		Button cancel = new Button { Content = "Cancel" };
		cancel.Click += (object? _, RoutedEventArgs _) => ask.Close();
		ask.Content = new StackPanel
		{
			Margin = new Thickness(16.0),
			Spacing = 16.0,
			Children =
			{
				new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, HorizontalAlignment = HorizontalAlignment.Right, Children = { go, cancel } }
			}
		};
		await ask.ShowDialog(host);
		return ok;
	}

	private async Task<string?> AskText(string title, string prompt, string start)
	{
		if (Host is not { } host) return null;
		string? result = null;
		Window ask = new Window { Title = "Uplink · " + title, Width = 420.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		TextBox box = new TextBox { Text = start, MaxLength = RouteLayer.MaxNameLength };
		Button ok = new Button { Content = "OK" };
		ok.Classes.Add("accent");
		ok.Click += (object? _, RoutedEventArgs _) => { result = box.Text ?? ""; ask.Close(); };
		box.KeyDown += (object? _, KeyEventArgs e) => { if (e.Key == Key.Enter) { result = box.Text ?? ""; ask.Close(); } };
		Button cancel = new Button { Content = "Cancel" };
		cancel.Click += (object? _, RoutedEventArgs _) => ask.Close();
		ask.Content = new StackPanel
		{
			Margin = new Thickness(16.0),
			Spacing = 12.0,
			Children =
			{
				new TextBlock { Text = prompt, TextWrapping = TextWrapping.Wrap },
				box,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, HorizontalAlignment = HorizontalAlignment.Right, Children = { ok, cancel } }
			}
		};
		ask.Opened += (object? _, EventArgs _) => { box.Focus(); box.SelectAll(); };
		await ask.ShowDialog(host);
		return result;
	}

	// ───────────────────────── Route Overlay Settings

	private void OpenOverlaySettings()
	{
		if (Host is not { } host) return;
		_overlayPanel ??= OverlayChoice();
		FillOverlay();
		RouteLayer? editing = _selected is Guid s ? _vm.Store.Find(s) : null;
		StackPanel body = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0) };
		body.Children.Add(Heading("ON THE GAME"));
		body.Children.Add(Hint("The route on the game is the orange one in the Route List (double-click a route there). Or let it follow the route open in the editor."));
		body.Children.Add(_overlayPanel);
		body.Children.Add(Heading("USE"));
		CheckBox markInto = Toggle("Mark key adds points to the route on the game", _vm.Store.MarkIntoActive, (bool on) => _vm.Store.SetMarkIntoActive(on));
		ToolTip.SetTip(markInto, "On: the mark key adds your position to the route on the game. Off: it saves a place as before (Saved places).");
		body.Children.Add(markInto);
		if (editing != null)
		{
			CheckBox obstacles = Toggle("Obstacles are waypoints ('" + editing.Name + "')", editing.ObstaclesAreWaypoints, (bool on) =>
			{
				editing.ObstaclesAreWaypoints = on;
				_vm.Save(editing);
			});
			ToolTip.SetTip(obstacles, "On: every mark is a waypoint you drive to in order. Off: obstacles (cautions, hazards and terrain icons) are only markers that show with a waypoint. Attached points are never waypoints.");
			body.Children.Add(obstacles);
		}
		Button restart = MakeButton("Restart from 1", (object? _, RoutedEventArgs _) =>
		{
			_vm.ResetProgress();
			Say("following the route from point 1 again");
		});
		ToolTip.SetTip(restart, "The overlay's NEXT banner follows you along the route; this starts it again at the first point.");
		Button more = MakeButton("More: Panels / HUD ▸ Route overlay", (object? _, RoutedEventArgs _) => AppNavigator.Go("hud"));
		body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { restart, more } });
		Window w = new Window
		{
			Title = "Uplink · Route Overlay Settings",
			Width = 460.0,
			SizeToContent = SizeToContent.Height,
			CanResize = false,
			WindowStartupLocation = WindowStartupLocation.CenterOwner,
			Content = body
		};
		// The overlay choice is built once and moves between dialogs: let go of it when this one closes.
		w.Closed += (object? _, EventArgs _) => body.Children.Remove(_overlayPanel);
		w.ShowDialog(host);
	}

	// ───────────────────────── Current Route Editor

	private Control EditorCard()
	{
		Grid rowsHost = new Grid();
		rowsHost.Children.Add(_rows);
		_dropLine.Background = ActiveOrange;
		_dropLayer.Children.Add(_dropLine);
		rowsHost.Children.Add(_dropLayer);
		ScrollViewer scroll = new ScrollViewer { Content = rowsHost, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		DockPanel dock = new DockPanel();
		// v2.0.2: the shared map toolbar (as on the Route Map), and a place for its tools' small forms.
		// v2.0.3 (owner, 27 Dec): small and expandable - one slim row until Tools ▾ opens the rest.
		_toolbar = new MapToolbar(Uplink.Navigation.Editing.MapViews.MyRoutes, this, collapsible: true);
		_toolbar.ListenTo(this);
		_toolbar.HorizontalAlignment = HorizontalAlignment.Left;
		StackPanel tools = new StackPanel { Children = { _toolbar, _formHost } };
		DockPanel.SetDock(tools, Dock.Top);
		dock.Children.Add(tools);
		DockPanel.SetDock(_editorHead, Dock.Top);
		dock.Children.Add(_editorHead);
		dock.Children.Add(scroll);
		Border card = RouteBarLook.Panel();
		card.Child = dock;
		return card;
	}

	private void Redraw()
	{
		FlushPending();
		_building = true;
		try
		{
			IReadOnlyList<RouteLayer> all = _vm.Store.All;
			if (_selected is Guid id && all.All((RouteLayer l) => l.Id != id))
			{
				_selected = all.FirstOrDefault()?.Id;
			}
			if (_picked is Guid pk && all.All((RouteLayer l) => l.Id != pk)) _picked = null;
			_picked ??= _selected;
			FillList(all);
			// "Follow the route open in the editor": the route on the game follows what's open here.
			EditorRoute = _selected;
			if (_overlayFollowsEditor && _selected is Guid follow && _vm.Store.ActiveId != follow) MakeOverlay(follow);
			FillOverlay();
			RouteLayer? layer = (_selected is Guid s) ? _vm.Store.Find(s) : null;
			TrackUndo(layer);
			DrawEditor(layer);
			_previewMap?.Show(layer);
		}
		finally
		{
			_building = false;
		}
	}

	/// <summary>After an edit typed on this page: the list, the counts and the preview (the rows already show it).</summary>
	private void RedrawList()
	{
		_building = true;
		try
		{
			FillList(_vm.Store.All);
			FillOverlay();
			RouteLayer? layer = (_selected is Guid s) ? _vm.Store.Find(s) : null;
			TrackUndo(layer);
			if (layer != null)
			{
				if (_countText != null) _countText.Text = CountText(layer);
				if (_saveState != null) SetSaveState(layer);
			}
			_previewMap?.Show(layer);
		}
		finally { _building = false; }
	}

	private static string CountText(RouteLayer layer) => "Current Route Editor · " + layer.Points.Count + " point" + (layer.Points.Count == 1 ? "" : "s");

	private void SetSaveState(RouteLayer layer)
	{
		bool unsaved = _vm.Store.HasUnsaved(layer.Id);
		bool hasFile = _vm.Store.FileOf(layer.Id) != null && !_vm.Store.IsMissing(layer.Id);
		_saveState!.Text = !hasFile ? "Not saved yet - Save picks its file" : unsaved ? "Unsaved changes (they show on the game already)" : "All changes saved";
		_saveState.Foreground = unsaved || !hasFile ? WarnBrush : DimBrush;
	}

	private void DrawEditor(RouteLayer? layer)
	{
		_editorHead.Children.Clear();
		_rows.Children.Clear();
		_markRows.Clear();
		_dropLine.IsVisible = false;
		if (!_makes)
		{
			_countText = null;
			_saveState = null;
			_editorHead.Children.Add(CardTitle("Route Editor"));
			_editorHead.Children.Add(Hint(Plugins.OffNote(Plugins.CoDriver, "Making and editing routes") + " Your routes stay here: put one on the game, export it or send it to Race Control from the Route List."));
			Button on = HeadButton("Switch On Co-Driver", Teal, Ink, (object? _, RoutedEventArgs _) => Plugins.Set(Plugins.CoDriver, true));
			on.Margin = new Thickness(0.0, 4.0, 0.0, 6.0);
			on.HorizontalAlignment = HorizontalAlignment.Left;
			_editorHead.Children.Add(on);
			_editorHead.Children.Add(_status);
			return;
		}
		if (layer == null)
		{
			_countText = null;
			_saveState = null;
			_editorHead.Children.Add(CardTitle("Current Route Editor"));
			_editorHead.Children.Add(Hint("No route open. Press New Route, record one, or pick a route in the Route List and press Edit →. Then go to each spot in the game and press Mark Here (or the mark key, Ctrl+F8 unless changed)."));
			WrapPanel start = new WrapPanel { Orientation = Orientation.Horizontal };
			Button make = HeadButton("New Route", Teal, Ink, (object? _, RoutedEventArgs _) => NewRouteNow());
			foreach (Control c in new Control[] { make, MakeButton("Record a Route…", (object? _, RoutedEventArgs _) => OpenRecorder()), MakeButton("New Route from Places…", (object? _, RoutedEventArgs _) => OpenFromPlaces(null)), MakeButton("New Route from Points…", (object? _, RoutedEventArgs _) => OpenNewFromPoints(null)) })
			{
				c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0);
				start.Children.Add(c);
			}
			_editorHead.Children.Add(start);
			_editorHead.Children.Add(_status);
			return;
		}

		// Title with New Route and Mark Here on its right (inside the card); the name and its moon below.
		_countText = CardTitle(CountText(layer));
		_countText.VerticalAlignment = VerticalAlignment.Center;
		_countText.TextTrimming = TextTrimming.CharacterEllipsis;
		StackPanel titles = new StackPanel { Spacing = 4.0 };
		TextBox name = new TextBox { Text = layer.Name, FontSize = 12.0, Watermark = "route name", MinWidth = 200.0, MaxWidth = 300.0, MaxLength = RouteLayer.MaxNameLength, HorizontalAlignment = HorizontalAlignment.Left };
		Commit(name, (string text) =>
		{
			if (RouteLayer.Trimmed(text).Length > 0 && RouteLayer.Trimmed(text) != layer.Name)
			{
				layer.Name = RouteLayer.Trimmed(text);
				_vm.Save(layer);
			}
		});
		bool arena = Uplink.Navigation.ArenaCommander.Is(layer.Container);
		string forText = (layer.ForMapName.Length > 0 ? "for " + layer.ForMapName : arena ? "Arena Commander" : "any track on its moon") + (layer.Container.Length > 0 && !arena ? " · " + layer.Container : "");
		TextBlock forLine = new TextBlock { Text = forText, FontSize = 11.0, Foreground = DimBrush, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
		ToolTip.SetTip(forLine, forText);
		Grid nameRow = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		nameRow.Children.Add(name);
		forLine.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		Grid.SetColumn(forLine, 1);
		nameRow.Children.Add(forLine);
		Button newRoute = HeadButton("New Route", Teal, Ink, (object? _, RoutedEventArgs _) => NewRouteNow());
		ToolTip.SetTip(newRoute, "Make a new, empty route in the Route List and open it here");
		Button markHere = HeadButton("Mark Here", ActiveOrange, Ink, (object? _, RoutedEventArgs _) => Say(_vm.MarkInto(layer, null)));
		ToolTip.SetTip(markHere, "Add where you are in the game now as a mark (it goes where \"new places go\" says)");
		StackPanel heads = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, VerticalAlignment = VerticalAlignment.Top, Children = { newRoute, markHere } };
		Grid top = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		top.Children.Add(_countText);
		Grid.SetColumn(heads, 1);
		top.Children.Add(heads);
		_editorHead.Children.Add(top);
		titles.Children.Add(nameRow);
		// v2.1.4 (owner): a route with a start/finish gate is a lap circuit; its own switch says whether practice times laps.
		if (layer.Points.Any(o => o.Gate?.Kind == RouteGate.Start))
		{
			var lapsOn = new ToggleSwitch { Content = "Lap Timing: times a lap every pass through the start/finish line in practice", IsChecked = layer.LapsEnabled, FontSize = 12.0 };
			ToolTip.SetTip(lapsOn, "Used when a racer leaves lap timing to the route (Settings ▸ Race Panel ▸ Lap Board). A racer can also turn it on or off for themselves.");
			lapsOn.IsCheckedChanged += (object? _, RoutedEventArgs _) => { layer.LapsEnabled = lapsOn.IsChecked == true; _vm.Save(layer); };
			titles.Children.Add(lapsOn);
		}
		// v2.1.4: on an Arena Commander map (they all read as "planet"), the route names its map.
		if (arena || layer.Place.Length > 0)
		{
			TextBox place = new TextBox { Text = layer.Place, FontSize = 12.0, Watermark = "Arena map, e.g. Hathor Highlands · Crossroads of Crime", MinWidth = 300.0, MaxWidth = 420.0, MaxLength = 120, HorizontalAlignment = HorizontalAlignment.Left };
			ToolTip.SetTip(place, "Every Arena Commander map reads as the same \"planet\", so write which map (and the track's own name for it) here. It shows in the lists and on tracks made from this route.");
			Commit(place, (string text) =>
			{
				if (text.Trim() != layer.Place)
				{
					layer.Place = text.Trim();
					_vm.Save(layer);
				}
			});
			titles.Children.Add(place);
		}
		_editorHead.Children.Add(titles);

		// Save, Save as, Undo, Clear, Show All, Record · party member + Mark Party.
		bool hasFile = _vm.Store.FileOf(layer.Id) != null && !_vm.Store.IsMissing(layer.Id);
		Button save = SmallTool(hasFile ? "+ Save" : "+ Save…", async (object? _, RoutedEventArgs _) =>
		{
			FlushPending();
			RouteLayer current = _vm.Store.Find(layer.Id) ?? layer;
			var (_, message) = await RouteFiles.SaveAsync(this, _vm.Store, current);
			Say(message + UnmarkedWarning(current));
		});
		save.Background = SaveGreen;
		save.Foreground = Ink;
		ToolTip.SetTip(save, hasFile ? "Write the route, with every change, to its file in the Route List: " + _vm.Store.FileOf(layer.Id) : "This route has no file yet: pick where to keep it (later saves go back to that file).");
		Button saveAs = SmallTool("Save as", async (object? _, RoutedEventArgs _) =>
		{
			FlushPending();
			RouteLayer current = _vm.Store.Find(layer.Id) ?? layer;
			var (_, message) = await RouteFiles.SaveAsync(this, _vm.Store, current, saveAs: true);
			Say(message + UnmarkedWarning(current));
		});
		ToolTip.SetTip(saveAs, "Save the route to a new file; that file is its file from now on.");
		Button undo = SmallTool("Undo", (object? _, RoutedEventArgs _) => Undo(layer));
		ToolTip.SetTip(undo, "Undo the last change to this route (step by step, while Uplink runs). Discard all changes since the last save: right-click Undo.");
		undo.ContextMenu = new ContextMenu
		{
			ItemsSource = new object[]
			{
				MenuItem("Discard All Changes Since the Last Save", _vm.Store.HasUnsaved(layer.Id), () =>
				{
					_pending.Clear();
					Say(RouteFiles.Discard(_vm.Store, layer));
				})
			}
		};
		Button clear = SmallTool(_confirmClear ? "Really clear?" : "Clear", (object? _, RoutedEventArgs _) =>
		{
			if (!_confirmClear)
			{
				_confirmClear = true;
				Say("Clear takes every mark off '" + layer.Name + "' (locked marks stay). Press Really clear? to do it - Undo brings them back.");
				Redraw();
				return;
			}
			_confirmClear = false;
			int before = layer.Points.Count;
			layer.Points.RemoveAll(p => !p.Locked);
			_vm.Save(layer);
			Say("cleared " + (before - layer.Points.Count) + " points - Undo brings them back");
		});
		clear.Background = DangerRed;
		clear.Foreground = Brushes.White;
		Button showAll = SmallTool("Show All", (object? _, RoutedEventArgs _) => SetAllShown(layer, shown: true));
		ToolTip.SetTip(showAll, "Show every mark (on the HUD, Nav Map and maps). Hide them all: right-click the route in the Route List.");
		Button record = SmallTool("Record", (object? _, RoutedEventArgs _) => OpenRecorder());
		ToolTip.SetTip(record, "Record a route: fly or drive it and Uplink keeps a point every N meters or seconds, plus wherever you press the mark key.");
		WrapPanel tools = new WrapPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
		foreach (Button b in new[] { save, saveAs, undo, clear, showAll, record })
		{
			b.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			tools.Children.Add(b);
		}
		IReadOnlyList<PartySpot> spots = _vm.PartySpots();
		ComboBox who = new ComboBox { Width = 140.0, FontSize = 11.0, PlaceholderText = spots.Count == 0 ? "no party members nearby" : "choose a party member", IsEnabled = spots.Count > 0, VerticalAlignment = VerticalAlignment.Center };
		foreach (PartySpot spot in spots) who.Items.Add(new ComboBoxItem { Content = spot.Name, Tag = spot });
		Button markParty = SmallTool("Mark Party", (object? _, RoutedEventArgs _) =>
		{
			if ((who.SelectedItem as ComboBoxItem)?.Tag is not PartySpot chosen) { Say("choose a party member first"); return; }
			PartySpot? now = _vm.PartySpots().FirstOrDefault(p => p.Uuid == chosen.Uuid) ?? chosen;
			Say(_vm.AddSpot(layer, now, null));
		});
		markParty.IsEnabled = spots.Count > 0;
		ToolTip.SetTip(markParty, "Add where that party member is right now as a mark. They must be in your party, on the same moon or planet, with Party markers on.");
		_editorHead.Children.Add(SplitRow(tools, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { who, markParty } }));

		// Sort list by · where new places go + Add Places.
		ComboBox sort = new ComboBox { Width = 210.0, FontSize = 11.0, VerticalAlignment = VerticalAlignment.Center };
		string[] sortTags = { "order", "newest", "reverse", "hazards" };
		foreach (string label in new[] { "Sort: route order (from start)", "Sort: newest at the top", "Sort: from the finish", "Sort: hazards and obstacles first" })
			sort.Items.Add(new ComboBoxItem { Content = label });
		sort.SelectedIndex = Math.Max(0, Array.IndexOf(sortTags, _sort));
		ToolTip.SetTip(sort, "Only how the list is shown - the order drivers follow changes only by dragging ≡ (in route order).");
		sort.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_building || sort.SelectedIndex < 0) return;
			_sort = sortTags[sort.SelectedIndex];
			Dispatcher.UIThread.Post(Redraw);
		};
		Control insert = InsertChoice(layer);
		if (insert is ComboBox ic) { ic.MinWidth = 0.0; ic.Width = 210.0; ic.FontSize = 11.0; }
		Button addPlaces = SmallTool("Add Places", (object? _, RoutedEventArgs _) => OpenFromPlaces(layer));
		// v1.5.4: points from a spreadsheet (e.g. Starmap.space), for this route's moon or planet, added at the end.
		Button addSheet = SmallTool("Add from CSV", (object? _, RoutedEventArgs _) => _ = AddFromSheetAsync(layer));
		ToolTip.SetTip(addSheet, "Add points from a spreadsheet (CSV, e.g. a Starmap.space location sheet): the rows on this route's moon or planet go at the end");
		ToolTip.SetTip(addPlaces, "Add saved places, a places file or another route's points to this route");
		_editorHead.Children.Add(SplitRow(sort, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { insert, addPlaces, addSheet } }));

		_saveState = new TextBlock { FontSize = 11.0, VerticalAlignment = VerticalAlignment.Center };
		SetSaveState(layer);
		_editorHead.Children.Add(_saveState);
		string warning = _vm.TrackWarning(layer);
		if (warning.Length > 0) _editorHead.Children.Add(new TextBlock { Text = warning, Foreground = WarnBrush, FontSize = 11.0, TextWrapping = TextWrapping.Wrap });
		_editorHead.Children.Add(_status);
		_editorHead.Children.Add(new Border { Height = 1.0, Background = RuleLine, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) });

		if (layer.Points.Count == 0)
		{
			_rows.Children.Add(Hint("No marks yet. Go to a spot in the game and press Mark Here (or the mark key); each mark goes where \"new places go\" says. + on a mark attaches a hazard or obstacle to it."));
			return;
		}
		DrawRows(layer);
	}

	/// <summary>Saving works with points not yet marked, but says which are still undefined.</summary>
	private static string UnmarkedWarning(RouteLayer layer)
	{
		List<RoutePoint> unmarked = RoutesViewModel.Unmarked(layer);
		if (unmarked.Count == 0) return "";
		string names = string.Join(", ", unmarked.Take(4).Select(p => p.Name.Length > 0 ? p.Name : "(unnamed)")) + (unmarked.Count > 4 ? $" and {unmarked.Count - 4} more" : "");
		return $" - warning: {unmarked.Count} attached point{(unmarked.Count == 1 ? " is" : "s are")} not marked yet, so {(unmarked.Count == 1 ? "its" : "their")} location is undefined ({names}). Go to each in the game and press Mark.";
	}

	private static Grid SplitRow(Control left, Control right)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		g.Children.Add(left);
		Grid.SetColumn(right, 1);
		right.VerticalAlignment = VerticalAlignment.Top;
		g.Children.Add(right);
		return g;
	}

	private static Button HeadButton(string text, IBrush back, IBrush fore, EventHandler<RoutedEventArgs> click)
	{
		// v1.5: the large button (52 = two small buttons stacked with a 4 px gap).
		Button b = Ui.Big(MakeButton(text, click));
		b.Background = back;
		b.Foreground = fore;
		b.FontWeight = FontWeight.Bold;
		return b;
	}

	private static Button SmallTool(string text, EventHandler<RoutedEventArgs> click)
	{
		// v1.5: the small button (24 px), the same height as the dropdowns and text boxes beside it.
		return Ui.Little(MakeButton(text, click));
	}

	/// <summary>The marks as bundles (a mark and its attached points), in the order the sort choice shows them.</summary>
	private static List<(RoutePoint Mark, List<RoutePoint> Attached)> Bundles(RouteLayer layer)
	{
		var bundles = new List<(RoutePoint, List<RoutePoint>)>();
		foreach (RoutePoint p in layer.Points)
			if (!layer.IsAttached(p)) bundles.Add((p, layer.AttachedOf(p.Id)));
		switch (_sort)
		{
			case "newest":
				return bundles.Select((b, i) => (b, i)).OrderByDescending(x => x.b.Item2.Select(a => a.MarkedUtc).Append(x.b.Item1.MarkedUtc).Max()).ThenByDescending(x => x.i).Select(x => x.b).ToList();
			case "reverse":
				bundles.Reverse();
				return bundles;
			case "hazards":
				return bundles.Select((b, i) => (b, i)).OrderBy(x => MarkerBrightness.IsObstacle(x.b.Item1.Icon) || x.b.Item2.Count > 0 ? 0 : 1).ThenBy(x => x.i).Select(x => x.b).ToList();
			default:
				return bundles;
		}
	}

	private void DrawRows(RouteLayer layer)
	{
		var numbers = new Dictionary<string, int>();
		int n = 0;
		foreach (RoutePoint p in layer.Points)
			if (RouteTies.IsWaypoint(layer, p)) numbers[p.Id] = ++n;
		var bundles = Bundles(layer);
		for (int i = 0; i < bundles.Count; i++)
		{
			var (mark, attached) = bundles[i];
			Control row = MarkRow(layer, mark, numbers.TryGetValue(mark.Id, out int num) ? num : 0, i, bundles);
			_markRows.Add((mark.Id, row));
			_rows.Children.Add(row);
			if (mark.Gate != null) _rows.Children.Add(GateLine(layer, mark));
			if (!layer.ObstaclesAreWaypoints && !RouteTies.IsWaypoint(layer, mark))
			{
				Control tie = TieChoice(layer, mark);
				tie.Margin = new Thickness(94.0, 0.0, 0.0, 4.0);
				_rows.Children.Add(tie);
			}
			foreach (RoutePoint a in attached) _rows.Children.Add(AttachedRow(layer, a, mark));
			_rows.Children.Add(new Border { Height = 1.0, Background = RuleLine, Margin = new Thickness(0.0, 6.0) });
		}
	}

	private const string RowColumns = "32,30,30,150,*,26,44,26,24";

	/// <summary>
	/// v2.1.4: a gated point's timing gate, under its row: what it is (drop-down), how wide (a line) or how big (a ring)
	/// with a slider, and, for a line, a turn from "along the route" with a slider.
	/// </summary>
	private Control GateLine(RouteLayer layer, RoutePoint p)
	{
		RouteGate g = p.Gate!;
		string kindNow = (g.Kind == RouteGate.Start ? "start" : "cp") + (g.Shape == RouteGate.Ring ? "ring" : "line");
		var kind = PlaceControls.Choice(new[] { ("startline", "Start/Finish Line"), ("startring", "Start/Finish Ring"), ("cpline", "Checkpoint Line"), ("cpring", "Checkpoint Ring"), ("none", "No Gate") }, kindNow, v =>
		{
			if (v == "none") p.Gate = null;
			else
			{
				bool start = v.StartsWith("start", StringComparison.Ordinal);
				if (start) foreach (RoutePoint o in layer.Points.Where(o => o.Id != p.Id && o.Gate?.Kind == RouteGate.Start)) o.Gate!.Kind = RouteGate.Checkpoint;
				g.Kind = start ? RouteGate.Start : RouteGate.Checkpoint;
				g.Shape = v.EndsWith("ring", StringComparison.Ordinal) ? RouteGate.Ring : RouteGate.Line;
			}
			_vm.Save(layer);
			Redraw();
		}, 160);
		var pts = layer.Points.Where(o => !layer.IsAttached(o)).ToList();
		int at = pts.FindIndex(o => o.Id == p.Id);
		double along = pts.Count >= 2 && at >= 0 ? LapCircuit.Along(pts[(at - 1 + pts.Count) % pts.Count], pts[(at + 1) % pts.Count], new Vec3(p.X, p.Y, p.Z)) : 0;
		double turn = g.HeadingDeg is double h ? ((h - along + 540) % 360) - 180 : 0;
		Control size = g.Shape == RouteGate.Ring
			? PlaceControls.Slider("Radius", 5, 200, 1, g.RadiusM, v => $"{v:0} m", v => g.RadiusM = v, _ => _vm.Save(layer), "How close to the point counts as going through it.", 140)
			: PlaceControls.Slider("Width", 6, 300, 1, g.WidthM, v => $"{v:0} m", v => g.WidthM = v, _ => _vm.Save(layer), "How wide the line is, across the track. It's as tall as set below it in the file (20 m).", 140);
		var line = new WrapPanel { Margin = new Thickness(62, 0, 0, 6) };
		var icon = new TextBlock { Text = g.Kind == RouteGate.Start ? "🏁" : "⛳", FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
		line.Children.Add(icon);
		line.Children.Add(new Border { Child = kind, Margin = new Thickness(0, 0, 14, 0) });
		line.Children.Add(new Border { Child = size, Margin = new Thickness(0, 0, 14, 0) });
		if (g.Shape == RouteGate.Line)
			line.Children.Add(PlaceControls.Slider("Turn", -90, 90, 1, turn, v => Math.Abs(v) < 0.5 ? "along" : $"{v:+0;-0}°", v => g.HeadingDeg = Math.Abs(v) < 0.5 ? null : ((along + v) % 360 + 360) % 360, _ => _vm.Save(layer),
				"The line faces along the route (from the point before to the point after). Turn it if the road bends there.", 120));
		return line;
	}

	private Control MarkRow(RouteLayer layer, RoutePoint p, int number, int bundleIndex, List<(RoutePoint Mark, List<RoutePoint> Attached)> bundles)
	{
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions(RowColumns), Margin = new Thickness(0.0, 2.0), Background = Brushes.Transparent };
		double dim = p.Shown ? 1.0 : 0.45;
		TextBlock numText = new TextBlock
		{
			Text = (number > 0 ? number.ToString(CultureInfo.InvariantCulture) + "." : "–") + (p.Locked ? "🔒" : ""),
			FontSize = 12.0,
			FontWeight = FontWeight.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right,
			Foreground = p.Shown ? UiTheme.Text : DimBrush
		};
		Border numCell = new Border
		{
			Child = numText,
			Padding = new Thickness(0.0, 0.0, 6.0, 0.0),
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(p.Group.Length > 0 ? 3.0 : 0.0, 0.0, 0.0, 0.0),
			BorderBrush = GroupBrush(p.Group)
		};
		ToolTip.SetTip(numCell, Location(layer, p) + (p.Group.Length > 0 ? "\nIn a group - it moves with the other marks of its group." : "") + (p.Locked ? "\nLocked - right-click to unlock." : ""));
		Place(row, numCell, 0);
		Selectable(row, numCell, p.Id);
		Place(row, IconButton(layer, p, dim), 1);
		Place(row, ColourButton(layer, p, dim), 2);
		Place(row, NameBox(layer, p, "Type a name…", dim), 3);
		TextBox note = NoteBox(layer, p, "Type a note…", dim);
		note.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		Place(row, note, 4);
		Button attach = RowButton("+", "Attach a hazard or obstacle to this mark (it shows with it and moves with it)", layer.Points.Count < RouteLayer.MaxPoints, (object? _, RoutedEventArgs _) => AttachTo(layer, p));
		attach.FontSize = 15.5;
		Place(row, attach, 5);
		Place(row, ShowToggle(p.Shown, (bool on) => { p.Shown = on; _vm.Save(layer); }), 6);
		Button delete = RowButton("x", p.Locked ? "Locked - unlock it to delete it" : "Delete this mark (and the points attached to it)", !p.Locked, (object? _, RoutedEventArgs _) =>
		{
			int gone = layer.RemoveWithAttached(p.Id);
			if (gone == 0) { Say("it's locked (or has a locked point attached) - unlock it first"); return; }
			_vm.Save(layer);
			Say("deleted " + NameOnly(p) + (gone > 1 ? " and " + (gone - 1) + " attached point" + (gone > 2 ? "s" : "") : "") + " - Undo brings it back");
		});
		delete.Background = DangerRed;
		delete.Foreground = Brushes.White;
		delete.Width = 20.0;
		delete.Height = 20.0;
		delete.FontSize = 11.0;
		Place(row, delete, 7);
		Place(row, DragHandle(layer, p), 8);
		row.ContextMenu = MarkMenu(row, layer, p, bundleIndex, bundles);
		return row;
	}

	private Control AttachedRow(RouteLayer layer, RoutePoint p, RoutePoint mark)
	{
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions(RowColumns), Margin = new Thickness(24.0, 2.0, 0.0, 2.0), Background = Brushes.Transparent };
		double dim = p.Shown && mark.Shown ? 1.0 : 0.45;
		Button minus = RowButton("—", p.Locked ? "Locked - unlock it to remove it" : "Remove this attached point", !p.Locked, (object? _, RoutedEventArgs _) =>
		{
			if (layer.Remove(p.Id)) { _vm.Save(layer); Say("removed " + NameOnly(p) + " from " + NameOnly(mark)); }
		});
		minus.HorizontalAlignment = HorizontalAlignment.Right;
		ToolTip.SetTip(minus, (p.Locked ? "Locked. " : "") + "Remove this attached point. " + Location(layer, p));
		Place(row, minus, 0);
		Selectable(row, row, p.Id);
		Place(row, IconButton(layer, p, dim), 1);
		Place(row, ColourButton(layer, p, dim), 2);
		Place(row, NameBox(layer, p, "Type a name… (hazard or obstacle)", dim), 3);
		TextBox note = NoteBox(layer, p, "Type a note… (hazard or attached point)", dim);
		note.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		Grid.SetColumnSpan(note, 2);
		Place(row, note, 4);
		Place(row, ShowToggle(p.Shown, (bool on) => { p.Shown = on; _vm.Save(layer); }), 6);
		// Mark (v1.5): capture where the hazard or obstacle really is, from the game, in 3D.
		Button mark3d = new Button
		{
			Content = "Mark",
			FontSize = 11.0,
			Padding = new Thickness(4.0, 2.0),
			MinWidth = 46.0,
			IsEnabled = !p.Locked,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			Background = p.Unmarked ? ActiveOrange : Brushes.Transparent,
			Foreground = p.Unmarked ? Ink : DimBrush,
			FontWeight = p.Unmarked ? FontWeight.Bold : FontWeight.Normal,
			Margin = new Thickness(4.0, 0.0, 0.0, 0.0)
		};
		ToolTip.SetTip(mark3d, p.Unmarked
			? "Not marked yet - its location is undefined. Go to it in the game and press Mark: it takes where you are (in 3D) on the route's moon or planet."
			: "Mark it again where you are in the game now. " + Location(layer, p));
		mark3d.Click += (object? _, RoutedEventArgs _) => Say(_vm.MarkPointHere(layer, p));
		Grid.SetColumnSpan(mark3d, 2);
		Place(row, mark3d, 7);
		ContextMenu menu = PointMenu.For(row, _vm, layer, p, canChange: true, edit: null, startEditing: null, centre: () => _previewMap?.CentreOn(p), say: Say);
		if (menu.ItemsSource is List<object> items)
		{
			items.Insert(2, MenuItem("Detach (Make It a Mark of Its Own)", !p.Locked, () => { p.AttachedTo = ""; _vm.Save(layer); Say(NameOnly(p) + " is a mark of its own now"); }));
			items.Insert(3, MenuItem(p.Locked ? "Unlock Position" : "Lock Position", true, () => { p.Locked = !p.Locked; _vm.Save(layer); }));
			items.Insert(4, MenuItem("Location…", true, () => ShowLocation(layer, p)));
			items.Insert(5, new Separator());
		}
		row.ContextMenu = menu;
		return row;
	}

	private static IBrush GroupBrush(string group)
	{
		if (group.Length == 0) return Brushes.Transparent;
		int h = 0;
		foreach (char c in group) h = (h * 31 + c) & 0x7fffffff;
		return GroupBrushes[h % GroupBrushes.Length];
	}

	private static Button RowButton(string text, string tip, bool enabled, EventHandler<RoutedEventArgs> click)
	{
		Button b = new Button
		{
			Content = text,
			Padding = new Thickness(0.0),
			Width = 22.0,
			Height = 22.0,
			IsEnabled = enabled,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center,
			Background = Brushes.Transparent
		};
		ToolTip.SetTip(b, tip);
		b.Click += click;
		return b;
	}

	private TextBox NameBox(RouteLayer layer, RoutePoint p, string watermark, double dim)
	{
		TextBox name = new TextBox { Text = p.Name, Watermark = watermark, FontSize = 12.0, MinHeight = Ui.Small, Padding = new Thickness(6.0, 2.0), VerticalContentAlignment = VerticalAlignment.Center, Opacity = dim < 1.0 ? 0.6 : 1.0, MaxLength = 80 };
		if (dim < 1.0) name.BorderBrush = RuleLine;
		Commit(name, (string text) =>
		{
			string trimmed = RouteLayer.Trimmed(text);
			if (trimmed != p.Name)
			{
				p.Name = trimmed;
				_vm.Save(layer);
			}
		});
		return name;
	}

	private TextBox NoteBox(RouteLayer layer, RoutePoint p, string watermark, double dim)
	{
		TextBox note = new TextBox { Text = p.Note, Watermark = watermark, FontSize = 12.0, MinHeight = Ui.Small, Padding = new Thickness(6.0, 2.0), VerticalContentAlignment = VerticalAlignment.Center, Opacity = dim < 1.0 ? 0.6 : 1.0 };
		if (dim < 1.0) note.BorderBrush = RuleLine;
		ToolTip.SetTip(note, "Shown in the route bar's Notes panel as you come up to this point");
		Commit(note, (string text) =>
		{
			string trimmed = text.Trim();
			if (trimmed.Length > 500) trimmed = trimmed.Substring(0, 500);
			if (trimmed != p.Note)
			{
				p.Note = trimmed;
				_vm.Save(layer);
			}
		}, live: true);
		return note;
	}

	/// <summary>The icon square: click it for every icon, grouped. The list is built when it opens.</summary>
	private Button IconButton(RouteLayer layer, RoutePoint p, double dim)
	{
		RouteIcon icon = RouteIcons.Find(p.Icon);
		Control glyph = RouteIconControl.Create(icon, Brush(p.Colour), EdgeBrush, 18.0);
		glyph.Opacity = dim;
		Button b = new Button
		{
			Content = glyph,
			Width = 26.0,
			Height = 26.0,
			Padding = new Thickness(0.0),
			Background = Brushes.Transparent,
			BorderBrush = dim < 1.0 ? RuleLine : TealEdge,
			BorderThickness = new Thickness(1.5),
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		ToolTip.SetTip(b, icon.Name + " - click for every icon");
		Flyout flyout = new Flyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
		flyout.Opening += (object? _, EventArgs _) =>
		{
			if (flyout.Content != null) return;
			StackPanel all = new StackPanel { Spacing = 4.0, Width = 330.0 };
			foreach (string group in RouteIcons.Groups)
			{
				all.Children.Add(new TextBlock { Text = group.ToUpperInvariant(), FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = DimBrush, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) });
				WrapPanel wrap = new WrapPanel { Orientation = Orientation.Horizontal };
				foreach (RouteIcon choice in RouteIcons.InGroup(group))
				{
					RouteIcon chosen = choice;
					string colour = chosen.Id == icon.Id ? p.Colour : RouteIcons.ColourAfterChange(p.Colour, icon, chosen);
					Button pick = new Button
					{
						Content = RouteIconControl.Create(chosen, Brush(colour), EdgeBrush, 22.0),
						Width = 34.0,
						Height = 34.0,
						Padding = new Thickness(0.0),
						Margin = new Thickness(0.0, 0.0, 4.0, 4.0),
						BorderBrush = chosen.Id == icon.Id ? TealEdge : Brushes.Transparent,
						BorderThickness = new Thickness(2.0),
						HorizontalContentAlignment = HorizontalAlignment.Center,
						VerticalContentAlignment = VerticalAlignment.Center
					};
					ToolTip.SetTip(pick, chosen.Name);
					pick.Click += (object? _, RoutedEventArgs _) =>
					{
						flyout.Hide();
						if (chosen.Id == p.Icon) return;
						p.Colour = RouteIcons.ColourAfterChange(p.Colour, RouteIcons.Find(p.Icon), chosen);
						p.Icon = chosen.Id;
						_vm.Save(layer);
					};
					wrap.Children.Add(pick);
				}
				all.Children.Add(wrap);
			}
			flyout.Content = new ScrollViewer { Content = all, MaxHeight = 440.0, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
		};
		b.Flyout = flyout;
		return b;
	}

	/// <summary>The color swatch: click it for the preset colors, or type a #RRGGBB.</summary>
	private Button ColourButton(RouteLayer layer, RoutePoint p, double dim)
	{
		Button b = new Button
		{
			Width = 26.0,
			Height = 26.0,
			Padding = new Thickness(0.0),
			Background = Brushes.Transparent,
			BorderBrush = dim < 1.0 ? RuleLine : TealEdge,
			BorderThickness = new Thickness(1.5),
			VerticalAlignment = VerticalAlignment.Center,
			Content = new Border { Width = 14.0, Height = 14.0, CornerRadius = new CornerRadius(Ui.RadiusInner), Background = Brush(p.Colour), Opacity = dim }
		};
		ToolTip.SetTip(b, RouteColours.NameOf(p.Colour) + " - click for every color");
		Flyout flyout = new Flyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
		flyout.Opening += (object? _, EventArgs _) =>
		{
			if (flyout.Content != null) return;
			WrapPanel swatches = new WrapPanel { Orientation = Orientation.Horizontal, Width = 236.0 };
			string current = RouteColours.Normalise(p.Colour) ?? RouteColours.Default;
			foreach (RouteColour colour in RouteColours.Presets)
			{
				RouteColour chosen = colour;
				Button swatch = new Button
				{
					Width = 30.0,
					Height = 30.0,
					Padding = new Thickness(0.0),
					Margin = new Thickness(0.0, 0.0, 4.0, 4.0),
					Background = Brush(chosen.Hex),
					BorderBrush = chosen.Hex == current ? Brushes.White : Brushes.Transparent,
					BorderThickness = new Thickness(2.0)
				};
				ToolTip.SetTip(swatch, chosen.Name);
				swatch.Click += (object? _, RoutedEventArgs _) =>
				{
					flyout.Hide();
					if (chosen.Hex == p.Colour) return;
					p.Colour = chosen.Hex;
					_vm.Save(layer);
				};
				swatches.Children.Add(swatch);
			}
			TextBox hex = new TextBox { Watermark = "#RRGGBB then Enter", Text = current, FontSize = 12.0 };
			hex.KeyDown += (object? _, KeyEventArgs e) =>
			{
				if (e.Key != Key.Enter) return;
				e.Handled = true;
				if (RouteColours.Normalise(hex.Text) is not { } typed) { hex.Text = current; return; }
				flyout.Hide();
				if (typed == p.Colour) return;
				p.Colour = typed;
				_vm.Save(layer);
			};
			flyout.Content = new StackPanel { Spacing = 6.0, Children = { swatches, hex } };
		};
		b.Flyout = flyout;
		return b;
	}

	/// <summary>A small on/off pill: shown on the HUD, Nav Map and maps, or hidden everywhere.</summary>
	private static Control ShowToggle(bool on, Action<bool> changed)
	{
		Border knob = new Border { Width = 14.0, Height = 14.0, CornerRadius = new CornerRadius(7.0), Background = Brushes.White, Margin = new Thickness(2.0), HorizontalAlignment = on ? HorizontalAlignment.Right : HorizontalAlignment.Left };
		Border pill = new Border
		{
			Width = 36.0,
			Height = 18.0,
			CornerRadius = new CornerRadius(9.0),
			Background = on ? TealEdge : ToggleOff,
			Child = knob,
			Cursor = new Cursor(StandardCursorType.Hand),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		ToolTip.SetTip(pill, on ? "Shown on the HUD, Nav Map and maps - click to hide it" : "Hidden everywhere - click to show it");
		pill.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!e.GetCurrentPoint(pill).Properties.IsLeftButtonPressed) return;
			e.Handled = true;
			changed(!on);
		};
		return pill;
	}

	private void AttachTo(RouteLayer layer, RoutePoint mark)
	{
		RouteIcon hazard = RouteIcons.Find("hazard");
		RoutePoint child = new RoutePoint
		{
			Id = layer.NewPointId(),
			Icon = hazard.Id,
			Colour = hazard.SuggestedColour ?? RouteColours.Default,
			X = mark.X,
			Y = mark.Y,
			Z = mark.Z,
			HeightGuessed = mark.HeightGuessed,
			Unmarked = true,
			MarkedUtc = DateTime.UtcNow
		};
		if (!layer.Attach(mark.Id, child)) { Say("can't attach here (an attached point can't take its own, or the route is full)"); return; }
		_vm.Save(layer);
		Say("hazard attached to " + NameOnly(mark) + " - set its icon, name and note, then go to it in the game and press Mark beside it. Until then it sits at the mark and its location is undefined.");
	}

	// ───────────────────────── drag to reorder

	private Control DragHandle(RouteLayer layer, RoutePoint p)
	{
		Border handle = new Border
		{
			Width = 22.0,
			Height = 24.0,
			Background = Brushes.Transparent,
			Cursor = new Cursor(StandardCursorType.SizeNorthSouth),
			VerticalAlignment = VerticalAlignment.Center,
			Child = new TextBlock { Text = "≡", FontSize = 17.0, Foreground = DimBrush, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
		};
		ToolTip.SetTip(handle, p.Locked ? "Locked in place" : "Drag to move this mark (and what's attached or grouped with it)");
		handle.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed) return;
			e.Handled = true;
			if (_sort != "order") { Say("dragging works with Sort: route order - the other sorts only change how the list is shown"); return; }
			if (layer.Bundle(p.Id).Any(b => b.Locked)) { Say(NameOnly(p) + " is locked (or something attached or grouped with it is) - unlock it to move it"); return; }
			FlushPending();
			_dragId = p.Id;
			_dropOk = false;
			e.Pointer.Capture(handle);
		};
		handle.PointerMoved += (object? _, PointerEventArgs e) =>
		{
			if (_dragId != p.Id) return;
			UpdateDrop(e.GetPosition(_rows).Y);
		};
		handle.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
		{
			if (_dragId != p.Id) return;
			_dragId = null;
			_dropLine.IsVisible = false;
			e.Pointer.Capture(null);
			if (_dropOk && layer.MoveBundle(p.Id, _dropBefore))
			{
				_vm.Save(layer);
				Say("moved " + NameOnly(p) + " to place " + (layer.IndexOf(p.Id) + 1));
			}
		};
		handle.PointerCaptureLost += (object? _, PointerCaptureLostEventArgs _) =>
		{
			if (_dragId != p.Id) return;
			_dragId = null;
			_dropLine.IsVisible = false;
		};
		return handle;
	}

	/// <summary>Where a dragged mark would land: before the first mark whose middle is below the pointer (or at the end).</summary>
	private void UpdateDrop(double y)
	{
		if (_markRows.Count == 0) return;
		_dropBefore = null;
		double lineY = _markRows[^1].Row.Bounds.Bottom;
		// The end of the list is after the last mark's attached rows: the bottom of everything drawn.
		if (_rows.Children.Count > 0) lineY = _rows.Children[^1].Bounds.Top;
		foreach (var (id, row) in _markRows)
		{
			if (row.Bounds.Top + row.Bounds.Height / 2.0 > y)
			{
				_dropBefore = id;
				lineY = row.Bounds.Top - 2.0;
				break;
			}
		}
		_dropOk = true;
		_dropLine.Width = Math.Max(0.0, _rows.Bounds.Width);
		Canvas.SetLeft(_dropLine, 0.0);
		Canvas.SetTop(_dropLine, Math.Max(0.0, lineY));
		_dropLine.IsVisible = true;
	}

	// ───────────────────────── right-click on a mark

	private ContextMenu MarkMenu(Control row, RouteLayer layer, RoutePoint p, int bundleIndex, List<(RoutePoint Mark, List<RoutePoint> Attached)> bundles)
	{
		ContextMenu menu = PointMenu.For(row, _vm, layer, p, canChange: true, edit: null, startEditing: null, centre: () => _previewMap?.CentreOn(p), say: Say);
		if (menu.ItemsSource is not List<object> items) return menu;
		int attachedCount = layer.AttachedOf(p.Id).Count;
		// Neighbors in route order (the sort is only a view).
		var inOrder = layer.Points.Where(o => !layer.IsAttached(o)).ToList();
		int at = inOrder.FindIndex(o => o.Id == p.Id);
		RoutePoint? above = at > 0 ? inOrder[at - 1] : null;
		RoutePoint? below = at >= 0 && at < inOrder.Count - 1 ? inOrder[at + 1] : null;
		// v2.1.4 (owner): timing gates. A start/finish gate makes the route a lap circuit; checkpoint gates split laps.
		void SetGate(RouteGate? g)
		{
			if (g?.Kind == RouteGate.Start)
				foreach (RoutePoint o in layer.Points.Where(o => o.Id != p.Id && o.Gate?.Kind == RouteGate.Start)) o.Gate!.Kind = RouteGate.Checkpoint;
			p.Gate = g;
			_vm.Save(layer);
			Say(g == null ? NameOnly(p) + " has no gate now" : NameOnly(p) + (g.Kind == RouteGate.Start ? (g.Shape == RouteGate.Ring ? " is the start/finish ring: practice times a lap every time you come into it" : " is the start/finish line: practice times a lap every time you go through it") : " is a checkpoint gate: it splits the lap"));
		}
		var gateMenu = new MenuItem { Header = p.Gate == null ? "Make It a Timing Gate" : "Timing Gate" };
		gateMenu.ItemsSource = new List<object>
		{
			MenuItem("Start/Finish Line", p.Gate?.Kind != RouteGate.Start || p.Gate.Shape != RouteGate.Line, () => SetGate(new RouteGate { Kind = RouteGate.Start, Shape = RouteGate.Line, WidthM = p.Gate?.WidthM ?? 40 })),
			MenuItem("Start/Finish Ring", p.Gate?.Kind != RouteGate.Start || p.Gate.Shape != RouteGate.Ring, () => SetGate(new RouteGate { Kind = RouteGate.Start, Shape = RouteGate.Ring, RadiusM = p.Gate?.RadiusM ?? 25 })),
			MenuItem("Checkpoint Line", p.Gate?.Kind != RouteGate.Checkpoint || p.Gate.Shape != RouteGate.Line, () => SetGate(new RouteGate { Kind = RouteGate.Checkpoint, Shape = RouteGate.Line, WidthM = p.Gate?.WidthM ?? 40 })),
			MenuItem("Checkpoint Ring", p.Gate?.Kind != RouteGate.Checkpoint || p.Gate.Shape != RouteGate.Ring, () => SetGate(new RouteGate { Kind = RouteGate.Checkpoint, Shape = RouteGate.Ring, RadiusM = p.Gate?.RadiusM ?? 25 })),
			MenuItem("No Gate", p.Gate != null, () => SetGate(null))
		};
		var mine = new List<object>
		{
			gateMenu,
			new Separator(),
			MenuItem("Attach a Hazard or Obstacle", layer.Points.Count < RouteLayer.MaxPoints, () => AttachTo(layer, p)),
			MenuItem("Clear Attached Points" + (attachedCount > 0 ? " (" + attachedCount + ")" : ""), attachedCount > 0, () =>
			{
				int gone = layer.ClearAttached(p.Id);
				_vm.Save(layer);
				Say(gone + " attached point" + (gone == 1 ? "" : "s") + " cleared from " + NameOnly(p) + " - Undo brings them back");
			}),
			new Separator(),
			MenuItem("Group with the Mark Above" + (above != null ? " (" + NameOnly(above) + ")" : ""), above != null, () =>
			{
				if (above != null && layer.GroupWith(p.Id, above.Id)) { _vm.Save(layer); Say(NameOnly(p) + " is grouped with " + NameOnly(above) + " - they move as one"); }
			}),
			MenuItem("Group with the Mark Below" + (below != null ? " (" + NameOnly(below) + ")" : ""), below != null, () =>
			{
				if (below != null && layer.GroupWith(p.Id, below.Id)) { _vm.Save(layer); Say(NameOnly(p) + " is grouped with " + NameOnly(below) + " - they move as one"); }
			}),
			MenuItem("Ungroup", p.Group.Length > 0, () => { if (layer.Ungroup(p.Id)) { _vm.Save(layer); Say(NameOnly(p) + " is on its own again"); } }),
			MenuItem(p.Locked ? "Unlock Position" : "Lock Position", true, () =>
			{
				p.Locked = !p.Locked;
				_vm.Save(layer);
				Say(p.Locked ? NameOnly(p) + " is locked: it keeps its place and position until unlocked" : NameOnly(p) + " is unlocked");
			}),
			MenuItem("Location…", true, () => ShowLocation(layer, p)),
			// v2.1.5 (owner): an out and back - the same marks again in reverse, back to a Finish at the start.
			MenuItem("Add the Way Back from Here", !layer.IsAttached(p), () =>
			{
				int n = layer.AddWayBack(p.Id, out string? why);
				if (n == 0) { Say("couldn't add the way back: " + why); return; }
				_vm.Save(layer);
				Say($"added the way back from {NameOnly(p)}: {n} points, ending at a Finish on the start");
			}),
			new Separator()
		};
		items.InsertRange(Math.Min(2, items.Count), mine);
		return menu;
	}

	private static string Location(RouteLayer layer, RoutePoint p)
	{
		string where = string.Format(CultureInfo.InvariantCulture, "{0}  ·  local {1:0.000} {2:0.000} {3:0.000} km", layer.Container.Length > 0 ? layer.Container : "(no moon/planet yet)", p.X, p.Y, p.Z);
		string when = p.MarkedUtc != default ? "Marked " + p.MarkedUtc.ToLocalTime().ToString("g", CultureInfo.CurrentCulture) : "Mark time not known";
		return where + "\n" + when + (p.HeightGuessed ? " · height guessed (re-log it to make it exact)" : "");
	}

	private void ShowLocation(RouteLayer layer, RoutePoint p)
	{
		if (Host is not { } host) return;
		string text = Location(layer, p);
		Window w = new Window { Title = "Uplink · " + NameOnly(p), Width = 440.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		Button copy = new Button { Content = "Copy position" };
		copy.Click += (object? _, RoutedEventArgs _) =>
		{
			string pos = string.Format(CultureInfo.InvariantCulture, "{0} {1:0.000000} {2:0.000000} {3:0.000000}", layer.Container, p.X, p.Y, p.Z);
			_ = TopLevel.GetTopLevel(w)?.Clipboard?.SetTextAsync(pos);
			Say("Copied: " + pos);
		};
		Button close = new Button { Content = "Close" };
		close.Click += (object? _, RoutedEventArgs _) => w.Close();
		w.Content = new StackPanel
		{
			Margin = new Thickness(16.0),
			Spacing = 12.0,
			Children =
			{
				new TextBlock { Text = NameOnly(p), FontWeight = FontWeight.Bold },
				new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { copy, close } }
			}
		};
		w.Show(host);
	}

	// ───────────────────────── undo

	/// <summary>Keeps a snapshot of the route in the editor before each change, so Undo can step back.</summary>
	private void TrackUndo(RouteLayer? layer)
	{
		if (layer == null) { _lastBytes = null; _lastBytesFor = null; return; }
		byte[] now = RouteFile.Write(layer);
		if (_lastBytesFor != layer.Id || _lastBytes == null) { _lastBytes = now; _lastBytesFor = layer.Id; return; }
		if (!now.AsSpan().SequenceEqual(_lastBytes))
		{
			if (!_undo.TryGetValue(layer.Id, out List<byte[]>? stack)) _undo[layer.Id] = stack = new List<byte[]>();
			stack.Add(_lastBytes);
			_redo.Remove(layer.Id);
			if (stack.Count > 60) stack.RemoveAt(0);
		}
		_lastBytes = now;
	}

	private void Undo(RouteLayer layer)
	{
		FlushPending();
		TrackUndo(layer);
		if (!_undo.TryGetValue(layer.Id, out List<byte[]>? stack) || stack.Count == 0) { Say("nothing to undo"); return; }
		byte[] was = stack[^1];
		stack.RemoveAt(stack.Count - 1);
		if (!RouteFile.TryRead(was, out RouteLayer? back, out string? problem) || back == null) { Say(problem ?? "could not undo"); return; }
		// v2.0.2: what Undo takes back goes on Redo (one history for typing and the toolbar).
		if (!_redo.TryGetValue(layer.Id, out List<byte[]>? redo)) _redo[layer.Id] = redo = new List<byte[]>();
		redo.Add(RouteFile.Write(layer));
		layer.Areas.Clear();
		layer.Areas.AddRange(back.Areas);
		layer.Name = back.Name;
		layer.ObstaclesAreWaypoints = back.ObstaclesAreWaypoints;
		layer.Points.Clear();
		layer.Points.AddRange(back.Points);
		_pending.Clear();
		// The restored state is where the next change starts from (not a change of its own).
		_lastBytes = RouteFile.Write(layer);
		_lastBytesFor = layer.Id;
		_vm.Save(layer);
		Say("undone" + (stack.Count > 0 ? " (" + stack.Count + " more step" + (stack.Count == 1 ? "" : "s") + " back)" : ""));
	}

	// ───────────────────────── Route Map Previewer

	private Control PreviewCard()
	{
		_previewMap = new RoutePreviewCanvas(_vm);
		Button fit = new Button { Content = "Fit", FontSize = 11.0, Padding = new Thickness(8.0, 2.0) };
		fit.Click += (object? _, RoutedEventArgs _) => _previewMap.Fit();
		Button open = new Button { Content = "Open Route Map", FontSize = 11.0, Padding = new Thickness(8.0, 2.0) };
		ToolTip.SetTip(open, "Maps ▸ Route Map: the full map, with layers and editing on the map");
		open.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("maps", "routemap");
		Grid head = SplitRow(CardTitle("Route Map Previewer"), new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { fit, open } });
		Border mapBox = new Border { CornerRadius = new CornerRadius(6.0), ClipToBounds = true, Child = _previewMap, Margin = new Thickness(0.0, 8.0) };
		TextBlock hint = Hint("Live as you build the route: drag to pan, wheel to zoom.");
		DockPanel dock = new DockPanel();
		DockPanel.SetDock(head, Dock.Top);
		dock.Children.Add(head);
		DockPanel.SetDock(hint, Dock.Bottom);
		dock.Children.Add(hint);
		dock.Children.Add(mapBox);
		Border card = RouteBarLook.Panel();
		card.MinWidth = 260.0;
		card.Child = dock;
		return card;
	}
}

/// <summary>
/// A small top-down map of one route, drawn live as it's built: the line between its shown waypoints, every shown mark
/// with its icon (attached points smaller), and you, when you're on that moon or planet.
/// </summary>
internal sealed class RoutePreviewCanvas : Control
{
	private static readonly IBrush Ground = UiTheme.Brush(0xFF0E1A1Du);
	private static readonly Pen GridPen = new Pen(UiTheme.Brush(0x14FFFFFFu), 1.0);
	private static readonly Pen LinePen = new Pen(UiTheme.Brush(0xFF33D1DAu), 2.0);
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);

	private readonly RoutesViewModel _vm;
	private RouteLayer? _layer;
	private Vec3? _centre;
	private double _k = 60.0;
	private bool _userMoved;
	private int _fittedCount = -1;
	private Guid? _fittedFor;
	private Point? _last;

	public RoutePreviewCanvas(RoutesViewModel vm)
	{
		_vm = vm;
		ClipToBounds = true;
		DispatcherTimer live = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.0) };
		live.Tick += (object? _, EventArgs _) => { if (IsVisible) InvalidateVisual(); };
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => live.Start();
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => live.Stop();
	}

	public void Show(RouteLayer? layer)
	{
		if (layer?.Id != _fittedFor) _userMoved = false;
		_layer = layer;
		InvalidateVisual();
	}

	public void Fit()
	{
		_userMoved = false;
		_fittedCount = -1;
		InvalidateVisual();
	}

	public void CentreOn(RoutePoint p)
	{
		_centre = new Vec3(p.X, p.Y, p.Z);
		_userMoved = true;
		InvalidateVisual();
	}

	private List<RoutePoint> Shown() => _layer?.Points.Where(p => p.Shown).ToList() ?? new List<RoutePoint>();

	private static double Length(Vec3 v) => Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);

	private void FitNow(List<RoutePoint> pts)
	{
		_fittedCount = _layer?.Points.Count ?? 0;
		_fittedFor = _layer?.Id;
		if (pts.Count == 0)
		{
			if (_vm.Latest() is { Local: { } here }) { _centre = here; _k = 60.0; }
			return;
		}
		double sx = pts.Average(p => p.X), sy = pts.Average(p => p.Y), sz = pts.Average(p => p.Z);
		double r = pts.Average(p => Length(new Vec3(p.X, p.Y, p.Z)));
		double l = Math.Sqrt(sx * sx + sy * sy + sz * sz);
		_centre = l > 0 ? new Vec3(sx / l * r, sy / l * r, sz / l * r) : new Vec3(pts[0].X, pts[0].Y, pts[0].Z);
		// v2.1.4 (owner): fit the whole route in a small panel too. The middle is the middle of the box round the points,
		// width and height are fitted apart, and the zoom can go far enough out for routes thousands of km long.
		double minE = double.MaxValue, maxE = double.MinValue, minN = double.MaxValue, maxN = double.MinValue;
		foreach (RoutePoint p in pts)
		{
			(double e, double n) = NavMapProjection.Project(_centre.Value, new Vec3(p.X, p.Y, p.Z));
			minE = Math.Min(minE, e); maxE = Math.Max(maxE, e); minN = Math.Min(minN, n); maxN = Math.Max(maxN, n);
		}
		double midE = (minE + maxE) / 2, midN = (minN + maxN) / 2;
		if (Math.Abs(midE) > 1e-6 || Math.Abs(midN) > 1e-6)
			_centre = NavMapProjection.Unproject(_centre.Value, midE, midN, Math.Max(1.0, r));
		double spanE = Math.Max(0.2, maxE - minE), spanN = Math.Max(0.2, maxN - minN);
		double w = Bounds.Width > 1 ? Bounds.Width : 240.0, h = Bounds.Height > 1 ? Bounds.Height : 240.0;
		_k = Math.Clamp(Math.Min(w * 0.86 / spanE, h * 0.86 / spanN), MinK, MaxK);
		_fittedSize = Bounds.Size;
	}

	private const double MinK = 0.0005, MaxK = 20000.0;
	private Size _fittedSize;

	private Point Px(Vec3 p)
	{
		(double e, double n) = NavMapProjection.Project(_centre!.Value, p);
		return new Point(Bounds.Width / 2.0 + e * _k, Bounds.Height / 2.0 - n * _k);
	}

	public override void Render(DrawingContext ctx)
	{
		double w = Bounds.Width, h = Bounds.Height;
		ctx.FillRectangle(Ground, new Rect(0.0, 0.0, w, h));
		for (double x = 0; x < w; x += 40.0) ctx.DrawLine(GridPen, new Point(x, 0.0), new Point(x, h));
		for (double y = 0; y < h; y += 40.0) ctx.DrawLine(GridPen, new Point(0.0, y), new Point(w, y));
		List<RoutePoint> pts = Shown();
		if (!_userMoved && (_centre == null || _fittedCount != (_layer?.Points.Count ?? 0) || _fittedFor != _layer?.Id || _fittedSize != Bounds.Size)) FitNow(pts);
		if (_layer == null || pts.Count == 0 || _centre == null)
		{
			Text(ctx, _layer == null ? "Open a route in the editor to see it here" : "Mark points and the route draws here", w / 2.0, h / 2.0, 12.0, Muted, centre: true);
			return;
		}
		List<Point> line = pts.Where(p => RouteTies.IsWaypoint(_layer, p)).Select(p => Px(new Vec3(p.X, p.Y, p.Z))).ToList();
		for (int i = 1; i < line.Count; i++) ctx.DrawLine(LinePen, line[i - 1], line[i]);
		int number = 0;
		foreach (RoutePoint p in pts)
		{
			bool waypoint = RouteTies.IsWaypoint(_layer, p);
			if (waypoint) number++;
			Point at = Px(new Vec3(p.X, p.Y, p.Z));
			if (at.X < -30 || at.Y < -30 || at.X > w + 30 || at.Y > h + 30) continue;
			double size = _layer.IsAttached(p) ? 12.0 : 18.0;
			(byte r, byte g, byte b) = RouteColours.Rgb(p.Colour);
			using (ctx.PushTransform(Matrix.CreateScale(size / 16.0, size / 16.0) * Matrix.CreateTranslation(at.X - size / 2.0, at.Y - size / 2.0)))
				RallyCardCanvas.DrawMarker(ctx, RouteIcons.Find(p.Icon), Color.FromRgb(r, g, b));
			if (waypoint) Text(ctx, number.ToString(CultureInfo.InvariantCulture), at.X + size / 2.0 + 2.0, at.Y - 7.0, 10.0, Muted, centre: false);
		}
		if (_vm.Latest() is { Local: { } here } s && string.Equals(s.ContainerClassification, _layer.Container, StringComparison.Ordinal))
		{
			Point me = Px(here);
			ctx.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 2.0), me, 5.0, 5.0);
		}
	}

	private static void Text(DrawingContext ctx, string s, double x, double y, double size, IBrush brush, bool centre)
	{
		FormattedText t = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, brush);
		ctx.DrawText(t, centre ? new Point(x - t.Width / 2.0, y - t.Height / 2.0) : new Point(x, y));
	}

	protected override void OnPointerPressed(PointerPressedEventArgs e)
	{
		base.OnPointerPressed(e);
		_last = e.GetPosition(this);
		e.Pointer.Capture(this);
	}

	protected override void OnPointerMoved(PointerEventArgs e)
	{
		base.OnPointerMoved(e);
		if (_last is not Point last || _centre == null) return;
		Point p = e.GetPosition(this);
		double r = Length(_centre.Value);
		_centre = NavMapProjection.Unproject(_centre.Value, -(p.X - last.X) / _k, (p.Y - last.Y) / _k, r);
		_last = p;
		_userMoved = true;
		InvalidateVisual();
	}

	protected override void OnPointerReleased(PointerReleasedEventArgs e)
	{
		base.OnPointerReleased(e);
		_last = null;
		e.Pointer.Capture(null);
	}

	protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
	{
		base.OnPointerWheelChanged(e);
		_k = Math.Clamp(_k * Math.Pow(1.2, e.Delta.Y), MinK, MaxK);
		_userMoved = true;
		e.Handled = true;
		InvalidateVisual();
	}
}
