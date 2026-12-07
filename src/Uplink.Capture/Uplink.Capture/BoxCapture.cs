using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Uplink.Capture;

public static class BoxCapture
{
	public static string RootFor(string runsRoot)
	{
		return Path.Combine(runsRoot, "boxes");
	}

	public static string NewCaptureId(DateTime nowUtc)
	{
		return "cap_" + nowUtc.ToLocalTime().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
	}

	public static int EveryNthFor(int sessionRateHz, double wantedFps)
	{
		if (wantedFps <= 0.0 || sessionRateHz <= 0)
		{
			return 1;
		}
		return Math.Clamp((int)Math.Round((double)sessionRateHz / wantedFps, MidpointRounding.AwayFromZero), 1, Math.Max(1, sessionRateHz));
	}

	public static IReadOnlyList<double> RatesFor(int sessionRateHz)
	{
		if (sessionRateHz <= 0)
		{
			return new _003C_003Ez__ReadOnlySingleElementList<double>(1.0);
		}
		List<double> list = new List<double>();
		for (int i = 1; i <= sessionRateHz; i++)
		{
			if (sessionRateHz % i == 0)
			{
				list.Add((double)sessionRateHz / (double)i);
			}
		}
		return list;
	}

	public static IReadOnlyList<string> ListCaptures(string root)
	{
		if (!Directory.Exists(root))
		{
			return Array.Empty<string>();
		}
		try
		{
			return (from d in Directory.EnumerateDirectories(root)
				where File.Exists(Path.Combine(d, "manifest.json"))
				select d).OrderByDescending((string d) => d, StringComparer.OrdinalIgnoreCase).ToArray();
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return Array.Empty<string>();
		}
	}
}
