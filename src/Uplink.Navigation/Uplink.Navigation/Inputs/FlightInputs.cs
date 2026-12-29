using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace Uplink.Navigation.Inputs;

// v2.0.5+: what the ship is being told to do, from the player's own sticks, pedals and bound keys - read on this PC,
// never from the game's memory or telemetry. The idea follows CitizenSpooner's Spooner Systems ("Stick Inputs"),
// written again here for Uplink.

/// <summary>The ship controls shown and recorded, each -1..1 (Boost and Brake 0 or 1).</summary>
public readonly record struct InputState(double Pitch, double Yaw, double Roll, double Lateral, double Vertical, double Longitudinal, double Boost, double Brake)
{
	public static readonly InputState None = new(0, 0, 0, 0, 0, 0, 0, 0);
	public bool Any => Math.Abs(Pitch) + Math.Abs(Yaw) + Math.Abs(Roll) + Math.Abs(Lateral) + Math.Abs(Vertical) + Math.Abs(Longitudinal) + Boost + Brake > 0.02;

	/// <summary>As stored with a run: [ms, pitch, yaw, roll, lateral, vertical, longitudinal, boost, brake], rounded.</summary>
	public double[] Row(long ms) => new[] { ms, R(Pitch), R(Yaw), R(Roll), R(Lateral), R(Vertical), R(Longitudinal), Boost, Brake };
	public static InputState FromRow(double[] r) => r.Length < 9 ? None : new InputState(r[1], r[2], r[3], r[4], r[5], r[6], r[7], r[8]);
	private static double R(double v) => Math.Round(v, 3);
}

