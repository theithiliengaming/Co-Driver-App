using System.Globalization;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Core.Events;

/// <summary>
/// Makes an event's course (start, locked checkpoints, finish, from a coordinator's route) into a track the Core can time:
/// each checkpoint and the finish become gates facing along the course, so a driver crosses them going the right way.
/// The start is a marked place, not a gate - the clock starts at the start signal.
/// </summary>
public static class EventCourseMap
{
	/// <summary>The map.json of the course's track, checked by the map reader; or the problem.</summary>
	public static (byte[]? Json, string? Problem) Build(EventCourse course, Guid id, string name)
	{
		var problem = course.Problem();
		if (problem != null) return (null, problem);
		var pts = course.Points;
		using var stream = new MemoryStream();
		using (var w = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
		{
			w.WriteStartObject();
			w.WriteNumber("formatVersion", 1);
			w.WriteString("kind", "body");
			w.WriteString("id", id.ToString("D"));
			w.WriteString("name", name);
			w.WriteString("location", course.Location);
			w.WriteStartObject("frame");
			w.WriteString("container", course.Container);
			w.WriteNumber("containerId", course.ContainerId);
			w.WriteEndObject();
			w.WriteStartObject("centre");
			w.WriteStartArray("localKm");
			w.WriteNumberValue(0); w.WriteNumberValue(0); w.WriteNumberValue(0);
			w.WriteEndArray();
			w.WriteEndObject();
			w.WriteStartObject("range");
			w.WriteNumber("sphereRadiusKm", course.RangeKm is > 0 and < 100000 ? course.RangeKm : 320);
			w.WriteEndObject();
			w.WriteStartArray("models");
			w.WriteEndArray();
			w.WriteStartArray("points");
			int checkpoint = 0, pass = 0;
			for (int i = 0; i < pts.Count; i++)
			{
				var p = pts[i];
				var role = CoursePointRoles.Normalise(p.Role);
				bool gate = role is CoursePointRoles.Checkpoint or CoursePointRoles.Finish;
				string pointId = role switch
				{
					CoursePointRoles.Start => "start",
					CoursePointRoles.Finish => "finish",
					CoursePointRoles.Checkpoint => "cp-" + (++checkpoint).ToString(CultureInfo.InvariantCulture),
					_ => "pass-" + (++pass).ToString(CultureInfo.InvariantCulture)
				};
				string label = string.IsNullOrWhiteSpace(p.Name) ? pointId : p.Name.Trim();
				label = role switch
				{
					CoursePointRoles.Start => "START · " + label,
					CoursePointRoles.Finish => "FINISH · " + label,
					CoursePointRoles.Checkpoint => $"CP{checkpoint} · {label}",
					_ => label
				};
				w.WriteStartObject();
				w.WriteString("id", pointId);
				w.WriteString("name", label.Length > 80 ? label[..80] : label);
				w.WriteString("type", gate ? "gate" : "anchor");
				w.WriteString("mode", "distance");
				w.WriteString("show", "always");
				w.WriteStartArray("localKm");
				w.WriteNumberValue(p.X); w.WriteNumberValue(p.Y); w.WriteNumberValue(p.Z);
				w.WriteEndArray();
				if (gate)
				{
					w.WriteStartObject("gate");
					w.WriteNumber("widthM", Math.Round(course.GateWidthM, 1));
					w.WriteNumber("heightM", Math.Round(course.GateHeightM, 1));
					w.WriteNumber("headingDeg", Math.Round(HeadingAt(pts, i), 2));
					w.WriteEndObject();
				}
				w.WriteEndObject();
			}
			w.WriteEndArray();
			w.WriteEndObject();
		}
		var json = stream.ToArray();
		if (!MapFile.TryParse(json, "", out var map, out var why) || map == null) return (null, "the course could not be made into a track: " + why);
		if (map.Points.Select(GateGeometry.From).OfType<GateGeometry>().Count() != pts.Count(x => CoursePointRoles.Normalise(x.Role) is CoursePointRoles.Checkpoint or CoursePointRoles.Finish))
			return (null, "a checkpoint could not be made into a gate (is it at the pole?)");
		return (json, null);
	}

	/// <summary>
	/// The gate heading at point i (degrees, as <see cref="GateGeometry"/> reads it): along the course, from the point before
	/// to the point after, so a driver taking the course crosses it from the back to the front.
	/// </summary>
	public static double HeadingAt(IReadOnlyList<CoursePoint> pts, int i)
	{
		var from = pts[Math.Max(0, i - 1)];
		var to = pts[Math.Min(pts.Count - 1, i + 1)];
		if (ReferenceEquals(from, to)) return 0;
		var here = pts[i];
		double len = Math.Sqrt(here.X * here.X + here.Y * here.Y + here.Z * here.Z);
		if (len <= 0) return 0;
		double ux = here.X / len, uy = here.Y / len, uz = here.Z / len;
		// The same east/north basis as GateGeometry: v (across) and v2 = up × v.
		double vx = -uy, vy = ux, vz = 0;
		double vl = Math.Sqrt(vx * vx + vy * vy);
		if (vl < 1e-9) return 0;
		vx /= vl; vy /= vl;
		double v2x = uy * vz - uz * vy, v2y = uz * vx - ux * vz, v2z = ux * vy - uy * vx;
		double dx = to.X - from.X, dy = to.Y - from.Y, dz = to.Z - from.Z;
		double alongV = dx * vx + dy * vy + dz * vz;
		double alongV2 = dx * v2x + dy * v2y + dz * v2z;
		double deg = Math.Atan2(alongV, alongV2) * 180.0 / Math.PI;
		return deg < 0 ? deg + 360 : deg;
	}
}
