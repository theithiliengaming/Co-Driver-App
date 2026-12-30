using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Panel;

/// <summary>
/// A colour theme for the Instruments look (v2.1): the instrument colour, a second colour, an accent, titles, the edge
/// and the glass's tint (top and bottom). Green, yellow and red keep their meaning in every theme. The themes after
/// ship makers are named for their look only (owner, 29 Dec 2026): colours, no logos.
/// </summary>
public sealed record TelemetryTheme(string Name, string Like, uint Instrument, uint Secondary, uint Accent, uint Title, uint Edge, uint GlassTop, uint GlassBottom)
{
	public static readonly TelemetryTheme Base = new("Interstellar", "Interstellar's own: teal, blue and orange", 0xFF5CE1E6, 0xFF4D8BFF, 0xFFFD904C, 0xFFFFFFFF, 0x3D5CE1E6, 0xA80E1E21, 0xBD081214);

	public static readonly IReadOnlyList<TelemetryTheme> All = new[]
	{
		Base,
		new TelemetryTheme("Skyline", "Pale sky blue and white, soft coral (like Crusader screens)", 0xFF8FD0FF, 0xFFC9E6FF, 0xFFFF9E86, 0xFFF4FAFF, 0x52AAD7FF, 0x9E1A283E, 0xBD0E1828),
		new TelemetryTheme("Hazard", "Amber and hazard orange on smoky glass (like Drake screens)", 0xFFFFB02E, 0xFFE8D3A0, 0xFFFF5A2A, 0xFFFFD98A, 0x4DFFB02E, 0xAD221A0E, 0xC7140F08),
		new TelemetryTheme("Xeno", "Purple with green accents (like alien ship screens)", 0xFFB88CFF, 0xFFD9C4FF, 0xFF5FF2B5, 0xFFF1E8FF, 0x4DB88CFF, 0xA81E1232, 0xC7100A1E),
		new TelemetryTheme("Hauler", "Lime and sea green, yellow accents (like MISC screens)", 0xFF86E36F, 0xFF3FC1A0, 0xFFFFCC4D, 0xFFEFFBE9, 0x4286E36F, 0xA8142014, 0xC20C140E),
		new TelemetryTheme("Gunmetal", "Steel blue and signal red on gunmetal (like Anvil screens)", 0xFFA9CBE6, 0xFF6B97C2, 0xFFFF5A4A, 0xFFE9F1F8, 0x42A9CBE6, 0xB31E242A, 0xCC12161A),
		new TelemetryTheme("Navy", "Strong blue and white, amber accents (like RSI screens)", 0xFF4DA3FF, 0xFFFFFFFF, 0xFFFFB347, 0xFFFFFFFF, 0x4D4DA3FF, 0xA80C1628, 0xC7060C18)
	};

	/// <summary>The theme by name; the base theme when there's none by that name.</summary>
	public static TelemetryTheme Named(string? name) =>
		All.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)) ?? Base;

	public static TelemetryTheme Current => Named(TelemetryPanelsSettings.Current.Theme);

	// The status colours, the same in every theme.
	public const uint Good = 0xFF5FE0A0;
	public const uint Minor = 0xFFFFE55F;
	public const uint Major = 0xFFFF5F6D;
	public const uint Muted = 0xFF9FB3B6;
	public const uint Off = 0xFF55676B;
	public const uint Quantum = 0xFFB598FF;
}
