using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// A command ribbon (v1.5, like Rhino's or AutoCAD's): one strip along the top of a panel holding all of that panel's own
/// tools, in labelled groups. Each command is an icon over a short name; switches light up teal while on. The strip scrolls
/// sideways on narrow windows. Used by Maps ▸ 3D (Terrain), Routes ▸ Flight Course and the Route Map.
/// </summary>
public sealed class CommandRibbon : Border
{
	private static readonly IBrush Muted = UiTheme.Brush(0xFFB4AFA1u);
	private static readonly IBrush Rule = UiTheme.Brush(0xFF1B525Cu);
	private static readonly IBrush OnBack = UiTheme.Brush(0x553DC9D6u);
	private readonly StackPanel _groups = new StackPanel { Orientation = Orientation.Horizontal };

	public CommandRibbon()
	{
		Background = UiTheme.Brush(0xFF0A1618u);
		CornerRadius = new CornerRadius(RouteBarLook.Radius);
		BorderBrush = Rule;
		BorderThickness = new Thickness(0, 0, 0, 1);
		Padding = new Thickness(4, 4, 4, 2);
		Margin = new Thickness(0, 0, 0, 8);
		Child = new ScrollViewer { Content = _groups, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled };
	}

	/// <summary>A labelled group of commands; a thin line separates it from the one before.</summary>
	public CommandRibbon Group(string title, params Control[] items)
	{
		if (_groups.Children.Count > 0) _groups.Children.Add(new Border { Width = 1, Background = Rule, Margin = new Thickness(4, 2, 4, 2) });
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, VerticalAlignment = VerticalAlignment.Top };
		foreach (Control c in items)
		{
			if (c.Parent is Avalonia.Controls.Panel p) p.Children.Remove(c);
			row.Children.Add(c);
		}
		Grid g = new Grid { RowDefinitions = new RowDefinitions("*,Auto"), Margin = new Thickness(2, 0, 2, 0) };
		g.Children.Add(row);
		TextBlock caption = new TextBlock { Text = title, FontSize = 9.5, Foreground = Muted, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 0) };
		Grid.SetRow(caption, 1);
		g.Children.Add(caption);
		_groups.Children.Add(g);
		return this;
	}

	public static Control Face(string glyph, string label) => new StackPanel
	{
		Spacing = 2,
		Children =
		{
			new TextBlock { Text = glyph, FontSize = 17, HorizontalAlignment = HorizontalAlignment.Center, Height = 22, TextAlignment = TextAlignment.Center },
			new TextBlock { Text = label, FontSize = 11.0, HorizontalAlignment = HorizontalAlignment.Center, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, MaxWidth = 78 }
		}
	};

	private static void Look(ContentControl b)
	{
		b.MinWidth = 54;
		b.Padding = new Thickness(6, 4);
		b.Background = Brushes.Transparent;
		b.BorderThickness = new Thickness(0);
		b.VerticalAlignment = VerticalAlignment.Top;
		b.HorizontalContentAlignment = HorizontalAlignment.Center;
	}

	/// <summary>A command: icon over its name.</summary>
	public static Button Cmd(string glyph, string label, string tip, Action click)
	{
		Button b = new Button { Content = Face(glyph, label) };
		Look(b);
		ToolTip.SetTip(b, tip);
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	/// <summary>Turns an existing button (one the panel already wires up) into a ribbon command, keeping what it does.</summary>
	public static T Adopt<T>(T b, string glyph, string label) where T : ContentControl
	{
		b.Content = Face(glyph, label);
		b.Classes.Remove("accent");
		Look(b);
		if (b is ToggleButton t)
		{
			void Paint() => t.Background = t.IsChecked == true ? OnBack : Brushes.Transparent;
			t.IsCheckedChanged += (object? _, RoutedEventArgs _) => Paint();
			Paint();
		}
		return b;
	}

	/// <summary>A switch: icon over its name, teal while on.</summary>
	public static ToggleButton Toggle(string glyph, string label, string tip, bool on, Action<bool> changed)
	{
		ToggleButton t = new ToggleButton { IsChecked = on };
		ToolTip.SetTip(t, tip);
		t.IsCheckedChanged += (object? _, RoutedEventArgs _) => changed(t.IsChecked == true);
		return Adopt(t, glyph, label);
	}

	/// <summary>A small labelled box (a list or a number) for a group, its name above it.</summary>
	public static Control Field(string label, Control box, double width = 130)
	{
		if (box.Parent is Avalonia.Controls.Panel p) p.Children.Remove(box);
		box.Width = width;
		box.HorizontalAlignment = HorizontalAlignment.Left;
		if (box is ComboBox cb) cb.FontSize = 12;
		return new StackPanel { Spacing = 2, Margin = new Thickness(4, 2, 4, 0), VerticalAlignment = VerticalAlignment.Top, Children = { new TextBlock { Text = label, FontSize = 11.0, Foreground = Muted }, box } };
	}
}
