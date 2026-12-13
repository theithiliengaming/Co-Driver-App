using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Uplink.Navigation;

namespace Uplink.Panel.Views;

/// <summary>
/// Draws a route icon (16 x 16 path data) at any size: the shape filled with the point's colour, line art
/// in the colour over a dark halo, then the symbol and letters on top.
/// </summary>
public static class RouteIconControl
{
	public static Control Create(RouteIcon icon, IBrush fill, IBrush edge, double size)
	{
		Canvas canvas = new Canvas
		{
			Width = 16.0,
			Height = 16.0
		};
		if (icon.Shape != null)
		{
			canvas.Children.Add(new Path
			{
				Data = Geometry.Parse(icon.Shape),
				Fill = fill,
				Stroke = edge,
				StrokeThickness = 1.1,
				StrokeJoin = PenLineJoin.Round
			});
		}
		if (icon.Dark != null)
		{
			canvas.Children.Add(new Path
			{
				Data = Geometry.Parse(icon.Dark),
				Fill = edge
			});
		}
		if (icon.Line != null)
		{
			canvas.Children.Add(new Path
			{
				Data = Geometry.Parse(icon.Line),
				Stroke = edge,
				StrokeThickness = 3.6,
				StrokeLineCap = PenLineCap.Round,
				StrokeJoin = PenLineJoin.Round
			});
			canvas.Children.Add(new Path
			{
				Data = Geometry.Parse(icon.Line),
				Stroke = fill,
				StrokeThickness = 1.8,
				StrokeLineCap = PenLineCap.Round,
				StrokeJoin = PenLineJoin.Round
			});
		}
		if (icon.Symbol != null)
		{
			if (!icon.SymbolOnShape)
			{
				canvas.Children.Add(new Path
				{
					Data = Geometry.Parse(icon.Symbol),
					Stroke = edge,
					StrokeThickness = 3.4,
					StrokeLineCap = PenLineCap.Round,
					StrokeJoin = PenLineJoin.Round
				});
			}
			canvas.Children.Add(new Path
			{
				Data = Geometry.Parse(icon.Symbol),
				Stroke = icon.SymbolOnShape ? edge : fill,
				StrokeThickness = 1.7,
				StrokeLineCap = PenLineCap.Round,
				StrokeJoin = PenLineJoin.Round
			});
		}
		if (icon.Text != null)
		{
			TextBlock text = new TextBlock
			{
				Text = icon.Text,
				Width = 16.0,
				TextAlignment = TextAlignment.Center,
				FontSize = icon.TextSize,
				FontWeight = FontWeight.Black,
				Foreground = edge,
				LineHeight = icon.TextSize
			};
			Canvas.SetLeft(text, 0.0);
			Canvas.SetTop(text, (16.0 - icon.TextSize) / 2.0 - icon.TextSize * 0.08);
			canvas.Children.Add(text);
		}
		return new Viewbox
		{
			Width = size,
			Height = size,
			Stretch = Stretch.Uniform,
			Child = canvas,
			IsHitTestVisible = false
		};
	}
}
