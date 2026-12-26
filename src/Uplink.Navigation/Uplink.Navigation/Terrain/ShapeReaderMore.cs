using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>More kinds of 3D file for <see cref="ShapeReader"/>: .ply, .glb / .gltf, .3mf, .off and .las.</summary>
internal static class ShapeReaderMore
{
	private static double D(string s) => double.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
	private static string[] Words(string s) => s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

	public static ShapeModel Ply(byte[] d)
	{
		var m = new ShapeModel();
		int at = 0;
		string Line()
		{
			int from = at;
			while (at < d.Length && d[at] != '\n') at++;
			string s = Encoding.ASCII.GetString(d, from, at - from).TrimEnd('\r');
			at++;
			return s;
		}
		if (Line().Trim() != "ply") throw new InvalidDataException("that isn't a PLY file");
		string format = "";
		var elements = new List<(string Name, long Count, List<(string Name, string Type, string? CountType)> Props)>();
		var head = new StringBuilder();
		while (true)
		{
			if (at >= d.Length) throw new EndOfStreamException();
			string line = Line();
			head.Append(line).Append('\n');
			string[] p = Words(line);
			if (p.Length == 0) continue;
			if (p[0] == "end_header") break;
			if (p[0] == "format" && p.Length > 1) format = p[1];
			else if (p[0] == "element" && p.Length > 2) elements.Add((p[1], long.Parse(p[2], CultureInfo.InvariantCulture), new()));
			else if (p[0] == "property" && elements.Count > 0) elements[^1].Props.Add(p[1] == "list" ? (p[4], p[3], p[2]) : (p[2], p[1], null));
		}
		m.ReadHeader(head.ToString());
		bool ascii = format == "ascii", big = format == "binary_big_endian";
		string[] words = Array.Empty<string>();
		int word = 0;
		double Next(string type)
		{
			if (ascii)
			{
				while (word >= words.Length) { if (at >= d.Length) throw new EndOfStreamException(); words = Words(Line()); word = 0; }
				return D(words[word++]);
			}
			int size = type switch { "char" or "uchar" or "int8" or "uint8" => 1, "short" or "ushort" or "int16" or "uint16" => 2, "double" or "float64" => 8, _ => 4 };
			if (at + size > d.Length) throw new EndOfStreamException();
			Span<byte> b = stackalloc byte[8];
			d.AsSpan(at, size).CopyTo(b);
			at += size;
			if (big) b[..size].Reverse();
			return type switch
			{
				"char" or "int8" => (sbyte)b[0], "uchar" or "uint8" => b[0],
				"short" or "int16" => BitConverter.ToInt16(b), "ushort" or "uint16" => BitConverter.ToUInt16(b),
				"int" or "int32" => BitConverter.ToInt32(b), "uint" or "uint32" => BitConverter.ToUInt32(b),
				"double" or "float64" => BitConverter.ToDouble(b), _ => BitConverter.ToSingle(b)
			};
		}
		foreach (var (name, count, props) in elements)
			for (long i = 0; i < count; i++)
			{
				double x = 0, y = 0, z = 0;
				foreach (var (prop, type, countType) in props)
				{
					if (countType != null)
					{
						int n = (int)Next(countType);
						if (n < 0 || n > d.Length) throw new InvalidDataException("bad PLY");
						var f = new List<int>();
						for (int k = 0; k < n; k++) f.Add((int)Next(type));
						if (name == "face" && prop.StartsWith("vert", StringComparison.Ordinal)) for (int k = 2; k < f.Count; k++) m.Triangle(f[0], f[k - 1], f[k]);
						continue;
					}
					double v = Next(type);
					if (prop == "x") x = v; else if (prop == "y") y = v; else if (prop == "z") z = v;
				}
				if (name == "vertex") m.Vertices.Add(new Vec3(x, y, z));
				if (ascii && props.Count == 0) Line();
			}
		if (m.Faces.Count == 0) m.Points.AddRange(m.Vertices);
		return m;
	}

