using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Navigation.Inputs;
using Uplink.Telemetry;
using ShapePath = Avalonia.Controls.Shapes.Path;

namespace Uplink.Panel.Views;

/// <summary>The Instruments look's line icons (24 x 24, drawn for Uplink).</summary>
internal static class Icons
{
	private static readonly Dictionary<string, string> Paths = new()
	{
		["home"] = "M 3 11 l 9 -8 9 8 M 5 10 v 10 h 14 V 10",
		["flag"] = "M 5 21 V 4 M 5 4 h 12 l -2 4 2 4 H 5",
		["map"] = "M 3 6 l 6 -3 6 3 6 -3 v 15 l -6 3 -6 -3 -6 3 z M 9 3 v 15 M 15 6 v 15",
		["gear2"] = "M 9 12 A 3 3 0 1 0 15 12 A 3 3 0 1 0 9 12 Z M 12 2 v 3 M 12 19 v 3 M 2 12 h 3 M 19 12 h 3 M 4.9 4.9 l 2.1 2.1 M 17 17 l 2.1 2.1 M 4.9 19.1 L 7 17 M 17 7 l 2.1 -2.1",
		["check"] = "M 4 12 l 5 5 L 20 6",
		["undo"] = "M 9 14 L 4 9 l 5 -5 M 4 9 h 10 a 6 6 0 0 1 0 12 h -3",
		["redo"] = "M 15 14 l 5 -5 -5 -5 M 20 9 H 10 a 6 6 0 0 0 0 12 h 3",
		["save"] = "M 5 3 h 11 l 3 3 v 15 H 5 z M 8 3 v 6 h 8 V 3 M 8 21 v -7 h 8 v 7",
		["plus"] = "M 12 5 v 14 M 5 12 h 14",
		["minus"] = "M 5 12 h 14",
		["hand"] = "M 8 13 V 5 a 1.5 1.5 0 0 1 3 0 v 6 M 11 11 V 4 a 1.5 1.5 0 0 1 3 0 v 7 M 14 11 V 6 a 1.5 1.5 0 0 1 3 0 v 8 a 7 7 0 0 1 -7 7 h -1 a 6 6 0 0 1 -5 -3 l -2 -4 a 1.5 1.5 0 0 1 2.6 -1.5 L 8 15",
		["select"] = "M 5 3 l 14 8 -6 1.5 L 10 19 z",
		["trash"] = "M 4 7 h 16 M 9 7 V 4 h 6 v 3 M 6 7 l 1 14 h 10 l 1 -14",
		["fit"] = "M 4 9 V 4 h 5 M 15 4 h 5 v 5 M 20 15 v 5 h -5 M 9 20 H 4 v -5",
		["layers"] = "M 12 3 l 9 5 -9 5 -9 -5 z M 3 13 l 9 5 9 -5",
		["ruler"] = "M 3 17 L 17 3 l 4 4 L 7 21 z M 7 13 l 2 2 M 10 10 l 2 2 M 13 7 l 2 2",
		["rec"] = "M 4 12 A 8 8 0 1 0 20 12 A 8 8 0 1 0 4 12 Z M 8.5 12 A 3.5 3.5 0 1 0 15.5 12 A 3.5 3.5 0 1 0 8.5 12 Z",
		["orbit"] = "M 3 12 A 9 4 0 1 0 21 12 A 9 4 0 1 0 3 12 Z M 9.5 12 A 2.5 2.5 0 1 0 14.5 12 A 2.5 2.5 0 1 0 9.5 12 Z",
		["mesh"] = "M 3 17 l 5 -10 5 6 4 -5 4 9 z M 8 7 l 5 10 M 13 13 l 4 -5",
		["gate"] = "M 6 21 V 8 a 6 6 0 0 1 12 0 v 13 M 3 21 h 18",
		["sphere"] = "M 4 12 A 8 8 0 1 0 20 12 A 8 8 0 1 0 4 12 Z M 4 12 A 8 3 0 1 0 20 12 A 8 3 0 1 0 4 12 Z",
		["rotate"] = "M 20 12 a 8 8 0 1 1 -3 -6.2 M 20 4 v 5 h -5",
		["play"] = "M 7 4 l 13 8 -13 8 z",
		["eye"] = "M 2 12 s 4 -7 10 -7 10 7 10 7 -4 7 -10 7 S 2 12 2 12 z M 9 12 A 3 3 0 1 0 15 12 A 3 3 0 1 0 9 12 Z",
		["zoomin"] = "M 4 10 A 6 6 0 1 0 16 10 A 6 6 0 1 0 4 10 Z M 14.5 14.5 L 20 20 M 7 10 H 13 M 10 7 V 13",
		["zoomout"] = "M 4 10 A 6 6 0 1 0 16 10 A 6 6 0 1 0 4 10 Z M 14.5 14.5 L 20 20 M 7 10 H 13",
		["move"] = "M 12 3 V 21 M 3 12 H 21 M 12 3 L 9 6 M 12 3 L 15 6 M 12 21 L 9 18 M 12 21 L 15 18 M 3 12 L 6 9 M 3 12 L 6 15 M 21 12 L 18 9 M 21 12 L 18 15",
		["gauge"] = "M 4 16 a 8 8 0 1 1 16 0 M 12 16 l 4 -5",
		["alt"] = "M 3 19 l 6 -9 4 5 3 -4 5 8 z",
		["agl"] = "M 12 4 v 11 M 8 11 l 4 4 4 -4 M 4 20 h 16",
		["climb"] = "M 12 5 v 14 M 6 13 l 6 6 6 -6",
		["g"] = "M 17 7 a 6.5 6.5 0 1 0 1 6 h -5",
		["link"] = "M 10 14 a 4 4 0 0 0 5.7 0 l 3 -3 a 4 4 0 0 0 -5.7 -5.7 l -1 1 M 14 10 a 4 4 0 0 0 -5.7 0 l -3 3 a 4 4 0 0 0 5.7 5.7 l 1 -1",
		["esp"] = "M 4 12 A 8 8 0 1 0 20 12 A 8 8 0 1 0 4 12 Z M 9 12 A 3 3 0 1 0 15 12 A 3 3 0 1 0 9 12 Z",
		["gravcomp"] = "M 12 3 v 10 M 8 9 l 4 4 4 -4 M 5 18 h 14 M 8 21 h 8",
		["gsafe"] = "M 10 5 A 2 2 0 1 0 14 5 A 2 2 0 1 0 10 5 Z M 12 8 v 7 M 8 11 h 8 M 9 21 l 3 -6 3 6",
		["cruise"] = "M 3 12 h 13 M 12 7 l 5 5 -5 5 M 20 6 v 12",
		["limit"] = "M 3 12 A 9 9 0 1 0 21 12 A 9 9 0 1 0 3 12 Z M 7.5 12 h 9",
		["prox"] = "M 4 13 a 8 8 0 0 1 16 0 M 7.5 13 a 4.5 4.5 0 0 1 9 0 M 10.7 13 A 1.3 1.3 0 1 0 13.3 13 A 1.3 1.3 0 1 0 10.7 13 Z",
		["vtol"] = "M 12 4 v 12 M 7 9 l 5 -5 5 5 M 5 20 h 14",
		["bolt"] = "M 13 2 L 5 14 h 6 l -1 8 8 -12 h -6 z",
		["engine"] = "M 6 4 h 12 l -2 8 H 8 z M 9 15 l -1 5 M 12 15 v 6 M 15 15 l 1 5",
		["cross"] = "M 5 12 A 7 7 0 1 0 19 12 A 7 7 0 1 0 5 12 Z M 12 2 v 5 M 12 17 v 5 M 2 12 h 5 M 17 12 h 5",
		["shield"] = "M 12 3 l 8 3 v 6 c 0 5 -3.5 8 -8 9 -4.5 -1 -8 -4 -8 -9 V 6 z",
		["cool"] = "M 12 2 v 20 M 3.3 7 l 17.4 10 M 3.3 17 l 17.4 -10",
		["life"] = "M 3 9 h 11 a 3 3 0 1 0 -3 -3 M 3 15 h 15 a 3 3 0 1 1 -3 3",
		["grav"] = "M 12 3 v 9 M 8 8 l 4 4 4 -4 M 4 19 c 3 -3 13 -3 16 0",
		["radar"] = "M 3 12 A 9 9 0 1 0 21 12 A 9 9 0 1 0 3 12 Z M 8 12 A 4 4 0 1 0 16 12 A 4 4 0 1 0 8 12 Z M 12 12 l 6 -6",
		["quantum"] = "M 12 3 a 9 9 0 1 0 9 9 M 12 7 a 5 5 0 1 0 5 5 M 10.8 12 A 1.2 1.2 0 1 0 13.2 12 A 1.2 1.2 0 1 0 10.8 12 Z",
		["bell"] = "M 6 16 V 11 a 6 6 0 0 1 12 0 v 5 l 2 2 H 4 z M 10 20 a 2 2 0 0 0 4 0",
		["stop"] = "M 6 6 h 12 v 12 H 6 z",
		["pause"] = "M 7 5 h 3 v 14 H 7 z M 14 5 h 3 v 14 h -3 z",
		["helmet"] = "M 4 15 a 8 8 0 0 1 16 0 v 3 H 4 z M 7 13 h 10 v 3 H 7 z",
		["gun"] = "M 3 9 h 11 c 4 0 6 1.5 6 3 s -2 3 -6 3 H 3 z M 7 9 v 6",
		["missile"] = "M 14 4 h 6 v 6 l -9 9 -6 -6 z M 5 19 l -2 2 M 8 16 l -3 -3",
		["hit"] = "M 12 3 l 2 6 6 -2 -4 5 4 5 -6 -2 -2 6 -2 -6 -6 2 4 -5 -4 -5 6 2 z",
		["drop"] = "M 12 3 c 4 5 6 8 6 11 a 6 6 0 0 1 -12 0 c 0 -3 2 -6 6 -11 z",
		["flame"] = "M 12 3 c 3 4 5 6 5 10 a 5 5 0 0 1 -10 0 c 0 -2 1 -4 2 -5 0 2 1 3 2 3 0 -3 0 -5 1 -8 z",
		["pin"] = "M 12 21 s 7 -6 7 -12 a 7 7 0 0 0 -14 0 c 0 6 7 12 7 12 z M 9.5 9 A 2.5 2.5 0 1 0 14.5 9 A 2.5 2.5 0 1 0 9.5 9 Z",
		["clock"] = "M 3 12 A 9 9 0 1 0 21 12 A 9 9 0 1 0 3 12 Z M 12 7 v 5 l 3 2",
		["nav"] = "M 3 12 A 9 9 0 1 0 21 12 A 9 9 0 1 0 3 12 Z M 15.5 8.5 l -2 5 -5 2 2 -5 z",
		["lock"] = "M 5 11 H 19 V 20 H 5 Z M 8 11 V 8 a 4 4 0 0 1 8 0 v 3",
		["bulb"] = "M 9 18 h 6 M 10 21 h 4 M 12 3 a 6 6 0 0 0 -4 10.5 c 0.7 0.7 1 1.5 1 2.5 h 6 c 0 -1 0.3 -1.8 1 -2.5 A 6 6 0 0 0 12 3 z",
		["wheel"] = "M 12 3 v 8 M 8 6 h 8 M 8 16 A 4 4 0 1 0 16 16 A 4 4 0 1 0 8 16 Z",
		["heart"] = "M 12 20 s -7 -4.5 -7 -10 a 4 4 0 0 1 7 -2.5 A 4 4 0 0 1 19 10 c 0 5.5 -7 10 -7 10 z",
		["o2"] = "M 4.5 14 A 4.5 4.5 0 1 0 13.5 14 A 4.5 4.5 0 1 0 4.5 14 Z M 13.5 7.5 A 3 3 0 1 0 19.5 7.5 A 3 3 0 1 0 13.5 7.5 Z",
		["food"] = "M 7 3 v 18 M 4.5 3 v 5 a 2.5 2.5 0 0 0 5 0 V 3 M 17 21 V 3 c -2.5 1.5 -3.5 5 -3 9 h 3",
		["thermo"] = "M 10 4 a 2 2 0 0 1 4 0 v 10 a 4 4 0 1 1 -4 0 z M 12 9 v 7",
		["rad"] = "M 10.2 12 A 1.8 1.8 0 1 0 13.8 12 A 1.8 1.8 0 1 0 10.2 12 Z M 12 10.2 L 8 3.5 a 9.5 9.5 0 0 1 8 0 z M 13.6 12.9 l 7.8 0.2 a 9.5 9.5 0 0 1 -4 6.9 z M 10.4 12.9 l -3.8 7 a 9.5 9.5 0 0 1 -4 -6.9 z",
		["credits"] = "M 3 12 A 9 9 0 1 0 21 12 A 9 9 0 1 0 3 12 Z M 15 9 h -4.5 a 1.5 1.5 0 0 0 0 3 h 3 a 1.5 1.5 0 0 1 0 3 H 9 M 12 7 v 2 M 12 15 v 2",
		["star"] = "M 12 3 l 2.7 5.6 6.1 0.9 -4.4 4.3 1 6.1 L 12 17 l -5.4 2.9 1 -6.1 L 3.2 9.5 l 6.1 -0.9 z",
		["clip"] = "M 5 4 H 19 V 21 H 5 Z M 9 4 V 2.5 h 6 V 4 M 8.5 10 h 7 M 8.5 14 h 7 M 8.5 18 h 4",
		["seat"] = "M 7 3 v 11 h 10 M 7 14 l -1.5 7 M 17 14 v 7 M 7 9 h 6",
		["spawn"] = "M 9 7 A 3 3 0 1 0 15 7 A 3 3 0 1 0 9 7 Z M 6 21 v -3 a 6 6 0 0 1 12 0 v 3 M 19 4 v 4 M 17 6 h 4",
		["down"] = "M 12 3 a 7 7 0 0 0 -7 7 c 0 2.5 1.3 4.3 3 5.3 V 19 h 8 v -3.7 c 1.7 -1 3 -2.8 3 -5.3 a 7 7 0 0 0 -7 -7 z M 8.3 10.5 A 1.2 1.2 0 1 0 10.7 10.5 A 1.2 1.2 0 1 0 8.3 10.5 Z M 13.3 10.5 A 1.2 1.2 0 1 0 15.7 10.5 A 1.2 1.2 0 1 0 13.3 10.5 Z",
		["exit"] = "M 14 4 h 5 v 16 h -5 M 10 8 l -4 4 4 4 M 6 12 h 10",
		["flare"] = "M 12 3 v 6 M 12 15 v 6 M 3 12 h 6 M 15 12 h 6 M 6 6 l 3 3 M 15 15 l 3 3 M 18 6 l -3 3 M 9 15 l -3 3",
		["noise"] = "M 3 12 h 2 l 2 -6 3 12 3 -9 2 6 2 -3 h 4",
		["gimbal"] = "M 8 12 A 4 4 0 1 0 16 12 A 4 4 0 1 0 8 12 Z M 3 8 V 3 h 5 M 16 3 h 5 v 5 M 21 16 v 5 h -5 M 8 21 H 3 v -5",
		["ship"] = "M 12 2 l 3 7 6 4 -6 1 -3 8 -3 -8 -6 -1 6 -4 z",
		["user"] = "M 8 8 A 4 4 0 1 0 16 8 A 4 4 0 1 0 8 8 Z M 4 21 a 8 8 0 0 1 16 0",
		["flight"] = "M 2 16 l 20 -8 -6 10 -4 -4 z",
		["warn"] = "M 12 3 l 10 18 H 2 z M 12 10 v 5 M 12 18 v 0.5",
		["route"] = "M 3.5 18 A 2.5 2.5 0 1 0 8.5 18 A 2.5 2.5 0 1 0 3.5 18 Z M 15.5 6 A 2.5 2.5 0 1 0 20.5 6 A 2.5 2.5 0 1 0 15.5 6 Z M 8.5 18 H 15 a 3 3 0 0 0 0 -6 H 9 a 3 3 0 0 1 0 -6 h 6.5",
	};

