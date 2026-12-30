using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// What a 3D file holds, ready to draw: triangles, points and lines, in the file's own units and axes. When Co-Driver
/// wrote the file, its header also says which body it is on and where (<see cref="Body"/>, <see cref="Frame"/>).
/// </summary>
public sealed class ShapeModel
{
	public List<Vec3> Vertices { get; } = new();
	public List<(int A, int B, int C)> Faces { get; } = new();
	public List<Vec3> Points { get; } = new();
	public List<(Vec3 A, Vec3 B)> Lines { get; } = new();

	/// <summary>Meters per unit, when the file says; null when it doesn't.</summary>
	public double? UnitM { get; set; }
	public string? Body { get; set; }
	public GroundFrame? Frame { get; set; }

	/// <summary>v2.0.5: the file's layers (Rhino layers, DXF layers, OBJ groups), with Rhino's layer colors ("#rrggbb").</summary>
	public List<string> Layers { get; } = new();
	public List<string?> LayerColours { get; } = new();
	/// <summary>Which layer each face, point and line is on (an index into <see cref="Layers"/>, -1: none).</summary>
	public List<int> FaceLayer { get; } = new();
	public List<int> PointLayer { get; } = new();
	public List<int> LineLayer { get; } = new();

	/// <summary>True when every face, point and line has its layer.</summary>
	public bool HasLayers => Layers.Count > 0 && FaceLayer.Count == Faces.Count && PointLayer.Count == Points.Count && LineLayer.Count == Lines.Count;

	/// <summary>A layer's index by name, added when new.</summary>
	public int LayerIndex(string name, string? colour = null)
	{
		name = name.Trim();
		if (name.Length == 0) name = "0";
		int at = Layers.IndexOf(name);
		if (at >= 0) { if (colour != null && LayerColours[at] == null) LayerColours[at] = colour; return at; }
		Layers.Add(name);
		LayerColours.Add(colour);
		return Layers.Count - 1;
	}

	/// <summary>Puts everything added since the last call on a layer.</summary>
	public void TagTo(int layer)
	{
		while (FaceLayer.Count < Faces.Count) FaceLayer.Add(layer);
		while (PointLayer.Count < Points.Count) PointLayer.Add(layer);
		while (LineLayer.Count < Lines.Count) LineLayer.Add(layer);
	}

	/// <summary>What was in the file but can't be shown, for the player.</summary>
	public List<string> Notes { get; } = new();

	public bool IsEmpty => Faces.Count == 0 && Points.Count == 0 && Lines.Count == 0;

	public string Describe()
	{
		var parts = new List<string>();
		if (Faces.Count > 0) parts.Add($"{Faces.Count.ToString("N0", CultureInfo.InvariantCulture)} faces");
		if (Points.Count > 0) parts.Add($"{Points.Count.ToString("N0", CultureInfo.InvariantCulture)} points");
		if (Lines.Count > 0) parts.Add($"{Lines.Count.ToString("N0", CultureInfo.InvariantCulture)} lines");
		return parts.Count == 0 ? "nothing to show" : string.Join(" · ", parts);
	}

	internal void Triangle(int a, int b, int c)
	{
		if (a == b || b == c || a == c) return;
		if (a < 0 || b < 0 || c < 0 || a >= Vertices.Count || b >= Vertices.Count || c >= Vertices.Count) return;
		Faces.Add((a, b, c));
	}

	internal void Polyline(IReadOnlyList<Vec3> points, bool closed = false)
	{
		for (int i = 1; i < points.Count; i++) Lines.Add((points[i - 1], points[i]));
		if (closed && points.Count > 2) Lines.Add((points[^1], points[0]));
	}

	/// <summary>Everything with a coordinate that isn't a number (or is absurdly far) taken out, so drawing can't trip on it.</summary>
	/// <summary>This file as it sits on its body: meters east, north and up from its place, with the place noted.</summary>
	public ShapeModel Placed(double unitM, bool yUp, string body, GroundFrame frame)
		=> Mapped(p => Vec.Scale(yUp ? new Vec3(p.X, -p.Z, p.Y) : p, unitM), body, frame);

	/// <summary>
	/// v2.0.5: a file whose X, Y and Z are the body's own (counted from its middle, as the game's local coordinates are),
	/// in meters east, north and up from <paramref name="frame"/>'s place - ready to save, like <see cref="Placed"/>.
	/// </summary>
	public ShapeModel PlacedFromBody(double unitM, string body, GroundFrame frame)
		=> Mapped(p => { var (e, n, u) = frame.Local(Vec.Scale(p, unitM / 1000.0)); return new Vec3(e, n, u); }, body, frame);

	/// <summary>Every point of the file, in one pass (vertices, points and both ends of lines).</summary>
	public IEnumerable<Vec3> AllPoints() => Vertices.Concat(Points).Concat(Lines.SelectMany(l => new[] { l.A, l.B }));

