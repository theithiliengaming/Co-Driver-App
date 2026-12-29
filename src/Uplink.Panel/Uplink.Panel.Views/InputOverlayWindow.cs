using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Panel.Interop;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.0.6: the input overlay - what your ship is being told to do, over the game (Telemetry ▸ Inputs ▸ Input Overlay).
/// It never takes the mouse or keyboard from the game (click-through, never activated), except while you move it.
/// OBS can capture it (Window Capture or Game Capture), for showing your inputs on stream. Needs the game in Borderless.
/// </summary>
public sealed class InputOverlayWindow : Window
{
	private readonly InputBoxes _boxes = new();
	private bool _moving;

	public InputOverlayWindow()
	{
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		CanResize = false;
		Title = "Uplink Inputs";
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		SizeToContent = SizeToContent.WidthAndHeight;
		Content = _boxes;
		Opened += (object? _, EventArgs _) => { Place(); Win32ClickThrough.Apply(this, clickThrough: !_moving); };
		PointerPressed += (object? _, PointerPressedEventArgs e) => { if (_moving && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e); };
		PositionChanged += (object? _, PixelPointEventArgs e) =>
		{
			if (_moving) InputSettings.Set(InputSettings.Current with { OverlayX = e.Point.X, OverlayY = e.Point.Y });
		};
		Apply();
	}

	/// <summary>Size and background from the settings.</summary>
	public void Apply()
	{
		var s = InputSettings.Current;
		double k = s.OverlaySize switch { "small" => 0.75, "large" => 1.5, _ => 1.0 };
		Size n = InputBoxes.Natural(k);
		_boxes.Width = n.Width;
		_boxes.Height = n.Height;
		_boxes.Back = _moving ? Math.Max(0.6, s.OverlayBack) : s.OverlayBack;
		_boxes.InvalidateVisual();
	}

	/// <summary>Move mode: the overlay takes the mouse so you can drag it; off again, it's click-through.</summary>
	public bool Moving
	{
		get => _moving;
		set { _moving = value; Win32ClickThrough.Apply(this, clickThrough: !value); Apply(); }
	}

	public void Show(Uplink.Navigation.Inputs.InputState s)
	{
		_boxes.State = s;
		_boxes.InvalidateVisual();
	}

	private void Place()
	{
		var s = InputSettings.Current;
		if (s.OverlayX >= 0 && s.OverlayY >= 0) { Position = new PixelPoint(s.OverlayX, s.OverlayY); return; }
		// Bottom middle of the main screen to start.
		if (Screens.Primary is { } screen)
		{
			var area = screen.WorkingArea;
			Size n = InputBoxes.Natural(1);
			double scale = screen.Scaling <= 0 ? 1 : screen.Scaling;
			Position = new PixelPoint(area.X + (int)((area.Width - n.Width * scale) / 2), area.Y + area.Height - (int)(n.Height * scale) - 140);
		}
	}
}

/// <summary>v2.0.6: keeps the input overlay open or closed with the settings, and fed with the inputs.</summary>
public static class InputOverlay
{
	private static InputOverlayWindow? _window;
	private static ShellViewModel? _shell;
	public static InputOverlayWindow? Window => _window;

	public static void Attach(ShellViewModel shell)
	{
		if (_shell != null) return;
		_shell = shell;
		InputSettings.Changed += () => Dispatcher.UIThread.Post(Sync);
		shell.Inputs.Changed += () => _window?.Show(shell.Inputs.Now);
		Sync();
	}

	private static void Sync()
	{
		var s = InputSettings.Current;
		bool want = s.On && s.Overlay && OperatingSystem.IsWindows();
		if (want && _window == null) { _window = new InputOverlayWindow(); _window.Closed += (object? _, EventArgs _) => _window = null; _window.Show(); }
		else if (!want && _window != null) { _window.Close(); _window = null; }
		_window?.Apply();
	}
}
