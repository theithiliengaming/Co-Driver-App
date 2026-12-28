using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// Writes a <see cref="ShapeModel"/> as any of the kinds in <see cref="Kinds"/>, in metres with Z up (glTF: Y up, as it asks).
/// Where the kind has room for notes, the body and place go in too, so the file comes back to the same spot.
/// </summary>
public static class ShapeWriter
{
	/// <summary>What can be written: the ending, its name, and what it can hold.</summary>
	public static readonly (string Ext, string Name, bool Faces, bool Lines, bool Points)[] Kinds =
	{
		(".3dm", "Rhino", true, true, true),
		(".obj", "Mesh (OBJ)", true, true, true),
		(".dxf", "CAD (DXF)", true, true, true),
		(".stl", "3D print mesh (STL)", true, false, false),
		(".ply", "Mesh or points (PLY)", true, false, true),
		(".glb", "glTF for the web, Blender and games (GLB)", true, true, true),
		(".xyz", "Points (XYZ)", false, false, true),
		(".csv", "Points for a spreadsheet (CSV)", false, false, true)
	};

	private static readonly CultureInfo C = CultureInfo.InvariantCulture;

	/// <summary>
	/// The file, or null with why. <paramref name="note"/> says what the kind couldn't hold. The model must be in metres, Z up.
	/// A mesh saved as points gives its corners.
	/// </summary>
	public static byte[]? Write(string ext, ShapeModel m, out string? problem, out string? note)
	{
		problem = note = null;
		ext = ext.ToLowerInvariant();
		var kind = Kinds.FirstOrDefault(k => k.Ext == ext);
		if (kind.Ext == null) { problem = "that kind of file can't be written here"; return null; }
		bool pointsOnly = !kind.Faces;
		var points = pointsOnly ? m.Points.Concat(Used(m)).Concat(m.Lines.SelectMany(l => new[] { l.A, l.B })).Distinct().ToList() : m.Points;
		if (pointsOnly ? points.Count == 0 : (m.Faces.Count == 0 && !(kind.Lines && m.Lines.Count > 0) && !(kind.Points && m.Points.Count > 0)))
		{
			problem = $"there's nothing in it that {kind.Name} can hold";
			return null;
		}
		var left = new List<string>();
		if (!pointsOnly && !kind.Lines && m.Lines.Count > 0) left.Add("lines");
		if (!kind.Points && m.Points.Count > 0) left.Add("points");
		if (left.Count > 0) note = $"{ext} can't hold {string.Join(" or ", left)}, so they were left out.";
		string head = m.Body != null && m.Frame is { } f ? TerrainExport.Header(m.Body, f, "3D file", "") : "";
		return ext switch
		{
			".3dm" => RhinoWriter.Write(m, head),
			".obj" => Utf8(Obj(m, head)),
			".dxf" => Utf8(Dxf(m, head)),
			".stl" => Stl(m),
			".ply" => Utf8(Ply(m, head)),
			".glb" => Glb(m, head),
			".xyz" => Utf8(Comment(head) + string.Concat(points.Select(p => TerrainExport.Line(p.X, p.Y, p.Z)))),
			_ => Utf8(Comment(head) + "x,y,z\n" + string.Concat(points.Select(p => N(p, ",") + "\n")))
		};
	}

