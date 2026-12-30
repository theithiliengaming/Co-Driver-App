using System.Collections.Generic;
using Avalonia;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1.1: a telemetry panel's real size (at scale 1), for Configure Screen Overlay before the panel is on the game:
/// the panel is built and measured with the sample frame, once per look, theme and level. A panel open on the game
/// reports its own size, which wins.
/// </summary>
public static class TelemetrySizes
{
	private static readonly Dictionary<string, (double W, double H)> Measured = new();
	private static TelemetryData? _sample;

	public static (double W, double H)? Of(TelemetryPanelInfo info)
	{
		string key = info.Id + "|" + TelemetryPanelsSettings.Current.StyleKey(info.Id, onGame: true);
		if (Measured.TryGetValue(key, out var known)) return known;
		try
		{
			_sample ??= TelemetryData.Sample();
			var view = new TelemetryModuleView(info, onGame: true);
			view.Update(_sample);
			view.Measure(Size.Infinity);
			var size = (System.Math.Ceiling(view.DesiredSize.Width), System.Math.Ceiling(view.DesiredSize.Height));
			if (size.Item1 < 20 || size.Item2 < 20) return null;
			Measured[key] = size;
			return size;
		}
		catch (System.Exception) { return null; }
	}
}
