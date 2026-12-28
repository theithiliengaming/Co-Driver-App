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
	/// <summary>The letter a mark's code starts with (v1.5.4): P-0001, K-0001 (peak), V-0001.</summary>
	public static string Prefix(string kind) => kind switch { Peak => "K", Valley => "V", _ => "P" };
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
	/// <summary>v1.5.4: a short code that tells marks apart even when they share a name (P-0007). Never reused.</summary>
	public string Code { get; init; } = "";

	/// <summary>Its label: name and/or code, as the Names and Codes switches say.</summary>
	public string Label(bool names, bool codes)
	{
		string name = Name.Length > 0 ? Name : TerrainMarkKinds.Label(Kind);
		return names && codes && Code.Length > 0 ? name + "  " + Code : names ? name : codes ? Code : "";
	}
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

	/// <summary>Adds a mark, giving it the next code for its kind when it has none. Returns the mark as kept.</summary>
	public static TerrainMark Add(TerrainMark mark)
	{
		TerrainMark kept = mark;
		Edit(l => { kept = mark.Code.Length > 0 ? mark : mark with { Code = NextCode(l, mark.Kind) }; l.Add(kept); });
		return kept;
	}

	/// <summary>Renames a mark (its code stays).</summary>
	public static void Rename(string id, string name) { Edit(l => { int i = l.FindIndex(m => m.Id == id); if (i >= 0) l[i] = l[i] with { Name = name.Trim() }; }); }

	public static TerrainMark? Find(string id) => All.FirstOrDefault(m => m.Id == id);

	/// <summary>The next code for a kind: one more than the highest used so far (codes are never reused).</summary>
	private static string NextCode(IEnumerable<TerrainMark> marks, string kind)
	{
		string prefix = TerrainMarkKinds.Prefix(kind) + "-";
		int top = marks.Select(m => m.Code.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(m.Code.AsSpan(prefix.Length), out int n) ? n : 0).DefaultIfEmpty(0).Max();
		return prefix + (top + 1).ToString("0000", System.Globalization.CultureInfo.InvariantCulture);
	}

	public static void Remove(string id) { Edit(l => l.RemoveAll(m => m.Id == id)); TerrainFeatures.Forget(id); }

	/// <summary>v2.0.5: adds many marks at once (one save), each with its next code.</summary>
	public static int AddMany(IEnumerable<TerrainMark> marks)
	{
		int n = 0;
		Edit(l => { foreach (TerrainMark m in marks) { l.Add(m.Code.Length > 0 ? m : m with { Code = NextCode(l, m.Kind) }); n++; } });
		return n;
	}

	/// <summary>v2.0.5: removes many marks at once (one save).</summary>
	public static void RemoveMany(IEnumerable<string> ids)
	{
		var gone = new HashSet<string>(ids);
		if (gone.Count == 0) return;
		Edit(l => l.RemoveAll(m => gone.Contains(m.Id)));
		foreach (string id in gone) TerrainFeatures.Forget(id);
	}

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
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<List<TerrainMark>>(File.ReadAllText(FilePath), Json) is { } l)
			{
				// Marks made before v1.5.4 get their codes once, oldest first.
				if (l.Any(m => m.Code.Length == 0))
				{
					var done = new List<TerrainMark>();
					foreach (TerrainMark m in l.OrderBy(m => m.MarkedUtc)) done.Add(m.Code.Length > 0 ? m : m with { Code = NextCode(done.Concat(l.Where(x => x.Code.Length > 0)), m.Kind) });
					l = l.Select(m => done.First(d => d.Id == m.Id)).ToList();
					try { File.WriteAllText(FilePath, JsonSerializer.Serialize(l, Json)); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
				}
				return l;
			}
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new List<TerrainMark>();
	}
}
