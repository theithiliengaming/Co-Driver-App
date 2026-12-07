using System;
using Uplink.Ocr;

namespace Uplink.Capture;

public static class RoiCaptures
{
	public static IRoiCapture Create(CaptureMethod method, GameWindow window, HudLayout layout, out string? note)
	{
		note = null;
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
