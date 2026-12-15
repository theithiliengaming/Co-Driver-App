using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>
/// Turns one of the coordinator's routes (My Routes) into an event course. By default the first point is the start, the last
/// the finish, and every waypoint between is a locked checkpoint; obstacles are guide points. The coordinator can change any
/// point's role. The moon or planet (frame and place) comes from the track the route was made on.
/// </summary>
public static class EventCourseFromRoute
{
	/// <summary>The roles a route's points get unless the coordinator changes them.</summary>
	public static List<string> DefaultRoles(RouteLayer route)
	{
		var roles = new List<string>();
		for (int i = 0; i < route.Points.Count; i++)
		{
			var p = route.Points[i];
			roles.Add(i == 0 ? CoursePointRoles.Start
				: i == route.Points.Count - 1 ? CoursePointRoles.Finish
				: MarkerBrightness.IsObstacle(p.Icon) ? CoursePointRoles.Pass
				: CoursePointRoles.Checkpoint);
		}
		return roles;
	}

	/// <summary>The track (body) the route was made on, if this Co-Driver has it.</summary>
	public static MapDefinition? TrackFor(RouteLayer route, IEnumerable<MapDefinition> tracks)
	{
		var list = tracks.ToList();
		return list.FirstOrDefault(t => route.ForMapId is { } id && t.Id == id)
			?? list.FirstOrDefault(t => t.Kind == MapKind.Body && string.Equals(t.Frame.Container, route.Container, StringComparison.OrdinalIgnoreCase));
	}

	/// <summary>The course, or why there is none.</summary>
	public static (EventCourse? Course, string? Problem) Build(RouteLayer route, IReadOnlyList<string> roles, MapDefinition? track, double gateWidthM, double gateHeightM)
	{
		if (route.Points.Count < 2) return (null, "the route needs at least two points: a start and a finish");
		if (track == null) return (null, $"Co-Driver doesn't have the track \"{route.ForMapName}\" this route was made on - pick it on SETUP once so it downloads");
		if (track.Kind != MapKind.Body) return (null, "an event course is on a moon or planet");
		var course = new EventCourse
		{
			Container = track.Frame.Container,
			ContainerId = track.Frame.ContainerId,
			Location = track.Location,
			RangeKm = track.RangeKm,
			GateWidthM = gateWidthM,
			GateHeightM = gateHeightM,
			RouteName = route.Name
		};
		for (int i = 0; i < route.Points.Count; i++)
		{
			var p = route.Points[i];
			course.Points.Add(new CoursePoint
			{
				Name = p.Name,
				Role = CoursePointRoles.Normalise(i < roles.Count ? roles[i] : CoursePointRoles.Pass),
				X = p.X,
				Y = p.Y,
				Z = p.Z
			});
		}
		return course.Problem() is { } problem ? (null, problem) : (course, null);
	}

	/// <summary>A short line about a course, e.g. "Start · 3 checkpoints · Finish · 150 m gates".</summary>
	public static string Describe(EventCourse? course)
	{
		if (course == null) return "no course yet";
		int cps = course.Checkpoints;
		string start = course.Points.Any(p => p.Role == CoursePointRoles.Start) ? "Start · " : "";
		return $"{start}{cps} checkpoint{(cps == 1 ? "" : "s")} · Finish · {course.GateWidthM:0} m gates" + (course.RouteName.Length > 0 ? $" · from \"{course.RouteName}\"" : "");
	}
}
