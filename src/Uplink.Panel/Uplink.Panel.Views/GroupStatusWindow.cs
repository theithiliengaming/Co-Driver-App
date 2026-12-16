using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Navigation;
using Uplink.Panel.Interop;

namespace Uplink.Panel.Views;

/// <summary>One line of a status panel: a dot, a name, a note under it, and something on the right.</summary>
public sealed record StatusRow(string Name, string? Note, string? Right, string? Colour, bool Online, bool Strong = false);

/// <summary>
/// A small status panel on the game, in the route bar's look: Party status (who's online, roles, distance, party race
/// standings) or Team status (the team in a team event: who's driving, members, roles). Placed like the race panel
/// (an anchor and pads), sized from Panels / HUD or Configure Screen Overlay, dragged when the HUD isn't click-through.
/// </summary>
public sealed class GroupStatusWindow : Window
{
	public const double BaseWidth = 280;

	private static readonly IBrush Calm = new ImmutableSolidColorBrush(Color.FromRgb(230, 228, 222));
	private static readonly IBrush Dim = new ImmutableSolidColorBrush(Color.FromArgb(180, 207, 233, 245));
	private static readonly IBrush Teal = new ImmutableSolidColorBrush(Color.FromRgb(92, 225, 230));
	private static readonly IBrush Grey = new ImmutableSolidColorBrush(Color.FromRgb(110, 110, 104));
	private static readonly IBrush Green = new ImmutableSolidColorBrush(Color.FromRgb(95, 224, 160));

	private readonly TextBlock _title = new TextBlock { FontSize = 12, FontWeight = FontWeight.Bold, Foreground = Teal, TextTrimming = TextTrimming.CharacterEllipsis };
	private readonly TextBlock _sub = new TextBlock { FontSize = 11, Foreground = Dim, TextWrapping = TextWrapping.Wrap };
	private readonly StackPanel _rows = new StackPanel { Spacing = 3 };
	private readonly LayoutTransformControl _scaler;
	private bool _clickThrough = true;
	private bool _dragging;
	private double _scale = 1;
	private string _drawn = "";
	private (ScreenAnchor Anchor, int PadX, int PadY, double X, double Y, double W, double H)? _place;

	/// <summary>Dragged to a new place: the new padding (pixels) from the anchor.</summary>
	public event Action<int, int>? Dragged;

	public GroupStatusWindow(string title)
	{
		Title = "Co-Driver · " + title;
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		SizeToContent = SizeToContent.WidthAndHeight;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		Border frame = new Border
		{
			Width = BaseWidth,
			CornerRadius = new CornerRadius(6),
			ClipToBounds = true,
			Background = new ImmutableSolidColorBrush(Color.FromArgb(204, 5, 12, 13)),
			BorderBrush = Teal,
			BorderThickness = new Thickness(0, 3, 0, 0),
			Padding = new Thickness(12, 8, 12, 10),
			Child = new StackPanel { Spacing = 5, Children = { _title, _sub, _rows } }
		};
		_scaler = new LayoutTransformControl { Child = frame };
		Content = _scaler;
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
		Opened += (_, _) => Win32ClickThrough.Apply(this, _clickThrough);
	}

	private double Scaling => DesktopScaling > 0 ? DesktopScaling : 1;

	/// <summary>The panel's size in pixels now (for the layout editor).</summary>
	public (double W, double H) PixelSize => (Bounds.Width * Scaling, Bounds.Height * Scaling);

	public void SetClickThrough(bool on)
	{
		if (on == _clickThrough) return;
		_clickThrough = on;
		if (IsVisible) Win32ClickThrough.Apply(this, on);
	}

	public void SetScale(double scale)
	{
		if (Math.Abs(scale - _scale) < 0.001 && _scaler.LayoutTransform != null) return;
		_scale = scale;
		_scaler.LayoutTransform = new ScaleTransform(scale, scale);
	}

	public void PlaceIn(ScreenAnchor anchor, int padX, int padY, double gameX, double gameY, double gameWidth, double gameHeight)
	{
		_place = (anchor, padX, padY, gameX, gameY, gameWidth, gameHeight);
		if (_dragging) return;
		var (w, h) = PixelSize;
		if (w < 2) (w, h) = (BaseWidth * _scale * Scaling, 120 * _scale * Scaling);
		var (left, top) = ScreenPlacement.Place(anchor, padX, padY, gameX, gameY, gameWidth, gameHeight, w, h);
		var at = new PixelPoint((int)Math.Round(left), (int)Math.Round(top));
		if (Position != at) Position = at;
	}

	private void FinishDrag()
	{
		if (!_dragging) return;
		_dragging = false;
		if (_place is not { } p) return;
		var (w, h) = PixelSize;
		var (padX, padY) = ScreenPlacement.PadFor(p.Anchor, Position.X, Position.Y, p.X, p.Y, p.W, p.H, w, h);
		Dragged?.Invoke(Math.Max(0, padX), Math.Max(0, padY));
	}

	/// <summary>Shows a title, a line under it, and the rows (redrawn only when something changed).</summary>
	public void Show(string title, string? sub, IReadOnlyList<StatusRow> rows)
	{
		string shape = title + "|" + sub + "|" + string.Join(";", rows.Select(r => r.ToString()));
		if (shape == _drawn) return;
		_drawn = shape;
		_title.Text = title.ToUpperInvariant();
		_sub.Text = sub ?? "";
		_sub.IsVisible = !string.IsNullOrEmpty(sub);
		_rows.Children.Clear();
		foreach (StatusRow r in rows)
		{
			Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("14,*,Auto") };
			g.Children.Add(new Ellipse { Width = 8, Height = 8, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 5, 0, 0), Fill = r.Online ? Green : Grey });
			StackPanel who = new StackPanel { Spacing = 0 };
			who.Children.Add(new TextBlock { Text = r.Name, FontSize = 13, FontWeight = r.Strong ? FontWeight.Bold : FontWeight.SemiBold, Foreground = Brush(r.Colour) ?? Calm, TextTrimming = TextTrimming.CharacterEllipsis });
			if (!string.IsNullOrEmpty(r.Note)) who.Children.Add(new TextBlock { Text = r.Note, FontSize = 10.5, Foreground = Dim, TextTrimming = TextTrimming.CharacterEllipsis });
			Grid.SetColumn(who, 1);
			g.Children.Add(who);
			if (!string.IsNullOrEmpty(r.Right))
			{
				TextBlock right = new TextBlock { Text = r.Right, FontSize = 12, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), Foreground = Calm, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(8, 1, 0, 0) };
				Grid.SetColumn(right, 2);
				g.Children.Add(right);
			}
			_rows.Children.Add(g);
		}
	}

	private static IBrush? Brush(string? hex)
	{
		if (hex is not { Length: 7 } || hex[0] != '#') return null;
		(byte r, byte g, byte b) = RouteColours.Rgb(hex);
		return new ImmutableSolidColorBrush(Color.FromRgb(r, g, b));
	}
}
