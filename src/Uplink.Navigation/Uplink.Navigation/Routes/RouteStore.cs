using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Navigation;

/// <summary>
/// The racer's route layers: one file each in a "routes" folder next to the app, plus which layer is
/// the active overlay and whether the mark key adds to it. Tracks (maps) are never touched.
/// </summary>
public sealed class RouteStore
{
	private const string SettingsFile = "routes-settings.json";

	private readonly object _gate = new();

	private readonly Dictionary<Guid, RouteLayer> _layers = new();

	/// <summary>
	/// Each route's file, wherever it is on the PC. A route's first Save picks it (Save As); Import links a file where
	/// it is. Routes in the routes folder are picked up too.
	/// </summary>
	private readonly Dictionary<Guid, string> _paths = new();

	/// <summary>Linked files outside the routes folder (kept in routes-settings.json as "files").</summary>
	private readonly List<string> _links = new();

	/// <summary>Each file's last-written time when read or written, to notice when it changes on disk.</summary>
	private readonly Dictionary<string, DateTime> _stamps = new(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<Guid> _missing = new();

	private IReadOnlyList<RouteTarget> _activeTargets = Array.Empty<RouteTarget>();

	public RouteStore(string? folder = null)
	{
		Folder = folder ?? Path.Combine(Uplink.Contracts.UserData.Folder, "routes");
	}

	public string Folder { get; }

	public Guid? ActiveId { get; private set; }

	/// <summary>Whether the mark key adds the current position to the active route (instead of saved places).</summary>
	public bool MarkIntoActive { get; private set; } = true;

	/// <summary>Which route points are drawn bright while driving; the rest are faded.</summary>
	public RouteFocus Focus { get; private set; } = RouteFocus.NextAndNear;

	/// <summary>With <see cref="RouteFocus.NextAndNear"/>: points closer than this (km) are bright too.</summary>
	public double FocusKm { get; private set; } = 4.0;

	/// <summary>
	/// Short marker labels: just the point's number and distance above its icon. The name, heading and
	/// note go in the overlay's top banner instead.
	/// </summary>
	public bool ShortLabels { get; private set; }

	/// <summary>The route bar's turn card (which way to the next point) is shown while a route is followed.</summary>
	public bool TurnShown { get; private set; } = true;

	/// <summary>The route bar's notes panel (next point's name, distance, heading, its note from close by) is shown while a route is followed.</summary>
	public bool NotesShown { get; private set; } = true;

	/// <summary>The whole route bar on or off (the show/hide key); its three panels keep their own switches.</summary>
	public bool BarShown { get; private set; } = true;

	/// <summary>The race position section (place in the field, from the server during a live event) on the left of the route bar.</summary>
	public bool PlaceShown { get; private set; } = true;

	/// <summary>Which side of the game window the route bar lines up with (default: centre).</summary>
	public RouteBarAnchor BarAnchor { get; private set; } = RouteBarAnchor.Centre;

	/// <summary>Sideways offset of the route bar, pixels. Centre: + right / − left. Left or Right: gap from that edge, inwards.</summary>
	public int BarOffsetX { get; private set; }

	/// <summary>Gap between the top of the game window and the route bar, pixels.</summary>
	public int BarPadTop { get; private set; } = DefaultBarPadTop;

	public const int DefaultBarPadTop = 40;

	/// <summary>Settings ▸ NAV MAP: the heading-up map of the route.</summary>
	public NavMapSettings NavMap { get; private set; } = NavMapSettings.Default;

	public void SetNavMap(NavMapSettings settings)
	{
		lock (_gate)
		{
			NavMap = settings.Clamped();
			WriteSettings();
		}
		Changed?.Invoke();
	}

	/// <summary>How bright each marker is drawn while driving.</summary>
	public MarkerBrightness Brightness { get; private set; } = MarkerBrightness.Default;

	/// <summary>Size of the turn arrow panel (0.5 to 3).</summary>
	public double TurnScale { get; private set; } = 1.0;

	/// <summary>Hotkey that shows or hides the turn arrow panel. Empty: none.</summary>
	public string TurnKey { get; private set; } = "Ctrl+Shift+F8";

	/// <summary>Hotkey that moves the NEXT point on by one, e.g. "Ctrl+F11". Empty: none.</summary>
	public string NextKey { get; private set; } = RouteHotkeys.DefaultNext;

	/// <summary>Hotkey that moves the NEXT point back by one, e.g. "Ctrl+Shift+F11". Empty: none.</summary>
	public string PreviousKey { get; private set; } = RouteHotkeys.DefaultPrevious;

	public IReadOnlyList<string> LoadProblems { get; private set; } = Array.Empty<string>();

	/// <summary>Raised after any change, on the thread that made it.</summary>
	public event Action? Changed;

	public IReadOnlyList<RouteLayer> All
	{
		get
		{
			lock (_gate)
				return _layers.Values.OrderBy(l => l.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
		}
	}

	public RouteLayer? Find(Guid id)
	{
		lock (_gate)
			return _layers.GetValueOrDefault(id);
	}

	public RouteLayer? Active
	{
		get
		{
			lock (_gate)
				return ActiveId is { } id ? _layers.GetValueOrDefault(id) : null;
		}
	}

	/// <summary>The active layer's points, ready to draw. Rebuilt on every change, so cheap to read every frame.</summary>
	public IReadOnlyList<RouteTarget> ActiveTargets
	{
		get
		{
			lock (_gate)
				return _activeTargets;
		}
	}

	/// <summary>Works out the overlay layer's targets again (Nav Map ▸ Rebuild map from route). Keeps unsaved edits.</summary>
	public void RebuildActive()
	{
		lock (_gate)
			RebuildTargets();
		Changed?.Invoke();
	}

	public void Load()
	{
		var problems = new List<string>();
		lock (_gate)
		{
			_layers.Clear();
			_paths.Clear();
			_stamps.Clear();
			_missing.Clear();
			_links.Clear();
			ReadSettings();
			var files = new List<string>();
			if (Directory.Exists(Folder)) files.AddRange(Directory.EnumerateFiles(Folder, "*" + RouteFile.Extension));
			files.AddRange(_links.Where(l => !files.Any(f => SamePath(f, l))));
			foreach (var file in files)
			{
				if (!File.Exists(file))
				{
					problems.Add($"{Path.GetFileName(file)}: the file isn't there any more ({file})");
					continue;
				}
				try
				{
					var bytes = File.ReadAllBytes(file);
					if (RouteFile.TryRead(bytes, out var layer, out var problem) && layer != null)
					{
						if (!_layers.TryAdd(layer.Id, layer))
							problems.Add($"{Path.GetFileName(file)}: a second file for route '{layer.Name}' - left out");
						else { _paths[layer.Id] = file; _stamps[file] = File.GetLastWriteTimeUtc(file); }
					}
					else
					{
						problems.Add($"{Path.GetFileName(file)}: {problem}");
					}
				}
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
				{
					problems.Add($"{Path.GetFileName(file)}: {ex.Message}");
				}
			}
			if (ActiveId is { } id && !_layers.ContainsKey(id)) ActiveId = null;
			RebuildTargets();
		}
		LoadProblems = problems;
		Changed?.Invoke();
	}

	public RouteLayer Create(string name, Guid? forMapId, string forMapName, string container, bool save = true)
	{
		var layer = new RouteLayer
		{
			Name = RouteLayer.Trimmed(string.IsNullOrWhiteSpace(name) ? "My route" : name),
			ForMapId = forMapId,
			ForMapName = forMapName ?? "",
			Container = container ?? "",
		};
		if (save) Save(layer, out _);
		else AddUnsaved(layer);
		return layer;
	}

	/// <summary>Writes the layer's file (adding it to the store if new). Null problem on success.</summary>
	private readonly Dictionary<Guid, string> _insertAfter = new();

	/// <summary>
	/// Where the next marked point goes in a route: null = at the end (the default), "" = at the start, otherwise
	/// straight after that point. Kept while Uplink runs; after each mark it moves on to the new point, so marks in a
	/// row stay in the order they were made.
	/// </summary>
	/// <summary>
	/// "Re-log": the point the next mark key press moves to where you are (instead of adding a new point), to give a
	/// point placed on the Route Map its real height. Null when nothing is waiting.
	/// </summary>
	public (Guid Layer, string Point)? Relog { get; private set; }

	public void SetRelog(Guid layer, string pointId)
	{
		Relog = (layer, pointId);
		Changed?.Invoke();
	}

	public void ClearRelog()
	{
		if (Relog == null) return;
		Relog = null;
		Changed?.Invoke();
	}

	public string? InsertAfter(Guid layerId)
	{
		lock (_gate)
			return _insertAfter.TryGetValue(layerId, out var after) ? after : null;
	}

	public void SetInsertAfter(Guid layerId, string? afterId)
	{
		lock (_gate)
		{
			if (afterId == null) _insertAfter.Remove(layerId);
			else _insertAfter[layerId] = afterId;
		}
		Changed?.Invoke();
	}

	/// <summary>Puts a just-marked point (at the end of the list) where <see cref="InsertAfter"/> says, and moves the insert position on to it.</summary>
	public void PlaceMarked(RouteLayer layer, RoutePoint point)
	{
		string? after;
		lock (_gate)
			after = _insertAfter.TryGetValue(layer.Id, out var a) ? a : null;
		if (after == null) return;
		if (after.Length > 0 && layer.IndexOf(after) < 0)
		{
			lock (_gate) _insertAfter.Remove(layer.Id);
			return;
		}
		layer.MoveAfter(point.Id, after);
		lock (_gate) _insertAfter[layer.Id] = point.Id;
	}

	/// <summary>
	/// On (the default): every edit in My Routes is written to the route file at once. Off: edits change the route on
	/// the HUD straight away but stay unsaved until Save route (or Discard changes).
	/// </summary>
	public bool AutoSave { get; private set; } = true;

	private readonly HashSet<Guid> _unsaved = new();

	/// <summary>Raised when a route gains or loses unsaved edits.</summary>
	public event Action? UnsavedChanged;

	public bool HasUnsaved(Guid id)
	{
		lock (_gate)
			return _unsaved.Contains(id);
	}

	public IReadOnlyList<RouteLayer> Unsaved
	{
		get
		{
			lock (_gate)
				return _unsaved.Where(_layers.ContainsKey).Select(id => _layers[id]).ToList();
		}
	}

	public void SetAutoSave(bool on)
	{
		lock (_gate)
		{
			AutoSave = on;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	/// <summary>An edit made in My Routes: saved at once with <see cref="AutoSave"/> on, otherwise kept as unsaved.</summary>
	public bool Edited(RouteLayer layer, out string? problem)
	{
		if (AutoSave) return Save(layer, out problem);
		lock (_gate)
		{
			_layers[layer.Id] = layer;
			_unsaved.Add(layer.Id);
			RebuildTargets();
		}
		problem = null;
		UnsavedChanged?.Invoke();
		Changed?.Invoke();
		return true;
	}

	/// <summary>Drops a route's unsaved edits: reads it back from its file.</summary>
	public bool Revert(Guid id, out string? problem)
	{
		var path = PathOf(id);
		if (!File.Exists(path))
		{
			problem = "this route has never been saved, so there is nothing to go back to";
			return false;
		}
		try
		{
			if (!RouteFile.TryRead(File.ReadAllBytes(path), out var layer, out problem) || layer == null) return false;
			lock (_gate)
			{
				_layers[id] = layer;
				_unsaved.Remove(id);
				RebuildTargets();
			}
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			problem = "could not read the route back: " + ex.Message;
			return false;
		}
		problem = null;
		UnsavedChanged?.Invoke();
		Changed?.Invoke();
		return true;
	}

	public bool Save(RouteLayer layer, out string? problem)
	{
		layer.Name = RouteLayer.Trimmed(layer.Name);
		if (layer.Name.Length == 0) layer.Name = "My route";
		layer.UpdatedUtc = DateTime.UtcNow;
		try
		{
			// Saved to its own file, wherever that is. A route never saved before goes in the routes folder, named like
			// its export (the app asks where first - see SaveAs). An older file in the routes folder named by its id is
			// renamed after the route.
			string path;
			string? old = null;
			lock (_gate)
			{
				if (_paths.TryGetValue(layer.Id, out var linked) && !IsLegacyName(linked, layer.Id)) path = linked;
				else { old = _paths.GetValueOrDefault(layer.Id); path = NamedPath(layer); }
			}
			WriteFile(path, layer);
			if (old != null && !SamePath(old, path) && File.Exists(old)) File.Delete(old);
			lock (_gate) { _paths[layer.Id] = path; _missing.Remove(layer.Id); }
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			problem = "could not save the route: " + ex.Message;
			return false;
		}
		bool wasUnsaved;
		lock (_gate)
		{
			_layers[layer.Id] = layer;
			wasUnsaved = _unsaved.Remove(layer.Id);
			RebuildTargets();
		}
		problem = null;
		if (wasUnsaved) UnsavedChanged?.Invoke();
		Changed?.Invoke();
		return true;
	}

	/// <summary>
	/// A route's first save (or Save As): writes it to <paramref name="path"/>, which becomes its file from now on, and
	/// keeps it in My Routes.
	/// </summary>
	public bool SaveAs(RouteLayer layer, string path, out string? problem)
	{
		layer.Name = RouteLayer.Trimmed(layer.Name);
		if (layer.Name.Length == 0) layer.Name = "My route";
		layer.UpdatedUtc = DateTime.UtcNow;
		try
		{
			path = Path.GetFullPath(path);
			WriteFile(path, layer);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
		{
			problem = "could not save the route: " + ex.Message;
			return false;
		}
		bool wasUnsaved;
		lock (_gate)
		{
			_paths[layer.Id] = path;
			_missing.Remove(layer.Id);
			if (!InFolder(path) && !_links.Any(l => SamePath(l, path))) _links.Add(path);
			_layers[layer.Id] = layer;
			wasUnsaved = _unsaved.Remove(layer.Id);
			WriteSettings();
			RebuildTargets();
		}
		problem = null;
		if (wasUnsaved) UnsavedChanged?.Invoke();
		Changed?.Invoke();
		return true;
	}

	/// <summary>
	/// Import: links a route file where it is (no copy) and keeps it in My Routes; its saves go back to that file. A
	/// route with the same id is replaced by this file's (<paramref name="replaced"/>).
	/// </summary>
	public bool Link(string path, out RouteLayer? layer, out bool replaced, out string? problem)
	{
		replaced = false;
		layer = null;
		try
		{
			path = Path.GetFullPath(path);
			if (!RouteFile.TryRead(File.ReadAllBytes(path), out layer, out problem) || layer == null) return false;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
		{
			problem = "could not read the file: " + ex.Message;
			return false;
		}
		lock (_gate)
		{
			replaced = _layers.ContainsKey(layer.Id);
			if (replaced && _paths.TryGetValue(layer.Id, out var was) && !SamePath(was, path)) _links.RemoveAll(l => SamePath(l, was));
			_layers[layer.Id] = layer;
			_paths[layer.Id] = path;
			_stamps[path] = File.GetLastWriteTimeUtc(path);
			_missing.Remove(layer.Id);
			_unsaved.Remove(layer.Id);
			if (!InFolder(path) && !_links.Any(l => SamePath(l, path))) _links.Add(path);
			WriteSettings();
			RebuildTargets();
		}
		problem = null;
		UnsavedChanged?.Invoke();
		Changed?.Invoke();
		return true;
	}

	/// <summary>Takes a route off My Routes without touching its file (unsaved edits are dropped).</summary>
	public void Unlink(Guid id)
	{
		lock (_gate)
		{
			if (_paths.TryGetValue(id, out var path)) _links.RemoveAll(l => SamePath(l, path));
			_layers.Remove(id);
			_paths.Remove(id);
			_unsaved.Remove(id);
			_missing.Remove(id);
			if (ActiveId == id) ActiveId = null;
			WriteSettings();
			RebuildTargets();
		}
		UnsavedChanged?.Invoke();
		Changed?.Invoke();
	}

	/// <summary>Adds a route made in the app; it has no file until its first Save (Save As).</summary>
	public void AddUnsaved(RouteLayer layer)
	{
		lock (_gate)
		{
			_layers[layer.Id] = layer;
			_unsaved.Add(layer.Id);
			RebuildTargets();
		}
		UnsavedChanged?.Invoke();
		Changed?.Invoke();
	}

	/// <summary>The route's file is gone (moved or deleted outside the app).</summary>
	public bool IsMissing(Guid id)
	{
		lock (_gate)
			return _missing.Contains(id);
	}

	/// <summary>
	/// Looks at the route files on disk: a file changed by something else is read again (unless the route has unsaved
	/// edits here), a new file in the routes folder is added, and a file that's gone is marked missing. Returns true
	/// when anything changed. Cheap enough to call every couple of seconds.
	/// </summary>
	public bool CheckFiles()
	{
		bool changed = false;
		var reload = new List<(Guid Id, string Path)>();
		var fresh = new List<string>();
		lock (_gate)
		{
			foreach (var (id, path) in _paths.ToList())
			{
				if (!File.Exists(path))
				{
					if (_missing.Add(id)) changed = true;
					continue;
				}
				if (_missing.Remove(id)) changed = true;
				DateTime at;
				try { at = File.GetLastWriteTimeUtc(path); }
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { continue; }
				if (_stamps.TryGetValue(path, out var seen) && at <= seen) continue;
				_stamps[path] = at;
				if (!_unsaved.Contains(id)) reload.Add((id, path));
			}
			if (Directory.Exists(Folder))
				foreach (var file in Directory.EnumerateFiles(Folder, "*" + RouteFile.Extension))
					if (!_paths.Values.Any(p => SamePath(p, file)) && !_stamps.ContainsKey(file)) fresh.Add(file);
		}
		foreach (var (id, path) in reload)
		{
			try
			{
				if (!RouteFile.TryRead(File.ReadAllBytes(path), out var layer, out _) || layer == null || layer.Id != id) continue;
				lock (_gate) { _layers[id] = layer; RebuildTargets(); }
				changed = true;
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		}
		foreach (var file in fresh)
		{
			try
			{
				lock (_gate) _stamps[file] = File.GetLastWriteTimeUtc(file);
				if (!RouteFile.TryRead(File.ReadAllBytes(file), out var layer, out _) || layer == null) continue;
				lock (_gate)
				{
					if (_layers.ContainsKey(layer.Id)) continue;
					_layers[layer.Id] = layer;
					_paths[layer.Id] = file;
				}
				changed = true;
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		}
		if (changed) Changed?.Invoke();
		return changed;
	}

	private void WriteFile(string path, RouteLayer layer)
	{
		var dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
		var temp = path + ".tmp";
		File.WriteAllBytes(temp, RouteFile.Write(layer));
		File.Move(temp, path, overwrite: true);
		lock (_gate) _stamps[path] = File.GetLastWriteTimeUtc(path);
	}

	private static bool SamePath(string a, string b)
	{
		try { return string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase); }
		catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return false; }
	}

	private bool InFolder(string path)
	{
		try { return SamePath(Path.GetDirectoryName(Path.GetFullPath(path)) ?? "", Folder); }
		catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return false; }
	}

	/// <summary>An older file in the routes folder named by the route's id (renamed after the route on its next save).</summary>
	private bool IsLegacyName(string path, Guid id) =>
		InFolder(path) && string.Equals(Path.GetFileName(path), id.ToString("N") + RouteFile.Extension, StringComparison.OrdinalIgnoreCase);

	public bool Delete(Guid id, out string? problem)
	{
		try
		{
			var path = PathOf(id);
			if (File.Exists(path)) File.Delete(path);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			problem = "could not delete the route: " + ex.Message;
			return false;
		}
		lock (_gate)
		{
			if (_paths.TryGetValue(id, out var gone)) _links.RemoveAll(l => SamePath(l, gone));
			_layers.Remove(id);
			_paths.Remove(id);
			_unsaved.Remove(id);
			_missing.Remove(id);
			if (ActiveId == id) ActiveId = null;
			WriteSettings();
			RebuildTargets();
		}
		problem = null;
		Changed?.Invoke();
		return true;
	}

	/// <summary>
	/// Adds a route from an exported file. A route with the same id is replaced (a newer copy of the
	/// same route); <paramref name="replaced"/> says so.
	/// </summary>
	public bool TryImport(byte[] bytes, out RouteLayer? layer, out bool replaced, out string? problem)
	{
		replaced = false;
		if (!RouteFile.TryRead(bytes, out layer, out problem) || layer == null) return false;
		lock (_gate)
			replaced = _layers.ContainsKey(layer.Id);
		return Save(layer, out problem);
	}

	public void SetActive(Guid? id)
	{
		lock (_gate)
		{
			ActiveId = id is { } g && _layers.ContainsKey(g) ? g : null;
			WriteSettings();
			RebuildTargets();
		}
		Changed?.Invoke();
	}

	/// <summary>
	/// On (the default): a newly marked point takes the icon and colour of the point marked last on that route. The
	/// first point of a route is still a blue waypoint.
	/// </summary>
	public bool CopyLastStyle { get; private set; } = true;

	public void SetCopyLastStyle(bool on)
	{
		lock (_gate)
		{
			CopyLastStyle = on;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	/// <summary>Gives a just-marked point the icon and colour of the route's last marked point (when <see cref="CopyLastStyle"/> is on).</summary>
	public void StyleLikeLast(RouteLayer layer, RoutePoint point)
	{
		if (!CopyLastStyle) return;
		RoutePoint? last = null;
		foreach (var p in layer.Points)
		{
			if (p.Id == point.Id) continue;
			if (last == null || p.MarkedUtc >= last.MarkedUtc) last = p;
		}
		if (last == null) return;
		point.Icon = last.Icon;
		point.Colour = last.Colour;
	}

	public void SetMarkIntoActive(bool on)
	{
		lock (_gate)
		{
			MarkIntoActive = on;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	public void SetFocus(RouteFocus focus, double km)
	{
		lock (_gate)
		{
			Focus = focus;
			FocusKm = Math.Clamp(Math.Round(km, 1), 0.5, 100.0);
			WriteSettings();
		}
		Changed?.Invoke();
	}

	public void SetPlace(bool shown)
	{
		lock (_gate)
		{
			PlaceShown = shown;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	public void SetNotes(bool shown)
	{
		lock (_gate)
		{
			NotesShown = shown;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	public void SetBarShown(bool shown)
	{
		lock (_gate)
		{
			BarShown = shown;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	public void SetTurn(bool shown)
	{
		lock (_gate)
		{
			TurnShown = shown;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	/// <summary>Where the route bar goes over the game: lined up left, centre or right, moved sideways, and down from the top.</summary>
	public void SetBarPlacement(RouteBarAnchor anchor, int offsetX, int padTop)
	{
		lock (_gate)
		{
			BarAnchor = anchor;
			BarOffsetX = Math.Clamp(offsetX, -10000, 10000);
			BarPadTop = Math.Clamp(padTop, 0, 10000);
			WriteSettings();
		}
		Changed?.Invoke();
	}

	/// <summary>Size of the route bar (0.5 to 3).</summary>
	public void SetBarScale(double scale)
	{
		lock (_gate)
		{
			TurnScale = Math.Clamp(Math.Round(scale, 2), 0.5, 3.0);
			WriteSettings();
		}
		Changed?.Invoke();
	}

	public void SetBrightness(MarkerBrightness brightness)
	{
		lock (_gate)
		{
			Brightness = brightness.Clamped();
			WriteSettings();
		}
		Changed?.Invoke();
	}

	public bool SetTurnKey(string key, out string? problem)
	{
		if (!RouteHotkeys.TryNormalise(key, out var k, out problem))
		{
			return false;
		}
		if (k.Length > 0 && (k == NextKey || k == PreviousKey))
		{
			problem = "that key already steps the route";
			return false;
		}
		lock (_gate)
		{
			TurnKey = k;
			WriteSettings();
		}
		Changed?.Invoke();
		return true;
	}

	public void SetShortLabels(bool on)
	{
		lock (_gate)
		{
			ShortLabels = on;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	/// <summary>Sets the next / previous point hotkeys ("" turns one off). False, with the reason, when one is not a hotkey.</summary>
	public bool SetKeys(string next, string previous, out string? problem)
	{
		if (!RouteHotkeys.TryNormalise(next, out var n, out problem) || !RouteHotkeys.TryNormalise(previous, out var p, out problem))
		{
			return false;
		}
		if (n.Length > 0 && n == p)
		{
			problem = "next and previous need different keys";
			return false;
		}
		lock (_gate)
		{
			NextKey = n;
			PreviousKey = p;
			WriteSettings();
		}
		Changed?.Invoke();
		return true;
	}

	private string PathOf(Guid id)
	{
		lock (_gate)
			return _paths.TryGetValue(id, out var p) ? p : Path.Combine(Folder, id.ToString("N") + RouteFile.Extension);
	}

	/// <summary>The route's file now (where it was last saved), or null when it has never been saved.</summary>
	public string? FileOf(Guid id)
	{
		lock (_gate)
			return _paths.TryGetValue(id, out var p) && File.Exists(p) ? p : null;
	}

	/// <summary>The route's name as a file name (as Export names it); another route's file of that name gets "-2" etc.</summary>
	private string NamedPath(RouteLayer layer)
	{
		string file = RouteFile.FileNameFor(layer);
		string stem = file[..^RouteFile.Extension.Length];
		for (int n = 1; ; n++)
		{
			string candidate = Path.Combine(Folder, (n == 1 ? stem : stem + "-" + n) + RouteFile.Extension);
			bool takenByOther = _paths.Any(kv => kv.Key != layer.Id && string.Equals(Path.GetFullPath(kv.Value), Path.GetFullPath(candidate), StringComparison.OrdinalIgnoreCase));
			bool strayFile = !takenByOther && File.Exists(candidate) && !(_paths.TryGetValue(layer.Id, out var mine) && string.Equals(Path.GetFullPath(mine), Path.GetFullPath(candidate), StringComparison.OrdinalIgnoreCase)) && !IsFileOf(candidate, layer.Id);
			if (!takenByOther && !strayFile) return candidate;
		}
	}

	private static bool IsFileOf(string path, Guid id)
	{
		try { return RouteFile.TryRead(File.ReadAllBytes(path), out var l, out _) && l?.Id == id; }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
	}

	/// <summary>
	/// The route on the game is hidden for now (Ctrl+Shift+F8) - kept in routes-settings.json, never in the route's own
	/// file, so hiding it doesn't count as an edit.
	/// </summary>
	public bool OverlayHidden { get; private set; }

	public void SetOverlayHidden(bool hidden)
	{
		lock (_gate)
		{
			OverlayHidden = hidden;
			WriteSettings();
			RebuildTargets();
		}
		Changed?.Invoke();
	}

	private void RebuildTargets()
	{
		var active = !OverlayHidden && ActiveId is { } id ? _layers.GetValueOrDefault(id) : null;
		_activeTargets = active == null ? Array.Empty<RouteTarget>() : RouteTargets.From(active);
	}

	private void ReadSettings()
	{
		try
		{
			var path = Path.Combine(Folder, SettingsFile);
			if (!File.Exists(path)) return;
			using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
			var root = doc.RootElement;
			ActiveId = root.TryGetProperty("active", out var a) && a.ValueKind == JsonValueKind.String && Guid.TryParse(a.GetString(), out var g) ? g : null;
			if (root.TryGetProperty("files", out var fl) && fl.ValueKind == JsonValueKind.Array)
				foreach (var fe in fl.EnumerateArray())
					if (fe.ValueKind == JsonValueKind.String && fe.GetString() is { Length: > 0 } lp && !_links.Any(l => SamePath(l, lp))) _links.Add(lp);
			MarkIntoActive = !root.TryGetProperty("markIntoActive", out var m) || m.ValueKind != JsonValueKind.False;
			OverlayHidden = root.TryGetProperty("overlayHidden", out var oh) && oh.ValueKind == JsonValueKind.True;
			CopyLastStyle = !root.TryGetProperty("copyLastStyle", out var cl) || cl.ValueKind != JsonValueKind.False;
			if (root.TryGetProperty("focus", out var f) && f.ValueKind == JsonValueKind.String && Enum.TryParse<RouteFocus>(f.GetString(), ignoreCase: true, out var focus))
				Focus = focus;
			if (root.TryGetProperty("focusKm", out var fk) && fk.TryGetDouble(out var km) && double.IsFinite(km))
				FocusKm = Math.Clamp(Math.Round(km, 1), 0.5, 100.0);
			ShortLabels = root.TryGetProperty("shortLabels", out var sl) && sl.ValueKind == JsonValueKind.True;
			TurnShown = !root.TryGetProperty("turnShown", out var ts) || ts.ValueKind != JsonValueKind.False;
			NotesShown = !root.TryGetProperty("notesShown", out var ns) || ns.ValueKind != JsonValueKind.False;
			BarShown = !root.TryGetProperty("barShown", out var bs) || bs.ValueKind != JsonValueKind.False;
			PlaceShown = !root.TryGetProperty("placeShown", out var ps) || ps.ValueKind != JsonValueKind.False;
			AutoSave = !root.TryGetProperty("autoSave", out var au) || au.ValueKind != JsonValueKind.False;
			// (Older versions kept a dragged screen position, "barCentreX"/"barTop"; it is no longer used: the bar is placed against the game window.)
			if (root.TryGetProperty("barAnchor", out var ba) && ba.ValueKind == JsonValueKind.String && Enum.TryParse<RouteBarAnchor>(ba.GetString(), ignoreCase: true, out var anchor))
				BarAnchor = anchor;
			if (root.TryGetProperty("barOffsetX", out var bx) && bx.TryGetInt32(out var offsetX))
				BarOffsetX = Math.Clamp(offsetX, -10000, 10000);
			if (root.TryGetProperty("barPadTop", out var bp) && bp.TryGetInt32(out var padTop))
				BarPadTop = Math.Clamp(padTop, 0, 10000);
			if (root.TryGetProperty("navMap", out var nm) && nm.ValueKind == JsonValueKind.Object)
				NavMap = ReadNavMap(nm);
			if (root.TryGetProperty("brightness", out var br) && br.ValueKind == JsonValueKind.Object)
				Brightness = ReadBrightness(br);
			if (root.TryGetProperty("turnScale", out var tsc) && tsc.TryGetDouble(out var scale) && double.IsFinite(scale))
				TurnScale = Math.Clamp(scale, 0.5, 3.0);
			if (root.TryGetProperty("turnKey", out var tk) && tk.ValueKind == JsonValueKind.String && RouteHotkeys.TryNormalise(tk.GetString(), out var turnKey, out _))
				TurnKey = turnKey;
			if (root.TryGetProperty("nextKey", out var nk) && nk.ValueKind == JsonValueKind.String && RouteHotkeys.TryNormalise(nk.GetString(), out var next, out _))
				NextKey = next;
			if (root.TryGetProperty("previousKey", out var pk) && pk.ValueKind == JsonValueKind.String && RouteHotkeys.TryNormalise(pk.GetString(), out var previous, out _))
				PreviousKey = previous;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
		{
			ActiveId = null;
		}
	}

	private static NavMapSettings ReadNavMap(JsonElement e)
	{
		var d = NavMapSettings.Default;
		double N(string name, double fallback) => e.TryGetProperty(name, out var v) && v.TryGetDouble(out var n) ? n : fallback;
		bool B(string name, bool fallback) => e.TryGetProperty(name, out var v) ? v.ValueKind == JsonValueKind.True || (v.ValueKind != JsonValueKind.False && fallback) : fallback;
		string S(string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
		T En<T>(string name, T fallback) where T : struct, Enum => Enum.TryParse<T>(S(name), ignoreCase: true, out var t) ? t : fallback;
		string Key(string name) => RouteHotkeys.TryNormalise(S(name), out var k, out _) ? k : "";
		return new NavMapSettings
		{
			Shown = B("shown", d.Shown),
			Shape = En("shape", d.Shape),
			Anchor = En("anchor", d.Anchor),
			PadX = (int)N("padX", d.PadX),
			PadY = (int)N("padY", d.PadY),
			Size = (int)N("size", d.Size),
			RangeKm = N("rangeKm", d.RangeKm),
			AutoZoom = B("autoZoom", d.AutoZoom),
			TrackPoints = B("trackPoints", d.TrackPoints),
			Opacity = N("opacity", d.Opacity),
			ZoomInKey = Key("zoomInKey"),
			ZoomOutKey = Key("zoomOutKey")
		}.Clamped();
	}

	private static MarkerBrightness ReadBrightness(JsonElement e)
	{
		var d = MarkerBrightness.Default;
		double N(string name, double fallback) => e.TryGetProperty(name, out var v) && v.TryGetDouble(out var n) ? n : fallback;
		bool B(string name, bool fallback) => e.TryGetProperty(name, out var v) ? v.ValueKind == JsonValueKind.True || (v.ValueKind != JsonValueKind.False && fallback) : fallback;
		return new MarkerBrightness
		{
			BrightNext = (int)N("brightNext", d.BrightNext),
			OtherOpacity = N("otherOpacity", d.OtherOpacity),
			MidOn = B("midOn", d.MidOn),
			MidFromKm = N("midFromKm", d.MidFromKm),
			MidToKm = N("midToKm", d.MidToKm),
			MidOpacity = N("midOpacity", d.MidOpacity),
			FarOn = B("farOn", d.FarOn),
			FarKm = N("farKm", d.FarKm),
			FarOpacity = N("farOpacity", d.FarOpacity),
			CheckpointsOn = B("checkpointsOn", d.CheckpointsOn),
			CheckpointOpacity = N("checkpointOpacity", d.CheckpointOpacity),
			ObstaclesOn = B("obstaclesOn", d.ObstaclesOn),
			ObstacleOpacity = N("obstacleOpacity", d.ObstacleOpacity)
		}.Clamped();
	}

	private void WriteSettings()
	{
		try
		{
			Directory.CreateDirectory(Folder);
			using var buffer = new MemoryStream();
			using (var w = new Utf8JsonWriter(buffer, new JsonWriterOptions { Indented = true }))
			{
				w.WriteStartObject();
				if (ActiveId is { } id) w.WriteString("active", id.ToString());
				else w.WriteNull("active");
				w.WriteStartArray("files");
				foreach (var l in _links) w.WriteStringValue(l);
				w.WriteEndArray();
				w.WriteBoolean("markIntoActive", MarkIntoActive);
				w.WriteBoolean("overlayHidden", OverlayHidden);
				w.WriteBoolean("copyLastStyle", CopyLastStyle);
				w.WriteString("focus", Focus.ToString());
				w.WriteNumber("focusKm", FocusKm);
				w.WriteBoolean("shortLabels", ShortLabels);
				w.WriteBoolean("turnShown", TurnShown);
				w.WriteBoolean("notesShown", NotesShown);
				w.WriteBoolean("barShown", BarShown);
				w.WriteBoolean("placeShown", PlaceShown);
				w.WriteBoolean("autoSave", AutoSave);
				w.WriteString("barAnchor", BarAnchor.ToString());
				w.WriteNumber("barOffsetX", BarOffsetX);
				w.WriteNumber("barPadTop", BarPadTop);
				var m = NavMap;
				w.WriteStartObject("navMap");
				w.WriteBoolean("shown", m.Shown);
				w.WriteString("shape", m.Shape.ToString());
				w.WriteString("anchor", m.Anchor.ToString());
				w.WriteNumber("padX", m.PadX);
				w.WriteNumber("padY", m.PadY);
				w.WriteNumber("size", m.Size);
				w.WriteNumber("rangeKm", m.RangeKm);
				w.WriteBoolean("autoZoom", m.AutoZoom);
				w.WriteBoolean("trackPoints", m.TrackPoints);
				w.WriteNumber("opacity", m.Opacity);
				w.WriteString("zoomInKey", m.ZoomInKey);
				w.WriteString("zoomOutKey", m.ZoomOutKey);
				w.WriteEndObject();
				var b = Brightness;
				w.WriteStartObject("brightness");
				w.WriteNumber("brightNext", b.BrightNext);
				w.WriteNumber("otherOpacity", b.OtherOpacity);
				w.WriteBoolean("midOn", b.MidOn);
				w.WriteNumber("midFromKm", b.MidFromKm);
				w.WriteNumber("midToKm", b.MidToKm);
				w.WriteNumber("midOpacity", b.MidOpacity);
				w.WriteBoolean("farOn", b.FarOn);
				w.WriteNumber("farKm", b.FarKm);
				w.WriteNumber("farOpacity", b.FarOpacity);
				w.WriteBoolean("checkpointsOn", b.CheckpointsOn);
				w.WriteNumber("checkpointOpacity", b.CheckpointOpacity);
				w.WriteBoolean("obstaclesOn", b.ObstaclesOn);
				w.WriteNumber("obstacleOpacity", b.ObstacleOpacity);
				w.WriteEndObject();
				w.WriteNumber("turnScale", TurnScale);
				w.WriteString("turnKey", TurnKey);
				w.WriteString("nextKey", NextKey);
				w.WriteString("previousKey", PreviousKey);
				w.WriteEndObject();
			}
			File.WriteAllBytes(Path.Combine(Folder, SettingsFile), buffer.ToArray());
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			// The choice still holds for this run; it is only not remembered.
		}
	}
}
