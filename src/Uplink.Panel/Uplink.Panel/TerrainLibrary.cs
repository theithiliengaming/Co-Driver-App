using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Terrain;

namespace Uplink.Panel;

/// <summary>One 3D file in the terrain library, and how it sits on its moon or planet.</summary>
public sealed record TerrainLibraryItem
{
	public string Id { get; init; } = "";
	public string Name { get; init; } = "";
	/// <summary>The copy in the library's folder.</summary>
	public string File { get; init; } = "";
	public DateTime AddedUtc { get; init; }
	public string Body { get; init; } = "";
	/// <summary>Where the file's 0,0,0 is on the body (local km); its X, Y and Z are east, north and up there.</summary>
	public double OriginX { get; init; }
	public double OriginY { get; init; }
	public double OriginZ { get; init; }
	/// <summary>Meters per unit of the file.</summary>
	public double UnitM { get; init; } = 1;
	/// <summary>The file has Y up and not Z (Rhino's usual .obj export turns it that way).</summary>
	public bool YUp { get; init; }
	/// <summary>
	/// v2.0.5: the file's X, Y and Z are the body's own, counted from its middle like the game's local coordinates
	/// (in <see cref="UnitM"/>), not east/north/up from <see cref="Origin"/>. Origin is then just the file's middle.
	/// </summary>
	public bool BodyXyz { get; init; }
	public bool Shown { get; init; } = true;

	// v2.0.5: shown like a CAD xref - kinds and layers on or off, a color each, and how see-through.
	/// <summary>Kinds switched off: <see cref="LibraryKinds"/> Faces, Lines, Points.</summary>
	public List<string> HiddenKinds { get; init; } = new();
	/// <summary>A color per kind ("#rrggbb"); none: the usual one.</summary>
	public Dictionary<string, string> KindColours { get; init; } = new();
	/// <summary>The file's layers switched off, by name.</summary>
	public List<string> HiddenLayers { get; init; } = new();
	/// <summary>A color per layer, by name; it wins over the kind's.</summary>
	public Dictionary<string, string> LayerColours { get; init; } = new();
	/// <summary>Use the colors the file gives its layers (Rhino) when no color is set here.</summary>
	public bool FileColours { get; init; } = true;
	/// <summary>0.1 (faint) to 1 (solid).</summary>
	public double Opacity { get; init; } = 1;

	public bool ShowsKind(string kind) => !HiddenKinds.Contains(kind);
	public bool ShowsLayer(ShapeModel m, int layer) => layer < 0 || layer >= m.Layers.Count || !HiddenLayers.Contains(m.Layers[layer]);

	/// <summary>The color set for something of this kind on this layer ("#rrggbb"), or null for the usual one.</summary>
	public string? ColourOf(ShapeModel m, string kind, int layer)
	{
		if (layer >= 0 && layer < m.Layers.Count)
		{
			if (LayerColours.TryGetValue(m.Layers[layer], out string? set)) return set;
			if (FileColours && !KindColours.ContainsKey(kind) && layer < m.LayerColours.Count && m.LayerColours[layer] is string file) return file;
		}
		return KindColours.TryGetValue(kind, out string? k) ? k : null;
	}
	/// <summary>What's in it, for the list.</summary>
	public string Holds { get; init; } = "";
	public string Notes { get; init; } = "";

	public Vec3 Origin => new(OriginX, OriginY, OriginZ);
	public GroundFrame Frame => GroundFrame.At(Origin);

	/// <summary>A point of the file, on the body (local km).</summary>
	public Vec3 OnBody(Vec3 p, GroundFrame f)
	{
		if (BodyXyz) return Vec.Scale(p, UnitM / 1000.0);
		Vec3 v = YUp ? new Vec3(p.X, -p.Z, p.Y) : p;
		double k = UnitM / 1000.0;
		return new Vec3(
			f.OriginKm.X + (f.East.X * v.X + f.North.X * v.Y + f.Up.X * v.Z) * k,
			f.OriginKm.Y + (f.East.Y * v.X + f.North.Y * v.Y + f.Up.Y * v.Z) * k,
			f.OriginKm.Z + (f.East.Z * v.X + f.North.Z * v.Y + f.Up.Z * v.Z) * k);
	}
}

