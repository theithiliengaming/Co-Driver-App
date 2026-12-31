using System.Collections.Generic;
using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>Panels / HUD ▸ Touch Deck: where it goes, its shape, its size, and what it holds (v2.1).</summary>
public static class TouchDeckPanel
{
	public static Control Build(Control from)
	{
		var root = new StackPanel { Spacing = 8 };
		root.Children.Add(new TextBlock { Text = "Touch Deck", Classes = { "section" } });
		root.Children.Add(new TextBlock
		{
			Text = "Big buttons for a touch screen beside the game - a Xeneon Edge, a touch monitor or a tablet: app tabs that open pages in Uplink, the tools of the builder you have open (Routes, Maps, 3D Terrain, Flight Course), quick commands, and telemetry panels if you like. It never takes focus, so the game keeps the keyboard. Its buttons act in Uplink only.",
			TextWrapping = TextWrapping.Wrap,
			FontSize = 12,
			Opacity = 0.8
		});
		TouchDeckSettings s = TouchDeckSettings.Current;
		void Set(Func<TouchDeckSettings, TouchDeckSettings> f) => TouchDeckSettings.Set(f(TouchDeckSettings.Current));

		var shown = new CheckBox { Content = "Show the Touch Deck", IsChecked = s.Shown };
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { Shown = shown.IsChecked == true });

