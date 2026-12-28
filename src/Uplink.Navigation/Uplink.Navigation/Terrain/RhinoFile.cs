using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// Reads Rhino's own files (.3dm, Rhino 4 and later): meshes, points, point clouds, lines, polylines and curves, and the
/// file's units. Surfaces and solids show through the render mesh Rhino saves inside them; without one they're counted
/// in the notes. Only reads; the format is openNURBS's published one.
/// </summary>
internal static class RhinoFile
{
	private const uint Settings = 0x10000015, UnitsChunk = 0x20008031, ObjectTable = 0x10000013, ObjectRecord = 0x20008070;
	// v2.0.5: layers - the layer table and its records, and each object's attributes (which hold its layer).
	private const uint LayerTable = 0x10000011, LayerRecord = 0x20008050, ObjectAttributes = 0x02008072;
	private const uint ObjectType = 0x82000071, ClassWrapper = 0x00027FFA, ClassId = 0x0002FFFB, ClassData = 0x0002FFFC, Anonymous = 0x40008000;

	private static readonly Guid MeshId = new("4ED7D4E4-E947-11d3-BFE5-0010830122F0");
	private static readonly Guid PointId = new("C3101A1D-F157-11d3-BFE7-0010830122F0");
	private static readonly Guid CloudId = new("2488F347-F8FA-11d3-BFEC-0010830122F0");
	private static readonly Guid LineId = new("4ED7D4DB-E947-11d3-BFE5-0010830122F0");
	private static readonly Guid PolylineId = new("4ED7D4E6-E947-11d3-BFE5-0010830122F0");
	private static readonly Guid NurbsCurveId = new("4ED7D4DD-E947-11d3-BFE5-0010830122F0");

	private sealed class Cursor(byte[] data, int at, int end, bool wide)
	{
		public readonly byte[] Data = data;
		public int At = at;
		public readonly int End = end;
		public readonly bool Wide = wide;
		private int Take(int n)
		{
			if (n < 0 || At > End - n) throw new EndOfStreamException();
			int a = At;
			At += n;
			return a;
		}
		public byte Byte() => Data[Take(1)];
		public int Int() => BitConverter.ToInt32(Data, Take(4));
		public uint UInt() => BitConverter.ToUInt32(Data, Take(4));
		public float Float() => BitConverter.ToSingle(Data, Take(4));
		public double Double() => BitConverter.ToDouble(Data, Take(8));
		public Vec3 Point() => new(Double(), Double(), Double());
		public Guid Id() => new(new ReadOnlySpan<byte>(Data, Take(16), 16));
		public void Skip(int n) => Take(n);
		/// <summary>A count of things <paramref name="size"/> bytes each, that must fit in what's left.</summary>
		public int Count(int size) { int n = Int(); if (n < 0 || (long)n * size > End - At) throw new EndOfStreamException(); return n; }
		public bool More => End - At >= (Wide ? 12 : 8);

		/// <summary>The next chunk: its type and, unless it only carries a value, a cursor over what's in it. Moves past it.</summary>
		public (uint Type, Cursor? In, long Value) Chunk()
		{
			uint type = UInt();
			long length = Wide ? BitConverter.ToInt64(Data, Take(8)) : Int();
			if ((type & 0x80000000u) != 0) return (type, null, length);
			if (length < 0 || length > End - At) throw new EndOfStreamException();
			int from = Take((int)length);
			return (type, new Cursor(Data, from, At, Wide), length);
		}
	}