	public static Geometry Geometry(string name) => Avalonia.Media.Geometry.Parse(Paths.TryGetValue(name, out string? d) ? d : Paths["ship"]);
}

/// <summary>An icon at a size and color.</summary>
internal sealed class IconView : Viewbox
{
	private readonly ShapePath _path;

	public IconView(string name, double size, IBrush brush)
	{
		Width = size;
		Height = size;
		Stretch = Stretch.Uniform;
		IsHitTestVisible = false;
		_path = new ShapePath { Data = Icons.Geometry(name), Stroke = brush, StrokeThickness = 1.8, StrokeLineCap = PenLineCap.Round, StrokeJoin = PenLineJoin.Round };
		Child = new Canvas { Width = 24, Height = 24, Children = { _path } };
	}

	public IBrush? Brush { get => _path.Stroke; set => _path.Stroke = value; }
	public void Show(string name) => _path.Data = Icons.Geometry(name);
}

/// <summary>An arc round a center: radius, line width, where it starts (degrees, 0 up, clockwise) and how far it goes.</summary>
internal readonly record struct Arc(double R, double Width, double Start, double Sweep, Color Color, bool Round = false);

/// <summary>Drawing helpers for the instruments.</summary>
internal static class Draw
{
	public static Point At(Point c, double r, double deg)
	{
		double t = deg * Math.PI / 180;
		return new Point(c.X + r * Math.Sin(t), c.Y - r * Math.Cos(t));
	}

