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
	// One table for every lap row, so the columns line up and size to what's in them; centered under the big time.
	private readonly Grid _lapList = new Grid { Margin = new Thickness(16, 0, 16, 10), HorizontalAlignment = HorizontalAlignment.Center };
	// The Instruments look's title tick (accent color), before the title on the lap board.
	private readonly Border _tick = new Border { Width = 3, Height = 12, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
	private bool _lapMode;
	private double _fitWidth;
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
		stack.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Children = { _tick, _top } });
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
		_fitWidth = 0;
		_lapKey = "";
	}

	public sealed record LapRow(string Label, string Time, string Delta, string Sectors, IBrush? Tint, bool Dim, bool Bold);

	/// <summary>
	/// The lap board under the big time, or none (null). The panel grows to fit the rows and is only as wide as it needs to
	/// be (owner, 1 Jan 2027: results centered, the panel condensed to fit), in the Instruments glass look when that's on.
	/// </summary>
	public void SetLapRows(IReadOnlyList<LapRow>? rows)
	{
		bool lapMode = rows != null;
		if (lapMode != _lapMode) { _lapMode = lapMode; _fitWidth = 0; _lapKey = "-"; }
		StyleBoard();
		string key = rows == null ? "" : string.Join("|", rows.Select(r => r.Label + r.Time + r.Delta + r.Sectors + r.Dim + r.Bold));
		if (key != _lapKey)
		{
			_lapKey = key;
			FillRows(rows ?? Array.Empty<LapRow>());
		}
		Fit(rows?.Count ?? 0);
	}

	private static IBrush Themed(uint argb) => new ImmutableSolidColorBrush(Color.FromUInt32(argb));

	/// <summary>The lap board in the look of the other glass panels: the theme's hairline edge, title and colors.</summary>
	private void StyleBoard()
	{
		bool glass = _lapMode && OverlayGlass.On;
		TelemetryTheme t = OverlayGlass.Theme;
		_tick.IsVisible = glass;
		_frame.BorderThickness = glass ? new Thickness(1) : default;
		if (glass)
		{
			_tick.Background = Themed(t.Accent);
			_frame.BorderBrush = Themed(t.Edge);
			_frame.Background = OverlayGlass.Back();
			_top.LetterSpacing = 2.2;
			_top.FontWeight = FontWeight.SemiBold;
			if (_top.Foreground == Teal) _top.Foreground = Themed(t.Title);
			if (_big.Foreground == Calm) _big.Foreground = Themed(t.Title);
			_bottom.Foreground = Themed(t.Secondary);
		}
		else
		{
			_top.LetterSpacing = 0;
			_top.FontWeight = FontWeight.Bold;
			_bottom.Foreground = BottomCalm;
		}
	}

	private static readonly IBrush BottomCalm = new ImmutableSolidColorBrush(Color.FromRgb(207, 233, 245));

	private void FillRows(IReadOnlyList<LapRow> rows)
	{
		_lapList.Children.Clear();
		_lapList.RowDefinitions.Clear();
		bool glass = OverlayGlass.On;
		TelemetryTheme t = OverlayGlass.Theme;
		bool anySectors = rows.Any(r => r.Sectors.Length > 0);
		_lapList.ColumnDefinitions = new ColumnDefinitions(anySectors ? "Auto,Auto,Auto,Auto" : "Auto,Auto,Auto");
		var mono = new FontFamily("Consolas, Cascadia Mono, monospace");
		double gap = _size == "large" ? 18 : _size == "small" ? 10 : 14;
		double rh = LapRowHeight * _rowFont / 15;
		IBrush labelColor = glass ? Themed(t.Instrument) : Teal;
		IBrush timeColor = glass ? Themed(t.Title) : Calm;
		IBrush sectorColor = glass ? Themed(t.Secondary) : new ImmutableSolidColorBrush(Color.FromRgb(150, 175, 190));
		for (int i = 0; i < rows.Count; i++)
		{
			LapRow r = rows[i];
			_lapList.RowDefinitions.Add(new RowDefinition(rh + 1, GridUnitType.Pixel));
			IBrush fg = r.Tint ?? timeColor;
			var weight = r.Bold ? FontWeight.Bold : FontWeight.SemiBold;
			double opacity = r.Dim ? 0.5 : 1;
			void Cell(TextBlock b, int col, bool last)
			{
				b.VerticalAlignment = VerticalAlignment.Center;
				b.Opacity = opacity;
				b.Margin = new Thickness(0, 0, last ? 0 : gap, 0);
				Grid.SetRow(b, i);
				Grid.SetColumn(b, col);
				_lapList.Children.Add(b);
			}
			Cell(new TextBlock { Text = r.Label, FontSize = _rowFont - 2.5, FontWeight = weight, LetterSpacing = glass ? 1.2 : 0, Foreground = r.Bold ? fg : labelColor }, 0, false);
			Cell(new TextBlock { Text = r.Time, FontSize = _rowFont, FontWeight = weight, FontFamily = mono, Foreground = fg, HorizontalAlignment = HorizontalAlignment.Right }, 1, false);
			Cell(new TextBlock { Text = r.Delta, FontSize = _rowFont - 2.5, FontFamily = mono, Foreground = r.Delta.StartsWith('-') ? Green : r.Delta.StartsWith('+') ? Orange : r.Tint ?? sectorColor }, 2, !anySectors);
			if (anySectors)
				Cell(new TextBlock { Text = r.Sectors, FontSize = _rowFont - 4, FontFamily = mono, Foreground = sectorColor }, 3, true);
		}
	}

	/// <summary>
	/// Sizes the panel: the race panel keeps its width; the lap board is as wide as its widest line (the title, the big
	/// time, the note or the table) - it grows to fit a longer note, and starts narrow again when the board or its size changes.
	/// </summary>
	private void Fit(int rowCount)
	{
		if (!_lapMode) _width = BaseWidth;
		else
		{
			_grid.Width = double.NaN;
			_frame.Width = double.NaN;
			_grid.Height = double.NaN;
			_grid.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double min = _size == "small" ? 200 : _size == "large" ? 300 : 250;
			_fitWidth = Math.Max(_fitWidth, Math.Clamp(Math.Ceiling(_grid.DesiredSize.Width) + 6, min, 1100));
			_width = _fitWidth;
		}
		double rh = LapRowHeight * _rowFont / 15;
		_height = BaseHeight + (rowCount > 0 ? rowCount * (rh + 1) + 10 : 0);
		_grid.Width = _width;
		_frame.Width = _width;
		_grid.Height = _height;
		_frame.Height = _height;
		Width = _width * _scale;
		Height = _height * _scale;
		if (_place is { } p) PlaceIn(p.Anchor, p.PadX, p.PadY, p.X, p.Y, p.W, p.H);
	}
}
