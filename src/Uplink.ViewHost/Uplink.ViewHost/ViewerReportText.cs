using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Uplink.ViewHost;

public static class ViewerReportText
{
	public static ViewerReportWords Describe(ViewerReport report)
	{
		if (report.Run == null)
		{
			return new ViewerReportWords((report.LiveTracks > 0) ? $"live only - {report.LiveTracks} track(s), camera on {report.Camera ?? "all"}" : "no recording loaded in the view", "", IsBad: false);
		}
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider = invariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(39, 6, invariantCulture);
		handler.AppendFormatted(report.Run);
		handler.AppendLiteral(" - ");
		handler.AppendFormatted(report.Samples);
		handler.AppendLiteral(" samples over ");
		handler.AppendFormatted(report.DurationS, "0.0");
		handler.AppendLiteral(" s ");
		handler.AppendLiteral("at ");
		handler.AppendFormatted(report.RateHz, "0.00");
		handler.AppendLiteral(" Hz, ");
		handler.AppendFormatted(Distance(report.LengthKm));
		handler.AppendLiteral(" of path (");
		handler.AppendFormatted(report.Set);
		handler.AppendLiteral(")");
		string summary = string.Create(provider, ref handler);
		List<string> list = new List<string>();
		string zone = report.Zone;
		if (zone != null && zone.Length > 0)
		{
			list.Add(report.Zone);
		}
		double? fitRmsKm = report.FitRmsKm;
		if (fitRmsKm.HasValue)
		{
			double valueOrDefault = fitRmsKm.GetValueOrDefault();
			list.Add($"straightness {Distance(valueOrDefault)} RMS, {Distance(report.FitMaxKm.GetValueOrDefault())} worst");
		}
		if (report.GapS > 0.0)
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider2 = invariantCulture;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(14, 1, invariantCulture);
			handler2.AppendLiteral("largest gap ");
			handler2.AppendFormatted(report.GapS, "0.000");
			handler2.AppendLiteral(" s");
			list.Add(string.Create(provider2, ref handler2));
		}
		if (report.Malformed > 0)
		{
			list.Add($"{report.Malformed} malformed line(s)");
		}
		if (report.MissingSeries > 0)
		{
			list.Add($"{report.MissingSeries} sample(s) missing this series");
		}
		if (report.Incomplete > 0)
		{
			list.Add($"{report.Incomplete} flagged incomplete");
		}
		if (report.Jumps > 0)
		{
			list.Add($"{report.Jumps} impossible jump(s)");
		}
		if (report.Excluded > 0)
		{
			fitRmsKm = report.RawLengthKm;
			string item;
			if (fitRmsKm.HasValue)
			{
				double valueOrDefault2 = fitRmsKm.GetValueOrDefault();
				item = $"{report.Excluded} mis-decoded sample(s) excluded - including them it would read {Distance(valueOrDefault2)}";
			}
			else
			{
				item = $"{report.Excluded} mis-decoded sample(s) excluded";
			}
			list.Add(item);
		}
		return new ViewerReportWords(summary, string.Join("  ·  ", list), report.Excluded > 0 || report.Jumps > 0 || report.Malformed > 0);
	}

	private static string Distance(double km)
	{
		IFormatProvider invariantCulture;
		if (!(km < 1.0))
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 1, invariantCulture);
			handler.AppendFormatted(km, "0.000");
			handler.AppendLiteral(" km");
			return string.Create(provider, ref handler);
		}
		invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider2 = invariantCulture;
		DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(2, 1, invariantCulture);
		handler2.AppendFormatted(km * 1000.0, "0.0");
		handler2.AppendLiteral(" m");
		return string.Create(provider2, ref handler2);
	}
}
