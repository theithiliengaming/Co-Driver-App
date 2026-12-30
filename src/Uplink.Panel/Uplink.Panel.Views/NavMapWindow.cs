using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Collections;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Navigation;
using Uplink.Panel.Interop;

namespace Uplink.Panel.Views;

/// <summary>One thing on the Nav Map, already turned heading-up: km to the right of and ahead of the racer.</summary>
public sealed record NavMapMark(
	string Id,
	string Name,
	string Icon,
	string Colour,
	double Right,
	double Ahead,
	double Opacity,
	bool IsNext,
	bool Waypoint,
	bool OnScreen,
	bool IsRoute,
	int Order,
	bool TiedToNext,
	bool IsParty = false);

/// <summary>What the Nav Map draws this tick.</summary>
public sealed record NavMapFrame(double RangeKm, bool Auto, double HeadingDeg, IReadOnlyList<NavMapMark> Marks, string? NextId, double? NextKm)
{
	/// <summary>Shown in the middle of the map: why it is empty, or that it is north-up until a heading is known.</summary>
	public string? Note { get; init; }

	/// <summary>No heading yet: drawn with north up.</summary>
	public bool NorthUp { get; init; }

	/// <summary>Nav to: a straight line from you to this (km right and ahead), with its name, distance and colour.</summary>
	public (double Right, double Ahead, string Name, double Km, string Colour)? NavTo { get; init; }

	/// <summary>Routes drawn underneath to compare (grey, faded): each route's points in order, and its opacity.</summary>
	/// <summary>Routes drawn underneath for reference: their points, opacity, and whether in their own colours (else ghosted grey).</summary>
	public IReadOnlyList<(IReadOnlyList<NavMapMark> Points, double Opacity, bool Coloured)> Underlay { get; init; } = Array.Empty<(IReadOnlyList<NavMapMark>, double, bool)>();

	public static NavMapFrame Message(double rangeKm, bool auto, string note) => new NavMapFrame(rangeKm, auto, 0.0, Array.Empty<NavMapMark>(), null, null) { Note = note, NorthUp = true };
}

/// <summary>
/// The Nav Map: a heading-up map of the route around the racer, over the game (Settings ▸ NAV MAP). Rounded square
/// or round; icons, line and vehicle keep their size at every zoom. Drag it to move it and use the mouse wheel to
/// zoom when the HUD is not click-through.
/// </summary>
public sealed class NavMapWindow : Window
{
	private static readonly IBrush Back = new ImmutableSolidColorBrush(Color.FromArgb(214, 5, 12, 13));

	private static readonly IBrush Ground = new ImmutableSolidColorBrush(Color.FromArgb(200, 36, 33, 29));

	private static readonly IBrush Label = new ImmutableSolidColorBrush(Color.FromRgb(230, 228, 222));

	private static readonly IBrush Orange = new ImmutableSolidColorBrush(Color.FromRgb(255, 138, 61));

	private static readonly IBrush UnderlayInk = new ImmutableSolidColorBrush(Color.FromRgb(170, 176, 182));

	private static readonly IBrush Passed = new ImmutableSolidColorBrush(Color.FromArgb(115, 144, 140, 128));

	private static readonly IBrush Ahead = new ImmutableSolidColorBrush(Color.FromArgb(215, 230, 228, 222));

	private static readonly IBrush Ring = new ImmutableSolidColorBrush(Color.FromArgb(30, 230, 228, 222));

	private static readonly IBrush Cone = new ImmutableSolidColorBrush(Color.FromArgb(18, 127, 227, 255));

	private static readonly IBrush Edge = new ImmutableSolidColorBrush(Color.FromArgb(235, 5, 9, 12));

	private static readonly IBrush Pill = new ImmutableSolidColorBrush(Color.FromArgb(200, 5, 9, 12));

	private static readonly IBrush Track = new ImmutableSolidColorBrush(Color.FromRgb(127, 227, 255));

	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly Border _frame;

	private readonly Canvas _canvas = new Canvas();

	private readonly Dictionary<string, (string Key, Control Icon)> _icons = new Dictionary<string, (string, Control)>(StringComparer.Ordinal);

	private bool _clickThrough;

	private bool _dragging;

	private double _size = 340.0;

	private NavMapShape _shape = NavMapShape.RoundedSquare;

	private (ScreenAnchor Anchor, int PadX, int PadY, double X, double Y, double W, double H)? _place;

	/// <summary>Raised after the racer drags the map: the new padding against the game window.</summary>
	public event Action<int, int>? Dragged;

