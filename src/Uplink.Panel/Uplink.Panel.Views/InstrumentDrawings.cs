using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Uplink.Navigation.Inputs;

namespace Uplink.Panel.Views;

/// <summary>
/// Flight's dial: speed (the theme's instrument color) and boost (its accent) in a ring open at the bottom, and
/// altitude round the top as a white arc from 0 at the left to the scale's top at the right, with a marker and the
/// value that move along it (owner, 29 Dec 2026).
/// </summary>
internal sealed class FlightDial : Control
{
	public const double W = 164, H = 142;
	private const double R1 = 46, R2 = 37, RA = 60;
	private static readonly Point C = new(82, 92);

	public double? Speed, Boost, Altitude;
	private double _speedTop = 100, _altTop = 1000;
	public int Level = 1;
	public Color Instrument, Accent;
	private static readonly IBrush White = Brushes.White;
	private static readonly IBrush Muted = Draw.Brush(Color.FromUInt32(TelemetryTheme.Muted));

	public FlightDial() { IsHitTestVisible = false; }

	protected override Size MeasureOverride(Size available) => new(W, H);

	public void Set(double? speed, double? boost, double? altitude)
	{
		Speed = speed;
		Boost = boost;
		Altitude = altitude;
		// The scales only grow (no jumping back and forth); a new session starts them again.
		if (speed is double s) _speedTop = Math.Max(_speedTop, Draw.Nice(Math.Abs(s)));
		if (altitude is double a) _altTop = Math.Max(_altTop, Draw.Nice(Math.Max(0, a) * 1.1));
		InvalidateVisual();
	}

	public override void Render(DrawingContext ctx)
	{
		double sf = Speed is double s ? Math.Clamp(Math.Abs(s) / _speedTop, 0, 1) : 0;
		double bf = Boost is double b ? Math.Clamp(b, 0, 1) : 0;
		Draw.Line(ctx, C, new Arc(R1, 7, 225, 270, Draw.Fade(Instrument, 0.16)));
		Draw.Line(ctx, C, new Arc(R1, 7, 225, 270 * sf, Instrument));
		Draw.Line(ctx, C, new Arc(R2, 3.5, 225, 270, Draw.Fade(Accent, 0.16)));
		Draw.Line(ctx, C, new Arc(R2, 3.5, 225, 270 * bf, Accent));
		// Altitude over the top: left (0) to right (the scale's top).
		var faint = Color.FromArgb(46, 255, 255, 255);
		Draw.Line(ctx, C, new Arc(RA, 1.5, 270, 180, faint));
		var tick = new Pen(Draw.Brush(Color.FromArgb(128, 255, 255, 255)), 1);
		for (int k = 0; k <= 10; k++)
		{
			double a = 270 + k * 18;
			ctx.DrawLine(tick, Draw.At(C, RA, a), Draw.At(C, RA + (k % 5 == 0 ? 3.5 : 1.8), a));
		}
		double tagAt = double.NaN, tagHalf = 0;
		if (Altitude is double alt)
		{
			double f = Math.Clamp(alt / _altTop, 0, 1);
			double th = 270 + f * 180;
			Draw.Line(ctx, C, new Arc(RA, 1.5, 270, f * 180, Color.FromArgb(190, 255, 255, 255)));
			// The marker points in at the ring.
			var g = new StreamGeometry();
			using (var sg = g.Open())
			{
				sg.BeginFigure(Draw.At(C, RA + 1, th), true);
				sg.LineTo(Draw.At(C, RA + 9, th - 4.5));
				sg.LineTo(Draw.At(C, RA + 9, th + 4.5));
				sg.EndFigure(true);
			}
			ctx.DrawGeometry(White, null, g);
			if (Level < 3)
			{
				// v2.1.2 (owner): the tag curves round the dial just outside the marker, centered on it. The dial's box
				// has room for it all the way round, so it never clips.
				tagHalf = Draw.CurvedText(ctx, Draw.Short(alt), C, RA + 11, th, 10, White);
				tagAt = th;
			}
		}
		if (Level == 1)
		{
			// The scale's ends, outside the speed ring: 0 at the left, the top at the right - each one stepping aside
			// while the curved tag passes over its end.
			bool nearLeft = !double.IsNaN(tagAt) && tagAt - tagHalf < 270 + 14;
			bool nearRight = !double.IsNaN(tagAt) && tagAt + tagHalf > 450 - 14;
			if (!nearLeft) Draw.Text(ctx, "0", new Point(C.X - RA + 5, C.Y + 12), 8.5, Muted, FontWeight.Medium, TextAlignment.Right);
			if (!nearRight) Draw.Text(ctx, Draw.Short(_altTop), new Point(C.X + RA - 5, C.Y + 12), 8.5, Muted, FontWeight.Medium, TextAlignment.Left);
		}
		Draw.Text(ctx, Speed is double sp ? $"{Math.Abs(sp):0}" : "-", new Point(C.X, C.Y + 2), 26, White, FontWeight.Bold);
		Draw.Text(ctx, "M/S", new Point(C.X, C.Y + 19), 8.5, Muted);
		if (Level == 1) Draw.Text(ctx, Boost is double bo ? $"BOOST {bo * 100:0}% LEFT" : "BOOST", new Point(C.X, C.Y + 36), 8.5, Draw.Brush(Accent));
	}
}

