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

	private IReadOnlyList<RouteTarget> _activeTargets = Array.Empty<RouteTarget>();

	public RouteStore(string? folder = null)
	{
		Folder = folder ?? Path.Combine(AppContext.BaseDirectory, "routes");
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

	/// <summary>The turn arrow panel (which way to the next point) is shown while a route is followed.</summary>
	public bool TurnShown { get; private set; } = true;

	/// <summary>The race position section (place in the field, from the server during a live event) on the left of the route bar.</summary>
	public bool PlaceShown { get; private set; } = true;

	/// <summary>Where the route bar (notes + turn card) sits: its centre X and top Y on screen (pixels), or null for top centre of the game.</summary>
	public (int X, int Y)? TurnPosition { get; private set; }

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

	public void Load()
	{
		var problems = new List<string>();
		lock (_gate)
		{
			_layers.Clear();
			if (Directory.Exists(Folder))
			{
				foreach (var file in Directory.EnumerateFiles(Folder, "*" + RouteFile.Extension))
				{
					try
					{
						var bytes = File.ReadAllBytes(file);
						if (RouteFile.TryRead(bytes, out var layer, out var problem) && layer != null)
						{
							if (!_layers.TryAdd(layer.Id, layer))
								problems.Add($"{Path.GetFileName(file)}: a second file for route '{layer.Name}' - left out");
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
			}
			ReadSettings();
			if (ActiveId is { } id && !_layers.ContainsKey(id)) ActiveId = null;
			RebuildTargets();
		}
		LoadProblems = problems;
		Changed?.Invoke();
	}

	public RouteLayer Create(string name, Guid? forMapId, string forMapName, string container)
	{
		var layer = new RouteLayer
		{
			Name = RouteLayer.Trimmed(string.IsNullOrWhiteSpace(name) ? "My route" : name),
			ForMapId = forMapId,
			ForMapName = forMapName ?? "",
			Container = container ?? "",
		};
		Save(layer, out _);
		return layer;
	}

	/// <summary>Writes the layer's file (adding it to the store if new). Null problem on success.</summary>
	public bool Save(RouteLayer layer, out string? problem)
	{
		layer.Name = RouteLayer.Trimmed(layer.Name);
		if (layer.Name.Length == 0) layer.Name = "My route";
		layer.UpdatedUtc = DateTime.UtcNow;
		try
		{
			Directory.CreateDirectory(Folder);
			var path = PathOf(layer.Id);
			var temp = path + ".tmp";
			File.WriteAllBytes(temp, RouteFile.Write(layer));
			File.Move(temp, path, overwrite: true);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			problem = "could not save the route: " + ex.Message;
			return false;
		}
		lock (_gate)
		{
			_layers[layer.Id] = layer;
			RebuildTargets();
		}
		problem = null;
		Changed?.Invoke();
		return true;
	}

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
			_layers.Remove(id);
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
			FocusKm = Math.Clamp(km, 0.5, 50.0);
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

	public void SetTurn(bool shown)
	{
		lock (_gate)
		{
			TurnShown = shown;
			WriteSettings();
		}
		Changed?.Invoke();
	}

	/// <summary>Remembers where the turn panel was dragged and how big it is. No change event (it is only remembered).</summary>
	public void RememberTurnPanel((int X, int Y)? position, double scale)
	{
		lock (_gate)
		{
			TurnPosition = position;
			TurnScale = Math.Clamp(scale, 0.5, 3.0);
			WriteSettings();
		}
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

	private string PathOf(Guid id) => Path.Combine(Folder, id.ToString("N") + RouteFile.Extension);

	private void RebuildTargets()
	{
		var active = ActiveId is { } id ? _layers.GetValueOrDefault(id) : null;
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
			MarkIntoActive = !root.TryGetProperty("markIntoActive", out var m) || m.ValueKind != JsonValueKind.False;
			if (root.TryGetProperty("focus", out var f) && f.ValueKind == JsonValueKind.String && Enum.TryParse<RouteFocus>(f.GetString(), ignoreCase: true, out var focus))
				Focus = focus;
			if (root.TryGetProperty("focusKm", out var fk) && fk.TryGetDouble(out var km) && double.IsFinite(km))
				FocusKm = Math.Clamp(km, 0.5, 50.0);
			ShortLabels = root.TryGetProperty("shortLabels", out var sl) && sl.ValueKind == JsonValueKind.True;
			TurnShown = !root.TryGetProperty("turnShown", out var ts) || ts.ValueKind != JsonValueKind.False;
			PlaceShown = !root.TryGetProperty("placeShown", out var ps) || ps.ValueKind != JsonValueKind.False;
			if (root.TryGetProperty("barCentreX", out var tx) && tx.TryGetInt32(out var x) && root.TryGetProperty("barTop", out var ty) && ty.TryGetInt32(out var y))
				TurnPosition = (x, y);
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
				w.WriteBoolean("markIntoActive", MarkIntoActive);
				w.WriteString("focus", Focus.ToString());
				w.WriteNumber("focusKm", FocusKm);
				w.WriteBoolean("shortLabels", ShortLabels);
				w.WriteBoolean("turnShown", TurnShown);
				w.WriteBoolean("placeShown", PlaceShown);
				if (TurnPosition is { } turnAt)
				{
					w.WriteNumber("barCentreX", turnAt.X);
					w.WriteNumber("barTop", turnAt.Y);
				}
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
