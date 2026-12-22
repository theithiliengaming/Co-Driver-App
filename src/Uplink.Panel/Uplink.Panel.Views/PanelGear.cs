using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// The gear on a panel over the game: shown when you Alt+Tab out of the game and point at that panel, it opens that panel's own settings -
/// the same controls as in Panels / HUD, so a change in either place shows in both.
/// </summary>
public static class PanelSettingsUi
{
	/// <summary>Set by the main window: the settings for one panel (null: open the main window there instead).</summary>
	public static Func<string, Control?>? Builder { get; set; }

	/// <summary>Set by the main window: bring it up on the page for a panel's settings.</summary>
	public static Action<string>? OpenMain { get; set; }

	private static readonly Dictionary<string, Window> Open = new();

	/// <summary>Set by the main window: why panel settings are locked now (ready for an event), or null.</summary>
	public static Func<string?>? LockedBy { get; set; }

	public static void Show(string id, string name)
	{
		if (LockedBy?.Invoke() != null) return;
		if (Open.TryGetValue(id, out Window? had))
		{
			had.Activate();
			return;
		}
		if (Builder?.Invoke(id) is not { } body)
		{
			OpenMain?.Invoke(id);
			return;
		}
		Window w = new Window
		{
			Title = "Co-Driver · " + name + " settings",
			Width = 600,
			Height = 640,
			Topmost = true,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Background = UiTheme.Brush(0xFF0D1B1Eu),
			Content = new ScrollViewer { Content = new Border { Padding = new Thickness(6, 12), Child = body }, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }
		};
		Open[id] = w;
		w.Closed += (object? _, EventArgs _) => Open.Remove(id);
		w.Show();
	}
}

/// <summary>A small gear button floating on a panel's top-right corner.</summary>
public sealed class PanelGearWindow : Window
{
	public string PanelId { get; }

	public PanelGearWindow(string id, string name)
	{
		PanelId = id;
		Title = "Co-Driver " + name + " settings";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		Width = 26;
		Height = 26;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Border b = new Border
		{
			Width = 26, Height = 26, CornerRadius = new CornerRadius(6),
			Background = new SolidColorBrush(Color.FromArgb(225, 10, 22, 24)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(3, 180, 201)), BorderThickness = new Thickness(1.5),
			Cursor = new Cursor(StandardCursorType.Hand),
			Child = new TextBlock { Text = "⚙", Foreground = Brushes.White, FontSize = 15.5, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center }
		};
		ToolTip.SetTip(b, name + " settings");
		b.PointerPressed += (object? _, PointerPressedEventArgs e) => { e.Handled = true; PanelSettingsUi.Show(id, name); };
		Content = b;
	}
}
