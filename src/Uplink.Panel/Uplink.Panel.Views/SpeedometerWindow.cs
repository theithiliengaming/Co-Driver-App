using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// A round speedometer in the Interstellar colours: a 270° dial, cyan ticks, the speed arc running cyan to orange, an
/// orange needle and the speed in big figures. Used on the game (<see cref="SpeedometerWindow"/>) and as the preview in
/// Panels / HUD.
/// </summary>
public sealed class SpeedoDial : Control
{
	private static readonly Color Cyan = Color.FromRgb(3, 180, 201);
	private static readonly Color Ice = Color.FromRgb(92, 225, 230);
	private static readonly Color Orange = Color.FromRgb(255, 122, 0);
	private static readonly Color Panel = Color.FromRgb(10, 22, 24);
	private static readonly Typeface Figures = new Typeface(new FontFamily("Bahnschrift, Segoe UI, Inter, sans-serif"), FontStyle.Normal, FontWeight.Bold);
	private static readonly Typeface Small = new Typeface(new FontFamily("Bahnschrift, Segoe UI, Inter, sans-serif"), FontStyle.Normal, FontWeight.SemiBold);

	/// <summary>Metres a second, or null for no reading (the dial shows "--").</summary>
	public double? SpeedMs { get; set; }
	public double TopKmh { get; set; } = 200;
	public string Units { get; set; } = "kmh";
	public string Note { get; set; } = "";

	public override void Render(DrawingContext ctx)
	{
		double size = Math.Min(Bounds.Width, Bounds.Height);
		if (size < 20) return;
		if (OverlayGlass.On) { RenderInstrument(ctx, size); return; }
		Point c = new Point(Bounds.Width / 2, Bounds.Height / 2);
		double r = size / 2 - 4;
		ctx.DrawEllipse(new SolidColorBrush(Panel), new Pen(new SolidColorBrush(Color.FromArgb(160, Cyan.R, Cyan.G, Cyan.B)), Math.Max(1.5, size / 110)), c, r, r);

		// The dial runs from 225° (bottom left) clockwise to -45° (bottom right).
		const double start = 225, sweep = 270;
		Point At(double deg, double radius) { double a = deg * Math.PI / 180; return new Point(c.X + Math.Cos(a) * radius, c.Y - Math.Sin(a) * radius); }
		double top = Math.Max(10, TopKmh);
		var (topValue, unit) = SpeedReading.InUnits(top / 3.6, Units);
		double frac = SpeedMs is double s ? Math.Clamp(s * 3.6 / top, 0, 1) : 0;

		// Track and the speed arc (cyan, turning orange in the top quarter).
		double arcR = r * 0.80, arcW = Math.Max(3, size * 0.05);
		DrawArc(ctx, c, arcR, start, sweep, new Pen(new SolidColorBrush(Color.FromArgb(70, 200, 220, 230)), arcW, lineCap: PenLineCap.Flat));
		if (frac > 0)
		{
			double cyanPart = Math.Min(frac, 0.75);
			DrawArc(ctx, c, arcR, start, sweep * cyanPart, new Pen(new SolidColorBrush(Ice), arcW, lineCap: PenLineCap.Flat));
			if (frac > 0.75) DrawArc(ctx, c, arcR, start - sweep * 0.75, sweep * (frac - 0.75), new Pen(new SolidColorBrush(Orange), arcW, lineCap: PenLineCap.Flat));
		}

		// Ticks: ten big ones with their figures, small ones between.
		for (int i = 0; i <= 50; i++)
		{
			double deg = start - sweep * i / 50.0;
			bool big = i % 5 == 0;
			Color col = i >= 38 ? Orange : Cyan;
			ctx.DrawLine(new Pen(new SolidColorBrush(col), big ? Math.Max(1.5, size / 90) : Math.Max(0.8, size / 220)), At(deg, r * (big ? 0.62 : 0.67)), At(deg, r * 0.72));
			if (big && i % 10 == 0)
			{
				string label = (topValue * i / 50.0).ToString("0", CultureInfo.InvariantCulture);
				var ft = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Small, Math.Max(7, size * 0.055), new SolidColorBrush(Color.FromArgb(220, 230, 240, 245)));
				Point p = At(deg, r * 0.49);
				ctx.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
			}
		}

