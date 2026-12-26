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

	/// <summary>Metres per unit, when the file says; null when it doesn't.</summary>
	public double? UnitM { get; set; }
	public string? Body { get; set; }
	public GroundFrame? Frame { get; set; }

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
	/// <summary>This file as it sits on its body: metres east, north and up from its place, with the place noted.</summary>
	public ShapeModel Placed(double unitM, bool yUp, string body, GroundFrame frame)
	{
		Vec3 To(Vec3 p) => Vec.Scale(yUp ? new Vec3(p.X, -p.Z, p.Y) : p, unitM);
		var made = new ShapeModel { UnitM = 1, Body = body, Frame = frame };
		made.Vertices.AddRange(Vertices.Select(To));
		made.Faces.AddRange(Faces);
		made.Points.AddRange(Points.Select(To));
		made.Lines.AddRange(Lines.Select(l => (To(l.A), To(l.B))));
		return made;
	}

	internal ShapeModel Clean()
	{
		static bool Ok(Vec3 v) => double.IsFinite(v.X) && double.IsFinite(v.Y) && double.IsFinite(v.Z) && Math.Abs(v.X) < 1e12 && Math.Abs(v.Y) < 1e12 && Math.Abs(v.Z) < 1e12;
		Faces.RemoveAll(f => !Ok(Vertices[f.A]) || !Ok(Vertices[f.B]) || !Ok(Vertices[f.C]));
		Points.RemoveAll(p => !Ok(p));
		Lines.RemoveAll(l => !Ok(l.A) || !Ok(l.B));
		return this;
	}

	/// <summary>
	/// A lighter copy to draw: nearby vertices joined until there are at most <paramref name="maxFaces"/> triangles (no holes),
	/// and points and lines thinned to their limits. The file itself isn't changed.
	/// </summary>
	public ShapeModel Lighter(int maxFaces, int maxPoints, int maxLines)
	{
		var made = new ShapeModel { UnitM = UnitM, Body = Body, Frame = Frame };
		made.Notes.AddRange(Notes);
		static IEnumerable<T> Thin<T>(List<T> all, int max) => all.Count <= max ? all : Enumerable.Range(0, max).Select(i => all[(int)((long)i * all.Count / max)]);
		made.Points.AddRange(Thin(Points, maxPoints));
		made.Lines.AddRange(Thin(Lines, maxLines));
		if (Faces.Count <= maxFaces)
		{
			made.Vertices.AddRange(Vertices);
			made.Faces.AddRange(Faces);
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
			foreach (var (a, b, c) in Faces)
			{
				int x = to[a], y = to[b], z = to[c];
				if (x == y || y == z || x == z) continue;
				int lo = Math.Min(x, Math.Min(y, z)), hi = Math.Max(x, Math.Max(y, z));
				if (seen.Add((lo, x + y + z - lo - hi, hi))) faces.Add((x, y, z));
			}
			if (faces.Count > maxFaces) continue;
			made.Vertices.AddRange(sum.Select(s => new Vec3(s.X / s.N, s.Y / s.N, s.Z / s.N)));
			made.Faces.AddRange(faces);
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
