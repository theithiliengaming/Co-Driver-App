using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Puts each panel where it belongs (v1.4.3): on the game (its own overlay window, as before), in the app (the In-App Panels
/// sheet), or in a window of its own. The panel's window keeps running and being fed by Co-Driver either way; for the app
/// or a window its content is lifted out of the overlay window (which then stays empty and see-through) and shown there, so
/// it stays live and works the same.
/// </summary>
public static class PanelRouter
{
	private sealed class Hosted
	{
		public required Window Source;
		public required Control Content;
		public string Place = PanelPlaces.Game;
		public PopOutWindow? Pop;
		/// <summary>The content's own Width/Height before it was lifted (NaN: it filled its window).</summary>
		public double OwnW = double.NaN, OwnH = double.NaN;
	}

	private static readonly Dictionary<string, Hosted> _hosted = new(StringComparer.Ordinal);
	private static readonly Dictionary<string, string> _names = new(StringComparer.Ordinal);

	/// <summary>Every panel the app routes (id → name), plugins' panels included: what a custom Telemetry tab can hold.</summary>
	public static IReadOnlyDictionary<string, string> Known => _names;

	/// <summary>The In-App Panels sheet (the shell puts it beside the pages).</summary>
	public static readonly InAppSheet Sheet = new InAppSheet();

	/// <summary>
	/// Once a tick, for every panel window Co-Driver has made (null when none): moves its content to where the racer and
	/// the events in force want it. A window that's hidden (switched off, game not found, blocked) shows as waiting.
	/// </summary>
	public static void Apply(ShellViewModel shell, string id, string name, Window? window)
	{
		_names[id] = name;
		var (rule, by) = shell.Core.PanelRule(id);
		string place = PanelPlaces.Effective(id, rule) ?? PanelPlaces.Game;
		_hosted.TryGetValue(id, out Hosted? h);
		// The overlay window was closed or made again: what we were holding is gone with it.
		if (h != null && (window == null || !ReferenceEquals(h.Source, window)))
		{
			Release(id, h, giveBack: window != null && ReferenceEquals(h.Source, window));
			h = null;
		}
		if (window == null) return;
		if (place == PanelPlaces.Game)
		{
			if (h != null) Release(id, h, giveBack: true);
			if (window.Opacity < 1) window.Opacity = 1;
			return;
		}
		// App or Window: lift the content out and keep the overlay window empty and invisible.
		if (h == null)
		{
			if (window.Content is not Control content) return;
			h = new Hosted { Source = window, Content = content, OwnW = content.Width, OwnH = content.Height };
			Size(window, content);
			window.Content = null;
			_hosted[id] = h;
		}
		else if (window.Content is Control again && !ReferenceEquals(again, h.Content))
		{
			// The window rebuilt its content: take the new one.
			Detach(h);
			h.OwnW = again.Width;
			h.OwnH = again.Height;
			Size(window, again);
			window.Content = null;
			h.Content = again;
			h.Place = "";
		}
		window.Opacity = 0;
		bool live = window.IsVisible;
		string note = by != null && rule != EventPanels.Any ? $"{by}: {EventPanels.RuleLabel(rule)}" : "";
		if (h.Place != place)
		{
			Detach(h);
			h.Place = place;
			if (place == PanelPlaces.App) Sheet.Put(id, name, h.Content);
			else if (PanelPlaces.IsTab(place)) CustomTabSlots.Put(PanelPlaces.TabOf(place), id, name, h.Content);
			else
			{
				h.Pop = new PopOutWindow(id, name, h.Content);
				h.Pop.Show();
			}
		}
		if (place == PanelPlaces.App) Sheet.Status(id, live, note);
		else if (PanelPlaces.IsTab(place)) CustomTabSlots.Status(PanelPlaces.TabOf(place), id, live, note);
		else h.Pop?.Status(live, note);
	}

	/// <summary>
	/// Content that filled its overlay window has no size of its own: give it the window's (so it draws at the same size in
	/// the app or a window, scaled from there).
	/// </summary>
	private static void Size(Window window, Control content)
	{
		double w = window.ClientSize.Width > 1 ? window.ClientSize.Width : window.Width;
		double h = window.ClientSize.Height > 1 ? window.ClientSize.Height : window.Height;
		if (double.IsNaN(content.Width) && w > 1 && !double.IsNaN(w)) content.Width = w;
		if (double.IsNaN(content.Height) && h > 1 && !double.IsNaN(h)) content.Height = h;
		if (double.IsNaN(content.Width) || double.IsNaN(content.Height))
		{
			content.Measure(Avalonia.Size.Infinity);
			if (double.IsNaN(content.Width) && content.DesiredSize.Width > 1) content.Width = content.DesiredSize.Width;
			if (double.IsNaN(content.Height) && content.DesiredSize.Height > 1) content.Height = content.DesiredSize.Height;
		}
	}

	/// <summary>Every panel not listed this tick (its window was closed for good) goes back.</summary>
	public static void Forget(IEnumerable<string> seen)
	{
		foreach (string id in _hosted.Keys.Except(seen).ToList())
			Release(id, _hosted[id], giveBack: false);
	}

	private static void Detach(Hosted h)
	{
		if (h.Place == PanelPlaces.App) Sheet.Take(h.Content);
		if (PanelPlaces.IsTab(h.Place)) CustomTabSlots.Take(h.Content);
		if (h.Pop != null) { h.Pop.Let(); if (!h.Pop.IsClosed) h.Pop.Close(); h.Pop = null; }
		if (h.Content.Parent is Viewbox vb) vb.Child = null;
		else if (h.Content.Parent is ContentControl cc) cc.Content = null;
		else if (h.Content.Parent is Decorator d) d.Child = null;
		else if (h.Content.Parent is Avalonia.Controls.Panel p) p.Children.Remove(h.Content);
	}

	private static void Release(string id, Hosted h, bool giveBack)
	{
		Detach(h);
		h.Place = "";
		_hosted.Remove(id);
		Sheet.Remove(id);
		if (giveBack && h.Source.Content == null)
		{
			h.Content.Width = h.OwnW;
			h.Content.Height = h.OwnH;
			h.Source.Content = h.Content;
		}
		if (giveBack) h.Source.Opacity = 1;
	}
}

/// <summary>
/// The In-App Panels sheet: a column beside the pages with every panel the racer put in the app, live. It shows itself when
/// it holds a panel and folds to a thin strip with ».
/// </summary>
public sealed class InAppSheet : Border
{
	private readonly StackPanel _list = new StackPanel { Spacing = 12 };
	private readonly Dictionary<string, (Border Card, Border Slot, TextBlock Note)> _cards = new(StringComparer.Ordinal);
	private readonly ScrollViewer _scroll;
	private readonly TextBlock _title = new TextBlock { Text = "In-App Panels", FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
	private bool _folded;

	public InAppSheet()
	{
		Width = 340;
		IsVisible = false;
		Background = UiTheme.Brush(0xFF071012u);
		BorderBrush = UiTheme.Brush(0xFF1B525Cu);
		BorderThickness = new Thickness(1, 0, 0, 0);
		Button fold = new Button { Content = "»", Padding = new Thickness(8, 2), FontSize = 13 };
		ToolTip.SetTip(fold, "Fold the sheet away (the panels keep running)");
		fold.Click += (object? _, RoutedEventArgs _) =>
		{
			_folded = !_folded;
			fold.Content = _folded ? "«" : "»";
			Width = _folded ? 34 : 340;
			_title.IsVisible = !_folded;
			_scroll!.IsVisible = !_folded;
		};
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(6, 8, 12, 6) };
		head.Children.Add(fold);
		_title.Margin = new Thickness(8, 0, 0, 0);
		Grid.SetColumn(_title, 1);
		head.Children.Add(_title);
		_scroll = new ScrollViewer { Content = new Border { Padding = new Thickness(12, 0, 12, 12), Child = _list }, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
		DockPanel dock = new DockPanel();
		DockPanel.SetDock(head, Dock.Top);
		dock.Children.Add(head);
		dock.Children.Add(_scroll);
		Child = dock;
	}

	public void Put(string id, string name, Control content)
	{
		if (!_cards.TryGetValue(id, out var c))
		{
			Border slot = new Border { Background = UiTheme.Brush(0xFF050C0Du), CornerRadius = new CornerRadius(4), Padding = new Thickness(6), MinHeight = 40 };
			TextBlock note = new TextBlock { FontSize = 11, Foreground = UiTheme.Brush(0xFFFFE55Fu), TextWrapping = TextWrapping.Wrap, IsVisible = false };
			Button pop = new Button { Content = "⧉", Padding = new Thickness(6, 0), FontSize = 12 };
			ToolTip.SetTip(pop, "Open " + name + " in a window of its own");
			pop.Click += (object? _, RoutedEventArgs _) => PanelPlaces.Set(id, PanelPlaces.Window);
			Button back = new Button { Content = "Game", Padding = new Thickness(6, 0), FontSize = 11 };
			ToolTip.SetTip(back, "Put " + name + " back on the game");
			back.Click += (object? _, RoutedEventArgs _) => PanelPlaces.Set(id, PanelPlaces.Game);
			Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*") };
			head.Children.Add(pop);
			back.Margin = new Thickness(4, 0, 8, 0);
			Grid.SetColumn(back, 1);
			head.Children.Add(back);
			TextBlock title = new TextBlock { Text = name, FontWeight = FontWeight.SemiBold, FontSize = 13, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
			Grid.SetColumn(title, 2);
			head.Children.Add(title);
			Border card = RouteBarLook.Panel(UiTheme.Brush(0xFFFF7700u));
			card.Child = new StackPanel { Spacing = 6, Children = { head, note, slot } };
			c = (card, slot, note);
			_cards[id] = c;
			_list.Children.Add(card);
		}
		c.Slot.Child = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Child = content, HorizontalAlignment = HorizontalAlignment.Center };
		IsVisible = true;
	}

	/// <summary>Lets go of a panel's content (it's moving somewhere else).</summary>
	public void Take(Control content)
	{
		foreach (var (_, (_, slot, _)) in _cards)
			if (slot.Child is Viewbox v && ReferenceEquals(v.Child, content)) { v.Child = null; slot.Child = null; }
	}

	public void Remove(string id)
	{
		if (!_cards.Remove(id, out var c)) return;
		if (c.Slot.Child is Viewbox v) v.Child = null;
		c.Slot.Child = null;
		_list.Children.Remove(c.Card);
		IsVisible = _cards.Count > 0;
	}

	/// <summary>Live or waiting (switched off, game not found), and the event's rule if one applies.</summary>
	public void Status(string id, bool live, string note)
	{
		if (!_cards.TryGetValue(id, out var c)) return;
		c.Slot.Opacity = live ? 1 : 0.35;
		string text = (live ? "" : "Waiting - it shows when Co-Driver has something for it (e.g. the game is found). ") + note;
		c.Note.Text = text.Trim();
		c.Note.IsVisible = c.Note.Text.Length > 0;
	}
}

/// <summary>A panel in a window of its own: a normal window you can move, size (the panel scales) and keep on top.</summary>
public sealed class PopOutWindow : Window
{
	private readonly Viewbox _box;
	private readonly TextBlock _note = new TextBlock { FontSize = 11, Foreground = UiTheme.Brush(0xFFFFE55Fu), TextWrapping = TextWrapping.Wrap, IsVisible = false, Margin = new Thickness(8, 4) };
	private bool _letting;

	public bool IsClosed { get; private set; }

	public PopOutWindow(string id, string name, Control content)
	{
		Title = name + " · Interstellar Uplink";
		Width = 420;
		Height = 300;
		Background = UiTheme.Brush(0xFF050C0Du);
		if (AppShell.Brand("interstellar-mark") is { } icon) Icon = new WindowIcon(icon);
		CheckBox top = new CheckBox { Content = "Keep on Top", IsChecked = false };
		top.IsCheckedChanged += (object? _, RoutedEventArgs _) => Topmost = top.IsChecked == true;
		Button app = new Button { Content = "In the App", Padding = new Thickness(8, 2), FontSize = 11 };
		app.Click += (object? _, RoutedEventArgs _) => PanelPlaces.Set(id, PanelPlaces.App);
		Button game = new Button { Content = "On the Game", Padding = new Thickness(8, 2), FontSize = 11 };
		game.Click += (object? _, RoutedEventArgs _) => PanelPlaces.Set(id, PanelPlaces.Game);
		StackPanel bar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(8, 6), Children = { top, app, game } };
		_box = new Viewbox { Stretch = Stretch.Uniform, Child = content, Margin = new Thickness(8) };
		DockPanel dock = new DockPanel();
		DockPanel.SetDock(bar, Dock.Top);
		DockPanel.SetDock(_note, Dock.Top);
		dock.Children.Add(bar);
		dock.Children.Add(_note);
		dock.Children.Add(_box);
		Content = dock;
		// Closing the window puts the panel back in the app (not lost, not over the game).
		Closing += (object? _, WindowClosingEventArgs _) => { if (!_letting) PanelPlaces.Set(id, PanelPlaces.App); };
		Closed += (object? _, EventArgs _) => IsClosed = true;
	}

	/// <summary>The router is moving the content elsewhere: give it up without changing the place.</summary>
	public void Let()
	{
		_letting = true;
		_box.Child = null;
	}

	public void Status(bool live, string note)
	{
		_box.Opacity = live ? 1 : 0.35;
		_note.Text = ((live ? "" : "Waiting - it shows when Co-Driver has something for it. ") + note).Trim();
		_note.IsVisible = _note.Text.Length > 0;
	}
}
