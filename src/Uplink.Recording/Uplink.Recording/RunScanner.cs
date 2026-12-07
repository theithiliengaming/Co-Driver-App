using System;
using System.Collections.Generic;
using System.IO;
using Uplink.Contracts;

namespace Uplink.Recording;

public static class RunScanner
{
	public static IReadOnlyList<RunInfo> Scan(string runsRoot, RunVisibility visibility)
	{
		List<RunInfo> list = new List<RunInfo>();
		foreach (string item in RunLayout.RunIds(runsRoot, visibility))
		{
			RunInfo runInfo = Describe(runsRoot, visibility, item);
			if ((object)runInfo != null)
			{
				list.Add(runInfo);
			}
		}
		return list;
	}

	public static RunInfo? Describe(string runsRoot, RunVisibility visibility, string runId)
	{
		IReadOnlyList<string> readOnlyList = RunLayout.FilesOf(runsRoot, visibility, runId);
		if (readOnlyList.Count == 0)
		{
			return null;
		}
		DateTime? dateTime = null;
		DateTime? dateTime2 = null;
		long num = 0L;
		long num2 = 0L;
		foreach (string item in readOnlyList)
		{
			try
			{
				num2 += new FileInfo(item).Length;
			}
			catch (IOException)
			{
			}
			var (dateTime3, dateTime4, num3) = Bounds(item);
			if (num3 != 0L)
			{
				num += num3;
				DateTime? dateTime5 = dateTime;
				if (!dateTime5.HasValue)
				{
					dateTime = dateTime3;
				}
				dateTime2 = dateTime4;
			}
		}
		if (!dateTime.HasValue || !dateTime2.HasValue)
		{
			return null;
		}
		return new RunInfo
		{
			RunId = runId,
			Visibility = visibility,
			Container = CsvRunReader.ReadZoneLabel(readOnlyList[0]),
			FirstSampleUtc = dateTime.Value,
			LastSampleUtc = dateTime2.Value,
			Samples = num,
			Bytes = num2,
			Files = readOnlyList.Count
		};
	}

	private static (DateTime? First, DateTime? Last, long Count) Bounds(string path)
	{
		DateTime? dateTime = null;
		DateTime? dateTime2 = null;
		long num = 0L;
		try
		{
			using StreamReader streamReader = new StreamReader(path, detectEncodingFromByteOrderMarks: true);
			string text = null;
			string text2;
			while ((text2 = streamReader.ReadLine()) != null)
			{
				if (text2.Length != 0 && text2[0] != '#' && char.IsAsciiDigit(text2[0]))
				{
					num++;
					if (!dateTime.HasValue && CsvSampleFormat.TryParseLine(text2, out PositionSample sample))
					{
						dateTime = sample.TimestampUtc;
					}
					text = text2;
				}
			}
			if (text != null && CsvSampleFormat.TryParseLine(text, out PositionSample sample2))
			{
				dateTime2 = sample2.TimestampUtc;
			}
		}
		catch (IOException)
		{
			return (First: null, Last: null, Count: 0L);
		}
		return (First: dateTime, Last: dateTime2 ?? dateTime, Count: num);
	}
}
