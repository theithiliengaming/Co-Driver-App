using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1.3 placement controls (owner, 31 Dec 2026: "a clean slider for changing distances, a clickable diagram for
/// placement origins, and drop-down menus rather than all these different buttons"). Used wherever a panel, bar or
/// deck is placed.
/// </summary>
public static class PlaceControls
{
	private static readonly Color Teal = Color.FromRgb(0, 200, 200), Orange = Color.FromRgb(253, 144, 76);

	/// <summary>
	/// A small screen: click where the bar goes - an edge (left, right, top, bottom) and where along it (start, middle,
	/// end). The chosen spot is drawn as the bar would sit.
	/// </summary>
	public static Control Origin(Func<(string Edge, string Align)> current, Action<string, string> pick, double width = 176)
	{
		double h = width * 9 / 16;
		var canvas = new Canvas { Width = width, Height = h };
		var screen = new Border { Width = width, Height = h, BorderBrush = new SolidColorBrush(Color.FromArgb(120, 255, 255, 255)), BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(4), Background = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255)) };
		canvas.Children.Add(screen);
		var spots = new List<(Border Box, string Edge, string Align)>();
		void Paint()
		{
			var (e0, a0) = current();
			foreach (var (box, e, a) in spots)
			{
				bool on = e == e0 && a == a0;
				box.Background = new SolidColorBrush(on ? Orange : Color.FromArgb(70, Teal.R, Teal.G, Teal.B));
				box.BorderBrush = new SolidColorBrush(on ? Orange : Teal);
			}
		}
		const double t = 9, pad = 4;
		foreach (string edge in new[] { "left", "right", "top", "bottom" })
		{
			bool upright = edge is "left" or "right";
			double len = (upright ? h : width) * 0.26;
			foreach (string align in new[] { "start", "center", "end" })
			{
				double along = align switch { "start" => pad + 10, "center" => ((upright ? h : width) - len) / 2, _ => (upright ? h : width) - len - pad - 10 };
				var box = new Border
				{
					Width = upright ? t : len, Height = upright ? len : t, CornerRadius = new CornerRadius(2), BorderThickness = new Thickness(1),
					Cursor = new Cursor(StandardCursorType.Hand)
				};
				Canvas.SetLeft(box, edge switch { "left" => pad, "right" => width - pad - t, _ => along });
				Canvas.SetTop(box, edge switch { "top" => pad, "bottom" => h - pad - t, _ => along });
				string e = edge, a = align;
				ToolTip.SetTip(box, $"{(upright ? "Upright" : "Across")}, {e}, {(a == "center" ? "middle" : a)}");
				box.PointerPressed += (_, ev) => { ev.Handled = true; pick(e, a); Paint(); };
				spots.Add((box, edge, align));
				canvas.Children.Add(box);
			}
		}
		Paint();
		canvas.AttachedToVisualTree += (_, _) => Paint();
		return canvas;
	}

	/// <summary>
	/// A labeled slider with its value beside it. While it moves, <paramref name="preview"/> applies the value at once;
	/// <paramref name="save"/> runs once it rests (a short pause), so dragging doesn't write the settings file each step.
	/// </summary>
	public static Control Slider(string label, double min, double max, double step, double value, Func<double, string> show, Action<double> preview, Action<double> save, string? tip = null, double width = 200)
	{
		var text = new TextBlock { Text = show(value), Width = 58, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Right, FontSize = 12 };
		var slider = new Slider { Minimum = min, Maximum = max, Value = value, SmallChange = step, LargeChange = step * 5, TickFrequency = step, IsSnapToTickEnabled = true, Width = width, VerticalAlignment = VerticalAlignment.Center };
		var rest = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) };
		rest.Tick += (_, _) => { rest.Stop(); save(slider.Value); };
		slider.PropertyChanged += (_, e) =>
		{
			if (e.Property != RangeBase.ValueProperty) return;
			text.Text = show(slider.Value);
			preview(slider.Value);
			rest.Stop();
			rest.Start();
		};
		var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { new TextBlock { Text = label, Width = 82, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 }, slider, text } };
		if (tip != null) ToolTip.SetTip(row, tip);
		return row;
	}

	/// <summary>A drop-down of (value, name) choices.</summary>
	public static ComboBox Choice(IEnumerable<(string Value, string Name)> items, string current, Action<string> pick, double minWidth = 170)
	{
		var box = new ComboBox { MinWidth = minWidth, FontSize = 12 };
		foreach (var (v, n) in items)
		{
			var item = new ComboBoxItem { Content = n, Tag = v };
			box.Items.Add(item);
			if (v == current) box.SelectedItem = item;
		}
		box.SelectionChanged += (_, _) => { if (box.SelectedItem is ComboBoxItem { Tag: string v } && v != current) { current = v; pick(v); } };
		return box;
	}
}
