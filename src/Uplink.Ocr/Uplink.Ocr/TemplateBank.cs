using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Uplink.Ocr;

public sealed class TemplateBank
{
	[CompilerGenerated]
	private readonly int Baseline__BackingField;

	private readonly float[][] _glyph;

	private readonly float[][] _shadow;

	public int CellH { get; }

	public int CellW { get; }

	public int Pad { get; }

	public int ShadowDx { get; }

	public int ShadowDy { get; }

	public char[] Chars { get; }

	public int CellSize => CellH * CellW;

	public TemplateBank(GlyphAtlas atlas, IEnumerable<char> charset, int baseline)
	{
		FontGeometry geometry = atlas.Geometry;
		CellH = geometry.CellHeight;
		CellW = geometry.CellWidth;
		Pad = geometry.Pad;
		ShadowDx = geometry.ShadowDx;
		ShadowDy = geometry.ShadowDy;
		Baseline__BackingField = baseline;
		List<char> list = new List<char> { ' ' };
		foreach (char item in charset)
		{
			if (item != ' ' && !list.Contains(item))
			{
				if (!atlas.Has(item))
				{
					throw new ArgumentException($"charset character '{item}' has no glyph in the atlas");
				}
				list.Add(item);
			}
		}
		Chars = list.ToArray();
		_glyph = new float[8][];
		_shadow = new float[8][];
		float[] array = new float[CellSize];
		float[] array2 = new float[CellSize];
		for (int i = 0; i < 8; i++)
		{
			float frac = (float)i / 8f;
			float[] array3 = new float[Chars.Length * CellSize];
			float[] array4 = new float[Chars.Length * CellSize];
			for (int j = 0; j < Chars.Length; j++)
			{
				int num = j * CellSize;
				if (Chars[j] != ' ')
				{
					atlas.Place(Chars[j], baseline, CellH, CellW, Pad, array);
					SubpixelShift(array, frac, array2);
					Array.Copy(array2, 0, array3, num, CellSize);
					ShadowOf(array2, array4, num);
				}
			}
			_glyph[i] = array3;
			_shadow[i] = array4;
		}
	}

	public int PhaseIndex(double frac)
	{
		frac -= Math.Floor(frac);
		return ((int)Math.Round(frac * 8.0) % 8 + 8) % 8;
	}

	public float[] GlyphMasks(int phase)
	{
		return _glyph[phase];
	}

	public float[] ShadowMasks(int phase)
	{
		return _shadow[phase];
	}

	private void SubpixelShift(float[] src, float frac, float[] dst)
	{
		if (frac <= 1E-06f)
		{
			Array.Copy(src, dst, src.Length);
			return;
		}
		for (int i = 0; i < CellH; i++)
		{
			int num = i * CellW;
			dst[num] = (1f - frac) * src[num];
			for (int j = 1; j < CellW; j++)
			{
				dst[num + j] = (1f - frac) * src[num + j] + frac * src[num + j - 1];
			}
		}
	}

	private void ShadowOf(float[] glyph, float[] dst, int dstOffset)
	{
		for (int i = ShadowDy; i < CellH; i++)
		{
			for (int j = ShadowDx; j < CellW; j++)
			{
				dst[dstOffset + i * CellW + j] = glyph[(i - ShadowDy) * CellW + (j - ShadowDx)];
			}
		}
	}
}
