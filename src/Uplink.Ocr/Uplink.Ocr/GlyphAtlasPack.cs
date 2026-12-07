using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Ocr;

public sealed class GlyphAtlasPack
{
	private readonly (double Size, byte[] Json, byte[] Blob)[] _entries;

	private readonly string _label;

	[CompilerGenerated]
	private readonly IReadOnlyList<double> FontSizes__BackingField;

	private GlyphAtlasPack((double, byte[], byte[])[] entries, string label)
	{
		_entries = entries;
		_label = label;
		FontSizes__BackingField = entries.Select(((double, byte[], byte[]) e) => e.Item1).ToArray();
	}

	public static GlyphAtlasPack Load(string path)
	{
		return Read(File.ReadAllBytes(path), path);
	}

	public static GlyphAtlasPack Read(byte[] file, string label)
	{
		if (file.Length < 8 || BinaryPrimitives.ReadUInt32LittleEndian(file) != 1346847570)
		{
			throw new InvalidDataException("not a glyph atlas pack: " + label);
		}
		int num = BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(4));
		if (num != 1)
		{
			throw new InvalidDataException($"glyph atlas pack {label} is version {num}; this build reads {1}");
		}
		int num2 = BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(6));
		byte[] array;
		using (ZLibStream zLibStream = new ZLibStream(new MemoryStream(file, 8, file.Length - 8), CompressionMode.Decompress))
		{
			using MemoryStream memoryStream = new MemoryStream();
			zLibStream.CopyTo(memoryStream);
			array = memoryStream.ToArray();
		}
		(double, byte[], byte[])[] array2 = new (double, byte[], byte[])[num2];
		int num3 = 0;
		for (int i = 0; i < num2; i++)
		{
			if (num3 + 16 > array.Length)
			{
				throw new InvalidDataException($"glyph atlas pack {label} ends inside rendering {i} of {num2}");
			}
			double item = BinaryPrimitives.ReadDoubleLittleEndian(array.AsSpan(num3));
			int num4;
			int num5;
			checked
			{
				num4 = (int)BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(num3 + 8));
				num5 = (int)BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(num3 + 12));
			}
			num3 += 16;
			if (num3 + num4 + num5 > array.Length)
			{
				throw new InvalidDataException($"glyph atlas pack {label} ends inside rendering {i} of {num2}");
			}
			array2[i] = (item, array[num3..(num3 + num4)], array[(num3 + num4)..(num3 + num4 + num5)]);
			num3 += num4 + num5;
		}
		if (num3 != array.Length)
		{
			throw new InvalidDataException($"glyph atlas pack {label} has {array.Length - num3} bytes after its last rendering");
		}
		return new GlyphAtlasPack(array2, label);
	}

	public double? SizeFor(double scale)
	{
		if (_entries.Length == 0)
		{
			return null;
		}
		double want = 11.0 * scale;
		(double, byte[], byte[]) tuple = _entries.MinBy(((double Size, byte[] Json, byte[] Blob) e) => Math.Abs(e.Size - want));
		if (!(Math.Abs(tuple.Item1 - want) <= 0.5))
		{
			return null;
		}
		return tuple.Item1;
	}

	public GlyphAtlas? For(double scale, double pitch)
	{
		double? num = SizeFor(scale);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			return Build(valueOrDefault, scale, pitch);
		}
		return null;
	}

	public IReadOnlyList<GlyphAtlas> Around(double scale, double pitch)
	{
		double? num = SizeFor(scale);
		if (num.HasValue)
		{
			double nearest = num.GetValueOrDefault();
			double want = 11.0 * scale;
			return (from e in _entries
				select e.Size into size
				where Math.Abs(size - nearest) <= 0.500000001
				orderby Math.Abs(size - want)
				select Build(size, scale, pitch)).ToArray();
		}
		return Array.Empty<GlyphAtlas>();
	}

	private GlyphAtlas Build(double size, double scale, double pitch)
	{
		(double, byte[], byte[]) tuple = _entries.First(((double Size, byte[] Json, byte[] Blob) x) => x.Size == size);
		return GlyphAtlas.FromPackEntry(tuple.Item3, Encoding.UTF8.GetString(tuple.Item2), _label + " (" + size.ToString(CultureInfo.InvariantCulture) + " px)", scale).WithPitch(pitch);
	}
}
