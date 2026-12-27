using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Uplink.Contracts;

/// <summary>
/// Where Co-Driver keeps what belongs to the racer - settings, logins (encrypted for the Windows user), the telemetry
/// passphrase, routes, runs, decks, courses, terrain and tracks - from v1.4.1: a folder of the Windows user's own,
/// %LOCALAPPDATA%\Interstellar\Co-Driver, not the folder the program is in. So updating, reinstalling or unzipping a
/// fresh download into any folder finds the same login, telemetry and routes.
/// The first start of v1.4.1 copies what's beside the program into it (<see cref="MoveIn"/>); the originals are left.
/// A file named portable.txt beside the program keeps everything beside the program instead (a USB stick, testing).
/// Off Windows (the checks) it is the program's folder, as before.
/// </summary>
public static class UserData
{
	private static string? _folder;

	/// <summary>The racer's Co-Driver folder (made if missing).</summary>
	public static string Folder => _folder ??= Resolve();

	/// <summary>A file or folder in the racer's Co-Driver folder.</summary>
	public static string In(string name) => Path.Combine(Folder, name);

	/// <summary>The program's own folder (shipped files: Assets, tracks, version.json).</summary>
	public static string AppFolder => AppContext.BaseDirectory;

	/// <summary>True when the racer's files live somewhere other than beside the program.</summary>
	public static bool Separate => !Same(Folder, AppFolder);

	private static string Resolve()
	{
		string folder = AppFolder;
		try
		{
			string? set = Environment.GetEnvironmentVariable("CODRIVER_DATA");
			if (!string.IsNullOrWhiteSpace(set)) folder = set;
			else if (OperatingSystem.IsWindows() && !File.Exists(Path.Combine(AppFolder, "portable.txt")))
			{
				string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
				if (local.Length > 0) folder = Path.Combine(local, "Interstellar", "Co-Driver");
			}
			else if (!OperatingSystem.IsWindows() && !File.Exists(Path.Combine(AppFolder, "portable.txt")))
			{
				// Uplink for Linux (v2.0): ~/.local/share/Interstellar/Uplink. An AppImage's own folder is read-only, and an
				// update replaces the program folder, so the racer's files never live there.
				string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
				if (local.Length > 0) folder = Path.Combine(local, "Interstellar", "Uplink");
			}
			Directory.CreateDirectory(folder);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
		{
			folder = AppFolder;
		}
		return folder;
	}

	/// <summary>The racer's files that may sit beside the program (from before v1.4.1).</summary>
	public static readonly string[] Files =
	{
		"panel-settings.json", "appearance.json", "nav-points.json", "nav-corrections.json", "pending-arrivals.json",
		"pending-crew.json", "offered-to-races.txt", "party-local.json", "party-memory.json", "race-hud.json", "start-mode.json",
		"race-control.key", "rally-cards.json", "game-telemetry.json", "telemetry-panels.json", "storage-folders.json",
		"flight-bests.json", "flight-hud.json", "ground-map.json", "heading-tape.json", "trip-meter.json", "my-maps-moved.json",
		"examples-installed.txt", "overlay-layout.json", "overlay-extras.json", "group-panels.json", "app-flavour.txt",
		"routes-overlay.json", "route-map.json", "feed-check.json"
	};

	/// <summary>The racer's folders that may sit beside the program.</summary>
	public static readonly string[] Folders = { "routes", "runs", "rally-decks", "flight-courses", "terrain", "maps-local", "maps-core", "maps-lobby", "feed-check-stills" };

	private const string Marker = "came-from.txt";

	/// <summary>
	/// The first time this folder is used: copies the racer's files from beside the program into it. Nothing in this
	/// folder is overwritten, and the originals are left where they were. Returns what was brought over, or null.
	/// </summary>
	public static string? MoveIn(string from, string to)
	{
		if (Same(from, to) || File.Exists(Path.Combine(to, Marker))) return null;
		try
		{
			Directory.CreateDirectory(to);
			// Only a folder that has never been used gets the old files: once it has settings, it's the racer's.
			List<string> done = File.Exists(Path.Combine(to, "panel-settings.json")) ? new List<string>() : Copy(from, to, replaceSettings: false);
			File.WriteAllText(Path.Combine(to, Marker), from + Environment.NewLine + DateTime.UtcNow.ToString("o") + Environment.NewLine);
			return done.Count == 0 ? null : "Your settings, logins and files are now kept in " + to + " (copied from " + from + "): " + string.Join(", ", done.Take(8)) + (done.Count > 8 ? ", …" : "");
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			return "Some of your files couldn't be brought over from " + from + ": " + ex.Message;
		}
	}

	/// <summary>True when <paramref name="folder"/> holds a Co-Driver's settings (an older install, or a Co-Driver folder).</summary>
	public static bool HasSettings(string folder) => File.Exists(Path.Combine(folder, "panel-settings.json"));

	/// <summary>
	/// Copies the racer's files from <paramref name="from"/> (an older Co-Driver install) into <paramref name="to"/>.
	/// With <paramref name="replaceSettings"/>, its settings files replace the ones here (the racer asked for them);
	/// in folders (routes, runs…) nothing already here is replaced. Returns what was copied.
	/// </summary>
	public static List<string> Copy(string from, string to, bool replaceSettings)
	{
		var done = new List<string>();
		foreach (string file in Files)
		{
			string source = Path.Combine(from, file), target = Path.Combine(to, file);
			if (!File.Exists(source) || Same(source, target) || (File.Exists(target) && !replaceSettings)) continue;
			File.Copy(source, target, overwrite: true);
			done.Add(file);
		}
		foreach (string folder in Folders)
		{
			string source = Path.Combine(from, folder);
			if (!Directory.Exists(source)) continue;
			int copied = 0;
			foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
			{
				string target = Path.Combine(to, folder, Path.GetRelativePath(source, file));
				if (File.Exists(target)) continue;
				Directory.CreateDirectory(Path.GetDirectoryName(target)!);
				File.Copy(file, target);
				copied++;
			}
			if (copied > 0) done.Add(folder + " (" + copied + ")");
		}
		return done;
	}

	private static bool Same(string a, string b) =>
		string.Equals(Path.GetFullPath(a).TrimEnd('\\', '/'), Path.GetFullPath(b).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
}
