using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// My Routes: the racer's own layers of points on top of a track. Built in code (no XAML), and redrawn
/// whenever the route store changes.
/// </summary>
public sealed class RoutesWindow : Window
{
	private readonly RoutesView _view;

	private bool _closeConfirmed;

	public RoutesWindow(RoutesViewModel vm)
	{
		Title = "Co-Driver · My Routes";
		Width = 1080.0;
		Height = 660.0;
		MinWidth = 760.0;
		MinHeight = 420.0;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Content = _view = new RoutesView(vm);
		Closing += (object? _, WindowClosingEventArgs e) =>
		{
			_view.FlushPending();
			if (_closeConfirmed || !_view.HasUnsaved)
			{
				return;
			}
			e.Cancel = true;
			_ = AskAsync();
		};
	}

	private async Task AskAsync()
	{
		if (await _view.AskSaveOrDiscardAsync())
		{
			_closeConfirmed = true;
			Close();
		}
	}
}

/// <summary>My Routes' content: the Routes page of the main window, or the My Routes window.</summary>
public sealed class RoutesView : UserControl
{
	private static readonly IBrush DimBrush = UiTheme.Brush(0xFF908C80u);

	private static readonly IBrush WarnBrush = UiTheme.Brush(0xFFFF7700u);

	private static readonly IBrush EdgeBrush = UiTheme.Brush(0xE6040A10u);

	private readonly RoutesViewModel _vm;

	private readonly ListBox _routes = new ListBox();

