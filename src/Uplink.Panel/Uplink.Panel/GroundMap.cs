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

/// <summary>Maps ▸ 3D (Terrain) ▸ Ground map switches, kept in ground-map.json beside the app.</summary>
public sealed record GroundMapSettings
{
	/// <summary>Add every position to the body's ground map while driving a ground vehicle.</summary>
	public bool MapWhileDriving { get; init; }
	/// <summary>On foot counts as ground too.</summary>
	public bool OnFootToo { get; init; }
	public bool ShowIn3D { get; init; } = true;
	/// <summary>Append every mapped point to a live .xyz file (terrain/live/&lt;body&gt;.xyz) for Rhino/Grasshopper and other pipelines.</summary>
	public bool LiveFile { get; init; }

	// Maps ▸ 3D (Terrain) ▸ 3D mesh (v1.4.1): how the recorded points become the mesh and topo lines.
	/// <summary>Mesh node spacing in metres; 0 = automatic (follows the data).</summary>
	public double MeshStepM { get; init; }
	/// <summary>Fill the mesh between recorded points up to this far (metres); 0 = only where there are points.</summary>
	public double FillM { get; init; } = 150;
	/// <summary>Topo line spacing in metres (1 m: a major line every 10 m); 0 = automatic.</summary>
	public double ContourM { get; init; } = 1;
	/// <summary>How the mesh is drawn: shaded, hidden (hidden line: the mesh as lines, the ground behind hidden) or lines (topo lines only).</summary>
	public string ViewStyle { get; init; } = "shaded";
	/// <summary>The mesh's colour: white, grey, green, tan or brown (shaded by the light, not by height).</summary>
	public string MeshColour { get; init; } = "green";
	/// <summary>The background grid under the ground.</summary>
	public bool ShowGrid { get; init; } = true;
	/// <summary>v1.5.4: names beside marks, captures and gates in the 3D views.</summary>
	public bool ShowNames { get; init; } = true;
	/// <summary>v1.5.4: codes beside marks and features (P-0007, R-01), to tell apart ones with the same name.</summary>
	public bool ShowCodes { get; init; } = true;
	/// <summary>v1.5.4: the key for Mark My Location while you're in the game ("" = none).</summary>
	public string MarkKey { get; init; } = "Ctrl+Shift+F7";
	/// <summary>v1.5.4: what the Flight Course view draws besides the course - the ground (mesh, ground map, captures) and marks with features.</summary>
	public bool CourseGround { get; init; } = true;
	/// <summary>After v2.0.6: Flight Course shows its library backgrounds (Flight Course ▸ Backgrounds), on their own switch.</summary>
	public bool CourseBackgrounds { get; init; } = true;
	public bool CourseMarks { get; init; } = true;
	/// <summary>v1.5.4: the mesh sliders (see <see cref="Uplink.Navigation.Terrain.MeshShaping"/>).</summary>
	public double MeshFollow { get; init; } = 0.7;
	public double MeshPower { get; init; } = 2;
	public int MeshSides { get; init; } = 3;
	public int MeshSmooth { get; init; }

