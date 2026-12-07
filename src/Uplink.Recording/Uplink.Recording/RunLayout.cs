using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Uplink.Recording;

public static class RunLayout
{
	public static string FolderName(RunVisibility visibility)
	{
		if (visibility != RunVisibility.Public)
		{
			return "private";
		}
		return "public";
	}

	public static string FolderFor(string runsRoot, RunVisibility visibility)
	{
		return Path.Combine(runsRoot, FolderName(visibility));
	}

	public static string HourStamp(DateTime hourUtc)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 2, invariantCulture);
		handler.AppendFormatted(hourUtc, "yyyy-MM-dd");
		handler.AppendLiteral("T");
		handler.AppendFormatted(hourUtc, "HH");
		handler.AppendLiteral("Z");
		return string.Create(invariantCulture, ref handler);
	}

	public static string FileName(string runId, DateTime hourUtc)
	{
		return runId + "__" + HourStamp(hourUtc) + ".csv";
	}

	public static bool IsSafeRunId(string? runId)
	{
		if (string.IsNullOrEmpty(runId) || runId.Length > 120)
		{
			return false;
		}
		foreach (char c in runId)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				return false;
			}
		}
		return runId.Trim('.').Length > 0;
	}

	public static string? RunIdFor(string? matchName, int round, DateTime? startedAtUtc = null)
	{
		if (string.IsNullOrWhiteSpace(matchName) || round < 1)
		{
			return null;
		}
		string text = matchName.Trim() + "_r" + round.ToString(CultureInfo.InvariantCulture);
		if (startedAtUtc.HasValue)
		{
			text = text + "_" + startedAtUtc.GetValueOrDefault().ToUniversalTime().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
		}
		if (!IsSafeRunId(text))
		{
			return null;
		}
		return text;
	}

	public static IReadOnlyList<string> FilesOf(string runsRoot, RunVisibility visibility, string runId)
	{
		if (!IsSafeRunId(runId))
		{
			return Array.Empty<string>();
		}
		string path = FolderFor(runsRoot, visibility);
		if (!Directory.Exists(path))
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		list.AddRange(from x in (from text in Directory.EnumerateFiles(path, runId + "__*.csv")
				select (Path: text, Hour: HourOf(text))).Where(((string Path, DateTime? Hour) x) =>
			{
				DateTime? item = x.Hour;
				return item.HasValue;
			})
			orderby x.Hour.Value
			select x.Path);
		return new _003C_003Ez__ReadOnlyList<string>(list);
	}

	public static IReadOnlyList<string> RunIds(string runsRoot, RunVisibility visibility)
	{
		string path = FolderFor(runsRoot, visibility);
		if (!Directory.Exists(path))
		{
			return Array.Empty<string>();
		}
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>(StringComparer.Ordinal);
		foreach (string item in Directory.EnumerateFiles(path, "*__*.csv"))
		{
			string text = RunIdOf(item);
			if (text == null)
			{
				continue;
			}
			DateTime? dateTime = HourOf(item);
			if (dateTime.HasValue)
			{
				DateTime valueOrDefault = dateTime.GetValueOrDefault();
				if (!dictionary.TryGetValue(text, out var value) || valueOrDefault > value)
				{
					dictionary[text] = valueOrDefault;
				}
			}
		}
		List<string> list = new List<string>();
		list.AddRange(from kv in dictionary.OrderByDescending((KeyValuePair<string, DateTime> kv) => kv.Value).ThenBy((KeyValuePair<string, DateTime> kv) => kv.Key, StringComparer.Ordinal)
			select kv.Key);
		return new _003C_003Ez__ReadOnlyList<string>(list);
	}

	public static string? RunIdOf(string path)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		int num = fileNameWithoutExtension.LastIndexOf("__", StringComparison.Ordinal);
		if (num > 0)
		{
			return fileNameWithoutExtension.Substring(0, num);
		}
		return null;
	}

	public static DateTime? HourOf(string path)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		int num = fileNameWithoutExtension.LastIndexOf("__", StringComparison.Ordinal);
		if (num <= 0)
		{
			return null;
		}
		if (!DateTime.TryParseExact(fileNameWithoutExtension.Substring(num + "__".Length), "yyyy-MM-dd'T'HH'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result;
	}
}
