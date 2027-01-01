using System;

namespace Uplink.Navigation;

/// <summary>
/// v2.1.5 (owner, 1 Jan 2027): Arena Commander. Its race maps (for example Crossroads of Crime, raced as Hathor
/// Highlands) are built as a small planet that r_DisplayInfo names just "planet", 1,000 km in radius, centered at 0,0,0
/// and not turning. Uplink treats it like a moon, so routes, flight courses, practice and races work there. Every Arena
/// Commander map reads as the same "planet", so a route or course names its map itself (its Place).
/// </summary>
public static class ArenaCommander
{
	public const string System = "Arena Commander";

	/// <summary>The container name r_DisplayInfo shows on an Arena Commander map.</summary>
	public const string Container = "planet";

	public static bool Is(string? systemOrContainer) =>
		string.Equals(systemOrContainer, System, StringComparison.OrdinalIgnoreCase) || string.Equals(systemOrContainer, Container, StringComparison.Ordinal);
}
