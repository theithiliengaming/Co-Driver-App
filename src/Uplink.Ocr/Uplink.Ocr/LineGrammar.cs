using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Uplink.Ocr;

public sealed class LineGrammar
{
	private readonly int[][] _allowed;

	private readonly bool[] _skippable;

	private readonly float[] _penalty;

	private readonly int[] _tokenOf;

	private readonly string[] _tokenNames;

	private readonly bool[] _isFree;

	private readonly int[][] _closure;

	public string Tag { get; }

	public char[] Chars { get; }

	public int NodeCount { get; }

	public int MinSlots { get; }

	public int MaxSlots => NodeCount;

	public LineGrammar(IEnumerable<Token> tokens, char[] chars, string tag = "")
	{
		Tag = tag;
		Chars = chars;
		Dictionary<char, int> index = new Dictionary<char, int>();
		for (int i = 0; i < chars.Length; i++)
		{
			index[chars[i]] = i;
		}
		List<int[]> list = new List<int[]>();
		List<bool> list2 = new List<bool>();
		List<float> list3 = new List<float>();
		List<int> list4 = new List<int>();
		List<string> list5 = new List<string>();
		List<bool> list6 = new List<bool>();
		int num = 0;
		foreach (Token token in tokens)
		{
			list5.Add(token.Name ?? "");
			if (!(token is Lit lit))
			{
				if (!(token is Rep { Chars: var chars2 } rep))
				{
					if (!(token is Free free))
					{
						throw new ArgumentException("unknown token type " + token.GetType().Name);
					}
					for (int j = 0; j < free.Hi; j++)
					{
						list.Add(null);
						list2.Add(j >= free.Lo);
						list3.Add(free.Penalty);
						list4.Add(num);
						list6.Add(item: true);
					}
				}
				else
				{
					int[] array = (from key in chars2.Where(index.ContainsKey)
						select index[key]).ToArray();
					if (array.Length == 0)
					{
						throw new ArgumentException($"grammar '{tag}' repeat class \"{rep.Chars}\" has no characters in the charset");
					}
					for (int num2 = 0; num2 < rep.Hi; num2++)
					{
						list.Add(array);
						list2.Add(num2 >= rep.Lo);
						list3.Add(0f);
						list4.Add(num);
						list6.Add(item: false);
					}
				}
			}
			else
			{
				string text = lit.Text;
				foreach (char c in text)
				{
					if (!index.TryGetValue(c, out var value))
					{
						throw new ArgumentException($"grammar '{tag}' literal needs character '{c}' which is not in the charset");
					}
					list.Add(new int[1] { value });
					list2.Add(item: false);
					list3.Add(0f);
					list4.Add(num);
					list6.Add(item: false);
				}
			}
			num++;
		}
		NodeCount = list.Count;
		_allowed = list.Select((int[] a) => a).ToArray();
		_skippable = list2.ToArray();
		_penalty = list3.ToArray();
		_tokenOf = list4.ToArray();
		_tokenNames = list5.ToArray();
		_isFree = list6.ToArray();
		MinSlots = _skippable.Count((bool s) => !s);
		_closure = new int[NodeCount + 1][];
		List<int> list7 = new List<int>();
		for (int num4 = 0; num4 <= NodeCount; num4++)
		{
			list7.Clear();
			int num5 = num4;
			while (true)
			{
				list7.Add(num5);
				if (num5 >= NodeCount || !_skippable[num5])
				{
					break;
				}
				num5++;
			}
			_closure[num4] = list7.ToArray();
		}
	}

	public static void Normalise(float[] scores, int slots, int nChars)
	{
		double num = 0.0;
		for (int i = 0; i < slots; i++)
		{
			int num2 = i * nChars;
			float num3 = -1f / 0f;
			float num4 = -1f / 0f;
			for (int j = 0; j < nChars; j++)
			{
				float num5 = scores[num2 + j];
				if (num5 > num3)
				{
					num4 = num3;
					num3 = num5;
				}
				else if (num5 > num4)
				{
					num4 = num5;
				}
			}
			for (int k = 0; k < nChars; k++)
			{
				scores[num2 + k] -= num3;
			}
			if (!float.IsNegativeInfinity(num4))
			{
				num += (double)(num3 - num4);
			}
		}
		float num6 = ((slots > 0) ? ((float)(num / (double)slots)) : 0f);
		if (num6 > 1E-09f)
		{
			for (int l = 0; l < slots * nChars; l++)
			{
				scores[l] /= num6;
			}
		}
	}