	/// <summary>
	/// v2.0.5: when the file's points sit on the body's surface counted from the body's middle (whole-body X/Y/Z, not
	/// east/north/up from a place), the meters per unit that puts them there; null when they don't. Placed as
	/// east/north/up, such a file stands on its side with the pole as "up" and lands hundreds of km away.
	/// </summary>
	public double? BodyUnit(double radiusKm, double unitM = 1)
	{
		if (radiusKm <= 0) return null;
		var pts = Thin(AllPoints(), 4000);
		if (pts.Count == 0) return null;
		double mean = pts.Average(p => Vec.Length(p));
		if (mean <= 0) return null;
		foreach (double u in new[] { unitM, 1, 1000, 0.001, 0.3048, 1609.344 }.Distinct())
		{
			double r = mean * u / 1000.0;
			if (Math.Abs(r - radiusKm) > radiusKm * 0.15) continue;
			// All on one shell (relief is a tiny part of the radius), not a big object near the middle.
			double spread = pts.Max(p => Vec.Length(p)) - pts.Min(p => Vec.Length(p));
			if (spread * u / 1000.0 < radiusKm * 0.1) return u;
		}
		return null;
	}

	/// <summary>The middle of the file's points (its bounding box), in its own units.</summary>
	public Vec3? Middle()
	{
		var pts = Thin(AllPoints(), 20000);
		if (pts.Count == 0) return null;
		return new Vec3((pts.Min(p => p.X) + pts.Max(p => p.X)) / 2, (pts.Min(p => p.Y) + pts.Max(p => p.Y)) / 2, (pts.Min(p => p.Z) + pts.Max(p => p.Z)) / 2);
	}

	/// <summary>
	/// v2.0.5: true when ground in the file looks to stand on its side with Y as up: wide in X and Z, thin in Y
	/// (Rhino's usual .obj export and some other programs). Only for files Co-Driver didn't write, which are Z up.
	/// </summary>
	public bool LooksYUp()
	{
		if (Frame != null || (Faces.Count == 0 && Lines.Count == 0)) return false;
		var pts = Thin(AllPoints(), 20000);
		if (pts.Count < 3) return false;
		double sx = pts.Max(p => p.X) - pts.Min(p => p.X), sy = pts.Max(p => p.Y) - pts.Min(p => p.Y), sz = pts.Max(p => p.Z) - pts.Min(p => p.Z);
		return sz > 0 && sx > 0 && sy < 0.25 * Math.Min(sx, sz) && sz > 3 * sy;
	}

	private static List<Vec3> Thin(IEnumerable<Vec3> all, int most)
	{
		var list = all.ToList();
		if (list.Count <= most) return list;
		int step = (list.Count + most - 1) / most;
		return list.Where((_, i) => i % step == 0).ToList();
	}

	private ShapeModel Mapped(Func<Vec3, Vec3> To, string body, GroundFrame frame)
	{
		var made = new ShapeModel { UnitM = 1, Body = body, Frame = frame };
		made.Layers.AddRange(Layers);
		made.LayerColours.AddRange(LayerColours);
		made.FaceLayer.AddRange(FaceLayer);
		made.PointLayer.AddRange(PointLayer);
		made.LineLayer.AddRange(LineLayer);
		made.Vertices.AddRange(Vertices.Select(To));
		made.Faces.AddRange(Faces);
		made.Points.AddRange(Points.Select(To));
		made.Lines.AddRange(Lines.Select(l => (To(l.A), To(l.B))));
		return made;
	}

	internal ShapeModel Clean()
	{
		static bool Ok(Vec3 v) => double.IsFinite(v.X) && double.IsFinite(v.Y) && double.IsFinite(v.Z) && Math.Abs(v.X) < 1e12 && Math.Abs(v.Y) < 1e12 && Math.Abs(v.Z) < 1e12;
		if (Layers.Count > 0) TagTo(-1);
		bool layered = HasLayers;
		Keep(Faces, layered ? FaceLayer : null, f => Ok(Vertices[f.A]) && Ok(Vertices[f.B]) && Ok(Vertices[f.C]));
		Keep(Points, layered ? PointLayer : null, Ok);
		Keep(Lines, layered ? LineLayer : null, l => Ok(l.A) && Ok(l.B));
		return this;
	}

	private static void Keep<T>(List<T> items, List<int>? layers, Func<T, bool> ok)
	{
		int w = 0;
		for (int r = 0; r < items.Count; r++)
		{
			if (!ok(items[r])) continue;
			items[w] = items[r];
			if (layers != null) layers[w] = layers[r];
			w++;
		}
		items.RemoveRange(w, items.Count - w);
		layers?.RemoveRange(w, layers.Count - w);
	}

