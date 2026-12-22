using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// The v2.0 small round buttons: ⓘ opens a short description, ⚙ opens that item's own settings (owner's mockups, Dec 2026).
/// </summary>
public static class IconButtons
{
	private static readonly IBrush Teal = UiTheme.Brush(0xFF3DC9D6u);
	private static readonly IBrush Muted = UiTheme.Brush(0xFFC7C4BAu);

	private static Border Round(Control glyph, string tip)
	{
		Border b = new Border
		{
			Width = 22, Height = 22, Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.Hand),
			VerticalAlignment = VerticalAlignment.Center, Child = glyph
		};
		ToolTip.SetTip(b, tip);
		b.PointerEntered += (object? _, PointerEventArgs _) => b.Opacity = 0.75;
		b.PointerExited += (object? _, PointerEventArgs _) => b.Opacity = 1.0;
		return b;
	}

	/// <summary>ⓘ: a click shows <paramref name="title"/> and <paramref name="text"/> in a small window beside it.</summary>
	public static Control Info(string title, string text)
	{
		Grid glyph = new Grid { Width = 20, Height = 20 };
		glyph.Children.Add(new Ellipse { Width = 18, Height = 18, Stroke = Teal, StrokeThickness = 1.6, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
		glyph.Children.Add(new TextBlock { Text = "i", FontSize = 12.0, FontWeight = FontWeight.Bold, Foreground = Teal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 0, 2) });
		Border b = Round(glyph, "About " + title);
		Flyout flyout = new Flyout
		{
			Placement = PlacementMode.BottomEdgeAlignedRight,
			Content = new Border
			{
				MaxWidth = 320, Padding = new Thickness(4),
				Child = new StackPanel
				{
					Spacing = 6,
					Children =
					{
						new TextBlock { Text = title, FontWeight = FontWeight.Bold, FontSize = 13.0 },
						new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = UiTheme.Brush(0xFFE6E4DEu) }
					}
				}
			}
		};
		FlyoutBase.SetAttachedFlyout(b, flyout);
		b.PointerPressed += (object? _, PointerPressedEventArgs e) => { e.Handled = true; FlyoutBase.ShowAttachedFlyout(b); };
		return b;
	}

	/// <summary>⚙: opens the item's own settings.</summary>
	public static Control Gear(string tip, Action open)
	{
		Control cog = RailIcons.Make("settings", Teal, 19);
		Border b = Round(cog, tip);
		b.PointerPressed += (object? _, PointerPressedEventArgs e) => { if (!e.GetCurrentPoint(b).Properties.IsLeftButtonPressed) return; e.Handled = true; open(); };
		return b;
	}

	/// <summary>A muted text link (e.g. the GitHub repository) that opens in the browser.</summary>
	public static Control Link(string text, string url, double size = 11.5)
	{
		TextBlock t = new TextBlock { Text = text, FontSize = size, Foreground = Muted, Cursor = new Cursor(StandardCursorType.Hand), TextDecorations = null };
		t.PointerEntered += (object? _, PointerEventArgs _) => t.TextDecorations = TextDecorations.Underline;
		t.PointerExited += (object? _, PointerEventArgs _) => t.TextDecorations = null;
		t.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			e.Handled = true;
			try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true }); }
			catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
		};
		ToolTip.SetTip(t, url);
		return t;
	}
}

/// <summary>The v2.0 display font: Anton (SIL Open Font License, Assets/Fonts) for the app name, page titles and plugin names.</summary>
public static class UiFonts
{
	public static readonly FontFamily Display = new FontFamily("avares://Uplink.Panel/Assets/Fonts#Anton");
}
