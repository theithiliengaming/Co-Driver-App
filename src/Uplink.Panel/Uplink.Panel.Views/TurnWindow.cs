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
using Uplink.Protocol;
using Uplink.Panel.Interop;

namespace Uplink.Panel.Views;

/// <summary>
/// The route bar over the game: the racer's place in the field on the left (during a live event), the notes for the next route point on the left and its turn card on the
/// right, joined into one bar of one height with a coloured edge along the top (the next point's colour)
/// and a divider between them. With no note to show, only the turn card is shown. The bar keeps its centre
/// lined up with the game window (left, centre or right, with an offset and a gap from the top: Settings ▸ ROUTES) as
/// it grows and shrinks. Drag it to move it; mouse wheel over it to resize it (when the HUD is not click-through).
/// Always dark, like the other in-game panels.
/// </summary>
public sealed class TurnWindow : Window
{
	private static readonly IBrush Back = new ImmutableSolidColorBrush(Color.FromArgb(204, 5, 12, 13));

	private static readonly IBrush LabelBrush = new ImmutableSolidColorBrush(Color.FromRgb(207, 233, 245));

	private static readonly IBrush TextBrush = new ImmutableSolidColorBrush(4293321950u);

	private static readonly IBrush IconEdge = new ImmutableSolidColorBrush(Color.FromArgb(230, 4, 10, 16));

	private const double TurnWidth = 104.0;

	private const double PlaceWidth = 150.0;

	private static readonly IBrush DefaultAccent = new ImmutableSolidColorBrush(Color.FromRgb(255, 138, 61));

	private static readonly IBrush Behind = new ImmutableSolidColorBrush(Color.FromRgb(255, 145, 77));

	private static readonly IBrush Ahead = new ImmutableSolidColorBrush(Color.FromRgb(95, 224, 160));

	private static readonly IBrush OfBrush = new ImmutableSolidColorBrush(Color.FromRgb(144, 140, 128));

	private readonly TextBlock _big = new TextBlock { FontSize = 34.0, FontWeight = FontWeight.ExtraBold, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Bottom };

