using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Uplink.Panel;

/// <summary>
/// Uplink was renamed Co-Driver, and the app keeps its data next to its program file. When Co-Driver starts in a
/// fresh folder, this brings over what a racer made in their old Uplink folder: settings (with the server login),
/// routes, saved places, recordings, their own maps and a few small state files. Nothing is overwritten, and the
/// old folder is left as it is.
/// </summary>
public static class UplinkCarryOver
{
	/// <summary>Files copied when this folder does not have them yet.</summary>
	public static readonly string[] Files =
	{
		"panel-settings.json", "appearance.json", "nav-points.json", "nav-corrections.json",
		"pending-arrivals.json", "pending-crew.json", "offered-to-races.txt", "party-local.json"
	};

	/// <summary>Folders merged in: anything inside them this folder does not have yet.</summary>
	public static readonly string[] Folders = { "routes", "runs", "maps" };

	/// <summary>Folder names an old Uplink install is usually in, beside this one.</summary>
	public static readonly string[] OldNames = { "Uplink", "Uplink-win-x64" };

	/// <summary>True when this folder has no settings of its own yet (a first start).</summary>
	public static bool IsFresh(string here) => !File.Exists(Path.Combine(here, "panel-settings.json"));

	/// <summary>An old Uplink folder beside <paramref name="here"/> (same parent) that has settings, or null.</summary>
	public static string? FindBeside(string here)
	{
		string? parent = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(here));
		if (parent == null) return null;
		foreach (string name in OldNames)
		{
			string candidate = Path.Combine(parent, name);
			if (!Same(candidate, here) && LooksLikeUplink(candidate)) return candidate;
		}
		return null;
	}

	/// <summary>A folder with Uplink's settings file (the only thing every Uplink folder has once used).</summary>
	public static bool LooksLikeUplink(string folder) => File.Exists(Path.Combine(folder, "panel-settings.json"));

	/// <summary>Copies what is missing from <paramref name="from"/> into <paramref name="to"/>. Returns what was brought over.</summary>
	public static List<string> Copy(string from, string to)
	{
		var done = new List<string>();
		foreach (string file in Files)
		{
			string source = Path.Combine(from, file);
			string target = Path.Combine(to, file);
			if (File.Exists(source) && !File.Exists(target))
			{
				File.Copy(source, target);
				done.Add(file);
			}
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
			if (copied > 0) done.Add(folder + "/ (" + copied + " files)");
		}
		return done;
	}

	/// <summary>At start: in a fresh Co-Driver folder with an old Uplink folder beside it, bring its data over. Never throws.</summary>
	public static string? OnStart(string here)
	{
		try
		{
			if (!IsFresh(here)) return null;
			string? old = FindBeside(here);
			if (old == null) return null;
			List<string> done = Copy(old, here);
			return done.Count == 0 ? null : "Brought over from " + old + ": " + string.Join(", ", done);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			return "Could not bring over the Uplink settings: " + ex.Message;
		}
	}

	private static bool Same(string a, string b) =>
		string.Equals(Path.GetFullPath(Path.TrimEndingDirectorySeparator(a)), Path.GetFullPath(Path.TrimEndingDirectorySeparator(b)), StringComparison.OrdinalIgnoreCase);
}
