using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// Panels / HUD ▸ Panels on the game: a small made-up example of each panel (Show a sample), so you can see what it is
/// before switching it on. Drawn in the panels' own colours; the figures are samples, not live.
/// </summary>
public static class PanelPreview
{
	private static readonly IBrush Bg = new SolidColorBrush(Color.FromRgb(10, 22, 24));
	private static readonly IBrush Cyan = new SolidColorBrush(Color.FromRgb(3, 180, 201));
	private static readonly IBrush Ice = new SolidColorBrush(Color.FromRgb(92, 225, 230));
	private static readonly IBrush Orange = new SolidColorBrush(Color.FromRgb(255, 122, 0));
	private static readonly IBrush Green = new SolidColorBrush(Color.FromRgb(91, 227, 125));
	private static readonly IBrush Red = new SolidColorBrush(Color.FromRgb(255, 107, 107));
	private static readonly IBrush Dim = new SolidColorBrush(Color.FromArgb(170, 207, 233, 245));
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	public const double W = 268, H = 120;

	/// <summary>The example for a panel id; a plain box for panels without one.</summary>
	public static Control For(string id)
	{
		Control inner = id switch
		{
			"speedo" => new SpeedoDial { Width = 112, Height = 112, SpeedMs = 87 / 3.6, TopKmh = 200, Units = SpeedometerSettings.Current.Units },
			"tripmeter" => Rows(("TRIP A", "12.48"), ("TRIP B", "3.07")),
			"heading" => HeadingTape(),
			"routebar" => RouteBar(),
			"position" => Rows(("P", "2 / 4"), ("GAP", "+2.4")),
			"notes" => Big("BRAKE BEFORE THE LIP", Orange),
			"turn" => TurnCards(),
			"navmap" => NavMap(),
			"hud" => Lines(("POS", "Daymar · 126.0 -149.6 221.3"), ("SPD", "87 km/h"), ("HDG", "042°"), ("NEXT", "Dune crest · 1.2 km")),
			"overlay" => Markers(),
			"racepanel" => Lines(("LAP", "2 / 3"), ("TIME", "04:12.6"), ("SPLIT", "-1.8 s"), ("NEXT", "CP 4")),
			"rallycards" => RallyCard(),
			"flighthud" => Lines(("GATE", "3 / 8 · 640 m ↑40"), ("CLOCK", "01:47.2"), ("ALT", "412 m"), ("SPLIT", "+0.6 s")),
			"party" => Lines(("Ithi1ien", "1st · 6.2 km"), ("Rook", "2nd · +4.1 s"), ("Vela", "3rd · +9.8 s")),
			"team" => Lines(("Team Orange", "2 of 3 in"), ("Team Cyan", "3 of 3 in")),
			_ when PluginRuntime.Panel(id) is { } plugin => PluginRuntime.Make(plugin.Preview ?? plugin.View, id, 256),
			_ when id.StartsWith("tele-", StringComparison.Ordinal) => Lines(("SPEED", "212 m/s"), ("THROTTLE", "68 %"), ("G", "2.1")),
			_ => new TextBlock { Text = "panel", Foreground = Dim, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
		};
		return new Border
		{
			Width = W,
			Height = H,
			Background = new SolidColorBrush(Color.FromRgb(20, 30, 34)),
			CornerRadius = new CornerRadius(6),
			ClipToBounds = true,
			Child = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Margin = new Thickness(6), Child = inner }
		};
	}

	private static Border Panel(Control child, double w = 0) => new Border
	{
		Background = Bg,
		BorderBrush = Cyan,
		BorderThickness = new Thickness(0, 2, 0, 0),
		CornerRadius = new CornerRadius(3),
		Padding = new Thickness(8, 5),
		Width = w > 0 ? w : double.NaN,
		Child = child
	};

