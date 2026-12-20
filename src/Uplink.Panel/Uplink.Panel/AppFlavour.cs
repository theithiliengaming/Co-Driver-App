using System;
using System.IO;

namespace Uplink.Panel;

/// <summary>
/// One app, two faces: Co-Driver (ground racing) and Co-Pilot (ship racing). Both use the same position reading,
/// routes, server, party and panels; the switch changes the name and which pages and tabs come first. Kept in
/// app-flavour.txt beside the app.
/// </summary>
public static class AppFlavour
{
	public const string Driver = "driver";
	public const string Pilot = "pilot";

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "app-flavour.txt");

	public static string Current { get; private set; } = Load();
	public static bool IsPilot => Current == Pilot;
	public static string Name => IsPilot ? "Co-Pilot" : "Co-Driver";
	public static event Action? Changed;

	private static string Load()
	{
		try { return File.Exists(FilePath) && File.ReadAllText(FilePath).Trim() == Pilot ? Pilot : Driver; }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return Driver; }
	}

	public static void Set(string flavour)
	{
		string f = flavour == Pilot ? Pilot : Driver;
		if (f == Current) return;
		Current = f;
		try { File.WriteAllText(FilePath, f); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
