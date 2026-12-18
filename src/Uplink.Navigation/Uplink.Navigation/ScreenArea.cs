using System;

namespace Uplink.Navigation;

/// <summary>A rectangle on the screen (pixels).</summary>
public readonly record struct ScreenBox(double X, double Y, double W, double H)
{
	public double Right => X + W;
	public double Bottom => Y + H;
	public double CentreX => X + W / 2.0;
	public double CentreY => Y + H / 2.0;

	/// <summary>The box moved in by <paramref name="d"/> on every side (never smaller than 40 × 40).</summary>
	public ScreenBox Inset(double d)
	{
		d = Math.Max(0, Math.Min(d, Math.Min(W, H) / 2.0 - 20.0));
		return new ScreenBox(X + d, Y + d, W - 2 * d, H - 2 * d);
	}

	public bool Contains(double x, double y) => x >= X && x <= Right && y >= Y && y <= Bottom;
}

/// <summary>
/// Where things may go on the screen (Panels / HUD ▸ Monitor size and edge buffer):
/// <list type="bullet">
/// <item>the <b>screen</b>: the game's window, or the monitor size picked;</item>
/// <item>the <b>edge buffer</b> inboard of its edge: no panel goes there, and out-of-view party and team markers ride in it;</item>
/// <item>the <b>panel area</b> inside the buffer: panels live here, and their anchors and paddings are measured from its edges;</item>
/// <item>the <b>debug text</b> box (r_DisplayInfo, top right): no panel goes there either;</item>
/// <item>the <b>focus box</b> in the middle: with "keep party and team markers in focus", out-of-view markers ride its edge.</item>
/// </list>
/// </summary>
public static class ScreenArea
{
	/// <summary>
	/// The screen panels live on. A picked monitor size wins (from the game window's top-left when it runs, else 0,0);
	/// otherwise the game's window when it runs, else the main display.
	/// </summary>
	public static ScreenBox Screen(bool gameFound, double gameX, double gameY, double gameW, double gameH, (double W, double H)? picked, (double W, double H) mainDisplay)
	{
		if (picked is { } p && p.W > 0 && p.H > 0) return gameFound ? new ScreenBox(gameX, gameY, p.W, p.H) : new ScreenBox(0, 0, p.W, p.H);
		return gameFound && gameW > 0 && gameH > 0 ? new ScreenBox(gameX, gameY, gameW, gameH) : new ScreenBox(0, 0, mainDisplay.W, mainDisplay.H);
	}

	/// <summary>The panel area: the screen inside the edge buffer.</summary>
	public static ScreenBox PanelArea(ScreenBox screen, double buffer) => screen.Inset(buffer);

	/// <summary>The focus box: <paramref name="widthPct"/> × <paramref name="heightPct"/> of the screen, in its middle.</summary>
	public static ScreenBox Focus(ScreenBox screen, int widthPct, int heightPct)
	{
		double w = screen.W * Math.Clamp(widthPct, 20, 95) / 100.0, h = screen.H * Math.Clamp(heightPct, 20, 95) / 100.0;
		return new ScreenBox(screen.CentreX - w / 2.0, screen.CentreY - h / 2.0, w, h);
	}

	/// <summary>
	/// Where the debug text usually sits before Co-Driver has found it: the top-right corner (about a quarter of the
	/// width, a third of the height), relative to the screen's top-left.
	/// </summary>
	public static ScreenBox DefaultDebugText(double screenW, double screenH) => new ScreenBox(screenW * 0.74, 0, screenW * 0.26, screenH * 0.32);

	/// <summary>
	/// The point on the edge of <paramref name="ring"/> in direction (<paramref name="dx"/>, <paramref name="dy"/>) from
	/// its middle - where an out-of-view marker's arrow goes.
	/// </summary>
	public static (double X, double Y) EdgePoint(ScreenBox ring, double dx, double dy)
	{
		double halfW = Math.Max(1.0, ring.W / 2.0), halfH = Math.Max(1.0, ring.H / 2.0);
		if (Math.Abs(dx) < 1e-9 && Math.Abs(dy) < 1e-9) return (ring.CentreX, ring.Y);
		double t = Math.Min(Math.Abs(dx) > 1e-9 ? halfW / Math.Abs(dx) : double.MaxValue, Math.Abs(dy) > 1e-9 ? halfH / Math.Abs(dy) : double.MaxValue);
		return (ring.CentreX + dx * t, ring.CentreY + dy * t);
	}

	/// <summary>Moves a panel (left, top, w, h) to the nearest spot inside the area, keeping its size.</summary>
	public static (double Left, double Top) KeepInside(ScreenBox area, double left, double top, double w, double h) =>
		(Math.Clamp(left, area.X, Math.Max(area.X, area.Right - w)), Math.Clamp(top, area.Y, Math.Max(area.Y, area.Bottom - h)));
}
