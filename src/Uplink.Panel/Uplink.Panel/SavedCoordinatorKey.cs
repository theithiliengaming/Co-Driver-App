using System;
using System.IO;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>
/// This PC's coordinator key and the name that goes with it (race-control.key beside the app, kept by updates): Co-Driver
/// signs back in with them by itself. The passphrase is never saved.
/// </summary>
public static class SavedCoordinatorKey
{
	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "race-control.key");

	private static string[] Lines()
	{
		try { return File.Exists(FilePath) ? File.ReadAllLines(FilePath) : Array.Empty<string>(); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return Array.Empty<string>(); }
	}

	public static string? Get() => Lines() is { Length: > 0 } l && CoordinatorKeys.Normalise(l[0]) is { } k ? CoordinatorKeys.Format(k) : null;

	/// <summary>The name saved with the key.</summary>
	public static string? Name() => Lines() is { Length: > 1 } l && EventNames.Clean(l[1]) is { } n ? n : null;

	public static void Set(string? key, string? name = null)
	{
		try
		{
			if (key == null || CoordinatorKeys.Normalise(key) is not { } bare) File.Delete(FilePath);
			else File.WriteAllText(FilePath, CoordinatorKeys.Format(bare) + Environment.NewLine + (EventNames.Clean(name) ?? Name() ?? "") + Environment.NewLine);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