	public static Color Fade(Color c, double o) => Color.FromArgb((byte)Math.Clamp(c.A * o, 0, 255), c.R, c.G, c.B);
	public static IBrush Brush(Color c) => new ImmutableSolidColorBrush(c);

	public static void Line(DrawingContext ctx, Point c, Arc a)
	{
		if (a.Sweep <= 0.05 || a.R <= 0) return;
		var pen = new Pen(Brush(a.Color), a.Width, lineCap: a.Round ? PenLineCap.Round : PenLineCap.Flat);
		if (a.Sweep >= 359.9) { ctx.DrawEllipse(null, pen, c, a.R, a.R); return; }
		var g = new StreamGeometry();
		using (var s = g.Open())
		{
			s.BeginFigure(At(c, a.R, a.Start), false);
			s.ArcTo(At(c, a.R, a.Start + a.Sweep), new Size(a.R, a.R), 0, a.Sweep > 180, SweepDirection.Clockwise);
			s.EndFigure(false);
		}
		ctx.DrawGeometry(null, pen, g);
	}

	public static void Text(DrawingContext ctx, string text, Point at, double size, IBrush brush, FontWeight weight = FontWeight.SemiBold, TextAlignment align = TextAlignment.Center)
	{
		if (text.Length == 0) return;
		var ft = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Default, FontStyle.Normal, weight), size, brush);
		double x = align == TextAlignment.Center ? at.X - ft.Width / 2 : align == TextAlignment.Right ? at.X - ft.Width : at.X;
		ctx.DrawText(ft, new Point(x, at.Y - ft.Height / 2));
	}

	/// <summary>A round scale that doesn't jump about: the first of these at or above the value.</summary>
	public static double Nice(double v)
	{
		foreach (double s in new double[] { 50, 100, 150, 200, 300, 400, 500, 750, 1000, 1250, 1500, 2000, 3000, 5000, 7500, 10000, 15000, 20000, 30000, 50000, 75000, 100000 })
			if (v <= s) return s;
		return Math.Ceiling(v / 100000) * 100000;
	}

	/// <summary>
	/// Text along a circle round <paramref name="c"/>, centered on the angle <paramref name="deg"/> (0 at the top,
	/// clockwise), with its foot on radius <paramref name="r"/> and its tops outward. Returns the half-span in degrees.
	/// </summary>
	public static double CurvedText(DrawingContext ctx, string text, Point c, double r, double deg, double size, IBrush brush, FontWeight weight = FontWeight.SemiBold)
	{
		if (text.Length == 0 || r <= 0) return 0;
		var face = new Typeface(FontFamily.Default, FontStyle.Normal, weight);
		var parts = text.Select(ch => new FormattedText(ch.ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, brush)).ToList();
		double total = parts.Sum(f => f.WidthIncludingTrailingWhitespace);
		double span = total / r * 180 / Math.PI;
		double along = 0;
		foreach (FormattedText f in parts)
		{
			double w = f.WidthIncludingTrailingWhitespace;
			double a = deg - span / 2 + (along + w / 2) / r * 180 / Math.PI;
			along += w;
			Point at = At(c, r, a);
			// The glyph's box: centered across, its bottom on the circle, turned to face out.
			Matrix m = Matrix.CreateTranslation(-w / 2, -f.Height * 0.86) * Matrix.CreateRotation(a * Math.PI / 180) * Matrix.CreateTranslation(at.X, at.Y);
			using (ctx.PushTransform(m)) ctx.DrawText(f, new Point(0, 0));
		}
		return span / 2;
	}

	public static string Short(double metres) => metres >= 1000 ? $"{metres / 1000:0.#} km" : $"{metres:0} m";
}

