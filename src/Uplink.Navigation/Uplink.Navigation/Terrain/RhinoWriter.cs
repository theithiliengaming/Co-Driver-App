using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// Writes a Rhino file (.3dm, opens in Rhino 7 and later): a mesh, polylines and a point cloud, in metres, on a layer named
/// Terrain. The settings and layer around them are an empty file made once with Rhino's own library (rhino3dm); only the
/// objects are written here, the way openNURBS lays them out.
/// </summary>
internal static class RhinoWriter
{
	private static readonly Guid MeshId = new("4ED7D4E4-E947-11d3-BFE5-0010830122F0");
	private static readonly Guid CloudId = new("2488F347-F8FA-11d3-BFEC-0010830122F0");
	private static readonly Guid PolylineId = new("4ED7D4E6-E947-11d3-BFE5-0010830122F0");

	public static byte[] Write(ShapeModel m, string note)
	{
		using var s = new MemoryStream();
		using var w = new BinaryWriter(s);
		byte[] before = Unpack(Before);
		// The file's first chunk is a comment, shown nowhere in Rhino: where the terrain goes is kept there.
		w.Write(before, 0, 32);
		int first = 32 + 12 + (int)BitConverter.ToInt64(before, 36);
		Chunk(w, 0x1, b => b.Write(Encoding.UTF8.GetBytes((note.Length > 0 ? note : "Co-Driver") + "\n\u001a\0")));
		w.Write(before, first, before.Length - first);
		Chunk(w, 0x10000013, objects =>
		{
			if (m.Faces.Count > 0) Object(objects, 32, MeshId, b => Mesh(b, m));
			foreach (List<Vec3> chain in ShapeWriter.Chains(m.Lines)) Object(objects, 4, PolylineId, b => Polyline(b, chain));
			if (m.Points.Count > 0) Object(objects, 2, CloudId, b => Cloud(b, m.Points));
			Value(objects, 0xFFFFFFFF, 0);
		});
		w.Write(Unpack(After));
		// The end mark holds the whole file's length.
		w.Write(0x00007FFFu);
		w.Write(8L);
		w.Flush();
		w.Write(s.Length + 8);
		w.Flush();
		return s.ToArray();
	}

	private static void Value(BinaryWriter w, uint type, long value) { w.Write(type); w.Write(value); }

	private static void Chunk(BinaryWriter w, uint type, Action<BinaryWriter> fill, bool check = false)
	{
		using var s = new MemoryStream();
		using var b = new BinaryWriter(s);
		fill(b);
		b.Flush();
		if (check) { b.Write(Crc(s.GetBuffer().AsSpan(0, (int)s.Length))); b.Flush(); }
		w.Write(type);
		w.Write(s.Length);
		w.Write(s.GetBuffer(), 0, (int)s.Length);
	}

	private static void Object(BinaryWriter w, int kind, Guid id, Action<BinaryWriter> data) => Chunk(w, 0x20008070, record =>
	{
		Value(record, 0x82000071, kind);
		Chunk(record, 0x00027FFA, wrapper =>
		{
			Chunk(wrapper, 0x0002FFFB, b => b.Write(id.ToByteArray()), check: true);
			Chunk(wrapper, 0x0002FFFC, data, check: true);
			Value(wrapper, 0x80027FFF, 0);
		});
		Value(record, 0x8200007F, 0);
		record.Write(0u); // a record of chunks has no checksum of its own
	});

	private static void Mesh(BinaryWriter b, ShapeModel m)
	{
		int n = m.Vertices.Count;
		b.Write((byte)0x30);
		b.Write(n);
		b.Write(m.Faces.Count);
		foreach (double d in new double[] { 0, 1, 0, 1, 0, 1, 0, 1, 1, 1 }) b.Write(d); // texture and surface domains, scale
		foreach (double d in new[] { m.Vertices.Min(v => v.X), m.Vertices.Min(v => v.Y), m.Vertices.Min(v => v.Z), m.Vertices.Max(v => v.X), m.Vertices.Max(v => v.Y), m.Vertices.Max(v => v.Z) }) b.Write((float)d);
		foreach (float f in new float[] { -1, -1, -1, 1, 1, 1, 0, 0, 1, 1 }) b.Write(f); // normals' and textures' boxes
		b.Write(-1); // closed or not: not worked out
		b.Write(new byte[5]);
		int size = n < 256 ? 1 : n < 65536 ? 2 : 4;
		b.Write(size);
		foreach (var (x, y, z) in m.Faces)
			foreach (int i in new[] { x, y, z, z })
				if (size == 1) b.Write((byte)i); else if (size == 2) b.Write((ushort)i); else b.Write(i);
		// Corners, then each one's normal.
		var normals = new Vec3[n];
		foreach (var (x, y, z) in m.Faces)
		{
			Vec3 f = ShapeWriter.Normal(m.Vertices[x], m.Vertices[y], m.Vertices[z]);
			foreach (int i in new[] { x, y, z }) normals[i] = Vec.Add(normals[i], f);
		}
		Buffer(b, m.Vertices);
		Buffer(b, normals.Select(v => Vec.Length(v) > 0 ? Vec.Normalise(v) : new Vec3(0, 0, 1)));
		b.Write(0); b.Write(0); b.Write(0); // no textures, curvature or colours
	}

