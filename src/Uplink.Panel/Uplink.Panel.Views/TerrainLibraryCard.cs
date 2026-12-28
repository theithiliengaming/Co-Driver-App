using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
/// Maps ▸ 3D (Terrain) ▸ Library: every saved 3D file - Rhino, OBJ, STL, DXF, point lists, and what Co-Driver exports -
/// shown or hidden in the 3D view, placed, scaled and removed here.
/// </summary>
public sealed class TerrainLibraryCard : Border
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5BE37Du);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly (string Name, double M)[] Units = { ("metres", 1), ("centimetres", 0.01), ("millimetres", 0.001), ("kilometres", 1000), ("feet", 0.3048), ("inches", 0.0254) };

	private readonly ShellViewModel _shell;
	private readonly Func<string?> _body;
	private readonly StackPanel _list = new StackPanel { Spacing = 6 };
	private readonly TextBlock _said = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, IsVisible = false };
	private string? _sure;

	/// <summary>View pressed on an item: the 3D view should turn to it.</summary>
	public Action<TerrainLibraryItem> View { get; set; } = _ => { };

	/// <param name="body">The moon or planet in the 3D view, where a file that doesn't say goes.</param>
	public TerrainLibraryCard(ShellViewModel shell, Func<string?> body)
	{
		_shell = shell;
		_body = body;
		CornerRadius = new CornerRadius(RouteBarLook.Radius);
		Background = RouteBarLook.Panel().Background;
		Padding = new Thickness(16, 12);
		Button import = new Button { Content = "Import 3D Files…" };
		import.Classes.Add("accent");
		ToolTip.SetTip(import, "Rhino (.3dm), meshes (.obj, .stl, .ply, .glb, .3mf, .off), CAD (.dxf) or points (.xyz, .csv, .las and others). Pick several at once.");
		import.Click += async (object? _, RoutedEventArgs _) => await ImportAsync();
		Button folder = new Button { Content = "Open Folder" };
		folder.Click += (object? _, RoutedEventArgs _) =>
		{
			try
			{
				Directory.CreateDirectory(TerrainLibrary.Folder);
				System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = TerrainLibrary.Folder, UseShellExecute = true });
			}
			catch (Exception ex) { Say("Couldn't open it: " + ex.Message, bad: true); }
		};
		Child = Fold.Section("terrain.library", "Library", true, false,
			Note("Saved 3D files, kept on this PC. Files exported from here carry where they came from: save them in Rhino as .3dm (the spot is kept in the document's Notes) and they go straight back. A file that doesn't say where it goes asks you - pick Same Spot as a File in the Library to put a cleaned-up file exactly where the original is."),
			new WrapPanel { Children = { Gap(import), Gap(folder) } },
			_said,
			_place,
			_list);
		Action changed = () => Dispatcher.UIThread.Post(Fill);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { TerrainLibrary.Changed += changed; Fill(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => TerrainLibrary.Changed -= changed;
	}

	internal async Task ImportAsync()
	{
		if ((TopLevel.GetTopLevel(this) ?? Window?.Invoke()) is not { } top) return;
		var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "Import 3D files",
			AllowMultiple = true,
			FileTypeFilter = new[]
			{
				new FilePickerFileType("3D files") { Patterns = ShapeReader.Extensions.Select(e => "*" + e).ToArray() },
				new FilePickerFileType("Rhino") { Patterns = new[] { "*.3dm" } }
			}
		});
		if (files.Count == 0) return;
		string? body = _body() ?? _shell.Nav.HereContainer;
		Vec3? origin = OriginOn(body);
		Say("Reading…");
		var added = new List<TerrainLibraryItem>();
		var problems = new List<string>();
		foreach (IStorageFile file in files)
		{
			try
			{
				if ((await file.GetBasicPropertiesAsync()).Size > (ulong)ShapeReader.MaxBytes) { problems.Add(file.Name + ": over 300 MB"); continue; }
				await using Stream stream = await file.OpenReadAsync();
				using var all = new MemoryStream();
				await stream.CopyToAsync(all);
				byte[] data = all.ToArray();
				string name = file.Name;
				string? unread = null;
				ShapeModel? read = await Task.Run(() => ShapeReader.Read(name, data, out unread));
				if (read == null) { problems.Add(name + ": " + unread); continue; }
				// A file that doesn't say where it goes (no Uplink frame in it), with no moon or planet picked or no spot on it:
				// ask where it goes instead of refusing it (owner, 27 Dec 2026).
				if (read.Frame?.OriginKm == null && (string.IsNullOrEmpty(read.Body ?? body) || (read.Body == null && origin == null)))
				{
					_waiting.Enqueue((name, data, read));
					continue;
				}
				var (item, problem) = TerrainLibrary.Add(name, data, body, origin, read);
				if (item != null) added.Add(item);
				if (problem != null) problems.Add(name + ": " + problem);
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { problems.Add(file.Name + ": " + ex.Message); }
		}
		string said = added.Count == 0 ? "" : added.Count == 1 ? $"Added '{added[0].Name}': {added[0].Holds}." : $"Added {added.Count} files.";
		Say((said + " " + string.Join("  ", problems)).Trim(), bad: problems.Count > 0);
		if (added.Count > 0) View(added[0]);
		AskWhere();
	}

	// ================================================================ placing a file that doesn't say where it goes

	private readonly Queue<(string Name, byte[] Data, ShapeModel Read)> _waiting = new();
	private readonly ContentControl _place = new ContentControl { Margin = new Thickness(0, 6, 0, 0) };

	/// <summary>
	/// Asks where the next waiting file goes: the moon or planet (any Uplink knows), and the spot on it - where you are in the
	/// game, its ground map's export point, a latitude and longitude, or X, Y, Z (km) - then adds it to the library there.
	/// </summary>
	private void AskWhere()
	{
		if (_waiting.Count == 0) { _place.Content = null; return; }
		var (name, data, read) = _waiting.Peek();
		var bodies = _shell.KnownBodies().Concat(_shell.Ground.Bodies()).Concat(_shell.Nav.HereContainer is string h ? new[] { h } : Array.Empty<string>())
			.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(b => NavMapNotes.BodyName(b), StringComparer.OrdinalIgnoreCase).ToList();
		if (bodies.Count == 0)
		{
			Say($"'{name}' doesn't say where it goes, and Uplink doesn't know any moons or planets yet - connect to the server once (it sends them), then import it again.", bad: true);
			_waiting.Clear();
			return;
		}
		// Round trip (owner, 28 Dec 2026): a file cleaned up in Rhino or elsewhere and saved in a format that dropped Uplink's
		// stamp can go back exactly where the original is - "Same Spot as a File in the Library". A library file whose name
		// the new one starts with ("Daymar ground-clean.obj" after "Daymar ground.3dm") is picked for you.
		var library = TerrainLibrary.All.Where(i => i.Body.Length > 0).ToList();
		string stem = Path.GetFileNameWithoutExtension(name);
		int same = library.FindIndex(i => stem.StartsWith(Path.GetFileNameWithoutExtension(i.Name), StringComparison.OrdinalIgnoreCase)
			|| Path.GetFileNameWithoutExtension(i.Name).StartsWith(stem, StringComparison.OrdinalIgnoreCase));
		string? guess = same >= 0 ? library[same].Body : _body() ?? read.Body ?? _shell.Nav.HereContainer;
		int body = Math.Max(0, bodies.FindIndex(b => string.Equals(b, guess, StringComparison.OrdinalIgnoreCase)));
		int how = same >= 0 ? 4 : 0, from = Math.Max(0, same);
		double lat = 0, lon = 0, height = 0, x = 0, y = 0, z = 0;
		var form = new ToolForm($"Where does '{name}' go?",
			same >= 0
				? $"This file doesn't say where it goes (saving it from Rhino or another program as {Path.GetExtension(name)} can drop Uplink's stamp). It looks like '{library[same].Name}', so it's set to go to the same spot - change it if not."
				: "This file doesn't say where it goes in the game. Pick the moon or planet, and where its origin (0, 0, 0) sits. Cleaned up a file Uplink exported? Pick Same Spot as a File in the Library.",
			() =>
			{
				string on = how == 4 && library.Count > 0 ? library[from].Body : bodies[body];
				Vec3? at = how switch
				{
					4 => library.Count > 0 ? (Vec3?)library[from].Origin : null,
					0 => string.Equals(_shell.Nav.HereContainer, on, StringComparison.OrdinalIgnoreCase) ? _shell.Nav.HereLocal : null,
					1 => OriginOn(on),
					2 => _shell.BodyRadiusKm(on) is double r ? Uplink.Navigation.Geodetic.ToLocal(new Uplink.Navigation.Geographic(lat, lon, height), r) : null,
					_ => new Vec3(x, y, z)
				};
				if (at is not { } o || Vec.Length(o) <= 0)
				{
					Say(how switch
					{
						0 => "Uplink doesn't see you on " + NavMapNotes.BodyName(on) + " right now - stand there with r_DisplayInfo on, or pick another way.",
						1 => NavMapNotes.BodyName(on) + " has no ground map yet - pick another way.",
						2 => "Uplink doesn't know " + NavMapNotes.BodyName(on) + "'s size yet - connect to the server, or use X, Y, Z.",
						4 => "There's no file in the library to take the spot from - pick another way.",
						_ => "X, Y, Z can't all be 0."
					}, bad: true);
					return;
				}
				_waiting.Dequeue();
				var (item, problem) = TerrainLibrary.Add(name, data, on, o, read);
				Say(item != null ? $"Added '{item.Name}' on {NavMapNotes.BodyName(on)}: {item.Holds}." : name + ": " + problem, bad: item == null);
				if (item != null) View(item);
				AskWhere();
			},
			() => { _waiting.Dequeue(); Say($"'{name}' wasn't added."); AskWhere(); })
			.Choice("Moon or Planet", bodies.Select(NavMapNotes.BodyName).ToList(), body, i => body = i)
			.Choice("Its Origin Goes", new[] { "Where I Am in the Game", "The Ground Map's Export Point", "At a Latitude and Longitude", "At X, Y, Z (km)", "Same Spot as a File in the Library" }, how, i => how = i)
			.Choice("Library File", library.Count == 0 ? new[] { "(none yet)" } : library.Select(i => $"{i.Name} · {NavMapNotes.BodyName(i.Body)}").ToList(), from, i => from = i)
			.Number("Latitude (°)", 0, -90, 90, v => lat = v, "0.######")
			.Number("Longitude (°)", 0, -180, 180, v => lon = v, "0.######")
			.Number("Height (m)", 0, -20_000, 200_000, v => height = v)
			.Number("X (km)", 0, -1e7, 1e7, v => x = v, "0.######")
			.Number("Y (km)", 0, -1e7, 1e7, v => y = v, "0.######")
			.Number("Z (km)", 0, -1e7, 1e7, v => z = v, "0.######");
		_place.Content = form;
		Say(_waiting.Count > 1 ? $"{_waiting.Count} files need a place - one at a time." : "");
	}

	/// <summary>Saves a model as any kind the player picks. Returns what to say.</summary>
	internal static async Task<(string Said, bool Bad)> SaveAsAsync(TopLevel top, string name, Func<(ShapeModel? Model, string? Problem)> read)
	{
		IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
		{
			Title = "Export as",
			SuggestedFileName = name + ".3dm",
			DefaultExtension = ".3dm",
			FileTypeChoices = ShapeWriter.Kinds.Select(k => new FilePickerFileType($"{k.Name} ({k.Ext})") { Patterns = new[] { "*" + k.Ext } }).ToArray()
		});
		if (file == null) return ("", false);
		string ext = Path.GetExtension(file.Name);
		if (ShapeWriter.Kinds.All(k => !string.Equals(k.Ext, ext, StringComparison.OrdinalIgnoreCase))) return ("End the name with one of: " + string.Join(", ", ShapeWriter.Kinds.Select(k => k.Ext)) + ".", true);
		try
		{
			var (data, problem, note) = await Task.Run(() =>
			{
				var (model, unread) = read();
				if (model == null) return ((byte[]?)null, unread, (string?)null);
				byte[]? made = ShapeWriter.Write(ext, model, out string? why, out string? left);
				return (made, why, left);
			});
			if (data == null) return ("Couldn't export: " + problem, true);
			await using Stream stream = await file.OpenWriteAsync();
			stream.SetLength(0L);
			await stream.WriteAsync(data);
			return ($"Saved {file.Name}." + (note != null ? " " + note : ""), false);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or OutOfMemoryException) { return ("Couldn't export: " + ex.Message, true); }
	}

	/// <summary>Where a file that doesn't say goes: the body's export point when its ground is mapped, else where you are.</summary>
	private Vec3? OriginOn(string? body)
	{
		if (string.IsNullOrEmpty(body)) return null;
		var grid = _shell.Ground.Grid(body);
		if (grid.Anchor != null || grid.Count > 0) return grid.Frame.OriginKm;
		if (string.Equals(_shell.Nav.HereContainer, body, StringComparison.OrdinalIgnoreCase) && _shell.Nav.HereLocal is Vec3 here) return here;
		// Another file on the same body is a better guess than nothing.
		return TerrainLibrary.All.FirstOrDefault(i => string.Equals(i.Body, body, StringComparison.OrdinalIgnoreCase))?.Origin;
	}

	/// <summary>
	/// v2.0.5: Flight Course (which doesn't show this card) borrows its messages and the "where does it go?" question.
	/// A fresh panel each time; the two are moved out of wherever they were.
	/// </summary>
	/// <summary>The window to open file pickers on when this card isn't shown (Flight Course).</summary>
	internal Func<TopLevel?>? Window;

	internal Control PlaceForm
	{
		get
		{
			foreach (Control c in new Control[] { _said, _place }) if (c.Parent is Avalonia.Controls.Panel p) p.Children.Remove(c);
			return new StackPanel { Spacing = 4, Children = { _said, _place } };
		}
	}

	/// <summary>Items whose Layers & Colors are open (kept while the list refills).</summary>
	internal static readonly HashSet<string> Open = new();

	private void Fill()
	{
		_list.Children.Clear();
		if (TerrainLibrary.All.Count == 0) { _list.Children.Add(Note("Nothing here yet.")); return; }
		foreach (TerrainLibraryItem item in TerrainLibrary.All) _list.Children.Add(Row(item));
	}

	private Control Row(TerrainLibraryItem item)
	{
		bool gone = !File.Exists(TerrainLibrary.PathOf(item));
		void Set(TerrainLibraryItem now) { if (TerrainLibrary.Update(now) is { } problem) Say("Couldn't save: " + problem, bad: true); }

		CheckBox show = new CheckBox { IsChecked = item.Shown && !gone, IsEnabled = !gone, VerticalAlignment = VerticalAlignment.Center };
		ToolTip.SetTip(show, "Show in the 3D view (when it's on the same moon or planet)");
		show.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(item with { Shown = show.IsChecked == true });
		TextBox name = new TextBox { Text = item.Name, FontSize = 12, MaxLength = 80 };
		name.LostFocus += (object? _, RoutedEventArgs _) =>
		{
			string n = (name.Text ?? "").Trim();
			if (n.Length > 0 && n != item.Name) Set(item with { Name = n });
		};
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		head.Children.Add(show);
		Grid.SetColumn(name, 1);
		head.Children.Add(name);

		ComboBox unit = new ComboBox { FontSize = 11, MinWidth = 110 };
		foreach (var (n, _) in Units) unit.Items.Add(n);
		int at = Array.FindIndex(Units, u => Math.Abs(u.M - item.UnitM) < u.M * 1e-6);
		if (at < 0) { unit.Items.Add($"{item.UnitM:0.######} m each"); at = Units.Length; }
		unit.SelectedIndex = at;
		ToolTip.SetTip(unit, "What one unit in the file is. Change it if the terrain shows far too big or small.");
		unit.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (unit.SelectedIndex >= 0 && unit.SelectedIndex < Units.Length) Set(item with { UnitM = Units[unit.SelectedIndex].M }); };
		Avalonia.Controls.Primitives.ToggleButton yUp = Toggle("Y Up", item.YUp, "Turn this on if the terrain stands on its side: some programs (and Rhino's usual .obj export) make Y the up direction", on => Set(item with { YUp = on }));

		// v2.0.5: a file in the body's own X/Y/Z stands on its side and far away when read as east/north/up.
		Avalonia.Controls.Primitives.ToggleButton bodyXyz = Toggle("Body X/Y/Z", item.BodyXyz, "Turn this on if the file's X, Y and Z are the moon's or planet's own, counted from its middle (as the game's local coordinates are) - it then stands on its side, with the pole as up, and far from where it should be. Turn it off for east, north and up from a place.", on =>
		{
			if (TerrainLibrary.Model(item) is not { } m || m.Middle() is not Vec3 mid) { Say("That file can't be read any more.", bad: true); return; }
			if (!on) { Set(item with { BodyXyz = false }); return; }
			double unitM = TerrainLibrary.RadiusOf?.Invoke(item.Body) is double r && m.BodyUnit(r, item.UnitM) is double u ? u : item.UnitM;
			Vec3 at = Vec.Scale(mid, unitM / 1000.0);
			TerrainLibraryItem moved = item with { BodyXyz = true, YUp = false, UnitM = unitM, OriginX = at.X, OriginY = at.Y, OriginZ = at.Z };
			Set(moved);
			View(moved);
		});
		yUp.IsEnabled = !item.BodyXyz;

		Button view = Small("View", "Show it and turn the 3D view to it", () =>
		{
			if (!item.Shown) Set(item with { Shown = true });
			View(item);
		});
		view.IsEnabled = !gone;
		Button here = Small("Place Here", "Put the file's 0,0,0 where you are in the game now", () =>
		{
			if (_shell.Nav.HereContainer is not string body || _shell.Nav.HereLocal is not Vec3 me) { Say("Co-Driver doesn't know where you are yet.", bad: true); return; }
			TerrainLibraryItem moved = item with { Body = body, BodyXyz = false, OriginX = me.X, OriginY = me.Y, OriginZ = me.Z };
			Set(moved);
			View(moved);
		});
		Button export = Small("Export…", "Save it as another kind of file: Rhino, OBJ, DXF, STL, PLY, GLB, or points (XYZ, CSV)", async () =>
		{
			if ((TopLevel.GetTopLevel(this) ?? Window?.Invoke()) is not { } top) return;
			var (said, bad) = await SaveAsAsync(top, item.Name, () => (TerrainLibrary.Whole(item, out string? why), why));
			if (said.Length > 0) Say(said, bad);
		});
		export.IsEnabled = !gone;
		bool sure = _sure == item.Id;
		Button remove = Small(sure ? "Really remove?" : "Remove", "Deletes the library's copy. The file you imported isn't touched.", () =>
		{
			if (_sure != item.Id) { _sure = item.Id; Fill(); return; }
			_sure = null;
			if (TerrainLibrary.Remove(item) is { } problem) Say("Removed, but: " + problem, bad: true);
		});

		StackPanel body = new StackPanel { Spacing = 4, Children =
		{
			head,
			Note(gone ? "The file is missing from the library's folder." : $"{Path.GetExtension(item.File).TrimStart('.').ToUpperInvariant()} · {_shell.BodyNameOf(item.Body)} · {item.Holds}"),
			new WrapPanel { Children = { Gap(view), Gap(here), Gap(export), Gap(remove) } },
			new WrapPanel { Children = { Gap(unit), Gap(yUp), Gap(bodyXyz) } }
		} };
		// v2.0.5: like a CAD xref - kinds and layers on or off, colors, transparency.
		bool open = Open.Contains(item.Id);
		Button xref = Small(open ? "Layers & Colors ▴" : "Layers & Colors ▾", "Show or hide its surfaces, lines, points and layers, color them, and make it see-through", () =>
		{
			if (!Open.Add(item.Id)) Open.Remove(item.Id);
			Fill();
		});
		xref.IsEnabled = !gone;
		body.Children.Add(xref);
		if (open && !gone) body.Children.Add(TerrainXref.For(item, now => Dispatcher.UIThread.Post(() => Set(now))));
		if (item.Notes.Length > 0) body.Children.Add(Note(item.Notes));
		return new Border { Background = new SolidColorBrush(Color.FromArgb(18, 207, 233, 245)), CornerRadius = new CornerRadius(4), Padding = new Thickness(8, 6), Child = body };
	}

	private void Say(string text, bool bad = false)
	{
		_said.Text = text;
		_said.Foreground = bad ? Bad : Good;
		_said.IsVisible = text.Length > 0;
	}

	private static Avalonia.Controls.Primitives.ToggleButton Toggle(string text, bool on, string tip, Action<bool> set)
	{
		var b = new Avalonia.Controls.Primitives.ToggleButton { Content = text, IsChecked = on, FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(b, tip);
		b.IsCheckedChanged += (object? _, RoutedEventArgs _) => set(b.IsChecked == true);
		return b;
	}

	private static Button Small(string text, string tip, Action click)
	{
		Button b = new Button { Content = text, FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(b, tip);
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	private static TextBlock Note(string text) => new TextBlock { Text = text, FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap };

	private static Control Gap(Control c) { c.Margin = new Thickness(0, 0, 8, 4); return c; }
}
