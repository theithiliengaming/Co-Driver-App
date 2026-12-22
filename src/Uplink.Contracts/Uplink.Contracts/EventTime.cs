using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Uplink.Contracts;

/// <summary>
/// How event times are written. Events run on UTC, so everyone names the same moment; beside it each racer sees that moment
/// on their own PC's clock (its time zone, with daylight saving for that date).
/// </summary>
public static class EventTime
{
	private const string Long = "ddd d MMM, HH:mm";

	/// <summary>E.g. "Sat 26 Jun, 19:00 UTC (Sat 26 Jun, 15:00 your time)". On a PC set to UTC, only the UTC part.</summary>
	public static string Both(DateTime utc, TimeZoneInfo? zone = null) => Write(utc, Long, zone);

	/// <summary>The same with seconds and no date, for a start that is minutes away.</summary>
	public static string BothClock(DateTime utc, TimeZoneInfo? zone = null) => Write(utc, "HH:mm:ss", zone);

	/// <summary>The server's answers name times like "2027-02-27 18:00 UTC" (it can't know the racer's zone): each gets the racer's own time beside it.</summary>
	public static string WithMine(string text, TimeZoneInfo? zone = null) => Regex.Replace(text, @"\d{4}-\d\d-\d\d \d\d:\d\d UTC",
		m => DateTime.TryParseExact(m.Value[..16], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime utc) ? Both(utc, zone) : m.Value);

	private static string Write(DateTime utc, string format, TimeZoneInfo? zone)
	{
		utc = utc.Kind == DateTimeKind.Local ? utc.ToUniversalTime() : DateTime.SpecifyKind(utc, DateTimeKind.Utc);
		DateTime mine = TimeZoneInfo.ConvertTimeFromUtc(utc, zone ?? TimeZoneInfo.Local);
		string first = utc.ToString(format, CultureInfo.InvariantCulture) + " UTC";
		return mine.Ticks == utc.Ticks ? first : $"{first} ({mine.ToString(format, CultureInfo.InvariantCulture)} your time)";
	}
}
