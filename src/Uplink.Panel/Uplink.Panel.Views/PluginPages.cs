using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// The v2.0 Panels / HUD cards (owner's mockup): panels grouped by plugin, a row of cards per plugin, each with its name and
/// switch on top, a sample of the panel, and a short description. The card's left edge is orange when the panel is on, teal
/// when it's off; ⚙ opens that panel's own settings; right-click to refresh it on the game.
/// </summary>
public static class PanelCards
{
	private static readonly IBrush Muted = UiTheme.Brush(0xFFC7C4BAu);
	private static readonly IBrush OnEdge = UiTheme.Brush(0xFFFF7700u);
	private static readonly IBrush OffEdge = UiTheme.Brush(0xFF3DC9D6u);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFE55Fu);
	private static readonly IBrush Rule = UiTheme.Brush(0xFF1B525Cu);
	private static readonly IBrush PreviewBack = UiTheme.Brush(0xFF050C0Du);

	public static Control Build(ShellViewModel shell)
	{
		StackPanel all = new StackPanel { Spacing = 0 };
		var cards = new List<(OverlayPanel Panel, CheckBox Switch, Border Card, TextBlock Name, Button[] Places, TextBlock Rule)>();
		bool filling = false;

		void Make()
		{
			all.Children.Clear();
			cards.Clear();
			var panels = AppLook.Current.PanelOrder(OverlayPanels.All(shell, PanelList.ScreenOf(all)), p => p.Id).ToList();
			var groups = Plugins.Ready.Select(x => x.Id).Prepend(Plugins.Uplink).OrderBy(Plugins.GroupRank)
				.Where(Plugins.On)
				.Select(g => (Plugin: g, Panels: panels.Where(p => Plugins.PluginsOfPanel(p.Id).Contains(g)).ToList()))
				.Where(g => g.Panels.Count > 0).ToList();
			bool first = true;
			foreach (var (plugin, list) in groups)
			{
				StackPanel group = new StackPanel { Spacing = 12, Margin = new Thickness(0, first ? 2 : 14, 0, 14) };
				group.Children.Add(new TextBlock { Text = Plugins.Title(plugin), FontSize = 17, FontWeight = FontWeight.SemiBold, Foreground = UiTheme.Text });
				WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
				foreach (OverlayPanel p in list) row.Children.Add(Card(p));
				group.Children.Add(row);
				if (!first) all.Children.Add(new Border { Height = 1, Background = Rule });
				all.Children.Add(group);
				first = false;
			}
			int hidden = Plugins.Ready.Count(p => !Plugins.On(p.Id));
			if (hidden > 0) all.Children.Add(new TextBlock { Text = "Panels of plugins that are switched off aren't listed: Plugins switches them back on.", FontSize = 12, Foreground = Muted, Margin = new Thickness(0, 4, 0, 0) });
		}

		Control Card(OverlayPanel p)
		{
			string id = p.Id;
			CheckBox toggle = new CheckBox { MinWidth = 0, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(toggle, "Show the " + p.Name + " on the game");
			toggle.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (!filling) { p.SetShown(toggle.IsChecked == true); Fill(); } };
			TextBlock name = new TextBlock { Text = p.Name, FontSize = 13, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
			Control gear = IconButtons.Gear("Settings for the " + p.Name, () => PanelSettingsUi.Show(id, p.Name));
			gear.Margin = new Thickness(0, 0, 4, 0);
			Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto") };
			head.Children.Add(name);
			Grid.SetColumn(gear, 1);
			head.Children.Add(gear);
			Grid.SetColumn(toggle, 2);
			head.Children.Add(toggle);
			// The sample, scaled to fit the card's picture box.
			Control sample = PanelPreview.For(id);
			Border preview = new Border
			{
				Height = 122, CornerRadius = new CornerRadius(4), Background = PreviewBack, ClipToBounds = true,
				Child = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Margin = new Thickness(6), Child = sample }
			};
			TextBlock what = new TextBlock { Text = p.What, FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxLines = 3, TextTrimming = TextTrimming.CharacterEllipsis, Height = 44 };
			// Where it shows: on the game, in the app's In-App Panels sheet, or in a window of its own (v1.4.3).
			Button[] places = PanelPlaces.All.Select(place =>
			{
				Button b = new Button { Content = PanelPlaces.Short(place), FontSize = 11, Padding = new Thickness(8, 2), MinWidth = 0, Margin = new Thickness(0, 0, 4, 0), Tag = place };
				ToolTip.SetTip(b, PanelPlaces.Label(place) + (place == PanelPlaces.App ? " - the In-App Panels sheet beside every page" : place == PanelPlaces.Window ? " - its own window you can move, size and keep on top" : " - drawn over the game"));
				b.Click += (object? _, RoutedEventArgs _) => { PanelPlaces.Set(id, place); if (!p.GetShown()) p.SetShown(true); Fill(); };
				return b;
			}).ToArray();
			StackPanel placeRow = new StackPanel { Orientation = Orientation.Horizontal, IsVisible = !PanelPlaces.GameOnly(id) };
			foreach (Button b in places) placeRow.Children.Add(b);
			TextBlock rule = new TextBlock { FontSize = 11, Foreground = Warn, TextWrapping = TextWrapping.Wrap, IsVisible = false };
			Border card = new Border
			{
				Width = 186, Margin = new Thickness(0, 0, 12, 12), Padding = new Thickness(12, 8, 12, 8),
				Background = UiTheme.Brush(RouteBarLook.PanelArgb), CornerRadius = new CornerRadius(RouteBarLook.Radius),
				BorderThickness = new Thickness(RouteBarLook.Edge, 0, 0, 0),
				Child = new StackPanel { Spacing = 6, Children = { head, preview, what, placeRow, rule } }
			};
			MenuItem refresh = new MenuItem { Header = "Refresh on the Game" };
			refresh.Click += (object? _, RoutedEventArgs _) => OverlayPanels.Refresh(id);
			MenuItem settings = new MenuItem { Header = "Settings…" };
			settings.Click += (object? _, RoutedEventArgs _) => PanelSettingsUi.Show(id, p.Name);
			card.ContextMenu = new ContextMenu { ItemsSource = new object[] { settings, refresh } };
			cards.Add((p, toggle, card, name, places, rule));
			return card;
		}

		void Fill()
		{
			filling = true;
			try
			{
				foreach (var (p, toggle, card, name, places, rule) in cards)
				{
					var (eventRule, by) = shell.Core.PanelRule(p.Id);
					string? effective = PanelPlaces.Effective(p.Id, eventRule);
					string mine = PanelPlaces.Get(p.Id);
					foreach (Button b in places)
					{
						string place = (string)b.Tag!;
						bool chosen = place == mine;
						bool allowed = eventRule == EventPanels.Any || (eventRule == EventPanels.AppOnly && place != PanelPlaces.Game);
						b.Background = chosen ? UiTheme.Brush(0xFF3DC9D6u) : UiTheme.Brush(0xFF0E2226u);
						b.Foreground = chosen ? UiTheme.Brush(0xFF050C0Du) : UiTheme.Text;
						b.Opacity = allowed ? 1 : 0.45;
					}
					rule.Text = by == null || eventRule == EventPanels.Any ? "" : $"🔒 {by}: {EventPanels.RuleLabel(eventRule)}" + (effective != null && effective != mine ? $" - showing {PanelPlaces.Label(effective).ToLowerInvariant()}" : "");
					rule.IsVisible = rule.Text.Length > 0;
					bool on = p.GetShown();
					if (toggle.IsChecked != on) toggle.IsChecked = on;
					string? problem = on ? p.Problem() : null;
					card.BorderBrush = on ? OnEdge : OffEdge;
					string shortName = p.Name.Contains(" · ") ? p.Name[(p.Name.LastIndexOf(" · ", StringComparison.Ordinal) + 3)..] : p.Name;
					name.Text = (problem != null ? "⚠ " : "") + shortName;
					name.Foreground = problem != null ? Warn : UiTheme.Text;
					ToolTip.SetTip(name, p.Name + (problem != null ? " - missing: " + problem : on ? ": on the game" : ": off"));
				}
			}
			finally { filling = false; }
		}

		Action changed = () => Dispatcher.UIThread.Post(() => { Make(); Fill(); });
		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Fill());
		all.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Make(); Fill(); tick.Start(); Plugins.Changed += changed; };
		all.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { tick.Stop(); Plugins.Changed -= changed; };
		return all;
	}
}

