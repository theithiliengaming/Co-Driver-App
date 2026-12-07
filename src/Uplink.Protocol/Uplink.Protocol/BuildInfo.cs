using System;
using System.Linq;
using System.Reflection;

namespace Uplink.Protocol;

public static class BuildInfo
{
	private static readonly (string Version, string Commit) Parsed = Parse(typeof(BuildInfo).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

	public static string Version => Parsed.Version;

	public static string Commit => Parsed.Commit;

	public static string Describe
	{
		get
		{
			if (Commit.Length <= 0)
			{
				return Version;
			}
			return Version + " (" + Commit + ")";
		}
	}

	public static string CompareWithCore(string? core, string self, bool connected)
	{
		if (!connected)
		{
			return "not connected to a Core";
		}
		if (string.IsNullOrWhiteSpace(core))
		{
			return "this Core does not say its version - it is older than 1.2.0";
		}
		string text = core.Split(' ')[0];
		string text2 = self.Split(' ')[0];
		if (text != text2)
		{
			return "different releases: the Core is " + text + ", this is " + text2;
		}
		if (core.Trim() == self.Trim())
		{
			return "the same build as this one";
		}
		if (!core.Contains('('))
		{
			return "the same release - the Core does not say which commit";
		}
		if (!self.Contains('('))
		{
			return "the same release - this one does not say which commit";
		}
		return "the same release, built from another commit";
	}

	public static (string Version, string Commit) Parse(string? informational)
	{
		if (string.IsNullOrWhiteSpace(informational))
		{
			return (Version: "unknown", Commit: "");
		}
		int num = informational.IndexOf('+');
		if (num < 0)
		{
			return (Version: informational.Trim(), Commit: "");
		}
		string text = informational.Substring(0, num).Trim();
		string text2 = informational.Substring(num + 1).Trim();
		bool flag = text2.Length >= 7 && text2.All(Uri.IsHexDigit);
		return (Version: (text.Length > 0) ? text : "unknown", Commit: flag ? text2.Substring(0, 7).ToLowerInvariant() : "");
	}
}
