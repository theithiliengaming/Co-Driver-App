using System;
using System.Text;

namespace Uplink.Ocr;

public sealed class SlotScorer
{
	private readonly TemplateBank _bank;

	private readonly float _shadowAlpha;

	private readonly int _advance;

	private readonly double _pitch;

	private float[] _scores = Array.Empty<float>();

	private readonly float[] _window;

	private readonly float[] _bgWindow;

	public int SlotCount { get; private set; }

	public int CharCount => _bank.Chars.Length;

	public float[] Scores => _scores;

	public SlotScorer(GlyphAtlas atlas, TemplateBank bank, float shadowAlpha = 0.9f)
	{
		_bank = bank;
		_shadowAlpha = shadowAlpha;
		_advance = atlas.Advance;
		_pitch = atlas.Pitch;
		_window = new float[bank.CellSize];
		_bgWindow = new float[bank.CellSize];
	}

	public int CountSlots(int width, double x0)
	{
		int i;
		for (i = 0; x0 + _pitch * (double)i + (double)_advance <= (double)(width + 1); i++)
		{
		}
		return i;
	}

	public void Compute(LineImage line, double x0)
	{
		int width = line.Width;
		int height = line.Height;
		SlotCount = CountSlots(width, x0);
		int charCount = CharCount;
		if (_scores.Length < SlotCount * charCount)
		{
			_scores = new float[SlotCount * charCount];
		}
		int cellSize = _bank.CellSize;
		for (int i = 0; i < SlotCount; i++)
		{
			double num = x0 + _pitch * (double)i;
			int num2 = (int)Math.Floor(num);
			int phase = _bank.PhaseIndex(num - (double)num2);
			int xStart = num2 - _bank.Pad;
			GatherWindow(line.Luma, width, height, xStart, _window, _bank.CellH, _bank.CellW);
			GatherWindow(line.Background, width, height, xStart, _bgWindow, _bank.CellH, _bank.CellW);
			float[] array = _bank.GlyphMasks(phase);
			float[] array2 = _bank.ShadowMasks(phase);
			int num3 = i * charCount;
			for (int j = 0; j < charCount; j++)
			{
				_scores[num3 + j] = 0f - Distance(array.AsSpan(j * cellSize, cellSize), array2.AsSpan(j * cellSize, cellSize), _bgWindow.AsSpan(0, cellSize), _window.AsSpan(0, cellSize), _shadowAlpha);
			}
		}
	}

	private static void GatherWindow(float[] src, int w, int h, int xStart, float[] dst, int cellH, int cellW)
	{
		for (int i = 0; i < cellH; i++)
		{
			int num = ((i < h) ? i : (h - 1)) * w;
			int num2 = i * cellW;
			for (int j = 0; j < cellW; j++)
			{
				int num3 = xStart + j;
				if (num3 < 0)
				{
					num3 = 0;
				}
				else if (num3 >= w)
				{
					num3 = w - 1;
				}
				dst[num2 + j] = src[num + num3];
			}
		}
	}

	public string DecodeGreedy()
	{
		int charCount = CharCount;
		StringBuilder stringBuilder = new StringBuilder(SlotCount);
		for (int i = 0; i < SlotCount; i++)
		{
			int num = 0;
			float num2 = -1f / 0f;
			int num3 = i * charCount;
			for (int j = 0; j < charCount; j++)
			{
				if (_scores[num3 + j] > num2)
				{
					num2 = _scores[num3 + j];
					num = j;
				}
			}
			stringBuilder.Append(_bank.Chars[num]);
		}
		return stringBuilder.ToString();
	}

	/// <summary>
	/// Squared difference between a window and a glyph drawn over its background with its shadow:
	/// sum of (255*g + (1-g)*bg*(1 - a*sh) - w)^2. SIMD over the cell (8 or 16 floats at a time), scalar tail.
	/// </summary>
	private static float Distance(ReadOnlySpan<float> glyph, ReadOnlySpan<float> shadow, ReadOnlySpan<float> background, ReadOnlySpan<float> window, float shadowAlpha)
	{
		int n = glyph.Length;
		int k = 0;
		float sum = 0f;
		if (System.Numerics.Vector.IsHardwareAccelerated && n >= System.Numerics.Vector<float>.Count)
		{
			var acc = System.Numerics.Vector<float>.Zero;
			var one = System.Numerics.Vector<float>.One;
			var white = new System.Numerics.Vector<float>(255f);
			var alpha = new System.Numerics.Vector<float>(shadowAlpha);
			ReadOnlySpan<System.Numerics.Vector<float>> g = System.Runtime.InteropServices.MemoryMarshal.Cast<float, System.Numerics.Vector<float>>(glyph);
			ReadOnlySpan<System.Numerics.Vector<float>> sh = System.Runtime.InteropServices.MemoryMarshal.Cast<float, System.Numerics.Vector<float>>(shadow);
			ReadOnlySpan<System.Numerics.Vector<float>> bg = System.Runtime.InteropServices.MemoryMarshal.Cast<float, System.Numerics.Vector<float>>(background);
			ReadOnlySpan<System.Numerics.Vector<float>> w = System.Runtime.InteropServices.MemoryMarshal.Cast<float, System.Numerics.Vector<float>>(window);
			for (int v = 0; v < g.Length; v++)
			{
				var gv = g[v];
				var d = white * gv + (one - gv) * (bg[v] * (one - alpha * sh[v])) - w[v];
				acc += d * d;
			}
			sum = System.Numerics.Vector.Sum(acc);
			k = g.Length * System.Numerics.Vector<float>.Count;
		}
		for (; k < n; k++)
		{
			float gk = glyph[k];
			float d = 255f * gk + (1f - gk) * (background[k] * (1f - shadowAlpha * shadow[k])) - window[k];
			sum += d * d;
		}
		return sum;
	}
}