		var screen = new ComboBox { MinWidth = 260 };
		screen.Items.Add(new ComboBoxItem { Content = "Automatic: the last screen that isn't the main one", Tag = -1 });
		var screens = TopLevel.GetTopLevel(from)?.Screens?.All;
		if (screens != null)
			for (int i = 0; i < screens.Count; i++)
				screen.Items.Add(new ComboBoxItem { Content = $"Screen {i + 1}: {screens[i].Bounds.Width} × {screens[i].Bounds.Height}" + (screens[i].IsPrimary ? " (main)" : ""), Tag = i });
		screen.SelectedItem = screen.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (int)i.Tag! == s.Screen) ?? screen.Items[0];
		screen.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (screen.SelectedItem is ComboBoxItem { Tag: int n }) Set(x => x with { Screen = n }); };
		screen.DropDownOpened += (object? _, EventArgs _) =>
		{
			// Screens plugged in since: list them again.
			var now = TopLevel.GetTopLevel(from)?.Screens?.All;
			if (now == null || now.Count == screen.Items.Count - 1) return;
			while (screen.Items.Count > 1) screen.Items.RemoveAt(1);
			for (int i = 0; i < now.Count; i++) screen.Items.Add(new ComboBoxItem { Content = $"Screen {i + 1}: {now[i].Bounds.Width} × {now[i].Bounds.Height}" + (now[i].IsPrimary ? " (main)" : ""), Tag = i });
		};

		string[] shapes = { "full", "bar", "column" };
		var shape = new ComboBox { Items = { "The whole screen", "One bar (a row)", "One column" }, SelectedIndex = Math.Max(0, Array.IndexOf(shapes, s.Shape)), MinWidth = 170 };
		string[] edges = { "top", "bottom", "left", "right" };
		var edge = new ComboBox { Items = { "Top", "Bottom", "Left", "Right" }, SelectedIndex = Math.Max(0, Array.IndexOf(edges, s.Edge)), MinWidth = 110, IsEnabled = s.Shape != "full" };
		ToolTip.SetTip(edge, "For a bar or a column: the edge of the screen it sits on. Panels go beside it, toward the middle.");
		shape.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			string want = shapes[Math.Clamp(shape.SelectedIndex, 0, 2)];
			edge.IsEnabled = want != "full";
			string e = want == "column" ? (TouchDeckSettings.Current.Edge is "left" or "right" ? TouchDeckSettings.Current.Edge : "left") : want == "bar" ? (TouchDeckSettings.Current.Edge is "top" or "bottom" ? TouchDeckSettings.Current.Edge : "bottom") : TouchDeckSettings.Current.Edge;
			edge.SelectedIndex = Array.IndexOf(edges, e);
			Set(x => x with { Shape = want, Edge = e });
		};
		edge.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (edge.SelectedIndex >= 0) Set(x => x with { Edge = edges[edge.SelectedIndex] }); };

		var size = new Slider { Minimum = 0.6, Maximum = 2.5, Value = s.Scale, Width = 180, TickFrequency = 0.1, IsSnapToTickEnabled = true };
		var sizeText = new TextBlock { Text = $"{s.Scale * 100:0}%", VerticalAlignment = VerticalAlignment.Center };
		size.PropertyChanged += (_, e) => { if (e.Property == RangeBase.ValueProperty) sizeText.Text = $"{size.Value * 100:0}%"; };
		size.PointerCaptureLost += (object? _, Avalonia.Input.PointerCaptureLostEventArgs _) => Set(x => x with { Scale = size.Value });
		var labels = new CheckBox { Content = "Names under the icons", IsChecked = s.Labels };
		labels.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { Labels = labels.IsChecked == true });

		root.Children.Add(shown);
		root.Children.Add(Row("Screen", screen));
		root.Children.Add(Row("Shape", shape, edge));
		root.Children.Add(Row("Button size", size, sizeText, labels));

		// Telemetry panels in the deck (on a tablet: the commands in one row, the panels above or below).
		var panels = new WrapPanel();
		foreach (TelemetryPanelInfo info in TelemetryPanelsSettings.All.Where(p => PluginRuntime.Panel(p.Id) == null))
		{
			string id = info.Id;
			var c = new CheckBox { Content = info.Name, IsChecked = s.Panels.Contains(id), Margin = new Thickness(0, 0, 14, 0) };
			ToolTip.SetTip(c, info.What);
			c.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x.WithPanel(id, c.IsChecked == true));
			panels.Children.Add(c);
		}
		root.Children.Add(new TextBlock { Text = "Telemetry panels in the deck", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 6, 0, 0) });
		root.Children.Add(panels);

		// v2.1.3: race pages on the deck.
		var race = new WrapPanel();
		CheckBox Toggle(string label, string tip, Func<TouchDeckSettings, List<string>> of, Func<TouchDeckSettings, List<string>, TouchDeckSettings> with, string key)
		{
			var c = new CheckBox { Content = label, IsChecked = of(s).Contains(key), Margin = new Thickness(0, 0, 14, 0) };
			ToolTip.SetTip(c, tip);
			c.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x =>
			{
				var l = of(x).Where(v => v != key).ToList();
				if (c.IsChecked == true) l.Add(key);
				return with(x, l);
			});
			return c;
		}
		race.Children.Add(Toggle("Racer: Ready, Countdown, Timer, Finish", "Your event, I'm Ready and Take Back, the countdown and running time with checkpoints, and Finish when the event lets you end your own run.", x => x.Race, (x, l) => x with { Race = l }, "racer"));
		race.Children.Add(Toggle("Race Control (staff)", "For event staff: the event's state and drivers; Ping Racers, Start, Stop, Hold, Red Flag, Continue, End; DNF and penalties. Each takes a second tap to confirm.", x => x.Race, (x, l) => x with { Race = l }, "control"));
		race.Children.Add(Toggle("Turn Arrow", "On the racer page, when the event allows it.", x => x.RacePanels, (x, l) => x with { RacePanels = l }, "turn"));
		race.Children.Add(Toggle("Rally Cards", "On the racer page, when the event allows them. Tap Previous and Next to flip.", x => x.RacePanels, (x, l) => x with { RacePanels = l }, "rallycards"));
		root.Children.Add(new TextBlock { Text = "Race pages", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 6, 0, 0) });
		root.Children.Add(race);

		var quick = new WrapPanel();
		foreach (var (id, name) in TouchDeckWindow.QuickNames)
		{
			string qid = id;
			var c = new CheckBox { Content = name, IsChecked = !s.HiddenQuick.Contains(qid), Margin = new Thickness(0, 0, 14, 0) };
			c.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { HiddenQuick = c.IsChecked == true ? x.HiddenQuick.Where(h => h != qid).ToList() : x.HiddenQuick.Append(qid).Distinct().ToList() });
			quick.Children.Add(c);
		}
		root.Children.Add(new TextBlock { Text = "Quick commands", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 6, 0, 0) });
		root.Children.Add(quick);
		return root;
	}

	private static Control Row(string label, params Control[] items)
	{
		var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		row.Children.Add(new TextBlock { Text = label, Width = 90, VerticalAlignment = VerticalAlignment.Center });
		foreach (Control c in items) row.Children.Add(c);
		return row;
	}
}
