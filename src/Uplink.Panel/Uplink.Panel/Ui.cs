using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Uplink.Panel;

/// <summary>
/// The app's sizes in one place (v1.5 UI pass, from <c>uplink-ui-reference.md</c>): spacing steps, text sizes, corner radii,
/// the two button sizes and the fixed frame sizes. Use these instead of typed numbers.
/// </summary>
public static class Ui
{
	// ───── spacing steps (margins, paddings, gaps)
	public const double S2 = 2.0;
	public const double S4 = 4.0;
	public const double S6 = 6.0;
	public const double S8 = 8.0;
	public const double S12 = 12.0;
	public const double S16 = 16.0;
	public const double S24 = 24.0;

	// ───── insets per context
	public const double PageInset = 12.0;
	public const double CardInset = 12.0;
	public const double TabStripInset = 12.0;
	public const double SheetInset = 16.0;

	// ───── text
	public const double TextDisplay = 31.0;
	public const double TextGroup = 17.0;
	public const double TextTab = 15.5;
	public const double TextBody = 13.0;
	public const double TextControl = 12.0;
	public const double TextNote = 12.0;
	public const double TextSmall = 11.0;
	public const double TextRail = 9.5;

	// ───── corners: 6 for everything clicked or read in, 4 for small parts inside a card; only the switch is round
	public const double Radius = 6.0;
	public const double RadiusInner = 4.0;

	// ───── the owner's button standard (24 / 52): dropdowns and text boxes are the small height too
	public const double Small = 24.0;
	public const double Gap = 4.0;
	/// <summary>Two small buttons stacked with the gap between: 24 + 4 + 24.</summary>
	public const double Large = Small + Gap + Small;
	/// <summary>Padding that makes 12 px text sit in a 24 px control (with the 1 px border).</summary>
	public static readonly Thickness SmallPadding = new Thickness(10.0, 2.0);
	public static readonly Thickness LargePadding = new Thickness(16.0, 4.0);

	// ───── fixed sizes
	public const double Rail = 78.0;
	public const double TitleBar = 56.0;
	public const double StatusLine = 30.0;
	public const double PanelCard = 186.0;
	public const double PluginCard = 204.0;
	public const double DropdownNarrow = 160.0;
	public const double DropdownMid = 240.0;
	public const double DropdownWide = 320.0;
	public const double Slider = 260.0;

	/// <summary>A large (52 px) button: a main action, as tall as two small buttons stacked.</summary>
	public static T Big<T>(T control) where T : ContentControl
	{
		control.Height = Large;
		control.MinHeight = Large;
		control.Padding = LargePadding;
		control.FontSize = TextBody;
		control.VerticalContentAlignment = VerticalAlignment.Center;
		control.CornerRadius = new CornerRadius(Radius);
		return control;
	}

	/// <summary>A small (24 px) control, for one that set its own size before.</summary>
	public static T Little<T>(T control) where T : ContentControl
	{
		control.Height = Small;
		control.MinHeight = Small;
		control.Padding = SmallPadding;
		control.FontSize = TextControl;
		control.VerticalContentAlignment = VerticalAlignment.Center;
		control.CornerRadius = new CornerRadius(Radius);
		return control;
	}

	/// <summary>The page column width (v1.5.4): what one column of panels gets on a wide window.</summary>
	public const double ColumnWidth = 660.0;

	/// <summary>
	/// Panels in one or two left-aligned columns (v1.5.4). Under <paramref name="top"/>, which spans both, come the left and right
	/// stacks side by side on a wide window (two columns of at most <see cref="ColumnWidth"/>), or one under the other, left-aligned,
	/// when it is narrow. Nothing is centered on a full-screen window.
	/// </summary>
	public static Control Columns(IEnumerable<Control> top, IEnumerable<Control> left, IEnumerable<Control> right, double wideAt = 1100.0)
	{
		StackPanel head = new StackPanel { Spacing = S12 };
		foreach (Control c in top) head.Children.Add(c);
		StackPanel one = new StackPanel { Spacing = S12, VerticalAlignment = VerticalAlignment.Top };
		foreach (Control c in left) one.Children.Add(c);
		StackPanel two = new StackPanel { Spacing = S12, VerticalAlignment = VerticalAlignment.Top };
		foreach (Control c in right) two.Children.Add(c);
		Grid grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,Auto"), RowDefinitions = new RowDefinitions("Auto,Auto,Auto"), HorizontalAlignment = HorizontalAlignment.Left };
		Grid.SetColumnSpan(head, 3);
		grid.Children.Add(head);
		grid.Children.Add(one);
		grid.Children.Add(two);
		Border host = new Border { HorizontalAlignment = HorizontalAlignment.Stretch, Child = grid };
		bool hasHead = head.Children.Count > 0, hasTwo = two.Children.Count > 0;
		head.IsVisible = hasHead;
		void Lay(double width)
		{
			if (width <= 0.0) return;
			bool wide = hasTwo && width >= wideAt;
			double col = wide ? Math.Min(ColumnWidth, (width - S16) / 2.0) : Math.Min(760.0, width);
			one.Width = col;
			two.Width = col;
			head.Width = wide ? col * 2.0 + S16 : col;
			grid.ColumnDefinitions[1].Width = new GridLength(wide ? S16 : 0.0);
			Grid.SetRow(one, 1);
			Grid.SetColumn(two, wide ? 2 : 0);
			Grid.SetRow(two, wide ? 1 : 2);
			one.Margin = new Thickness(0.0, hasHead ? S12 : 0.0, 0.0, 0.0);
			two.Margin = new Thickness(0.0, wide ? (hasHead ? S12 : 0.0) : S12, 0.0, 0.0);
		}
		host.SizeChanged += (object? _, SizeChangedEventArgs e) => Lay(e.NewSize.Width);
		Lay(1280.0);
		return host;
	}
}
