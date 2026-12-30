using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Uplink.Navigation.Flight;

namespace Uplink.Panel.Views;

/// <summary>What the flight HUD shows, worked out each tick by the main window.</summary>
public sealed record FlightHudView(
	string Clock,
	string Status,
	string? Lap,
	string? Gate,
	FlightNextGate? Next,
	double? TurnDeg,
	string? Split,
	bool SplitFaster,
	FlightHeightWarning? Warning,
	double? AltitudeM,
	double? HeadingDeg,
	double? SpeedMs = null,
	string? Broken = null);

/// <summary>
/// The flight HUD (Co-Pilot): the practice clock, the next gate (how far, how much higher or lower, which way to turn),
/// your split against your best at each gate, altitude, and a TOO HIGH / TOO LOW warning near a course's ceiling or floor.
/// Drag to move, Ctrl + wheel for size, right-click to restart the course.
/// </summary>
public sealed class FlightHudWindow : Window
{
	private readonly Face _face = new Face();
	public event Action? RestartAsked;

	public FlightHudWindow()
	{
		Title = "Co-Pilot Flight HUD";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Content = _face;
		Cursor = new Cursor(StandardCursorType.SizeAll);
		PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			var p = e.GetCurrentPoint(this).Properties;
			if (p.IsLeftButtonPressed) BeginMoveDrag(e);
			else if (p.IsRightButtonPressed) RestartAsked?.Invoke();
		};
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			if (!e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
			var s = FlightHudSettings.Current;
			FlightHudSettings.Set(s with { Scale = Math.Round(s.Scale + (e.Delta.Y > 0 ? 0.1 : -0.1), 2) });
			e.Handled = true;
		};
		PositionChanged += (object? _, PixelPointEventArgs e) =>
		{
			if (IsVisible && (FlightHudSettings.Current.WindowX != e.Point.X || FlightHudSettings.Current.WindowY != e.Point.Y))
				FlightHudSettings.Set(FlightHudSettings.Current with { WindowX = e.Point.X, WindowY = e.Point.Y });
		};
		FlightHudSettings.Changed += OnSettings;
		Closed += (object? _, EventArgs _) => FlightHudSettings.Changed -= OnSettings;
		var st = FlightHudSettings.Current;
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
		var s = FlightHudSettings.Current;
		Width = FlightHudSettings.BaseWidth * s.Scale;
		Height = FlightHudSettings.BaseHeight * s.Scale;
		if (s.WindowX is { } x && s.WindowY is { } y && (Position.X != x || Position.Y != y)) Position = new PixelPoint(x, y);
		Opacity = s.Opacity;
		_face.Scale = s.Scale;
		_face.InvalidateVisual();
	}

	public void Display(FlightHudView view)
	{
		if (Equals(_face.View, view)) return;
		_face.View = view;
		_face.InvalidateVisual();
	}

	private sealed class Face : Control
	{
		public FlightHudView? View;
		public double Scale = 1.0;

		private static readonly IBrush Back = new SolidColorBrush(Color.FromArgb(205, 6, 14, 16));
		private static readonly IBrush Ink = Brushes.White;
		private static readonly IBrush Dim = new SolidColorBrush(Color.FromArgb(190, 207, 233, 245));
		private static readonly IBrush Accent = new SolidColorBrush(Color.FromRgb(255, 145, 77));
		private static readonly IBrush Cyan = new SolidColorBrush(Color.FromRgb(3, 180, 201));
		private static readonly IBrush Good = new SolidColorBrush(Color.FromRgb(95, 224, 160));
		private static readonly IBrush Bad = new SolidColorBrush(Color.FromRgb(255, 90, 90));
		private static readonly IBrush Amber = new SolidColorBrush(Color.FromRgb(255, 214, 102));
		private static readonly Typeface Mono = new Typeface(new FontFamily("Consolas, Cascadia Mono, monospace"), FontStyle.Normal, FontWeight.Bold);

		public override void Render(DrawingContext ctx)
		{
			double w = Bounds.Width, h = Bounds.Height, k = Scale;
			FlightHudView? v = View;
			bool outside = v?.Warning is { Outside: true };
			if (OverlayGlass.On)
			{
				ctx.DrawRectangle(OverlayGlass.Back(205), null, new Rect(0, 0, w, h), 3 * k, 3 * k);
				ctx.FillRectangle(OverlayGlass.Edge(Cyan), new Rect(0, 0, w, 3 * k));
			}
			else ctx.FillRectangle(Back, new Rect(0, 0, w, h), (float)(6 * k));
			if (outside) ctx.DrawRectangle(null, new Pen(Bad, 3 * k), new Rect(1.5 * k, 1.5 * k, w - 3 * k, h - 3 * k), (float)(6 * k));
			if (v == null)
			{
				Text(ctx, "FLIGHT HUD", w / 2, h / 2 - 9 * k, 15 * k, Dim, center: true);
				return;
			}
			double pad = 10 * k;
			// Top row: the clock, big; lap and gate on the right.
			Text(ctx, v.Clock, pad, 4 * k, 30 * k, Ink, center: false);
			double right = w - pad;
			if (v.Lap != null) TextRight(ctx, v.Lap, right, 6 * k, 14 * k, Cyan);
			if (v.Gate != null) TextRight(ctx, v.Gate, right, 24 * k, 12 * k, Dim);
			if (v.Split != null) TextRight(ctx, v.Split, right - 110 * k, 12 * k, 20 * k, v.SplitFaster ? Good : Bad);

			// Middle row: the next gate - name, distance, up or down, which way to turn.
			double y = 46 * k;
			if (v.Next is { } n)
			{
				string up = Math.Abs(n.AboveM) < 15 ? "LEVEL" : (n.AboveM > 0 ? "▲ " : "▼ ") + Metres(Math.Abs(n.AboveM));
				IBrush upBrush = Math.Abs(n.AboveM) < 15 ? Good : n.AboveM > 0 ? Cyan : Amber;
				Text(ctx, "NEXT " + n.Name, pad, y, 13 * k, Accent, center: false);
				Text(ctx, Metres(n.DistanceM), pad, y + 17 * k, 20 * k, Ink, center: false);
				Text(ctx, up, pad + 120 * k, y + 19 * k, 17 * k, upBrush, center: false);
				if (v.TurnDeg is double turn)
				{
					double a = Math.Abs(turn);
					string arrow = a < 8 ? "▲ AHEAD" : (turn < 0 ? "◀ " : "") + $"{a:0}°" + (turn > 0 ? " ▶" : "");
					TextRight(ctx, arrow, right, y + 19 * k, 17 * k, a < 8 ? Good : Ink);
				}
			}
			else Text(ctx, v.Status, pad, y + 6 * k, 14 * k, Dim, center: false);

			// Bottom row: the ceiling / floor warning, or altitude and heading.
			double by = h - 26 * k;
			if (v.Warning is { } wn)
			{
				IBrush b = wn.Outside ? Bad : Amber;
				string s = wn.Outside ? $"{wn.Text}  {Metres(wn.ByM)} OUT  {wn.Seconds:0.0} s" : wn.Text;
				if (wn.Outside) ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(70, 255, 60, 60)), new Rect(0, by - 4 * k, w, 26 * k));
				Text(ctx, s, w / 2, by, 17 * k, b, center: true);
			}
			else if (v.Broken != null)
			{
				ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(60, 255, 60, 60)), new Rect(0, by - 4 * k, w, 26 * k));
				Text(ctx, "DOESN'T COUNT - " + v.Broken.ToUpperInvariant(), w / 2, by, 15 * k, Bad, center: true);
			}
			else
			{
				string alt = v.AltitudeM is double am ? "ALT " + Metres(am) : "";
				string hdg = v.HeadingDeg is double hd ? "HDG " + ((int)Math.Round(((hd % 360) + 360) % 360) % 360).ToString("000", CultureInfo.InvariantCulture) + "°" : "";
				Text(ctx, alt, pad, by, 14 * k, Dim, center: false);
				TextRight(ctx, hdg, right, by, 14 * k, Dim);
				if (v.SpeedMs is double sp) Text(ctx, $"{sp:0} m/s", w / 2, by, 14 * k, Dim, center: true);
			}
		}

		private static string Metres(double m) => Math.Abs(m) >= 10000 ? $"{m / 1000:0.0} km" : Math.Abs(m) >= 1000 ? $"{m / 1000:0.00} km" : $"{m:0} m";

		private static void Text(DrawingContext ctx, string s, double x, double y, double size, IBrush brush, bool center)
		{
			if (s.Length == 0) return;
			FormattedText t = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Mono, Math.Max(6, size), brush);
			ctx.DrawText(t, new Point(center ? x - t.Width / 2 : x, y));
		}

		private static void TextRight(DrawingContext ctx, string s, double right, double y, double size, IBrush brush)
		{
			if (s.Length == 0) return;
			FormattedText t = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Mono, Math.Max(6, size), brush);
			ctx.DrawText(t, new Point(right - t.Width, y));
		}
	}
}