	private readonly StackPanel _detail = new StackPanel { Spacing = 8.0, Margin = new Thickness(14.0, 10.0, 14.0, 14.0) };

	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = DimBrush, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };

	private readonly List<Guid> _routeIds = new List<Guid>();

	private Guid? _selected;

	private bool _building;

	private bool _redrawQueued;

	private bool _confirmDelete;
	private bool _confirmDiscard;

	/// <summary>Text boxes typed in but not yet left: saved before a redraw, Save route or closing, so no typing is lost.</summary>
	private readonly Dictionary<TextBox, Action<string>> _pending = new Dictionary<TextBox, Action<string>>();

	private Window? Host => TopLevel.GetTopLevel(this) as Window;

	private IStorageProvider StorageProvider => TopLevel.GetTopLevel(this)!.StorageProvider;

	/// <summary>Routes with changes not yet saved.</summary>
	public bool HasUnsaved => _vm.Store.Unsaved.Count > 0;

	/// <summary>The last Routes view made (for the CI click test).</summary>
	internal static RoutesView? LastMade { get; private set; }

	/// <summary>CI: click a route in the list, as a racer would.</summary>
	internal void SelectForTest(int index)
	{
		if (index >= 0 && index < _routes.ItemCount) _routes.SelectedIndex = index;
	}

	public RoutesView(RoutesViewModel vm)
	{
		LastMade = this;
		_vm = vm;
		_selected = vm.Store.ActiveId ?? vm.Store.All.FirstOrDefault()?.Id;
		Content = Layout();
		_routes.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (!_building && _routes.SelectedIndex >= 0 && _routes.SelectedIndex < _routeIds.Count && _routeIds[_routes.SelectedIndex] != _selected)
			{
				_selected = _routeIds[_routes.SelectedIndex];
				_confirmDelete = false;
				_confirmDiscard = false;
				// Redraw after the list has finished its own selection change: rebuilding the list's items from inside
				// its SelectionChanged handler could crash (v1.1.1).
				Dispatcher.UIThread.Post(Redraw);
			}
		};
		Action chose = () => _overlayFollowsEditor = false;
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			vm.Store.Changed -= OnStoreChanged;
			vm.Store.Changed += OnStoreChanged;
			ChoseElsewhere -= chose;
			ChoseElsewhere += chose;
			_follows = ReadFollows();
			FlushEdits = FlushPending;
			Redraw();
		};
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			FlushPending();
			vm.Store.Changed -= OnStoreChanged;
			ChoseElsewhere -= chose;
		};
		Redraw();
		if (vm.Store.LoadProblems.Count > 0)
		{
			Say("Some route files could not be read: " + string.Join("; ", vm.Store.LoadProblems));
		}
	}

	private Control Layout()
	{
		Grid grid = new Grid
		{
			ColumnDefinitions = new ColumnDefinitions("310,*")
		};
		StackPanel left = new StackPanel
		{
			Spacing = 12.0,
			Margin = new Thickness(14.0, 10.0, 6.0, 14.0)
		};
		StackPanel mine = new StackPanel { Spacing = 8.0 };
		mine.Children.Add(Heading("MY ROUTES"));
		mine.Children.Add(Hint("Your own points on top of a track: your line, hazards, notes. The track itself is never changed."));
		_routes.MinHeight = 200.0;
		_routes.MaxHeight = 300.0;
		mine.Children.Add(_routes);
		Button import = MakeButton("Import…", (object? _, RoutedEventArgs _) =>
		{
			_ = ImportAsync();
		});
		import.HorizontalAlignment = HorizontalAlignment.Stretch;
		Button export = MakeButton("Export…", (object? _, RoutedEventArgs _) =>
		{
			if (_selected is Guid id && _vm.Store.Find(id) is { } layer) { FlushPending(); _ = ExportAsync(layer); }
			else Say("pick a route to export first");
		});
		ToolTip.SetTip(export, "Save the route open in the editor as a file to share or keep (the same file Save route writes in your routes folder)");
		Button exportPoints = MakeButton("Export points…", (object? _, RoutedEventArgs _) =>
		{
			if (_selected is Guid id && _vm.Store.Find(id) is { } layer) OpenExportPoints(layer);
			else Say("pick a route first");
		});
		ToolTip.SetTip(exportPoints, "Tick some of the open route's points and save just those as a route file");
		Grid files = new Grid { ColumnDefinitions = new ColumnDefinitions("*,6,*") };
		files.Children.Add(export);
		Grid.SetColumn(exportPoints, 2);
		files.Children.Add(exportPoints);
		export.HorizontalAlignment = HorizontalAlignment.Stretch;
		exportPoints.HorizontalAlignment = HorizontalAlignment.Stretch;
		mine.Children.Add(import);
		mine.Children.Add(files);
		Button asTrack = MakeButton("Send to Race Control as a track…", (object? _, RoutedEventArgs _) =>
		{
			if (_selected is Guid id && _vm.Store.Find(id) is { } layer) { FlushPending(); _ = ExportTrackAsync(layer); }
			else Say("pick a route first");
		});
		asTrack.HorizontalAlignment = HorizontalAlignment.Stretch;
		ToolTip.SetTip(asTrack, "Save the open route as a track file (.pfmap) to send to Race Control. They check it and can make it a track on the Core for everyone; your route isn't changed.");
		mine.Children.Add(asTrack);
		mine.Children.Add(Hint("Routes come in and go out here. A new route has no file until its first Save route…, where you pick the folder and name; after that Save route writes to that same file, wherever it is. Import adds a route file where it is (no copy). Files changed outside Co-Driver are read again, and new files in your routes folder show up by themselves. Pick a route to open it in the editor on the right; New route, routes from places and recording are under Route tools."));
		Border mineCard = RouteBarLook.Panel();
		mineCard.Child = mine;
		left.Children.Add(mineCard);
		left.Children.Add(_status);
		// What's on the game (which route, how it looks, Refresh on game) is set in Panels / HUD ▸ Route overlay.
		StackPanel onGame = new StackPanel { Spacing = 8.0 };
		onGame.Children.Add(Heading("ON THE GAME"));
		onGame.Children.Add(_overlayNow);
		onGame.Children.Add(Hint("Which route is on the game, how its markers look, and Refresh on game are in Panels / HUD ▸ Route overlay."));
		Button toOverlay = MakeButton("Route overlay settings", (object? _, RoutedEventArgs _) => AppNavigator.Go("hud"));
		onGame.Children.Add(toOverlay);
		Border onGameCard = RouteBarLook.Panel();
		onGameCard.Child = onGame;
		left.Children.Add(onGameCard);
		ScrollViewer leftScroll = new ScrollViewer
		{
			Content = left,
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled
		};
		Grid.SetColumn(leftScroll, 0);
		grid.Children.Add(leftScroll);
		ScrollViewer right = new ScrollViewer
		{
			Content = _detail,
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled
		};
		Grid.SetColumn(right, 1);
		grid.Children.Add(right);
		return grid;
	}

	// ───────────────────────── making routes (Route tools)

	private Button NewRouteButton() => MakeButton("New route", (object? _, RoutedEventArgs _) =>
	{
		RouteLayer layer = _vm.NewRoute();
		_selected = layer.Id;
		Say("'" + layer.Name + "' made - drive to a spot and press the mark key, or Mark here now.");
		Redraw();
	});

	private Button FromPlacesButton()
	{
		Button b = MakeButton("New route from places…", (object? _, RoutedEventArgs _) => OpenFromPlaces(null));
		ToolTip.SetTip(b, "Make a route from your saved places, or from a places file (PathFinder's nav-points.json): pick the track, tick the places, set their order.");
		return b;
	}

	private Button RecordButton()
	{
		Button b = MakeButton("Record a route…", (object? _, RoutedEventArgs _) =>
		{
			new RouteRecorderWindow(_vm, (RouteLayer made) =>
			{
				_selected = made.Id;
				Say("'" + made.Name + "' recorded - " + made.Points.Count + " points. Set icons, colours and notes below.");
				Redraw();
			}).Show(Host!);
		});
		ToolTip.SetTip(b, "Fly the route and let Co-Driver keep a point every N metres or seconds, plus wherever you press the mark key.");
		return b;
	}

	// ───────────────────────── which route is on the game

	private static string OverlayFile => Path.Combine(Uplink.Contracts.UserData.Folder, "routes-overlay.json");

	private static event Action? ChoseElsewhere;

	/// <summary>
	/// The route on the game picked somewhere else (the Nav Map's settings): it stays put, no longer following the editor.
	/// Null: no route on the game.
	/// </summary>
	public static void PutOnGame(RouteStore store, Guid? id)
	{
		WriteFollows(false);
		ChoseElsewhere?.Invoke();
		if (id is Guid g && store.Find(g) is { } layer && !layer.Shown)
		{
			layer.Shown = true;
			store.Edited(layer, out _);
		}
		if (store.OverlayHidden) store.SetOverlayHidden(false);
		store.SetActive(id);
	}

	/// <summary>True: the route on the game is the one open in the editor (it follows what you pick). False: a route chosen from the list.</summary>
	private bool _overlayFollowsEditor { get => FollowsEditor; set => FollowsEditor = value; }

	private static bool? _follows;

	/// <summary>
	/// The route on the game follows the route open in the editor (Panels / HUD ▸ Route overlay). Kept in
	/// routes-overlay.json; shared by the Routes page and the Route overlay settings.
	/// </summary>
	public static bool FollowsEditor
	{
		get => _follows ??= ReadFollows();
		set { if (_follows == value) return; _follows = value; WriteFollows(value); FollowChanged?.Invoke(); }
	}

	public static event Action? FollowChanged;

	/// <summary>The route open in the Routes editor (for "follow the editor"), or null.</summary>
	public static Guid? EditorRoute { get; private set; }

	/// <summary>Writes any half-typed edits in the Routes editor (before Refresh on game).</summary>
	public static Action? FlushEdits { get; private set; }

	private static bool ReadFollows()
	{
		try { return File.Exists(OverlayFile) && File.ReadAllText(OverlayFile).Contains("\"editor\""); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
	}

	private static void WriteFollows(bool follows)
	{
		_follows = follows;
		try { File.WriteAllText(OverlayFile, follows ? "{ \"overlay\": \"editor\" }" : "{ \"overlay\": \"list\" }"); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	private readonly RadioButton _overlayEditor = new RadioButton { GroupName = "overlay", Content = "Overlay the route in the editor" };
	private readonly RadioButton _overlayList = new RadioButton { GroupName = "overlay", Content = "Overlay a route from my list" };
	private readonly RadioButton _overlayNone = new RadioButton { GroupName = "overlay", Content = "No route on the game" };
	private readonly ComboBox _overlayPick = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, PlaceholderText = "pick a route" };
	private readonly TextBlock _overlayNow = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
	private bool _overlayFilling;

	/// <summary>Which route is drawn on the game: the one you're editing (so you see it as you build it), one from your list, or none.</summary>
	private Control OverlayChoice()
	{
		_overlayEditor.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (_overlayFilling || _overlayEditor.IsChecked != true) return;
			_overlayFollowsEditor = true;
			WriteFollows(true);
			if (_selected is Guid id) MakeOverlay(id);
		};
		_overlayList.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (_overlayFilling || _overlayList.IsChecked != true) return;
			_overlayFollowsEditor = false;
			WriteFollows(false);
			if ((_overlayPick.SelectedItem as ComboBoxItem)?.Tag is Guid id) MakeOverlay(id);
		};
		_overlayNone.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (_overlayFilling || _overlayNone.IsChecked != true) return;
			_overlayFollowsEditor = false;
			WriteFollows(false);
			_vm.Store.SetActive(null);
		};
		_overlayPick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_overlayFilling || (_overlayPick.SelectedItem as ComboBoxItem)?.Tag is not Guid id) return;
			_overlayFilling = true;
			_overlayList.IsChecked = true;
			_overlayFilling = false;
			_overlayFollowsEditor = false;
			WriteFollows(false);
			MakeOverlay(id);
		};
		ComboBox compare = RouteSettingsPanels.CompareCombo(_vm.Store, () => RouteMapSettings.Current.OverlayCompare, v => RouteMapSettings.Set(RouteMapSettings.Current with { OverlayCompare = v }));
		compare.HorizontalAlignment = HorizontalAlignment.Stretch;
		ToolTip.SetTip(compare, "Show another route's points on the game too (as plain markers with names), to see how two routes overlap. The Nav Map has its own Underlay setting.");
		return new StackPanel { Spacing = 4.0, Children = { _overlayEditor, _overlayList, _overlayPick, _overlayNone, _overlayNow, new TextBlock { Text = "Compare with", FontSize = 12.0, Margin = new Thickness(0, 4, 0, 0) }, compare } };
	}

	private void MakeOverlay(Guid id)
	{
		if (_vm.Store.Find(id) is not { } layer) return;
		if (!layer.Shown)
		{
			layer.Shown = true;
			Quietly(() => _vm.Save(layer));
		}
		if (_vm.Store.ActiveId != id) _vm.Store.SetActive(id);
	}

	private void FillOverlay()
	{
		_overlayFilling = true;
		try
		{
			var all = _vm.Store.All;
			Guid? active = _vm.Store.ActiveId;
			_overlayPick.Items.Clear();
			foreach (RouteLayer l in all) _overlayPick.Items.Add(new ComboBoxItem { Content = l.Name + "  ·  " + l.Points.Count, Tag = l.Id });
			_overlayPick.SelectedIndex = active is Guid a ? all.ToList().FindIndex(l => l.Id == a) : -1;
			_overlayEditor.IsChecked = _overlayFollowsEditor;
			_overlayList.IsChecked = !_overlayFollowsEditor && active != null;
			_overlayNone.IsChecked = !_overlayFollowsEditor && active == null;
			_overlayPick.IsEnabled = !_overlayFollowsEditor;
			RouteLayer? on = active is Guid g ? _vm.Store.Find(g) : null;
			_overlayNow.Text = on == null ? "Nothing on the game." : "On the game now: " + on.Name + (on.Id == _selected ? " (in the editor)" : "");
			_overlayNow.Foreground = on == null ? WarnBrush : DimBrush;
		}
		finally { _overlayFilling = false; }
	}

	/// <summary>Merge: pick other routes to follow this one, name the new route, and it opens here to reorder and edit.</summary>
	private void OpenMerge(RouteLayer first)
	{
		List<RouteLayer> others = _vm.Store.All.Where(l => l.Id != first.Id).ToList();
		if (others.Count == 0) { Say("make or import another route first - merging needs two or more"); return; }
		Window dialog = new Window { Title = "Co-Driver · Merge routes", Width = 460.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel body = new StackPanel { Spacing = 8.0, Margin = new Thickness(16.0) };
		body.Children.Add(Heading("MERGE ROUTES"));
		body.Children.Add(Hint("A new route: '" + first.Name + "' first, then the routes you tick, in the order shown. Names, notes, icons and colours come along; the original routes stay as they are. Points on another moon or planet are left out."));
		List<(CheckBox Box, RouteLayer Layer)> picks = new();
		foreach (RouteLayer other in others)
		{
			CheckBox pick = new CheckBox { Content = $"{other.Name}  ·  {other.Points.Count} points" + (other.Container.Length > 0 && first.Container.Length > 0 && other.Container != first.Container ? "  ·  another moon/planet" : "") };
			picks.Add((pick, other));
			body.Children.Add(pick);
		}
		TextBox name = new TextBox { Text = first.Name + " (merged)", Watermark = "name of the new route" };
		body.Children.Add(name);
		TextBlock said = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = WarnBrush };
		Button merge = MakeButton("Merge", (object? _, RoutedEventArgs _) =>
		{
			List<RouteLayer> chosen = picks.Where(p => p.Box.IsChecked == true).Select(p => p.Layer).ToList();
			if (chosen.Count == 0) { said.Text = "tick at least one route to merge with"; return; }
			FlushPending();
			var (made, message) = _vm.Merge(first, chosen, name.Text ?? "");
			if (made == null) { said.Text = message; return; }
			_selected = made.Id;
			Say(message);
			dialog.Close();
			Redraw();
		});
		merge.Classes.Add("accent");
		body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { merge, MakeButton("Cancel", (object? _, RoutedEventArgs _) => dialog.Close()) } });
		body.Children.Add(said);
		dialog.Content = body;
		if (Host is { } host) dialog.ShowDialog(host);
	}

	/// <summary>A tick list of a route's points, with All / None. Shared by Copy points from… and Export points….</summary>
	private static (Control View, Func<List<RoutePoint>> Picked) PointPicker(RouteLayer layer, bool startTicked)
	{
		StackPanel list = new StackPanel { Spacing = 2.0 };
		List<(CheckBox Box, RoutePoint Point)> boxes = new();
		foreach (RoutePoint p in layer.Points)
		{
			StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0 };
			row.Children.Add(RouteIconControl.Create(RouteIcons.Find(p.Icon), Brush(p.Colour), new SolidColorBrush(Color.FromRgb(17, 17, 17)), 16.0));
			row.Children.Add(new TextBlock { Text = p.Name.Length > 0 ? p.Name : "(no name)", VerticalAlignment = VerticalAlignment.Center });
			if (p.Note.Length > 0) row.Children.Add(new TextBlock { Text = "· " + (p.Note.Length > 40 ? p.Note[..40] + "…" : p.Note), Foreground = DimBrush, FontSize = 11.0, VerticalAlignment = VerticalAlignment.Center });
			CheckBox box = new CheckBox { Content = row, IsChecked = startTicked };
			boxes.Add((box, p));
			list.Children.Add(box);
		}
		Button all = MakeButton("All", (object? _, RoutedEventArgs _) => { foreach (var b in boxes) b.Box.IsChecked = true; });
		Button none = MakeButton("None", (object? _, RoutedEventArgs _) => { foreach (var b in boxes) b.Box.IsChecked = false; });
		StackPanel view = new StackPanel
		{
			Spacing = 6.0,
			Children =
			{
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { all, none } },
				new ScrollViewer { MaxHeight = 360.0, Content = list }
			}
		};
		return (view, () => boxes.Where(b => b.Box.IsChecked == true).Select(b => b.Point).ToList());
	}

	/// <summary>Copy points from…: pick another route, tick its points, and they go on the end of the route in the editor.</summary>
	private void OpenCopyPoints(RouteLayer into)
	{
		List<RouteLayer> others = _vm.Store.All.Where(l => l.Id != into.Id && l.Points.Count > 0).ToList();
		if (others.Count == 0) { Say("no other route with points to copy from"); return; }
		Window dialog = new Window { Title = "Co-Driver · Copy points from another route", Width = 480.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel body = new StackPanel { Spacing = 8.0, Margin = new Thickness(16.0) };
		body.Children.Add(Heading("COPY POINTS FROM ANOTHER ROUTE"));
		body.Children.Add(Hint("Pick a route, tick the points you want, and they're added to the end of '" + into.Name + "' (names, notes, icons and colours come along). The other route isn't changed."));
		ComboBox from = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, PlaceholderText = "pick a route" };
		foreach (RouteLayer o in others) from.Items.Add(new ComboBoxItem { Content = $"{o.Name}  ·  {o.Points.Count} points", Tag = o });
		ContentControl pickerHost = new ContentControl();
		Func<List<RoutePoint>> picked = () => new List<RoutePoint>();
		RouteLayer? source = null;
		from.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((from.SelectedItem as ComboBoxItem)?.Tag is not RouteLayer o) return;
			source = o;
			var (view, get) = PointPicker(o, startTicked: false);
			pickerHost.Content = view;
			picked = get;
		};
		body.Children.Add(from);
		body.Children.Add(pickerHost);
		TextBlock said = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = WarnBrush };
		Button copy = MakeButton("Add to the end", (object? _, RoutedEventArgs _) =>
		{
			if (source == null) { said.Text = "pick a route first"; return; }
			List<RoutePoint> chosen = picked();
			if (chosen.Count == 0) { said.Text = "tick at least one point"; return; }
			FlushPending();
			Say(_vm.CopyPoints(into, source, chosen));
			dialog.Close();
			Redraw();
		});
		copy.Classes.Add("accent");
		body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { copy, MakeButton("Cancel", (object? _, RoutedEventArgs _) => dialog.Close()) } });
		body.Children.Add(said);
		dialog.Content = body;
		if (Host is { } host) dialog.ShowDialog(host);
	}

	/// <summary>Export points…: tick some of the editor's points and save just those as a route file.</summary>
	private void OpenExportPoints(RouteLayer layer)
	{
		if (layer.Points.Count == 0) { Say("this route has no points yet"); return; }
		Window dialog = new Window { Title = "Co-Driver · Export points", Width = 480.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel body = new StackPanel { Spacing = 8.0, Margin = new Thickness(16.0) };
		body.Children.Add(Heading("EXPORT POINTS"));
		body.Children.Add(Hint("Tick the points to export. They're saved as a route file of their own (in this order) that anyone can import; this route isn't changed."));
		var (view, picked) = PointPicker(layer, startTicked: true);
		body.Children.Add(view);
		TextBox name = new TextBox { Text = layer.Name + " (part)", Watermark = "name of the exported route" };
		body.Children.Add(name);
		TextBlock said = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = WarnBrush };
		Button export = MakeButton("Export…", (object? _, RoutedEventArgs _) =>
		{
			List<RoutePoint> chosen = picked();
			if (chosen.Count == 0) { said.Text = "tick at least one point"; return; }
			FlushPending();
			dialog.Close();
			_ = ExportAsync(RoutesViewModel.Subset(layer, chosen, name.Text ?? ""));
		});
		export.Classes.Add("accent");
		body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { export, MakeButton("Cancel", (object? _, RoutedEventArgs _) => dialog.Close()) } });
		body.Children.Add(said);
		dialog.Content = body;
		if (Host is { } host) dialog.ShowDialog(host);
	}

	private void OpenFromPlaces(RouteLayer? into)
	{
		RouteFromPlacesWindow window = new RouteFromPlacesWindow(_vm, into, (RouteLayer made) =>
		{
			_selected = made.Id;
			Say(((into == null) ? "'" + made.Name + "' made from places - " : "places added - ") + made.Points.Count + " points. Set icons, colours and notes below.");
			Redraw();
		});
		if (Host is { } host) window.ShowDialog(host);
	}

	private bool _fullRedrawWanted;

	private void OnStoreChanged()
	{
		// A change typed on this page only needs the list (names, counts, unsaved); anything else redraws the page.
		if (_quiet == 0) _fullRedrawWanted = true;
		if (_redrawQueued)
		{
			return;
		}
		_redrawQueued = true;
		Dispatcher.UIThread.Post(() =>
		{
			_redrawQueued = false;
			bool full = _fullRedrawWanted;
			_fullRedrawWanted = false;
			if (full) Redraw();
			else RedrawList();
		});
	}

	/// <summary>Only the route list on the left (after an edit typed on this page).</summary>
	private void RedrawList()
	{
		_building = true;
		try { FillList(_vm.Store.All); FillOverlay(); }
		finally { _building = false; }
	}

	private string _listShape = "";

	private void FillList(IReadOnlyList<RouteLayer> all)
	{
			string listShape = string.Join("|", all.Select(l => $"{l.Id}:{l.Name}:{l.Points.Count}:{_vm.Store.ActiveId == l.Id}:{_vm.Store.HasUnsaved(l.Id)}:{_vm.Store.FileOf(l.Id) != null}:{_vm.Store.IsMissing(l.Id)}"));
		if (listShape != _listShape)
		{
			_listShape = listShape;
			_routeIds.Clear();
			_routes.Items.Clear();
			foreach (RouteLayer layer in all)
			{
				_routeIds.Add(layer.Id);
				bool active = _vm.Store.ActiveId == layer.Id;
				_routes.Items.Add(new TextBlock
				{
					Text = (active ? "● " : "   ") + layer.Name + "  ·  " + layer.Points.Count
						+ (_vm.Store.IsMissing(layer.Id) ? "  · file missing" : _vm.Store.FileOf(layer.Id) == null ? "  · not saved yet" : _vm.Store.HasUnsaved(layer.Id) ? "  · unsaved" : ""),
					FontWeight = (active ? FontWeight.DemiBold : FontWeight.Normal),
					TextTrimming = TextTrimming.CharacterEllipsis
				});
			}
		}
		int want = (_selected is Guid sel) ? _routeIds.IndexOf(sel) : (-1);
		if (_routes.SelectedIndex != want) _routes.SelectedIndex = want;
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
			FillList(all);
			// "Overlay the route in the editor": the route on the game follows what's open here.
			EditorRoute = _selected;
			if (_overlayFollowsEditor && _selected is Guid follow && _vm.Store.ActiveId != follow) MakeOverlay(follow);
			FillOverlay();
			_detail.Children.Clear();
			RouteLayer selected = (_selected is Guid s) ? _vm.Store.Find(s) : null;
			if (selected == null)
			{
				_detail.Children.Add(Heading("NO ROUTE YET"));
				_detail.Children.Add(Hint("Pick the track under Race ▸ Navigate, press New route, then drive the stage and press the mark key (Ctrl+F8 unless changed) at every spot worth remembering. Points can be renamed, given an icon and colour, reordered, hidden or deleted here."));
				StackPanel startBox = Card("ROUTE TOOLS");
				WrapPanel makers = new WrapPanel { Orientation = Orientation.Horizontal };
				foreach (Control c in new Control[] { NewRouteButton(), FromPlacesButton(), RecordButton() }) { c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0); makers.Children.Add(c); }
				startBox.Children.Add(makers);
			}
			else
			{
				Detail(selected);
			}
		}
		finally
		{
			_building = false;
		}
	}

	private void Detail(RouteLayer layer)
	{
		bool active = _vm.Store.ActiveId == layer.Id;
		StackPanel routeBox = Card("ROUTE");
		StackPanel useBox = Card("USE");
		StackPanel addBox = Card("ADD POINTS");
		StackPanel toolsBox = Card("ROUTE TOOLS");
		TextBox name = new TextBox
		{
			Text = layer.Name,
			FontSize = 16.0,
			Watermark = "route name",
			MinWidth = 280.0
		};
		Commit(name, (string text) =>
		{
			if (text.Trim().Length > 0 && text.Trim() != layer.Name)
			{
				layer.Name = RouteLayer.Trimmed(text);
				_vm.Save(layer);
			}
		});
		StackPanel top = Row();
		top.Children.Add(name);
		string forText = (layer.ForMapName.Length > 0) ? ("for " + layer.ForMapName) : "for any track on its moon";
		if (layer.Container.Length > 0)
		{
			forText = forText + "  ·  " + layer.Container;
		}
		top.Children.Add(new TextBlock
		{
			Text = forText,
			Foreground = DimBrush,
			VerticalAlignment = VerticalAlignment.Center
		});
		routeBox.Children.Add(top);

		string warning = _vm.TrackWarning(layer);
		if (warning.Length > 0)
		{
			routeBox.Children.Add(new TextBlock
			{
				Text = warning,
				Foreground = WarnBrush,
				TextWrapping = TextWrapping.Wrap
			});
		}
		StackPanel switches = new StackPanel { Spacing = 6.0 };
		switches.Children.Add(Hint(active ? "This route is on the game (Panels / HUD ▸ Route overlay)." : "Not on the game - choose it in Panels / HUD ▸ Route overlay, or pick \"Follow the route open in the editor\" there."));
		CheckBox obstacles = Toggle("Obstacles are waypoints", layer.ObstaclesAreWaypoints, (bool on) =>
		{
			layer.ObstaclesAreWaypoints = on;
			_vm.Save(layer);
		});
		ToolTip.SetTip(obstacles, "On: every point is a waypoint you drive to in order. Off: obstacles (cautions, hazards and terrain icons) are only markers - never the next point, never stepped to - and each shows with a waypoint or a series of waypoints you choose, exactly as bright as they are.");
		switches.Children.Add(obstacles);
		CheckBox markInto = Toggle("Mark key adds points to the overlay layer", _vm.Store.MarkIntoActive, (bool on) =>
		{
			_vm.Store.SetMarkIntoActive(on);
		});
		ToolTip.SetTip(markInto, "On: the mark key adds your position to the route in use as your overlay layer. Off: it saves a place as before (Saved places).");
		switches.Children.Add(markInto);
		useBox.Children.Add(switches);
		WrapPanel actions = new WrapPanel { Orientation = Orientation.Horizontal };
		WrapPanel tools = new WrapPanel { Orientation = Orientation.Horizontal };
		TextBox newName = new TextBox
		{
			Watermark = "name for the next point (optional)",
			MinWidth = 220.0
		};
		actions.Children.Add(newName);
		actions.Children.Add(MakeButton("Mark here now", (object? _, RoutedEventArgs _) =>
		{
			Say(_vm.MarkInto(layer, newName.Text));
		}));
		actions.Children.Add(InsertChoice(layer));
		actions.Children.Add(MakeButton("Add places…", (object? _, RoutedEventArgs _) =>
		{
			OpenFromPlaces(layer);
		}));
		// A party member's spot: where they are now, as a point on this route.
		IReadOnlyList<PartySpot> spots = _vm.PartySpots();
		ComboBox who = new ComboBox { MinWidth = 160.0, PlaceholderText = spots.Count == 0 ? "no party members nearby" : "a party member", IsEnabled = spots.Count > 0 };
		foreach (PartySpot spot in spots) who.Items.Add(new ComboBoxItem { Content = spot.Name, Tag = spot });
		Button addSpot = MakeButton("Add their spot", (object? _, RoutedEventArgs _) =>
		{
			if ((who.SelectedItem as ComboBoxItem)?.Tag is not PartySpot chosen) { Say("pick a party member first"); return; }
			PartySpot? now = _vm.PartySpots().FirstOrDefault(p => p.Uuid == chosen.Uuid) ?? chosen;
			Say(_vm.AddSpot(layer, now, newName.Text));
		});
		addSpot.IsEnabled = spots.Count > 0;
		ToolTip.SetTip(addSpot, "Adds where that party member is right now to this route (named after them unless you typed a name). They must be in your party, on the same moon or planet, with Party markers on.");
		actions.Children.Add(who);
		actions.Children.Add(addSpot);
		tools.Children.Add(NewRouteButton());
		tools.Children.Add(FromPlacesButton());
		tools.Children.Add(RecordButton());
		tools.Children.Add(MakeButton("Show all", (object? _, RoutedEventArgs _) =>
		{
			SetAllShown(layer, shown: true);
		}));
		tools.Children.Add(MakeButton("Hide all", (object? _, RoutedEventArgs _) =>
		{
			SetAllShown(layer, shown: false);
		}));
		Button restart = MakeButton("Restart from 1", (object? _, RoutedEventArgs _) =>
		{
			_vm.ResetProgress();
			Say("following the route from point 1 again");
		});
		ToolTip.SetTip(restart, "The overlay's NEXT banner follows you along the route; this starts it again at the first point. Driving through point 1 does the same.");
		tools.Children.Add(restart);

		tools.Children.Add(MakeButton("Merge…", (object? _, RoutedEventArgs _) =>
		{
			OpenMerge(layer);
		}));
		tools.Children.Add(MakeButton("Copy points from…", (object? _, RoutedEventArgs _) => OpenCopyPoints(layer)));

		Button unlink = MakeButton("Remove from My Routes", (object? _, RoutedEventArgs _) =>
		{
			if (_vm.Store.HasUnsaved(layer.Id) && !_confirmDelete) { _confirmDelete = true; Say("it has unsaved changes - press Remove again to drop them"); return; }
			_confirmDelete = false;
			string? file = _vm.Store.FileOf(layer.Id);
			_vm.Store.Unlink(layer.Id);
			Say(file != null ? $"'{layer.Name}' taken off My Routes - its file is still at {file}" : $"'{layer.Name}' removed (it was never saved)");
		});
		ToolTip.SetTip(unlink, "Takes the route off My Routes. Its file stays where it is; Import brings it back.");
		tools.Children.Add(unlink);
		tools.Children.Add(MakeButton(_confirmDelete ? "Really delete the file?" : "Delete route file", (object? _, RoutedEventArgs _) =>
		{
			if (!_confirmDelete)
			{
				_confirmDelete = true;
				Redraw();
				return;
			}
			_confirmDelete = false;
			Say(_vm.Store.Delete(layer.Id, out string problem) ? ("'" + layer.Name + "' deleted, file and all") : problem);
		}));
		foreach (Control c in actions.Children.Concat(tools.Children)) c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0);
		addBox.Children.Add(actions);
		addBox.Children.Add(Hint("The mark key adds your position to the route in use; Mark here now does it from here. New points go where \"Insert\" says."));
		toolsBox.Children.Add(SaveRow(layer));
		toolsBox.Children.Add(tools);
		StackPanel pointsBox = Card("CURRENT ROUTE EDITOR · " + layer.Points.Count + " POINT" + (layer.Points.Count == 1 ? "" : "S"));
		if (layer.Points.Count == 0)
		{
			pointsBox.Children.Add(Hint("No points yet. With this route in use as your overlay layer, drive to a spot and press the mark key; each mark is added to the end of the list."));
			return;
		}
		pointsBox.Children.Add(Hint("In driving order. On the game each point is labelled with its own name. While you drive, the next point is drawn bright with a ring, and the route bar's Notes panel shows its note from 1.5 km out. " + "Changes show on the game straight away and are kept until you press Save route" + "; the track's own points stay as they are." + (layer.ObstaclesAreWaypoints ? "" : " Obstacles are not waypoints: they are not numbered, and each shows with the waypoint(s) chosen under it.")));
		int waypointNumber = 0;
		for (int i = 0; i < layer.Points.Count; i++)
		{
			RoutePoint p = layer.Points[i];
			bool waypoint = RouteTies.IsWaypoint(layer, p);
			pointsBox.Children.Add(PointRow(layer, p, i, waypoint ? ++waypointNumber : 0));
		}
		}

	/// <summary>A card on the route's page with its title; returns the stack to fill.</summary>
	private StackPanel Card(string title)
	{
		StackPanel inner = new StackPanel { Spacing = 8.0 };
		inner.Children.Add(Heading(title));
		Border card = RouteBarLook.Panel();
		card.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
		card.Child = inner;
		_detail.Children.Add(card);
		return inner;
	}

	private Control PointRow(RouteLayer layer, RoutePoint point, int index, int number)
	{
		Grid row = new Grid
		{
			ColumnDefinitions = new ColumnDefinitions("30,30,30,32,*,210,124,74,36"),
			Margin = new Thickness(0.0, 1.0)
		};
		int col = 0;
		Place(row, new TextBlock
		{
			Text = (number > 0) ? (number + ".") : "–",
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
			Foreground = (point.Shown ? UiTheme.Brush(0xFFE6E4DEu) : DimBrush)
		}, col++);
		Place(row, SmallButton("▲", "Move up", index > 0, (object? _, RoutedEventArgs _) =>
		{
			if (layer.Move(point.Id, -1))
			{
				_vm.Save(layer);
			}
		}), col++);
		Place(row, SmallButton("▼", "Move down", index < layer.Points.Count - 1, (object? _, RoutedEventArgs _) =>
		{
			if (layer.Move(point.Id, 1))
			{
				_vm.Save(layer);
			}
		}), col++);
		Control preview = RouteIconControl.Create(RouteIcons.Find(point.Icon), Brush(point.Colour), EdgeBrush, 24.0);
		preview.VerticalAlignment = VerticalAlignment.Center;
		preview.HorizontalAlignment = HorizontalAlignment.Center;
		preview.Opacity = (point.Shown ? 1.0 : 0.4);
		Place(row, preview, col++);
		StackPanel texts = new StackPanel
		{
			Spacing = 2.0
		};
		TextBox name = new TextBox
		{
			Text = point.Name,
			Watermark = "name"
		};
		Commit(name, (string text) =>
		{
			string trimmed = RouteLayer.Trimmed(text);
			if (trimmed != point.Name)
			{
				point.Name = trimmed;
				_vm.Save(layer);
			}
		});
		TextBox note = new TextBox
		{
			Text = point.Note,
			Watermark = "note: shown in the route bar's Notes panel as you come up to this point",
			FontSize = 11.0,
			MinHeight = 24.0
		};
		Commit(note, (string text) =>
		{
			string trimmed = text.Trim();
			if (trimmed.Length > 500)
			{
				trimmed = trimmed.Substring(0, 500);
			}
			if (trimmed != point.Note)
			{
				point.Note = trimmed;
				_vm.Save(layer);
			}
		}, live: true);
		texts.Children.Add(name);
		texts.Children.Add(note);
		texts.Children.Add(MoveAfterChoice(layer, point, index));
		if (!RouteTies.IsWaypoint(layer, point))
		{
			texts.Children.Add(TieChoice(layer, point));
		}
		Place(row, texts, col++);
		Place(row, IconChoice(layer, point), col++);
		Place(row, ColourChoice(layer, point), col++);
		CheckBox shown = Toggle("show", point.Shown, (bool on) =>
		{
			point.Shown = on;
			_vm.Save(layer);
		});
		shown.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		Place(row, shown, col++);
		Place(row, SmallButton("✕", "Delete this point", enabled: true, (object? _, RoutedEventArgs _) =>
		{
			if (layer.Remove(point.Id))
			{
				_vm.Save(layer);
				Say("deleted " + ((point.Name.Length > 0) ? point.Name : "a point"));
			}
		}), col++);
		// Right-click the row (not a text box): move, duplicate, show or hide, re-log, copy position, delete (v1.4.2).
		row.Background = Brushes.Transparent;
		row.ContextMenu = PointMenu.For(row, _vm, layer, point, canChange: true, edit: null, startEditing: null, centre: null, say: text => Say(text));
		return row;
	}

	/// <summary>
	/// The icon menu, grouped (Basic, then the road-book groups). Only the current icon is built until the
	/// menu is opened, so a long route redraws quickly.
	/// </summary>
	private ComboBox IconChoice(RouteLayer layer, RoutePoint point)
	{
		ComboBox box = new ComboBox
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
			MaxDropDownHeight = 520.0
		};
		RouteIcon current = RouteIcons.Find(point.Icon);
		List<RouteIcon?> entries = new List<RouteIcon?> { current };
		bool filling = false;
		box.Items.Add(IconItem(current, point.Colour));
		box.SelectedIndex = 0;
		box.DropDownOpened += (object? _, EventArgs _) =>
		{
			if (entries.Count > 1)
			{
				return;
			}
			filling = true;
			try
			{
				entries.Clear();
				box.Items.Clear();
				foreach (string group in RouteIcons.Groups)
				{
					entries.Add(null);
					box.Items.Add(new ComboBoxItem
					{
						Content = new TextBlock
						{
							Text = group.ToUpperInvariant(),
							FontSize = 11.0,
							FontWeight = FontWeight.Bold,
							Foreground = DimBrush
						},
						IsEnabled = false
					});
					foreach (RouteIcon icon in RouteIcons.InGroup(group))
					{
						entries.Add(icon);
						box.Items.Add(IconItem(icon, (icon.Id == current.Id) ? point.Colour : RouteIcons.ColourAfterChange(point.Colour, current, icon)));
					}
				}
				box.SelectedIndex = entries.FindIndex((RouteIcon? i) => i != null && i.Id == current.Id);
			}
			finally
			{
				filling = false;
			}
		};
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_building || filling || box.SelectedIndex < 0 || box.SelectedIndex >= entries.Count)
			{
				return;
			}
			RouteIcon chosen = entries[box.SelectedIndex];
			if (chosen == null || chosen.Id == point.Icon)
			{
				return;
			}
			point.Colour = RouteIcons.ColourAfterChange(point.Colour, RouteIcons.Find(point.Icon), chosen);
			point.Icon = chosen.Id;
			_vm.Save(layer);
		};
		return box;
	}

	private static ComboBoxItem IconItem(RouteIcon icon, string colour)
	{
		StackPanel item = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6.0
		};
		item.Children.Add(RouteIconControl.Create(icon, Brush(colour), EdgeBrush, 18.0));
		item.Children.Add(new TextBlock
		{
			Text = icon.Name,
			VerticalAlignment = VerticalAlignment.Center
		});
		return new ComboBoxItem
		{
			Content = item
		};
	}

	private ComboBox ColourChoice(RouteLayer layer, RoutePoint point)
	{
		ComboBox box = new ComboBox
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
		};
		List<RouteColour> colours = RouteColours.Presets.ToList();
		string currentHex = RouteColours.Normalise(point.Colour) ?? RouteColours.Default;
		if (colours.All((RouteColour c) => c.Hex != currentHex))
		{
			colours.Add(new RouteColour(currentHex, currentHex));
		}
		foreach (RouteColour colour in colours)
		{
			StackPanel item = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 6.0
			};
			item.Children.Add(new Border
			{
				Width = 14.0,
				Height = 14.0,
				CornerRadius = new CornerRadius(3.0),
				Background = Brush(colour.Hex),
				VerticalAlignment = VerticalAlignment.Center
			});
			item.Children.Add(new TextBlock
			{
				Text = colour.Name,
				VerticalAlignment = VerticalAlignment.Center
			});
			box.Items.Add(new ComboBoxItem
			{
				Content = item
			});
		}
		box.SelectedIndex = colours.FindIndex((RouteColour c) => c.Hex == currentHex);
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (!_building && box.SelectedIndex >= 0 && box.SelectedIndex < colours.Count && colours[box.SelectedIndex].Hex != point.Colour)
			{
				point.Colour = colours[box.SelectedIndex].Hex;
				_vm.Save(layer);
			}
		};
		return box;
	}

	private void SetAllShown(RouteLayer layer, bool shown)
	{
		foreach (RoutePoint point in layer.Points)
		{
			point.Shown = shown;
		}
		_vm.Save(layer);
	}

	private async Task ImportAsync()
	{
		try
		{
			IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Import a route",
				AllowMultiple = false,
				FileTypeFilter = new FilePickerFileType[1]
				{
					new FilePickerFileType("Co-Driver route")
					{
						Patterns = new string[2] { "*.route.json", "*.json" }
					}
				}
			});
			if (files.Count == 0)
			{
				return;
			}
			// Linked where it is: saves go back to that file, and My Routes remembers it.
			if (files[0].TryGetLocalPath() is { } localPath)
			{
				if (_vm.Store.Link(localPath, out RouteLayer linked, out bool wasThere, out string linkProblem))
				{
					_selected = linked.Id;
					Say(wasThere ? ("'" + linked.Name + "' now comes from " + localPath) : ("'" + linked.Name + "' added to My Routes from " + localPath + " - " + linked.Points.Count + " points"));
					Redraw();
				}
				else Say(files[0].Name + " was not imported: " + linkProblem);
				return;
			}
			byte[] bytes;
			await using (Stream stream = await files[0].OpenReadAsync())
			{
				if (stream.CanSeek && stream.Length > RouteFile.MaxBytes)
				{
					Say(files[0].Name + " is too big to be a route (1 MB at most)");
					return;
				}
				using MemoryStream buffer = new MemoryStream();
				await stream.CopyToAsync(buffer);
				bytes = buffer.ToArray();
			}
			if (_vm.Store.TryImport(bytes, out RouteLayer layer, out bool replaced, out string problem))
			{
				_selected = layer.Id;
				Say(replaced ? ("'" + layer.Name + "' replaced your copy of the same route") : ("'" + layer.Name + "' imported - " + layer.Points.Count + " points"));
				Redraw();
			}
			else
			{
				Say(files[0].Name + " was not imported: " + problem);
			}
		}
		catch (Exception ex)
		{
			Say("could not import: " + ex.Message);
		}
	}

	/// <summary>The route as a track file (.pfmap) for Race Control, on the same body and frame as the track it sits on.</summary>
	private async Task ExportTrackAsync(RouteLayer layer)
	{
		if (Uplink.Navigation.TrackRoutes.CantBeATrack(layer) is { } why) { Say("it can't be a track yet: " + why); return; }
		IReadOnlyList<Uplink.Contracts.MapDefinition> tracks = _vm.Tracks();
		Uplink.Contracts.MapDefinition? on = tracks.FirstOrDefault(t => t.Id == layer.ForMapId) ?? tracks.FirstOrDefault(t => t.Frame.Container == layer.Container);
		if (on == null) { Say("there's no track on " + layer.Container + " to take its frame from - build the route on a track first (Tracks ▸ Build a route on it)"); return; }
		Uplink.Contracts.MapDefinition track = Uplink.Navigation.TrackRoutes.ToTrack(layer, on.Location, on.Kind == Uplink.Contracts.MapKind.Body, on.Frame.ContainerId);
		if (!Uplink.Contracts.MapEditing.TryPack(track, new Dictionary<string, byte[]>(), null, out byte[] package, out string? problem))
		{
			Say("it couldn't be made into a track: " + problem);
			return;
		}
		try
		{
			IStorageFile? file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Send a route to Race Control as a track",
				SuggestedFileName = Uplink.Contracts.MapEditing.FileNameFor(track),
				DefaultExtension = ".pfmap"
			});
			if (file == null) return;
			await using (Stream stream = await file.OpenWriteAsync())
			{
				stream.SetLength(0L);
				await stream.WriteAsync(package);
			}
			Say("'" + layer.Name + "' saved as a track file (" + file.Name + "). Send it to Race Control (Discord or Settings ▸ Support) - they can make it a track on the Core.");
		}
		catch (Exception ex)
		{
			Say("could not save the track file: " + ex.Message);
		}
	}

	private async Task ExportAsync(RouteLayer layer)
	{
		try
		{
			IStorageFile file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Export a route",
				SuggestedFileName = RouteFile.FileNameFor(layer),
				DefaultExtension = ".json"
			});
			if (file == null)
			{
				return;
			}
			await using (Stream stream = await file.OpenWriteAsync())
			{
				stream.SetLength(0L);
				await stream.WriteAsync(RouteFile.Write(layer));
			}
			Say("'" + layer.Name + "' exported as " + file.Name);
		}
		catch (Exception ex)
		{
			Say("could not export: " + ex.Message);
		}
	}

	private void Say(string? text)
	{
		_status.Text = text ?? "";
	}

	private static int IndexOf(IReadOnlyList<RouteIcon> icons, RouteIcon icon)
	{
		for (int i = 0; i < icons.Count; i++)
		{
			if (icons[i].Id == icon.Id)
			{
				return i;
			}
		}
		return 0;
	}

	private static IBrush Brush(string colour)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(colour);
		return new SolidColorBrush(Color.FromRgb(r, g, b));
	}

	private static void Place(Grid grid, Control control, int column)
	{
		Grid.SetColumn(control, column);
		grid.Children.Add(control);
	}

	private static StackPanel Row()
	{
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0
		};
	}

	private static TextBlock Heading(string text)
	{
		return new TextBlock
		{
			Text = text,
			FontSize = TypeScale.Section,
			FontWeight = FontWeight.Bold,
			Foreground = DimBrush,
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
		};
	}

	private static TextBlock Hint(string text)
	{
		return new TextBlock
		{
			Text = text,
			FontSize = 12.0,
			Foreground = DimBrush,
			TextWrapping = TextWrapping.Wrap
		};
	}

	private static Button MakeButton(string text, EventHandler<RoutedEventArgs> click)
	{
		Button button = new Button
		{
			Content = text,
			VerticalAlignment = VerticalAlignment.Center
		};
		button.Click += click;
		return button;
	}

	private static Button SmallButton(string text, string tip, bool enabled, EventHandler<RoutedEventArgs> click)
	{
		Button button = new Button
		{
			Content = text,
			Padding = new Thickness(4.0, 2.0),
			IsEnabled = enabled,
			VerticalAlignment = VerticalAlignment.Top,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		ToolTip.SetTip(button, tip);
		button.Click += click;
		return button;
	}

	private CheckBox Toggle(string text, bool on, Action<bool> changed)
	{
		CheckBox box = new CheckBox
		{
			Content = text,
			IsChecked = on,
			VerticalAlignment = VerticalAlignment.Center
		};
		box.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (!_building)
			{
				changed(box.IsChecked == true);
			}
		};
		return box;
	}

	/// <summary>Saves a text box's text when it loses focus or Enter is pressed.</summary>
	/// <summary>Edits typed here are saved without redrawing the page (the page already shows them), so a box being typed in
	/// is never rebuilt under you, and nothing you typed is lost when you click elsewhere.</summary>
	private int _quiet;

	private void Quietly(Action act)
	{
		_quiet++;
		try { act(); }
		finally { _quiet--; }
	}

	/// <param name="live">Also save while typing (after a short pause), so the route bar shows it straight away.</param>
	private void Commit(TextBox box, Action<string> save, bool live = false)
	{
		void Do() { _pending.Remove(box); Quietly(() => save(box.Text ?? "")); }
		DispatcherTimer? pause = live ? new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700.0) } : null;
		if (pause != null) pause.Tick += (object? _, EventArgs _) => { pause.Stop(); if (!_building) Do(); };
		box.TextChanged += (object? _, TextChangedEventArgs _) =>
		{
			if (!_building)
			{
				_pending[box] = (string text) => Quietly(() => save(text));
				if (pause != null) { pause.Stop(); pause.Start(); }
			}
		};
		box.LostFocus += (object? _, RoutedEventArgs _) =>
		{
			if (!_building) { pause?.Stop(); Do(); }
		};
		box.KeyDown += (object? _, KeyEventArgs e) =>
		{
			if (e.Key == Key.Enter && !_building && !box.AcceptsReturn)
			{
				e.Handled = true;
				pause?.Stop();
				Do();
			}
		};
	}

	/// <summary>Saves what was typed in boxes not yet left (before a redraw, Save route, or closing).</summary>
	public void FlushPending()
	{
		if (_pending.Count == 0 || _building)
		{
			return;
		}
		List<KeyValuePair<TextBox, Action<string>>> list = _pending.ToList();
		_pending.Clear();
		foreach (KeyValuePair<TextBox, Action<string>> item in list)
		{
			item.Value(item.Key.Text ?? "");
		}
	}

	/// <summary>Save route, Discard changes, and the "Save edits automatically" switch.</summary>
	private Control SaveRow(RouteLayer layer)
	{
		bool unsaved = _vm.Store.HasUnsaved(layer.Id);
		StackPanel row = Row();
		bool hasFile = _vm.Store.FileOf(layer.Id) != null && !_vm.Store.IsMissing(layer.Id);
		Button save = MakeButton(hasFile ? "Save route" : "Save route…", async (object? _, RoutedEventArgs _) =>
		{
			FlushPending();
			RouteLayer current = _vm.Store.Find(layer.Id) ?? layer;
			var (_, message) = await RouteFiles.SaveAsync(this, _vm.Store, current);
			Say(message);
		});
		ToolTip.SetTip(save, hasFile ? "Writes this route, with every change, to its file: " + _vm.Store.FileOf(layer.Id) : "This route has no file yet: pick where to keep it (later saves go back to that file).");
		Button saveAs = MakeButton("Save as…", async (object? _, RoutedEventArgs _) =>
		{
			FlushPending();
			RouteLayer current = _vm.Store.Find(layer.Id) ?? layer;
			var (_, message) = await RouteFiles.SaveAsync(this, _vm.Store, current, saveAs: true);
			Say(message);
		});
		ToolTip.SetTip(saveAs, "Save the route to a different file; that file is its file from now on.");
		if (unsaved)
		{
			save.Classes.Add("accent");
		}
		row.Children.Add(save);
		row.Children.Add(saveAs);
		Button discard = MakeButton(_confirmDiscard ? "Really discard?" : "Discard changes", (object? _, RoutedEventArgs _) =>
		{
			if (!_confirmDiscard)
			{
				_confirmDiscard = true;
				Say("You're about to leave without saving your changes to '" + layer.Name + "'. Press Really discard? to drop them.");
				Redraw();
				return;
			}
			_confirmDiscard = false;
			_pending.Clear();
			Say(RouteFiles.Discard(_vm.Store, layer));
		});
		discard.IsEnabled = unsaved;
		ToolTip.SetTip(discard, "Goes back to the route as it was last saved.");
		row.Children.Add(discard);
		row.Children.Add(new TextBlock
		{
			Text = !hasFile ? "Not saved yet - Save route… picks its file" : unsaved ? "Unsaved changes (they show on the game already)" : "All changes saved",
			Foreground = unsaved ? WarnBrush : DimBrush,
			VerticalAlignment = VerticalAlignment.Center
		});
		return row;
	}

	/// <summary>Label for a point in the order menus: its place in the list and name.</summary>
	/// <summary>Just the point's name (names can be numbers, so no list number in front). Unnamed points show their icon.</summary>
	private static string NameOnly(RoutePoint p) => (p.Name.Length > 0) ? p.Name : "(no name · " + p.Icon + ")";

	private static string OrderLabel(RouteLayer layer, RoutePoint p) => (layer.IndexOf(p.Id) + 1) + ". " + ((p.Name.Length > 0) ? p.Name : "(no name)");

	/// <summary>
	/// "New points go": where the next marked point is put in the list (mark key and Mark here now) - at the end,
	/// at the start, or after a chosen point. After each mark it moves on to the new point.
	/// </summary>
	private Control InsertChoice(RouteLayer layer)
	{
		string? after = _vm.Store.InsertAfter(layer.Id);
		ComboBox box = new ComboBox { MinWidth = 210.0, VerticalAlignment = VerticalAlignment.Center };
		List<string?> values = new List<string?> { null, "" };
		box.Items.Add(new ComboBoxItem { Content = "New points go at the end" });
		box.Items.Add(new ComboBoxItem { Content = "New points go at the start" });
		foreach (RoutePoint p in layer.Points)
		{
			values.Add(p.Id);
			box.Items.Add(new ComboBoxItem { Content = "New points go after " + OrderLabel(layer, p) });
		}
		box.SelectedIndex = Math.Max(0, values.IndexOf(after));
		ToolTip.SetTip(box, "Where the next point you mark goes in the list (mark key or Mark here now). After each mark it moves on to the new point, so several marks in a row stay in order. Back to the end when Co-Driver restarts.");
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (!_building && box.SelectedIndex >= 0 && box.SelectedIndex < values.Count)
			{
				_vm.Store.SetInsertAfter(layer.Id, values[box.SelectedIndex]);
			}
		};
		return box;
	}

	/// <summary>"Move to after…": puts this point straight after another one (or at the start). The list is built when opened.</summary>
	private Control MoveAfterChoice(RouteLayer layer, RoutePoint point, int index)
	{
		ComboBox box = new ComboBox { MinWidth = 220.0, FontSize = 11.0, PlaceholderText = "Move to after…", HorizontalAlignment = HorizontalAlignment.Left };
		ToolTip.SetTip(box, "Pick the point this one should come after.");
		List<string> values = new List<string>();
		bool filling = false;
		box.DropDownOpened += (object? _, EventArgs _) =>
		{
			if (values.Count > 0)
			{
				return;
			}
			filling = true;
			try
			{
				if (index > 0)
				{
					values.Add("");
					box.Items.Add(new ComboBoxItem { Content = "Move to the start" });
				}
				foreach (RoutePoint p in layer.Points)
				{
					int at = layer.IndexOf(p.Id);
					// Skip itself and the point it already follows (moving there changes nothing).
					if (p.Id == point.Id || at == index - 1)
					{
						continue;
					}
					values.Add(p.Id);
					box.Items.Add(new ComboBoxItem { Content = NameOnly(p) });
				}
			}
			finally
			{
				filling = false;
			}
		};
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_building || filling || box.SelectedIndex < 0 || box.SelectedIndex >= values.Count)
			{
				return;
			}
			if (layer.MoveAfter(point.Id, values[box.SelectedIndex]))
			{
				_vm.Save(layer);
				Say("moved " + ((point.Name.Length > 0) ? point.Name : "the point") + " to place " + (layer.IndexOf(point.Id) + 1));
			}
		};
		return box;
	}

	/// <summary>For an obstacle that is not a waypoint: which waypoint, or series of waypoints, it shows with.</summary>
	private Control TieChoice(RouteLayer layer, RoutePoint point)
	{
		List<RoutePoint> waypoints = RouteTies.Waypoints(layer);
		RoutePoint auto = RouteTies.AutoFor(layer, point);
		string Label(RoutePoint w) => (waypoints.IndexOf(w) + 1) + ". " + ((w.Name.Length > 0) ? w.Name : "(no name)");
		ComboBox from = new ComboBox { MinWidth = 190.0, FontSize = 11.0 };
		from.Items.Add(new ComboBoxItem { Content = (auto != null) ? ("next waypoint (" + Label(auto) + ")") : "next waypoint" });
		foreach (RoutePoint w in waypoints)
		{
			from.Items.Add(new ComboBoxItem { Content = Label(w) });
		}
		int fromIndex = waypoints.FindIndex((RoutePoint w) => w.Id == point.TieFrom);
		from.SelectedIndex = fromIndex + 1;
		ComboBox to = new ComboBox { MinWidth = 150.0, FontSize = 11.0, IsEnabled = fromIndex >= 0 };
		to.Items.Add(new ComboBoxItem { Content = "just that one" });
		foreach (RoutePoint w in waypoints)
		{
			to.Items.Add(new ComboBoxItem { Content = "through " + Label(w) });
		}
		to.SelectedIndex = waypoints.FindIndex((RoutePoint w) => w.Id == point.TieTo) + 1;
		from.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_building || from.SelectedIndex < 0)
			{
				return;
			}
			point.TieFrom = (from.SelectedIndex == 0) ? "" : waypoints[from.SelectedIndex - 1].Id;
			if (point.TieFrom.Length == 0)
			{
				point.TieTo = "";
			}
			_vm.Save(layer);
		};
		to.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_building || to.SelectedIndex < 0)
			{
				return;
			}
			point.TieTo = (to.SelectedIndex == 0) ? "" : waypoints[to.SelectedIndex - 1].Id;
			_vm.Save(layer);
		};
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0 };
		TextBlock lead = new TextBlock { Text = "Shows with", FontSize = 11.0, Foreground = DimBrush, VerticalAlignment = VerticalAlignment.Center };
		ToolTip.SetTip(lead, "This obstacle is drawn exactly as bright as the brightest of these waypoints: bright while one of them is the next point or near, faint otherwise.");
		row.Children.Add(lead);
		row.Children.Add(from);
		row.Children.Add(to);
		return row;
	}

	/// <summary>Unsaved routes: Save all, Discard, or keep editing. True when the routes were saved or discarded.</summary>
	public async Task<bool> AskSaveOrDiscardAsync()
	{
		IReadOnlyList<RouteLayer> unsaved = _vm.Store.Unsaved;
		string names = string.Join(", ", unsaved.Select((RouteLayer l) => "'" + l.Name + "'"));
		string choice = "keep";
		Window ask = new Window
		{
			Title = "Unsaved route changes",
			Width = 460.0,
			SizeToContent = SizeToContent.Height,
			CanResize = false,
			WindowStartupLocation = WindowStartupLocation.CenterOwner
		};
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, HorizontalAlignment = HorizontalAlignment.Right };
		void Add(string text, string value, bool accent)
		{
			Button b = new Button { Content = text };
			if (accent)
			{
				b.Classes.Add("accent");
			}
			b.Click += (object? _, RoutedEventArgs _) =>
			{
				choice = value;
				ask.Close();
			};
			buttons.Children.Add(b);
		}
		Add("Save", "save", accent: true);
		Add("Discard", "discard", accent: false);
		Add("Keep editing", "keep", accent: false);
		ask.Content = new StackPanel
		{
			Margin = new Thickness(16.0),
			Spacing = 14.0,
			Children =
			{
				(Control)new TextBlock { Text = "Save your changes to " + names + "?", TextWrapping = TextWrapping.Wrap },
				(Control)buttons
			}
		};
		if (Host is not { } host) return false;
		await ask.ShowDialog(host);
		if (choice == "keep")
		{
			return false;
		}
		foreach (RouteLayer layer in unsaved)
		{
			if (choice == "save")
			{
				var (ok, message) = await RouteFiles.SaveAsync(this, _vm.Store, layer);
				if (!ok) { Say(message); return false; }
			}
			else
			{
				RouteFiles.Discard(_vm.Store, layer);
			}
		}
		return true;
	}
}