	private static byte[] Utf8(string s) => new UTF8Encoding(false).GetBytes(s);
	private static IEnumerable<string> HeadLines(string head) => head.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim());
	private static string Comment(string head) => string.Concat(HeadLines(head).Select(l => "# " + l + "\n"));
	private static string N(Vec3 p, string gap = " ") => string.Format(C, "{0:0.####}{3}{1:0.####}{3}{2:0.####}", p.X, p.Y, p.Z, gap);
	private static IEnumerable<Vec3> Used(ShapeModel m) => m.Faces.SelectMany(f => new[] { f.A, f.B, f.C }).Distinct().OrderBy(i => i).Select(i => m.Vertices[i]);

	internal static Vec3 Normal(Vec3 a, Vec3 b, Vec3 c)
	{
		Vec3 u = Vec.Sub(b, a), v = Vec.Sub(c, a);
		Vec3 n = new(u.Y * v.Z - u.Z * v.Y, u.Z * v.X - u.X * v.Z, u.X * v.Y - u.Y * v.X);
		return Vec.Length(n) > 0 ? Vec.Normalise(n) : new Vec3(0, 0, 1);
	}

	/// <summary>Lines joined end to end, so a contour is one curve and not hundreds of pieces.</summary>
	internal static List<List<Vec3>> Chains(IReadOnlyList<(Vec3 A, Vec3 B)> lines)
	{
		static (long, long, long) Key(Vec3 v) => ((long)Math.Round(v.X * 1000), (long)Math.Round(v.Y * 1000), (long)Math.Round(v.Z * 1000));
		var at = new Dictionary<(long, long, long), List<int>>();
		for (int i = 0; i < lines.Count; i++)
			foreach (Vec3 v in new[] { lines[i].A, lines[i].B })
			{
				if (!at.TryGetValue(Key(v), out var l)) at[Key(v)] = l = new();
				l.Add(i);
			}
		var used = new bool[lines.Count];
		var chains = new List<List<Vec3>>();
		for (int i = 0; i < lines.Count; i++)
		{
			if (used[i]) continue;
			used[i] = true;
			var chain = new LinkedList<Vec3>(new[] { lines[i].A, lines[i].B });
			foreach (bool atEnd in new[] { true, false })
				while (true)
				{
					Vec3 tip = atEnd ? chain.Last!.Value : chain.First!.Value;
					var here = at[Key(tip)];
					// Only where exactly two meet: a crossing stays a crossing.
					int next = here.Count == 2 ? here.FirstOrDefault(k => !used[k], -1) : -1;
					if (next < 0) break;
					used[next] = true;
					Vec3 far = Key(lines[next].A) == Key(tip) ? lines[next].B : lines[next].A;
					if (atEnd) chain.AddLast(far); else chain.AddFirst(far);
				}
			chains.Add(chain.ToList());
		}
		return chains;
	}

	private static string Obj(ShapeModel m, string head)
	{
		var b = new StringBuilder(Comment(head)).Append("o terrain\n");
		foreach (Vec3 v in m.Vertices) b.Append("v ").Append(N(v)).Append('\n');
		foreach (var (x, y, z) in m.Faces) b.Append(C, $"f {x + 1} {y + 1} {z + 1}\n");
		int n = m.Vertices.Count;
		foreach (List<Vec3> chain in Chains(m.Lines))
		{
			foreach (Vec3 v in chain) b.Append("v ").Append(N(v)).Append('\n');
			b.Append('l');
			for (int i = 0; i < chain.Count; i++) b.Append(' ').Append(++n);
			b.Append('\n');
		}
		foreach (Vec3 v in m.Points) b.Append("v ").Append(N(v)).Append("\np ").Append(++n).Append('\n');
		return b.ToString();
	}

	private static string Dxf(ShapeModel m, string head)
	{
		var b = new StringBuilder();
		foreach (string l in HeadLines(head)) b.Append("999\n").Append(l).Append('\n');
		b.Append("0\nSECTION\n2\nHEADER\n9\n$INSUNITS\n70\n6\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n");
		void P(int k, Vec3 v) => b.Append(C, $"{10 + k}\n{v.X:0.####}\n{20 + k}\n{v.Y:0.####}\n{30 + k}\n{v.Z:0.####}\n");
		// v2.0.5: the file's own layers when it has them, so a round trip through CAD keeps them.
		bool layered = m.HasLayers;
		string L(List<int> on, int i, string usual) => layered && on[i] >= 0 ? Safe(m.Layers[on[i]]) : usual;
		for (int i = 0; i < m.Faces.Count; i++)
		{
			var (x, y, z) = m.Faces[i];
			b.Append("0\n3DFACE\n8\n").Append(L(m.FaceLayer, i, "MESH")).Append('\n');
			P(0, m.Vertices[x]); P(1, m.Vertices[y]); P(2, m.Vertices[z]); P(3, m.Vertices[z]);
		}
		for (int i = 0; i < m.Lines.Count; i++) { b.Append("0\nLINE\n8\n").Append(L(m.LineLayer, i, "LINES")).Append('\n'); P(0, m.Lines[i].A); P(1, m.Lines[i].B); }
		for (int i = 0; i < m.Points.Count; i++) { b.Append("0\nPOINT\n8\n").Append(L(m.PointLayer, i, "POINTS")).Append('\n'); P(0, m.Points[i]); }
		return b.Append("0\nENDSEC\n0\nEOF\n").ToString();
	}

	/// <summary>A layer name DXF can hold: no line breaks or the characters it doesn't allow.</summary>
	private static string Safe(string name)
	{
		string clean = new string(name.Select(c => c is '\n' or '\r' or '<' or '>' or '/' or '\\' or '"' or ':' or ';' or '?' or '*' or '|' or '=' or '`' ? '_' : c).ToArray()).Trim();
		return clean.Length == 0 ? "0" : clean;
	}

	private static byte[] Stl(ShapeModel m)
	{
		using var s = new MemoryStream();
		using var w = new BinaryWriter(s);
		w.Write(new byte[80]);
		w.Write(m.Faces.Count);
		foreach (var (x, y, z) in m.Faces)
		{
			Vec3 a = m.Vertices[x], b = m.Vertices[y], c = m.Vertices[z];
			foreach (Vec3 v in new[] { Normal(a, b, c), a, b, c }) { w.Write((float)v.X); w.Write((float)v.Y); w.Write((float)v.Z); }
			w.Write((ushort)0);
		}
		w.Flush();
		return s.ToArray();
	}

	private static string Ply(ShapeModel m, string head)
	{
		var b = new StringBuilder("ply\nformat ascii 1.0\n");
		foreach (string l in HeadLines(head)) b.Append("comment ").Append(l).Append('\n');
		b.Append(C, $"element vertex {m.Vertices.Count + m.Points.Count}\nproperty double x\nproperty double y\nproperty double z\n");
		if (m.Faces.Count > 0) b.Append(C, $"element face {m.Faces.Count}\nproperty list uchar int vertex_indices\n");
		b.Append("end_header\n");
		foreach (Vec3 v in m.Vertices.Concat(m.Points)) b.Append(N(v)).Append('\n');
		foreach (var (x, y, z) in m.Faces) b.Append(C, $"3 {x} {y} {z}\n");
		return b.ToString();
	}

	private static byte[] Glb(ShapeModel m, string head)
	{
		// Small numbers for the floats: everything from the model's middle, which goes in the node instead.
		var every = m.Vertices.Concat(m.Points).Concat(m.Lines.SelectMany(l => new[] { l.A, l.B })).ToList();
		Vec3 mid = new(every.Average(v => v.X), every.Average(v => v.Y), every.Average(v => v.Z));
		using var bin = new MemoryStream();
		using var w = new BinaryWriter(bin);
		var views = new List<object>();
		var accessors = new List<object>();
		var parts = new List<object>();
		int Positions(IReadOnlyList<Vec3> pts)
		{
			long from = bin.Position;
			float[] lo = { float.MaxValue, float.MaxValue, float.MaxValue }, hi = { float.MinValue, float.MinValue, float.MinValue };
			foreach (Vec3 p in pts)
			{
				Vec3 d = Vec.Sub(p, mid);
				float[] v = { (float)d.X, (float)d.Z, (float)-d.Y }; // Y up
				for (int k = 0; k < 3; k++) { w.Write(v[k]); lo[k] = Math.Min(lo[k], v[k]); hi[k] = Math.Max(hi[k], v[k]); }
			}
			w.Flush();
			views.Add(new { buffer = 0, byteOffset = from, byteLength = bin.Position - from });
			accessors.Add(new { bufferView = views.Count - 1, componentType = 5126, count = pts.Count, type = "VEC3", min = lo, max = hi });
			return accessors.Count - 1;
		}
		if (m.Faces.Count > 0)
		{
			int at = Positions(m.Vertices);
			long from = bin.Position;
			foreach (var (x, y, z) in m.Faces) { w.Write(x); w.Write(y); w.Write(z); }
			w.Flush();
			views.Add(new { buffer = 0, byteOffset = from, byteLength = bin.Position - from });
			accessors.Add(new { bufferView = views.Count - 1, componentType = 5125, count = m.Faces.Count * 3, type = "SCALAR" });
			parts.Add(new { attributes = new { POSITION = at }, indices = accessors.Count - 1, mode = 4 });
		}
		if (m.Lines.Count > 0) parts.Add(new { attributes = new { POSITION = Positions(m.Lines.SelectMany(l => new[] { l.A, l.B }).ToList()) }, mode = 1 });
		if (m.Points.Count > 0) parts.Add(new { attributes = new { POSITION = Positions(m.Points) }, mode = 0 });
		byte[] json = JsonSerializer.SerializeToUtf8Bytes(new
		{
			asset = new { version = "2.0", generator = "Co-Driver", extras = new { terrain = head } },
			scene = 0,
			scenes = new[] { new { nodes = new[] { 0 } } },
			nodes = new[] { new { name = "terrain", mesh = 0, translation = new[] { mid.X, mid.Z, -mid.Y } } },
			meshes = new[] { new { primitives = parts } },
			accessors,
			bufferViews = views,
			buffers = new[] { new { byteLength = bin.Length } }
		});
		int pad = (4 - json.Length % 4) % 4;
		using var s = new MemoryStream();
		using var o = new BinaryWriter(s);
		o.Write(0x46546C67u); o.Write(2u); o.Write((uint)(12 + 8 + json.Length + pad + 8 + bin.Length));
		o.Write((uint)(json.Length + pad)); o.Write(0x4E4F534Au); o.Write(json);
		for (int i = 0; i < pad; i++) o.Write((byte)' ');
		o.Write((uint)bin.Length); o.Write(0x004E4942u); o.Write(bin.ToArray());
		o.Flush();
		return s.ToArray();
	}
}
