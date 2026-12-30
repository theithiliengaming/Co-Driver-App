using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1: the Co-Driver and Co-Pilot panels on the game in the Instruments look (owner, 30 Dec 2026): the same panels
/// and ideas, on dark glass in the telemetry theme's tint, with the one coloured edge they always had - in the theme's
/// colour unless the colour means something (the turn's side, a race state). Panels / HUD ▸ Look switches it back to
/// Classic.
/// </summary>
internal static class OverlayGlass
{
	public static bool On => OverlayExtras.Current.PanelLook != "classic";

	public static TelemetryTheme Theme => TelemetryTheme.Current;

	/// <summary>The panel's background: the theme's glass, or Classic's dark teal-black.</summary>
	public static IBrush Back(byte classicAlpha = 204)
	{
		if (!On) return new ImmutableSolidColorBrush(Color.FromArgb(classicAlpha, 5, 12, 13));
		Color top = Color.FromUInt32(Theme.GlassTop), bottom = Color.FromUInt32(Theme.GlassBottom);
		return new LinearGradientBrush
		{
			StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
			EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
			GradientStops = { new GradientStop(top, 0), new GradientStop(bottom, 1) }
		};
	}

	/// <summary>The one coloured edge: the theme's instrument colour, or the panel's own in Classic.</summary>
	public static IBrush Edge(IBrush classic) => On ? new ImmutableSolidColorBrush(Color.FromUInt32(Theme.Instrument)) : classic;

	public static IBrush Accent(IBrush classic) => On ? new ImmutableSolidColorBrush(Color.FromUInt32(Theme.Accent)) : classic;

	public static Color InstrumentColor => Color.FromUInt32(Theme.Instrument);
	public static Color AccentColor => Color.FromUInt32(Theme.Accent);

	public static CornerRadius Corners(double classic = 6) => new(On ? 3 : classic);

	/// <summary>See-through, and blurred behind where Windows allows it, in the Instruments look.</summary>
	public static WindowTransparencyLevel[] Transparency => On
		? new[] { WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Transparent }
		: new[] { WindowTransparencyLevel.Transparent };

	/// <summary>A panel's frame in the current look, keeping its one coloured edge.</summary>
	public static void Frame(Border b, IBrush classicEdge, double classicCorner = 6, byte classicAlpha = 204)
	{
		b.Background = Back(classicAlpha);
		b.CornerRadius = Corners(classicCorner);
		b.BorderBrush = Edge(classicEdge);
	}
}