/// <summary>
/// The v2.0 Plugins page (owner's mockup): a card per plugin with its logo, its name (the first part in orange), a switch,
/// ⚙ for its settings and ⓘ for what it is. Orange edge when on, teal when off.
/// </summary>
public static class PluginsPage
{
	private static readonly IBrush OnEdge = UiTheme.Brush(0xFFFF7700u);
	private static readonly IBrush OffEdge = UiTheme.Brush(0xFF3DC9D6u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF7700u);
	private static readonly IBrush Muted = UiTheme.Brush(0xFFC7C4BAu);

	/// <param name="openSettings">⚙: opens a plugin's settings (by plugin id).</param>
	public static Control Build(Action<string> openSettings)
	{
		StackPanel page = new StackPanel { Spacing = 16 };
		WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (PluginInfo plugin in Plugins.Ready) row.Children.Add(Card(plugin, openSettings));
		page.Children.Add(row);
		page.Children.Add(new TextBlock
		{
			Text = "Uplink keeps your routes, flight courses, tracks, maps and decks, and runs every event with its own race panels. Plugins are the tools that make things: Co-Driver makes routes, Co-Pilot makes flight courses, Surveyor makes maps of the ground. Switching one off hides its tools and its extra panels; everything you made with it stays, and Uplink still uses it. With only Co-Pilot on, Uplink opens on flight first.",
			FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxWidth = 720, HorizontalAlignment = HorizontalAlignment.Left
		});
		page.Children.Add(PluginFiles());
		return page;
	}

