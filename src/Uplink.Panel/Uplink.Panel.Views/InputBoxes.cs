using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Uplink.Navigation.Inputs;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.0.6: what the ship is being told to do, drawn small: a STRAFE box (left/right, forward/back) with an up/down bar,
/// ROLL and BOOST / BRAKE between, and a PITCH · YAW box. The same drawing serves Telemetry ▸ Inputs, the input overlay
/// and Flight Course ▸ Replay. (After CitizenSpooner's Spooner Systems "Stick Inputs"; drawn in Uplink's own way.)
/// </summary>
public sealed class InputBoxes : Control
{
	public InputState State { get; set; } = InputState.None;
	/// <summary>The background, 0 (none) to 1.</summary>
	public double Back { get; set; } = 0.35;
	public Color Accent { get; set; } = Color.FromRgb(127, 227, 255);

	public static Size Natural(double scale) => new(300 * scale, 92 * scale);

	protected override Size MeasureOverride(Size available)
	{
		Size n = Natural(1);
		double k = double.IsInfinity(available.Width) ? 1 : Math.Clamp(available.Width / n.Width, 0.5, 3);
		return Natural(k);
	}

	public override void Render(DrawingContext ctx) => Draw(ctx, new Rect(Bounds.Size), State, Back, Accent);

	private static readonly IBrush Label = new SolidColorBrush(Color.FromArgb(200, 230, 228, 222));
	private static readonly IPen Edge = new Pen(new SolidColorBrush(Color.FromArgb(120, 230, 228, 222)), 1);
	private static readonly IPen Cross = new Pen(new SolidColorBrush(Color.FromArgb(50, 230, 228, 222)), 1);

	/// <summary>Draws the inputs into <paramref name="r"/> (scaled to fit, 300 × 92 at 1×).</summary>
	public static void Draw(DrawingContext ctx, Rect r, InputState s, double back, Color accent)
	{
		double k = Math.Min(r.Width / 300, r.Height / 92);
		if (k <= 0) return;
		double x0 = r.X + (r.Width - 300 * k) / 2, y0 = r.Y + (r.Height - 92 * k) / 2;
		if (back > 0.01) ctx.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)(255 * Math.Clamp(back, 0, 1)), 8, 14, 18)), new Rect(x0, y0, 300 * k, 92 * k), (float)(8 * k));
		IBrush dot = new SolidColorBrush(accent);
		IBrush fill = new SolidColorBrush(Color.FromArgb(150, accent.R, accent.G, accent.B));
		double box = 64 * k, top = y0 + 20 * k;

		void Text(string t, double x, double y)
		{
			var ft = new FormattedText(t, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Inter, Segoe UI, sans-serif", FontStyle.Normal, FontWeight.SemiBold), 9 * k, Label);
			ctx.DrawText(ft, new Point(x, y));
		}
		void Square(double x, double hx, double vy, string name)
		{
			var rect = new Rect(x, top, box, box);
			ctx.DrawRectangle(null, Edge, rect, (float)(4 * k));
			ctx.DrawLine(Cross, new Point(x + box / 2, top + 3 * k), new Point(x + box / 2, top + box - 3 * k));
			ctx.DrawLine(Cross, new Point(x + 3 * k, top + box / 2), new Point(x + box - 3 * k, top + box / 2));
			ctx.DrawEllipse(dot, null, new Point(x + box / 2 + hx * (box / 2 - 5 * k), top + box / 2 - vy * (box / 2 - 5 * k)), 4.5 * k, 4.5 * k);
			Text(name, x, y0 + 5 * k);
		}
		void Upright(double x, double v, string name)
		{
			double w = 10 * k;
			ctx.DrawRectangle(null, Edge, new Rect(x, top, w, box), (float)(3 * k));
			double mid = top + box / 2, h = Math.Abs(v) * (box / 2 - 2 * k);
			ctx.FillRectangle(fill, v >= 0 ? new Rect(x + 1, mid - h, w - 2, h) : new Rect(x + 1, mid, w - 2, h));
			Text(name, x - 2 * k, y0 + 5 * k);
		}
		void Across(double x, double y, double w, double v, string name)
		{
			double hgt = 10 * k;
			ctx.DrawRectangle(null, Edge, new Rect(x, y, w, hgt), (float)(3 * k));
			double mid = x + w / 2, len = Math.Abs(v) * (w / 2 - 2 * k);
			ctx.FillRectangle(fill, v >= 0 ? new Rect(mid, y + 1, len, hgt - 2) : new Rect(mid - len, y + 1, len, hgt - 2));
			Text(name, x, y - 12 * k);
		}
		void Light(double x, double y, double w, bool on, string name)
		{
			var rect = new Rect(x, y, w, 14 * k);
			ctx.DrawRectangle(on ? dot : null, Edge, rect, (float)(3 * k));
			var ft = new FormattedText(name, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Inter, Segoe UI, sans-serif", FontStyle.Normal, FontWeight.Bold), 8.5 * k, on ? Brushes.Black : Label);
			ctx.DrawText(ft, new Point(x + (w - ft.Width) / 2, y + (14 * k - ft.Height) / 2));
		}

		double x = x0 + 10 * k;
		Square(x, s.Lateral, s.Longitudinal, "STRAFE");
		Upright(x + box + 6 * k, s.Vertical, "UP");
		double mx = x + box + 24 * k, mw = 300 * k - 2 * (box + 34 * k) - 10 * k;
		Across(mx, top + 14 * k, mw, s.Roll, "ROLL");
		Light(mx, top + 34 * k, mw / 2 - 2 * k, s.Boost > 0, "BOOST");
		Light(mx + mw / 2 + 2 * k, top + 34 * k, mw / 2 - 2 * k, s.Brake > 0, "BRAKE");
		Square(x0 + 300 * k - 10 * k - box, s.Yaw, s.Pitch, "PITCH · YAW");
	}
}
