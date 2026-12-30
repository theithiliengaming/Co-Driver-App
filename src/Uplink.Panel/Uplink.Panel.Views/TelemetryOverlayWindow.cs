using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Uplink.Navigation;
using Uplink.Panel.Interop;

namespace Uplink.Panel.Views;

/// <summary>
/// A telemetry panel on the game (Panels / HUD, or the Telemetry tab ▸ Dashboard ▸ On the game): the same panel as in
/// the app, over the game, placed by an anchor and pads like the Party status panel, dragged when the HUD isn't
/// click-through.
/// </summary>
public sealed class TelemetryOverlayWindow : Window
{
	private readonly LayoutTransformControl _scaler;
	private bool _clickThrough = true;
	private bool _dragging;
	private double _scale = 1;
	private (ScreenAnchor Anchor, int PadX, int PadY, double X, double Y, double W, double H)? _place;

	public TelemetryModuleView Module { get; }

	/// <summary>The look it was made with: look, theme and level (a change makes the window again).</summary>
	public string Look { get; }

	/// <summary>Dragged to a new place: the new padding (pixels) from the anchor.</summary>
	public event Action<int, int>? Dragged;

	public TelemetryOverlayWindow(TelemetryPanelInfo info)
	{
		Title = "Uplink · Telemetry · " + info.Name;
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		// v2.0.8 Glass look: Windows blurs the game behind the panel (acrylic), where it can; else plain see-through.
		Look = TelemetryPanelsSettings.Current.StyleKey(info.Id, onGame: true);
		TransparencyLevelHint = TelemetryPanelsSettings.Current.Look is "glass" or "instruments" ? new[] { WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Transparent } : new[] { WindowTransparencyLevel.Transparent };
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		SizeToContent = SizeToContent.WidthAndHeight;
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		Module = new TelemetryModuleView(info, onGame: true);
		_scaler = new LayoutTransformControl { Child = Module };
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
		if (w < 2) (w, h) = (TelemetryModuleView.PanelWidth * _scale * Scaling, 160 * _scale * Scaling);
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
}
