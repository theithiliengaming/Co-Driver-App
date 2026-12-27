using System;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel.Views;

/// <summary>
/// Route Profile (v2.1 shared toolbar): the route's height along its length, from its points (heights as logged in the
/// game; guessed ones are marked), with the climb, descent, steepest grade and length.
/// </summary>
public sealed class RouteProfileWindow : Window
{
	public static void Open(Window? owner, RouteLayer route, double radiusKm)
	{
		var w = new RouteProfileWindow(route, radiusKm);
		if (owner != null) w.Show(owner); else w.Show();
	}

	private RouteProfileWindow(RouteLayer route, double radiusKm)
	{
		Title = "Uplink · Route Profile · " + route.Name;
		Width = 820;
		Height = 380;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		var way = RouteTies.Waypoints(route).ToList();
		var profile = MapTools.Profile(way.Select(p => new Vec3(p.X, p.Y, p.Z)).ToList(), radiusKm, stepKm: 0.02);
		string words = way.Count < 2 ? "The route needs two points for a profile."
			: $"{RouteFormat.ShortDistance(profile.LengthKm)} long · climbs {profile.ClimbM:0} m · descends {profile.DescentM:0} m · steepest {profile.SteepestGradePct:0}% between points";
		if (way.Any(p => p.HeightGuessed)) words += " · heights of points placed on the map are guesses (dashed)";
		var chart = new ProfileChart(profile, way.Select(p => p.HeightGuessed).ToArray());
		var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,*"), Margin = new Thickness(14) };
		grid.Children.Add(new TextBlock { Text = words, TextWrapping = TextWrapping.Wrap, FontSize = 12.5, Margin = new Thickness(0, 0, 0, 8) });
		Grid.SetRow(chart, 1);
		grid.Children.Add(chart);
		Content = grid;
	}

	private sealed class ProfileChart : Control
	{
		private readonly HeightProfile _p;
		private readonly bool[] _guessed;
		private static readonly IPen Line = new Pen(new SolidColorBrush(Color.FromRgb(61, 201, 214)), 2);
		private static readonly IPen Grid = new Pen(new SolidColorBrush(Color.FromArgb(50, 230, 228, 222)), 1);
		private static readonly IBrush Fill = new SolidColorBrush(Color.FromArgb(60, 61, 201, 214));
		private static readonly IBrush Label = new SolidColorBrush(Color.FromRgb(200, 205, 210));

		public ProfileChart(HeightProfile p, bool[] guessed) { _p = p; _guessed = guessed; }

		public override void Render(DrawingContext ctx)
		{
			double w = Bounds.Width, h = Bounds.Height, left = 56, bottom = 22;
			if (_p.Samples.Count < 2 || _p.LengthKm <= 0) return;
			double lo = _p.Samples.Min(s => s.HeightM), hi = _p.Samples.Max(s => s.HeightM);
			if (hi - lo < 10) { lo -= 5; hi += 5; }
			double X(double km) => left + (w - left - 8) * km / _p.LengthKm;
			double Y(double m) => 6 + (h - bottom - 12) * (1 - (m - lo) / (hi - lo));
			for (int i = 0; i <= 4; i++)
			{
				double m = lo + (hi - lo) * i / 4;
				ctx.DrawLine(Grid, new Point(left, Y(m)), new Point(w - 8, Y(m)));
				Text(ctx, m.ToString("0", CultureInfo.InvariantCulture) + " m", 2, Y(m) - 8);
			}
			for (int i = 0; i <= 4; i++)
			{
				double km = _p.LengthKm * i / 4;
				Text(ctx, RouteFormat.ShortDistance(km), X(km) - 14, h - bottom + 4);
			}
			var geo = new StreamGeometry();
			using (var g = geo.Open())
			{
				g.BeginFigure(new Point(X(0), h - bottom), true);
				foreach (var s in _p.Samples) g.LineTo(new Point(X(s.AlongKm), Y(s.HeightM)));
				g.LineTo(new Point(X(_p.LengthKm), h - bottom));
				g.EndFigure(true);
			}
			ctx.DrawGeometry(Fill, null, geo);
			for (int i = 1; i < _p.Samples.Count; i++)
				ctx.DrawLine(Line, new Point(X(_p.Samples[i - 1].AlongKm), Y(_p.Samples[i - 1].HeightM)), new Point(X(_p.Samples[i].AlongKm), Y(_p.Samples[i].HeightM)));
		}

		private static void Text(DrawingContext ctx, string s, double x, double y) =>
			ctx.DrawText(new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 10.5, Label), new Point(x, y));
	}
}
