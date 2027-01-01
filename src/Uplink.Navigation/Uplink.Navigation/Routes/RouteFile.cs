using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Uplink.Navigation;

/// <summary>
/// Reads and writes a route layer. The file is shaped like a track's map.json (frame, points with
/// localKm), with kind "route-layer", the track it is for, and an icon, color and on/off switch per
/// point. Points are kept in the order they are listed.
/// </summary>
/// <example>
/// {
///   "formatVersion": 1,
///   "kind": "route-layer",
///   "id": "8a4c…",
///   "name": "My Daymar line",
///   "forMap": { "id": "63e9c66c-81e9-47fd-9b51-a89e0d4e7d00", "name": "Daymar" },
///   "frame": { "container": "OOC_Stanton_2b_Daymar" },
///   "show": true,
///   "points": [
///     { "id": "p1", "name": "Rock garden", "icon": "rocks", "color": "#FFB020", "show": true,
///       "note": "stay left", "localKm": [ 201.1, -105.0, 189.9 ] }
///   ]
/// }
/// </example>
public static class RouteFile
{
	public const int FormatVersion = 1;

	public const string Kind = "route-layer";

	public const string Extension = ".route.json";

	public const int MaxBytes = 1024 * 1024;

	public static byte[] Write(RouteLayer layer)
	{
		using var buffer = new MemoryStream();
		using (var w = new Utf8JsonWriter(buffer, new JsonWriterOptions { Indented = true }))
		{
			w.WriteStartObject();
			w.WriteNumber("formatVersion", FormatVersion);
			w.WriteString("kind", Kind);
			w.WriteString("id", layer.Id.ToString());
			w.WriteString("name", layer.Name);
			w.WriteStartObject("forMap");
			if (layer.ForMapId is { } mapId) w.WriteString("id", mapId.ToString());
			w.WriteString("name", layer.ForMapName);
			w.WriteEndObject();
			w.WriteStartObject("frame");
			w.WriteString("container", layer.Container);
			if (layer.Place.Length > 0) w.WriteString("place", layer.Place);
			w.WriteEndObject();
			w.WriteBoolean("show", layer.Shown);
			if (!layer.LapsEnabled) w.WriteBoolean("lapsEnabled", false);
			if (!layer.ObstaclesAreWaypoints) w.WriteBoolean("obstaclesAreWaypoints", false);
			w.WriteString("updatedUtc", layer.UpdatedUtc.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture));
			w.WriteStartArray("points");
			foreach (var p in layer.Points)
			{
				w.WriteStartObject();
				w.WriteString("id", p.Id);
				w.WriteString("name", p.Name);
				w.WriteString("icon", p.Icon);
				w.WriteString("colour", p.Colour);
				w.WriteBoolean("show", p.Shown);
				if (p.Note.Length > 0) w.WriteString("note", p.Note);
				if (p.TieFrom.Length > 0) w.WriteString("tieFrom", p.TieFrom);
				if (p.TieTo.Length > 0) w.WriteString("tieTo", p.TieTo);
				if (p.AttachedTo.Length > 0) w.WriteString("attachedTo", p.AttachedTo);
				if (p.Group.Length > 0) w.WriteString("group", p.Group);
				if (p.Locked) w.WriteBoolean("locked", true);
				if (p.HeightGuessed) w.WriteBoolean("heightGuessed", true);
				if (p.Unmarked) w.WriteBoolean("unmarked", true);
				w.WriteStartArray("localKm");
				w.WriteNumberValue(p.X);
				w.WriteNumberValue(p.Y);
				w.WriteNumberValue(p.Z);
				w.WriteEndArray();
				if (p.MarkedUtc != default) w.WriteString("markedUtc", p.MarkedUtc.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture));
				if (p.Gate is { } g)
				{
					w.WriteStartObject("gate");
					w.WriteString("kind", g.Kind);
					w.WriteString("shape", g.Shape);
					w.WriteNumber("widthM", g.WidthM);
					w.WriteNumber("heightM", g.HeightM);
					w.WriteNumber("radiusM", g.RadiusM);
					if (g.HeadingDeg is double h) w.WriteNumber("headingDeg", h);
					w.WriteEndObject();
				}
				w.WriteEndObject();
			}
			w.WriteEndArray();
			if (layer.Areas.Count > 0)
			{
				// v2.1: marked areas. Older versions ignore them.
				w.WriteStartArray("areas");
				foreach (var a in layer.Areas)
				{
					w.WriteStartObject();
					w.WriteString("id", a.Id);
					w.WriteString("name", a.Name);
					w.WriteString("kind", a.Kind);
					w.WriteString("colour", a.Colour);
					if (a.Note.Length > 0) w.WriteString("note", a.Note);
					w.WriteStartArray("outlineKm");
					foreach (var c in a.Outline)
					{
						w.WriteStartArray();
						w.WriteNumberValue(c.X);
						w.WriteNumberValue(c.Y);
						w.WriteNumberValue(c.Z);
						w.WriteEndArray();
					}
					w.WriteEndArray();
					w.WriteEndObject();
				}
				w.WriteEndArray();
			}
			w.WriteEndObject();
		}
		return buffer.ToArray();
	}

	public static bool TryRead(ReadOnlySpan<byte> json, out RouteLayer? layer, out string? problem)
	{
		layer = null;
		if (json.Length == 0) return Fail("the file is empty", out problem);
		if (json.Length > MaxBytes) return Fail("a route file is at most 1 MB", out problem);
		JsonDocument doc;
		try
		{
			doc = JsonDocument.Parse(json.ToArray(), new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
		}
		catch (JsonException ex)
		{
			return Fail("not readable JSON: " + ex.Message, out problem);
		}
		using (doc)
		{
			var root = doc.RootElement;
			if (root.ValueKind != JsonValueKind.Object) return Fail("not a route file", out problem);
			if (Str(root, "kind") != Kind)
				return Fail(Str(root, "kind") is { Length: > 0 } k && k is "body" or "station"
					? "that is a track's map.json, not a route layer - import tracks on the Maps page"
					: "not a route file (kind should be \"route-layer\")", out problem);
			if (!root.TryGetProperty("formatVersion", out var v) || !v.TryGetInt32(out var version) || version != FormatVersion)
				return Fail("a route file of a format this Co-Driver does not know", out problem);
			if (!Guid.TryParse(Str(root, "id"), out var id) || id == Guid.Empty) return Fail("the route has no id", out problem);
			var name = RouteLayer.Trimmed(Str(root, "name") ?? "");
			if (name.Length == 0) return Fail("the route has no name", out problem);

			var result = new RouteLayer { Id = id, Name = name, Shown = Bool(root, "show") ?? true, ObstaclesAreWaypoints = Bool(root, "obstaclesAreWaypoints") ?? true, LapsEnabled = Bool(root, "lapsEnabled") ?? true };
			if (root.TryGetProperty("forMap", out var forMap) && forMap.ValueKind == JsonValueKind.Object)
			{
				if (Guid.TryParse(Str(forMap, "id"), out var mapId)) result.ForMapId = mapId;
				result.ForMapName = RouteLayer.Trimmed(Str(forMap, "name") ?? "");
			}
			if (root.TryGetProperty("frame", out var frame) && frame.ValueKind == JsonValueKind.Object)
			{
				result.Container = (Str(frame, "container") ?? "").Trim();
				result.Place = (Str(frame, "place") ?? "").Trim();
			}
			if (DateTime.TryParse(Str(root, "updatedUtc"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var updated))
				result.UpdatedUtc = updated;

			if (root.TryGetProperty("points", out var points))
			{
				if (points.ValueKind != JsonValueKind.Array) return Fail("points should be a list", out problem);
				var seen = new HashSet<string>(StringComparer.Ordinal);
				var n = 0;
				foreach (var e in points.EnumerateArray())
				{
					n++;
					if (n > RouteLayer.MaxPoints) return Fail($"a route holds at most {RouteLayer.MaxPoints} points", out problem);
					if (e.ValueKind != JsonValueKind.Object) return Fail($"point {n} is not an object", out problem);
					var pid = (Str(e, "id") ?? "").Trim();
					if (pid.Length == 0) pid = result.NewPointId();
					if (pid.Length > 40 || !seen.Add(pid)) return Fail($"point {n}'s id '{pid}' is too long or used twice", out problem);
					if (!e.TryGetProperty("localKm", out var at) || at.ValueKind != JsonValueKind.Array || at.GetArrayLength() != 3)
						return Fail($"point {n} needs localKm: three numbers in km", out problem);
					var xyz = new double[3];
					var i = 0;
					foreach (var c in at.EnumerateArray())
					{
						if (c.ValueKind != JsonValueKind.Number || !c.TryGetDouble(out xyz[i]) || !double.IsFinite(xyz[i]))
							return Fail($"point {n}'s localKm is not three numbers", out problem);
						i++;
					}
					var icon = Str(e, "icon");
					var point = new RoutePoint
					{
						Id = pid,
						Name = RouteLayer.Trimmed(Str(e, "name") ?? ""),
						Note = (Str(e, "note") ?? "").Trim(),
						Icon = RouteIcons.IsKnown(icon) ? RouteIcons.Find(icon).Id : RouteIcons.Default,
						Colour = RouteColours.Normalise(Str(e, "colour") ?? Str(e, "color")) ?? RouteColours.Default,
						Shown = Bool(e, "show") ?? true,
						TieFrom = Tie(Str(e, "tieFrom")),
						TieTo = Tie(Str(e, "tieTo")),
						AttachedTo = Tie(Str(e, "attachedTo")),
						Group = Tie(Str(e, "group")),
						Locked = Bool(e, "locked") ?? false,
						X = xyz[0], Y = xyz[1], Z = xyz[2],
						HeightGuessed = Bool(e, "heightGuessed") ?? false,
						Unmarked = Bool(e, "unmarked") ?? false,
					};
					if (point.Note.Length > 500) point.Note = point.Note[..500];
					if (e.TryGetProperty("gate", out var ge) && ge.ValueKind == JsonValueKind.Object)
					{
						static double Num(JsonElement o, string k, double d, double lo, double hi) => o.TryGetProperty(k, out var v) && v.TryGetDouble(out double x) && double.IsFinite(x) ? Math.Clamp(x, lo, hi) : d;
						point.Gate = new RouteGate
						{
							Kind = Str(ge, "kind") == RouteGate.Start ? RouteGate.Start : RouteGate.Checkpoint,
							Shape = Str(ge, "shape") == RouteGate.Ring ? RouteGate.Ring : RouteGate.Line,
							WidthM = Num(ge, "widthM", 40, 2, 2000),
							HeightM = Num(ge, "heightM", 20, 2, 2000),
							RadiusM = Num(ge, "radiusM", 25, 2, 2000),
							HeadingDeg = ge.TryGetProperty("headingDeg", out var hd) && hd.TryGetDouble(out double hv) && double.IsFinite(hv) ? ((hv % 360) + 360) % 360 : null
						};
					}
					if (DateTime.TryParse(Str(e, "markedUtc"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var marked))
						point.MarkedUtc = marked;
					result.Points.Add(point);
				}
			}
			if (root.TryGetProperty("areas", out var areas) && areas.ValueKind == JsonValueKind.Array)
			{
				foreach (var e in areas.EnumerateArray())
				{
					if (result.Areas.Count >= RouteLayer.MaxAreas) break;
					if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty("outlineKm", out var outline) || outline.ValueKind != JsonValueKind.Array) continue;
					var corners = new List<Uplink.Contracts.Vec3>();
					foreach (var c in outline.EnumerateArray())
					{
						if (c.ValueKind != JsonValueKind.Array || c.GetArrayLength() != 3) continue;
						var xyzArea = c.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number && x.TryGetDouble(out var d) && double.IsFinite(d) ? d : double.NaN).ToArray();
						if (xyzArea.Any(double.IsNaN)) continue;
						corners.Add(new Uplink.Contracts.Vec3(xyzArea[0], xyzArea[1], xyzArea[2]));
						if (corners.Count >= 360) break;
					}
					if (corners.Count < 2) continue;
					var aid = Tie(Str(e, "id"));
					result.Areas.Add(new RouteArea
					{
						Id = aid.Length > 0 && result.Areas.All(x => x.Id != aid) ? aid : result.NewAreaId(),
						Name = RouteLayer.Trimmed(Str(e, "name") ?? ""),
						Kind = (Str(e, "kind") ?? "outline").Trim(),
						Colour = RouteColours.Normalise(Str(e, "colour")) ?? "#FF5F6D",
						Note = (Str(e, "note") ?? "").Trim(),
						Outline = corners
					});
				}
			}
			if (result.Points.Count > 0 && result.Container.Length == 0)
				return Fail("the route's frame.container is missing - its points cannot be placed", out problem);
			layer = result;
			problem = null;
			return true;
		}
	}

	private static string Tie(string? id)
	{
		var t = (id ?? "").Trim();
		return t.Length <= 40 ? t : "";
	}

	/// <summary>A file name for exporting: the route's name made safe, plus .route.json.</summary>
	public static string FileNameFor(RouteLayer layer)
	{
		var sb = new StringBuilder();
		foreach (var c in layer.Name)
		{
			if (char.IsAsciiLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
			else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
		}
		var slug = sb.ToString().Trim('-');
		if (slug.Length == 0) slug = "route";
		if (slug.Length > 60) slug = slug[..60].Trim('-');
		return slug + Extension;
	}

	private static string? Str(JsonElement e, string name) =>
		e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

	private static bool? Bool(JsonElement e, string name) =>
		e.TryGetProperty(name, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False ? v.GetBoolean() : null;

	private static bool Fail(string why, out string? problem)
	{
		problem = why;
		return false;
	}
}
