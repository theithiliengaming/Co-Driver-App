using System;
using System.IO;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>
/// Where Co-Driver keeps your own files: routes, Rally Card decks and saved runs. Each defaults to a folder beside the
/// app (kept by updates); Settings ▸ My files can point any of them somewhere else. Kept in storage-folders.json.
/// </summary>
public sealed record StorageFolders
{
	public string? Routes { get; init; }
	public string? Decks { get; init; }
	public string? Runs { get; init; }
	public string? Flight { get; init; }
	public string? Terrain { get; init; }

	public static string DefaultRoutes => Path.Combine(Uplink.Contracts.UserData.Folder, "routes");
	public static string DefaultDecks => Path.Combine(Uplink.Contracts.UserData.Folder, "rally-decks");
	public static string DefaultFlight => Path.Combine(Uplink.Contracts.UserData.Folder, "flight-courses");
	public static string FlightFolder => Usable(Current.Flight) ?? DefaultFlight;
	public static string DefaultTerrain => Path.Combine(Uplink.Contracts.UserData.Folder, "terrain");
	/// <summary>Terrain captures (Maps ▸ 3D & terrain), one .terrain.json per layer.</summary>
	public static string TerrainFolder => Usable(Current.Terrain) ?? DefaultTerrain;
	public static string DefaultRuns => Path.Combine(Uplink.Contracts.UserData.Folder, "runs", "ghosts");

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "storage-folders.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static StorageFolders Current { get; private set; } = Load();

	/// <summary>The routes folder Co-Driver started with (routes change folder at the next start).</summary>
	public static readonly string RoutesAtStart = Usable(Current.Routes) ?? DefaultRoutes;

	public static string RoutesFolder => Usable(Current.Routes) ?? DefaultRoutes;
	public static string DecksFolder => Usable(Current.Decks) ?? DefaultDecks;
	public static string RunsFolder => Usable(Current.Runs) ?? DefaultRuns;

	private static string? Usable(string? path) => string.IsNullOrWhiteSpace(path) || !Path.IsPathRooted(path) ? null : path;

	private static StorageFolders Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<StorageFolders>(File.ReadAllText(FilePath), Json) is { } s) return s;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new StorageFolders();
	}

	public static void Set(StorageFolders folders)
	{
		Current = folders;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(folders, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>Copies the files of one folder into another (never overwriting). Returns how many were copied, or why not.</summary>
	public static (int Copied, string? Problem) CopyAll(string from, string to, bool withSubfolders = false)
	{
		try
		{
			if (withSubfolders && Directory.Exists(from) && Path.GetFullPath(to).TrimEnd('\\', '/').StartsWith(Path.GetFullPath(from).TrimEnd('\\', '/') + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
				return (0, "pick a folder outside the current one");
			Directory.CreateDirectory(to);
			if (!Directory.Exists(from) || Path.GetFullPath(from).TrimEnd('\\', '/').Equals(Path.GetFullPath(to).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase)) return (0, null);
			int n = 0;
			foreach (string file in Directory.GetFiles(from))
			{
				string target = Path.Combine(to, Path.GetFileName(file));
				if (File.Exists(target)) continue;
				File.Copy(file, target);
				n++;
			}
			if (withSubfolders)
				foreach (string dir in Directory.GetDirectories(from))
				{
					var (sub, problem) = CopyAll(dir, Path.Combine(to, Path.GetFileName(dir)), true);
					if (problem != null) return (n + sub, problem);
					n += sub;
				}
			return (n, null);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { return (0, ex.Message); }
	}
}
