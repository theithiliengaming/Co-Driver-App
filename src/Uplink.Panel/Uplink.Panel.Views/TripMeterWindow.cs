using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// The trip meter on the game: TRIP A and TRIP B in large figures, like a rally car's trip computer. Drag to move,
/// Ctrl + wheel to resize, right-click a trip to reset it to 0 (or use the reset keys).
/// </summary>
public sealed class TripMeterWindow : Window
{
	public const double BaseW = 230.0, BaseH = 104.0;

	private readonly TextBlock _a = Figure();
	private readonly TextBlock _b = Figure();
	private readonly Viewbox _box;

	public TripMeterWindow()
	{
		Title = "Uplink Trip Meter";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		Background = OverlayGlass.On ? Brushes.Transparent : new SolidColorBrush(Color.FromRgb(10, 22, 24));
		TransparencyLevelHint = OverlayGlass.Transparency;
		Grid grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), RowDefinitions = new RowDefinitions("*,*"), Width = BaseW - 16, Height = BaseH - 19 };
		Add(grid, Label("TRIP A"), 0, 0);
		Add(grid, _a, 0, 1);
		Add(grid, Label("TRIP B"), 1, 0);
		Add(grid, _b, 1, 1);
		_box = new Viewbox { Stretch = Stretch.Uniform, Child = grid };
		Border root = new Border
		{
			BorderBrush = OverlayGlass.Edge(new SolidColorBrush(Color.FromRgb(3, 180, 201))),
			Background = OverlayGlass.On ? OverlayGlass.Back() : null,
			CornerRadius = OverlayGlass.On ? OverlayGlass.Corners() : default,
			BorderThickness = new Thickness(0.0, 3.0, 0.0, 0.0),
			Padding = new Thickness(8.0),
			Cursor = new Cursor(StandardCursorType.SizeAll),
			Child = _box
		};
		ToolTip.SetTip(root, "Drag to move · Ctrl + wheel to resize · right-click a trip to reset it");
		root.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			var props = e.GetCurrentPoint(this).Properties;
			if (props.IsLeftButtonPressed) BeginMoveDrag(e);
			else if (props.IsRightButtonPressed)
			{
				if (e.GetPosition(root).Y < root.Bounds.Height / 2) TripMeter.ResetA(); else TripMeter.ResetB();
			}
		};
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			if (!e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
			TripMeterSettings.Set(TripMeterSettings.Current with { Scale = Math.Round(TripMeterSettings.Current.Scale + (e.Delta.Y > 0 ? 0.1 : -0.1), 2) });
			e.Handled = true;
		};
		PositionChanged += (object? _, PixelPointEventArgs e) =>
		{
			if (IsVisible && (TripMeterSettings.Current.WindowX != e.Point.X || TripMeterSettings.Current.WindowY != e.Point.Y))
				TripMeterSettings.Set(TripMeterSettings.Current with { WindowX = e.Point.X, WindowY = e.Point.Y });
		};
		Content = root;
		TripMeterSettings.Changed += OnSettings;
		Closed += (object? _, EventArgs _) => TripMeterSettings.Changed -= OnSettings;
		TripMeterSettings s = TripMeterSettings.Current;
		if (s.WindowX is { } x && s.WindowY is { } y)
		{
			WindowStartupLocation = WindowStartupLocation.Manual;
			Position = new PixelPoint(x, y);
		}
		Refresh();
	}

	private static TextBlock Figure() => new TextBlock { Foreground = Brushes.White, FontSize = 30.0, FontWeight = FontWeight.Bold, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };

	private static TextBlock Label(string text) => new TextBlock { Text = text, Foreground = new SolidColorBrush(Color.FromRgb(3, 180, 201)), FontSize = 13.0, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };

	private static void Add(Grid g, Control c, int row, int col)
	{
		Grid.SetRow(c, row);
		Grid.SetColumn(c, col);
		g.Children.Add(c);
	}

	private void OnSettings() => Avalonia.Threading.Dispatcher.UIThread.Post(Refresh);

	private void Refresh()
	{
		TripMeterSettings s = TripMeterSettings.Current;
		Width = BaseW * s.Scale;
		Height = BaseH * s.Scale;
		if (s.WindowX is { } x && s.WindowY is { } y && (Position.X != x || Position.Y != y)) Position = new PixelPoint(x, y);
		Opacity = s.Opacity;
		_a.Text = TripMeter.Format(s.TripAKm);
		_b.Text = TripMeter.Format(s.TripBKm);
	}
}
