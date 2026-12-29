using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Terrain;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Maps ▸ 3D (Terrain): map the ground by flying or driving over it (until Surveyor is ready), or by standing on it
/// (Mark My Location), and show it as a mesh in the 3D view. Each capture is a terrain file of its own, so any course
/// can show it and it can be uploaded later. Peaks and valleys are marks you make, not something it guesses (v1.4.2).
/// </summary>
public sealed class TerrainCard : Border
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5BE37Du);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	private readonly ShellViewModel _shell;
	private readonly Action _redraw;
	private readonly RadioButton _fly = new RadioButton { Content = "Fly (uses the game's height above the ground)", GroupName = "terrain-source", IsChecked = true };
	private readonly RadioButton _drive = new RadioButton { Content = "Drive (your position is the ground)", GroupName = "terrain-source" };
	private readonly NumericUpDown _spacing = new NumericUpDown { Minimum = 1, Maximum = 100, Increment = 1, Value = 5, FormatString = "0", Width = 72, ShowButtonSpinner = false, AllowSpin = false };
	private readonly TextBox _markName = new TextBox { Watermark = "name (optional)", Width = 170 };
	private readonly ComboBox _markKind = new ComboBox { Width = 110, ItemsSource = TerrainMarkKinds.All.Select(TerrainMarkKinds.Label).ToList(), SelectedIndex = 0 };
	private readonly StackPanel _marks = new StackPanel { Spacing = 4 };
	private readonly TextBox _name = new TextBox { Watermark = "name, e.g. Daymar north ridge" };
	private readonly Button _record = new Button { Content = "● Record" };
	private readonly TextBlock _live = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = Muted };
	private readonly StackPanel _saved = new StackPanel { Spacing = 6 };
	private readonly DispatcherTimer _tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
	private TerrainRecorder? _recorder;
	private DateTime _lastPreview;
	private readonly Dictionary<string, string> _confirm = new();
	// Shows each body's everyday name (Bloom, not pyro3); the item itself stays the game's container name.
	private readonly ComboBox _body = new ComboBox
	{
		MinWidth = 160,
		ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>((b, _) => new TextBlock { Text = Uplink.Navigation.NavMapNotes.BodyName(b) })
	};

	/// <summary>The body picked under Ground map (Maps ▸ 3D (Terrain) shows it when nothing else is chosen).</summary>
	internal string? ChosenBody => _body.SelectedItem as string;
	private readonly TextBlock _mapState = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap };
	private readonly DispatcherTimer _mapTick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
	private bool _clearSure;

	/// <summary>The capture in progress, for the 3D view (refreshed about once a second).</summary>
	public TerrainLayer? Recording { get; private set; }

	/// <summary>The moon or planet the 3D view shows (v1.5.4: for Features).</summary>
	public Func<string?> ViewBody { get; set; } = () => null;

	/// <param name="tools">
	/// Surveyor's making tools (v2.0): capture, Mark My Location, features, Map as I Drive and exports. Without them (Surveyor
	/// off) the card shows the saved terrain and the ground maps to look at, import and tidy.
	/// </param>
	public TerrainCard(ShellViewModel shell, Action redraw, bool tools = true)
	{
		_shell = shell;
		_redraw = redraw;
		_record.Classes.Add("accent");
		_record.Click += (object? _, RoutedEventArgs _) => { if (_recorder == null) Start(); else Stop(save: true); };
		Button discard = new Button { Content = "Discard" };
		discard.Click += (object? _, RoutedEventArgs _) => { if (_recorder != null) Stop(save: false); };
		Button import = new Button { Content = "Import…" };
		ToolTip.SetTip(import, "Bring in a terrain file someone shared (.terrain.json)");
		import.Click += async (object? _, RoutedEventArgs _) => await ImportAsync();
		_tick.Tick += (object? _, EventArgs _) => Sample();
		_mapTick.Tick += (object? _, EventArgs _) => ShowMap();
		TerrainStore.Changed += () => Dispatcher.UIThread.Post(FillSaved);
		TerrainMarks.Changed += () => Dispatcher.UIThread.Post(FillMarks);
		TerrainFeatures.Changed += () => Dispatcher.UIThread.Post(FillMarks);
		Button mark = new Button { Content = "◎ Mark My Location" };
		mark.Classes.Add("accent");
		ToolTip.SetTip(mark, "Stand (or park) on the ground and press this: the ground map takes this spot as exact and settles it, and a mark is shown in 3D. Mark the top of a peak or the bottom of a valley this way too.");
		mark.Click += (object? _, RoutedEventArgs _) => MarkHere();
		// v1.5.4: a key for it while you're in the game.
		TextBlock keyStatus = new TextBlock { FontSize = 11, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(144, 140, 128)) };
		(bool, string?) SetKey(string key)
		{
			string normal = "";
			if (key.Length > 0 && !Uplink.Navigation.RouteHotkeys.TryNormalise(key, out normal, out string? problem)) return (false, problem);
			GroundMapSettings.Set(GroundMapSettings.Current with { MarkKey = normal });
			return (true, null);
		}
		Control keyRow = RouteSettingsPanels.KeyRow("Hotkey", () => GroundMapSettings.Current.MarkKey, SetKey, keyStatus);
		TerrainFeaturesPanel features = new TerrainFeaturesPanel(() => ViewBody() ?? _shell.Nav.HereContainer, redraw);

		CornerRadius = new CornerRadius(RouteBarLook.Radius);
		Background = RouteBarLook.Panel().Background;
		Padding = new Thickness(16, 12);
		Child = !tools ? new StackPanel
		{
			Spacing = 8,
			Children =
			{
				Note(Plugins.OffNote(Plugins.Surveyor, "Terrain capture, Mark My Location, Features, Map as I Drive and the exports")),
				Fold.Section("terrain.saved", "Saved Terrain", true, true, _saved),
				Fold.Card("terrain.ground", GroundMapSection(tools: false))
			}
		} : new StackPanel
		{
			Spacing = 8,
			Children =
			{
				Fold.Section("terrain.mark", "Mark My Location", true, false,
					Note("Stand on the ground (or park on it) and mark where you are: that spot of the ground map is taken as exact and the mesh is rebuilt around it. Mark a peak's top or a valley's floor the same way."),
					new WrapPanel { Children = { Gap(mark), Gap(_markKind), Gap(_markName) } },
					keyRow,
					keyStatus,
					_marks),
				Fold.Section("terrain.features", "Features", true, false,
					Note("Group marks into a ridge, valley, draw, spur, cliff, saddle, peak, outpost or other. Ridges, valleys, draws, spurs and cliffs guide the 3D mesh: the ground along them runs straight between their marks, so like points connect. Make a feature, then mark along it - with Collecting on, every new mark (or the hotkey) joins it in order."),
					features),
				Fold.Section("terrain.capture", "Terrain Capture", true, false,
					Note("Map the ground until Surveyor is ready: press Record, fly or drive over the area, then Stop. Its points build the mesh in the 3D view, and it saves as a terrain file of its own."),
					_fly,
					_drive,
					Note("Flying needs game telemetry on (Telemetry tab ▸ Connection) and works up to 3 km above the ground; flown terrain stays on this PC. Driven terrain comes from your own position and can be shared."),
					Row("A point every (m)", _spacing, "Keep a ground point at most this often along your path"),
					_name,
					new WrapPanel { Children = { Gap(_record), Gap(discard), Gap(import) } },
					_live),
				Fold.Section("terrain.saved", "Saved Terrain", true, true, _saved),
				Fold.Card("terrain.ground", GroundMapSection())
			}
		};
		// Recording carries on while you look at another tab.
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { FillSaved(); FillMarks(); FillBodies(); ShowMap(); _mapTick.Start(); if (tools) ShellViewModel.TerrainMarkHandler = MarkHereFromKey; };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _mapTick.Stop(); if (ShellViewModel.TerrainMarkHandler == MarkHereFromKey) ShellViewModel.TerrainMarkHandler = null; };
	}

	// ───────────────────────── the command ribbon (v1.5)

	private readonly CheckBox _drivenOnly = new CheckBox { Content = "Leave out flown ground (to share the files)", IsChecked = false };

	/// <summary>Raised when a capture starts (true) or stops (false), so the ribbon's Record button can follow.</summary>
	internal event Action<bool>? RecordingChanged;

	/// <summary>Another body picked under Ground Map, by hand.</summary>
	internal event Action? BodyPicked;

	internal bool IsRecording => _recorder != null;
	internal void RecordOrStop() { if (_recorder == null) Start(); else Stop(save: true); }
	internal void DiscardCapture() { if (_recorder != null) Stop(save: false); }
	internal void MarkMyLocation() => MarkHere();
	internal System.Threading.Tasks.Task ImportCaptureAsync() => ImportAsync();
	internal System.Threading.Tasks.Task ExportGroundAsync() => ExportMapAsync();
	internal System.Threading.Tasks.Task ImportGroundAsync() => ImportMapAsync();
	internal System.Threading.Tasks.Task ExportFileAsync(string kind) => SaveExportAsync(kind, _drivenOnly.IsChecked == true);

	/// <summary>
	/// After v2.0.6: what the 3D view meshes besides the ground map, so Save to Library and the exports keep the mesh on screen:
	/// the picked marks, the terrain captures shown (when "Use the Terrain Captures Shown" is on; driven ones only when
	/// <paramref name="drivenOnly"/>), the feature lines and the shaping sliders. Show in 3D off leaves the ground map's
	/// own cells out, as the view does.
	/// </summary>
	internal static GroundMap.MeshExtras ViewExtras(string body, bool drivenOnly)
	{
		GroundMapSettings m = GroundMapSettings.Current;
		var pts = new List<Vec3>();
		if (m.MeshFromCaptures)
			foreach (var (_, layer) in TerrainStore.All())
				if (!TerrainStore.Hidden.Contains(layer.Id) && string.Equals(layer.Container, body, StringComparison.OrdinalIgnoreCase)
					&& (!drivenOnly || layer.Source == TerrainSource.Driven))
					pts.AddRange(layer.Samples.Where(t => t.Length >= 3).Select(t => new Vec3(t[0], t[1], t[2])));
		pts.AddRange(TerrainMarks.On(body).Where(mk => Picked.Contains(mk.Id)).Select(mk => new Vec3(mk.X, mk.Y, mk.Z)));
		return new GroundMap.MeshExtras(pts, FlightCourseView.FeatureLines(body), m.Shaping, m.ShowIn3D);
	}

	/// <summary>
	/// v2.0.5: Save to Library - the ground made here (mesh, topo lines and points, each on its own layer) kept in the
	/// library on this PC, with its place and orientation, without exporting it anywhere. Flight Course shows it under
	/// a course (Backgrounds); Export there or here takes it to Rhino or CAD later.
	/// </summary>
	internal async System.Threading.Tasks.Task SaveToLibraryAsync()
	{
		if (_body.SelectedItem as string is not string body) { Say("Pick a moon or planet first.", bad: true); return; }
		bool driven = _drivenOnly.IsChecked == true;
		Say("Saving to the Library…");
		// After v2.0.6: the mesh as the view shows it (picked marks, captures shown, feature lines, shaping), not the ground map alone.
		GroundMap.MeshExtras extras = ViewExtras(body, driven);
		var (item, problem) = await System.Threading.Tasks.Task.Run(() =>
		{
			if (_shell.Ground.Model(body, driven, extras) is not { } model) return ((TerrainLibraryItem?)null, (string?)("Nothing to save - no ground or picked marks on " + _shell.BodyNameOf(body) + (driven ? " from driving" : "") + " yet."));
			if (ShapeWriter.Write(".dxf", model, out string? why, out _) is not { } data) return (null, why);
			string name = $"{_shell.BodyNameOf(body)} ground {DateTime.Now:yyyy-MM-dd HHmm}.dxf";
			return TerrainLibrary.Add(name, data, body, null);
		});
		if (item == null) { Say("Couldn't save to the Library: " + problem, bad: true); return; }
		Say($"Saved to the Library as '{item.Name}' ({item.Holds}). Flight Course shows it under a course on {_shell.BodyNameOf(body)} (Backgrounds).");
	}

	// ───────────────────────── recording

	// Ground points only: peaks and valleys are marked by hand, and edges are gone (v1.4.2).
	private TerrainCaptureOptions Options() => new()
	{
		Peaks = false,
		Valleys = false,
		Edges = false,
		Perimeter = false,
		SpacingM = (double)(_spacing.Value ?? 5)
	};

	// ───────────────────────── marks

	private void MarkHere() => MarkHereFromKey();

	/// <summary>Marks with the kind and name chosen here (the button or the hotkey), and says what happened.</summary>
	private string MarkHereFromKey()
	{
		bool known = _shell.Nav.HereContainer != null && _shell.Nav.HereLocal != null;
		string kind = TerrainMarkKinds.All[Math.Max(0, _markKind.SelectedIndex)];
		string said = _shell.MarkTerrainPoint((_markName.Text ?? "").Trim(), kind);
		Say(said, bad: !known);
		if (known)
		{
			_markName.Text = "";
			ShowMap();
			_redraw();
		}
		return said;
	}

	/// <summary>v2.0.5: marks picked in the list: orange in the 3D view, and added to the mesh when it's built.</summary>
	internal static readonly HashSet<string> Picked = new();
	/// <summary>Turns the 3D view to a spot (km on the body).</summary>
	internal Action<Vec3>? FitTo;
	/// <summary>Builds the mesh again.</summary>
	internal Action? Rebuild;
	private bool _clearing;

	private void FillMarks()
	{
		_marks.Children.Clear();
		string? body = ChosenBody;
		var all = TerrainMarks.All.Where(m => body == null || string.Equals(m.Body, body, StringComparison.OrdinalIgnoreCase)).OrderByDescending(m => m.MarkedUtc).ToList();
		Picked.RemoveWhere(id => TerrainMarks.Find(id) == null);
		int picked = all.Count(m => Picked.Contains(m.Id));
		void Changed() { FillMarks(); _redraw(); }

		Button selectAll = Tiny("Select All", "Pick every mark in this list", () => { foreach (TerrainMark m in all) Picked.Add(m.Id); Changed(); });
		Button selectNone = Tiny("Select None", "Unpick them all", () => { Picked.Clear(); Changed(); });
		Button fit = Tiny("Fit To", "Turn the 3D view to the picked marks", () =>
		{
			var sel = all.Where(m => Picked.Contains(m.Id)).ToList();
			if (sel.Count == 0) { Say("Pick a mark first.", bad: true); return; }
			FitTo?.Invoke(new Vec3(sel.Average(m => m.X), sel.Average(m => m.Y), sel.Average(m => m.Z)));
		});
		Button rebuild = Tiny("Rebuild Mesh", "Build the mesh and topo lines again, with the picked marks as ground points", () =>
		{
			Rebuild?.Invoke();
			Say(picked > 0 ? $"Mesh rebuilt with {picked:N0} picked marks." : "Mesh rebuilt. (Pick marks to add them to it.)");
		});
		Button remove = Tiny("Delete Picked", "Delete the picked marks", () =>
		{
			var sel = all.Where(m => Picked.Contains(m.Id)).Select(m => m.Id).ToList();
			if (sel.Count == 0) { Say("Pick marks first.", bad: true); return; }
			TerrainMarks.RemoveMany(sel);
			Picked.ExceptWith(sel);
			Say($"Deleted {sel.Count:N0} marks.");
			_redraw();
		});
		Button clear = Tiny(_clearing ? "Sure? Clear All" : "Clear All…", "Delete every mark in this list" + (body != null ? " (on " + _shell.BodyNameOf(body) + ")" : ""), () =>
		{
			if (!_clearing) { _clearing = true; FillMarks(); return; }
			_clearing = false;
			TerrainMarks.RemoveMany(all.Select(m => m.Id));
			Picked.Clear();
			Say($"Cleared {all.Count:N0} marks.");
			_redraw();
		});
		if (_clearing) clear.Foreground = Bad;

		// Extract points from an imported 3D file (the library's, on this body) as marks.
		ComboBox from = new ComboBox { FontSize = 11, MinWidth = 150, PlaceholderText = "A library file…" };
		foreach (TerrainLibraryItem item in TerrainLibrary.All.Where(i => body == null || string.Equals(i.Body, body, StringComparison.OrdinalIgnoreCase)))
			from.Items.Add(new ComboBoxItem { Content = item.Name, Tag = item.Id });
		Button extract = Tiny("Extract Points", "Make marks from the points of an imported 3D file (its points, mesh corners and line ends; up to 2,000, evenly spread), in place", () =>
		{
			if ((from.SelectedItem as ComboBoxItem)?.Tag is not string id || TerrainLibrary.All.FirstOrDefault(i => i.Id == id) is not { } item) { Say("Pick a library file to extract points from.", bad: true); return; }
			if (TerrainLibrary.Model(item) is not { } m) { Say("That file can't be read any more.", bad: true); return; }
			var pts = m.Points.Concat(m.Vertices).Concat(m.Lines.SelectMany(l => new[] { l.A, l.B })).ToList();
			if (pts.Count == 0) { Say("That file has no points.", bad: true); return; }
			int step = Math.Max(1, (pts.Count + 1999) / 2000);
			GroundFrame frame = item.Frame;
			DateTime now = DateTime.UtcNow;
			var made = pts.Where((_, i) => i % step == 0).Select(p => item.OnBody(p, frame))
				.Select(km => new TerrainMark { Body = item.Body, Name = item.Name, Kind = TerrainMarkKinds.Point, X = km.X, Y = km.Y, Z = km.Z, MarkedUtc = now }).ToList();
			int n = TerrainMarks.AddMany(made);
			foreach (TerrainMark mk in TerrainMarks.All.Where(x => x.MarkedUtc == now && x.Name == item.Name)) Picked.Add(mk.Id);
			Say($"Made {n:N0} marks from {item.Name}" + (step > 1 ? $" (every {step} of its {pts.Count:N0} points)" : "") + ". They're picked: Rebuild Mesh to build the ground from them.");
			_redraw();
		});

		_marks.Children.Add(new TextBlock { Text = $"{all.Count:N0} marks" + (body != null ? " on " + _shell.BodyNameOf(body) : "") + (picked > 0 ? $" · {picked:N0} picked" : ""), FontSize = 12, Foreground = Muted });
		_marks.Children.Add(new WrapPanel { Children = { Gap(selectAll), Gap(selectNone), Gap(fit), Gap(rebuild), Gap(remove), Gap(clear) } });
		_marks.Children.Add(new WrapPanel { Children = { Gap(from), Gap(extract) } });

		StackPanel rows = new StackPanel { Spacing = 2 };
		IBrush orange = new SolidColorBrush(Color.FromArgb(70, 255, 138, 61));
		foreach (TerrainMark m in all.Take(1500))
		{
			string id = m.Id;
			bool on = Picked.Contains(id);
			CheckBox pick = new CheckBox { IsChecked = on, VerticalAlignment = VerticalAlignment.Center, MinWidth = 0 };
			pick.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (pick.IsChecked == true) Picked.Add(id); else Picked.Remove(id); Dispatcher.UIThread.Post(Changed); };
			string label = m.Code + "  " + (m.Name.Length > 0 ? m.Name + " · " : "") + TerrainMarkKinds.Label(m.Kind) + (body == null ? " on " + _shell.BodyNameOf(m.Body) : "") + " · " + m.MarkedUtc.ToLocalTime().ToString("d MMM HH:mm");
			Button go = new Button { Content = new TextBlock { Text = label, FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis }, Background = Brushes.Transparent, Padding = new Thickness(2, 1), HorizontalContentAlignment = HorizontalAlignment.Left };
			ToolTip.SetTip(go, "Pick only this mark and turn the 3D view to it");
			go.Click += (object? _, RoutedEventArgs _) => { Picked.Clear(); Picked.Add(id); FitTo?.Invoke(new Vec3(m.X, m.Y, m.Z)); Dispatcher.UIThread.Post(Changed); };
			Button removeOne = new Button { Content = "✕", FontSize = 11, Padding = new Thickness(5, 1) };
			ToolTip.SetTip(removeOne, "Delete this mark");
			removeOne.Click += (object? _, RoutedEventArgs _) => { TerrainMarks.Remove(id); Picked.Remove(id); _redraw(); };
			StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { pick, removeOne } };
			// v1.5.4: add it to the feature being edited.
			if (TerrainFeatures.ActiveId is { } fid && TerrainFeatures.Find(fid) is { } active && string.Equals(active.Body, m.Body, StringComparison.OrdinalIgnoreCase) && !active.Marks.Contains(id))
			{
				Button join = new Button { Content = "+ " + (active.Code.Length > 0 ? active.Code : "Feature"), FontSize = 11, Padding = new Thickness(6, 1) };
				ToolTip.SetTip(join, "Add this mark to the end of " + active.Label(true, true));
				join.Click += (object? _, RoutedEventArgs _) => { TerrainFeatures.Append(fid, id); _redraw(); };
				row.Children.Add(join);
			}
			row.Children.Add(go);
			rows.Children.Add(new Border { Background = on ? orange : Brushes.Transparent, CornerRadius = new CornerRadius(3), Child = row });
		}
		if (all.Count > 1500) rows.Children.Add(new TextBlock { Text = $"The newest 1,500 of {all.Count:N0} are listed; Select All picks every one.", FontSize = 11, Foreground = Muted });
		_marks.Children.Add(new ScrollViewer { Content = rows, MaxHeight = 280, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled });
	}

	private static Button Tiny(string text, string tip, Action click)
	{
		Button b = new Button { Content = text, FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(b, tip);
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	private void Start()
	{
		if (_shell.Nav.HereContainer is not string body || _shell.Nav.HereLocal == null)
		{
			Say("Uplink doesn't know where you are yet - get on the moon or planet with r_DisplayInfo showing, then Record.", bad: true);
			return;
		}
		TerrainSource source = _drive.IsChecked == true ? TerrainSource.Driven : TerrainSource.Flown;
		_recorder = new TerrainRecorder(source, body, Options());
		Recording = null;
		_record.Content = "■ Stop and save";
		RecordingChanged?.Invoke(true);
		_fly.IsEnabled = _drive.IsEnabled = false;
		_tick.Start();
		Say("Recording on " + body + "…");
	}

	private void Sample()
	{
		if (_recorder == null) return;
		DateTime now = DateTime.UtcNow;
		if (_shell.Nav.HereLocal is { } here && _shell.Nav.HereContainer is string body)
		{
			double? ground = _recorder.Source == TerrainSource.Flown ? _shell.Telemetry.Fresh(now)?.Vehicle?.RadarAltitudeM : null;
			_recorder.Add(here, body, ground, Environment.TickCount64);
		}
		if ((now - _lastPreview).TotalSeconds >= 1)
		{
			_lastPreview = now;
			Recording = _recorder.ToLayer(LayerName());
			_redraw();
			string skipped = _recorder.Skipped is string why && why != "too close to the last point" ? " · not recording: " + why : "";
			Say($"Recording on {_recorder.Container} · {_recorder.Count} points · {RouteFormat.ShortDistance(_recorder.LengthM / 1000)}{skipped}", bad: skipped.Length > 0);
		}
	}

	private void Stop(bool save)
	{
		TerrainRecorder? rec = _recorder;
		_recorder = null;
		_tick.Stop();
		Recording = null;
		_record.Content = "● Record";
		RecordingChanged?.Invoke(false);
		_fly.IsEnabled = _drive.IsEnabled = true;
		_redraw();
		if (rec == null) return;
		if (!save) { Say("Discarded."); return; }
		if (rec.Count < 3) { Say("Nothing to save - no ground points were recorded.", bad: true); return; }
		TerrainLayer layer = rec.ToLayer(LayerName());
		var (path, problem) = TerrainStore.Save(layer);
		if (path != null) _shell.Ground.AddCapture(layer);
		Say(path == null ? "Couldn't save: " + problem : $"Saved '{layer.Name}' - {layer.Samples.Count} points - and added to {layer.Container}'s ground map.", bad: path == null);
	}

	private string LayerName()
	{
		string n = (_name.Text ?? "").Trim();
		return n.Length > 0 ? n : $"{_recorder?.Container ?? "Terrain"} {DateTime.Now:yyyy-MM-dd HH.mm}";
	}


	// ───────────────────────── saved layers

	private void FillSaved()
	{
		_saved.Children.Clear();
		var all = TerrainStore.All();
		if (all.Count == 0) { _saved.Children.Add(Note("None yet.")); return; }
		foreach (var (path, layer) in all)
		{
			string id = layer.Id;
			CheckBox show = new CheckBox { IsChecked = !TerrainStore.Hidden.Contains(id), VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(show, "Show in the 3D view (when it's on the same moon or planet)");
			show.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
			{
				if (show.IsChecked == true) TerrainStore.Hidden.Remove(id); else TerrainStore.Hidden.Add(id);
				_redraw();
			};
			Button export = new Button { Content = "Export…", IsEnabled = layer.Shareable, FontSize = 11, Padding = new Thickness(6, 2) };
			ToolTip.SetTip(export, layer.Shareable ? "Save as a file to share (.terrain.json)" : "Flown terrain comes from game telemetry, which stays on this PC, so it can't be exported for sharing");
			export.Click += async (object? _, RoutedEventArgs _) => await ExportAsync(layer);
			Button delete = new Button { Content = "Delete", FontSize = 11, Padding = new Thickness(6, 2) };
			delete.Click += (object? _, RoutedEventArgs _) =>
			{
				if (!_confirm.Remove(id)) { _confirm[id] = path; delete.Content = "Really delete?"; return; }
				TerrainStore.Delete(path);
				Say($"Deleted '{layer.Name}'.");
			};
			string where = layer.Source == TerrainSource.Flown ? "flown · stays on this PC" : "driven · can be shared";
			_saved.Children.Add(new Border
			{
				Background = new SolidColorBrush(Color.FromArgb(18, 207, 233, 245)),
				CornerRadius = new CornerRadius(4),
				Padding = new Thickness(8, 6),
				Child = new StackPanel
				{
					Spacing = 4,
					Children =
					{
						new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { show, new TextBlock { Text = layer.Name, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 250 } } },
						Note($"{layer.Container} · {where} · {layer.Samples.Count} points"),
						new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { export, delete } }
					}
				}
			});
		}
	}

	private async System.Threading.Tasks.Task ExportAsync(TerrainLayer layer)
	{
		if (!layer.Shareable) { Say("Flown terrain stays on this PC.", bad: true); return; }
		if (TopLevel.GetTopLevel(this) is not { } top) return;
		try
		{
			IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Export terrain",
				SuggestedFileName = System.IO.Path.GetFileName(TerrainStore.PathFor(layer.Name)),
				DefaultExtension = ".json"
			});
			if (file == null) return;
			await using System.IO.Stream stream = await file.OpenWriteAsync();
			stream.SetLength(0L);
			await stream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(TerrainStore.Serialise(layer)));
			Say($"'{layer.Name}' exported as {file.Name}.");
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
				Title = "Import terrain",
				AllowMultiple = false,
				FileTypeFilter = new[] { new FilePickerFileType("Terrain") { Patterns = new[] { "*.terrain.json", "*.json" } } }
			});
			if (files.Count == 0) return;
			await using System.IO.Stream stream = await files[0].OpenReadAsync();
			using var reader = new System.IO.StreamReader(stream);
			TerrainLayer? layer = TerrainStore.Parse(await reader.ReadToEndAsync());
			if (layer == null) { Say("That file isn't a terrain file.", bad: true); return; }
			TerrainLayer kept = layer with { Id = Guid.NewGuid().ToString("N") };
			var (path, problem) = TerrainStore.Save(kept);
			// After v2.0.6: an imported capture is treated like one you recorded - its points join the moon's or planet's ground map too.
			if (path != null) _shell.Ground.AddCapture(kept);
			FillSaved();
			FillBodies();
			ShowMap();
			_redraw();
			Say(path == null ? "Couldn't save it: " + problem : $"Imported '{layer.Name}' - {layer.Samples.Count} points - and added to {_shell.BodyNameOf(layer.Container)}'s ground map.", bad: path == null);
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or NotSupportedException) { Say("Could not import: " + ex.Message, bad: true); }
	}

	// ───────────────────────── ground map

	private Control GroundMapSection(bool tools = true)
	{
		GroundMapSettings g = GroundMapSettings.Current;
		CheckBox map = new CheckBox { Content = "Map the ground as I drive", IsChecked = g.MapWhileDriving, FontWeight = FontWeight.SemiBold };
		ToolTip.SetTip(map, "Every position while you drive a ground vehicle adds to the map of the moon or planet you're on, in 10 m cells. The more you drive an area, the fuller it gets.");
		map.IsCheckedChanged += (object? _, RoutedEventArgs _) => GroundMapSettings.Set(GroundMapSettings.Current with { MapWhileDriving = map.IsChecked == true });
		CheckBox foot = new CheckBox { Content = "On foot too", IsChecked = g.OnFootToo };
		foot.IsCheckedChanged += (object? _, RoutedEventArgs _) => GroundMapSettings.Set(GroundMapSettings.Current with { OnFootToo = foot.IsChecked == true });
		CheckBox show = new CheckBox { Content = "Show in the 3D view", IsChecked = g.ShowIn3D };
		show.IsCheckedChanged += (object? _, RoutedEventArgs _) => { GroundMapSettings.Set(GroundMapSettings.Current with { ShowIn3D = show.IsChecked == true }); _redraw(); };
		// Only a pick by hand moves the 3D view off a library file (the list refills itself, too).
		_body.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (_body.IsDropDownOpen) BodyPicked?.Invoke(); ShowMap(); FillMarks(); _redraw(); };
		// The ribbon has the same switches (v1.5): both follow the setting.
		GroundMapSettings.Changed += () => Dispatcher.UIThread.Post(() =>
		{
			GroundMapSettings now = GroundMapSettings.Current;
			if (map.IsChecked != now.MapWhileDriving) map.IsChecked = now.MapWhileDriving;
			if (foot.IsChecked != now.OnFootToo) foot.IsChecked = now.OnFootToo;
			if (show.IsChecked != now.ShowIn3D) show.IsChecked = now.ShowIn3D;
		});
		Control driveNote = Note("With game telemetry on, only ground vehicles count (and on foot, if ticked). Without it, every position counts while this is on - so switch it off before you fly.");
		// Map as I Drive and exporting are Surveyor's (v2.0): without it, the maps you have can still be shown, imported and cleared.
		map.IsVisible = foot.IsVisible = driveNote.IsVisible = tools;
		Button export = new Button { Content = "Export driven ground…", FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(export, "Save this map's driven cells as a file to share. Cells from flying (game telemetry) are left out - they stay on this PC.");
		export.Click += async (object? _, RoutedEventArgs _) => await ExportMapAsync();
		export.IsVisible = tools;
		Button import = new Button { Content = "Import a ground map…", FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(import, "Add someone's shared ground map into yours (cells already mapped get the extra points)");
		import.Click += async (object? _, RoutedEventArgs _) => await ImportMapAsync();
		Button clear = new Button { Content = "Clear this map", FontSize = 11, Padding = new Thickness(6, 2) };
		clear.Click += (object? _, RoutedEventArgs _) =>
		{
			if (_body.SelectedItem as string is not string b) return;
			if (!_clearSure) { _clearSure = true; clear.Content = "Really clear " + b + "?"; return; }
			_clearSure = false;
			clear.Content = "Clear this map";
			_shell.Ground.Clear(b);
			ShowMap();
			_redraw();
		};
		return new StackPanel
		{
			Spacing = 6,
			Margin = new Thickness(0, 8, 0, 0),
			Children =
			{
				new TextBlock { Text = "Ground Map", Classes = { "section" } },
				Note("A running map of the ground for each moon and planet, built from where you've driven, plus every terrain capture. Kept on this PC; the driven part can be shared."),
				map,
				new WrapPanel { Children = { Gap(foot), Gap(show) } },
				driveNote,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { new TextBlock { Text = "Map of", VerticalAlignment = VerticalAlignment.Center }, _body } },
				_mapState,
				new WrapPanel { Children = { Gap(export), Gap(import), Gap(clear) } },
				RhinoSection()
			}
		};
	}

	/// <summary>A way out to Rhino, Blender, CAD and your own pipelines: files on this PC, in the body's fixed frame.</summary>
	private Control RhinoSection()
	{
		CheckBox drivenOnly = _drivenOnly;
		ToolTip.SetTip(drivenOnly, "Flown ground comes from game telemetry, which stays on your PC - tick this before you give the files to anyone");
		Button obj = new Button { Content = "Mesh (.obj)…", FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(obj, "The ground mesh, as the 3D view builds it - opens in Rhino, Blender and most 3D tools");
		obj.Click += async (object? _, RoutedEventArgs _) => await SaveExportAsync("obj", drivenOnly.IsChecked == true);
		Button xyz = new Button { Content = "Points (.xyz)…", FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(xyz, "One ground point per mapped cell, 'east north up' per line - build your own mesh from them (Rhino: Import, then MeshPatch or Drape; Grasshopper: Read File → Delaunay Mesh)");
		xyz.Click += async (object? _, RoutedEventArgs _) => await SaveExportAsync("xyz", drivenOnly.IsChecked == true);
		Button dxf = new Button { Content = "Topo lines (.dxf)…", FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(dxf, "The contour lines at their heights (major lines on their own layer) - opens in Rhino and CAD");
		dxf.Click += async (object? _, RoutedEventArgs _) => await SaveExportAsync("dxf", drivenOnly.IsChecked == true);
		Button lib = new Button { Content = "⛁ Save to Library", FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(lib, "Keep the ground made here - mesh, topo lines and points, each on its own layer - in the library on this PC, in place, without exporting it. Flight Course shows it under a course (Backgrounds).");
		lib.Click += async (object? _, RoutedEventArgs _) => await SaveToLibraryAsync();
		CheckBox live = new CheckBox { Content = "Live points file while I map", IsChecked = GroundMapSettings.Current.LiveFile };
		ToolTip.SetTip(live, "Every new ground point is added to terrain/live/<moon>.xyz as you drive - point Grasshopper's Read File at it (with updates on) to build the mesh live");
		live.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			GroundMapSettings.Set(GroundMapSettings.Current with { LiveFile = live.IsChecked == true });
			if (live.IsChecked != true) _shell.Ground.CloseLive();
		};
		Button folder = new Button { Content = "Open the live folder", FontSize = 11, Padding = new Thickness(6, 2) };
		folder.Click += (object? _, RoutedEventArgs _) =>
		{
			try
			{
				System.IO.Directory.CreateDirectory(GroundMap.LiveFolder);
				System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = GroundMap.LiveFolder, UseShellExecute = true });
			}
			catch (Exception ex) { Say("Couldn't open it: " + ex.Message, bad: true); }
		};
		return new StackPanel
		{
			Spacing = 6,
			Margin = new Thickness(0, 6, 0, 0),
			Children =
			{
				new TextBlock { Text = "For Rhino, CAD and Your Own Pipelines", FontSize = 11, Foreground = Muted },
				Note("Files on this PC in metres - X east, Y north, Z up - from a fixed point on this moon or planet, so everything you export lines up, whenever you export it. Each file's header says where that point is."),
				new WrapPanel { Children = { Gap(lib) } },
				new WrapPanel { Children = { Gap(obj), Gap(xyz), Gap(dxf) } },
				drivenOnly,
				new WrapPanel { Children = { Gap(live), Gap(folder) } }
			}
		};
	}

	private async System.Threading.Tasks.Task SaveExportAsync(string kind, bool drivenOnly)
	{
		if (_body.SelectedItem as string is not string body || TopLevel.GetTopLevel(this) is not { } top) return;
		string? text = _shell.Ground.Export(body, kind, drivenOnly, ViewExtras(body, drivenOnly));
		if (text == null) { Say("Nothing to export - no ground or picked marks on " + body + (drivenOnly ? " from driving" : "") + " yet.", bad: true); return; }
		try
		{
			IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { Title = "Export " + body + " ground", SuggestedFileName = body + (kind == "obj" ? "-ground.obj" : kind == "dxf" ? "-topo.dxf" : "-points.xyz"), DefaultExtension = "." + kind });
			if (file == null) return;
			await using System.IO.Stream stream = await file.OpenWriteAsync();
			stream.SetLength(0L);
			byte[] data = System.Text.Encoding.UTF8.GetBytes(text);
			await stream.WriteAsync(data);
			// A copy in the library, so what you make can be looked at again. Hidden at first: the ground it came from is already shown.
			var (kept, _) = Uplink.Navigation.Terrain.ShapeReader.CanRead(file.Name) ? TerrainLibrary.Add(file.Name, data, body, null) : (null, null);
			if (kept != null) TerrainLibrary.Update(kept with { Shown = false });
			Say($"Saved {file.Name}." + (kept != null ? " A copy is in the Library." : ""));
		}
		catch (Exception ex) { Say("Could not export: " + ex.Message, bad: true); }
	}

	/// <summary>The body's ground as any kind of 3D file (v1.5.6).</summary>
	internal async System.Threading.Tasks.Task ExportAnyAsync()
	{
		if (_body.SelectedItem as string is not string body || TopLevel.GetTopLevel(this) is not { } top) return;
		ShapeModel? ground = _shell.Ground.Model(body, _drivenOnly.IsChecked == true, ViewExtras(body, _drivenOnly.IsChecked == true));
		if (ground == null) { Say("Nothing to export - no ground mapped on " + body + (_drivenOnly.IsChecked == true ? " from driving" : "") + " yet.", bad: true); return; }
		var (said, bad) = await TerrainLibraryCard.SaveAsAsync(top, body + "-ground", () => (ground, null));
		if (said.Length > 0) Say(said, bad);
	}

	private void FillBodies()
	{
		string? keep = _body.SelectedItem as string ?? _shell.Nav.HereContainer;
		// v2.0.5: every moon or planet with something on it - ground, captures, marks or library files.
		var bodies = _shell.Ground.Bodies()
			.Concat(TerrainStore.All().Where(t => t.Layer.Samples.Count > 0).Select(t => t.Layer.Container))
			.Concat(TerrainMarks.All.Select(m => m.Body))
			.Concat(TerrainLibrary.All.Select(i => i.Body))
			.Where(b => !string.IsNullOrWhiteSpace(b)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		if (_shell.Nav.HereContainer is string here && !bodies.Contains(here, StringComparer.OrdinalIgnoreCase)) bodies.Insert(0, here);
		_body.Items.Clear();
		foreach (string b in bodies) _body.Items.Add(b);
		_body.SelectedItem = bodies.FirstOrDefault(b => string.Equals(b, keep, StringComparison.OrdinalIgnoreCase)) ?? bodies.FirstOrDefault();
	}

	private void ShowMap()
	{
		if (_shell.Nav.HereContainer is string here && !_body.Items.OfType<string>().Contains(here, StringComparer.OrdinalIgnoreCase)) FillBodies();
		if (_body.SelectedItem as string is not string body) { _mapState.Text = "No ground mapped yet."; _mapState.Foreground = Muted; return; }
		var grid = _shell.Ground.Grid(body);
		int driven = grid.Cells.Values.Count(c => (c.From & Uplink.Navigation.Terrain.GroundGrid.Driven) != 0);
		string now = GroundMapSettings.Current.MapWhileDriving
			? (_shell.Ground.Skipped is string why ? " · paused: " + why : " · mapping now")
			: " · not mapping (switch it on above)";
		string liveNote = GroundMapSettings.Current.LiveFile ? $" · {_shell.Ground.LiveWritten:N0} points to the live file" : "";
		_mapState.Text = $"{body}: {grid.Count:N0} cells of {grid.CellM:0} m · {grid.AreaKm2:0.00} km² · {grid.SettledCount:N0} settled · {driven:N0} from driving · {_shell.Ground.AddedThisSession:N0} points added this session{liveNote}{now}";
		ToolTip.SetTip(_mapState, $"A cell refines with every pass until it's settled ({grid.SettleCount} points within {grid.SettleSpreadM:0.#} m). After that, readings that match it are ignored ({grid.Ignored:N0} so far), and only a run of {grid.ChangeCount} readings more than {grid.ChangeM:0} m off replaces it - the ground changed ({grid.Replaced} so far).");
		_mapState.Foreground = GroundMapSettings.Current.MapWhileDriving && _shell.Ground.Skipped == null ? Good : Muted;
		if (GroundMapSettings.Current.MapWhileDriving && GroundMapSettings.Current.ShowIn3D) _redraw();
	}

	private async System.Threading.Tasks.Task ExportMapAsync()
	{
		if (_body.SelectedItem as string is not string body || TopLevel.GetTopLevel(this) is not { } top) return;
		try
		{
			IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { Title = "Export driven ground", SuggestedFileName = body + ".ground.json", DefaultExtension = ".json" });
			if (file == null) return;
			await using System.IO.Stream stream = await file.OpenWriteAsync();
			stream.SetLength(0L);
			await stream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(_shell.Ground.ExportDriven(body)));
			Say($"{body}'s driven ground exported as {file.Name}.");
		}
		catch (Exception ex) { Say("Could not export: " + ex.Message, bad: true); }
	}

	private async System.Threading.Tasks.Task ImportMapAsync()
	{
		if (TopLevel.GetTopLevel(this) is not { } top) return;
		try
		{
			var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Import a ground map", AllowMultiple = false, FileTypeFilter = new[] { new FilePickerFileType("Ground map") { Patterns = new[] { "*.ground.json", "*.json" } } } });
			if (files.Count == 0) return;
			await using System.IO.Stream stream = await files[0].OpenReadAsync();
			using var reader = new System.IO.StreamReader(stream);
			string? problem = _shell.Ground.Import(await reader.ReadToEndAsync());
			Say(problem ?? "Ground map added.", bad: problem != null);
			FillBodies();
			ShowMap();
			_redraw();
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or NotSupportedException) { Say("Could not import: " + ex.Message, bad: true); }
	}

	// ───────────────────────── bits

	private void Say(string text, bool bad = false)
	{
		_live.Text = text;
		_live.Foreground = bad ? Bad : Good;
	}

	private static TextBlock Note(string text) => new TextBlock { Text = text, FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };

	private static Control Gap(Control c) { c.Margin = new Thickness(0, 0, 12, 4); return c; }

	/// <summary>The box first, at the left, then what it is (v1.4.2: settings line up on the left).</summary>
	private static Control Row(string label, Control input, string tip)
	{
		var r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { input, new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 } } };
		ToolTip.SetTip(r, tip);
		return r;
	}
}