	public static ShapeModel Read(byte[] d)
	{
		if (d.Length < 32 || Encoding.ASCII.GetString(d, 0, 23) != "3D Geometry File Format") throw new InvalidDataException("that isn't a Rhino file");
		if (!int.TryParse(Encoding.ASCII.GetString(d, 24, 8).Trim(), out int version) || version < 4)
			throw new InvalidDataException("it was saved by a very old Rhino - save it again as Rhino 4 or later");
		var m = new ShapeModel();
		int solids = 0, blocks = 0, other = 0;
		var layers = new List<(int Index, string Name, string Colour)>();
		var file = new Cursor(d, 32, d.Length, version >= 50);
		while (file.More)
		{
			var (type, body, _) = file.Chunk();
			if (body == null) continue;
			if (type == 1) { double? unit = m.UnitM; m.ReadHeader(Encoding.UTF8.GetString(body.Data, body.At, body.End - body.At)); m.UnitM = unit; }
			if (type == Settings) Units(body, m);
			if (type == LayerTable) { try { Layers(body, layers); } catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException or ArgumentException) { } }
			if (type != ObjectTable) continue;
			while (body.More)
			{
				var (record, inside, _) = body.Chunk();
				if (record != ObjectRecord || inside == null) continue;
				long kind = 0;
				m.TagTo(-1);
				int layer = -1;
				while (inside.More)
				{
					var (t, part, value) = inside.Chunk();
					if (t == ObjectType) kind = value;
					if (t == ObjectAttributes && part != null && part.End - part.At >= 21)
					{
						// Its chunk version (1 byte), its id (16), then its layer's index.
						int index = BitConverter.ToInt32(part.Data, part.At + 17);
						int at = layers.FindIndex(l => l.Index == index);
						if (at < 0 && index >= 0 && index < layers.Count) at = index;
						if (at >= 0) layer = m.LayerIndex(layers[at].Name, layers[at].Colour);
					}
					if (t != ClassWrapper || part == null) continue;
					int faces = m.Faces.Count;
					bool known;
					try { known = Object(part, m); }
					catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException) { known = false; }
					if (known || m.Faces.Count > faces) continue;
					if (kind == 0x1000) blocks++;
					else if ((kind & 0x40040018) != 0) solids++;
					else other++;
				}
				if (layer >= 0) m.TagTo(layer);
			}
		}
		if (solids > 0) m.Notes.Add($"{solids} surface{(solids == 1 ? "" : "s")} or solid{(solids == 1 ? "" : "s")} had no mesh saved in the file. In Rhino, run Mesh on them (or view them shaded) and save again without Save Small.");
		if (blocks > 0) m.Notes.Add($"{blocks} block{(blocks == 1 ? "" : "s")} not shown: explode them in Rhino first.");
		if (other > 0) m.Notes.Add($"{other} other object{(other == 1 ? "" : "s")} (text, lights and the like) not shown.");
		return m;
	}

	/// <summary>The layer table: each layer's index, name and color.</summary>
	private static void Layers(Cursor table, List<(int Index, string Name, string Colour)> into)
	{
		while (table.More)
		{
			var (rec, inside, _) = table.Chunk();
			if (rec != LayerRecord || inside == null) continue;
			while (inside.More)
			{
				var (t, part, _) = inside.Chunk();
				if (t != ClassWrapper || part == null) continue;
				var (idType, _, _) = part.Chunk();
				if (idType != ClassId) continue;
				var (dataType, b, _) = part.Chunk();
				if (dataType != ClassData || b == null) continue;
				// Version (1), mode (4), index (4), IGES level (4), material (4), unused (4), color (4: R G B A),
				// line style (2 + 2 + 8 + 8), then the name (UTF-16, its count with the null first).
				b.Skip(1 + 4);
				int index = b.Int();
				b.Skip(4 + 4 + 4);
				byte r = b.Byte(), g = b.Byte(), bl = b.Byte();
				b.Skip(1 + 20);
				int n = b.Count(2);
				string name = n <= 1 ? "" : Encoding.Unicode.GetString(b.Data, b.At, (n - 1) * 2);
				into.Add((index, name.Length > 0 ? name : "Layer " + (index + 1), $"#{r:x2}{g:x2}{bl:x2}"));
			}
		}
	}

	private static void Units(Cursor c, ShapeModel m)
	{
		while (c.More)
		{
			var (type, body, _) = c.Chunk();
			if (type != UnitsChunk || body == null) continue;
			body.Int();
			m.UnitM = body.Int() switch { 1 => 1e-6, 2 => 0.001, 3 => 0.01, 4 => 1, 5 => 1000, 6 => 2.54e-8, 7 => 2.54e-5, 8 => 0.0254, 9 => 0.3048, 10 => 1609.344, _ => null };
		}
	}

	/// <summary>Adds one object. False when it's a kind that isn't drawn (and had no mesh in it).</summary>
	private static bool Object(Cursor c, ShapeModel m)
	{
		var (idType, idBody, _) = c.Chunk();
		if (idType != ClassId || idBody == null) return false;
		Guid id = idBody.Id();
		var (dataType, b, _) = c.Chunk();
		if (dataType != ClassData || b == null) return false;
		if (id == MeshId) { Mesh(b, m); return true; }
		if (id == PointId) { b.Skip(1); m.Points.Add(b.Point()); return true; }
		if (id == CloudId) { b.Skip(1); for (int n = b.Count(24); n > 0; n--) m.Points.Add(b.Point()); return true; }
		if (id == LineId) { b.Skip(1); m.Lines.Add((b.Point(), b.Point())); return true; }
		if (id == PolylineId)
		{
			b.Skip(1);
			var pts = new List<Vec3>();
			for (int n = b.Count(24); n > 0; n--) pts.Add(b.Point());
			m.Polyline(pts);
			return true;
		}
		if (id == NurbsCurveId) { NurbsCurve(b, m); return true; }
		// Surfaces and solids: the render meshes saved inside them.
		byte[] want = MeshId.ToByteArray();
		var seen = new HashSet<(int, int, Vec3)>();
		bool any = false;
		for (int at = b.At; ;)
		{
			int hit = b.Data.AsSpan(at, b.End - at).IndexOf(want);
			if (hit < 0) return any;
			at += hit + 16;
			var inner = new Cursor(b.Data, at, b.End, b.Wide);
			int v0 = m.Vertices.Count, f0 = m.Faces.Count;
			try
			{
				inner.Skip(4); // the id's checksum
				var (t, mesh, _) = inner.Chunk();
				if (t != ClassData || mesh == null) continue;
				Mesh(mesh, m);
				// A solid can hold the same mesh twice (render and analysis).
				if (m.Vertices.Count == v0 || !seen.Add((m.Vertices.Count - v0, m.Faces.Count - f0, m.Vertices[v0]))) { Undo(); continue; }
				any = true;
			}
			catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException) { Undo(); }
			void Undo()
			{
				m.Vertices.RemoveRange(v0, m.Vertices.Count - v0);
				m.Faces.RemoveRange(f0, m.Faces.Count - f0);
			}
		}
	}

	private static void Mesh(Cursor b, ShapeModel m)
	{
		int major = b.Byte() >> 4;
		if (major is not (1 or 3)) throw new InvalidDataException("unknown mesh version");
		int vertices = b.Int(), faces = b.Int();
		if (vertices < 0 || faces < 0) throw new InvalidDataException("bad mesh");
		b.Skip(8 * 10 + 4 * 16 + 4); // domains, scale, boxes, closed
		for (int i = 0; i < 5; i++) if (b.Byte() != 0) b.Chunk(); // mesh settings, curvature
		int size = b.Int();
		if (size is not (1 or 2 or 4) || (long)faces * 4 * size > b.End - b.At) throw new InvalidDataException("bad mesh faces");
		var quads = new (int A, int B, int C, int D)[faces];
		int Index() { int at = b.At; b.Skip(size); return size == 1 ? b.Data[at] : size == 2 ? BitConverter.ToUInt16(b.Data, at) : BitConverter.ToInt32(b.Data, at); }
		for (int i = 0; i < faces; i++) quads[i] = (Index(), Index(), Index(), Index());
		byte[] data;
		int start = 0;
		if (major == 1)
		{
			int n = b.Count(12);
			if (n != vertices) throw new InvalidDataException("bad mesh vertices");
			data = b.Data;
			start = b.At;
		}
		else
		{
			uint length = b.UInt();
			if (length != (long)vertices * 12) throw new InvalidDataException("bad mesh vertices");
			data = Array.Empty<byte>();
			if (length > 0)
			{
				b.Skip(4); // checksum
				if (b.Byte() == 0) { data = b.Data; start = b.At; b.Skip((int)length); }
				else
				{
					var (type, packed, _) = b.Chunk();
					if (type != Anonymous || packed == null) throw new InvalidDataException("bad mesh vertices");
					// Read as it unpacks, so a damaged length can't ask for more than the data holds.
					using var zip = new ZLibStream(new MemoryStream(packed.Data, packed.At, packed.End - packed.At), CompressionMode.Decompress);
					using var all = new MemoryStream();
					byte[] part = new byte[81920];
					for (int n; all.Length < length && (n = zip.Read(part, 0, (int)Math.Min(part.Length, length - all.Length))) > 0;) all.Write(part, 0, n);
					if (all.Length != length) throw new InvalidDataException("bad mesh vertices");
					data = all.ToArray();
				}
			}
		}
		int first = m.Vertices.Count;
		for (int i = 0; i < vertices; i++)
			m.Vertices.Add(new Vec3(BitConverter.ToSingle(data, start + i * 12), BitConverter.ToSingle(data, start + i * 12 + 4), BitConverter.ToSingle(data, start + i * 12 + 8)));
		foreach (var (a, bb, c, dd) in quads)
		{
			if (Math.Max(Math.Max(a, bb), Math.Max(c, dd)) >= vertices || Math.Min(Math.Min(a, bb), Math.Min(c, dd)) < 0) continue;
			m.Triangle(first + a, first + bb, first + c);
			if (dd != c) m.Triangle(first + a, first + c, first + dd);
		}
	}

	private static void NurbsCurve(Cursor b, ShapeModel m)
	{
		b.Skip(1);
		int dim = b.Int(), rational = b.Int(), order = b.Int(), count = b.Int();
		b.Skip(8 + 48); // reserved, box
		var knots = new double[b.Count(8)];
		for (int i = 0; i < knots.Length; i++) knots[i] = b.Double();
		int width = dim + (rational != 0 ? 1 : 0);
		if (dim is < 2 or > 3 || order < 2 || knots.Length != order + count - 2) throw new InvalidDataException("bad curve");
		if (b.Count(8 * width) != count) throw new InvalidDataException("bad curve");
		var cv = new List<Vec3>();
		var weights = new double[count];
		for (int i = 0; i < count; i++)
		{
			double x = b.Double(), y = b.Double(), z = dim == 3 ? b.Double() : 0, w = rational != 0 ? b.Double() : 1;
			weights[i] = w;
			cv.Add(new Vec3(x / w, y / w, z / w));
		}
		// openNURBS leaves out the first and last knot, which don't change the curve.
		m.Polyline(ShapeReader.Curve(order - 1, knots.Prepend(knots[0]).Append(knots[^1]).ToArray(), cv, weights));
	}
}
