using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel;

/// <summary>
/// v1.4: the layouts racers made themselves (the old "My maps") become routes, once. Tracks now only come from Race
/// Control (shipped, from the Core, shared into lobbies, or a track file they hand out).
/// The original .pfmap files are kept where they were, just no longer listed; their ids are remembered in
/// my-maps-moved.json beside the app, so they're moved once and stay hidden. Tracks imported after this are listed.
/// </summary>
public static class MyMapsMove
{
	private static string Marker => Path.Combine(Uplink.Contracts.UserData.Folder, "my-maps-moved.json");

	private static HashSet<Guid>? _moved;

	/// <summary>The old "My maps" already turned into routes (hidden from Tracks).</summary>
	public static IReadOnlySet<Guid> Moved => _moved ??= Load();

	/// <summary>Turns each layout into a route the first time Co-Driver v1.4 runs. Returns what it did, or null.</summary>
	public static string? RunOnce(IReadOnlyList<LibraryMap> library, RouteStore routes)
	{
		if (File.Exists(Marker)) return null;
		var moved = new HashSet<Guid>();
		var made = new List<string>();
		foreach (LibraryMap entry in library.Where(m => m.Source == MapSource.Local))
		{
			MapDefinition layout = entry.Map;
			MapDefinition? official = library
				.Where(m => m.Source is MapSource.Core or MapSource.Shipped && m.Map.Frame.Container == layout.Frame.Container)
				.OrderBy(m => m.Source == MapSource.Core ? 0 : 1)
				.Select(m => m.Map)
				.FirstOrDefault();
			RouteLayer route = TrackRoutes.FromTrack(layout, official);
			if (routes.All.Any(r => r.Name == route.Name)) route.Name = RouteLayer.Trimmed(route.Name + " (from my maps)");
			if (routes.Save(route, out string? _))
			{
				moved.Add(layout.Id);
				made.Add(route.Name);
			}
		}
		_moved = moved;
		try { File.WriteAllText(Marker, JsonSerializer.Serialize(moved.Select(g => g.ToString()).ToArray())); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return made.Count == 0 ? null : $"Your {made.Count} map{(made.Count == 1 ? " is a route" : "s are routes")} now (Routes ▸ My Routes): {string.Join(", ", made)}";
	}

	private static HashSet<Guid> Load()
	{
		try
		{
			if (File.Exists(Marker) && JsonSerializer.Deserialize<string[]>(File.ReadAllText(Marker)) is { } ids)
				return ids.Select(s => Guid.TryParse(s, out Guid g) ? g : Guid.Empty).Where(g => g != Guid.Empty).ToHashSet();
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new HashSet<Guid>();
	}
}