/// <summary>v2.0.5: the kinds of thing in a 3D file, for showing and coloring them.</summary>
public static class LibraryKinds
{
	public const string Faces = "faces";
	public const string Lines = "lines";
	public const string Points = "points";
	public static readonly (string Id, string Name)[] All = { (Faces, "Surfaces & Meshes"), (Lines, "Lines & Curves"), (Points, "Points") };
}

/// <summary>
/// The library of 3D files (Maps ▸ 3D (Terrain) ▸ Library): copies in terrain/library, with library.json saying where each
/// sits. Everything stays on this PC. Files are read once and kept, already thinned for drawing.
/// </summary>
public static class TerrainLibrary
{
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	private static List<TerrainLibraryItem>? _items;
	private static string _from = "";
	private static readonly Dictionary<string, ShapeModel?> Models = new();
	public static event Action? Changed;
	/// <summary>A body's radius (km) by its container name, set by the shell once the container list is in.</summary>
	public static Func<string, double?>? RadiusOf;

	public static string Folder => Path.Combine(StorageFolders.TerrainFolder, "library");
	private static string IndexPath => Path.Combine(Folder, "library.json");

	public static IReadOnlyList<TerrainLibraryItem> All
	{
		get
		{
			if (_items == null || _from != Folder) { _from = Folder; Models.Clear(); _items = LoadIndex(); }
			return _items;
		}
	}

