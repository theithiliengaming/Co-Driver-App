using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// Reads 3D files into a <see cref="ShapeModel"/>: Rhino, meshes, CAD lines and faces, and points (see <see cref="Extensions"/>).
/// Everything Co-Driver exports can be read back.
/// </summary>
public static class ShapeReader
{
	public static readonly string[] Extensions = { ".3dm", ".obj", ".stl", ".ply", ".glb", ".gltf", ".3mf", ".off", ".dxf", ".xyz", ".pts", ".asc", ".csv", ".txt", ".las" };

	/// <summary>Bigger files are refused rather than freezing the app.</summary>
	public const long MaxBytes = 300L * 1024 * 1024;

	public static bool CanRead(string file) => Extensions.Contains(Path.GetExtension(file).ToLowerInvariant());

	/// <summary>The file's shapes, or null with why.</summary>
	public static ShapeModel? Read(string file, byte[] data, out string? problem)
	{
		problem = null;
		try
		{
			ShapeModel m = Path.GetExtension(file).ToLowerInvariant() switch
			{
				".3dm" => RhinoFile.Read(data),
				".obj" => Obj(Encoding.UTF8.GetString(data)),
				".stl" => Stl(data),
				".dxf" => Dxf(Encoding.UTF8.GetString(data)),
				".ply" => ShapeReaderMore.Ply(data),
				".glb" or ".gltf" => ShapeReaderMore.Gltf(data),
				".3mf" => ShapeReaderMore.ThreeMf(data),
				".off" => ShapeReaderMore.Off(Encoding.UTF8.GetString(data)),
				".las" => ShapeReaderMore.Las(data),
				".xyz" or ".pts" or ".asc" or ".csv" or ".txt" => Points(Encoding.UTF8.GetString(data)),
				".step" or ".stp" or ".iges" or ".igs" or ".dwg" or ".fbx" or ".skp" or ".max" or ".blend" => throw new InvalidDataException("that kind can't be read here - open it in Rhino (or the program it came from) and save it as .3dm, .obj or .dxf"),
				_ => throw new InvalidDataException("that kind of file can't be read here")
			};
			m.Clean();
			if (!m.IsEmpty) return m;
			problem = m.Notes.Count > 0 ? string.Join(" ", m.Notes) : "there is nothing in it that can be shown";
		}
		catch (Exception ex) when (ex is InvalidDataException or EndOfStreamException or FormatException or IndexOutOfRangeException or ArgumentException or OverflowException or System.Xml.XmlException or InvalidOperationException or KeyNotFoundException or System.Text.Json.JsonException)
		{
			problem = ex is InvalidDataException ? ex.Message : "the file is damaged or not the kind its name says";
		}
		return null;
	}

