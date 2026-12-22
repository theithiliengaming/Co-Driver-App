using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Avalonia.Media.Immutable;
using Avalonia.Styling;

namespace Uplink.Panel;

/// <summary>
/// Dark (as designed) or light look for the panel's windows. Every colour in the app is a fixed dark-theme
/// value; in light mode <see cref="Map"/> turns each one into its light counterpart by role. Dark surfaces
/// become light (the darkest page the lightest), light text becomes dark, and accents are deepened so they
/// read on white. The in-game HUD, overlay and capture-area windows never go through this: they stay dark
/// so they read over the game.
/// The choice is kept in appearance.json beside the app and applies when Co-Driver starts.
/// `--light` / `--dark` on the command line override it for that run.
/// </summary>
public static class UiTheme
{
	private const string FileName = "appearance.json";

	private static readonly bool _light = ReadChoice();

	/// <summary>Light look for this run.</summary>
	public static bool Light => _light;

	public static ThemeVariant Variant => _light ? ThemeVariant.Light : ThemeVariant.Dark;

	/// <summary>The saved choice (what the next start will use), which may differ from <see cref="Light"/> until a restart.</summary>
	public static bool SavedLight
	{
		get
		{
			return ReadFile() ?? false;
		}
	}

	/// <summary>Main text: white on the dark look, near-black on the light one.</summary>
	public static ImmutableSolidColorBrush Text { get; } = Brush(0xFFFFFFFFu);

	public static ImmutableSolidColorBrush Brush(uint argb)
	{
		return new ImmutableSolidColorBrush(ColorOf(argb));
	}

	public static Avalonia.Media.Color ColorOf(uint argb)
	{
		argb = V2(argb);
		return Avalonia.Media.Color.FromUInt32(_light ? Map(argb) : argb);
	}

	/// <summary>
	/// v2.0 dark palette (owner's swatches, Dec 2026): the older accent and status colors move to the new ones, so every
	/// screen picks them up. Backgrounds, lines and text were already the same. Alpha is kept.
	/// Accents #5ce1e6 #3dc9d6 #fd904c #ff7700 · status #5fe0a0 #ff5f6d #ffe55f #ff7700.
	/// </summary>
	public static uint V2(uint argb)
	{
		uint a = argb & 0xFF000000u;
		uint rgb = argb & 0x00FFFFFFu;
		uint to = rgb switch
		{
			0x03B4C9u => 0x3DC9D6u, // accent teal
			0xFF914Du => 0xFD904Cu, // light orange
			0xFFD666u => 0xFFE55Fu, // yellow
			0xFFB347u => 0xFFE55Fu, // amber warning → status yellow
			0xFF6B6Bu => 0xFF5F6Du, // red
			// v1.5 UI pass: the Routes page's own shades onto the palette.
			0x1E9EA6u => 0x3DC9D6u, // routes teal → accent teal
			0xFF8A3Du => 0xFD904Cu, // routes orange → light orange
			0x3DDC84u => 0x5FE0A0u, // save green → status green
			0x0B1418u => 0x050C0Du, // ink → page dark
			_ => rgb
		};
		return a | to;
	}

	public static Avalonia.Media.Color Parse(string hex)
	{
		return ColorOf(Avalonia.Media.Color.Parse(hex).ToUInt32());
	}

	/// <summary>Saves the look for the next start. False when the file cannot be written.</summary>
	public static bool Save(bool light)
	{
		try
		{
			File.WriteAllText(Path.Combine(Uplink.Contracts.UserData.Folder, FileName), light ? "{ \"theme\": \"light\" }\n" : "{ \"theme\": \"dark\" }\n");
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
			return false;
		}
	}

