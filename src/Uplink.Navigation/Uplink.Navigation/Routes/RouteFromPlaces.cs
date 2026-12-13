using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>A saved place as a candidate route point: where it falls on the track's moon, or why it cannot be used.</summary>
public sealed record PlaceOnTrack(NavPoint Place, Vec3? LocalKm, string? Problem)
{
	public bool Usable => LocalKm.HasValue;
}

/// <summary>
/// Turns saved places (marked in Uplink or PathFinder) into route points on a track. Each place is put
/// in the track's frame: local places on the same moon as they are, lat/long places through the body's
/// radius, and global places pinned to the body where it was when they were saved. Places elsewhere are
/// reported, not dropped silently.
/// </summary>
public static class RouteFromPlaces
{
	/// <summary>Where each place falls on the track's container, in the order given.</summary>
	public static IReadOnlyList<PlaceOnTrack> Place(IEnumerable<NavPoint> places, string container, IReadOnlyDictionary<string, ContainerFrame> frames)
	{
		frames.TryGetValue(container, out var body);
		var list = new List<PlaceOnTrack>();
		foreach (var p in places)
		{
			list.Add(p.Frame switch
			{
				NavFrame.Local when p.Container == container => new PlaceOnTrack(p, new Vec3(p.X, p.Y, p.Z), null),
				NavFrame.LatLon when p.Container == container && body != null && body.RadiusKm > 0 =>
					new PlaceOnTrack(p, Geodetic.ToLocal(new Geographic(p.Latitude, p.Longitude, p.Height), body.RadiusKm), null),
				NavFrame.LatLon when p.Container == container => new PlaceOnTrack(p, null, "the moon's size is not known, so lat/long cannot be placed"),
				NavFrame.Global => FromGlobal(p, container, frames),
				_ => new PlaceOnTrack(p, null, "on " + (string.IsNullOrEmpty(p.Container) ? "another body" : p.Container)),
			});
		}
		return list;
	}

	/// <summary>
	/// Adds the usable places to <paramref name="layer"/> (at the end, in the order given) as route points,
	/// with an icon from their kind and their note. Returns how many were added.
	/// </summary>
	public static int AddTo(RouteLayer layer, IEnumerable<PlaceOnTrack> chosen, string container)
	{
		var added = 0;
		foreach (var c in chosen)
		{
			if (c.LocalKm is not { } at || layer.Points.Count >= RouteLayer.MaxPoints)
			{
				continue;
			}
			if (layer.Container.Length == 0)
			{
				layer.Container = container;
			}
			else if (layer.Container != container)
			{
				continue;
			}
			var kindIcon = c.Place.Kind == NavPointKind.Caution ? "hazard" : RouteIcons.Default;
			var icon = RouteIcons.Find(kindIcon);
			layer.Points.Add(new RoutePoint
			{
				Id = layer.NewPointId(),
				Name = RouteLayer.Trimmed(c.Place.Name),
				Note = (c.Place.Comment ?? "").Trim(),
				Icon = icon.Id,
				Colour = RouteColours.Normalise(icon.SuggestedColour) ?? RouteColours.Default,
				X = at.X,
				Y = at.Y,
				Z = at.Z,
				MarkedUtc = c.Place.SavedUtc,
			});
			added++;
		}
		if (added > 0)
		{
			layer.UpdatedUtc = DateTime.UtcNow;
		}
		return added;
	}

	private static PlaceOnTrack FromGlobal(NavPoint p, string container, IReadOnlyDictionary<string, ContainerFrame> frames)
	{
		var global = new Vec3(p.X, p.Y, p.Z);
		var body = LocalFix.NearestBody(global, frames);
		if (body == null)
		{
			return new PlaceOnTrack(p, null, "in open space");
		}
		if (body.Classification != container)
		{
			return new PlaceOnTrack(p, null, "near " + body.Classification);
		}
		return new PlaceOnTrack(p, body.GlobalToLocal(global, p.SavedUtc), null);
	}
}
