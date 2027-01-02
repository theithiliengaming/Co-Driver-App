using System.Collections.Generic;
using System;
using Uplink.Navigation;
using Uplink.Contracts;
using Uplink.Protocol;
using Uplink.Capture;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Converters;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.Templates;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using CompiledAvaloniaXaml;
using Uplink.Panel.ViewModels;
using Uplink.Panel.Views;

namespace Uplink.Panel;

public class MainWindow : Window
{
	[CompilerGenerated]
	private class XamlClosure_3
	{
		public static object Build_1(IServiceProvider P_0)
		{
			XamlIlContext.Context<MainWindow> context = CreateContext(P_0);
			context.IntermediateRoot = new UniformGrid();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			((AvaloniaObject)obj).SetValue(UniformGrid.RowsProperty, 1, BindingPriority.Template);
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static XamlIlContext.Context<MainWindow> CreateContext(IServiceProvider P_0)
		{
			XamlIlContext.Context<MainWindow> context = new XamlIlContext.Context<MainWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FMainWindow_002Eaxaml.Singleton }, "avares://Uplink.Panel/MainWindow.axaml");
			if (P_0 != null)
			{
				object service = P_0.GetService(typeof(IRootObjectProvider));
				if (service != null)
				{
					service = ((IRootObjectProvider)service).RootObject;
					context.RootObject = (MainWindow)service;
				}
			}
			return context;
		}

