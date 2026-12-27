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
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Where HUD panels put on a custom tab live (v1.5.3): one card per (tab, panel), kept between redraws so the panel's live
/// content stays put while the tab is rebuilt or hidden. The panel router puts content in and takes it out.
/// </summary>
public static class CustomTabSlots
{
	private sealed class Slot
	{
		public required Border Card;
		public required Border Body;
		public required TextBlock Note;
	}

	private static readonly Dictionary<string, Slot> _slots = new(StringComparer.Ordinal);

	private static string Key(string tab, string id) => tab + "|" + id;

	/// <summary>The card for a HUD panel on a tab (made the first time); the view adds its own buttons around it.</summary>
	public static Border Card(string tab, string id)
	{
		if (_slots.TryGetValue(Key(tab, id), out Slot? s)) return s.Card;
		Border body = new Border { Background = UiTheme.Brush(0xFF050C0Du), CornerRadius = new CornerRadius(Ui.RadiusInner), Padding = new Thickness(Ui.S6), MinHeight = 60.0 };
		TextBlock note = new TextBlock { FontSize = Ui.TextSmall, Foreground = UiTheme.Brush(0xFFFFE55Fu), TextWrapping = TextWrapping.Wrap };
		Border card = new Border { Child = new StackPanel { Spacing = Ui.S6, Children = { note, body } } };
		s = new Slot { Card = card, Body = body, Note = note };
		_slots[Key(tab, id)] = s;
		Status(tab, id, false, "");
		return card;
	}

	public static void Put(string tab, string id, string name, Control content)
	{
		Card(tab, id);
		_slots[Key(tab, id)].Body.Child = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Child = content, HorizontalAlignment = HorizontalAlignment.Center };
	}

	public static void Take(Control content)
	{
		foreach (Slot s in _slots.Values)
			if (s.Body.Child is Viewbox v && ReferenceEquals(v.Child, content)) { v.Child = null; s.Body.Child = null; }
	}

	public static void Status(string tab, string id, bool live, string note)
	{
		if (!_slots.TryGetValue(Key(tab, id), out Slot? s)) return;
		s.Body.Opacity = live ? 1.0 : 0.35;
		string text = (s.Body.Child == null ? "Waiting - switch it on under Panels / HUD; it shows here when it's running. " : live ? "" : "Waiting - it shows when the app has something for it (e.g. the game is found). ") + note;
		s.Note.Text = text.Trim();
		s.Note.IsVisible = s.Note.Text.Length > 0;
	}
}

