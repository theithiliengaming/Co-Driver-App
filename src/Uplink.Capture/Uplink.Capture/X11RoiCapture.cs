using System;
using Uplink.Ocr;

namespace Uplink.Capture;

/// <summary>
/// Uplink for Linux (v2.0): reads the r_DisplayInfo corner of Star Citizen's window with X11. It reads the game window
/// itself first, so Uplink's own panels drawn over the game aren't in the picture; when that comes back black (no
/// compositor, or the game draws straight to the screen) it reads that part of the screen instead.
/// </summary>
public sealed class X11RoiCapture : IRoiCapture
{
	private readonly GameWindow _window;
	private readonly HudLayout _layout;
	private byte[] _bgra = Array.Empty<byte>();
	private bool _fromScreen;

	public X11RoiCapture(GameWindow window, HudLayout layout)
	{
		if (!X11.Available) throw new InvalidOperationException("no X11 display (DISPLAY isn't set, or this isn't an X11 or XWayland desktop)");
		_window = window;
		_layout = layout;
	}

	public string Name => _fromScreen ? "X11 (screen)" : "X11 (game window)";

	public long BlackFrames { get; private set; }

	public CaptureResult Capture(out ReadOnlySpan<byte> bgra)
	{
		bgra = default;
		GameWindowState w = _window.Resolve();
		if (!w.Found) return CaptureResult.Failed("window '" + _window.Title + "' not found");
		ResolvedArea area = CaptureArea.Resolve(_layout, w.X, w.Y, w.Width, w.Height);
		if (!area.Ok) return CaptureResult.Failed("base box " + area.Problem);
		int width = _layout.Width, height = _layout.Height;
		if (_bgra.Length != width * height * 4) _bgra = new byte[width * height * 4];
		bool ok = !_fromScreen && X11.Grab(w.Handle, area.X - w.X, area.Y - w.Y, width, height, _bgra);
		if (ok && GdiRoiCapture.IsBlack(_bgra)) ok = false;
		if (!ok)
		{
			// The window's own pixels weren't there: read the screen where the corner is.
			if (!X11.Grab(0, area.X, area.Y, width, height, _bgra)) return CaptureResult.Failed("X11 couldn't read the HUD corner");
			_fromScreen = true;
		}
		if (GdiRoiCapture.IsBlack(_bgra))
		{
			BlackFrames++;
			return CaptureResult.Failed("captured ROI is uniformly black");
		}
		bgra = _bgra;
		return new CaptureResult(Ok: true, width, height, width * 4, null);
	}

	public void Dispose() { }
}