		// The needle.
		double needleDeg = start - sweep * frac;
		Point tip = At(needleDeg, r * 0.76);
		Point back = At(needleDeg + 180, r * 0.10);
		ctx.DrawLine(new Pen(new SolidColorBrush(Orange), Math.Max(2, size / 60), lineCap: PenLineCap.Round), back, tip);
		ctx.DrawEllipse(new SolidColorBrush(Panel), new Pen(new SolidColorBrush(Orange), Math.Max(1.5, size / 90)), c, size * 0.045, size * 0.045);

		// The speed in figures, and its units.
		string figure = SpeedMs is double ms ? SpeedReading.InUnits(ms, Units).Value.ToString("0", CultureInfo.InvariantCulture) : "--";
		var big1 = new FormattedText(figure, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Figures, size * 0.19, Brushes.White);
		ctx.DrawText(big1, new Point(c.X - big1.Width / 2, c.Y + r * 0.18));
		var unitText = new FormattedText(unit, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Small, Math.Max(7, size * 0.06), new SolidColorBrush(Ice));
		ctx.DrawText(unitText, new Point(c.X - unitText.Width / 2, c.Y + r * 0.18 + big1.Height - 2));
		if (Note.Length > 0)
		{
			var note = new FormattedText(Note, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Small, Math.Max(6, size * 0.045), new SolidColorBrush(Color.FromArgb(170, 200, 215, 225)));
			ctx.DrawText(note, new Point(c.X - note.Width / 2, c.Y - r * 0.32));
		}
	}

	/// <summary>
	/// v2.1 Instruments look: the Flight dial's style - dark glass disc, a thick ring in the theme's colour (its accent
	/// past three quarters), white ticks and the speed in the middle.
	/// </summary>
	private void RenderInstrument(DrawingContext ctx, double size)
	{
		Point c = new Point(Bounds.Width / 2, Bounds.Height / 2);
		double r = size / 2 - 3;
		Color inst = OverlayGlass.InstrumentColor, acc = OverlayGlass.AccentColor;
		TelemetryTheme t = OverlayGlass.Theme;
		var glass = new RadialGradientBrush { GradientStops = { new GradientStop(Color.FromUInt32(t.GlassTop), 0), new GradientStop(Color.FromUInt32(t.GlassBottom), 1) } };
		ctx.DrawEllipse(glass, new Pen(new SolidColorBrush(Color.FromUInt32(t.Edge)), Math.Max(1, size / 160)), c, r, r);
		double top = Math.Max(10, TopKmh);
		var (topValue, unit) = SpeedReading.InUnits(top / 3.6, Units);
		double frac = SpeedMs is double s ? Math.Clamp(s * 3.6 / top, 0, 1) : 0;
		const double start = 225, sweep = 270;
		Point At(double deg, double radius) { double a = deg * Math.PI / 180; return new Point(c.X + Math.Cos(a) * radius, c.Y - Math.Sin(a) * radius); }
		double arcR = r * 0.80, arcW = Math.Max(4, size * 0.07);
		DrawArc(ctx, c, arcR, start, sweep, new Pen(new SolidColorBrush(Color.FromArgb(40, inst.R, inst.G, inst.B)), arcW));
		if (frac > 0)
		{
			DrawArc(ctx, c, arcR, start, sweep * Math.Min(frac, 0.75), new Pen(new SolidColorBrush(inst), arcW));
			if (frac > 0.75) DrawArc(ctx, c, arcR, start - sweep * 0.75, sweep * (frac - 0.75), new Pen(new SolidColorBrush(acc), arcW));
		}
		var muted = new SolidColorBrush(Color.FromUInt32(TelemetryTheme.Muted));
		for (int i = 0; i <= 12; i++)
		{
			double deg = start - sweep * i / 12.0;
			bool big = i % 2 == 0;
			ctx.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb((byte)(big ? 150 : 70), 255, 255, 255)), Math.Max(1, size / 200)), At(deg, r * 0.62), At(deg, r * (big ? 0.55 : 0.58)));
			if (big)
			{
				var ft = new FormattedText((topValue * i / 12.0).ToString("0", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Small, Math.Max(7, size * 0.05), muted);
				Point p = At(deg, r * 0.45);
				ctx.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
			}
		}
		string figure = SpeedMs is double ms ? SpeedReading.InUnits(ms, Units).Value.ToString("0", CultureInfo.InvariantCulture) : "--";
		var big1 = new FormattedText(figure, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Figures, size * 0.2, Brushes.White);
		ctx.DrawText(big1, new Point(c.X - big1.Width / 2, c.Y - big1.Height / 2));
		var unitText = new FormattedText(unit.ToUpperInvariant(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Small, Math.Max(7, size * 0.055), muted);
		ctx.DrawText(unitText, new Point(c.X - unitText.Width / 2, c.Y + big1.Height / 2 - 2));
		if (Note.Length > 0)
		{
			var note = new FormattedText(Note, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Small, Math.Max(6, size * 0.045), new SolidColorBrush(acc));
			ctx.DrawText(note, new Point(c.X - note.Width / 2, c.Y + r * 0.62));
		}
	}

	private static void DrawArc(DrawingContext ctx, Point c, double radius, double fromDeg, double sweepDeg, IPen pen)
	{
		if (sweepDeg <= 0.01) return;
		int n = Math.Max(4, (int)(sweepDeg / 3));
		var geo = new StreamGeometry();
		using (var g = geo.Open())
		{
			for (int i = 0; i <= n; i++)
			{
				double a = (fromDeg - sweepDeg * i / n) * Math.PI / 180;
				Point p = new Point(c.X + Math.Cos(a) * radius, c.Y - Math.Sin(a) * radius);
				if (i == 0) g.BeginFigure(p, false); else g.LineTo(p);
			}
			g.EndFigure(false);
		}
		ctx.DrawGeometry(null, pen, geo);
	}
}

