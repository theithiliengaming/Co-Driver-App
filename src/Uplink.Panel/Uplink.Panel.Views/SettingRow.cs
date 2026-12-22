using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Panel;

namespace Uplink.Panel.Views;

/// <summary>
/// One setting row: its switches, buttons or fields first, on the left, then an optional status mark, then the name with
/// its note under it (left-aligned with the name). The controls stay at the left edge however wide the window is.
/// </summary>
public static class SettingRow
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);

	public static Grid Make(Control words, Control? mark, params Control[] controls)
	{
		StackPanel left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, VerticalAlignment = VerticalAlignment.Top };
		foreach (Control c in controls)
		{
			if (c is CheckBox box) box.MinWidth = 0.0;
			c.VerticalAlignment = VerticalAlignment.Top;
			left.Children.Add(c);
		}
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions(mark != null ? "Auto,26,*" : "Auto,*"), Margin = new Thickness(0.0, 2.0) };
		g.Children.Add(left);
		int at = 1;
		if (mark != null)
		{
			mark.VerticalAlignment = VerticalAlignment.Top;
			mark.Margin = new Thickness(4.0, 6.0, 0.0, 0.0);
			Grid.SetColumn(mark, at++);
			g.Children.Add(mark);
		}
		else words.Margin = new Thickness(8.0, words.Margin.Top, 0.0, 0.0);
		Grid.SetColumn(words, at);
		g.Children.Add(words);
		return g;
	}

	/// <summary>A name in semi-bold with a muted note under it.</summary>
	public static StackPanel Words(string name, string? note)
	{
		StackPanel s = new StackPanel { Spacing = 2.0, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };
		s.Children.Add(new TextBlock { Text = name, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
		if (!string.IsNullOrEmpty(note)) s.Children.Add(new TextBlock { Text = note, FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
		return s;
	}
}
