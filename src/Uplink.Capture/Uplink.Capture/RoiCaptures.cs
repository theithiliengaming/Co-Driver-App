using System;
using Uplink.Ocr;

namespace Uplink.Capture;

public static class RoiCaptures
{
	public static IRoiCapture Create(CaptureMethod method, GameWindow window, HudLayout layout, out string? note)
	{
		note = null;
		if (!OperatingSystem.IsWindows())
		{
			// Uplink for Linux (v2.0): X11, or XWayland where the game runs under Wine.
			return new X11RoiCapture(window, layout);
		}
		if (method == CaptureMethod.Wgc)
		{
			try
			{
				return new WgcRoiCapture(window, layout);
			}
			catch (InvalidOperationException ex)
			{
				note = "Windows.Graphics.Capture could not start (" + ex.Message + ") - capturing with GDI instead.";
			}
		}
		return new GdiRoiCapture(window, layout);
	}
}
