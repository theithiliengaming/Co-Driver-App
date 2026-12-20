using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Uplink.Navigation.Terrain;

namespace Uplink.Panel;

/// <summary>
/// Terrain files (one .terrain.json per layer) in the terrain folder beside the app. Separate from courses and routes so
/// any course or route can show them, and so they can be uploaded later. Flown layers come from game telemetry and stay
/// on this PC; only driven layers can be exported for sharing.
/// </summary>
public static class TerrainStore
{
	public static string Folder => StorageFolders.TerrainFolder;
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = false, Converters = { new JsonStringEnumConverter() } };
	public static event Action? Changed;

	/// <summary>Layers hidden in the 3D view (by id); the rest show on their body.</summary>
	public static readonly HashSet<string> Hidden = new();

	public static string PathFor(string name)
	{
		string safe = new string(name.Select(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : '_').ToArray()).Trim();
		return Path.Combine(Folder, (safe.Length == 0 ? "terrain" : safe) + ".terrain.json");
	}

	public static IReadOnlyList<(string Path, TerrainLayer Layer)> All()
	{
		var list = new List<(string, TerrainLayer)>();
		try
		{
			if (!Directory.Exists(Folder)) return list;
			foreach (string f in Directory.GetFiles(Folder, "*.terrain.json").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
				if (Load(f) is { } l) list.Add((f, l));
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return list;
	}

	public static TerrainLayer? Load(string path)
	{
		try { return Parse(File.ReadAllText(path)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
	}

	public static TerrainLayer? Parse(string json)
	{
		try
		{
			TerrainLayer? l = JsonSerializer.Deserialize<TerrainLayer>(json, Json);
			return l == null || l.Samples.Count == 0 || l.Samples.Any(s => s.Length < 3) ? null : l;
		}
		catch (Exception ex) when (ex is JsonException or NotSupportedException) { return null; }
	}

	/// <summary>Saves a layer under a name no other layer uses. Returns the path, or null with why.</summary>
	public static (string? Path, string? Problem) Save(TerrainLayer layer)
	{
		try
		{
			Directory.CreateDirectory(Folder);
			string path = PathFor(layer.Name);
			for (int i = 2; File.Exists(path) && Load(path)?.Id != layer.Id; i++) path = PathFor(layer.Name + " (" + i + ")");
			File.WriteAllText(path, Serialise(layer));
			Changed?.Invoke();
			return (path, null);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { return (null, ex.Message); }
	}

	public static void Delete(string path)
	{
		try { if (File.Exists(path)) File.Delete(path); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	public static string Serialise(TerrainLayer layer) => JsonSerializer.Serialize(layer, Json);

	public static void Touched() => Changed?.Invoke();
}
