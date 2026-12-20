using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>What a mark on the ground is: a plain point, the top of a peak, or the bottom of a valley.</summary>
public static class TerrainMarkKinds
{
	public const string Point = "point";
	public const string Peak = "peak";
	public const string Valley = "valley";
	public static readonly string[] All = { Point, Peak, Valley };
	public static string Label(string kind) => kind switch { Peak => "Peak", Valley => "Valley", _ => "Point" };
}

/// <summary>A place marked on the ground (Mark My Location), body-local km, shown as an icon in Maps ▸ 3D (Terrain).</summary>
public sealed record TerrainMark
{
	public string Id { get; init; } = Guid.NewGuid().ToString("N");
	public string Body { get; init; } = "";
	public string Name { get; init; } = "";
	public string Kind { get; init; } = TerrainMarkKinds.Point;
	public double X { get; init; }
	public double Y { get; init; }
	public double Z { get; init; }
	public DateTime MarkedUtc { get; init; } = DateTime.UtcNow;
}

/// <summary>The marks, in the terrain folder (marks.json). Stays on this PC like the rest of the terrain.</summary>
public static class TerrainMarks
{
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	private static List<TerrainMark>? _all;
	public static event Action? Changed;

	public static string FilePath => Path.Combine(StorageFolders.TerrainFolder, "marks.json");

	public static IReadOnlyList<TerrainMark> All => _all ??= Load();

	public static IEnumerable<TerrainMark> On(string body) => All.Where(m => string.Equals(m.Body, body, StringComparison.OrdinalIgnoreCase));

	public static void Add(TerrainMark mark) { Edit(l => l.Add(mark)); }

	public static void Remove(string id) { Edit(l => l.RemoveAll(m => m.Id == id)); }

	private static void Edit(Action<List<TerrainMark>> change)
	{
		List<TerrainMark> list = All.ToList();
		change(list);
		_all = list;
		try
		{
			Directory.CreateDirectory(StorageFolders.TerrainFolder);
			File.WriteAllText(FilePath, JsonSerializer.Serialize(list, Json));
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	private static List<TerrainMark> Load()
	{
		try { if (File.Exists(FilePath) && JsonSerializer.Deserialize<List<TerrainMark>>(File.ReadAllText(FilePath), Json) is { } l) return l; }
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new List<TerrainMark>();
	}
}
