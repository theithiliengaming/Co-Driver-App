using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Panels / HUD ▸ MONITOR & SCREEN AREA: the monitor size (a standard list, ultrawides too), the edge buffer inboard of
/// the screen's edge, and "keep party and team markers in focus" - with a small picture of the result:
/// <list type="bullet">
/// <item>yellow: the edge buffer - no panels; out-of-view party and team markers ride here;</item>
/// <item>green: where panels may go (their anchors and paddings measure from its edge);</item>
/// <item>red: the debug text (r_DisplayInfo) - no panels;</item>
/// <item>white: the focus box, when markers are kept in focus.</item>
/// </list>
/// </summary>
public static class ScreenAreaPanel
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);

	public static Control Build(ShellViewModel shell, Func<(double W, double H)> mainDisplay)
	{
		var ex = OverlayExtras.Current;
		ComboBox size = new ComboBox { MinWidth = 320.0, MaxDropDownHeight = 460 };
		var (mw, mh) = mainDisplay();
		size.Items.Add(new ComboBoxItem { Content = $"Automatic - the game's window (else this display, {mw:0} × {mh:0})", Tag = "" });
		foreach (var (w, h, note) in OverlayExtras.CommonSizes) size.Items.Add(new ComboBoxItem { Content = $"{w} × {h}   {note}", Tag = $"{w}x{h}" });
		size.SelectedItem = size.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == ex.ScreenSize) ?? size.Items[0];

		Slider buffer = new Slider { Minimum = 0, Maximum = 150, Value = ex.Buffer, Width = 260.0, TickFrequency = 2, IsSnapToTickEnabled = true };
		TextBlock bufferText = new TextBlock { Text = $"{ex.Buffer} px", Width = 70.0, VerticalAlignment = VerticalAlignment.Center };
		CheckBox focus = new CheckBox { Content = "Keep party and team markers in focus (they ride the edge of a box in the middle of the screen, not the screen's edge)", IsChecked = ex.PartyFocus };
		Slider fw = new Slider { Minimum = 25, Maximum = 90, Value = ex.FocusWidthPct, Width = 200.0, TickFrequency = 5, IsSnapToTickEnabled = true };
		Slider fh = new Slider { Minimum = 25, Maximum = 90, Value = ex.FocusHeightPct, Width = 200.0, TickFrequency = 5, IsSnapToTickEnabled = true };
		TextBlock fwText = new TextBlock { Text = $"{ex.FocusWidthPct}% wide", Width = 80.0, VerticalAlignment = VerticalAlignment.Center };
		TextBlock fhText = new TextBlock { Text = $"{ex.FocusHeightPct}% high", Width = 80.0, VerticalAlignment = VerticalAlignment.Center };
		Canvas picture = new Canvas { Width = 360.0, Height = 202.0, ClipToBounds = true };
		Button bringOn = new Button { Content = "Bring all panels inside" };
		ToolTip.SetTip(bringOn, "Moves any panel that's in the edge buffer or off the screen back into the panel area, keeping its size");
		TextBlock said = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };

		void Draw()
		{
			var e = OverlayExtras.Current;
			var g = shell.GameRect;
			ScreenBox screen = ScreenArea.Screen(g.Found, 0, 0, g.Width, g.Height, e.PickedSize(), mainDisplay());
			double k = Math.Min(360.0 / screen.W, 220.0 / screen.H);
			picture.Width = screen.W * k;
			picture.Height = screen.H * k;
			picture.Children.Clear();
			void Box(ScreenBox b, uint fill, uint edge, string text, IBrush ink)
			{
				Border r = new Border { Width = Math.Max(0, b.W * k), Height = Math.Max(0, b.H * k), Background = UiTheme.Brush(fill), BorderBrush = UiTheme.Brush(edge), BorderThickness = new Thickness(1) };
				if (text.Length > 0) r.Child = new TextBlock { Text = text, FontSize = 9.5, Foreground = ink, Margin = new Thickness(3, 1), TextWrapping = TextWrapping.Wrap };
				Canvas.SetLeft(r, b.X * k);
				Canvas.SetTop(r, b.Y * k);
				picture.Children.Add(r);
			}
			ScreenBox full = new ScreenBox(0, 0, screen.W, screen.H);
			ScreenBox area = full.Inset(e.Buffer);
			Box(full, 0xFFFFD9A0u, 0xFF000000u, "", Brushes.Black);
			Box(area, 0xFFC4FF70u, 0xFF000000u, "panels allowed", Brushes.Black);
			if (e.PartyFocus) Box(ScreenArea.Focus(full, e.FocusWidthPct, e.FocusHeightPct), 0xFFFFFFFFu, 0xFF000000u, "markers in focus", Brushes.Black);
			var zone = OverlayPanels.CaptureZone(shell, screen.W, screen.H);
			if (zone is { } z) Box(new ScreenBox(z.X, z.Y, z.W, z.H), 0xFFFF5757u, 0xFF000000u, "debug text", Brushes.Black);
			TextBlock dims = new TextBlock { Text = $"{screen.W:0} × {screen.H:0}  ·  buffer {e.Buffer} px", FontSize = 9.5, Foreground = Brushes.Black, Margin = new Thickness(3, 1) };
			Canvas.SetTop(dims, picture.Height - 15);
			picture.Children.Add(dims);
			fw.IsEnabled = fh.IsEnabled = e.PartyFocus;
		}

		size.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (size.SelectedItem is not ComboBoxItem { Tag: string tag } || tag == OverlayExtras.Current.ScreenSize) return;
			OverlayExtras.Set(OverlayExtras.Current with { ScreenSize = tag });
			said.Text = tag.Length == 0 ? "Panels follow the game's window." : $"Panels live on a {tag.Replace("x", " × ")} screen. Press Bring all panels inside if any are now outside it.";
		};
		buffer.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) => bufferText.Text = $"{e.NewValue:0} px";
		buffer.PointerCaptureLost += (object? _, Avalonia.Input.PointerCaptureLostEventArgs _) => OverlayExtras.Set(OverlayExtras.Current with { EdgeBufferPx = (int)Math.Round(buffer.Value) });
		buffer.LostFocus += (object? _, RoutedEventArgs _) => OverlayExtras.Set(OverlayExtras.Current with { EdgeBufferPx = (int)Math.Round(buffer.Value) });
		focus.IsCheckedChanged += (object? _, RoutedEventArgs _) => OverlayExtras.Set(OverlayExtras.Current with { PartyFocus = focus.IsChecked == true });
		fw.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) => { fwText.Text = $"{e.NewValue:0}% wide"; OverlayExtras.Set(OverlayExtras.Current with { FocusWidthPct = (int)Math.Round(e.NewValue) }); };
		fh.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) => { fhText.Text = $"{e.NewValue:0}% high"; OverlayExtras.Set(OverlayExtras.Current with { FocusHeightPct = (int)Math.Round(e.NewValue) }); };
		bringOn.Click += (object? _, RoutedEventArgs _) =>
		{
			int moved = OverlayPanels.BringOnScreen(shell, mainDisplay());
			said.Text = moved == 0 ? "Every panel is inside the panel area." : $"{moved} panel{(moved == 1 ? "" : "s")} moved inside.";
		};

		StackPanel Row(string label, params Control[] items)
		{
			StackPanel r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
			r.Children.Add(new TextBlock { Text = label, Width = 110.0, VerticalAlignment = VerticalAlignment.Center });
			foreach (Control c in items) r.Children.Add(c);
			return r;
		}
		StackPanel controls = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				Row("Monitor size", size),
				Row("Edge buffer", buffer, bufferText),
				new TextBlock { Text = "No panel goes in the edge buffer or on the debug text. Panels anchored bottom left, bottom right and so on measure their padding from the buffer's inner edge. Out-of-view party and team markers ride in the buffer.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap, MaxWidth = 460.0 },
				focus,
				Row("Focus box", fw, fwText),
				Row("", fh, fhText),
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { bringOn } },
				said
			}
		};
		Grid body = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 16.0 };
		body.Children.Add(controls);
		Border frame = new Border { Child = picture, VerticalAlignment = VerticalAlignment.Top, BorderBrush = UiTheme.Brush(0x55FFFFFFu), BorderThickness = new Thickness(1) };
		Grid.SetColumn(frame, 1);
		body.Children.Add(frame);
		StackPanel panel = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "MONITOR & SCREEN AREA", Classes = { "section" } },
				new TextBlock { Text = "Set your monitor size (or leave it on Automatic) and how far in from the edge panels stay. Configure Screen Overlay keeps panels inside the green area.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				body
			}
		};
		Draw();
		Action changed = () => Dispatcher.UIThread.Post(Draw);
		panel.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => OverlayExtras.Changed += changed;
		panel.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => OverlayExtras.Changed -= changed;
		return panel;
	}
}
