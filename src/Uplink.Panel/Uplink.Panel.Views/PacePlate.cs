using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Navigation;

namespace Uplink.Panel.Views;

/// <summary>
/// A rally pace-note plate for a turn call: a tilted square with a black arrow rising from a dot, bent as
/// far as the turn (gentle curve for 30°, firmer for 60°, a square corner for 90°, a hairpin for turn around),
/// and the call in the corner. The colour gives the side: teal for left, orange for right, deeper as the turn
/// gets sharper; straight on is neutral. Drawn in a 100 x 100 box; right turns are drawn as such and left
/// turns mirrored.
/// </summary>
public static class PacePlate
{
	public const string LeftColour = "#5CE1E6";

	public const string RightColour = "#FF914D";

	public const string StraightColour = "#E6E4DE";

	// Right plates lean with their right edge up, left plates are mirrored (the two open away from each other),
	// and the straight plate is a trapezoid narrowing ahead like a road.
	private const string RightPlate = "M5,9 L95,2 L96,91 L4,98 Z";

	private const string LeftPlate = "M5,2 L95,9 L96,98 L4,91 Z";

	private const string StraightPlate = "M18,5 L82,5 L97,96 L3,96 Z";

	private static readonly IBrush Ink = new ImmutableSolidColorBrush(Color.FromRgb(5, 12, 13));

	private static readonly IBrush Shadow = new ImmutableSolidColorBrush(Color.FromArgb(140, 0, 0, 0));

	/// <summary>The side's colour for texts beside the plate.</summary>
	public static string SideColour(TurnCall? call, double angle)
	{
		if (call is null or TurnCall.Straight)
		{
			return StraightColour;
		}
		return IsLeft(call.Value, angle) ? LeftColour : RightColour;
	}

	/// <summary>The plate for a call (null: waiting for a direction).</summary>
	public static Control Create(TurnCall? call, double angle, double size)
	{
		bool left = call.HasValue && IsLeft(call.Value, angle);
		(string Line, string Head, string Label, string Light, string Deep) shape = Shape(call, left);
		string plate = (call is null or TurnCall.Straight) ? StraightPlate : (left ? LeftPlate : RightPlate);
		Canvas canvas = new Canvas { Width = 100.0, Height = 100.0 };
		canvas.Children.Add(new Path { Data = Geometry.Parse(plate), Fill = Shadow, RenderTransform = new TranslateTransform(3.0, 4.0) });
		canvas.Children.Add(new Path
		{
			Data = Geometry.Parse(plate),
			Stroke = Ink,
			StrokeThickness = 1.5,
			Fill = new LinearGradientBrush
			{
				StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
				EndPoint = new RelativePoint(1.0, 1.0, RelativeUnit.Relative),
				GradientStops =
				{
					new GradientStop(Color.Parse(shape.Light), 0.0),
					new GradientStop(Color.Parse(shape.Deep), 1.0)
				}
			}
		});
		Canvas arrow = new Canvas { Width = 100.0, Height = 100.0 };
		if (left)
		{
			arrow.RenderTransform = new ScaleTransform(-1.0, 1.0);
			arrow.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
		}
		if (shape.Line.Length > 0)
		{
			arrow.Children.Add(new Path { Data = Geometry.Parse(shape.Line), Stroke = Ink, StrokeThickness = 7.0, StrokeLineCap = PenLineCap.Round, StrokeJoin = PenLineJoin.Round });
			arrow.Children.Add(new Path { Data = Geometry.Parse(shape.Head), Fill = Ink, Stroke = Ink, StrokeThickness = 2.0, StrokeJoin = PenLineJoin.Round });
		}
		(double dotX, double dotY) = StartOf(shape.Line);
		Ellipse dot = new Ellipse { Width = 13.0, Height = 13.0, Fill = Ink };
		Canvas.SetLeft(dot, dotX - 6.5);
		Canvas.SetTop(dot, dotY - 6.5);
		arrow.Children.Add(dot);
		canvas.Children.Add(arrow);
		if (shape.Label.Length > 0)
		{
			TextBlock label = new TextBlock
			{
				Text = shape.Label,
				FontSize = 20.0,
				FontWeight = FontWeight.Black,
				Foreground = Ink,
				Width = 84.0,
				TextAlignment = left ? TextAlignment.Left : TextAlignment.Right
			};
			Canvas.SetLeft(label, 9.0);
			Canvas.SetTop(label, 69.0);
			canvas.Children.Add(label);
		}
		return new Viewbox { Width = size, Height = size, Child = canvas, HorizontalAlignment = HorizontalAlignment.Center };
	}

	/// <summary>A turn around goes the way the point lies (behind and to the left: hairpin left).</summary>
	private static bool IsLeft(TurnCall call, double angle) => call switch
	{
		TurnCall.Left30 or TurnCall.Left60 or TurnCall.Left90 => true,
		TurnCall.TurnAround => angle < 0.0,
		_ => false,
	};

	private static (string Line, string Head, string Label, string Light, string Deep) Shape(TurnCall? call, bool left)
	{
		string side = left ? "L" : "R";
		return call switch
		{
			null => ("", "", "", "#8A8F91", "#5E6466"),
			TurnCall.Straight => ("M50,84 C50,66 50,50 50,36", "M50,18 L61,38 L39,38 Z", "", "#FAF7EE", "#C7C4BA"),
			TurnCall.Right30 or TurnCall.Left30 => ("M48,84 C48,66 52,52 60,40", "M68,26 L68.7,45 L51.3,35 Z", "30", left ? "#A6F0F3" : "#FFC9A3", left ? "#5CE1E6" : "#FF914D"),
			TurnCall.Right60 or TurnCall.Left60 => ("M46,84 C46,60 54,46 68,38", "M82,30 L73,46.7 L63,29.3 Z", "60", left ? "#5CE1E6" : "#FF914D", left ? "#20C3D6" : "#FF7A1A"),
			TurnCall.Right90 or TurnCall.Left90 => ("M42,84 L42,46 Q42,36 52,36 L70,36", "M86,36 L70,47 L70,25 Z", "90", left ? "#20C3D6" : "#FF7A1A", left ? "#03A3B6" : "#E86600"),
			_ => ("M40,84 L40,42 A14,14 0 0 1 68,42 L68,54", "M68,72 L57,54 L79,54 Z", "Hp", left ? "#0BB0C3" : "#EE6A00", left ? "#03889A" : "#C25500"),
		};
	}

	private static (double X, double Y) StartOf(string line)
	{
		if (line.Length < 2)
		{
			return (50.0, 50.0);
		}
		string[] first = line.Substring(1).Split(' ')[0].Split(',');
		return (double.Parse(first[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(first[1], System.Globalization.CultureInfo.InvariantCulture));
	}
}
