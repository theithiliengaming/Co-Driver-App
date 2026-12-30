using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Panel.RallyCards;

namespace Uplink.Panel.Views;

/// <summary>
/// The Rally Cards race window: a small square over the game showing one card of the racer's deck at a time, with the
/// card number and the deck name. Read-only, and no live data at all. Flip with the Rally Cards keys or the mouse wheel;
/// drag the bar to move it; Ctrl + wheel resizes it. Position and size are remembered.
/// </summary>
public sealed class RallyCardsWindow : Window
{
	private readonly RallyCardCanvas _canvas = new RallyCardCanvas();
	private readonly RallyCardCanvas _next = new RallyCardCanvas();
	private readonly Border _nextBox;
	private readonly TextBlock _counter = new TextBlock { Foreground = Brushes.White, FontWeight = FontWeight.Bold, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center };
	private readonly TextBlock _name = new TextBlock { Foreground = new SolidColorBrush(Color.FromArgb(190, 207, 233, 245)), FontSize = 11.0, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(8.0, 0.0, 0.0, 0.0) };
	private RallyDeck? _deck;

	public RallyCardsWindow()
	{
		Title = "Uplink Rally Cards";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		// v2.1: the card stays as drawn; the frame round it takes the panels' look.
		Background = OverlayGlass.On ? Brushes.Transparent : new SolidColorBrush(Color.FromRgb(10, 22, 24));
		TransparencyLevelHint = OverlayGlass.Transparency;
		Border bar = new Border
		{
			Height = 26.0,
			Background = OverlayGlass.On ? Brushes.Transparent : new SolidColorBrush(Color.FromRgb(10, 22, 24)),
			Padding = new Thickness(8.0, 0.0),
			Cursor = new Cursor(StandardCursorType.SizeAll),
			Child = new DockPanel { Children = { _counter, _name } }
		};
		DockPanel.SetDock(_counter, Dock.Left);
		bar.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e);
		};
		DockPanel root = new DockPanel();
		DockPanel.SetDock(bar, Dock.Bottom);
		root.Children.Add(bar);
		// The next card, small, over a corner of this one.
		_nextBox = new Border
		{
			BorderBrush = OverlayGlass.Accent(new SolidColorBrush(Color.FromRgb(255, 138, 61))), BorderThickness = new Thickness(2.0), CornerRadius = new CornerRadius(4.0),
			Background = new SolidColorBrush(Color.FromRgb(10, 22, 24)), Margin = new Thickness(6.0), IsHitTestVisible = false,
			Child = new Grid { Children = { _next, new Border { Background = new SolidColorBrush(Color.FromArgb(220, 255, 138, 61)), CornerRadius = new CornerRadius(0, 0, 4, 0), Padding = new Thickness(4, 0), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Child = new TextBlock { Text = "NEXT", FontSize = 9, FontWeight = FontWeight.Bold, Foreground = Brushes.Black } } } }
		};
		root.Children.Add(new Border { Padding = new Thickness(4.0), Child = new Grid { Children = { _canvas, _nextBox } } });
		Content = new Border { BorderBrush = OverlayGlass.Edge(new SolidColorBrush(Color.FromRgb(3, 180, 201))), Background = OverlayGlass.On ? OverlayGlass.Back() : null, CornerRadius = OverlayGlass.On ? OverlayGlass.Corners() : default, BorderThickness = new Thickness(0.0, 3.0, 0.0, 0.0), Child = root };
		PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
				RallyCardsSettings.Set(RallyCardsSettings.Current with { WindowSize = RallyCardsSettings.Current.WindowSize + (e.Delta.Y > 0 ? 20 : -20) });
			else Flip(e.Delta.Y > 0 ? -1 : 1);
			e.Handled = true;
		};
		PositionChanged += (object? _, PixelPointEventArgs e) =>
		{
			if (IsVisible && (RallyCardsSettings.Current.WindowX != e.Point.X || RallyCardsSettings.Current.WindowY != e.Point.Y))
				RallyCardsSettings.Set(RallyCardsSettings.Current with { WindowX = e.Point.X, WindowY = e.Point.Y });
		};
		RallyCardsSettings.Changed += OnSettings;
		RallyDeckStore.Changed += OnDecks;
		Closed += (object? _, EventArgs _) => { RallyCardsSettings.Changed -= OnSettings; RallyDeckStore.Changed -= OnDecks; };
		RallyCardsSettings s = RallyCardsSettings.Current;
		if (s.WindowX is { } x && s.WindowY is { } y)
		{
			WindowStartupLocation = WindowStartupLocation.Manual;
			Position = new PixelPoint(x, y);
		}
		Refresh(reload: true);
	}

	private void OnSettings() => Refresh(reload: false);
	private void OnDecks() => Refresh(reload: true);

	/// <summary>Next (+1), previous (−1) or first (0) card.</summary>
	public void Flip(int by)
	{
		RallyCardsSettings s = RallyCardsSettings.Current;
		int count = _deck?.Cards.Count ?? 0;
		if (count == 0) return;
		int card = by == 0 ? 0 : Math.Clamp(s.Card + by, 0, count - 1);
		if (card != s.Card) RallyCardsSettings.Set(s with { Card = card });
	}

	private void Refresh(bool reload)
	{
		Avalonia.Threading.Dispatcher.UIThread.Post(() =>
		{
			RallyCardsSettings s = RallyCardsSettings.Current;
			if (reload || _deck?.Id != s.DeckId) _deck = RallyDeckStore.Find(s.DeckId);
			Width = s.WindowSize;
			Height = s.WindowSize + 26.0 + 7.0;
			// Moved from Configure Screen Overlay (or settings): go there.
			if (s.WindowX is { } x && s.WindowY is { } y && (Position.X != x || Position.Y != y)) Position = new PixelPoint(x, y);
			Opacity = s.Opacity;
			int count = _deck?.Cards.Count ?? 0;
			int at = Math.Clamp(s.Card, 0, Math.Max(0, count - 1));
			_canvas.Card = count > 0 ? _deck!.Cards[at] : null;
			_canvas.InvalidateVisual();
			bool next = s.NextPreview && at + 1 < count;
			_nextBox.IsVisible = next;
			if (next)
			{
				double size = Math.Clamp(s.NextPreviewSize, 0.2, 0.5) * (s.WindowSize - 8.0);
				_nextBox.Width = size;
				_nextBox.Height = size;
				_nextBox.HorizontalAlignment = s.NextPreviewCorner.EndsWith("right", StringComparison.Ordinal) ? HorizontalAlignment.Right : HorizontalAlignment.Left;
				_nextBox.VerticalAlignment = s.NextPreviewCorner.StartsWith("top", StringComparison.Ordinal) ? VerticalAlignment.Top : VerticalAlignment.Bottom;
				_next.Card = _deck!.Cards[at + 1];
				_next.InvalidateVisual();
			}
			_counter.Text = count > 0 ? $"{at + 1} / {count}" : "no cards";
			_name.Text = _deck?.Name ?? "No deck - make one under Routes ▸ Rally Cards";
		});
	}
}
