using System;

namespace Uplink.Protocol;

/// <summary>
/// v2.0: an event's minimum Interstellar Uplink version. The app sends its version with every event request; v1.x apps send
/// none, so they count as older. New events need v2.0.0 by default (owner's choice, 26 Dec 2026): from v2.0 the event's
/// plugin rules are enforced by the app, and an older app would ignore them. Staff can set another minimum, or none.
/// </summary>
public static class UplinkVersions
{
	/// <summary>The minimum a new event gets.</summary>
	public const string Recommended = "2.0.0";

	/// <summary>A version as three numbers ("2.0", "v2.0.1" and "2.0.1.3" all read), or null.</summary>
	public static Version? Parse(string? text)
	{
		if (string.IsNullOrWhiteSpace(text)) return null;
		string t = text.Trim().TrimStart('v', 'V');
		int dash = t.IndexOfAny(new[] { '-', '+', ' ' });
		if (dash >= 0) t = t[..dash];
		if (!Version.TryParse(t.Contains('.') ? t : t + ".0", out Version? v)) return null;
		return new Version(v.Major, Math.Max(0, v.Minor), Math.Max(0, v.Build));
	}

	/// <summary>A minimum as staff typed it, tidied ("v2.0" → "2.0.0"); "" for none; null when it isn't a version.</summary>
	public static string? Clean(string? text) =>
		string.IsNullOrWhiteSpace(text) || text.Trim() is "none" or "-" ? "" : Parse(text) is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : null;

	/// <summary>
	/// Whether an app meets an event's minimum. No minimum: yes. No version (v1.x sends none): no. A development build
	/// ("dev", testers and staff running builds from GitHub): yes.
	/// </summary>
	public static bool Meets(string? app, string? minimum)
	{
		if (Parse(minimum) is not { } min) return true;
		if (string.Equals(app?.Trim(), "dev", StringComparison.OrdinalIgnoreCase)) return true;
		return Parse(app) is { } have && have >= min;
	}

	/// <summary>"v2.0.0", or "an older Uplink (v1.x)" when the app sent no version.</summary>
	public static string Words(string? app) =>
		string.Equals(app?.Trim(), "dev", StringComparison.OrdinalIgnoreCase) ? "a development build" : Parse(app) is { } v ? $"v{v.Major}.{v.Minor}.{v.Build}" : "an older Uplink (v1.x)";

	/// <summary>The message a racer gets when their Uplink is too old for an event.</summary>
	public static string TooOld(string eventName, string minimum, string? app) =>
		$"{eventName} needs Interstellar Uplink v{minimum} or newer - you have {Words(app)}. Update under Settings ▸ Updates (it keeps your settings, routes and runs), then enter again.";
}
