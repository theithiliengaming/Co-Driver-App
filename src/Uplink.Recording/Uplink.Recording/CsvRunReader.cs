using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Recording;

public sealed class CsvRunReader
{
	public int Malformed { get; private set; }

	public int Comments { get; private set; }

	private bool SwappedLegacyAngles { get; set; }

	public IEnumerable<PositionSample> ReadFile(string path)
	{
		using StreamReader reader = new StreamReader(path, detectEncodingFromByteOrderMarks: true);
		bool swap = false;
		SwappedLegacyAngles = false;
		string text;
		while ((text = reader.ReadLine()) != null)
		{
			if (text.Length == 0)
			{
				continue;
			}
			PositionSample sample;
			if (text[0] == '#' || text.StartsWith("utc,", StringComparison.Ordinal))
			{
				Comments++;
				if (text[0] == '#' && AnglesAreSwapped(text))
				{
					swap = true;
					SwappedLegacyAngles = true;
				}
			}
			else if (!CsvSampleFormat.TryParseLine(text, out sample))
			{
				Malformed++;
			}
			else
			{
				yield return swap ? (sample with
				{
					Yaw = sample.Roll,
					Roll = sample.Yaw
				}) : sample;
			}
		}
	}

	private static bool AnglesAreSwapped(string headerLine)
	{
		if (headerLine.Contains("angles=", StringComparison.Ordinal))
		{
			return false;
		}
		int num = headerLine.IndexOf("decoder=", StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		ReadOnlySpan<char> readOnlySpan = headerLine.AsSpan(num + "decoder=".Length);
		int num2 = readOnlySpan.IndexOf(' ');
		return ((num2 < 0) ? readOnlySpan : readOnlySpan.Slice(0, num2)).SequenceEqual("1.0.0");
	}

	public IEnumerable<PositionSample> ReadRange(string runsRoot, RunVisibility visibility, string runId, DateTime fromUtc, DateTime toUtc)
	{
		foreach (string item in RunLayout.FilesOf(runsRoot, visibility, runId))
		{
			DateTime? dateTime = RunLayout.HourOf(item);
			if (dateTime.HasValue)
			{
				DateTime valueOrDefault = dateTime.GetValueOrDefault();
				if (valueOrDefault.AddHours(1.0) <= fromUtc || valueOrDefault > toUtc)
				{
					continue;
				}
			}
			foreach (PositionSample item2 in ReadFile(item))
			{
				if (!(item2.TimestampUtc < fromUtc))
				{
					if (item2.TimestampUtc > toUtc)
					{
						yield break;
					}
					yield return item2;
				}
			}
		}
	}

	public static IEnumerable<string> EnumerateHourFiles(string runDirectory)
	{
		return Directory.EnumerateFiles(runDirectory, "*.csv").OrderBy(Path.GetFileName, StringComparer.Ordinal);
	}

	public static string? ReadZoneLabel(string path)
	{
		return ReadHeaderValue(path, "# zone=");
	}

	private static string? ReadHeaderValue(string path, string key)
	{
		try
		{
			using StreamReader streamReader = new StreamReader(path, detectEncodingFromByteOrderMarks: true);
			for (int i = 0; i < 8; i++)
			{
				string text = streamReader.ReadLine();
				if (text != null)
				{
					if (text.StartsWith(key, StringComparison.Ordinal))
					{
						return text.Substring(key.Length);
					}
					continue;
				}
				break;
			}
		}
		catch (IOException)
		{
		}
		return null;
	}
}