	private static List<TerrainLibraryItem> LoadIndex()
	{
		try
		{
			if (File.Exists(IndexPath) && JsonSerializer.Deserialize<List<TerrainLibraryItem>>(File.ReadAllText(IndexPath), Json) is { } list)
				// Only plain file names: a library file can't point elsewhere on the PC.
				return list.Where(i => i != null && !string.IsNullOrEmpty(i.Id) && !string.IsNullOrEmpty(i.File) && Path.GetFileName(i.File) == i.File && double.IsFinite(i.UnitM) && i.UnitM > 0).ToList();
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new List<TerrainLibraryItem>();
	}

	private static string? SaveIndex()
	{
		try
		{
			Directory.CreateDirectory(Folder);
			File.WriteAllText(IndexPath, JsonSerializer.Serialize(_items, Json));
			return null;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ex.Message; }
	}

	public static string PathOf(TerrainLibraryItem item) => Path.Combine(Folder, item.File);

	/// <summary>
	/// Copies a file into the library. A file Co-Driver made goes back where it came from; any other goes at
	/// <paramref name="origin"/> on <paramref name="body"/>. <paramref name="read"/>: its contents, when already read (a big
	/// file is read off the window's thread; the library itself is only touched on it). Returns the item, or null with why.
	/// </summary>
	public static (TerrainLibraryItem? Item, string? Problem) Add(string fileName, byte[] data, string? body, Vec3? origin, ShapeModel? read = null)
	{
		_ = All;
		string? problem = null;
		ShapeModel? model = read ?? ShapeReader.Read(fileName, data, out problem);
		if (model == null) return (null, problem);
		string? on = model.Body ?? body;
		Vec3? at = model.Frame?.OriginKm ?? (string.Equals(on, body, StringComparison.OrdinalIgnoreCase) ? origin : null);
		// v2.0.5: a file that holds the body's own X/Y/Z (not east/north/up from a place) is placed by its points.
		double unitM = model.UnitM ?? 1;
		bool bodyXyz = false, yUp = false;
		if (model.Frame == null && !string.IsNullOrEmpty(on) && RadiusOf?.Invoke(on) is double r && model.BodyUnit(r, unitM) is double u && model.Middle() is Vec3 mid)
		{
			bodyXyz = true;
			unitM = u;
			at = Vec.Scale(mid, u / 1000.0);
		}
		else yUp = model.LooksYUp();
		if (string.IsNullOrEmpty(on) || at is not { } o || Vec.Length(o) <= 0)
			return (null, "it doesn't say where it goes - pick a moon or planet first (or stand on one in the game)");
		string stem = Path.GetFileNameWithoutExtension(fileName), ext = Path.GetExtension(fileName).ToLowerInvariant();
		string safe = new string(stem.Select(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : '_').ToArray()).Trim();
		if (safe.Length == 0) safe = "terrain";
		try
		{
			Directory.CreateDirectory(Folder);
			string file = safe + ext;
			for (int i = 2; File.Exists(Path.Combine(Folder, file)); i++) file = $"{safe} ({i}){ext}";
			File.WriteAllBytes(Path.Combine(Folder, file), data);
			var item = new TerrainLibraryItem
			{
				Id = Guid.NewGuid().ToString("N"), Name = Path.GetFileNameWithoutExtension(file), File = file, AddedUtc = DateTime.UtcNow, Body = on,
				OriginX = o.X, OriginY = o.Y, OriginZ = o.Z, UnitM = unitM, YUp = yUp, BodyXyz = bodyXyz, Holds = model.Describe(),
				Notes = string.Join(" ", model.Notes.Concat(bodyXyz ? new[] { "Its X, Y and Z are the moon's or planet's own (from its middle), so it was placed by them." } : yUp ? new[] { "It looked to stand on its side, so Y Up was turned on." } : Array.Empty<string>()))
			};
			_items!.Insert(0, item);
			Models[item.Id] = Light(model);
			string? unsaved = SaveIndex();
			Changed?.Invoke();
			return (item, unsaved);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { return (null, ex.Message); }
	}

	private static ShapeModel Light(ShapeModel m) => m.Lighter(maxFaces: 6000, maxPoints: 6000, maxLines: 12000);

	/// <summary>What to draw for an item (thinned); null when its file is gone or can't be read any more.</summary>
	public static ShapeModel? Model(TerrainLibraryItem item)
	{
		if (Models.TryGetValue(item.Id, out ShapeModel? m)) return m;
		try
		{
			var info = new FileInfo(PathOf(item));
			m = info.Exists && info.Length <= ShapeReader.MaxBytes && ShapeReader.Read(item.File, File.ReadAllBytes(info.FullName), out _) is { } read ? Light(read) : null;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { m = null; }
		return Models[item.Id] = m;
	}

	/// <summary>All of an item (not thinned), in meters from its place, ready to save as another kind of file.</summary>
	public static ShapeModel? Whole(TerrainLibraryItem item, out string? problem)
	{
		try
		{
			ShapeModel? read = ShapeReader.Read(item.File, File.ReadAllBytes(PathOf(item)), out problem);
			return item.BodyXyz ? read?.PlacedFromBody(item.UnitM, item.Body, item.Frame) : read?.Placed(item.UnitM, item.YUp, item.Body, item.Frame);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { problem = ex.Message; return null; }
	}

	public static string? Update(TerrainLibraryItem item)
	{
		_ = All;
		int at = _items!.FindIndex(i => i.Id == item.Id);
		if (at < 0) return null;
		_items[at] = item;
		string? problem = SaveIndex();
		Changed?.Invoke();
		return problem;
	}

	/// <summary>Takes an item out of the library and deletes the library's copy (not the file it came from).</summary>
	public static string? Remove(TerrainLibraryItem item)
	{
		_ = All;
		string? problem = null;
		try { if (File.Exists(PathOf(item))) File.Delete(PathOf(item)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { problem = ex.Message; }
		_items!.RemoveAll(i => i.Id == item.Id);
		Models.Remove(item.Id);
		problem ??= SaveIndex();
		Changed?.Invoke();
		return problem;
	}
}
