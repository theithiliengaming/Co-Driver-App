using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Terrain;
using Uplink.Telemetry;

namespace Uplink.Panel;

/// <summary>Maps ▸ Flight course ▸ Terrain ▸ Ground map switches, kept in ground-map.json beside the app.</summary>
public sealed record GroundMapSettings
{
	/// <summary>Add every position to the body's ground map while driving a ground vehicle.</summary>
	public bool MapWhileDriving { get; init; }
	/// <summary>On foot counts as ground too.</summary>
	public bool OnFootToo { get; init; }
	public bool ShowIn3D { get; init; } = true;

	private static string FilePath => Path.Combine(AppContext.BaseDirectory, "ground-map.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	public static GroundMapSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static GroundMapSettings Load()
	{
		try { if (File.Exists(FilePath) && JsonSerializer.Deserialize<GroundMapSettings>(File.ReadAllText(FilePath), Json) is { } s) return s; }
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new GroundMapSettings();
	}

	public static void Set(GroundMapSettings s)
	{
		Current = s;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(s, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}

/// <summary>
/// The ground maps, one per moon or planet, in the terrain folder (ground-map/&lt;body&gt;.ground.json). While
/// "Map the ground as I drive" is on, every position in a ground vehicle (and on foot, if wanted) adds to the map of
/// the body you're on; terrain captures add their points too. Stays on this PC; only driven cells can be exported.
/// </summary>
public sealed class GroundMap
{
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
	private readonly Dictionary<string, GroundGrid> _grids = new(StringComparer.OrdinalIgnoreCase);
	private Vec3? _last;
	private DateTime _savedAt = DateTime.UtcNow;

	public static string Folder => Path.Combine(StorageFolders.TerrainFolder, "ground-map");
	public static string PathFor(string body) => Path.Combine(Folder, new string(body.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '_').ToArray()) + ".ground.json");

	/// <summary>Points added this session.</summary>
	public int AddedThisSession { get; private set; }
	/// <summary>Why the last reading wasn't mapped (or null when it was).</summary>
	public string? Skipped { get; private set; }
	public event Action? Changed;

	/// <summary>The ground map of a body (loaded from its file the first time), or an empty one.</summary>
	public GroundGrid Grid(string body)
	{
		if (_grids.TryGetValue(body, out GroundGrid? g)) return g;
		g = new GroundGrid(body);
		try
		{
			string path = PathFor(body);
			if (File.Exists(path) && JsonSerializer.Deserialize<GroundGridFile>(File.ReadAllText(path), Json) is { } f) g = GroundGrid.FromFile(f);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		_grids[body] = g;
		return g;
	}

	/// <summary>Bodies that have a ground map file.</summary>
	public IReadOnlyList<string> Bodies()
	{
		var set = new HashSet<string>(_grids.Where(x => x.Value.Count > 0).Select(x => x.Key), StringComparer.OrdinalIgnoreCase);
		try
		{
			if (Directory.Exists(Folder))
				foreach (string f in Directory.GetFiles(Folder, "*.ground.json"))
					set.Add(Path.GetFileName(f)[..^".ground.json".Length]);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return set.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
	}

	/// <summary>One reading from the app (a few times a second). Maps it when the switch is on and you're on the ground.</summary>
	public void Reading(Vec3? hereKm, string? body, TelemetrySnapshot? telemetry)
	{
		GroundMapSettings s = GroundMapSettings.Current;
		if (!s.MapWhileDriving) { Skipped = null; _last = null; SaveIfDue(); return; }
		if (hereKm is not Vec3 here || body == null) { Skipped = "no position yet"; return; }
		bool onFoot = telemetry?.Locomotion == TelemetryLocomotion.OnFoot;
		string? vehicle = telemetry?.Vehicle is { } v ? v.Type.ToString() : null;
		if (!GroundMapping.IsGround(vehicle, onFoot, s.OnFootToo, telemetry != null))
		{
			Skipped = vehicle != null ? "not in a ground vehicle (" + vehicle.ToLowerInvariant() + ")" : onFoot ? "on foot" : "not driving";
			_last = null;
			SaveIfDue();
			return;
		}
		double r = Vec.Length(here);
		if (r < 1e-6) return;
		Vec3 ground = Vec.Sub(here, Vec.Scale(here, GroundMapping.HeightAboveGround(onFoot) / 1000 / r));
		if (_last is Vec3 prev && Vec.Length(Vec.Sub(ground, prev)) * 1000 < 3) { Skipped = null; return; }
		_last = ground;
		Grid(body).Add(ground, GroundGrid.Driven);
		AddedThisSession++;
		Skipped = null;
		SaveIfDue();
	}

	/// <summary>A terrain capture adds its points to its body's map.</summary>
	public void AddCapture(TerrainLayer layer)
	{
		Grid(layer.Container).AddLayer(layer);
		Save(layer.Container);
	}

	/// <summary>Adds a shared ground map file (driven cells) into ours.</summary>
	public string? Import(string json)
	{
		try
		{
			if (JsonSerializer.Deserialize<GroundGridFile>(json, Json) is not { Container.Length: > 0 } f) return "That file isn't a ground map.";
			GroundGrid other = GroundGrid.FromFile(f);
			Grid(f.Container).Merge(other);
			Save(f.Container);
			return null;
		}
		catch (JsonException ex) { return "That file isn't a ground map: " + ex.Message; }
	}

	/// <summary>The cells from driving only, as a file to share.</summary>
	public string ExportDriven(string body) => JsonSerializer.Serialize(Grid(body).DrivenOnly().ToFile(), Json);

	public void Clear(string body)
	{
		_grids[body] = new GroundGrid(body);
		try { if (File.Exists(PathFor(body))) File.Delete(PathFor(body)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	private void SaveIfDue()
	{
		if ((DateTime.UtcNow - _savedAt).TotalSeconds < 30) return;
		SaveAll();
	}

	public void SaveAll()
	{
		_savedAt = DateTime.UtcNow;
		foreach (var (body, g) in _grids)
			if (g.Changed) Save(body);
	}

	private void Save(string body)
	{
		GroundGrid g = Grid(body);
		try
		{
			Directory.CreateDirectory(Folder);
			File.WriteAllText(PathFor(body), JsonSerializer.Serialize(g.ToFile(), Json));
			g.Changed = false;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