	/// <summary>
	/// A lighter copy to draw: nearby vertices joined until there are at most <paramref name="maxFaces"/> triangles (no holes),
	/// and points and lines thinned to their limits. The file itself isn't changed.
	/// </summary>
	public ShapeModel Lighter(int maxFaces, int maxPoints, int maxLines)
	{
		var made = new ShapeModel { UnitM = UnitM, Body = Body, Frame = Frame };
		made.Notes.AddRange(Notes);
		bool layered = HasLayers;
		if (layered) { made.Layers.AddRange(Layers); made.LayerColours.AddRange(LayerColours); }
		static IEnumerable<T> Thin<T>(List<T> all, int max) => all.Count <= max ? all : Enumerable.Range(0, max).Select(i => all[(int)((long)i * all.Count / max)]);
		made.Points.AddRange(Thin(Points, maxPoints));
		made.Lines.AddRange(Thin(Lines, maxLines));
		if (layered) { made.PointLayer.AddRange(Thin(PointLayer, maxPoints)); made.LineLayer.AddRange(Thin(LineLayer, maxLines)); }
		if (Faces.Count <= maxFaces)
		{
			made.Vertices.AddRange(Vertices);
			made.Faces.AddRange(Faces);
			if (layered) made.FaceLayer.AddRange(FaceLayer);
			return made;
		}
		var used = Faces.SelectMany(f => new[] { f.A, f.B, f.C }).Distinct().Select(i => Vertices[i]).ToList();
		double minX = used.Min(v => v.X), minY = used.Min(v => v.Y), minZ = used.Min(v => v.Z);
		double size = Math.Max(used.Max(v => v.X) - minX, Math.Max(used.Max(v => v.Y) - minY, used.Max(v => v.Z) - minZ));
		for (double cell = size / Math.Sqrt(maxFaces) / 2; ; cell *= 1.25)
		{
			var at = new Dictionary<(int, int, int), int>();
			var sum = new List<(double X, double Y, double Z, int N)>();
			int[] to = new int[Vertices.Count];
			for (int i = 0; i < Vertices.Count; i++)
			{
				Vec3 v = Vertices[i];
				var key = ((int)((v.X - minX) / cell), (int)((v.Y - minY) / cell), (int)((v.Z - minZ) / cell));
				if (!at.TryGetValue(key, out int k)) { at[key] = k = sum.Count; sum.Add(default); }
				sum[k] = (sum[k].X + v.X, sum[k].Y + v.Y, sum[k].Z + v.Z, sum[k].N + 1);
				to[i] = k;
			}
			var seen = new HashSet<(int, int, int)>();
			var faces = new List<(int, int, int)>();
			var faceLayers = new List<int>();
			for (int fi = 0; fi < Faces.Count; fi++)
			{
				var (a, b, c) = Faces[fi];
				int x = to[a], y = to[b], z = to[c];
				if (x == y || y == z || x == z) continue;
				int lo = Math.Min(x, Math.Min(y, z)), hi = Math.Max(x, Math.Max(y, z));
				if (seen.Add((lo, x + y + z - lo - hi, hi))) { faces.Add((x, y, z)); if (layered) faceLayers.Add(FaceLayer[fi]); }
			}
			if (faces.Count > maxFaces) continue;
			made.Vertices.AddRange(sum.Select(s => new Vec3(s.X / s.N, s.Y / s.N, s.Z / s.N)));
			made.Faces.AddRange(faces);
			made.FaceLayer.AddRange(faceLayers);
			return made;
		}
	}

	private static readonly Regex OriginLine = new(@"Origin \(body-local km\):\s*(\S+)\s+(\S+)\s+(\S+)");
	private static readonly Regex AxesLine = new(@"East:\s*(\S+)\s+(\S+)\s+(\S+)\s+North:\s*(\S+)\s+(\S+)\s+(\S+)\s+Up:\s*(\S+)\s+(\S+)\s+(\S+)");
	private static readonly Regex BodyLine = new(@"^(?:[#\s]|comment)*Body:\s*(\S.*?)\s*$", RegexOptions.Multiline);

	/// <summary>Reads the header <see cref="TerrainExport.Header"/> wrote, if the file starts with one.</summary>
	internal void ReadHeader(string text)
	{
		string head = text.Length > 3000 ? text[..3000] : text;
		if (!head.Contains("Co-Driver terrain export", StringComparison.Ordinal)) return;
		static Vec3? V(Match m, int from)
		{
			double[] v = new double[3];
			for (int i = 0; i < 3; i++) if (!double.TryParse(m.Groups[from + i].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out v[i])) return null;
			return new Vec3(v[0], v[1], v[2]);
		}
		Match body = BodyLine.Match(head), origin = OriginLine.Match(head), axes = AxesLine.Match(head);
		if (body.Success) Body = body.Groups[1].Value;
		UnitM = 1;
		if (origin.Success && axes.Success && V(origin, 1) is { } o && V(axes, 1) is { } e && V(axes, 4) is { } n && V(axes, 7) is { } u) Frame = new GroundFrame(o, e, n, u);
	}
}