	/// <summary>Raised when the mouse wheel turns over the map: -1 zoom in, +1 zoom out.</summary>
	public event Action<int>? Zoomed;

	public NavMapWindow()
	{
		Title = "Uplink · nav map";
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		TransparencyLevelHint = OverlayGlass.Transparency;
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		_frame = new Border
		{
			Background = OverlayGlass.On ? OverlayGlass.Back(214) : Back,
			BorderBrush = OverlayGlass.On ? new ImmutableSolidColorBrush(Color.FromUInt32(OverlayGlass.Theme.Edge)) : null,
			BorderThickness = OverlayGlass.On ? new Thickness(1.5) : default,
			ClipToBounds = true,
			Child = _canvas
		};
		Content = _frame;
		PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!_clickThrough && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			{
				_dragging = true;
				BeginMoveDrag(e);
				FinishDrag();
			}
		};
		PointerReleased += (object? _, PointerReleasedEventArgs _) => FinishDrag();
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			if (!_clickThrough)
			{
				Zoomed?.Invoke((e.Delta.Y > 0.0) ? -1 : 1);
				e.Handled = true;
			}
		};
		Opened += (object? _, EventArgs _) => Win32ClickThrough.Apply(this, _clickThrough);
		ApplyShape();
	}

	private double Scaling => (DesktopScaling > 0.0) ? DesktopScaling : 1.0;

	public void SetClickThrough(bool on)
	{
		if (on != _clickThrough)
		{
			_clickThrough = on;
			if (IsVisible)
			{
				Win32ClickThrough.Apply(this, on);
			}
		}
	}

	/// <summary>Size (pixels) and shape; cheap to call every tick.</summary>
	public void SetLook(int sizePixels, NavMapShape shape)
	{
		double size = sizePixels / Scaling;
		if (Math.Abs(size - _size) > 0.5 || shape != _shape)
		{
			_size = size;
			_shape = shape;
			ApplyShape();
		}
	}

	private void ApplyShape()
	{
		Width = _size;
		Height = _size;
		_canvas.Width = _size;
		_canvas.Height = _size;
		_frame.CornerRadius = new CornerRadius((_shape == NavMapShape.Round) ? (_size / 2.0) : 16.0);
	}

	/// <summary>Places the map against the game window (pixels): an anchor and padding in from it. Cheap to call every tick.</summary>
	public void PlaceIn(ScreenAnchor anchor, int padX, int padY, double gameX, double gameY, double gameWidth, double gameHeight)
	{
		_place = (anchor, padX, padY, gameX, gameY, gameWidth, gameHeight);
		if (_dragging)
		{
			return;
		}
		double px = _size * Scaling;
		(double left, double top) = ScreenPlacement.Place(anchor, padX, padY, gameX, gameY, gameWidth, gameHeight, px, px);
		PixelPoint at = new PixelPoint((int)Math.Round(left), (int)Math.Round(top));
		if (Position != at)
		{
			Position = at;
		}
	}

	private void FinishDrag()
	{
		if (!_dragging)
		{
			return;
		}
		_dragging = false;
		if (_place is { } p)
		{
			double px = _size * Scaling;
			(int padX, int padY) = ScreenPlacement.PadFor(p.Anchor, Position.X, Position.Y, p.X, p.Y, p.W, p.H, px, px);
			Dragged?.Invoke(padX, padY);
		}
	}

	/// <summary>Forgets the cached icons, so everything is drawn again from the route (Rebuild map from route).</summary>
	public void Rebuild()
	{
		_icons.Clear();
		_canvas.Children.Clear();
	}

	/// <summary>Draws one frame.</summary>
	public void Draw(NavMapFrame frame)
	{
		_canvas.Children.Clear();
		double s = _size;
		double cx = s / 2.0;
		double cy = s * 0.62;
		double k = s * 0.56 / Math.Max(frame.RangeKm, 0.1);
		bool round = _shape == NavMapShape.Round;
		double inset = 12.0;
		(double X, double Y) Px(double right, double ahead) => (cx + right * k, cy - ahead * k);
		bool Inside(double x, double y) => round
			? Math.Sqrt((x - s / 2.0) * (x - s / 2.0) + (y - s / 2.0) * (y - s / 2.0)) <= s / 2.0 - inset
			: x >= inset && x <= s - inset && y >= inset && y <= s - inset;

		// Ground, range rings at half and full range, and the camera's view as a faint wedge.
		_canvas.Children.Add(Shape(new Rectangle { Width = s, Height = s, Fill = Ground }, 0, 0));
		foreach (double frac in new[] { 0.5, 1.0 })
		{
			double r = frame.RangeKm * frac * k;
			_canvas.Children.Add(Shape(new Ellipse { Width = 2 * r, Height = 2 * r, Stroke = Ring, StrokeThickness = 1.0, StrokeDashArray = new AvaloniaList<double> { 3, 5 } }, cx - r, cy - r));
		}
		_canvas.Children.Add(new Path
		{
			Data = Geometry.Parse(string.Format(CultureInfo.InvariantCulture, "M{0},{1} L{2},{3} L{4},{3} Z", cx, cy, cx - s, cy - s, cx + s)),
			Fill = Cone
		});

		// Compare routes underneath: grey line and small grey icons, faded.
		foreach (var (points, opacity, coloured) in frame.Underlay)
		{
			List<Point> line = points.Where(m => m.Waypoint).OrderBy(m => m.Order).Select(m => { (double x, double y) = Px(m.Right, m.Ahead); return new Point(x, y); }).ToList();
			if (line.Count >= 2)
				_canvas.Children.Add(new Polyline { Points = line, Stroke = coloured ? Brushes.White : UnderlayInk, StrokeThickness = 2.5, StrokeJoin = PenLineJoin.Round, StrokeDashArray = coloured ? null : new AvaloniaList<double> { 4, 3 }, Opacity = opacity });
			foreach (NavMapMark m in points)
			{
				(double x, double y) = Px(m.Right, m.Ahead);
				if (!Inside(x, y)) continue;
				Control icon = RouteIconControl.Create(RouteIcons.Find(m.Icon), coloured ? Brush(m.Colour, 255) : UnderlayInk, Edge, coloured ? 14.0 : 12.0);
				icon.Opacity = opacity;
				Canvas.SetLeft(icon, x - 6.0);
				Canvas.SetTop(icon, y - 6.0);
				_canvas.Children.Add(icon);
			}
		}

		// The route line: passed (dim), the leg to the next waypoint (orange), the rest (light).
		List<NavMapMark> waypoints = frame.Marks.Where((NavMapMark m) => m.IsRoute && m.Waypoint).OrderBy((NavMapMark m) => m.Order).ToList();
		int next = waypoints.FindIndex((NavMapMark m) => m.Id == frame.NextId);
		if (waypoints.Count > 0)
		{
			List<Point> all = waypoints.Select((NavMapMark m) => { (double x, double y) = Px(m.Right, m.Ahead); return new Point(x, y); }).ToList();
			Point me = new Point(cx, cy);
			if (next < 0)
			{
				Line(all, Passed, 3.0);
			}
			else
			{
				Line(all.Take(next).Append(me).ToList(), Passed, 3.0);
				Line(all.Skip(next).ToList(), Ahead, 3.0);
				Line(new List<Point> { me, all[next] }, Orange, 4.0);
			}
		}

		// Marks: track points, then obstacles, then waypoints (the next one last, on top).
		bool far = frame.RangeKm > 8.0;
		NavMapMark? offMapNext = null;
		foreach (NavMapMark m in frame.Marks.OrderBy((NavMapMark m) => m.IsRoute ? (m.Waypoint ? (m.IsNext ? 3 : 2) : 1) : 0))
		{
			(double x, double y) = Px(m.Right, m.Ahead);
			if (!Inside(x, y))
			{
				if (m.IsNext)
				{
					offMapNext = m;
				}
				continue;
			}
			bool obstacle = m.IsRoute && !m.Waypoint;
			double size = m.IsNext ? 22.0 : (obstacle && far) ? 10.0 : (m.IsRoute ? 18.0 : 14.0);
			if (m.OnScreen && !(obstacle && far))
			{
				double g = size / 2.0 + 6.0;
				_canvas.Children.Add(Shape(new Ellipse { Width = 2 * g, Height = 2 * g, Fill = Brush(m.Colour, 48) }, x - g, y - g));
			}
			if (m.IsNext)
			{
				double g = size / 2.0 + 5.0;
				_canvas.Children.Add(Shape(new Ellipse { Width = 2 * g, Height = 2 * g, Stroke = Orange, StrokeThickness = 2.5 }, x - g, y - g));
			}
			Control icon = m.IsParty ? PartyDot(m.Colour) : m.IsRoute ? IconFor(m, size) : TrackDot(size);
			if (m.IsParty)
			{
				size = 16.0;
			}
			icon.Opacity = Math.Clamp(m.IsRoute || m.IsParty ? (m.IsParty ? 1.0 : m.Opacity) : 0.85, 0.15, 1.0);
			Canvas.SetLeft(icon, x - size / 2.0);
			Canvas.SetTop(icon, y - size / 2.0);
			_canvas.Children.Add(icon);
			bool label = m.IsNext || m.IsParty || (!far && (m.OnScreen || (obstacle && m.TiedToNext))) || (!m.IsRoute && !far);
			if (label && m.Name.Length > 0)
			{
				AddLabel(m.Name, x + size / 2.0 + 4.0, y - 9.0, m.IsNext ? Orange : Label, icon.Opacity);
			}
		}

		// Nav to: a straight dashed line to the chosen point or party member, and its distance.
		if (frame.NavTo is { } nt)
		{
			(double tx, double ty) = Px(nt.Right, nt.Ahead);
			IBrush ink = Brush(nt.Colour, 255);
			bool on = Inside(tx, ty);
			double ex = tx, ey = ty;
			if (!on)
			{
				double dx = tx - cx, dy = ty - cy;
				// From the racer towards it, up to the rim.
				double lo = 0, hi = 1;
				for (int i = 0; i < 24; i++) { double mid = (lo + hi) / 2; if (Inside(cx + dx * mid, cy + dy * mid)) lo = mid; else hi = mid; }
				ex = cx + dx * lo; ey = cy + dy * lo;
			}
			_canvas.Children.Add(new Avalonia.Controls.Shapes.Line { StartPoint = new Point(cx, cy), EndPoint = new Point(ex, ey), Stroke = ink, StrokeThickness = 3.0, StrokeDashArray = new AvaloniaList<double> { 2, 2 }, StrokeLineCap = PenLineCap.Round });
			_canvas.Children.Add(Shape(new Ellipse { Width = 18, Height = 18, Stroke = ink, StrokeThickness = 3, Fill = on ? Brush(nt.Colour, 90) : Back }, ex - 9, ey - 9));
			AddLabel("→ " + nt.Name + "  " + RouteFormat.ShortDistance(nt.Km), Math.Clamp(ex + 12, 6, s - 170), Math.Clamp(ey - 9, 6, s - 24), ink, 1.0);
		}

		// The racer: an arrow pointing up (the heading), the same size at every zoom.
		_canvas.Children.Add(new Path
		{
			Data = Geometry.Parse(string.Format(CultureInfo.InvariantCulture, "M{0},{1} L{2},{3} L{0},{4} L{5},{3} Z", cx, cy - 13, cx + 9, cy + 9, cy + 4, cx - 9)),
			Fill = Brushes.White,
			Stroke = Edge,
			StrokeThickness = 2.0
		});

		// The next waypoint when it is off the map: on the rim, in its direction.
		if (offMapNext != null)
		{
			(double x, double y) = Px(offMapNext.Right, offMapNext.Ahead);
			double dx = x - s / 2.0, dy = y - s / 2.0;
			double reach = s / 2.0 - inset - 6.0;
			double t = round ? reach / Math.Max(Math.Sqrt(dx * dx + dy * dy), 1e-6) : reach / Math.Max(Math.Max(Math.Abs(dx), Math.Abs(dy)), 1e-6);
			double ex = s / 2.0 + dx * t, ey = s / 2.0 + dy * t;
			_canvas.Children.Add(Shape(new Ellipse { Width = 20, Height = 20, Fill = Brush(offMapNext.Colour, 255), Stroke = Orange, StrokeThickness = 2.5 }, ex - 10, ey - 10));
			if (frame.NextKm is double nk)
			{
				AddLabel(RouteFormat.ShortDistance(nk), Math.Clamp(ex - 24, 8, s - 70), Math.Clamp(ey + 12, 8, s - 26), Orange, 1.0);
			}
		}

		// North on the rim, the range, and a scale bar.
		double h = frame.HeadingDeg * Math.PI / 180.0;
		(double nx, double ny) = (-Math.Sin(h), -Math.Cos(h));
		double nr = s / 2.0 - inset - 8.0;
		double nX = s / 2.0 + nx * nr, nY = s / 2.0 + ny * nr;
		_canvas.Children.Add(Shape(new Ellipse { Width = 20, Height = 20, Fill = Edge, Stroke = Ring, StrokeThickness = 1.0 }, nX - 10, nY - 10));
		_canvas.Children.Add(Text("N", nX - 4.5, nY - 8.5, new ImmutableSolidColorBrush(Color.FromRgb(255, 107, 107)), 12.0, FontWeight.ExtraBold));
		if (!string.IsNullOrEmpty(frame.Note))
		{
			TextBlock note = new TextBlock
			{
				Text = frame.Note,
				Foreground = Label,
				FontSize = 12.0,
				FontWeight = FontWeight.SemiBold,
				TextWrapping = TextWrapping.Wrap,
				TextAlignment = TextAlignment.Center,
				Width = s * 0.7
			};
			Border box = new Border { Background = Pill, CornerRadius = new CornerRadius(6.0), Padding = new Thickness(8.0, 5.0), Child = note };
			Canvas.SetLeft(box, s * 0.15 - 8.0);
			Canvas.SetTop(box, frame.Marks.Count == 0 ? s * 0.40 : s * 0.80);
			_canvas.Children.Add(box);
		}
		string range = frame.RangeKm.ToString("0.#", CultureInfo.InvariantCulture) + " km" + (frame.Auto ? " · auto" : "") + (frame.NorthUp ? " · N-up" : "");
		double rx = round ? s / 2.0 - 30 : s - 16 - range.Length * 7.2;
		double ry = round ? s - 36 : 12;
		_canvas.Children.Add(Text(range, rx, ry, Label, 12.0, FontWeight.Bold, Mono));
		double barKm = frame.RangeKm / 2.0;
		double bx = round ? s / 2.0 - barKm * k / 2.0 : 16.0;
		double by = round ? 30.0 : s - 26.0;
		_canvas.Children.Add(Shape(new Rectangle { Width = barKm * k, Height = 3, Fill = Label, Opacity = 0.8 }, bx, by));
		_canvas.Children.Add(Text(barKm.ToString("0.##", CultureInfo.InvariantCulture) + " km", bx, by - 16, Label, 11.0, FontWeight.Normal, Mono));
	}

	private void Line(List<Point> points, IBrush brush, double width)
	{
		if (points.Count < 2)
		{
			return;
		}
		_canvas.Children.Add(new Polyline
		{
			Points = points,
			Stroke = brush,
			StrokeThickness = width,
			StrokeJoin = PenLineJoin.Round,
			StrokeLineCap = PenLineCap.Round
		});
	}

	private Control IconFor(NavMapMark m, double size)
	{
		string key = m.Icon + "|" + m.Colour + "|" + size.ToString(CultureInfo.InvariantCulture);
		if (_icons.TryGetValue(m.Id, out var cached) && cached.Key == key)
		{
			return cached.Icon;
		}
		Control icon = RouteIconControl.Create(RouteIcons.Find(m.Icon), Brush(m.Colour, 255), Edge, size);
		_icons[m.Id] = (key, icon);
		return icon;
	}

	/// <summary>A party member: a dot in their colour, ringed, the same size at every zoom.</summary>
	private static Control PartyDot(string colour) => new Ellipse { Width = 16, Height = 16, Fill = Brush(colour, 255), Stroke = Brushes.White, StrokeThickness = 2.0 };

	private static Control TrackDot(double size) => new Ellipse { Width = size, Height = size, Fill = Edge, Stroke = Track, StrokeThickness = 2.0 };

	private void AddLabel(string text, double x, double y, IBrush colour, double opacity)
	{
		Border pill = new Border
		{
			Background = Pill,
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(5.0, 1.0),
			Opacity = Math.Max(opacity, 0.5),
			Child = new TextBlock { Text = text, Foreground = colour, FontSize = 11.0, FontWeight = FontWeight.SemiBold, MaxWidth = 150, TextTrimming = TextTrimming.CharacterEllipsis }
		};
		Canvas.SetLeft(pill, x);
		Canvas.SetTop(pill, y);
		_canvas.Children.Add(pill);
	}

	private static TextBlock Text(string text, double x, double y, IBrush colour, double size, FontWeight weight, FontFamily? family = null)
	{
		TextBlock t = new TextBlock { Text = text, Foreground = colour, FontSize = size, FontWeight = weight };
		if (family != null)
		{
			t.FontFamily = family;
		}
		Canvas.SetLeft(t, x);
		Canvas.SetTop(t, y);
		return t;
	}

	private static Control Shape(Control shape, double x, double y)
	{
		Canvas.SetLeft(shape, x);
		Canvas.SetTop(shape, y);
		return shape;
	}

	private static IBrush Brush(string colour, byte alpha)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(colour);
		return new ImmutableSolidColorBrush(Color.FromArgb(alpha, r, g, b));
	}
}