/// <summary>One bound input: a device ("kb", "mo", "js" or "gp"), its instance (1, 2...), and the input ("x", "rotz", "slider1", "button3", "hat1_up", "w", "lshift", "mouse1").</summary>
public readonly record struct InputBind(string Device, int Instance, string Input)
{
	public bool IsAxis => Device is "js" or "gp" && Input is "x" or "y" or "z" or "rotx" or "roty" or "rotz" or "slider1" or "slider2";

	/// <summary>"js1_y" → (js, 1, y); "kb1_lshift" → (kb, 1, lshift). Unbound ("js1_ ", "") and combos ("kb1_lalt+w") give null.</summary>
	public static InputBind? Parse(string? text)
	{
		string t = (text ?? "").Trim().ToLowerInvariant();
		int u = t.IndexOf('_');
		if (u < 3 || u == t.Length - 1 || t.Contains('+')) return null;
		string head = t[..u], input = t[(u + 1)..].Trim();
		if (input.Length == 0) return null;
		string dev = new string(head.TakeWhile(char.IsLetter).ToArray());
		if (dev is not ("kb" or "mo" or "js" or "gp") || !int.TryParse(head[dev.Length..], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) return null;
		return new InputBind(dev, n, input);
	}

	public override string ToString() => $"{Device}{Instance}_{Input}";
}

/// <summary>A control and what it's bound to: axes (with their invert) and buttons or keys pushing one way.</summary>
public sealed class ControlBinds
{
	public List<(InputBind Bind, bool Invert)> Axes { get; } = new();
	public List<(InputBind Bind, double Way)> Buttons { get; } = new();
}

/// <summary>
/// The player's flight binds from Star Citizen's actionmaps.xml (the game's own file in Profiles\default), on top of
/// the game's usual keyboard keys. Only the controls Uplink shows are read.
/// </summary>
public sealed class FlightBinds
{
	// Axis action, the options element that holds its invert, and the actions that push it one way or the other.
	private static readonly (string Control, string Axis, string Option, string Plus, string Minus)[] Controls =
	{
		("pitch", "v_pitch", "flight_move_pitch", "v_pitch_up", "v_pitch_down"),
		("yaw", "v_yaw", "flight_move_yaw", "v_yaw_right", "v_yaw_left"),
		("roll", "v_roll", "flight_move_roll", "v_roll_right", "v_roll_left"),
		("lateral", "v_strafe_lateral", "flight_move_strafe_lateral", "v_strafe_right", "v_strafe_left"),
		("vertical", "v_strafe_vertical", "flight_move_strafe_vertical", "v_strafe_up", "v_strafe_down"),
		("longitudinal", "v_strafe_longitudinal", "flight_move_strafe_longitudinal", "v_strafe_forward", "v_strafe_back"),
	};

	/// <summary>Star Citizen's usual keyboard keys for these, used unless the player bound the action themselves.</summary>
	private static readonly Dictionary<string, string> KeyboardDefaults = new()
	{
		["v_strafe_forward"] = "kb1_w", ["v_strafe_back"] = "kb1_s", ["v_strafe_left"] = "kb1_a", ["v_strafe_right"] = "kb1_d",
		["v_strafe_up"] = "kb1_space", ["v_strafe_down"] = "kb1_lctrl", ["v_roll_left"] = "kb1_q", ["v_roll_right"] = "kb1_e",
		["v_afterburner"] = "kb1_lshift", ["v_space_brake"] = "kb1_x",
	};

	public Dictionary<string, ControlBinds> Map { get; } = new();
	public ControlBinds Boost { get; } = new();
	public ControlBinds Brake { get; } = new();
	/// <summary>Each joystick instance's product, as the game names it (its USB vendor and product ids are in it).</summary>
	public Dictionary<int, string> Sticks { get; } = new();
	public int Count => Map.Values.Sum(c => c.Axes.Count + c.Buttons.Count) + Boost.Buttons.Count + Brake.Buttons.Count;

	/// <summary>Every key and mouse button bound to a shown control: the only keys Uplink looks at.</summary>
	public IEnumerable<InputBind> Keys => Map.Values.SelectMany(c => c.Buttons.Select(b => b.Bind)).Concat(Boost.Buttons.Select(b => b.Bind)).Concat(Brake.Buttons.Select(b => b.Bind))
		.Where(b => b.Device is "kb" or "mo").Distinct();

	/// <summary>Reads actionmaps.xml (null or unreadable: the usual keyboard keys only).</summary>
	public static FlightBinds Read(string? actionmapsXml)
	{
		var rebinds = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		var inverts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var binds = new FlightBinds();
		if (!string.IsNullOrWhiteSpace(actionmapsXml))
		{
			try
			{
				XDocument doc = XDocument.Parse(actionmapsXml);
				foreach (XElement o in doc.Descendants("options"))
				{
					if ((string?)o.Attribute("type") == "joystick" && int.TryParse((string?)o.Attribute("instance"), out int inst))
						binds.Sticks[inst] = ((string?)o.Attribute("Product") ?? "").Trim();
					foreach (XElement child in o.Elements())
						if ((string?)child.Attribute("invert") == "1") inverts.Add(child.Name.LocalName);
				}
				foreach (XElement a in doc.Descendants("action"))
				{
					string name = (string?)a.Attribute("name") ?? "";
					foreach (XElement r in a.Elements("rebind"))
					{
						if (!rebinds.TryGetValue(name, out var list)) rebinds[name] = list = new();
						list.Add((string?)r.Attribute("input") ?? "");
					}
				}
			}
			catch (System.Xml.XmlException) { }
		}
		IEnumerable<InputBind> For(string action)
		{
			var mine = rebinds.GetValueOrDefault(action) ?? new List<string>();
			var list = mine.Select(InputBind.Parse).Where(b => b != null).Select(b => b!.Value).ToList();
			// The usual key stays unless the player bound (or cleared) the keyboard for this action.
			if (KeyboardDefaults.TryGetValue(action, out string? key) && !mine.Any(m => m.TrimStart().StartsWith("kb", StringComparison.OrdinalIgnoreCase)))
				list.Add(InputBind.Parse(key)!.Value);
			return list.Distinct();
		}
		foreach (var (control, axis, option, plus, minus) in Controls)
		{
			var c = new ControlBinds();
			foreach (InputBind b in For(axis)) { if (b.IsAxis) c.Axes.Add((b, inverts.Contains(option))); }
			foreach (InputBind b in For(plus)) c.Buttons.Add((b, 1));
			foreach (InputBind b in For(minus)) c.Buttons.Add((b, -1));
			binds.Map[control] = c;
		}
		foreach (InputBind b in For("v_afterburner")) binds.Boost.Buttons.Add((b, 1));
		foreach (InputBind b in For("v_space_brake")) binds.Brake.Buttons.Add((b, 1));
		return binds;
	}

	/// <summary>
	/// The controls now. <paramref name="axis"/> gives an axis's value (-1..1, already centred), <paramref name="held"/>
	/// whether a button or key is down; null where the device isn't there.
	/// </summary>
	public InputState Mix(Func<InputBind, double?> axis, Func<InputBind, bool> held, double deadzone = 0.03)
	{
		double One(ControlBinds c)
		{
			double v = 0;
			foreach (var (b, inv) in c.Axes)
				if (axis(b) is double a && Math.Abs(a) > deadzone) v += inv ? -a : a;
			foreach (var (b, way) in c.Buttons)
				if (held(b)) v += way;
			return Math.Clamp(v, -1, 1);
		}
		double Held(ControlBinds c) => c.Buttons.Any(b => held(b.Bind)) ? 1 : 0;
		return new InputState(One(Map["pitch"]), One(Map["yaw"]), One(Map["roll"]), One(Map["lateral"]), One(Map["vertical"]), One(Map["longitudinal"]), Held(Boost), Held(Brake));
	}

	/// <summary>A joystick product's USB vendor and product id, from the game's name for it ("... {0200231D-0000-...-504944564944}").</summary>
	public static (int Vendor, int Product)? UsbIds(string product)
	{
		int open = product.LastIndexOf('{');
		if (open < 0 || product.Length < open + 9) return null;
		string head = product.Substring(open + 1, 8);
		if (!int.TryParse(head[..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int pid) || !int.TryParse(head[4..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int vid)) return null;
		return (vid, pid);
	}
}

/// <summary>Windows virtual-key codes for Star Citizen's key and mouse-button names (only those the binds use).</summary>
public static class GameKeys
{
	public static int? Vk(InputBind b)
	{
		if (b.Device == "mo") return b.Input switch { "mouse1" => 0x01, "mouse2" => 0x02, "mouse3" => 0x04, "mouse4" => 0x05, "mouse5" => 0x06, _ => null };
		if (b.Device != "kb") return null;
		string k = b.Input;
		if (k.Length == 1 && k[0] is >= 'a' and <= 'z') return char.ToUpperInvariant(k[0]);
		if (k.Length == 1 && k[0] is >= '0' and <= '9') return k[0];
		if (k.Length >= 2 && k[0] == 'f' && int.TryParse(k[1..], out int f) && f is >= 1 and <= 24) return 0x6F + f;
		if (k.StartsWith("np_", StringComparison.Ordinal) && k.Length == 4 && char.IsDigit(k[3])) return 0x60 + (k[3] - '0');
		return k switch
		{
			"space" => 0x20, "lshift" => 0xA0, "rshift" => 0xA1, "lctrl" => 0xA2, "rctrl" => 0xA3, "lalt" => 0xA4, "ralt" => 0xA5,
			"tab" => 0x09, "capslock" => 0x14, "enter" => 0x0D, "backspace" => 0x08, "escape" => 0x1B,
			"up" => 0x26, "down" => 0x28, "left" => 0x25, "right" => 0x27,
			"insert" => 0x2D, "delete" => 0x2E, "home" => 0x24, "end" => 0x23, "pgup" => 0x21, "pgdn" => 0x22,
			"np_add" => 0x6B, "np_subtract" => 0x6D, "np_multiply" => 0x6A, "np_divide" => 0x6F, "np_period" => 0x6E, "np_enter" => 0x0D,
			"comma" => 0xBC, "period" => 0xBE, "slash" => 0xBF, "semicolon" => 0xBA, "apostrophe" => 0xDE,
			"lbracket" => 0xDB, "rbracket" => 0xDD, "backslash" => 0xDC, "minus" => 0xBD, "equals" => 0xBB, "grave" => 0xC0,
			_ => null
		};
	}
}
