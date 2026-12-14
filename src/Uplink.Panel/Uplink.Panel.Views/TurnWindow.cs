using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Navigation;
using Uplink.Panel.Interop;

namespace Uplink.Panel.Views;

/// <summary>
/// The turn arrow panel: a small window over the game that points the rough way to the next route point
/// (straight, 30°, 60°, 90° left or right, or turn around) with the distance. Drag it to move it and use
/// the mouse wheel over it to resize it (when the HUD is not click-through, like the Game HUD). Its place
/// and size are remembered. Always dark, like the other in-game panels.
/// </summary>
public sealed class TurnWindow : Window
{
	private static readonly IBrush Back = new ImmutableSolidColorBrush(Color.FromArgb(200, 5, 12, 13));

	private static readonly IBrush Edge = new ImmutableSolidColorBrush(Color.FromArgb(255, 4, 10, 16));

	private static readonly IBrush TextBrush = new ImmutableSolidColorBrush(4293321950u);

	private static readonly IBrush DimText = new ImmutableSolidColorBrush(4287663232u);

	// An arrow pointing up, centred on (0,0) in a 100 x 100 box; rotated for the call.
	private const string Arrow = "M0,-44 L30,-8 L12,-8 L12,40 L-12,40 L-12,-8 L-30,-8 Z";

	// A U-turn arrow for "turn around".
	private const string UTurn = "M-24,40 L-24,-6 A22,22 0 0,1 20,-6 L20,10 L32,10 L12,34 L-8,10 L4,10 L4,-6 A6,6 0 0,0 -8,-6 L-8,40 Z";

	private readonly Path _arrow = new Path { Stretch = Stretch.None, StrokeThickness = 4.0, Stroke = Edge, StrokeJoin = PenLineJoin.Round, RenderTransformOrigin = new RelativePoint(0.0, 0.0, RelativeUnit.Absolute) };

	private readonly TextBlock _call = new TextBlock { FontSize = 16.0, FontWeight = FontWeight.Bold, HorizontalAlignment = HorizontalAlignment.Center };

	private readonly TextBlock _distance = new TextBlock { FontSize = 15.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), HorizontalAlignment = HorizontalAlignment.Center, Foreground = TextBrush };

	private readonly TextBlock _name = new TextBlock { FontSize = 11.0, HorizontalAlignment = HorizontalAlignment.Center, Foreground = DimText, MaxWidth = 170.0, TextTrimming = TextTrimming.CharacterEllipsis };

	private readonly ScaleTransform _scaleTransform = new ScaleTransform(1.0, 1.0);

	private readonly Border _box;

	private bool _clickThrough;

	private string _shownKey = "";

	/// <summary>Raised after the panel is dragged or resized: its position (pixels) and size.</summary>
	public event Action<PixelPoint, double>? Moved;

	public double PanelScale { get; private set; } = 1.0;

	public TurnWindow()
	{
		Title = "Uplink · turn";
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new WindowTransparencyLevel[1] { WindowTransparencyLevel.Transparent };
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		SizeToContent = SizeToContent.WidthAndHeight;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		Canvas arrowBox = new Canvas { Width = 100.0, Height = 100.0 };
		Canvas.SetLeft(_arrow, 50.0);
		Canvas.SetTop(_arrow, 50.0);
		arrowBox.Children.Add(_arrow);
		StackPanel body = new StackPanel
		{
			Spacing = 2.0,
			Children =
			{
				(Control)new Viewbox { Width = 72.0, Height = 72.0, Child = arrowBox, HorizontalAlignment = HorizontalAlignment.Center },
				(Control)_call,
				(Control)_distance,
				(Control)_name
			}
		};
		_box = new Border
		{
			Background = Back,
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(12.0, 8.0),
			BorderThickness = new Thickness(0.0, 3.0, 0.0, 0.0),
			MinWidth = 120.0,
			Child = body
		};
		Content = new LayoutTransformControl { LayoutTransform = _scaleTransform, Child = _box };
		PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!_clickThrough && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			{
				BeginMoveDrag(e);
			}
		};
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			if (!_clickThrough)
			{
				SetScale(PanelScale + ((e.Delta.Y > 0.0) ? 0.1 : -0.1));
				Moved?.Invoke(Position, PanelScale);
				e.Handled = true;
			}
		};
		PositionChanged += (object? _, PixelPointEventArgs e) => Moved?.Invoke(e.Point, PanelScale);
		Opened += (object? _, EventArgs _) => Win32ClickThrough.Apply(this, _clickThrough);
	}

	public void SetScale(double scale)
	{
		PanelScale = Math.Clamp(Math.Round(scale, 2), 0.5, 3.0);
		_scaleTransform.ScaleX = PanelScale;
		_scaleTransform.ScaleY = PanelScale;
	}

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

	/// <summary>Shows the call for the next point. With no reading yet (no position, standing still with no view), shows the distance only.</summary>
	public void Show(RouteNext next, TurnReading? turn, double? km)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(next.Target.Colour);
		string key = (turn?.Call.ToString() ?? "none") + "|" + next.Target.Point.Id + "|" + next.Target.Colour;
		if (key != _shownKey)
		{
			_shownKey = key;
			IBrush colour = new ImmutableSolidColorBrush(Color.FromRgb(r, g, b));
			_box.BorderBrush = colour;
			_arrow.Fill = colour;
			_call.Foreground = colour;
			if (turn == null)
			{
				_arrow.Data = Geometry.Parse("M-10,0 A10,10 0 1,1 10,0 A10,10 0 1,1 -10,0 Z");
				_arrow.RenderTransform = null;
				_call.Text = "…";
			}
			else
			{
				(double arrowDeg, string text) = TurnGuide.Describe(turn.Call);
				_arrow.Data = Geometry.Parse((turn.Call == TurnCall.TurnAround) ? UTurn : Arrow);
				_arrow.RenderTransform = (turn.Call == TurnCall.TurnAround) ? null : new RotateTransform(arrowDeg);
				_call.Text = text;
			}
			_name.Text = next.Target.Point.Name;
		}
		_distance.Text = (km is double d) ? RouteFormat.ShortDistance(d) : "";
	}
}
