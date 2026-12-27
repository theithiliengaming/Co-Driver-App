using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// The Race Control page. Event staff (signed in with their coordinator key) get two tabs: Events (the whole Race
/// Control: server check, the event desk, live map, log, checks and files) and Overlays (the stream tools for the
/// selected event), plus a button to pop Race Control out into its own big window. Anyone else sees "Restricted
/// area" with the coordinator sign-in (name + key, and the passphrase for moderators and the owner).
/// </summary>
public sealed class RaceControlPage : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);

	private readonly Window _window;
	private readonly IEventDeskSource _desk;
	private readonly ContentControl _host = new ContentControl();
	private readonly DispatcherTimer _tick;
	private RaceControlView? _control;
	private Control? _staffView;
	private Control? _restricted;
	private bool? _shownAsStaff;
	private PageTabs? _tabs;
	private string? _wantTab;

	/// <summary>Opens one of the staff tabs (events, map, log, checks, overlays) - now, or once signed in.</summary>
	public void SelectTab(string tab)
	{
		_wantTab = tab;
		_tabs?.Select(tab);
	}

	public RaceControlPage(Window window, IEventDeskSource desk)
	{
		_window = window;
		_desk = desk;
		Content = _host;
		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(500.0), DispatcherPriority.Background, (object? _, EventArgs _) => Refresh());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tick.Start(); Refresh(); _control?.StartUpdates(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tick.Stop(); _control?.StopUpdates(); };
		Refresh();
	}

	private void Refresh()
	{
		bool staff = _desk.Desk is { IsCoordinator: true };
		if (staff == _shownAsStaff) return;
		_shownAsStaff = staff;
		_host.Content = staff ? (_staffView ??= StaffView()) : (_restricted ??= Restricted());
		if (staff && _wantTab != null) _tabs?.Select(_wantTab);
	}

	private Control StaffView()
	{
		_control = new RaceControlView(_desk, kitInRightColumn: false);
		_control.StartUpdates();
		_control.RacerSideRequested += () => AppNavigator.Go("race");
		PageTabs tabs = _tabs = new PageTabs();
		Button pop = Ui.Little(new Button { Content = "Pop Out ⧉" });
		ToolTip.SetTip(pop, "Opens Race Control in its own big window - handy on a second monitor.");
		pop.Click += (object? _, RoutedEventArgs _) => RaceControlWindow.Open(_window, _desk);
		// Minimal top: no page title, just a thin tab strip with Pop out at its right end; the board starts right under it.
		tabs.MakeCompact(pop, "Race Control");
		tabs.Add("events", "Events", () => _control!);
		tabs.Add("map", "Live Map", () => Titled(_control!.MapPanel));
		tabs.Add("log", "Log", () => Titled(_control!.LogPanel));
		tabs.Add("checks", "Checks & Files", () => Titled(_control!.ChecksPanel));
		tabs.Add("overlays", "Overlays", OverlaysTab);
		tabs.Add("feed", "Feed Check", () => new FeedCheckView(_desk, () => _control!.SelectedEvent));
		// v1.5: Industry events are a kind of event under Events (+ New Event, or Industry Events); this tab is the library of past events.
		tabs.Add("past", "Past Events", () => new PastEventsPanel(_desk));
		// v2.1: the Track Library - official tracks on the server; staff send routes here and they become tracks for everyone.
		if (_desk is ITrackLibrarySource library) tabs.Add("tracks", "Tracks", () => new RaceControlTracksView(library, _desk));
		tabs.Add("server", "Server & You", () => _control!.ServerPanel);
		// v1.5.2: who is staff - upgrade a racer's account, staff keys, moderators (the owner manages it; others see who's who).
		tabs.Add("staff", "Staff", () => new StaffManagerView(_desk));
		// v1.5.3: the owner's news blast to every racer's Home ▸ News.
		tabs.Add("news", "News", () => new ScrollViewer { Content = new Border { Padding = new Thickness(Ui.S12), Child = new NewsComposer(_desk) } });
		return new Border { Padding = new Thickness(12.0, 8.0, 12.0, 6.0), Child = tabs };
	}

	/// <summary>A tab's panel under a line naming the event it is for.</summary>
	private Control Titled(Control panel)
	{
		TextBlock which = new TextBlock { FontSize = 13.0, FontWeight = FontWeight.SemiBold, Margin = new Thickness(16.0, 6.0, 16.0, 6.0) };
		void Name(DeskEvent? e) => which.Text = e == null ? "Pick an event under Events first." : "For: " + e.Name;
		Name(_control?.SelectedEvent);
		if (_control != null) _control.SelectedChanged += e => Dispatcher.UIThread.Post(() => Name(e));
		Grid g = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
		g.Children.Add(which);
		panel.Margin = new Thickness(8.0, 0.0);
		Grid.SetRow(panel, 1);
		g.Children.Add(panel);
		return g;
	}

	/// <summary>Stream tools for the event picked under Events: the OBS overlays and the drivers' VDO.Ninja links.</summary>
	private Control OverlaysTab()
	{
		TextBlock which = new TextBlock { FontSize = 13.0, FontWeight = FontWeight.SemiBold };
		void Name(DeskEvent? e) => which.Text = e == null ? "Pick an event under Events first." : "For: " + e.Name;
		Name(_control?.SelectedEvent);
		if (_control != null) _control.SelectedChanged += e => Dispatcher.UIThread.Post(() => Name(e));
		StackPanel top = new StackPanel { Spacing = 6.0, Margin = new Thickness(16.0, 6.0, 16.0, 6.0) };
		top.Children.Add(which);
		if (_desk.ServerAddress is { } web)
		{
			top.Children.Add(new SelectableTextBlock { Text = "All overlays, with live previews: " + web + "/overlay/", FontSize = 12.0, Foreground = Muted });
		}
		Grid g = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
		g.Children.Add(top);
		Control kit = _control!.KitPanel;
		kit.Margin = new Thickness(8.0, 0.0);
		Grid.SetRow(kit, 1);
		g.Children.Add(kit);
		return g;
	}

	private Control Restricted()
	{
		Border banner = RouteBarLook.Panel(Orange, 18.0);
		banner.Child = new StackPanel
		{
			Spacing = 6.0,
			Children =
			{
				new TextBlock { Text = "Restricted Area", FontSize = 17.0, FontWeight = FontWeight.Black, Foreground = Orange, LetterSpacing = 1.5 },
				new TextBlock { Text = "Race Control is for event staff: the owner, moderators, staff and marshals. Sign in below with the name you were given and your coordinator key (CO-XXXX-XXXX-XXXX). Moderators and the owner add their passphrase. Keys are handed out by the owner (any role) and by moderators (staff).", TextWrapping = TextWrapping.Wrap, Foreground = Muted }
			}
		};
		EventDeskView signIn = new EventDeskView(_desk, raceControl: true);
		Grid g = new Grid { RowDefinitions = new RowDefinitions("Auto,*"), MaxWidth = 900.0, HorizontalAlignment = HorizontalAlignment.Left };
		banner.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		g.Children.Add(banner);
		Grid.SetRow(signIn, 1);
		g.Children.Add(signIn);
		return AppShell.Page("Race Control", "Events and stream tools for event staff.", g, scroll: false);
	}
}
