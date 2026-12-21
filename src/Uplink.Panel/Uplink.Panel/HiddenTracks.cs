using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Uplink.Panel;

/// <summary>
/// Tracks shipped with Co-Driver that the racer took off their Tracks list (hidden-tracks.txt in the Co-Driver folder, one id a line).
/// The files stay with the app - updates put them back - so routes built on them keep working; they just aren't listed.
/// </summary>
public static class HiddenTracks
{
	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "hidden-tracks.txt");
	private static HashSet<string>? _ids;

	public static event Action? Changed;

	private static HashSet<string> Ids
	{
		get
		{
			if (_ids != null) return _ids;
			try { _ids = File.Exists(FilePath) ? File.ReadAllLines(FilePath).Select(l => l.Trim()).Where(l => l.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase) : new HashSet<string>(StringComparer.OrdinalIgnoreCase); }
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase); }
			return _ids;
		}
	}

	public static int Count => Ids.Count;

	public static bool IsHidden(Guid id) => Ids.Contains(id.ToString());

	public static void Hide(Guid id) { if (Ids.Add(id.ToString())) Save(); }

	public static void ShowAll() { if (Ids.Count == 0) return; Ids.Clear(); Save(); }

	private static void Save()
	{
		try { File.WriteAllLines(FilePath, Ids.OrderBy(x => x)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
