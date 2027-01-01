using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Navigation.Flight;

/// <summary>
/// A flight course as a route or a track (v1.5.4). A route keeps the order the gates are flown in, so a figure 8 shows its
/// crossover twice; a track keeps each gate once, as a real gate with its size and heading, so Race ▸ Practice can use one
/// as its finish and Race Control can make it official.
/// </summary>
public static class FlightCourseConvert
{
	/// <summary>Why the course can't become a route or a track, or null when it can.</summary>
	public static string? CantConvert(FlightCourse course) =>
		!course.IsLocal ? "it's a course in space - routes and tracks are on a moon or planet"
		: string.IsNullOrWhiteSpace(course.Container) ? "it isn't on a moon or planet yet - add a gate first"
		: course.Gates.Count == 0 ? "it has no gates"
		: course.Steps.Count(s => course.Gate(s) != null) < 2 ? "it needs at least a start and a finish"
		: null;

	/// <summary>The course as a route: one point per step in flying order (laps once), start and finish marked.</summary>
	public static RouteLayer ToRoute(FlightCourse course, string bodyName)
	{
		RouteLayer layer = new RouteLayer
		{
			Name = RouteLayer.Trimmed(course.Name.Length > 0 ? course.Name : "Flight course"),
			Container = course.Container,
			Place = course.Place,
			ForMapName = course.Place.Length > 0 ? "" : bodyName,
			UpdatedUtc = DateTime.UtcNow
		};
		List<FlightGate> steps = course.Steps.Select(course.Gate).OfType<FlightGate>().ToList();
		for (int i = 0; i < steps.Count && layer.Points.Count < RouteLayer.MaxPoints; i++)
		{
			FlightGate g = steps[i];
			string iconId = i == 0 ? "start" : i == steps.Count - 1 ? "finish" : "checkpoint";
			RouteIcon icon = RouteIcons.Find(iconId);
			layer.Points.Add(new RoutePoint
			{
				Id = layer.NewPointId(),
				Name = RouteLayer.Trimmed(g.Name.Length > 0 ? g.Name : g.Id),
				Icon = icon.Id,
				Colour = RouteColours.Normalise(icon.SuggestedColour) ?? RouteColours.Default,
				Note = GateNote(g),
				X = g.X,
				Y = g.Y,
				Z = g.Z,
				MarkedUtc = DateTime.UtcNow
			});
		}
		return layer;
	}

	/// <summary>
	/// The course as a track on its moon or planet: each gate once, in the order first flown, as a gate point (a plane keeps
	/// its width, height and heading; a sphere becomes a gate as wide and tall as the sphere). The track's id comes from the
	/// course's name, so saving the same course again replaces its track.
	/// </summary>
	public static MapDefinition ToTrack(FlightCourse course, string location, int containerId)
	{
		List<FlightGate> gates = course.Steps.Select(course.Gate).OfType<FlightGate>().DistinctBy(g => g.Id).ToList();
		List<MapEditing.Place> places = gates.Select(g => new MapEditing.Place(g.Name.Length > 0 ? g.Name : g.Id, new[] { g.X, g.Y, g.Z })).ToList();
		MapDefinition track = MapEditing.FromPlaces(course.Name.Length > 0 ? course.Name : "Flight course", location, MapKind.Body, course.Container, containerId, places);
		MapPoint[] points = track.Points.Select((p, i) =>
		{
			FlightGate g = gates[i];
			MapGate gate = g.Shape == GateShapes.Plane
				? new MapGate(g.WidthM, g.HeightM, g.HeadingDeg)
				: new MapGate(g.RadiusM * 2.0, g.RadiusM * 2.0, 0.0);
			return new MapPoint(p.Id, p.Name, "gate", p.Mode, p.Show, p.LocalKm, gate);
		}).ToArray();
		return track with { Id = TrackId(course.Name), Points = points };
	}

	/// <summary>A stable id for a course's track, from its name.</summary>
	public static Guid TrackId(string courseName)
	{
		byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes("flight-course:" + courseName.Trim().ToLowerInvariant()));
		return new Guid(hash);
	}

	private static string GateNote(FlightGate g) =>
		g.Shape == GateShapes.Plane ? $"Flight gate: plane {g.WidthM:0} x {g.HeightM:0} m, facing {g.HeadingDeg:0}°" : $"Flight gate: sphere, {g.RadiusM:0} m radius";
}