	private readonly TextBlock _of = new TextBlock { FontSize = 16.0, FontWeight = FontWeight.SemiBold, Foreground = OfBrush, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0.0, 0.0, 0.0, 5.0) };

	private readonly TextBlock _gap = new TextBlock { FontSize = 14.0, FontWeight = FontWeight.Bold, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), HorizontalAlignment = HorizontalAlignment.Center };

	private readonly TextBlock _detail = new TextBlock { FontSize = 11.0, Foreground = LabelBrush, Opacity = 0.75, HorizontalAlignment = HorizontalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = PlaceWidth - 10.0 };

	private readonly Border _place;

	private readonly Border _turnPart;

	private IBrush _accent = DefaultAccent;

	private readonly ContentControl _plate = new ContentControl { HorizontalAlignment = HorizontalAlignment.Center };

	private readonly TextBlock _distance = new TextBlock { FontSize = 14.0, FontWeight = FontWeight.Bold, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), HorizontalAlignment = HorizontalAlignment.Center, Foreground = TextBrush };

	private readonly StackPanel _head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, HorizontalAlignment = HorizontalAlignment.Center };

	private readonly TextBlock _fix = new TextBlock { FontSize = 12.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), VerticalAlignment = VerticalAlignment.Center };

	private readonly TextBlock _note = new TextBlock { FontSize = 17.0, FontWeight = FontWeight.SemiBold, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, MaxWidth = 560.0, TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };

	/// <summary>Obstacles tied to the next waypoint: icon, name, distance and note, a row each (up to 3, then "+N more").</summary>
	private readonly StackPanel _obstacles = new StackPanel { Spacing = 2.0, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0.0, 2.0, 0.0, 0.0) };

	private readonly List<(TextBlock Distance, RouteTarget Target)> _obstacleDistances = new List<(TextBlock, RouteTarget)>();

	public const int MaxObstacleRows = 3;

	private readonly TextBlock _then = new TextBlock { FontSize = 11.0, Foreground = LabelBrush, Opacity = 0.7, HorizontalAlignment = HorizontalAlignment.Center };

	private readonly Border _notes;

	private readonly Border _bar;

	private readonly ScaleTransform _scaleTransform = new ScaleTransform(1.0, 1.0);

	private bool _clickThrough;

	private string _shownKey = "";

	private (double X, double Y, double Width)? _game;

	private RouteBarAnchor _anchor = RouteBarAnchor.Centre;

	private int _offsetX;

	private int _padTop;

	private bool _placing;

	private bool _dragging;

	/// <summary>Raised after the racer drags the bar: the new sideways offset and top padding against the game window.</summary>
	public event Action<int, int>? Dragged;

	/// <summary>Raised after the racer resizes the bar with the mouse wheel.</summary>
	public event Action<double>? Scaled;

	public double PanelScale { get; private set; } = 1.0;

	public TurnWindow()
	{
		Title = "Co-Driver · route bar";
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new WindowTransparencyLevel[1] { WindowTransparencyLevel.Transparent };
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		SizeToContent = SizeToContent.WidthAndHeight;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		_place = new Border
		{
			Width = PlaceWidth,
			Padding = new Thickness(5.0, 6.0),
			IsVisible = false,
			VerticalAlignment = VerticalAlignment.Stretch,
			Child = new StackPanel
			{
				Spacing = 2.0,
				VerticalAlignment = VerticalAlignment.Center,
				Children =
				{
					(Control)new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, HorizontalAlignment = HorizontalAlignment.Center, Children = { (Control)_big, (Control)_of } },
					(Control)_gap,
					(Control)_detail
				}
			}
		};
		_notes = new Border
		{
			Padding = new Thickness(14.0, 8.0),
			BorderThickness = new Thickness(0.0, 0.0, 2.0, 0.0),
			VerticalAlignment = VerticalAlignment.Stretch,
			Child = new StackPanel
			{
				Spacing = 4.0,
				VerticalAlignment = VerticalAlignment.Center,
				Children = { (Control)_head, (Control)_note, (Control)_obstacles, (Control)_then }
			}
		};
		Border turn = _turnPart = new Border
		{
			Width = TurnWidth,
			Padding = new Thickness(8.0),
			Child = new StackPanel
			{
				Spacing = 6.0,
				VerticalAlignment = VerticalAlignment.Center,
				Children = { (Control)_plate, (Control)_distance }
			}
		};
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,Auto") };
		Grid.SetColumn(_place, 0);
		Grid.SetColumn(_notes, 1);
		Grid.SetColumn(turn, 2);
		row.Children.Add(_place);
		row.Children.Add(_notes);
		row.Children.Add(turn);
		_bar = new Border
		{
			Background = Back,
			CornerRadius = new CornerRadius(6.0),
			BorderThickness = new Thickness(0.0, 3.0, 0.0, 0.0),
			BorderBrush = DefaultAccent,
			ClipToBounds = true,
			Child = row
		};
		Content = new LayoutTransformControl { LayoutTransform = _scaleTransform, Child = _bar };
		PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!_clickThrough && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			{
				_dragging = true;
				BeginMoveDrag(e);
				// On Windows the drag runs until the button is let go; elsewhere PointerReleased ends it.
				FinishDrag();
			}
		};
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			if (!_clickThrough)
			{
				SetScale(PanelScale + ((e.Delta.Y > 0.0) ? 0.1 : -0.1));
				Scaled?.Invoke(PanelScale);
				e.Handled = true;
			}
		};
		PointerReleased += (object? _, PointerReleasedEventArgs _) => FinishDrag();
		Opened += (object? _, EventArgs _) => Win32ClickThrough.Apply(this, _clickThrough);
	}

	private double WidthPixels => ClientSize.Width * ((DesktopScaling > 0.0) ? DesktopScaling : 1.0);

	/// <summary>
	/// Places the bar against the game window (pixels): lined up left, centre or right, moved sideways by
	/// <paramref name="offsetX"/> and down from the game's top by <paramref name="padTop"/>. Cheap to call every tick.
	/// </summary>
	public void PlaceIn(double gameX, double gameY, double gameWidth, RouteBarAnchor anchor, int offsetX, int padTop)
	{
		_game = (gameX, gameY, gameWidth);
		_anchor = anchor;
		_offsetX = offsetX;
		_padTop = padTop;
		Recentre();
	}

	/// <summary>Puts the bar's centre at <paramref name="centreX"/> and its top at <paramref name="top"/> (pixels).</summary>
	public void PlaceAt(double centreX, double top) => PlaceIn(centreX, top, 0.0, RouteBarAnchor.Centre, 0, 0);

	private void FinishDrag()
	{
		if (!_dragging)
		{
			return;
		}
		_dragging = false;
		if (_game is { } game && WidthPixels > 0.0)
		{
			_offsetX = RouteBarPlacement.OffsetFor(_anchor, Position.X, game.X, game.Width, WidthPixels);
			_padTop = Math.Max(0, (int)Math.Round(Position.Y - game.Y));
			Dragged?.Invoke(_offsetX, _padTop);
		}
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

	/// <summary>
	/// Shows the next point: its turn card (null turn: a grey card, still waiting for a direction) and,
	/// when <paramref name="showNotes"/>, its notes to the left (name, distance, the note from close by, the point after).
	/// Either can be switched off (<paramref name="showTurn"/>, <paramref name="showNotes"/>).
	/// </summary>
	public void Show(RouteNext next, TurnReading? turn, double? km, string fix, bool showNotes, bool showTurn = true, IReadOnlyList<(RouteTarget Target, double? Km)>? obstacles = null)
	{
		RouteTarget target = next.Target;
		bool noteNow = showNotes && next.Approaching && target.Note.Length > 0;
		bool turnLeft = turn != null && turn.AngleDeg < 0.0;
		obstacles ??= Array.Empty<(RouteTarget, double?)>();
		string key = (turn?.Call.ToString() ?? "none") + "|" + ((turn?.Call == TurnCall.TurnAround && turnLeft) ? "L" : "") + "|" + target.Point.Id + "|" + target.Colour + "|" + showNotes + "|" + noteNow + "|" + (next.Then?.Point.Id ?? "") + "|" + string.Join(",", obstacles.Select(((RouteTarget Target, double? Km) o) => o.Target.Point.Id + o.Target.Icon + o.Target.Colour + o.Target.Note.Length));
		if (key != _shownKey)
		{
			_shownKey = key;
			(byte r, byte g, byte b) = RouteColours.Rgb(target.Colour);
			IBrush accent = new ImmutableSolidColorBrush(Color.FromRgb(r, g, b));
			_accent = accent;
			_bar.BorderBrush = accent;
			_place.BorderBrush = accent;
			_notes.BorderBrush = accent;
			_fix.Foreground = accent;
			_plate.Content = PacePlate.Create(turn?.Call, turn?.AngleDeg ?? 0.0, 64.0);
			_notes.IsVisible = showNotes;
			if (showNotes)
			{
				_head.Children.Clear();
				_head.Children.Add(new TextBlock { Text = "NEXT", Foreground = accent, FontSize = 11.0, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center });
				Control icon = RouteIconControl.Create(RouteIcons.Find(target.Icon), accent, IconEdge, 20.0);
				icon.VerticalAlignment = VerticalAlignment.Center;
				_head.Children.Add(icon);
				_head.Children.Add(new TextBlock { Text = target.Point.Name, Foreground = LabelBrush, FontSize = 14.0, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center });
				_head.Children.Add(_fix);
				_note.Text = noteNow ? target.Note : "";
				_note.IsVisible = noteNow;
				_then.Text = (next.Then != null) ? ("then " + next.Then.Point.Name) : "";
				_then.IsVisible = next.Then != null;
				BuildObstacles(obstacles);
			}
		}
		// Distances change every tick; only their text is updated.
		foreach ((TextBlock text, RouteTarget o) in _obstacleDistances)
		{
			double? okm = obstacles.FirstOrDefault(((RouteTarget Target, double? Km) x) => x.Target == o).Km;
			text.Text = (okm is double ok) ? RouteFormat.ShortDistance(ok) : "";
		}
		_fix.Text = fix;
		_distance.Text = (km is double d) ? RouteFormat.ShortDistance(d) : "";
		_turnPart.IsVisible = showTurn;
		_notes.BorderThickness = new Thickness(0.0, 0.0, showTurn ? 2.0 : 0.0, 0.0);
		UpdateDivider();
	}

	private void BuildObstacles(IReadOnlyList<(RouteTarget Target, double? Km)> obstacles)
	{
		_obstacles.Children.Clear();
		_obstacleDistances.Clear();
		_obstacles.IsVisible = obstacles.Count > 0;
		for (int i = 0; i < obstacles.Count && i < MaxObstacleRows; i++)
		{
			RouteTarget o = obstacles[i].Target;
			(byte r, byte g, byte b) = RouteColours.Rgb(o.Colour);
			IBrush colour = new ImmutableSolidColorBrush(Color.FromRgb(r, g, b));
			StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, HorizontalAlignment = HorizontalAlignment.Center };
			Control icon = RouteIconControl.Create(RouteIcons.Find(o.Icon), colour, IconEdge, 16.0);
			icon.VerticalAlignment = VerticalAlignment.Center;
			row.Children.Add(icon);
			row.Children.Add(new TextBlock { Text = o.Point.Name, Foreground = colour, FontSize = 12.0, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center });
			TextBlock distance = new TextBlock { Foreground = LabelBrush, FontSize = 11.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), VerticalAlignment = VerticalAlignment.Center, Opacity = 0.8 };
			row.Children.Add(distance);
			_obstacleDistances.Add((distance, o));
			if (o.Note.Length > 0)
			{
				row.Children.Add(new TextBlock { Text = o.Note, Foreground = Brushes.White, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, MaxWidth = 380.0, TextTrimming = TextTrimming.CharacterEllipsis });
			}
			_obstacles.Children.Add(row);
		}
		if (obstacles.Count > MaxObstacleRows)
		{
			_obstacles.Children.Add(new TextBlock { Text = "+" + (obstacles.Count - MaxObstacleRows) + " more obstacles", Foreground = LabelBrush, FontSize = 11.0, Opacity = 0.7, HorizontalAlignment = HorizontalAlignment.Center });
		}
	}

	/// <summary>No route point to show: only the place section stays (if it is shown).</summary>
	public void HideRoute()
	{
		_shownKey = "";
		_notes.IsVisible = false;
		_turnPart.IsVisible = false;
		_accent = DefaultAccent;
		_bar.BorderBrush = DefaultAccent;
		_place.BorderBrush = DefaultAccent;
		UpdateDivider();
	}

	/// <summary>Shows the racer's place in the field on the left of the bar, or hides it (null).</summary>
	public void ShowPlace(PlaceView? place)
	{
		_place.IsVisible = place != null;
		if (place != null)
		{
			_big.Text = place.Big;
			_of.Text = place.Of;
			_of.IsVisible = place.Of.Length > 0;
			_gap.Text = place.Gap;
			_gap.IsVisible = place.Gap.Length > 0;
			_gap.Foreground = place.Tone switch { 1 => Behind, 2 => Ahead, _ => TextBrush };
			_detail.Text = place.Detail;
		}
		UpdateDivider();
	}

	private void UpdateDivider()
	{
		_place.BorderBrush = _accent;
		_place.BorderThickness = new Thickness(0.0, 0.0, (_notes.IsVisible || _turnPart.IsVisible) ? 2.0 : 0.0, 0.0);
	}

	protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
	{
		base.OnPropertyChanged(change);
		if (change.Property == ClientSizeProperty)
		{
			Recentre();
		}
	}

	private void Recentre()
	{
		if (_dragging || _game is not { } game || WidthPixels <= 0.0)
		{
			return;
		}
		PixelPoint at = new PixelPoint((int)Math.Round(RouteBarPlacement.BarLeft(_anchor, _offsetX, game.X, game.Width, WidthPixels)), (int)Math.Round(game.Y + _padTop));
		if (at != Position)
		{
			_placing = true;
			try
			{
				Position = at;
			}
			finally
			{
				_placing = false;
			}
		}
	}
}
