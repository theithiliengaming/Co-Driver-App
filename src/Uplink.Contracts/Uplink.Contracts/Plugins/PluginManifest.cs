using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Uplink.Contracts.Plugins;

/// <summary>
/// plugin.json, at the top of a plugin's folder (v2.0 plugin kit): who the plugin is, which version of the kit it was
/// built for, and which class Uplink starts. The folder also holds the plugin's DLLs and plugin.sig, Interstellar's
/// signature over every file (see <see cref="PluginSignature"/>).
/// </summary>
public sealed record PluginManifest
{
	/// <summary>The version of the plugin kit this Uplink offers. A plugin built for a newer kit isn't loaded.</summary>
	public const int CurrentApi = 2;

	public const string FileName = "plugin.json";

	/// <summary>Short id: lower case letters, digits and dashes (dashes, surveyor). Its panels' ids start with tele-&lt;id&gt;-.</summary>
	public string Id { get; init; } = "";
	public string Name { get; init; } = "";
	/// <summary>The part of the name shown in orange on its card ("Co" of Co-Pilot); empty for none.</summary>
	public string Lead { get; init; } = "";
	public string Version { get; init; } = "";
	/// <summary>The kit version it was built against (<see cref="CurrentApi"/> or lower).</summary>
	public int Api { get; init; }
	/// <summary>The DLL to load, in the plugin's folder (Uplink.Surveyor.dll).</summary>
	public string Assembly { get; init; } = "";
	/// <summary>The class that implements IUplinkPlugin (Uplink.Surveyor.SurveyorPlugin).</summary>
	public string Entry { get; init; } = "";
	/// <summary>The ⓘ text on its card: what it's for.</summary>
	public string About { get; init; } = "";
	/// <summary>Its logo, a PNG in its folder (optional).</summary>
	public string Logo { get; init; } = "";
	/// <summary>Who made it. Only Interstellar eSports for now (first-party plugins only).</summary>
	public string Publisher { get; init; } = "";
	/// <summary>Off until the racer switches it on (true unless the plugin is part of what Uplink ships).</summary>
	public bool OptIn { get; init; } = true;

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	private static readonly Regex IdShape = new("^[a-z][a-z0-9-]{1,30}$", RegexOptions.CultureInvariant);

	/// <summary>Reads and checks a plugin.json; null with the reason when it isn't usable.</summary>
	public static PluginManifest? Read(string text, out string? problem)
	{
		PluginManifest? m;
		try { m = JsonSerializer.Deserialize<PluginManifest>(text, Json); }
		catch (JsonException ex) { problem = "plugin.json isn't valid: " + ex.Message; return null; }
		problem = m == null ? "plugin.json is empty" : m.Problem();
		return problem == null ? m : null;
	}

	public string ToJson() => JsonSerializer.Serialize(this, Json);

	/// <summary>What's wrong with it, or null.</summary>
	public string? Problem()
	{
		if (!IdShape.IsMatch(Id)) return "its id must be 2 to 31 lower case letters, digits or dashes, starting with a letter";
		if (Name.Trim().Length == 0) return "it has no name";
		if (Version.Trim().Length == 0) return "it has no version";
		if (Api < 1) return "it doesn't say which plugin kit it was built for";
		if (Api > CurrentApi) return $"it needs a newer Uplink (plugin kit {Api}; this Uplink has kit {CurrentApi})";
		if (!SafeFile(Assembly) || !Assembly.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) return "its assembly must be a .dll file in its own folder";
		if (Entry.Trim().Length == 0 || Entry.Any(char.IsWhiteSpace)) return "it doesn't name the class to start";
		if (Logo.Length > 0 && !SafeFile(Logo)) return "its logo must be a file in its own folder";
		return null;
	}

	/// <summary>A plain file name in the plugin's own folder (no folders, no ..).</summary>
	private static bool SafeFile(string name) => name.Length > 0 && name == Path.GetFileName(name) && name != "." && name != ".." && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

	/// <summary>The prefix every panel of this plugin must have, so it's a telemetry panel that events' rules cover.</summary>
	public string PanelPrefix => "tele-" + Id + "-";
}
