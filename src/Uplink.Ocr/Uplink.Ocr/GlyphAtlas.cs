using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Ocr;

public sealed class GlyphAtlas
{
	public int Width { get; }

	public int Height { get; }

	public float[] Alpha { get; }

	public IReadOnlyDictionary<char, GlyphMetrics> Glyphs { get; }

	public int Advance { get; }

	public double LetterSpacing { get; }

	public double Pitch => (double)Advance + LetterSpacing;

	public double FontSize { get; }

	public FontGeometry Geometry { get; }

	private GlyphAtlas(int w, int h, float[] alpha, Dictionary<char, GlyphMetrics> glyphs, int advance, double spacing, double fontSize, FontGeometry geometry)
	{
		Width = w;
		Height = h;
		Alpha = alpha;
		Glyphs = glyphs;
		Advance = advance;
		LetterSpacing = spacing;
		FontSize = fontSize;
		Geometry = geometry;
	}

	public static GlyphAtlas Load(string blobPath, string jsonPath, FontGeometry? geometry = null)
	{
		return Load(blobPath, jsonPath, (AtlasJson _) => geometry);
	}

	internal static GlyphAtlas FromPackEntry(byte[] blob, string json, string label, double scale)
	{
		return FromData(blob, json, label, (AtlasJson meta) => FontGeometry.ForScale(scale, Ascent(meta)));
	}

	private static int Ascent(AtlasJson meta)
	{
		return meta.Glyphs.Values.Where((GlyphMetrics g) => g.Width > 0).Max((GlyphMetrics g) => g.BearingY);
	}

	private static GlyphAtlas Load(string blobPath, string jsonPath, Func<AtlasJson, FontGeometry?> geometryFor)
	{
		return FromData(File.ReadAllBytes(blobPath), File.ReadAllText(jsonPath), blobPath, geometryFor);
	}

	private static GlyphAtlas FromData(byte[] blob, string json, string label, Func<AtlasJson, FontGeometry?> geometryFor)
	{
		AtlasJson atlasJson = JsonSerializer.Deserialize(json, AtlasJsonContext.Default.AtlasJson) ?? throw new InvalidDataException("cannot read atlas metrics: " + label);
		int[] array = atlasJson.Glyphs.Values.Select((GlyphMetrics g) => g.Advance).Distinct().ToArray();
		if (array.Length != 1)
		{
			throw new InvalidDataException("atlas font is not monospace, advances = [" + string.Join(", ", array) + "]; the fixed-pitch slot grid depends on a single advance");
		}
		Dictionary<char, GlyphMetrics> dictionary = new Dictionary<char, GlyphMetrics>();
		foreach (var (text2, glyphMetrics2) in atlasJson.Glyphs)
		{
			if (text2.Length == 1 && glyphMetrics2.Width > 0)
			{
				dictionary[text2[0]] = glyphMetrics2;
			}
		}
		(int w, int h, byte[] gray) tuple = ReadBlob(blob, label);
		int item = tuple.w;
		int item2 = tuple.h;
		byte[] item3 = tuple.gray;
		float[] array2 = new float[item3.Length];
		for (int num = 0; num < item3.Length; num++)
		{
			array2[num] = (255f - (float)(int)item3[num]) / 255f;
		}
		FontGeometry fontGeometry = geometryFor(atlasJson);
		if ((object)fontGeometry == null && !IsReference(atlasJson.FontSize, (double)array[0] + atlasJson.LetterSpacing))
		{
			throw new InvalidDataException($"atlas {label} is {atlasJson.FontSize.ToString(CultureInfo.InvariantCulture)} px " + "and no geometry was given for it; only the 11 px reference rendering has a default");
		}
		return new GlyphAtlas(item, item2, array2, dictionary, array[0], atlasJson.LetterSpacing, atlasJson.FontSize, fontGeometry ?? FontGeometry.Reference);
	}

	private static bool IsReference(double fontSize, double pitch)
	{
		if (Math.Abs(fontSize - 11.0) < 1E-09)
		{
			return Math.Abs(pitch - 7.5) < 1E-09;
		}
		return false;
	}

	private static (int w, int h, byte[] gray) ReadBlob(byte[] bytes, string path)
	{
		if (bytes.Length < 8 || BinaryPrimitives.ReadUInt32LittleEndian(bytes) != 1095189330)
		{
			throw new InvalidDataException("not a glyph atlas blob: " + path);
		}
		int num = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(4));
		int num2 = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(6));
		int num3 = 8 + num * num2;
		if (bytes.Length != num3)
		{
			throw new InvalidDataException($"atlas blob {path} is {bytes.Length} bytes, expected {num3} for {num}x{num2}");
		}
		return (w: num, h: num2, gray: bytes[8..]);
	}

	public GlyphAtlas WithPitch(double pitch)
	{
		if (!(pitch > (double)Advance))
		{
			throw new ArgumentOutOfRangeException("pitch", pitch, $"a pitch has to be wider than the glyph advance of {Advance} px");
		}
		return new GlyphAtlas(Width, Height, Alpha, new Dictionary<char, GlyphMetrics>(Glyphs), Advance, pitch - (double)Advance, FontSize, Geometry);
	}

	public bool Has(char c)
	{
		return Glyphs.ContainsKey(c);
	}

	public void Place(char c, int baseline, int cellH, int cellW, int pad, float[] cell)
	{
		Array.Clear(cell, 0, cell.Length);
		if (!Glyphs.TryGetValue(c, out GlyphMetrics value))
		{
			return;
		}
		int num = baseline - value.BearingY;
		int num2 = pad + value.BearingX;
		int num3 = Math.Max(0, -num);
		int num4 = Math.Max(0, -num2);
		int num5 = Math.Min(value.Height, cellH - num);
		int num6 = Math.Min(value.Width, cellW - num2);
		for (int i = num3; i < num5; i++)
		{
			int num7 = (value.Y + i) * Width + value.X + num4;
			int num8 = (num + i) * cellW + num2 + num4;
			for (int j = num4; j < num6; j++)
			{
				cell[num8++] = Alpha[num7++];
			}
		}
	}
}
