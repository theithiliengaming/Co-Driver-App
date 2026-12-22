using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Input.Platform;
using Avalonia.Media.Immutable;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race Control: the coordinators' big window.
/// <list type="bullet">
/// <item>Left: Check Server Uplink, storage and clean-up.</item>
/// <item>Middle: the event desk - events, the editor and driver list, the live board, rulings, marshals, staff keys.</item>
/// <item>Right, for the selected event: the live map, the event log, the stream kit (overlay and VDO.Ninja links),
/// checks of each driver's course, and the event's files.</item>
/// </list>
/// </summary>
public sealed class RaceControlWindow : Window
{
	private static RaceControlWindow? _open;

	public RaceControlView View { get; }

	/// <summary>Opens (or brings forward) the pop-out Race Control window.</summary>
	public static void Open(Window owner, IEventDeskSource source)
	{
		if (_open != null && _open.IsVisible)
		{
			_open.Activate();
			return;
		}
		_open = new RaceControlWindow(source);
		_open.Closed += (object? _, EventArgs _) => _open = null;
		_open.Show(owner);
	}

	public RaceControlWindow(IEventDeskSource source, string? select = null)
	{
		Title = "Co-Driver · Race Control";
		Width = 1560.0;
		Height = 960.0;
		MinWidth = 1100.0;
		MinHeight = 720.0;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		WindowMemory.FitToScreen(this);
		View = new RaceControlView(source, select, kitInRightColumn: true);
		View.RacerSideRequested += () => Owner?.Activate();
		Content = View;
	}

	/// <summary>Shows one of the right-hand tabs (0 map, 1 log, 2 stream kit, 3 checks and files).</summary>
	public void ShowTab(int index) => View.ShowTab(index);
}

/// <summary>
/// Race Control's content: in the main window's Race Control page, or in the pop-out window. In the main window the
/// stream kit lives on its own tab (Overlays), so <c>kitInRightColumn</c> is false there and <see cref="KitPanel"/> is placed by the page.
/// </summary>
public sealed class RaceControlView : UserControl
{
	private static readonly IBrush Dim = UiTheme.Brush(0xAAE6E4DEu);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Accent = UiTheme.Brush(0xFFFF8A3Du);
	private static readonly IBrush Panel = UiTheme.Brush(0x10FFFFFFu);
	private static readonly IBrush Line = UiTheme.Brush(0x2DFFFFFFu);
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly IEventDeskSource _source;
	private readonly EventDeskView _desk;
	private readonly StackPanel _uplink = new StackPanel { Spacing = 4.0 };
	private readonly Ellipse _linkDot = new Ellipse { Width = 10.0, Height = 10.0 };
	private readonly TextBlock _linkText = new TextBlock { FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center };
	private readonly StackPanel _storage = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _login = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
	private readonly StackPanel _passBox = new StackPanel { Spacing = 4.0 };
	private readonly Button _ownerButton = new Button { Content = "Owner dashboard…", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center, IsVisible = false };
	private string _passShape = "";
	private readonly TextBlock _myKey = new TextBlock { FontSize = 12.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace") };
	private readonly Canvas _map = new Canvas { Width = 400.0, Height = 400.0, ClipToBounds = true };
	private readonly TextBlock _mapNote = new TextBlock { FontSize = 12.0, Foreground = Dim, TextWrapping = TextWrapping.Wrap };
	private readonly TextBox _obsLink = new TextBox { IsReadOnly = true, Width = 460.0, FontSize = 12.0, Watermark = "pick an event under Events" };
	private readonly StackPanel _log = new StackPanel { Spacing = 2.0 };
	private readonly StackPanel _kit = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _checks = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = Dim };
	private readonly DispatcherTimer _tick;
	private DeskEvent? _event;
	private string _kitFor = "";
	private string _logShape = "";
	private bool _realTime;
	private readonly TextBlock _hereStatus = Note("");
	private bool _mapBusy;

	private readonly bool _kitInRight;

	/// <summary>"Show the racer panel" was pressed.</summary>
	public event Action? RacerSideRequested;

	/// <summary>The selected event changed.</summary>
	public event Action<DeskEvent?>? SelectedChanged;

	/// <summary>The stream kit (overlay and VDO.Ninja links) for the selected event; placed by the host when not in the right column.</summary>
	public Control KitPanel { get; }

	/// <summary>The selected event, for the Overlays tab's heading.</summary>
	public DeskEvent? SelectedEvent => Current;

	private Window? Host => TopLevel.GetTopLevel(this) as Window;

	private IClipboard? Clipboard => TopLevel.GetTopLevel(this)?.Clipboard;

	private IStorageProvider StorageProvider => TopLevel.GetTopLevel(this)!.StorageProvider;

	/// <summary>Check Server Uplink, you, storage: the page's Server &amp; you tab (embedded mode).</summary>
	public Control ServerPanel { get; private set; } = new Border();

