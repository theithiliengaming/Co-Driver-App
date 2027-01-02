using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Capture;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Protocol;
using Uplink.Recording;
using Uplink.Time;
using Uplink.ViewHost;

namespace Uplink.Panel.ViewModels;

public sealed class ShellViewModel : ObservableObject, IDisposable
{
	private sealed class LinkSharing(CoreLinkViewModel core) : IMapSharing
	{
		public string Self => core.Uuid;

		public PartitionAssignment? Membership => core.CurrentMembership;

		public Task<MapUploadAnswer> ShareAsync(byte[] package, string lobby)
		{
			return core.ShareMapAsync(package, lobby);
		}

		public Task<MapUploadAnswer> UnshareAsync(Guid mapId, string lobby)
		{
			return core.UnshareMapAsync(mapId, lobby);
		}
	}

	private readonly PanelSettingsStore _store;

	private readonly HotkeyService _hotkeys = new HotkeyService();

	private readonly OcrSession _session;

	private readonly ISessionEnvironment _environment;

	private PanelSettings _settings;

	private readonly bool _locked;

	private readonly IReadOnlyList<CoreAddress> _fixedCores;

	private readonly string _navSession;

	private Dictionary<string, ContainerFrame> _frames = new Dictionary<string, ContainerFrame>();

	private readonly GameWindow _gameWindow = new GameWindow();

	private GameWindowState _game;

	private bool _navigationWas;

	private DateTime _handoffArmedUntil = DateTime.MinValue;

	private readonly PanelLobbySurface _lobbySurface;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsRunPage", new string[] { "IsRallyPage", "IsRunsPage", "IsSetupPage", "IsViewPage", "IsLobbyPage", "IsSettingsPage", "IsSimpleRunPage", "IsMapsPage" })]
	private ShellPage _page;

	[ObservableProperty]
	private bool _captureOn;

	[ObservableProperty]
	private string _deckMode = "";

	[ObservableProperty]
	private string _deckModeDescription = "";

	[ObservableProperty]
	private IBrush _deckModeBrush = Brushes.Gray;

	[ObservableProperty]
	private string _startText = "";

	[ObservableProperty]
	private string _startDetail = "";

	[ObservableProperty]
	private bool _startIsStop;

	[ObservableProperty]
	private bool _startIsConnect;

	[ObservableProperty]
	private bool _startIsBusy;

	[ObservableProperty]
	private string _linkChipLabel = "MODE";

	[ObservableProperty]
	private string _linkChipText = "";

	[ObservableProperty]
	private IReadOnlyList<KeyHint> _keyStrip = Array.Empty<KeyHint>();

	[ObservableProperty]
	private string _simpleModeName = "";

	[ObservableProperty]
	private string _simpleModeDescription = "";

	[ObservableProperty]
	private string _simpleLine = "";

	[ObservableProperty]
	private string _simpleSub = "";

	[ObservableProperty]
	private string _simpleFixText = "";

	[ObservableProperty]
	private bool _simpleHasFix;

	[ObservableProperty]
	private bool _simpleOk;

	[ObservableProperty]
	private bool _simpleWarn;

	[ObservableProperty]
	private bool _simpleBad;

	private StatusFix _simpleFix;

	[ObservableProperty]
	private bool _engineFailed;

	[ObservableProperty]
	private string _setupSummary = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsSheetOpen", new string[] { "IsDisableSheet" })]
	private PanelSheet _sheet;

	[ObservableProperty]
	private string _sheetTitle = "";

	[ObservableProperty]
	private IReadOnlyList<string> _sheetPoints = Array.Empty<string>();

	[ObservableProperty]
	private string _sheetConfirm = "";

	private static readonly IBrush DimBrush = new SolidColorBrush(UiTheme.Parse("#908C80"));

	[ObservableProperty]
	private bool _hudVisible;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CapturingText")]
	private bool _isCapturing;

	private string _answerHint = "";

	private string _zone = "";

	private bool _engineWanted;

	private bool _outputsWanted;

	private bool _engineStarting;

	private string? _refusal;

	private long _refusals;

	private bool _runRefused;

	private bool _boxesRefused;

	private bool _wasRecording;

	private string? _recalibrate;

	private DateTime _nextHudLook;

	private volatile bool _lookingForHud;

	private int _hudLook;

	private long _seenAtLook;

	private int _hudRecalibrations;

	private readonly LivePublisher _live;

	private readonly SoloRace _race;

	/// <summary>Practice: your run is recorded to save, and you can race a saved run (Race ▸ Practice).</summary>
	public GhostRacer Ghost { get; } = new GhostRacer();

	/// <summary>Live flight practice (Race ▸ Practice ▸ Flight course, Co-Pilot): gates timed as you fly through them.</summary>
	public Uplink.Navigation.Flight.FlightPracticeRun Flight { get; } = new Uplink.Navigation.Flight.FlightPracticeRun();

	private DispatcherTimer? _routeFileCheck;

	/// <summary>
	/// The game's own telemetry (Settings ▸ Telemetry): read only and local only. It feeds the heading tape, the Flight
	/// HUD and practice-run checks on this PC; nothing from it is sent to the server (CIG Developer Terms, section 5).
	/// </summary>
	public GameTelemetryHub Telemetry { get; } = new GameTelemetryHub();
	/// <summary>v2.0.6: the player's sticks and bound keys (Telemetry ▸ Inputs).</summary>
	public InputHub Inputs { get; } = new InputHub();

	/// <summary>The ground maps (Maps ▸ 3D (Terrain)): your driven ground, per moon or planet, on this PC.</summary>
	public GroundMap Ground { get; } = new GroundMap();
	private DispatcherTimer? _groundTick;

	/// <summary>The heading for the heading tape and Flight HUD: the vehicle's compass from the game when chosen and fresh, else Co-Driver's own.</summary>
	public double? TapeHeading() => Telemetry.Heading(DateTime.UtcNow) ?? Nav.TapeHeadingDeg(HeadingTapeSettings.Current.FollowCamera);

	/// <summary>A game event (from telemetry): a death, a downing or leaving the seat during a practice run means it doesn't count.</summary>
	private void OnTelemetryEvent(Uplink.Telemetry.TelemetryEvent e)
	{
		if (!GameTelemetrySettings.Current.BreakRuns || Uplink.Telemetry.TelemetryText.BreaksRun(e.Kind) is not string why) return;
		Laps.Break(why);
		if (Flight.State == Uplink.Navigation.Flight.FlightRunState.Running && Flight.Broken == null)
		{
			Flight.Break(why);
			Hud.Acted = "This run won't count - " + why + ". Restart to go again.";
		}
		else if (Ghost.ElapsedMs != null)
		{
			Hud.Acted = "Game telemetry: " + why + " during this practice run - its time isn't a fair one.";
		}
	}

	/// <summary>Navigating from the Route Map: the route on the game is the layer ticked NAV (none ticked: no route).</summary>
	private void ApplyNavSource()
	{
		RouteMapSettings rm = RouteMapSettings.Current;
		if (!rm.FromRouteMap) return;
		Guid? want = rm.NavRoute is Guid g && Routes.Find(g) != null ? g : null;
		if (Routes.ActiveId != want) Routes.SetActive(want);
	}

	private DateTime? _flightFinishedUtc;
	private (string? Path, Uplink.Navigation.Flight.FlightCourse? Course) _gateCourse;

	/// <summary>
	/// Gates on the game (Panels / HUD ▸ Flight HUD ▸ Show gates): the armed practice course's, else the last one
	/// armed. Timing still uses the real shapes; this is only how they look.
	/// </summary>
	public IReadOnlyList<Uplink.Navigation.Flight.GateOutline> FlightGateOutlines()
	{
		var st = FlightHudSettings.Current;
		if (!st.ShowGates) return Array.Empty<Uplink.Navigation.Flight.GateOutline>();
		Uplink.Navigation.Flight.FlightCourse? course = Flight.Course;
		if (course == null && st.LastCourse is { } path)
		{
			if (_gateCourse.Path != path) _gateCourse = (path, FlightCourseStore.Load(path));
			course = _gateCourse.Course;
		}
		return course == null ? Array.Empty<Uplink.Navigation.Flight.GateOutline>() : Nav.GateOutlines(course, Flight.Course != null ? Flight.Progress : null, st.ShowLimits);
	}

	/// <summary>
	/// Every moon and planet in the container list with a size (Bloom, Monox, Adir... - not only those whose spin is known),
	/// for placing a 3D file that doesn't say where it goes. Sorted by their everyday names.
	/// </summary>
	public IReadOnlyList<string> KnownBodies() => _entries.Values
		.Where(e => e.RadiusKm > 0 && (string.Equals(e.Type, "Planet", StringComparison.OrdinalIgnoreCase) || string.Equals(e.Type, "Moon", StringComparison.OrdinalIgnoreCase)))
		.Select(e => e.Classification)
		.OrderBy(k => Uplink.Navigation.NavMapNotes.BodyName(k), StringComparer.OrdinalIgnoreCase).ToList();

	/// <summary>A moon or planet's surface radius (km), when known: for altitude on the flight HUD.</summary>
	public double? BodyRadiusKm(string? container) => container != null && _frames.TryGetValue(container, out ContainerFrame? f) ? f.RadiusKm
		: container != null && _entries.GetValueOrDefault(container) is { RadiusKm: > 0 } e ? e.RadiusKm : null;

	/// <summary>Arms a flight course for practice (keeps your best on it to race against).</summary>
	public void ArmFlight(Uplink.Navigation.Flight.FlightCourse course, string? path)
	{
		SaveFlightRun();
		Flight.Arm(course, FlightBests.For(course.Name));
		_flightSaved = false;
		_flightFinishedUtc = null;
		if (path != null && FlightHudSettings.Current.LastCourse != path) FlightHudSettings.Set(FlightHudSettings.Current with { LastCourse = path });
	}

