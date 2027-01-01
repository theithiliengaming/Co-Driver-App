using System;
using System.Collections.Generic;
using System.Linq;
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
	private readonly Grid _grid;
	// v2.1.4 lap practice: the lap board under the big time (best lap first, then the latest).
	private readonly StackPanel _lapList = new StackPanel { Margin = new Thickness(16, 0, 16, 10), Spacing = 1 };
	private double _height = BaseHeight;
	private double _width = BaseWidth;
	private string _lapKey = "";
	public const double LapRowHeight = 21;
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
		Title = "Uplink · race panel";
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		TransparencyLevelHint = OverlayGlass.Transparency;
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		var stack = new StackPanel { Spacing = 0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 10) };
		stack.Children.Add(_top);
		stack.Children.Add(_big);
		stack.Children.Add(_bottom);
		_grid = new Grid { Width = BaseWidth, Height = BaseHeight, RowDefinitions = new RowDefinitions($"{BaseHeight},*") };
		var grid = _grid;
		grid.Children.Add(stack);
		Grid.SetRow(_lapList, 1);
		grid.Children.Add(_lapList);
		grid.Children.Add(_edge);
		_frame = new Border
		{
			Width = BaseWidth,
			Height = BaseHeight,
			// The route bar's look: 80 % dark teal-black, 6 px corners, a 3 px colored edge along the top.
			CornerRadius = OverlayGlass.Corners(),
			ClipToBounds = true,
			Background = OverlayGlass.Back(),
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
		if (Math.Abs(scale - _scale) < 0.001 && Math.Abs(Width - _width * scale) < 0.5 && Math.Abs(Height - _height * scale) < 0.5) return;
		_scale = scale;
		Width = _width * scale;
		Height = _height * scale;
	}

	public void PlaceIn(ScreenAnchor anchor, int padX, int padY, double gameX, double gameY, double gameWidth, double gameHeight)
	{
		_place = (anchor, padX, padY, gameX, gameY, gameWidth, gameHeight);
		if (_dragging) return;
		double w = _width * _scale * Scaling, h = _height * _scale * Scaling;
		var (left, top) = ScreenPlacement.Place(anchor, padX, padY, gameX, gameY, gameWidth, gameHeight, w, h);
		var at = new PixelPoint((int)Math.Round(left), (int)Math.Round(top));
		if (Position != at) Position = at;
	}

	private void FinishDrag()
	{
		if (!_dragging) return;
		_dragging = false;
		if (_place is not { } p) return;
		double w = _width * _scale * Scaling, h = _height * _scale * Scaling;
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
		_big.FontSize = (view.Big.Length > 7 ? 54 : 62) * (_size == "small" ? 0.75 : _size == "large" ? 1.15 : 0.9);
	}

	/// <summary>One line of the lap board: a label (★ BEST, L7), the lap time, the difference to the best, the sectors.</summary>
	private string _size = "normal";
	private double _rowFont = 15;

	/// <summary>v2.1.4 lap board size: "small", "normal" or "large" (the big time, the header and the rows).</summary>
	public void SetLapSize(string size)
	{
		if (size == _size) return;
		_size = size;
		_rowFont = size == "small" ? 13 : size == "large" ? 18 : 15;
		_top.FontSize = size == "small" ? 13 : size == "large" ? 18 : 15;
		_bottom.FontSize = size == "small" ? 12.5 : size == "large" ? 16 : 14;
		// Small is narrow (no sector column); Large is wide enough for every sector time.
		_width = size == "small" ? 320 : size == "large" ? 640 : BaseWidth;
		_grid.Width = _width;
		_frame.Width = _width;
		_lapKey = "";
	}

	public sealed record LapRow(string Label, string Time, string Delta, string Sectors, IBrush? Tint, bool Dim, bool Bold);

	/// <summary>The lap board under the big time, or none (null or empty). The panel grows to fit it.</summary>
	public void SetLapRows(IReadOnlyList<LapRow>? rows)
	{
		string key = rows == null ? "" : string.Join("|", rows.Select(r => r.Label + r.Time + r.Delta + r.Sectors + r.Dim + r.Bold));
		if (key == _lapKey) return;
		_lapKey = key;
		_lapList.Children.Clear();
		var mono = new FontFamily("Consolas, Cascadia Mono, monospace");
		foreach (LapRow r in rows ?? Array.Empty<LapRow>())
		{
			double rh = LapRowHeight * _rowFont / 15;
			var g = new Grid { ColumnDefinitions = new ColumnDefinitions(_size == "large" ? "76,140,92,*" : _size == "small" ? "58,100,70,*" : "64,112,78,*"), Height = rh, Opacity = r.Dim ? 0.5 : 1 };
			IBrush fg = r.Tint ?? Calm;
			var weight = r.Bold ? FontWeight.Bold : FontWeight.SemiBold;
			g.Children.Add(new TextBlock { Text = r.Label, FontSize = 12.5, FontWeight = weight, Foreground = r.Bold ? fg : Teal, VerticalAlignment = VerticalAlignment.Center });
			var time = new TextBlock { Text = r.Time, FontSize = _rowFont, FontWeight = weight, FontFamily = mono, Foreground = fg, VerticalAlignment = VerticalAlignment.Center };
			Grid.SetColumn(time, 1);
			g.Children.Add(time);
			var delta = new TextBlock { Text = r.Delta, FontSize = _size == "large" ? 15 : 12.5, FontFamily = mono, Foreground = r.Delta.StartsWith('-') ? Green : r.Delta.StartsWith('+') ? Orange : Calm, VerticalAlignment = VerticalAlignment.Center };
			Grid.SetColumn(delta, 2);
			g.Children.Add(delta);
			var sectors = new TextBlock { Text = r.Sectors, FontSize = _size == "large" ? 13 : 11, FontFamily = mono, Foreground = new ImmutableSolidColorBrush(Color.FromRgb(150, 175, 190)), VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
			Grid.SetColumn(sectors, 3);
			g.Children.Add(sectors);
			_lapList.Children.Add(g);
		}
		int n = rows?.Count ?? 0;
		_height = BaseHeight + (n > 0 ? n * (LapRowHeight * _rowFont / 15 + 1) + 10 : 0);
		_grid.Height = _height;
		_frame.Height = _height;
		Width = _width * _scale;
		Height = _height * _scale;
		if (_place is { } p) PlaceIn(p.Anchor, p.PadX, p.PadY, p.X, p.Y, p.W, p.H);
	}
}