	/// <summary>The live map, for the page's Live map tab (embedded mode).</summary>
	public Control MapPanel { get; }

	/// <summary>The event log, for the page's Log tab (embedded mode).</summary>
	public Control LogPanel { get; }

	/// <summary>Course checks and event files, for the page's Checks &amp; files tab (embedded mode).</summary>
	public Control ChecksPanel { get; }

	/// <summary>
	/// <paramref name="kitInRightColumn"/> true: the pop-out window's three columns (server and you | event desk | map, log, stream kit,
	/// checks). False: the main window's page, which shows server and you beside the desk and puts the map, log, checks and
	/// stream kit on its own tabs; the page then starts and stops the updates (<see cref="StartUpdates"/>).
	/// </summary>
	public RaceControlView(IEventDeskSource source, string? select = null, bool kitInRightColumn = true)
	{
		_source = source;
		_kitInRight = kitInRightColumn;
		KitPanel = new ScrollViewer { Content = new Border { Padding = new Thickness(6.0), Child = _kit } };
		// The Live Map (v1.5) fills the tab (square, as big as it fits) and has its stream overlay link for OBS above it.
		StackPanel mapTab = new StackPanel { Spacing = 8.0, Margin = new Thickness(6.0) };
		Button copyObs = new Button { Content = "Copy", FontSize = 12.0, Padding = new Thickness(12.0, 2.0) };
		copyObs.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (Clipboard != null && _obsLink.Text is { Length: > 0 } link) { await Clipboard.SetTextAsync(link); copyObs.Content = "Copied"; DispatcherTimer.RunOnce(() => copyObs.Content = "Copy", TimeSpan.FromSeconds(1.5)); }
		};
		Grid obsRow = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), MaxWidth = 900.0, HorizontalAlignment = HorizontalAlignment.Left };
		TextBlock obsTitle = new TextBlock { Text = "Stream Overlay for OBS", FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 0.0, 8.0, 0.0) };
		_obsLink.Width = double.NaN;
		Grid.SetColumn(_obsLink, 1);
		copyObs.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		Grid.SetColumn(copyObs, 2);
		obsRow.Children.Add(obsTitle);
		obsRow.Children.Add(_obsLink);
		obsRow.Children.Add(copyObs);
		mapTab.Children.Add(obsRow);
		mapTab.Children.Add(new TextBlock { Text = "Add it in OBS as a Browser source, 460 × 500. It shows the course and the drivers on it, and follows the event's broadcast delay.", Foreground = Dim, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		mapTab.Children.Add(new Border { Background = UiTheme.Brush(0x1E000000u), CornerRadius = new CornerRadius(RouteBarLook.Radius), Child = _map, HorizontalAlignment = HorizontalAlignment.Left });
		mapTab.Children.Add(_mapNote);
		ScrollViewer mapScroll = new ScrollViewer { Content = mapTab };
		mapScroll.SizeChanged += (object? _, SizeChangedEventArgs a) =>
		{
			double side = Math.Max(400.0, Math.Min(a.NewSize.Width - 24.0, a.NewSize.Height - 90.0));
			if (Math.Abs(side - _map.Width) > 4.0) { _map.Width = side; _map.Height = side; }
		};
		MapPanel = mapScroll;
		LogPanel = new ScrollViewer { Content = new StackPanel { Margin = new Thickness(6.0), Children = { Note("Every action and every checkpoint the server timed, newest first. The full log is in the event's files."), _log } } };
		ChecksPanel = new ScrollViewer { Content = new Border { Padding = new Thickness(6.0), Child = _checks } };
		_desk = new EventDeskView(source, select, raceControl: true);
		_desk.SelectedChanged += e =>
		{
			_event = e;
			_obsLink.Text = e != null && _source.ServerAddress is { } web ? $"{web.TrimEnd('/')}/overlay/overlay.html?view=map&event={Uri.EscapeDataString(e.Id)}" : "";
			_kitFor = "";
			_logShape = "";
			_checks.Children.Clear();
			_checks.Children.Add(ChecksHead());
			Refresh();
			SelectedChanged?.Invoke(e);
		};

		if (kitInRightColumn)
		{
			Grid grid = new Grid { ColumnDefinitions = new ColumnDefinitions("300,*,440") };
			Border left = Column(LeftColumn());
			Grid.SetColumn(_desk, 1);
			grid.Children.Add(left);
			grid.Children.Add(_desk);
			Border right = Column(RightColumn());
			Grid.SetColumn(right, 2);
			grid.Children.Add(right);
			// A narrower screen: the board gets the room (the server check and "you" are on Race Control ▸ Server & you).
			grid.SizeChanged += (object? _, SizeChangedEventArgs a) =>
			{
				bool narrow = a.NewSize.Width < 1400.0;
				left.IsVisible = !narrow;
				grid.ColumnDefinitions[0].Width = new GridLength(narrow ? 0.0 : 300.0);
				grid.ColumnDefinitions[2].Width = new GridLength(narrow ? 380.0 : 440.0);
			};
			Content = grid;
			ServerPanel = new Border();
		}
		else
		{
			// The main window's page: the board takes the whole width; the server check and "you" have their own tab.
			Content = _desk;
			ServerPanel = new ScrollViewer { Content = new Border { MaxWidth = 520.0, HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(6.0), Child = LeftColumn() } };
		}
		_checks.Children.Add(ChecksHead());
		_tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, async (object? _, EventArgs _) =>
		{
			Refresh();
			await DrawMapAsync();
		});
		if (kitInRightColumn)
		{
			AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => StartUpdates();
			DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => StopUpdates();
		}
		Refresh();
	}

	/// <summary>Refreshes every second (and on every desk change) until <see cref="StopUpdates"/>.</summary>
	public void StartUpdates()
	{
		_source.Changed -= Refresh;
		_source.Changed += Refresh;
		_tick.Start();
		Refresh();
		// Opening Race Control connects with the saved login, whatever the racer mode (v1.1).
		if (ConnectPolicy.ForRaceControl(_source.HasAccount, _source.Connected)) _ = _source.EnsureConnectedAsync();
	}

	public void StopUpdates()
	{
		_tick.Stop();
		_source.Changed -= Refresh;
	}

	private DeskEvent? Current => _event == null ? null : _source.Desk?.Events.FirstOrDefault(e => e.Id == _event.Id) ?? _event;

	// ───────────────────────── left: uplink, storage

	private Control LeftColumn()
	{
		StackPanel p = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0) };
		if (_kitInRight) p.Children.Add(new TextBlock { Text = "Race Control", FontSize = 17.0, FontWeight = FontWeight.Black, Foreground = Accent });
		p.Children.Add(Row(_linkDot, _linkText));
		p.Children.Add(Head("SERVER UPLINK"));
		Button check = new Button { Content = "Check Server Uplink", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
		check.Classes.Add("accent");
		check.Click += async (object? _, RoutedEventArgs _) =>
		{
			check.IsEnabled = false;
			_uplink.Children.Clear();
			_uplink.Children.Add(Note("Checking…"));
			IReadOnlyList<(bool Ok, string Text)> lines = await _source.CheckUplinkAsync();
			_uplink.Children.Clear();
			foreach ((bool ok, string text) in lines)
			{
				_uplink.Children.Add(Row(new TextBlock { Text = ok ? "✓" : "✗", Foreground = ok ? Good : Bad, FontWeight = FontWeight.Bold, Width = 14.0 },
					new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, MaxWidth = 240.0 }));
			}
			check.IsEnabled = true;
		};
		p.Children.Add(check);
		p.Children.Add(_uplink);
		p.Children.Add(Note("Checks the web address, the certificate your login trusts, the live link (port 8883), the round trip and your clock."));
		p.Children.Add(Head("YOU"));
		p.Children.Add(_login);
		p.Children.Add(_myKey);
		Button copyKey = new Button { Content = "Copy my key", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
		copyKey.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (SavedCoordinatorKey.Get() is { } key && Clipboard != null)
			{
				await Clipboard.SetTextAsync(key);
				Say("Your key is copied. Keep it private, like a password.", bad: false);
			}
			else Say("No key saved on this PC yet - unlock with your coordinator key.", bad: true);
		};
		p.Children.Add(copyKey);
		p.Children.Add(Note("Your name and coordinator key sign you in on any PC (moderators and the owner add their passphrase). This Co-Driver remembers your key and name, never the passphrase. Use one PC at a time."));
		p.Children.Add(_passBox);
		_ownerButton.Classes.Add("accent");
		_ownerButton.Click += (object? _, RoutedEventArgs _) => { if (Host is { } w) OwnerDashboardWindow.Open(w, _source); };
		p.Children.Add(_ownerButton);
		p.Children.Add(Head("STORAGE"));
		p.Children.Add(_storage);
		p.Children.Add(Head("RACER SIDE"));
		Button racer = new Button { Content = "Show the racer panel", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
		racer.Click += (object? _, RoutedEventArgs _) => RacerSideRequested?.Invoke();
		p.Children.Add(racer);
		p.Children.Add(_status);
		return new ScrollViewer { Content = p };
	}

	// ───────────────────────── right: map, log, kit, checks

	private TabControl? _tabs;

	/// <summary>Shows one of the right-hand tabs (0 map, 1 log, 2 stream kit, 3 checks and files).</summary>
	public void ShowTab(int index)
	{
		if (_tabs != null) _tabs.SelectedIndex = index;
	}

	private Control RightColumn()
	{
		TabControl tabs = _tabs = new TabControl { Margin = new Thickness(6.0) };
		tabs.Items.Add(new TabItem { FontSize = 13.0, Header = "Live map", Content = MapPanel });
		tabs.Items.Add(new TabItem { FontSize = 13.0, Header = "Log", Content = LogPanel });
		tabs.Items.Add(new TabItem { FontSize = 13.0, Header = "Stream kit", Content = KitPanel });
		tabs.Items.Add(new TabItem { FontSize = 13.0, Header = "Checks & files", Content = ChecksPanel });
		return tabs;
	}

	private void Refresh()
	{
		bool on = _source.Connected;
		_linkDot.Fill = on ? Good : _source.HasAccount ? Warn : Bad;
		_linkText.Text = on ? "Connected to the server" : _source.HasAccount ? "Not connected - Check Server Uplink" : "No login yet - unlock with a coordinator key";
		DrawStorage();
		EventDeskState? me = _source.Desk;
		_login.Text = me == null ? (_source.HasAccount ? "Signed in (connecting…)" : "No login yet")
			: $"{me.Name} · {(me.IsOwner ? "owner" : me.IsLead ? "moderator" : me.IsCoordinator ? "staff" : "racer")}";
		_myKey.Text = SavedCoordinatorKey.Get() is { } saved ? "Key: CO-••••-••••-" + saved[^4..] : "No key saved on this PC";
		_ownerButton.IsVisible = me?.IsOwner == true;
		DrawPassphrase(me);
		_login.Foreground = me?.IsOwner == true ? Accent : UiTheme.Text;
		DeskEvent? e = Current;
		DrawLog(e);
		_hereStatus.Text = OverlaysOnThisPc.Status();
		string kitFor = e == null ? "" : e.Id + e.Entrants.Count + e.BroadcastDelaySeconds + _realTime + OverlaysOnThisPc.On + OverlaysOnThisPc.Address;
		if (e != null && _kitFor != kitFor)
		{
			_kitFor = kitFor;
			DrawKit(e);
		}
		if (e == null)
		{
			_kit.Children.Clear();
			_kit.Children.Add(Note("Pick an event."));
			_kitFor = "";
		}
	}

	/// <summary>Moderators and the owner: set (or change) the passphrase that, with name and key, signs them in on a new PC.</summary>
	private void DrawPassphrase(EventDeskState? me)
	{
		string shape = me == null || !me.IsLead ? "" : me.NeedsPassphrase ? "need" : "have";
		if (shape == _passShape) return;
		_passShape = shape;
		_passBox.Children.Clear();
		if (shape == "") return;
		bool need = shape == "need";
		TextBox old = new TextBox { Watermark = "current passphrase", PasswordChar = '•', IsVisible = !need };
		TextBox fresh = new TextBox { Watermark = "new passphrase (10+ characters)", PasswordChar = '•' };
		TextBox again = new TextBox { Watermark = "the same again", PasswordChar = '•' };
		Button save = new Button { Content = need ? "Set my passphrase" : "Change passphrase", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
		if (need) save.Classes.Add("accent");
		save.Click += async (object? _, RoutedEventArgs _) =>
		{
			if ((fresh.Text ?? "").Length < 10) { Say("A passphrase is at least 10 characters - a few words is easiest.", bad: true); return; }
			if (fresh.Text != again.Text) { Say("The two passphrases don't match.", bad: true); return; }
			EventReply r = await _source.AskAsync(new EventRequest { Action = EventRequest.SetPassphrase, Passphrase = fresh.Text, OldPassphrase = old.Text });
			old.Text = fresh.Text = again.Text = "";
			Say(r.Ok ? r.Detail ?? "Saved." : r.Error ?? "The server said no.", !r.Ok);
		};
		if (need) _passBox.Children.Add(new TextBlock { Text = "Set your passphrase: you will need it, with your name and key, to sign in on a new PC.", Foreground = Warn, TextWrapping = TextWrapping.Wrap, FontSize = 12.0 });
		Control holder = need ? new StackPanel { Spacing = 4.0, Children = { fresh, again, save } }
			: new Expander { Header = "Change my passphrase", Content = new StackPanel { Spacing = 4.0, Children = { old, fresh, again, save } } };
		_passBox.Children.Add(holder);
	}

	private string _storageShape = "";

	private void DrawStorage()
	{
		EventDeskState? desk = _source.Desk;
		long total = desk?.Events.Sum(x => x.FilesBytes) ?? 0;
		string shape = total + "|" + desk?.IsLead;
		if (shape == _storageShape) return;
		_storageShape = shape;
		_storage.Children.Clear();
		_storage.Children.Add(Note($"Logs and driver trails kept on the server for your events: {Size(total)}. Download an event's files (Checks & files), then remove them from the server. Results always stay."));
		if (desk?.IsLead == true)
		{
			Button all = new Button { Content = "Clean up all finished events…", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
			all.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (!await AreYouSure("Remove the logs and driver trails of EVERY finished event from the server? Download any you want to keep first. Results and standings stay.")) return;
				EventReply r = await _source.AskAsync(new EventRequest { Action = EventRequest.PruneAll });
				Say(r.Ok ? r.Detail ?? "Done." : r.Error ?? "The server said no.", !r.Ok);
			};
			_storage.Children.Add(all);
		}
	}

	private void DrawLog(DeskEvent? e)
	{
		string shape = e == null ? "" : e.Id + e.Log.Count + (e.Log.LastOrDefault()?.Utc.Ticks ?? 0);
		if (shape == _logShape) return;
		_logShape = shape;
		_log.Children.Clear();
		if (e == null) return;
		foreach (EventLogLine l in Enumerable.Reverse(e.Log))
		{
			IBrush tone = l.Kind switch
			{
				"checkpoint" or "finish" or "ready" or "go" or "result" => Good,
				"ruling" or "dns" or "unlinked" => Bad,
				"start" or "ready-check" => Accent,
				_ => Dim
			};
			StackPanel line = new StackPanel { Spacing = 0.0, Margin = new Thickness(0.0, 2.0) };
			line.Children.Add(Row(new TextBlock { Text = l.Utc.ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture), FontFamily = Mono, FontSize = 11.0, Foreground = Dim },
				new TextBlock { Text = l.Kind.ToUpperInvariant(), FontSize = 9.5, FontWeight = FontWeight.Bold, Foreground = tone },
				new TextBlock { Text = l.Driver ?? "", FontWeight = FontWeight.SemiBold, FontSize = 12.0 }));
			line.Children.Add(new TextBlock { Text = l.Text + (l.By is { } by && by != "server" && by != l.Driver ? $"  · by {by}" : ""), TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Margin = new Thickness(62.0, 0.0, 0.0, 0.0) });
			_log.Children.Add(line);
		}
	}

	// ───────────────────────── stream kit

	private void DrawKit(DeskEvent e)
	{
		_kit.Children.Clear();
		string? web = _source.ServerAddress;
		if (web == null || e.StreamKey == null || e.VdoPassword == null)
		{
			_kit.Children.Add(Note("The stream kit appears once the event is saved on a server (Save the event again if it was made before this version)."));
			return;
		}
		_kit.Children.Add(Head("OVERLAYS FOR OBS"));
		CheckBox here = new CheckBox { Content = "Make Overlays On This PC", IsChecked = OverlaysOnThisPc.On };
		here.IsCheckedChanged += (object? _, RoutedEventArgs _) => { OverlaysOnThisPc.Set(here.IsChecked == true); Refresh(); };
		_kit.Children.Add(here);
		_kit.Children.Add(Note("For OBS on this PC: Co-Driver takes one feed from the server and runs every overlay itself, so more scenes don't mean more server load. Copy the links again after switching. Keep Co-Driver open while you stream."));
		_kit.Children.Add(_hereStatus);
		string from = OverlaysOnThisPc.Address ?? web;
		CheckBox realTime = new CheckBox { Content = "Real time (adds this event's stream key)", IsChecked = _realTime };
		realTime.IsCheckedChanged += (object? _, RoutedEventArgs _) => { _realTime = realTime.IsChecked == true; Refresh(); };
		_kit.Children.Add(realTime);
		_kit.Children.Add(Note(e.BroadcastDelaySeconds > 0
			? $"Without the key, overlays run {e.BroadcastDelaySeconds} s behind (the event's stream delay). Use real time only if OBS delays the stream at least that much."
			: "This event has no stream delay: overlays are live either way (set one in Edit for stream-sniper protection)."));
		string keyPart = _realTime ? "&key=" + Uri.EscapeDataString(e.StreamKey) : "";
		(string View, string Name, string Size)[] views =
		{
			("tower", "Standings tower", "480×700"), ("stage", "On stage", "560×600"), ("driver", "Driver lower third", "560×200"),
			("next", "Next to start", "560×140"), ("map", "Track map", "460×500"), ("ticker", "Ticker", "1920×60"),
			("results", "Results", "480×700"), ("season", "Season standings", "480×700"), ("clock", "Event clock", "300×120")
		};
		foreach ((string view, string name, string size) in views)
			_kit.Children.Add(LinkRow($"{name} · {size}", $"{from}/overlay/overlay.html?view={view}&event={Uri.EscapeDataString(e.Id)}{keyPart}"));
		_kit.Children.Add(LinkRow("Driver cam scene · 1920×1080 (camera + lower third)", $"{from}/overlay/cam.html?event={Uri.EscapeDataString(e.Id)}&key={Uri.EscapeDataString(e.StreamKey)}"));
		_kit.Children.Add(Note("Add each as a Browser source in OBS (width × height as shown). The driver cam scene follows whoever started last, showing their VDO.Ninja feed with the lower third; add &driver=Name to fix it on one driver. It always uses the stream key, so treat that link as private."));

		_kit.Children.Add(Head("EMBEDS FOR YOUR WEBSITE"));
		_kit.Children.Add(Note("Paste into an Embed HTML box (Wix). They update every 15 seconds to stay light on the server, keep the stream delay and never carry the stream key. Clocks still run every second."));
		foreach ((string view, string name, string size) in views.Where(v => v.View is "tower" or "results" or "season" or "map" or "clock"))
		{
			string[] wh = size.Split('×');
			_kit.Children.Add(LinkRow($"{name} · {size}", $"<iframe src=\"{web}/overlay/overlay.html?view={view}&amp;event={Uri.EscapeDataString(e.Id)}&amp;every=15\" title=\"{name}\" width=\"{wh[0]}\" height=\"{wh[1]}\" style=\"border:0\"></iframe>"));
		}

		_kit.Children.Add(Head("VDO.NINJA · DRIVERS' GAME FEEDS"));
		_kit.Children.Add(Note("Each driver gets their own \"Send my game feed\" link in Co-Driver ▸ Events. They open it, pick the Star Citizen window, and leave it open. You can also send them their link from here."));
		StringBuilder all = new StringBuilder();
		foreach (DeskEntrant d in e.Entrants.Where(x => x.StreamId != null))
		{
			string push = StreamLinks.Push(d.StreamId!, e.VdoPassword, d.Name);
			string view = StreamLinks.View(d.StreamId!, e.VdoPassword);
			all.AppendLine($"{d.Name}: {push}");
			StackPanel row = new StackPanel { Spacing = 2.0 };
			row.Children.Add(Row(new TextBlock { Text = d.Name, FontWeight = FontWeight.SemiBold, Width = 170.0 }, Copy("Their send link", push), Copy("OBS view link", view)));
			_kit.Children.Add(row);
		}
		if (all.Length > 0)
		{
			_kit.Children.Add(Copy("Copy every driver's send link (for Discord DMs)", all.ToString()));
		}
	}

	private Control LinkRow(string label, string url)
	{
		StackPanel p = new StackPanel { Spacing = 2.0, Margin = new Thickness(0.0, 2.0) };
		p.Children.Add(Row(new TextBlock { Text = label, FontSize = 12.0, FontWeight = FontWeight.SemiBold, Width = 300.0 }, Copy("Copy", url)));
		p.Children.Add(new TextBox { Text = url, IsReadOnly = true, FontSize = 11.0, FontFamily = Mono });
		return p;
	}

	private Button Copy(string text, string value)
	{
		Button b = new Button { Content = text, FontSize = 11.0, Padding = new Thickness(8.0, 2.0) };
		b.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (Clipboard != null)
			{
				await Clipboard.SetTextAsync(value);
				Say("Copied.", bad: false);
			}
		};
		return b;
	}

	// ───────────────────────── checks & files

	private Control ChecksHead()
	{
		StackPanel p = new StackPanel { Spacing = 6.0 };
		p.Children.Add(Head("COURSE CHECK"));
		p.Children.Add(Note("Each driver's recorded trail against the course: every checkpoint the server timed, how close they came to it, gaps in the data, impossible jumps, and how far they strayed. Use it to settle a dispute."));
		Button verify = new Button { Content = "Check every driver" };
		verify.Classes.Add("accent");
		verify.Click += async (object? _, RoutedEventArgs _) => await VerifyAsync();
		Button download = new Button { Content = "Download event files…" };
		ToolTip.SetTip(download, "One zip: the event, the full log, each driver's trail (CSV), the course check and the results.");
		download.Click += async (object? _, RoutedEventArgs _) => await DownloadAsync();
		Button prune = new Button { Content = "Remove files from server…" };
		ToolTip.SetTip(prune, "Finished events: deletes the log and trails on the server (download them first). Results stay.");
		prune.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (Current is not { } e) return;
			if (!await AreYouSure($"Remove the log and driver trails of {e.Name} from the server? Download them first if you want to keep them. Results stay.")) return;
			EventReply r = await _source.AskAsync(new EventRequest { Action = EventRequest.Prune, EventId = e.Id });
			Say(r.Ok ? r.Detail ?? "Removed." : r.Error ?? "The server said no.", !r.Ok);
		};
		p.Children.Add(Row(verify, download, prune));
		return p;
	}

	private async Task VerifyAsync()
	{
		if (Current is not { } e) return;
		EventReply r = await _source.AskAsync(new EventRequest { Action = EventRequest.Verify, EventId = e.Id });
		while (_checks.Children.Count > 1) _checks.Children.RemoveAt(1);
		if (!r.Ok || r.Checks == null)
		{
			Say(r.Error ?? "The server said no.", bad: true);
			return;
		}
		foreach (DriverCheck c in r.Checks) _checks.Children.Add(CheckCard(c));
		if (r.Checks.Count == 0) _checks.Children.Add(Note("No linked drivers."));
	}

	private Control CheckCard(DriverCheck c)
	{
		IBrush tone = c.Verdict == "clean" ? Good : c.Verdict == "check" ? Warn : Dim;
		StackPanel p = new StackPanel { Spacing = 4.0 };
		p.Children.Add(Row(new TextBlock { Text = c.Name, FontWeight = FontWeight.Bold }, new TextBlock { Text = c.Verdict.ToUpperInvariant(), Foreground = tone, FontWeight = FontWeight.Bold }, Note(c.State)));
		foreach (CheckpointCheck cp in c.Checkpoints)
		{
			p.Children.Add(Row(new TextBlock { Text = cp.Logged ? "✓" : "✗", Foreground = cp.Logged ? Good : Bad, Width = 14.0 },
				new TextBlock { Text = cp.Name, Width = 170.0, FontSize = 12.0, TextTrimming = TextTrimming.CharacterEllipsis },
				new TextBlock { Text = cp.SplitMs is { } ms ? RacePanel.Clock(ms) : "-", FontFamily = Mono, FontSize = 12.0, Width = 70.0 },
				Note(cp.ClosestM is { } m ? $"closest {(m >= 1000 ? $"{m / 1000:0.0} km" : $"{m:0} m")}" : "no trail")));
		}
		p.Children.Add(Note($"{c.Samples} positions over {RacePanel.Clock((long)(c.CoveredSeconds * 1000), tenths: false)} · longest gap {c.MaxGapSeconds:0.#} s · top speed {c.MaxSpeedKph:0} km/h · up to {c.MaxOffCourseKm:0.0} km off the course line"));
		foreach (string n in c.Notes) p.Children.Add(new TextBlock { Text = "• " + n, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = Warn });
		Border box = RouteBarLook.Panel(tone, 10.0);
		box.Child = p;
		return box;
	}

	private async Task DownloadAsync()
	{
		if (Current is not { } e) return;
		EventReply r = await _source.AskAsync(new EventRequest { Action = EventRequest.Download, EventId = e.Id });
		if (!r.Ok || r.Key == null)
		{
			Say(r.Error ?? "The server said no.", bad: true);
			return;
		}
		byte[]? zip = await _source.GetAsync("/api/event-files/" + r.Key);
		if (zip == null)
		{
			Say("The download failed - try again.", bad: true);
			return;
		}
		string safe = new string(e.Name.Select(ch => char.IsLetterOrDigit(ch) || ch is ' ' or '-' or '_' ? ch : '_').ToArray()).Trim();
		var file = await StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
		{
			Title = "Save the event files",
			SuggestedFileName = $"{safe} {(e.FirstStartUtc ?? DateTime.UtcNow):yyyy-MM-dd}.zip",
			DefaultExtension = "zip"
		});
		if (file == null) return;
		await using (var stream = await file.OpenWriteAsync())
		{
			await stream.WriteAsync(zip);
		}
		Say($"Saved {Size(zip.Length)} to {file.Name}. You can now remove the files from the server.", bad: false);
	}

	// ───────────────────────── live map

	private async Task DrawMapAsync()
	{
		if (_mapBusy || Current is not { } e) return;
		if (e.Phase is EventPhases.Setup)
		{
			_map.Children.Clear();
			_mapNote.Text = "The live map shows the course and the drivers once the ready check is on.";
			return;
		}
		_mapBusy = true;
		try
		{
			byte[]? json = await _source.GetAsync($"/api/broadcast/{Uri.EscapeDataString(e.Id)}?key={Uri.EscapeDataString(e.StreamKey ?? "")}");
			if (json == null)
			{
				_mapNote.Text = "No live data from the server yet.";
				return;
			}
			using JsonDocument doc = JsonDocument.Parse(json);
			DrawMap(doc.RootElement);
		}
		catch (JsonException)
		{
			_mapNote.Text = "The server's live data could not be read.";
		}
		finally
		{
			_mapBusy = false;
		}
	}

	private void DrawMap(JsonElement s)
	{
		_map.Children.Clear();
		List<(string Name, double X, double Y)> path = new List<(string, double, double)>();
		if (s.TryGetProperty("track", out var track) && track.TryGetProperty("path", out var pts))
			foreach (var pt in pts.EnumerateArray()) path.Add((pt.GetProperty("name").GetString() ?? "", pt.GetProperty("x").GetDouble(), pt.GetProperty("y").GetDouble()));
		var drivers = s.TryGetProperty("drivers", out var ds) ? ds.EnumerateArray().ToList() : new List<JsonElement>();
		var placed = drivers.Where(d => d.TryGetProperty("mapX", out var x) && x.ValueKind == JsonValueKind.Number).ToList();
		var all = path.Select(p => (p.X, p.Y)).Concat(placed.Select(d => (d.GetProperty("mapX").GetDouble(), d.GetProperty("mapY").GetDouble()))).ToList();
		if (all.Count == 0)
		{
			_mapNote.Text = "No course on the map yet.";
			return;
		}
		double minX = all.Min(p => p.Item1), maxX = all.Max(p => p.Item1), minY = all.Min(p => p.Item2), maxY = all.Max(p => p.Item2);
		double span = Math.Max(Math.Max(maxX - minX, maxY - minY), 0.5);
		double k = (_map.Width - 60) / span;
		(double, double) Px(double x, double y) => (30 + (x - minX) * k + ((span - (maxX - minX)) * k / 2), 30 + (maxY - y) * k + ((span - (maxY - minY)) * k / 2));
		for (int i = 0; i + 1 < path.Count; i++)
		{
			var (x1, y1) = Px(path[i].X, path[i].Y);
			var (x2, y2) = Px(path[i + 1].X, path[i + 1].Y);
			_map.Children.Add(new Avalonia.Controls.Shapes.Line { StartPoint = new Point(x1, y1), EndPoint = new Point(x2, y2), Stroke = Line, StrokeThickness = 3 });
		}
		foreach (var (name, x, y) in path)
		{
			var (px, py) = Px(x, y);
			Rectangle mark = new Rectangle { Width = 10, Height = 10, Fill = Accent };
			Canvas.SetLeft(mark, px - 5);
			Canvas.SetTop(mark, py - 5);
			_map.Children.Add(mark);
			TextBlock label = new TextBlock { Text = name, FontSize = 9.5, Foreground = Dim };
			Canvas.SetLeft(label, px + 7);
			Canvas.SetTop(label, py - 6);
			_map.Children.Add(label);
		}
		int racing = 0;
		foreach (var d in placed)
		{
			var (px, py) = Px(d.GetProperty("mapX").GetDouble(), d.GetProperty("mapY").GetDouble());
			string state = d.TryGetProperty("state", out var st) ? st.GetString() ?? "" : "";
			if (state == "Racing") racing++;
			Ellipse dot = new Ellipse { Width = 12, Height = 12, Fill = state == "Racing" ? Good : state == "Finished" ? Dim : Warn, Stroke = Brushes.Black, StrokeThickness = 1 };
			Canvas.SetLeft(dot, px - 6);
			Canvas.SetTop(dot, py - 6);
			_map.Children.Add(dot);
			TextBlock label = new TextBlock { Text = d.GetProperty("displayName").GetString(), FontSize = 11.0, FontWeight = FontWeight.SemiBold };
			Canvas.SetLeft(label, px + 8);
			Canvas.SetTop(label, py + 2);
			_map.Children.Add(label);
		}
		_mapNote.Text = $"{racing} on the course · {path.Count} course points · north up, straight lines between checkpoints. Real time (stream key).";
	}

	// ───────────────────────── helpers

	private async Task<bool> AreYouSure(string question)
	{
		Window dialog = new Window { Title = "Co-Driver", Width = 440.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		bool answer = false;
		Button yes = new Button { Content = "Yes" };
		yes.Classes.Add("accent");
		Button no = new Button { Content = "No" };
		yes.Click += (object? _, RoutedEventArgs _) => { answer = true; dialog.Close(); };
		no.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		dialog.Content = new StackPanel { Margin = new Thickness(16.0), Spacing = 12.0, Children = { new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap }, Row(yes, no) } };
		if (Host is not { } host) return false;
		await dialog.ShowDialog(host);
		return answer;
	}

	private void Say(string text, bool bad)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Good;
	}

	private static string Size(long bytes) => bytes >= 1024 * 1024 ? $"{bytes / 1024.0 / 1024.0:0.0} MB" : $"{bytes / 1024.0:0} KB";

	private static Border Column(Control child) => new Border { Background = Panel, BorderBrush = Line, BorderThickness = new Thickness(0.0, 0.0, 1.0, 0.0), Child = child };

	private static TextBlock Head(string text) => new TextBlock { Text = text, FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.85, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };

	private static TextBlock Note(string text) => new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = Dim, VerticalAlignment = VerticalAlignment.Center };

	/// <summary>Controls side by side; they wrap onto the next line rather than run off the window's edge.</summary>
	private static WrapPanel Row(params Control[] items)
	{
		WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in items)
		{
			c.VerticalAlignment = VerticalAlignment.Center;
			c.Margin = new Thickness(c.Margin.Left, c.Margin.Top, c.Margin.Right + 8.0, c.Margin.Bottom + 2.0);
			row.Children.Add(c);
		}
		return row;
	}
}
