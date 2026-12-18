using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Uplink.Navigation;
using Uplink.Panel.RallyCards;

namespace Uplink.Panel.Views;

/// <summary>Draws one Rally Card (white square, 1000 × 1000 units) at any size: editor, thumbnails and the race window.</summary>
public sealed class RallyCardCanvas : Control
{
	public RallyCard? Card { get; set; }
	/// <summary>Editor only: a faint grid, and a dashed box round the selected item.</summary>
	public bool Grid { get; set; }
	public CardItem? Selected { get; set; }
	/// <summary>Editor only: a stroke being drawn.</summary>
	public CardItem? Drawing { get; set; }
	/// <summary>Editor only: the icon about to be placed, drawn see-through under the mouse.</summary>
	public CardItem? Preview { get; set; }

	private static readonly Dictionary<string, Geometry> IconCache = new();

	public double Scale => Math.Min(Bounds.Width, Bounds.Height) / 1000.0;

	public override void Render(DrawingContext ctx)
	{
		double s = Scale;
		if (s <= 0) return;
		Rect card = new Rect(0, 0, 1000 * s, 1000 * s);
		ctx.FillRectangle(Brushes.White, card, 4f);
		if (Grid)
		{
			Pen grid = new Pen(new SolidColorBrush(Color.FromArgb(30, 0, 0, 0)), 1);
			for (int i = 100; i < 1000; i += 100)
			{
				ctx.DrawLine(grid, new Point(i * s, 0), new Point(i * s, 1000 * s));
				ctx.DrawLine(grid, new Point(0, i * s), new Point(1000 * s, i * s));
			}
		}
		using (ctx.PushClip(card))
		{
			if (Card != null) foreach (CardItem item in Card.Items) Draw(ctx, item, s);
			if (Drawing != null) Draw(ctx, Drawing, s);
			if (Preview != null)
				using (ctx.PushOpacity(0.4))
					Draw(ctx, Preview, s);
		}
		if (Selected != null)
		{
			Rect box = BoundsOf(Selected);
			ctx.DrawRectangle(new Pen(new SolidColorBrush(Color.FromRgb(3, 180, 201)), 2, new DashStyle(new double[] { 4, 3 }, 0)),
				new Rect(box.X * s - 4, box.Y * s - 4, box.Width * s + 8, box.Height * s + 8));
		}
	}

	public static void Draw(DrawingContext ctx, CardItem item, double s)
	{
		Color color = Color.TryParse(item.Color, out Color c) ? c : Colors.Black;
		switch (item.Kind)
		{
			case CardItem.Pen:
			case CardItem.Marker:
			{
				bool marker = item.Kind == CardItem.Marker;
				// Dashes and dots are measured in line widths, so they keep their look at any width.
				DashStyle? dash = marker ? null : item.Line switch
				{
					CardItem.Dashed => new DashStyle(new double[] { 2.6, 2.0 }, 0),
					CardItem.Dotted => new DashStyle(new double[] { 0.01, 2.0 }, 0),
					_ => null
				};
				Pen pen = new Pen(new SolidColorBrush(color, marker ? 0.38 : 1.0), item.Width * s, dash, lineCap: marker ? PenLineCap.Square : PenLineCap.Round, lineJoin: PenLineJoin.Round);
				if (item.Points.Count == 2)
				{
					ctx.DrawEllipse(pen.Brush, null, new Point(item.Points[0] * s, item.Points[1] * s), item.Width * s / 2, item.Width * s / 2);
					break;
				}
				if (item.Points.Count < 4) break;
				StreamGeometry g = new StreamGeometry();
				using (StreamGeometryContext gc = g.Open())
				{
					// A smooth curve: through the middle of each pair of points, bending at the points themselves.
					var pts = item.Points;
					int n = pts.Count / 2;
					gc.BeginFigure(new Point(pts[0] * s, pts[1] * s), false);
					if (n == 2) gc.LineTo(new Point(pts[2] * s, pts[3] * s));
					else
					{
						for (int i = 1; i < n - 1; i++)
						{
							Point at = new Point(pts[i * 2] * s, pts[i * 2 + 1] * s);
							Point mid = new Point((pts[i * 2] + pts[(i + 1) * 2]) / 2 * s, (pts[i * 2 + 1] + pts[(i + 1) * 2 + 1]) / 2 * s);
							gc.QuadraticBezierTo(at, mid);
						}
						gc.LineTo(new Point(pts[(n - 1) * 2] * s, pts[(n - 1) * 2 + 1] * s));
					}
					gc.EndFigure(false);
				}
				ctx.DrawGeometry(null, pen, g);
				break;
			}
			case CardItem.Text:
			{
				if (string.IsNullOrEmpty(item.Words)) break;
				FormattedText text = Text(item, s, color);
				ctx.DrawText(text, new Point(item.X * s, item.Y * s));
				break;
			}
			case CardItem.Icon:
			{
				if (RallyIcons.MarkerId(item.IconId) is string markerId)
				{
					using (ctx.PushTransform(IconMatrix(item, s, 16.0, false)))
						DrawMarker(ctx, RouteIcons.Find(markerId), color);
					break;
				}
				RallyIcons.Icon icon = RallyIcons.Get(item.IconId);
				if (!IconCache.TryGetValue(icon.Id, out Geometry? geometry))
				{
					geometry = Geometry.Parse(icon.Path);
					IconCache[icon.Id] = geometry;
				}
				using (ctx.PushTransform(IconMatrix(item, s, 24.0, icon.Mirror)))
					ctx.DrawGeometry(null, new Pen(new SolidColorBrush(color), 2.2, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geometry);
				break;
			}
		}
	}

	/// <summary>From the icon's own box (0..box) to the card: flip and turn about the middle, then scale and place.</summary>
	private static Matrix IconMatrix(CardItem item, double s, double box, bool mirror)
	{
		double size = Math.Max(20, item.W) * s;
		double h = box / 2.0;
		bool fx = item.FlipX ^ mirror;
		Matrix m = Matrix.CreateTranslation(-h, -h)
			* Matrix.CreateScale(fx ? -1 : 1, item.FlipY ? -1 : 1)
			* Matrix.CreateRotation(item.Rotate * Math.PI / 180.0)
			* Matrix.CreateTranslation(h, h)
			* Matrix.CreateScale(size / box, size / box)
			* Matrix.CreateTranslation(item.X * s, item.Y * s);
		return m;
	}

	private static Geometry Cached(string path)
	{
		if (!IconCache.TryGetValue(path, out Geometry? g)) IconCache[path] = g = Geometry.Parse(path);
		return g;
	}

	/// <summary>A route marker icon (16 × 16) the way the overlay draws it: shape in the colour, dark edge and symbol.</summary>
	internal static void DrawMarker(DrawingContext ctx, RouteIcon icon, Color color)
	{
		IBrush fill = new SolidColorBrush(color);
		IBrush edge = new SolidColorBrush(Color.FromRgb(17, 17, 17));
		if (icon.Shape != null) ctx.DrawGeometry(fill, new Pen(edge, 1.1, lineJoin: PenLineJoin.Round), Cached(icon.Shape));
		if (icon.Dark != null) ctx.DrawGeometry(edge, null, Cached(icon.Dark));
		if (icon.Line != null)
		{
			ctx.DrawGeometry(null, new Pen(edge, 3.6, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), Cached(icon.Line));
			ctx.DrawGeometry(null, new Pen(fill, 1.8, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), Cached(icon.Line));
		}
		if (icon.Symbol != null)
		{
			if (!icon.SymbolOnShape) ctx.DrawGeometry(null, new Pen(edge, 3.4, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), Cached(icon.Symbol));
			ctx.DrawGeometry(null, new Pen(icon.SymbolOnShape ? edge : fill, 1.7, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), Cached(icon.Symbol));
		}
		if (icon.Text != null)
		{
			FormattedText t = new FormattedText(icon.Text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
				new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Black), icon.TextSize, edge);
			ctx.DrawText(t, new Point((16.0 - t.Width) / 2.0, (16.0 - t.Height) / 2.0));
		}
	}