	private static Control Rows(params (string Label, string Value)[] rows)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Width = 190 };
		for (int i = 0; i < rows.Length; i++)
		{
			g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			TextBlock l = new TextBlock { Text = rows[i].Label, Foreground = Cyan, FontWeight = FontWeight.Bold, FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
			TextBlock v = new TextBlock { Text = rows[i].Value, Foreground = Brushes.White, FontWeight = FontWeight.Bold, FontSize = 26, FontFamily = Mono, HorizontalAlignment = HorizontalAlignment.Right };
			Grid.SetRow(l, i); Grid.SetRow(v, i); Grid.SetColumn(v, 1);
			g.Children.Add(l); g.Children.Add(v);
		}
		return Panel(g);
	}

	private static Control Lines(params (string Label, string Value)[] rows)
	{
		StackPanel s = new StackPanel { Spacing = 2 };
		foreach (var (label, value) in rows)
			s.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children =
			{
				new TextBlock { Text = label, Foreground = Cyan, FontWeight = FontWeight.Bold, FontSize = 11, Width = 62 },
				new TextBlock { Text = value, Foreground = Brushes.White, FontSize = 12, FontFamily = Mono }
			} });
		return Panel(s, 250);
	}

	/// <summary>The real pace-note turn cards, as the Turn Card panel draws them: a left (teal) and a right (orange) with their distances.</summary>
	private static Control TurnCards()
	{
		StackPanel Card(Uplink.Navigation.TurnCall call, double angle, string distance) => new StackPanel
		{
			Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center,
			Children =
			{
				PacePlate.Create(call, angle, 64.0),
				new TextBlock { Text = distance, FontSize = 14, FontWeight = FontWeight.Bold, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center }
			}
		};
		return Panel(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18, Children = { Card(Uplink.Navigation.TurnCall.Left60, -62, "340 m"), Card(Uplink.Navigation.TurnCall.Right90, 88, "1.2 km") } }, 0);
	}

	private static Control Big(string text, IBrush colour) => Panel(new TextBlock { Text = text, Foreground = colour, FontSize = 20, FontWeight = FontWeight.Bold }, 0);

	private static Control HeadingTape()
	{
		Canvas c = new Canvas { Width = 250, Height = 46, Background = Bg };
		string[] marks = { "330", "N", "030", "060", "E", "120" };
		for (int i = 0; i < marks.Length; i++)
		{
			double x = 18 + i * 43;
			c.Children.Add(Put(new Border { Width = 2, Height = marks[i].Length == 1 ? 14 : 9, Background = marks[i] == "N" ? Red : Cyan }, x, 2));
			c.Children.Add(Put(new TextBlock { Text = marks[i], Foreground = marks[i] == "N" ? Red : Brushes.White, FontSize = 11, FontWeight = FontWeight.Bold }, x - 8, 18));
		}
		c.Children.Add(Put(new TextBlock { Text = "▼ 042°", Foreground = Orange, FontSize = 12, FontWeight = FontWeight.Bold }, 104, 30));
		return c;
	}

	private static Control RouteBar()
	{
		Canvas c = new Canvas { Width = 250, Height = 54, Background = Bg };
		c.Children.Add(Put(new Border { Width = 230, Height = 4, Background = Dim, CornerRadius = new CornerRadius(2) }, 10, 34));
		c.Children.Add(Put(new Border { Width = 120, Height = 4, Background = Ice, CornerRadius = new CornerRadius(2) }, 10, 34));
		foreach (double x in new[] { 10.0, 70, 130, 190, 236 }) c.Children.Add(Put(new Border { Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Background = x <= 130 ? Ice : Dim }, x - 4, 32));
		c.Children.Add(Put(new TextBlock { Text = "↱ Hard right · 340 m", Foreground = Brushes.White, FontSize = 13, FontWeight = FontWeight.Bold }, 10, 6));
		return c;
	}

	private static Control NavMap()
	{
		Canvas c = new Canvas { Width = 110, Height = 110 };
		c.Children.Add(Put(new Ellipse { Width = 108, Height = 108, Fill = Bg, Stroke = Cyan, StrokeThickness = 2 }, 1, 1));
		var route = new Polyline { Points = { new Point(30, 90), new Point(45, 60), new Point(70, 52), new Point(78, 28) }, Stroke = Ice, StrokeThickness = 2.5 };
		c.Children.Add(route);
		c.Children.Add(Put(new Ellipse { Width = 10, Height = 10, Fill = Orange }, 50, 50));
		c.Children.Add(Put(new TextBlock { Text = "N", Foreground = Red, FontSize = 11, FontWeight = FontWeight.Bold }, 51, 4));
		return c;
	}

	private static Control Markers()
	{
		Canvas c = new Canvas { Width = 250, Height = 90 };
		void Marker(double x, double y, string label, IBrush col)
		{
			c.Children.Add(Put(new Ellipse { Width = 12, Height = 12, Stroke = col, StrokeThickness = 2 }, x, y));
			c.Children.Add(Put(new TextBlock { Text = label, Foreground = col, FontSize = 11, FontWeight = FontWeight.Bold }, x + 16, y - 2));
		}
		Marker(30, 20, "Dune crest · 1.2 km", Ice);
		Marker(120, 55, "Rock field · 2.0 km", Orange);
		Marker(60, 70, "Rook · 140 m", Green);
		return c;
	}

	private static Control RallyCard()
	{
		Canvas c = new Canvas { Width = 100, Height = 100, Background = Brushes.White };
		c.Children.Add(Put(new TextBlock { Text = "3", Foreground = Brushes.Black, FontSize = 22, FontWeight = FontWeight.Bold }, 6, 2));
		c.Children.Add(Put(new TextBlock { Text = "2.65", Foreground = Brushes.Black, FontSize = 13, FontWeight = FontWeight.Bold }, 40, 6));
		c.Children.Add(Put(new Border { Width = 92, Height = 2, Background = Brushes.Black }, 4, 30));
		c.Children.Add(Put(new Path { Data = Geometry.Parse("M10,70 C30,40 60,40 85,70"), Stroke = Brushes.Black, StrokeThickness = 4 }, 0, 0));
		c.Children.Add(Put(new TextBlock { Text = "CREST!", Foreground = new SolidColorBrush(Color.FromRgb(214, 40, 40)), FontSize = 12, FontWeight = FontWeight.Bold }, 26, 78));
		return c;
	}

	private static Control Put(Control c, double x, double y)
	{
		Canvas.SetLeft(c, x);
		Canvas.SetTop(c, y);
		return c;
	}
}
