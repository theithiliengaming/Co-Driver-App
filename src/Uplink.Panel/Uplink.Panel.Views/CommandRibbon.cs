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
/// tools, in labelled groups. Switches light up teal while on. The strip scrolls sideways on narrow windows. Used by Maps ▸
/// 3D (Terrain), Routes ▸ Flight Course and the Route Map.
/// v2.1 (owner, 27 Dec 2026: "that will be the main way that toolbars work"): every command is a small icon only (16 px in a
/// 28 px button), so the ribbon stays short; hovering shows the tool's name in bold and a one-line description.
/// </summary>
public class CommandRibbon : Border
{
	private static readonly IBrush Muted = UiTheme.Brush(0xFFB4AFA1u);
	private static readonly IBrush Rule = UiTheme.Brush(0xFF1B525Cu);
	private static readonly IBrush OnBack = UiTheme.Brush(0x553DC9D6u);
	// v2.1 (owner, 27 Dec 2026): groups wrap onto more rows as the window narrows - a group never splits - so there's
	// little or no sideways scrolling.
	private readonly WrapPanel _groups = new WrapPanel { Orientation = Orientation.Horizontal };

	/// <summary>The groups as added (each in its own edged box), for toolbars that collapse.</summary>
	protected Avalonia.Controls.Controls GroupBoxes => _groups.Children;

	public CommandRibbon()
	{
		Background = UiTheme.Brush(0xFF0A1618u);
		CornerRadius = new CornerRadius(RouteBarLook.Radius);
		BorderBrush = Rule;
		BorderThickness = new Thickness(0, 0, 0, 1);
		Padding = new Thickness(4, 3, 4, 1);
		Margin = new Thickness(0, 0, 0, 8);
		Child = _groups;
	}

	/// <summary>A labelled group of commands; a thin line separates it from the one before.</summary>
	public CommandRibbon Group(string title, params Control[] items)
	{
		bool first = _groups.Children.Count == 0;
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
		// Each group carries its own thin left edge (so no divider is left alone at the start of a wrapped row).
		_groups.Children.Add(new Border
		{
			Child = g,
			BorderBrush = Rule,
			BorderThickness = new Thickness(first ? 0 : 1, 0, 0, 0),
			Padding = new Thickness(first ? 0 : 4, 0, 2, 0),
			Margin = new Thickness(0, 0, 2, 3)
		});
		return this;
	}

	/// <summary>Icon size (px) and the button's square size: small, so the ribbon stays one short row.</summary>
	public const double IconSize = 16, ButtonSize = 28;

	/// <summary>A command's face: its icon only (the name is in its tooltip).</summary>
	public static Control Face(string glyph, string label) => new TextBlock
	{
		Text = glyph,
		FontSize = IconSize,
		HorizontalAlignment = HorizontalAlignment.Center,
		VerticalAlignment = VerticalAlignment.Center,
		TextAlignment = TextAlignment.Center
	};

	/// <summary>The tooltip of every command: its name in bold, then what it does.</summary>
	public static Control TipFace(string label, string? tip)
	{
		var panel = new StackPanel { Spacing = 2, MaxWidth = 300 };
		panel.Children.Add(new TextBlock { Text = label, FontWeight = FontWeight.Bold, FontSize = 12.5 });
		if (!string.IsNullOrWhiteSpace(tip) && tip.Trim() != label) panel.Children.Add(new TextBlock { Text = tip.Trim(), FontSize = 11.5, TextWrapping = TextWrapping.Wrap });
		return panel;
	}

	private static void Look(ContentControl b, string label)
	{
		b.MinWidth = ButtonSize;
		b.Width = ButtonSize;
		b.Height = ButtonSize;
		b.Padding = new Thickness(0);
		b.Background = Brushes.Transparent;
		b.BorderThickness = new Thickness(0);
		b.VerticalAlignment = VerticalAlignment.Top;
		b.HorizontalContentAlignment = HorizontalAlignment.Center;
		b.VerticalContentAlignment = VerticalAlignment.Center;
		ToolTip.SetShowDelay(b, 350);
		Avalonia.Automation.AutomationProperties.SetName(b, label); // screen readers still hear the name
	}

	/// <summary>A command: its icon, with its name and description on hover.</summary>
	public static Button Cmd(string glyph, string label, string tip, Action click)
	{
		Button b = new Button { Content = Face(glyph, label) };
		Look(b, label);
		ToolTip.SetTip(b, TipFace(label, tip));
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	/// <summary>Turns an existing button (one the panel already wires up) into a ribbon command, keeping what it does.</summary>
	public static T Adopt<T>(T b, string glyph, string label) where T : ContentControl
	{
		b.Content = Face(glyph, label);
		b.Classes.Remove("accent");
		// Keep what the panel's own tooltip said, under the name.
		if (ToolTip.GetTip(b) is not Control) ToolTip.SetTip(b, TipFace(label, ToolTip.GetTip(b) as string));
		Look(b, label);
		if (b is ToggleButton t)
		{
			void Paint() => t.Background = t.IsChecked == true ? OnBack : Brushes.Transparent;
			t.IsCheckedChanged += (object? _, RoutedEventArgs _) => Paint();
			Paint();
		}
		return b;
	}

	/// <summary>A switch: its icon, teal while on, with its name and description on hover.</summary>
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
