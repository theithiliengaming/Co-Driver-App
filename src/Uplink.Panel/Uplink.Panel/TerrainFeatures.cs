using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>
/// What a group of marks describes (v1.5.4). Lines (ridge, valley, draw, spur, cliff) guide the 3D mesh: the ground along
/// them runs straight between their marks, so like points connect. The others name a place or an area.
/// </summary>
public static class TerrainFeatureKinds
{
	public const string Ridge = "ridge";
	public const string Valley = "valley";
	public const string Draw = "draw";
	public const string Spur = "spur";
	public const string Cliff = "cliff";
	public const string Saddle = "saddle";
	public const string Peak = "peak";
	public const string Outpost = "outpost";
	public const string Other = "other";
	public static readonly string[] All = { Ridge, Valley, Draw, Spur, Cliff, Saddle, Peak, Outpost, Other };

	public static string Label(string kind) => kind switch
	{
		Ridge => "Ridge", Valley => "Valley", Draw => "Draw", Spur => "Spur", Cliff => "Cliff", Saddle => "Saddle",
		Peak => "Peak", Outpost => "Outpost", _ => "Other"
	};

	/// <summary>The letter its code starts with: R-01 (ridge), V-01, D-01, S-01 (spur), C-01, A-01 (saddle), K-01, O-01, X-01.</summary>
	public static string Prefix(string kind) => kind switch
	{
		Ridge => "R", Valley => "V", Draw => "D", Spur => "S", Cliff => "C", Saddle => "A", Peak => "K", Outpost => "O", _ => "X"
	};

	/// <summary>Whether it's a line the 3D mesh follows.</summary>
	public static bool GuidesMesh(string kind) => kind is Ridge or Valley or Draw or Spur or Cliff;

	/// <summary>Its color in 3D (#RRGGBB).</summary>
	public static string Colour(string kind) => kind switch
	{
		Ridge => "#FF8A3D", Valley => "#5AA0FF", Draw => "#3DD6E6", Spur => "#FFD666", Cliff => "#FF5F6D", Saddle => "#C39BFF",
		Peak => "#FFE55F", Outpost => "#5FE0A0", _ => "#E6E4DE"
	};
}

/// <summary>A named group of marks on one moon or planet, in order (v1.5.4).</summary>
public sealed record TerrainFeature
{
	public string Id { get; init; } = Guid.NewGuid().ToString("N");
	public string Body { get; init; } = "";
	public string Kind { get; init; } = TerrainFeatureKinds.Ridge;
	public string Name { get; init; } = "";
	/// <summary>A short code that tells features apart (R-01), never reused.</summary>
	public string Code { get; init; } = "";
	/// <summary>The marks in it, in order (mark ids).</summary>
	public List<string> Marks { get; init; } = new();
	/// <summary>Whether a line feature guides the 3D mesh (on unless switched off).</summary>
	public bool GuidesMesh { get; init; } = true;

	public string Label(bool names, bool codes)
	{
		string name = Name.Length > 0 ? Name : TerrainFeatureKinds.Label(Kind);
		return names && codes && Code.Length > 0 ? name + "  " + Code : names ? name : codes ? Code : "";
	}
}

/// <summary>The features, in the terrain folder (features.json), beside the marks. Stays on this PC.</summary>
public static class TerrainFeatures
{
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	private static List<TerrainFeature>? _all;
	public static event Action? Changed;

	public static string FilePath => Path.Combine(StorageFolders.TerrainFolder, "features.json");

	public static IReadOnlyList<TerrainFeature> All => _all ??= Load();

	public static IEnumerable<TerrainFeature> On(string body) => All.Where(f => string.Equals(f.Body, body, StringComparison.OrdinalIgnoreCase));

	public static TerrainFeature? Find(string id) => All.FirstOrDefault(f => f.Id == id);

	/// <summary>
	/// The feature that new marks join while <see cref="Collecting"/> is on (Mark My Location or its hotkey), so a ridge can be
	/// walked mark by mark. Kept while Uplink runs.
	/// </summary>
	public static string? ActiveId { get; private set; }
	public static bool Collecting { get; private set; }

	public static void SetActive(string? id, bool collecting)
	{
		ActiveId = id;
		Collecting = id != null && collecting;
		Changed?.Invoke();
	}

	public static TerrainFeature Create(string body, string kind, string name)
	{
		TerrainFeature made = new TerrainFeature { Body = body, Kind = kind, Name = name.Trim() };
		Edit(l => { made = made with { Code = NextCode(l, kind) }; l.Add(made); });
		return made;
	}

	public static void Update(TerrainFeature feature) { Edit(l => { int i = l.FindIndex(f => f.Id == feature.Id); if (i >= 0) l[i] = feature; }); }

	public static void Remove(string id)
	{
		if (ActiveId == id) { ActiveId = null; Collecting = false; }
		Edit(l => l.RemoveAll(f => f.Id == id));
	}

	/// <summary>Adds a mark to the end of a feature (once).</summary>
	public static void Append(string featureId, string markId)
	{
		Edit(l =>
		{
			int i = l.FindIndex(f => f.Id == featureId);
			if (i >= 0 && !l[i].Marks.Contains(markId)) l[i] = l[i] with { Marks = l[i].Marks.Append(markId).ToList() };
		});
	}

	/// <summary>A mark was deleted: it leaves every feature.</summary>
	public static void Forget(string markId)
	{
		if (!All.Any(f => f.Marks.Contains(markId))) return;
		Edit(l => { for (int i = 0; i < l.Count; i++) if (l[i].Marks.Contains(markId)) l[i] = l[i] with { Marks = l[i].Marks.Where(m => m != markId).ToList() }; });
	}

	/// <summary>The feature's marks that still exist, in order.</summary>
	public static IReadOnlyList<TerrainMark> MarksOf(TerrainFeature f) => f.Marks.Select(TerrainMarks.Find).OfType<TerrainMark>().ToList();

	private static string NextCode(IEnumerable<TerrainFeature> features, string kind)
	{
		string prefix = TerrainFeatureKinds.Prefix(kind) + "-";
		int top = features.Select(f => f.Code.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(f.Code.AsSpan(prefix.Length), out int n) ? n : 0).DefaultIfEmpty(0).Max();
		return prefix + (top + 1).ToString("00", System.Globalization.CultureInfo.InvariantCulture);
	}

	private static void Edit(Action<List<TerrainFeature>> change)
	{
		List<TerrainFeature> list = All.ToList();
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

	private static List<TerrainFeature> Load()
	{
		try { if (File.Exists(FilePath) && JsonSerializer.Deserialize<List<TerrainFeature>>(File.ReadAllText(FilePath), Json) is { } l) return l; }
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new List<TerrainFeature>();
	}
}
