using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>Lets any view move the main window to a page ("routes", "racecontrol", ...).</summary>
public static class AppNavigator
{
	internal static Action<string, string?>? Handler;

	/// <summary>Goes to a page (and optionally one of its tabs). False when there is no main window shell yet.</summary>
	public static bool Go(string page, string? tab = null)
	{
		if (Handler == null) return false;
		Handler(page, tab);
		return true;
	}
}

/// <summary>
/// The main window's content: a title bar, the menu down the left edge (Home, Race, Panels / HUD, Routes, Maps,
/// Activity, Race Control, Account, Settings) and the page on the right, with a status line along the bottom.
/// Pages are built the first time they are opened and kept. Pages for later phases (Devices, Performance,
/// Plugins) are not listed until they exist.
/// </summary>
public sealed class AppShell : UserControl
{
	private static readonly IBrush RailBack = UiTheme.Brush(0xFF060D0Eu);
	private static readonly IBrush PageBack = UiTheme.Brush(0xFF050C0Du);
	private static readonly IBrush Line = UiTheme.Brush(0x1FCFE9F5u);
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Faint = UiTheme.Brush(0xFF908C80u);
	private static readonly IBrush Selected = UiTheme.Brush(0x33FF7700u);
	private static readonly IBrush SelectedEdge = UiTheme.Brush(0xFFFF7700u);
	/// <summary>Menu icons (owner's icon sheets): gray, orange when the page is open; teal in the light look.</summary>
	private static readonly IBrush RailIcon = UiTheme.Light ? new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromUInt32(0xFF5CE1E6u)) : UiTheme.Brush(0xFFC7C4BAu);
	private static readonly IBrush RailText = UiTheme.Light ? UiTheme.Brush(0xFFE6E4DEu) : UiTheme.Brush(0xFFC7C4BAu);
	private static readonly IBrush Brand2 = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromUInt32(0xFFFF7700u));
	private static readonly IBrush Hover = UiTheme.Brush(0x14CFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF5F6Du);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);

	private readonly Window _window;
	private readonly ShellViewModel _shell;
	private readonly IEventDeskSource _desk;
	/// <summary>v2.1.3: the event desk, for the Touch Deck's race pages.</summary>
	public IEventDeskSource Desk => _desk;
	private readonly StackPanel _rail = new StackPanel { Spacing = 2.0 };
	private readonly StackPanel _railBottom = new StackPanel { Spacing = 2.0 };
	private readonly ContentControl _host = new ContentControl();
	private readonly Dictionary<string, Control> _pages = new Dictionary<string, Control>();
	private readonly Dictionary<string, Border> _items = new Dictionary<string, Border>();
	private readonly Dictionary<string, PageTabs> _tabs = new Dictionary<string, PageTabs>();
	private readonly TextBlock _serverText = new TextBlock { FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, Foreground = Muted };
	private readonly Ellipse _serverDot = new Ellipse { Width = 8.0, Height = 8.0, VerticalAlignment = VerticalAlignment.Center };
	private readonly TextBlock _gameText = new TextBlock { FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, Foreground = Muted };
	private readonly Ellipse _gameDot = new Ellipse { Width = 8.0, Height = 8.0, VerticalAlignment = VerticalAlignment.Center };
	private readonly Ellipse _teleDot = new Ellipse { Width = 8.0, Height = 8.0, VerticalAlignment = VerticalAlignment.Center };
	private readonly TextBlock _teleText = new TextBlock { FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, Foreground = Muted };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
	private readonly Button _dismiss = new Button { Content = "✕", FontSize = 9.5, Padding = new Thickness(6.0, 2.0), IsVisible = false, VerticalAlignment = VerticalAlignment.Center };
	private readonly StackPanel _keys = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12.0, VerticalAlignment = VerticalAlignment.Center };
	private readonly Border _sheet = new Border { IsVisible = false, Background = UiTheme.Brush(0xB3000000u) };
	private readonly DispatcherTimer _tick;
	private string _page = "";
	private string _keysShape = "";
	private string _sheetShape = "";

	public string CurrentPage => _page;

	/// <summary>The Routes page's view, once it has been opened (closing the window asks about its unsaved routes).</summary>
	public RoutesView? RoutesView { get; private set; }

	/// <summary>Previews: a made-up event desk in place of the real server.</summary>
	public static IEventDeskSource? PreviewDesk { get; set; }
	/// <summary>Previews (--page-demo): fill the telemetry panels with the made-up sample frame.</summary>
	public static bool PreviewTelemetrySample { get; set; }

	/// <summary>Previews and --page: the page to open first.</summary>
	public static string StartPage { get; set; } = "home";

	/// <summary>Previews and --page: the tab to open on the first page.</summary>
	public static string? StartTab { get; set; }

	public AppShell(Window window, ShellViewModel shell, IEventDeskSource desk)
	{
		Current = this;
		_window = window;
		_shell = shell;
		_desk = desk;
		_desk.Changed += () => Dispatcher.UIThread.Post(StaffMenu);
		// v2.0.6: the input overlay, when Telemetry ▸ Inputs has it on.
		Dispatcher.UIThread.Post(() => InputOverlay.Attach(shell), DispatcherPriority.Background);
		// News (v1.5.3): staff and event posts come with the desk; the Home badge and Important pop-ups follow the feed.
		NewsFeed.Personal = () => _desk.Desk?.News;
		_desk.Changed += () => Dispatcher.UIThread.Post(NewsFeed.DeskChanged);
		NewsFeed.Changed += () => Dispatcher.UIThread.Post(NewsChanged);
		CustomTabs.ListChanged += () => Dispatcher.UIThread.Post(CustomTabsChanged);
		PanelSettingsUi.Builder = PanelSettingsFor;
		PanelSettingsUi.LockedBy = () => _shell.Core.ConfigLockedBy;
		PanelSettingsUi.OpenMain = id =>
		{
			_window.Show();
			_window.Activate();
			if (id is "party" or "team") Show("teams"); else Show("hud");
		};
		Background = PageBack;

		Grid root = new Grid { RowDefinitions = new RowDefinitions("56,*,30"), ColumnDefinitions = new ColumnDefinitions("78,*,Auto") };
		Control title = TitleBar();
		Grid.SetColumnSpan(title, 3);
		root.Children.Add(title);

		Grid railGrid = new Grid { RowDefinitions = new RowDefinitions("*,Auto"), Margin = new Thickness(6.0, 8.0) };
		railGrid.Children.Add(new ScrollViewer { Content = _rail, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Hidden });
		Grid.SetRow(_railBottom, 1);
		railGrid.Children.Add(_railBottom);
		Border rail = new Border { Background = RailBack, BorderBrush = Line, BorderThickness = new Thickness(0.0, 0.0, 1.0, 0.0), Child = railGrid };
		Grid.SetRow(rail, 1);
		Grid.SetRowSpan(rail, 2);
		root.Children.Add(rail);

		Grid.SetRow(_host, 1);
		Grid.SetColumn(_host, 1);
		root.Children.Add(_host);

		// v1.4.3: panels the racer put "In the App" live here, beside every page.
		if (PanelRouter.Sheet.Parent is Avalonia.Controls.Panel oldParent) oldParent.Children.Remove(PanelRouter.Sheet);
		Grid.SetRow(PanelRouter.Sheet, 1);
		Grid.SetRowSpan(PanelRouter.Sheet, 2);
		Grid.SetColumn(PanelRouter.Sheet, 2);
		root.Children.Add(PanelRouter.Sheet);

		Control status = StatusBar();
		Grid.SetRow(status, 2);
		Grid.SetColumn(status, 1);
		root.Children.Add(status);

		Grid.SetRowSpan(_sheet, 3);
		Grid.SetColumnSpan(_sheet, 3);
		root.Children.Add(_sheet);
		Content = root;

		BuildMenu();
		AddItem(_railBottom, "account", "Account");
		AddItem(_railBottom, "settings", "Settings");
		Plugins.Changed += () => Dispatcher.UIThread.Post(PluginsChanged);
		if (AppFlavour.Current != Plugins.Flavour) { AppFlavour.Set(Plugins.Flavour); FlavourChanged(); }

		AppNavigator.Handler = (page, tab) => Show(page, tab);
		Dispatcher.UIThread.Post(() => Show(StartPage, StartTab), DispatcherPriority.Background);
		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(250.0), DispatcherPriority.Background, (object? _, EventArgs _) => Refresh());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Start();
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
		Show("home");
		Refresh();
	}

	// ───────────────────────── frame

	/// <summary>
	/// After the switch: Maps opens on the face's own tab (Tracks or Flight Course); Race and Panels / HUD are made again so
	/// their order follows (Co-Pilot: flight practice and the Flight HUD first). The first time Co-Pilot is picked, the
	/// Flight HUD and the heading tape are turned on.
	/// </summary>
	private void FlavourChanged()
	{
		BuildMenu();
		if (_tabs.TryGetValue("routes", out PageTabs? routesTabs) && AppLook.Current.FirstTab.TryGetValue("routes", out string? routesTab)) routesTabs.Select(routesTab);
		if (AppLook.Current.TurnOnFlightPanels && !FlightHudSettings.Saved)
		{
			FlightHudSettings.Set(FlightHudSettings.Current with { Shown = true });
			if (!HeadingTapeSettings.Current.Shown) HeadingTapeSettings.Set(HeadingTapeSettings.Current with { Shown = true });
		}
		foreach (string id in new[] { "race", "hud", "home" })
		{
			if (!_pages.Remove(id)) continue;
			_tabs.Remove(id);
			if (_page == id) Show(id, id == "race" ? "practice" : null);
		}
	}

	/// <summary>v2.0: the app's name, for window titles and messages.</summary>
	public const string AppName = "Interstellar Uplink";

	/// <summary>
	/// v2.0 frame (owner's mockup): the Interstellar mark, INTERSTELLAR UPLINK (UPLINK in orange), "Interstellar eSports" and
	/// the version under it; on the right the Server, Game and Telemetry lights, help and the window buttons, with the
	/// GitHub repository link under them.
	/// </summary>
	private Control TitleBar()
	{
		Grid bar = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Background = RailBack };
		// The logo and the two lines line up (owner's mockup): the name's top with the logo's top, the second line's bottom with its bottom.
		StackPanel brand = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12.0, Margin = new Thickness(12.0, 0.0, 16.0, 0.0), VerticalAlignment = VerticalAlignment.Center };
		Image brandLogo = new Image { Source = Mark(), Width = 43.0, Height = 43.0, VerticalAlignment = VerticalAlignment.Center };
		_brandLogo = brandLogo;
		brand.Children.Add(brandLogo);
		TextBlock name = new TextBlock { FontFamily = UiFonts.Display, FontSize = 23.0, LineHeight = 28.0 };
		name.Inlines!.Add(new Avalonia.Controls.Documents.Run("INTERSTELLAR ") { Foreground = UiTheme.Text });
		name.Inlines!.Add(new Avalonia.Controls.Documents.Run("UPLINK") { Foreground = Brand2 });
		Grid sub = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), VerticalAlignment = VerticalAlignment.Bottom };
		sub.Children.Add(new TextBlock { Text = "Interstellar eSports", FontSize = 12.0, FontWeight = FontWeight.SemiBold, Foreground = UiTheme.Text });
		TextBlock version = new TextBlock { Text = AppUpdate.Current.Short, FontSize = 12.0, FontWeight = FontWeight.SemiBold, Foreground = UiTheme.Text, Margin = new Thickness(16, 0, 0, 0) };
		ToolTip.SetTip(version, "Interstellar Uplink " + AppUpdate.Current.Label + " - Settings ▸ About");
		Grid.SetColumn(version, 2);
		sub.Children.Add(version);
		Grid lines = new Grid { RowDefinitions = new RowDefinitions("Auto,Auto"), VerticalAlignment = VerticalAlignment.Center };
		lines.Children.Add(name);
		Grid.SetRow(sub, 1);
		lines.Children.Add(sub);
		brand.Children.Add(lines);
		bar.Children.Add(brand);

		// Right: the lights and window buttons, the repository link under them.
		StackPanel lights = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16.0, VerticalAlignment = VerticalAlignment.Center };
		TextBlock Word(string w) => new TextBlock { Text = w, FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = UiTheme.Text, VerticalAlignment = VerticalAlignment.Center };
		Border serverChip = new Border { Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.Hand), Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { _serverDot, Word("SERVER") } } };
		serverChip.PointerPressed += (object? _, PointerPressedEventArgs e) => { e.Handled = true; Show("settings", "server"); };
		_serverChip = serverChip;
		Border gameChip = new Border { Background = Brushes.Transparent, Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { _gameDot, Word("GAME") } } };
		_gameChip = gameChip;
		Border teleChip = new Border { Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.Hand), Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { _teleDot, Word("TELEMETRY") } } };
		teleChip.PointerPressed += (object? _, PointerPressedEventArgs e) => { e.Handled = true; Show("telemetry"); };
		_teleChip = teleChip;
		lights.Children.Add(serverChip);
		lights.Children.Add(gameChip);
		lights.Children.Add(teleChip);
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0.0, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12.0, 0.0, 0.0, 0.0) };
		buttons.Children.Add(Chrome("?", "Help - which version this is", OpenHelp));
		buttons.Children.Add(Chrome("–", "Minimise", () => _window.WindowState = WindowState.Minimized));
		buttons.Children.Add(Chrome("□", "Maximise", () => _window.WindowState = _window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized));
		Button close = Chrome("✕", "Close", () => _window.Close());
		// Close goes red under the pointer, as in Windows.
		close.PointerEntered += (object? _, PointerEventArgs _) => { close.Background = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromUInt32(0xFFE81123u)); close.Foreground = Brushes.White; };
		close.PointerExited += (object? _, PointerEventArgs _) => { close.Background = Brushes.Transparent; close.ClearValue(Button.ForegroundProperty); };
		buttons.Children.Add(close);
		Control repo = IconButtons.Link("github.com/theithiliengaming/Interstellar-Uplink", "https://github.com/theithiliengaming/Interstellar-Uplink", 9.5);
		repo.HorizontalAlignment = HorizontalAlignment.Right;
		repo.Margin = new Thickness(0, 0, 8, 0);
		StackPanel right = new StackPanel { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 0, 0), Children = { new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Children = { lights, buttons } }, repo } };
		Grid.SetColumn(right, 2);
		bar.Children.Add(right);

		bar.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (e.Source is Button || !e.GetCurrentPoint(_window).Properties.IsLeftButtonPressed) return;
			if (e.ClickCount == 2) _window.WindowState = _window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
			else _window.BeginMoveDrag(e);
		};
		_window.Title = AppName;
		if (Mark() is { } icon) _window.Icon = new WindowIcon(icon);
		return new Border { BorderBrush = UiTheme.Brush(0xFF1B525Cu), BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0), Child = bar };
	}

	private Border? _serverChip, _gameChip, _teleChip;

	/// <summary>A plugin was switched on or off: the look follows (Co-Pilot alone leads with flight), and Panels / HUD is made again.</summary>
	private void PluginsChanged()
	{
		foreach (OverlayPanel p in OverlayPanels.All(_shell, PanelList.ScreenOf(_host)))
			if (!Plugins.PanelOn(p.Id) && p.GetShown()) p.SetShown(false);
		if (AppFlavour.Current != Plugins.Flavour) { AppFlavour.Set(Plugins.Flavour); FlavourChanged(); }
		// v2.0: the making tools on Routes and Maps follow their plugins (Co-Driver, Co-Pilot, Surveyor), so those pages are made again.
		foreach (string page in new[] { "hud", "routes", "maps" })
		{
			if (!_pages.Remove(page)) continue;
			_tabs.Remove(page);
			if (page == "routes") RoutesView = null;
			if (_page == page) Show(page);
		}
	}

	/// <summary>Plugins ▸ ⚙: where each plugin's settings are.</summary>
	private void PluginSettings(string id)
	{
		switch (id)
		{
			case Plugins.CoPilot: Show("routes", "flight"); break;
			case Plugins.Industry: Show("race", "event"); break;
			case Plugins.Surveyor: Show("maps", "ground"); break;
			case Plugins.CoDriver: Show("routes", "myroutes"); break;
			default: Show("hud"); break;
		}
	}

	private static readonly Dictionary<string, Avalonia.Media.Imaging.Bitmap?> _brand = new(StringComparer.Ordinal);

	/// <summary>An image from Brand/ embedded in the app (co-driver-logo, interstellar-rounded, discord-white, made-by-community, invite-racer).</summary>
	public static Avalonia.Media.Imaging.Bitmap? Brand(string name)
	{
		// Light mode: every Interstellar logo is the light-background mark (owner's logo, Dec 2026).
		if (UiTheme.Light && name.StartsWith("interstellar-", StringComparison.Ordinal)) name = "interstellar-mark-light";
		if (_brand.TryGetValue(name, out var have)) return have;
		Avalonia.Media.Imaging.Bitmap? bitmap = null;
		try
		{
			using var stream = typeof(AppShell).Assembly.GetManifestResourceStream("brand/" + name + ".png");
			if (stream != null) bitmap = new Avalonia.Media.Imaging.Bitmap(stream);
		}
		catch (Exception) { }
		_brand[name] = bitmap;
		return bitmap;
	}

	/// <summary>The look's own logo (Co-Driver or Co-Pilot), shown on About.</summary>
	public static Avalonia.Media.Imaging.Bitmap? Logo() => Brand(AppLook.Current.Logo);

	/// <summary>The Interstellar mark: the title bar badge and window icon in both looks (app.ico is the same mark).</summary>
	public static Avalonia.Media.Imaging.Bitmap? Mark() => Brand("interstellar-mark");

	private Image? _brandLogo;

	/// <summary>A caption button the size Windows uses (46 × the title bar's top row), with a normal-size glyph.</summary>
	private static Button Chrome(string text, string tip, Action click)
	{
		Button b = new Button { Content = text, Width = 46.0, Height = 30.0, FontSize = 13.0, Padding = new Thickness(0.0), CornerRadius = new CornerRadius(0), HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, Background = Brushes.Transparent, BorderThickness = new Thickness(0.0) };
		ToolTip.SetTip(b, tip);
		b.Click += (object? _, RoutedEventArgs _) => click();
		return b;
	}

	private void OpenHelp()
	{
		HelpWindow help = new HelpWindow { DataContext = new HelpViewModel(() => _shell.Core.CoreVersion, () => _shell.Core.IsConnected) };
		WindowMemory.Track(help, _shell, RememberedWindow.Help);
		help.Show(_window);
	}

	private Control StatusBar()
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Thickness(16.0, 0.0) };
		g.Children.Add(_status);
		_dismiss.Click += (object? _, RoutedEventArgs _) => _shell.Control.DismissAlertsCommand.Execute(null);
		Grid.SetColumn(_dismiss, 1);
		g.Children.Add(_dismiss);
		Grid.SetColumn(_keys, 2);
		_keys.Margin = new Thickness(16.0, 0.0, 0.0, 0.0);
		g.Children.Add(_keys);
		return new Border { BorderBrush = Line, BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0), Background = RailBack, Child = g };
	}

	/// <summary>Every left-menu item there is: label and icon. Which show, and in what order, is the look's (AppLook.Menu).</summary>
	private static readonly Dictionary<string, string> MenuItems = new()
	{
		["home"] = "Home",
		["telemetry"] = "Telemetry",
		["race"] = "Race",
		["teams"] = "Teams &\nParty",
		["hud"] = "Panels / HUD",
		["maps"] = "Maps",
		["tracks"] = "Tracks",
		["routes"] = "Routes",
		["activity"] = "Activity",
		["racecontrol"] = "Race\nControl",
		["plugins"] = "Plugins"
	};

	/// <summary>v2.0: one menu for Uplink, whichever plugins are on (owner's mockup order).</summary>
	private static readonly string[] MenuOrder = { "home", "telemetry", "race", "teams", "hud", "maps", "tracks", "routes", "activity", "racecontrol", "plugins" };

	/// <summary>The left menu in the look's order (made again when the look changes).</summary>
	private void BuildMenu()
	{
		foreach (string id in MenuItems.Keys) _items.Remove(id);
		_rail.Children.Clear();
		foreach (string id in MenuOrder)
			if (MenuItems.TryGetValue(id, out string? label))
				AddItem(_rail, id, label);
		StaffMenu();
		Highlight();
	}

	/// <summary>
	/// Race Control is only for staff (v1.5.2): its menu item shows for an account that is event staff (owner, moderator, staff
	/// or marshal) and stays hidden for racers. Upgrading someone to staff shows it for them at once (or on their next launch).
	/// Someone with a staff key still reaches the sign-in from Account ▸ Event Staff.
	/// </summary>
	private void StaffMenu()
	{
		if (_items.TryGetValue("racecontrol", out Border? item)) item.IsVisible = _desk?.Desk is { IsCoordinator: true };
	}

	private void AddItem(Avalonia.Controls.Panel into, string id, string label)
	{
		Control glyph = RailIcons.Make(id, RailIcon, 23.0);
		if (id == "home")
		{
			// Unread news (v1.5.3): a small count on Home.
			// The menu can be rebuilt (a look change): take the badge out of the old item first.
			if (_newsBadge.Parent is Avalonia.Controls.Panel old) old.Children.Remove(_newsBadge);
			glyph = new Grid { Children = { glyph, _newsBadge } };
		}
		TextBlock text = new TextBlock { Text = label, FontSize = 9.5, LineHeight = 10.5, Foreground = RailText, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, HorizontalAlignment = HorizontalAlignment.Center };
		Border item = new Border
		{
			CornerRadius = new CornerRadius(RouteBarLook.Radius),
			Padding = new Thickness(2.0, 6.0, 2.0, 4.0),
			Margin = new Thickness(0, 0, 0, 2),
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(3.0, 0.0, 0.0, 0.0),
			BorderBrush = Brushes.Transparent,
			Cursor = new Cursor(StandardCursorType.Hand),
			Child = new StackPanel { Spacing = 4.0, Children = { glyph, text } },
			Tag = (glyph, text)
		};
		ToolTip.SetTip(item, label.Replace("\n", " "));
		item.PointerEntered += (object? _, PointerEventArgs _) => { if (_page != id) item.Background = Hover; };
		item.PointerExited += (object? _, PointerEventArgs _) => { if (_page != id) item.Background = Brushes.Transparent; };
		item.PointerPressed += (object? _, PointerPressedEventArgs e) => { if (e.GetCurrentPoint(item).Properties.IsLeftButtonPressed) Show(id); };
		_items[id] = item;
		into.Children.Add(item);
	}

	private readonly Border _newsBadge = new Border
	{
		IsVisible = false,
		MinWidth = 16.0,
		Height = 16.0,
		CornerRadius = new CornerRadius(4.0),
		Padding = new Thickness(4.0, 0.0),
		Background = UiTheme.Brush(0xFFFD904Cu),
		HorizontalAlignment = HorizontalAlignment.Right,
		VerticalAlignment = VerticalAlignment.Top,
		Margin = new Thickness(0.0, -4.0, 8.0, 0.0),
		Child = new TextBlock { FontSize = 10.0, FontWeight = FontWeight.Bold, Foreground = UiTheme.Brush(0xFF050C0Du), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
	};
	private bool _popUpOpen;

	/// <summary>The unread count on Home, and Important posts opened once by themselves.</summary>
	private void NewsChanged()
	{
		int unread = NewsFeed.Unread;
		_newsBadge.IsVisible = unread > 0;
		if (_newsBadge.Child is TextBlock count) count.Text = unread > 9 ? "9+" : unread.ToString();
		ToolTip.SetTip(_newsBadge, unread > 0 ? $"{unread} new in News" : null);
		if (_popUpOpen || PreviewDesk != null || TopLevel.GetTopLevel(this) is not Window owner || !owner.IsVisible) return;
		List<Uplink.Protocol.NewsPost> pop = NewsFeed.ToPopUp();
		if (pop.Count == 0) return;
		_popUpOpen = true;
		Uplink.Protocol.NewsPost post = pop[0];
		Window sheet = new Window { Title = "Interstellar eSports", Width = 560.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		Button ok = Ui.Little(new Button { Content = "Got It", HorizontalAlignment = HorizontalAlignment.Right });
		ok.Classes.Add("accent");
		ok.Click += (object? _, RoutedEventArgs _) => sheet.Close();
		sheet.Content = new StackPanel { Margin = new Thickness(Ui.SheetInset), Spacing = Ui.S12, Children = { NewsCards.Card(post, unread: true), ok } };
		sheet.Closed += (object? _, EventArgs _) =>
		{
			_popUpOpen = false;
			NewsFeed.MarkRead(new[] { post });
		};
		_ = sheet.ShowDialog(owner);
	}

	/// <summary>Opens a page, and one of its tabs when given.</summary>
	/// <summary>The app's window shell (the Touch Deck's app tabs open pages through it).</summary>
	public static AppShell? Current { get; private set; }

	/// <summary>The page open now.</summary>
	public string OpenPage => _page;

	/// <summary>A page was opened (the Touch Deck lights its tab).</summary>
	public static event Action<string>? PageShown;

	public void Show(string id, string? tab = null)
	{
		// Rule 5 of AppLook: a page this look leaves out of its menu still opens when something links to it.
		if (!_items.ContainsKey(id) && !AppLook.AllPages.Contains(id) && id != "plugins") id = "home";
		if (!_pages.TryGetValue(id, out Control? page))
		{
			page = Build(id);
			_pages[id] = page;
			if (tab == null && AppLook.Current.FirstTab.TryGetValue(id, out string? first)) tab = first;
		}
		_page = id;
		_host.Content = page;
		if (tab != null && _tabs.TryGetValue(id, out PageTabs? strip)) strip.Select(tab);
		if (tab != null && page is RaceControlPage rc) rc.SelectTab(tab);
		if (tab != null && id == "settings") _settingsPick?.Invoke(tab);
		Highlight();
		PageShown?.Invoke(id);
	}

	/// <summary>Marks the open page in the left menu.</summary>
	private void Highlight()
	{
		foreach ((string key, Border item) in _items)
		{
			bool on = key == _page;
			item.Background = on ? Selected : Brushes.Transparent;
			item.BorderBrush = on ? SelectedEdge : Brushes.Transparent;
			(Control glyph, TextBlock text) = ((Control, TextBlock))item.Tag!;
			RailIcons.Paint(glyph, on ? Brand2 : RailIcon);
			text.Foreground = on ? UiTheme.Text : RailText;
			text.FontWeight = on ? FontWeight.SemiBold : FontWeight.Normal;
		}
	}

	private void Refresh()
	{
		CoreLinkViewModel core = _shell.Core;
		bool connected = core.IsConnected;
		bool wanted = _shell.CoreVisible || core.HasKey && SavedCoordinatorKey.Get() != null;
		_serverDot.Fill = connected ? Good : core.IsRejected ? Bad : core.LinkConnecting ? Warn : wanted ? Warn : Faint;
		_serverText.Text = connected ? "Server · connected" : core.IsRejected ? "Server · login refused" : core.LinkConnecting ? "Server · connecting…" : wanted ? "Server · not connected" : "Server · offline";
		if (_serverChip != null) ToolTip.SetTip(_serverChip, _serverText.Text + " - click for Settings ▸ Server");
		var tele = _shell.Telemetry.Status;
		_teleDot.Fill = tele == Uplink.Telemetry.TelemetryStatus.Connected ? (_shell.Telemetry.Fresh(DateTime.UtcNow) != null ? Good : Warn)
			: tele == Uplink.Telemetry.TelemetryStatus.Off ? Faint : tele == Uplink.Telemetry.TelemetryStatus.Connecting ? Brand2 : Bad;
		_teleText.Text = "Telemetry · " + _shell.Telemetry.StatusText;
		if (_teleChip != null) ToolTip.SetTip(_teleChip, _teleText.Text + " - click for Telemetry");
		string game = _shell.Control.GameStatus;
		int cut = game.IndexOf(" - ", StringComparison.Ordinal);
		// The game's own telemetry, when connected (Settings ▸ Telemetry): in menus, loading, in game, paused.
		string? word = Uplink.Telemetry.TelemetryText.GameWord(_shell.Telemetry.Latest, DateTime.UtcNow);
		_gameText.Text = "Game · " + (cut > 0 ? game[..cut] : game) + (word != null ? " · " + word : "");
		ToolTip.SetTip(_gameText, game + (word != null ? "\nGame telemetry: " + word : ""));
		if (_gameChip != null) ToolTip.SetTip(_gameChip, _gameText.Text + (game.Length > 0 ? "\n" + game : ""));
		_gameDot.Fill = _shell.Control.GameStatusBrush;
		_status.Text = _shell.Control.StatusLine;
		ToolTip.SetTip(_status, _shell.Control.StatusFull);
		_status.Foreground = _shell.Control.StatusBrush;
		_dismiss.IsVisible = _shell.Control.HasAlert;
		DrawKeys();
		DrawSheet();
	}

	private void DrawKeys()
	{
		IReadOnlyList<KeyHint> hints = _shell.KeyStrip;
		string shape = string.Join("|", hints.Select(h => h.Key + h.Label));
		if (shape == _keysShape) return;
		_keysShape = shape;
		_keys.Children.Clear();
		foreach (KeyHint h in hints)
		{
			_keys.Children.Add(new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 6.0,
				Children =
				{
					new Border { Background = Hover, CornerRadius = new CornerRadius(4.0), Padding = new Thickness(6.0, 2.0), Child = new TextBlock { Text = h.Key, FontSize = 11.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace") } },
					new TextBlock { Text = h.Label, FontSize = 11.0, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center }
				}
			});
		}
	}

	/// <summary>The confirmation sheet (switching something off mid-session, and the like), over everything.</summary>
	private void DrawSheet()
	{
		bool open = _shell.IsSheetOpen;
		string shape = open ? _shell.SheetTitle + string.Join("|", _shell.SheetPoints) + _shell.SheetConfirm + _shell.IsDisableSheet : "";
		_sheet.IsVisible = open;
		if (shape == _sheetShape) return;
		_sheetShape = shape;
		if (!open) { _sheet.Child = null; return; }
		StackPanel body = new StackPanel { Spacing = 12.0 };
		body.Children.Add(new TextBlock { Text = _shell.SheetTitle, FontSize = 15.5, FontWeight = FontWeight.Bold, Foreground = _shell.IsDisableSheet ? Orange : UiTheme.Text, TextWrapping = TextWrapping.Wrap });
		foreach (string point in _shell.SheetPoints)
			body.Children.Add(new TextBlock { Text = "• " + point, TextWrapping = TextWrapping.Wrap, Foreground = Muted });
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };
		if (_shell.IsDisableSheet)
		{
			Button keep = new Button { Content = "Keep it on" };
			keep.Classes.Add("primary");
			keep.Click += (object? _, RoutedEventArgs _) => _shell.CloseSheetCommand.Execute(null);
			Button off = new Button { Content = _shell.SheetConfirm };
			off.Classes.Add("ghost");
			off.Classes.Add("stop");
			off.Click += (object? _, RoutedEventArgs _) => _shell.ConfirmSheetCommand.Execute(null);
			buttons.Children.Add(keep);
			buttons.Children.Add(off);
		}
		else
		{
			Button cancel = new Button { Content = "Cancel" };
			cancel.Classes.Add("ghost");
			cancel.Click += (object? _, RoutedEventArgs _) => _shell.CloseSheetCommand.Execute(null);
			Button ok = new Button { Content = _shell.SheetConfirm };
			ok.Classes.Add("primary");
			ok.Click += (object? _, RoutedEventArgs _) => _shell.ConfirmSheetCommand.Execute(null);
			buttons.Children.Add(cancel);
			buttons.Children.Add(ok);
		}
		body.Children.Add(buttons);
		Border card = RouteBarLook.Panel(_shell.IsDisableSheet ? Orange : null, 20.0);
		card.Width = 480.0;
		card.HorizontalAlignment = HorizontalAlignment.Center;
		card.VerticalAlignment = VerticalAlignment.Center;
		card.Child = body;
		_sheet.Child = card;
	}

	// ───────────────────────── pages

	private Control Build(string id) => id switch
	{
		"home" => new HomePage(_shell, _desk),
		"race" => RacePage(),
		"teams" => TeamsPartyPage.Build(_shell, _desk),
		"hud" => HudPage(),
		"routes" => RoutesPage(),
		"maps" => MapsPage(),
		"tracks" => TracksPage(),
		"activity" => ActivityPage(),
		"telemetry" => TelemetryPage(),
		"racecontrol" => new RaceControlPage(_window, _desk),
		"account" => AccountPage(),
		"settings" => SettingsPage(),
		"plugins" => Page("Plugins", "Switch on what you use. Each plugin brings its own pages, panels and settings.", PluginsPage.Build(PluginSettings)),
		_ => new TextBlock { Text = id }
	};

	/// <summary>
	/// A page (v2.0): the title big and orange in the display font, its one- or two-line description beside it, an optional
	/// control at the right, a thin line under the header, then the content.
	/// </summary>
	internal static Control Page(string title, string description, Control content, bool scroll = true, Control? headerRight = null)
	{
		Grid g = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Margin = new Thickness(12.0, 12.0, 16.0, 8.0) };
		head.Children.Add(new TextBlock { Text = title, FontFamily = UiFonts.Display, FontSize = 31.0, Foreground = UiTheme.Brush(0xFFFF7700u), VerticalAlignment = VerticalAlignment.Center });
		TextBlock about = new TextBlock { Text = description, FontSize = 12.0, Foreground = UiTheme.Brush(0xFFE6E4DEu), TextWrapping = TextWrapping.Wrap, MaxLines = 2, TextTrimming = TextTrimming.WordEllipsis, MaxWidth = 520, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12.0, 4.0, 12.0, 0.0), IsVisible = description.Length > 0 };
		ToolTip.SetTip(about, description);
		Grid.SetColumn(about, 1);
		head.Children.Add(about);
		if (headerRight != null)
		{
			headerRight.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(headerRight, 2);
			head.Children.Add(headerRight);
		}
		g.Children.Add(new Border { BorderBrush = UiTheme.Brush(0xFF1B525Cu), BorderThickness = new Thickness(0, 0, 0, 1), Margin = new Thickness(12, 0, 12, 0), Child = head });
		Control body = scroll ? new ScrollViewer { Content = new Border { Padding = new Thickness(12.0, 12.0, 16.0, 24.0), Child = content }, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled }
			: new Border { Padding = new Thickness(4.0, 6.0, 4.0, 6.0), Child = content };
		Grid.SetRow(body, 1);
		g.Children.Add(body);
		return g;
	}

	private Control RacePage()
	{
		PageTabs strip = RaceModesPage.Build(_shell, _desk);
		_tabs["race"] = strip;
		strip.Select(RaceModesPage.TabOf(_shell.CurrentMode));
		return Page("Race", "Navigate, practice, race your party, or race an event. Pick the tab, then \"Race this mode\" makes it the one Uplink runs.", strip, scroll: false);
	}

	private Control HudPage()
	{
		SettingsView view = new SettingsView { DataContext = _shell.Settings };
		view.ShowSections(SettingsView.HudSections);

		Button configure = new Button { Content = "Config. Overlay", FontWeight = FontWeight.SemiBold,
			Background = UiTheme.Brush(0xFF3DC9D6u), Foreground = UiTheme.Brush(0xFF050C0Du) };
		ToolTip.SetTip(configure, "Configure Screen Overlay: place, size and group every panel on the game");
		configure.Click += (object? _, RoutedEventArgs _) =>
		{
			if (_shell.Core.ConfigLockedBy is { } ev) return;
			OverlayLayoutWindow.Open(configure, _shell);
		};

		Border panels = RouteBarLook.Panel();
		panels.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		panels.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				PanelList.VehicleSwitch(),
				new TextBlock { Text = "Panels on the Game", Classes = { "section" }, Margin = new Thickness(0, 8, 0, 0) },
				PanelList.Build(_shell, compact: false)
			}
		};

		Border rally = RouteBarLook.Panel();
		rally.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		rally.Child = RallyCardsHud();

		Border navTo = RouteBarLook.Panel();
		navTo.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		navTo.Child = NavToPanel();
		Border screenArea = RouteBarLook.Panel();
		screenArea.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		screenArea.Child = ScreenAreaPanel.Build(_shell, () => PanelList.ScreenOf(screenArea));
		Border routeOverlay = RouteBarLook.Panel();
		routeOverlay.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		routeOverlay.Child = RouteOverlayPanel.Build(_shell);
		CheckBox gears = new CheckBox { Content = "Show a ⚙ on a panel when I point at it after I Alt+Tab out of the game (opens just that panel's settings)", IsChecked = OverlayExtras.Current.PanelGears, Margin = new Thickness(16.0, 0.0, 16.0, 0.0) };
		gears.IsCheckedChanged += (object? _, RoutedEventArgs _) => OverlayExtras.Set(OverlayExtras.Current with { PanelGears = gears.IsChecked == true });

		Border tripCard = RouteBarLook.Panel();
		tripCard.Child = TripMeterHud();
		Border speedoCard = RouteBarLook.Panel();
		speedoCard.Child = SpeedoHud();
		StackPanel trip = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 0.0, 16.0, 0.0), Children = { tripCard, speedoCard } };

		Border heading = RouteBarLook.Panel();
		heading.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		heading.Child = RouteSettingsPanels.Live(a => HeadingTapeSettings.Changed += a, a => HeadingTapeSettings.Changed -= a,
			() => (HeadingTapeSettings.Current.Shown, HeadingTapeSettings.Current.Width, HeadingTapeSettings.Current.Scale, HeadingTapeSettings.Current.SpanDeg), HeadingTapeHud);

		Border lockNote = RouteBarLook.Panel(Orange, 12.0);
		lockNote.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		lockNote.Child = new TextBlock { Text = "During an event, the event's own settings decide what may be shown (for example blind checkpoints, or transponder events). Anything an event locks is marked here while you are linked to it.", TextWrapping = TextWrapping.Wrap, Foreground = Muted, FontSize = 12.0 };

		// Ready for an event: the panels and their settings are locked until ready is off or the run is done.
		Border readyLock = RouteBarLook.Panel(Orange, 12.0);
		readyLock.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		TextBlock readyLockText = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0, FontWeight = FontWeight.SemiBold };
		readyLock.Child = readyLockText;
		Button bringOn = new Button { Content = "Bring all panels onto my screen" };
		ToolTip.SetTip(bringOn, "Moves any panel that's off the edge of your screen (or the game's window) back on, keeping its size");
		bringOn.Click += (object? _, RoutedEventArgs _) =>
		{
			int moved = OverlayPanels.BringOnScreen(_shell, PanelList.ScreenOf(bringOn));
			bringOn.Content = moved == 0 ? "Every panel is on the screen ✓" : $"{moved} brought back on ✓";
		};
		gears.Margin = new Thickness(0);
		StackPanel gearsRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16.0, Margin = new Thickness(16.0, 0.0, 16.0, 0.0), Children = { gears, bringOn } };
		Border flight = RouteBarLook.Panel();
		flight.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		flight.Child = FlightHudLive();
		// The section order is the look's (AppLook.HudSections): Co-Pilot puts the flight panels first.
		StackPanel top = new StackPanel { Spacing = 12.0 };
		// Long sections fold (click the title), so what you use stays near the top.
		foreach (Border card in new[] { screenArea, flight, heading, routeOverlay, navTo, tripCard, speedoCard, rally })
			Fold.Card("hud." + (card.Child is StackPanel { Children.Count: > 0 } sp && sp.Children[0] is TextBlock t ? t.Text : card.GetHashCode().ToString()), card);
		foreach (Control section in AppLook.InOrder(AppLook.Current.HudSections, new (string, Control)[]
		{
			("gears", gearsRow), ("screen", screenArea), ("flight", flight), ("heading", heading),
			("route", routeOverlay), ("navto", navTo), ("trip", trip), ("rally", rally), ("lock", lockNote)
		}))
			top.Children.Add(section);
		view.Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		// v2.0: the cards by plugin come first; every other setting is under Overlay Settings (each card's ⚙ opens its own).
		Control cards = PanelCards.Build(_shell);
		cards.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		StackPanel overlaySettings = new StackPanel { Spacing = 12.0, Children = { top, view } };
		Control more = Fold.Section("hud.overlay-settings", "Overlay Settings", false, false, overlaySettings);
		more.Margin = new Thickness(16.0, 16.0, 16.0, 0.0);
		StackPanel settingsPart = new StackPanel { Children = { cards, more } };
		// v2.1: the panels' look on the game (Instruments: dark glass in a color theme; or Classic) and the theme, the same
		// theme the telemetry panels use.
		ComboBox panelLook = new ComboBox { Items = { "Instruments", "Classic" }, SelectedIndex = OverlayExtras.Current.PanelLook == "classic" ? 1 : 0, MinWidth = 130 };
		ToolTip.SetTip(panelLook, "How the Co-Driver and Co-Pilot panels look on the game. Instruments: dark glass in the theme's colors, the same panels and ideas. The turn plates never change.");
		panelLook.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			string want = panelLook.SelectedIndex == 1 ? "classic" : "instruments";
			if (want != OverlayExtras.Current.PanelLook) OverlayExtras.Set(OverlayExtras.Current with { PanelLook = want });
		};
		ComboBox panelTheme = new ComboBox { MinWidth = 130 };
		foreach (TelemetryTheme t in TelemetryTheme.All) panelTheme.Items.Add(new ComboBoxItem { Content = t.Name, Tag = t.Name, [ToolTip.TipProperty] = t.Like });
		panelTheme.SelectedIndex = Math.Max(0, TelemetryTheme.All.ToList().FindIndex(t => t.Name == TelemetryTheme.Current.Name));
		panelTheme.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (panelTheme.SelectedItem is ComboBoxItem { Tag: string name } && name != TelemetryPanelsSettings.Current.Theme)
				TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current with { Theme = name });
		};
		ToolTip.SetTip(panelTheme, "The colors for the Instruments look: shared with the telemetry panels.");
		StackPanel lookRow = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			Margin = new Thickness(16.0, 0.0, 16.0, 0.0),
			Children = { new TextBlock { Text = "Look", VerticalAlignment = VerticalAlignment.Center }, panelLook, new TextBlock { Text = "Theme", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) }, panelTheme }
		};
		Border deckCard = RouteBarLook.Panel();
		deckCard.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		deckCard.Child = TouchDeckPanel.Build(deckCard);
		Fold.Card("hud.Touch Deck", deckCard);
		// v2.1.2: the Side Bar - panels in one bar that swaps between a vehicle list and an on-foot list.
		Border sideCard = RouteBarLook.Panel();
		sideCard.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
		sideCard.Child = SideBarPanel.Build(sideCard);
		Fold.Card("hud.Side Bar", sideCard);
		StackPanel all = new StackPanel { Spacing = 12.0, Children = { readyLock, lookRow, sideCard, deckCard, settingsPart } };
		void PaintLock()
		{
			string? by = _shell.Core.ConfigLockedBy;
			readyLock.IsVisible = by != null;
			readyLockText.Text = by == null ? "" : $"LOCKED - you're ready for {by}. Panels and their settings can't be changed until you turn ready off or your run is done.";
			settingsPart.IsEnabled = by == null;
			configure.IsEnabled = by == null;
		}
		PaintLock();
		DispatcherTimer lockTick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
		lockTick.Tick += (object? _, EventArgs _) => PaintLock();
		all.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => lockTick.Start();
		all.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => lockTick.Stop();
		ScrollViewer scroller = new ScrollViewer { Content = all, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
		StackPanel right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12.0, Children =
		{
			new TextBlock { Text = "Fully configure your\nentire overlay here", FontSize = 11.0, TextAlignment = TextAlignment.Right, Foreground = UiTheme.Brush(0xFFE6E4DEu), VerticalAlignment = VerticalAlignment.Center },
			configure
		} };
		return Page("Panels / HUD", "Choose what panels are shown over the game.\nRace Control may decide which overlays are allowed for certain events.", scroller, scroll: false, headerRight: right);
	}

	/// <summary>One panel's settings on their own (the gear on the panel over the game): the same controls as Panels / HUD.</summary>
	private Control? PanelSettingsFor(string id)
	{
		Control? Section(string title)
		{
			SettingsView v = new SettingsView { DataContext = _shell.Settings };
			v.ShowSections(title);
			return v;
		}
		Border Card(Control c)
		{
			Border b = RouteBarLook.Panel();
			b.Margin = new Thickness(16.0, 0.0, 16.0, 0.0);
			b.Child = c;
			return b;
		}
		return id switch
		{
			"hud" => Section("Game HUD"),
			"overlay" => new StackPanel { Spacing = 12, Children = { Card(RouteOverlayPanel.Build(_shell)), Section("Game Overlay")! } },
			"routebar" or "position" or "notes" or "turn" => new StackPanel { Spacing = 12, Children = { Card(RouteOverlayPanel.Build(_shell)), Section("Routes")! } },
			"navmap" => new StackPanel { Spacing = 12, Children = { Card(RouteOverlayPanel.Build(_shell)), Section("Nav Map")!, Card(NavToPanel()) } },
			"racepanel" => Section("Race Panel"),
			"rallycards" => Card(RallyCardsHud()),
			"tripmeter" => Card(TripMeterHud()),
			"speedo" => Card(SpeedoHud()),
			"flighthud" => Card(FlightHudLive()),
			_ when PluginRuntime.Panel(id) is { } plugin => plugin.Settings != null ? Card(PluginRuntime.Make(plugin.Settings, id))
				: PluginRuntime.SettingsOf(PluginRuntime.PluginOfPanel(id)!) is { } own ? Card(PluginRuntime.Make(own, id)) : null,
			_ when id.StartsWith("tele-", StringComparison.Ordinal) => new TelemetryPanel(_shell.Telemetry, openTab: () => Show("telemetry", "dashboard")),
			"heading" => Card(RouteSettingsPanels.Live(a => HeadingTapeSettings.Changed += a, a => HeadingTapeSettings.Changed -= a,
				() => (HeadingTapeSettings.Current.Shown, HeadingTapeSettings.Current.Width, HeadingTapeSettings.Current.Scale, HeadingTapeSettings.Current.SpanDeg), HeadingTapeHud)),
			_ => null
		};
	}

	/// <summary>
	/// Which route the Nav Map (and the overlay and route bar) shows - the same choice as Routes ▸ While driving, here so
	/// the Nav Map's ⚙ can change it. Route Map layers are for looking and comparing; they don't change this.
	/// </summary>
	private Control NavMapRoutePanel()
	{
		ComboBox pick = new ComboBox { MinWidth = 300.0, MaxDropDownHeight = 420 };
		bool filling = false;
		void Fill()
		{
			filling = true;
			try
			{
				pick.Items.Clear();
				pick.Items.Add(new ComboBoxItem { Content = "No route on the game", Tag = null });
				foreach (Uplink.Navigation.RouteLayer r in _shell.Routes.All)
					pick.Items.Add(new ComboBoxItem { Content = $"{r.Name}  ·  {Uplink.Navigation.RouteBodies.Where(r)}{r.Points.Count} points", Tag = r.Id });
				pick.SelectedItem = pick.Items.OfType<ComboBoxItem>().FirstOrDefault(i => Equals(i.Tag, _shell.Routes.ActiveId)) ?? pick.Items[0];
			}
			finally { filling = false; }
		}
		Fill();
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (filling || pick.SelectedItem is not ComboBoxItem item) return;
			RoutesView.PutOnGame(_shell.Routes, item.Tag as Guid?);
		};
		Action changed = () => Dispatcher.UIThread.Post(() => { if (!pick.IsDropDownOpen) Fill(); });
		pick.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _shell.Routes.Changed += changed;
		pick.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _shell.Routes.Changed -= changed;
		return new StackPanel
		{
			Spacing = 8,
			Children =
			{
				new TextBlock { Text = "Route on the Game", Classes = { "section" } },
				new TextBlock { Text = "The route the Nav Map, the overlay markers and the route bar show (the same choice as Routes ▸ While driving). Layers in Maps ▸ Route Map are for looking and comparing - use Underlay below to put one under the Nav Map.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				pick
			}
		};
	}

	/// <summary>Nav to: a straight line on the Nav Map to a route point or a party member. The bar on the game, and the same pick here.</summary>
	private Control NavToPanel()
	{
		CheckBox bar = new CheckBox { Content = "Show the Nav to bar above the Nav Map", IsChecked = OverlayExtras.Current.NavToBar };
		bar.IsCheckedChanged += (object? _, RoutedEventArgs _) => OverlayExtras.Set(OverlayExtras.Current with { NavToBar = bar.IsChecked == true });
		ComboBox pick = NavToChoices.Combo(_shell);
		return new StackPanel
		{
			Spacing = 8,
			Children =
			{
				new TextBlock { Text = "Nav To", Classes = { "section" } },
				new TextBlock { Text = "Pick any point of the route on the game or of your other routes on this moon or planet, or a party member nearby: the Nav Map draws a straight line to it with the distance. The bar puts the same pick on the game.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				bar,
				pick
			}
		};
	}

	private static CheckBox FollowCameraToggle()
	{
		CheckBox c = new CheckBox { Content = "Follow the camera (turns the moment you do; off: the direction you're traveling, which lags a little)", IsChecked = HeadingTapeSettings.Current.FollowCamera };
		c.IsCheckedChanged += (object? _, RoutedEventArgs _) => HeadingTapeSettings.Set(HeadingTapeSettings.Current with { FollowCamera = c.IsChecked == true });
		return c;
	}

	private static CheckBox MarkersToggle()
	{
		CheckBox c = new CheckBox { Content = "Show the route's points on the tape, at their bearing (the next one marked)", IsChecked = OverlayExtras.Current.HeadingMarkers };
		c.IsCheckedChanged += (object? _, RoutedEventArgs _) => OverlayExtras.Set(OverlayExtras.Current with { HeadingMarkers = c.IsChecked == true });
		return c;
	}

	private Control FlightHudLive() => RouteSettingsPanels.Live(a => FlightHudSettings.Changed += a, a => FlightHudSettings.Changed -= a,
		() => (FlightHudSettings.Current.Shown, FlightHudSettings.Current.Scale, FlightHudSettings.Current.Opacity, FlightHudSettings.Current.RestartKey, FlightHudSettings.Current.AutoRearm, FlightHudSettings.Current.ShowGates, FlightHudSettings.Current.ShowLimits), FlightHudHud);

	/// <summary>Panels / HUD ▸ Flight HUD (Co-Pilot): on/off, size, opacity, the restart key, re-arm after the finish.</summary>
	private Control FlightHudHud()
	{
		FlightHudSettings s = FlightHudSettings.Current;
		CheckBox shown = new CheckBox { Content = "Show the Flight HUD on the game", IsChecked = s.Shown };
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => FlightHudSettings.Set(FlightHudSettings.Current with { Shown = shown.IsChecked == true });
		CheckBox rearm = new CheckBox { Content = "After the finish, arm the course again by itself (10 s later)", IsChecked = s.AutoRearm };
		rearm.IsCheckedChanged += (object? _, RoutedEventArgs _) => FlightHudSettings.Set(FlightHudSettings.Current with { AutoRearm = rearm.IsChecked == true });
		CheckBox gates = new CheckBox { Content = "Show the gates on the game (sphere gates as circles facing you, plane gates as their frames; the next one in orange)", IsChecked = s.ShowGates };
		ToolTip.SetTip(gates, "Drawn on the game overlay for the course armed in Race ▸ Practice (or the last one armed). Timing still uses the real spheres and planes.");
		gates.IsCheckedChanged += (object? _, RoutedEventArgs _) => FlightHudSettings.Set(FlightHudSettings.Current with { ShowGates = gates.IsChecked == true });
		CheckBox limitsShown = new CheckBox { Content = "Show ceilings and floors too (dashed red circles at their height)", IsChecked = s.ShowLimits };
		limitsShown.IsCheckedChanged += (object? _, RoutedEventArgs _) => FlightHudSettings.Set(FlightHudSettings.Current with { ShowLimits = limitsShown.IsChecked == true });
		(Slider, TextBlock) SliderRow(double min, double max, double value, Action<double> set)
		{
			Slider sl = new Slider { Minimum = min, Maximum = max, Value = value, Width = 260 };
			TextBlock t = new TextBlock { Text = $"{value:0}%", VerticalAlignment = VerticalAlignment.Center, Width = 70 };
			sl.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) => { t.Text = $"{e.NewValue:0}%"; set(e.NewValue); };
			return (sl, t);
		}
		var (size, sizeText) = SliderRow(60, 300, s.Scale * 100, v => FlightHudSettings.Set(FlightHudSettings.Current with { Scale = Math.Round(v) / 100.0 }));
		var (opacity, opacityText) = SliderRow(30, 100, s.Opacity * 100, v => FlightHudSettings.Set(FlightHudSettings.Current with { Opacity = Math.Round(v) / 100.0 }));
		StackPanel Row(string label, params Control[] items)
		{
			StackPanel r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
			r.Children.Add(new TextBlock { Text = label, Width = 70, VerticalAlignment = VerticalAlignment.Center });
			foreach (Control c in items) r.Children.Add(c);
			return r;
		}
		TextBlock keyStatus = new TextBlock { Foreground = Muted, FontSize = 11.0, TextWrapping = TextWrapping.Wrap };
		(bool, string?) SetKey(string key)
		{
			string normal = "";
			if (key.Length > 0 && !Uplink.Navigation.RouteHotkeys.TryNormalise(key, out normal, out string? problem)) return (false, problem);
			FlightHudSettings.Set(FlightHudSettings.Current with { RestartKey = normal });
			return (true, null);
		}
		Button practice = new Button { Content = "Fly a course: Race ▸ Practice" };
		practice.Click += (object? _, RoutedEventArgs _) => Show("race", "practice");
		return new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Flight HUD", Classes = { "section" } },
				new TextBlock { Text = "For ship racing (Co-Pilot). With a flight course armed in Race ▸ Practice: the clock, the next gate (how far, how much higher or lower, which way to turn), your split against your best at each gate, and TOO HIGH / TOO LOW when you go past a ceiling or floor (amber when you're within 50 m of one). Without a course it shows your altitude and heading. On the game: drag to move, Ctrl + wheel for size, right-click to restart the course.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				shown,
				rearm,
				gates,
				limitsShown,
				Row("Size", size, sizeText),
				Row("Opacity", opacity, opacityText),
				RouteSettingsPanels.KeyRow("Restart course", () => FlightHudSettings.Current.RestartKey, SetKey, keyStatus),
				keyStatus,
				practice
			}
		};
	}

	/// <summary>Panels / HUD ▸ Heading tape: on/off, width, size, how many degrees it shows, opacity.</summary>
	private Control HeadingTapeHud()
	{
		HeadingTapeSettings s = HeadingTapeSettings.Current;
		CheckBox shown = new CheckBox { Content = "Show the heading tape on the game", IsChecked = s.Shown };
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => HeadingTapeSettings.Set(HeadingTapeSettings.Current with { Shown = shown.IsChecked == true });
		(Slider, TextBlock) SliderRow(double min, double max, double value, string format, Action<double> set)
		{
			Slider sl = new Slider { Minimum = min, Maximum = max, Value = value, Width = 260 };
			TextBlock t = new TextBlock { Text = string.Format(format, value), VerticalAlignment = VerticalAlignment.Center, Width = 70 };
			sl.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) => { t.Text = string.Format(format, e.NewValue); set(e.NewValue); };
			return (sl, t);
		}
		var (width, widthText) = SliderRow(240, 2400, s.Width, "{0:0} px", v => HeadingTapeSettings.Set(HeadingTapeSettings.Current with { Width = Math.Round(v / 10) * 10 }));
		var (size, sizeText) = SliderRow(60, 300, s.Scale * 100, "{0:0}%", v => HeadingTapeSettings.Set(HeadingTapeSettings.Current with { Scale = Math.Round(v) / 100.0 }));
		var (opacity, opacityText) = SliderRow(30, 100, s.Opacity * 100, "{0:0}%", v => HeadingTapeSettings.Set(HeadingTapeSettings.Current with { Opacity = Math.Round(v) / 100.0 }));
		ComboBox span = new ComboBox { MinWidth = 120 };
		foreach (double d in HeadingTapeSettings.Spans) span.Items.Add(new ComboBoxItem { Content = $"{d:0}°" });
		span.SelectedIndex = Array.IndexOf(HeadingTapeSettings.Spans, s.SpanDeg);
		span.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (span.SelectedIndex >= 0) HeadingTapeSettings.Set(HeadingTapeSettings.Current with { SpanDeg = HeadingTapeSettings.Spans[span.SelectedIndex] }); };
		StackPanel Row(string label, params Control[] items)
		{
			StackPanel r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
			r.Children.Add(new TextBlock { Text = label, Width = 70, VerticalAlignment = VerticalAlignment.Center });
			foreach (Control c in items) r.Children.Add(c);
			return r;
		}
		return new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Heading Tape", Classes = { "section" } },
				new TextBlock { Text = "A wide compass strip like the game's, but bigger and always there - ground vehicles lose the game's heading. It follows your direction of travel on a moon or planet (the camera's when you stand still). Put it across the top; on the game, drag to move, Ctrl + wheel for size, Shift + wheel for width.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				shown,
				MarkersToggle(),
				FollowCameraToggle(),
				Row("Width", width, widthText),
				Row("Size", size, sizeText),
				Row("Shows", span, new TextBlock { Text = "from edge to edge", VerticalAlignment = VerticalAlignment.Center, Foreground = Muted }),
				Row("Opacity", opacity, opacityText)
			}
		};
	}

	/// <summary>Panels / HUD ▸ Trip meter: on/off, the two trips with Reset, size, opacity and reset keys.</summary>
	/// <summary>Panels / HUD ▸ Speedometer: on the game or not, units, the dial's top speed, see-through.</summary>
	private Control SpeedoHud()
	{
		SpeedometerSettings s = SpeedometerSettings.Current;
		CheckBox shown = new CheckBox { Content = "Show the speedometer on the game", IsChecked = s.Shown };
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => SpeedometerSettings.Set(SpeedometerSettings.Current with { Shown = shown.IsChecked == true });
		ComboBox units = new ComboBox { Width = 120, ItemsSource = new[] { "km/h", "mph", "m/s" }, SelectedIndex = s.Units switch { "mph" => 1, "ms" => 2, _ => 0 } };
		units.SelectionChanged += (object? _, SelectionChangedEventArgs _) => SpeedometerSettings.Set(SpeedometerSettings.Current with { Units = units.SelectedIndex switch { 1 => "mph", 2 => "ms", _ => "kmh" } });
		double[] tops = { 0, 100, 200, 300, 500, 1000, 1500, 3000 };
		ComboBox top = new ComboBox { Width = 120, ItemsSource = tops.Select(t => t == 0 ? "Grows with me" : t.ToString("0") + " km/h").ToList(), SelectedIndex = Math.Max(0, Array.IndexOf(tops, s.TopKmh)) };
		ToolTip.SetTip(top, "The dial's top speed. Grows with me: it starts at 100 km/h and steps up as you go faster (ground and ship speeds).");
		top.SelectionChanged += (object? _, SelectionChangedEventArgs _) => SpeedometerSettings.Set(SpeedometerSettings.Current with { TopKmh = tops[Math.Max(0, top.SelectedIndex)] });
		Slider opacity = new Slider { Minimum = 30, Maximum = 100, Value = s.Opacity * 100, Width = 200 };
		opacity.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) => SpeedometerSettings.Set(SpeedometerSettings.Current with { Opacity = Math.Round(e.NewValue / 100.0, 2) });
		SpeedoDial preview = new SpeedoDial { Width = 150, Height = 150, SpeedMs = 87 / 3.6, TopKmh = 200, Units = s.Units, Note = "sample" };
		Action changed = () => Dispatcher.UIThread.Post(() => { preview.Units = SpeedometerSettings.Current.Units; preview.TopKmh = SpeedReading.DialTop(SpeedometerSettings.Current.TopKmh, 87); preview.InvalidateVisual(); });
		preview.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => SpeedometerSettings.Changed += changed;
		preview.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => SpeedometerSettings.Changed -= changed;
		static Control Line(Control box, string label) => new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { box, new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center } } };
		return new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "Speedometer", Classes = { "section" } }, new Grid
		{
			ColumnDefinitions = new ColumnDefinitions("Auto,*"),
			Children =
			{
				preview,
				Place(new StackPanel
				{
					Spacing = 8.0,
					Margin = new Thickness(16, 0, 0, 0),
					Children =
					{
						new TextBlock { Text = "A round speedometer for the game, in the Interstellar colors. It uses the game's own speed when game telemetry sends it (Settings ▸ Telemetry), and otherwise works it out from your position. Drag it to move; Ctrl + wheel to resize.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
						shown,
						Line(units, "Units"),
						Line(top, "Dial top"),
						Line(opacity, "See-through")
					}
				}, 1)
			}
		} } };
	}

	private static Control Place(Control c, int column)
	{
		Grid.SetColumn(c, column);
		return c;
	}

	private Control TripMeterHud()
	{
		TripMeterSettings s = TripMeterSettings.Current;
		CheckBox shown = new CheckBox { Content = "Show the trip meter on the game", IsChecked = s.Shown };
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => TripMeterSettings.Set(TripMeterSettings.Current with { Shown = shown.IsChecked == true });
		TextBlock a = new TextBlock { Width = 90, VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeight.Bold };
		TextBlock b = new TextBlock { Width = 90, VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeight.Bold };
		void ShowTrips() { a.Text = TripMeter.Format(TripMeterSettings.Current.TripAKm); b.Text = TripMeter.Format(TripMeterSettings.Current.TripBKm); }
		ShowTrips();
		Action changed = () => Dispatcher.UIThread.Post(ShowTrips);
		Button resetA = new Button { Content = "Reset A" };
		resetA.Click += (object? _, RoutedEventArgs _) => TripMeter.ResetA();
		Button resetB = new Button { Content = "Reset B" };
		resetB.Click += (object? _, RoutedEventArgs _) => TripMeter.ResetB();
		Slider opacity = new Slider { Minimum = 30, Maximum = 100, Value = s.Opacity * 100, Width = 260 };
		TextBlock opacityText = new TextBlock { Text = $"{s.Opacity * 100:0}%", VerticalAlignment = VerticalAlignment.Center, Width = 60 };
		opacity.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) =>
		{
			opacityText.Text = $"{e.NewValue:0}%";
			TripMeterSettings.Set(TripMeterSettings.Current with { Opacity = Math.Round(e.NewValue / 100.0, 2) });
		};
		TextBlock keyStatus = new TextBlock { Foreground = Muted, FontSize = 11.0, TextWrapping = TextWrapping.Wrap };
		(bool, string?) SetTripKey(string key, bool forA, bool both = false)
		{
			string normal = "";
			if (key.Length > 0 && !Uplink.Navigation.RouteHotkeys.TryNormalise(key, out normal, out string? problem)) return (false, problem);
			TripMeterSettings.Set(both ? TripMeterSettings.Current with { ResetBothKey = normal } : forA ? TripMeterSettings.Current with { ResetAKey = normal } : TripMeterSettings.Current with { ResetBKey = normal });
			return (true, null);
		}
		StackPanel Row(string label, params Control[] items)
		{
			StackPanel r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
			r.Children.Add(new TextBlock { Text = label, Width = 70, VerticalAlignment = VerticalAlignment.Center });
			foreach (Control c in items) r.Children.Add(c);
			return r;
		}
		StackPanel panel = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Trip Meter", Classes = { "section" } },
				new TextBlock { Text = "Like a rally car's trip computer: Trip A and Trip B count the distance you drive (from the position Uplink reads, on a moon or planet), and each resets to 0 when you like. It shows no route or race data, so events can allow it even when blind or transponder. On the game: drag to move, Ctrl + wheel to resize, right-click a trip to reset it.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				shown,
				Row("Trip A", a, resetA),
				Row("Trip B", b, resetB),
				Row("Opacity", opacity, opacityText),
				RouteSettingsPanels.KeyRow("Reset Trip A", () => TripMeterSettings.Current.ResetAKey, k => SetTripKey(k, forA: true), keyStatus),
				RouteSettingsPanels.KeyRow("Reset Trip B", () => TripMeterSettings.Current.ResetBKey, k => SetTripKey(k, forA: false), keyStatus),
				RouteSettingsPanels.KeyRow("Reset both", () => TripMeterSettings.Current.ResetBothKey, k => SetTripKey(k, forA: false, both: true), keyStatus),
				keyStatus
			}
		};
		panel.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { TripMeterSettings.Changed += changed; ShowTrips(); };
		panel.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => TripMeterSettings.Changed -= changed;
		return panel;
	}

	/// <summary>Panels / HUD ▸ Rally Cards: the window on the game (on/off, size, opacity, keys).</summary>
	private Control RallyCardsHud() => RouteSettingsPanels.Live(
		a => RallyCards.RallyCardsSettings.Changed += a, a => RallyCards.RallyCardsSettings.Changed -= a,
		() => (RallyCards.RallyCardsSettings.Current.WindowShown, RallyCards.RallyCardsSettings.Current.WindowSize),
		RallyCardsHudPanel);

	private Control RallyCardsHudPanel()
	{
		RallyCards.RallyCardsSettings s = RallyCards.RallyCardsSettings.Current;
		CheckBox shown = new CheckBox { Content = "Show the Rally Cards window on the game", IsChecked = s.WindowShown };
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { WindowShown = shown.IsChecked == true });
		Slider size = new Slider { Minimum = 160, Maximum = 960, Value = s.WindowSize, Width = 260 };
		TextBlock sizeText = new TextBlock { Text = $"{s.WindowSize:0} px", VerticalAlignment = VerticalAlignment.Center, Width = 60 };
		size.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
		{
			if (e.Property != Avalonia.Controls.Primitives.RangeBase.ValueProperty) return;
			sizeText.Text = $"{size.Value:0} px";
			RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { WindowSize = Math.Round(size.Value) });
		};
		Slider opacity = new Slider { Minimum = 30, Maximum = 100, Value = s.Opacity * 100, Width = 260 };
		TextBlock opacityText = new TextBlock { Text = $"{s.Opacity * 100:0}%", VerticalAlignment = VerticalAlignment.Center, Width = 60 };
		opacity.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
		{
			if (e.Property != Avalonia.Controls.Primitives.RangeBase.ValueProperty) return;
			opacityText.Text = $"{opacity.Value:0}%";
			RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { Opacity = Math.Round(opacity.Value / 100.0, 2) });
		};
		TextBlock keyStatus = new TextBlock { Foreground = Muted, FontSize = 11.0, TextWrapping = TextWrapping.Wrap };
		Control keys = new StackPanel
		{
			Spacing = 4.0,
			Children =
			{
				RouteSettingsPanels.KeyRow("Next card", () => RallyCards.RallyCardsSettings.Current.NextKey, k => RallyDeckEditor.SetKey(k, (r, n) => r with { NextKey = n }), keyStatus),
				RouteSettingsPanels.KeyRow("Previous card", () => RallyCards.RallyCardsSettings.Current.PreviousKey, k => RallyDeckEditor.SetKey(k, (r, n) => r with { PreviousKey = n }), keyStatus),
				RouteSettingsPanels.KeyRow("First card", () => RallyCards.RallyCardsSettings.Current.FirstKey, k => RallyDeckEditor.SetKey(k, (r, n) => r with { FirstKey = n }), keyStatus),
				keyStatus
			}
		};
		Button decks = new Button { Content = "Edit my decks (Routes ▸ Rally Cards)" };
		decks.Click += (object? _, RoutedEventArgs _) => Show("routes", "rallycards");
		StackPanel Row(string label, Control a, Control b) => new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = label, Width = 70, VerticalAlignment = VerticalAlignment.Center }, a, b } };
		CheckBox next = new CheckBox { Content = "Show the next card, small, over a corner of the current one", IsChecked = s.NextPreview };
		next.IsCheckedChanged += (object? _, RoutedEventArgs _) => RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { NextPreview = next.IsChecked == true });
		Slider nextSize = new Slider { Minimum = 20, Maximum = 50, Value = s.NextPreviewSize * 100, Width = 200 };
		TextBlock nextSizeText = new TextBlock { Text = $"{s.NextPreviewSize * 100:0}% of the card", VerticalAlignment = VerticalAlignment.Center };
		nextSize.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) =>
		{
			nextSizeText.Text = $"{e.NewValue:0}% of the card";
			RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { NextPreviewSize = Math.Round(e.NewValue) / 100.0 });
		};
		ComboBox corner = new ComboBox { MinWidth = 160 };
		(string Id, string Label)[] corners = { ("bottomleft", "Lower left"), ("bottomright", "Lower right"), ("topleft", "Upper left"), ("topright", "Upper right") };
		foreach (var c in corners) corner.Items.Add(new ComboBoxItem { Content = c.Label, Tag = c.Id });
		corner.SelectedIndex = Math.Max(0, Array.FindIndex(corners, c => c.Id == s.NextPreviewCorner));
		corner.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if ((corner.SelectedItem as ComboBoxItem)?.Tag is string id) RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { NextPreviewCorner = id }); };
		return new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Rally Cards", Classes = { "section" } },
				new TextBlock { Text = "Your own pace-note cards in a window on the game, one card at a time with no live data. Drag its bottom bar to move it, Ctrl + wheel resizes, the wheel flips cards. They work in transponder events too, unless the event turns them off.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				shown,
				Row("Size", size, sizeText),
				Row("Opacity", opacity, opacityText),
				next,
				Row("Next size", nextSize, nextSizeText),
				Row("Corner", corner, new TextBlock()),
				new TextBlock { Text = "Keys", Foreground = Muted, FontSize = 12.0, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) },
				keys,
				decks
			}
		};
	}

	private Control MapsPage()
	{
		PageTabs strip = new PageTabs();
		strip.Add("routemap", "Route Map", () => new RouteMapView(_shell.CreateRoutesViewModel()));
		strip.Add("ground", "3D (Terrain)", () => new FlightCourseView(_shell, groundOnly: true));
		_tabs["maps"] = strip;
		return Page("Maps", "The ground itself - your terrain and ground maps in 3D with contour lines - with routes and tracks drawn on top: the Route Map shows your routes in layers you can edit.", strip, scroll: false);
	}

	/// <summary>Tracks (v1.4): what Race Control hands out. Racers' own layouts are routes.</summary>
	private Control TracksPage() => Page("Tracks", "The official tracks from Interstellar Race Control. Build your routes on them; a route sent to Race Control can become a track.", new TracksView(_shell), scroll: false);

	private Control RoutesPage()
	{
		PageTabs strip = new PageTabs();
		strip.Add("myroutes", "My Routes", () => RoutesView ??= new RoutesView(_shell.CreateRoutesViewModel()));
		// The Flight Course editor is Co-Pilot's (v2.0); courses, and routes and tracks made from them, stay with it off.
		if (Plugins.Makes(Plugins.CoPilot)) strip.Add("flight", "Flight Course", () => new FlightCourseView(_shell));
		strip.Add("rallycards", "Rally Cards", () => new RallyDeckEditor(RallyLockReason, routes: () => _shell.Routes.All, showRaceWindow: on => RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { WindowShown = on })));
		_tabs["routes"] = strip;
		return Page("Routes", "Yours to make and share: routes on top of a track (waypoints, cautions, notes, turn calls), 3D flight courses, and Rally Cards - hand-made pace-note cards. Send a route to Race Control and it can become a track.", strip, scroll: false);
	}

	/// <summary>Rally Cards editing is locked from the moment the racer is ready for an event until it is over.</summary>
	private string? RallyLockReason()
	{
		LinkedEvent? busy = _shell.Core.EventDesk?.Linked.FirstOrDefault(l => l.Ready && l.Phase is EventPhases.ReadyCheck or EventPhases.Started);
		return busy == null ? null : $"Locked: you are ready for {busy.EventName}. Your decks can be flipped through (Rally Cards window) but not edited until the event is over.";
	}

	private Control TelemetryPage()
	{
		if (PreviewTelemetrySample) _shell.Telemetry.ShowSample();
		PageTabs strip = new PageTabs();
		strip.Add("dashboard", "Dashboard", () => new TelemetryDashboard(_shell.Telemetry));
		strip.Add("raw", "Raw Data", () => new TelemetryPanel(_shell.Telemetry, connection: false, events: true, fields: true));
		strip.Add("connection", "Connection", () => new TelemetryPanel(_shell.Telemetry));
		strip.Add("inputs", "Inputs", () => new InputsView(_shell));
		// v1.5.3: the racer's own tabs (telemetry and HUD panels, arranged as they like), then Create a Tab.
		foreach (CustomTab tab in CustomTabs.All)
		{
			string tabId = tab.Id;
			strip.Add("custom-" + tabId, tab.Name, () => new CustomTabView(_shell, tabId));
		}
		strip.Add("newtab", "+ Create a Tab", () => new CreateTabView(id => _newTab = "custom-" + id));
		_tabs["telemetry"] = strip;
		return Page("Telemetry", "Your game's own telemetry (Star Citizen 5.0+), live and on this PC only. Show each panel here - on a second screen if you like - or on the game as a HUD panel.", strip, scroll: false);
	}

	/// <summary>A tab made, renamed or deleted: the Telemetry page rebuilds its strip (opening the new tab, if one was made).</summary>
	private string? _newTab;

	private void CustomTabsChanged()
	{
		if (!_pages.Remove("telemetry")) return;
		_tabs.Remove("telemetry");
		if (_page == "telemetry")
		{
			string? open = _newTab;
			_newTab = null;
			Show("telemetry", open ?? "dashboard");
		}
	}

	private Control ActivityPage()
	{
		PageTabs strip = new PageTabs();
		// v1.5.4: Recorded Runs as wide as the Tracks panels (980 plus its 16 px sides), left-aligned - not full width.
		strip.Add("runs", "Runs", () =>
		{
			// A star column capped at 1012 beside a near-zero one: full width up to the cap, then left-aligned (never centered).
			Grid g = new Grid { ColumnDefinitions = { new ColumnDefinition(1.0, GridUnitType.Star) { MaxWidth = 1012.0 }, new ColumnDefinition(0.0001, GridUnitType.Star) } };
			g.Children.Add(new RunsView { DataContext = _shell });
			return g;
		});
		strip.Add("savedruns", "Saved Runs", () => new SavedRunsView(_shell, () => Show("race", "practice")));
		strip.Add("replays", "Replays", () => new LobbyView { DataContext = _shell.Lobby }, () => _shell.ViewVisible);
		_tabs["activity"] = strip;
		return Page("Activity", "Your recorded runs, saved and shared runs to race in Practice, and races to watch back.", strip, scroll: false);
	}

	private Control AccountPage()
	{
		StackPanel body = new StackPanel { Spacing = 12.0 };
		// The server login. Reading the game (Star Citizen running, debug text, OCR test) is under Settings ▸ Game check.
		CoreSettingsView login = new CoreSettingsView { DataContext = _shell.Core };
		login.Bind(Visual.IsVisibleProperty, new Binding(nameof(ShellViewModel.CoreVisible)) { Source = _shell });
		body.Children.Add(login);
		SettingsView privacy = new SettingsView { DataContext = _shell.Settings };
		privacy.ShowSections(SettingsView.AccountSections);
		privacy.Margin = new Thickness(-16.0, 0.0);
		body.Children.Add(privacy);
		body.Children.Add(StaffCard());
		Border moved = RouteBarLook.Panel();
		Button teams = new Button { Content = "Open Teams & Party" };
		teams.Click += (object? _, RoutedEventArgs _) => Show("teams");
		moved.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "Teams & Party", Classes = { "section" } }, new TextBlock { Text = "Your racer ID, party and teams have their own page now.", Foreground = Muted }, teams } };
		body.Children.Add(moved);
		return Page("Account", "Your server login, what you share, and your event staff identity.", body);
	}

	private Control StaffCard()
	{
		Border card = RouteBarLook.Panel();
		TextBlock who = new TextBlock { TextWrapping = TextWrapping.Wrap };
		Button go = new Button { Content = "Open Race Control" };
		// Racers don't see Race Control in the menu (v1.5.2): this is the way in to sign in with a staff key.
		go.Click += (object? _, RoutedEventArgs _) => Show("racecontrol");
		void Fill()
		{
			EventDeskState? me = _desk.Desk;
			who.Text = me is { IsCoordinator: true }
				? $"Signed in as {me.Name} · {(me.IsOwner ? "owner" : me.IsLead ? "moderator" : "event staff")}. Key on this PC: {(SavedCoordinatorKey.Get() is { } k ? "CO-••••-••••-" + k[^4..] : "none")}."
				: "Not event staff on this PC, so Race Control isn't in your menu. Given a staff key? Press Open Race Control and sign in with your name and the key. If the owner upgraded your account, Race Control appears by itself.";
			go.Content = me is { IsCoordinator: true } ? "Open Race Control" : "Sign In With a Staff Key";
		}
		card.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => Fill();
		_desk.Changed += () => Dispatcher.UIThread.Post(Fill);
		card.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "Event Staff", Classes = { "section" } }, who, go } };
		return card;
	}

	private Action<string>? _settingsPick;

	private Control SettingsPage()
	{
		SettingsView view = new SettingsView { DataContext = _shell.Settings };
		// "Server" first: a hand-built panel; the rest are SettingsView's cards.
		(string Name, string[] Sections)[] groups = new[] { ("Telemetry", Array.Empty<string>()), ("Server", Array.Empty<string>()), ("Game Check", Array.Empty<string>()) }.Concat(SettingsView.SettingsGroups.SelectMany(g => g.Name == "Hotkeys" ? new[] { g, ("More Hotkeys", Array.Empty<string>()) } : new[] { g })).Append(("Routes", Array.Empty<string>())).Append(("My Files", Array.Empty<string>())).Append(("Support", Array.Empty<string>())).Append(("About", Array.Empty<string>())).ToArray();
		Control server = ServerPanel();
		Control support = new SupportPanel(_desk);
		Control about = new AboutPanel();
		Control gameCheck = GameCheckPanel();
		Control telemetry = new TelemetryPanel(_shell.Telemetry, openTab: () => Show("telemetry", "dashboard"));
		Control routes = RoutesSettingsPanel();
		Control moreKeys = RouteSettingsPanels.AllFeatureKeys(_shell.Routes);
		Control myFiles = MyFilesPanel();
		ContentControl host = new ContentControl();
		StackPanel list = new StackPanel { Spacing = 2.0, Margin = new Thickness(0.0, 0.0, 12.0, 0.0) };
		List<Border> rows = new List<Border>();
		void Pick(int i)
		{
			if (groups[i].Name == "Telemetry") host.Content = telemetry;
			else if (groups[i].Name == "Server") host.Content = server;
			else if (groups[i].Name == "Game Check") host.Content = gameCheck;
			else if (groups[i].Name == "Routes") host.Content = routes;
			else if (groups[i].Name == "More Hotkeys") host.Content = moreKeys;
			else if (groups[i].Name == "My Files") host.Content = myFiles;
			else if (groups[i].Name == "Support") host.Content = support;
			else if (groups[i].Name == "About") host.Content = about;
			else
			{
				view.ShowSections(groups[i].Sections);
				host.Content = view;
			}
			for (int k = 0; k < rows.Count; k++)
			{
				rows[k].Background = k == i ? Selected : Brushes.Transparent;
				((TextBlock)rows[k].Child!).Foreground = k == i ? UiTheme.Text : Muted;
			}
		}
		for (int i = 0; i < groups.Length; i++)
		{
			int index = i;
			Border row = new Border { CornerRadius = new CornerRadius(RouteBarLook.Radius), Padding = new Thickness(12.0, 8.0), Cursor = new Cursor(StandardCursorType.Hand), Child = new TextBlock { Text = groups[i].Name, FontSize = 13.0 } };
			row.PointerPressed += (object? _, PointerPressedEventArgs _) => Pick(index);
			rows.Add(row);
			list.Children.Add(row);
		}
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("190,*") };
		g.Children.Add(new Border { Padding = new Thickness(12.0, 4.0, 0.0, 0.0), Child = list });
		Grid.SetColumn(host, 1);
		g.Children.Add(host);
		Pick(Array.FindIndex(groups, x => x.Name == "Game Check"));
		_settingsPick = tab => { int at = Array.FindIndex(groups, x => string.Equals(x.Name, tab, StringComparison.OrdinalIgnoreCase)); if (at >= 0) Pick(at); };
		return Page("Settings", "How Uplink reads the game, records, and behaves. What it draws on the game is under Panels / HUD.", g, scroll: false);
	}

	/// <summary>Settings ▸ My files: where routes, Rally Card decks, saved runs, flight courses and terrain are kept (beside the app unless changed).</summary>
	private Control MyFilesPanel()
	{
		StackPanel p = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 0.0, 16.0, 16.0), MaxWidth = 760.0, HorizontalAlignment = HorizontalAlignment.Left };
		p.Children.Add(new TextBlock { Text = "My Files", Classes = { "section" } });
		p.Children.Add(new TextBlock { Text = "Where Uplink keeps what you make. Everything starts in your Uplink folder, which belongs to your Windows user - not the folder the program is in - so updating, reinstalling or downloading Uplink again keeps your login, telemetry, settings and files. Point one somewhere else - a synced or backed-up folder, say - and your files are copied there (nothing is overwritten or deleted).", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		p.Children.Add(HomeFolderCard());
		TextBlock status = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };

		Control Row(string title, string note, Func<string> now, string fallback, Func<StorageFolders, string?, StorageFolders> change, bool needsRestart, bool withSubfolders = false)
		{
			TextBlock path = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
			void ShowPath() => path.Text = now() + (now() == fallback ? "  (in your Uplink folder)" : "");
			ShowPath();
			async void Pick()
			{
				if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return;
				var folders = await storage.OpenFolderPickerAsync(new Avalonia.Platform.Storage.FolderPickerOpenOptions { Title = "Folder for " + title.ToLowerInvariant(), AllowMultiple = false });
				if (folders.Count == 0 || folders[0].TryGetLocalPath() is not { } to) return;
				Use(to);
			}
			void Use(string? to)
			{
				string from = now();
				string target = to ?? fallback;
				var (copied, problem) = StorageFolders.CopyAll(from, target, withSubfolders);
				if (problem != null) { status.Text = "Couldn't use that folder: " + problem; status.Foreground = Bad; return; }
				StorageFolders.Set(change(StorageFolders.Current, to));
				ShowPath();
				status.Foreground = Muted;
				status.Text = $"{title}: now in {target}" + (copied > 0 ? $" ({copied} file{(copied == 1 ? "" : "s")} copied)" : "") + (needsRestart ? ". Restart Uplink to use it." : ".");
			}
			Button changeButton = new Button { Content = "Change…" };
			changeButton.Click += (object? _, RoutedEventArgs _) => Pick();
			Button reset = new Button { Content = "Back to my Uplink folder" };
			reset.Click += (object? _, RoutedEventArgs _) => Use(null);
			Button open = new Button { Content = "Open" };
			open.Click += (object? _, RoutedEventArgs _) =>
			{
				try
				{
					System.IO.Directory.CreateDirectory(now());
					System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = now(), UseShellExecute = true });
				}
				catch (Exception ex) { status.Text = "Couldn't open it: " + ex.Message; }
			};
			Border card = RouteBarLook.Panel();
			card.Child = new StackPanel
			{
				Spacing = 6.0,
				Children =
				{
					new TextBlock { Text = title, FontWeight = FontWeight.SemiBold },
					new TextBlock { Text = note, Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
					path,
					new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { changeButton, reset, open } }
				}
			};
			return card;
		}

		p.Children.Add(Row("Routes", "Your routes and their settings. Takes effect when Uplink next starts.", () => StorageFolders.RoutesFolder, StorageFolders.DefaultRoutes, (f, to) => f with { Routes = to }, needsRestart: true));
		p.Children.Add(Row("Rally Card decks", "Your .rallydeck decks.", () => StorageFolders.DecksFolder, StorageFolders.DefaultDecks, (f, to) => f with { Decks = to }, needsRestart: false));
		p.Children.Add(Row("Saved runs", "Runs saved in Practice and run files you imported.", () => StorageFolders.RunsFolder, StorageFolders.DefaultRuns, (f, to) => f with { Runs = to }, needsRestart: false));
		p.Children.Add(Row("Flight courses", "Your 3D flight courses (Routes ▸ Flight Course).", () => StorageFolders.FlightFolder, StorageFolders.DefaultFlight, (f, to) => f with { Flight = to }, needsRestart: false));
		p.Children.Add(Row("Terrain", "Terrain captures, ground maps and live points files (Maps ▸ 3D (Terrain)). Nothing is written here unless you record terrain or switch on Map the ground as I drive or the live points file - all off until you turn them on.",
			() => StorageFolders.TerrainFolder, StorageFolders.DefaultTerrain, (f, to) => { _shell.Ground.CloseLive(); return f with { Terrain = to }; }, needsRestart: false, withSubfolders: true));
		p.Children.Add(status);
		p.Children.Add(new TextBlock { Text = "Exports (Export…, Export points…, deck Export…) always ask where to save.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		return new ScrollViewer { Content = p, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
	}

	/// <summary>
	/// Settings ▸ My files: the racer's Co-Driver folder (v1.4.1) - where it is, open it, and bring in the settings,
	/// login and files of another Co-Driver folder (an older install).
	/// </summary>
	private Control HomeFolderCard()
	{
		TextBlock said = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap, IsVisible = false };
		Button open = new Button { Content = "Open" };
		open.Click += (object? _, RoutedEventArgs _) =>
		{
			try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = Uplink.Contracts.UserData.Folder, UseShellExecute = true }); }
			catch (Exception ex) { said.IsVisible = true; said.Text = "Couldn't open it: " + ex.Message; }
		};
		Button bring = new Button { Content = "Bring in from another Uplink folder…" };
		ToolTip.SetTip(bring, "Pick the folder of an older Uplink install: its settings, login, telemetry passphrase and coordinator key replace the ones here, and its routes, runs, decks, courses and terrain are added. Its files are left as they are.");
		bring.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return;
			var picked = await storage.OpenFolderPickerAsync(new Avalonia.Platform.Storage.FolderPickerOpenOptions { Title = "Your older Uplink or Co-Driver folder (with Uplink.exe or Co-Driver.exe in it)", AllowMultiple = false });
			if (picked.Count == 0 || picked[0].TryGetLocalPath() is not { } from) return;
			said.IsVisible = true;
			if (!Uplink.Contracts.UserData.HasSettings(from)) { said.Text = "That folder has no Uplink or Co-Driver settings (panel-settings.json) - pick the folder with Uplink.exe or Co-Driver.exe in it."; said.Foreground = Bad; return; }
			try
			{
				var done = Uplink.Contracts.UserData.Copy(from, Uplink.Contracts.UserData.Folder, replaceSettings: true);
				said.Foreground = Muted;
				said.Text = done.Count == 0 ? "Nothing to bring in from there." : "Brought in: " + string.Join(", ", done) + ". Close Uplink and start it again to use them.";
			}
			catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException) { said.Text = "Couldn't copy: " + ex.Message; said.Foreground = Bad; }
		};
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel
		{
			Spacing = 6.0,
			Children =
			{
				new TextBlock { Text = "Your Uplink folder", FontWeight = FontWeight.SemiBold },
				new TextBlock { Text = "Settings, your server login and coordinator key (encrypted for your Windows user), the telemetry passphrase, and everything below unless you move it.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				new TextBlock { Text = Uplink.Contracts.UserData.Folder, Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { open, bring } },
				said
			}
		};
		return card;
	}

	/// <summary>Settings ▸ Routes: how new points are made while building a route.</summary>
	private Control RoutesSettingsPanel()
	{
		var store = _shell.Routes;
		StackPanel p = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 0.0, 16.0, 16.0), MaxWidth = 760.0, HorizontalAlignment = HorizontalAlignment.Left };
		// v1.5.4: the route keys were only in an old Settings card that the new Settings page no longer showed.
		TextBlock keyStatus = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
		p.Children.Add(new TextBlock { Text = "Route Keys", Classes = { "section" } });
		p.Children.Add(new TextBlock { Text = "Step the next point of the route on the game (it also moves on by itself as you pass each point). Press Set…, then the key, mouse button or joystick / HOSAS button. These are also under Settings ▸ More Hotkeys.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		p.Children.Add(RouteSettingsPanels.KeyRow("Next point", () => store.NextKey, (string key) => (store.SetKeys(key, store.PreviousKey, out string problem), problem), keyStatus));
		p.Children.Add(RouteSettingsPanels.KeyRow("Previous point", () => store.PreviousKey, (string key) => (store.SetKeys(store.NextKey, key, out string problem), problem), keyStatus));
		p.Children.Add(RouteSettingsPanels.KeyRow("Hide or show the route overlay", () => store.TurnKey, (string key) => (store.SetTurnKey(key, out string problem), problem), keyStatus));
		p.Children.Add(keyStatus);
		p.Children.Add(new TextBlock { Text = "New Points", Classes = { "section" }, Margin = new Thickness(0, 12, 0, 0) });
		CheckBox copy = new CheckBox { Content = "New points copy the icon and color of the last point I marked", IsChecked = store.CopyLastStyle };
		copy.IsCheckedChanged += (object? _, RoutedEventArgs _) => store.SetCopyLastStyle(copy.IsChecked == true);
		p.Children.Add(copy);
		p.Children.Add(new TextBlock { Text = "For the mark key and Mark here now. The first point of a route is still a blue waypoint. Turn it off to make every new point a blue waypoint.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		p.Children.Add(new TextBlock { Text = "Examples", Classes = { "section" }, Margin = new Thickness(0, 12, 0, 0) });
		p.Children.Add(new TextBlock { Text = "Uplink comes with one example of each kind to try the modes, all by Shubin SCD-1 on Daymar: " + ExampleContent.Names + ". Delete any of them where it lives, remove them all here, or put them back.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		TextBlock exampleSaid = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
		Button examples = new Button { Content = "Put the Examples Back" };
		examples.Click += (object? _, RoutedEventArgs _) => exampleSaid.Text = ExampleContent.Install(store) + ".";
		Button removeExamples = new Button { Content = "Remove the Examples" };
		ToolTip.SetTip(removeExamples, "Deletes the example route, flight course, terrain and Rally Cards deck. Your own files stay.");
		removeExamples.Click += (object? _, RoutedEventArgs _) =>
		{
			if (!Equals(removeExamples.Tag, "sure")) { removeExamples.Tag = "sure"; removeExamples.Content = "Really remove them?"; return; }
			removeExamples.Tag = null;
			removeExamples.Content = "Remove the Examples";
			exampleSaid.Text = ExampleContent.RemoveAll(store) + ".";
		};
		p.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { removeExamples, examples } });
		p.Children.Add(exampleSaid);
		return p;
	}

	/// <summary>
	/// Settings ▸ Game check: is Star Citizen running, can Co-Driver see the debug text (r_DisplayInfo), and a test
	/// (start / stop reading). The map is picked under Maps and the mode on the Race tabs, so they aren't here.
	/// </summary>
	private Control GameCheckPanel()
	{
		StackPanel p = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 0.0, 16.0, 16.0), MaxWidth = 760.0, HorizontalAlignment = HorizontalAlignment.Left };
		p.Children.Add(new TextBlock { Text = "Game Check", Classes = { "section" } });
		p.Children.Add(new TextBlock { Text = "Uplink reads your position from the game's debug text. These three checks are all it needs.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });

		Control Check(Control lead, string title, Control detail, Control? action)
		{
			Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("22,*") };
			lead.VerticalAlignment = VerticalAlignment.Top;
			lead.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
			g.Children.Add(lead);
			StackPanel text = new StackPanel { Spacing = 2.0, Children = { new TextBlock { Text = title, FontWeight = FontWeight.SemiBold, FontSize = 13.0 }, detail } };
			Grid.SetColumn(text, 1);
			g.Children.Add(text);
			// The button sits under the words, at the left, so it doesn't drift right as the window widens.
			if (action != null)
			{
				action.HorizontalAlignment = HorizontalAlignment.Left;
				action.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
				text.Children.Add(action);
			}
			Border card = RouteBarLook.Panel();
			card.Child = g;
			return card;
		}
		TextBlock Detail(string? bind, string? text = null)
		{
			TextBlock t = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Text = text };
			if (bind != null) t.Bind(TextBlock.TextProperty, new Binding(bind) { Source = _shell });
			return t;
		}

		// 1. Star Citizen running.
		Ellipse game = new Ellipse { Width = 11.0, Height = 11.0 };
		game.Bind(Shape.FillProperty, new Binding("Control.GameStatusBrush") { Source = _shell });
		p.Children.Add(Check(game, "Star Citizen is running", Detail("Control.GameStatus"), null));

		// 2. The debug text.
		Button find = new Button { Content = "Find it…" };
		ToolTip.SetTip(find, "Find the debug text, or fine-tune its box");
		find.Click += (object? _, RoutedEventArgs _) =>
		{
			if (TopLevel.GetTopLevel(this) is not Window window) return;
			CaptureAreaWindow area = new CaptureAreaWindow { DataContext = _shell.Settings.CreateCaptureAreaViewModel() };
			WindowMemory.Track(area, _shell, RememberedWindow.CaptureArea);
			area.Show(window);
		};
		p.Children.Add(Check(new TextBlock { Text = "◎", Foreground = Muted }, "Debug text on, and Uplink knows where it is",
			Detail(null, "Type r_DisplayInfo 3 in the game console (windowed or borderless). Uplink finds the text on the first start and keeps the box; look again after changing resolution."), find));

		// 3. Test it.
		Button test = new Button { Content = "Start / Stop OCR" };
		test.Classes.Add("accent");
		test.Bind(Button.CommandProperty, new Binding(nameof(ShellViewModel.TestOcrCommand)) { Source = _shell });
		Ellipse reading = new Ellipse { Width = 11.0, Height = 11.0 };
		void Paint() => reading.Fill = _shell.Control.IsEngineRunning ? Good : (_shell.EngineFailed ? Bad : Muted);
		_shell.Control.PropertyChanged += (object? _, PropertyChangedEventArgs e) => { if (e.PropertyName == nameof(ControlViewModel.IsEngineRunning)) Dispatcher.UIThread.Post(Paint); };
		_shell.PropertyChanged += (object? _, PropertyChangedEventArgs e) => { if (e.PropertyName == nameof(ShellViewModel.EngineFailed)) Dispatcher.UIThread.Post(Paint); };
		Paint();
		p.Children.Add(Check(reading, "Test it", Detail(nameof(ShellViewModel.SetupTestHint)), test));
		return new ScrollViewer { Content = p, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
	}

	/// <summary>
	/// Settings ▸ Server: whether Co-Driver is connected, connect / disconnect, a full connection check, and (folded away)
	/// the address and certificate for troubleshooting. Never shows a key.
	/// </summary>
	private Control ServerPanel()
	{
		CoreLinkViewModel core = _shell.Core;
		StackPanel p = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 0.0, 16.0, 16.0), MaxWidth = 760.0, HorizontalAlignment = HorizontalAlignment.Left };
		Ellipse dot = new Ellipse { Width = 12.0, Height = 12.0, VerticalAlignment = VerticalAlignment.Center };
		TextBlock line = new TextBlock { FontSize = 17.0, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center };
		TextBlock who = new TextBlock { Foreground = Muted, TextWrapping = TextWrapping.Wrap };
		TextBlock when = new TextBlock { Foreground = Muted, TextWrapping = TextWrapping.Wrap, FontSize = 12.0 };
		Button connect = new Button { Content = "Connect" };
		connect.Classes.Add("accent");
		Button disconnect = new Button { Content = "Disconnect" };
		Button check = new Button { Content = "Check connection" };
		StackPanel results = new StackPanel { Spacing = 4.0 };
		TextBlock address = new TextBlock { FontFamily = new FontFamily("Consolas"), FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
		void Fill()
		{
			bool on = core.IsConnected;
			dot.Fill = on ? Good : core.IsRejected ? Bad : core.LinkConnecting ? Warn : Faint;
			line.Text = on ? "Connected to " + core.CoreDisplayName : core.IsRejected || core.LinkConnecting ? core.LinkText : "Not connected";
			who.Text = on && core.SignedInAs is { Length: > 0 } name ? "Signed in as " + name + (_desk.Desk is { IsCoordinator: true } d ? $" · {(d.IsOwner ? "owner" : d.IsLead ? "moderator" : "event staff")}" : "")
				: core.HasKey ? "A login is saved on this PC." : "No login on this PC yet - link to an event (Race ▸ Event) or sign in to Race Control.";
			when.Text = core.HasKey && SavedCoordinatorKey.Get() != null ? "Connects at startup: a race-control key is saved here."
				: _shell.CoreVisible ? "Connects at startup in this mode (" + PanelModes.SimpleName(_shell.CurrentMode) + ")."
				: "Doesn't connect at startup in this mode (" + PanelModes.SimpleName(_shell.CurrentMode) + "). Race, Lobby and Race Control connect.";
			connect.IsVisible = !on;
			connect.IsEnabled = core.HasKey && !core.LinkConnecting;
			disconnect.IsVisible = on;
			(string h, int port) = core.LiveEndpoint;
			string? fp = core.FixedCores.Count > 0 ? core.FixedCores[0].Fingerprint : core.Fingerprint;
			address.Text = $"Live link: {h}:{port} (MQTT over TLS)\nCertificate pin: {(string.IsNullOrWhiteSpace(fp) ? "none" : fp[..Math.Min(16, fp.Length)] + "…")}";
		}
		connect.Click += async (object? _, RoutedEventArgs _) => { connect.IsEnabled = false; await core.EnsureConnectedAsync(); Fill(); };
		disconnect.Click += async (object? _, RoutedEventArgs _) => { await core.DisconnectCommand.ExecuteAsync(null); Fill(); };
		check.Click += async (object? _, RoutedEventArgs _) =>
		{
			check.IsEnabled = false;
			results.Children.Clear();
			results.Children.Add(new TextBlock { Text = "Checking…", Foreground = Muted });
			IReadOnlyList<(bool Ok, string Text)> lines = await _desk.CheckUplinkAsync();
			results.Children.Clear();
			foreach ((bool ok, string text) in lines)
				results.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = ok ? "✓" : "✗", Foreground = ok ? Good : Bad, FontWeight = FontWeight.Bold }, new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = 640.0 } } });
			check.IsEnabled = true;
			Fill();
		};
		Border status = RouteBarLook.Panel();
		status.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Server", Classes = { "section" } },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12.0, Children = { dot, line } },
				who,
				when,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { connect, disconnect, check } },
				results
			}
		};
		p.Children.Add(status);
		Border details = RouteBarLook.Panel();
		details.Child = new Expander
		{
			Header = "Details (for troubleshooting)",
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Content = new StackPanel { Spacing = 6.0, Children = { address, new TextBlock { Text = "Uplink only connects to this server, and only if its certificate matches the pin. Your login and keys are never shown here. Your login and sharing settings are under Account.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap } } }
		};
		p.Children.Add(details);
		DispatcherTimer tick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
		tick.Tick += (object? _, EventArgs _) => Fill();
		p.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Fill(); tick.Start(); };
		p.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Stop();
		return new ScrollViewer { Content = p };
	}

	/// <summary>Line icons for the menu, drawn in a 24 x 24 box.</summary>
	private static class Icons
	{
		public const string Home = "M3,11 L12,3.5 L21,11 M5.5,9.5 L5.5,20.5 L18.5,20.5 L18.5,9.5 M10,20.5 L10,14.5 L14,14.5 L14,20.5";
		public const string Race = "M5,21 L5,3.5 M5,4 L18,4 L15.5,8 L18,12 L5,12";
		public const string Hud = "M3.5,16.5 A8.5,8.5 0 1,1 20.5,16.5 M12,16 L16,10 M3.5,19.5 L20.5,19.5";
		public const string Routes = "M6,17 C6,12 18,13 18,7 M6,21 A2,2 0 1,0 6,17 A2,2 0 1,0 6,21 M18,7 A2,2 0 1,0 18,3 A2,2 0 1,0 18,7";
		public const string Tracks = "M7,5 L15,5 A4,4 0 0,1 15,13 L9,13 A3,3 0 0,0 9,19 L19,19 M4,3 L4,7 M4,3 L7,3 M4,5 L7,5 M4,7 L7,7";
		public const string Maps = "M3,6 L9,4 L15,6 L21,4 L21,18 L15,20 L9,18 L3,20 Z M9,4 L9,18 M15,6 L15,20";
		public const string Activity = "M3,12 L7,12 L10,5 L14,19 L17,12 L21,12";
		public const string Telemetry = "M12,21 L12,13.5 M8.2,9.8 A5.2,5.2 0 0,1 15.8,9.8 M5,6.8 A9.5,9.5 0 0,1 19,6.8 M12,13.4 A1.4,1.4 0 1,0 12,10.6 A1.4,1.4 0 1,0 12,13.4";
		public const string Shield = "M12,3 L20,6 L20,12 C20,16.5 16.6,20 12,21 C7.4,20 4,16.5 4,12 L4,6 Z M9,12 L11,14 L15,10";
		public const string Team = "M8,11 A3,3 0 1,0 8,5 A3,3 0 1,0 8,11 M16,11 A3,3 0 1,0 16,5 A3,3 0 1,0 16,11 M2.5,20 C2.5,16 5,14 8,14 C11,14 13.5,16 13.5,20 M13,14.3 C13.9,14.1 14.9,14 16,14 C19,14 21.5,16 21.5,20";
		public const string Account = "M12,12 A4,4 0 1,0 12,4 A4,4 0 1,0 12,12 M4.5,21 C4.5,16.5 8,15 12,15 C16,15 19.5,16.5 19.5,21";
		public const string Settings = "M4,6 L20,6 M4,12 L20,12 M4,18 L20,18 M9,4 L9,8 M15,10 L15,14 M7,16 L7,20";
	}
}