/// <summary>A drawing of arcs round a center, with more drawn on top by <see cref="Extra"/>.</summary>
internal class Dial : Control
{
	private readonly double _w, _h;
	public Point? Centre;
	public readonly List<Arc> Arcs = new();
	public Action<DrawingContext, Point>? Extra;

	public Dial(double w, double h) { _w = w; _h = h; IsHitTestVisible = false; }

	protected override Size MeasureOverride(Size available) => new(_w, _h);

	public override void Render(DrawingContext ctx)
	{
		Point c = Centre ?? new Point(Bounds.Width / 2, Bounds.Height / 2);
		foreach (Arc a in Arcs) Draw.Line(ctx, c, a);
		Extra?.Invoke(ctx, c);
	}
}

/// <summary>A ring gauge with something in the middle; an optional thin inner ring.</summary>
internal sealed class RingView : Grid
{
	private readonly Dial _dial;
	private readonly double _r, _width;

	public RingView(double size, double width, Control? centre)
	{
		Width = size;
		Height = size;
		_dial = new Dial(size, size);
		_r = (size - width) / 2 - 1;
		_width = width;
		Children.Add(_dial);
		if (centre != null)
		{
			centre.HorizontalAlignment = HorizontalAlignment.Center;
			centre.VerticalAlignment = VerticalAlignment.Center;
			Children.Add(centre);
		}
	}

