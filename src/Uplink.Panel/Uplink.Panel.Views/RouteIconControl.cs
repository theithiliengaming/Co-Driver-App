using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Uplink.Navigation;

namespace Uplink.Panel.Views;

/// <summary>Draws a route icon (16 x 16 path data) at any size: the shape filled with the point's colour, the symbol on top.</summary>
public static class RouteIconControl
{
	public static Control Create(RouteIcon icon, IBrush fill, IBrush edge, double size)
	{
		Canvas canvas = new Canvas
		{
			Width = 16.0,
			Height = 16.0
		};
		canvas.Children.Add(new Path
		{
			Data = Geometry.Parse(icon.Shape),
			Fill = fill,
			Stroke = edge,
			StrokeThickness = 1.1,
			StrokeJoin = PenLineJoin.Round
		});
		if (icon.Symbol != null)
		{
			canvas.Children.Add(new Path
			{
				Data = Geometry.Parse(icon.Symbol),
				Stroke = icon.SymbolOnShape ? edge : fill,
				StrokeThickness = 1.7,
				StrokeLineCap = PenLineCap.Round,
				StrokeJoin = PenLineJoin.Round
			});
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
