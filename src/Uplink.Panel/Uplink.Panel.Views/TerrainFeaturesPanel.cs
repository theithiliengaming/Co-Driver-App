using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace Uplink.Panel.Views;

/// <summary>
/// Maps ▸ 3D (Terrain) ▸ Features (v1.5.4): group marks into a ridge, valley, draw, spur, cliff, saddle, peak, outpost or
/// other, in order. The feature being edited can collect new marks as you make them (the button or the hotkey), so a
/// ridge is walked mark by mark. Line features guide the 3D mesh.
/// </summary>
internal sealed class TerrainFeaturesPanel : UserControl
{
	private static readonly IBrush Muted = new SolidColorBrush(Color.FromRgb(144, 140, 128));
	private readonly Func<string?> _body;
	private readonly Action _redraw;
	private readonly StackPanel _list = new StackPanel { Spacing = 4 };
	private readonly ComboBox _kind = new ComboBox { Width = 110, ItemsSource = TerrainFeatureKinds.All.Select(TerrainFeatureKinds.Label).ToList(), SelectedIndex = 0 };
	private readonly TextBox _name = new TextBox { Watermark = "name (optional)", Width = 170, MaxLength = 40 };
	private readonly TextBlock _status = new TextBlock { FontSize = 11, TextWrapping = TextWrapping.Wrap, Foreground = Muted };

	public TerrainFeaturesPanel(Func<string?> body, Action redraw)
	{
		_body = body;
		_redraw = redraw;
		Button make = new Button { Content = "＋ New Feature" };
		make.Classes.Add("accent");
		ToolTip.SetTip(make, "Make a feature on this moon or planet and start collecting: every mark you make next joins it in order");
		make.Click += (object? _, RoutedEventArgs _) => Make();
		Content = new StackPanel
		{
			Spacing = 6,
			Children =
			{
				new WrapPanel { Children = { Gap(make), Gap(_kind), Gap(_name) } },
				_status,
				_list
			}
		};
		TerrainFeatures.Changed += () => Dispatcher.UIThread.Post(Fill);
		TerrainMarks.Changed += () => Dispatcher.UIThread.Post(Fill);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => Fill();
	}

	private static Control Gap(Control c) { c.Margin = new Thickness(0, 0, 6, 4); return c; }

	private void Make()
	{
		if (_body() is not string body) { _status.Text = "Pick a moon or planet first (be on one, or show its ground)."; return; }
		string kind = TerrainFeatureKinds.All[Math.Max(0, _kind.SelectedIndex)];
		TerrainFeature made = TerrainFeatures.Create(body, kind, _name.Text ?? "");
		_name.Text = "";
		TerrainFeatures.SetActive(made.Id, collecting: true);
		_status.Text = $"{made.Label(true, true)} made and collecting: mark along it (Mark My Location or its hotkey) and each mark joins it in order. You can also add marks you made before with + beside them.";
		_redraw();
	}