	public void Set(double? value, Color color, double? inner = null, Color? innerColor = null)
	{
		_dial.Arcs.Clear();
		_dial.Arcs.Add(new Arc(_r, _width, 0, 360, Draw.Fade(color, 0.16)));
		if (value is double v) _dial.Arcs.Add(new Arc(_r, _width, 0, 360 * Math.Clamp(v, 0, 1), color));
		if (innerColor is Color ic)
		{
			double r2 = _r - _width - 3;
			_dial.Arcs.Add(new Arc(r2, 2, 0, 360, Draw.Fade(ic, 0.14)));
			if (inner is double iv) _dial.Arcs.Add(new Arc(r2, 2, 0, 360 * Math.Clamp(iv, 0, 1), ic));
		}
		_dial.InvalidateVisual();
	}

	/// <summary>Rings inside each other (the fuel and the vitals): one value each, outermost first.</summary>
	public void SetStack(IReadOnlyList<(double? Value, Color Color)> rings, double gap = 2)
	{
		_dial.Arcs.Clear();
		for (int i = 0; i < rings.Count; i++)
		{
			double r = _r - i * (_width + gap);
			if (r <= _width) break;
			_dial.Arcs.Add(new Arc(r, _width, 0, 360, Draw.Fade(rings[i].Color, 0.15)));
			if (rings[i].Value is double v && v > 0.005) _dial.Arcs.Add(new Arc(r, _width, 0, 359.8 * Math.Clamp(v, 0, 1), rings[i].Color, Round: true));
		}
		_dial.InvalidateVisual();
	}

	/// <summary>A ring in equal segments, each its own color (the guns: ready, not ready, no power).</summary>
	public void SetColors(IReadOnlyList<Color> segments)
	{
		_dial.Arcs.Clear();
		int count = Math.Clamp(segments.Count, 1, 24);
		double each = 360.0 / count, gap = count == 1 ? 0 : Math.Min(4, each * 0.25);
		for (int i = 0; i < count; i++)
			_dial.Arcs.Add(new Arc(_r, _width, i * each + gap / 2, each - gap, i < segments.Count ? segments[i] : Color.FromArgb(30, 255, 255, 255)));
		_dial.InvalidateVisual();
	}

	/// <summary>A ring in equal segments, the first <paramref name="done"/> lit (contract objectives).</summary>
	public void SetSegments(int count, int done, Color doneColor, Color nextColor)
	{
		_dial.Arcs.Clear();
		count = Math.Clamp(count, 1, 24);
		double each = 360.0 / count;
		for (int i = 0; i < count; i++)
			_dial.Arcs.Add(new Arc(_r, _width, i * each + 2, each - 4, i < done ? doneColor : i == done ? nextColor : Color.FromArgb(30, 255, 255, 255)));
		_dial.InvalidateVisual();
	}
}