	/// <summary>The light counterpart of a dark-theme colour (alpha kept).</summary>
	public static uint Map(uint argb)
	{
		uint a = argb >> 24;
		double r = ((argb >> 16) & 0xFF) / 255.0;
		double g = ((argb >> 8) & 0xFF) / 255.0;
		double b = (argb & 0xFF) / 255.0;
		RgbToHls(r, g, b, out double h, out double l, out double s);
		double l2;
		double s2 = s;
		if (s < 0.2 || l > 0.9)
		{
			// Neutrals: text and greys swap ends (light text becomes dark).
			l2 = 1.0 - l;
			s2 = Math.Min(s, 0.15);
		}
		else if (l < 0.12)
		{
			// Page and panel surfaces: the darkest becomes the lightest, tint mostly removed.
			l2 = 0.93 + l * 0.6;
			s2 = s * 0.4;
		}
		else if (l < 0.3)
		{
			// Borders, dividers and tinted fills: light, but darker than the surfaces so they still show.
			l2 = 0.92 - (l - 0.12) * 1.2;
			s2 = s * 0.45;
		}
		else if (l > 0.75)
		{
			// Pale tints used as text on a coloured fill: deep versions of the same hue.
			l2 = Math.Max(0.12, 1.0 - l);
		}
		else
		{
			// Accents: deep enough to read on white.
			l2 = Math.Min(l, 0.38);
		}
		l2 = Math.Clamp(l2, 0.03, 0.99);
		HlsToRgb(h, l2, s2, out r, out g, out b);
		return (a << 24) | ((uint)Math.Round(r * 255.0) << 16) | ((uint)Math.Round(g * 255.0) << 8) | (uint)Math.Round(b * 255.0);
	}

	private static bool ReadChoice()
	{
		string[] args = Environment.GetCommandLineArgs();
		if (args.Contains("--light"))
		{
			return true;
		}
		if (args.Contains("--dark"))
		{
			return false;
		}
		return ReadFile() ?? false;
	}

	private static bool? ReadFile()
	{
		try
		{
			string path = Path.Combine(Uplink.Contracts.UserData.Folder, FileName);
			if (!File.Exists(path))
			{
				return null;
			}
			using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
			return doc.RootElement.TryGetProperty("theme", out JsonElement theme) && theme.ValueKind == JsonValueKind.String && string.Equals(theme.GetString(), "light", StringComparison.OrdinalIgnoreCase);
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
		{
			return null;
		}
	}

	private static void RgbToHls(double r, double g, double b, out double h, out double l, out double s)
	{
		double max = Math.Max(r, Math.Max(g, b));
		double min = Math.Min(r, Math.Min(g, b));
		l = (max + min) / 2.0;
		if (max - min < 1e-9)
		{
			h = 0.0;
			s = 0.0;
			return;
		}
		double d = max - min;
		s = (l > 0.5) ? (d / (2.0 - max - min)) : (d / (max + min));
		if (max == r)
		{
			h = (g - b) / d + ((g < b) ? 6.0 : 0.0);
		}
		else if (max == g)
		{
			h = (b - r) / d + 2.0;
		}
		else
		{
			h = (r - g) / d + 4.0;
		}
		h /= 6.0;
	}

	private static void HlsToRgb(double h, double l, double s, out double r, out double g, out double b)
	{
		if (s < 1e-9)
		{
			r = g = b = l;
			return;
		}
		double q = (l < 0.5) ? (l * (1.0 + s)) : (l + s - l * s);
		double p = 2.0 * l - q;
		r = Hue(p, q, h + 1.0 / 3.0);
		g = Hue(p, q, h);
		b = Hue(p, q, h - 1.0 / 3.0);
	}

	private static double Hue(double p, double q, double t)
	{
		if (t < 0.0)
		{
			t += 1.0;
		}
		if (t > 1.0)
		{
			t -= 1.0;
		}
		if (t < 1.0 / 6.0)
		{
			return p + (q - p) * 6.0 * t;
		}
		if (t < 0.5)
		{
			return q;
		}
		if (t < 2.0 / 3.0)
		{
			return p + (q - p) * (2.0 / 3.0 - t) * 6.0;
		}
		return p;
	}
}
