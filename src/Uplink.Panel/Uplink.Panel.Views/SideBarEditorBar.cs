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

	private void OnChanged() => Avalonia.Threading.Dispatcher.UIThread.Post(Paint);

	private static Button Pick(string text, bool on, Action click, string? tip = null)
	{
		var b = new Button
		{
			Content = text, FontSize = 12, Padding = new Thickness(10, 4),
			Background = on ? new SolidColorBrush(Color.FromRgb(0, 150, 160)) : new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
			Foreground = Brushes.White
		};
		if (tip != null) ToolTip.SetTip(b, tip);
		b.Click += (_, _) => click();
		return b;
	}

	private static StackPanel Line(string label, params Control[] items)
	{
		var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
		row.Children.Add(new TextBlock { Text = label, Width = 74, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromArgb(180, 255, 255, 255)), FontSize = 12 });
		foreach (Control c in items) row.Children.Add(c);
		return row;
	}

	private void Paint()
	{
		SideBarSettings s = SideBarSettings.Current;
		void Set(Func<SideBarSettings, SideBarSettings> f) => SideBarSettings.Set(f(SideBarSettings.Current));
		_root.Children.Clear();
		_root.Children.Add(new TextBlock { Text = "EDIT SIDE BAR", FontWeight = FontWeight.Bold, FontSize = 14, Foreground = new SolidColorBrush(Color.FromRgb(253, 144, 76)), LetterSpacing = 1 });
		_root.Children.Add(new TextBlock
		{
			Text = "Drag a panel's grip to reorder it, and the orange grip to move the bar to any edge. − and + size a panel; ✕ takes it out.",
			FontSize = 11.5, Foreground = Brushes.White, Opacity = 0.8, TextWrapping = TextWrapping.Wrap, MaxWidth = 380
		});
		bool v = SideBarSettings.EditingVehicle;
		_root.Children.Add(Line("List",
			Pick("In a Vehicle", v, () => SideBarSettings.SetEditing(true, true)),
			Pick("On Foot", !v, () => SideBarSettings.SetEditing(true, false))));
		_root.Children.Add(Line("Edge",
			Pick("Left", s.Edge == "left", () => Set(x => x with { Edge = "left" })),
			Pick("Right", s.Edge == "right", () => Set(x => x with { Edge = "right" })),
			Pick("Top", s.Edge == "top", () => Set(x => x with { Edge = "top" })),
			Pick("Bottom", s.Edge == "bottom", () => Set(x => x with { Edge = "bottom" }))));
		_root.Children.Add(Line("Group",
			Pick("Start", s.Align == "start" && s.Offset == 0, () => Set(x => x with { Align = "start", Offset = 0 })),
			Pick("Middle", s.Align == "center" && s.Offset == 0, () => Set(x => x with { Align = "center", Offset = 0 })),
			Pick("End", s.Align == "end" && s.Offset == 0, () => Set(x => x with { Align = "end", Offset = 0 }))));
		_root.Children.Add(Line("Size",
			Pick("−", false, () => Set(x => x with { Scale = Math.Round(x.Scale - 0.1, 2) })),
			new TextBlock { Text = $"{s.Scale * 100:0}%", Width = 46, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Foreground = Brushes.White },
			Pick("+", false, () => Set(x => x with { Scale = Math.Round(x.Scale + 0.1, 2) })),
			new Border { Width = 12 },
			new TextBlock { Text = "Gap", VerticalAlignment = VerticalAlignment.Center, Foreground = Brushes.White, Opacity = 0.7, FontSize = 12 },
			Pick("−", false, () => Set(x => x with { Gap = Math.Max(0, x.Gap - 2) })),
			new TextBlock { Text = s.Gap.ToString(), Width = 26, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Foreground = Brushes.White },
			Pick("+", false, () => Set(x => x with { Gap = x.Gap + 2 }))));
		_root.Children.Add(Line("Column",
			Pick(s.Match ? "Shared Column: On" : "Shared Column: Off", s.Match, () => Set(x => x with { Match = !x.Match }), "Panels take the same width (across: the same height)")));
		var add = new ComboBox { PlaceholderText = "Add a panel…", MinWidth = 220, FontSize = 12 };
		var list = s.ListFor(v);
		foreach (TelemetryPanelInfo p in TelemetryPanelsSettings.All.Where(p => list.All(i => i.Id != p.Id)))
			add.Items.Add(new ComboBoxItem { Content = p.Name, Tag = p.Id });
		add.IsEnabled = add.Items.Count > 0;
		add.SelectionChanged += (_, _) =>
		{
			if (add.SelectedItem is not ComboBoxItem { Tag: string id }) return;
			var l = SideBarSettings.Current.ListFor(v).ToList();
			l.Add(new SideBarItem(id, 1.0));
			SideBarSettings.Set(SideBarSettings.Current.WithList(v, l));
		};
		_root.Children.Add(Line("Add", add));
		var done = Pick("Done", true, () => SideBarSettings.SetEditing(false));
		done.HorizontalAlignment = HorizontalAlignment.Right;
		done.Background = new SolidColorBrush(Color.FromRgb(253, 144, 76));
		done.Foreground = Brushes.Black;
		_root.Children.Add(done);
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