		public static object Build_2(IServiceProvider P_0)
		{
			XamlIlContext.Context<MainWindow> context = CreateContext(P_0);
			context.IntermediateRoot = new StackPanel();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			StackPanel stackPanel = (StackPanel)obj;
			context.PushParent(stackPanel);
			stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
			stackPanel.Spacing = 2.0;
			Controls children = stackPanel.Children;
			Border border2;
			Border border = (border2 = new Border());
			((ISupportInitialize)border).BeginInit();
			children.Add(border);
			Border border4;
			Border border3 = (border4 = border2);
			context.PushParent(border4);
			border4.Classes.Add("kbd");
			border4.HorizontalAlignment = HorizontalAlignment.Center;
			TextBlock textBlock2;
			TextBlock textBlock = (textBlock2 = new TextBlock());
			((ISupportInitialize)textBlock).BeginInit();
			border4.Child = textBlock;
			TextBlock textBlock4;
			TextBlock textBlock3 = (textBlock4 = textBlock2);
			context.PushParent(textBlock4);
			TextBlock textBlock5 = textBlock4;
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EKeyHint_002CUplink_002EPanel_002EKey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock5, textProperty, binding);
			textBlock5.FontFamily = new FontFamily(((IUriContext)context).BaseUri, "Consolas, Cascadia Mono, monospace");
			textBlock5.FontSize = 9.5;
			textBlock5.Foreground = UiTheme.Brush(4287663232u);
			context.PopParent();
			((ISupportInitialize)textBlock3).EndInit();
			context.PopParent();
			((ISupportInitialize)border3).EndInit();
			Controls children2 = stackPanel.Children;
			TextBlock textBlock7;
			TextBlock textBlock6 = (textBlock7 = new TextBlock());
			((ISupportInitialize)textBlock6).BeginInit();
			children2.Add(textBlock6);
			TextBlock textBlock8 = (textBlock4 = textBlock7);
			context.PushParent(textBlock4);
			TextBlock textBlock9 = textBlock4;
			StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EKeyHint_002CUplink_002EPanel_002ELabel_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock9, textProperty2, binding2);
			textBlock9.FontSize = 11.0;
			textBlock9.Foreground = UiTheme.Brush(4287663232u);
			textBlock9.HorizontalAlignment = HorizontalAlignment.Center;
			context.PopParent();
			((ISupportInitialize)textBlock8).EndInit();
			context.PopParent();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_3(IServiceProvider P_0)
		{
			XamlIlContext.Context<MainWindow> context = CreateContext(P_0);
			context.IntermediateRoot = new Grid();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			Grid grid = (Grid)obj;
			context.PushParent(grid);
			ColumnDefinitions columnDefinitions = new ColumnDefinitions();
			columnDefinitions.Capacity = 2;
			columnDefinitions.Add(new ColumnDefinition(new GridLength(14.0, GridUnitType.Pixel)));
			columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
			grid.ColumnDefinitions = columnDefinitions;
			grid.Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
			Controls children = grid.Children;
			TextBlock textBlock2;
			TextBlock textBlock = (textBlock2 = new TextBlock());
			((ISupportInitialize)textBlock).BeginInit();
			children.Add(textBlock);
			textBlock2.Text = "•";
			textBlock2.Foreground = UiTheme.Brush(4287663232u);
			((ISupportInitialize)textBlock2).EndInit();
			Controls children2 = grid.Children;
			TextBlock textBlock4;
			TextBlock textBlock3 = (textBlock4 = new TextBlock());
			((ISupportInitialize)textBlock3).BeginInit();
			children2.Add(textBlock3);
			TextBlock textBlock6;
			TextBlock textBlock5 = (textBlock6 = textBlock4);
			context.PushParent(textBlock6);
			Grid.SetColumn(textBlock6, 1);
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension();
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock6, textProperty, binding);
			textBlock6.TextWrapping = TextWrapping.Wrap;
			textBlock6.Foreground = UiTheme.Brush(4293321950u);
			context.PopParent();
			((ISupportInitialize)textBlock5).EndInit();
			context.PopParent();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}
	}

	private readonly DispatcherTimer _timer;

	private HudWindow? _hud;

	private NavOverlayWindow? _overlay;

	private TurnWindow? _turn;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Grid TitleBar;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Border Deck;

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	private ShellViewModel? Shell => DataContext as ShellViewModel;

	public MainWindow()
	{
		InitializeComponent();
		_timer = new DispatcherTimer(TimeSpan.FromMilliseconds(100L), DispatcherPriority.Background, (object? _, EventArgs _) =>
		{
			// v2.0: ground and flight panels follow the vehicle you're in (VehiclePanels).
			VehiclePanels.Tick();
			Tick();
		});
		_timer.Start();
		DataContextChanged += OnDataContextChanged;
		Opened += OnOpened;
		Closing += OnClosing;
		OverlayPanels.RefreshRequested += RemakePanel;
		// v2.1: a new look or theme for the Co-Driver and Co-Pilot panels makes their windows again.
		string look = OverlayExtras.Current.PanelLook + "|" + TelemetryPanelsSettings.Current.Theme;
		void LookChanged()
		{
			string now = OverlayExtras.Current.PanelLook + "|" + TelemetryPanelsSettings.Current.Theme;
			if (now == look) return;
			look = now;
			Dispatcher.UIThread.Post(() =>
			{
				foreach (string id in new[] { "hud", "overlay", "routebar", "navmap", "tripmeter", "heading", "flighthud", "speedo", "racepanel", "rallycards", "party", "team" })
					RemakePanel(id);
			});
		}
		OverlayExtras.Changed += LookChanged;
		TelemetryPanelsSettings.Changed += LookChanged;
		OverlayPanels.HudMoved += () =>
		{
			if (_hud != null && Shell is { } s) _hud.Position = new PixelPoint((int)s.CurrentSettings.HudX, (int)s.CurrentSettings.HudY);
		};
	}

	/// <summary>A panel's Refresh button: close its window; the next tick makes it again from its settings.</summary>
	private void RemakePanel(string id)
	{
		switch (id)
		{
			case "hud": _hud?.Close(); _hud = null; SyncHud(); break;
			case "overlay": _overlay?.Close(); _overlay = null; break;
			case "routebar": _turn?.Close(); _turn = null; break;
			case "navmap": _navMap?.Close(); _navMap = null; break;
			case "tripmeter": _tripMeter?.Close(); _tripMeter = null; break;
			case "heading": _headingTape?.Close(); _headingTape = null; break;
			case "flighthud": _flightHud?.Close(); _flightHud = null; break;
			case "speedo": _speedo?.Close(); _speedo = null; break;
			case "racepanel": _raceHud?.Close(); _raceHud = null; break;
			case "rallycards": _rallyCards?.Close(); _rallyCards = null; break;
			case "party": _partyStatus?.Close(); _partyStatus = null; break;
			case "team": _teamStatus?.Close(); _teamStatus = null; break;
			default:
				if (_teleWindows.Remove(id, out Views.TelemetryOverlayWindow? tw)) tw.Close();
				break;
		}
	}

	/// <summary>Tells the layout editor each open panel's real size.</summary>
	private void ReportPanelSizes()
	{
		static void Seen(string id, Window? w)
		{
			if (w is { IsVisible: true })
			{
				double k = w.DesktopScaling > 0 ? w.DesktopScaling : 1;
				OverlayPanels.Report(id, w.Bounds.Width * k, w.Bounds.Height * k);
			}
		}
		Seen("hud", _hud);
		Seen("routebar", _turn);
		Seen("navmap", _navMap);
		Seen("racepanel", _raceHud);
		Seen("rallycards", _rallyCards);
		Seen("party", _partyStatus);
		Seen("team", _teamStatus);
		foreach (var (teleId, teleWindow) in _teleWindows) Seen(teleId, teleWindow);
	}

	private GroupStatusWindow? _partyStatus;
	private GroupStatusWindow? _teamStatus;
	private readonly System.Collections.Generic.Dictionary<string, Views.TelemetryOverlayWindow> _teleWindows = new();
	private long _teleNext;

	/// <summary>
	/// Telemetry panels on the game (Telemetry tab ▸ Dashboard, or Panels / HUD): the same panels as in the app. They
	/// show the player's own telemetry only, from this PC.
	/// </summary>
	private void SyncTelemetryPanels(ShellViewModel shell)
	{
		TelemetryPanelsSettings settings = TelemetryPanelsSettings.Current;
		GameWindowState game = shell.GameRect;
		long now = Environment.TickCount64;
		bool update = now >= _teleNext;
		if (update) _teleNext = now + 200;
		Views.TelemetryData? data = null;
		// A plugin was switched off: its panels' windows go with it.
		foreach (string off in _teleWindows.Keys.Where(k => PluginRuntime.PluginOfPanel(k) is { } pl && !Plugins.On(pl)).ToList())
			if (_teleWindows.Remove(off, out Views.TelemetryOverlayWindow? gone)) gone.Close();
		// v2.1: panels of another look (Classic and Glass have thirteen, Instruments six) go when the look changes.
		var offered = TelemetryPanelsSettings.All.Select(p => p.Id).ToHashSet();
		foreach (string old in _teleWindows.Keys.Where(k => !offered.Contains(k)).ToList())
			if (_teleWindows.Remove(old, out Views.TelemetryOverlayWindow? gone)) gone.Close();
		foreach (TelemetryPanelInfo info in TelemetryPanelsSettings.All)
		{
			GroupPanelPlace place = settings.Place(info.Id);
			bool want = place.Shown && IsVisible && game.Found && shell.Core.PanelBlockedBy(info.Id) == null && VehiclePanels.Fits(info.Id);
			_teleWindows.TryGetValue(info.Id, out Views.TelemetryOverlayWindow? w);
			// v2.0.8: a new look (Classic / Glass) makes the panel's window again.
			if (w != null && w.Look != settings.StyleKey(info.Id, onGame: true)) { _teleWindows.Remove(info.Id); w.Close(); w = null; }
			if (!want)
			{
				if (w is { IsVisible: true }) w.Hide();
				continue;
			}
			bool fresh = false;
			if (w == null)
			{
				string id = info.Id;
				w = new Views.TelemetryOverlayWindow(info);
				w.Dragged += (x, y) =>
				{
					TelemetryPanelsSettings s = TelemetryPanelsSettings.Current;
					TelemetryPanelsSettings.Set(s.WithPlace(id, s.Place(id) with { PadX = x, PadY = y }));
				};
				w.Closed += (object? _, EventArgs _) => _teleWindows.Remove(id);
				_teleWindows[id] = w;
				fresh = true;
			}
			w.SetClickThrough(shell.CurrentSettings.HudClickThrough);
			w.SetScale(place.Scale);
			ScreenBox gArea = PanelScreen.Area(game);
			w.PlaceIn(place.Anchor, place.PadX, place.PadY, gArea.X, gArea.Y, gArea.W, gArea.H);
			if (update || fresh)
			{
				data ??= Views.TelemetryData.From(shell.Telemetry);
				w.Module.Update(data);
			}
			if (!w.IsVisible) w.Show(this);
		}
		JoinTouchingPanels();
	}

	private Views.SideBarWindow? _sideBar;
	private long _sideNext;

	/// <summary>CI: the Side Bar shows on the main screen without the game.</summary>
	public static bool SideBarPreview;

	/// <summary>
	/// v2.1.2 Side Bar (Panels / HUD ▸ Side Bar): on the game (over its window, while it runs) or on another screen.
	/// </summary>
	private Views.SideBarEditorBar? _sideEditor;

	private void SyncSideBar(ShellViewModel shell)
	{
		SideBarSettings s = SideBarSettings.Current;
		GameWindowState game = shell.GameRect;
		bool editing = SideBarSettings.Editing;
		bool onGame = s.Screen == -2;
		// While editing, the bar shows even when it's off or the game isn't running (then on the main screen).
		bool want = IsVisible && (editing || s.Shown && (!onGame || game.Found || SideBarPreview));
		if (!want)
		{
			if (_sideBar is { IsVisible: true }) _sideBar.Hide();
			if (_sideEditor != null) { _sideEditor.Close(); _sideEditor = null; }
			return;
		}
		if (_sideBar == null)
		{
			_sideBar = new Views.SideBarWindow();
			_sideBar.Closed += (object? _, EventArgs _) => _sideBar = null;
		}
		(double X, double Y, double W, double H, double K) area;
		if (onGame && (game.Found || !editing))
		{
			ScreenBox a = PanelScreen.Area(game);
			double k = Screens.ScreenFromPoint(new PixelPoint((int)(a.X + a.W / 2), (int)(a.Y + a.H / 2)))?.Scaling ?? 1;
			area = (a.X, a.Y, a.W, a.H, k);
		}
		else
		{
			var screens = Screens.All;
			if (screens.Count == 0) return;
			var screen = onGame ? screens.FirstOrDefault(x => x.IsPrimary) ?? screens[0]
				: s.Screen >= 0 && s.Screen < screens.Count ? screens[s.Screen] : screens.LastOrDefault(x => !x.IsPrimary) ?? screens[0];
			PixelRect r = screen.WorkingArea;
			area = (r.X, r.Y, r.Width, r.Height, screen.Scaling);
		}
		_sideBar.PlaceIn(area.X, area.Y, area.W, area.H, area.K);
		_sideBar.SetEditing(editing);
		_sideBar.SetMode(onGame, shell.CurrentSettings.HudClickThrough);
		long now = Environment.TickCount64;
		if (now >= _sideNext)
		{
			_sideNext = now + 200;
			Views.TelemetryData d = Views.TelemetryData.From(shell.Telemetry);
			if ((SideBarPreview || editing) && !d.Live) d = Views.TelemetryData.Sample();
			_sideBar.Update(d);
		}
		if (!_sideBar.IsVisible) _sideBar.Show(this);
		// The editor's toolbar, in the middle of the same area.
		if (editing)
		{
			if (_sideEditor == null)
			{
				_sideEditor = new Views.SideBarEditorBar();
				_sideEditor.Closed += (object? _, EventArgs _) => _sideEditor = null;
				_sideEditor.Show(this);
			}
			_sideEditor.PlaceIn(area.X, area.Y, area.W, area.H, area.K);
		}
		else if (_sideEditor != null) { _sideEditor.Close(); _sideEditor = null; }
	}

	private Views.TouchDeckWindow? _deck;

	/// <summary>
	/// v2.1 Touch Deck (Panels / HUD ▸ Touch Deck): on the screen you pick - by default the last one that isn't your main
	/// screen, like a Xeneon Edge or a touch monitor. It shows whether or not the game runs.
	/// </summary>
	private void SyncTouchDeck(ShellViewModel shell)
	{
		TouchDeckSettings s = TouchDeckSettings.Current;
		if (!s.Shown || !IsVisible)
		{
			if (_deck is { IsVisible: true }) _deck.Hide();
			return;
		}
		var screens = Screens.All;
		if (screens.Count == 0) return;
		var screen = s.Screen >= 0 && s.Screen < screens.Count ? screens[s.Screen]
			: screens.LastOrDefault(x => !x.IsPrimary) ?? screens[0];
		if (_deck == null)
		{
			_deck = new Views.TouchDeckWindow(shell);
			_deck.Closed += (object? _, EventArgs _) => _deck = null;
		}
		_deck.PlaceOn(screen, s);
		if (!_deck.IsVisible) _deck.Show(this);
	}

	/// <summary>v2.1: Instruments panels that touch (a group, or snapped edge to edge) share one glass frame.</summary>
	private void JoinTouchingPanels()
	{
		if (!TelemetryPanelsSettings.Instruments) return;
		var shown = _teleWindows.Values.Where(w => w.IsVisible).Select(w => (W: w, X: (double)w.Position.X, Y: (double)w.Position.Y, Wd: w.PixelSize.W, Ht: w.PixelSize.H)).ToList();
		const double near = 3;
		static bool Spans(double a0, double a1, double b0, double b1) => Math.Min(a1, b1) - Math.Max(a0, b0) > 8;
		foreach (var a in shown)
		{
			bool l = false, t = false, r = false, b = false;
			foreach (var o in shown)
			{
				if (o.W == a.W) continue;
				if (Spans(a.Y, a.Y + a.Ht, o.Y, o.Y + o.Ht))
				{
					if (Math.Abs(o.X + o.Wd - a.X) <= near) l = true;
					if (Math.Abs(a.X + a.Wd - o.X) <= near) r = true;
				}
				if (Spans(a.X, a.X + a.Wd, o.X, o.X + o.Wd))
				{
					if (Math.Abs(o.Y + o.Ht - a.Y) <= near) t = true;
					if (Math.Abs(a.Y + a.Ht - o.Y) <= near) b = true;
				}
			}
			a.W.Module.SetJoined(l, t, r, b);
		}
	}

	/// <summary>Party status and Team status on the game (Panels / HUD, Teams &amp; Party).</summary>
	private void SyncGroupPanels(ShellViewModel shell)
	{
		GameWindowState game = shell.GameRect;
		GroupPanelsSettings settings = GroupPanelsSettings.Current;

		Uplink.Protocol.PartyState? party = shell.Core.IsConnected ? shell.Core.Party : null;
		bool partyWanted = settings.Party.Shown && game.Found && shell.Core.PanelBlockedBy("party") == null && party is { InParty: true };
		_partyStatus = SyncGroup(_partyStatus, partyWanted, "Party status", settings.Party, game, shell,
			(padX, padY) => GroupPanelsSettings.Set(GroupPanelsSettings.Current with { Party = GroupPanelsSettings.Current.Party with { PadX = padX, PadY = padY } }));
		if (partyWanted && _partyStatus != null) _partyStatus.Show(party!.Name, PartyLine(party), PartyRows(shell, party));

		var team = shell.Core.EventDesk?.Linked.FirstOrDefault(l => l.TeamName != null);
		var teams = shell.Core.EventDesk?.Teams ?? new();
		bool teamWanted = settings.Team.Shown && game.Found && shell.Core.PanelBlockedBy("team") == null && shell.Core.IsConnected && (team != null || teams.Count > 0);
		_teamStatus = SyncGroup(_teamStatus, teamWanted, "Team status", settings.Team, game, shell,
			(padX, padY) => GroupPanelsSettings.Set(GroupPanelsSettings.Current with { Team = GroupPanelsSettings.Current.Team with { PadX = padX, PadY = padY } }));
		if (teamWanted && _teamStatus != null)
		{
			if (team != null)
			{
				var online = teams.SelectMany(t => t.Members).GroupBy(m => m.Uuid).ToDictionary(g => g.Key, g => g.Any(m => m.Online));
				var rows = team.Seats.Select(seat => new StatusRow(
					(seat.Uuid == team.DriverUuid ? "▶ " : "") + seat.Name, seat.Role, seat.Uuid == team.DriverUuid ? "DRIVING" : null, null,
					online.GetValueOrDefault(seat.Uuid, seat.Uuid == shell.Core.Uuid), seat.Uuid == team.DriverUuid)).ToList();
				_teamStatus.Show(team.TeamName!, team.EventName + " · " + team.Phase.ToLowerInvariant() + (team.MyRole is { } myRole ? " · you: " + myRole : ""), rows);
			}
			else
			{
				var t = teams[0];
				_teamStatus.Show(t.Name, teams.Count > 1 ? $"and {teams.Count - 1} more team{(teams.Count == 2 ? "" : "s")} · not in a team event now" : "not in a team event now",
					t.Members.Select(m => new StatusRow((m.Captain ? "★ " : "") + m.Name, null, null, null, m.Online)).ToList());
			}
		}
	}

	private GroupStatusWindow? SyncGroup(GroupStatusWindow? window, bool wanted, string title, GroupPanelPlace place, GameWindowState game, ShellViewModel shell, Action<int, int> dragged)
	{
		if (!wanted)
		{
			window?.Hide();
			return window;
		}
		if (window == null)
		{
			window = new GroupStatusWindow(title);
			window.Dragged += (x, y) => dragged(x, y);
		}
		window.SetClickThrough(shell.CurrentSettings.HudClickThrough);
		window.SetScale(place.Scale);
		ScreenBox gArea = PanelScreen.Area(game);
		window.PlaceIn(place.Anchor, place.PadX, place.PadY, gArea.X, gArea.Y, gArea.W, gArea.H);
		if (!window.IsVisible) window.Show(this);
		return window;
	}

	private static string PartyLine(Uplink.Protocol.PartyState party)
	{
		if (party.Race is { } race)
			return race.Phase switch
			{
				"Preparing" => $"{race.Name} · ready check: {race.Racers.Count(r => r.State == "Ready")}/{race.Racers.Count} ready",
				"CountingDown" => $"{race.Name} · countdown",
				"Running" => $"{race.Name} · racing",
				"Ended" => $"{race.Name} · finished",
				_ => race.Name
			};
		int online = party.Members.Count(m => m.Online);
		return $"{online} of {party.Members.Count} online";
	}

	private static IReadOnlyList<StatusRow> PartyRows(ShellViewModel shell, Uplink.Protocol.PartyState party)
	{
		var race = party.Race;
		var rows = new List<StatusRow>();
		foreach (var m in party.Members)
		{
			var racer = race?.Racers.FirstOrDefault(r => r.Uuid == m.Uuid);
			string? right;
			if (racer != null)
				right = racer.FinishMs is { } f ? (racer.Place > 0 ? $"P{racer.Place} " : "") + RacePanel.Clock(f)
					: racer.State switch { "Ready" => "ready", "Entered" => "not ready", "Racing" => $"{racer.Passed}/{race!.Gates}", "DidNotStart" => "DNS", _ => racer.State.ToLowerInvariant() };
			else
			{
				double? km = m.Uuid == shell.Core.Uuid ? null : shell.Nav.Targets.FirstOrDefault(t => t.Point.Id == PartyMembers.Prefix + m.Uuid)?.StraightKm;
				right = km is double k ? RouteFormat.ShortDistance(k) : null;
			}
			string colour = shell.PartyLocal.ColourFor(m.Uuid, m.Colour);
			rows.Add(new StatusRow(m.Name + (m.Uuid == shell.Core.Uuid ? " (you)" : ""), string.Join(" · ", new[] { m.Role, m.IsHost ? "host" : null }.Where(x => x != null)), right, colour, m.Online, m.IsHost));
		}
		return rows;
	}

	private AppShell? _appShell;

	private bool _closeConfirmed;

	private void OnDataContextChanged(object? sender, EventArgs e)
	{
		ShellViewModel shell = Shell;
		if (shell != null)
		{
			shell.HudChanged += SyncHud;
			WindowMemory.Restore(this, shell.PlacementOf(RememberedWindow.Main));
			// v1.x: the menu down the left needs a wider window than the old single column.
			MinWidth = 960.0;
			MinHeight = 640.0;
			if (Width < 1100.0) Width = 1280.0;
			if (Height < 720.0) Height = 820.0;
			WindowMemory.FitToScreen(this);
			if (_appShell == null)
			{
				_appShell = new AppShell(this, shell, AppShell.PreviewDesk ?? new ShellEventDeskSource(shell));
				Content = _appShell;
			}
		}
	}

	private void OnOpened(object? sender, EventArgs e)
	{
		// First thing: does the server offer a newer Co-Driver / Co-Pilot? If so, say so before anything else.
		Views.UpdatePanel.PromptAtStart(this, Shell?.Core.ServerWebAddress);
		SyncHud();
		Shell?.ConnectAtStartupAsync();
	}

	private bool _wasTransponder;
	private Views.RallyCardsWindow? _rallyCards;
	private TurnWindow? _deckTurn;

	/// <summary>
	/// v2.1.3: the Turn Arrow on the Touch Deck's racer page. A second turn panel, never shown as a window: its content
	/// sits in the deck, and it gets the same route data as the one on the game. Off when the event doesn't allow it.
	/// </summary>
	private void SyncDeckTurn(ShellViewModel shell)
	{
		if (!Views.DeckRace.WantsTurn && _deckTurn == null) return;
		if (_deckTurn == null)
		{
			_deckTurn = new TurnWindow();
			if (_deckTurn.Content is Control c)
			{
				_deckTurn.Content = null;
				Views.DeckRace.TurnContent = c;
			}
		}
		if (!Views.DeckRace.WantsTurn) return;
		RouteNext? next = shell.Nav.RouteNext;
		if (next == null || shell.Core.PanelBlockedBy("turn") != null)
		{
			_deckTurn.HideRoute();
			return;
		}
		NavTargetViewModel? nextTarget = shell.Nav.Targets.FirstOrDefault((NavTargetViewModel t) => t.Point.Id == next.Target.Point.Id);
		_deckTurn.Show(next, shell.Nav.RouteTurn, nextTarget?.StraightKm, nextTarget?.Fix ?? "", shell.Core.PanelBlockedBy("notes") == null, true, shell.Nav.RouteObstacles);
	}
	private Views.TripMeterWindow? _tripMeter;
	private Views.HeadingTapeWindow? _headingTape;
	private Views.FlightHudWindow? _flightHud;
	private Views.SpeedometerWindow? _speedo;
	private readonly SpeedReading _speed = new SpeedReading();

	/// <summary>The speedometer (Panels / HUD ▸ Speedometer): the game's speed when telemetry sends it, else from your position.</summary>
	private void SyncSpeedometer(ShellViewModel shell)
	{
		DateTime now = DateTime.UtcNow;
		bool want = SpeedometerSettings.Current.Shown && IsVisible && shell.Core.PanelBlockedBy("speedo") == null && VehiclePanels.Fits("speedo");
		if (!want) { if (_speedo is { IsVisible: true }) _speedo.Hide(); return; }
		double? game = GameTelemetrySettings.Current.InstrumentsFromGame ? shell.Telemetry.Fresh(now)?.Vehicle?.SpeedMs : null;
		_speed.Feed(game, shell.Nav.HereLocal, now);
		if (_speedo == null)
		{
			_speedo = new Views.SpeedometerWindow();
			_speedo.Closed += (object? _, EventArgs _) => _speedo = null;
		}
		if (!_speedo.IsVisible) _speedo.Show();
		_speedo.Feed(_speed);
	}

	/// <summary>The flight HUD (Panels / HUD ▸ Flight HUD): flight practice clock, next gate, splits, altitude, TOO HIGH / TOO LOW.</summary>
	private void SyncFlightHud(ShellViewModel shell)
	{
		bool want = FlightHudSettings.Current.Shown && IsVisible && shell.GameRect.Found && shell.Core.PanelBlockedBy("flighthud") == null && VehiclePanels.Fits("flighthud");
		if (want)
		{
			if (_flightHud == null)
			{
				_flightHud = new Views.FlightHudWindow();
				_flightHud.RestartAsked += shell.RestartFlight;
				_flightHud.Closed += (object? _, EventArgs _) => _flightHud = null;
			}
			if (!_flightHud.IsVisible) _flightHud.Show();
			_flightHud.Display(FlightHudModel.Build(shell, DateTime.UtcNow));
		}
		else if (_flightHud is { IsVisible: true }) _flightHud.Hide();
	}
	private readonly System.Collections.Generic.Dictionary<string, Views.PanelGearWindow> _gears = new();

	/// <summary>
	/// A gear on each panel's top-right corner while you're out of the game (Alt+Tab): it opens that panel's settings.
	/// Hidden while you play, so it never covers anything in the game.
	/// </summary>
	private bool _gameWasFront;
	private long _nextRaise;

	/// <summary>
	/// Borderless mode: the game's window can come in front of the panels when it gets focus. While the game is in front,
	/// the panels are put back on top right away when it comes to the front, then about once a second.
	/// </summary>
	private void KeepOnTop(ShellViewModel shell)
	{
		bool front = shell.GameRect.Found && shell.GameForeground;
		long now = Environment.TickCount64;
		bool cameToFront = front && !_gameWasFront;
		_gameWasFront = front;
		if (!front || (!cameToFront && now < _nextRaise)) return;
		_nextRaise = now + 1000;
		foreach (Window? w in new Window?[] { _overlay, _hud, _turn, _navMap, _navToBar, _raceHud, _rallyCards, _tripMeter, _headingTape, _flightHud, _speedo, _partyStatus, _teamStatus, _sideBar, _sideEditor, _deck })
			Uplink.Panel.Interop.Win32Topmost.Raise(w);
		foreach (Views.TelemetryOverlayWindow w in _teleWindows.Values)
			if (w.IsVisible) Uplink.Panel.Interop.Win32Topmost.Raise(w);
	}

	/// <summary>The window a panel is drawn in, when it's open.</summary>
	private Window? PanelWindow(string id) => id switch
	{
		"hud" => _hud,
		"overlay" => null, // the overlay covers the whole game: its gear sits by its settings rect
		"routebar" => _turn,
		"navmap" => _navMap,
		"racepanel" => _raceHud,
		"rallycards" => _rallyCards,
		"tripmeter" => _tripMeter,
		"heading" => _headingTape,
		"flighthud" => _flightHud,
		"speedo" => _speedo,
		"party" => _partyStatus,
		"team" => _teamStatus,
		_ => _teleWindows.GetValueOrDefault(id)
	};

	private void SyncGears(ShellViewModel shell)
	{
		var wanted = new System.Collections.Generic.HashSet<string>();
		GameWindowState game = shell.GameRect;
		if (IsVisible && game.Found && !shell.GameForeground && OverlayExtras.Current.PanelGears && shell.Core.ConfigLockedBy == null)
		{
			var screen = Screens.Primary?.Bounds is { } sb ? ((double)sb.Width, (double)sb.Height) : (1920.0, 1080.0);
			(int X, int Y)? cursor = Uplink.Panel.Interop.Win32Cursor.Position();
			foreach (OverlayPanel p in OverlayPanels.All(shell, screen))
			{
				if (!p.Placeable || !p.GetShown() || shell.Core.PanelBlockedBy(p.Id) != null || !VehiclePanels.Fits(p.Id)) continue;
				OverlayRect r = p.GetRect();
				if (r.W < 30 || r.H < 20) continue;
				// Where the panel really is on the screen (its own window when open), in screen pixels.
				PixelPoint at;
				(int L, int T, int R, int B) box;
				if (PanelWindow(p.Id) is { IsVisible: true } pw && pw.Bounds.Width > 0)
				{
					double sc = pw.RenderScaling > 0 ? pw.RenderScaling : 1.0;
					int w = (int)Math.Round(pw.Bounds.Width * sc), h = (int)Math.Round(pw.Bounds.Height * sc);
					at = new PixelPoint(pw.Position.X + w - (int)Math.Round(30 * sc), pw.Position.Y + (int)Math.Round(4 * sc));
					box = (pw.Position.X, pw.Position.Y, pw.Position.X + w, pw.Position.Y + h);
				}
				else
				{
					at = new PixelPoint((int)Math.Round(game.X + r.X + r.W - 30), (int)Math.Round(game.Y + r.Y + 4));
					box = ((int)Math.Round(game.X + r.X), (int)Math.Round(game.Y + r.Y), (int)Math.Round(game.X + r.X + r.W), (int)Math.Round(game.Y + r.Y + r.H));
				}
				// Only while the cursor is over that panel (or the gear itself): no gears cluttering every panel at once.
				const int Slack = 6;
				if (cursor is { } c && (c.X < box.L - Slack || c.X > box.R + Slack || c.Y < box.T - Slack || c.Y > box.B + Slack)) continue;
				wanted.Add(p.Id);
				if (!_gears.TryGetValue(p.Id, out var gear))
				{
					gear = new Views.PanelGearWindow(p.Id, p.Name);
					_gears[p.Id] = gear;
				}
				if (gear.Position != at) gear.Position = at;
				if (!gear.IsVisible) gear.Show();
			}
		}
		foreach (var (id, gear) in _gears)
			if (!wanted.Contains(id) && gear.IsVisible) gear.Hide();
	}

	/// <summary>The route's points at their bearing from you (the next one marked), and the Nav to target.</summary>
	private static System.Collections.Generic.IReadOnlyList<Views.TapeMark> TapeMarks(ShellViewModel shell)
	{
		var list = new System.Collections.Generic.List<Views.TapeMark>();
		if (shell.Nav.HereLocal is not Vec3 here) return list;
		static Avalonia.Media.Color C(string hex) { (byte r, byte g, byte b) = RouteColours.Rgb(hex); return Avalonia.Media.Color.FromRgb(r, g, b); }
		if (OverlayExtras.Current.HeadingMarkers)
		{
			string? next = shell.Nav.RouteNext?.Target.Point.Id;
			foreach (NavTargetViewModel t in shell.Nav.Targets)
			{
				if (t.Route == null || t.Point.Frame != NavFrame.Local || !string.Equals(t.Point.Container, shell.Nav.HereContainer, StringComparison.OrdinalIgnoreCase)) continue;
				var p = new Vec3(t.Point.X, t.Point.Y, t.Point.Z);
				if (Vec.Distance(here, p) < 0.005) continue;
				bool isNext = t.Point.Id == next;
				list.Add(new Views.TapeMark(NavMapProjection.BearingDeg(here, p), t.Route.Icon, C(t.Route.Colour), isNext, isNext ? t.Point.Name + "  " + RouteFormat.ShortDistance(Vec.Distance(here, p)) : ""));
			}
		}
		// Navigating from the Route Map: the other shown layers' points too, as reference marks (ghosted ones in gray).
		RouteMapSettings rmt = RouteMapSettings.Current;
		if (OverlayExtras.Current.HeadingMarkers && rmt.FromRouteMap)
		{
			foreach (var (routeId, _, coloured) in rmt.RoutesFor(CompareSource.RouteMap, shell.Routes.ActiveId))
			{
				if (shell.Routes.Find(routeId) is not { } refRoute || !string.Equals(refRoute.Container, shell.Nav.HereContainer, StringComparison.OrdinalIgnoreCase)) continue;
				foreach (RoutePoint rp in refRoute.Points.Where(rp => rp.Shown).Take(100))
				{
					var p = new Vec3(rp.X, rp.Y, rp.Z);
					if (Vec.Distance(here, p) < 0.005) continue;
					list.Add(new Views.TapeMark(NavMapProjection.BearingDeg(here, p), rp.Icon, coloured ? C(rp.Colour) : Avalonia.Media.Color.FromRgb(150, 156, 162), false, ""));
				}
			}
		}
		if (shell.ResolveNavTo() is { } nav && Vec.Distance(here, nav.At) > 0.005)
			list.Add(new Views.TapeMark(NavMapProjection.BearingDeg(here, nav.At), "flag", C(nav.Colour), true, "→ " + nav.Name + "  " + RouteFormat.ShortDistance(Vec.Distance(here, nav.At))));
		return list;
	}

	/// <summary>The heading tape (Panels / HUD ▸ Heading tape): your compass heading on a moon or planet.</summary>
	private void SyncHeadingTape(ShellViewModel shell)
	{
		bool want = HeadingTapeSettings.Current.Shown && IsVisible && shell.GameRect.Found && shell.Core.PanelBlockedBy("heading") == null && VehiclePanels.Fits("heading");
		if (want)
		{
			if (_headingTape == null)
			{
				_headingTape = new Views.HeadingTapeWindow();
				_headingTape.Closed += (object? _, EventArgs _) => _headingTape = null;
			}
			if (!_headingTape.IsVisible) _headingTape.Show();
			_headingTape.SetHeading(shell.TapeHeading());
			_headingTape.SetMarkers(TapeMarks(shell));
		}
		else if (_headingTape is { IsVisible: true }) _headingTape.Hide();
	}

	/// <summary>The trip meter (Panels / HUD ▸ Trip meter): shown when switched on, in every mode and in blind and transponder events.</summary>
	private void SyncTripMeter(ShellViewModel shell)
	{
		bool want = TripMeterSettings.Current.Shown && IsVisible && shell.Core.PanelBlockedBy("tripmeter") == null && VehiclePanels.Fits("tripmeter");
		if (want)
		{
			if (_tripMeter == null)
			{
				_tripMeter = new Views.TripMeterWindow();
				_tripMeter.Closed += (object? _, EventArgs _) => _tripMeter = null;
			}
			if (!_tripMeter.IsVisible) _tripMeter.Show();
		}
		else if (_tripMeter is { IsVisible: true }) _tripMeter.Hide();
	}

	/// <summary>
	/// The Rally Cards window: shown when the racer switched it on (Routes ▸ Rally Cards), except in a transponder event that
	/// doesn't allow Rally Cards. Flipped with the Rally Cards keys.
	/// </summary>
	private void SyncRallyCards(ShellViewModel shell)
	{
		bool want = RallyCards.RallyCardsSettings.Current.WindowShown && IsVisible
			&& shell.Core.PanelBlockedBy("rallycards") == null && VehiclePanels.Fits("rallycards");
		if (want)
		{
			if (_rallyCards == null)
			{
				_rallyCards = new Views.RallyCardsWindow();
				_rallyCards.Closed += (object? _, EventArgs _) => _rallyCards = null;
			}
			if (!_rallyCards.IsVisible) _rallyCards.Show();
		}
		else if (_rallyCards is { IsVisible: true }) _rallyCards.Hide();
	}

	private void Tick()
	{
		Shell?.Refresh();
		if (Shell is { } sh)
		{
			sh.Core.TransponderTick(sh.ReaderRunning);
			SyncRallyCards(sh);
			SyncDeckTurn(sh);
			SyncTripMeter(sh);
			SyncHeadingTape(sh);
			SyncFlightHud(sh);
			SyncSpeedometer(sh);
			SyncGears(sh);
			KeepOnTop(sh);
			if (Screens.Primary is { } primary) PanelScreen.MainDisplay = (primary.Bounds.Width, primary.Bounds.Height);
			SyncGroupPanels(sh);
			SyncTelemetryPanels(sh);
			SyncTouchDeck(sh);
			SyncSideBar(sh);
			ReportPanelSizes();
			bool hudBlocked = sh.Core.PanelBlockedBy("hud") != null;
			if (hudBlocked != _wasTransponder)
			{
				_wasTransponder = hudBlocked;
				SyncHud();
			}
		}
		SyncNavOverlay();
		SyncTurn();
		SyncNavMap();
		SyncRaceHud();
		if (Shell is { } shr) RoutePanels(shr);
	}

	/// <summary>
	/// v1.4.3: every panel goes where the racer put it - on the game, in the app's In-App Panels sheet, or in a window of its
	/// own - within what the events in force allow (Views.PanelRouter).
	/// </summary>
	private void RoutePanels(ShellViewModel shell)
	{
		var seen = new List<string>();
		void One(string id, string name, Window? w) { seen.Add(id); Views.PanelRouter.Apply(shell, id, name, w); }
		One("hud", "Game HUD", _hud);
		One("routebar", "Route Bar", _turn);
		One("navmap", "Nav Map", _navMap);
		One("racepanel", "Race Panel", _raceHud);
		One("rallycards", "Rally Cards", _rallyCards);
		One("tripmeter", "Trip Meter", _tripMeter);
		One("heading", "Heading Tape", _headingTape);
		One("flighthud", "Flight HUD", _flightHud);
		One("speedo", "Speedometer", _speedo);
		One("party", "Party Status", _partyStatus);
		One("team", "Team Status", _teamStatus);
		foreach (TelemetryPanelInfo info in TelemetryPanelsSettings.All)
		{
			_teleWindows.TryGetValue(info.Id, out Views.TelemetryOverlayWindow? tw);
			One(info.Id, info.Name, tw);
		}
		Views.PanelRouter.Forget(seen);
	}

	private RaceHudWindow? _raceHud;

	/// <summary>The race panel (Settings ▸ RACE PANEL): start number, STANDBY, 3·2·1·GO, the running time, logged checkpoints.</summary>
	private void SyncRaceHud()
	{
		ShellViewModel shell = Shell;
		if (shell == null || !IsVisible)
		{
			return;
		}
		RaceHudSettings settings = RaceHudSettings.Current;
		GameWindowState game = shell.GameRect;
		RacerRun? run = shell.Core.IsConnected ? shell.Core.Run : null;
		DateTime now = DateTime.UtcNow + (run != null && run.ServerUtc != default ? run.ServerUtc - shell.Core.RunReceivedUtc : TimeSpan.Zero);
		RacePanelView? view = RacePanel.For(run, now, shell.Core.LastStandbyUtc, "Ctrl+" + shell.CurrentSettings.ReadyHotkey);
		// Practice: the race panel shows your practice clock (and the saved run you're racing, with ^ at each checkpoint).
		RaceReadout pr = shell.PracticeReadout;
		if (view == null && shell.CurrentMode == PanelMode.Race && (!string.IsNullOrEmpty(pr.Countdown) || !string.IsNullOrEmpty(pr.Text)))
		{
			var pairs = shell.Ghost.Pairs();
			string vs = shell.Ghost.Opponent is { } g ? "vs ^ " + (g.Driver.Length > 0 ? g.Driver : "saved run") : "PRACTICE";
			string last = pairs.Count > 0 && pairs[^1] is var lp
				? $"{lp.Name}  ^ {(lp.Ghost is { } gm ? RacePanel.Clock(gm) : "—")}  you {(lp.You is { } ym ? RacePanel.Clock(ym) : "—")}" + (lp.Ghost is { } a && lp.You is { } b ? $"  {(b - a >= 0 ? "+" : "−")}{Math.Abs(b - a) / 1000.0:0.0} s" : "")
				: pr.Text ?? "";
			view = new RacePanelView(vs, string.IsNullOrEmpty(pr.Countdown) ? "0:00.0" : pr.Countdown, last, pr.Urgent ? RaceTone.Count : RaceTone.Running);
		}
		// v2.1.4 lap practice: on a route with a start/finish gate, the panel is a lap board.
		List<RaceHudWindow.LapRow>? lapRows = null;
		if (StopwatchPreview != null)
			(view, lapRows) = StopwatchBoard(StopwatchPreview, settings, DateTime.UtcNow);
		else if (LapPreview != null)
			(view, lapRows) = LapBoard(LapPreview, new List<LapRecord>(), settings, DateTime.UtcNow);
		// v2.1.4 stopwatch (its own keys, any mode, no route): shown while running or holding laps, unless an event is on.
		else if (shell.Core.Run == null && shell.Stopwatch.Active)
			(view, lapRows) = StopwatchBoard(shell.Stopwatch, settings, DateTime.UtcNow);
		else if (shell.Core.Run == null && shell.CurrentMode == PanelMode.Race && shell.Laps.Timer is { } lt)
			(view, lapRows) = LapBoard(lt, shell.Laps.Earlier, settings, DateTime.UtcNow);
		if ((LapPreview != null || StopwatchPreview != null) && view != null && Screens.Primary is { } ps)
		{
			// CI: the lap board on the main screen, without the game.
			_raceHud ??= new RaceHudWindow();
			_raceHud.SetScale(settings.Scale);
			_raceHud.PlaceIn(settings.Anchor, settings.PadX, settings.PadY, ps.WorkingArea.X, ps.WorkingArea.Y, ps.WorkingArea.Width, ps.WorkingArea.Height);
			if (!_raceHud.IsVisible) _raceHud.Show(this);
			_raceHud.SetLapSize(settings.LapSize);
			_raceHud.Show(view, now);
			_raceHud.SetLapRows(lapRows);
			return;
		}
		if (!settings.Shown || !game.Found || view == null || shell.Core.PanelBlockedBy("racepanel") != null)
		{
			_raceHud?.Hide();
			return;
		}
		if (_raceHud == null)
		{
			_raceHud = new RaceHudWindow();
			_raceHud.Dragged += (int padX, int padY) => RaceHudSettings.Set(RaceHudSettings.Current with { PadX = padX, PadY = padY });
			_raceHud.Resized += (int by) => RaceHudSettings.Set(RaceHudSettings.Current with { Scale = Math.Round(RaceHudSettings.Current.Scale + by * 0.1, 2) });
		}
		_raceHud.SetClickThrough(shell.CurrentSettings.HudClickThrough);
		_raceHud.SetScale(settings.Scale);
		ScreenBox rArea = PanelScreen.Area(game);
		_raceHud.PlaceIn(settings.Anchor, settings.PadX, settings.PadY, rArea.X, rArea.Y, rArea.W, rArea.H);
		if (!_raceHud.IsVisible)
		{
			_raceHud.Show(this);
		}
		_raceHud.SetLapSize(lapRows != null ? settings.LapSize : "normal");
		_raceHud.Show(view, now);
		_raceHud.SetLapRows(lapRows);
	}

	/// <summary>
	/// The lap board (owner, 1 Jan 2027): the lap under way in big type (00'00"000), the last checkpoint against your best,
	/// then your best lap on top and the latest laps under it, each with its difference to the best and its sectors.
	/// </summary>
	/// <summary>CI: a lap timer with a few made-up laps, shown on the main screen.</summary>
	public static LapTimer? LapPreview;

	/// <summary>CI: drives six laps of a made-up 400 m loop (two checkpoints; one lap misses CP1), then most of a seventh.</summary>
	public static LapTimer SampleLaps()
	{
		const double R = 1000.0;
		Vec3 On(double a, double r = 0.2) => Vec.Scale(Vec.Normalise(new Vec3(R, r * Math.Cos(a * Math.PI / 180), r * Math.Sin(a * Math.PI / 180))), R);
		var loop = new RouteLayer { Name = "Hathor Highlands", Container = "planet" };
		for (int i = 0; i < 6; i++)
		{
			Vec3 v = On(i * 60);
			loop.Points.Add(new RoutePoint { Id = "p" + i, Name = i == 0 ? "Start/Finish" : "T" + i, X = v.X, Y = v.Y, Z = v.Z, Gate = i == 0 ? new RouteGate { Kind = RouteGate.Start } : i is 2 or 4 ? new RouteGate() : null });
		}
		var timer = new LapTimer(LapCircuit.From(loop)!, null);
		double[] lapSeconds = { 74.2, 71.9, 70.4, 72.8, 69.6, 70.9 };
		double total = lapSeconds.Sum() + 20;
		DateTime clock = DateTime.UtcNow.AddSeconds(-total);
		double a = -10;
		timer.Feed(On(a), "planet", clock);
		foreach (var (sec, lap) in lapSeconds.Select((x, i) => (x, i)))
		{
			double step = 360.0 / (sec * 5);
			for (int k = 0; k < sec * 5; k++)
			{
				a += step;
				clock = clock.AddMilliseconds(200);
				double frac = ((a % 360) + 360) % 360;
				timer.Feed(lap == 3 && frac is > 110 and < 130 ? On(a, 0.27) : On(a), "planet", clock);
			}
		}
		for (int k = 0; k < 80; k++) { a += 1; clock = clock.AddMilliseconds(200); timer.Feed(On(a), "planet", clock); }
		return timer;
	}

	private static (RacePanelView View, List<RaceHudWindow.LapRow> Rows) LapBoard(LapTimer t, List<LapRecord> earlier, RaceHudSettings settings, DateTime utc)
	{
		string route = t.Circuit.Name;
		LapRecord? last = t.Laps.Count > 0 ? t.Laps[^1] : null;
		bool justDone = last != null && (utc - last.Utc).TotalSeconds < 5;
		LapRecord? pb = t.PersonalBest;
		string top, big, bottom;
		RaceTone tone = RaceTone.Running;
		if (justDone && last != null)
		{
			top = $"LAP {last.Number} · {route}";
			big = LapTimer.Clock(last.Ms);
			bottom = !last.Valid ? "Doesn't count: " + last.Why
				: t.NewBest ? "NEW BEST LAP"
				: pb != null ? LapTimer.Delta(last.Ms - pb.Ms) + " off your best" : "";
			tone = last.Valid && t.NewBest ? RaceTone.Done : last.Valid ? RaceTone.Running : RaceTone.Out;
		}
		else if (t.State == LapState.OnLap)
		{
			top = $"LAP {t.Laps.Count + 1} · {route}";
			big = LapTimer.Clock(t.LapMs(utc) ?? 0);
			int i = t.Current.Count - 1;
			string next = t.NextCheckpoint < t.Circuit.Checkpoints.Count ? "next " + t.Circuit.Checkpoints[t.NextCheckpoint].Name : "next " + t.Circuit.Start.Name;
			bottom = i >= 0 && t.Current[i] is long split
				? $"{t.Circuit.Checkpoints[i].Name} {LapTimer.Clock(split)}" + (t.LastSplitDelta() is long d ? "  " + LapTimer.Delta(d) + " vs best" : "") + "  ·  " + next
				: (t.Spoiled != null ? "Won't count: " + t.Spoiled + "  ·  " : "") + next;
		}
		else
		{
			top = "LAP PRACTICE · " + route;
			big = "00'00\"000";
			bottom = t.Note ?? "Drive through " + t.Circuit.Start.Name + " to start";
			tone = RaceTone.Ready;
		}
		var rows = new List<RaceHudWindow.LapRow>();
		static string Sec(long? ms) => ms is long v ? $"{v / 1000}\"{v % 1000:000}" : "—";
		bool small = settings.LapSize == "small", large = settings.LapSize == "large";
		bool showSectors = !small && (settings.LapSectors || large);
		string Sectors(LapRecord l) => showSectors && t.Circuit.Checkpoints.Count > 0 ? string.Join(" · ", l.Sectors().Select(Sec)) : "";
		var gold = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Avalonia.Media.Color.FromRgb(255, 196, 61));
		if (pb != null)
			rows.Add(new RaceHudWindow.LapRow("★ BEST", LapTimer.Clock(pb.Ms), "L" + pb.Number, Sectors(pb), gold, false, true));
		if (!small && pb != null && t.Circuit.Checkpoints.Count > 0 && t.BestSectors() is var bs && bs.All(x => x is long))
		{
			long ideal = bs.Sum(x => x!.Value);
			if (ideal < pb.Ms) rows.Add(new RaceHudWindow.LapRow("IDEAL", LapTimer.Clock(ideal), LapTimer.Delta(ideal - pb.Ms), showSectors ? string.Join(" · ", bs.Select(Sec)) : "", null, false, false));
		}
		// The latest laps, newest first: this session's, then earlier ones.
		var latest = t.Laps.AsEnumerable().Reverse().Concat(earlier.AsEnumerable().Reverse()).Take(small ? Math.Min(1, settings.RecentLaps) : settings.RecentLaps);
		foreach (LapRecord l in latest)
		{
			bool thisSession = t.Laps.Contains(l);
			string label = (thisSession ? "L" + l.Number : l.Utc.ToLocalTime().ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture));
			bool isBest = pb != null && l.Valid && l.Ms == pb.Ms && l.Utc == pb.Utc;
			rows.Add(new RaceHudWindow.LapRow(label, LapTimer.Clock(l.Ms), !l.Valid ? l.Why : isBest ? "★ best" : pb != null ? LapTimer.Delta(l.Ms - pb.Ms) : "", Sectors(l), isBest ? gold : null, !l.Valid, false));
		}
		return (new RacePanelView(top, big, bottom, tone), rows);
	}

	/// <summary>CI: a stopwatch with a few laps kept by hand, running.</summary>
	public static LapStopwatch? StopwatchPreview;

	public static LapStopwatch SampleStopwatch()
	{
		var w = new LapStopwatch();
		DateTime t = DateTime.UtcNow.AddSeconds(-140);
		w.StartStop(t);
		foreach (int ms in new[] { 41_207, 39_884, 40_512 }) { t = t.AddMilliseconds(ms); w.Lap(t); }
		return w;
	}

	/// <summary>
	/// The stopwatch on the lap board: the lap under way (or the last one, stopped), then your best and latest laps - the
	/// same look as gate laps, with no route or sectors.
	/// </summary>
	private static (RacePanelView View, List<RaceHudWindow.LapRow> Rows) StopwatchBoard(LapStopwatch w, RaceHudSettings settings, DateTime utc)
	{
		LapRecord? last = w.Laps.Count > 0 ? w.Laps[^1] : null;
		LapRecord? pb = w.PersonalBest;
		bool justDone = last != null && (utc - last.Utc).TotalSeconds < 5;
		string top, big, bottom;
		RaceTone tone = RaceTone.Running;
		if (w.Running && !justDone)
		{
			top = $"STOPWATCH · LAP {w.Laps.Count + 1}";
			big = LapTimer.Clock(w.LapMs(utc) ?? 0);
			bottom = last != null ? $"last L{last.Number} {LapTimer.Clock(last.Ms)}" + (pb != null && last != pb ? "  " + LapTimer.Delta(last.Ms - pb.Ms) + " off your best" : "") : "Lap key keeps the lap · Start/Stop stops";
		}
		else if (last != null)
		{
			top = (w.Running ? "STOPWATCH · " : "STOPPED · ") + "LAP " + last.Number;
			big = LapTimer.Clock(last.Ms);
			bottom = w.NewBest && w.Laps.Count > 1 ? "NEW BEST LAP" : pb != null && last != pb ? LapTimer.Delta(last.Ms - pb.Ms) + " off your best" : w.Running ? "" : "Start/Stop starts again · Reset clears";
			tone = w.NewBest && w.Laps.Count > 1 ? RaceTone.Done : w.Running ? RaceTone.Running : RaceTone.Ready;
		}
		else
		{
			top = "STOPWATCH";
			big = "00'00\"000";
			bottom = "";
			tone = RaceTone.Ready;
		}
		var rows = new List<RaceHudWindow.LapRow>();
		var gold = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Avalonia.Media.Color.FromRgb(255, 196, 61));
		if (pb != null) rows.Add(new RaceHudWindow.LapRow("★ BEST", LapTimer.Clock(pb.Ms), "L" + pb.Number, "", gold, false, true));
		bool small = settings.LapSize == "small";
		foreach (LapRecord l in w.Laps.AsEnumerable().Reverse().Take(small ? Math.Min(1, settings.RecentLaps) : settings.RecentLaps))
		{
			bool isBest = l == pb;
			rows.Add(new RaceHudWindow.LapRow("L" + l.Number, LapTimer.Clock(l.Ms), isBest ? "★ best" : pb != null ? LapTimer.Delta(l.Ms - pb.Ms) : "", "", isBest ? gold : null, false, false));
		}
		return (new RacePanelView(top, big, bottom, tone), rows);
	}

	private NavMapWindow? _navMap;

	/// <summary>The Nav Map (Settings ▸ NAV MAP): shown while navigating on a body, with a position and a heading.</summary>
	private void SyncNavMap()
	{
		ShellViewModel shell = Shell;
		if (shell == null || !IsVisible)
		{
			return;
		}
		if (shell.Core.PanelBlockedBy("navmap") != null)
		{
			// The event switches this panel off (transponder events: only the race panel, Rally Cards, trip meter and heading tape by default).
			_navMap?.Hide();
			_navToBar?.Hide();
			return;
		}
		NavMapSettings settings = shell.Routes.NavMap;
		GameWindowState game = shell.GameRect;
		// Shown whenever it is switched on and the game is found; when something is missing it says so on the map.
		if (!settings.Shown || !game.Found)
		{
			_navMap?.Hide();
			_navToBar?.Hide();
			return;
		}
		NavMapFrame frame = BuildNavMapFrame(shell.Nav, settings, shell.GuidanceOn, shell.NavigationMap, shell.Routes);
		if (shell.ResolveNavTo() is { } navTo && shell.Nav.HereLocal is Vec3 me)
		{
			(double east, double north) = NavMapProjection.Project(me, navTo.At);
			(double right, double ahead) = NavMapProjection.HeadingUp(east, north, frame.HeadingDeg);
			frame = frame with { NavTo = (right, ahead, navTo.Name, Vec.Distance(me, navTo.At), navTo.Colour) };
		}
		if (_navMap == null)
		{
			_navMap = new NavMapWindow();
			_navMap.Dragged += (int padX, int padY) =>
			{
				shell.Routes.SetNavMap(shell.Routes.NavMap with { PadX = padX, PadY = padY });
			};
			_navMap.Zoomed += (int by) => shell.ZoomNavMap(by);
			shell.NavMapRebuildRequested += () => _navMap?.Rebuild();
		}
		_navMap.SetClickThrough(shell.CurrentSettings.HudClickThrough);
		_navMap.SetLook(settings.Size, settings.Shape);
		if (Math.Abs(_navMap.Opacity - settings.Opacity) > 0.001) _navMap.Opacity = settings.Opacity;
		ScreenBox mArea = PanelScreen.Area(game);
		_navMap.PlaceIn(settings.Anchor, settings.PadX, settings.PadY, mArea.X, mArea.Y, mArea.W, mArea.H);
		if (!_navMap.IsVisible)
		{
			_navMap.Show(this);
		}
		_navMap.Draw(frame);
		SyncNavToBar(shell);
	}

	private Views.NavToBarWindow? _navToBar;

	/// <summary>The Nav to bar just above the Nav Map, when switched on.</summary>
	private void SyncNavToBar(ShellViewModel shell)
	{
		if (!OverlayExtras.Current.NavToBar || _navMap is not { IsVisible: true } map)
		{
			if (_navToBar is { IsVisible: true }) _navToBar.Hide();
			return;
		}
		_navToBar ??= new Views.NavToBarWindow(shell);
		// A set width (fits the longest names); narrower only when the Nav Map itself is smaller. Centered over the map.
		const double BarWidth = 340;
		double w = Math.Min(BarWidth, Math.Max(160, map.Width));
		if (Math.Abs(_navToBar.Width - w) > 0.5) _navToBar.Width = w;
		double scale = map.RenderScaling > 0 ? map.RenderScaling : 1.0;
		var at = new PixelPoint(map.Position.X + (int)Math.Round((map.Width - w) / 2 * scale), map.Position.Y - (int)Math.Round(38 * scale));
		if (_navToBar.Position != at) _navToBar.Position = at;
		if (!_navToBar.IsVisible) _navToBar.Show();
	}

	/// <summary>
	/// Everything the Nav Map draws, turned heading-up around the racer. With no position yet, or nothing on this body,
	/// the frame carries a message instead; with no heading yet it is drawn north-up.
	/// </summary>
	/// <param name="navigationOn">Something to navigate by: a track, or a route on the game (v2.1.4: no track needed).</param>
	internal static NavMapFrame BuildNavMapFrame(NavigationViewModel nav, NavMapSettings settings, bool navigationOn, MapDefinition? track, RouteStore? routes = null)
	{
		double rangeNow = settings.AutoZoom ? NavMapSettings.AutoRange(nav.RouteNext?.Km) : settings.RangeKm;
		string? trackName = track?.Name;
		string? trackBody = track?.Frame?.Container;
		// The notes name the route's moon or planet when there's no track, or when the track is elsewhere and you're not on it.
		if (routes?.Active is { Container.Length: > 0 } onGame && (track == null || !string.Equals(trackBody, nav.HereContainer, StringComparison.OrdinalIgnoreCase)))
		{
			trackName = onGame.Name;
			trackBody = onGame.Container;
		}
		if (!navigationOn || nav.HereLocal is not Vec3 here || string.IsNullOrEmpty(nav.HereContainer))
		{
			return NavMapFrame.Message(rangeNow, settings.AutoZoom, NavMapNotes.Note(navigationOn, trackName, trackBody, hasPosition: false, nav.HereContainer, 0, northUp: true) ?? "");
		}
		bool northUp = nav.MapHeadingDeg is not double;
		double heading = nav.MapHeadingDeg ?? 0.0;
		string nextId = nav.RouteNext?.Target.Point.Id;
		System.Collections.Generic.HashSet<string> tied = nav.RouteObstacles.Select(((RouteTarget Target, double? Km) o) => o.Target.Point.Id).ToHashSet(StringComparer.Ordinal);
		System.Collections.Generic.List<NavMapMark> marks = new System.Collections.Generic.List<NavMapMark>();
		foreach (NavTargetViewModel t in nav.Targets)
		{
			if (t.Point.Id.StartsWith("cmp:", StringComparison.Ordinal)) continue; // the overlay's compare route: the Nav Map has its own underlay
			if (t.Point.Frame != NavFrame.Local || !string.Equals(t.Point.Container, nav.HereContainer, StringComparison.OrdinalIgnoreCase) || (t.Route == null && t.Party == null && !settings.TrackPoints))
			{
				continue;
			}
			(double east, double north) = NavMapProjection.Project(here, new Vec3(t.Point.X, t.Point.Y, t.Point.Z));
			(double right, double ahead) = NavMapProjection.HeadingUp(east, north, heading);
			marks.Add(new NavMapMark(t.Point.Id, t.Party?.Name ?? t.Point.Name, t.Route?.Icon ?? "", t.Party?.Colour ?? t.Route?.Colour ?? "#7FE3FF", right, ahead, t.Opacity, t.IsNext, t.Route?.Waypoint ?? false, t.Screen?.OnScreen == true, t.Route != null, t.Route?.Order ?? 0, tied.Contains(t.Point.Id), t.Party != null));
		}
		double? nextKm = nav.RouteNext?.Km;
		string message = NavMapNotes.Note(navigationOn, trackName, trackBody, hasPosition: true, nav.HereContainer, marks.Count, northUp);
		// Routes underneath to compare (Route Map layers, or one route: Panels / HUD ▸ Nav Map ▸ Underlay).
		var underlay = new System.Collections.Generic.List<(System.Collections.Generic.IReadOnlyList<NavMapMark>, double, bool)>();
		if (routes != null)
		{
			RouteMapSettings rm = RouteMapSettings.Current;
			foreach (var (routeId, opacity, coloured) in rm.RoutesFor(rm.EffectiveUnderlay, routes.ActiveId))
			{
				if (routes.Find(routeId) is not { } layer || !string.Equals(layer.Container, nav.HereContainer, StringComparison.OrdinalIgnoreCase)) continue;
				var pts = new System.Collections.Generic.List<NavMapMark>();
				int order = 0;
				foreach (RoutePoint p in layer.Points)
				{
					if (!p.Shown) continue;
					(double east, double north) = NavMapProjection.Project(here, new Vec3(p.X, p.Y, p.Z));
					(double right, double ahead) = NavMapProjection.HeadingUp(east, north, heading);
					pts.Add(new NavMapMark("u:" + layer.Id + ":" + p.Id, p.Name, p.Icon, p.Colour, right, ahead, 1.0, false, RouteTies.IsWaypoint(layer, p), false, true, order++, false));
				}
				// Route Map layers keep their own look (colored or ghosted, and opacity); a single underlay route is ghosted.
				underlay.Add((pts, Math.Clamp(rm.FromRouteMap ? opacity : opacity * rm.UnderlayOpacity, 0.1, 1.0), coloured));
			}
		}
		return new NavMapFrame(rangeNow, settings.AutoZoom, heading, marks, nextId, nextKm) { Note = message, NorthUp = northUp, Underlay = underlay };
	}

	/// <summary>The route bar is showing the next route point (its Notes or Turn panel).</summary>
	private bool RouteBarShown { get; set; }

	private void SyncTurn()
	{
		ShellViewModel shell = Shell;
		if (shell == null || !IsVisible)
		{
			return;
		}
		if (shell.Core.PanelBlockedBy("routebar") != null || !VehiclePanels.Fits("routebar"))
		{
			// The event switches this panel off (transponder events: only the race panel, Rally Cards, trip meter and heading tape by default).
			_turn?.Hide();
			return;
		}
		RouteNext next = shell.Nav.RouteNext;
		GameWindowState game = shell.GameRect;
		// Three panels, each on or off by itself (Settings ▸ ROUTES), in one bar; the show/hide key hides the whole bar.
		RouteStore routes = shell.Routes;
		bool notes = routes.BarShown && routes.NotesShown && next != null && shell.Core.PanelBlockedBy("notes") == null && VehiclePanels.Fits("notes");
		bool turnCard = routes.BarShown && routes.TurnShown && next != null && shell.Core.PanelBlockedBy("turn") == null && VehiclePanels.Fits("turn");
		bool route = notes || turnCard;
		// Position: the event's word when there is one; otherwise against a saved run, in a party race, or P1 on your own.
		RacerPlace place = (routes.BarShown && routes.PlaceShown) ? (shell.Core.LivePlace ?? shell.LocalPlace()) : null;
		if ((!route && place == null) || !game.Found)
		{
			RouteBarShown = false;
			_turn?.Hide();
			return;
		}
		if (_turn == null)
		{
			_turn = new TurnWindow();
			_turn.SetScale(shell.Routes.TurnScale);
			_turn.Dragged += (int offsetX, int padTop) =>
			{
				shell.Routes.SetBarPlacement(shell.Routes.BarAnchor, offsetX, padTop);
			};
			_turn.Scaled += (double scale) =>
			{
				shell.Routes.SetBarScale(scale);
			};
		}
		_turn.SetClickThrough(shell.CurrentSettings.HudClickThrough);
		if (route)
		{
			NavTargetViewModel nextTarget = shell.Nav.Targets.FirstOrDefault((NavTargetViewModel t) => t.Point.Id == next.Target.Point.Id);
			_turn.Show(next, shell.Nav.RouteTurn, nextTarget?.StraightKm, nextTarget?.Fix ?? "", notes, turnCard, shell.Nav.RouteObstacles);
		}
		else
		{
			_turn.HideRoute();
		}
		_turn.ShowPlace((place != null) ? PlaceText.Describe(place) : null);
		// Lined up with the game window every tick, so it follows the game and the ROUTES settings.
		if (Math.Abs(_turn.PanelScale - shell.Routes.TurnScale) > 0.001)
		{
			_turn.SetScale(shell.Routes.TurnScale);
		}
		ScreenBox tArea = PanelScreen.Area(game);
		_turn.PlaceIn(tArea.X, tArea.Y, tArea.W, shell.Routes.BarAnchor, shell.Routes.BarOffsetX, shell.Routes.BarPadTop);
		if (!_turn.IsVisible)
		{
			_turn.Show(this);
		}
		// The overlay's own notes banner stays away only while the bar carries the route.
		RouteBarShown = route;
	}

	private void TitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
		{
			if (e.ClickCount == 2)
			{
				MaximiseOrRestore(sender, e);
			}
			else
			{
				BeginMoveDrag(e);
			}
		}
	}

	private void Minimise(object? sender, RoutedEventArgs e)
	{
		WindowState = WindowState.Minimized;
	}

	private void OpenHelp(object? sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		ShellViewModel shell = dataContext as ShellViewModel;
		if (shell != null)
		{
			HelpWindow helpWindow = new HelpWindow
			{
				DataContext = new HelpViewModel(() => shell.Core.CoreVersion, () => shell.Core.IsConnected)
			};
			WindowMemory.Track(helpWindow, shell, RememberedWindow.Help);
			helpWindow.Show(this);
		}
	}

	private void MaximiseOrRestore(object? sender, RoutedEventArgs e)
	{
		WindowState = ((WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
	}

	private void CloseWindow(object? sender, RoutedEventArgs e)
	{
		Close();
	}

	private void SyncHud()
	{
		ShellViewModel shell = Shell;
		if (shell == null || !IsVisible)
		{
			return;
		}
		if (shell.Core.PanelBlockedBy("hud") != null)
		{
			// The event switches this panel off (transponder events: only the race panel, Rally Cards, trip meter and heading tape by default).
			_hud?.Hide();
			return;
		}
		PanelSettings currentSettings = shell.CurrentSettings;
		if (!currentSettings.HudVisible)
		{
			_hud?.Hide();
			return;
		}
		if (_hud == null)
		{
			_hud = new HudWindow
			{
				DataContext = shell.Hud
			};
			_hud.PositionChanged += (object? _, PixelPointEventArgs _) =>
			{
				if (_hud != null)
				{
					shell.RememberHudPosition(_hud.Position.X, _hud.Position.Y);
				}
			};
			_hud.Show(this);
			_hud.Position = new PixelPoint((int)currentSettings.HudX, (int)currentSettings.HudY);
		}
		else if (!_hud.IsVisible)
		{
			_hud.Show(this);
		}
		_hud.Opacity = currentSettings.HudOpacity;
		_hud.SetClickThrough(currentSettings.HudClickThrough);
	}

	private void SyncNavOverlay()
	{
		ShellViewModel shell = Shell;
		if (shell == null || !IsVisible)
		{
			return;
		}
		if (shell.Core.PanelBlockedBy("overlay") != null)
		{
			// The event switches this panel off (transponder events: only the race panel, Rally Cards, trip meter and heading tape by default).
			_overlay?.Hide();
			return;
		}
		if (!shell.NavOverlayWanted)
		{
			_overlay?.Hide();
			return;
		}
		if (_overlay == null)
		{
			_overlay = new NavOverlayWindow();
			_overlay.Show(this);
		}
		else if (!_overlay.IsVisible)
		{
			_overlay.Show(this);
		}
		_overlay.Opacity = shell.CurrentSettings.NavOverlayOpacity;
		_overlay.Track(shell.GameRect);
		// With the route bar showing, the notes are in the bar; the overlay draws the markers only.
		// The next point's notes live in the route bar (its Notes panel), so the overlay draws no banner of its own.
		_overlay.Draw(shell.Nav.Targets, null, shell.Nav.RouteShortLabels);
		// Flight courses: the gates themselves (circles facing you, or the planes' rectangles), when shown.
		_overlay.DrawGates(shell.FlightGateOutlines());
	}

	private void OnClosing(object? sender, WindowClosingEventArgs e)
	{
		_appShell?.RoutesView?.FlushPending();
		// Unsaved route edits - from the Routes editor or the Route Map - are asked about before closing.
		if (!_closeConfirmed && _appShell != null && (_appShell.RoutesView is { HasUnsaved: true } || (Shell?.Routes.Unsaved.Count ?? 0) > 0))
		{
			e.Cancel = true;
			_appShell.Show("routes");
			Dispatcher.UIThread.Post(async () =>
			{
				if (_appShell.RoutesView is not { } routes) { _closeConfirmed = true; Close(); return; }
				if (await routes.AskSaveOrDiscardAsync())
				{
					_closeConfirmed = true;
					Close();
				}
			});
			return;
		}
		ShellViewModel shell = Shell;
		if (shell != null)
		{
			shell.RememberWindow(RememberedWindow.Main, WindowMemory.Take(this, shell.PlacementOf(RememberedWindow.Main)));
			foreach (Window item in OwnedWindows.Where((Window w) => w != _hud && w != _overlay && w != _turn && w != _navMap && w != _raceHud && w != _partyStatus && w != _teamStatus).ToList())
			{
				item.Close();
			}
		}
		_timer.Stop();
		_navMap?.Close();
		_raceHud?.Close();
		_overlay?.Close();
		_hud?.Close();
		_turn?.Close();
		_flightHud?.Close();
		_speedo?.Close();
		_headingTape?.Close();
		_tripMeter?.Close();
		_rallyCards?.Close();
		_partyStatus?.Close();
		_teamStatus?.Close();
		foreach (Views.TelemetryOverlayWindow w in _teleWindows.Values.ToList()) w.Close();
		// Everything else Co-Driver opened - the panels' gears, their settings windows, previews and pop-outs - closes too,
		// so nothing is left on screen or in Task Manager once the app is closed (v1.4).
		CloseEveryOtherWindow();
		Shell?.Dispose();
		// A last safety net: if something still holds the process (a stuck window or a worker thread), end it shortly after.
		new System.Threading.Thread(() =>
		{
			System.Threading.Thread.Sleep(8000);
			Environment.Exit(0);
		}) { IsBackground = true, Name = "Uplink exit guard" }.Start();
	}

	private void CloseEveryOtherWindow()
	{
		if (Application.Current?.ApplicationLifetime is not Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop) return;
		foreach (Window w in desktop.Windows.Where(w => w != this).ToList())
		{
			try { w.Close(); }
			catch (Exception) { }
		}
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
		INameScope nameScope = this.FindNameScope();
		TitleBar = ((nameScope != null) ? nameScope.Find<Grid>("TitleBar") : null);
		Deck = ((nameScope != null) ? nameScope.Find<Border>("Deck") : null);
	}

	[CompilerGenerated]
	private unsafe static void _0021XamlIlPopulate(IServiceProvider P_0, MainWindow P_1)
	{
		XamlIlContext.Context<MainWindow> context = new XamlIlContext.Context<MainWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FMainWindow_002Eaxaml.Singleton }, "avares://Uplink.Panel/MainWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		P_1.Title = "Interstellar Uplink";
		P_1.Icon = (WindowIcon)new IconTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/uplink.ico");
		P_1.Width = 620.0;
		P_1.MinWidth = 520.0;
		P_1.Height = 900.0;
		P_1.MinHeight = 600.0;
		P_1.Background = UiTheme.Brush(4278520845u);
		P_1.ExtendClientAreaToDecorationsHint = true;
		P_1.ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome;
		P_1.ExtendClientAreaTitleBarHeightHint = -1.0;
		Grid grid2;
		Grid grid = (grid2 = new Grid());
		((ISupportInitialize)grid).BeginInit();
		P_1.Content = grid;
		Grid grid4;
		Grid grid3 = (grid4 = grid2);
		context.PushParent(grid4);
		Grid grid5 = grid4;
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 5;
		rowDefinitions.Add(new RowDefinition(new GridLength(34.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(1.0, GridUnitType.Star)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid5.RowDefinitions = rowDefinitions;
		Controls children = grid5.Children;
		Grid grid7;
		Grid grid6 = (grid7 = new Grid());
		((ISupportInitialize)grid6).BeginInit();
		children.Add(grid6);
		Grid grid8 = (grid4 = grid7);
		context.PushParent(grid4);
		Grid grid9 = grid4;
		Grid.SetRow(grid9, 0);
		grid9.Name = "TitleBar";
		object element = grid9;
		context.AvaloniaNameScope.Register("TitleBar", element);
		grid9.Background = UiTheme.Brush(4278652946u);
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 4;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid9.ColumnDefinitions = columnDefinitions;
		grid9.AddHandler(InputElement.PointerPressedEvent, context.RootObject.TitleBarPointerPressed);
		Controls children2 = grid9.Children;
		StackPanel stackPanel2;
		StackPanel stackPanel = (stackPanel2 = new StackPanel());
		((ISupportInitialize)stackPanel).BeginInit();
		children2.Add(stackPanel);
		StackPanel stackPanel4;
		StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
		context.PushParent(stackPanel4);
		StackPanel stackPanel5 = stackPanel4;
		Grid.SetColumn(stackPanel5, 0);
		stackPanel5.Orientation = Orientation.Horizontal;
		stackPanel5.VerticalAlignment = VerticalAlignment.Center;
		Controls children3 = stackPanel5.Children;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		children3.Add(textBlock);
		textBlock2.Classes.Add("heading");
		textBlock2.Text = "INTERSTELLAR UPLINK";
		textBlock2.Margin = new Thickness(16.0, 0.0, 12.0, 0.0);
		textBlock2.VerticalAlignment = VerticalAlignment.Center;
		textBlock2.FontSize = 12.0;
		((ISupportInitialize)textBlock2).EndInit();
		Controls children4 = stackPanel5.Children;
		Border border2;
		Border border = (border2 = new Border());
		((ISupportInitialize)border).BeginInit();
		children4.Add(border);
		Border border4;
		Border border3 = (border4 = border2);
		context.PushParent(border4);
		Border border5 = border4;
		border5.Classes.Add("seg");
		StackPanel stackPanel7;
		StackPanel stackPanel6 = (stackPanel7 = new StackPanel());
		((ISupportInitialize)stackPanel6).BeginInit();
		border5.Child = stackPanel6;
		StackPanel stackPanel8 = (stackPanel4 = stackPanel7);
		context.PushParent(stackPanel4);
		StackPanel stackPanel9 = stackPanel4;
		stackPanel9.Orientation = Orientation.Horizontal;
		Controls children5 = stackPanel9.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children5.Add(button);
		Button button4;
		Button button3 = (button4 = button2);
		context.PushParent(button4);
		Button button5 = button4;
		button5.Classes.Add("seg");
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsSimple_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = "class:on";
		CompiledBindingExtension compiledBindingExtension2 = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		IBinding source = compiledBindingExtension2;
		button5.BindClass("on", source, null);
		button5.Content = "Simple";
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowSimpleCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button5, commandProperty, binding);
		context.PopParent();
		((ISupportInitialize)button3).EndInit();
		Controls children6 = stackPanel9.Children;
		Button button7;
		Button button6 = (button7 = new Button());
		((ISupportInitialize)button6).BeginInit();
		children6.Add(button6);
		Button button8 = (button4 = button7);
		context.PushParent(button4);
		Button button9 = button4;
		button9.Classes.Add("seg");
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsAdvanced_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = "class:on";
		CompiledBindingExtension compiledBindingExtension5 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		source = compiledBindingExtension5;
		button9.BindClass("on", source, null);
		button9.Content = "Advanced";
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowAdvancedCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button9, commandProperty2, binding2);
		context.PopParent();
		((ISupportInitialize)button8).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel8).EndInit();
		context.PopParent();
		((ISupportInitialize)border3).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel3).EndInit();
		Controls children7 = grid9.Children;
		StackPanel stackPanel11;
		StackPanel stackPanel10 = (stackPanel11 = new StackPanel());
		((ISupportInitialize)stackPanel10).BeginInit();
		children7.Add(stackPanel10);
		StackPanel stackPanel12 = (stackPanel4 = stackPanel11);
		context.PushParent(stackPanel4);
		StackPanel stackPanel13 = stackPanel4;
		Grid.SetColumn(stackPanel13, 2);
		stackPanel13.Orientation = Orientation.Horizontal;
		stackPanel13.Spacing = 6.0;
		stackPanel13.VerticalAlignment = VerticalAlignment.Center;
		stackPanel13.Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECoreVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(stackPanel13, isVisibleProperty, binding3);
		CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension9 = compiledBindingExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(stackPanel13, compiledBindingExtension9);
		Controls children8 = stackPanel13.Children;
		Avalonia.Controls.Panel panel2;
		Avalonia.Controls.Panel panel = (panel2 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel).BeginInit();
		children8.Add(panel);
		Avalonia.Controls.Panel panel4;
		Avalonia.Controls.Panel panel3 = (panel4 = panel2);
		context.PushParent(panel4);
		Avalonia.Controls.Panel panel5 = panel4;
		panel5.Width = 7.0;
		panel5.Height = 7.0;
		panel5.VerticalAlignment = VerticalAlignment.Center;
		Controls children9 = panel5.Children;
		Ellipse ellipse2;
		Ellipse ellipse = (ellipse2 = new Ellipse());
		((ISupportInitialize)ellipse).BeginInit();
		children9.Add(ellipse);
		ellipse2.Width = 7.0;
		ellipse2.Height = 7.0;
		Styles styles = ellipse2.Styles;
		Style style = new Style();
		style.Selector = ((Selector?)null).OfType(typeof(Ellipse));
		Setter setter = new Setter();
		setter.Property = Shape.FillProperty;
		setter.Value = UiTheme.Brush(4285294942u);
		style.Add(setter);
		styles.Add(style);
		((ISupportInitialize)ellipse2).EndInit();
		Controls children10 = panel5.Children;
		Ellipse ellipse4;
		Ellipse ellipse3 = (ellipse4 = new Ellipse());
		((ISupportInitialize)ellipse3).BeginInit();
		children10.Add(ellipse3);
		Ellipse ellipse6;
		Ellipse ellipse5 = (ellipse6 = ellipse4);
		context.PushParent(ellipse6);
		Ellipse ellipse7 = ellipse6;
		ellipse7.Width = 7.0;
		ellipse7.Height = 7.0;
		ellipse7.Fill = UiTheme.Brush(4284473504u);
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension10 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002EIsConnected_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(ellipse7, isVisibleProperty2, binding4);
		context.PopParent();
		((ISupportInitialize)ellipse5).EndInit();
		Controls children11 = panel5.Children;
		Ellipse ellipse9;
		Ellipse ellipse8 = (ellipse9 = new Ellipse());
		((ISupportInitialize)ellipse8).BeginInit();
		children11.Add(ellipse8);
		Ellipse ellipse10 = (ellipse6 = ellipse9);
		context.PushParent(ellipse6);
		Ellipse ellipse11 = ellipse6;
		ellipse11.Width = 7.0;
		ellipse11.Height = 7.0;
		ellipse11.Fill = UiTheme.Brush(4294926189u);
		StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002EIsRejected_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(ellipse11, isVisibleProperty3, binding5);
		context.PopParent();
		((ISupportInitialize)ellipse10).EndInit();
		context.PopParent();
		((ISupportInitialize)panel3).EndInit();
		Controls children12 = stackPanel13.Children;
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = new TextBlock());
		((ISupportInitialize)textBlock3).BeginInit();
		children12.Add(textBlock3);
		TextBlock textBlock6;
		TextBlock textBlock5 = (textBlock6 = textBlock4);
		context.PushParent(textBlock6);
		TextBlock textBlock7 = textBlock6;
		textBlock7.Classes.Add("label");
		textBlock7.FontSize = 9.5;
		textBlock7.Text = "as";
		textBlock7.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<bool> isVisibleProperty4 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension12 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002ESignedInAs_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = StringConverters.IsNotNullOrEmpty
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding6 = compiledBindingExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock7, isVisibleProperty4, binding6);
		context.PopParent();
		((ISupportInitialize)textBlock5).EndInit();
		Controls children13 = stackPanel13.Children;
		TextBlock textBlock9;
		TextBlock textBlock8 = (textBlock9 = new TextBlock());
		((ISupportInitialize)textBlock8).BeginInit();
		children13.Add(textBlock8);
		TextBlock textBlock10 = (textBlock6 = textBlock9);
		context.PushParent(textBlock6);
		TextBlock textBlock11 = textBlock6;
		textBlock11.Classes.Add("value");
		textBlock11.FontSize = 11.0;
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension13 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002ESignedInAs_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding7 = compiledBindingExtension13.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock11, textProperty, binding7);
		textBlock11.VerticalAlignment = VerticalAlignment.Center;
		textBlock11.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock11.MaxWidth = 160.0;
		context.PopParent();
		((ISupportInitialize)textBlock10).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel12).EndInit();
		Controls children14 = grid9.Children;
		StackPanel stackPanel15;
		StackPanel stackPanel14 = (stackPanel15 = new StackPanel());
		((ISupportInitialize)stackPanel14).BeginInit();
		children14.Add(stackPanel14);
		Grid.SetColumn(stackPanel15, 3);
		stackPanel15.Orientation = Orientation.Horizontal;
		Controls children15 = stackPanel15.Children;
		Button button11;
		Button button10 = (button11 = new Button());
		((ISupportInitialize)button10).BeginInit();
		children15.Add(button10);
		button11.Classes.Add("chrome");
		button11.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.OpenHelp), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		button11.Content = "?";
		ToolTip.SetTip(button11, "Help - which version this is");
		((ISupportInitialize)button11).EndInit();
		Controls children16 = stackPanel15.Children;
		Button button13;
		Button button12 = (button13 = new Button());
		((ISupportInitialize)button12).BeginInit();
		children16.Add(button12);
		button13.Classes.Add("chrome");
		button13.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.Minimise), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		button13.Content = "–";
		ToolTip.SetTip(button13, "Minimise");
		((ISupportInitialize)button13).EndInit();
		Controls children17 = stackPanel15.Children;
		Button button15;
		Button button14 = (button15 = new Button());
		((ISupportInitialize)button14).BeginInit();
		children17.Add(button14);
		button15.Classes.Add("chrome");
		button15.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.MaximiseOrRestore), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		button15.Content = "□";
		ToolTip.SetTip(button15, "Maximise");
		((ISupportInitialize)button15).EndInit();
		Controls children18 = stackPanel15.Children;
		Button button17;
		Button button16 = (button17 = new Button());
		((ISupportInitialize)button16).BeginInit();
		children18.Add(button16);
		button17.Classes.Add("chrome");
		button17.Classes.Add("close");
		button17.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.CloseWindow), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		button17.Content = "✕";
		ToolTip.SetTip(button17, "Close");
		((ISupportInitialize)button17).EndInit();
		((ISupportInitialize)stackPanel15).EndInit();
		context.PopParent();
		((ISupportInitialize)grid8).EndInit();
		Controls children19 = grid5.Children;
		Border border7;
		Border border6 = (border7 = new Border());
		((ISupportInitialize)border6).BeginInit();
		children19.Add(border6);
		Border border8 = (border4 = border7);
		context.PushParent(border4);
		Border border9 = border4;
		Grid.SetRow(border9, 1);
		border9.Name = "Deck";
		element = border9;
		context.AvaloniaNameScope.Register("Deck", element);
		StyledProperty<bool> isVisibleProperty5 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension14 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsAdvanced_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding8 = compiledBindingExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border9, isVisibleProperty5, binding8);
		border9.Background = UiTheme.Brush(4278587667u);
		border9.BorderBrush = UiTheme.Brush(4279385927u);
		border9.BorderThickness = new Thickness(0.0, 1.0, 0.0, 1.0);
		border9.Padding = new Thickness(16.0, 8.0, 16.0, 12.0);
		StackPanel stackPanel17;
		StackPanel stackPanel16 = (stackPanel17 = new StackPanel());
		((ISupportInitialize)stackPanel16).BeginInit();
		border9.Child = stackPanel16;
		StackPanel stackPanel18 = (stackPanel4 = stackPanel17);
		context.PushParent(stackPanel4);
		StackPanel stackPanel19 = stackPanel4;
		stackPanel19.Spacing = 8.0;
		Controls children20 = stackPanel19.Children;
		Grid grid11;
		Grid grid10 = (grid11 = new Grid());
		((ISupportInitialize)grid10).BeginInit();
		children20.Add(grid10);
		Grid grid12 = (grid4 = grid11);
		context.PushParent(grid4);
		Grid grid13 = grid4;
		ColumnDefinitions columnDefinitions2 = new ColumnDefinitions();
		columnDefinitions2.Capacity = 4;
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid13.ColumnDefinitions = columnDefinitions2;
		grid13.MinHeight = 30.0;
		Controls children21 = grid13.Children;
		Border border11;
		Border border10 = (border11 = new Border());
		((ISupportInitialize)border10).BeginInit();
		children21.Add(border10);
		Border border12 = (border4 = border11);
		context.PushParent(border4);
		Border border13 = border4;
		Grid.SetColumn(border13, 0);
		border13.Classes.Add("badge");
		StyledProperty<IBrush?> borderBrushProperty = Border.BorderBrushProperty;
		CompiledBindingExtension compiledBindingExtension15 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EDeckModeBrush_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Border.BorderBrushProperty;
		CompiledBindingExtension binding9 = compiledBindingExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border13, borderBrushProperty, binding9);
		border13.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock13;
		TextBlock textBlock12 = (textBlock13 = new TextBlock());
		((ISupportInitialize)textBlock12).BeginInit();
		border13.Child = textBlock12;
		TextBlock textBlock14 = (textBlock6 = textBlock13);
		context.PushParent(textBlock6);
		TextBlock textBlock15 = textBlock6;
		StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension16 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EDeckMode_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding10 = compiledBindingExtension16.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock15, textProperty2, binding10);
		StyledProperty<IBrush?> foregroundProperty = TextBlock.ForegroundProperty;
		CompiledBindingExtension compiledBindingExtension17 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EDeckModeBrush_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		CompiledBindingExtension binding11 = compiledBindingExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock15, foregroundProperty, binding11);
		textBlock15.FontWeight = FontWeight.Bold;
		textBlock15.FontSize = 12.0;
		textBlock15.LetterSpacing = 1.4;
		context.PopParent();
		((ISupportInitialize)textBlock14).EndInit();
		context.PopParent();
		((ISupportInitialize)border12).EndInit();
		Controls children22 = grid13.Children;
		TextBlock textBlock17;
		TextBlock textBlock16 = (textBlock17 = new TextBlock());
		((ISupportInitialize)textBlock16).BeginInit();
		children22.Add(textBlock16);
		TextBlock textBlock18 = (textBlock6 = textBlock17);
		context.PushParent(textBlock6);
		TextBlock textBlock19 = textBlock6;
		Grid.SetColumn(textBlock19, 1);
		textBlock19.Classes.Add("label");
		textBlock19.FontSize = 12.0;
		textBlock19.Margin = new Thickness(12.0, 0.0, 12.0, 0.0);
		textBlock19.VerticalAlignment = VerticalAlignment.Center;
		textBlock19.TextWrapping = TextWrapping.Wrap;
		textBlock19.MaxLines = 2;
		textBlock19.TextTrimming = TextTrimming.CharacterEllipsis;
		StyledProperty<string?> textProperty3 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension18 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EDeckModeDescription_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding12 = compiledBindingExtension18.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock19, textProperty3, binding12);
		CompiledBindingExtension compiledBindingExtension19 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EDeckModeDescription_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension20 = compiledBindingExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(textBlock19, compiledBindingExtension20);
		context.PopParent();
		((ISupportInitialize)textBlock18).EndInit();
		Controls children23 = grid13.Children;
		StackPanel stackPanel21;
		StackPanel stackPanel20 = (stackPanel21 = new StackPanel());
		((ISupportInitialize)stackPanel20).BeginInit();
		children23.Add(stackPanel20);
		StackPanel stackPanel22 = (stackPanel4 = stackPanel21);
		context.PushParent(stackPanel4);
		StackPanel stackPanel23 = stackPanel4;
		Grid.SetColumn(stackPanel23, 2);
		stackPanel23.Orientation = Orientation.Horizontal;
		stackPanel23.Spacing = 6.0;
		stackPanel23.VerticalAlignment = VerticalAlignment.Center;
		stackPanel23.Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
		StyledProperty<bool> isVisibleProperty6 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension21 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECaptureToolsVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding13 = compiledBindingExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(stackPanel23, isVisibleProperty6, binding13);
		Controls children24 = stackPanel23.Children;
		ToggleSwitch toggleSwitch2;
		ToggleSwitch toggleSwitch = (toggleSwitch2 = new ToggleSwitch());
		((ISupportInitialize)toggleSwitch).BeginInit();
		children24.Add(toggleSwitch);
		ToggleSwitch toggleSwitch4;
		ToggleSwitch toggleSwitch3 = (toggleSwitch4 = toggleSwitch2);
		context.PushParent(toggleSwitch4);
		ToggleSwitch toggleSwitch5 = toggleSwitch4;
		StyledProperty<bool?> isCheckedProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension22 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECaptureOn_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding14 = compiledBindingExtension22.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(toggleSwitch5, isCheckedProperty, binding14);
		toggleSwitch5.OnContent = "Capture";
		toggleSwitch5.OffContent = "Capture";
		ToolTip.SetTip(toggleSwitch5, "Capture Boxes - store images with captured HUD frames, in any mode, while the engine runs");
		context.PopParent();
		((ISupportInitialize)toggleSwitch3).EndInit();
		Controls children25 = stackPanel23.Children;
		TextBlock textBlock21;
		TextBlock textBlock20 = (textBlock21 = new TextBlock());
		((ISupportInitialize)textBlock20).BeginInit();
		children25.Add(textBlock20);
		TextBlock textBlock22 = (textBlock6 = textBlock21);
		context.PushParent(textBlock6);
		TextBlock textBlock23 = textBlock6;
		StyledProperty<string?> textProperty4 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension23 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECapturingText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding15 = compiledBindingExtension23.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock23, textProperty4, binding15);
		textBlock23.Width = 52.0;
		textBlock23.FontSize = 11.0;
		textBlock23.FontWeight = FontWeight.Bold;
		textBlock23.LetterSpacing = 1.0;
		textBlock23.Foreground = UiTheme.Brush(4294938957u);
		textBlock23.VerticalAlignment = VerticalAlignment.Center;
		ToolTip.SetTip(textBlock23, "HUD frames are being saved now");
		context.PopParent();
		((ISupportInitialize)textBlock22).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel22).EndInit();
		Controls children26 = grid13.Children;
		Button button19;
		Button button18 = (button19 = new Button());
		((ISupportInitialize)button18).BeginInit();
		children26.Add(button18);
		Button button20 = (button4 = button19);
		context.PushParent(button4);
		Button button21 = button4;
		Grid.SetColumn(button21, 3);
		button21.Classes.Add("link");
		button21.Content = "change ▸";
		button21.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<ICommand?> commandProperty3 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension24 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowSetupCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding16 = compiledBindingExtension24.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button21, commandProperty3, binding16);
		ToolTip.SetTip(button21, "The mode is chosen on SETUP");
		context.PopParent();
		((ISupportInitialize)button20).EndInit();
		context.PopParent();
		((ISupportInitialize)grid12).EndInit();
		Controls children27 = stackPanel19.Children;
		Grid grid15;
		Grid grid14 = (grid15 = new Grid());
		((ISupportInitialize)grid14).BeginInit();
		children27.Add(grid14);
		Grid grid16 = (grid4 = grid15);
		context.PushParent(grid4);
		Grid grid17 = grid4;
		ColumnDefinitions columnDefinitions3 = new ColumnDefinitions();
		columnDefinitions3.Capacity = 2;
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(11.0, GridUnitType.Star)));
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(20.0, GridUnitType.Star)));
		grid17.ColumnDefinitions = columnDefinitions3;
		grid17.ColumnSpacing = 12.0;
		Controls children28 = grid17.Children;
		Button button23;
		Button button22 = (button23 = new Button());
		((ISupportInitialize)button22).BeginInit();
		children28.Add(button22);
		Button button24 = (button4 = button23);
		context.PushParent(button4);
		Button button25 = button4;
		Grid.SetColumn(button25, 0);
		button25.Height = 58.0;
		button25.HorizontalAlignment = HorizontalAlignment.Stretch;
		button25.Classes.Add("start");
		CompiledBindingExtension compiledBindingExtension25 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EStartIsStop_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = "class:stop";
		CompiledBindingExtension compiledBindingExtension26 = compiledBindingExtension25.ProvideValue(context);
		context.ProvideTargetProperty = null;
		source = compiledBindingExtension26;
		button25.BindClass("stop", source, null);
		CompiledBindingExtension compiledBindingExtension27 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EStartIsConnect_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = "class:connect";
		CompiledBindingExtension compiledBindingExtension28 = compiledBindingExtension27.ProvideValue(context);
		context.ProvideTargetProperty = null;
		source = compiledBindingExtension28;
		button25.BindClass("connect", source, null);
		CompiledBindingExtension compiledBindingExtension29 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EStartIsBusy_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = "class:busy";
		CompiledBindingExtension compiledBindingExtension30 = compiledBindingExtension29.ProvideValue(context);
		context.ProvideTargetProperty = null;
		source = compiledBindingExtension30;
		button25.BindClass("busy", source, null);
		StyledProperty<ICommand?> commandProperty4 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension31 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EPressBigButtonCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding17 = compiledBindingExtension31.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button25, commandProperty4, binding17);
		StackPanel stackPanel25;
		StackPanel stackPanel24 = (stackPanel25 = new StackPanel());
		((ISupportInitialize)stackPanel24).BeginInit();
		button25.Content = stackPanel24;
		StackPanel stackPanel26 = (stackPanel4 = stackPanel25);
		context.PushParent(stackPanel4);
		StackPanel stackPanel27 = stackPanel4;
		stackPanel27.Spacing = 2.0;
		stackPanel27.HorizontalAlignment = HorizontalAlignment.Center;
		Controls children29 = stackPanel27.Children;
		TextBlock textBlock25;
		TextBlock textBlock24 = (textBlock25 = new TextBlock());
		((ISupportInitialize)textBlock24).BeginInit();
		children29.Add(textBlock24);
		TextBlock textBlock26 = (textBlock6 = textBlock25);
		context.PushParent(textBlock6);
		TextBlock textBlock27 = textBlock6;
		StyledProperty<string?> textProperty5 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension32 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EStartText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding18 = compiledBindingExtension32.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock27, textProperty5, binding18);
		textBlock27.FontWeight = FontWeight.Bold;
		textBlock27.FontSize = 13.0;
		textBlock27.LetterSpacing = 1.0;
		textBlock27.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock27.TextTrimming = TextTrimming.CharacterEllipsis;
		context.PopParent();
		((ISupportInitialize)textBlock26).EndInit();
		Controls children30 = stackPanel27.Children;
		TextBlock textBlock29;
		TextBlock textBlock28 = (textBlock29 = new TextBlock());
		((ISupportInitialize)textBlock28).BeginInit();
		children30.Add(textBlock28);
		TextBlock textBlock30 = (textBlock6 = textBlock29);
		context.PushParent(textBlock6);
		TextBlock textBlock31 = textBlock6;
		StyledProperty<string?> textProperty6 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension33 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EStartDetail_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding19 = compiledBindingExtension33.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock31, textProperty6, binding19);
		textBlock31.FontSize = 11.0;
		textBlock31.Opacity = 0.8;
		textBlock31.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock31.TextTrimming = TextTrimming.CharacterEllipsis;
		context.PopParent();
		((ISupportInitialize)textBlock30).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel26).EndInit();
		context.PopParent();
		((ISupportInitialize)button24).EndInit();
		Controls children31 = grid17.Children;
		Grid grid19;
		Grid grid18 = (grid19 = new Grid());
		((ISupportInitialize)grid18).BeginInit();
		children31.Add(grid18);
		Grid grid20 = (grid4 = grid19);
		context.PushParent(grid4);
		Grid grid21 = grid4;
		Grid.SetColumn(grid21, 1);
		ColumnDefinitions columnDefinitions4 = new ColumnDefinitions();
		columnDefinitions4.Capacity = 2;
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid21.ColumnDefinitions = columnDefinitions4;
		RowDefinitions rowDefinitions2 = new RowDefinitions();
		rowDefinitions2.Capacity = 2;
		rowDefinitions2.Add(new RowDefinition(new GridLength(1.0, GridUnitType.Star)));
		rowDefinitions2.Add(new RowDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid21.RowDefinitions = rowDefinitions2;
		grid21.ColumnSpacing = 6.0;
		grid21.RowSpacing = 6.0;
		Controls children32 = grid21.Children;
		Border border15;
		Border border14 = (border15 = new Border());
		((ISupportInitialize)border14).BeginInit();
		children32.Add(border14);
		Border border16 = (border4 = border15);
		context.PushParent(border4);
		Border border17 = border4;
		Grid.SetRow(border17, 0);
		Grid.SetColumn(border17, 0);
		border17.Classes.Add("chip");
		CompiledBindingExtension compiledBindingExtension34 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EGameStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension35 = compiledBindingExtension34.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(border17, compiledBindingExtension35);
		Grid grid23;
		Grid grid22 = (grid23 = new Grid());
		((ISupportInitialize)grid22).BeginInit();
		border17.Child = grid22;
		Grid grid24 = (grid4 = grid23);
		context.PushParent(grid4);
		Grid grid25 = grid4;
		ColumnDefinitions columnDefinitions5 = new ColumnDefinitions();
		columnDefinitions5.Capacity = 2;
		columnDefinitions5.Add(new ColumnDefinition(new GridLength(40.0, GridUnitType.Pixel)));
		columnDefinitions5.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid25.ColumnDefinitions = columnDefinitions5;
		Controls children33 = grid25.Children;
		TextBlock textBlock33;
		TextBlock textBlock32 = (textBlock33 = new TextBlock());
		((ISupportInitialize)textBlock32).BeginInit();
		children33.Add(textBlock32);
		textBlock33.Classes.Add("chipkey");
		textBlock33.Text = "Game";
		((ISupportInitialize)textBlock33).EndInit();
		Controls children34 = grid25.Children;
		TextBlock textBlock35;
		TextBlock textBlock34 = (textBlock35 = new TextBlock());
		((ISupportInitialize)textBlock34).BeginInit();
		children34.Add(textBlock34);
		TextBlock textBlock36 = (textBlock6 = textBlock35);
		context.PushParent(textBlock6);
		TextBlock textBlock37 = textBlock6;
		Grid.SetColumn(textBlock37, 1);
		textBlock37.Classes.Add("chipvalue");
		StyledProperty<string?> textProperty7 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension36 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EGameStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding20 = compiledBindingExtension36.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock37, textProperty7, binding20);
		StyledProperty<IBrush?> foregroundProperty2 = TextBlock.ForegroundProperty;
		CompiledBindingExtension compiledBindingExtension37 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EGameStatusBrush_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		CompiledBindingExtension binding21 = compiledBindingExtension37.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock37, foregroundProperty2, binding21);
		context.PopParent();
		((ISupportInitialize)textBlock36).EndInit();
		context.PopParent();
		((ISupportInitialize)grid24).EndInit();
		context.PopParent();
		((ISupportInitialize)border16).EndInit();
		Controls children35 = grid21.Children;
		Border border19;
		Border border18 = (border19 = new Border());
		((ISupportInitialize)border18).BeginInit();
		children35.Add(border18);
		Border border20 = (border4 = border19);
		context.PushParent(border4);
		Border border21 = border4;
		Grid.SetRow(border21, 0);
		Grid.SetColumn(border21, 1);
		border21.Classes.Add("chip");
		CompiledBindingExtension compiledBindingExtension38 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EEngineDetail_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension39 = compiledBindingExtension38.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(border21, compiledBindingExtension39);
		Grid grid27;
		Grid grid26 = (grid27 = new Grid());
		((ISupportInitialize)grid26).BeginInit();
		border21.Child = grid26;
		Grid grid28 = (grid4 = grid27);
		context.PushParent(grid4);
		Grid grid29 = grid4;
		ColumnDefinitions columnDefinitions6 = new ColumnDefinitions();
		columnDefinitions6.Capacity = 2;
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(40.0, GridUnitType.Pixel)));
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid29.ColumnDefinitions = columnDefinitions6;
		Controls children36 = grid29.Children;
		TextBlock textBlock39;
		TextBlock textBlock38 = (textBlock39 = new TextBlock());
		((ISupportInitialize)textBlock38).BeginInit();
		children36.Add(textBlock38);
		textBlock39.Classes.Add("chipkey");
		textBlock39.Text = "OCR";
		((ISupportInitialize)textBlock39).EndInit();
		Controls children37 = grid29.Children;
		TextBlock textBlock41;
		TextBlock textBlock40 = (textBlock41 = new TextBlock());
		((ISupportInitialize)textBlock40).BeginInit();
		children37.Add(textBlock40);
		TextBlock textBlock42 = (textBlock6 = textBlock41);
		context.PushParent(textBlock6);
		TextBlock textBlock43 = textBlock6;
		Grid.SetColumn(textBlock43, 1);
		textBlock43.Classes.Add("chipvalue");
		StyledProperty<string?> textProperty8 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension40 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EEngineText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding22 = compiledBindingExtension40.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock43, textProperty8, binding22);
		StyledProperty<IBrush?> foregroundProperty3 = TextBlock.ForegroundProperty;
		CompiledBindingExtension compiledBindingExtension41 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EEngineBrush_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		CompiledBindingExtension binding23 = compiledBindingExtension41.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock43, foregroundProperty3, binding23);
		context.PopParent();
		((ISupportInitialize)textBlock42).EndInit();
		context.PopParent();
		((ISupportInitialize)grid28).EndInit();
		context.PopParent();
		((ISupportInitialize)border20).EndInit();
		Controls children38 = grid21.Children;
		Border border23;
		Border border22 = (border23 = new Border());
		((ISupportInitialize)border22).BeginInit();
		children38.Add(border22);
		Border border24 = (border4 = border23);
		context.PushParent(border4);
		Border border25 = border4;
		Grid.SetRow(border25, 1);
		Grid.SetColumn(border25, 0);
		border25.Classes.Add("chip");
		CompiledBindingExtension compiledBindingExtension42 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EModeDetail_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension43 = compiledBindingExtension42.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(border25, compiledBindingExtension43);
		Grid grid31;
		Grid grid30 = (grid31 = new Grid());
		((ISupportInitialize)grid30).BeginInit();
		border25.Child = grid30;
		Grid grid32 = (grid4 = grid31);
		context.PushParent(grid4);
		Grid grid33 = grid4;
		ColumnDefinitions columnDefinitions7 = new ColumnDefinitions();
		columnDefinitions7.Capacity = 2;
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(40.0, GridUnitType.Pixel)));
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid33.ColumnDefinitions = columnDefinitions7;
		Controls children39 = grid33.Children;
		TextBlock textBlock45;
		TextBlock textBlock44 = (textBlock45 = new TextBlock());
		((ISupportInitialize)textBlock44).BeginInit();
		children39.Add(textBlock44);
		TextBlock textBlock46 = (textBlock6 = textBlock45);
		context.PushParent(textBlock6);
		TextBlock textBlock47 = textBlock6;
		textBlock47.Classes.Add("chipkey");
		StyledProperty<string?> textProperty9 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension44 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ELinkChipLabel_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding24 = compiledBindingExtension44.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock47, textProperty9, binding24);
		context.PopParent();
		((ISupportInitialize)textBlock46).EndInit();
		Controls children40 = grid33.Children;
		TextBlock textBlock49;
		TextBlock textBlock48 = (textBlock49 = new TextBlock());
		((ISupportInitialize)textBlock48).BeginInit();
		children40.Add(textBlock48);
		TextBlock textBlock50 = (textBlock6 = textBlock49);
		context.PushParent(textBlock6);
		TextBlock textBlock51 = textBlock6;
		Grid.SetColumn(textBlock51, 1);
		textBlock51.Classes.Add("chipvalue");
		StyledProperty<string?> textProperty10 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension45 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ELinkChipText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding25 = compiledBindingExtension45.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock51, textProperty10, binding25);
		StyledProperty<IBrush?> foregroundProperty4 = TextBlock.ForegroundProperty;
		CompiledBindingExtension compiledBindingExtension46 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EModeBrush_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		CompiledBindingExtension binding26 = compiledBindingExtension46.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock51, foregroundProperty4, binding26);
		context.PopParent();
		((ISupportInitialize)textBlock50).EndInit();
		context.PopParent();
		((ISupportInitialize)grid32).EndInit();
		context.PopParent();
		((ISupportInitialize)border24).EndInit();
		Controls children41 = grid21.Children;
		Border border27;
		Border border26 = (border27 = new Border());
		((ISupportInitialize)border26).BeginInit();
		children41.Add(border26);
		Border border28 = (border4 = border27);
		context.PushParent(border4);
		Border border29 = border4;
		Grid.SetRow(border29, 1);
		Grid.SetColumn(border29, 1);
		border29.Classes.Add("chip");
		StyledProperty<bool> isVisibleProperty7 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension47 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECoreVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding27 = compiledBindingExtension47.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border29, isVisibleProperty7, binding27);
		CompiledBindingExtension compiledBindingExtension48 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension49 = compiledBindingExtension48.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(border29, compiledBindingExtension49);
		Grid grid35;
		Grid grid34 = (grid35 = new Grid());
		((ISupportInitialize)grid34).BeginInit();
		border29.Child = grid34;
		Grid grid36 = (grid4 = grid35);
		context.PushParent(grid4);
		Grid grid37 = grid4;
		ColumnDefinitions columnDefinitions8 = new ColumnDefinitions();
		columnDefinitions8.Capacity = 2;
		columnDefinitions8.Add(new ColumnDefinition(new GridLength(40.0, GridUnitType.Pixel)));
		columnDefinitions8.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid37.ColumnDefinitions = columnDefinitions8;
		Controls children42 = grid37.Children;
		TextBlock textBlock53;
		TextBlock textBlock52 = (textBlock53 = new TextBlock());
		((ISupportInitialize)textBlock52).BeginInit();
		children42.Add(textBlock52);
		textBlock53.Classes.Add("chipkey");
		textBlock53.Text = "Core";
		((ISupportInitialize)textBlock53).EndInit();
		Controls children43 = grid37.Children;
		TextBlock textBlock55;
		TextBlock textBlock54 = (textBlock55 = new TextBlock());
		((ISupportInitialize)textBlock54).BeginInit();
		children43.Add(textBlock54);
		TextBlock textBlock56 = (textBlock6 = textBlock55);
		context.PushParent(textBlock6);
		TextBlock textBlock57 = textBlock6;
		Grid.SetColumn(textBlock57, 1);
		textBlock57.Classes.Add("chipvalue");
		StyledProperty<string?> textProperty11 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension50 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002ELinkText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding28 = compiledBindingExtension50.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock57, textProperty11, binding28);
		context.PopParent();
		((ISupportInitialize)textBlock56).EndInit();
		context.PopParent();
		((ISupportInitialize)grid36).EndInit();
		context.PopParent();
		((ISupportInitialize)border28).EndInit();
		context.PopParent();
		((ISupportInitialize)grid20).EndInit();
		context.PopParent();
		((ISupportInitialize)grid16).EndInit();
		Controls children44 = stackPanel19.Children;
		Grid grid39;
		Grid grid38 = (grid39 = new Grid());
		((ISupportInitialize)grid38).BeginInit();
		children44.Add(grid38);
		Grid grid40 = (grid4 = grid39);
		context.PushParent(grid4);
		Grid grid41 = grid4;
		ColumnDefinitions columnDefinitions9 = new ColumnDefinitions();
		columnDefinitions9.Capacity = 5;
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid41.ColumnDefinitions = columnDefinitions9;
		grid41.ColumnSpacing = 16.0;
		Controls children45 = grid41.Children;
		ToggleSwitch toggleSwitch7;
		ToggleSwitch toggleSwitch6 = (toggleSwitch7 = new ToggleSwitch());
		((ISupportInitialize)toggleSwitch6).BeginInit();
		children45.Add(toggleSwitch6);
		ToggleSwitch toggleSwitch8 = (toggleSwitch4 = toggleSwitch7);
		context.PushParent(toggleSwitch4);
		ToggleSwitch toggleSwitch9 = toggleSwitch4;
		Grid.SetColumn(toggleSwitch9, 0);
		StyledProperty<bool?> isCheckedProperty2 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension51 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EEngineOn_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding29 = compiledBindingExtension51.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(toggleSwitch9, isCheckedProperty2, binding29);
		toggleSwitch9.OnContent = "OCR engine";
		toggleSwitch9.OffContent = "OCR engine";
		ToolTip.SetTip(toggleSwitch9, "Start or stop only the OCR engine");
		context.PopParent();
		((ISupportInitialize)toggleSwitch8).EndInit();
		Controls children46 = grid41.Children;
		ToggleSwitch toggleSwitch11;
		ToggleSwitch toggleSwitch10 = (toggleSwitch11 = new ToggleSwitch());
		((ISupportInitialize)toggleSwitch10).BeginInit();
		children46.Add(toggleSwitch10);
		ToggleSwitch toggleSwitch12 = (toggleSwitch4 = toggleSwitch11);
		context.PushParent(toggleSwitch4);
		ToggleSwitch toggleSwitch13 = toggleSwitch4;
		Grid.SetColumn(toggleSwitch13, 1);
		StyledProperty<bool?> isCheckedProperty3 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension52 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESettings_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding30 = compiledBindingExtension52.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(toggleSwitch13, isCheckedProperty3, binding30);
		toggleSwitch13.OnContent = "Game HUD";
		toggleSwitch13.OffContent = "Game HUD";
		ToolTip.SetTip(toggleSwitch13, "The time, the next place and messages over the game");
		context.PopParent();
		((ISupportInitialize)toggleSwitch12).EndInit();
		Controls children47 = grid41.Children;
		ToggleSwitch toggleSwitch15;
		ToggleSwitch toggleSwitch14 = (toggleSwitch15 = new ToggleSwitch());
		((ISupportInitialize)toggleSwitch14).BeginInit();
		children47.Add(toggleSwitch14);
		ToggleSwitch toggleSwitch16 = (toggleSwitch4 = toggleSwitch15);
		context.PushParent(toggleSwitch4);
		ToggleSwitch toggleSwitch17 = toggleSwitch4;
		Grid.SetColumn(toggleSwitch17, 2);
		StyledProperty<bool?> isCheckedProperty4 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension53 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESettings_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavOverlayVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding31 = compiledBindingExtension53.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(toggleSwitch17, isCheckedProperty4, binding31);
		toggleSwitch17.OnContent = "Game Overlay";
		toggleSwitch17.OffContent = "Game Overlay";
		ToolTip.SetTip(toggleSwitch17, "Markers over the game on the map's places, your marks and your team");
		context.PopParent();
		((ISupportInitialize)toggleSwitch16).EndInit();
		Controls children48 = grid41.Children;
		TextBlock textBlock59;
		TextBlock textBlock58 = (textBlock59 = new TextBlock());
		((ISupportInitialize)textBlock58).BeginInit();
		children48.Add(textBlock58);
		TextBlock textBlock60 = (textBlock6 = textBlock59);
		context.PushParent(textBlock6);
		TextBlock textBlock61 = textBlock6;
		Grid.SetColumn(textBlock61, 3);
		textBlock61.FontSize = 11.0;
		textBlock61.VerticalAlignment = VerticalAlignment.Center;
		textBlock61.HorizontalAlignment = HorizontalAlignment.Right;
		textBlock61.TextWrapping = TextWrapping.NoWrap;
		textBlock61.TextTrimming = TextTrimming.CharacterEllipsis;
		StyledProperty<string?> textProperty12 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension54 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EStatusLine_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding32 = compiledBindingExtension54.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock61, textProperty12, binding32);
		CompiledBindingExtension compiledBindingExtension55 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EStatusFull_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension56 = compiledBindingExtension55.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3(textBlock61, compiledBindingExtension56);
		StyledProperty<IBrush?> foregroundProperty5 = TextBlock.ForegroundProperty;
		CompiledBindingExtension compiledBindingExtension57 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EStatusBrush_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.ForegroundProperty;
		CompiledBindingExtension binding33 = compiledBindingExtension57.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock61, foregroundProperty5, binding33);
		context.PopParent();
		((ISupportInitialize)textBlock60).EndInit();
		Controls children49 = grid41.Children;
		Button button27;
		Button button26 = (button27 = new Button());
		((ISupportInitialize)button26).BeginInit();
		children49.Add(button26);
		Button button28 = (button4 = button27);
		context.PushParent(button4);
		Button button29 = button4;
		Grid.SetColumn(button29, 4);
		button29.Classes.Add("dismiss");
		button29.Content = "✕";
		button29.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<bool> isVisibleProperty8 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension58 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EHasAlert_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding34 = compiledBindingExtension58.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button29, isVisibleProperty8, binding34);
		StyledProperty<ICommand?> commandProperty5 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension59 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EDismissAlertsCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding35 = compiledBindingExtension59.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button29, commandProperty5, binding35);
		ToolTip.SetTip(button29, "Dismiss - it comes back if it starts again");
		context.PopParent();
		((ISupportInitialize)button28).EndInit();
		context.PopParent();
		((ISupportInitialize)grid40).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel18).EndInit();
		context.PopParent();
		((ISupportInitialize)border8).EndInit();
		Controls children50 = grid5.Children;
		Border border31;
		Border border30 = (border31 = new Border());
		((ISupportInitialize)border30).BeginInit();
		children50.Add(border30);
		Border border32 = (border4 = border31);
		context.PushParent(border4);
		Border border33 = border4;
		Grid.SetRow(border33, 2);
		StyledProperty<bool> isVisibleProperty9 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension60 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsAdvanced_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding36 = compiledBindingExtension60.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border33, isVisibleProperty9, binding36);
		border33.Background = UiTheme.Brush(4278652946u);
		border33.BorderBrush = UiTheme.Brush(4279385927u);
		border33.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
		UniformGrid uniformGrid2;
		UniformGrid uniformGrid = (uniformGrid2 = new UniformGrid());
		((ISupportInitialize)uniformGrid).BeginInit();
		border33.Child = uniformGrid;
		UniformGrid uniformGrid4;
		UniformGrid uniformGrid3 = (uniformGrid4 = uniformGrid2);
		context.PushParent(uniformGrid4);
		uniformGrid4.Rows = 1;
		uniformGrid4.Height = 34.0;
		Controls children51 = uniformGrid4.Children;
		RadioButton radioButton2;
		RadioButton radioButton = (radioButton2 = new RadioButton());
		((ISupportInitialize)radioButton).BeginInit();
		children51.Add(radioButton);
		RadioButton radioButton4;
		RadioButton radioButton3 = (radioButton4 = radioButton2);
		context.PushParent(radioButton4);
		RadioButton radioButton5 = radioButton4;
		radioButton5.Classes.Add("nav");
		radioButton5.GroupName = "page";
		radioButton5.Content = "RUN";
		StyledProperty<bool?> isCheckedProperty5 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension61 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsRunPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding37 = compiledBindingExtension61.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton5, isCheckedProperty5, binding37);
		StyledProperty<ICommand?> commandProperty6 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension62 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowRunCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding38 = compiledBindingExtension62.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton5, commandProperty6, binding38);
		context.PopParent();
		((ISupportInitialize)radioButton3).EndInit();
		Controls children52 = uniformGrid4.Children;
		RadioButton radioButton7;
		RadioButton radioButton6 = (radioButton7 = new RadioButton());
		((ISupportInitialize)radioButton6).BeginInit();
		children52.Add(radioButton6);
		RadioButton radioButton8 = (radioButton4 = radioButton7);
		context.PushParent(radioButton4);
		RadioButton radioButton9 = radioButton4;
		radioButton9.Classes.Add("nav");
		radioButton9.GroupName = "page";
		radioButton9.Content = "RALLY";
		StyledProperty<bool?> isCheckedProperty6 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension63 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsRallyPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding39 = compiledBindingExtension63.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton9, isCheckedProperty6, binding39);
		StyledProperty<bool> isVisibleProperty10 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension64 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERallyVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding40 = compiledBindingExtension64.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton9, isVisibleProperty10, binding40);
		StyledProperty<ICommand?> commandProperty7 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension65 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowRallyCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding41 = compiledBindingExtension65.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton9, commandProperty7, binding41);
		context.PopParent();
		((ISupportInitialize)radioButton8).EndInit();
		Controls children53 = uniformGrid4.Children;
		RadioButton radioButton11;
		RadioButton radioButton10 = (radioButton11 = new RadioButton());
		((ISupportInitialize)radioButton10).BeginInit();
		children53.Add(radioButton10);
		RadioButton radioButton12 = (radioButton4 = radioButton11);
		context.PushParent(radioButton4);
		RadioButton radioButton13 = radioButton4;
		radioButton13.Classes.Add("nav");
		radioButton13.GroupName = "page";
		radioButton13.Content = "LOBBY";
		StyledProperty<bool?> isCheckedProperty7 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension66 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsLobbyPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding42 = compiledBindingExtension66.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton13, isCheckedProperty7, binding42);
		StyledProperty<bool> isVisibleProperty11 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension67 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ELobbyVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding43 = compiledBindingExtension67.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton13, isVisibleProperty11, binding43);
		StyledProperty<ICommand?> commandProperty8 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension68 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowLobbyCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding44 = compiledBindingExtension68.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton13, commandProperty8, binding44);
		context.PopParent();
		((ISupportInitialize)radioButton12).EndInit();
		Controls children54 = uniformGrid4.Children;
		RadioButton radioButton15;
		RadioButton radioButton14 = (radioButton15 = new RadioButton());
		((ISupportInitialize)radioButton14).BeginInit();
		children54.Add(radioButton14);
		RadioButton radioButton16 = (radioButton4 = radioButton15);
		context.PushParent(radioButton4);
		RadioButton radioButton17 = radioButton4;
		radioButton17.Classes.Add("nav");
		radioButton17.GroupName = "page";
		radioButton17.Content = "VIEW";
		StyledProperty<bool?> isCheckedProperty8 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension69 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsViewPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding45 = compiledBindingExtension69.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton17, isCheckedProperty8, binding45);
		StyledProperty<bool> isVisibleProperty12 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension70 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EViewVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding46 = compiledBindingExtension70.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton17, isVisibleProperty12, binding46);
		StyledProperty<ICommand?> commandProperty9 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension71 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowViewCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding47 = compiledBindingExtension71.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton17, commandProperty9, binding47);
		context.PopParent();
		((ISupportInitialize)radioButton16).EndInit();
		Controls children55 = uniformGrid4.Children;
		RadioButton radioButton19;
		RadioButton radioButton18 = (radioButton19 = new RadioButton());
		((ISupportInitialize)radioButton18).BeginInit();
		children55.Add(radioButton18);
		RadioButton radioButton20 = (radioButton4 = radioButton19);
		context.PushParent(radioButton4);
		RadioButton radioButton21 = radioButton4;
		radioButton21.Classes.Add("nav");
		radioButton21.GroupName = "page";
		radioButton21.Content = "RUNS";
		StyledProperty<bool?> isCheckedProperty9 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension72 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsRunsPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding48 = compiledBindingExtension72.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton21, isCheckedProperty9, binding48);
		StyledProperty<ICommand?> commandProperty10 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension73 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowRunsCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding49 = compiledBindingExtension73.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton21, commandProperty10, binding49);
		context.PopParent();
		((ISupportInitialize)radioButton20).EndInit();
		Controls children56 = uniformGrid4.Children;
		RadioButton radioButton23;
		RadioButton radioButton22 = (radioButton23 = new RadioButton());
		((ISupportInitialize)radioButton22).BeginInit();
		children56.Add(radioButton22);
		RadioButton radioButton24 = (radioButton4 = radioButton23);
		context.PushParent(radioButton4);
		RadioButton radioButton25 = radioButton4;
		radioButton25.Classes.Add("nav");
		radioButton25.GroupName = "page";
		radioButton25.Content = "MAPS";
		StyledProperty<bool?> isCheckedProperty10 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension74 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsMapsPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding50 = compiledBindingExtension74.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton25, isCheckedProperty10, binding50);
		StyledProperty<bool> isVisibleProperty13 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension75 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EMapsVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding51 = compiledBindingExtension75.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton25, isVisibleProperty13, binding51);
		StyledProperty<ICommand?> commandProperty11 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension76 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowMapsCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding52 = compiledBindingExtension76.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton25, commandProperty11, binding52);
		context.PopParent();
		((ISupportInitialize)radioButton24).EndInit();
		Controls children57 = uniformGrid4.Children;
		RadioButton radioButton27;
		RadioButton radioButton26 = (radioButton27 = new RadioButton());
		((ISupportInitialize)radioButton26).BeginInit();
		children57.Add(radioButton26);
		RadioButton radioButton28 = (radioButton4 = radioButton27);
		context.PushParent(radioButton4);
		RadioButton radioButton29 = radioButton4;
		radioButton29.Classes.Add("nav");
		radioButton29.GroupName = "page";
		radioButton29.Content = "SETUP";
		StyledProperty<bool?> isCheckedProperty11 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension77 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsSetupPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding53 = compiledBindingExtension77.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton29, isCheckedProperty11, binding53);
		StyledProperty<ICommand?> commandProperty12 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension78 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowSetupCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding54 = compiledBindingExtension78.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton29, commandProperty12, binding54);
		context.PopParent();
		((ISupportInitialize)radioButton28).EndInit();
		Controls children58 = uniformGrid4.Children;
		RadioButton radioButton31;
		RadioButton radioButton30 = (radioButton31 = new RadioButton());
		((ISupportInitialize)radioButton30).BeginInit();
		children58.Add(radioButton30);
		RadioButton radioButton32 = (radioButton4 = radioButton31);
		context.PushParent(radioButton4);
		RadioButton radioButton33 = radioButton4;
		radioButton33.Classes.Add("nav");
		radioButton33.GroupName = "page";
		radioButton33.Content = "SETTINGS";
		StyledProperty<bool?> isCheckedProperty12 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension79 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsSettingsPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding55 = compiledBindingExtension79.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton33, isCheckedProperty12, binding55);
		StyledProperty<ICommand?> commandProperty13 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension80 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EShowSettingsCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding56 = compiledBindingExtension80.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(radioButton33, commandProperty13, binding56);
		context.PopParent();
		((ISupportInitialize)radioButton32).EndInit();
		context.PopParent();
		((ISupportInitialize)uniformGrid3).EndInit();
		context.PopParent();
		((ISupportInitialize)border32).EndInit();
		Controls children59 = grid5.Children;
		SimpleView simpleView2;
		SimpleView simpleView = (simpleView2 = new SimpleView());
		((ISupportInitialize)simpleView).BeginInit();
		children59.Add(simpleView);
		SimpleView simpleView4;
		SimpleView simpleView3 = (simpleView4 = simpleView2);
		context.PushParent(simpleView4);
		Grid.SetRow(simpleView4, 1);
		Grid.SetRowSpan(simpleView4, 4);
		StyledProperty<bool> isVisibleProperty14 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension81 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsSimple_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding57 = compiledBindingExtension81.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(simpleView4, isVisibleProperty14, binding57);
		context.PopParent();
		((ISupportInitialize)simpleView3).EndInit();
		Controls children60 = grid5.Children;
		Avalonia.Controls.Panel panel7;
		Avalonia.Controls.Panel panel6 = (panel7 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel6).BeginInit();
		children60.Add(panel6);
		Avalonia.Controls.Panel panel8 = (panel4 = panel7);
		context.PushParent(panel4);
		Avalonia.Controls.Panel panel9 = panel4;
		Grid.SetRow(panel9, 3);
		StyledProperty<bool> isVisibleProperty15 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension82 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsAdvanced_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding58 = compiledBindingExtension82.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(panel9, isVisibleProperty15, binding58);
		Controls children61 = panel9.Children;
		ControlView controlView2;
		ControlView controlView = (controlView2 = new ControlView());
		((ISupportInitialize)controlView).BeginInit();
		children61.Add(controlView);
		ControlView controlView4;
		ControlView controlView3 = (controlView4 = controlView2);
		context.PushParent(controlView4);
		CompiledBindingExtension compiledBindingExtension83 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension84 = compiledBindingExtension83.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(controlView4, compiledBindingExtension84);
		StyledProperty<bool> isVisibleProperty16 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension85 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsRunPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding59 = compiledBindingExtension85.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(controlView4, isVisibleProperty16, binding59);
		context.PopParent();
		((ISupportInitialize)controlView3).EndInit();
		Controls children62 = panel9.Children;
		RallyView rallyView2;
		RallyView rallyView = (rallyView2 = new RallyView());
		((ISupportInitialize)rallyView).BeginInit();
		children62.Add(rallyView);
		RallyView rallyView4;
		RallyView rallyView3 = (rallyView4 = rallyView2);
		context.PushParent(rallyView4);
		CompiledBindingExtension compiledBindingExtension86 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERally_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension87 = compiledBindingExtension86.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(rallyView4, compiledBindingExtension87);
		StyledProperty<bool> isVisibleProperty17 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension88 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsRallyPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding60 = compiledBindingExtension88.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(rallyView4, isVisibleProperty17, binding60);
		context.PopParent();
		((ISupportInitialize)rallyView3).EndInit();
		Controls children63 = panel9.Children;
		LobbyControlView lobbyControlView2;
		LobbyControlView lobbyControlView = (lobbyControlView2 = new LobbyControlView());
		((ISupportInitialize)lobbyControlView).BeginInit();
		children63.Add(lobbyControlView);
		LobbyControlView lobbyControlView4;
		LobbyControlView lobbyControlView3 = (lobbyControlView4 = lobbyControlView2);
		context.PushParent(lobbyControlView4);
		CompiledBindingExtension compiledBindingExtension89 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ELobbyControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension90 = compiledBindingExtension89.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(lobbyControlView4, compiledBindingExtension90);
		StyledProperty<bool> isVisibleProperty18 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension91 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsLobbyPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding61 = compiledBindingExtension91.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(lobbyControlView4, isVisibleProperty18, binding61);
		context.PopParent();
		((ISupportInitialize)lobbyControlView3).EndInit();
		Controls children64 = panel9.Children;
		LobbyView lobbyView2;
		LobbyView lobbyView = (lobbyView2 = new LobbyView());
		((ISupportInitialize)lobbyView).BeginInit();
		children64.Add(lobbyView);
		LobbyView lobbyView4;
		LobbyView lobbyView3 = (lobbyView4 = lobbyView2);
		context.PushParent(lobbyView4);
		CompiledBindingExtension compiledBindingExtension92 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ELobby_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension93 = compiledBindingExtension92.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(lobbyView4, compiledBindingExtension93);
		StyledProperty<bool> isVisibleProperty19 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension94 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsViewPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding62 = compiledBindingExtension94.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(lobbyView4, isVisibleProperty19, binding62);
		context.PopParent();
		((ISupportInitialize)lobbyView3).EndInit();
		Controls children65 = panel9.Children;
		RunsView runsView2;
		RunsView runsView = (runsView2 = new RunsView());
		((ISupportInitialize)runsView).BeginInit();
		children65.Add(runsView);
		RunsView runsView4;
		RunsView runsView3 = (runsView4 = runsView2);
		context.PushParent(runsView4);
		StyledProperty<bool> isVisibleProperty20 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension95 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsRunsPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding63 = compiledBindingExtension95.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(runsView4, isVisibleProperty20, binding63);
		context.PopParent();
		((ISupportInitialize)runsView3).EndInit();
		Controls children66 = panel9.Children;
		MapsView mapsView2;
		MapsView mapsView = (mapsView2 = new MapsView());
		((ISupportInitialize)mapsView).BeginInit();
		children66.Add(mapsView);
		MapsView mapsView4;
		MapsView mapsView3 = (mapsView4 = mapsView2);
		context.PushParent(mapsView4);
		CompiledBindingExtension compiledBindingExtension96 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EMapsPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension97 = compiledBindingExtension96.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(mapsView4, compiledBindingExtension97);
		StyledProperty<bool> isVisibleProperty21 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension98 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsMapsPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding64 = compiledBindingExtension98.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(mapsView4, isVisibleProperty21, binding64);
		context.PopParent();
		((ISupportInitialize)mapsView3).EndInit();
		Controls children67 = panel9.Children;
		SetupView setupView2;
		SetupView setupView = (setupView2 = new SetupView());
		((ISupportInitialize)setupView).BeginInit();
		children67.Add(setupView);
		SetupView setupView4;
		SetupView setupView3 = (setupView4 = setupView2);
		context.PushParent(setupView4);
		CompiledBindingExtension compiledBindingExtension99 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESettings_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension100 = compiledBindingExtension99.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(setupView4, compiledBindingExtension100);
		StyledProperty<bool> isVisibleProperty22 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension101 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsSetupPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding65 = compiledBindingExtension101.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(setupView4, isVisibleProperty22, binding65);
		context.PopParent();
		((ISupportInitialize)setupView3).EndInit();
		Controls children68 = panel9.Children;
		SettingsView settingsView2;
		SettingsView settingsView = (settingsView2 = new SettingsView());
		((ISupportInitialize)settingsView).BeginInit();
		children68.Add(settingsView);
		SettingsView settingsView4;
		SettingsView settingsView3 = (settingsView4 = settingsView2);
		context.PushParent(settingsView4);
		CompiledBindingExtension compiledBindingExtension102 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESettings_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension103 = compiledBindingExtension102.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(settingsView4, compiledBindingExtension103);
		StyledProperty<bool> isVisibleProperty23 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension104 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsSettingsPage_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding66 = compiledBindingExtension104.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(settingsView4, isVisibleProperty23, binding66);
		context.PopParent();
		((ISupportInitialize)settingsView3).EndInit();
		context.PopParent();
		((ISupportInitialize)panel8).EndInit();
		Controls children69 = grid5.Children;
		Border border35;
		Border border34 = (border35 = new Border());
		((ISupportInitialize)border34).BeginInit();
		children69.Add(border34);
		Border border36 = (border4 = border35);
		context.PushParent(border4);
		Border border37 = border4;
		Grid.SetRow(border37, 4);
		StyledProperty<bool> isVisibleProperty24 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension105 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsAdvanced_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding67 = compiledBindingExtension105.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border37, isVisibleProperty24, binding67);
		border37.Background = UiTheme.Brush(4278455567u);
		border37.BorderBrush = UiTheme.Brush(4279385927u);
		border37.BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0);
		border37.Padding = new Thickness(8.0, 6.0, 8.0, 6.0);
		ItemsControl itemsControl2;
		ItemsControl itemsControl = (itemsControl2 = new ItemsControl());
		((ISupportInitialize)itemsControl).BeginInit();
		border37.Child = itemsControl;
		ItemsControl itemsControl4;
		ItemsControl itemsControl3 = (itemsControl4 = itemsControl2);
		context.PushParent(itemsControl4);
		ItemsControl itemsControl5 = itemsControl4;
		StyledProperty<IEnumerable?> itemsSourceProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension106 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EKeyStrip_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding68 = compiledBindingExtension106.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(itemsControl5, itemsSourceProperty, binding68);
		itemsControl5.ItemsPanel = new ItemsPanelTemplate
		{
			Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_3.Build_1), context)
		};
		DataTemplate dataTemplate;
		DataTemplate itemTemplate = (dataTemplate = new DataTemplate());
		context.PushParent(dataTemplate);
		DataTemplate dataTemplate2 = dataTemplate;
		dataTemplate2.DataType = typeof(KeyHint);
		dataTemplate2.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_3.Build_2), context);
		context.PopParent();
		itemsControl5.ItemTemplate = itemTemplate;
		context.PopParent();
		((ISupportInitialize)itemsControl3).EndInit();
		context.PopParent();
		((ISupportInitialize)border36).EndInit();
		Controls children70 = grid5.Children;
		Border border39;
		Border border38 = (border39 = new Border());
		((ISupportInitialize)border38).BeginInit();
		children70.Add(border38);
		Border border40 = (border4 = border39);
		context.PushParent(border4);
		Border border41 = border4;
		Grid.SetRow(border41, 1);
		Grid.SetRowSpan(border41, 4);
		border41.Background = UiTheme.Brush(2952790016u);
		StyledProperty<bool> isVisibleProperty25 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension107 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsSheetOpen_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding69 = compiledBindingExtension107.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border41, isVisibleProperty25, binding69);
		border41.Padding = new Thickness(16.0, 40.0, 16.0, 16.0);
		Border border43;
		Border border42 = (border43 = new Border());
		((ISupportInitialize)border42).BeginInit();
		border41.Child = border42;
		Border border44 = (border4 = border43);
		context.PushParent(border4);
		Border border45 = border4;
		border45.Classes.Add("sheet");
		CompiledBindingExtension compiledBindingExtension108 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsDisableSheet_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = "class:warn";
		CompiledBindingExtension compiledBindingExtension109 = compiledBindingExtension108.ProvideValue(context);
		context.ProvideTargetProperty = null;
		source = compiledBindingExtension109;
		border45.BindClass("warn", source, null);
		border45.VerticalAlignment = VerticalAlignment.Top;
		StackPanel stackPanel29;
		StackPanel stackPanel28 = (stackPanel29 = new StackPanel());
		((ISupportInitialize)stackPanel28).BeginInit();
		border45.Child = stackPanel28;
		StackPanel stackPanel30 = (stackPanel4 = stackPanel29);
		context.PushParent(stackPanel4);
		StackPanel stackPanel31 = stackPanel4;
		stackPanel31.Spacing = 12.0;
		Controls children71 = stackPanel31.Children;
		TextBlock textBlock63;
		TextBlock textBlock62 = (textBlock63 = new TextBlock());
		((ISupportInitialize)textBlock62).BeginInit();
		children71.Add(textBlock62);
		TextBlock textBlock64 = (textBlock6 = textBlock63);
		context.PushParent(textBlock6);
		TextBlock textBlock65 = textBlock6;
		textBlock65.Classes.Add("sheettitle");
		StyledProperty<string?> textProperty13 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension110 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESheetTitle_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding70 = compiledBindingExtension110.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock65, textProperty13, binding70);
		context.PopParent();
		((ISupportInitialize)textBlock64).EndInit();
		Controls children72 = stackPanel31.Children;
		ItemsControl itemsControl7;
		ItemsControl itemsControl6 = (itemsControl7 = new ItemsControl());
		((ISupportInitialize)itemsControl6).BeginInit();
		children72.Add(itemsControl6);
		ItemsControl itemsControl8 = (itemsControl4 = itemsControl7);
		context.PushParent(itemsControl4);
		ItemsControl itemsControl9 = itemsControl4;
		StyledProperty<IEnumerable?> itemsSourceProperty2 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension111 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESheetPoints_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding71 = compiledBindingExtension111.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(itemsControl9, itemsSourceProperty2, binding71);
		DataTemplate itemTemplate2 = (dataTemplate = new DataTemplate());
		context.PushParent(dataTemplate);
		DataTemplate dataTemplate3 = dataTemplate;
		dataTemplate3.DataType = typeof(string);
		dataTemplate3.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_3.Build_3), context);
		context.PopParent();
		itemsControl9.ItemTemplate = itemTemplate2;
		context.PopParent();
		((ISupportInitialize)itemsControl8).EndInit();
		Controls children73 = stackPanel31.Children;
		StackPanel stackPanel33;
		StackPanel stackPanel32 = (stackPanel33 = new StackPanel());
		((ISupportInitialize)stackPanel32).BeginInit();
		children73.Add(stackPanel32);
		StackPanel stackPanel34 = (stackPanel4 = stackPanel33);
		context.PushParent(stackPanel4);
		StackPanel stackPanel35 = stackPanel4;
		stackPanel35.Orientation = Orientation.Horizontal;
		stackPanel35.Spacing = 8.0;
		Controls children74 = stackPanel35.Children;
		Button button31;
		Button button30 = (button31 = new Button());
		((ISupportInitialize)button30).BeginInit();
		children74.Add(button30);
		Button button32 = (button4 = button31);
		context.PushParent(button4);
		Button button33 = button4;
		button33.Classes.Add("primary");
		button33.Content = "Keep it on";
		StyledProperty<bool> isVisibleProperty26 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension112 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsDisableSheet_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding72 = compiledBindingExtension112.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button33, isVisibleProperty26, binding72);
		StyledProperty<ICommand?> commandProperty14 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension113 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECloseSheetCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding73 = compiledBindingExtension113.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button33, commandProperty14, binding73);
		context.PopParent();
		((ISupportInitialize)button32).EndInit();
		Controls children75 = stackPanel35.Children;
		Button button35;
		Button button34 = (button35 = new Button());
		((ISupportInitialize)button34).BeginInit();
		children75.Add(button34);
		Button button36 = (button4 = button35);
		context.PushParent(button4);
		Button button37 = button4;
		button37.Classes.Add("connect");
		CompiledBindingExtension compiledBindingExtension114 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESheetConfirm_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ContentControl.ContentProperty;
		CompiledBindingExtension compiledBindingExtension115 = compiledBindingExtension114.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_5(button37, compiledBindingExtension115);
		StyledProperty<bool> isVisibleProperty27 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension116 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Not().Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsDisableSheet_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding74 = compiledBindingExtension116.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button37, isVisibleProperty27, binding74);
		StyledProperty<ICommand?> commandProperty15 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension117 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EConfirmSheetCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding75 = compiledBindingExtension117.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button37, commandProperty15, binding75);
		context.PopParent();
		((ISupportInitialize)button36).EndInit();
		Controls children76 = stackPanel35.Children;
		Button button39;
		Button button38 = (button39 = new Button());
		((ISupportInitialize)button38).BeginInit();
		children76.Add(button38);
		Button button40 = (button4 = button39);
		context.PushParent(button4);
		Button button41 = button4;
		button41.Classes.Add("ghost");
		button41.Classes.Add("stop");
		CompiledBindingExtension compiledBindingExtension118 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESheetConfirm_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ContentControl.ContentProperty;
		CompiledBindingExtension compiledBindingExtension119 = compiledBindingExtension118.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_5(button41, compiledBindingExtension119);
		StyledProperty<bool> isVisibleProperty28 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension120 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsDisableSheet_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding76 = compiledBindingExtension120.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button41, isVisibleProperty28, binding76);
		StyledProperty<ICommand?> commandProperty16 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension121 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EConfirmSheetCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding77 = compiledBindingExtension121.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button41, commandProperty16, binding77);
		context.PopParent();
		((ISupportInitialize)button40).EndInit();
		Controls children77 = stackPanel35.Children;
		Button button43;
		Button button42 = (button43 = new Button());
		((ISupportInitialize)button42).BeginInit();
		children77.Add(button42);
		Button button44 = (button4 = button43);
		context.PushParent(button4);
		Button button45 = button4;
		button45.Classes.Add("ghost");
		button45.Content = "Cancel";
		StyledProperty<bool> isVisibleProperty29 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension122 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Not().Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EIsDisableSheet_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding78 = compiledBindingExtension122.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button45, isVisibleProperty29, binding78);
		StyledProperty<ICommand?> commandProperty17 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension123 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECloseSheetCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding79 = compiledBindingExtension123.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button45, commandProperty17, binding79);
		context.PopParent();
		((ISupportInitialize)button44).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel34).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel30).EndInit();
		context.PopParent();
		((ISupportInitialize)border44).EndInit();
		context.PopParent();
		((ISupportInitialize)border40).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(MainWindow P_0)
	{
		if (_0021XamlIlPopulateOverride != null)
		{
			_0021XamlIlPopulateOverride(P_0);
		}
		else
		{
			_0021XamlIlPopulate(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(null), P_0);
		}
	}
}
