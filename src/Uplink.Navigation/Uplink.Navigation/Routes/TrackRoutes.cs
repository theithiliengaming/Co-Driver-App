using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>
/// Tracks and routes, both ways (v1.4). A track (a .pfmap) is what Race Control hands out; a route is the racer's own.
/// A racer's own layouts (the old "My maps") become routes, and a route can be exported as a track file for Race Control
/// to import into the Core. Points keep their place on the body (container-local km) both ways.
/// </summary>
public static class TrackRoutes
{
	/// <summary>A route holding the track's points, in order: gates as checkpoints, the rest as waypoints.</summary>
	/// <param name="onTrack">The official track the route sits on, if any (the route's ForMapId); null for none.</param>
	public static RouteLayer FromTrack(MapDefinition track, MapDefinition? onTrack = null)
	{
		RouteLayer layer = new RouteLayer
		{
			Name = RouteLayer.Trimmed(track.Name),
			Container = track.Frame.Container,
			ForMapId = onTrack?.Id,
			ForMapName = onTrack?.Name ?? "",
			UpdatedUtc = DateTime.UtcNow
		};
		foreach (MapPoint p in track.Points)
		{
			if (layer.Points.Count >= RouteLayer.MaxPoints) break;
			if (p.LocalKm is not { Length: 3 } at) continue;
			RouteIcon icon = RouteIcons.Find(string.Equals(p.Type, "gate", StringComparison.OrdinalIgnoreCase) ? "checkpoint" : RouteIcons.Default);
			layer.Points.Add(new RoutePoint
			{
				Id = layer.NewPointId(),
				Name = RouteLayer.Trimmed(p.Name.Length > 0 ? p.Name : p.Id),
				Icon = icon.Id,
				Colour = RouteColours.Normalise(icon.SuggestedColour) ?? RouteColours.Default,
				X = at[0],
				Y = at[1],
				Z = at[2],
				MarkedUtc = DateTime.UtcNow
			});
		}
		return layer;
	}

	/// <summary>
	/// A track made from the route's points, for Race Control. The track takes the route's id, so exporting the same
	/// route again replaces the earlier track rather than adding a second one.
	/// </summary>
	/// <param name="location">Where it is, e.g. "Persistent Universe" or the system's name.</param>
	/// <param name="onABody">True for a planet or moon (a body track), false for a station or open space.</param>
	public static MapDefinition ToTrack(RouteLayer route, string location, bool onABody, int containerId)
	{
		List<MapEditing.Place> places = route.Points
			.Select(p => new MapEditing.Place(p.Name.Length > 0 ? p.Name : p.Id, new[] { p.X, p.Y, p.Z }))
			.ToList();
		MapDefinition track = MapEditing.FromPlaces(route.Name.Length > 0 ? route.Name : "My route", location, onABody ? MapKind.Body : MapKind.Station, route.Container, containerId, places);
		return track with { Id = route.Id };
	}

	/// <summary>Why a route can't become a track yet, or null when it can.</summary>
	public static string? CantBeATrack(RouteLayer route) =>
		route.Container.Length == 0 ? "it isn't on a body or station yet - add a point first"
		: route.Points.Count < 2 ? "a track needs at least two points"
		: null;
}
