using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>Which route points are drawn bright while driving.</summary>
public enum RouteFocus
{
	/// <summary>Every shown point bright, as when building the route.</summary>
	All,

	/// <summary>Only the next point bright; the rest faded.</summary>
	NextOnly,

	/// <summary>The next point, and any point within the focus distance, bright; the rest faded.</summary>
	NextAndNear,
}

/// <summary>
/// Hotkeys for stepping the NEXT point, written like "Ctrl+F11" or "Ctrl+Shift+F11". Keys the app's hotkey
/// reader knows: A-Z, 0-9, F1-F24 and a few named keys. A letter or digit needs Ctrl or Alt, so typing in
/// chat does not step the route.
/// </summary>
public static class RouteHotkeys
{
	public const string DefaultNext = "Ctrl+F11";

	public const string DefaultPrevious = "Ctrl+Shift+F11";

	private static readonly string[] Named = ["SPACE", "TAB", "ENTER", "UP", "DOWN", "LEFT", "RIGHT", "INSERT", "DELETE", "HOME", "END", "PAGEUP", "PAGEDOWN"];

	/// <summary>Splits "Ctrl+Shift+F11" into the key ("F11") and the modifiers ("Control,Shift"), as the hotkey service takes them.</summary>
	public static (string Key, string Modifiers) Split(string normalised)
	{
		var parts = normalised.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (parts.Length == 0) return ("", "");
		var mods = parts.Take(parts.Length - 1).Select(m => m == "Ctrl" ? "Control" : m);
		return (parts[^1], string.Join(",", mods));
	}

	/// <summary>Checks a hotkey and writes it the standard way ("ctrl + shift + f11" becomes "Ctrl+Shift+F11"). Empty is allowed: no hotkey.</summary>
	public static bool TryNormalise(string? text, out string normalised, out string? problem)
	{
		normalised = "";
		problem = null;
		if (string.IsNullOrWhiteSpace(text)) return true;
		var parts = text.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (parts.Length == 0) return true;
		var mods = new List<string>();
		foreach (var m in parts.Take(parts.Length - 1))
		{
			var name = m.ToLowerInvariant() switch
			{
				"ctrl" or "control" => "Ctrl",
				"alt" => "Alt",
				"shift" => "Shift",
				_ => null,
			};
			if (name == null)
			{
				problem = $"'{m}' is not Ctrl, Alt or Shift";
				return false;
			}
			if (!mods.Contains(name)) mods.Add(name);
		}
		var key = parts[^1].ToUpperInvariant();
		var isFKey = key.Length > 1 && key[0] == 'F' && int.TryParse(key.AsSpan(1), out var f) && f is >= 1 and <= 24;
		var isChar = key.Length == 1 && char.IsAsciiLetterOrDigit(key[0]);
		if (!isFKey && !isChar && !Named.Contains(key))
		{
			problem = $"'{parts[^1]}' is not a key Uplink can watch (A-Z, 0-9, F1-F24, arrows, Home, End…)";
			return false;
		}
		if (!isFKey && !mods.Contains("Ctrl") && !mods.Contains("Alt"))
		{
			problem = "a letter, digit or named key needs Ctrl or Alt with it";
			return false;
		}
		var order = new[] { "Ctrl", "Alt", "Shift" };
		normalised = string.Join("+", order.Where(mods.Contains).Append(key));
		return true;
	}
}