/// <summary>
/// The speedometer on the game. Drag to move, Ctrl + wheel to resize; Panels / HUD ▸ Speedometer sets its units and dial.
/// </summary>
public sealed class SpeedometerWindow : Window
{
	private readonly SpeedoDial _dial = new SpeedoDial();

	public SpeedometerWindow()
	{
		Title = "Uplink Speedometer";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Border root = new Border { Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.SizeAll), Child = _dial };
		ToolTip.SetTip(root, "Drag to move · Ctrl + wheel to resize");
		root.PointerPressed += (object? _, PointerPressedEventArgs e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e); };
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			if (!e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
			SpeedometerSettings.Set(SpeedometerSettings.Current with { Scale = Math.Round(SpeedometerSettings.Current.Scale + (e.Delta.Y > 0 ? 0.1 : -0.1), 2) });
			e.Handled = true;
		};
		PositionChanged += (object? _, PixelPointEventArgs e) =>
		{
			if (IsVisible && (SpeedometerSettings.Current.WindowX != e.Point.X || SpeedometerSettings.Current.WindowY != e.Point.Y))
				SpeedometerSettings.Set(SpeedometerSettings.Current with { WindowX = e.Point.X, WindowY = e.Point.Y });
		};
		Content = root;
		SpeedometerSettings.Changed += OnSettings;
		Closed += (object? _, EventArgs _) => SpeedometerSettings.Changed -= OnSettings;
		SpeedometerSettings s = SpeedometerSettings.Current;
		if (s.WindowX is { } x && s.WindowY is { } y)
		{
			WindowStartupLocation = WindowStartupLocation.Manual;
			Position = new PixelPoint(x, y);
		}
		Refresh();
	}

	/// <summary>The latest reading (a few times a second, from the main window's tick).</summary>
	public void Feed(SpeedReading reading)
	{
		SpeedometerSettings s = SpeedometerSettings.Current;
		_dial.SpeedMs = reading.SpeedMs;
		_dial.TopKmh = SpeedReading.DialTop(s.TopKmh, reading.PeakKmh);
		_dial.Units = s.Units;
		_dial.Note = reading.SpeedMs == null ? "no speed yet" : "";
		_dial.InvalidateVisual();
	}

	private void OnSettings() => Avalonia.Threading.Dispatcher.UIThread.Post(Refresh);

	private void Refresh()
	{
		SpeedometerSettings s = SpeedometerSettings.Current;
		Width = SpeedometerSettings.BaseSize * s.Scale;
		Height = SpeedometerSettings.BaseSize * s.Scale;
		if (s.WindowX is { } x && s.WindowY is { } y && (Position.X != x || Position.Y != y)) Position = new PixelPoint(x, y);
		Opacity = s.Opacity;
		_dial.Units = s.Units;
		_dial.InvalidateVisual();
	}
}