	private static bool Num(string s, out double v) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);

	private static ShapeModel Obj(string text)
	{
		var m = new ShapeModel();
		m.ReadHeader(text);
		int layer = -1;
		using var reader = new StringReader(text);
		while (reader.ReadLine() is { } line)
		{
			while (line.EndsWith('\\') && reader.ReadLine() is { } more) line = line[..^1] + " " + more;
			string[] p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			if (p.Length < 2) continue;
			int At(string s)
			{
				int slash = s.IndexOf('/');
				if (!int.TryParse(slash < 0 ? s : s[..slash], NumberStyles.Integer, CultureInfo.InvariantCulture, out int i)) return -1;
				return i < 0 ? m.Vertices.Count + i : i - 1;
			}
			switch (p[0])
			{
				case "v" when p.Length >= 4 && Num(p[1], out double x) && Num(p[2], out double y) && Num(p[3], out double z):
					m.Vertices.Add(new Vec3(x, y, z));
					break;
				case "g" or "o":
					// v2.0.5: groups and objects as layers.
					m.TagTo(layer);
					layer = m.LayerIndex(string.Join(" ", p.Skip(1)));
					break;
				case "f":
					int[] f = p.Skip(1).Select(At).ToArray();
					for (int i = 2; i < f.Length; i++) m.Triangle(f[0], f[i - 1], f[i]);
					break;
				case "l":
					m.Polyline(p.Skip(1).Select(At).Where(i => i >= 0 && i < m.Vertices.Count).Select(i => m.Vertices[i]).ToList());
					break;
				case "p":
					m.Points.AddRange(p.Skip(1).Select(At).Where(i => i >= 0 && i < m.Vertices.Count).Select(i => m.Vertices[i]));
					break;
			}
		}
		if (m.IsEmpty) m.Points.AddRange(m.Vertices);
		if (m.Layers.Count > 0) m.TagTo(layer);
		return m;
	}

	private static ShapeModel Stl(byte[] d)
	{
		var m = new ShapeModel();
		var index = new Dictionary<Vec3, int>();
		int Vertex(Vec3 v)
		{
			if (!index.TryGetValue(v, out int i)) { index[v] = i = m.Vertices.Count; m.Vertices.Add(v); }
			return i;
		}
		if (d.Length >= 84 && 84L + 50L * BitConverter.ToUInt32(d, 80) == d.Length)
		{
			for (int at = 84; at < d.Length; at += 50)
			{
				Vec3 V(int k) => new(BitConverter.ToSingle(d, at + 12 + k * 12), BitConverter.ToSingle(d, at + 16 + k * 12), BitConverter.ToSingle(d, at + 20 + k * 12));
				m.Triangle(Vertex(V(0)), Vertex(V(1)), Vertex(V(2)));
			}
			return m;
		}
		var three = new List<int>();
		foreach (string line in Encoding.UTF8.GetString(d).Split('\n'))
		{
			string[] p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			if (p.Length < 4 || p[0] != "vertex" || !Num(p[1], out double x) || !Num(p[2], out double y) || !Num(p[3], out double z)) continue;
			three.Add(Vertex(new Vec3(x, y, z)));
			if (three.Count == 3) { m.Triangle(three[0], three[1], three[2]); three.Clear(); }
		}
		return m;
	}

	/// <summary>The columns a heading names (x, y, z or east, north, up / height), wherever they are; null when it isn't one.</summary>
	private static int[]? Named(string[] heading)
	{
		int Find(params string[] names) => Array.FindIndex(heading, h => names.Contains(h.Trim().TrimEnd(')').Split('(')[0].Trim().ToLowerInvariant()));
		int x = Find("x", "east", "easting", "e"), y = Find("y", "north", "northing", "n"), z = Find("z", "up", "height", "elevation", "u");
		return x >= 0 && y >= 0 && z >= 0 ? new[] { x, y, z } : null;
	}

	private static ShapeModel Points(string text)
	{
		var m = new ShapeModel();
		int[] at = { 0, 1, 2 };
		m.ReadHeader(text);
		using var reader = new StringReader(text);
		while (reader.ReadLine() is { } line)
		{
			if (line.Length == 0 || line[0] == '#') continue;
			// A spreadsheet's columns keep their place even when one is empty.
			bool sheet = line.Contains(',') || line.Contains(';') || line.Contains('\t');
			string[] p = sheet ? line.Split(line.Contains(';') ? ';' : line.Contains('\t') ? '\t' : ',').Select(s => s.Trim().Trim('"')).ToArray() : line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			if (m.Points.Count == 0 && Named(p) is { } named) { at = named; continue; }
			if (p.Length > at.Max() && Num(p[at[0]], out double x) && Num(p[at[1]], out double y) && Num(p[at[2]], out double z)) m.Points.Add(new Vec3(x, y, z));
		}
		return m;
	}

	private static ShapeModel Dxf(string text)
	{
		var m = new ShapeModel();
		m.ReadHeader(text);
		if (text.StartsWith("AutoCAD Binary DXF", StringComparison.Ordinal)) throw new InvalidDataException("binary DXF can't be read - save it as an ordinary (ASCII) DXF");
		var pairs = new List<(int Code, string Value)>();
		using (var reader = new StringReader(text))
			while (reader.ReadLine() is { } code && reader.ReadLine() is { } value)
				if (int.TryParse(code.Trim(), out int c)) pairs.Add((c, value.Trim()));
		string section = "";
		var skipped = new SortedDictionary<string, int>();
		// An old-style polyline being read: its flags and corners.
		List<(Vec3 At, int Flags, int[] Face)>? poly = null;
		int polyFlags = 0, polyM = 0, polyN = 0, layer = -1;
		for (int i = 0; i < pairs.Count; i++)
		{
			if (pairs[i] is (9, "$INSUNITS") && i + 1 < pairs.Count && m.UnitM == null)
				m.UnitM = pairs[i + 1].Value switch { "1" => 0.0254, "2" => 0.3048, "3" => 1609.344, "4" => 0.001, "5" => 0.01, "6" => 1.0, "7" => 1000.0, _ => null };
			if (pairs[i].Code != 0) continue;
			string kind = pairs[i].Value;
			int end = i + 1;
			while (end < pairs.Count && pairs[end].Code != 0) end++;
			var e = pairs.GetRange(i + 1, end - i - 1);
			i = end - 1;
			if (kind == "SECTION") { section = e.FirstOrDefault(x => x.Code == 2).Value ?? ""; if (section == "HEADER") Units(e, m); continue; }
			if (kind == "ENDSEC") section = "";
			if (section != "ENTITIES") continue;
			double D(int code, double other = 0) { foreach (var x in e) if (x.Code == code && Num(x.Value, out double v)) return v; return other; }
			bool Has(int code) => e.Any(x => x.Code == code);
			Vec3 P(int k) => new(D(10 + k), D(20 + k), D(30 + k));
			// v2.0.5: the entity's layer (a polyline's vertices go on the polyline's).
			if (kind is "LINE" or "POINT" or "3DFACE" or "LWPOLYLINE" or "SPLINE" or "POLYLINE") layer = m.LayerIndex(e.FirstOrDefault(x => x.Code == 8).Value ?? "0");
			switch (kind)
			{
				case "LINE": m.Lines.Add((P(0), P(1))); break;
				case "POINT": m.Points.Add(P(0)); break;
				case "3DFACE":
				{
					int v = m.Vertices.Count;
					for (int k = 0; k < 3; k++) m.Vertices.Add(P(k));
					m.Vertices.Add(Has(13) ? P(3) : P(2));
					m.Triangle(v, v + 1, v + 2);
					if (Vec.Distance(m.Vertices[v + 3], m.Vertices[v + 2]) > 0) m.Triangle(v, v + 2, v + 3);
					break;
				}
				case "LWPOLYLINE":
				{
					double z = D(38);
					var pts = new List<Vec3>();
					double? x = null;
					foreach (var (code, value) in e)
					{
						if (code == 10 && Num(value, out double vx)) x = vx;
						else if (code == 20 && x is double px && Num(value, out double vy)) { pts.Add(new Vec3(px, vy, z)); x = null; }
					}
					m.Polyline(pts, ((int)D(70) & 1) != 0);
					break;
				}
				case "SPLINE":
				{
					var knots = e.Where(x => x.Code == 40).Select(x => Num(x.Value, out double v) ? v : 0).ToArray();
					var xs = e.Where(x => x.Code == 10).ToList(); var ys = e.Where(x => x.Code == 20).ToList(); var zs = e.Where(x => x.Code == 30).ToList();
					var cv = new List<Vec3>();
					for (int k = 0; k < Math.Min(xs.Count, ys.Count); k++)
						if (Num(xs[k].Value, out double sx) && Num(ys[k].Value, out double sy)) cv.Add(new Vec3(sx, sy, k < zs.Count && Num(zs[k].Value, out double sz) ? sz : 0));
					m.Polyline(Curve((int)D(71, 3), knots, cv, null));
					break;
				}
				case "POLYLINE": poly = new(); polyFlags = (int)D(70); polyM = (int)D(71); polyN = (int)D(72); break;
				case "VERTEX" when poly != null: poly.Add((P(0), (int)D(70), new[] { (int)D(71), (int)D(72), (int)D(73), (int)D(74) })); break;
				case "SEQEND" when poly != null:
					if ((polyFlags & 64) != 0)
					{
						int v = m.Vertices.Count;
						var corners = poly.Where(q => (q.Flags & 64) != 0).ToList();
						m.Vertices.AddRange(corners.Select(q => q.At));
						foreach (var q in poly.Where(q => (q.Flags & 192) == 128))
						{
							int[] f = q.Face.Where(k => k != 0).Select(k => Math.Abs(k) > corners.Count ? -1 : v + Math.Abs(k) - 1).ToArray();
							for (int k = 2; k < f.Length; k++) m.Triangle(f[0], f[k - 1], f[k]);
						}
					}
					else if ((polyFlags & 16) != 0 && polyM > 1 && polyN > 1 && (long)polyM * polyN <= poly.Count)
					{
						int v = m.Vertices.Count;
						m.Vertices.AddRange(poly.Select(q => q.At));
						for (int a = 0; a + 1 < polyM; a++)
							for (int b = 0; b + 1 < polyN; b++)
							{
								int k = v + a * polyN + b;
								m.Triangle(k, k + 1, k + polyN + 1);
								m.Triangle(k, k + polyN + 1, k + polyN);
							}
					}
					else m.Polyline(poly.Where(q => (q.Flags & 16) == 0).Select(q => q.At).ToList(), (polyFlags & 1) != 0);
					poly = null;
					break;
				case "ENDSEC" or "VERTEX" or "SEQEND": break;
				default: skipped[kind] = skipped.GetValueOrDefault(kind) + 1; break;
			}
			m.TagTo(layer);
		}
		if (skipped.Count > 0) m.Notes.Add("Not shown: " + string.Join(", ", skipped.Select(s => s.Value + " " + s.Key)) + ".");
		return m;
	}

	private static void Units(List<(int Code, string Value)> header, ShapeModel m)
	{
		int at = header.FindIndex(x => x is (9, "$INSUNITS"));
		if (at < 0 || at + 1 >= header.Count || m.UnitM != null) return;
		m.UnitM = header[at + 1].Value switch { "1" => 0.0254, "2" => 0.3048, "3" => 1609.344, "4" => 0.001, "5" => 0.01, "6" => 1.0, "7" => 1000.0, _ => null };
	}

	/// <summary>A NURBS curve as short straight pieces. <paramref name="knots"/>: the usual cv + degree + 1 of them.</summary>
	internal static List<Vec3> Curve(int degree, double[] knots, List<Vec3> cv, double[]? weights)
	{
		if (degree < 2 || cv.Count <= degree || knots.Length != cv.Count + degree + 1) return cv;
		var made = new List<Vec3>();
		int spans = cv.Count - degree, per = Math.Clamp(400 / spans, 2, 12);
		for (int s = degree; s < cv.Count; s++)
		{
			if (knots[s + 1] <= knots[s]) continue;
			for (int j = made.Count == 0 ? 0 : 1; j <= per; j++)
			{
				double t = knots[s] + (knots[s + 1] - knots[s]) * j / per;
				var d = new (double X, double Y, double Z, double W)[degree + 1];
				for (int k = 0; k <= degree; k++)
				{
					int i = s - degree + k;
					double w = weights?[i] ?? 1;
					d[k] = (cv[i].X * w, cv[i].Y * w, cv[i].Z * w, w);
				}
				for (int r = 1; r <= degree; r++)
					for (int k = degree; k >= r; k--)
					{
						int i = s - degree + k;
						double span = knots[i + degree - r + 1] - knots[i], a = span <= 0 ? 0 : (t - knots[i]) / span;
						d[k] = (d[k - 1].X * (1 - a) + d[k].X * a, d[k - 1].Y * (1 - a) + d[k].Y * a, d[k - 1].Z * (1 - a) + d[k].Z * a, d[k - 1].W * (1 - a) + d[k].W * a);
					}
				made.Add(new Vec3(d[degree].X / d[degree].W, d[degree].Y / d[degree].W, d[degree].Z / d[degree].W));
			}
		}
		return made;
	}
}