/// <summary>
/// The app's type sizes, biggest first: the page title (in capitals), then its tabs, then section headings, then body
/// text and buttons, then notes. Every page follows it, so the page title is always the largest text in view.
/// </summary>
public static class TypeScale
{
	public const double Title = 26.0;
	public const double Tab = 15.5;
	public const double TabCompact = 13.5;
	public const double Section = 13.0;
	public const double Body = 13.0;
	public const double Note = 12.0;
}

/// <summary>A row of tabs over one content area (the Race and Activity pages); tabs can come and go with the panel's mode.</summary>
public sealed class PageTabs : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Edge = UiTheme.Brush(0xFFFF914Du);
	private readonly StackPanel _row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4.0, Margin = new Thickness(12.0, 0.0, 12.0, 6.0) };
	private readonly ContentControl _right = new ContentControl { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 0.0, 4.0, 4.0) };
	private bool _compact;
	private readonly ContentControl _host = new ContentControl();
	private readonly List<(string Id, string Label, Func<Control> Make, Func<bool>? Shown, Border Tab)> _tabs = new();
	private readonly Dictionary<string, Control> _made = new Dictionary<string, Control>();
	private readonly DispatcherTimer _tick;
	private string _current = "";

	public PageTabs()
	{
		Grid g = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
		Grid strip = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		strip.Children.Add(new ScrollViewer { Content = _row, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled });
		Grid.SetColumn(_right, 1);
		strip.Children.Add(_right);
		g.Children.Add(new Border { BorderBrush = UiTheme.Brush(0x1FCFE9F5u), BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0), Margin = new Thickness(12.0, 0.0), Child = strip });
		Grid.SetRow(_host, 1);
		g.Children.Add(_host);
		Content = g;
		_tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Visibility());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tick.Start(); Visibility(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
	}

	/// <summary>A thin strip (smaller tabs) with a control at its right end, e.g. Race Control's Pop out: the page needs no title above it.</summary>
	public void MakeCompact(Control? right, string? title = null)
	{
		_compact = true;
		if (title != null)
			_row.Children.Insert(0, new TextBlock { Text = title, FontFamily = UiFonts.Display, FontSize = 27.0, Foreground = UiTheme.Brush(0xFFFF7700u), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 0.0, 16.0, 2.0) });
		_row.Margin = new Thickness(0.0, 0.0, 0.0, 2.0);
		_right.Content = right;
	}

	public void Add(string id, string label, Func<Control> make, Func<bool>? shown = null)
	{
		TextBlock text = new TextBlock { Text = label, FontSize = _compact ? TypeScale.TabCompact : TypeScale.Tab };
		Border tab = new Border { Padding = _compact ? new Thickness(12.0, 4.0) : new Thickness(16.0, 6.0), BorderThickness = new Thickness(0.0, 0.0, 0.0, 2.0), BorderBrush = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.Hand), Child = text };
		tab.PointerPressed += (object? _, PointerPressedEventArgs _) => Select(id);
		_tabs.Add((id, label, make, shown, tab));
		_row.Children.Add(tab);
		if (_current == "") Select(id);
		Visibility();
	}

	public void Select(string id)
	{
		var found = _tabs.FirstOrDefault(t => t.Id == id);
		if (found.Tab == null) return;
		_current = id;
		if (!_made.TryGetValue(id, out Control? c))
		{
			c = found.Make();
			_made[id] = c;
		}
		_host.Content = c;
		foreach (var t in _tabs)
		{
			bool on = t.Id == id;
			t.Tab.BorderBrush = on ? Edge : Brushes.Transparent;
			((TextBlock)t.Tab.Child!).Foreground = on ? UiTheme.Text : Muted;
			((TextBlock)t.Tab.Child!).FontWeight = on ? FontWeight.SemiBold : FontWeight.Normal;
		}
	}

	private void Visibility()
	{
		foreach (var t in _tabs)
		{
			bool shown = t.Shown?.Invoke() ?? true;
			t.Tab.IsVisible = shown;
			if (!shown && t.Id == _current)
			{
				foreach (var other in _tabs)
				{
					if (other.Shown?.Invoke() ?? true)
					{
						Select(other.Id);
						break;
					}
				}
			}
		}
	}
}
