using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// The heading tape: a wide compass strip like the game's own, but bigger and always there - ground vehicles lose the
/// game's heading. It turns with your direction of travel (the camera's when you stand still) on a moon or planet.
/// Drag to move, Ctrl + wheel for size, Shift + wheel for width.
/// </summary>
public sealed class HeadingTapeWindow : Window
{
	private readonly Tape _tape = new Tape();

	public HeadingTapeWindow()
	{
		Title = "Co-Driver Heading";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Content = _tape;
		Cursor = new Cursor(StandardCursorType.SizeAll);
		PointerPressed += (object? _, PointerPressedEventArgs e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e); };
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			var s = HeadingTapeSettings.Current;
			if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) HeadingTapeSettings.Set(s with { Scale = Math.Round(s.Scale + (e.Delta.Y > 0 ? 0.1 : -0.1), 2) });
			else if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) HeadingTapeSettings.Set(s with { Width = s.Width + (e.Delta.Y > 0 ? 40 : -40) });
			else return;
			e.Handled = true;
		};
		PositionChanged += (object? _, PixelPointEventArgs e) =>
		{
			if (IsVisible && (HeadingTapeSettings.Current.WindowX != e.Point.X || HeadingTapeSettings.Current.WindowY != e.Point.Y))
				HeadingTapeSettings.Set(HeadingTapeSettings.Current with { WindowX = e.Point.X, WindowY = e.Point.Y });
		};
		HeadingTapeSettings.Changed += OnSettings;
		Closed += (object? _, EventArgs _) => HeadingTapeSettings.Changed -= OnSettings;
		var st = HeadingTapeSettings.Current;
		if (st.WindowX is { } x && st.WindowY is { } y)
		{
			WindowStartupLocation = WindowStartupLocation.Manual;
			Position = new PixelPoint(x, y);
		}
		Apply();
	}

	private void OnSettings() => Avalonia.Threading.Dispatcher.UIThread.Post(Apply);

	private void Apply()
	{
		var s = HeadingTapeSettings.Current;
		Width = s.Width;
		Height = HeadingTapeSettings.BaseHeight * s.Scale;
		if (s.WindowX is { } x && s.WindowY is { } y && (Position.X != x || Position.Y != y)) Position = new PixelPoint(x, y);
		Opacity = s.Opacity;
		_tape.Span = s.SpanDeg;
		_tape.Scale = s.Scale;
		_tape.InvalidateVisual();
	}

	/// <summary>The heading to show (compass degrees), or null when it isn't known.</summary>
	public void SetHeading(double? deg)
	{
		if (Nullable.Equals(_tape.Heading, deg)) return;
		_tape.Heading = deg;
		_tape.InvalidateVisual();
	}

	private sealed class Tape : Control
	{
		public double? Heading;
		public double Span = 120;
		public double Scale = 1.0;

		private static readonly IBrush Back = new SolidColorBrush(Color.FromArgb(200, 6, 14, 16));
		private static readonly IBrush Ink = Brushes.White;
		private static readonly IBrush Accent = new SolidColorBrush(Color.FromRgb(255, 145, 77));
		private static readonly IBrush Cyan = new SolidColorBrush(Color.FromRgb(3, 180, 201));
		private static readonly Typeface Face = new Typeface(new FontFamily("Consolas, Cascadia Mono, monospace"), FontStyle.Normal, FontWeight.Bold);

		public override void Render(DrawingContext ctx)
		{
			double w = Bounds.Width, h = Bounds.Height, k = Scale;
			ctx.FillRectangle(Back, new Rect(0, 0, w, h), (float)(6 * k));
			double tapeTop = 22 * k;
			double mid = w / 2;
			if (Heading is not { } hd)
			{
				Text(ctx, "HEADING ---", mid, (h - 14 * k) / 2, 14 * k, Muted(), center: true);
				return;
			}
			double perDeg = w / Span;
			using (ctx.PushClip(new Rect(0, tapeTop - 2, w, h - tapeTop + 2)))
			{
				int first = (int)Math.Floor(hd - Span / 2) / 5 * 5 - 5;
				for (int d = first; d <= hd + Span / 2 + 5; d += 5)
				{
					double x = mid + (d - hd) * perDeg;
					int n = ((d % 360) + 360) % 360;
					bool major = n % 15 == 0;
					Pen tick = new Pen(Ink, major ? 2 * k : 1 * k);
					ctx.DrawLine(tick, new Point(x, tapeTop), new Point(x, tapeTop + (major ? 10 : 6) * k));
					if (major)
					{
						string? card = HeadingTapeSettings.Cardinal(n);
						string label = card ?? n.ToString("000", CultureInfo.InvariantCulture);
						Text(ctx, label, x, tapeTop + 12 * k, (card != null ? 15 : 12) * k, card == "N" ? Accent : card != null ? Cyan : Ink, center: true);
					}
				}
			}
			// The current heading: a pointer and a big readout above the tape.
			StreamGeometry g = new StreamGeometry();
			using (var gc = g.Open())
			{
				gc.BeginFigure(new Point(mid - 7 * k, tapeTop - 1), true);
				gc.LineTo(new Point(mid + 7 * k, tapeTop - 1));
				gc.LineTo(new Point(mid, tapeTop + 8 * k));
				gc.EndFigure(true);
			}
			ctx.DrawGeometry(Accent, null, g);
			int now = (int)Math.Round(((hd % 360) + 360) % 360) % 360;
			Text(ctx, now.ToString("000", CultureInfo.InvariantCulture) + "°", mid, 1 * k, 18 * k, Ink, center: true);
		}

		private static IBrush Muted() => new SolidColorBrush(Color.FromArgb(190, 207, 233, 245));

		private static void Text(DrawingContext ctx, string s, double x, double y, double size, IBrush brush, bool center)
		{
			FormattedText t = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Face, Math.Max(6, size), brush);
			ctx.DrawText(t, new Point(center ? x - t.Width / 2 : x, y));
		}
	}
}
