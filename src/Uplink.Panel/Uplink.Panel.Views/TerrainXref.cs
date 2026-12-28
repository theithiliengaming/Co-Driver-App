using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Navigation.Terrain;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.0.5: a 3D file shown like a CAD xref, in Maps ▸ 3D (Terrain) and Flight Course: surfaces and meshes, lines and
/// points on or off with a color each; the file's layers on or off with a color each (or its own layer colors); and
/// how see-through it is. Every change is saved with the library item.
/// </summary>
public static class TerrainXref
{
	private static readonly (string Name, string Hex)[] Swatches =
	{
		("Usual", ""), ("Green", "#68965c"), ("Tan", "#ceb688"), ("Brown", "#886446"), ("Grey", "#969ca2"), ("White", "#ececE6"),
		("Cyan", "#7fe3ff"), ("Red", "#ff4d4d"), ("Blue", "#4d8bff"), ("Amber", "#ffc43d"), ("Magenta", "#e85ad6"), ("Black", "#1a1a1a")
	};

	private static readonly (string Name, double Value)[] Opacities = { ("Solid", 1), ("80 %", 0.8), ("60 %", 0.6), ("40 %", 0.4), ("20 %", 0.2) };

	private static readonly IBrush Muted = new SolidColorBrush(Color.FromRgb(150, 160, 170));

	/// <summary>The controls for one library item. <paramref name="set"/> saves a changed copy.</summary>
	public static Control For(TerrainLibraryItem item, Action<TerrainLibraryItem> set)
	{
		ShapeModel? m = TerrainLibrary.Model(item);
		StackPanel box = new StackPanel { Spacing = 4, Margin = new Thickness(0, 4, 0, 0) };

		// Kinds.
		box.Children.Add(Heading("Kinds"));
		foreach (var (kind, name) in LibraryKinds.All)
		{
			int count = m == null ? 0 : kind == LibraryKinds.Faces ? m.Faces.Count : kind == LibraryKinds.Lines ? m.Lines.Count : m.Points.Count;
			if (count == 0) continue;
			CheckBox on = new CheckBox { Content = $"{name} ({count:N0})", IsChecked = item.ShowsKind(kind), FontSize = 12 };
			on.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
			{
				var hidden = item.HiddenKinds.Where(k => k != kind).ToList();
				if (on.IsChecked != true) hidden.Add(kind);
				set(item with { HiddenKinds = hidden });
			};
			Control pick = Swatch(item.KindColours.GetValueOrDefault(kind, ""), hex =>
			{
				var colours = new Dictionary<string, string>(item.KindColours);
				if (hex.Length == 0) colours.Remove(kind); else colours[kind] = hex;
				set(item with { KindColours = colours });
			});
			box.Children.Add(Line(on, pick));
		}

		// Layers from the file.
		if (m is { HasLayers: true })
		{
			var used = new HashSet<int>(m.FaceLayer.Concat(m.LineLayer).Concat(m.PointLayer));
			box.Children.Add(Heading($"Layers ({used.Count(i => i >= 0)})"));
			CheckBox fileColours = new CheckBox { Content = "Use the file's layer colors", IsChecked = item.FileColours, FontSize = 12 };
			fileColours.IsCheckedChanged += (object? _, RoutedEventArgs _) => set(item with { FileColours = fileColours.IsChecked == true });
			if (m.LayerColours.Any(c => c != null)) box.Children.Add(fileColours);
			StackPanel layers = new StackPanel { Spacing = 2 };
			for (int i = 0; i < m.Layers.Count; i++)
			{
				if (!used.Contains(i)) continue;
				string layer = m.Layers[i];
				CheckBox on = new CheckBox { IsChecked = !item.HiddenLayers.Contains(layer), FontSize = 12 };
				var label = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5 };
				if (m.LayerColours[i] is string own && Color.TryParse(own, out Color c))
					label.Children.Add(new Border { Width = 10, Height = 10, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(c), VerticalAlignment = VerticalAlignment.Center });
				label.Children.Add(new TextBlock { Text = layer, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 170 });
				on.Content = label;
				ToolTip.SetTip(on, layer);
				on.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
				{
					var hidden = item.HiddenLayers.Where(l => l != layer).ToList();
					if (on.IsChecked != true) hidden.Add(layer);
					set(item with { HiddenLayers = hidden });
				};
				Control pick = Swatch(item.LayerColours.GetValueOrDefault(layer, ""), hex =>
				{
					var colours = new Dictionary<string, string>(item.LayerColours);
					if (hex.Length == 0) colours.Remove(layer); else colours[layer] = hex;
					set(item with { LayerColours = colours });
				});
				layers.Children.Add(Line(on, pick));
			}
			box.Children.Add(new ScrollViewer { Content = layers, MaxHeight = 220, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled });
			Button all = Tiny("All On", () => set(item with { HiddenLayers = new List<string>() }));
			Button none = Tiny("All Off", () => set(item with { HiddenLayers = m.Layers.ToList() }));
			box.Children.Add(new WrapPanel { Children = { all, none } });
		}
		else if (m != null) box.Children.Add(new TextBlock { Text = "No layers in this file.", FontSize = 11, Foreground = Muted });

