using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1.3: the toolbar for editing the Side Bar where it is, at full size (owner, 31 Dec 2026). The bar beside it is the
/// real one: drag its panels to reorder them and its orange grip to move it. Here: which list, the edge, where along it,
/// one shared column, gap and size, adding a panel, and Done. Everything lands in Panels / HUD ▸ Side Bar too.
/// </summary>
public sealed class SideBarEditorBar : Window
{
	private readonly StackPanel _root = new() { Spacing = 8, Margin = new Thickness(14) };

	public SideBarEditorBar()
	{
		Title = "Edit Side Bar";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowInTaskbar = false;
		CanResize = false;
		SizeToContent = SizeToContent.WidthAndHeight;
		Background = new SolidColorBrush(Color.FromArgb(240, 12, 20, 28));
		Content = new Border { BorderBrush = new SolidColorBrush(Color.FromRgb(253, 144, 76)), BorderThickness = new Thickness(1), Child = _root };
		Paint();
		SideBarSettings.Changed += OnChanged;
		Closed += (_, _) => SideBarSettings.Changed -= OnChanged;
	}

	private static StackPanel Line(string label, params Control[] items)
	{
		var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		row.Children.Add(new TextBlock { Text = label, Width = 82, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromArgb(180, 255, 255, 255)), FontSize = 12 });
		foreach (Control c in items) row.Children.Add(c);
		return row;
	}

	// Repaints only when what its controls show changes shape (list, edge, where along it, the panels) - not while a
	// slider of its own moves, which would pull the slider from under the pointer.
	private string _painted = "";

	private void OnChanged() => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
	{
		SideBarSettings s = SideBarSettings.Current;
		string key = SideBarSettings.EditingVehicle + "|" + s.Edge + "|" + s.Align + "|" + s.Match + "|" + string.Join(",", s.ListFor(SideBarSettings.EditingVehicle).Select(i => i.Id));
		if (key != _painted) Paint();
	});

	private void Paint()
	{
		SideBarSettings s = SideBarSettings.Current;
		bool v = SideBarSettings.EditingVehicle;
		_painted = v + "|" + s.Edge + "|" + s.Align + "|" + s.Match + "|" + string.Join(",", s.ListFor(v).Select(i => i.Id));
		void Set(Func<SideBarSettings, SideBarSettings> f) => SideBarSettings.Set(f(SideBarSettings.Current));
		void Live(Func<SideBarSettings, SideBarSettings> f) => SideBarSettings.Preview(f(SideBarSettings.Current));
		void Keep() => SideBarSettings.Set(SideBarSettings.Current);
		IBrush white = Brushes.White;
		_root.Children.Clear();
		_root.Children.Add(new TextBlock { Text = "EDIT SIDE BAR", FontWeight = FontWeight.Bold, FontSize = 14, Foreground = new SolidColorBrush(Color.FromRgb(253, 144, 76)), LetterSpacing = 1 });
		_root.Children.Add(new TextBlock
		{
			Text = "Drag a panel's grip to reorder it, or the orange grip to move the bar. Or click a spot on the screen below.",
			FontSize = 11.5, Foreground = white, Opacity = 0.8, TextWrapping = TextWrapping.Wrap, MaxWidth = 400
		});
		var list = PlaceControls.Choice(new[] { ("vehicle", "In a Vehicle"), ("foot", "On Foot") }, v ? "vehicle" : "foot", x => SideBarSettings.SetEditing(true, x == "vehicle"));
		_root.Children.Add(Line("List", list));
		var origin = PlaceControls.Origin(() => (SideBarSettings.Current.Edge, SideBarSettings.Current.Align), (e, a) => Set(x => x with { Edge = e, Align = a, Offset = 0 }));
		var sliders = new StackPanel
		{
			Spacing = 6, VerticalAlignment = VerticalAlignment.Center,
			Children =
			{
				PlaceControls.Slider("Size", 50, 250, 5, Math.Round(s.Scale * 100), x => $"{x:0}%", x => Live(z => z with { Scale = x / 100.0 }), _ => Keep(), width: 150),
				PlaceControls.Slider("Gap", 0, 40, 1, s.Gap, x => $"{x:0} px", x => Live(z => z with { Gap = (int)x }), _ => Keep(), width: 150),
				PlaceControls.Slider("Length", 20, 100, 5, s.LengthPct, x => $"{x:0}%", x => Live(z => z with { LengthPct = (int)x }), _ => Keep(), width: 150),
				PlaceControls.Slider("From Edge", 0, 400, 2, s.Margin, x => $"{x:0} px", x => Live(z => z with { Margin = (int)x }), _ => Keep(), width: 150)
			}
		};
		_root.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, Children = { origin, sliders } });
		var match = new ToggleSwitch { Content = "Shared column", IsChecked = s.Match, Foreground = white };
		ToolTip.SetTip(match, "Panels take the same width (across: the same height)");
		match.IsCheckedChanged += (_, _) => Set(x => x with { Match = match.IsChecked == true });
		var add = new ComboBox { PlaceholderText = "Add a panel…", MinWidth = 200, FontSize = 12 };
		var items = s.ListFor(v);
		foreach (TelemetryPanelInfo p in TelemetryPanelsSettings.All.Where(p => items.All(i => i.Id != p.Id)))
			add.Items.Add(new ComboBoxItem { Content = p.Name, Tag = p.Id });
		add.IsEnabled = add.Items.Count > 0;
		add.SelectionChanged += (_, _) =>
		{
			if (add.SelectedItem is not ComboBoxItem { Tag: string id }) return;
			var l = SideBarSettings.Current.ListFor(v).ToList();
			l.Add(new SideBarItem(id, 1.0));
			SideBarSettings.Set(SideBarSettings.Current.WithList(v, l));
		};
		var done = new Button { Content = "Done", Padding = new Thickness(18, 5), Background = new SolidColorBrush(Color.FromRgb(253, 144, 76)), Foreground = Brushes.Black, FontWeight = FontWeight.Bold };
		done.Click += (_, _) => SideBarSettings.SetEditing(false);
		var bottom = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
		var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14, Children = { match, add } };
		bottom.Children.Add(left);
		Grid.SetColumn(done, 2);
		bottom.Children.Add(done);
		_root.Children.Add(bottom);
	}

	/// <summary>Stands in the middle of the area, away from the bar's edge.</summary>
	public void PlaceIn(double x, double y, double w, double h, double k)
	{
		Measure(Size.Infinity);
		Size size = DesiredSize;
		double pw = size.Width * k, ph = size.Height * k;
		var at = new PixelPoint((int)(x + (w - pw) / 2), (int)(y + (h - ph) / 2));
		if (Position != at) Position = at;
	}
}
