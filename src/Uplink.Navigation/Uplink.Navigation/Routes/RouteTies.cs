using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>
/// Obstacles that are not waypoints (<see cref="RouteLayer.ObstaclesAreWaypoints"/> off): each is tied to a
/// waypoint, or a series of waypoints, and drawn exactly as bright as the brightest of them.
/// </summary>
public static class RouteTies
{
	/// <summary>Whether a point is one you drive to in order (it can be the next point). A point attached to another mark never is.</summary>
	public static bool IsWaypoint(RouteLayer layer, RoutePoint point) =>
		!layer.IsAttached(point) && (layer.ObstaclesAreWaypoints || !MarkerBrightness.IsObstacle(point.Icon));

	/// <summary>The shown waypoints of the layer, in route order.</summary>
	public static List<RoutePoint> Waypoints(RouteLayer layer) => layer.Points.Where(p => p.Shown && IsWaypoint(layer, p)).ToList();

	/// <summary>
	/// The shown waypoints <paramref name="obstacle"/> shows with: its chosen one or series (TieFrom..TieTo, in route
	/// order); with none chosen, the next waypoint after it in the list, or the last one before it at the end.
	/// </summary>
	public static List<RoutePoint> ShowsWith(RouteLayer layer, RoutePoint obstacle)
	{
		var waypoints = Waypoints(layer);
		if (waypoints.Count == 0) return waypoints;
		// Attached to a mark: shows with that mark (while it is a shown waypoint).
		if (layer.IsAttached(obstacle) && waypoints.FirstOrDefault(w => w.Id == obstacle.AttachedTo) is { } mark)
			return new List<RoutePoint> { mark };
		int from = waypoints.FindIndex(p => p.Id == obstacle.TieFrom);
		if (from >= 0)
		{
			int to = waypoints.FindIndex(p => p.Id == obstacle.TieTo);
			if (to < 0) to = from;
			if (to < from) (from, to) = (to, from);
			return waypoints.GetRange(from, to - from + 1);
		}
		return new List<RoutePoint> { Auto(layer, obstacle, waypoints) };
	}

	/// <summary>
	/// The obstacles (non-waypoint targets) that show with the waypoint target <paramref name="waypointTargetId"/>,
	/// in route order: what the route bar's Notes panel lists while that waypoint is next.
	/// </summary>
	public static List<RouteTarget> ObstaclesFor(IEnumerable<RouteTarget> targets, string? waypointTargetId)
	{
		if (string.IsNullOrEmpty(waypointTargetId)) return new List<RouteTarget>();
		return targets.Where(t => !t.Waypoint && t.ShowsWith.Contains(waypointTargetId)).OrderBy(t => t.Order).ToList();
	}

	/// <summary>The waypoint an obstacle shows with when none is chosen (null when the route has no waypoints).</summary>
	public static RoutePoint? AutoFor(RouteLayer layer, RoutePoint obstacle)
	{
		var waypoints = Waypoints(layer);
		return waypoints.Count == 0 ? null : Auto(layer, obstacle, waypoints);
	}

	private static RoutePoint Auto(RouteLayer layer, RoutePoint obstacle, List<RoutePoint> waypoints)
	{
		int at = layer.IndexOf(obstacle.Id);
		foreach (var w in waypoints)
			if (layer.IndexOf(w.Id) > at) return w;
		return waypoints[^1];
	}
}
