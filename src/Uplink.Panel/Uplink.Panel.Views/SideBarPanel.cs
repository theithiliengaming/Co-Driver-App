using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>Panels / HUD ▸ Side Bar (v2.1.2): where it stands, how big, and what it holds in a vehicle and on foot.</summary>
public static class SideBarPanel
{
	private static readonly (string Name, double Size)[] Sizes = { ("Large", 1.25), ("Normal", 1.0), ("Small", 0.75), ("Tiny", 0.55) };

	/// <summary>The card, rebuilt when the bar is changed on the screen, so its controls and lists follow.</summary>
	public static Control Build(Control from)
	{
		var host = new ContentControl { Content = BuildCard(from) };
		string seen = Json(SideBarSettings.Current);
		void OnChanged() => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
		{
			string now = Json(SideBarSettings.Current);
			if (now == seen || !SideBarSettings.Editing && host.IsKeyboardFocusWithin) { seen = now; return; }
			seen = now;
			host.Content = BuildCard(from);
		});
		host.AttachedToVisualTree += (_, _) => SideBarSettings.Changed += OnChanged;
		host.DetachedFromVisualTree += (_, _) => SideBarSettings.Changed -= OnChanged;
		return host;
	}

	private static string Json(SideBarSettings s) => System.Text.Json.JsonSerializer.Serialize(s);

	private static Control BuildCard(Control from)
	{
		var root = new StackPanel { Spacing = 8 };
		root.Children.Add(new TextBlock { Text = "Side Bar", Classes = { "section" } });
		root.Children.Add(new TextBlock
		{
			Text = "Telemetry panels in one bar that stays put - upright on the left or right, or across the top or bottom - on the game or on a tablet or second screen. At a vehicle's controls it shows your In a Vehicle list, on foot your On Foot list. The panels look the same as anywhere else: the bar only sizes them, and makes them all a little smaller if they wouldn't fit its length.",
			TextWrapping = TextWrapping.Wrap,
			FontSize = 12,
			Opacity = 0.8
		});
		SideBarSettings s = SideBarSettings.Current;
		void Set(Func<SideBarSettings, SideBarSettings> f) => SideBarSettings.Set(f(SideBarSettings.Current));

		var shown = new CheckBox { Content = "Show the Side Bar", IsChecked = s.Shown };
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { Shown = shown.IsChecked == true });
		var edit = new Button { Content = "Edit on Screen…", Padding = new Thickness(12, 4) };
		ToolTip.SetTip(edit, "Edit the bar where it is, at full size: drag panels to reorder them and the bar to any edge. The lists here follow.");
		edit.Click += (_, _) => SideBarSettings.SetEditing(true, SideBarSettings.EditingVehicle);
		root.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Children = { shown, edit } });

		var screen = new ComboBox { MinWidth = 260 };
		void FillScreens()
		{
			screen.Items.Clear();
			screen.Items.Add(new ComboBoxItem { Content = "On the game", Tag = -2 });
			screen.Items.Add(new ComboBoxItem { Content = "Automatic: the last screen that isn't the main one", Tag = -1 });
			var all = TopLevel.GetTopLevel(from)?.Screens?.All;
			if (all != null)
				for (int i = 0; i < all.Count; i++)
					screen.Items.Add(new ComboBoxItem { Content = $"Screen {i + 1}: {all[i].Bounds.Width} × {all[i].Bounds.Height}" + (all[i].IsPrimary ? " (main)" : ""), Tag = i });
			screen.SelectedItem = screen.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (int)i.Tag! == SideBarSettings.Current.Screen) ?? screen.Items[0];
		}
		FillScreens();
		screen.AttachedToVisualTree += (_, _) => FillScreens();
		screen.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (screen.SelectedItem is ComboBoxItem { Tag: int n } && n != SideBarSettings.Current.Screen) Set(x => x with { Screen = n }); };
		ToolTip.SetTip(screen, "On the game: over the game's window, inside the screen area you set. On another screen: taps work there and it never takes focus from the game.");

		string[] edges = { "left", "right", "top", "bottom" };
		var edge = new ComboBox { Items = { "Upright, left", "Upright, right", "Across the top", "Across the bottom" }, SelectedIndex = Math.Max(0, Array.IndexOf(edges, s.Edge)), MinWidth = 160 };
		edge.SelectionChanged += (object? _, SelectionChangedEventArgs _) => Set(x => x with { Edge = edges[Math.Clamp(edge.SelectedIndex, 0, 3)] });
		root.Children.Add(Row(Label("Where"), screen, Label("Edge"), edge));

		var length = new NumericUpDown { Minimum = 20, Maximum = 100, Increment = 5, Value = s.LengthPct, FormatString = "0'%'", MinWidth = 110 };
		length.ValueChanged += (_, _) => Set(x => x with { LengthPct = (int)(length.Value ?? 100) });
		ToolTip.SetTip(length, "How much of the edge the bar may take, from the middle. Panels shrink to fit it - the bar never grows past it.");
		var scale = new NumericUpDown { Minimum = 50, Maximum = 250, Increment = 10, Value = (decimal)Math.Round(s.Scale * 100), FormatString = "0'%'", MinWidth = 110 };
		scale.ValueChanged += (_, _) => Set(x => x with { Scale = (double)(scale.Value ?? 100) / 100.0 });
		var gap = new NumericUpDown { Minimum = 0, Maximum = 60, Increment = 2, Value = s.Gap, MinWidth = 100 };
		gap.ValueChanged += (_, _) => Set(x => x with { Gap = (int)(gap.Value ?? 8) });
		ToolTip.SetTip(gap, "Space between panels. 0 joins them into one frame.");
		var margin = new NumericUpDown { Minimum = 0, Maximum = 400, Increment = 4, Value = s.Margin, MinWidth = 100 };
		margin.ValueChanged += (_, _) => Set(x => x with { Margin = (int)(margin.Value ?? 16) });
		root.Children.Add(Row(Label("Length"), length, Label("Size"), scale, Label("Gap"), gap, Label("From Edge"), margin));

		var match = new CheckBox { Content = "One shared column: panels take the same width (across: the same height)", IsChecked = s.Match };
		ToolTip.SetTip(match, "The panels nest into one block. A Small panel keeps its smaller graphics; only its frame fills out. With Gap 0 they share one frame.");
		match.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { Match = match.IsChecked == true });
		root.Children.Add(match);
		string[] aligns = { "start", "center", "end" };
		var align = new ComboBox { Items = { "Start (top or left)", "Middle", "End (bottom or right)" }, SelectedIndex = Math.Max(0, Array.IndexOf(aligns, s.Align)), MinWidth = 170 };
		align.SelectionChanged += (object? _, SelectionChangedEventArgs _) => Set(x => x with { Align = aligns[Math.Clamp(align.SelectedIndex, 0, 2)] });
		ToolTip.SetTip(align, "Where the group sits along the bar's length. At Start, a panel that changes height never moves the ones above it.");
		var offset = new NumericUpDown { Minimum = -2000, Maximum = 2000, Increment = 10, Value = s.Offset, MinWidth = 110 };
		offset.ValueChanged += (_, _) => Set(x => x with { Offset = (int)(offset.Value ?? 0) });
		ToolTip.SetTip(offset, "Nudges the group along its edge, in pixels: + moves it down (upright) or right (across).");
		root.Children.Add(Row(Label("Group"), align, Label("Nudge"), offset));

		// The two lists side by side when there's room, one under the other when not.
		var lists = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control list in new[] { ListEditor(true), ListEditor(false) })
		{
			list.Margin = new Thickness(0, 4, 32, 8);
			lists.Children.Add(list);
		}
		root.Children.Add(lists);
		root.Children.Add(new TextBlock
		{
			Text = "The bar uses the panels of the telemetry look you chose (Telemetry ▸ Dashboard). Panels in the bar can also stay on as their own panels.",
			TextWrapping = TextWrapping.Wrap,
			FontSize = 11,
			Opacity = 0.65
		});
		return root;
	}

	private static Control ListEditor(bool vehicleList)
	{
		var box = new StackPanel { Spacing = 6 };
		var rows = new StackPanel { Spacing = 4 };
		box.Children.Add(new TextBlock { Text = vehicleList ? "In a Vehicle" : "On Foot", FontWeight = FontWeight.SemiBold });
		box.Children.Add(rows);
		var add = new ComboBox { PlaceholderText = "Add a panel…", MinWidth = 200 };
		box.Children.Add(add);

		void Save(List<SideBarItem> list) => SideBarSettings.Set(SideBarSettings.Current.WithList(vehicleList, list));

		void Paint()
		{
			rows.Children.Clear();
			List<SideBarItem> list = SideBarSettings.Current.ListFor(vehicleList).ToList();
			var offered = TelemetryPanelsSettings.All;
			for (int i = 0; i < list.Count; i++)
			{
				int at = i;
				SideBarItem item = list[i];
				string name = offered.FirstOrDefault(p => p.Id == item.Id)?.Name ?? TelemetryPanelsSettings.Find(item.Id)?.Name + " (other look)";
				var size = new ComboBox { MinWidth = 96 };
				foreach (var (n, v) in Sizes) size.Items.Add(new ComboBoxItem { Content = n, Tag = v });
				size.SelectedIndex = Array.FindIndex(Sizes, z => Math.Abs(z.Size - item.Size) < 0.06) is var k and >= 0 ? k : 1;
				size.SelectionChanged += (_, _) =>
				{
					if (size.SelectedItem is not ComboBoxItem { Tag: double v }) return;
					var l = SideBarSettings.Current.ListFor(vehicleList).ToList();
					if (at < l.Count) { l[at] = l[at] with { Size = v }; Save(l); }
				};
				var up = new Button { Content = "▲", IsEnabled = at > 0, Padding = new Thickness(8, 2) };
				up.Click += (_, _) => { var l = SideBarSettings.Current.ListFor(vehicleList).ToList(); (l[at - 1], l[at]) = (l[at], l[at - 1]); Save(l); Paint(); };
				var down = new Button { Content = "▼", IsEnabled = at < list.Count - 1, Padding = new Thickness(8, 2) };
				down.Click += (_, _) => { var l = SideBarSettings.Current.ListFor(vehicleList).ToList(); (l[at + 1], l[at]) = (l[at], l[at + 1]); Save(l); Paint(); };
				var remove = new Button { Content = "✕", Padding = new Thickness(8, 2) };
				ToolTip.SetTip(remove, "Take it out of the bar");
				remove.Click += (_, _) => { var l = SideBarSettings.Current.ListFor(vehicleList).ToList(); l.RemoveAt(at); Save(l); Paint(); };
				var title = new TextBlock { Text = $"{at + 1}. {name}", VerticalAlignment = VerticalAlignment.Center, MinWidth = 150, TextTrimming = TextTrimming.CharacterEllipsis };
				rows.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { title, size, up, down, remove } });
			}
			if (list.Count == 0) rows.Children.Add(new TextBlock { Text = "Nothing yet: add a panel below.", Opacity = 0.6, FontSize = 12 });
			add.Items.Clear();
			foreach (TelemetryPanelInfo p in offered.Where(p => list.All(i => i.Id != p.Id)))
				add.Items.Add(new ComboBoxItem { Content = p.Name, Tag = p.Id, [ToolTip.TipProperty] = p.What });
			add.IsEnabled = add.Items.Count > 0;
		}
		add.SelectionChanged += (_, _) =>
		{
			if (add.SelectedItem is not ComboBoxItem { Tag: string id }) return;
			var l = SideBarSettings.Current.ListFor(vehicleList).ToList();
			l.Add(new SideBarItem(id, 1.0));
			Save(l);
			Avalonia.Threading.Dispatcher.UIThread.Post(Paint);
		};
		Paint();
		return box;
	}

	private static TextBlock Label(string text) => new() { Text = text, VerticalAlignment = VerticalAlignment.Center };

	private static WrapPanel Row(params Control[] items)
	{
		var row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in items)
		{
			c.Margin = new Thickness(0, 0, 8, 6);
			row.Children.Add(c);
		}
		return row;
	}
}
