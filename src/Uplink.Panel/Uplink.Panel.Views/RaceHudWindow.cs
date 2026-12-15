using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Navigation;
using Uplink.Panel.Interop;

namespace Uplink.Panel.Views;

/// <summary>
/// The race panel on the game: start number, STANDBY, the 3·2·1 count, GO, the running time, each checkpoint the
/// server has logged ("CP1/3 ✓ LOGGED"), and the finish. Drag it to move it and use the mouse wheel to size it when
/// the Game HUD is not click-through.
/// </summary>
public sealed class RaceHudWindow : Window
{
	public const double BaseWidth = 460;
	public const double BaseHeight = 150;
	private readonly Border _frame;
	private readonly Border _edge = new Border { Height = 3, VerticalAlignment = VerticalAlignment.Top };
	private readonly TextBlock _top = new TextBlock { FontSize = 15, FontWeight = FontWeight.Bold, HorizontalAlignment = HorizontalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
	private readonly TextBlock _big = new TextBlock { FontSize = 62, FontWeight = FontWeight.Black, HorizontalAlignment = HorizontalAlignment.Center, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace") };
	private readonly TextBlock _bottom = new TextBlock { FontSize = 14, HorizontalAlignment = HorizontalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, Foreground = new ImmutableSolidColorBrush(Color.FromRgb(207, 233, 245)) };
	private readonly Viewbox _box;
	private bool _clickThrough = true;
	private bool _dragging;
	private double _scale = 1;
	private (ScreenAnchor Anchor, int PadX, int PadY, double X, double Y, double W, double H)? _place;

	/// <summary>Dragged to a new place: the new padding (pixels) from the anchor.</summary>
	public event Action<int, int>? Dragged;

	/// <summary>Mouse wheel: +1 bigger, -1 smaller.</summary>
	public event Action<int>? Resized;

	public RaceHudWindow()
	{
		Title = "Co-Driver · race panel";
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		var stack = new StackPanel { Spacing = 0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 10) };
		stack.Children.Add(_top);
		stack.Children.Add(_big);
		stack.Children.Add(_bottom);
		var grid = new Grid { Width = BaseWidth, Height = BaseHeight };
		grid.Children.Add(stack);
		grid.Children.Add(_edge);
		_frame = new Border
		{
			Width = BaseWidth,
			Height = BaseHeight,
			// The route bar's look: 80 % dark teal-black, 6 px corners, a 3 px coloured edge along the top.
			CornerRadius = new CornerRadius(6),
			ClipToBounds = true,
			Background = new ImmutableSolidColorBrush(Color.FromArgb(204, 5, 12, 13)),
			Child = grid
		};
		_box = new Viewbox { Child = _frame, Stretch = Stretch.Uniform };
		Content = _box;
		PointerPressed += (_, e) =>
		{
			if (!_clickThrough && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			{
				_dragging = true;
				BeginMoveDrag(e);
				FinishDrag();
			}
		};
		PointerReleased += (_, _) => FinishDrag();
		PointerWheelChanged += (_, e) =>
		{
			if (_clickThrough) return;
			Resized?.Invoke(e.Delta.Y > 0 ? 1 : -1);
			e.Handled = true;
		};
		Opened += (_, _) => Win32ClickThrough.Apply(this, _clickThrough);
		SetScale(1);
	}

	private double Scaling => DesktopScaling > 0 ? DesktopScaling : 1;

	public void SetClickThrough(bool on)
	{
		if (on == _clickThrough) return;
		_clickThrough = on;
		if (IsVisible) Win32ClickThrough.Apply(this, on);
	}

	public void SetScale(double scale)
	{
		if (Math.Abs(scale - _scale) < 0.001 && Width > 0) return;
		_scale = scale;
		Width = BaseWidth * scale;
		Height = BaseHeight * scale;
	}

	public void PlaceIn(ScreenAnchor anchor, int padX, int padY, double gameX, double gameY, double gameWidth, double gameHeight)
	{
		_place = (anchor, padX, padY, gameX, gameY, gameWidth, gameHeight);
		if (_dragging) return;
		double w = BaseWidth * _scale * Scaling, h = BaseHeight * _scale * Scaling;
		var (left, top) = ScreenPlacement.Place(anchor, padX, padY, gameX, gameY, gameWidth, gameHeight, w, h);
		var at = new PixelPoint((int)Math.Round(left), (int)Math.Round(top));
		if (Position != at) Position = at;
	}

	private void FinishDrag()
	{
		if (!_dragging) return;
		_dragging = false;
		if (_place is not { } p) return;
		double w = BaseWidth * _scale * Scaling, h = BaseHeight * _scale * Scaling;
		var (padX, padY) = ScreenPlacement.PadFor(p.Anchor, Position.X, Position.Y, p.X, p.Y, p.W, p.H, w, h);
		Dragged?.Invoke(padX, padY);
	}

	private static readonly IBrush Calm = new ImmutableSolidColorBrush(Color.FromRgb(230, 228, 222));
	private static readonly IBrush Amber = new ImmutableSolidColorBrush(Color.FromRgb(255, 196, 61));
	private static readonly IBrush Orange = new ImmutableSolidColorBrush(Color.FromRgb(255, 138, 61));
	private static readonly IBrush Red = new ImmutableSolidColorBrush(Color.FromRgb(255, 95, 95));
	private static readonly IBrush Green = new ImmutableSolidColorBrush(Color.FromRgb(95, 224, 140));
	private static readonly IBrush Teal = new ImmutableSolidColorBrush(Color.FromRgb(64, 200, 220));

	public void Show(RacePanelView view, DateTime nowUtc)
	{
		_top.Text = view.Top;
		_big.Text = view.Big;
		_bottom.Text = view.Bottom;
		IBrush tone = view.Tone switch
		{
			RaceTone.Ready => Green,
			RaceTone.Standby => Amber,
			RaceTone.Count => Red,
			RaceTone.Go => Green,
			RaceTone.Running => Calm,
			RaceTone.Confirmed => Green,
			RaceTone.Done => Green,
			RaceTone.Out => Red,
			_ => Calm
		};
		bool blink = view.Flash && nowUtc.Millisecond < 500;
		_big.Foreground = view.Tone == RaceTone.Running ? Calm : tone;
		_top.Foreground = view.Tone is RaceTone.Confirmed or RaceTone.Done ? Green : view.Tone == RaceTone.Standby ? Amber : Teal;
		_edge.Background = blink ? Calm : tone;
		_big.FontSize = view.Big.Length > 7 ? 54 : 62;
	}
}