	private static void Buffer(BinaryWriter b, IEnumerable<Vec3> values)
	{
		byte[] raw = values.SelectMany(v => new[] { (float)v.X, (float)v.Y, (float)v.Z }).SelectMany(BitConverter.GetBytes).ToArray();
		b.Write(raw.Length);
		b.Write(Crc(raw));
		b.Write((byte)0); // not packed
		b.Write(raw);
	}

	private static void Polyline(BinaryWriter b, List<Vec3> p)
	{
		b.Write((byte)0x10);
		b.Write(p.Count);
		foreach (Vec3 v in p) Point(b, v);
		b.Write(p.Count);
		for (int i = 0; i < p.Count; i++) b.Write((double)i);
		b.Write(3);
	}

	private static void Cloud(BinaryWriter b, List<Vec3> p)
	{
		b.Write((byte)0x10);
		b.Write(p.Count);
		foreach (Vec3 v in p) Point(b, v);
		foreach (double d in new double[] { 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 1, 0 }) b.Write(d); // its plane: the ground's
		Point(b, new Vec3(p.Min(v => v.X), p.Min(v => v.Y), p.Min(v => v.Z)));
		Point(b, new Vec3(p.Max(v => v.X), p.Max(v => v.Y), p.Max(v => v.Z)));
		b.Write(0);
	}

	private static void Point(BinaryWriter b, Vec3 v) { b.Write(v.X); b.Write(v.Y); b.Write(v.Z); }

	private static readonly uint[] Table = Enumerable.Range(0, 256).Select(i =>
	{
		uint c = (uint)i;
		for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
		return c;
	}).ToArray();

	private static uint Crc(ReadOnlySpan<byte> data)
	{
		uint c = 0xFFFFFFFF;
		foreach (byte b in data) c = Table[(c ^ b) & 0xFF] ^ (c >> 8);
		return c ^ 0xFFFFFFFF;
	}

	private static byte[] Unpack(string packed)
	{
		using var z = new ZLibStream(new MemoryStream(Convert.FromBase64String(packed)), CompressionMode.Decompress);
		using var o = new MemoryStream();
		z.CopyTo(o);
		return o.ToArray();
	}

	private const string Before =
		"eNozdlFwT83PTS0pqlRwy8xJVXDLL8pNLFGAAHMDRgYGhhoGCFAIKs0rycxNtVLw97OygnJc88oyi/LzclPzSqysfDLzSisUjF18FTz1/RUKivKTU4uL84uAGgpS8/xCg5yCFUry83OyM0sUylKLijPz8xSMTEwNDIzNjc0MFDSS83MLgG5I" +
		"UQCKu6QmKyhYKhgZGJlpckkxiDAwCKyHukONgWFBwSyOSSC2egODgh5UXBiI9RlKGHIZCoC0MUMKkKXPkArmlzBUMuhBxRgYRI2P/1IE6gyE6hSAEWJALA7EUkDMDcR1QMwGxOmMCIX41ICUeRvrPfoPBFCzGUSB2p6zQtiGQEstoOJpQMwC" +
		"xH9WfrzkmxRgbzk3aJHb/Yn21SLr3B9WtdiD1DDDDGH4AOY/9ao0NAKaMQ1hNgQwMmACXWeZ14/MpOxRRSUcYKx2l+deEuHX7GEWwPgQehtYnAlFLyNDA4ODGJKVzFA/QJSxxXJvuC7IkGiM7EJGkl0IjQ8iXQg2d9ZMEHhpT4wLN93ad9ME" +
		"6MImqCoR5AAmnUYFTBgiH+wZ4QxGzEAo6e7XMgW6hgNJTOa+i6IZFjFzLGLA1LQAxrcEyvNA2bAUCKKtkMRhIPO+UqoNUC/MRbZANTNhksAw7EQLQwYFIBkB916QA7JDQHYtWLAAPTEyQvELZgiGgBdIARcJTYwBDpAY3GnPhS1Ue3a1W4No" +
		"e6AjNVHTCCI63IAkK5KtINzy8tQjI0ZECBkjsU0aGRScoR4ShxmCHGywoHBA81YaNJ4JZVyYPIjvIhXEzkAsANo5BclOkF2XZI3n7f3x9D+MZiAJoKdV7GmXGND5YNlKcB4TRotjaNK+d7/30OArlBhoDAwNlmcjF/lA1wigZ0QQUMUhLoBD" +
		"XBmHuCBQnBUaugHAPPEWKv6rnonhLpT9+z8TrGhjEJ7RMLX15WXB/U8ZBJoZlT5Yu7PL/gHKL4XKyyNl5P/IFmFLSqCMHwKsVouAMJEhkyEPFOwYGucv23i6cpef/1ZTx2zeyNoQdHPAsSaALaF0FTzAsLVyXr3A/3qmBgbUQgdunQSOgJLE" +
		"Ia6AQ1wIh7gSDnFFHOIAcr5thg==";

