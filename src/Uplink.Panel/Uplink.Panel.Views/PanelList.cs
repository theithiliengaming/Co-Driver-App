using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// The panels Co-Driver can draw on the game, one row each: on/off, a status mark (✓, or ⚠ whose tooltip says what the
/// panel is missing to work), and Refresh (closes and remakes that panel's window).
/// </summary>
public static class PanelList
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFB347u);
	private static readonly IBrush Off = UiTheme.Brush(0xFF908C80u);

	/// <summary>The screen's size in pixels (the game's area when the game isn't found).</summary>
	public static (double W, double H) ScreenOf(Visual? v)
	{
		var screen = v != null ? TopLevel.GetTopLevel(v)?.Screens?.Primary : null;
		return screen != null ? (screen.Bounds.Width, screen.Bounds.Height) : (1920, 1080);
	}

	/// <summary>Panels / HUD shows each panel's example (Show a sample) - on until switched off, for this run of the app.</summary>
	public static bool ShowSamples { get; set; } = true;

	public static Control Build(ShellViewModel shell, bool compact)
	{
		if (!compact) return Cards(shell);
		StackPanel list = new StackPanel { Spacing = compact ? 4.0 : 6.0 };
		var rows = new List<(OverlayPanel Panel, CheckBox Switch, TextBlock Mark, TextBlock Detail)>();
		bool filling = false;

		void Make()
		{
			list.Children.Clear();
			rows.Clear();
			// Co-Pilot lists the flight panels first.
			var panels = OverlayPanels.All(shell, ScreenOf(list));
			panels = AppLook.Current.PanelOrder(panels, p => p.Id).ToList();
			foreach (OverlayPanel p in panels)
			{
				TextBlock mark = new TextBlock { FontSize = 15.5, FontWeight = FontWeight.Bold, Width = 22.0, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
				TextBlock detail = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
				StackPanel words = new StackPanel { Spacing = 2.0, VerticalAlignment = VerticalAlignment.Center, Children = { new TextBlock { Text = p.Name, FontWeight = FontWeight.SemiBold } } };
				if (!compact) words.Children.Add(new TextBlock { Text = p.What, FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
				words.Children.Add(detail);
				Button refresh = new Button { Content = "↻", Padding = new Thickness(8.0, 2.0), VerticalAlignment = VerticalAlignment.Center };
				ToolTip.SetTip(refresh, "Refresh: close and remake the " + p.Name + " (if it looks stuck or is in the wrong place)");
				string id = p.Id;
				refresh.Click += (object? _, RoutedEventArgs _) => OverlayPanels.Refresh(id);
				CheckBox toggle = new CheckBox { VerticalAlignment = VerticalAlignment.Center, MinWidth = 0.0 };
				ToolTip.SetTip(toggle, "Show the " + p.Name + " on the game");
				OverlayPanel panel = p;
				toggle.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (!filling) panel.SetShown(toggle.IsChecked == true); };
				// Switch and refresh first, on the left, so they stay put however wide the window is; then the name with its note under it.
				words.VerticalAlignment = VerticalAlignment.Top;
				words.Margin = new Thickness(0.0, compact ? 3.0 : 5.0, 0.0, 0.0);
				Grid g = SettingRow.Make(words, mark, toggle, refresh);
				list.Children.Add(g);
				rows.Add((p, toggle, mark, detail));
			}
		}

		void Fill()
		{
			filling = true;
			try
			{
				foreach (var (p, toggle, mark, detail) in rows)
				{
					bool on = p.GetShown();
					if (toggle.IsChecked != on) toggle.IsChecked = on;
					string? problem = p.Problem();
					if (!on)
					{
						mark.Text = "–";
						mark.Foreground = Off;
						detail.Text = "off";
						ToolTip.SetTip(mark, "Off");
					}
					else if (problem == null && VehiclePanels.Asleep(p.Id) is { } asleep)
					{
						mark.Text = "◐";
						mark.Foreground = Asleep;
						detail.Text = asleep;
						ToolTip.SetTip(mark, "On, but put away for now: " + asleep);
					}
					else if (problem == null)
					{
						mark.Text = "✓";
						mark.Foreground = Good;
						detail.Text = "";
						ToolTip.SetTip(mark, "Working: it has everything it needs");
					}
					else
					{
						mark.Text = "⚠";
						mark.Foreground = Warn;
						detail.Text = problem;
						ToolTip.SetTip(mark, "Missing: " + problem);
					}
					detail.IsVisible = detail.Text.Length > 0;
				}
			}
			finally { filling = false; }
		}

		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Fill());
		list.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Make(); Fill(); tick.Start(); };
		list.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Stop();
		return list;
	}

	private static readonly IBrush Asleep = UiTheme.Brush(0xFF3DC9D6u);

	/// <summary>A panel card's "Shows In" choice (v2.0): when it shows on the game while panels switch by vehicle.</summary>
	private static Control UseRow(string id)
	{
		ComboBox pick = new ComboBox { FontSize = 11.5, MinWidth = 150, Padding = new Thickness(6, 1),
			ItemsSource = PanelFit.Uses.Select(PanelFit.Words).ToList(), SelectedIndex = PanelFit.Uses.ToList().IndexOf(VehiclePanels.UseOf(id)) };
		ToolTip.SetTip(pick, "When it shows on the game while panels switch by vehicle (Panels / HUD ▸ Switch by Vehicle)");
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (pick.SelectedIndex >= 0) VehiclePanels.SetUse(id, PanelFit.Uses[pick.SelectedIndex]); };
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children =
		{
			new TextBlock { Text = "Shows In", FontSize = 11.5, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center },
			pick
		} };
		void Sync() => row.IsVisible = VehiclePanels.Switching;
		Sync();
		row.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => VehiclePanels.Changed += Sync;
		row.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => VehiclePanels.Changed -= Sync;
		return row;
	}

	/// <summary>
	/// Panels / HUD ▸ Switch by Vehicle (v2.0 step 4): the switch, and what Uplink judges you're in now.
	/// </summary>
	public static Control VehicleSwitch()
	{
		CheckBox on = new CheckBox { Content = "Switch Panels by Vehicle", IsChecked = VehiclePanels.Switching, FontWeight = FontWeight.SemiBold };
		ToolTip.SetTip(on, "Ground panels in ground vehicles, flight panels in ships, vehicle panels away on foot");
		on.IsCheckedChanged += (object? _, RoutedEventArgs _) => VehiclePanels.Switching = on.IsChecked == true;
		TextBlock now = new TextBlock { FontSize = 12, Foreground = UiTheme.Text, TextWrapping = TextWrapping.Wrap };
		TextBlock how = new TextBlock
		{
			Text = "Each panel's Shows In says when it's on the game: Always, Ground Vehicles, Ships or Any Vehicle. Uplink knows what you're in from game telemetry. Without it, or before you've sat in anything, it follows the plugin in front (Co-Driver: ground, Co-Pilot: flight). Getting out on foot keeps your last vehicle's panels, and only puts away the vehicle ones. Event rules still decide what's allowed. Panels in the app and on custom tabs always show.",
			FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap
		};
		void Sync() => now.Text = VehiclePanels.Switching ? "Now: " + VehiclePanels.NowWords() : "Off: every panel you switch on shows all the time.";
		Sync();
		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Sync());
		StackPanel box = new StackPanel { Spacing = 6, Children = { new TextBlock { Text = "Switch by Vehicle", Classes = { "section" } }, on, now, how } };
		box.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Start();
		box.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Stop();
		return box;
	}

	/// <summary>
	/// Panels / HUD ▸ Panels on the game (v1.4.2): a grid of cards like the Telemetry dashboard - each with its switch and
	/// refresh (left), its status, an example of the panel (Show a sample) and what it shows.
	/// </summary>
	private static Control Cards(ShellViewModel shell)
	{
		WrapPanel grid = new WrapPanel { Orientation = Orientation.Horizontal };
		var cards = new List<(OverlayPanel Panel, CheckBox Switch, TextBlock Mark, TextBlock Detail, Control Preview, Border Card)>();
		bool filling = false;
		CheckBox sample = new CheckBox { Content = "Show a Sample", IsChecked = ShowSamples };
		ToolTip.SetTip(sample, "An example of each panel, with made-up figures, so you can see what it is before switching it on");
		sample.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			ShowSamples = sample.IsChecked == true;
			foreach (var c in cards) c.Preview.IsVisible = ShowSamples;
		};

		void Make()
		{
			grid.Children.Clear();
			cards.Clear();
			var panels = AppLook.Current.PanelOrder(OverlayPanels.All(shell, ScreenOf(grid)), p => p.Id).ToList();
			foreach (OverlayPanel p in panels)
			{
				OverlayPanel panel = p;
				string id = p.Id;
				CheckBox toggle = new CheckBox { VerticalAlignment = VerticalAlignment.Center, MinWidth = 0.0 };
				ToolTip.SetTip(toggle, "Show the " + p.Name + " on the game");
				toggle.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (!filling) panel.SetShown(toggle.IsChecked == true); };
				Button refresh = new Button { Content = "↻", Padding = new Thickness(8.0, 2.0), VerticalAlignment = VerticalAlignment.Center };
				ToolTip.SetTip(refresh, "Refresh: close and remake the " + p.Name + " (if it looks stuck or is in the wrong place)");
				refresh.Click += (object? _, RoutedEventArgs _) => OverlayPanels.Refresh(id);
				TextBlock mark = new TextBlock { FontSize = 15.5, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center };
				TextBlock detail = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
				Control preview = PanelPreview.For(id);
				preview.IsVisible = ShowSamples;
				preview.HorizontalAlignment = HorizontalAlignment.Left;
				Border card = new Border
				{
					Width = 300,
					Margin = new Thickness(0, 0, 12, 12),
					Padding = new Thickness(12, 12),
					CornerRadius = new CornerRadius(6),
					Background = new SolidColorBrush(Color.FromArgb(22, 207, 233, 245)),
					BorderThickness = new Thickness(1),
					Child = new StackPanel
					{
						Spacing = 6,
						Children =
						{
							new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { toggle, refresh, mark, new TextBlock { Text = p.Name, FontWeight = FontWeight.SemiBold, FontSize = 13.0, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 170 } } },
							preview,
							new TextBlock { Text = p.What, FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap },
							UseRow(id),
							detail
						}
					}
				};
				grid.Children.Add(card);
				cards.Add((p, toggle, mark, detail, preview, card));
			}
		}

		void Fill()
		{
			filling = true;
			try
			{
				foreach (var (p, toggle, mark, detail, _, card) in cards)
				{
					bool on = p.GetShown();
					if (toggle.IsChecked != on) toggle.IsChecked = on;
					string? problem = p.Problem();
					string? asleep = on && problem == null ? VehiclePanels.Asleep(p.Id) : null;
					(mark.Text, mark.Foreground, detail.Text) = !on ? ("–", Off, "off") : asleep != null ? ("◐", Asleep, asleep) : problem == null ? ("✓", Good, "on the game") : ("⚠", Warn, problem);
					ToolTip.SetTip(mark, !on ? "Off" : asleep != null ? "On, but put away for now: " + asleep : problem == null ? "Working: it has everything it needs" : "Missing: " + problem);
					card.BorderBrush = !on ? Brushes.Transparent : asleep != null ? Asleep : problem == null ? Good : Warn;
				}
			}
			finally { filling = false; }
		}

		StackPanel all = new StackPanel { Spacing = 12, Children = { sample, grid } };
		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Fill());
		all.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Make(); Fill(); tick.Start(); };
		all.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Stop();
		return all;
	}
}