	private void Fill()
	{
		_list.Children.Clear();
		if (_body() is not string body) { _list.Children.Add(new TextBlock { Text = "No moon or planet shown yet.", Foreground = Muted, FontSize = 12 }); return; }
		var features = TerrainFeatures.On(body).ToList();
		if (features.Count == 0) { _list.Children.Add(new TextBlock { Text = "No features here yet.", Foreground = Muted, FontSize = 12 }); return; }
		foreach (TerrainFeature f in features)
		{
			string id = f.Id;
			bool editing = TerrainFeatures.ActiveId == id;
			Color col = Color.TryParse(TerrainFeatureKinds.Colour(f.Kind), out Color parsed) ? parsed : Colors.White;
			int count = TerrainFeatures.MarksOf(f).Count;
			Border swatch = new Border { Width = 12, Height = 12, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(col), VerticalAlignment = VerticalAlignment.Center };
			TextBlock title = new TextBlock
			{
				Text = $"{f.Code}  {(f.Name.Length > 0 ? f.Name + " · " : "")}{TerrainFeatureKinds.Label(f.Kind)} · {count} {(count == 1 ? "mark" : "marks")}" + (editing && TerrainFeatures.Collecting ? " · collecting" : ""),
				FontSize = 12, FontWeight = editing ? FontWeight.SemiBold : FontWeight.Normal, VerticalAlignment = VerticalAlignment.Center
			};
			Button edit = Small(editing ? "Done" : "Edit", editing ? "Stop editing (new marks no longer join it)" : "Edit it, and collect new marks into it");
			edit.Click += (object? _, RoutedEventArgs _) => TerrainFeatures.SetActive(editing ? null : id, collecting: !editing);
			Button remove = Small("✕", "Delete the feature (its marks stay)");
			remove.Click += (object? _, RoutedEventArgs _) =>
			{
				if (!Equals(remove.Tag, "sure")) { remove.Tag = "sure"; remove.Content = "Delete?"; return; }
				TerrainFeatures.Remove(id);
				_redraw();
			};
			_list.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { swatch, edit, remove, title } });
			if (editing) _list.Children.Add(Editor(f));
		}
	}

	private static Button Small(string text, string tip)
	{
		Button b = new Button { Content = text, FontSize = 11, Padding = new Thickness(6, 2) };
		ToolTip.SetTip(b, tip);
		return b;
	}

	/// <summary>The feature being edited: name, kind, collecting, guiding the mesh, and its marks in order.</summary>
	private Control Editor(TerrainFeature f)
	{
		string id = f.Id;
		TextBox name = new TextBox { Text = f.Name, Width = 170, MaxLength = 40, Watermark = "name" };
		name.LostFocus += (object? _, RoutedEventArgs _) =>
		{
			string n = (name.Text ?? "").Trim();
			if (TerrainFeatures.Find(id) is { } now && n != now.Name) TerrainFeatures.Update(now with { Name = n });
		};
		ComboBox kind = new ComboBox { Width = 110, ItemsSource = TerrainFeatureKinds.All.Select(TerrainFeatureKinds.Label).ToList(), SelectedIndex = Math.Max(0, Array.IndexOf(TerrainFeatureKinds.All, f.Kind)) };
		kind.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			string k = TerrainFeatureKinds.All[Math.Max(0, kind.SelectedIndex)];
			if (TerrainFeatures.Find(id) is { } now && k != now.Kind) Dispatcher.UIThread.Post(() => { TerrainFeatures.Update(now with { Kind = k }); _redraw(); });
		};
		CheckBox collecting = new CheckBox { Content = "Collecting: new marks join it", IsChecked = TerrainFeatures.Collecting };
		collecting.IsCheckedChanged += (object? _, RoutedEventArgs _) => TerrainFeatures.SetActive(id, collecting.IsChecked == true);
		StackPanel box = new StackPanel { Spacing = 4, Margin = new Thickness(18, 2, 0, 8), Children = { new WrapPanel { Children = { Gap(name), Gap(kind) } }, collecting } };
		if (TerrainFeatureKinds.GuidesMesh(f.Kind))
		{
			CheckBox guides = new CheckBox { Content = "Guides the 3D mesh", IsChecked = f.GuidesMesh };
			ToolTip.SetTip(guides, "The ground along it runs straight between its marks, so the mesh connects them");
			guides.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (TerrainFeatures.Find(id) is { } now) { TerrainFeatures.Update(now with { GuidesMesh = guides.IsChecked == true }); _redraw(); } };
			box.Children.Add(guides);
		}
		var marks = TerrainFeatures.MarksOf(f);
		for (int i = 0; i < marks.Count; i++)
		{
			TerrainMark m = marks[i];
			int at = i;
			Button up = Small("▲", "Earlier");
			up.IsEnabled = at > 0;
			up.Click += (object? _, RoutedEventArgs _) => Move(id, at, -1);
			Button down = Small("▼", "Later");
			down.IsEnabled = at + 1 < marks.Count;
			down.Click += (object? _, RoutedEventArgs _) => Move(id, at, 1);
			Button off = Small("✕", "Take this mark out of the feature (the mark stays)");
			off.Click += (object? _, RoutedEventArgs _) =>
			{
				if (TerrainFeatures.Find(id) is { } now) { TerrainFeatures.Update(now with { Marks = now.Marks.Where(x => x != m.Id).ToList() }); _redraw(); }
			};
			box.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { up, down, off, new TextBlock { Text = $"{at + 1}. {m.Label(true, true)}", FontSize = 12, VerticalAlignment = VerticalAlignment.Center } } });
		}
		// Add a mark made earlier.
		ComboBox add = new ComboBox { Width = 260, PlaceholderText = "Add a mark you made before…" };
		foreach (TerrainMark m in TerrainMarks.On(f.Body).Where(m => !f.Marks.Contains(m.Id)).OrderByDescending(m => m.MarkedUtc))
			add.Items.Add(new ComboBoxItem { Content = m.Label(true, true) + " · " + TerrainMarkKinds.Label(m.Kind), Tag = m.Id });
		add.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((add.SelectedItem as ComboBoxItem)?.Tag is string markId) Dispatcher.UIThread.Post(() => { TerrainFeatures.Append(id, markId); _redraw(); });
		};
		if (add.Items.Count > 0) box.Children.Add(add);
		if (marks.Count < 2 && TerrainFeatureKinds.GuidesMesh(f.Kind)) box.Children.Add(new TextBlock { Text = "Two or more marks make it a line the mesh follows.", FontSize = 11, Foreground = Muted });
		return box;
	}

	private void Move(string id, int at, int by)
	{
		if (TerrainFeatures.Find(id) is not { } f) return;
		var live = TerrainFeatures.MarksOf(f).Select(m => m.Id).ToList();
		int to = at + by;
		if (to < 0 || to >= live.Count) return;
		(live[at], live[to]) = (live[to], live[at]);
		TerrainFeatures.Update(f with { Marks = live });
		_redraw();
	}
}