/// <summary>
/// One of the racer's own Telemetry tabs (v1.5.3): starts blank; + Add Panel puts telemetry panels (each its own live copy)
/// and HUD panels (moved here, working as on the game) on it, in the order the racer chooses. Event rules apply to every copy:
/// a panel an event doesn't allow is shown blocked, with the event's name.
/// </summary>
public sealed class CustomTabView : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xFFB4AFA1u);
	private readonly string _tabId;
	private readonly ShellViewModel _shell;
	private readonly WrapPanel _board = new WrapPanel { Orientation = Orientation.Horizontal };
	private readonly List<(TelemetryModuleView View, string Id, TextBlock Rule)> _telemetry = new();
	private readonly List<(string Id, TextBlock Rule)> _hud = new();
	private readonly DispatcherTimer _tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
	private readonly TextBox _name = new TextBox { Width = 200.0 };

	public CustomTabView(ShellViewModel shell, string tabId)
	{
		_shell = shell;
		_tabId = tabId;
		_name.Text = CustomTabs.Find(tabId)?.Name ?? "";
		_name.LostFocus += (object? _, RoutedEventArgs _) => { if (_name.Text != CustomTabs.Find(_tabId)?.Name) CustomTabs.Rename(_tabId, _name.Text ?? ""); };
		Button add = Ui.Little(new Button { Content = "+ Add Panel ▾" });
		add.Classes.Add("accent");
		Flyout pick = new Flyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
		// Built when it opens, so it lists every panel the app has now (plugins' panels too) and where each one is.
		pick.Opening += (object? _, EventArgs _) => pick.Content = new ScrollViewer { MaxHeight = 560.0, Content = Picker(pick) };
		add.Flyout = pick;
		Button delete = Ui.Little(new Button { Content = "Delete Tab" });
		bool sure = false;
		delete.Click += (object? _, RoutedEventArgs _) =>
		{
			if (!sure) { sure = true; delete.Content = "Really delete this tab?"; return; }
			CustomTabs.Delete(_tabId);
		};
		StackPanel bar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Margin = new Thickness(Ui.S16, 0.0, Ui.S16, Ui.S12), Children = { add, new TextBlock { Text = "Name", VerticalAlignment = VerticalAlignment.Center, FontSize = Ui.TextNote }, _name, delete } };
		_board.Margin = new Thickness(Ui.S16, 0.0, Ui.S16, Ui.S16);
		Grid root = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
		root.Children.Add(bar);
		ScrollViewer scroll = new ScrollViewer { Content = _board, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
		Grid.SetRow(scroll, 1);
		root.Children.Add(scroll);
		Content = root;
		_tick.Tick += (object? _, EventArgs _) => Refresh();
		Action<string> changed = id => { if (id == _tabId) Dispatcher.UIThread.Post(Build); };
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { CustomTabs.ItemsChanged += changed; Build(); _tick.Start(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { CustomTabs.ItemsChanged -= changed; _tick.Stop(); };
	}

	/// <summary>The + Add Panel list: telemetry panels, then HUD panels (with where each HUD panel is now).</summary>
	/// <summary>Every HUD panel a tab can hold: the app's own, and every plugin's panel the app routes (not telemetry copies).</summary>
	public static List<(string Id, string Name)> HudCatalog() =>
		CustomTabs.HudPanels.Concat(PanelRouter.Known.Where(k => !k.Key.StartsWith("tele-", StringComparison.Ordinal)).Select(k => (k.Key, k.Value)))
			.GroupBy(p => p.Item1).Select(g => g.First()).ToList();

	public static string NameOf(CustomTabItem item) => item.Kind == CustomTabs.Hud
		? HudCatalog().FirstOrDefault(p => p.Id == item.Id).Name ?? item.Id
		: TelemetryPanelsSettings.All.FirstOrDefault(p => p.Id == item.Id)?.Name ?? item.Id;

	private Control Picker(Flyout flyout)
	{
		StackPanel list = new StackPanel { Spacing = Ui.S2, MinWidth = 300.0 };
		void Head(string text, string note)
		{
			list.Children.Add(new TextBlock { Text = text, Classes = { "section" }, Margin = new Thickness(0.0, Ui.S6, 0.0, 0.0) });
			list.Children.Add(new TextBlock { Text = note, FontSize = Ui.TextSmall, Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxWidth = 300.0 });
		}
		Button Item(string label, string tip, Action add)
		{
			Button b = Ui.Little(new Button { Content = label, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Background = Brushes.Transparent });
			ToolTip.SetTip(b, tip);
			b.Click += (object? _, RoutedEventArgs _) => { add(); flyout.Hide(); };
			return b;
		}
		Head("Telemetry", "Each is its own live copy: the same panel can be on several tabs.");
		foreach (TelemetryPanelInfo info in TelemetryPanelsSettings.All)
		{
			string id = info.Id;
			list.Children.Add(Item(info.Name, info.What, () => CustomTabs.Add(_tabId, CustomTabs.Telemetry, id)));
		}
		// HUD panels by plugin (Interstellar Uplink, Co-Driver, Co-Pilot, and any other plugin's panels).
		foreach (var group in HudCatalog().GroupBy(p => Plugins.OfPanel(p.Id)).OrderBy(g => Plugins.GroupRank(g.Key)))
		{
			bool on = Plugins.On(group.Key) || group.Key == Plugins.Uplink;
			Head("HUD Panels · " + Plugins.Title(group.Key), on
				? "In one place at a time: adding one here moves it from the game (or the app, a window, another tab). Removing it puts it back on the game."
				: "This plugin is off (Plugins) - switch it on to use its panels.");
			foreach (var (id, name) in group)
			{
				string pid = id;
				Button b = Item(name, "Now: " + PanelPlaces.Label(PanelPlaces.Get(pid)), () => CustomTabs.Add(_tabId, CustomTabs.Hud, pid));
				b.IsEnabled = on;
				list.Children.Add(b);
			}
		}
		return list;
	}

	private void Build()
	{
		CustomTab? tab = CustomTabs.Find(_tabId);
		foreach (var c in _board.Children.OfType<Border>()) if (c.Child is StackPanel sp) sp.Children.Clear();
		_board.Children.Clear();
		_telemetry.Clear();
		_hud.Clear();
		if (tab == null) return;
		if (tab.Items.Count == 0)
		{
			_board.Children.Add(new TextBlock { Text = "This tab is blank. + Add Panel puts telemetry and HUD panels on it - live, and arranged the way you want.", Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxWidth = 520.0 });
			return;
		}
		for (int i = 0; i < tab.Items.Count; i++)
		{
			CustomTabItem item = tab.Items[i];
			int index = i;
			string name = NameOf(item);
			Button left = Ui.Little(new Button { Content = "◀", Padding = new Thickness(6.0, 0.0) });
			ToolTip.SetTip(left, "Move earlier");
			left.Click += (object? _, RoutedEventArgs _) => CustomTabs.Move(_tabId, index, -1);
			Button right = Ui.Little(new Button { Content = "▶", Padding = new Thickness(6.0, 0.0) });
			ToolTip.SetTip(right, "Move later");
			right.Click += (object? _, RoutedEventArgs _) => CustomTabs.Move(_tabId, index, +1);
			Button remove = Ui.Little(new Button { Content = "✕", Padding = new Thickness(6.0, 0.0) });
			ToolTip.SetTip(remove, item.Kind == CustomTabs.Hud ? "Take it off this tab (it goes back on the game)" : "Take it off this tab");
			remove.Click += (object? _, RoutedEventArgs _) => CustomTabs.Remove(_tabId, item.Kind, item.Id);
			TextBlock rule = new TextBlock { FontSize = Ui.TextSmall, Foreground = UiTheme.Brush(0xFFFF5F6Du), TextWrapping = TextWrapping.Wrap, IsVisible = false };
			Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
			head.Children.Add(new TextBlock { Text = name, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
			StackPanel tools = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S4, Children = { left, right, remove } };
			Grid.SetColumn(tools, 1);
			head.Children.Add(tools);
			StackPanel inside = new StackPanel { Spacing = Ui.S6, Children = { head, rule } };
			if (item.Kind == CustomTabs.Telemetry && TelemetryPanelsSettings.All.FirstOrDefault(p => p.Id == item.Id) is { } info)
			{
				TelemetryModuleView view = new TelemetryModuleView(info, onGame: false);
				Border blocked = new Border { Child = view };
				inside.Children.Add(blocked);
				_telemetry.Add((view, item.Id, rule));
			}
			else
			{
				Border slot = CustomTabSlots.Card(_tabId, item.Id);
				if (slot.Parent is StackPanel old) old.Children.Remove(slot);
				inside.Children.Add(slot);
				_hud.Add((item.Id, rule));
			}
			Border card = RouteBarLook.Panel(UiTheme.Brush(item.Kind == CustomTabs.Hud ? 0xFFFD904Cu : 0xFF3DC9D6u));
			card.Width = item.Kind == CustomTabs.Hud ? 380.0 : (PluginRuntime.Panel(item.Id)?.Width ?? TelemetryModuleView.PanelWidth) + 26.0;
			card.Margin = new Thickness(0.0, 0.0, Ui.S12, Ui.S12);
			card.VerticalAlignment = VerticalAlignment.Top;
			card.Child = inside;
			_board.Children.Add(card);
		}
		Refresh();
	}

	/// <summary>Live telemetry into each copy; and the event rules, on every copy (a blocked panel is hidden, with the reason).</summary>
	private void Refresh()
	{
		TelemetryData d = TelemetryData.From(_shell.Telemetry);
		foreach (var (view, id, ruleText) in _telemetry)
		{
			var (rule, by) = _shell.Core.PanelRule(id);
			bool blocked = rule == EventPanels.None;
			view.IsVisible = !blocked;
			ruleText.Text = blocked ? $"Not allowed by {by ?? "the event"}" : "";
			ruleText.IsVisible = blocked;
			if (!blocked) view.Update(d);
		}
		foreach (var (id, ruleText) in _hud)
		{
			var (rule, by) = _shell.Core.PanelRule(id);
			ruleText.Text = rule == EventPanels.None ? $"Not allowed by {by ?? "the event"} - it's off everywhere until the event ends." : "";
			ruleText.IsVisible = ruleText.Text.Length > 0;
		}
	}
}

/// <summary>Telemetry ▸ Create a Tab: name it, and it's added as a blank tab.</summary>
public sealed class CreateTabView : UserControl
{
	public CreateTabView(Action<string> made)
	{
		TextBox name = new TextBox { Width = 240.0, Watermark = "e.g. Cockpit, Second Screen" };
		TextBlock said = new TextBlock { FontSize = Ui.TextNote, Foreground = UiTheme.Brush(0xFFFFE55Fu), TextWrapping = TextWrapping.Wrap };
		Button create = Ui.Little(new Button { Content = "Create Tab" });
		create.Classes.Add("accent");
		create.Click += (object? _, RoutedEventArgs _) =>
		{
			string? id = CustomTabs.Create(name.Text, out string? problem);
			if (id == null) { said.Text = "Can't: " + problem + "."; return; }
			made(id);
		};
		Border card = RouteBarLook.Panel();
		card.MaxWidth = 640.0;
		card.HorizontalAlignment = HorizontalAlignment.Left;
		card.VerticalAlignment = VerticalAlignment.Top;
		card.Child = new StackPanel
		{
			Spacing = Ui.S8,
			Children =
			{
				new TextBlock { Text = "Create a Tab", Classes = { "section" } },
				new TextBlock { Text = "A blank tab of your own beside Dashboard. Add any telemetry panels and HUD panels to it - they stay live and work as they do on the game - and lay them out how you like, e.g. for a second screen. Event rules still apply to every panel, wherever it is.", TextWrapping = TextWrapping.Wrap, FontSize = Ui.TextNote },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { name, create } },
				said
			}
		};
		Content = new Border { Padding = new Thickness(Ui.S16, 0.0), Child = card };
	}
}
