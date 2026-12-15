using System;
using System.IO;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>This PC's coordinator key (race-control.key beside the app): Co-Driver signs back in with it by itself.</summary>
public static class SavedCoordinatorKey
{
	private static string FilePath => Path.Combine(AppContext.BaseDirectory, "race-control.key");

	public static string? Get()
	{
		try { return File.Exists(FilePath) && CoordinatorKeys.Normalise(File.ReadAllText(FilePath)) is { } k ? CoordinatorKeys.Format(k) : null; }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
	}

	public static void Set(string? key)
	{
		try
		{
			if (key == null || CoordinatorKeys.Normalise(key) is not { } bare) File.Delete(FilePath);
			else File.WriteAllText(FilePath, CoordinatorKeys.Format(bare) + Environment.NewLine);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