	public static ShapeModel Off(string text)
	{
		var m = new ShapeModel();
		var w = text.Split('\n').Select(l => l.Split('#')[0]).SelectMany(Words).ToList();
		int at = w.Count > 0 && w[0].EndsWith("OFF", StringComparison.Ordinal) ? 1 : 0;
		int vertices = int.Parse(w[at++], CultureInfo.InvariantCulture), faces = int.Parse(w[at++], CultureInfo.InvariantCulture);
		at++;
		for (int i = 0; i < vertices; i++, at += 3) m.Vertices.Add(new Vec3(D(w[at]), D(w[at + 1]), D(w[at + 2])));
		for (int i = 0; i < faces; i++)
		{
			int n = int.Parse(w[at++], CultureInfo.InvariantCulture);
			int[] f = w.GetRange(at, n).Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
			at += n;
			for (int k = 2; k < n; k++) m.Triangle(f[0], f[k - 1], f[k]);
		}
		return m;
	}

	/// <summary>Survey points (LAS; not the packed LAZ kind).</summary>
	public static ShapeModel Las(byte[] d)
	{
		if (d.Length < 227 || Encoding.ASCII.GetString(d, 0, 4) != "LASF") throw new InvalidDataException("that isn't a LAS file");
		if ((d[104] & 0x80) != 0) throw new InvalidDataException("packed LAS (LAZ) can't be read - save it as plain .las");
		var m = new ShapeModel { UnitM = 1 };
		uint from = BitConverter.ToUInt32(d, 96);
		int size = BitConverter.ToUInt16(d, 105);
		if (size < 12 || from >= d.Length) throw new InvalidDataException("bad LAS");
		double[] k = Enumerable.Range(0, 6).Select(i => BitConverter.ToDouble(d, 131 + i * 8)).ToArray();
		long count = (d.Length - from) / size;
		long said = BitConverter.ToUInt32(d, 107);
		if (said > 0) count = Math.Min(count, said);
		for (long i = 0; i < count; i++)
		{
			int p = (int)(from + i * size);
			m.Points.Add(new Vec3(BitConverter.ToInt32(d, p) * k[0] + k[3], BitConverter.ToInt32(d, p + 4) * k[1] + k[4], BitConverter.ToInt32(d, p + 8) * k[2] + k[5]));
		}
		Middle(m, "survey");
		return m;
	}

	/// <summary>Survey files count from far away: moves them so their middle is 0,0 and their lowest point 0.</summary>
	private static void Middle(ShapeModel m, string what)
	{
		if (m.Points.Count == 0) return;
		double x = m.Points.Average(p => p.X), y = m.Points.Average(p => p.Y), z = m.Points.Min(p => p.Z);
		if (Math.Abs(x) < 50000 && Math.Abs(y) < 50000) return;
		for (int i = 0; i < m.Points.Count; i++) m.Points[i] = new Vec3(m.Points[i].X - x, m.Points[i].Y - y, m.Points[i].Z - z);
		m.Notes.Add($"Moved from its {what} coordinates so it sits at 0,0,0.");
	}

