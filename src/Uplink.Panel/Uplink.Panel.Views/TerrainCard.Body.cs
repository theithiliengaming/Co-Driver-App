using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Terrain;

namespace Uplink.Panel.Views;

/// <summary>
/// After v2.0.6 (owner, 29 Dec 2026): "I want to define where I am building a map and then import terrain that is mapped to
/// that planet." Maps ▸ 3D (Terrain) starts with one card: pick the moon or planet (any Uplink knows, not only those with
/// something on them), see what's kept for it - ground map, captures, marks, library files - clear any of them or start
/// it over, and import terrain to it. Every other card works on the moon or planet picked here.
/// </summary>
public sealed partial class TerrainCard
{
	/// <summary>Moons and planets with something on them (marked ● in the list). Shared: the data is.</summary>
	private static readonly HashSet<string> WithData = new(StringComparer.OrdinalIgnoreCase);
	private readonly StackPanel _contents = new StackPanel { Spacing = 4 };
	private readonly TextBlock _bodySaid = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap };
	private readonly Button _importTo = new Button { Content = "⇩ Import Terrain…" };
	private string _contentsKey = "";
	private string? _sureOf;
	private Border? _bodyCard;
	private IReadOnlyList<(string Path, TerrainLayer Layer)>? _allCaptures;

	/// <summary>True once the moon or planet was picked by hand: the 3D view then shows it even with nothing on it yet.</summary>
	internal bool PickedByHand { get; private set; }

	/// <summary>The "Where You're Mapping" card, for the top of the side panel.</summary>
	internal Control BodyCard => _bodyCard ??= MakeBodyCard();

	private Border MakeBodyCard()
	{
		_importTo.Classes.Add("accent");
		ToolTip.SetTip(_importTo, "Bring points onto this moon or planet: a capture (.terrain.json), a ground map (.ground.json) or a points file (.xyz, .csv, .txt, .pts). Each becomes a capture under Saved Terrain and joins this ground map, as if you'd mapped it yourself. A file mapped to another moon or planet is turned away.");
		_importTo.Click += async (object? _, RoutedEventArgs _) => await ImportToBodyAsync();
		_body.MinWidth = 220;
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel
		{
			Spacing = 8,
			Children =
			{
				new TextBlock { Text = "Where You're Mapping", Classes = { "section" } },
				Note("Pick the moon or planet you're building a map of. Everything on this page - the 3D view, captures, marks, imports, exports and Save to Library - is for this one. ● means something is already kept for it."),
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { new TextBlock { Text = "Map of", VerticalAlignment = VerticalAlignment.Center }, _body } },
				new WrapPanel { Children = { Gap(_importTo) } },
				new TextBlock { Text = "Kept for This Moon or Planet", FontSize = 11, Foreground = Muted, Margin = new Thickness(0, 4, 0, 0) },
				_contents,
				_bodySaid
			}
		};
		return card;
	}

	/// <summary>Rebuilds the list of what's kept for the picked body, when it changed (it's checked every second).</summary>
	private void FillContents(bool force = false)
	{
		if (_bodyCard == null) return;
		string? body = ChosenBody;
		_importTo.Content = body != null ? "⇩ Import Terrain to " + _shell.BodyNameOf(body) + "…" : "⇩ Import Terrain…";
		_importTo.IsEnabled = body != null;
		if (body == null)
		{
			if (_contentsKey == "") return;
			_contentsKey = "";
			_contents.Children.Clear();
			_contents.Children.Add(Note("No moons or planets known yet - connect to the server once (it sends them), or stand on one in the game."));
			return;
		}
		int cells = _shell.Ground.Grid(body).Count;
		var captures = (_allCaptures ??= TerrainStore.All()).Where(t => string.Equals(t.Layer.Container, body, StringComparison.OrdinalIgnoreCase)).ToList();
		int points = captures.Sum(t => t.Layer.Samples.Count);
		int marks = TerrainMarks.On(body).Count(), features = TerrainFeatures.On(body).Count();
		var library = TerrainLibrary.All.Where(i => string.Equals(i.Body, body, StringComparison.OrdinalIgnoreCase)).ToList();
		string key = $"{body}|{cells}|{captures.Count}|{points}|{marks}|{features}|{library.Count}|{_sureOf}";
		if (!force && key == _contentsKey) return;
		_contentsKey = key;
		_contents.Children.Clear();
		string name = _shell.BodyNameOf(body);
		_contents.Children.Add(Kept("ground", "Ground map", cells > 0 ? $"{cells:N0} cells of 10 m" : "empty",
			"Uplink's running map of " + name + ": every 10 m of ground you've driven, captured or imported, averaged into one. The live mesh (green) is built from it. Clearing it doesn't delete your captures or library files.",
			cells > 0, () => _shell.Ground.Clear(body)));
		_contents.Children.Add(Kept("captures", "Captures", captures.Count > 0 ? $"{captures.Count:N0} · {points:N0} points" : "none",
			"Your terrain captures and imported points on " + name + " (Saved Terrain below): the points themselves, each a file of its own. Clearing them deletes those files; points they already added to the ground map stay there until you clear it too.",
			captures.Count > 0, () => { foreach (var (path, layer) in captures) { TerrainStore.Hidden.Remove(layer.Id); TerrainStore.Delete(path); } }));
		_contents.Children.Add(Kept("marks", "Marks and features", marks + features > 0 ? $"{marks:N0} marks · {features:N0} features" : "none",
			"Mark My Location spots and the ridges, valleys and other features made from them, on " + name + ".",
			marks + features > 0, () =>
			{
				TerrainMarks.RemoveMany(TerrainMarks.On(body).Select(m => m.Id).ToList());
				foreach (string id in TerrainFeatures.On(body).Select(f => f.Id).ToList()) TerrainFeatures.Remove(id);
				Picked.Clear();
			}));
		_contents.Children.Add(Kept("library", "Library files (backgrounds)", library.Count > 0 ? $"{library.Count:N0}" : "none",
			"Meshes and points saved to the library on " + name + " - what Save to Library makes, and Rhino, mesh and CAD files you imported. Flight Course shows them under a course (Backgrounds). Clearing them deletes the library's copies, not your original files.",
			library.Count > 0, () => { foreach (TerrainLibraryItem i in library) TerrainLibrary.Remove(i); }));
		bool any = cells > 0 || captures.Count > 0 || marks + features > 0 || library.Count > 0;
		Button reset = Sure("all", "Start " + name + " Over…", "Clear everything above for " + name + ", to build its map again from scratch. Other moons and planets are left alone.", () =>
		{
			_shell.Ground.Clear(body);
			foreach (var (path, layer) in captures) { TerrainStore.Hidden.Remove(layer.Id); TerrainStore.Delete(path); }
			TerrainMarks.RemoveMany(TerrainMarks.On(body).Select(m => m.Id).ToList());
			foreach (string id in TerrainFeatures.On(body).Select(f => f.Id).ToList()) TerrainFeatures.Remove(id);
			Picked.Clear();
			foreach (TerrainLibraryItem i in library) TerrainLibrary.Remove(i);
		}, "Started " + name + " over - nothing is kept for it now.");
		reset.IsEnabled = any;
		_contents.Children.Add(new WrapPanel { Margin = new Thickness(0, 4, 0, 0), Children = { Gap(reset) } });
	}

	/// <summary>One row: what it is, how much, and its Clear button (asks once more before it deletes).</summary>
	private Control Kept(string id, string what, string amount, string tip, bool has, Action clear)
	{
		Button b = Sure(id, "Clear", "Delete the " + what.ToLowerInvariant() + " kept for this moon or planet", clear, "Cleared the " + what.ToLowerInvariant() + ".");
		b.IsEnabled = has;
		var row = new DockPanel { LastChildFill = true };
		DockPanel.SetDock(b, Dock.Right);
		row.Children.Add(b);
		row.Children.Add(new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { new TextBlock { Text = what, FontSize = 12, FontWeight = FontWeight.SemiBold }, new TextBlock { Text = amount, FontSize = 12, Foreground = Muted } }
		});
		ToolTip.SetTip(row, tip);
		return new Border { Background = new SolidColorBrush(Color.FromArgb(18, 207, 233, 245)), CornerRadius = new CornerRadius(4), Padding = new Thickness(8, 4), Child = row };
	}

	/// <summary>A button that deletes on its second press ("Really clear?"); any other press of one starts over.</summary>
	private Button Sure(string id, string text, string tip, Action act, string done)
	{
		bool asking = _sureOf == id;
		Button b = new Button { Content = asking ? "Really? It can't be undone" : text, FontSize = 11, Padding = new Thickness(6, 2) };
		if (asking) b.Classes.Add("danger");
		ToolTip.SetTip(b, tip);
		b.Click += (object? _, RoutedEventArgs _) =>
		{
			if (_sureOf != id) { _sureOf = id; FillContents(force: true); return; }
			_sureOf = null;
			act();
			AfterChange(done, bad: false);
		};
		return b;
	}

	private void AfterChange(string said, bool bad)
	{
		FillSaved();
		FillMarks();
		FillBodies();
		ShowMap();
		FillContents(force: true);
		Rebuild?.Invoke();
		_redraw();
		_bodySaid.Text = said;
		_bodySaid.Foreground = bad ? Bad : Good;
		Say(said, bad);
	}

	// ───────────────────────── import to the picked body

	private async System.Threading.Tasks.Task ImportToBodyAsync()
	{
		if (ChosenBody is not string body) { AfterChange("Pick the moon or planet under Map of first.", bad: true); return; }
		if (TopLevel.GetTopLevel(this) is not { } top) return;
		try
		{
			var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Import terrain to " + _shell.BodyNameOf(body),
				AllowMultiple = true,
				FileTypeFilter = new[]
				{
					new FilePickerFileType("Terrain and points") { Patterns = new[] { "*.terrain.json", "*.ground.json", "*.json", "*.xyz", "*.csv", "*.txt", "*.pts", "*.asc" } }
				}
			});
			if (files.Count == 0) return;
			var said = new List<string>();
			bool anyBad = false;
			foreach (IStorageFile f in files)
			{
				await using System.IO.Stream stream = await f.OpenReadAsync();
				using var mem = new System.IO.MemoryStream();
				await stream.CopyToAsync(mem);
				var (text, bad) = ImportOne(f.Name, mem.ToArray(), body);
				said.Add(text);
				anyBad |= bad;
			}
			AfterChange(string.Join(" ", said), anyBad);
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or NotSupportedException) { AfterChange("Could not import: " + ex.Message, bad: true); }
	}

	/// <summary>One file onto <paramref name="body"/>: what happened, and whether it went wrong.</summary>
	private (string Said, bool Bad) ImportOne(string file, byte[] data, string body)
	{
		string name = _shell.BodyNameOf(body);
		string Elsewhere(string other) => $"'{file}' is mapped to {_shell.BodyNameOf(other)}, not {name} - pick {_shell.BodyNameOf(other)} under Map of to import it there.";
		if (file.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
		{
			string json = System.Text.Encoding.UTF8.GetString(data);
			if (TerrainStore.Parse(json) is { Samples.Count: > 0 } layer)
			{
				if (layer.Container.Length > 0 && !string.Equals(layer.Container, body, StringComparison.OrdinalIgnoreCase)) return (Elsewhere(layer.Container), true);
				return KeepCapture(layer with { Id = Guid.NewGuid().ToString("N"), Container = body }, file);
			}
			string? container = null;
			try
			{
				using JsonDocument doc = JsonDocument.Parse(json);
				if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("container", out JsonElement c) && doc.RootElement.TryGetProperty("cells", out _))
					container = c.GetString();
			}
			catch (JsonException) { }
			if (container == null) return ($"'{file}' isn't a capture or a ground map.", true);
			if (!string.Equals(container, body, StringComparison.OrdinalIgnoreCase)) return (Elsewhere(container), true);
			return _shell.Ground.Import(json) is string problem ? (problem, true) : ($"Added '{file}' to {name}'s ground map.", false);
		}
		// A points file: placed by its own header (Uplink's Points (.xyz) export), or by the body's own X, Y, Z from its middle.
		ShapeModel? model = ShapeReader.Read(file, data, out string? why);
		if (model == null) return ($"Couldn't read '{file}': {why}", true);
		if (model.Body is string on && on.Length > 0 && !string.Equals(on, body, StringComparison.OrdinalIgnoreCase)) return (Elsewhere(on), true);
		List<Vec3> pts = model.Points.Count > 0 ? model.Points : model.AllPoints().ToList();
		if (pts.Count == 0) return ($"'{file}' has no points.", true);
		double unitM = model.UnitM ?? 1;
		List<Vec3> km;
		if (model.Frame is GroundFrame fr)
			km = pts.Select(p => Vec.Add(fr.OriginKm, Vec.Scale(Vec.Add(Vec.Add(Vec.Scale(fr.East, p.X), Vec.Scale(fr.North, p.Y)), Vec.Scale(fr.Up, p.Z)), unitM / 1000.0))).ToList();
		else if (_shell.BodyRadiusKm(body) is double r && model.BodyUnit(r, unitM) is double u)
			km = pts.Select(p => Vec.Scale(p, u / 1000.0)).ToList();
		else
			return ($"'{file}' doesn't say where on {name} its points are. Points files from Uplink's Points (.xyz) export, or holding {name}'s own X, Y, Z (from its middle), can be imported.", true);
		// Points from a file may hold flown ground (game telemetry), so they're kept as flown: on this PC, left out of shared files.
		var capture = new TerrainLayer
		{
			Name = System.IO.Path.GetFileNameWithoutExtension(file),
			Container = body,
			Source = TerrainSource.Flown,
			Samples = km.Select((p, i) => new[] { p.X, p.Y, p.Z, i * 1000.0 }).ToList(),
			Notes = "Imported from the points file " + file + "."
		};
		return KeepCapture(capture, file);
	}

	private (string, bool) KeepCapture(TerrainLayer layer, string file)
	{
		var (path, problem) = TerrainStore.Save(layer);
		if (path == null) return ($"Couldn't keep '{file}': {problem}", true);
		_shell.Ground.AddCapture(layer);
		return ($"Imported '{file}' - {layer.Samples.Count:N0} points - as a capture on {_shell.BodyNameOf(layer.Container)}, added to its ground map.", false);
	}
}
