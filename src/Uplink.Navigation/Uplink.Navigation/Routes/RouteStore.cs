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
