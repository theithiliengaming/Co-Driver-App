using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Navigation.Flight;

namespace Uplink.Panel;

/// <summary>Flight courses on disk: one .flight.json each, in Settings ▸ My files' flight courses folder.</summary>
public static class FlightCourseStore
{
	public static string Folder => StorageFolders.FlightFolder;
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	public static event Action? Changed;

	public static string PathFor(string name)
	{
		string safe = new string(name.Select(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : '_').ToArray()).Trim();
		return Path.Combine(Folder, (safe.Length == 0 ? "course" : safe) + ".flight.json");
	}

	public static IReadOnlyList<(string Path, FlightCourse Course)> All()
	{
		var list = new List<(string, FlightCourse)>();
		try
		{
			if (!Directory.Exists(Folder)) return list;
			foreach (string f in Directory.GetFiles(Folder, "*.flight.json").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
				if (Load(f) is { } c) list.Add((f, c));
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return list;
	}

	public static FlightCourse? Load(string path)
	{
		try { return JsonSerializer.Deserialize<FlightCourse>(File.ReadAllText(path), Json); }
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException or NotSupportedException) { return null; }
	}

	/// <summary>Saves under its name (renaming moves the file). Returns the path, or null with why.</summary>
	public static (string? Path, string? Problem) Save(FlightCourse course, string? oldPath = null)
	{
		try
		{
			Directory.CreateDirectory(Folder);
			string path = PathFor(course.Name);
			File.WriteAllText(path, JsonSerializer.Serialize(course, Json));
			if (oldPath != null && !string.Equals(Path.GetFullPath(oldPath), Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase) && File.Exists(oldPath)) File.Delete(oldPath);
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

	public static string Serialise(FlightCourse c) => JsonSerializer.Serialize(c, Json);
}
