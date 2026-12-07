using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Ocr;

public static class HudLineGrammars
{
	private enum Anchor
	{
		Root,
		Pos,
		Bare
	}

	private static readonly (string Unit, int Decimals)[] Units = new (string, int)[2]
	{
		("km", 4),
		("m", 2)
	};

	public static readonly char[] NumericCharset = Distinct("0123456789.-: kmZoneRtPsCatilbDymr");

	public static readonly char[] OrientationCharset = Distinct("0123456789.-: CamDirFOVocalStp");

	public static readonly char[] LocalCharset = Distinct("0123456789.-: /ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz");

	private static readonly Anchor[] PlainAnchoring = new Anchor[2]
	{
		Anchor.Pos,
		Anchor.Bare
	};

	private static readonly Anchor[] RootAnchoring = new Anchor[3]
	{
		Anchor.Root,
		Anchor.Pos,
		Anchor.Bare
	};

	public static char[] CharsetFor(HudLine line)
	{
		return line switch
		{
			HudLine.Orientation => OrientationCharset, 
			HudLine.Local => LocalCharset, 
			_ => NumericCharset, 
		};
	}

	private static char[] Distinct(string s)
	{
		SortedSet<char> sortedSet = new SortedSet<char>();
		foreach (char item in s)
		{
			sortedSet.Add(item);
		}
		return sortedSet.ToArray();
	}

	private static IEnumerable<Token> SignedDigits(int lo, int hi, string name)
	{
		yield return new Rep("-", 0, 1, name);
		yield return new Rep("0123456789", lo, hi, name);
	}

	private static IEnumerable<Token> FixedPoint(int decimals, string unit, string name)
	{
		yield return new Rep("-", 0, 1, name);
		yield return new Rep("0123456789", 1, 9, name);
		yield return new Lit(".", name);
		yield return new Rep("0123456789", decimals, decimals, name);
		yield return new Lit(unit, name);
	}

	public static List<(string Tag, List<Token> Tokens)> NumericVariants(int prefixMax = 44, int tailMax = 3, float freePenalty = 0.07f, bool withRootAnchor = false)
	{
		List<(string, List<Token>)> list = new List<(string, List<Token>)>();
		Anchor[] array = (withRootAnchor ? RootAnchoring : PlainAnchoring);
		foreach (Anchor anchor in array)
		{
			(string, int)[] units = Units;
			for (int j = 0; j < units.Length; j++)
			{
				(string, int) tuple = units[j];
				(string, int)[] units2 = Units;
				for (int k = 0; k < units2.Length; k++)
				{
					(string, int) tuple2 = units2[k];
					(string, int)[] units3 = Units;
					for (int l = 0; l < units3.Length; l++)
					{
						(string, int) tuple3 = units3[l];
						List<Token> list2 = new List<Token>();
						switch (anchor)
						{
						case Anchor.Root:
							list2.Add(new Free(0, prefixMax, freePenalty, "label"));
							list2.Add(new Lit("Root", "rootlabel"));
							list2.Add(new Rep(" ", 1, 3));
							list2.Add(new Lit("Pos:", "poslabel"));
							list2.Add(new Rep(" ", 1, 3));
							break;
						case Anchor.Pos:
							list2.Add(new Free(0, prefixMax, freePenalty, "label"));
							list2.Add(new Lit("Pos:", "poslabel"));
							list2.Add(new Rep(" ", 1, 3));
							break;
						default:
							list2.Add(new Free(0, 2, freePenalty, "label"));
							break;
						}
						(string, int)[] array2 = new (string, int)[3] { tuple, tuple2, tuple3 };
						for (int m = 0; m < 3; m++)
						{
							if (m > 0)
							{
								list2.Add(new Rep(" ", 1, 3));
							}
							list2.AddRange(FixedPoint(array2[m].Item2, array2[m].Item1, $"f{m}"));
						}
						list2.Add(new Free(0, tailMax, freePenalty, "tail"));
						list.Add(($"{Name(anchor)}:{tuple.Item1}/{tuple2.Item1}/{tuple3.Item1}", list2));
					}
				}
			}
		}
		return list;
	}

	private static string Name(Anchor a)
	{
		return a switch
		{
			Anchor.Root => "root", 
			Anchor.Pos => "pos", 
			_ => "bare", 
		};
	}

	public static bool IsRootAnchored(string variantTag)
	{
		return variantTag.StartsWith("root:", StringComparison.Ordinal);
	}

	public static int LabelSlotsFor(int slots)
	{
		return Math.Max(0, slots - 22);
	}

	public static int OrientationLabelSlotsFor(int slots)
	{
		return Math.Max(0, slots - 24);
	}

	public static List<(string Tag, List<Token> Tokens)> OrientationVariants(int prefixMax = 12, int tailMax = 12, float freePenalty = 0.07f)
	{
		List<(string, List<Token>)> list = new List<(string, List<Token>)>();
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			bool[] array2 = new bool[2] { false, true };
			foreach (bool flag2 in array2)
			{
				List<Token> list2 = new List<Token>
				{
					new Free(0, prefixMax, freePenalty, "label")
				};
				if (flag)
				{
					list2.Add(new Lit("CamDir:", "camdir"));
					list2.Add(new Rep(" ", 1, 3));
				}
				list2.AddRange(SignedDigits(1, 4, "pitch"));
				list2.Add(new Rep(" ", 1, 4));
				list2.AddRange(SignedDigits(1, 4, "roll"));
				list2.Add(new Rep(" ", 1, 4));
				list2.AddRange(SignedDigits(1, 4, "yaw"));
				list2.Add(new Rep(" ", 1, 4));
				list2.Add(new Lit("FOV:"));
				list2.Add(new Rep(" ", 1, 3));
				list2.Add(new Rep("0123456789", 1, 3, "fov"));
				list2.Add(new Rep(" ", 1, 3));
				list2.Add(new Lit("Focal:"));
				list2.Add(new Rep(" ", 1, 3));
				list2.Add(new Rep("0123456789", 1, 3, "focal"));
				list2.Add(new Lit(".", "focal"));
				list2.Add(new Rep("0123456789", 2, 2, "focal"));
				if (flag2)
				{
					list2.Add(new Rep(" ", 1, 3));
					list2.Add(new Lit("FStop:"));
					list2.Add(new Rep(" ", 1, 3));
					list2.Add(new Rep("0123456789", 1, 3, "fstop"));
					list2.Add(new Lit(".", "fstop"));
					list2.Add(new Rep("0123456789", 1, 1, "fstop"));
				}
				list2.Add(new Free(0, tailMax, freePenalty, "tail"));
				list.Add(($"camdir={(flag ? 1 : 0)},fstop={(flag2 ? 1 : 0)}", list2));
			}
		}
		return list;
	}

	public static List<(string Tag, List<Token> Tokens)> VariantsFor(HudLine line, float freePenalty = 0.07f, int? slots = null, bool withRootAnchor = false)
	{
		if (line != HudLine.Orientation)
		{
			if (slots.HasValue)
			{
				int valueOrDefault = slots.GetValueOrDefault();
				return NumericVariants(LabelSlotsFor(valueOrDefault), 3, freePenalty, withRootAnchor);
			}
			return NumericVariants(44, 3, freePenalty, withRootAnchor);
		}
		if (slots.HasValue)
		{
			int valueOrDefault2 = slots.GetValueOrDefault();
			return OrientationVariants(OrientationLabelSlotsFor(valueOrDefault2), 12, freePenalty);
		}
		return OrientationVariants(12, 12, freePenalty);
	}
}
