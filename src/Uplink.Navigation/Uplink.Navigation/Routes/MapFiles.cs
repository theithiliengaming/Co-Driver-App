using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>A point read from a GPX or KML file: its name, note, and latitude / longitude / height on the body.</summary>
public sealed record MapFilePoint(string Name, string Note, Geographic At);

/// <summary>
/// v2.1 map tools: GPX and KML, the files Google Earth, Gaia GPS, onX, CalTopo and QGIS read and write. Places are
/// written as latitude, longitude and height on the moon or planet (the body's name goes in the file's description), so
/// they line up again when read back into Uplink on the same body. Other programs place them on their own globe.
/// </summary>
public static class MapFiles
{
	private static readonly XNamespace Gpx = "http://www.topografix.com/GPX/1/1";
	private static readonly XNamespace Kml = "http://www.opengis.net/kml/2.2";
	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	/// <summary>A route as GPX 1.1: one &lt;rte&gt; with a &lt;rtept&gt; per point (name, note, height).</summary>
	public static string ToGpx(string routeName, string body, double radiusKm, IReadOnlyList<(string Name, string Note, Vec3 At)> points)
	{
		var rte = new XElement(Gpx + "rte", new XElement(Gpx + "name", routeName));
		foreach (var (name, note, at) in points)
		{
			Geographic g = Geodetic.ToGeographic(at, radiusKm);
			var pt = new XElement(Gpx + "rtept", new XAttribute("lat", g.LatitudeDegrees.ToString("0.0000000", Inv)), new XAttribute("lon", g.LongitudeDegrees.ToString("0.0000000", Inv)),
				new XElement(Gpx + "ele", g.HeightMetres.ToString("0.0", Inv)), new XElement(Gpx + "name", name));
			if (note.Length > 0) pt.Add(new XElement(Gpx + "desc", note));
			rte.Add(pt);
		}
		var doc = new XDocument(new XDeclaration("1.0", "utf-8", null),
			new XElement(Gpx + "gpx", new XAttribute("version", "1.1"), new XAttribute("creator", "Interstellar Uplink"),
				new XElement(Gpx + "metadata", new XElement(Gpx + "name", routeName), new XElement(Gpx + "desc", Describe(body, radiusKm))), rte));
		return doc.Declaration + Environment.NewLine + doc.Root;
	}

	/// <summary>A route as KML 2.2: a line for the route and a pin for each point, in a folder named after it.</summary>
	public static string ToKml(string routeName, string body, double radiusKm, IReadOnlyList<(string Name, string Note, Vec3 At)> points)
	{
		var coords = new List<string>();
		var folder = new XElement(Kml + "Folder", new XElement(Kml + "name", routeName), new XElement(Kml + "description", Describe(body, radiusKm)));
		foreach (var (name, note, at) in points)
		{
			Geographic g = Geodetic.ToGeographic(at, radiusKm);
			string c = $"{g.LongitudeDegrees.ToString("0.0000000", Inv)},{g.LatitudeDegrees.ToString("0.0000000", Inv)},{g.HeightMetres.ToString("0.0", Inv)}";
			coords.Add(c);
			folder.Add(new XElement(Kml + "Placemark", new XElement(Kml + "name", name), new XElement(Kml + "description", note),
				new XElement(Kml + "Point", new XElement(Kml + "altitudeMode", "absolute"), new XElement(Kml + "coordinates", c))));
		}
		folder.AddFirst(new XElement(Kml + "Placemark", new XElement(Kml + "name", routeName),
			new XElement(Kml + "LineString", new XElement(Kml + "altitudeMode", "absolute"), new XElement(Kml + "coordinates", string.Join(" ", coords)))));
		folder.Elements(Kml + "description").Remove();
		folder.AddFirst(new XElement(Kml + "description", Describe(body, radiusKm)));
		folder.AddFirst(new XElement(Kml + "name", routeName));
		folder.Elements(Kml + "name").Skip(1).Remove();
		var doc = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(Kml + "kml", new XElement(Kml + "Document", new XElement(Kml + "name", routeName), folder)));
		return doc.Declaration + Environment.NewLine + doc.Root;
	}

	private static string Describe(string body, double radiusKm) =>
		$"Interstellar Uplink route on {body} (radius {radiusKm.ToString("0.###", Inv)} km). Latitude, longitude and height are on that body, not on Earth.";

	/// <summary>
	/// Reads a GPX or KML file: route, track and way points (GPX), or pins and lines (KML), in file order. Null, with the
	/// problem, when it isn't either. A line's points take the line's name with a number.
	/// </summary>
	public static List<MapFilePoint>? Read(string text, out string? problem)
	{
		problem = null;
		XDocument doc;
		try { doc = XDocument.Parse(text); }
		catch (System.Xml.XmlException ex) { problem = "it isn't a GPX or KML file (" + ex.Message + ")"; return null; }
		XElement root = doc.Root!;
		var points = new List<MapFilePoint>();
		if (root.Name.LocalName == "gpx")
		{
			foreach (XElement pt in root.Descendants().Where(e => e.Name.LocalName is "wpt" or "rtept" or "trkpt"))
			{
				if (!Num(pt.Attribute("lat")?.Value, out double lat) || !Num(pt.Attribute("lon")?.Value, out double lon)) continue;
				Num(Child(pt, "ele"), out double ele);
				string name = Child(pt, "name") ?? (pt.Name.LocalName == "trkpt" ? "Track " + (points.Count + 1) : "Point " + (points.Count + 1));
				points.Add(new MapFilePoint(name, Child(pt, "desc") ?? Child(pt, "cmt") ?? "", new Geographic(lat, lon, ele)));
			}
		}
		else if (root.Name.LocalName == "kml")
		{
			foreach (XElement pm in root.Descendants().Where(e => e.Name.LocalName == "Placemark"))
			{
				string name = Child(pm, "name") ?? "Place " + (points.Count + 1), note = Child(pm, "description") ?? "";
				foreach (XElement geo in pm.Descendants().Where(e => e.Name.LocalName is "Point" or "LineString" or "LinearRing"))
				{
					string[] tuples = (geo.Elements().FirstOrDefault(e => e.Name.LocalName == "coordinates")?.Value ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < tuples.Length; i++)
					{
						string[] c = tuples[i].Split(',');
						if (c.Length < 2 || !Num(c[0], out double lon) || !Num(c[1], out double lat)) continue;
						double ele = c.Length > 2 && Num(c[2], out double e) ? e : 0;
						points.Add(new MapFilePoint(geo.Name.LocalName == "Point" ? name : $"{name} {i + 1}", geo.Name.LocalName == "Point" ? note : "", new Geographic(lat, lon, ele)));
					}
				}
			}
		}
		else { problem = "it isn't a GPX or KML file"; return null; }
		if (points.Count == 0) problem = "it has no points";
		return points;
	}

	private static string? Child(XElement e, string local) => e.Elements().FirstOrDefault(c => c.Name.LocalName == local)?.Value.Trim() is { Length: > 0 } v ? v : null;

	private static bool Num(string? s, out double v) => double.TryParse(s, NumberStyles.Float, Inv, out v) && double.IsFinite(v);
}