/// <summary>A heading tape: ticks every 5°, numbers every 15°, the heading boxed in the middle.</summary>
internal sealed class HeadingTape : Control
{
	public double? Heading;
	public int Level = 1;
	public Color Instrument;
	private static readonly IBrush Muted = Draw.Brush(Color.FromUInt32(TelemetryTheme.Muted));

	public HeadingTape() { IsHitTestVisible = false; Height = 24; ClipToBounds = true; }

	public override void Render(DrawingContext ctx)
	{
		double w = Bounds.Width, h = Bounds.Height, mid = w / 2;
		ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(8, 255, 255, 255)), new Rect(0, 0, w, h));
		var edge = new Pen(new SolidColorBrush(Color.FromArgb(22, 255, 255, 255)), 1);
		ctx.DrawLine(edge, new Point(0, 0.5), new Point(w, 0.5));
		ctx.DrawLine(edge, new Point(0, h - 0.5), new Point(w, h - 0.5));
		if (Heading is not double hd) { Draw.Text(ctx, "-", new Point(mid, h / 2), 11, Muted); return; }
		const double pxPerDeg = 2.4;
		var major = new Pen(new SolidColorBrush(Color.FromArgb(115, 255, 255, 255)), 1);
		var minor = new Pen(new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), 1);
		int first = (int)Math.Floor((hd - mid / pxPerDeg) / 5) * 5;
		for (int d = first; d <= hd + mid / pxPerDeg; d += 5)
		{
			double x = mid + (d - hd) * pxPerDeg;
			bool big = ((d % 15) + 15) % 15 == 0;
			ctx.DrawLine(big ? major : minor, new Point(x, h), new Point(x, h - (big ? 6 : 4)));
			if (big && Level < 3 && Math.Abs(x - mid) > 36)
			{
				int n = ((d % 360) + 360) % 360;
				string label = n switch { 0 => "N", 90 => "E", 180 => "S", 270 => "W", _ => n.ToString("000") };
				Draw.Text(ctx, label, new Point(x, 9), 9, label.Length == 1 ? Brushes.White : Muted, FontWeight.SemiBold);
			}
		}
		var box = new Rect(mid - 31, 1, 62, h - 2);
		ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(245, 10, 22, 24)), box);
		ctx.DrawRectangle(new Pen(Draw.Brush(Instrument), 1), box);
		int hh = ((int)Math.Round(hd) % 360 + 360) % 360;
		string card = hh switch { >= 338 or < 23 => "N", < 68 => "NE", < 113 => "E", < 158 => "SE", < 203 => "S", < 248 => "SW", < 293 => "W", _ => "NW" };
		Draw.Text(ctx, $"{hh:000}°", new Point(mid - 6, h / 2), 12, Brushes.White, FontWeight.Bold);
		Draw.Text(ctx, card, new Point(mid + 19, h / 2), 9, Draw.Brush(Instrument), FontWeight.SemiBold);
	}
}

