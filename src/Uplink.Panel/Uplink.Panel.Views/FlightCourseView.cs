using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.Platform.Storage;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;
using Uplink.Navigation.Terrain;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Routes ▸ Flight Course (and, with groundOnly, Maps ▸ 3D (Terrain)): build a 3D course for ship races and see it in 3D. Sphere and plane gates, the order they're
/// passed (a gate may come up more than once), a lap block, and ceiling / floor limits (level disks at a point's
/// height). Check a saved run against it: passes, lap times and breaches. Everything saves as you go.
/// </summary>
public sealed class FlightCourseView : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5BE37Du);

	private readonly ShellViewModel _shell;
	private readonly Viewport _view;
	private readonly ComboBox _pick = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, PlaceholderText = "pick a course" };
	private readonly StackPanel _side = new StackPanel { Spacing = 12 };
	private readonly TextBlock _status = new TextBlock { FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private FlightCourse? _course;
	private string? _path;
	private bool _filling;
	private GhostRun? _run;
	private readonly TerrainCard _terrain;
	private readonly TerrainLibraryCard? _library;
	/// <summary>The body of the library file last viewed: the 3D view stays on it until a capture starts or another is viewed.</summary>
	private string? _libraryBody;
	private IReadOnlyList<(string Path, TerrainLayer Layer)>? _terrainFiles;
	private FlightProgress? _check;
	internal string? Selected;

	/// <summary>True on Maps ▸ 3D (Terrain): the ground on its own, with the terrain tools and no course.</summary>
	private readonly bool _groundOnly;
	/// <summary>Surveyor's tools are on (always, in Routes ▸ Flight Course).</summary>
	private readonly bool _survey;

	/// <param name="groundOnly">Maps ▸ 3D (Terrain) (the ground and terrain tools) rather than Routes ▸ Flight Course.</param>
	public FlightCourseView(ShellViewModel shell, bool groundOnly = false)
	{
		_shell = shell;
		_groundOnly = groundOnly;
		// v2.0: Maps ▸ 3D (Terrain) shows the ground to everyone; capturing and shaping it is Surveyor's.
		_survey = !groundOnly || Plugins.Makes(Plugins.Surveyor);
		_view = new Viewport(this);
		_terrain = new TerrainCard(shell, () => _view.InvalidateVisual(), tools: _survey);
		_terrain.ViewBody = () => ViewBody();
		if (groundOnly)
		{
			_library = new TerrainLibraryCard(shell, () => ViewBody() ?? _terrain.ChosenBody);
			_library.View = item =>
			{
				_libraryBody = item.Body;
				_surface = null;
				if (TerrainLibrary.Model(item) is { } m && MiddleOf(item, m) is { } mid) _view.CentreOnSize(mid.At, mid.SizeM);
				else Say("That file can't be read any more.", bad: true);
			};
			_terrain.BodyPicked += () => { _libraryBody = null; _surface = null; };
		}
		Action libraryChanged = () => Dispatcher.UIThread.Post(() => _view.InvalidateVisual());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => TerrainLibrary.Changed += libraryChanged;
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => TerrainLibrary.Changed -= libraryChanged;
		TerrainFeatures.Changed += () => Dispatcher.UIThread.Post(() => { _surface = null; _view.InvalidateVisual(); });
		TerrainStore.Changed += () => Dispatcher.UIThread.Post(() => { _terrainFiles = null; _view.InvalidateVisual(); });
		shell.Ground.Changed += () => Dispatcher.UIThread.Post(() => { _surface = null; _view.InvalidateVisual(); });
		_pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_filling || (_pick.SelectedItem as ComboBoxItem)?.Tag is not string path) return;
			Dispatcher.UIThread.Post(() => Open(path));
		};
		Button fromRoute = new Button { Content = "New from a route…" };
		ToolTip.SetTip(fromRoute, "Every point of the route becomes a sphere gate, in the route's order");
		fromRoute.Click += (object? _, RoutedEventArgs _) => NewFromRoute();
		Button blank = new Button { Content = "New (empty)" };
		blank.Click += (object? _, RoutedEventArgs _) => NewBlank();
		Button save = new Button { Content = "Save" };
		save.Classes.Add("accent");
		ToolTip.SetTip(save, "Every change is saved as you make it; this saves now and says where");
		save.Click += (object? _, RoutedEventArgs _) =>
		{
			if (_course == null) { Say("Make or open a course first.", bad: true); return; }
			Save();
			if (_path != null) Say("Saved as " + System.IO.Path.GetFileName(_path) + " in your flight courses folder (Settings ▸ My files).");
		};
		Button copy = new Button { Content = "Save a copy" };
		ToolTip.SetTip(copy, "A new course with the same gates, steps, laps and limits, to try changes on");
		copy.Click += (object? _, RoutedEventArgs _) => SaveCopy();
		Button export = new Button { Content = "Export…" };
		ToolTip.SetTip(export, "Save the course as a file to share (.flight.json)");
		export.Click += async (object? _, RoutedEventArgs _) => await ExportAsync();
		Button import = new Button { Content = "Import…" };
		ToolTip.SetTip(import, "Bring in a course file someone shared (.flight.json)");
		import.Click += async (object? _, RoutedEventArgs _) => await ImportAsync();
		Button reset = new Button { Content = "Reset view" };
		ToolTip.SetTip(reset, "Center on everything shown (captures, ground and gates) and fit it in the view");
		reset.Click += (object? _, RoutedEventArgs _) => _view.ResetCamera();

		// v1.5: the command ribbon - Flight Course's tools, or (Maps ▸ 3D (Terrain)) the ground's.
		Control top = _groundOnly ? (_survey ? TerrainRibbon(reset) : ViewRibbon(reset)) : new CommandRibbon()
			.Group("Course", CommandRibbon.Field("Open", _pick, 190),
				CommandRibbon.Adopt(fromRoute, "⤳", "New from a Route"), CommandRibbon.Adopt(blank, "＋", "New"),
				CommandRibbon.Adopt(save, "💾", "Save"), CommandRibbon.Adopt(copy, "⧉", "Save a Copy"))
			.Group("Files", CommandRibbon.Adopt(import, "⤓", "Import"), CommandRibbon.Adopt(export, "⤒", "Export"))
			.Group("Build Here", CommandRibbon.Cmd("◯", "Gate Here", "A sphere gate at your position in the game now", () => { if (_course is { } c) AddGateHere(c); else Say("Make or open a course first.", bad: true); }),
				CommandRibbon.Cmd("⌃", "Ceiling Here", "A ceiling at your height in the game now (1.5 km across)", () => { if (_course is { } c) CeilingHere(c); else Say("Make or open a course first.", bad: true); }))
			// v1.5.4: use the course - where am I, fly it now, and keep it as a route or a track.
			.Group("Use It",
				CommandRibbon.Cmd("⌖", "Check My Location", "Where you are in the game now: on the course's moon or planet? How far to the start and the nearest gate?", CheckMyLocation),
				CommandRibbon.Cmd("▶", "Test the Route", "Arm this course for practice and go to Race ▸ Practice: the clock starts at the start gate. No track needed.", TestTheRoute),
				CommandRibbon.Cmd("↳", "Save to My Routes", "A new route with the course's gates in flying order (start and finish marked), on its moon or planet", () => { if (_course is { } c) { Save(); Say(_shell.SaveCourseAsRoute(c)); } else Say("Make or open a course first.", bad: true); }),
				CommandRibbon.Cmd("⚑", "Save as a Track", "Your own track on the course's moon or planet - each gate once, as real gates - for Race ▸ Practice and Navigate, to share into a lobby or send to Race Control", SaveAsTrack),
				CommandRibbon.Cmd("⇫", "Track File", "Save the course's track as a file (.pfmap) to send to Race Control, so they can make it official", () => _ = ExportTrackFileAsync()))
			.Group("View", CommandRibbon.Adopt(reset, "⟲", "Reset View"), CommandRibbon.Field("Center On", CenterOnPicker(), 190), NamesToggle(), CodesToggle(),
				// v1.5.4: turn the ground and the marks off to see only the course.
				CommandRibbon.Toggle("⛰", "Ground", "The ground under the course: the 3D mesh, your ground map and terrain captures. Off shows only the course.", GroundMapSettings.Current.CourseGround,
					on => { GroundMapSettings.Set(GroundMapSettings.Current with { CourseGround = on }); _surface = null; _view.InvalidateVisual(); }),
				CommandRibbon.Toggle("◎", "Marks", "Your terrain marks and features (ridges, valleys...). Off shows only the course.", GroundMapSettings.Current.CourseMarks,
					on => { GroundMapSettings.Set(GroundMapSettings.Current with { CourseMarks = on }); _view.InvalidateVisual(); }));
		DockPanel left = new DockPanel();
		DockPanel.SetDock(_status, Dock.Bottom);
		_status.Margin = new Thickness(0, 6, 0, 0);
		left.Children.Add(_status);
		left.Children.Add(new Border { CornerRadius = new CornerRadius(6), ClipToBounds = true, Child = _view });

		Border pickCard = RouteBarLook.Panel();
		pickCard.Child = new StackPanel { Spacing = 8, Children = { new TextBlock { Text = "Flight Course", Classes = { "section" } }, Note("Open, make, save, import and export courses in the ribbon above the view.") } };
		Border groundCard = RouteBarLook.Panel();
		groundCard.Child = new StackPanel { Spacing = 6, Children =
		{
			new TextBlock { Text = "The Ground in 3D", Classes = { "section" } },
			Note("Maps are the ground itself: your terrain captures and ground maps, drawn as a mesh with contour lines. Routes and flight courses are drawn on top of them. Everything here stays on your PC.")
		} };
		Border underCourse = RouteBarLook.Panel();
		underCourse.Child = Note("Ground you've mapped (Maps ▸ 3D (Terrain)) is drawn under the course.");
		StackPanel sideItems = _groundOnly
			? new StackPanel { Spacing = 12, Children = { groundCard, _library!, MeshCard(shaping: _survey), _terrain } }
			: new StackPanel { Spacing = 12, Children = { pickCard, _side, underCourse } };
		ScrollViewer side = new ScrollViewer { Content = sideItems, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };

		// The ribbon runs across the whole panel, above the view and the cards.
		Grid root = new Grid { ColumnDefinitions = new ColumnDefinitions("*,10,380"), RowDefinitions = new RowDefinitions("Auto,*"), Margin = new Thickness(16, 0, 16, 16) };
		Grid.SetColumnSpan(top, 3);
		root.Children.Add(top);
		Grid.SetRow(left, 1);
		root.Children.Add(left);
		Grid.SetColumn(side, 2);
		Grid.SetRow(side, 1);
		root.Children.Add(side);
		Content = root;
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			if (_groundOnly) { _view.InvalidateVisual(); Say("Drag to turn the view, right-drag to move it, wheel to zoom."); return; }
			FillPicker();
			if (_course == null && FlightCourseStore.All().FirstOrDefault() is { Path: { } p }) Open(p);
			else DrawSide();
			Say("Drag to turn the view, right-drag to move it, wheel to zoom. Click a gate to select it.");
		};
	}

	/// <summary>
	/// Maps ▸ 3D (Terrain)'s command ribbon (v1.5): capture, the ground map, the 3D view and files, along the top.
	/// The cards on the right keep the settings behind each command.
	/// </summary>
	private Control TerrainRibbon(Button reset)
	{
		GroundMapSettings g = GroundMapSettings.Current;
		void Redraw() { _surface = null; _view.InvalidateVisual(); }
		Button record = CommandRibbon.Cmd("●", "Record", "Start a terrain capture: fly or drive over the area, then press again to stop and save it", () => _terrain.RecordOrStop());
		_terrain.RecordingChanged += on => record.Content = CommandRibbon.Face(on ? "■" : "●", on ? "Stop and Save" : "Record");
		ToggleButton drive = CommandRibbon.Toggle("🚙", "Map as I Drive", "Every position while you drive a ground vehicle adds to the map of the moon or planet you're on", g.MapWhileDriving,
			on => GroundMapSettings.Set(GroundMapSettings.Current with { MapWhileDriving = on }));
		ToggleButton foot = CommandRibbon.Toggle("🚶", "On Foot Too", "Count positions on foot as well", g.OnFootToo,
			on => GroundMapSettings.Set(GroundMapSettings.Current with { OnFootToo = on }));
		ToggleButton show = CommandRibbon.Toggle("👁", "Show in 3D", "Draw the ground map in the 3D view", g.ShowIn3D,
			on => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowIn3D = on }); Redraw(); });
		ToggleButton grid = CommandRibbon.Toggle("▦", "Grid", "The background grid under the ground", g.ShowGrid,
			on => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowGrid = on }); Redraw(); });
		ToggleButton names = NamesToggle();
		ToggleButton codes = CodesToggle();
		// The same switches are in the cards on the right: both follow the setting.
		GroundMapSettings.Changed += () => Dispatcher.UIThread.Post(() =>
		{
			GroundMapSettings now = GroundMapSettings.Current;
			if (drive.IsChecked != now.MapWhileDriving) drive.IsChecked = now.MapWhileDriving;
			if (foot.IsChecked != now.OnFootToo) foot.IsChecked = now.OnFootToo;
			if (show.IsChecked != now.ShowIn3D) show.IsChecked = now.ShowIn3D;
			if (grid.IsChecked != now.ShowGrid) grid.IsChecked = now.ShowGrid;
		});
		return new CommandRibbon()
			.Group("Capture",
				record,
				CommandRibbon.Cmd("✕", "Discard", "Stop the capture without saving it", () => _terrain.DiscardCapture()),
				CommandRibbon.Cmd("⊕", "Mark My Location", "Stand (or park) on the ground: this spot is taken as exact and a mark is shown in 3D", () => _terrain.MarkMyLocation()))
			.Group("Ground Map", drive, foot, show)
			.Group("3D View",
				CommandRibbon.Adopt(reset, "⟲", "Reset View"),
				CommandRibbon.Field("Center On", CenterOnPicker(), 190),
				grid,
				names,
				codes,
				CommandRibbon.Cmd("⛰", "Build Mesh", "Build the mesh and topo lines again from every recorded point now", () => { _rebuilds++; Redraw(); }))
			.Group("Files",
				CommandRibbon.Cmd("▣", "Import 3D Files", "Add Rhino, mesh, CAD or point files to the library and show them here", () => _ = _library!.ImportAsync()),
				CommandRibbon.Cmd("⎘", "Import Capture", "Bring in a terrain file someone shared (.terrain.json)", () => _ = _terrain.ImportCaptureAsync()),
				CommandRibbon.Cmd("⤓", "Import Ground", "Add someone's shared ground map into yours", () => _ = _terrain.ImportGroundAsync()),
				CommandRibbon.Cmd("⤒", "Export Ground", "Save this map's driven cells as a file to share (flown cells stay on this PC)", () => _ = _terrain.ExportGroundAsync()))
			.Group("Export for CAD",
				CommandRibbon.Cmd("⇪", "Any Format", "The ground - mesh, topo lines and points - as Rhino (.3dm), OBJ, DXF, STL, PLY, GLB, XYZ or CSV", () => _ = _terrain.ExportAnyAsync()),
				CommandRibbon.Cmd("△", "Mesh .obj", "The ground mesh, for Rhino, Blender and most 3D tools", () => _ = _terrain.ExportFileAsync("obj")),
				CommandRibbon.Cmd("∴", "Points .xyz", "One ground point per mapped cell, 'east north up' per line", () => _ = _terrain.ExportFileAsync("xyz")),
				CommandRibbon.Cmd("〰", "Topo .dxf", "The contour lines at their heights, for Rhino and CAD", () => _ = _terrain.ExportFileAsync("dxf")));
	}

	/// <summary>
	/// Maps ▸ 3D (Terrain) with Surveyor off (v2.0): the ground you have, to look at and bring in - no capturing, shaping
	/// or exporting.
	/// </summary>
	private Control ViewRibbon(Button reset)
	{
		void Redraw() { _surface = null; _view.InvalidateVisual(); }
		ToggleButton show = CommandRibbon.Toggle("👁", "Show in 3D", "Draw the ground map in the 3D view", GroundMapSettings.Current.ShowIn3D,
			on => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowIn3D = on }); Redraw(); });
		ToggleButton grid = CommandRibbon.Toggle("▦", "Grid", "The background grid under the ground", GroundMapSettings.Current.ShowGrid,
			on => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowGrid = on }); Redraw(); });
		GroundMapSettings.Changed += () => Dispatcher.UIThread.Post(() =>
		{
			if (show.IsChecked != GroundMapSettings.Current.ShowIn3D) show.IsChecked = GroundMapSettings.Current.ShowIn3D;
			if (grid.IsChecked != GroundMapSettings.Current.ShowGrid) grid.IsChecked = GroundMapSettings.Current.ShowGrid;
		});
		return new CommandRibbon()
			.Group("3D View",
				CommandRibbon.Adopt(reset, "⟲", "Reset View"),
				CommandRibbon.Field("Center On", CenterOnPicker(), 190),
				show, grid, NamesToggle(), CodesToggle())
			.Group("Files",
				CommandRibbon.Cmd("⎘", "Import Capture", "Bring in a terrain file someone shared (.terrain.json)", () => _ = _terrain.ImportCaptureAsync()),
				CommandRibbon.Cmd("⤓", "Import Ground", "Add someone's shared ground map into yours", () => _ = _terrain.ImportGroundAsync()))
			.Group("Surveyor",
				CommandRibbon.Cmd("⏻", "Switch On", "Capture terrain, mark and shape the ground, and export it: the Surveyor plugin", () => Plugins.Set(Plugins.Surveyor, true)));
	}

	/// <summary>A ceiling at your height in the game now, 1.5 km across.</summary>
	/// <summary>v1.5.4: names beside marks, captures and gates, on or off (both 3D views follow the one setting).</summary>
	private ToggleButton NamesToggle()
	{
		ToggleButton names = CommandRibbon.Toggle("Aa", "Names", "Names beside marks, captures and gates", GroundMapSettings.Current.ShowNames,
			on => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowNames = on }); _view.InvalidateVisual(); });
		GroundMapSettings.Changed += () => Dispatcher.UIThread.Post(() => { if (names.IsChecked != GroundMapSettings.Current.ShowNames) names.IsChecked = GroundMapSettings.Current.ShowNames; _view.InvalidateVisual(); });
		return names;
	}

	/// <summary>v1.5.4: codes beside marks and features (P-0007, R-01), on or off.</summary>
	private ToggleButton CodesToggle()
	{
		ToggleButton codes = CommandRibbon.Toggle("#", "Codes", "Codes beside marks and features (P-0007, R-01), to tell apart ones with the same name", GroundMapSettings.Current.ShowCodes,
			on => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowCodes = on }); _view.InvalidateVisual(); });
		GroundMapSettings.Changed += () => Dispatcher.UIThread.Post(() => { if (codes.IsChecked != GroundMapSettings.Current.ShowCodes) codes.IsChecked = GroundMapSettings.Current.ShowCodes; });
		return codes;
	}

	/// <summary>
	/// v1.5.4: "Center On" - everything shown, where I am, or one mark, capture or gate. Filled each time it opens, so it
	/// lists what's shown now. The view stays where you put it until you pick again or Reset View.
	/// </summary>
	private ComboBox CenterOnPicker()
	{
		ComboBox pick = new ComboBox { PlaceholderText = "Pick a point…", HorizontalAlignment = HorizontalAlignment.Stretch };
		bool filling = false;
		void Fill()
		{
			filling = true;
			try
			{
				pick.Items.Clear();
				pick.Items.Add(new ComboBoxItem { Content = "Everything Shown", Tag = "all" });
				if (_shell.Nav.HereLocal is Vec3 me) pick.Items.Add(new ComboBoxItem { Content = "Me (where I am now)", Tag = me });
				string? body = ViewBody();
				if (body != null)
					foreach (TerrainMark m in TerrainMarks.On(body))
						pick.Items.Add(new ComboBoxItem { Content = "◎ " + m.Label(true, true), Tag = new Vec3(m.X, m.Y, m.Z) });
				if (body != null)
					foreach (TerrainFeature t in TerrainFeatures.On(body))
						if (TerrainFeatures.MarksOf(t) is { Count: > 0 } fm)
							pick.Items.Add(new ComboBoxItem { Content = "〰 " + t.Label(true, true) + " · " + TerrainFeatureKinds.Label(t.Kind), Tag = new Vec3(fm.Average(k => k.X), fm.Average(k => k.Y), fm.Average(k => k.Z)) });
				foreach (TerrainLayer l in TerrainShown())
					if (l.Samples.Count > 0)
					{
						// The capture's middle, from a thinned set of its points.
						var pts = l.Samples.Where((_, i) => i % Math.Max(1, l.Samples.Count / 500) == 0).ToList();
						pick.Items.Add(new ComboBoxItem { Content = "⛰ " + l.Name, Tag = new Vec3(pts.Average(p => p[0]), pts.Average(p => p[1]), pts.Average(p => p[2])) });
					}
				foreach (var (item, m) in LibraryShown())
					if (MiddleOf(item, m) is { } mid) pick.Items.Add(new ComboBoxItem { Content = "▣ " + item.Name, Tag = mid.At });
				if (!_groundOnly && _course is { } c)
					foreach (FlightGate g in c.Gates)
						pick.Items.Add(new ComboBoxItem { Content = "◯ " + g.Name, Tag = g.At });
				pick.SelectedIndex = -1;
			}
			finally { filling = false; }
		}
		pick.DropDownOpened += (object? _, EventArgs _) => Fill();
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (filling || pick.SelectedItem is not ComboBoxItem item) return;
			if (item.Tag is Vec3 at) { _view.CentreOn(at); Say("Centered on " + item.Content + ". Drag to turn, wheel to zoom; Reset View fits everything again."); }
			else _view.ResetCamera();
		};
		Fill();
		return pick;
	}

	/// <summary>Where you are against the course: the body, the start gate and the nearest gate.</summary>
	private void CheckMyLocation()
	{
		if (_course is not { } c) { Say("Make or open a course first.", bad: true); return; }
		if (_shell.Nav.HereLocal is not Vec3 here || string.IsNullOrEmpty(_shell.Nav.HereContainer))
		{
			Say("No position on a moon or planet right now. In the game, turn on r_DisplayInfo 3 (or Game Telemetry) and be on or above the moon or planet.", bad: true);
			return;
		}
		string hereBody = _shell.BodyNameOf(_shell.Nav.HereContainer);
		if (!c.IsLocal) { Say($"You're on {hereBody}. This course is in space, so distances to its gates aren't measured from here.", bad: true); return; }
		string courseBody = _shell.BodyNameOf(c.Container);
		if (c.Gates.Count == 0) { Say($"You're on {hereBody} ({here.X:0.000}, {here.Y:0.000}, {here.Z:0.000} km). The course has no gates yet - Gate Here puts one where you are."); return; }
		if (!string.Equals(_shell.Nav.HereContainer, c.Container, StringComparison.OrdinalIgnoreCase)) { Say($"You're on {hereBody}, but this course is on {courseBody}.", bad: true); return; }
		static string Far(double km) => km >= 1.0 ? $"{km:0.0} km" : $"{km * 1000.0:0} m";
		double To(FlightGate g) => Vec.Length(Vec.Sub(g.At, here));
		FlightGate? start = c.Steps.Count > 0 ? c.Gate(c.Steps[0]) : null;
		FlightGate nearest = c.Gates.OrderBy(To).First();
		string startText = start == null ? "" : start == nearest ? $"the start ({start.Name}) is the nearest gate, {Far(To(start))} away" : $"{Far(To(start))} from the start ({start.Name}); nearest gate {nearest.Name}, {Far(To(nearest))}";
		Say($"You're on {courseBody}, with this course: {startText}.");
	}

	/// <summary>Arms the course for practice and opens Race ▸ Practice.</summary>
	private void TestTheRoute()
	{
		if (_course is not { } c) { Say("Make or open a course first.", bad: true); return; }
		if (c.Problem() is { } problem) { Say("It can't be flown yet: " + problem + ".", bad: true); return; }
		Save();
		_shell.ArmFlight(c, _path);
		Say($"'{c.Name}' is armed - fly through the start gate to start the clock. The run shows in Race ▸ Practice and on the Flight HUD.");
		AppNavigator.Go("race", "practice");
	}


	private void SaveAsTrack()
	{
		if (_course is not { } c) { Say("Make or open a course first.", bad: true); return; }
		Save();
		var (track, message) = _shell.SaveCourseAsTrack(c);
		Say(message, bad: track == null);
	}

	/// <summary>The course's track as a .pfmap file, for Race Control (saving it as a track first when needed).</summary>
	private async System.Threading.Tasks.Task ExportTrackFileAsync()
	{
		if (_course is not { } c) { Say("Make or open a course first.", bad: true); return; }
		Save();
		var (track, message) = _shell.SaveCourseAsTrack(c);
		if (track == null) { Say(message, bad: true); return; }
		if (_shell.TrackFile(track.Id) is not { } bytes) { Say("Couldn't make the track file.", bad: true); return; }
		if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return;
		try
		{
			IStorageFile? file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Save the course's track for Race Control",
				SuggestedFileName = MapEditing.FileNameFor(track),
				DefaultExtension = ".pfmap",
				FileTypeChoices = new[] { new FilePickerFileType("Track file (.pfmap)") { Patterns = new[] { "*.pfmap" } } }
			});
			if (file == null) return;
			await using (System.IO.Stream stream = await file.OpenWriteAsync())
			{
				stream.SetLength(0L);
				await stream.WriteAsync(bytes);
			}
			Say($"'{track.Name}' saved as a track file ({file.Name}). Send it to Race Control (Discord or Settings ▸ Support) - they can make it an official track on the Core.");
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException) { Say("Couldn't save the track file: " + ex.Message, bad: true); }
	}

	private void CeilingHere(FlightCourse c)
	{
		if (Here(c) is not { } p) return;
		c.Limits.Add(new HeightLimit { Id = c.NewId("h"), Name = "Ceiling", Kind = LimitKinds.Ceiling, X = p.X, Y = p.Y, Z = p.Z, OffsetM = 0, RadiusM = 1500 });
		Save();
	}


	internal FlightCourse? Course => _course;

	/// <summary>The body the 3D view is on: the course's (when it's on a moon or planet), else the first terrain shown.</summary>
	internal string? ViewBody()
	{
		if (_course is { } c && c.Gates.Count > 0) return c.IsLocal ? c.Container : null;
		_terrainFiles ??= TerrainStore.All();
		return _terrain.Recording?.Container
			?? _libraryBody
			?? _terrainFiles.Select(t => t.Layer).FirstOrDefault(l => !TerrainStore.Hidden.Contains(l.Id))?.Container
			?? (GroundMapSettings.Current.ShowIn3D && _shell.Nav.HereContainer is string here && _shell.Ground.Grid(here).Count > 0 ? here : null)
			?? (GroundMapSettings.Current.ShowIn3D && _terrain.ChosenBody is string chosen && _shell.Ground.Grid(chosen).Count > 0 ? chosen : null)
			?? (_groundOnly ? TerrainLibrary.All.FirstOrDefault(i => i.Shown)?.Body : null);
	}

	/// <summary>The library's files shown in the 3D view: those on its body.</summary>
	internal IReadOnlyList<(TerrainLibraryItem Item, ShapeModel Model)> LibraryShown()
	{
		if (!ShowsGround || ViewBody() is not string body) return Array.Empty<(TerrainLibraryItem, ShapeModel)>();
		var list = new List<(TerrainLibraryItem, ShapeModel)>();
		foreach (TerrainLibraryItem i in TerrainLibrary.All)
			if (i.Shown && string.Equals(i.Body, body, StringComparison.OrdinalIgnoreCase) && TerrainLibrary.Model(i) is { } m) list.Add((i, m));
		return list;
	}

	/// <summary>A library file's middle on its body, and how big it is.</summary>
	internal static (Vec3 At, double SizeM)? MiddleOf(TerrainLibraryItem item, ShapeModel m)
	{
		var pts = m.Vertices.Concat(m.Points).Concat(m.Lines.Select(l => l.A)).ToList();
		if (pts.Count == 0) return null;
		Vec3 lo = new(pts.Min(p => p.X), pts.Min(p => p.Y), pts.Min(p => p.Z)), hi = new(pts.Max(p => p.X), pts.Max(p => p.Y), pts.Max(p => p.Z));
		return (item.OnBody(Vec.Scale(Vec.Add(lo, hi), 0.5), item.Frame), Vec.Distance(lo, hi) * item.UnitM);
	}

	/// <summary>The ground map's cells on the view's body within <paramref name="withinKm"/> of a point (at most 20,000).</summary>
	internal IReadOnlyList<GroundCell> GroundShown(Vec3 nearKm, double withinKm)
	{
		if (!GroundMapSettings.Current.ShowIn3D || !ShowsGround || ViewBody() is not string body) return Array.Empty<GroundCell>();
		var cells = _shell.Ground.Grid(body).Cells.Values.Where(c => Vec.Length(Vec.Sub(c.Mean, nearKm)) <= withinKm).ToList();
		int step = Math.Max(1, cells.Count / 20000);
		return step == 1 ? cells : cells.Where((_, i) => i % step == 0).ToList();
	}

	private (string Key, GroundSurface? Surface)? _surface;
	private int _rebuilds;
	private readonly TextBlock _meshStatus = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap };

	internal string ViewStyle => _groundOnly ? GroundMapSettings.Current.ViewStyle : "shaded";
	internal string MeshColour => GroundMapSettings.Current.MeshColour;
	internal bool ShowGrid => !_groundOnly || GroundMapSettings.Current.ShowGrid;

	/// <summary>How many times taller heights are drawn (Maps ▸ 3D (Terrain) only; a course is always true to scale).</summary>
	internal double HeightScale => _groundOnly ? Math.Clamp(GroundMapSettings.Current.HeightScale, 1, 20) : 1;

	/// <summary>
	/// Maps ▸ 3D (Terrain) ▸ 3D VIEW: how the recorded points become the mesh and topo lines, and how they're drawn.
	/// Every box comes first, at the left, then what it is (v1.4.2).
	/// </summary>
	private Control MeshCard(bool shaping = true)
	{
		void Changed() { _surface = null; _view.InvalidateVisual(); }
		ComboBox Pick<T>(string tip, (string Label, T Value)[] options, T now, Func<GroundMapSettings, T, GroundMapSettings> set)
		{
			ComboBox box = new ComboBox { Width = 150 };
			foreach (var (label, value) in options) box.Items.Add(new ComboBoxItem { Content = label, Tag = value });
			box.SelectedIndex = Math.Max(0, Array.FindIndex(options, o => Equals(o.Value, now)));
			ToolTip.SetTip(box, tip);
			box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
			{
				if ((box.SelectedItem as ComboBoxItem)?.Tag is T v) { GroundMapSettings.Set(set(GroundMapSettings.Current, v)); Changed(); }
			};
			return box;
		}
		// Icon colours: a few that read well on the dark view.
		(string, string)[] swatches = { ("Cyan", "#7FE3FF"), ("Gold", "#FFD666"), ("Blue", "#5AA0FF"), ("Orange", "#FF8A3D"), ("Green", "#5BE37D"), ("Red", "#FF6B6B"), ("Magenta", "#E07BFF"), ("White", "#FFFFFF") };
		GroundMapSettings m = GroundMapSettings.Current;
		Control style = Pick("Shaded: the mesh in one color, lit, with topo lines. Hidden line: the mesh as lines, with the ground behind it hidden. Linework: only the topo lines.",
			new[] { ("Shaded", "shaded"), ("Hidden line", "hidden"), ("Linework", "lines") }, m.ViewStyle, (x, v) => x with { ViewStyle = v });
		Control colour = Pick("The mesh's color - shaded by the light, not by height",
			Viewport.MeshColours.Select(c => (c.Name, c.Id)).ToArray(), m.MeshColour, (x, v) => x with { MeshColour = v });
		Control detail = Pick("How far apart the mesh's points are. Automatic follows how much ground you've recorded.",
			new[] { ("Automatic", 0.0), ("2 m", 2.0), ("5 m", 5.0), ("10 m", 10.0), ("25 m", 25.0), ("50 m", 50.0) }, m.MeshStepM, (x, v) => x with { MeshStepM = v });
		Control fill = Pick("Join the recorded points into one surface across gaps up to this wide. Only between recorded ground - never past its edge.",
			new[] { ("Only at points", 0.0), ("50 m", 50.0), ("150 m", 150.0), ("300 m", 300.0), ("1 km", 1000.0) }, m.FillM, (x, v) => x with { FillM = v });
		Control topo = Pick("Height between topo lines; every tenth is a major line (1 m lines: a major every 10 m). Automatic gives about ten across the height range.",
			new[] { ("1 m", 1.0), ("0.5 m", 0.5), ("2 m", 2.0), ("5 m", 5.0), ("10 m", 10.0), ("Automatic", 0.0) }, m.ContourM, (x, v) => x with { ContourM = v });
		Control tall = Pick("Draw heights taller so gentle ground shows its shape. Only the view - files and exports stay true to scale.",
			new[] { ("× 1 (true)", 1.0), ("× 2", 2.0), ("× 3", 3.0), ("× 5", 5.0), ("× 10", 10.0) }, m.HeightScale, (x, v) => x with { HeightScale = v });
		Control point = Pick("Color of point marks", swatches, m.PointColour, (x, v) => x with { PointColour = v });
		Control peak = Pick("Color of peak marks (▲)", swatches, m.PeakColour, (x, v) => x with { PeakColour = v });
		Control valley = Pick("Color of valley marks (▼)", swatches, m.ValleyColour, (x, v) => x with { ValleyColour = v });
		CheckBox grid = new CheckBox { Content = "Background Grid", IsChecked = m.ShowGrid };
		grid.IsCheckedChanged += (object? _, RoutedEventArgs _) => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowGrid = grid.IsChecked == true }); Changed(); };
		GroundMapSettings.Changed += () => Dispatcher.UIThread.Post(() => { if (grid.IsChecked != GroundMapSettings.Current.ShowGrid) grid.IsChecked = GroundMapSettings.Current.ShowGrid; });
		CheckBox captures = new CheckBox { Content = "Use the Terrain Captures Shown", IsChecked = m.MeshFromCaptures };
		captures.IsCheckedChanged += (object? _, RoutedEventArgs _) => { GroundMapSettings.Set(GroundMapSettings.Current with { MeshFromCaptures = captures.IsChecked == true }); Changed(); };
		Button build = new Button { Content = "Build 3D mesh" };
		build.Classes.Add("accent");
		ToolTip.SetTip(build, "Build the mesh and topo lines again from every recorded point now");
		build.Click += (object? _, RoutedEventArgs _) => { _rebuilds++; Changed(); };
		// A slider row: name, value text, and the slider; every change rebuilds the mesh (after a short pause).
		DispatcherTimer settle = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
		settle.Tick += (object? _, EventArgs _) => { settle.Stop(); Changed(); };
		Control Slide(string name, string tip, double min, double max, double step, double now, Func<double, string> text, Func<GroundMapSettings, double, GroundMapSettings> set)
		{
			Slider slider = new Slider { Minimum = min, Maximum = max, Value = now, SmallChange = step, LargeChange = step, TickFrequency = step, IsSnapToTickEnabled = true, Width = 200 };
			TextBlock value = new TextBlock { Text = text(now), Width = 70, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 };
			ToolTip.SetTip(slider, tip);
			slider.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
			{
				if (e.Property != RangeBase.ValueProperty) return;
				value.Text = text(slider.Value);
				GroundMapSettings.Set(set(GroundMapSettings.Current, slider.Value));
				settle.Stop(); settle.Start();
			};
			return new StackPanel { Spacing = 0, Children = { new TextBlock { Text = name, FontSize = 12 }, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { slider, value } } } };
		}
		static Control Line(Control box, string label)
		{
			box.HorizontalAlignment = HorizontalAlignment.Left;
			return new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { box, new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 } } };
		}
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel { Spacing = 6, Children =
		{
			new TextBlock { Text = "3D VIEW", Classes = { "section" } },
			Note("Your recorded points - the ground map, terrain captures and marks - are turned into a 3D mesh with topo lines. The points themselves are never drawn; they stay in your files to rebuild it."),
			Fold.Section("view.draw", "Draw", true, true, Line(style, "View"), Line(colour, "Mesh Color"), Line(tall, "Height"), grid),
			shaping ? Fold.Section("view.mesh", "Mesh", true, true, captures, Line(detail, "Mesh Detail"), Line(fill, "Fill Between Points"), Line(topo, "Topo Lines Every"),
				Note("Shaping the fill (v1.5.4). Your points and feature lines never move; these only change the ground filled in between. Group marks into ridges, valleys and draws (Features, on the right) to connect like points."),
				Slide("Follow Feature Lines", "How closely the mesh follows ridges, valleys, draws, spurs and cliffs: Loose ↔ Tight", 0, 1, 0.05, m.MeshFollow, v => $"{v * 100:0}%", (x, v) => x with { MeshFollow = v }),
				Slide("Sharp ↔ Smooth", "How far each point's height reaches: Smooth spreads it wide and gentle, Sharp keeps it close (crisper ridges and peaks)", 1, 4, 0.25, m.MeshPower, v => v <= 1.5 ? "Smooth" : v >= 3.25 ? "Sharp" : $"{v:0.##}", (x, v) => x with { MeshPower = v }),
				Slide("Fill Toward Edges", "How much measured ground a gap needs around it: Careful fills only gaps surrounded on all sides; Bold fills out toward the edges too", 2, 4, 1, 6 - m.MeshSides, v => (6 - (int)Math.Round(v)) switch { 4 => "Careful", 3 => "Normal", _ => "Bold" }, (x, v) => x with { MeshSides = 6 - (int)Math.Round(v) }),
				Slide("Smoothing", "Extra passes that soften bumps in the filled ground", 0, 5, 1, m.MeshSmooth, v => v < 0.5 ? "Off" : $"{v:0} ×", (x, v) => x with { MeshSmooth = (int)Math.Round(v) }),
				build, _meshStatus)
				: Note(Plugins.OffNote(Plugins.Surveyor, "Mesh detail and shaping")),
			Fold.Section("view.marks", "Mark Colors", false, true, Line(point, "Points ●"), Line(peak, "Peaks ▲"), Line(valley, "Valleys ▼"))
		} };
		return Fold.Card("view.card", card);
	}

	/// <summary>
	/// The ground as the viewer shows it: the ground map (plus a capture in progress) as a mesh and topo lines, built
	/// in the view's frame and kept until the ground or the frame changes. The points themselves are never drawn.
	/// </summary>
	/// <summary>v1.5.4: the line features (ridges, valleys, draws, spurs, cliffs) on a body that guide the mesh, as runs of points.</summary>
	internal static List<IReadOnlyList<Vec3>> FeatureLines(string body) => TerrainFeatures.On(body)
		.Where(t => t.GuidesMesh && TerrainFeatureKinds.GuidesMesh(t.Kind))
		.Select(t => (IReadOnlyList<Vec3>)TerrainFeatures.MarksOf(t).Select(k => new Vec3(k.X, k.Y, k.Z)).ToList())
		.Where(l => l.Count >= 2).ToList();

	private static string FeatureKey(string body) => string.Join(";", FeatureLines(body).Select(l => string.Join(",", l.Select(v => $"{v.X:0.####}/{v.Y:0.####}/{v.Z:0.####}"))));

	internal GroundSurface? Surface((Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f)
	{
		GroundMapSettings m = GroundMapSettings.Current;
		if (!ShowsGround || ViewBody() is not string body) return null;
		GroundGrid grid = _shell.Ground.Grid(body);
		TerrainLayer? rec = _terrain.Recording;
		// The mesh is built from the recorded points: the ground map, the capture in progress, and (when chosen) the saved
		// captures shown in 3D. Filling between points turns a few driven or flown lines into one surface.
		IReadOnlyList<TerrainLayer> shown = m.MeshFromCaptures ? TerrainShown().Where(l => l != rec).ToList() : Array.Empty<TerrainLayer>();
		string key = $"{body}|{m.ShowIn3D}|{grid.Count}|{grid.Ignored}|{grid.Replaced}|{_shell.Ground.AddedThisSession}|{rec?.Samples.Count ?? 0}|{string.Join(",", shown.Select(l => l.Id + ":" + l.Samples.Count))}|{m.MeshStepM}|{m.FillM}|{m.ContourM}|{m.MeshFollow}|{m.MeshPower}|{m.MeshSides}|{m.MeshSmooth}|{FeatureKey(body)}|{_rebuilds}|{f.Origin.X:0.###},{f.Origin.Y:0.###},{f.Origin.Z:0.###}";
		if (_surface is { } cached && cached.Key == key) return cached.Surface;
		IEnumerable<Vec3> pts = m.ShowIn3D ? grid.Cells.Values.Select(c => c.Mean) : Enumerable.Empty<Vec3>();
		if (rec != null && string.Equals(rec.Container, body, StringComparison.OrdinalIgnoreCase)) pts = pts.Concat(rec.Samples.Select(t => new Vec3(t[0], t[1], t[2])));
		foreach (TerrainLayer l in shown) pts = pts.Concat(l.Samples.Select(t => new Vec3(t[0], t[1], t[2])));
		GroundSurface? surface = GroundSurface.Build(pts, f.Origin, f.East, f.North, f.Up, 15000, m.MeshStepM > 0 ? Math.Min(m.MeshStepM, grid.CellM) : grid.CellM,
			stepM: m.MeshStepM, fillM: m.FillM, contourM: m.ContourM, lines: FeatureLines(body), shaping: m.Shaping);
		_surface = (key, surface);
		string note = surface == null ? "No mesh yet: record some ground (drive with Map the ground as I drive on, or capture terrain) on this body."
			: $"Mesh: {surface.Columns} × {surface.Rows} nodes every {surface.StepM:0.#} m from {surface.Points:N0} points · {surface.Highest - surface.Lowest:0} m from lowest to highest · topo every {surface.Interval:0.#} m";
		if (_meshStatus.Text != note) Dispatcher.UIThread.Post(() => _meshStatus.Text = note);
		return surface;
	}

	/// <summary>Where to centre a view of the ground map alone: you, when you're on that body, else its first cell.</summary>
	internal Vec3? GroundAnchor()
	{
		if (!GroundMapSettings.Current.ShowIn3D || ViewBody() is not string body) return null;
		var g = _shell.Ground.Grid(body);
		if (g.Count == 0) return null;
		if (string.Equals(_shell.Nav.HereContainer, body, StringComparison.OrdinalIgnoreCase) && _shell.Nav.HereLocal is Vec3 here) return here;
		return g.Cells.Values.First().Mean;
	}

	/// <summary>v1.5.4: the Flight Course view can hide the ground (mesh, ground map, captures) and the marks, to show only the course.</summary>
	internal bool ShowsGround => _groundOnly || GroundMapSettings.Current.CourseGround;
	internal bool ShowsMarks => _groundOnly || GroundMapSettings.Current.CourseMarks;

	/// <summary>Terrain shown in the 3D view: saved layers on the view's body (not hidden), and the capture in progress.</summary>
	internal IReadOnlyList<TerrainLayer> TerrainShown()
	{
		if (!ShowsGround || ViewBody() is not string body) return Array.Empty<TerrainLayer>();
		_terrainFiles ??= TerrainStore.All();
		var list = _terrainFiles.Select(t => t.Layer).Where(l => !TerrainStore.Hidden.Contains(l.Id) && string.Equals(l.Container, body, StringComparison.OrdinalIgnoreCase)).ToList();
		if (_terrain.Recording is { } rec && string.Equals(rec.Container, body, StringComparison.OrdinalIgnoreCase)) list.Add(rec);
		return list;
	}

	/// <summary>CI preview: turn to the newest library file.</summary>
	public void PreviewLibrary() { if (TerrainLibrary.All.Count > 0) _library?.View(TerrainLibrary.All[0]); }

	/// <summary>CI preview: open a course and check a run against it.</summary>
	public void PreviewOpen(string path, GhostRun run, string selectGate)
	{
		Open(path);
		_run = run;
		Selected = selectGate;
		Recheck();
		DrawSide();
	}
	internal GhostRun? Run => _run;
	internal FlightProgress? Check => _check;

	internal void Say(string text, bool bad = false)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Muted;
	}

	private void FillPicker()
	{
		_filling = true;
		try
		{
			_pick.Items.Clear();
			foreach (var (path, c) in FlightCourseStore.All())
				_pick.Items.Add(new ComboBoxItem { Content = c.Name + "  ·  " + c.Gates.Count + " gates", Tag = path });
			_pick.SelectedItem = _pick.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == _path);
		}
		finally { _filling = false; }
	}

	private void Open(string path)
	{
		_course = FlightCourseStore.Load(path);
		_path = _course == null ? null : path;
		Selected = null;
		_run = null;
		_check = null;
		if (_course == null) Say("That file isn't a flight course.", bad: true);
		FillPicker();
		DrawSide();
		_view.ResetCamera();
	}

	private void SaveCopy()
	{
		if (_course == null) { Say("Open a course first.", bad: true); return; }
		FlightCourse? c = System.Text.Json.JsonSerializer.Deserialize<FlightCourse>(FlightCourseStore.Serialise(_course), new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
		if (c == null) return;
		c.Name = UniqueName(_course.Name + " (copy)");
		var (path, problem) = FlightCourseStore.Save(c);
		if (path == null) { Say("Couldn't save the copy: " + problem, bad: true); return; }
		Open(path);
		Say($"Saved a copy: '{c.Name}'. You're editing the copy now.");
	}

	private async System.Threading.Tasks.Task ExportAsync()
	{
		if (_course == null || TopLevel.GetTopLevel(this) is not { } top) { Say("Open a course first.", bad: true); return; }
		Save(redrawSide: false);
		try
		{
			IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Export a flight course",
				SuggestedFileName = System.IO.Path.GetFileName(FlightCourseStore.PathFor(_course.Name)),
				DefaultExtension = ".json"
			});
			if (file == null) return;
			await using System.IO.Stream stream = await file.OpenWriteAsync();
			stream.SetLength(0L);
			await stream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(FlightCourseStore.Serialise(_course)));
			Say($"'{_course.Name}' exported as {file.Name}.");
		}
		catch (Exception ex) { Say("Could not export: " + ex.Message, bad: true); }
	}

	private async System.Threading.Tasks.Task ImportAsync()
	{
		if (TopLevel.GetTopLevel(this) is not { } top) return;
		try
		{
			var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Import a flight course",
				AllowMultiple = false,
				FileTypeFilter = new[] { new FilePickerFileType("Flight course") { Patterns = new[] { "*.flight.json", "*.json" } } }
			});
			if (files.Count == 0) return;
			await using System.IO.Stream stream = await files[0].OpenReadAsync();
			using var reader = new System.IO.StreamReader(stream);
			string json = await reader.ReadToEndAsync();
			FlightCourse? c = System.Text.Json.JsonSerializer.Deserialize<FlightCourse>(json, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
			if (c == null || c.Gates.Count == 0) { Say("That file isn't a flight course.", bad: true); return; }
			if (FlightCourseStore.All().Any(x => string.Equals(x.Course.Name, c.Name, StringComparison.OrdinalIgnoreCase))) c.Name = UniqueName(c.Name);
			var (path, problem) = FlightCourseStore.Save(c);
			if (path == null) { Say("Couldn't save it: " + problem, bad: true); return; }
			Open(path);
			Say($"Imported '{c.Name}' - {c.Gates.Count} gates.");
		}
		catch (Exception ex) when (ex is System.Text.Json.JsonException or System.IO.IOException or UnauthorizedAccessException or NotSupportedException) { Say("Could not import: " + ex.Message, bad: true); }
	}

	/// <summary>Saves now (every edit does).</summary>
	private void Save(bool redrawSide = true)
	{
		if (_course == null) return;
		var (path, problem) = FlightCourseStore.Save(_course, _path);
		if (path == null) { Say("Couldn't save: " + problem, bad: true); return; }
		bool renamed = path != _path;
		_path = path;
		if (renamed) FillPicker();
		Recheck();
		string? issue = _course.Problem();
		Say(issue == null ? "Saved." : "Saved. Still to sort: " + issue, bad: issue != null);
		if (redrawSide) DrawSide();
		_view.InvalidateVisual();
	}

	private void NewBlank()
	{
		var here = _shell.Nav.HereLocal;
		_course = new FlightCourse { Name = UniqueName("Flight course"), Container = _shell.Nav.HereContainer ?? "" };
		_path = null;
		Save();
		Say(here == null ? "New course. Add gates where you are in the game (Add a gate here), or start from a route." : "New course on " + _shell.BodyNameOf(_course.Container) + ".");
	}

	private static string UniqueName(string stem)
	{
		var used = FlightCourseStore.All().Select(c => c.Course.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
		if (!used.Contains(stem)) return stem;
		for (int i = 2; ; i++) if (!used.Contains(stem + " " + i)) return stem + " " + i;
	}

	private void NewFromRoute()
	{
		var routes = _shell.Routes.All.Where(r => r.Points.Count >= 2).ToList();
		if (routes.Count == 0) { Say("No route with two or more points yet.", bad: true); return; }
		ContextMenu menu = new ContextMenu();
		foreach (RouteLayer r in routes)
		{
			MenuItem item = new MenuItem { Header = r.Name + "  ·  " + r.Points.Count + " points" };
			RouteLayer route = r;
			item.Click += (object? _, RoutedEventArgs _) =>
			{
				var c = new FlightCourse { Name = UniqueName(route.Name + " (flight)"), Container = route.Container };
				foreach (RoutePoint p in route.Points.Where(p => p.Shown))
				{
					string id = c.NewId("g");
					c.Gates.Add(new FlightGate { Id = id, Name = p.Name.Length > 0 ? p.Name : id, X = p.X, Y = p.Y, Z = p.Z });
					if (c.Steps.Count == 0 || c.Steps[^1] != id) c.Steps.Add(id);
				}
				_course = c;
				_path = null;
				Selected = null;
				Save();
				_view.ResetCamera();
			};
			menu.Items.Add(item);
		}
		menu.Open(this);
	}

	// ───────────────────────── the side panel

	private static Border Card(string title, params Control[] items)
	{
		StackPanel s = new StackPanel { Spacing = 6 };
		s.Children.Add(new TextBlock { Text = title, Classes = { "section" } });
		foreach (Control c in items) s.Children.Add(c);
		Border b = RouteBarLook.Panel();
		b.Child = s;
		return b;
	}

	private static TextBlock Note(string text) => new TextBlock { Text = text, Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap };

	private static Button Small(string text, string tip, bool enabled, Action click)
	{
		Button b = new Button { Content = text, Padding = new Thickness(6, 2), IsEnabled = enabled, FontSize = 11 };
		ToolTip.SetTip(b, tip);
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	/// <summary>A number box that saves when you click away or press Enter.</summary>
	private NumericUpDown Number(double value, double min, double max, double step, string format, Action<double> set)
	{
		// A plain box to type in (no up/down arrows); the value is kept within its limits.
		NumericUpDown n = new NumericUpDown { Value = (decimal)Math.Clamp(value, min, max), Minimum = (decimal)min, Maximum = (decimal)max, Increment = (decimal)step, FormatString = format, Width = 72, ShowButtonSpinner = false, AllowSpin = false };
		n.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs e) => { if (e.NewValue is decimal v) { set((double)v); Save(redrawSide: false); } };
		return n;
	}

	/// <summary>A label, its boxes, and - if the last item is a note - the note wrapping in the room left (never cut off).</summary>
	private static Grid Row(string label, params Control[] items)
	{
		Grid r = new Grid { ColumnDefinitions = new ColumnDefinitions("80,Auto,*") };
		r.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 });
		bool noteLast = items.Length > 1 && items[^1] is TextBlock;
		StackPanel boxes = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
		foreach (Control c in noteLast ? items[..^1] : items) boxes.Children.Add(c);
		Grid.SetColumn(boxes, 1);
		r.Children.Add(boxes);
		if (noteLast)
		{
			Control note = items[^1];
			note.VerticalAlignment = VerticalAlignment.Center;
			note.Margin = new Thickness(6, 0, 0, 0);
			Grid.SetColumn(note, 2);
			r.Children.Add(note);
		}
		return r;
	}

	private void DrawSide()
	{
		_side.Children.Clear();
		FlightCourse? c = _course;
		if (c == null)
		{
			_side.Children.Add(Card("No Course", Note("Start from a route (each point becomes a sphere gate), or make an empty course and add gates where you are in the game.")));
			_view.InvalidateVisual();
			return;
		}

		// Course: name, where, grace.
		TextBox name = new TextBox { Text = c.Name, MaxLength = 60 };
		name.LostFocus += (object? _, RoutedEventArgs _) => { string n = (name.Text ?? "").Trim(); if (n.Length > 0 && n != c.Name) { c.Name = n; Save(); } };
		Button delete = new Button { Content = "Delete course" };
		delete.Click += (object? _, RoutedEventArgs _) =>
		{
			if (!Equals(delete.Tag, "sure")) { delete.Tag = "sure"; delete.Content = "Really delete?"; return; }
			if (_path != null) FlightCourseStore.Delete(_path);
			_course = null; _path = null; FillPicker(); DrawSide();
		};
		string where = c.IsLocal ? "On " + (c.Container.Length > 0 ? _shell.BodyNameOf(c.Container) : "(no moon or planet yet)") : "In space (global)";
		_side.Children.Add(Card("Course", name, Note(where), Row("Grace", Number(c.GraceSeconds, 0, 60, 0.5, "0.0", v => c.GraceSeconds = v), Note("s outside a limit before it's logged")), delete));

		// Gates.
		StackPanel gates = new StackPanel { Spacing = 4 };
		foreach (FlightGate g in c.Gates)
		{
			FlightGate gate = g;
			bool sel = g.Id == Selected;
			Button pick = new Button { Content = (g.Shape == GateShapes.Sphere ? "◯ " : "▭ ") + g.Name, FontWeight = sel ? FontWeight.Bold : FontWeight.Normal, Background = Brushes.Transparent, Padding = new Thickness(4, 2) };
			pick.Click += (object? _, RoutedEventArgs _) => { Selected = sel ? null : gate.Id; DrawSide(); };
			Button rm = Small("✕", "Delete this gate (and its steps)", true, () => { c.Gates.Remove(gate); c.Steps.RemoveAll(s => s == gate.Id); if (Selected == gate.Id) Selected = null; FixLaps(c); Save(); });
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
			row.Children.Add(pick);
			Grid.SetColumn(rm, 1);
			row.Children.Add(rm);
			gates.Children.Add(row);
			if (sel) gates.Children.Add(GateEditor(c, gate));
		}
		Button addHere = new Button { Content = "Add a gate where I am" };
		ToolTip.SetTip(addHere, "A sphere gate at your position in the game now");
		addHere.Click += (object? _, RoutedEventArgs _) => AddGateHere(c);
		_side.Children.Add(Card("Gates · " + c.Gates.Count, Note("Spheres count anywhere through them; planes are upright rectangles you fly through. Click one to edit it."), gates, addHere));

		// Steps: the order, a gate may come up again.
		StackPanel steps = new StackPanel { Spacing = 2 };
		for (int i = 0; i < c.Steps.Count; i++)
		{
			int at = i;
			string label = (i + 1) + ". " + (c.Gate(c.Steps[i])?.Name ?? "?") + (i == 0 ? "  (start)" : i == c.Steps.Count - 1 ? "  (finish)" : "");
			if (c.Laps is { } lp && i >= lp.From && i <= lp.To) label += i == lp.From ? "  ⟲ lap starts" : i == lp.To ? "  ⟲ lap ends" : "  ⟲";
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
			row.Children.Add(new TextBlock { Text = label, FontSize = 12, VerticalAlignment = VerticalAlignment.Center });
			StackPanel tools = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, Children =
			{
				Small("▲", "Earlier", at > 0, () => { (c.Steps[at - 1], c.Steps[at]) = (c.Steps[at], c.Steps[at - 1]); Save(); }),
				Small("▼", "Later", at < c.Steps.Count - 1, () => { (c.Steps[at + 1], c.Steps[at]) = (c.Steps[at], c.Steps[at + 1]); Save(); }),
				Small("✕", "Take this step out", true, () => { c.Steps.RemoveAt(at); FixLaps(c); Save(); })
			} };
			Grid.SetColumn(tools, 1);
			row.Children.Add(tools);
			steps.Children.Add(row);
		}
		ComboBox addStep = new ComboBox { PlaceholderText = "+ Add a step (pick a gate)", HorizontalAlignment = HorizontalAlignment.Stretch };
		foreach (FlightGate g in c.Gates) addStep.Items.Add(new ComboBoxItem { Content = g.Name, Tag = g.Id });
		addStep.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if ((addStep.SelectedItem as ComboBoxItem)?.Tag is string id) Dispatcher.UIThread.Post(() => { c.Steps.Add(id); Save(); }); };
		_side.Children.Add(Card("Order · " + c.Steps.Count + " STEPS", Note("The order gates are passed in: the first is the start, the last the finish. A gate can come up more than once (a crossover), but not twice in a row. Only the next gate in the order counts."), steps, addStep));

		// Laps.
		CheckBox lapsOn = new CheckBox { Content = "Laps", IsChecked = c.Laps != null };
		lapsOn.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			c.Laps = lapsOn.IsChecked == true ? new FlightLaps { From = Math.Min(1, Math.Max(0, c.Steps.Count - 1)), To = Math.Max(0, c.Steps.Count - 2), Count = 3 } : null;
			Save();
		};
		Control lapRows = c.Laps is { } laps
			? new StackPanel { Spacing = 4, Children =
				{
					Row("From step", Number(laps.From + 1, 1, Math.Max(1, c.Steps.Count), 1, "0", v => laps.From = (int)v - 1)),
					Row("To step", Number(laps.To + 1, 1, Math.Max(1, c.Steps.Count), 1, "0", v => laps.To = (int)v - 1)),
					Row("Laps", Number(laps.Count, 1, 100, 1, "0", v => laps.Count = (int)v))
				} }
			: new StackPanel();
		_side.Children.Add(Card("Laps", Note("Steps 'from' to 'to' repeat as laps. A lap ends at 'to' and the next starts right after, so a figure-8 is: Start, Cross (enter), [Loop 1, Cross, Loop 2, Cross] x laps, then out to the finish."), lapsOn, lapRows));

		// Height limits.
		StackPanel limits = new StackPanel { Spacing = 6 };
		foreach (HeightLimit l in c.Limits) limits.Children.Add(LimitEditor(c, l));
		ComboBox addLimit = new ComboBox { PlaceholderText = "+ Add a limit at a gate's height", HorizontalAlignment = HorizontalAlignment.Stretch };
		foreach (FlightGate g in c.Gates)
		{
			addLimit.Items.Add(new ComboBoxItem { Content = "Ceiling at " + g.Name, Tag = (LimitKinds.Ceiling, g.Id) });
			addLimit.Items.Add(new ComboBoxItem { Content = "Floor at " + g.Name, Tag = (LimitKinds.Floor, g.Id) });
		}
		addLimit.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((addLimit.SelectedItem as ComboBoxItem)?.Tag is not ValueTuple<string, string> t || c.Gate(t.Item2) is not { } g) return;
			Dispatcher.UIThread.Post(() =>
			{
				c.Limits.Add(new HeightLimit { Id = c.NewId("h"), Name = (t.Item1 == LimitKinds.Ceiling ? "Ceiling" : "Floor") + " at " + g.Name, Kind = t.Item1, X = g.X, Y = g.Y, Z = g.Z, OffsetM = t.Item1 == LimitKinds.Ceiling ? 100 : -50, RadiusM = 1500 });
				Save();
			});
		};
		Button limitHere = new Button { Content = "Add a ceiling where I am" };
		limitHere.Click += (object? _, RoutedEventArgs _) => CeilingHere(c);
		_side.Children.Add(Card("Ceiling and Floor · " + c.Limits.Count,
			Note("A limit is a level disk at a point's height (plus the offset), reaching out its radius. Over the disk, a ceiling can't be flown above and a floor can't be flown below. A breach is logged only when it lasts longer than the grace time."),
			limits, addLimit, limitHere));

		// Check a saved run.
		ComboBox runs = new ComboBox { PlaceholderText = "pick a saved run", HorizontalAlignment = HorizontalAlignment.Stretch };
		foreach (var (_, r) in GhostStore.All()) runs.Items.Add(new ComboBoxItem { Content = r.Name + (r.Driver.Length > 0 ? " · " + r.Driver : ""), Tag = r });
		runs.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((runs.SelectedItem as ComboBoxItem)?.Tag is not GhostRun r) return;
			Dispatcher.UIThread.Post(() => { _run = r; Recheck(); DrawSide(); _view.InvalidateVisual(); });
		};
		_side.Children.Add(Card("Check a Run", Note("Fly the course in Race ▸ Practice and save the run (or import one), then check it here: its path is drawn in the view, with each pass, lap time and breach."), runs, Results()));
		_view.InvalidateVisual();
	}

	private static void FixLaps(FlightCourse c)
	{
		if (c.Laps is { } l && (l.To >= c.Steps.Count || l.From > l.To)) c.Laps = null;
	}

	private Vec3? Here(FlightCourse c)
	{
		if (_shell.Nav.HereLocal is not Vec3 here || string.IsNullOrEmpty(_shell.Nav.HereContainer)) { Say("No position on a moon or planet right now (r_DisplayInfo 3 in the game).", bad: true); return null; }
		if (c.Container.Length > 0 && c.Container != _shell.Nav.HereContainer) { Say("You're on " + _shell.BodyNameOf(_shell.Nav.HereContainer) + "; this course is on " + _shell.BodyNameOf(c.Container) + ".", bad: true); return null; }
		if (c.Container.Length == 0) c.Container = _shell.Nav.HereContainer!;
		return here;
	}

	private void AddGateHere(FlightCourse c)
	{
		if (Here(c) is not { } p) return;
		string id = c.NewId("g");
		c.Gates.Add(new FlightGate { Id = id, Name = "Gate " + (c.Gates.Count + 1).ToString(CultureInfo.InvariantCulture), X = p.X, Y = p.Y, Z = p.Z });
		c.Steps.Add(id);
		Selected = id;
		Save();
	}

	private Control GateEditor(FlightCourse c, FlightGate g)
	{
		TextBox name = new TextBox { Text = g.Name, MaxLength = 40 };
		name.LostFocus += (object? _, RoutedEventArgs _) => { string n = (name.Text ?? "").Trim(); if (n.Length > 0 && n != g.Name) { g.Name = n; Save(); } };
		ComboBox shape = new ComboBox { Width = 140 };
		shape.Items.Add(new ComboBoxItem { Content = "Sphere", Tag = GateShapes.Sphere });
		shape.Items.Add(new ComboBoxItem { Content = "Plane", Tag = GateShapes.Plane });
		shape.SelectedIndex = g.Shape == GateShapes.Plane ? 1 : 0;
		shape.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if ((shape.SelectedItem as ComboBoxItem)?.Tag is string s && s != g.Shape) { g.Shape = s; Dispatcher.UIThread.Post(() => Save()); } };
		StackPanel box = new StackPanel { Spacing = 4, Margin = new Thickness(16, 2, 0, 8), Children = { name, Row("Shape", shape) } };
		if (g.Shape == GateShapes.Sphere)
			box.Children.Add(Row("Radius", Number(g.RadiusM, 5, 5000, 5, "0", v => g.RadiusM = v), Note("m")));
		else
		{
			box.Children.Add(Row("Faces", Number(g.HeadingDeg, 0, 359, 5, "0", v => g.HeadingDeg = v), Note("° (way through)")));
			box.Children.Add(Row("Width", Number(g.WidthM, 10, 5000, 10, "0", v => g.WidthM = v), Note("m")));
			box.Children.Add(Row("Height", Number(g.HeightM, 10, 5000, 10, "0", v => g.HeightM = v), Note("m")));
			CheckBox either = new CheckBox { Content = "Counts from either side", IsChecked = g.EitherWay };
			either.IsCheckedChanged += (object? _, RoutedEventArgs _) => { g.EitherWay = either.IsChecked == true; Save(redrawSide: false); };
			box.Children.Add(either);
		}
		Button move = new Button { Content = "Move it to where I am" };
		move.Click += (object? _, RoutedEventArgs _) => { if (Here(c) is { } p) { g.X = p.X; g.Y = p.Y; g.Z = p.Z; Save(); } };
		box.Children.Add(move);
		return box;
	}

	private Control LimitEditor(FlightCourse c, HeightLimit l)
	{
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		head.Children.Add(new TextBlock { Text = (l.Kind == LimitKinds.Ceiling ? "▔ " : "▁ ") + l.Name, FontWeight = FontWeight.SemiBold, FontSize = 12, VerticalAlignment = VerticalAlignment.Center });
		Button rm = Small("✕", "Delete this limit", true, () => { c.Limits.Remove(l); Save(); });
		Grid.SetColumn(rm, 1);
		head.Children.Add(rm);
		return new StackPanel
		{
			Spacing = 4,
			Children =
			{
				head,
				Row("Offset", Number(l.OffsetM, -5000, 5000, 10, "0", v => l.OffsetM = v), Note("m from the point's height")),
				Row("Reach", Number(l.RadiusM, 50, 50000, 50, "0", v => l.RadiusM = v), Note("m out from it"))
			}
		};
	}

	private void Recheck()
	{
		if (_course == null || _run == null || _run.Samples.Count < 2) { _check = null; return; }
		var p = new FlightProgress(_course);
		DateTime t0 = _run.CreatedUtc == default ? new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) : _run.CreatedUtc;
		foreach (double[] s in _run.Samples) if (s.Length >= 4) p.Feed(new Vec3(s[1], s[2], s[3]), t0.AddMilliseconds(s[0]));
		p.End(t0.AddMilliseconds(_run.Samples[^1][0]));
		_check = p;
	}

	private Control Results()
	{
		if (_run == null) return new StackPanel();
		if (_course != null && _course.IsLocal && _run.Container != _course.Container)
			return Note("That run was on " + _shell.BodyNameOf(_run.Container) + "; this course is on " + _shell.BodyNameOf(_course.Container) + ".");
		if (_check is not { } p) return Note("The run has no path to check.");
		StackPanel s = new StackPanel { Spacing = 2 };
		s.Children.Add(new TextBlock { Text = p.Finished ? "Complete: every gate in order." : $"Not complete: {p.Passes.Count} of {p.Sequence.Count} passes; next was {(_course?.Gate(p.Sequence[p.Next].GateId)?.Name ?? "?")}.", Foreground = p.Finished ? Good : Bad, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
		var laps = p.LapTimes();
		for (int i = 0; i < laps.Count; i++) s.Children.Add(new TextBlock { Text = $"Lap {i + 1}: {RacePanel.Clock(laps[i])}", FontSize = 12 });
		var byLap = p.BreachSecondsByLap();
		foreach (FlightBreach b in p.Breaches)
			s.Children.Add(new TextBlock { Text = $"{(b.Kind == LimitKinds.Ceiling ? "Above" : "Below")} {b.LimitName}: {b.Seconds:0.0} s, up to {b.WorstM:0} m{(b.Lap > 0 ? $" (lap {b.Lap})" : "")}", Foreground = Bad, FontSize = 12, TextWrapping = TextWrapping.Wrap });
		if (p.Breaches.Count > 0)
			s.Children.Add(new TextBlock { Text = "Total outside: " + string.Join(", ", byLap.OrderBy(k => k.Key).Select(k => (k.Key == 0 ? "outside laps" : "lap " + k.Key) + $" {k.Value:0.0} s")), FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
		else s.Children.Add(new TextBlock { Text = "No height breaches.", FontSize = 12, Foreground = Muted });
		return s;
	}

	/// <summary>
	/// The 3D view: the course in metres around its middle (east, north, up), seen by an orbiting camera. Drawn with
	/// plain 2D drawing; spheres as rings, planes as rectangles, limits as see-through disks, the run's path as a line.
	/// </summary>
	private sealed class Viewport : Control
	{
		private readonly FlightCourseView _owner;
		private double _yaw = -30, _pitch = 30, _dist = 4000;
		private Vec3 _target = new Vec3(0, 0, 0);
		private Vec3? _pinned;
		private Point? _press;
		private Point _last;
		private bool _right;
		private bool _moved;

		private static readonly IBrush Sky = new SolidColorBrush(Color.FromRgb(12, 20, 24));
		private static readonly Color Cyan = Color.FromRgb(3, 180, 201);
		private static readonly Color Orange = Color.FromRgb(255, 138, 61);
		private static readonly Typeface Face = new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold);

		public Viewport(FlightCourseView owner)
		{
			_owner = owner;
			ClipToBounds = true;
			Focusable = true;
		}

		/// <summary>The course's middle and its local axes; everything is drawn in metres from there.</summary>
		private (Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up)? Frame()
		{
			FlightCourse? c = _owner.Course;
			Vec3 o;
			if (c != null && c.Gates.Count > 0)
			{
				o = new Vec3(c.Gates.Average(g => g.X), c.Gates.Average(g => g.Y), c.Gates.Average(g => g.Z));
				if (!c.IsLocal) return (o, new Vec3(1, 0, 0), new Vec3(0, 1, 0), new Vec3(0, 0, 1));
			}
			else if (_owner.TerrainShown().SelectMany(l => Thin(l.Samples, 2000)).ToList() is { Count: > 0 } ts)
				o = new Vec3(ts.Average(t => t[0]), ts.Average(t => t[1]), ts.Average(t => t[2]));
			else if (_owner.GroundAnchor() is Vec3 anchor)
				o = anchor;
			else if (_owner.LibraryShown().Select(l => MiddleOf(l.Item, l.Model)).FirstOrDefault(x => x != null) is { } file)
				o = file.At;
			else return null;
			// v1.5.4: keep the middle where it was (new captures, ground cells or gates used to move it and the view
			// jumped), unless the view moved to another place; Reset View and Center On set it again.
			if (_pinned is Vec3 kept && Vec.Length(Vec.Sub(kept, o)) < 100.0) o = kept;
			else _pinned = o;
			Vec3 up = Vec.Normalise(o);
			Vec3 east = Vec.Normalise(new Vec3(-up.Y, up.X, 0));
			if (Vec.Length(east) < 1e-9) east = new Vec3(1, 0, 0);
			Vec3 north = new Vec3(up.Y * east.Z - up.Z * east.Y, up.Z * east.X - up.X * east.Z, up.X * east.Y - up.Y * east.X);
			return (o, east, north, up);
		}

		private static Vec3 Local((Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f, Vec3 km)
		{
			Vec3 d = Vec.Scale(Vec.Sub(km, f.Origin), 1000);
			return new Vec3(Vec.Dot(d, f.East), Vec.Dot(d, f.North), Vec.Dot(d, f.Up));
		}

		public void ResetCamera()
		{
			_yaw = -30; _pitch = 30; _target = new Vec3(0, 0, 0);
			_pinned = null;
			if (Frame() is { } f)
			{
				var gatePts = (_owner.Course?.Gates ?? new List<FlightGate>()).Select(g => Local(f, g.At));
				var terrainPts = _owner.TerrainShown().SelectMany(l => Thin(l.Samples, 1000)).Select(t => Local(f, new Vec3(t[0], t[1], t[2])));
				double span = gatePts.Concat(terrainPts).Select(p => Math.Max(Math.Abs(p.X), Math.Abs(p.Y))).DefaultIfEmpty(500).Max();
				_dist = Math.Clamp(span * 3, 400, 200000);
			}
			InvalidateVisual();
		}

		/// <summary>Turns the view to look at a point (km on the body), close enough to see it, keeping the angle.</summary>
		public void CentreOn(Vec3 km)
		{
			_pinned = km;
			if (Frame() is { } f)
			{
				_target = Local(f, km);
				_dist = Math.Clamp(Math.Min(_dist, 1500), 150, 200000);
			}
			InvalidateVisual();
		}

		/// <summary>Turns the view to something this big, far enough back to see all of it.</summary>
		public void CentreOnSize(Vec3 km, double sizeM)
		{
			_dist = Math.Clamp(sizeM * 1.3, 20, 200000);
			_pinned = km;
			if (Frame() is { } f) _target = Local(f, km);
			InvalidateVisual();
		}

		private readonly Dictionary<string, (TerrainLibraryItem Item, Vec3 Origin, Vec3[] V, Vec3[] P, (Vec3, Vec3)[] L)> _placed = new();

		/// <summary>The library's files: meshes lit in one colour (or as lines), points as dots, lines as lines.</summary>
		private void DrawLibrary(DrawingContext ctx, (Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f)
		{
			var shown = _owner.LibraryShown();
			foreach (string gone in _placed.Keys.Where(k => shown.All(s => s.Item.Id != k)).ToList()) _placed.Remove(gone);
			if (shown.Count == 0) return;
			IBrush[] shades = MeshBrushes.TryGetValue(_owner.MeshColour, out IBrush[]? found) ? found : MeshBrushes["green"];
			Vec3 light = Vec.Normalise(new Vec3(-0.5, 0.6, 0.8));
			string style = _owner.ViewStyle;
			IPen[] edges = shades.Select(b => (IPen)new Pen(b, 0.6)).ToArray();
			var faces = new List<(Point A, Point B, Point C, double Depth, int L)>();
			foreach (var (item, m) in shown)
			{
				if (!_placed.TryGetValue(item.Id, out var at) || at.Item != item || at.Origin != f.Origin)
				{
					GroundFrame on = item.Frame;
					Vec3 To(Vec3 p) => Local(f, item.OnBody(p, on));
					_placed[item.Id] = at = (item, f.Origin, m.Vertices.Select(To).ToArray(), m.Points.Select(To).ToArray(), m.Lines.Select(l => (To(l.A), To(l.B))).ToArray());
				}
				var seen = new (Point P, double Depth)?[at.V.Length];
				for (int i = 0; i < seen.Length; i++) seen[i] = Screen(Ex(at.V[i]));
				foreach (var (a, b, c) in m.Faces)
				{
					if (seen[a] is not { } pa || seen[b] is not { } pb || seen[c] is not { } pc) continue;
					Vec3 u = Vec.Sub(Ex(at.V[b]), Ex(at.V[a])), v = Vec.Sub(Ex(at.V[c]), Ex(at.V[a]));
					Vec3 n = Vec.Normalise(new Vec3(u.Y * v.Z - u.Z * v.Y, u.Z * v.X - u.X * v.Z, u.X * v.Y - u.Y * v.X));
					if (n.Z < 0) n = Vec.Scale(n, -1);
					faces.Add((pa.P, pb.P, pc.P, (pa.Depth + pb.Depth + pc.Depth) / 3, (int)Math.Round(Math.Clamp(Vec.Dot(n, light), 0, 1) * 7)));
				}
			}
			foreach (var t in faces.OrderByDescending(x => x.Depth))
			{
				var geo = new StreamGeometry();
				using (var g = geo.Open())
				{
					g.BeginFigure(t.A, true);
					g.LineTo(t.B);
					g.LineTo(t.C);
					g.EndFigure(true);
				}
				// Shaded faces get an edge of their own colour, so no gaps show between them.
				if (style == "shaded") ctx.DrawGeometry(shades[t.L], edges[t.L], geo);
				else ctx.DrawGeometry(style == "hidden" ? Sky : null, HiddenEdge, geo);
			}
			foreach (var (item, _) in shown)
			{
				var at = _placed[item.Id];
				foreach (var (a, b) in at.L) Seg(ctx, LightMinor, Ex(a), Ex(b));
				foreach (Vec3 p in at.P)
					if (Screen(Ex(p)) is { } s) ctx.FillRectangle(LibraryDot, new Rect(s.P.X - 1.25, s.P.Y - 1.25, 2.5, 2.5));
				if (GroundMapSettings.Current.ShowNames && at.V.Concat(at.P).Concat(at.L.Select(l => l.Item1)).Select(Ex).Select(Screen).FirstOrDefault(x => x != null) is { } start)
					Text(ctx, item.Name, start.P.X + 6, start.P.Y + 4, 10.5, new SolidColorBrush(Color.FromArgb(210, 190, 230, 190)));
			}
		}

		private static readonly IBrush LibraryDot = new SolidColorBrush(Color.FromRgb(127, 227, 255));

		/// <summary>World metres → screen, or null when behind the camera. Also the depth (for sizes).</summary>
		private (Point P, double Depth)? Screen(Vec3 w)
		{
			double y = _yaw * Math.PI / 180, p = _pitch * Math.PI / 180;
			Vec3 forward = new Vec3(Math.Cos(p) * Math.Sin(y), Math.Cos(p) * Math.Cos(y), -Math.Sin(p));
			Vec3 cam = Vec.Sub(_target, Vec.Scale(forward, _dist));
			Vec3 right = Vec.Normalise(new Vec3(forward.Y, -forward.X, 0));
			Vec3 up = new Vec3(right.Y * forward.Z - right.Z * forward.Y, right.Z * forward.X - right.X * forward.Z, right.X * forward.Y - right.Y * forward.X);
			Vec3 d = Vec.Sub(w, cam);
			double z = Vec.Dot(d, forward);
			if (z < 1) return null;
			double f = Math.Min(Bounds.Width, Bounds.Height) * 0.9;
			return (new Point(Bounds.Width / 2 + Vec.Dot(d, right) / z * f, Bounds.Height / 2 - Vec.Dot(d, up) / z * f), z);
		}

		private double PixelsPerMetre(double depth) => Math.Min(Bounds.Width, Bounds.Height) * 0.9 / depth;

		public override void Render(DrawingContext ctx)
		{
			double w = Bounds.Width, h = Bounds.Height;
			ctx.FillRectangle(Sky, new Rect(0, 0, w, h));
			FlightCourse? c = _owner.Course;
			if (c != null && c.Gates.Count == 0) c = null;
			if (Frame() is not { } f)
			{
				Text(ctx, _owner._groundOnly ? "No terrain yet. Record some, or import a 3D file (Library, on the right)." : "No gates or terrain yet. Pick or make a course on the right, or record some terrain.", 16, h / 2 - 8, 13, Brushes.White);
				return;
			}
			var gates = c?.Gates.ToDictionary(g => g.Id, g => Local(f, g.At)) ?? new Dictionary<string, Vec3>();
			IReadOnlyList<TerrainLayer> terrain = _owner.TerrainShown();
			var everything = gates.Values.Concat(terrain.SelectMany(l => Thin(l.Samples, 1000)).Select(t => Local(f, new Vec3(t[0], t[1], t[2])))).ToList();
			var ground = _owner.GroundShown(f.Origin, 15).Select(cell => Local(f, cell.Mean)).ToList();
			if (everything.Count == 0) everything = ground.Where(p => Math.Abs(p.X) < 3000 && Math.Abs(p.Y) < 3000).DefaultIfEmpty(new Vec3(0, 0, 0)).ToList();
			double floorZ = everything.Min(p => p.Z) - 50;
			double span = everything.Select(p => Math.Max(Math.Abs(p.X), Math.Abs(p.Y))).DefaultIfEmpty(500).Max() * 1.4 + 200;

			// Ground grid under the course (Maps ▸ 3D (Terrain) can switch it off).
			double step = Nice(span / 5);
			IPen grid = new Pen(new SolidColorBrush(Color.FromArgb(45, 200, 220, 230)), 1);
			if (_owner.ShowGrid)
				for (double v = -Math.Ceiling(span / step) * step; v <= span; v += step)
				{
					Seg(ctx, grid, new Vec3(v, -span, floorZ), new Vec3(v, span, floorZ));
					Seg(ctx, grid, new Vec3(-span, v, floorZ), new Vec3(span, v, floorZ));
				}
			if (Screen(new Vec3(0, span, floorZ)) is { } nPt) Text(ctx, "N", nPt.P.X, nPt.P.Y - 16, 13, new SolidColorBrush(Color.FromRgb(255, 107, 107)));

			GroundSurface? surface = _owner.Surface(f);
			if (surface == null) _exBase = 0;
			DrawLibrary(ctx, f);
			DrawSurface(ctx, surface);
			DrawTerrain(ctx, f, terrain);
			DrawFeatures(ctx, f);
			DrawMarks(ctx, f);

			if (c != null)
			{
			// Height limits: level disks, ceilings red, floors blue.
			foreach (HeightLimit l in c.Limits)
			{
				Vec3 at = Local(f, l.At);
				double z = at.Z + l.OffsetM;
				var ring = Enumerable.Range(0, 48).Select(i => { double a = i * Math.PI * 2 / 48; return Screen(new Vec3(at.X + Math.Cos(a) * l.RadiusM, at.Y + Math.Sin(a) * l.RadiusM, z)); }).ToList();
				if (ring.Any(r => r == null)) continue;
				Color col = l.Kind == LimitKinds.Ceiling ? Color.FromRgb(255, 77, 77) : Color.FromRgb(77, 139, 255);
				var geo = new StreamGeometry();
				using (var g = geo.Open())
				{
					g.BeginFigure(ring[0]!.Value.P, true);
					foreach (var r in ring.Skip(1)) g.LineTo(r!.Value.P);
					g.EndFigure(true);
				}
				ctx.DrawGeometry(new SolidColorBrush(Color.FromArgb(40, col.R, col.G, col.B)), new Pen(new SolidColorBrush(Color.FromArgb(160, col.R, col.G, col.B)), 1.5), geo);
				if (ring[0] is { } lp) Text(ctx, l.Name + (l.OffsetM != 0 ? $" ({l.OffsetM:+0;-0} m)" : ""), lp.P.X + 4, lp.P.Y - 14, 11, new SolidColorBrush(col));
			}

			// The order: a line from step to step, laps in orange.
			for (int i = 1; i < c.Steps.Count; i++)
			{
				if (!gates.TryGetValue(c.Steps[i - 1], out var a) || !gates.TryGetValue(c.Steps[i], out var b)) continue;
				bool lap = c.Laps is { } lp && i > lp.From && i <= lp.To;
				Seg(ctx, new Pen(new SolidColorBrush(lap ? Orange : Color.FromArgb(200, 230, 228, 222)), lap ? 2.5 : 2, new DashStyle(new double[] { 4, 3 }, 0)), a, b);
			}
			if (c.Laps is { } lb && lb.To + 1 <= c.Steps.Count && gates.TryGetValue(c.Steps[lb.To], out var le) && gates.TryGetValue(c.Steps[lb.From], out var ls))
				Seg(ctx, new Pen(new SolidColorBrush(Orange), 1.5, new DashStyle(new double[] { 1, 4 }, 0)), le, ls);

			// The saved run being checked.
			if (_owner.Run is { } run && (!c.IsLocal || run.Container == c.Container))
			{
				IPen pen = new Pen(new SolidColorBrush(Color.FromRgb(91, 227, 125)), 2);
				Point? prev = null;
				for (int i = 0; i < run.Samples.Count; i += Math.Max(1, run.Samples.Count / 1500))
				{
					double[] s = run.Samples[i];
					if (s.Length < 4) continue;
					var sp = Screen(Local(f, new Vec3(s[1], s[2], s[3])));
					if (sp is { } q && prev is { } pp) ctx.DrawLine(pen, pp, q.P);
					prev = sp?.P;
				}
			}

			// Gates, far ones first; a drop line to the grid shows their height.
			foreach (FlightGate g in c.Gates.OrderByDescending(g => Screen(gates[g.Id])?.Depth ?? 0))
			{
				Vec3 p = gates[g.Id];
				bool sel = g.Id == _owner.Selected;
				Color col = sel ? Orange : Cyan;
				Seg(ctx, new Pen(new SolidColorBrush(Color.FromArgb(70, 200, 220, 230)), 1), p, new Vec3(p.X, p.Y, floorZ));
				if (Screen(p) is not { } sp) continue;
				if (g.Shape == GateShapes.Sphere)
				{
					double r = g.RadiusM * PixelsPerMetre(sp.Depth);
					ctx.DrawEllipse(new SolidColorBrush(Color.FromArgb(35, col.R, col.G, col.B)), new Pen(new SolidColorBrush(col), sel ? 2.5 : 1.8), sp.P, Math.Max(r, 3), Math.Max(r, 3));
					Ring(ctx, p, g.RadiusM, new Pen(new SolidColorBrush(Color.FromArgb(150, col.R, col.G, col.B)), 1));
				}
				else
				{
					double hd = g.HeadingDeg * Math.PI / 180;
					Vec3 across = new Vec3(Math.Cos(hd), -Math.Sin(hd), 0);
					Vec3 Corner(double a, double u) => new Vec3(p.X + across.X * a, p.Y + across.Y * a, p.Z + u);
					var pts = new[] { Corner(-g.WidthM / 2, -g.HeightM / 2), Corner(g.WidthM / 2, -g.HeightM / 2), Corner(g.WidthM / 2, g.HeightM / 2), Corner(-g.WidthM / 2, g.HeightM / 2) }.Select(Screen).ToList();
					if (pts.All(q => q != null))
					{
						var geo = new StreamGeometry();
						using (var gc = geo.Open())
						{
							gc.BeginFigure(pts[0]!.Value.P, true);
							foreach (var q in pts.Skip(1)) gc.LineTo(q!.Value.P);
							gc.EndFigure(true);
						}
						ctx.DrawGeometry(new SolidColorBrush(Color.FromArgb(45, col.R, col.G, col.B)), new Pen(new SolidColorBrush(col), sel ? 2.5 : 1.8), geo);
					}
					// The way through.
					Vec3 through = new Vec3(Math.Sin(hd), Math.Cos(hd), 0);
					Seg(ctx, new Pen(new SolidColorBrush(col), 1.5), p, Vec.Add(p, Vec.Scale(through, Math.Max(g.WidthM, 60) * 0.6)));
				}
				int[] at = c.Steps.Select((s, i) => (s, i)).Where(x => x.s == g.Id).Select(x => x.i + 1).ToArray();
				if (GroundMapSettings.Current.ShowNames) Text(ctx, g.Name + (at.Length > 0 ? "  #" + string.Join(",", at) : ""), sp.P.X + 8, sp.P.Y - 8, 11, Brushes.White);
			}

			}

			// You, live.
			if (_owner._shell.Nav.HereLocal is Vec3 here && (c == null ? string.Equals(_owner._shell.Nav.HereContainer, _owner.ViewBody(), StringComparison.OrdinalIgnoreCase) : !c.IsLocal || _owner._shell.Nav.HereContainer == c.Container) && Screen(Local(f, here)) is { } me)
				ctx.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 2), me.P, 6, 6);

			Text(ctx, (_owner.ShowGrid ? $"{RouteFormat.ShortDistance(step / 1000)} grid · " : "") + $"{_dist / 1000:0.0} km away" + (surface is { } su ? $" · ground mesh {su.StepM:0.#} m · topo every {su.Interval:0.#} m, major every {su.Interval * 10:0.#} m" : ""), 12, h - 22, 11, new SolidColorBrush(Color.FromArgb(200, 230, 228, 222)));
		}



		/// <summary>The mesh colours to choose from (Maps ▸ 3D (Terrain) ▸ Mesh colour).</summary>
		internal static readonly (string Id, string Name, Color Colour)[] MeshColours =
		{
			("white", "White", Color.FromRgb(236, 236, 230)),
			("grey", "Grey", Color.FromRgb(150, 156, 162)),
			("green", "Green", Color.FromRgb(104, 150, 92)),
			("tan", "Tan", Color.FromRgb(206, 182, 136)),
			("brown", "Brown", Color.FromRgb(136, 100, 70))
		};

		private static readonly Dictionary<string, IBrush[]> MeshBrushes = MeshColours.ToDictionary(m => m.Id, m =>
			Enumerable.Range(0, 8).Select(l =>
			{
				// One colour, lit from the north-west: brighter facing the light, darker facing away - not by height.
				double shade = 0.42 + 0.58 * l / 7.0;
				return (IBrush)new SolidColorBrush(Color.FromArgb(240, (byte)(m.Colour.R * shade), (byte)(m.Colour.G * shade), (byte)(m.Colour.B * shade)));
			}).ToArray());

		private static readonly IPen LightMinor = new Pen(new SolidColorBrush(Color.FromArgb(150, 127, 227, 255)), 0.8);
		private static readonly IPen LightMajor = new Pen(new SolidColorBrush(Color.FromArgb(235, 127, 227, 255)), 1.7);
		private static readonly IPen HiddenEdge = new Pen(new SolidColorBrush(Color.FromArgb(120, 200, 215, 225)), 0.6);

		private static readonly IPen TopoMinor = new Pen(new SolidColorBrush(Color.FromArgb(170, 25, 30, 18)), 0.9);
		private static readonly IPen TopoMajor = new Pen(new SolidColorBrush(Color.FromArgb(235, 20, 22, 12)), 1.8);

		private double _exBase;

		/// <summary>A ground height drawn taller (Maps ▸ 3D (Terrain) ▸ Height), from the mesh's lowest point up.</summary>
		private Vec3 Ex(Vec3 p)
		{
			double k = _owner.HeightScale;
			return k == 1 ? p : new Vec3(p.X, p.Y, _exBase + (p.Z - _exBase) * k);
		}

		/// <summary>
		/// The ground, drawn the chosen way: Shaded (a mesh in one colour, lit, with topo lines), Hidden line (the mesh as
		/// lines, with the ground behind hidden) or Linework (topo lines only). Far quads first.
		/// </summary>
		private void DrawSurface(DrawingContext ctx, GroundSurface? s)
		{
			if (s == null) return;
			_exBase = s.Lowest;
			string style = _owner.ViewStyle;
			bool lightLines = style != "shaded" || _owner.MeshColour is "brown" or "grey";
			IPen minor = lightLines ? LightMinor : TopoMinor, major = lightLines ? LightMajor : TopoMajor;
			if (style == "lines")
			{
				foreach (GroundSurface.Contour line in s.Contours)
					Seg(ctx, line.Major ? major : minor, Ex(new Vec3(line.E1, line.N1, line.Level)), Ex(new Vec3(line.E2, line.N2, line.Level)));
				return;
			}
			IBrush[] shades = MeshBrushes.TryGetValue(_owner.MeshColour, out IBrush[]? found) ? found : MeshBrushes["green"];
			Vec3 light = Vec.Normalise(new Vec3(-0.5, 0.6, 0.8));
			var quads = new List<(Point A, Point B, Point C, Point D, double Depth, int H, int L)>(s.Columns * s.Rows);
			for (int c = 0; c + 1 < s.Columns; c++)
				for (int r = 0; r + 1 < s.Rows; r++)
				{
					double h00 = s.Height[c, r], h10 = s.Height[c + 1, r], h11 = s.Height[c + 1, r + 1], h01 = s.Height[c, r + 1];
					if (double.IsNaN(h00) || double.IsNaN(h10) || double.IsNaN(h11) || double.IsNaN(h01)) continue;
					Vec3 p00 = Ex(new Vec3(s.EastOf(c), s.NorthOf(r), h00)), p10 = Ex(new Vec3(s.EastOf(c + 1), s.NorthOf(r), h10));
					Vec3 p11 = Ex(new Vec3(s.EastOf(c + 1), s.NorthOf(r + 1), h11)), p01 = Ex(new Vec3(s.EastOf(c), s.NorthOf(r + 1), h01));
					if (Screen(p00) is not { } a || Screen(p10) is not { } b || Screen(p11) is not { } cc || Screen(p01) is not { } d) continue;
					Vec3 u = Vec.Sub(p11, p00), v = Vec.Sub(p01, p10);
					Vec3 n = Vec.Normalise(new Vec3(u.Y * v.Z - u.Z * v.Y, u.Z * v.X - u.X * v.Z, u.X * v.Y - u.Y * v.X));
					if (n.Z < 0) n = Vec.Scale(n, -1);
					double lit = Math.Clamp(Vec.Dot(n, light), 0, 1);
					quads.Add((a.P, b.P, cc.P, d.P, (a.Depth + cc.Depth) / 2, 0, (int)Math.Round(lit * 7)));
				}
			foreach (var q in quads.OrderByDescending(x => x.Depth))
			{
				var geo = new StreamGeometry();
				using (var g = geo.Open())
				{
					g.BeginFigure(q.A, true);
					g.LineTo(q.B);
					g.LineTo(q.C);
					g.LineTo(q.D);
					g.EndFigure(true);
				}
				if (style == "hidden") ctx.DrawGeometry(Sky, HiddenEdge, geo);
				else ctx.DrawGeometry(shades[q.L], null, geo);
			}
			foreach (GroundSurface.Contour line in s.Contours)
				Seg(ctx, line.Major ? major : minor, Ex(new Vec3(line.E1, line.N1, line.Level)) with { Z = Ex(new Vec3(line.E1, line.N1, line.Level)).Z + 0.3 }, Ex(new Vec3(line.E2, line.N2, line.Level)) with { Z = Ex(new Vec3(line.E2, line.N2, line.Level)).Z + 0.3 });
		}

		/// <summary>Marks made with Mark My Location on the body in view: a dot, a peak (▲) or a valley (▼), in their colours.</summary>
		/// <summary>
		/// v1.5.4: features - ridges, valleys, draws, spurs and cliffs as solid lines through their marks in order; an outpost as
		/// a dashed outline around its marks; peaks, saddles and others as dashed lines. Each labelled at its first mark.
		/// </summary>
		private void DrawFeatures(DrawingContext ctx, (Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f)
		{
			if (!_owner.ShowsMarks || _owner.ViewBody() is not string body) return;
			GroundMapSettings m = GroundMapSettings.Current;
			foreach (TerrainFeature feature in TerrainFeatures.On(body))
			{
				var pts = TerrainFeatures.MarksOf(feature).Select(k => Screen(Ex(Local(f, new Vec3(k.X, k.Y, k.Z))))).ToList();
				if (pts.Count == 0) continue;
				Color col = Color.TryParse(TerrainFeatureKinds.Colour(feature.Kind), out Color parsed) ? parsed : Colors.White;
				bool line = TerrainFeatureKinds.GuidesMesh(feature.Kind);
				bool active = TerrainFeatures.ActiveId == feature.Id;
				IPen pen = new Pen(new SolidColorBrush(col), active ? 4 : line ? 3 : 2, line ? null : new DashStyle(new double[] { 4, 3 }, 0));
				int n = pts.Count;
				bool closed = feature.Kind == TerrainFeatureKinds.Outpost && n >= 3;
				for (int i = 0; i + 1 < n || (closed && i < n); i++)
				{
					var a = pts[i]; var b = pts[(i + 1) % n];
					if (a is { } pa && b is { } pb) ctx.DrawLine(pen, pa.P, pb.P);
				}
				string label = feature.Label(m.ShowNames, m.ShowCodes);
				if (label.Length > 0 && pts.FirstOrDefault(p => p != null) is { } first) Text(ctx, label, first.P.X + 9, first.P.Y + 6, 11.5, new SolidColorBrush(col));
			}
		}

		private void DrawMarks(DrawingContext ctx, (Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f)
		{
			if (!_owner.ShowsMarks || _owner.ViewBody() is not string body) return;
			GroundMapSettings m = GroundMapSettings.Current;
			foreach (TerrainMark mark in TerrainMarks.On(body))
			{
				if (Screen(Ex(Local(f, new Vec3(mark.X, mark.Y, mark.Z)))) is not { } s) continue;
				string hex = mark.Kind switch { TerrainMarkKinds.Peak => m.PeakColour, TerrainMarkKinds.Valley => m.ValleyColour, _ => m.PointColour };
				Color col = Color.TryParse(hex, out Color parsed) ? parsed : Colors.White;
				IBrush fill = new SolidColorBrush(col);
				if (mark.Kind == TerrainMarkKinds.Point) ctx.DrawEllipse(fill, new Pen(Brushes.Black, 1), s.P, 5, 5);
				else
				{
					double d = mark.Kind == TerrainMarkKinds.Peak ? -1 : 1;
					var tri = new StreamGeometry();
					using (var g = tri.Open())
					{
						g.BeginFigure(new Point(s.P.X, s.P.Y + d * 9), true);
						g.LineTo(new Point(s.P.X - 7, s.P.Y - d * 4));
						g.LineTo(new Point(s.P.X + 7, s.P.Y - d * 4));
						g.EndFigure(true);
					}
					ctx.DrawGeometry(fill, new Pen(Brushes.Black, 1), tri);
				}
				string label = mark.Label(m.ShowNames, m.ShowCodes);
				if (label.Length > 0) Text(ctx, label, s.P.X + 9, s.P.Y - 8, 11, fill);
			}
		}

		/// <summary>
		/// Terrain captures: just each one's name where it starts - its points only rebuild the mesh. Peaks, valleys and
		/// edges a capture found before v1.4.2 aren't drawn any more; marks you make are (<see cref="DrawMarks"/>).
		/// </summary>
		private void DrawTerrain(DrawingContext ctx, (Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f, IReadOnlyList<TerrainLayer> layers)
		{
			foreach (TerrainLayer l in layers)
			{
				if (l.Samples.Count == 0) continue;
				double[] first = l.Samples[0];
				if (GroundMapSettings.Current.ShowNames && Screen(Ex(Local(f, new Vec3(first[0], first[1], first[2])))) is { } start) Text(ctx, l.Name, start.P.X + 6, start.P.Y + 4, 10.5, new SolidColorBrush(Color.FromArgb(210, 190, 230, 190)));
			}
		}

		private static IEnumerable<double[]> Thin(IReadOnlyList<double[]> samples, int max)
		{
			int step = Math.Max(1, samples.Count / Math.Max(1, max));
			for (int i = 0; i < samples.Count; i += step) yield return samples[i];
			if (samples.Count > 0 && (samples.Count - 1) % step != 0) yield return samples[^1];
		}

		private void Ring(DrawingContext ctx, Vec3 c, double r, IPen pen)
		{
			Point? prev = null;
			for (int i = 0; i <= 36; i++)
			{
				double a = i * Math.PI * 2 / 36;
				var s = Screen(new Vec3(c.X + Math.Cos(a) * r, c.Y + Math.Sin(a) * r, c.Z));
				if (s is { } q && prev is { } pp) ctx.DrawLine(pen, pp, q.P);
				prev = s?.P;
			}
		}

		private void Seg(DrawingContext ctx, IPen pen, Vec3 a, Vec3 b)
		{
			if (Screen(a) is { } p && Screen(b) is { } q) ctx.DrawLine(pen, p.P, q.P);
		}

		private static double Nice(double m)
		{
			double p = Math.Pow(10, Math.Floor(Math.Log10(Math.Max(m, 1e-6))));
			foreach (double k in new[] { 1, 2, 5, 10 }) if (k * p >= m) return k * p;
			return 10 * p;
		}

		private static void Text(DrawingContext ctx, string s, double x, double y, double size, IBrush brush)
		{
			FormattedText t = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Face, size, brush);
			ctx.DrawText(t, new Point(x, y));
		}

		protected override void OnPointerPressed(PointerPressedEventArgs e)
		{
			base.OnPointerPressed(e);
			_press = _last = e.GetPosition(this);
			_right = e.GetCurrentPoint(this).Properties.IsRightButtonPressed;
			_moved = false;
			e.Pointer.Capture(this);
		}

		protected override void OnPointerMoved(PointerEventArgs e)
		{
			base.OnPointerMoved(e);
			if (_press == null) return;
			Point p = e.GetPosition(this);
			double dx = p.X - _last.X, dy = p.Y - _last.Y;
			if (Math.Abs(p.X - _press.Value.X) + Math.Abs(p.Y - _press.Value.Y) > 3) _moved = true;
			if (_right)
			{
				double y = _yaw * Math.PI / 180;
				double k = _dist / Math.Max(200, Math.Min(Bounds.Width, Bounds.Height));
				Vec3 right = new Vec3(Math.Cos(y), -Math.Sin(y), 0), fwd = new Vec3(Math.Sin(y), Math.Cos(y), 0);
				_target = Vec.Add(_target, Vec.Add(Vec.Scale(right, -dx * k), Vec.Scale(fwd, dy * k)));
			}
			else
			{
				_yaw += dx * 0.4;
				_pitch = Math.Clamp(_pitch + dy * 0.3, -10, 89);
			}
			_last = p;
			InvalidateVisual();
		}

		protected override void OnPointerReleased(PointerReleasedEventArgs e)
		{
			base.OnPointerReleased(e);
			Point at = e.GetPosition(this);
			bool click = _press != null && !_moved && !_right;
			_press = null;
			e.Pointer.Capture(null);
			if (!click || _owner.Course is not { } c || Frame() is not { } f) return;
			string? best = null;
			double bestD = 20;
			foreach (FlightGate g in c.Gates)
				if (Screen(Local(f, g.At)) is { } s)
				{
					double d = Math.Sqrt((s.P.X - at.X) * (s.P.X - at.X) + (s.P.Y - at.Y) * (s.P.Y - at.Y));
					if (d < bestD) { bestD = d; best = g.Id; }
				}
			if (best != _owner.Selected)
			{
				_owner.Selected = best;
				_owner.DrawSide();
			}
		}

		protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
		{
			base.OnPointerWheelChanged(e);
			_dist = Math.Clamp(_dist * (e.Delta.Y > 0 ? 0.85 : 1.18), 50, 500000);
			e.Handled = true;
			InvalidateVisual();
		}
	}
}