	private static bool TryAnyCase(IReadOnlyDictionary<string, ContainerEntry> entries, string key, out ContainerEntry? found)
	{
		found = entries.FirstOrDefault(kv => string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase)).Value;
		return found != null;
	}

	/// <summary>A moon or planet's name ("Bloom" for pyro3), from the container list; the container itself when unknown.</summary>
	public string BodyNameOf(string? container) =>
		string.IsNullOrWhiteSpace(container) ? "" : _entries.GetValueOrDefault(container) is { Name: { Length: > 0 } name } ? name : NavMapNotes.BodyName(container);

	/// <summary>Flight Course ▸ Save to My Routes (v1.5.4): the course as a new route, in flying order. Returns what happened.</summary>
	public string SaveCourseAsRoute(Uplink.Navigation.Flight.FlightCourse course)
	{
		if (Uplink.Navigation.Flight.FlightCourseConvert.CantConvert(course) is { } why) return "It can't be a route yet: " + why + ".";
		string body = BodyNameOf(course.Container);
		RouteLayer made = Uplink.Navigation.Flight.FlightCourseConvert.ToRoute(course, body);
		MapDefinition? onTrack = _library.Maps.FirstOrDefault(m => m.Frame.Container == course.Container);
		RouteLayer layer = Routes.Create(made.Name, onTrack?.Id, onTrack?.Name ?? body, course.Container, save: false);
		layer.Points.AddRange(made.Points);
		if (!Routes.Save(layer, out string? problem)) return "Couldn't save the route: " + problem;
		return $"Saved to My Routes as '{layer.Name}' ({layer.Points.Count} points on {body}, in flying order). It's in Routes ▸ My Routes and in Race ▸ Practice ▸ Route.";
	}

	/// <summary>
	/// Flight Course ▸ Save as a Track (v1.5.4): the course as a track of your own on its moon or planet - each gate once, as
	/// real gates - kept with your imported tracks and chosen as your track. The frame comes from the container list, so it
	/// works where Race Control has no track yet (e.g. Bloom). Saving the same course again replaces its track.
	/// </summary>
	public (MapDefinition? Track, string Message) SaveCourseAsTrack(Uplink.Navigation.Flight.FlightCourse course)
	{
		if (Uplink.Navigation.Flight.FlightCourseConvert.CantConvert(course) is { } why) return (null, "It can't be a track yet: " + why + ".");
		if (_entries.GetValueOrDefault(course.Container) is not { } entry) return (null, $"Uplink doesn't know the moon or planet '{course.Container}' (Settings ▸ the container list), so it can't place a track there.");
		MapDefinition track = Uplink.Navigation.Flight.FlightCourseConvert.ToTrack(course, "Persistent Universe", entry.Id.GetValueOrDefault());
		if (!MapEditing.TryPack(track, new Dictionary<string, byte[]>(), null, out byte[] package, out string? problem)) return (null, "It couldn't be made into a track: " + problem);
		bool replacing = _library.All.Any(m => m.Source == MapSource.Local && m.Map.Id == track.Id);
		if (!_library.TryKeep(package, out MapDefinition? kept, out string? keepProblem) || kept == null) return (null, "Couldn't keep the track: " + keepProblem);
		OnMapsChanged();
		Settings.NavigationMap = kept.Id.ToString();
		return (kept, $"'{kept.Name}' is {(replacing ? "updated as" : "now")} your own track on {BodyNameOf(course.Container)} ({kept.Points.Length} gates) and chosen in Race ▸ Practice ▸ Track. It's under Tracks ▸ Track Files You Imported, where you can share it into a lobby. To make it official, Export it and send it to Race Control.");
	}

	/// <summary>A track's file (.pfmap) bytes, for sending to Race Control; null when it isn't one of yours.</summary>
	public byte[]? TrackFile(Guid id) =>
		_library.All.FirstOrDefault(m => m.Map.Id == id) is { } m && MapEditing.TryPack(m.Map, new Dictionary<string, byte[]>(), null, out byte[] bytes, out _) ? bytes : null;

	private bool _flightSaved;

	/// <summary>Stops flight practice, keeping the run under way for Replay.</summary>
	public void StopFlight()
	{
		SaveFlightRun();
		Flight.Stop();
	}

	/// <summary>
	/// v2.0.6: keeps the flight run (finished, or flown through the start and stopped) in runs/ghosts for Flight Course ▸
	/// Replay: its track from arming, its gate splits, and the inputs when Telemetry ▸ Inputs keeps them. Once per run.
	/// </summary>
	private void SaveFlightRun()
	{
		if (_flightSaved || Flight.Course is not { } c || Flight.Progress is not { Passes.Count: > 0 } p || Flight.Trail.Count < 5 || Flight.TrailStartUtc is not DateTime start) return;
		_flightSaved = true;
		long startGate = (long)(p.Passes[0].Utc - start).TotalMilliseconds;
		var run = new GhostRun
		{
			Name = c.Name + " " + DateTime.Now.ToString("yyyy-MM-dd HHmm", System.Globalization.CultureInfo.InvariantCulture) + (Flight.FinishMs == null ? " (unfinished)" : ""),
			CreatedUtc = start,
			Container = c.Container,
			RouteName = c.Name,
			Driver = Core.SignedInAs ?? PartyLocal.MyName,
			FinishMs = Flight.FinishMs is long f ? startGate + f : null,
			Splits = p.Passes.Select(x => new GhostSplit(x.Index, x.GateName, (long)(x.Utc - start).TotalMilliseconds)).ToList(),
			Samples = Flight.Trail.Select(t => (double[])t.Clone()).ToList(),
			Inputs = InputSettings.Current.RecordWithRuns ? Flight.InputRows.Select(t => (double[])t.Clone()).ToList() : new()
		};
		var (_, problem) = GhostStore.Save(run);
		if (problem != null) Hud.Acted = "Couldn't keep the run for Replay: " + problem;
	}

	/// <summary>Restart key / button: the same course again, from the start gate.</summary>
	public void RestartFlight()
	{
		if (Flight.Course is not { } c) return;
		SaveFlightRun();
		Flight.Arm(c, FlightBests.For(c.Name));
		_flightSaved = false;
		_flightFinishedUtc = null;
		Hud.Acted = "Flight course armed - fly through the start gate";
	}

	private void TickFlight(DateTime utcNow)
	{
		if (Flight.State == Uplink.Navigation.Flight.FlightRunState.Off) return;
		if (Flight.State != Uplink.Navigation.Flight.FlightRunState.Finished && _session.TryGetLatest(out PositionSample fs))
		{
			PositionSample withLocal = Nav.WithLocal(fs, out bool _);
			Flight.Feed(withLocal.Local, withLocal.ContainerClassification, withLocal.Global, fs.TimestampUtc);
		}
		if (Flight.State == Uplink.Navigation.Flight.FlightRunState.Finished && _flightFinishedUtc == null)
		{
			_flightFinishedUtc = utcNow;
			if (Flight.Course is { } c && Flight.AsBest() is { } run) FlightBests.Offer(c.Name, run);
			SaveFlightRun();
		}
		// After a finish, arm the course again by itself so you can go straight round again.
		if (_flightFinishedUtc is { } done && FlightHudSettings.Current.AutoRearm && (utcNow - done).TotalSeconds >= 10) RestartFlight();
	}

	/// <summary>The practice clock as the Race tab shows it (for the race panel on the game in Practice).</summary>
	public RaceReadout PracticeReadout { get; private set; }

	private readonly RallyGates _rallyGates;

	private readonly LobbyRacers _lobbyRacers = new LobbyRacers();

	private readonly PartyMembers _partyMembers = new PartyMembers();

	/// <summary>Party choices kept on this computer: markers on/off, your colors for others, your name and color.</summary>
	public PartyLocal PartyLocal { get; } = new PartyLocal();

	/// <summary>Raised when the party or the local party choices change (the Party window redraws).</summary>
	public event Action? PartyChanged;

	public PartyMembers PartyPositions => _partyMembers;

	/// <summary>Your position goes to the party: in a party, party markers on, and not hidden by a live event.</summary>
	/// <summary>The screen reader is running (in a transponder event it only watches for r_DisplayInfo).</summary>
	public bool ReaderRunning => _session.State == SessionState.Running;

	public bool SharesWithParty => Core.InParty && PartyLocal.Shown && Core.Party?.Hidden != true;

	/// <summary>How a party member is drawn here: your color for them, else theirs; their name and role.</summary>
	public PartyLook? PartyLookFor(string targetId)
	{
		if (!targetId.StartsWith(PartyMembers.Prefix, StringComparison.Ordinal))
		{
			return null;
		}
		string uuid = targetId.Substring(PartyMembers.Prefix.Length);
		PartyMemberInfo? m = Core.Party?.Members.FirstOrDefault((PartyMemberInfo x) => string.Equals(x.Uuid, uuid, StringComparison.OrdinalIgnoreCase));
		if (m == null)
		{
			// A teammate in a team event who isn't in your party.
			if (Core.Run?.TeamSeats?.FirstOrDefault(s => string.Equals(s.Uuid, uuid, StringComparison.OrdinalIgnoreCase)) is { } seat)
				return new PartyLook(seat.Uuid, seat.Name, PartyLocal.ColourFor(seat.Uuid, null), seat.Role.Length > 0 ? seat.Role : "team", false);
			return null;
		}
		return new PartyLook(m.Uuid, m.Name, PartyLocal.ColourFor(m.Uuid, m.Colour), m.Role, m.IsHost);
	}

	private readonly StartSignal _signal;

	private DateTime? _coreStartArmed;

	private PanelMode _modeApplied;

	private readonly MapLibrary _library = new MapLibrary(Path.Combine(AppContext.BaseDirectory, "maps"), Uplink.Contracts.UserData.Folder);

	private readonly MapSync _mapSync;

	private IReadOnlyDictionary<string, ContainerEntry> _entries = new Dictionary<string, ContainerEntry>();

	private SessionLogFile? _appLog;

	private IDisposable? _appLogAttachment;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showRallyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showMapsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showRunCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showRunsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showSetupCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showSettingsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showViewCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showLobbyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showSimpleCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showAdvancedCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? simpleFixItCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? testOcrCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? pressBigButtonCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? confirmSheetCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? closeSheetCommand;

	public CoreLinkViewModel Core { get; }

	public ControlViewModel Control { get; }

	public SettingsViewModel Settings { get; }

	public HudViewModel Hud { get; }

	public NavigationViewModel Nav { get; }

	public SavedPointStore Points { get; }

	/// <summary>The racer's own route layers (My Routes), drawn on top of the track.</summary>
	public RouteStore Routes { get; }

	/// <summary>v2.1.4: lap practice on a route with a start/finish gate (the Race HUD shows its lap board).</summary>
	public LapPractice Laps { get; } = new LapPractice();

	/// <summary>v2.1.4: the stopwatch on its own keys (no route or gates needed), shown on the lap board.</summary>
	public LapStopwatch Stopwatch { get; } = new LapStopwatch();

	private string? _movedMapsNote;

	/// <summary>Records a route while it is flown (My Routes ▸ Record a route…).</summary>
	public RouteRecorder Recorder { get; } = new RouteRecorder();

	public bool NavigationOn => (object)NavigationMaps.Choose(_library.MapsFor(Core.RaceGroup), Core.RaceMapId, _settings.NavigationMap).Map != null;

	/// <summary>
	/// The overlay guides you: a navigation track is chosen, or (v1.5) a route is active and shown. An active route is drawn
	/// without a track; a track only adds its own places, and hides routes made for another track.
	/// </summary>
	public bool GuidanceOn => NavigationOn || Routes.Active is { Shown: true } active && active.Points.Count > 0;

	/// <summary>The track navigation uses (chosen on SETUP, or the race's), for the Nav Map's notes.</summary>
	public MapDefinition? NavigationMap => NavigationMaps.Choose(_library.MapsFor(Core.RaceGroup), Core.RaceMapId, _settings.NavigationMap).Map;

	/// <summary>The game has the keyboard (false when you've Alt+Tabbed out).</summary>
	public bool GameForeground => _gameWindow.IsForeground;

	public bool NavOverlayWanted => NavigationOverlay.Wanted(GuidanceOn, _settings.NavOverlayVisible, _game.Found, _gameWindow.IsForeground, _settings.NavOverlayKeepsUp);

	public GameWindowState GameRect => _game;

	public (int Graded, int Suspect) CoordinateAgreement => Nav.Agreement;

	public AlignmentStore Alignments { get; } = new AlignmentStore();

	public CaptureViewModel Boxes { get; }

	public RunsListViewModel Runs { get; }

	public LobbyViewModel Lobby { get; }

	public bool IsRunPage => Page == ShellPage.Run;

	public bool IsRallyPage => Page == ShellPage.Rally;

	public RallyViewModel Rally { get; }

	public bool RallyVisible
	{
		get
		{
			if (Mode == PanelMode.Remote)
			{
				return Rally.HasRally;
			}
			return false;
		}
	}

	public bool IsRunsPage => Page == ShellPage.Runs;

	public bool IsMapsPage => Page == ShellPage.Maps;

	public MapsViewModel MapsPage { get; }

	public bool MapsVisible => PanelModes.OffersMaps(Mode);

	public bool IsSetupPage => Page == ShellPage.Setup;

	public bool IsViewPage => Page == ShellPage.View;

	public bool IsLobbyPage => Page == ShellPage.Lobby;

	public bool IsSettingsPage => Page == ShellPage.Settings;

	public bool IsSimpleRunPage => Page != ShellPage.Setup;

	public LobbyControlViewModel LobbyControl => Core.LobbyControl;

	public bool CoreVisible => PanelModes.FollowsTheCore(Mode);

	public bool ViewVisible => PanelModes.ShowsView(Mode, Lobby.MayWatchRecords);

	public bool LobbyVisible => PanelModes.OffersLobbyControl(Mode);

	public bool CaptureToolsVisible { get; }

	public bool ShouldConnectAtStartup
	{
		get
		{
			// Staff with a saved race-control key connect whatever the racer mode (v1.1).
			return ConnectPolicy.AtStartup(CoreVisible, Core.HasKey, SavedCoordinatorKey.Get() != null, PartyMemory.WasInParty);
		}
	}

	public bool IsSimple => _settings.View == PanelView.Easy;

	public bool IsAdvanced => !IsSimple;

	public bool SimpleShowsCore
	{
		get
		{
			if (CoreVisible && !RallyVisible)
			{
				return Mode != PanelMode.Lobby;
			}
			return false;
		}
	}

	public string SetupTestHint
	{
		get
		{
			if (!IsSimple)
			{
				return "Start the OCR engine alone and look at the numbers on RUN.";
			}
			return "Start the OCR engine alone - the line at the top says whether it reads the game.";
		}
	}

	public bool IsSheetOpen => Sheet != PanelSheet.None;

	public bool IsDisableSheet => Sheet == PanelSheet.Disable;

	private string StartHint => HotkeyService.Format(HotkeyService.Parse(_settings.StartStopHotkey, _settings.StartStopModifiers));

	public string CapturingText
	{
		get
		{
			if (!IsCapturing)
			{
				return "";
			}
			return "SAVING";
		}
	}

	public PanelSettings CurrentSettings => _settings;

	private CoreAddress _address => PanelCores.Addresses(_fixedCores.Count > 0, _fixedCores, _settings.CoreHost, _settings.CorePort, _settings.CoreFingerprint)[0];

	public TimeSpan HudLookEvery { get; } = TimeSpan.FromSeconds(10L);

	private PanelMode Mode => PanelModes.Effective(_settings.Mode, Core.EventMatch.Length > 0);

	/// <summary>The racer mode in effect (Settings ▸ Server shows it).</summary>
	public PanelMode CurrentMode => Mode;

	public ContainerIndex Containers { get; private set; } = ContainerIndex.Empty;

	public CapturePlayRequest? ForcedCapturePlay { get; init; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ShellPage Page
	{
		get
		{
			return _page;
		}
		set
		{
			if (!EqualityComparer<ShellPage>.Default.Equals(_page, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Page);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRunPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRallyPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRunsPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSetupPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsViewPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLobbyPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSettingsPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSimpleRunPage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsMapsPage);
				_page = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Page);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRunPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRallyPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRunsPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSetupPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsViewPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLobbyPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSettingsPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSimpleRunPage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsMapsPage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CaptureOn
	{
		get
		{
			return _captureOn;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_captureOn, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CaptureOn);
				_captureOn = value;
				OnCaptureOnChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CaptureOn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DeckMode
	{
		get
		{
			return _deckMode;
		}
		[MemberNotNull("_deckMode")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_deckMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DeckMode);
				_deckMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DeckMode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DeckModeDescription
	{
		get
		{
			return _deckModeDescription;
		}
		[MemberNotNull("_deckModeDescription")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_deckModeDescription, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DeckModeDescription);
				_deckModeDescription = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DeckModeDescription);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IBrush DeckModeBrush
	{
		get
		{
			return _deckModeBrush;
		}
		[MemberNotNull("_deckModeBrush")]
		set
		{
			if (!EqualityComparer<IBrush>.Default.Equals(_deckModeBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DeckModeBrush);
				_deckModeBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DeckModeBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StartText
	{
		get
		{
			return _startText;
		}
		[MemberNotNull("_startText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_startText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartText);
				_startText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StartDetail
	{
		get
		{
			return _startDetail;
		}
		[MemberNotNull("_startDetail")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_startDetail, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartDetail);
				_startDetail = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartDetail);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool StartIsStop
	{
		get
		{
			return _startIsStop;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_startIsStop, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartIsStop);
				_startIsStop = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartIsStop);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool StartIsConnect
	{
		get
		{
			return _startIsConnect;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_startIsConnect, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartIsConnect);
				_startIsConnect = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartIsConnect);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool StartIsBusy
	{
		get
		{
			return _startIsBusy;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_startIsBusy, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartIsBusy);
				_startIsBusy = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartIsBusy);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LinkChipLabel
	{
		get
		{
			return _linkChipLabel;
		}
		[MemberNotNull("_linkChipLabel")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_linkChipLabel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LinkChipLabel);
				_linkChipLabel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LinkChipLabel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LinkChipText
	{
		get
		{
			return _linkChipText;
		}
		[MemberNotNull("_linkChipText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_linkChipText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LinkChipText);
				_linkChipText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LinkChipText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<KeyHint> KeyStrip
	{
		get
		{
			return _keyStrip;
		}
		[MemberNotNull("_keyStrip")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<KeyHint>>.Default.Equals(_keyStrip, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.KeyStrip);
				_keyStrip = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.KeyStrip);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SimpleModeName
	{
		get
		{
			return _simpleModeName;
		}
		[MemberNotNull("_simpleModeName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_simpleModeName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleModeName);
				_simpleModeName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleModeName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SimpleModeDescription
	{
		get
		{
			return _simpleModeDescription;
		}
		[MemberNotNull("_simpleModeDescription")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_simpleModeDescription, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleModeDescription);
				_simpleModeDescription = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleModeDescription);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SimpleLine
	{
		get
		{
			return _simpleLine;
		}
		[MemberNotNull("_simpleLine")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_simpleLine, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleLine);
				_simpleLine = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleLine);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SimpleSub
	{
		get
		{
			return _simpleSub;
		}
		[MemberNotNull("_simpleSub")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_simpleSub, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleSub);
				_simpleSub = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleSub);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SimpleFixText
	{
		get
		{
			return _simpleFixText;
		}
		[MemberNotNull("_simpleFixText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_simpleFixText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleFixText);
				_simpleFixText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleFixText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SimpleHasFix
	{
		get
		{
			return _simpleHasFix;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_simpleHasFix, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleHasFix);
				_simpleHasFix = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleHasFix);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SimpleOk
	{
		get
		{
			return _simpleOk;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_simpleOk, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleOk);
				_simpleOk = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleOk);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SimpleWarn
	{
		get
		{
			return _simpleWarn;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_simpleWarn, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleWarn);
				_simpleWarn = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleWarn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SimpleBad
	{
		get
		{
			return _simpleBad;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_simpleBad, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SimpleBad);
				_simpleBad = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SimpleBad);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool EngineFailed
	{
		get
		{
			return _engineFailed;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_engineFailed, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineFailed);
				_engineFailed = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineFailed);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SetupSummary
	{
		get
		{
			return _setupSummary;
		}
		[MemberNotNull("_setupSummary")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_setupSummary, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SetupSummary);
				_setupSummary = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SetupSummary);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PanelSheet Sheet
	{
		get
		{
			return _sheet;
		}
		set
		{
			if (!EqualityComparer<PanelSheet>.Default.Equals(_sheet, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Sheet);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSheetOpen);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsDisableSheet);
				_sheet = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Sheet);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSheetOpen);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsDisableSheet);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SheetTitle
	{
		get
		{
			return _sheetTitle;
		}
		[MemberNotNull("_sheetTitle")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sheetTitle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SheetTitle);
				_sheetTitle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SheetTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<string> SheetPoints
	{
		get
		{
			return _sheetPoints;
		}
		[MemberNotNull("_sheetPoints")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<string>>.Default.Equals(_sheetPoints, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SheetPoints);
				_sheetPoints = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SheetPoints);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SheetConfirm
	{
		get
		{
			return _sheetConfirm;
		}
		[MemberNotNull("_sheetConfirm")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sheetConfirm, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SheetConfirm);
				_sheetConfirm = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SheetConfirm);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HudVisible
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hudVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudVisible);
				_hudVisible = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCapturing
	{
		get
		{
			return _isCapturing;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCapturing, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCapturing);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CapturingText);
				_isCapturing = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCapturing);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CapturingText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowRallyCommand => showRallyCommand ?? (showRallyCommand = new RelayCommand(ShowRally));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowMapsCommand => showMapsCommand ?? (showMapsCommand = new RelayCommand(ShowMaps));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowRunCommand => showRunCommand ?? (showRunCommand = new RelayCommand(ShowRun));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowRunsCommand => showRunsCommand ?? (showRunsCommand = new RelayCommand(ShowRuns));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowSetupCommand => showSetupCommand ?? (showSetupCommand = new RelayCommand(ShowSetup));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowSettingsCommand => showSettingsCommand ?? (showSettingsCommand = new RelayCommand(ShowSettings));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowViewCommand => showViewCommand ?? (showViewCommand = new RelayCommand(ShowView));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowLobbyCommand => showLobbyCommand ?? (showLobbyCommand = new RelayCommand(ShowLobby));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowSimpleCommand => showSimpleCommand ?? (showSimpleCommand = new RelayCommand(ShowSimple));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowAdvancedCommand => showAdvancedCommand ?? (showAdvancedCommand = new RelayCommand(ShowAdvanced));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SimpleFixItCommand => simpleFixItCommand ?? (simpleFixItCommand = new AsyncRelayCommand(SimpleFixIt));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand TestOcrCommand => testOcrCommand ?? (testOcrCommand = new RelayCommand(TestOcr));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand PressBigButtonCommand => pressBigButtonCommand ?? (pressBigButtonCommand = new RelayCommand(PressBigButton));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ConfirmSheetCommand => confirmSheetCommand ?? (confirmSheetCommand = new RelayCommand(ConfirmSheet));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CloseSheetCommand => closeSheetCommand ?? (closeSheetCommand = new RelayCommand(CloseSheet));

	public event Action? HudChanged;

	public ShellViewModel(ISessionEnvironment environment, PanelSettingsStore? store = null, bool captureTools = false, bool syncClock = true, bool locked = false, IReadOnlyList<CoreAddress>? fixedCores = null)
	{
		_locked = locked;
		// v2.1 Instruments ▸ Vector reads your stick and keys from here.
		Views.Instruments.InputNow = () => Inputs.Now;
		Views.Instruments.Shell = this;
		IReadOnlyList<CoreAddress> readOnlyList = fixedCores;
		if (readOnlyList == null)
		{
			if (!PanelCores.IsFixedHere)
			{
				IReadOnlyList<CoreAddress> readOnlyList2 = Array.Empty<CoreAddress>();
				readOnlyList = readOnlyList2;
			}
			else
			{
				readOnlyList = DefaultCore.List;
			}
		}
		_fixedCores = readOnlyList;
		CaptureToolsVisible = captureTools;
		_store = store ?? new PanelSettingsStore();
		PanelSettings panelSettings = _store.Load();
		_settings = panelSettings with
		{
			Mode = PanelModes.UsableWith(panelSettings.Mode, locked)
		};
		if (_store.LoadedCredentialWasReadable)
		{
			_store.TrySave(_settings, out string _);
		}
		_session = new OcrSession(environment);
		_environment = environment;
		Settings = new SettingsViewModel(_store, _settings, OnSettingsApplied);
		Settings.UseMaps(_library.Maps);
		Settings.OfferModes(locked);
		Settings.ModeLock = () => (!_outputsWanted) ? null : (PanelModes.Name(Mode) + " is on - stop it first.");
		Settings.CaptureBoxApplied = CaptureBoxApplied;
		Core = new CoreLinkViewModel(() => _settings.RunsRoot, new ClockOptions
		{
			Enabled = syncClock
		})
		{
			StoredPairing = _settings.CorePairing,
			FixedCores = _fixedCores,
			Fingerprint = (_address.Fingerprint ?? ""),
			Host = _address.Host,
			Port = _address.Port.ToString(CultureInfo.InvariantCulture),
			OfferRuns = _settings.OfferRuns,
			HomeHost = _settings.HomeHost,
			HomePort = ((_settings.HomePort == 0) ? "" : _settings.HomePort.ToString(CultureInfo.InvariantCulture)),
			HomeFingerprint = _settings.HomeFingerprint
		};
		Core.Remember = SaveCoreSettings;
		Core.PropertyChanged += (object? _, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "LinkText")
			{
				_session.Messages.Trace("core: " + Core.LinkText);
			}
			else if (e.PropertyName == "Status" && Core.Status.Length > 0)
			{
				_session.Messages.Trace("core says: " + Core.Status);
			}
		};
		Control = new ControlViewModel(environment, PanelSettingsStore.ResolveRunsRoot(_settings), _session)
		{
			KeepMissDecodes = _settings.KeepMissDecodes,
			ModeProvider = () => Mode,
			RemoteRecordsLocallyProvider = () => _settings.RemoteRecordsLocally,
			ModeActiveProvider = () => _outputsWanted,
			RefusalProvider = () => _refusal,
			RefusalCountProvider = () => _refusals,
			ToggleEngine = ToggleEngine,
			ToggleMode = ToggleModeOnThePanel,
			CoordinateAgreement = () => CoordinateAgreement
		};
		_live = new LivePublisher((PositionUpdate update) =>
		{
			Core.Offer(update);
		}, () => _zone, () => Core.Uuid)
		{
			Clock = () => Core.ClockQuality,
			// On foot outside a ship or hab the debug text may show no local line: work it out from the global one, so
			// your party still sees you.
			Enrich = (PositionSample s) => { PositionSample w = Nav.WithLocal(s, out bool inferred); return (w, inferred); }
		};
		_race = new SoloRace((string note) =>
		{
			_session.NoteRun(note);
		});
		_signal = new StartSignal(() => Core.Time.UtcNow);
		_rallyGates = new RallyGates((RallyArrival arrival) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				Rally?.Arrived(arrival);
			});
			Task.Run(() =>
			{
				Core.OfferArrival(arrival);
			});
		});
		_session.Observer = new SampleFan(_live, _race, _rallyGates);
		Hud = new HudViewModel(_session);
		_lobbySurface = new PanelLobbySurface(Core);
		Lobby = new LobbyViewModel(_lobbySurface, SaveViewSettings);
		Lobby.Load(_settings.ToViewSettings());
		Lobby.LiveAllowed = PanelModes.WatchesLive(Mode);
		Core.PartyFrame += (PositionFrame frame) =>
		{
			_partyMembers.Observe(frame, Core.Time.UtcNow);
		};
		Core.PartyUpdated += () =>
		{
			if (!Core.InParty)
			{
				_partyMembers.Clear();
			}
			Reconcile();
			PartyChanged?.Invoke();
		};
		PartyLocal.Changed += () =>
		{
			Reconcile();
			PartyChanged?.Invoke();
		};
		Core.FrameReceived += (string partition, PositionFrame frame) =>
		{
			Lobby.Apply(partition, frame);
			_lobbyRacers.Observe(frame);
		};
		Core.MembershipChanged += (PartitionAssignment assignment) =>
		{
			Lobby.Apply(assignment);
		};
		Core.RaceChanged += (RaceState race) =>
		{
			Lobby.Apply(race);
		};
		Lobby.PropertyChanged += (object? _, PropertyChangedEventArgs e) =>
		{
			if (!(e.PropertyName != "MayWatchRecords"))
			{
				OnPropertyChanged("ViewVisible");
				if (!ViewVisible && Page == ShellPage.View)
				{
					Page = ShellPage.Run;
				}
			}
		};
		Boxes = new CaptureViewModel(_session, () => _settings, SaveBoxSettings);
		Runs = new RunsListViewModel(() => Control.RunsRoot);
		Rally = new RallyViewModel(Core, Look, () => Core.Time.UtcNow);
		Rally.PropertyChanged += (object? _, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "Radar")
			{
				Hud.ShowRadar(Rally.Radar);
			}
			if (e.PropertyName == "RadarText" && Rally.RadarText.Length > 0)
			{
				Hud.Acted = "radar: " + Rally.RadarText;
			}
		};
		Rally.PropertyChanged += (object? _, PropertyChangedEventArgs e) =>
		{
			if (!(e.PropertyName != "HasRally"))
			{
				OnPropertyChanged("RallyVisible");
				OnPropertyChanged("SimpleShowsCore");
				if (!RallyVisible && Page == ShellPage.Rally)
				{
					Page = ShellPage.Run;
				}
			}
		};
		_navSession = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
		Points = new SavedPointStore();
		Points.Load();
		Routes = new RouteStore(StorageFolders.RoutesAtStart);
		Routes.Load();
		// Routes are saved only when you press Save route (1.1.2): edits show straight away and wait for it.
		if (Routes.AutoSave) Routes.SetAutoSave(false);
		ExampleContent.InstallOnce(Routes);
		// v1.4: the racer's own layouts (the old My maps) become routes, once; tracks only come from Race Control.
		if (MyMapsMove.RunOnce(_library.All, Routes) is { } movedMaps) _movedMapsNote = movedMaps;
		// Route files changed outside Co-Driver are read again, and new ones in the routes folder show up.
		_routeFileCheck = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
		_routeFileCheck.Tick += (object? _, EventArgs _) => Routes.CheckFiles();
		_routeFileCheck.Start();
		Telemetry.GameEvent += e => Dispatcher.UIThread.Post(() => OnTelemetryEvent(e));
		// v2.0.6: the player's inputs go with the flight run under way (on this PC only).
		Inputs.Changed += () => { if (InputSettings.Current.RecordWithRuns) Flight.FeedInput(Inputs.Now, DateTime.UtcNow); };
		_groundTick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
		_groundTick.Tick += (object? _, EventArgs _) => Ground.Reading(Nav.HereLocal, Nav.HereContainer, Telemetry.Fresh(DateTime.UtcNow));
		_groundTick.Start();
		// The route on the game: "follow the editor" is gone (1.1.2); from the Route Map, the layer ticked NAV.
		Views.RoutesView.FollowsEditor = false;
		RouteMapSettings.Changed += () => Dispatcher.UIThread.Post(ApplyNavSource);
		Routes.Changed += () => Dispatcher.UIThread.Post(ApplyNavSource);
		ApplyNavSource();
		Routes.Changed += () =>
		{
			Dispatcher.UIThread.Post(OnRoutesChanged);
		};
		Alignments.Load();
		Nav = new NavigationViewModel(Points, () => GuidanceOn, () => _navSession)
		{
			Frames = () => _frames,
			Latest = () => (!_session.TryGetLatest(out PositionSample sample)) ? null : sample,
			Viewport = () =>
			{
				GameWindowState game = _game;
				return (!game.Found) ? (Width: 0, Height: 0) : (Width: game.Width, Height: game.Height);
			},
			Map = () => NavigationMaps.Choose(_library.MapsFor(Core.RaceGroup), Core.RaceMapId, _settings.NavigationMap),
			SurfaceDistance = () => _settings.NavSurfaceDistance,
			Route = (MapDefinition? map) => RouteTargets.Shows(Routes.Active, map, _session.TryGetLatest(out PositionSample routeHere) ? routeHere.ContainerClassification : null) ? Routes.ActiveTargets : Array.Empty<RouteTarget>(),
			RouteLabel = (MapDefinition? map) => RouteLabelFor(map),
			RouteFocusSetting = () => (Routes.Focus, Routes.FocusKm),
			RouteBrightnessSetting = () => Routes.Brightness,
			RouteShortLabelsSetting = () => Routes.ShortLabels,
			Others = () =>
			{
				List<NavPoint> others = new List<NavPoint>();
				if (Mode == PanelMode.Lobby)
				{
					others.AddRange(_lobbyRacers.Targets(Core.Time.UtcNow, Core.Uuid, Core.LobbyMemberNames(), ClassificationOf));
				}
				// A saved run you're racing in Practice.
				if (Ghost.Target() is { } ghost)
				{
					others.Add(ghost);
				}
				// A second route to compare, shown beside the overlay route (Routes ▸ While driving ▸ Compare with).
				RouteMapSettings rm = RouteMapSettings.Current;
				foreach (var (routeId, _, _) in rm.RoutesFor(rm.EffectiveCompare, Routes.ActiveId))
				{
					if (Routes.Find(routeId) is not { } cmp) continue;
					foreach (RoutePoint p in cmp.Points.Where(p => p.Shown).Take(200))
					{
						others.Add(new NavPoint
						{
							Id = "cmp:" + cmp.Id.ToString("N") + ":" + p.Id,
							Name = p.Name.Length > 0 ? p.Name : cmp.Name,
							Comment = "compare · " + cmp.Name,
							Kind = NavPointKind.Marked,
							Frame = NavFrame.Local,
							Container = cmp.Container,
							X = p.X,
							Y = p.Y,
							Z = p.Z
						});
					}
				}
				// The Co-Driver party, in every mode, while party markers are on.
				// And teammates in a team event (team markers), even when they aren't in your party.
				var team = Core.Run?.TeamSeats;
				if (PartyLocal.Shown && (Core.InParty || team is { Count: > 1 }))
				{
					others.AddRange(_partyMembers.Targets(Core.Time.UtcNow, Core.Uuid, Core.Party, ClassificationOf, PartyLocal.MarkerLiftM, team));
				}
				return others;
			},
			PartyLookFor = PartyLookFor
		};
		Core.LobbyControl.IsOffered = PanelModes.OffersLobbyControl(Mode);
		_modeApplied = Mode;
		Core.PropertyChanged += (object? _, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "EventMatch")
			{
				ApplyMode();
			}
		};
		LoadCatalog();
		MapsPage = new MapsViewModel(_library, new LinkSharing(Core), () => Points.All, (string c) => _entries.GetValueOrDefault(c), (string c) => _frames.GetValueOrDefault(c), (string what) =>
		{
			_session.Messages.Add(MessageLevel.Info, what);
		});
		if (_movedMapsNote != null) _session.Messages.Add(MessageLevel.Info, _movedMapsNote);
		if (Program.MovedNote is { } moved) _session.Messages.Add(MessageLevel.Info, moved);
		if (AppUpdate.LastFailure() is { } updateFailed) _session.Messages.Add(MessageLevel.Warning, "The last update didn't finish - Settings ▸ Updates ▸ Check for updates, then Reinstall this version. " + updateFailed);
		_mapSync = new MapSync(_library, Core.FetchMapAsync);
		_mapSync.Report += (string what) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				_session.Messages.Add(MessageLevel.Warning, what);
			});
		};
		_library.Changed += () =>
		{
			Dispatcher.UIThread.Post(OnMapsChanged);
			TrackLibraryChanged?.Invoke();
		};
		Core.CoreMapsChanged += (IReadOnlyList<MapSummary> maps) =>
		{
			_mapSync.CoreListed(maps);
		};
		Core.MembershipChanged += (PartitionAssignment assignment) =>
		{
			_mapSync.LobbiesListed(LobbyMaps(assignment));
			// v2.1: the official tracks come in every snapshot (the server never sends the old core/maps list), so this PC
			// downloads new and changed ones - including tracks staff send to Race Control's Track Library.
			_mapSync.CoreListed(assignment.Maps);
			TrackLibraryChanged?.Invoke();
			MapsPage.Refresh();
		};
		_lobbySurface.UseMaps(_library.MapsFor(Core.RaceGroup));
		ApplyHotkeys();
		_hotkeys.Start();
	}

	private string _routeKeysApplied = "";

	/// <summary>Registers the route's next / previous point hotkeys (My Routes; default Ctrl+F11 and Ctrl+Shift+F11).</summary>
	private void ApplyRouteHotkeys()
	{
		_routeKeysApplied = RouteKeysNow();
		RegisterRouteKey("route-next", Routes.NextKey, 1);
		RegisterRouteKey("route-previous", Routes.PreviousKey, -1);
		RegisterRouteKey("route-turn", Routes.TurnKey, 0);
		RegisterMapKey("map-zoom-in", Routes.NavMap.ZoomInKey, -1);
		RegisterMapKey("map-zoom-out", Routes.NavMap.ZoomOutKey, 1);
	}

	private string _rallyKeysApplied = "";
	private bool _rallyHooked;

	private string RallyKeysNow() => RallyCards.RallyCardsSettings.Current.NextKey + "|" + RallyCards.RallyCardsSettings.Current.PreviousKey + "|" + RallyCards.RallyCardsSettings.Current.FirstKey;

	/// <summary>Rally Cards: next / previous / first card in the race window (Routes ▸ Rally Cards ▸ IN THE RACE).</summary>
	private void ApplyRallyHotkeys()
	{
		_rallyKeysApplied = RallyKeysNow();
		RallyCards.RallyCardsSettings s = RallyCards.RallyCardsSettings.Current;
		RegisterRallyKey("rally-next", s.NextKey, 1);
		RegisterRallyKey("rally-previous", s.PreviousKey, -1);
		RegisterRallyKey("rally-first", s.FirstKey, 0);
	}

	private string _lapKeysApplied = "";
	private bool _lapHooked;

	private static string LapKeysNow()
	{
		RaceHudSettings s = RaceHudSettings.Current;
		return string.Join("|", s.LapToggleKey, s.LapRestartKey, s.LapSizeKey, s.StopwatchKey, s.StopwatchLapKey, s.StopwatchResetKey);
	}

	/// <summary>
	/// v2.1.4 lap practice keys (Settings ▸ Race Panel ▸ Lap Board): keyboard, mouse or joystick/HOTAS/HOSAS buttons,
	/// so you can work them without taking your hands off the controls. Each press is one action in Uplink only.
	/// </summary>
	private void ApplyLapHotkeys()
	{
		_lapKeysApplied = LapKeysNow();
		RegisterAction("lap-toggle", RaceHudSettings.Current.LapToggleKey, () => Hud.Acted = LapToggle());
		RegisterAction("lap-restart", RaceHudSettings.Current.LapRestartKey, () => Hud.Acted = Laps.Restart() ? "Lap restarted: drive through the start/finish line" : "No lap timing on this route");
		RegisterAction("lap-size", RaceHudSettings.Current.LapSizeKey, () =>
		{
			string next = RaceHudSettings.Current.LapSize switch { "small" => "normal", "normal" => "large", _ => "small" };
			RaceHudSettings.Set(RaceHudSettings.Current with { LapSize = next });
			Hud.Acted = "Lap board: " + next;
		});
		RegisterAction("stopwatch", RaceHudSettings.Current.StopwatchKey, () => Hud.Acted = Stopwatch.StartStop(DateTime.UtcNow));
		RegisterAction("stopwatch-lap", RaceHudSettings.Current.StopwatchLapKey, () => Hud.Acted = Stopwatch.Lap(DateTime.UtcNow));
		RegisterAction("stopwatch-reset", RaceHudSettings.Current.StopwatchResetKey, () => Hud.Acted = Stopwatch.Reset());
	}

	/// <summary>The Lap Timing key: turns your lap timing on or off (and sets it to be yours, not the route's).</summary>
	public string LapToggle()
	{
		bool on = !(RaceHudSettings.Current.LapMode == "racer" ? RaceHudSettings.Current.LapsOn : Routes.Active?.LapsEnabled ?? true);
		RaceHudSettings.Set(RaceHudSettings.Current with { LapMode = "racer", LapsOn = on });
		return on ? "Lap timing on" : "Lap timing off";
	}

	private string _tripKeysApplied = "";
	private bool _tripHooked;

	private static string TripKeysNow() => TripMeterSettings.Current.ResetAKey + "|" + TripMeterSettings.Current.ResetBKey + "|" + TripMeterSettings.Current.ResetBothKey;

	/// <summary>Trip meter: reset Trip A / Trip B keys (Panels / HUD ▸ Trip meter).</summary>
	private void ApplyTripHotkeys()
	{
		_tripKeysApplied = TripKeysNow();
		RegisterAction("trip-reset-a", TripMeterSettings.Current.ResetAKey, () => { TripMeter.ResetA(); Hud.Acted = "Trip A reset"; });
		RegisterAction("trip-reset-b", TripMeterSettings.Current.ResetBKey, () => { TripMeter.ResetB(); Hud.Acted = "Trip B reset"; });
		RegisterAction("trip-reset-both", TripMeterSettings.Current.ResetBothKey, () => { TripMeter.ResetA(); TripMeter.ResetB(); Hud.Acted = "Trip A and B reset"; });
	}

	private string _terrainKeyApplied = "";
	private bool _terrainHooked;

	/// <summary>
	/// v1.5.4: Maps ▸ 3D (Terrain) ▸ Mark My Location from the game (default Ctrl+Shift+F7). The 3D Terrain page, when it's
	/// open, marks with its chosen kind and name; otherwise a plain point is marked.
	/// </summary>
	public static Func<string>? TerrainMarkHandler { get; set; }
	/// <summary>v2.0.5: Flight Course, while a boundary is being marked: the same key adds a mark to it (no Surveyor needed).</summary>
	public static Func<string?>? BoundaryMarkHandler { get; set; }

	private void ApplyTerrainHotkey()
	{
		_terrainKeyApplied = GroundMapSettings.Current.MarkKey;
		RegisterAction("terrain-mark", GroundMapSettings.Current.MarkKey, () => Hud.Acted = BoundaryMarkHandler?.Invoke() is string marked ? marked : !Plugins.Makes(Plugins.Surveyor) ? "Mark My Location is Surveyor's - switch Surveyor on under Plugins"
			: TerrainMarkHandler?.Invoke() ?? MarkTerrainPoint("", TerrainMarkKinds.Point));
	}

	/// <summary>Marks where you are on the ground (Mark My Location), returning what happened.</summary>
	public string MarkTerrainPoint(string name, string kind)
	{
		if (Nav.HereContainer is not string body || Nav.HereLocal is not { } here) return "Uplink doesn't know where you are yet - stand on the moon or planet with r_DisplayInfo showing, then mark.";
		bool inVehicle = Telemetry.Fresh(DateTime.UtcNow)?.Vehicle != null;
		return Ground.Mark(here, body, inVehicle, name, kind);
	}

	private string _flightKeyApplied = "";
	private bool _flightHooked;

	/// <summary>Flight HUD: the key that restarts the flight course (Panels / HUD ▸ Flight HUD).</summary>
	private void ApplyFlightHotkey()
	{
		_flightKeyApplied = FlightHudSettings.Current.RestartKey;
		RegisterAction("flight-restart", FlightHudSettings.Current.RestartKey, RestartFlight);
	}

	private void RegisterAction(string id, string hotkey, Action act)
	{
		if (hotkey.Length == 0)
		{
			_hotkeys.Register(id, HotkeyService.Parse("F24", "Control,Alt,Shift,Windows"), () => { });
			return;
		}
		(string key, string modifiers) = RouteHotkeys.Split(hotkey);
		_hotkeys.Register(id, HotkeyService.Parse(key, modifiers), () => Dispatcher.UIThread.Post(act));
	}

	private void RegisterRallyKey(string id, string hotkey, int by)
	{
		if (hotkey.Length == 0)
		{
			_hotkeys.Register(id, HotkeyService.Parse("F24", "Control,Alt,Shift,Windows"), () => { });
			return;
		}
		(string key, string modifiers) = RouteHotkeys.Split(hotkey);
		_hotkeys.Register(id, HotkeyService.Parse(key, modifiers), () => Dispatcher.UIThread.Post(() => FlipRallyCard(by)));
	}

	/// <summary>Next (+1), previous (−1) or first (0) Rally Card of the chosen deck.</summary>
	public void FlipRallyCard(int by)
	{
		RallyCards.RallyCardsSettings s = RallyCards.RallyCardsSettings.Current;
		int count = RallyCards.RallyDeckStore.Find(s.DeckId)?.Cards.Count ?? 0;
		if (count == 0) return;
		int card = by == 0 ? 0 : Math.Clamp(s.Card + by, 0, count - 1);
		if (card != s.Card) RallyCards.RallyCardsSettings.Set(s with { Card = card });
		Hud.Acted = "card " + (card + 1) + " / " + count;
	}

	private string RouteKeysNow() => Routes.NextKey + "|" + Routes.PreviousKey + "|" + Routes.TurnKey + "|" + Routes.NavMap.ZoomInKey + "|" + Routes.NavMap.ZoomOutKey;

	private void RegisterMapKey(string id, string hotkey, int by)
	{
		if (hotkey.Length == 0)
		{
			_hotkeys.Register(id, HotkeyService.Parse("F24", "Control,Alt,Shift,Windows"), () =>
			{
			});
			return;
		}
		(string key, string modifiers) = RouteHotkeys.Split(hotkey);
		_hotkeys.Register(id, HotkeyService.Parse(key, modifiers), () =>
		{
			Dispatcher.UIThread.Post(() => ZoomNavMap(by));
		});
	}

	/// <summary>Zooms the Nav Map one step (mouse wheel over it, or the zoom keys); this switches Auto zoom off.</summary>
	public void ZoomNavMap(int by)
	{
		NavMapSettings map = Routes.NavMap;
		double from = map.AutoZoom ? NavMapSettings.AutoRange(Nav.RouteNext?.Km) : map.RangeKm;
		double to = NavMapSettings.Step(from, by);
		Routes.SetNavMap(map with { RangeKm = to, AutoZoom = false });
		Hud.Acted = "map " + to.ToString("0.#", CultureInfo.InvariantCulture) + " km" + (map.AutoZoom ? " (auto zoom off)" : "");
	}

	/// <summary>Asks the Nav Map to draw everything again from the route (Settings ▸ NAV MAP ▸ Rebuild map from route).</summary>
	public event Action? NavMapRebuildRequested;

	public string RebuildNavMap()
	{
		Routes.RebuildActive();
		NavMapRebuildRequested?.Invoke();
		Nav.Refresh();
		RouteLayer active = Routes.Active;
		return (active == null) ? "map rebuilt - no route is your overlay layer" : ("map rebuilt from '" + active.Name + "' - " + Routes.ActiveTargets.Count + " points");
	}

	private void RegisterRouteKey(string id, string hotkey, int by)
	{
		if (hotkey.Length == 0)
		{
			// The hotkey service has no way to remove one: park it on a combination no one presses.
			_hotkeys.Register(id, HotkeyService.Parse("F24", "Control,Alt,Shift,Windows"), () =>
			{
			});
			return;
		}
		(string key, string modifiers) = RouteHotkeys.Split(hotkey);
		_hotkeys.Register(id, HotkeyService.Parse(key, modifiers), () =>
		{
			Dispatcher.UIThread.Post(() => RouteKey(by));
		});
	}

	/// <summary>
	/// A route key: by 0 hides or shows the route overlay, +1 / -1 step the NEXT point (the hotkeys, and v2.1's Touch
	/// Deck buttons).
	/// </summary>
	public void RouteKey(int by)
	{
		if (by == 0)
		{
			// Hide or show the route overlay (the route on the game). An event that doesn't allow it keeps it off.
			if (Core.PanelBlockedBy("overlay") is { } ev) { Hud.Acted = "the route overlay is off for " + ev; return; }
			if (Core.ConfigLockedBy is { } readyFor) { Hud.Acted = "locked while you're ready for " + readyFor; return; }
			if (Routes.ActiveId == null) { Hud.Acted = "no route on the game - pick one in Panels / HUD ▸ Route overlay"; return; }
			// Hidden for now: a setting, not an edit to the route's file.
			Routes.SetOverlayHidden(!Routes.OverlayHidden);
			Hud.Acted = Routes.OverlayHidden ? "route overlay hidden" : "route overlay on";
		}
		else
		{
			Hud.Acted = (Nav.RouteNext == null && !Nav.RouteFinished) ? WhyNoRouteToStep() : Nav.StepRoute(by);
		}
	}

	/// <summary>Why the route keys have nothing to step through: the HUD says so instead of doing nothing.</summary>
	private string WhyNoRouteToStep()
	{
		RouteLayer active = Routes.Active;
		if (active == null)
		{
			return "no route chosen - My Routes: tick 'Use as my overlay layer'";
		}
		if (!active.Shown)
		{
			return "route '" + active.Name + "' is hidden - My Routes: Show this layer";
		}
		if (!GuidanceOn)
		{
			return "navigation is off - make a route active, or choose a track on SETUP";
		}
		if (active.Points.Count == 0)
		{
			return "route '" + active.Name + "' has no points yet";
		}
		if (Routes.ActiveTargets.Count == 0)
		{
			return "every point of route '" + active.Name + "' is hidden";
		}
		if (!Routes.ActiveTargets.Any((RouteTarget t) => t.Waypoint))
		{
			return "route '" + active.Name + "' has only obstacles, which are not waypoints";
		}
		return "route '" + active.Name + "' is for another track or moon";
	}

	private void OnRoutesChanged()
	{
		if (RouteKeysNow() != _routeKeysApplied)
		{
			ApplyRouteHotkeys();
		}
	}

	private string? RouteLabelFor(MapDefinition? map)
	{
		RouteLayer active = Routes.Active;
		if (active == null)
		{
			return null;
		}
		if (!active.Shown)
		{
			return "route " + active.Name + " (hidden)";
		}
		return map == null || RouteTargets.AppliesTo(active, map) ? ("route " + active.Name) : ("route " + active.Name + " is for another track");
	}

	/// <summary>The tracks this Co-Driver has (for making an event's course from a route).</summary>
	public IReadOnlyList<MapDefinition> TracksForEvents => _library.MapsFor(Core.RaceGroup);

	// ================================================================ v2.1: Race Control's Track Library

	/// <summary>The official tracks or this PC's copies changed.</summary>
	public event Action? TrackLibraryChanged;

	/// <summary>True when this account has a staff key: only staff send routes to Race Control.</summary>
	public bool IsStaff => Core.IsConnected && Core.EventDesk is { IsCoordinator: true };

	/// <summary>The server's official tracks, and whether each is on this PC yet.</summary>
	public IReadOnlyList<RaceControlTrack> OfficialTracks =>
		(Core.CurrentMembership?.Maps ?? Array.Empty<MapSummary>()).Select(m => new RaceControlTrack(m, _library.Find(m.Id) != null, m.SharedBy == Core.Uuid)).ToList();

	/// <summary>Sends a route to Race Control's Track Library as an official track (staff only). Null when done, else the problem.</summary>
	public async Task<string?> SendRouteToRaceControlAsync(RouteLayer route)
	{
		if (!Core.IsConnected) return "not connected to the server";
		if (!IsStaff) return "only event staff (with a staff key) can send routes to Race Control";
		byte[]? package = RouteTrackPackage.Make(route, _library.MapsFor(Core.RaceGroup), out _, out string? problem, c => _entries.GetValueOrDefault(c)?.Id);
		if (package == null) return problem;
		return RouteTrackPackage.Problem(await Core.ShareMapAsync(package, MapUpload.RaceControlLibrary));
	}

	/// <summary>Takes a track out of Race Control's Track Library (whoever sent it, or a moderator).</summary>
	public async Task<string?> RemoveRaceControlTrackAsync(Guid trackId)
	{
		if (!IsStaff) return "only event staff can take tracks out";
		return RouteTrackPackage.Problem(await Core.UnshareMapAsync(trackId, MapUpload.RaceControlLibrary));
	}

	// ================================================================ v2.1: Community Tracks

	/// <summary>Where you are now on a moon or planet (body-local km), from r_DisplayInfo in the last 10 s; null otherwise.</summary>
	public Vec3? LatestLocalKm()
	{
		if (!_session.TryGetLatest(out PositionSample sample) || DateTime.UtcNow - sample.TimestampUtc > TimeSpan.FromSeconds(10)) return null;
		return Nav.WithLocal(sample, out bool _).Local;
	}

	/// <summary>
	/// The pre-start steps this PC vouches for: ticked boxes, and on foot or in a vehicle as game telemetry says on this PC.
	/// Only the step numbers go to the server - never the telemetry (CIG Developer Terms §5). Spots and zones the server
	/// checks itself from your positions.
	/// </summary>
	public List<int> CommunityAppSteps(CommunityTrackSettings settings, ISet<int> ticked)
	{
		var (_, onFoot) = PanelFit.Read(GameTelemetryHub.Current?.Latest, DateTime.UtcNow);
		var done = new List<int>();
		for (int i = 0; i < settings.Steps.Count; i++)
		{
			bool yes = settings.Steps[i].Kind switch
			{
				CommunityStepKinds.Tick => ticked.Contains(i),
				CommunityStepKinds.OnFootAt => onFoot == true,
				CommunityStepKinds.InVehicle => onFoot == false,
				_ => false
			};
			if (yes) done.Add(i);
		}
		return done;
	}

	/// <summary>True when game telemetry is coming in (the on-foot and in-vehicle steps need it).</summary>
	public bool TelemetrySays => PanelFit.Read(GameTelemetryHub.Current?.Latest, DateTime.UtcNow).OnFoot != null;

	/// <summary>The server reads its tracks folder again and tells everyone; this PC also downloads anything it's missing.</summary>
	public async Task<string> RefreshRaceControlTracksAsync()
	{
		if (!Core.IsConnected) return "not connected to the server";
		string said;
		if (IsStaff)
		{
			EventReply reply = await Core.EventAsync(new EventRequest { Action = EventRequest.TracksReload });
			said = reply.Ok ? reply.Detail ?? "refreshed" : reply.Error ?? "the server didn't refresh";
		}
		else said = "refreshed";
		await _mapSync.CoreListed(Core.CurrentMembership?.Maps ?? Array.Empty<MapSummary>());
		TrackLibraryChanged?.Invoke();
		return said;
	}

	/// <summary>
	/// The game's container for a moon or planet as a spreadsheet names it (v1.5.4): its container name ("OOC_Stanton_2b_Daymar"),
	/// its plain name ("Daymar") or its internal name ("Stanton2b"), any case. Null when the catalog doesn't know it.
	/// </summary>
	public string? ContainerNamed(string text)
	{
		string t = text.Trim();
		if (t.Length == 0) return null;
		if (_entries.ContainsKey(t)) return t;
		foreach (var (classification, e) in _entries)
		{
			if (string.Equals(classification, t, StringComparison.OrdinalIgnoreCase) || string.Equals(e.Name, t, StringComparison.OrdinalIgnoreCase)
				|| string.Equals(e.InternalName, t, StringComparison.OrdinalIgnoreCase) || string.Equals(NavMapNotes.BodyName(classification), t, StringComparison.OrdinalIgnoreCase))
				return classification;
		}
		return null;
	}

	public RoutesViewModel CreateRoutesViewModel()
	{
		return new RoutesViewModel(Routes, () => NavigationMaps.Choose(_library.MapsFor(Core.RaceGroup), Core.RaceMapId, _settings.NavigationMap).Map, () => (!_session.TryGetLatest(out PositionSample sample)) ? null : Nav.WithLocal(sample, out bool _), (string what) =>
		{
			_session.Messages.Add(MessageLevel.Warning, what);
		})
		{
			PartySpots = () => _partyMembers.Spots(Core.Time.UtcNow, Core.Uuid, Core.Party, ClassificationOf),
			ContainerFor = ContainerNamed,
			Recorder = Recorder,
			ResetProgress = Nav.ResetRouteProgress,
			SavedPlaces = () => Points.All,
			Tracks = () => _library.MapsFor(Core.RaceGroup),
			ContainerIdOf = c => _entries.GetValueOrDefault(c)?.Id,
			IsStaff = () => IsStaff,
			SendToRaceControl = SendRouteToRaceControlAsync,
			Frames = () => _frames
		};
	}

	public void MarkHere()
	{
		// Marking route points is Co-Driver's (v2.0); recording a route is too.
		if (!Plugins.Makes(Plugins.CoDriver)) { Hud.Acted = "Marking route points is Co-Driver's - switch Co-Driver on under Plugins"; return; }
		if (Recorder.State == RecorderState.Recording || Recorder.State == RecorderState.Paused)
		{
			// While a route is being recorded, the mark key forces a point into the recording.
			PositionSample sample = (!_session.TryGetLatest(out PositionSample latest)) ? null : Nav.WithLocal(latest, out bool _);
			string name = Nav.NewName;
			if (Recorder.Mark(sample, name))
			{
				Nav.NewName = "";
				Hud.Acted = "recording: " + Recorder.Points[Recorder.Points.Count - 1].Name + " marked (" + Recorder.Points.Count + " points)";
			}
			else
			{
				Hud.Acted = "recording: " + Recorder.Problem;
			}
			return;
		}
		RouteLayer route = Routes.Active;
		if (route == null && Routes.MarkIntoActive)
		{
			// No route yet: the first mark starts one - for the track, or (no track) for the moon or planet you're on.
			route = CreateRoutesViewModel().NewRoute();
		}
		if (route != null && Routes.MarkIntoActive)
		{
			string name = Nav.NewName;
			string result = CreateRoutesViewModel().MarkInto(route, name);
			if (result.StartsWith("added ", StringComparison.Ordinal))
			{
				Nav.NewName = "";
			}
			Nav.Status = "route: " + result;
			Hud.Acted = "route: " + result;
			return;
		}
		if (!NavigationOn)
		{
			Hud.Acted = "nothing to mark into - put a route on the game, or choose a track on SETUP";
			return;
		}
		Nav.SaveHereCommand.Execute(null);
		Hud.Acted = Nav.Status ?? "marked";
	}

	/// <summary>
	/// Your place for the route bar's Position section when no event sends one: against a saved run in Practice, in a party
	/// race, or P1 of 1 when you're on your own.
	/// </summary>
	/// <summary>Party members with a fresh position (for Nav to).</summary>
	public IReadOnlyList<PartySpot> PartySpotsNow() => _partyMembers.Spots(Core.Time.UtcNow, Core.Uuid, Core.Party, ClassificationOf);

	/// <summary>Where Nav to points: the target's position, name and color, when it can be found on this moon or planet.</summary>
	public (Vec3 At, string Name, string Colour)? ResolveNavTo()
	{
		string? t = NavTo.Target;
		if (t == null) return null;
		if (t.StartsWith("route:", StringComparison.Ordinal) && t.IndexOf('/') is int slash && slash > 0)
		{
			// A point of another route: route:<route id>/<point id>.
			if (Guid.TryParse(t["route:".Length..slash], out Guid rid) && Routes.Find(rid) is { } other
				&& other.Points.FirstOrDefault(p => p.Id == t[(slash + 1)..]) is { } op && string.Equals(other.Container, Nav.HereContainer, StringComparison.OrdinalIgnoreCase))
				return (new Vec3(op.X, op.Y, op.Z), (op.Name.Length > 0 ? op.Name : "route point") + " (" + other.Name + ")", op.Colour);
		}
		else if (t.StartsWith("route:", StringComparison.Ordinal) && Routes.Active is { } route)
		{
			string id = t["route:".Length..];
			if (route.Points.FirstOrDefault(p => p.Id == id) is { } p && route.Container == Nav.HereContainer)
				return (new Vec3(p.X, p.Y, p.Z), p.Name.Length > 0 ? p.Name : "route point", p.Colour);
		}
		else if (t.StartsWith("point:", StringComparison.Ordinal))
		{
			// v2.1: one of your saved points (Mission ▸ Nav to, when a contract names it).
			string pid = t["point:".Length..];
			if (Points.All.FirstOrDefault(p => p.Id == pid) is { Frame: NavFrame.Local } sp && string.Equals(sp.Container, Nav.HereContainer, StringComparison.OrdinalIgnoreCase))
				return (new Vec3(sp.X, sp.Y, sp.Z), sp.Name, "#FD904C");
		}
		else if (t.StartsWith("party:", StringComparison.Ordinal))
		{
			string uuid = t["party:".Length..];
			if (PartySpotsNow().FirstOrDefault(s => s.Uuid == uuid) is { } s && s.Container == Nav.HereContainer)
				return (new Vec3(s.X, s.Y, s.Z), s.Name, "#FF6BD6");
		}
		return null;
	}

	public RacerPlace LocalPlace()
	{
		if (Mode == PanelMode.Race && Ghost.Place() is { } vsGhost) return vsGhost;
		if (Core.IsConnected && Core.Party?.Race is { Phase: "Running" or "Ended" } race && race.Racers.FirstOrDefault(r => r.Uuid == Core.Uuid) is { } me)
		{
			var order = race.Racers.OrderBy(r => r.Place > 0 ? r.Place : int.MaxValue).ThenByDescending(r => r.Passed).ThenBy(r => r.LastSplitMs ?? long.MaxValue).ToList();
			return new RacerPlace { EventName = race.Name, Type = "Staggered", State = me.State, Position = order.FindIndex(r => r.Uuid == me.Uuid) + 1, Field = race.Racers.Count, AtCheckpoint = me.Passed, Checkpoints = race.Gates };
		}
		int field = Core.IsConnected && Core.Party is { InParty: true } p ? Math.Max(1, p.Members.Count(m => m.Online)) : 1;
		return new RacerPlace { EventName = PanelModes.Name(Mode), Type = "PointToPoint", State = "Racing", Position = 1, Field = field };
	}

	public async Task ConfirmReadyAsync()
	{
		// A party race's ready check works in any mode: the key marks you ready (or not) for the host's countdown.
		if (Core.IsConnected && Core.Party?.Race is { Phase: "Preparing" or "CountingDown" } partyRace
			&& partyRace.Racers.FirstOrDefault(r => r.Uuid == Core.Uuid) is { State: "Entered" or "Ready" } me)
		{
			bool ready = me.State != "Ready";
			PartyReply reply = await Core.PartyAsync(new PartyRequest { Action = PartyRequest.Ready, IsReady = ready }).ConfigureAwait(continueOnCapturedContext: true);
			Hud.Acted = reply.Ok ? (ready ? "ready for the party race" : "not ready") : (reply.Error ?? "not ready yet");
			return;
		}
		if (!PanelModes.FollowsTheCore(Mode))
		{
			Hud.Acted = "this panel is not following a Core";
			return;
		}
		if (Core.HasConfirmedReady)
		{
			Hud.Acted = "already ready";
			return;
		}
		await Core.ConfirmReadyCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
		Hud.Acted = (Core.HasConfirmedReady ? "ready - the Core has been told" : (Core.Status ?? "not ready yet"));
	}

	public async Task AcknowledgeNoticeAsync()
	{
		if (Core.HasHandoff)
		{
			await AnswerHandoffAsync().ConfigureAwait(continueOnCapturedContext: true);
		}
		else if (Core.HasNoticeToAnswer)
		{
			await Core.AcknowledgeNoticeCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
		}
	}

	private async Task AnswerHandoffAsync()
	{
		DateTime utcNow = DateTime.UtcNow;
		if (_handoffArmedUntil < utcNow)
		{
			_handoffArmedUntil = utcNow + TimeSpan.FromSeconds(3L);
			Hud.Acted = "press " + _answerHint + " again to join";
		}
		else
		{
			_handoffArmedUntil = DateTime.MinValue;
			await Core.AcceptHandoffCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
		}
	}

	private void RecordAlignments()
	{
		LiveAlignment alignment = Nav.Alignment;
		string fileName = string.Join(" + ", new[] { ContainerCatalog.DefaultPath }.Concat(ContainerCatalog.SplitPaths(_settings.ObjectContainersCsvPath)).Select(Path.GetFileName));
		foreach (KeyValuePair<string, AlignmentReport> item in alignment.All())
		{
			item.Deconstruct(out var key, out var value);
			string container = key;
			AlignmentReport report = value;
			if (report.Samples >= 90 && !(report.CentreSpreadMetres >= 40.0))
			{
				Alignments.Record(MeasuredAlignment.From(container, report, Core.Time.UtcNow, fileName), out key);
			}
		}
	}

	public PointsViewModel CreatePointsViewModel()
	{
		return new PointsViewModel(Points, () => _frames, () => Core.Time.UtcNow);
	}

	[RelayCommand]
	private void ShowRally()
	{
		if (RallyVisible)
		{
			Page = ShellPage.Rally;
		}
	}

	[RelayCommand]
	private void ShowMaps()
	{
		if (MapsVisible)
		{
			MapsPage.RefreshPlaces();
			Page = ShellPage.Maps;
		}
	}

	[RelayCommand]
	private void ShowRun()
	{
		Page = ShellPage.Run;
	}

	[RelayCommand]
	private void ShowRuns()
	{
		Runs.Refresh();
		Page = ShellPage.Runs;
	}

	[RelayCommand]
	private void ShowSetup()
	{
		Page = ShellPage.Setup;
	}

	[RelayCommand]
	private void ShowSettings()
	{
		Page = ShellPage.Settings;
	}

	[RelayCommand]
	private void ShowView()
	{
		if (ViewVisible)
		{
			Page = ShellPage.View;
		}
	}

	[RelayCommand]
	private void ShowLobby()
	{
		if (LobbyVisible)
		{
			Page = ShellPage.Lobby;
		}
	}

	public async Task ConnectAtStartupAsync()
	{
		if (ShouldConnectAtStartup)
		{
			await Core.ConnectCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
		}
	}

	[RelayCommand]
	private void ShowSimple()
	{
		Settings.View = PanelView.Easy;
	}

	[RelayCommand]
	private void ShowAdvanced()
	{
		Settings.View = PanelView.Advanced;
	}

	[RelayCommand]
	private async Task SimpleFixIt()
	{
		switch (_simpleFix)
		{
		case StatusFix.FindIt:
			ShowSetup();
			break;
		case StatusFix.Acknowledge:
			await Core.AcknowledgeNoticeCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
			break;
		case StatusFix.Connect:
			await Core.ConnectCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
			break;
		case StatusFix.Enable:
			PressBigButton();
			break;
		case StatusFix.OpenSetup:
			ShowSetup();
			break;
		case StatusFix.OpenAdvanced:
			ShowAdvanced();
			break;
		case StatusFix.None:
			break;
		}
	}

	private void RefreshSimple()
	{
		SimpleModeName = PanelModes.SimpleName(Mode);
		SimpleModeDescription = PanelModes.SimpleDescription(Mode);
		SimpleStatus simpleStatus = SimpleStatus.Describe(Control.GamePresent, Control.EngineTone, Core.HasNoticeToAnswer ? Core.NoticeText : null, Mode, Core.IsConnected, Core.IsRejected, _outputsWanted, Mode == PanelMode.Race && _outputsWanted && Control.IsRecording, Core.HasKey || Core.Pairing.Trim().Length > 0, (StartHint == "-") ? "" : StartHint);
		SimpleLine = simpleStatus.Line;
		SimpleSub = simpleStatus.Sub;
		SimpleFixText = simpleStatus.FixText;
		SimpleHasFix = simpleStatus.Fix != StatusFix.None;
		_simpleFix = simpleStatus.Fix;
		SimpleOk = simpleStatus.Tone == StatusTone.Ok;
		SimpleWarn = simpleStatus.Tone == StatusTone.Warn;
		SimpleBad = simpleStatus.Tone == StatusTone.Bad;
	}

	[RelayCommand]
	private void TestOcr()
	{
		ToggleEngine();
	}

	[RelayCommand]
	private void PressBigButton()
	{
		if (StartIsBusy)
		{
			return;
		}
		if (!PanelModes.FollowsTheCore(Mode))
		{
			ToggleModeOnThePanel();
			RefreshDeck();
			return;
		}
		PanelMode mode;
		bool racing;
		if (_outputsWanted)
		{
			mode = Mode;
			RacePhase? racePhaseNow = Core.RacePhaseNow;
			if (racePhaseNow.HasValue)
			{
				RacePhase valueOrDefault = racePhaseNow.GetValueOrDefault();
				if ((uint)(valueOrDefault - 3) <= 1u)
				{
					racing = true;
					goto IL_005f;
				}
			}
			racing = false;
			goto IL_005f;
		}
		PanelMode mode2 = Mode;
		string text;
		if (_locked)
		{
			text = "the organizer's Core";
		}
		else
		{
			text = ((_fixedCores.Count > 0) ? _fixedCores[0].Describe() : Core.Host);
		}
		ConnectionWords.Words words = ConnectionWords.On(mode2, text, Core.SignedInAs, (object)Core.Brief != null);
		goto IL_00cd;
		IL_00cd:
		ConnectionWords.Words words2 = words;
		SheetTitle = words2.Title;
		SheetPoints = words2.Points;
		SheetConfirm = words2.Confirm;
		Sheet = ((!_outputsWanted) ? PanelSheet.Consent : PanelSheet.Disable);
		return;
		IL_005f:
		words = ConnectionWords.Off(mode, racing);
		goto IL_00cd;
	}

	[RelayCommand]
	private void ConfirmSheet()
	{
		PanelSheet sheet = Sheet;
		Sheet = PanelSheet.None;
		if ((sheet == PanelSheet.Consent && !_outputsWanted) || (sheet == PanelSheet.Disable && _outputsWanted))
		{
			ToggleModeOnThePanel();
		}
		RefreshDeck();
	}

	[RelayCommand]
	private void CloseSheet()
	{
		Sheet = PanelSheet.None;
	}

	private void RefreshDeck()
	{
		DeckMode = PanelModes.Name(Mode).ToUpperInvariant();
		DeckModeDescription = PanelModes.Description(Mode);
		DeckModeBrush = ((Control.ModeTone == ModeTone.Inactive) ? DimBrush : Control.ModeBrush);
		bool flag = _engineStarting && _session.State == SessionState.Off;
		bool flag2 = (StartIsBusy = _outputsWanted && ((_session.State == SessionState.Starting) | flag));
		StartIsStop = !flag2 && _outputsWanted;
		StartIsConnect = !flag2 && !_outputsWanted && PanelModes.FollowsTheCore(Mode);
		string startText;
		if (flag2)
		{
			startText = (flag ? "STARTING" : Control.EngineText);
		}
		else
		{
			startText = PanelModes.StartLabel(Mode, _outputsWanted);
		}
		StartText = startText;
		string startDetail;
		if (flag2)
		{
			startDetail = (flag ? "preparing the engine" : Control.EngineDetail);
		}
		else if (PanelModes.FollowsTheCore(Mode) && _outputsWanted)
		{
			startDetail = "switched off only here, after a warning";
		}
		else
		{
			startDetail = ((PanelModes.FollowsTheCore(Mode) && !Core.IsConnected) ? "connect on SETUP first" : StartHint);
		}
		StartDetail = startDetail;
		LinkChipLabel = (PanelModes.FollowsTheCore(Mode) ? "LINK" : "MODE");
		LinkChipText = Mode switch
		{
			PanelMode.Lobby => _outputsWanted ? "live" : "offline", 
			PanelMode.Remote => _outputsWanted ? "connection on" : "connection off", 
			_ => _outputsWanted ? (PanelModes.Name(Mode).ToUpperInvariant() + " · on") : "not running", 
		};
		IReadOnlyList<KeyHint> readOnlyList = KeysNow();
		if (!readOnlyList.SequenceEqual(KeyStrip))
		{
			KeyStrip = readOnlyList;
			Hud.Keys = readOnlyList;
		}
		EngineFailed = Control.EngineTone == EngineTone.Failed;
		bool[] array = ((!PanelModes.FollowsTheCore(Mode)) ? new bool[4] { true, Control.GamePresent, Control.IsEngineRunning, NavigationOn } : new bool[5] { true, Control.GamePresent, Control.IsEngineRunning, NavigationOn, Core.IsConnected });
		SetupSummary = $"{array.Count((bool d) => d)} of {array.Length} done";
		RefreshSimple();
		Rally.Refresh();
		if (RallyVisible)
		{
			Hud.ShowTarget(Rally.NextPlace, NextPlaceFix(), Rally.TeamName);
		}
		else
		{
			Hud.ShowTarget("", "", "");
		}
	}

	private IReadOnlyList<double>? Look()
	{
		if (_session.TryGetLatest(out PositionSample sample))
		{
			double? pitch = sample.Pitch;
			if (pitch.HasValue)
			{
				double valueOrDefault = pitch.GetValueOrDefault();
				pitch = sample.Roll;
				if (pitch.HasValue)
				{
					double valueOrDefault2 = pitch.GetValueOrDefault();
					pitch = sample.Yaw;
					if (pitch.HasValue)
					{
						double valueOrDefault3 = pitch.GetValueOrDefault();
						Vec3 vec = CameraDirection.Forward(valueOrDefault, valueOrDefault2, valueOrDefault3);
						return new _003C_003Ez__ReadOnlyArray<double>(new double[3] { vec.X, vec.Y, vec.Z });
					}
				}
			}
		}
		return null;
	}

	public void ReportAttack()
	{
		if (!RallyVisible)
		{
			Hud.Acted = "not in a rally";
			return;
		}
		if (!Rally.HasQuickRequest)
		{
			Hud.Acted = "this event has no quick request";
			return;
		}
		Rally.RaiseQuick();
		Hud.Acted = Rally.QuickRequestName + " called - your position went with it";
	}

	public async Task PingRadarAsync()
	{
		if (!RallyVisible)
		{
			Hud.Acted = "not in a rally";
		}
		else
		{
			await Rally.Ping().ConfigureAwait(continueOnCapturedContext: true);
		}
	}

	private string NextPlaceFix()
	{
		string text = Nav.Targets.FirstOrDefault((NavTargetViewModel t) => string.Equals(t.Name, Rally.NextPlace, StringComparison.OrdinalIgnoreCase))?.Fix;
		if (text == null)
		{
			if (!Rally.NextPlace.Contains("hidden", StringComparison.Ordinal))
			{
				return "";
			}
			text = "in the gray area";
		}
		return text;
	}

	private IReadOnlyList<KeyHint> KeysNow()
	{
		List<KeyHint> list = new List<KeyHint>();
		List<KeyHint> list2 = list;
		string key = Key(_settings.StartStopHotkey, _settings.StartStopModifiers);
		list2.Add(new KeyHint(key, Mode switch
		{
			PanelMode.Lobby => "go live", 
			PanelMode.Remote => "connect", 
			_ => PanelModes.Name(Mode).ToLowerInvariant(), 
		}));
		list.Add(new KeyHint(Key(_settings.HudToggleHotkey, _settings.HudToggleModifiers), "Game HUD"));
		List<KeyHint> list3 = list;
		if (NavigationOn || Routes.MarkIntoActive)
		{
			list3.Add(new KeyHint(Key(_settings.MarkHotkey, _settings.MarkModifiers), "mark place"));
		}
		if (PanelModes.FollowsTheCore(Mode))
		{
			list3.Add(new KeyHint(Key(_settings.ReadyHotkey, _settings.ReadyModifiers), RallyVisible ? "team ready" : "I am ready"));
			if (RallyVisible)
			{
				list3.Add(new KeyHint(Key(_settings.RadarHotkey, _settings.RadarModifiers), "radar"));
				if (Rally.HasQuickRequest)
				{
					list3.Add(new KeyHint(Key(_settings.AttackHotkey, _settings.AttackModifiers), "attack!"));
				}
			}
			list3.Add(new KeyHint(Key(_settings.AnswerHotkey, _settings.AnswerModifiers), "answer"));
		}
		List<KeyHint> list4 = new List<KeyHint>();
		list4.AddRange(list3.Where((KeyHint k) => k.Key.Length > 0 && k.Key != "-"));
		return new _003C_003Ez__ReadOnlyList<KeyHint>(list4);
		static string Key(string? key2, string? modifiers)
		{
			return HotkeyService.Format(HotkeyService.Parse(key2, modifiers));
		}
	}

	public void Refresh()
	{
		Core.Refresh();
		_game = _gameWindow.Resolve();
		string zone;
		if (_session.TryGetLatest(out PositionSample sample))
		{
			string text = OcrSession.NameFromContainer(sample);
			if (text != null && text.Length > 0)
			{
				zone = text;
				goto IL_0047;
			}
		}
		zone = "";
		goto IL_0047;
		IL_0047:
		_zone = zone;
		Reconcile();
		bool isRecording = _session.IsRecording;
		if (_wasRecording && !isRecording)
		{
			Core.OfferCatalogue();
			Runs.Refresh();
		}
		_wasRecording = isRecording;
		Control.PollGame();
		EngineReadout engine = PanelModes.DescribeEngine(_session.State, Control.GamePresent, _session.CaptureFailing, _session.CapturePlay != null, _session.StartProgress);
		ModeReadout modeReadout = PanelModes.DescribeMode(Mode, _outputsWanted, _settings.RemoteRecordsLocally);
		string eventMatch = Core.EventMatch;
		if (eventMatch != null && eventMatch.Length > 0 && Mode != _settings.Mode)
		{
			modeReadout = modeReadout with
			{
				Detail = "the event match '" + eventMatch + "' holds this panel - Lobby comes back after it"
			};
		}
		Control.Refresh(engine, modeReadout);
		IsCapturing = _session.Boxes != null;
		Hud.CaptureShown = IsCapturing;
		LookForHudWhileMissing();
		RefreshDeck();
		if (NavigationOn != _navigationWas)
		{
			_navigationWas = NavigationOn;
			OnPropertyChanged("NavigationOn");
			Hud.NavigationOn = _navigationWas;
		}
		Nav.Refresh();
		if (CaptureToolsVisible)
		{
			Boxes.Refresh();
		}
		DateTime utcNow = Core.Time.UtcNow;
		if (Mode == PanelMode.Race && _race.WantsStop(utcNow))
		{
			_outputsWanted = false;
			Reconcile();
		}
		RaceReadout raceReadout = ((Mode == PanelMode.Race) ? _race.Describe(utcNow) : PanelModes.DescribeRace(Mode, Core.IsConnected, Core.Phase, Core.Countdown, Core.CountdownRemaining, Core.IsAwaitingYou, Core.RaceCollectsRuns));
		bool flag = Mode == PanelMode.Lobby && NavigationOn;
		Core.WatchForNavigationAsync(flag);
		if (!flag)
		{
			_lobbyRacers.Clear();
		}
		if (PanelModes.FollowsTheCore(Mode))
		{
			raceReadout = CoreRaceTiming.WithRunningTime(raceReadout, Core.RacePhaseNow, Core.RaceStartUtc, utcNow);
			if (CoreRaceTiming.ShouldArm(Core.RacePhaseNow, Core.RaceStartUtc, _coreStartArmed, _settings.RaceTones, Core.HasConfirmedReady))
			{
				_signal.Arm(Core.RaceStartUtc.Value);
				_coreStartArmed = Core.RaceStartUtc;
			}
			else
			{
				DateTime? coreStartArmed = _coreStartArmed;
				if (coreStartArmed.HasValue && CoreRaceTiming.ShouldSilence(Core.RacePhaseNow))
				{
					_signal.Cancel();
					_coreStartArmed = null;
				}
			}
		}
		Control.ShowRace(raceReadout, Mode == PanelMode.Race || (PanelModes.FollowsTheCore(Mode) && raceReadout.Any));
		if (TripMeterSettings.Current.Shown && _session.TryGetLatest(out PositionSample tripSample)) TripMeter.Tick(Nav.WithLocal(tripSample, out bool tripInferred), tripInferred);
		TickFlight(utcNow);
		// v2.1.4 lap practice: the route on the game, timed lap by lap when it has a start/finish gate.
		PositionSample? lapSample = _session.TryGetLatest(out PositionSample lapRaw) ? Nav.WithLocal(lapRaw, out bool _) : null;
		Laps.Tick(Mode == PanelMode.Race && LapPractice.On(Routes.Active), Routes.Active, lapSample?.Local, lapSample?.ContainerClassification, lapSample?.TimestampUtc ?? utcNow);
		if (Mode == PanelMode.Race)
		{
			PracticeReadout = raceReadout;
			PositionSample? ghostSample = _session.TryGetLatest(out PositionSample gs) ? Nav.WithLocal(gs, out bool _) : null;
			Ghost.Tick(utcNow, _race.StartUtc, _race.FinishUtc, _race.Stopped, ghostSample, Routes.Active, Core.SignedInAs ?? PartyLocal.MyName);
		}
		else
		{
			PracticeReadout = default;
			Ghost.Tick(utcNow, null, null, false, null, null, "");
		}
		_rallyGates.Arm(PanelModes.FollowsTheCore(Mode) ? RallyCourse.For(Core.LinkRace, Core.Brief, Core.HasConfirmedReady, _library.Find(Core.RaceMapId ?? Guid.Empty, Core.RaceGroup)) : null);
		_session.TryGetLatest(out PositionSample sample2);
		MapDefinition mapDefinition = _library.Find(Core.RaceMapId ?? Guid.Empty, Core.RaceGroup);
		double? surfaceRadiusKm = ((_settings.NavSurfaceDistance && (object)mapDefinition != null && _frames.TryGetValue(mapDefinition.Frame.Container, out ContainerFrame value)) ? new double?(value.RadiusKm) : ((double?)null));
		string anchors = MapAnchors.Describe(mapDefinition, Containers, _zone, sample2?.Local, surfaceRadiusKm);
		Hud.Refresh(_zone, engine, modeReadout, raceReadout, anchors);
		if (Core.HasHandoff)
		{
			Hud.NoticeText = Core.HandoffPrompt + "   [" + _answerHint + " twice]";
			Hud.NoticeIsSevere = true;
			return;
		}
		NoticeReadout noticeReadout = Core.NoticeReadout(_answerHint);
		Hud.NoticeText = (noticeReadout.Showing ? noticeReadout.Text : "");
		HudViewModel hud = Hud;
		NoticeKind kind = noticeReadout.Kind;
		bool noticeIsSevere = (uint)(kind - 1) <= 1u;
		hud.NoticeIsSevere = noticeIsSevere;
	}

	private void SetRefusal(string? why)
	{
		_refusal = why;
		if (why != null)
		{
			_refusals++;
		}
	}

	public void ToggleEngine()
	{
		string text = LockedRefusal();
		if (text != null)
		{
			Refuse(text);
			return;
		}
		KeyVerdict verdict = PanelModes.ForOcrKey(Mode, _engineWanted, _outputsWanted);
		Apply(verdict);
	}

	public void ToggleMode()
	{
		ToggleMode(fromTheGame: true);
	}

	public void ToggleModeOnThePanel()
	{
		ToggleMode(fromTheGame: false);
	}

	private void ToggleMode(bool fromTheGame)
	{
		string text = LockedRefusal();
		if (text != null)
		{
			Refuse(text);
			return;
		}
		KeyVerdict verdict = PanelModes.ForModeKey(Mode, _settings.RemoteRecordsLocally, _engineWanted, _outputsWanted, fromTheGame);
		Apply(verdict);
	}

	private string? LockedRefusal()
	{
		return LockedPanel.Refuse(_locked, Core.SignedInAs.Length > 0);
	}

	private void Refuse(string why)
	{
		SetRefusal(why);
		Reconcile();
	}

	private void Apply(KeyVerdict verdict)
	{
		SetRefusal(verdict.Refusal);
		if (verdict.WantEngine != _engineWanted || verdict.WantOutputs != _outputsWanted)
		{
			_session.Messages.Trace($"{Mode}: engine {(verdict.WantEngine ? "on" : "off")}, {(verdict.WantOutputs ? "mode on" : "mode off")}");
		}
		_engineWanted = verdict.WantEngine;
		_outputsWanted = verdict.WantOutputs;
		Reconcile();
	}

	private void Reconcile()
	{
		PanelMode mode = Mode;
		CaptureWish wish = Core.Wish;
		ModeOutputs want = PanelModes.Wanted(mode, _settings.RemoteRecordsLocally, _outputsWanted, wish);
		bool flag = PanelModes.WantsBoxes(CaptureOn, CaptureToolsVisible, _session.CapturePlay != null);
		bool forTheCore = PanelModes.FollowsTheCore(mode) && wish.Record;
		bool flag2 = PanelModes.WantsEngine(mode, _engineWanted, want, Core.EngineWish || Core.RaceWantsEngine);
		// Positions go to the server in Remote and Lobby mode, and in any mode while in a party (to the party only).
		_live.Enabled = want.Wire || SharesWithParty;
		SessionState state = _session.State;
		if (state == SessionState.Failed && !_engineStarting)
		{
			if (_engineWanted || _outputsWanted || Core.EngineWish || Core.RaceWantsEngine)
			{
				_engineWanted = (_outputsWanted = false);
				Core.DropEngineWish();
				SetRefusal(_session.LastError);
			}
			return;
		}
		if (flag2 && state == SessionState.Off && !_engineStarting)
		{
			StartEngine();
			return;
		}
		bool flag3 = !flag2;
		if (flag3)
		{
			bool flag4 = (uint)(state - 1) <= 1u;
			flag3 = flag4;
		}
		if (flag3)
		{
			RecordAlignments();
			EndRace();
			_session.Stop();
			return;
		}
		if (state == SessionState.Off && !_engineStarting)
		{
			_recalibrate = null;
		}
		if (state != SessionState.Running)
		{
			return;
		}
		string recalibrate = _recalibrate;
		if (recalibrate != null && !_session.IsRecording)
		{
			_recalibrate = null;
			_session.Messages.Add(MessageLevel.Info, "re-calibrating: " + recalibrate);
			RecordAlignments();
			_session.Stop();
			if (flag2)
			{
				StartEngine();
			}
			return;
		}
		if (!want.Run)
		{
			if (_session.IsRecording)
			{
				EndRace();
				_session.StopRun();
			}
			_runRefused = false;
		}
		else if (!_session.IsRecording && !_runRefused)
		{
			StartRun(forTheCore);
		}
		if (!flag)
		{
			if (_session.Boxes != null)
			{
				_session.StopBoxes();
			}
			_boxesRefused = false;
		}
		else if (_session.Boxes == null && !_boxesRefused)
		{
			StartBoxes();
		}
	}

	public void RequestRecalibration(string why)
	{
		SessionState state = _session.State;
		bool flag = ((state == SessionState.Off || state == SessionState.Failed) ? true : false);
		if (!flag || _engineStarting)
		{
			_recalibrate = why;
			_session.Messages.Trace("re-calibration asked for: " + why);
			Reconcile();
		}
	}

	private string CaptureBoxApplied()
	{
		RequestRecalibration("the capture box was changed");
		if (_recalibrate == null)
		{
			SessionState state = _session.State;
			bool flag = ((state == SessionState.Off || state == SessionState.Failed) ? true : false);
			if (!flag || _engineStarting)
			{
				return "Saved. The engine is re-calibrating on this box now.";
			}
			return "Saved. The next engine start uses this box.";
		}
		return "Saved. The engine is recording, so it keeps the old box until the mode is stopped - then it re-calibrates on this one by itself.";
	}

	private void LookForHudWhileMissing()
	{
		if (_session.State != SessionState.Running)
		{
			_nextHudLook = default;
			return;
		}
		bool flag = _session.TryGetLatest(out PositionSample sample) && !sample.Flags.HasFlag(SampleFlags.LayoutUnresolved);
		if (flag)
		{
			_hudRecalibrations = 0;
		}
		int num = Volatile.Read(in _hudLook);
		if (num == 2 || (num == 1 && (flag || !Control.HudMissing)))
		{
			Interlocked.Exchange(ref _hudLook, 0);
		}
		else if (num == 1 && _session.SamplesSeen > Interlocked.Read(in _seenAtLook))
		{
			Interlocked.Exchange(ref _hudLook, 0);
			if (_hudRecalibrations < 1)
			{
				_hudRecalibrations++;
				RequestRecalibration("the HUD is in view now");
				return;
			}
		}
		if (!Control.HudMissing || _lookingForHud || num != 0)
		{
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (!(utcNow < _nextHudLook))
		{
			_nextHudLook = utcNow + HudLookEvery;
			_lookingForHud = true;
			Task.Run(() => _environment.LookForHud()).ContinueWith((Task<bool?> t) =>
			{
				Interlocked.Exchange(ref _seenAtLook, _session.SamplesSeen);
				Volatile.Write(ref _hudLook, (t.IsCompletedSuccessfully && t.Result == true) ? 1 : 2);
				_lookingForHud = false;
			}, TaskScheduler.Default);
		}
	}

	private void StartEngine()
	{
		_engineStarting = true;
		SessionRequest request = new SessionRequest
		{
			RunsRoot = Control.RunsRoot,
			RateHz = _settings.TrackingHz,
			MissDecodes = (_settings.KeepMissDecodes ? MissDecodePolicy.Keep : MissDecodePolicy.Drop),
			Containers = Containers,
			Time = Core.Time,
			PlayBoxes = (ForcedCapturePlay ?? (CaptureToolsVisible ? Boxes.CapturePlayRequest : null)),
			CrossCheck = ((_frames.Count > 0) ? new ContainerCrossCheck(_frames) : null)
		};
		Task.Run(() => _session.TryStart(request, out string _)).ContinueWith((Task<bool> _) => _engineStarting = false, TaskScheduler.Default);
	}

	private void BeginRace()
	{
		_race.Begin(Core.Time.UtcNow, TimeSpan.FromSeconds(_settings.RaceCountdownSeconds), RaceFinish());
		if (_settings.RaceTones)
		{
			DateTime? startUtc = _race.StartUtc;
			if (startUtc.HasValue)
			{
				DateTime valueOrDefault = startUtc.GetValueOrDefault();
				_signal.Arm(valueOrDefault);
			}
		}
	}

	private SoloRaceFinish? RaceFinish()
	{
		return SoloRaceFinish.From(_library.Maps, _settings.NavigationMap, _settings.RaceFinish);
	}

	private void EndRace()
	{
		_signal.Cancel();
		if (_race.IsActive)
		{
			_race.Stop(Core.Time.UtcNow);
		}
	}

	private void StartRun(bool forTheCore)
	{
		RunRequest request = new RunRequest
		{
			Zone = (forTheCore ? Core.RaceContainer : null),
			Visibility = (forTheCore ? RunVisibility.Public : RunVisibility.Private),
			RunId = (forTheCore ? Core.MatchRunId : null),
			AllowUnnamedContainer = true
		};
		if (_session.TryStartRun(request, out string error))
		{
			if (Mode == PanelMode.Race)
			{
				BeginRace();
			}
			return;
		}
		_runRefused = true;
		SetRefusal(error);
		if (forTheCore)
		{
			Core.Status = "The race started but recording could not: " + error;
			Core.StatusIsBad = true;
		}
	}

	private void StartBoxes()
	{
		BoxCaptureRequest request = Boxes.CaptureRequest with
		{
			Zone = _zone
		};
		if (!_session.TryStartBoxes(request, out string error))
		{
			_boxesRefused = true;
			SetRefusal(error);
		}
	}

	private string? ClassificationOf(string? name)
	{
		if (name != null && name.Length > 0)
		{
			ContainerIndex containers = Containers;
			if (containers != null && containers.TryFind(name, out ContainerMatch match, out string _))
			{
				return match.Classification;
			}
		}
		return null;
	}

	private bool ApplyMode()
	{
		PanelMode mode = Mode;
		PanelMode modeApplied = _modeApplied;
		_modeApplied = mode;
		Core.LobbyControl.IsOffered = PanelModes.OffersLobbyControl(mode);
		Lobby.LiveAllowed = PanelModes.WatchesLive(mode);
		if (!Lobby.LiveAllowed && Lobby.IsWatchingLive)
		{
			Lobby.StopAsync();
		}
		if (mode == modeApplied)
		{
			return false;
		}
		Reconcile();
		OnPropertyChanged("CoreVisible");
		OnPropertyChanged("ViewVisible");
		OnPropertyChanged("LobbyVisible");
		if (!ViewVisible && Page == ShellPage.View)
		{
			Page = ShellPage.Run;
		}
		if (!LobbyVisible && Page == ShellPage.Lobby)
		{
			Page = ShellPage.Run;
		}
		OnPropertyChanged("MapsVisible");
		if (!MapsVisible && Page == ShellPage.Maps)
		{
			Page = ShellPage.Run;
		}
		OnPropertyChanged("RallyVisible");
		OnPropertyChanged("SimpleShowsCore");
		if (!RallyVisible && Page == ShellPage.Rally)
		{
			Page = ShellPage.Run;
		}
		Sheet = PanelSheet.None;
		RefreshDeck();
		return true;
	}

	private void OnSettingsApplied(PanelSettings settings)
	{
		bool flag = settings.View != _settings.View;
		bool num = settings.HudVisible != _settings.HudVisible || Math.Abs(settings.HudOpacity - _settings.HudOpacity) > 0.001 || settings.HudClickThrough != _settings.HudClickThrough;
		bool flag2 = settings.ObjectContainersCsvPath != _settings.ObjectContainersCsvPath;
		bool remoteRecordsLocally = _settings.RemoteRecordsLocally;
		_settings = settings;
		if (flag)
		{
			OnPropertyChanged("IsSimple");
			OnPropertyChanged("IsAdvanced");
			OnPropertyChanged("SetupTestHint");
		}
		if (flag2)
		{
			LoadCatalog();
		}
		Control.KeepMissDecodes = settings.KeepMissDecodes;
		Control.RunsRoot = PanelSettingsStore.ResolveRunsRoot(settings);
		Boxes.RunsRootMovedTo(Control.RunsRoot);
		ApplyHotkeys();
		if (!ApplyMode() && settings.RemoteRecordsLocally != remoteRecordsLocally)
		{
			Reconcile();
		}
		if (num)
		{
			HudVisible = settings.HudVisible;
			HudChanged?.Invoke();
		}
	}

	private void OnMapsChanged()
	{
		Settings.UseMaps(_library.Maps);
		_lobbySurface.UseMaps(_library.MapsFor(Core.RaceGroup));
		MapsPage.Refresh();
		OnPropertyChanged("NavigationOn");
	}

	private static Dictionary<string, IReadOnlyList<MapSummary>> LobbyMaps(PartitionAssignment assignment)
	{
		return assignment.Lobbies.Concat(assignment.Joined).GroupBy((LobbyDescriptor l) => l.PartitionId, StringComparer.Ordinal).ToDictionary((IGrouping<string, LobbyDescriptor> g) => g.Key, (IGrouping<string, LobbyDescriptor> g) => g.First().Maps, StringComparer.Ordinal);
	}

	private void LoadCatalog()
	{
		// The list that ships with the app always counts; the player's own files (any number) are laid over it.
		ContainerCatalog containerCatalog = ContainerCatalog.LoadAll(ContainerCatalog.DefaultPath, ContainerCatalog.SplitPaths(_settings.ObjectContainersCsvPath), out List<string> notes);
		Lobby.UseBodies(MapBodies.From(containerCatalog.Entries));
		Containers = new ContainerIndex(containerCatalog.Entries);
		_entries = containerCatalog.Entries.Where((ContainerEntry e) => !string.IsNullOrEmpty(e.Classification))
			.GroupBy((ContainerEntry e) => e.Classification, StringComparer.Ordinal).ToDictionary((IGrouping<string, ContainerEntry> g) => g.Key, (IGrouping<string, ContainerEntry> g) => g.First(), StringComparer.Ordinal);
		_frames = _entries.Values.Select(ContainerFrame.From).Where((ContainerFrame f) => f.FacingKnown).ToDictionary((ContainerFrame f) => f.Classification, StringComparer.Ordinal);
		Nav.UseFrames(_frames);
		// Everyday names for containers that aren't "OOC_..." ones (pyro3 → Bloom), everywhere a body is named.
		var entries = _entries;
		Uplink.Navigation.NavMapNotes.CommonName = c => entries.TryGetValue(c, out ContainerEntry? e) || TryAnyCase(entries, c, out e) ? (e!.Name.Length > 0 ? e.Name : null) : null;
		// v2.0.5: 3D files that hold a body's own X/Y/Z are recognized by its radius.
		TerrainLibrary.RadiusOf = c => BodyRadiusKm(c) ?? (TryAnyCase(entries, c, out ContainerEntry? any) && any!.RadiusKm > 0 ? any.RadiusKm : null);
		Settings.CatalogStatus = string.Join("  ·  ", notes) + $"  ·  {Containers.Count} places the game's names are matched to";
	}

	private void ApplyHotkeys()
	{
		_hotkeys.Register("mode", HotkeyService.Parse(_settings.StartStopHotkey, _settings.StartStopModifiers), () =>
		{
			Dispatcher.UIThread.Post(ToggleMode);
		});
		_hotkeys.Register("ocr", HotkeyService.Parse(_settings.OcrHotkey, _settings.OcrModifiers), () =>
		{
			Dispatcher.UIThread.Post(ToggleEngine);
		});
		_hotkeys.Register("hud", HotkeyService.Parse(_settings.HudToggleHotkey, _settings.HudToggleModifiers), () =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				Settings.HudVisible = !Settings.HudVisible;
			});
		});
		_hotkeys.Register("mark", HotkeyService.Parse(_settings.MarkHotkey, _settings.MarkModifiers), () =>
		{
			Dispatcher.UIThread.Post(MarkHere);
		});
		_hotkeys.Register("ready", HotkeyService.Parse(_settings.ReadyHotkey, _settings.ReadyModifiers), () =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				ConfirmReadyAsync();
			});
		});
		_hotkeys.Register("answer", HotkeyService.Parse(_settings.AnswerHotkey, _settings.AnswerModifiers), () =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				AcknowledgeNoticeAsync();
			});
		});
		_hotkeys.Register("attack", HotkeyService.Parse(_settings.AttackHotkey, _settings.AttackModifiers), () =>
		{
			Dispatcher.UIThread.Post(ReportAttack);
		});
		_hotkeys.Register("radar", HotkeyService.Parse(_settings.RadarHotkey, _settings.RadarModifiers), () =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				PingRadarAsync();
			});
		});
		ApplyRouteHotkeys();
		ApplyRallyHotkeys();
		if (!_rallyHooked)
		{
			_rallyHooked = true;
			RallyCards.RallyCardsSettings.Changed += () => Dispatcher.UIThread.Post(() => { if (RallyKeysNow() != _rallyKeysApplied) ApplyRallyHotkeys(); });
		}
		ApplyLapHotkeys();
		if (!_lapHooked)
		{
			_lapHooked = true;
			RaceHudSettings.Changed += () => { if (LapKeysNow() != _lapKeysApplied) Dispatcher.UIThread.Post(ApplyLapHotkeys); };
		}
		ApplyTripHotkeys();
		if (!_tripHooked)
		{
			_tripHooked = true;
			TripMeterSettings.Changed += () => { if (TripKeysNow() != _tripKeysApplied) Dispatcher.UIThread.Post(ApplyTripHotkeys); };
		}
		ApplyTerrainHotkey();
		if (!_terrainHooked)
		{
			_terrainHooked = true;
			GroundMapSettings.Changed += () => { if (GroundMapSettings.Current.MarkKey != _terrainKeyApplied) Dispatcher.UIThread.Post(ApplyTerrainHotkey); };
		}
		ApplyFlightHotkey();
		if (!_flightHooked)
		{
			_flightHooked = true;
			FlightHudSettings.Changed += () => { if (FlightHudSettings.Current.RestartKey != _flightKeyApplied) Dispatcher.UIThread.Post(ApplyFlightHotkey); };
		}
		Hud.Scale = _settings.HudScale;
		Hud.ShowsPosition = _settings.HudShowsPosition;
		Hud.ShowsKeys = _settings.HudShowsKeys;
		Hud.StartStopHint = HotkeyService.Format(HotkeyService.Parse(_settings.StartStopHotkey, _settings.StartStopModifiers));
		Hud.OcrHint = HotkeyService.Format(HotkeyService.Parse(_settings.OcrHotkey, _settings.OcrModifiers));
		Hud.HudToggleHint = HotkeyService.Format(HotkeyService.Parse(_settings.HudToggleHotkey, _settings.HudToggleModifiers));
		Hud.MarkHint = HotkeyService.Format(HotkeyService.Parse(_settings.MarkHotkey, _settings.MarkModifiers));
		Hud.ReadyHint = HotkeyService.Format(HotkeyService.Parse(_settings.ReadyHotkey, _settings.ReadyModifiers));
		_answerHint = HotkeyService.Format(HotkeyService.Parse(_settings.AnswerHotkey, _settings.AnswerModifiers));
		// Tell the views too: the poll only reports a change from _navigationWas, so setting it here without
		// a notification left the NAVIGATION card hidden (and SETUP's Map step unticked) after choosing a map.
		_navigationWas = NavigationOn;
		Hud.NavigationOn = _navigationWas;
		OnPropertyChanged("NavigationOn");
	}

	public void RememberHudPosition(double x, double y)
	{
		_settings = _settings with
		{
			HudX = x,
			HudY = y
		};
		Settings.RememberHudPosition(x, y);
	}

	public WindowPlacement? PlacementOf(RememberedWindow which)
	{
		return _settings.Of(which);
	}

	public void RememberWindow(RememberedWindow which, WindowPlacement placement)
	{
		_settings = _settings.With(which, placement);
		Settings.RememberWindow(which, placement);
	}

	public void SaveCoreSettings()
	{
		Settings.ApplyCoreLink(Core.StoredPairing, Core.Fingerprint, Core.Host, Core.Port, Core.OfferRuns, (Core.HomeHost, Core.HomePort, Core.HomeFingerprint));
	}

	private void SaveBoxSettings(PanelSettings settings)
	{
		_settings = settings.Clamp();
		Settings.Replace(_settings);
	}

	private void SaveViewSettings(ViewSettings view)
	{
		_settings = _settings.WithView(view).Clamp();
		Settings.Replace(_settings);
	}

	public void Dispose()
	{
		_groundTick?.Stop();
		Ground.SaveAll();
		Ground.CloseLive();
		Telemetry.Dispose();
		_hotkeys.Dispose();
		_signal.Dispose();
		Control.Dispose();
		_lobbySurface.DisposeAsync().AsTask().Wait(TimeSpan.FromSeconds(2L));
		Core.DisposeAsync().AsTask().Wait(TimeSpan.FromSeconds(2L));
		_session.Dispose();
		if (_appLog != null)
		{
			_session.Messages.Trace("panel closed");
			_appLogAttachment?.Dispose();
			_appLog.Dispose();
		}
	}

	public void AttachApplicationLog(SessionLogFile log)
	{
		_appLog = log;
		string[] array = new string[5]
		{
			"Uplink " + BuildInfo.Describe + ", started " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + (_locked ? ", locked build" : "") + (CaptureToolsVisible ? ", capture tools on" : ""),
			"cores: " + ((_fixedCores.Count > 0) ? ("fixed, " + CoreList.Describe(_fixedCores) + " from " + DefaultCore.Source) : ("from settings, " + _settings.CoreHost + ":" + _settings.CorePort.ToString(CultureInfo.InvariantCulture))) + ((_fixedCores.Count == 0 && DefaultCore.IsConfigured) ? (" (default " + CoreList.Describe(DefaultCore.List) + ")") : ""),
			"settings: " + _store.FilePath,
			"runs: " + PanelSettingsStore.ResolveRunsRoot(_settings),
			$"mode: {Mode}, view: {_settings.View}, capture: {_settings.CaptureMethod}, rate {_settings.TrackingHz} Hz"
		};
		foreach (string text in array)
		{
			log.Write(new SessionMessage(DateTime.Now, MessageLevel.Info, text));
		}
		string lastLoadError = _store.LastLoadError;
		if (lastLoadError != null)
		{
			log.Write(new SessionMessage(DateTime.Now, MessageLevel.Warning, "settings: " + lastLoadError));
		}
		_appLogAttachment = _session.Messages.Attach(log);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCaptureOnChanged(bool value)
	{
		_session.Messages.Trace(value ? "capture switched on" : "capture switched off");
		Reconcile();
	}
}