/// <summary>
/// Ship's picture: the shield faces as arcs round a top-down ship (one bubble, front and back, or four faces), the
/// hull as a ring inside them. A generic ship for now (owner, 29 Dec 2026).
/// </summary>
internal sealed class ShieldShip : Control
{
	public const double Size = 128;
	public List<double> Faces = new();
	public double? Level, Hull;
	public int Detail = 1;
	public Color Instrument, Accent;
	private static readonly Geometry Ship = Geometry.Parse("M64 38 L72 58 L86 66 L72 70 L66 88 L64 84 L62 88 L56 70 L42 66 L56 58 Z");

	public ShieldShip() { IsHitTestVisible = false; }

	protected override Size MeasureOverride(Size available) => new(Size, Size);

	private Color Of(double v) => v >= 0.6 ? Instrument : v >= 0.25 ? Accent : Color.FromUInt32(TelemetryTheme.Major);

	public override void Render(DrawingContext ctx)
	{
		var c = new Point(64, 64);
		const double R = 54, span = 70;
		// Front, back, left, right: centers up, down, left, right.
		double[] centres = Faces.Count == 2 ? new double[] { 0, 180 } : new double[] { 0, 180, 270, 90 };
		if (Faces.Count <= 1)
		{
			double v = Faces.Count == 1 ? Faces[0] : Level ?? 0;
			Draw.Line(ctx, c, new Arc(R, 6, 0, 360, Draw.Fade(Of(v), 0.15)));
			if (Faces.Count == 1 || Level != null) Draw.Line(ctx, c, new Arc(R, 6, 0, 360 * Math.Clamp(v, 0, 1), Of(v)));
		}
		else
		{
			double sp = Faces.Count == 2 ? 160 : span;
			for (int i = 0; i < centres.Length && i < Faces.Count; i++)
			{
				double v = Math.Clamp(Faces[i], 0, 1);
				Draw.Line(ctx, c, new Arc(R, 6, centres[i] - sp / 2, sp, Draw.Fade(Of(v), 0.15)));
				Draw.Line(ctx, c, new Arc(R, 6, centres[i] - sp * v / 2, sp * v, Of(v)));
			}
		}
		Color hullColour = Hull is double h ? (h >= 0.6 ? Color.FromUInt32(TelemetryTheme.Good) : h >= 0.3 ? Color.FromUInt32(TelemetryTheme.Minor) : Color.FromUInt32(TelemetryTheme.Major)) : Color.FromUInt32(TelemetryTheme.Off);
		Draw.Line(ctx, c, new Arc(40, 3, 0, 360, Draw.Fade(hullColour, 0.15)));
		if (Hull is double hv) Draw.Line(ctx, c, new Arc(40, 3, 0, 360 * Math.Clamp(hv, 0, 1), hullColour));
		using (ctx.PushTransform(Matrix.CreateTranslation(-64, -61) * Matrix.CreateScale(1.15, 1.15) * Matrix.CreateTranslation(64, 64)))
			ctx.DrawGeometry(new SolidColorBrush(Color.FromArgb(33, 255, 255, 255)), new Pen(new SolidColorBrush(Color.FromArgb(215, 255, 255, 255)), 1.1, lineJoin: PenLineJoin.Round), Ship);
		if (Detail < 3 && Faces.Count >= 2)
		{
			var spots = Faces.Count == 2
				? new (Point P, TextAlignment A)[] { (new Point(64, 4), TextAlignment.Center), (new Point(64, 124), TextAlignment.Center) }
				: new (Point P, TextAlignment A)[] { (new Point(64, 4), TextAlignment.Center), (new Point(64, 124), TextAlignment.Center), (new Point(3, 64), TextAlignment.Left), (new Point(125, 64), TextAlignment.Right) };
			for (int i = 0; i < spots.Length && i < Faces.Count; i++)
			{
				double v = Faces[i];
				IBrush b = v >= 0.6 ? Brushes.White : Draw.Brush(Of(v));
				Draw.Text(ctx, $"{v * 100:0}", spots[i].P, 9.5, b, FontWeight.SemiBold, spots[i].A);
			}
		}
	}
}