	public static FormattedText Text(CardItem item, double s, Color color)
	{
		FormattedText text = new FormattedText(item.Words ?? "", CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
			new Typeface(FontFamily.Default, FontStyle.Normal, item.Bold ? FontWeight.Bold : FontWeight.Normal), Math.Max(1, CardItem.FontUnits(item.Size) * s), new SolidColorBrush(color));
		text.MaxTextWidth = Math.Max(40, item.W) * s;
		return text;
	}

	/// <summary>An item's box in card units (for selecting and moving).</summary>
	public static Rect BoundsOf(CardItem item)
	{
		switch (item.Kind)
		{
			case CardItem.Icon:
				return new Rect(item.X, item.Y, Math.Max(20, item.W), Math.Max(20, item.W));
			case CardItem.Text:
			{
				FormattedText t = Text(item, 1.0, Colors.Black);
				return new Rect(item.X, item.Y, Math.Max(20, Math.Min(Math.Max(40, item.W), t.WidthIncludingTrailingWhitespace)), Math.Max(20, t.Height));
			}
			default:
			{
				if (item.Points.Count < 2) return new Rect(item.X, item.Y, 1, 1);
				double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
				for (int i = 0; i + 1 < item.Points.Count; i += 2)
				{
					minX = Math.Min(minX, item.Points[i]); maxX = Math.Max(maxX, item.Points[i]);
					minY = Math.Min(minY, item.Points[i + 1]); maxY = Math.Max(maxY, item.Points[i + 1]);
				}
				double pad = item.Width / 2;
				return new Rect(minX - pad, minY - pad, maxX - minX + item.Width, maxY - minY + item.Width);
			}
		}
	}

	/// <summary>Whether a point (card units) touches an item: strokes by distance to the line, the rest by their box.</summary>
	public static bool Hits(CardItem item, Point p, double slack)
	{
		if (item.Kind is CardItem.Pen or CardItem.Marker)
		{
			double reach = item.Width / 2 + slack;
			if (item.Points.Count == 2) return Math.Abs(item.Points[0] - p.X) <= reach && Math.Abs(item.Points[1] - p.Y) <= reach;
			for (int i = 0; i + 3 < item.Points.Count; i += 2)
				if (SegmentDistance(p, new Point(item.Points[i], item.Points[i + 1]), new Point(item.Points[i + 2], item.Points[i + 3])) <= reach) return true;
			return false;
		}
		return BoundsOf(item).Inflate(slack).Contains(p);
	}

	private static double SegmentDistance(Point p, Point a, Point b)
	{
		double dx = b.X - a.X, dy = b.Y - a.Y;
		double len = dx * dx + dy * dy;
		double t = len == 0 ? 0 : Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / len, 0, 1);
		double x = a.X + t * dx - p.X, y = a.Y + t * dy - p.Y;
		return Math.Sqrt(x * x + y * y);
	}
}
