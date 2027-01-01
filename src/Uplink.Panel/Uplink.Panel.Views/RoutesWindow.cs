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
		Title = "Uplink · My Routes";
		Width = 1480.0;
		Height = 820.0;
		MinWidth = 1100.0;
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
public sealed partial class RoutesView : UserControl
{
	private static readonly IBrush DimBrush = UiTheme.Brush(0xFF908C80u);

	private static readonly IBrush WarnBrush = UiTheme.Brush(0xFFFF7700u);

	private static readonly IBrush EdgeBrush = UiTheme.Brush(0xE6040A10u);

	private readonly RoutesViewModel _vm;

	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = DimBrush, Margin = new Thickness(0.0, 2.0, 0.0, 0.0) };

	private readonly List<Guid> _routeIds = new List<Guid>();

	/// <summary>The route open in the Current Route Editor.</summary>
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
		if (index >= 0 && index < _routeIds.Count) { Pick(_routeIds[index]); EditPicked(); }
	}

	public RoutesView(RoutesViewModel vm)
	{
		LastMade = this;
		_vm = vm;
		_selected = vm.Store.ActiveId ?? vm.Store.All.FirstOrDefault()?.Id;
		_picked = _selected;
		Content = Layout();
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
				Say("'" + made.Name + "' recorded - " + made.Points.Count + " points. Set icons, colors and notes below.");
				Redraw();
			}).Show(Host!);
		});
		ToolTip.SetTip(b, "Fly the route and let Uplink keep a point every N meters or seconds, plus wherever you press the mark key.");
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
		Window dialog = new Window { Title = "Uplink · Merge routes", Width = 460.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel body = new StackPanel { Spacing = 8.0, Margin = new Thickness(16.0) };
		body.Children.Add(Heading("MERGE ROUTES"));
		body.Children.Add(Hint("A new route: '" + first.Name + "' first, then the routes you tick, in the order shown. Names, notes, icons and colors come along; the original routes stay as they are. Points on another moon or planet are left out."));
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
		Window dialog = new Window { Title = "Uplink · Copy points from another route", Width = 480.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel body = new StackPanel { Spacing = 8.0, Margin = new Thickness(16.0) };
		body.Children.Add(Heading("COPY POINTS FROM ANOTHER ROUTE"));
		body.Children.Add(Hint("Pick a route, tick the points you want, and they're added to the end of '" + into.Name + "' (names, notes, icons and colors come along). The other route isn't changed."));
		ComboBox from = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, PlaceholderText = "pick a route" };
		foreach (RouteLayer o in others) from.Items.Add(new ComboBoxItem { Content = $"{o.Name}  ·  {o.Points.Count} points" + (SameBody(into, o) ? "" : "  (another moon or planet)"), Tag = o, IsEnabled = SameBody(into, o) });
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

	/// <summary>
	/// v1.5.4: New Route from Points… - pick a route, tick points, Add; pick another route (on the same moon or planet), tick,
	/// Add; reorder the list, name it, Create. Everything about each point comes along; the routes picked from aren't changed.
	/// </summary>
	private void OpenNewFromPoints(RouteLayer? startFrom)
	{
		List<RouteLayer> sources = _vm.Store.All.Where(l => l.Points.Count > 0).ToList();
		if (sources.Count == 0) { Say("no route with points to pick from yet"); return; }
		string Body(RouteLayer l) => l.ForMapName.Length > 0 ? l.ForMapName : l.Place.Length > 0 ? l.Place : l.Container.Length > 0 ? NavMapNotes.BodyName(l.Container) : "no moon or planet yet";
		Window dialog = new Window { Title = "Uplink · New route from points", Width = 560.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel body = new StackPanel { Spacing = 8.0, Margin = new Thickness(16.0) };
		body.Children.Add(Heading("NEW ROUTE FROM POINTS"));
		body.Children.Add(Hint("Pick a route, tick the points you want and press Add. Pick another route and add more - every point must be on the same moon or planet. Names, notes, icons, colors, groups and attachments come along; the routes you pick from aren't changed."));
		TextBox name = new TextBox { Text = "", Watermark = "name of the new route" };
		body.Children.Add(name);
		TextBlock on = new TextBlock { Foreground = DimBrush, FontSize = 12.0 };
		body.Children.Add(on);
		ComboBox from = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, PlaceholderText = "pick a route to take points from" };
		ContentControl pickerHost = new ContentControl();
		Func<List<RoutePoint>> ticked = () => new List<RoutePoint>();
		RouteLayer? source = null;
		List<RoutePicks.Pick> picks = new List<RoutePicks.Pick>();
		StackPanel chosen = new StackPanel { Spacing = 2.0 };
		// Drag to reorder, as in the route editor: press the ≡ handle, drag, and the orange line shows where it lands.
		Border dropLine = new Border { Height = 3.0, CornerRadius = new CornerRadius(1.5), Background = UiTheme.Brush(0xFFFF7700u), IsVisible = false };
		Canvas dropLayer = new Canvas { IsHitTestVisible = false, Children = { dropLine } };
		Grid chosenHost = new Grid { Children = { chosen, dropLayer } };
		int dragFrom = -1, dropAt = -1;
		TextBlock said = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = WarnBrush };
		string? Container() => picks.Count > 0 ? picks[0].From.Container : null;
		void FillRoutes()
		{
			string? c = Container();
			object? keep = (from.SelectedItem as ComboBoxItem)?.Tag;
			from.Items.Clear();
			foreach (RouteLayer l in sources)
			{
				bool elsewhere = c is { Length: > 0 } && l.Container.Length > 0 && l.Container != c;
				from.Items.Add(new ComboBoxItem { Content = $"{l.Name}  ·  {l.Points.Count} points  ·  {Body(l)}" + (elsewhere ? "  (another moon or planet)" : ""), Tag = l, IsEnabled = !elsewhere });
			}
			from.SelectedItem = from.Items.OfType<ComboBoxItem>().FirstOrDefault(i => ReferenceEquals(i.Tag, keep) && i.IsEnabled);
			on.Text = picks.Count == 0 ? "Pick a route to start - its moon or planet becomes the new route's." : $"On {Body(picks[0].From)}: only routes there can be picked.";
		}
		void FillChosen()
		{
			chosen.Children.Clear();
			if (picks.Count == 0) { chosen.Children.Add(new TextBlock { Text = "No points added yet.", Foreground = DimBrush, FontSize = 12.0 }); return; }
			for (int i = 0; i < picks.Count; i++)
			{
				int at = i;
				RoutePicks.Pick p = picks[i];
				Border handle = new Border
				{
					Width = 22.0, Height = 24.0, Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.SizeNorthSouth), VerticalAlignment = VerticalAlignment.Center,
					Child = new TextBlock { Text = "≡", FontSize = 17.0, Foreground = DimBrush, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
				};
				ToolTip.SetTip(handle, "Drag to move this point");
				handle.PointerPressed += (object? _, PointerPressedEventArgs e) =>
				{
					if (!e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed) return;
					e.Handled = true;
					dragFrom = at;
					dropAt = -1;
					e.Pointer.Capture(handle);
				};
				handle.PointerMoved += (object? _, PointerEventArgs e) =>
				{
					if (dragFrom != at) return;
					// Before the first row whose middle is below the pointer, or at the end.
					double y = e.GetPosition(chosen).Y;
					dropAt = chosen.Children.Count;
					double lineY = chosen.Children.Count > 0 ? chosen.Children[^1].Bounds.Bottom : 0.0;
					for (int k = 0; k < chosen.Children.Count; k++)
					{
						Rect r = chosen.Children[k].Bounds;
						if (r.Top + r.Height / 2.0 > y) { dropAt = k; lineY = r.Top - 2.0; break; }
					}
					dropLine.Width = Math.Max(0.0, chosen.Bounds.Width);
					Canvas.SetTop(dropLine, Math.Max(0.0, lineY));
					dropLine.IsVisible = true;
				};
				handle.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
				{
					if (dragFrom != at) return;
					e.Pointer.Capture(null);
					dropLine.IsVisible = false;
					int fromAt = dragFrom, to = dropAt;
					dragFrom = -1;
					if (to < 0 || to == fromAt || to == fromAt + 1) return;
					RoutePicks.Pick moving = picks[fromAt];
					picks.RemoveAt(fromAt);
					picks.Insert(to > fromAt ? to - 1 : to, moving);
					FillChosen();
				};
				handle.PointerCaptureLost += (object? _, PointerCaptureLostEventArgs _) => { if (dragFrom == at) { dragFrom = -1; dropLine.IsVisible = false; } };
				Button drop = MakeButton("✕", (object? _, RoutedEventArgs _) => { picks.RemoveAt(at); FillChosen(); FillRoutes(); });
				drop.FontSize = 11.0;
				drop.Padding = new Thickness(6.0, 1.0);
				ToolTip.SetTip(drop, "Take this point out of the new route");
				StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4.0, Children = { handle, drop } };
				row.Children.Add(RouteIconControl.Create(RouteIcons.Find(p.Point.Icon), Brush(p.Point.Colour), new SolidColorBrush(Color.FromRgb(17, 17, 17)), 16.0));
				row.Children.Add(new TextBlock { Text = $"{at + 1}. {(p.Point.Name.Length > 0 ? p.Point.Name : "(no name)")}  ·  from {p.From.Name}", VerticalAlignment = VerticalAlignment.Center, FontSize = 12.0 });
				chosen.Children.Add(row);
			}
		}
		from.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((from.SelectedItem as ComboBoxItem)?.Tag is not RouteLayer l) return;
			source = l;
			var (view, get) = PointPicker(l, startTicked: false);
			pickerHost.Content = view;
			ticked = get;
			if (name.Text is null or "" && picks.Count == 0) name.Text = l.Name + " (new)";
		};
		Button add = MakeButton("Add Ticked ↓", (object? _, RoutedEventArgs _) =>
		{
			if (source == null) { said.Text = "pick a route first"; return; }
			if (Container() is { Length: > 0 } c && source.Container.Length > 0 && source.Container != c) { said.Text = "that route is on another moon or planet"; return; }
			int before = picks.Count;
			foreach (RoutePoint p in ticked())
				if (!picks.Any(x => x.From.Id == source.Id && x.Point.Id == p.Id)) picks.Add(new RoutePicks.Pick(source, p));
			said.Text = picks.Count == before ? "tick at least one point that isn't added yet" : "";
			FillChosen();
			FillRoutes();
		});
		Button create = MakeButton("Create Route", (object? _, RoutedEventArgs _) =>
		{
			if (picks.Count == 0) { said.Text = "add at least one point"; return; }
			FlushPending();
			var (made, message) = _vm.NewFromPoints(name.Text ?? "", picks);
			if (made == null) { said.Text = message; return; }
			dialog.Close();
			_selected = made.Id;
			EditPicked();
			Say(message);
			Redraw();
		});
		create.Classes.Add("accent");
		body.Children.Add(from);
		body.Children.Add(pickerHost);
		body.Children.Add(add);
		body.Children.Add(Heading("THE NEW ROUTE, IN ORDER"));
		body.Children.Add(Hint("Drag a point by its ≡ handle to change the order."));
		body.Children.Add(new ScrollViewer { MaxHeight = 220.0, Content = chosenHost });
		body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { create, MakeButton("Cancel", (object? _, RoutedEventArgs _) => dialog.Close()) } });
		body.Children.Add(said);
		FillRoutes();
		FillChosen();
		if (startFrom != null) from.SelectedItem = from.Items.OfType<ComboBoxItem>().FirstOrDefault(i => ReferenceEquals(i.Tag, startFrom));
		dialog.Content = body;
		if (Host is { } host) dialog.ShowDialog(host);
	}

	/// <summary>Copy points from…: only routes on the same moon or planet can be picked (v1.5.4).</summary>
	private static bool SameBody(RouteLayer a, RouteLayer b) => a.Container.Length == 0 || b.Container.Length == 0 || a.Container == b.Container;

	/// <summary>Export points…: tick some of the editor's points and save just those as a route file.</summary>
	private void OpenExportPoints(RouteLayer layer)
	{
		if (layer.Points.Count == 0) { Say("this route has no points yet"); return; }
		Window dialog = new Window { Title = "Uplink · Export points", Width = 480.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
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
			Say(((into == null) ? "'" + made.Name + "' made from places - " : "places added - ") + made.Points.Count + " points. Set icons, colors and notes below.");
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
				FileTypeFilter = new FilePickerFileType[]
				{
					new FilePickerFileType("Routes and spreadsheets") { Patterns = new[] { "*.route.json", "*.json", "*.csv", "*.tsv", "*.txt" } },
					new FilePickerFileType("Uplink route") { Patterns = new[] { "*.route.json", "*.json" } },
					new FilePickerFileType("Spreadsheet (CSV, e.g. from Starmap.space)") { Patterns = new[] { "*.csv", "*.tsv", "*.txt" } }
				}
			});
			if (files.Count == 0)
			{
				return;
			}
			// v1.5.4: a spreadsheet makes a new route per moon or planet in it.
			if (IsSheet(files[0].Name))
			{
				string? sheet = await ReadSheetAsync(files[0]);
				if (sheet == null) return;
				var (made, message) = _vm.ImportCsv(sheet, files[0].Name, null);
				if (made.Count > 0) _selected = made[0].Id;
				Say(message);
				Redraw();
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

	/// <summary>v2.1: sends the route to Race Control's Track Library (staff only); sending it again replaces the track.</summary>
	private async Task SendTrackAsync(RouteLayer layer)
	{
		if (!_vm.IsStaff()) { Say("only event staff (with a staff key) can send routes to Race Control - save it as a track file and give it to them instead"); return; }
		Say("sending '" + layer.Name + "' to Race Control…");
		string? problem = await _vm.SendToRaceControl(layer);
		Say(problem == null ? "'" + layer.Name + "' is in Race Control ▸ Tracks, and every racer's Uplink is getting it." : "'" + layer.Name + "' wasn't sent: " + problem);
	}

	/// <summary>The route as a track file (.pfmap), on the same body and frame as the track it sits on.</summary>
	private async Task ExportTrackAsync(RouteLayer layer)
	{
		byte[]? package = RouteTrackPackage.Make(layer, _vm.Tracks(), out Uplink.Contracts.MapDefinition? made, out string? problem, _vm.ContainerIdOf);
		if (package == null || made == null) { Say(problem ?? "it couldn't be made into a track"); return; }
		Uplink.Contracts.MapDefinition track = made;
		try
		{
			IStorageFile? file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Save a route as a track file",
				SuggestedFileName = Uplink.Contracts.MapEditing.FileNameFor(track),
				DefaultExtension = ".pfmap",
				FileTypeChoices = new[] { new FilePickerFileType("Track file (.pfmap)") { Patterns = new[] { "*.pfmap" } } }
			});
			if (file == null) return;
			await using (Stream stream = await file.OpenWriteAsync())
			{
				stream.SetLength(0L);
				await stream.WriteAsync(package);
			}
			Say("'" + layer.Name + "' saved as a track file (" + file.Name + "). Event staff can send the route to Race Control from its menu, or import the file under Tracks.");
		}
		catch (Exception ex)
		{
			Say("could not save the track file: " + ex.Message);
		}
	}

	private static bool IsSheet(string name) => name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".tsv", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase);

	/// <summary>A spreadsheet's text (at most 5 MB), or null with a message said.</summary>
	private async Task<string?> ReadSheetAsync(IStorageFile file)
	{
		await using Stream stream = await file.OpenReadAsync();
		if (stream.CanSeek && stream.Length > 5_000_000) { Say(file.Name + " is too big (5 MB at most) - filter the sheet to the places you want first"); return null; }
		using StreamReader reader = new StreamReader(stream, detectEncodingFromByteOrderMarks: true);
		return await reader.ReadToEndAsync();
	}

	/// <summary>Adds a spreadsheet's points for this route's moon or planet to the end of the route (Add from CSV).</summary>
	private async Task AddFromSheetAsync(RouteLayer layer)
	{
		try
		{
			IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Add points from a spreadsheet",
				AllowMultiple = false,
				FileTypeFilter = new[] { new FilePickerFileType("Spreadsheet (CSV, e.g. from Starmap.space)") { Patterns = new[] { "*.csv", "*.tsv", "*.txt" } } }
			});
			if (files.Count == 0 || await ReadSheetAsync(files[0]) is not { } sheet) return;
			var (_, message) = _vm.ImportCsv(sheet, files[0].Name, layer);
			Say(message);
			Redraw();
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Say("could not read it: " + ex.Message); }
	}

	private async Task ExportAsync(RouteLayer layer)
	{
		try
		{
			// Export as (v1.5.4): an Uplink route file, or a spreadsheet (Starmap-style columns) for Excel or Google Sheets.
			IStorageFile file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Export a route",
				SuggestedFileName = RouteFile.FileNameFor(layer),
				DefaultExtension = ".json",
				FileTypeChoices = new[]
				{
					new FilePickerFileType("Uplink route (.route.json)") { Patterns = new[] { "*.route.json" } },
					new FilePickerFileType("Spreadsheet (.csv)") { Patterns = new[] { "*.csv" } }
				}
			});
			if (file == null)
			{
				return;
			}
			bool sheet = file.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);
			await using (Stream stream = await file.OpenWriteAsync())
			{
				stream.SetLength(0L);
				if (sheet)
				{
					byte[] text = new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetPreamble()
						.Concat(System.Text.Encoding.UTF8.GetBytes(RouteCsv.Write(layer, NavMapNotes.BodyName(layer.Container)))).ToArray();
					await stream.WriteAsync(text);
				}
				else await stream.WriteAsync(RouteFile.Write(layer));
			}
			Say("'" + layer.Name + "' exported as " + file.Name + (sheet ? " (a spreadsheet: one row per point, positions in km)" : ""));
		}
		catch (Exception ex)
		{
			Say("could not export: " + ex.Message);
		}
	}

	private void Say(string? text)
	{
		_status.Text = text ?? "";
		// Warnings (an unmarked point, a failed mark) stand out.
		bool warn = text != null && (text.Contains("warning:", StringComparison.Ordinal) || text.StartsWith("mark:", StringComparison.Ordinal));
		_status.Foreground = warn ? WarnBrush : DimBrush;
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
		ToolTip.SetTip(box, "Where the next point you mark goes in the list (mark key or Mark here now). After each mark it moves on to the new point, so several marks in a row stay in order. Back to the end when Uplink restarts.");
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (!_building && box.SelectedIndex >= 0 && box.SelectedIndex < values.Count)
			{
				_vm.Store.SetInsertAfter(layer.Id, values[box.SelectedIndex]);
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
			Spacing = 16.0,
			Children =
			{
				(Control)new TextBlock { Text = "Save your changes to " + names + "?", TextWrapping = TextWrapping.Wrap },
				(Control)buttons
			}
		};
		// The Routes page may not be on screen yet (closing from another page): ask over the main window instead. Without any
		// window to ask over, don't hold the app open - keep the changes as unsaved (they're still in the route store).
		Window? host = Host ?? (Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
		if (host == null || !host.IsVisible) return true;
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
