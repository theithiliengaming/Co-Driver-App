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

		root.Children.Add(Row(Label("Where"), screen));

		// v2.1.3 (owner): a diagram to click where the bar goes, sliders for distances, and a switch.
		var origin = PlaceControls.Origin(() => (SideBarSettings.Current.Edge, SideBarSettings.Current.Align),
			(e, a) => Set(x => x with { Edge = e, Align = a, Offset = 0 }));
		ToolTip.SetTip(origin, "Click where the bar goes: an edge, and the start, middle or end of it. At the start, a panel that changes height never moves the ones above it.");
		void Live(Func<SideBarSettings, SideBarSettings> f) => SideBarSettings.Preview(f(SideBarSettings.Current));
		void Keep() => SideBarSettings.Set(SideBarSettings.Current);
		var sliders = new StackPanel
		{
			Spacing = 6, VerticalAlignment = VerticalAlignment.Center,
			Children =
			{
				PlaceControls.Slider("Length", 20, 100, 5, s.LengthPct, v => $"{v:0}%", v => Live(x => x with { LengthPct = (int)v }), _ => Keep(), "How much of the edge the bar may take. Panels shrink to fit it - the bar never grows past it."),
				PlaceControls.Slider("Size", 50, 250, 5, Math.Round(s.Scale * 100), v => $"{v:0}%", v => Live(x => x with { Scale = v / 100.0 }), _ => Keep()),
				PlaceControls.Slider("Gap", 0, 40, 1, s.Gap, v => $"{v:0} px", v => Live(x => x with { Gap = (int)v }), _ => Keep(), "Space between panels. 0 joins them into one frame."),
				PlaceControls.Slider("From Edge", 0, 400, 2, s.Margin, v => $"{v:0} px", v => Live(x => x with { Margin = (int)v }), _ => Keep()),
				PlaceControls.Slider("Nudge", -800, 800, 5, s.Offset, v => $"{v:0} px", v => Live(x => x with { Offset = (int)v }), _ => Keep(), "Moves the group along its edge: + down (upright) or right (across).")
			}
		};
		var place = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 24, Children = { origin, sliders } };
		root.Children.Add(place);

		var match = new ToggleSwitch { Content = "One shared column: panels take the same width (across: the same height)", IsChecked = s.Match };
		ToolTip.SetTip(match, "The panels nest into one block. A Small panel keeps its smaller graphics; only its frame fills out. With Gap 0 they share one frame.");
		match.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { Match = match.IsChecked == true });
		root.Children.Add(match);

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
		int dragFrom = -1, dragTo = -1;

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
					if (at < l.Count && Math.Abs(l[at].Size - v) > 0.001) { l[at] = l[at] with { Size = v }; Save(l); }
				};
				var remove = new Button { Content = "✕", Padding = new Thickness(8, 2) };
				ToolTip.SetTip(remove, "Take it out of the bar");
				remove.Click += (_, _) => { var l = SideBarSettings.Current.ListFor(vehicleList).ToList(); l.RemoveAt(at); Save(l); Paint(); };
				// v2.1.3 (owner): drag the grip to reorder, as on the screen.
				var grip = new TextBlock { Text = "⠿", FontSize = 16, Opacity = 0.7, VerticalAlignment = VerticalAlignment.Center, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.SizeNorthSouth), Padding = new Thickness(4, 0) };
				ToolTip.SetTip(grip, "Drag to reorder");
				var title = new TextBlock { Text = $"{at + 1}. {name}", VerticalAlignment = VerticalAlignment.Center, MinWidth = 150, TextTrimming = TextTrimming.CharacterEllipsis };
				var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Background = Brushes.Transparent, Children = { grip, title, size, remove } };
				grip.PointerPressed += (_, e) => { dragFrom = at; e.Pointer.Capture(grip); e.Handled = true; row.Opacity = 0.6; };
				grip.PointerMoved += (_, e) =>
				{
					if (dragFrom != at) return;
					double y = e.GetPosition(rows).Y;
					int target = 0;
					for (int r = 0; r < rows.Children.Count; r++)
						if (r != at && y > rows.Children[r].Bounds.Y + rows.Children[r].Bounds.Height / 2) target++;
					dragTo = Math.Clamp(target, 0, list.Count - 1);
				};
				grip.PointerReleased += (_, e) =>
				{
					if (dragFrom != at) return;
					e.Pointer.Capture(null);
					int to = dragTo;
					dragFrom = dragTo = -1;
					row.Opacity = 1;
					if (to < 0 || to == at) return;
					var l = SideBarSettings.Current.ListFor(vehicleList).ToList();
					if (at >= l.Count) return;
					SideBarItem moved = l[at];
					l.RemoveAt(at);
					l.Insert(Math.Min(to, l.Count), moved);
					Save(l);
					Paint();
				};
				rows.Children.Add(row);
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
