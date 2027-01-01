using System;

namespace Uplink.Navigation;

/// <summary>
/// v2.1.4 (owner, 1 Jan 2027): Arena Commander. Its race maps (for example Crossroads of Crime, raced as Hathor
/// Highlands) are built as a small planet that r_DisplayInfo names just "planet", 1,000 km in radius, centered at 0,0,0
/// and not turning. Uplink treats it like a moon, so routes, flight courses, practice and races work there. Every Arena
/// Commander map built this way reads as the same "planet", so a route or course names its map itself (its Place).
/// Other maps are on a named body away from 0,0,0 (Ellis 3, "ellis3"); those don't turn either.
/// </summary>
public static class ArenaCommander
{
	public const string System = "Arena Commander";

	/// <summary>The container name r_DisplayInfo shows on an Arena Commander map built round 0,0,0.</summary>
	public const string Container = "planet";

	/// <summary>
	/// The places r_DisplayInfo names on Arena Commander maps: "planet" (e.g. Crossroads of Crime) and "ellis3" (Winner's Circle, a map
	/// on Ellis 3, read 1 Jan 2027). More are added to assets/sc_containers.csv as they're read.
	/// </summary>
	public static readonly string[] Containers = { "planet", "ellis3" };

	public static bool Is(string? systemOrContainer) =>
		string.Equals(systemOrContainer, System, StringComparison.OrdinalIgnoreCase)
		|| Array.Exists(Containers, c => string.Equals(c, systemOrContainer, StringComparison.OrdinalIgnoreCase));
}