	/// <summary>
	/// Plugin files (v2.0 plugin kit): Add a Plugin… (a .uplink-plugin file from Interstellar eSports), and the plugin files
	/// Uplink found but didn't load, with the reason. Only plugins signed by Interstellar eSports load.
	/// </summary>
	private static Control PluginFiles()
	{
		StackPanel box = new StackPanel { Spacing = 8, MaxWidth = 720, HorizontalAlignment = HorizontalAlignment.Left };
		box.Children.Add(new TextBlock { Text = "Plugin Files", FontSize = 17, FontWeight = FontWeight.SemiBold, Foreground = UiTheme.Text, Margin = new Thickness(0, 6, 0, 0) });
		box.Children.Add(new TextBlock
		{
			Text = "Plugins from Interstellar eSports come as a .uplink-plugin file. Uplink checks Interstellar's signature on every file in it before it loads, and refuses anything changed or unsigned. Plugins only show things: they read the same position and telemetry Uplink reads on this PC, and can't drive the game or a race.",
			FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap
		});
		TextBlock said = new TextBlock { FontSize = 12, Foreground = UiTheme.Text, TextWrapping = TextWrapping.Wrap, IsVisible = false };
		Button add = new Button { Content = "Add a Plugin…", HorizontalAlignment = HorizontalAlignment.Left };
		ToolTip.SetTip(add, "Add a plugin file from Interstellar eSports (.uplink-plugin)");
		add.Click += async (_, _) =>
		{
			if (TopLevel.GetTopLevel(add) is not { } top) return;
			var files = await top.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
			{
				Title = "Add a plugin",
				AllowMultiple = false,
				FileTypeFilter = new[] { new Avalonia.Platform.Storage.FilePickerFileType("Uplink plugin") { Patterns = new[] { "*.uplink-plugin", "*.zip" } } }
			});
			if (files.Count == 0 || files[0].TryGetLocalPath() is not { } path) return;
			var (ok, message) = PluginRuntime.Add(path, AppUpdate.Current.Version == "dev");
			said.Text = message;
			said.Foreground = ok ? UiTheme.Text : UiTheme.Brush(0xFFFF6B5Bu);
			said.IsVisible = true;
		};
		box.Children.Add(add);
		box.Children.Add(said);
		foreach (PluginRuntime.Entry e in PluginRuntime.Entries.Where(e => e.Folder != null && e.Problem != null))
		{
			StackPanel lines = new StackPanel { Spacing = 2 };
			lines.Children.Add(new TextBlock { Text = e.Info.Name + (e.Version.Length > 0 ? " " + e.Version : "") + " · Not Loaded", FontWeight = FontWeight.SemiBold, Foreground = UiTheme.Text });
			lines.Children.Add(new TextBlock { Text = "Not loaded: " + e.Problem + ".", FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
			lines.Children.Add(new TextBlock { Text = e.Folder, FontSize = 11, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
			Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
			g.Children.Add(lines);
			if (e.Added) { Control rm = RemoveButton(e, said); Grid.SetColumn(rm, 1); g.Children.Add(rm); }
			box.Children.Add(new Border
			{
				Padding = new Thickness(12, 8, 12, 8), CornerRadius = new CornerRadius(RouteBarLook.Radius), Background = UiTheme.Brush(RouteBarLook.PanelArgb),
				BorderThickness = new Thickness(RouteBarLook.Edge, 0, 0, 0), BorderBrush = UiTheme.Brush(0xFFFF6B5Bu), Child = g
			});
		}
		return box;
	}

	private static Control RemoveButton(PluginRuntime.Entry e, TextBlock said)
	{
		Button rm = new Button { Content = "Remove", VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(8, 0, 0, 0) };
		ToolTip.SetTip(rm, "Remove " + e.Info.Name + " from this PC (when Uplink next starts)");
		rm.Click += (_, _) => { said.Text = PluginRuntime.MarkRemove(e); said.Foreground = UiTheme.Text; said.IsVisible = true; rm.IsEnabled = false; };
		return rm;
	}

	/// <summary>A plugin file's own settings (IPluginHost.AddSettings), in a small window.</summary>
	private static void ShowOwnSettings(Control from, PluginInfo plugin, Func<Control> settings)
	{
		Window w = new Window
		{
			Title = "Uplink · " + plugin.Name + " Settings", Width = 520, Height = 480, WindowStartupLocation = WindowStartupLocation.CenterOwner,
			Background = UiTheme.Brush(RouteBarLook.PanelArgb),
			Content = new ScrollViewer { Content = new Border { Padding = new Thickness(16), Child = PluginRuntime.Make(settings, plugin.Id) } }
		};
		if (TopLevel.GetTopLevel(from) is Window owner) w.Show(owner); else w.Show();
	}

	private static Avalonia.Media.Imaging.Bitmap? LogoOf(PluginInfo plugin)
	{
		if (!System.IO.Path.IsPathRooted(plugin.Logo)) return AppShell.Brand(plugin.Logo);
		try { return System.IO.File.Exists(plugin.Logo) ? new Avalonia.Media.Imaging.Bitmap(plugin.Logo) : AppShell.Brand("interstellar-mark"); }
		catch (Exception) { return AppShell.Brand("interstellar-mark"); }
	}

	private static Control Card(PluginInfo plugin, Action<string> openSettings)
	{
		Image logo = new Image { Source = LogoOf(plugin), Width = 56, Height = 56 };
		Border logoBox = new Border { CornerRadius = new CornerRadius(6), ClipToBounds = true, Child = logo, VerticalAlignment = VerticalAlignment.Top };
		TextBlock name = new TextBlock { FontFamily = UiFonts.Display, FontSize = 27, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, -4, 0, 0) };
		if (plugin.Lead.Length > 0) name.Inlines!.Add(new Avalonia.Controls.Documents.Run(plugin.Lead) { Foreground = Orange });
		name.Inlines!.Add(new Avalonia.Controls.Documents.Run(plugin.Name[plugin.Lead.Length..]) { Foreground = UiTheme.Text });
		CheckBox toggle = new CheckBox { IsChecked = Plugins.On(plugin.Id), MinWidth = 0, HorizontalAlignment = HorizontalAlignment.Left };
		ToolTip.SetTip(toggle, (Plugins.On(plugin.Id) ? "Switch off " : "Switch on ") + plugin.Name);
		PluginRuntime.Entry? file = PluginRuntime.Entries.FirstOrDefault(e => e.Info.Id == plugin.Id && e.Folder != null);
		Control gear = null!;
		gear = IconButtons.Gear(plugin.Name + " settings", () =>
		{
			if (file != null && PluginRuntime.SettingsOf(plugin.Id) is { } own) ShowOwnSettings(gear, plugin, own);
			else openSettings(plugin.Id);
		});
		Control info = IconButtons.Info(plugin.Name, plugin.About);
		Grid bottom = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Thickness(0, 8, 0, 0) };
		bottom.Children.Add(toggle);
		gear.Margin = new Thickness(0, 0, 6, 0);
		Grid.SetColumn(gear, 1);
		bottom.Children.Add(gear);
		Grid.SetColumn(info, 2);
		bottom.Children.Add(info);
		Border card = new Border
		{
			Width = 204, Margin = new Thickness(0, 0, 16, 16), Padding = new Thickness(12, 8, 12, 8),
			Background = UiTheme.Brush(RouteBarLook.PanelArgb), CornerRadius = new CornerRadius(RouteBarLook.Radius),
			BorderThickness = new Thickness(RouteBarLook.Edge, 0, 0, 0),
			BorderBrush = toggle.IsChecked == true ? OnEdge : OffEdge,
			Child = new StackPanel { Children = { new StackPanel { Orientation = Orientation.Horizontal, Children = { logoBox, name } }, bottom } }
		};
		if (card.Child is StackPanel tools && PluginRuntime.Missing(plugin.Id) is { } missing)
			// Co-Driver, Co-Pilot or Surveyor switched on, but its plugin file isn't here or didn't load: say why.
			tools.Children.Add(new TextBlock { Text = "⚠ " + missing + ".", FontSize = 11, Foreground = UiTheme.Brush(0xFFFF6B5Bu), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) });
		if (file != null && card.Child is StackPanel inside)
		{
			// A plugin file: its version and signer, and Remove for one the racer added.
			inside.Children.Add(new TextBlock { Text = file.Version + (file.Signer != null ? " · Signed by " + file.Signer : ""), FontSize = 11, Foreground = Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) });
			if (file.Added)
			{
				TextBlock said = new TextBlock { FontSize = 11, Foreground = Muted, TextWrapping = TextWrapping.Wrap, IsVisible = false };
				Control rm = RemoveButton(file, said);
				rm.Margin = new Thickness(0, 6, 0, 0);
				inside.Children.Add(rm);
				inside.Children.Add(said);
			}
		}
		toggle.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			bool on = toggle.IsChecked == true;
			card.BorderBrush = on ? OnEdge : OffEdge;
			ToolTip.SetTip(toggle, (on ? "Switch off " : "Switch on ") + plugin.Name);
			Plugins.Set(plugin.Id, on);
		};
		return card;
	}
}