/// <summary>
/// Vector: which way you're asking the ship to go, from your stick, throttle and keys (Telemetry ▸ Inputs). A
/// top-down box (strafe and forward or back), a bar for up and down, and pitch, yaw and roll as small needles.
/// </summary>
internal sealed class VectorView : Control
{
	public InputState Input = InputState.None;
	public int Level = 1;
	public Color Instrument, Accent;
	private static readonly IBrush Muted = Draw.Brush(Color.FromUInt32(TelemetryTheme.Muted));
	private const double Box = 82;

	public VectorView() { IsHitTestVisible = false; }

	protected override Size MeasureOverride(Size available) => new(double.IsInfinity(available.Width) ? 276 : available.Width, Box);

	public override void Render(DrawingContext ctx)
	{
		var faint = new Pen(new SolidColorBrush(Color.FromArgb(26, 255, 255, 255)), 1);
		var box = new Rect(0.5, 0.5, Box - 1, Box - 1);
		ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(6, 255, 255, 255)), box);
		ctx.DrawRectangle(faint, box);
		var c = new Point(Box / 2, Box / 2);
		double r = Box / 2 - 8;
		ctx.DrawEllipse(null, faint, c, r, r);
		ctx.DrawEllipse(null, faint, c, r / 2, r / 2);
		ctx.DrawLine(faint, new Point(c.X, 4), new Point(c.X, Box - 4));
		ctx.DrawLine(faint, new Point(4, c.Y), new Point(Box - 4, c.Y));
		double x = Math.Clamp(Input.Lateral, -1, 1), y = Math.Clamp(Input.Longitudinal, -1, 1);
		var tip = new Point(c.X + x * r, c.Y - y * r);
		ctx.DrawLine(new Pen(Draw.Brush(Instrument), 2.5, lineCap: PenLineCap.Round), c, tip);
		ctx.DrawEllipse(Draw.Brush(Instrument), null, tip, 3.5, 3.5);
		var ship = new StreamGeometry();
		using (var s = ship.Open())
		{
			s.BeginFigure(new Point(c.X, c.Y - 7), true);
			s.LineTo(new Point(c.X + 5, c.Y + 5));
			s.LineTo(new Point(c.X, c.Y + 2));
			s.LineTo(new Point(c.X - 5, c.Y + 5));
			s.EndFigure(true);
		}
		ctx.DrawGeometry(Brushes.White, null, ship);
		// Up and down.
		var bar = new Rect(Box + 4, 0.5, 10, Box - 1);
		ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(10, 255, 255, 255)), bar);
		ctx.DrawRectangle(faint, bar);
		ctx.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)), 1), new Point(bar.X - 1, Box / 2), new Point(bar.Right + 1, Box / 2));
		double v = Math.Clamp(Input.Vertical, -1, 1);
		double hgt = Math.Abs(v) * (Box / 2 - 1);
		ctx.FillRectangle(Draw.Brush(Accent), new Rect(bar.X + 1, v >= 0 ? Box / 2 - hgt : Box / 2, bar.Width - 2, hgt));
		// Pitch, yaw, roll.
		double left = Box + 22, each = (Bounds.Width - left) / 3;
		var names = new[] { ("Pitch", Input.Pitch), ("Yaw", Input.Yaw), ("Roll", Input.Roll) };
		for (int i = 0; i < 3; i++)
		{
			var (name, val) = names[i];
			double a = Math.Clamp(val, -1, 1) * 120;
			var dc = new Point(left + each * i + each / 2, 24);
			Color col = Math.Abs(val) > 0.66 ? Accent : Instrument;
			Draw.Line(ctx, dc, new Arc(17, 3, -150, 300, Color.FromArgb(36, 255, 255, 255)));
			if (Math.Abs(a) > 0.5) Draw.Line(ctx, dc, new Arc(17, 3, Math.Min(0, a), Math.Abs(a), col));
			ctx.DrawLine(new Pen(Brushes.White, 1.5, lineCap: PenLineCap.Round), dc, Draw.At(dc, 15, a));
			ctx.DrawEllipse(Brushes.White, null, dc, 2, 2);
			if (Level < 3) Draw.Text(ctx, $"{val * 100:+0;-0;0}%", new Point(dc.X, 54), 10.5, Brushes.White, FontWeight.SemiBold);
			if (Level == 1) Draw.Text(ctx, name.ToUpperInvariant(), new Point(dc.X, 69), 8, Muted);
		}
	}
}
