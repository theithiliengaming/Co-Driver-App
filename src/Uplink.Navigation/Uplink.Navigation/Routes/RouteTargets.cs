using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>A route point turned into something navigation can aim at, with how to draw it.</summary>
public sealed record RouteTarget(NavPoint Point, string Icon, string Colour, int Order)
{
	/// <summary>False for an obstacle on a route whose obstacles are not waypoints: never the next point.</summary>
	public bool Waypoint { get; init; } = true;

	/// <summary>For a non-waypoint obstacle: the targets (Point.Id) of the waypoints it shows with.</summary>
	public IReadOnlyList<string> ShowsWith { get; init; } = Array.Empty<string>();

	/// <summary>The racer's note for this point, shown as they come up to it.</summary>
	public string Note { get; init; } = "";

	/// <summary>The point's own name, without its number.</summary>
	public string Name { get; init; } = "";
}

public static class RouteTargets
{
	public const string Prefix = "route:";

	public static bool IsFromRoute(NavPoint point) => point.Id.StartsWith(Prefix, StringComparison.Ordinal);

	/// <summary>The layer's shown points in the racer's order (hidden points keep their order number), labeled with their own names.</summary>
	public static IReadOnlyList<RouteTarget> From(RouteLayer layer)
	{
		var list = new List<RouteTarget>();
		if (!layer.Shown || layer.Container.Length == 0) return list;
		string TargetId(RoutePoint p) => $"{Prefix}{layer.Id:N}:{p.Id}";
		for (var i = 0; i < layer.Points.Count; i++)
		{
			var p = layer.Points[i];
			if (!p.Shown) continue;
			var order = i + 1;
			// Markers, the route bar and the HUD use the racer's own name for the point, not its place in the list.
			var label = p.Name.Length > 0 ? p.Name : "Point " + order.ToString(CultureInfo.InvariantCulture);
			list.Add(new RouteTarget(new NavPoint
			{
				Id = TargetId(p),
				Name = label,
				Comment = layer.Name,
				Kind = NavPointKind.Course,
				Frame = NavFrame.Local,
				Container = layer.Container,
				X = p.X,
				Y = p.Y,
				Z = p.Z,
				SavedUtc = p.MarkedUtc,
			}, p.Icon, p.Colour, order)
			{
				Note = p.Note,
				Name = p.Name,
				Waypoint = RouteTies.IsWaypoint(layer, p),
				ShowsWith = RouteTies.IsWaypoint(layer, p) ? Array.Empty<string>() : RouteTies.ShowsWith(layer, p).Select(TargetId).ToList()
			});
		}
		return list;
	}

	/// <summary>
	/// Whether a layer belongs with the track being navigated: made for it, or on the same planet or
	/// moon. A layer for somewhere else is not drawn.
	/// </summary>
	/// <summary>
	/// v2.1.4 (owner): a route belongs to the moon or planet it's on, not to a track. It shows with no track chosen, with
	/// its own track or one on the same body, and whenever you are on its body - whatever track is chosen.
	/// </summary>
	public static bool Shows(RouteLayer? layer, MapDefinition? map, string? hereContainer)
	{
		if (layer is null) return false;
		if (map is null || AppliesTo(layer, map)) return true;
		return layer.Container.Length > 0 && !string.IsNullOrEmpty(hereContainer) && string.Equals(layer.Container, hereContainer, StringComparison.OrdinalIgnoreCase);
	}

	public static bool AppliesTo(RouteLayer? layer, MapDefinition? map)
	{
		if (layer is null || map is null) return false;
		if (layer.ForMapId is { } id && id == map.Id) return true;
		return layer.Container.Length > 0 && string.Equals(layer.Container, map.Frame.Container, StringComparison.Ordinal);
	}
}

/// <summary>Where a route is, for lists: "Daymar  ·  " (or the Arena Commander map), empty before its first point.</summary>
public static class RouteBodies
{
	public static string Where(RouteLayer r)
	{
		string body = r.Place.Length > 0 ? r.Place : NavMapNotes.BodyName(r.Container);
		return body.Length > 0 ? body + "  ·  " : "";
	}
}