		// See-through.
		ComboBox opacity = new ComboBox { MinWidth = 90, FontSize = 12 };
		foreach (var (n, _) in Opacities) opacity.Items.Add(n);
		int at = Array.FindIndex(Opacities, o => Math.Abs(o.Value - item.Opacity) < 0.05);
		opacity.SelectedIndex = at < 0 ? 0 : at;
		opacity.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (opacity.SelectedIndex >= 0 && Math.Abs(Opacities[opacity.SelectedIndex].Value - item.Opacity) > 0.01) set(item with { Opacity = Opacities[opacity.SelectedIndex].Value });
		};
		box.Children.Add(Line(new TextBlock { Text = "Transparency", FontSize = 12, VerticalAlignment = VerticalAlignment.Center }, opacity));
		return box;
	}

	private static Control Heading(string text) => new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Muted, Margin = new Thickness(0, 4, 0, 0) };

	private static Control Line(Control left, Control right)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		g.Children.Add(left);
		Grid.SetColumn(right, 1);
		g.Children.Add(right);
		return g;
	}

	private static Button Tiny(string text, Action click)
	{
		Button b = new Button { Content = text, FontSize = 11, Padding = new Thickness(6, 2), Margin = new Thickness(0, 2, 6, 0) };
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	/// <summary>A small color pick: "Usual" and a few colors, each with a swatch.</summary>
	internal static Control Swatch(string now, Action<string> set)
	{
		ComboBox pick = new ComboBox { MinWidth = 96, FontSize = 11, Padding = new Thickness(4, 1) };
		foreach (var (name, hex) in Swatches)
		{
			var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5 };
			if (hex.Length > 0 && Color.TryParse(hex, out Color c))
				row.Children.Add(new Border { Width = 12, Height = 12, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(c), VerticalAlignment = VerticalAlignment.Center });
			row.Children.Add(new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center });
			pick.Items.Add(new ComboBoxItem { Content = row, Tag = hex });
		}
		int at = Array.FindIndex(Swatches, s => string.Equals(s.Hex, now, StringComparison.OrdinalIgnoreCase));
		if (at < 0 && now.Length > 0 && Color.TryParse(now, out Color own))
		{
			pick.Items.Add(new ComboBoxItem { Tag = now, Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, Children =
			{
				new Border { Width = 12, Height = 12, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(own) },
				new TextBlock { Text = now }
			} } });
			at = pick.Items.Count - 1;
		}
		pick.SelectedIndex = at < 0 ? 0 : at;
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((pick.SelectedItem as ComboBoxItem)?.Tag is string hex && !string.Equals(hex, now, StringComparison.OrdinalIgnoreCase)) set(hex);
		};
		return pick;
	}
}