	public bool TryDecode(float[] normalised, int slots, int nChars, out ParseResult result)
	{
		result = null;
		if (slots < MinSlots || slots > MaxSlots)
		{
			return false;
		}
		int nodeCount = NodeCount;
		float[] array = new float[nodeCount + 1];
		float[] array2 = new float[nodeCount + 1];
		int[] array3 = new int[(slots + 1) * (nodeCount + 1)];
		int[] array4 = new int[(slots + 1) * (nodeCount + 1)];
		for (int i = 0; i <= nodeCount; i++)
		{
			array[i] = -1E+18f;
		}
		int[] array5 = _closure[0];
		foreach (int num in array5)
		{
			array[num] = 0f;
		}
		float[] array6 = new float[nodeCount];
		int[] array7 = new int[nodeCount];
		for (int k = 0; k < slots; k++)
		{
			int num2 = k * nChars;
			int num3 = 0;
			float num4 = -1f / 0f;
			for (int l = 0; l < nChars; l++)
			{
				if (normalised[num2 + l] > num4)
				{
					num4 = normalised[num2 + l];
					num3 = l;
				}
			}
			for (int m = 0; m < nodeCount; m++)
			{
				int[] array8 = _allowed[m];
				if (array8 == null)
				{
					array7[m] = num3;
					array6[m] = num4 - _penalty[m];
					continue;
				}
				int num5 = array8[0];
				float num6 = normalised[num2 + num5];
				for (int n = 1; n < array8.Length; n++)
				{
					float num7 = normalised[num2 + array8[n]];
					if (num7 > num6)
					{
						num6 = num7;
						num5 = array8[n];
					}
				}
				array7[m] = num5;
				array6[m] = num6 - _penalty[m];
			}
			for (int num8 = 0; num8 <= nodeCount; num8++)
			{
				array2[num8] = -1E+18f;
			}
			int num9 = (k + 1) * (nodeCount + 1);
			for (int num10 = 0; num10 < nodeCount; num10++)
			{
				float num11 = array[num10];
				if (num11 <= -5E+17f)
				{
					continue;
				}
				float num12 = num11 + array6[num10];
				int num13 = array7[num10];
				array5 = _closure[num10 + 1];
				foreach (int num14 in array5)
				{
					if (num12 > array2[num14])
					{
						array2[num14] = num12;
						array3[num9 + num14] = num10;
						array4[num9 + num14] = num13;
					}
				}
			}
			Array.Copy(array2, array, nodeCount + 1);
		}
		if (array[nodeCount] <= -5E+17f)
		{
			return false;
		}
		int[] array9 = new int[slots];
		int[] array10 = new int[slots];
		int num15 = nodeCount;
		for (int num16 = slots; num16 >= 1; num16--)
		{
			int num17 = num16 * (nodeCount + 1);
			int num18 = array3[num17 + num15];
			array9[num16 - 1] = array4[num17 + num15];
			array10[num16 - 1] = num18;
			num15 = num18;
		}
		StringBuilder stringBuilder = new StringBuilder(slots);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int num19 = 0; num19 < slots; num19++)
		{
			char c = Chars[array9[num19]];
			stringBuilder.Append(c);
			int num20 = array10[num19];
			string text = _tokenNames[_tokenOf[num20]];
			if (!string.IsNullOrEmpty(text))
			{
				dictionary[text] = (dictionary.TryGetValue(text, out var value) ? (value + c) : c.ToString());
			}
		}
		result = new ParseResult(stringBuilder.ToString(), array[nodeCount], dictionary, Tag, array9);
		return true;
	}
}
