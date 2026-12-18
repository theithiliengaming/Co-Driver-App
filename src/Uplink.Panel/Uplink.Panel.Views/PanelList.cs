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

	public static Control Build(ShellViewModel shell, bool compact)
	{
		StackPanel list = new StackPanel { Spacing = compact ? 4.0 : 6.0 };
		var rows = new List<(OverlayPanel Panel, CheckBox Switch, TextBlock Mark, TextBlock Detail)>();
		bool filling = false;

		void Make()
		{
			list.Children.Clear();
			rows.Clear();
			// Co-Pilot lists the flight panels first.
			var panels = OverlayPanels.All(shell, ScreenOf(list));
			if (AppFlavour.IsPilot) panels = panels.OrderBy(p => p.Id is "flighthud" or "heading" ? 0 : 1).ToList();
			foreach (OverlayPanel p in panels)
			{
				TextBlock mark = new TextBlock { FontSize = 15.0, FontWeight = FontWeight.Bold, Width = 22.0, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
				TextBlock detail = new TextBlock { FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
				StackPanel words = new StackPanel { Spacing = 1.0, VerticalAlignment = VerticalAlignment.Center, Children = { new TextBlock { Text = p.Name, FontWeight = FontWeight.SemiBold } } };
				if (!compact) words.Children.Add(new TextBlock { Text = p.What, FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
				words.Children.Add(detail);
				Button refresh = new Button { Content = "↻", Padding = new Thickness(8.0, 2.0), VerticalAlignment = VerticalAlignment.Center };
				ToolTip.SetTip(refresh, "Refresh: close and remake the " + p.Name + " (if it looks stuck or is in the wrong place)");
				string id = p.Id;
				refresh.Click += (object? _, RoutedEventArgs _) => OverlayPanels.Refresh(id);
				CheckBox toggle = new CheckBox { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8.0, 0.0, 0.0, 0.0) };
				ToolTip.SetTip(toggle, "Show the " + p.Name + " on the game");
				OverlayPanel panel = p;
				toggle.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (!filling) panel.SetShown(toggle.IsChecked == true); };
				Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("26,*,Auto,Auto"), Margin = new Thickness(0.0, 1.0) };
				g.Children.Add(mark);
				Grid.SetColumn(words, 1);
				g.Children.Add(words);
				Grid.SetColumn(refresh, 2);
				g.Children.Add(refresh);
				Grid.SetColumn(toggle, 3);
				g.Children.Add(toggle);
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
}