	public Uplink.Navigation.Terrain.MeshShaping Shaping => new() { Follow = MeshFollow, Power = MeshPower, SidesNeeded = MeshSides, SmoothPasses = MeshSmooth };
	/// <summary>Colours of the marks' icons (#RRGGBB).</summary>
	public string PointColour { get; init; } = "#7FE3FF";
	public string PeakColour { get; init; } = "#FFD666";
	public string ValleyColour { get; init; } = "#5AA0FF";
	/// <summary>Heights drawn this many times taller, so gentle ground shows its shape (the files are never changed).</summary>
	public double HeightScale { get; init; } = 1;
	/// <summary>The terrain captures shown in 3D add their points to the mesh too.</summary>
	public bool MeshFromCaptures { get; init; } = true;

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "ground-map.json");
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
	private readonly Dictionary<string, StreamWriter> _live = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>Where the live points files go (one per body).</summary>
	public static string LiveFolder => Path.Combine(StorageFolders.TerrainFolder, "live");
	public static string LivePathFor(string body) => Path.Combine(LiveFolder, new string(body.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '_').ToArray()) + ".xyz");
	/// <summary>Points written to live files this session.</summary>
	public int LiveWritten { get; private set; }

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
		// Map as I Drive is Surveyor's (v2.0): with the plugin off, the map you have stays but nothing is added.
		if (!s.MapWhileDriving || !Plugins.Makes(Plugins.Surveyor)) { Skipped = null; _last = null; SaveIfDue(); return; }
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
		GroundGrid grid = Grid(body);
		grid.Add(ground, GroundGrid.Driven);
		AddedThisSession++;
		if (s.LiveFile) WriteLive(body, grid, ground);
		Skipped = null;
		SaveIfDue();
	}

	/// <summary>
	/// Mark My Location: you're on the ground here (standing, or parked), so the ground map's cell is set to exactly this
	/// point (and settled), and a mark is kept to show in 3D. Returns what it did, for the status line.
	/// </summary>
	public string Mark(Vec3 hereKm, string body, bool inVehicle, string name, string kind)
	{
		double r = Vec.Length(hereKm);
		if (r < 1e-6) return "no position yet";
		Vec3 ground = Vec.Sub(hereKm, Vec.Scale(hereKm, GroundMapping.HeightAboveGround(!inVehicle) / 1000 / r));
		GroundGrid grid = Grid(body);
		var (_, moved) = grid.Pin(ground);
		AddedThisSession++;
		if (GroundMapSettings.Current.LiveFile) WriteLive(body, grid, ground);
		Save(body);
		TerrainMark kept = TerrainMarks.Add(new TerrainMark { Body = body, Name = name, Kind = kind, X = ground.X, Y = ground.Y, Z = ground.Z });
		// v1.5.4: while a feature is collecting, each new mark on its moon or planet joins it.
		string joined = "";
		if (TerrainFeatures.Collecting && TerrainFeatures.ActiveId is { } fid && TerrainFeatures.Find(fid) is { } feature && string.Equals(feature.Body, body, StringComparison.OrdinalIgnoreCase))
		{
			TerrainFeatures.Append(fid, kept.Id);
			joined = $" Added to {feature.Label(true, true)} (point {feature.Marks.Count + 1}).";
		}
		Changed?.Invoke();
		string label = (name.Length > 0 ? "'" + name + "'" : TerrainMarkKinds.Label(kind).ToLowerInvariant()) + " (" + kept.Code + ")";
		return (moved is double m && Math.Abs(m) >= 0.1
			? $"Marked {label} - the ground here moved {(m > 0 ? "up" : "down")} {Math.Abs(m):0.0} m to where you are, and it's settled."
			: $"Marked {label} - the ground here is set to where you are, and it's settled.") + joined;
	}

	/// <summary>Appends a point to the body's live .xyz file (in the body's export frame), starting the file with its header.</summary>
	private void WriteLive(string body, GroundGrid grid, Vec3 ground)
	{
		try
		{
			if (!_live.TryGetValue(body, out StreamWriter? w))
			{
				Directory.CreateDirectory(LiveFolder);
				string path = LivePathFor(body);
				bool fresh = !File.Exists(path);
				w = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)) { AutoFlush = true };
				if (fresh) w.Write(TerrainExport.Header(body, grid.Frame, "live ground points, one per line, added as you drive"));
				_live[body] = w;
			}
			var (e, n, u) = grid.Frame.Local(ground);
			w.Write(TerrainExport.Line(e, n, u));
			LiveWritten++;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>Closes the live files (when the switch goes off, or the app closes).</summary>
	public void CloseLive()
	{
		foreach (StreamWriter w in _live.Values) { try { w.Dispose(); } catch (IOException) { } }
		_live.Clear();
	}

	/// <summary>
	/// After v2.0.6: what the 3D view meshes besides the ground map - picked marks, the terrain captures shown (when "Use the
	/// Terrain Captures Shown" is on), feature lines and the shaping sliders - so a saved or exported mesh is the one on
	/// screen. <see cref="GroundCells"/> follows Show in 3D: off, the ground map's own cells are left out, as in the view.
	/// </summary>
	public sealed record MeshExtras(IReadOnlyList<Vec3> Points, IReadOnlyList<IReadOnlyList<Vec3>> Lines, MeshShaping? Shaping, bool GroundCells = true);

	/// <summary>The points a mesh is built from: the ground map's cells (unless left out) and the extras.</summary>
	private static List<Vec3> MeshPoints(GroundGrid g, MeshExtras? extras)
	{
		var pts = extras is { GroundCells: false } ? new List<Vec3>() : g.Cells.Values.Select(c => c.Mean).ToList();
		if (extras != null) pts.AddRange(extras.Points);
		return pts;
	}

	/// <summary>The export frame: the ground map's fixed one, or (with no ground mapped yet) one at the first extra point.</summary>
	private static GroundFrame FrameFor(GroundGrid all, MeshExtras? extras) =>
		all.Count == 0 && extras is { Points.Count: > 0 } ? GroundFrame.At(extras.Points[0]) : all.Frame;

	/// <summary>The whole map of a body as a mesh in its export frame (driven cells only, when asked), plus the view's extras.</summary>
	public GroundSurface? Surface(string body, bool drivenOnly, MeshExtras? extras = null)
	{
		GroundGrid all = Grid(body);
		GroundGrid g = drivenOnly ? all.DrivenOnly() : all;
		GroundFrame f = FrameFor(all, extras);
		GroundMapSettings m = GroundMapSettings.Current;
		return GroundSurface.Build(MeshPoints(g, extras), f.OriginKm, f.East, f.North, f.Up, 1e7, g.CellM, maxNodes: 250000,
			stepM: m.MeshStepM, fillM: m.FillM, contourM: m.ContourM, lines: extras?.Lines, shaping: extras?.Shaping);
	}

	/// <summary>Files for Rhino and other tools: "obj" (mesh), "xyz" (one point per mapped cell), "dxf" (topo lines). Null when there's nothing.</summary>
	public string? Export(string body, string kind, bool drivenOnly, MeshExtras? extras = null)
	{
		GroundGrid all = Grid(body);
		GroundGrid g = drivenOnly ? all.DrivenOnly() : all;
		List<Vec3> pts = MeshPoints(g, extras);
		if (pts.Count == 0) return null;
		GroundFrame f = FrameFor(all, extras);
		if (kind == "xyz")
			return TerrainExport.Xyz(pts.Select(p => f.Local(p)), body, f, extras == null
				? $"ground points, one per {g.CellM:0} m cell (the mean of its readings)"
				: $"ground points: the ground map ({g.CellM:0} m cells) and the marks and captures the mesh was built from");
		if (Surface(body, drivenOnly, extras) is not { } s) return null;
		return kind == "dxf" ? TerrainExport.Dxf(s, body, f) : TerrainExport.Obj(s, body, f);
	}

	/// <summary>The body's ground as one 3D model (its mesh, topo lines and points), to save as any kind of file. Null: nothing mapped.</summary>
	public ShapeModel? Model(string body, bool drivenOnly, MeshExtras? extras = null)
	{
		ShapeModel? made = null;
		foreach (string kind in new[] { "obj", "dxf", "xyz" })
		{
			if (Export(body, kind, drivenOnly, extras) is not { } text || ShapeReader.Read("ground." + kind, System.Text.Encoding.UTF8.GetBytes(text), out _) is not { } part) continue;
			// v2.0.5: one layer per part (the topo keeps its major and minor layers), so it can be shown like an xref.
			made ??= new ShapeModel { UnitM = part.UnitM, Body = part.Body, Frame = part.Frame };
			int v0 = made.Vertices.Count;
			made.Vertices.AddRange(part.Vertices);
			made.Faces.AddRange(part.Faces.Select(f => (f.A + v0, f.B + v0, f.C + v0)));
			made.TagTo(made.LayerIndex("Ground Mesh"));
			for (int i = 0; i < part.Lines.Count; i++)
			{
				made.Lines.Add(part.Lines[i]);
				made.TagTo(made.LayerIndex(part.HasLayers && part.LineLayer[i] >= 0 ? part.Layers[part.LineLayer[i]] : "Topo"));
			}
			if (kind == "xyz") { made.Points.AddRange(part.Points); made.TagTo(made.LayerIndex("Ground Points")); }
		}
		return made;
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
		if (!GroundMapSettings.Current.LiveFile) CloseLive();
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
