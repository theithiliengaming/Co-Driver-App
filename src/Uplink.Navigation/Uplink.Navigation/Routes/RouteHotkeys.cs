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
/// Hotkeys for stepping the NEXT point, written like "Ctrl+F11", "Mouse4" or "Joy2-B14". Keys the app's hotkey
/// reader knows: A-Z, 0-9, F1-F24, a few named keys, other keys as "VK123", the middle and thumb mouse buttons,
/// and buttons 1-32 of joysticks 1-16 (HOSAS sticks, throttles, button boxes). A letter, digit or other key needs
/// Ctrl or Alt, so typing in chat does not step the route; mouse and joystick buttons need nothing.
/// </summary>
public static class RouteHotkeys
{
	public const string DefaultNext = "Ctrl+F11";

	public const string DefaultPrevious = "Ctrl+Shift+F11";

	private static readonly string[] Named = ["SPACE", "TAB", "ENTER", "UP", "DOWN", "LEFT", "RIGHT", "INSERT", "DELETE", "HOME", "END", "PAGEUP", "PAGEDOWN"];

	/// <summary>
	/// Mouse and joystick buttons: "Mouse3" (middle), "Mouse4" / "Mouse5" (thumb buttons; also XButton1 / XButton2),
	/// and "Joy2-B14" (joystick 2, button 14; also written "Joy2 Button 14"). Joysticks 1-16, buttons 1-32.
	/// </summary>
	public static bool TryButton(string text, out string normalised)
	{
		normalised = "";
		var key = text.ToUpperInvariant().Replace(" ", "").Replace("_", "");
		switch (key)
		{
			case "MOUSE3" or "MIDDLE" or "MIDDLEMOUSE":
				normalised = "Mouse3";
				return true;
			case "MOUSE4" or "XBUTTON1" or "THUMB1":
				normalised = "Mouse4";
				return true;
			case "MOUSE5" or "XBUTTON2" or "THUMB2":
				normalised = "Mouse5";
				return true;
		}
		if (!key.StartsWith("JOY", StringComparison.Ordinal)) return false;
		var rest = key[3..].Replace("BUTTON", "B").Replace("-", "");
		var at = rest.IndexOf('B');
		if (at <= 0 || !int.TryParse(rest.AsSpan(0, at), out var device) || !int.TryParse(rest.AsSpan(at + 1), out var number)) return false;
		if (device is < 1 or > 16 || number is < 1 or > 32) return false;
		normalised = $"Joy{device}-B{number}";
		return true;
	}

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
		var key = parts[^1].ToUpperInvariant().Replace(" ", "");
		// Mouse buttons and joystick / HOSAS buttons: no modifier needed (nobody types them in chat).
		if (TryButton(key, out var button))
		{
			normalised = string.Join("+", new[] { "Ctrl", "Alt", "Shift" }.Where(mods.Contains).Append(button));
			return true;
		}
		if (key.StartsWith("VK", StringComparison.Ordinal) && int.TryParse(key.AsSpan(2), out var vk) && vk is >= 3 and <= 254)
		{
			if (!mods.Contains("Ctrl") && !mods.Contains("Alt"))
			{
				problem = "that key needs Ctrl or Alt with it";
				return false;
			}
			normalised = string.Join("+", new[] { "Ctrl", "Alt", "Shift" }.Where(mods.Contains).Append("VK" + vk.ToString(System.Globalization.CultureInfo.InvariantCulture)));
			return true;
		}
		var isFKey = key.Length > 1 && key[0] == 'F' && int.TryParse(key.AsSpan(1), out var f) && f is >= 1 and <= 24;
		var isChar = key.Length == 1 && char.IsAsciiLetterOrDigit(key[0]);
		if (!isFKey && !isChar && !Named.Contains(key))
		{
			problem = $"'{parts[^1]}' is not a key or button Co-Driver can watch (A-Z, 0-9, F1-F24, arrows, Home, End, Mouse4, Mouse5, Joy1-B7…)";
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