	/// <summary>3MF: a zip with the model as XML. Parts are placed where the file's build list puts them.</summary>
	public static ShapeModel ThreeMf(byte[] d)
	{
		using var zip = new ZipArchive(new MemoryStream(d), ZipArchiveMode.Read);
		ZipArchiveEntry entry = zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(".model", StringComparison.OrdinalIgnoreCase)) ?? throw new InvalidDataException("there's no model in that 3MF");
		if (entry.Length > ShapeReader.MaxBytes) throw new InvalidDataException("the model in it is over 300 MB");
		var m = new ShapeModel();
		var parts = new Dictionary<string, (List<Vec3> V, List<(int, int, int)> F, List<(string Id, double[]? At)> Inside)>();
		var build = new List<(string Id, double[]? At)>();
		static double[]? Place(string? s) => s == null ? null : Words(s).Select(D).ToArray() is { Length: 12 } t ? t : null;
		using (Stream s = entry.Open())
		using (var x = XmlReader.Create(s, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
		{
			string id = "";
			while (x.Read())
			{
				if (x.NodeType != XmlNodeType.Element) continue;
				string A(string name) => x.GetAttribute(name) ?? "0";
				switch (x.LocalName)
				{
					case "model": m.UnitM = x.GetAttribute("unit") switch { "micron" => 1e-6, "centimeter" => 0.01, "inch" => 0.0254, "foot" => 0.3048, "meter" => 1, _ => 0.001 }; break;
					case "object": id = A("id"); parts[id] = (new(), new(), new()); break;
					case "vertex" when parts.ContainsKey(id): parts[id].V.Add(new Vec3(D(A("x")), D(A("y")), D(A("z")))); break;
					case "triangle" when parts.ContainsKey(id): parts[id].F.Add((int.Parse(A("v1")), int.Parse(A("v2")), int.Parse(A("v3")))); break;
					case "component" when parts.ContainsKey(id): parts[id].Inside.Add((A("objectid"), Place(x.GetAttribute("transform")))); break;
					case "item": build.Add((A("objectid"), Place(x.GetAttribute("transform")))); break;
				}
			}
		}
		int budget = 2000;
		void Put(string id, Func<Vec3, Vec3> to, int deep)
		{
			if (deep > 8 || --budget < 0 || !parts.TryGetValue(id, out var p)) return;
			int from = m.Vertices.Count;
			m.Vertices.AddRange(p.V.Select(to));
			foreach (var (a, b, c) in p.F) if (a >= 0 && b >= 0 && c >= 0) m.Triangle(from + a, from + b, from + c);
			foreach (var (inner, at) in p.Inside) Put(inner, v => to(Moved(v, at)), deep + 1);
		}
		static Vec3 Moved(Vec3 v, double[]? t) => t == null ? v : new Vec3(v.X * t[0] + v.Y * t[3] + v.Z * t[6] + t[9], v.X * t[1] + v.Y * t[4] + v.Z * t[7] + t[10], v.X * t[2] + v.Y * t[5] + v.Z * t[8] + t[11]);
		foreach (var (id, at) in build.Count > 0 ? build : parts.Keys.Select(k => (k, (double[]?)null)).ToList()) Put(id, v => Moved(v, at), 0);
		return m;
	}

	/// <summary>glTF, one file (.glb), or .gltf with its data inside it. Turned from its Y up to Z up.</summary>
	public static ShapeModel Gltf(byte[] d)
	{
		byte[] json = d;
		byte[]? inside = null;
		if (d.Length > 20 && BitConverter.ToUInt32(d, 0) == 0x46546C67)
		{
			long at = 12;
			while (at + 8 <= d.Length)
			{
				long n = BitConverter.ToUInt32(d, (int)at);
				uint type = BitConverter.ToUInt32(d, (int)at + 4);
				if (at + 8 + n > d.Length) throw new EndOfStreamException();
				byte[] part = d.AsSpan((int)at + 8, (int)n).ToArray();
				if (type == 0x4E4F534A) json = part; else if (type == 0x004E4942) inside = part;
				at += 8 + n;
			}
		}
		JsonDocument doc;
		try { doc = JsonDocument.Parse(json); }
		catch (JsonException) { throw new InvalidDataException("that isn't a glTF file"); }
		using (doc)
		{
			JsonElement root = doc.RootElement;
			if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("that isn't a glTF file");
			var m = new ShapeModel { UnitM = 1 };
			if (root.TryGetProperty("asset", out var asset) && asset.TryGetProperty("extras", out var ex) && ex.ValueKind == JsonValueKind.Object && ex.TryGetProperty("terrain", out var note) && note.ValueKind == JsonValueKind.String) m.ReadHeader(note.GetString()!);
			static JsonElement[] List(JsonElement e, string name) => e.TryGetProperty(name, out var l) && l.ValueKind == JsonValueKind.Array ? l.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
			static int I(JsonElement e, string name, int other = 0) => e.TryGetProperty(name, out var v) ? v.GetInt32() : other;
			var buffers = List(root, "buffers").Select((b, i) =>
			{
				if (!b.TryGetProperty("uri", out var uri)) return inside;
				string u = uri.GetString() ?? "";
				int comma = u.IndexOf(',');
				return u.StartsWith("data:", StringComparison.Ordinal) && comma > 0 ? Convert.FromBase64String(u[(comma + 1)..]) : null;
			}).ToArray();
			if (buffers.Any(b => b == null)) throw new InvalidDataException("its data is in other files - save it as one .glb file");
			var views = List(root, "bufferViews");
			var accessors = List(root, "accessors");
			double[][] Values(int accessor, int width)
			{
				JsonElement a = accessors[accessor];
				if (!a.TryGetProperty("bufferView", out var bv)) throw new InvalidDataException("it's packed (Draco or sparse) - save it without compression");
				JsonElement view = views[bv.GetInt32()];
				byte[] data = buffers[I(view, "buffer")]!;
				int type = I(a, "componentType"), size = type switch { 5120 or 5121 => 1, 5122 or 5123 => 2, _ => 4 }, count = I(a, "count");
				int from = I(view, "byteOffset") + I(a, "byteOffset"), step = I(view, "byteStride", size * width);
				if (count < 0 || step <= 0 || from < 0 || (count > 0 && from + (long)(count - 1) * step + size * width > data.Length)) throw new EndOfStreamException();
				var made = new double[count][];
				for (int i = 0; i < count; i++)
				{
					made[i] = new double[width];
					for (int k = 0; k < width; k++)
					{
						int p = from + i * step + k * size;
						made[i][k] = type switch { 5121 => data[p], 5120 => (sbyte)data[p], 5122 => BitConverter.ToInt16(data, p), 5123 => BitConverter.ToUInt16(data, p), 5125 => BitConverter.ToUInt32(data, p), _ => BitConverter.ToSingle(data, p) };
					}
				}
				return made;
			}
			var nodes = List(root, "nodes");
			var meshes = List(root, "meshes");
			int budget = 5000;
			void Mesh(int mesh, Func<Vec3, Vec3> to)
			{
				foreach (JsonElement part in List(meshes[mesh], "primitives"))
				{
					if (!part.TryGetProperty("attributes", out var at) || !at.TryGetProperty("POSITION", out var pos)) continue;
					var v = Values(pos.GetInt32(), 3).Select(p => to(new Vec3(p[0], p[1], p[2]))).Select(p => new Vec3(p.X, -p.Z, p.Y)).ToList();
					int[] i = part.TryGetProperty("indices", out var ix) ? Values(ix.GetInt32(), 1).Select(x => (int)x[0]).ToArray() : Enumerable.Range(0, v.Count).ToArray();
					int mode = I(part, "mode", 4), from = m.Vertices.Count;
					if (i.Any(k => k < 0 || k >= v.Count)) throw new InvalidDataException("bad glTF");
					if (mode == 0) m.Points.AddRange(i.Select(k => v[k]));
					else if (mode == 1) for (int k = 1; k < i.Length; k += 2) m.Lines.Add((v[i[k - 1]], v[i[k]]));
					else if (mode is 2 or 3) m.Polyline(i.Select(k => v[k]).ToList(), mode == 2);
					else
					{
						m.Vertices.AddRange(v);
						if (mode == 4) for (int k = 2; k < i.Length; k += 3) m.Triangle(from + i[k - 2], from + i[k - 1], from + i[k]);
						else for (int k = 2; k < i.Length; k++) m.Triangle(from + (mode == 6 ? i[0] : i[k - 2]), from + i[k - 1], from + i[k]);
					}
				}
			}
			void Node(int n, Func<Vec3, Vec3> to, int deep)
			{
				if (deep > 32 || --budget < 0) return;
				JsonElement e = nodes[n];
				double[] V(string name, params double[] other) => e.TryGetProperty(name, out var a) && a.ValueKind == JsonValueKind.Array && a.GetArrayLength() == other.Length ? a.EnumerateArray().Select(x => x.GetDouble()).ToArray() : other;
				Func<Vec3, Vec3> here;
				if (e.TryGetProperty("matrix", out _))
				{
					double[] t = V("matrix", 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1);
					here = p => to(new Vec3(p.X * t[0] + p.Y * t[4] + p.Z * t[8] + t[12], p.X * t[1] + p.Y * t[5] + p.Z * t[9] + t[13], p.X * t[2] + p.Y * t[6] + p.Z * t[10] + t[14]));
				}
				else
				{
					double[] t = V("translation", 0, 0, 0), q = V("rotation", 0, 0, 0, 1), s = V("scale", 1, 1, 1);
					here = p =>
					{
						double x = p.X * s[0], y = p.Y * s[1], z = p.Z * s[2];
						double a = 2 * (q[1] * z - q[2] * y), b = 2 * (q[2] * x - q[0] * z), c = 2 * (q[0] * y - q[1] * x);
						return to(new Vec3(x + q[3] * a + q[1] * c - q[2] * b + t[0], y + q[3] * b + q[2] * a - q[0] * c + t[1], z + q[3] * c + q[0] * b - q[1] * a + t[2]));
					};
				}
				if (e.TryGetProperty("mesh", out var mesh)) Mesh(mesh.GetInt32(), here);
				foreach (JsonElement child in List(e, "children")) Node(child.GetInt32(), here, deep + 1);
			}
			var scenes = List(root, "scenes");
			if (scenes.Length > 0) foreach (JsonElement n in List(scenes[I(root, "scene")], "nodes")) Node(n.GetInt32(), p => p, 0);
			else for (int i = 0; i < meshes.Length; i++) Mesh(i, p => p);
			return m;
		}
	}
}