	private const string After =
		"eNqtWM2O6zQULhILirgSIAGLC9KoC1bXkzbttKluqJg/FjwBbJDcxGmtcewodjrTWV3YsGfJlkfgAXgwhOC4dZw/Z27nikoz0/H5vu/Yx+ccO/l6MPj4o8Hx8y98zNfBFzC+/vT4/c2bwdmFGf8B/fi59/1X3/710+tf1ZcvX/4Cts+M7b3y" +
		"73fwK/v9g99eDP742/sz834eDM6GRux9+Pnnk8EgfEjZ6sWHwzAnPCY5igRXhCuUYo438H8soiKFAY0ZhsZ6+GcYEr6jueDa7B3tXh0QxiTBBVNWU5JIUcENVhKlKN9II8ZxSmK0o+TejABC5DAREZMztc/INyOpciCMPMPwOhQjEmUMc/JM" +
		"mQbJCGVCUj3jZ0q1aEZMcpzJrVDPFGvRwpTKiDA9V1FYqaiQSqSIprBnSNJHgqhEWU4gxkZ8LQQbrRLMJIFd6ofbyaVYz47kgNATgU1kjEpYFZJFprGl82FI0wyW4nJ0tFhghqUiLtzBULr2TvYdeo5ohOQhYkUMoTMpTfiG1tKhKGgse0L+" +
		"JDVMKFMkt0KHqR3HnHINBKJ8R9xB6qLsJmzFPSo4lpJuOMwqxYChwGrIqLwAlV5sQ2w3e7tIHdMgb2kcE94jYBbjBDZUcpIQCG9EThByYMutamxGCCWnEEkS6DAScXJfeiQ4Z3u7H0pwrZRlsEt2kIGyTQC3jmmOwCpJZbfcYs4Jq0oB0lQ1" +
		"k2E1u5heLi8n12g5HS/QbLmYoys/8NHs9vJmdnMxXQaL5eurxYV/fTu+Qtf+ZIlmVzc36GoynSF/PvMvbifXs+l0Enpa3brqdo4VLqCssaIRFAZYbUG5ZxuSdK0bDJSU7kQQUCKR4I60cANtQUmCYqq2hwC5trIBKFltRrmGhIk9+FKE8jV0" +
		"gNDrME33gtMHJSLXOcIQ5rpmk7IQdY2PVmPzQY5f5cc2Q6fcKS7dIXsLox67Q85luYigr6ENTlPs0HMDS5k6CwKI1Wjln/vHFc4W82C68EOvwdB6DHobztG9yO+AdN/jtYUqK6VVEqEs7KIIx2tGEGYAJ7ErnxqAFq0VTpND1lii4YJSYHa4" +
		"W+SCPeHMDeyRcTvvgEo21RcbOOz3hhWLAmY5WkGtWlPV/HAMLe0JShthSwXvGd1s4QKFdxDwnkl2UX38lPJCkbLrgrvRaj7uChhYqbKHLKhT/LE/Dz09amMJ8dnWIVPdh2CsNpGGwuTg1HZnmpJ2UPxzU6cA1XYbzIIj/EjTwjq0lHlw7s+X" +
		"0yC4COaTcQBhrbANOlNUFXHbZbA8n48nwdQfT+eL6cLQDdby70yonLVfs3YIJ2RBH7SjVfWY8hr+lvk4CSfIvkNXfUKtdCjWkuRw3UF6Yx/haG7FAlQ6kLL72G4TSpzA7SnHVW64y6NaaAbXhkw/iux0P2F7R8TakJKaUMJiOMskPCzse+qw" +
		"jbH3DC1Wn2hnpkffFcPrUEJ8eIJ6lswwfEAywqwT3vNl6BmThe77ofsWFM6FO4dfPWwX4JgulLli5H9aQXD6CoJ3W0FntpB7rYwLN7ko4Gg/PED2JGF7a81tHU5QSWPSe/+1CLv/7qYFpdJuUfou2O5x9bk07K0zqqcqatbq+Dxey3segBR5" +
		"UEV+fMY0kB2Ulch9aCSTV7qp1xBtlkiS6gG24o1fjSveEdNm5kJhnXndMLURdr8OOoiJ6M7ZPSpz9QiQEexgHGNVs5Z500kTiGj9HYgNZutFSb1dNy02eLXR6rbf/yYHqubw1qf9tuk/aAu3Ew==";
}
