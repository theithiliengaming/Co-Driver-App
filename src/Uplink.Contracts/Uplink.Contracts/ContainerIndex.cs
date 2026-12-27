using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Contracts;

public sealed class ContainerIndex
{
	private readonly Dictionary<string, List<ContainerEntry>> _bySuffix;

	// The game isn't consistent about capitals (nyx1, but OOC_Stanton_2b_Daymar), so a name that isn't found as
	// written is looked up again whatever its case.
	private readonly Dictionary<string, List<ContainerEntry>> _bySuffixAnyCase;

	public int LongestClassificationWords { get; }

	public int Count { get; }

	public static ContainerIndex Empty { get; } = new ContainerIndex(Array.Empty<ContainerEntry>());

	public ContainerIndex(IEnumerable<ContainerEntry> entries)
	{
		_bySuffix = new Dictionary<string, List<ContainerEntry>>(StringComparer.Ordinal);
		_bySuffixAnyCase = new Dictionary<string, List<ContainerEntry>>(StringComparer.OrdinalIgnoreCase);
		int num = 0;
		int num2 = 0;
		foreach (ContainerEntry entry in entries)
		{
			string[] array = Words(entry.Classification);
			if (array.Length == 0)
			{
				continue;
			}
			num2++;
			if (array.Length > num)
			{
				num = array.Length;
			}
			for (int i = 1; i <= array.Length; i++)
			{
				string key = Key(array, array.Length - i, i);
				if (!_bySuffix.TryGetValue(key, out List<ContainerEntry> value))
				{
					value = (_bySuffix[key] = new List<ContainerEntry>());
				}
				value.Add(entry);
				if (!_bySuffixAnyCase.TryGetValue(key, out List<ContainerEntry> anyCase))
				{
					anyCase = (_bySuffixAnyCase[key] = new List<ContainerEntry>());
				}
				anyCase.Add(entry);
			}
		}
		LongestClassificationWords = num;
		Count = num2;
	}

	public static string[] Words(string? classification)
	{
		return (classification ?? "").Split(new char[2] { '_', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}

	private static string Key(IReadOnlyList<string> words, int from, int count)
	{
		string[] array = new string[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = words[from + i];
		}
		return string.Join('\u001f', array);
	}

	public bool TryFind(IReadOnlyList<string> labelWords, out ContainerMatch match, out string? why)
	{
		return TryFind(_bySuffix, labelWords, out match, out why) || TryFind(_bySuffixAnyCase, labelWords, out match, out _);
	}

	private bool TryFind(Dictionary<string, List<ContainerEntry>> bySuffix, IReadOnlyList<string> labelWords, out ContainerMatch match, out string? why)
	{
		match = default;
		why = null;
		if (labelWords.Count == 0)
		{
			why = "the label had no words";
			return false;
		}
		string[] array = new string[labelWords.Count];
		for (int i = 0; i < labelWords.Count; i++)
		{
			array[i] = labelWords[i].Trim();
		}
		int num = Math.Min(array.Length, LongestClassificationWords);
		List<ContainerEntry> list = null;
		for (int j = 1; j <= num; j++)
		{
			string key = Key(array, array.Length - j, j);
			if (!bySuffix.TryGetValue(key, out List<ContainerEntry> value))
			{
				why = ((list == null) ? ("no container ends with '" + string.Join(' ', array[^j..]) + "'") : ($"{list.Count} containers end with '{string.Join(' ', array[^(j - 1)..])}' and " + "none of them matches one word further back"));
				return false;
			}
			if (value.Count == 1)
			{
				ContainerEntry containerEntry = value[0];
				match = new ContainerMatch(containerEntry.Classification, containerEntry.Id, string.IsNullOrEmpty(containerEntry.Name) ? null : containerEntry.Name, j);
				return true;
			}
			list = value;
		}
		why = $"{list?.Count ?? 0} containers still match after {num} word(s): " + string.Join(", ", from e in (list ?? new List<ContainerEntry>()).Take(4)
			select e.Classification);
		return false;
	}

	public bool TryFind(string label, out ContainerMatch match, out string? why)
	{
		return TryFind(Words(label), out match, out why);
	}
}
