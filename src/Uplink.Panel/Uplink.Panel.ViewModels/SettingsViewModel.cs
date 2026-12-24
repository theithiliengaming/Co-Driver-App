using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Capture;
using Uplink.Contracts;
using Uplink.Ocr;

namespace Uplink.Panel.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
	private readonly PanelSettingsStore _store;

	private readonly Action<PanelSettings> _applied;

	private PanelSettings _settings;

	private bool _loading;

	[ObservableProperty]
	private string? _storageStatus;

	[ObservableProperty]
	private string? _status;

	[ObservableProperty]
	private string _catalogStatus = "";

	[ObservableProperty]
	private int _trackingHz;

	[ObservableProperty]
	private string _runsRoot = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsAdvanced", new string[] { "ModeWarning" })]
	private PanelView _view;

	[CompilerGenerated]
	private readonly PanelView[] AvailableViews__BackingField = new PanelView[2]
	{
		PanelView.Easy,
		PanelView.Advanced
	};

	[ObservableProperty]
	[NotifyPropertyChangedFor("CaptureMethodDescription")]
	private CaptureMethod _captureMethod;

	[ObservableProperty]
	private bool _navOverlayVisible = true;

	[ObservableProperty]
	private double _navOverlayOpacity = 0.85;

	[ObservableProperty]
	private bool _navOverlayKeepsUp;

	[ObservableProperty]
	private bool _navSurfaceDistance;

	[ObservableProperty]
	[NotifyPropertyChangedFor("SelectedNavigationMap", new string[] { "RaceFinishes", "SelectedRaceFinish" })]
	private string _navigationMap = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("SelectedNavigationMap")]
	private IReadOnlyList<NavigationMapChoice> _navigationMaps = Array.Empty<NavigationMapChoice>();

	private IReadOnlyList<MapDefinition> _maps = Array.Empty<MapDefinition>();

	[ObservableProperty]
	private int _raceCountdownSeconds = 10;

	[ObservableProperty]
	private bool _raceTones = true;

	[ObservableProperty]
	[NotifyPropertyChangedFor("SelectedRaceFinish")]
	private string _raceFinish = "";

	[ObservableProperty]
	private string _objectContainersCsvPath = "";

	[ObservableProperty]
	private bool _hudVisible;

	[ObservableProperty]
	private double _hudOpacity;

	[ObservableProperty]
	private bool _hudClickThrough;

	[ObservableProperty]
	[NotifyPropertyChangedFor("StartStopHotkeyDisplay")]
	private string _startStopHotkey = "F9";

	[ObservableProperty]
	[NotifyPropertyChangedFor("StartStopHotkeyDisplay")]
	private string _startStopModifiers = "Control";

	[ObservableProperty]
	[NotifyPropertyChangedFor("HudToggleHotkeyDisplay")]
	private string _hudToggleHotkey = "F10";

	[ObservableProperty]
	[NotifyPropertyChangedFor("HudToggleHotkeyDisplay")]
	private string _hudToggleModifiers = "Control";

	[ObservableProperty]
	[NotifyPropertyChangedFor("MarkHotkeyDisplay")]
	private string _markHotkey = "F8";

	[ObservableProperty]
	[NotifyPropertyChangedFor("MarkHotkeyDisplay")]
	private string _markModifiers = "Control";

	[ObservableProperty]
	[NotifyPropertyChangedFor("ReadyHotkeyDisplay")]
	private string _readyHotkey = "F6";

	[ObservableProperty]
	[NotifyPropertyChangedFor("ReadyHotkeyDisplay")]
	private string _readyModifiers = "Control";

	[ObservableProperty]
	[NotifyPropertyChangedFor("AnswerHotkeyDisplay")]
	private string _answerHotkey = "F7";

	[ObservableProperty]
	[NotifyPropertyChangedFor("AnswerHotkeyDisplay")]
	private string _answerModifiers = "Control";

	[ObservableProperty]
	[NotifyPropertyChangedFor("OcrHotkeyDisplay")]
	private string _ocrHotkey = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("OcrHotkeyDisplay")]
	private string _ocrModifiers = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("ModeDescription", new string[] { "PublishesToACore", "SelectedMode", "IsRaceMode" })]
	private PanelMode _mode = PanelMode.Race;

	[ObservableProperty]
	private bool _remoteRecordsLocally = true;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ModeWarning")]
	private bool _modePickerOpen;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ModeWarning")]
	private ModeChoice? _pendingMode;

	[ObservableProperty]
	private string? _modeRefusal;

	[ObservableProperty]
	private string _attackHotkey = "F4";

	[ObservableProperty]
	private string _attackModifiers = "Control";

	[ObservableProperty]
	private string _radarHotkey = "F5";

	[ObservableProperty]
	private string _radarModifiers = "Control";

	[ObservableProperty]
	private double _hudScale = 1.0;

	[ObservableProperty]
	private bool _hudShowsPosition = true;

	[ObservableProperty]
	private bool _hudShowsKeys = true;

	[ObservableProperty]
	private bool _keepMissDecodes;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openModePickerCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? closeModePickerCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? useModeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openRunsFolderCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? resetHotkeysCommand;

	public string SettingsFilePath { get; }

	public int[] AvailableRates { get; } = new int[3] { 20, 24, 30 };

	public string EffectiveRunsRoot => PanelSettingsStore.ResolveRunsRoot(_settings);

	public string EffectiveContainerList => PanelSettingsStore.ResolveContainerList(_settings);

	public bool IsAdvanced => View == PanelView.Advanced;

	public CaptureMethod[] AvailableCaptureMethods { get; } = new CaptureMethod[2]
	{
		CaptureMethod.Wgc,
		CaptureMethod.Gdi
	};

	public string CaptureMethodDescription
	{
		get
		{
			if (CaptureMethod != CaptureMethod.Wgc)
			{
				return "GDI: copies the screen where the HUD is, so the game has to be uncovered there - a start brings it to the front, and a frame with a window over the HUD is refused. 12-13 ms a frame.";
			}
			return "Windows.Graphics.Capture: reads the frames the game drew, whatever is in front of it. About 1 ms a frame.";
		}
	}

	public bool IsRaceMode => Mode == PanelMode.Race;

	public int[] AvailableCountdowns { get; } = new int[5] { 3, 5, 10, 15, 30 };

	public IReadOnlyList<RaceFinishChoice> RaceFinishes
	{
		get
		{
			List<RaceFinishChoice> list = new List<RaceFinishChoice>();
			list.Add(RaceFinishChoice.None);
			list.AddRange(from p in SoloRaceFinish.Gates(_maps.FirstOrDefault((MapDefinition m) => m.Id.ToString() == NavigationMap))
				select new RaceFinishChoice(p.Id, p.Name));
			return new _003C_003Ez__ReadOnlyList<RaceFinishChoice>(list);
		}
	}

	public RaceFinishChoice? SelectedRaceFinish
	{
		get
		{
			return RaceFinishes.FirstOrDefault((RaceFinishChoice f) => f.Id == RaceFinish) ?? RaceFinishChoice.None;
		}
		set
		{
			if ((object)value != null)
			{
				RaceFinish = value.Id;
			}
		}
	}

	public NavigationMapChoice? SelectedNavigationMap
	{
		get
		{
			return NavigationMaps.FirstOrDefault((NavigationMapChoice m) => m.Id.ToString() == NavigationMap);
		}
		set
		{
			if ((object)value != null)
			{
				NavigationMap = value.Id.ToString();
			}
		}
	}

	public Func<string>? CaptureBoxApplied { get; set; }

	public string OcrHotkeyDisplay
	{
		get
		{
			if (OcrHotkey.Length != 0)
			{
				return HotkeyService.Format(HotkeyService.Parse(OcrHotkey, OcrModifiers));
			}
			return "not bound";
		}
	}

	public bool PublishesToACore => PanelModes.FollowsTheCore(Mode);

	public string ModeDescription => PanelModes.Description(Mode);

	public IReadOnlyList<ModeChoice> Modes { get; private set; } = (from m in PanelModes.OfferedWith(locked: false)
		select new ModeChoice(m, PanelModes.Name(m), PanelModes.Description(m))).ToArray();

	public ModeChoice? SelectedMode
	{
		get
		{
			return Modes.FirstOrDefault((ModeChoice c) => c.Mode == Mode);
		}
		set
		{
			if ((object)value != null && Modes.Any((ModeChoice c) => c.Mode == value.Mode))
			{
				Mode = value.Mode;
			}
		}
	}

	public Func<string?> ModeLock { get; set; } = () => (string?)null;

	public string? ModeWarning
	{
		get
		{
			if (ModePickerOpen && !IsAdvanced)
			{
				ModeChoice? pendingMode = PendingMode;
				if ((object)pendingMode != null && pendingMode.Mode == PanelMode.Lobby)
				{
					return "Lobby works only in Advanced: making a lobby, inviting and running its race are there. Using it opens Advanced.";
				}
			}
			return null;
		}
	}

	public string StartStopHotkeyDisplay => HotkeyService.Format(HotkeyService.Parse(StartStopHotkey, StartStopModifiers));

	public string HudToggleHotkeyDisplay => HotkeyService.Format(HotkeyService.Parse(HudToggleHotkey, HudToggleModifiers));

	public string MarkHotkeyDisplay => HotkeyService.Format(HotkeyService.Parse(MarkHotkey, MarkModifiers));

	public string ReadyHotkeyDisplay => HotkeyService.Format(HotkeyService.Parse(ReadyHotkey, ReadyModifiers));

	public string AnswerHotkeyDisplay => HotkeyService.Format(HotkeyService.Parse(AnswerHotkey, AnswerModifiers));

	public string[] AvailableModifiers { get; } = new string[6] { "None", "Control", "Alt", "Shift", "Control+Shift", "Control+Alt" };

	public string[] AvailableKeys { get; } = new string[15]
	{
		"F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10",
		"F11", "F12", "Insert", "Home", "End"
	};

	public string[] AvailableOcrKeys { get; } = new string[16]
	{
		"", "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9",
		"F10", "F11", "F12", "Insert", "Home", "End"
	};

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? StorageStatus
	{
		get
		{
			return _storageStatus;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_storageStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StorageStatus);
				_storageStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StorageStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Status
	{
		get
		{
			return _status;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_status, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Status);
				_status = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Status);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CatalogStatus
	{
		get
		{
			return _catalogStatus;
		}
		[MemberNotNull("_catalogStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_catalogStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CatalogStatus);
				_catalogStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CatalogStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int TrackingHz
	{
		get
		{
			return _trackingHz;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_trackingHz, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrackingHz);
				_trackingHz = value;
				OnTrackingHzChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrackingHz);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RunsRoot
	{
		get
		{
			return _runsRoot;
		}
		[MemberNotNull("_runsRoot")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_runsRoot, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunsRoot);
				_runsRoot = value;
				OnRunsRootChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunsRoot);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PanelView View
	{
		get
		{
			return _view;
		}
		set
		{
			if (!EqualityComparer<PanelView>.Default.Equals(_view, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.View);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAdvanced);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeWarning);
				_view = value;
				OnViewChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.View);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAdvanced);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeWarning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public CaptureMethod CaptureMethod
	{
		get
		{
			return _captureMethod;
		}
		set
		{
			if (!EqualityComparer<CaptureMethod>.Default.Equals(_captureMethod, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CaptureMethod);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CaptureMethodDescription);
				_captureMethod = value;
				OnCaptureMethodChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CaptureMethod);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CaptureMethodDescription);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NavOverlayVisible
	{
		get
		{
			return _navOverlayVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_navOverlayVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavOverlayVisible);
				_navOverlayVisible = value;
				OnNavOverlayVisibleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavOverlayVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double NavOverlayOpacity
	{
		get
		{
			return _navOverlayOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_navOverlayOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavOverlayOpacity);
				_navOverlayOpacity = value;
				OnNavOverlayOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavOverlayOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NavOverlayKeepsUp
	{
		get
		{
			return _navOverlayKeepsUp;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_navOverlayKeepsUp, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavOverlayKeepsUp);
				_navOverlayKeepsUp = value;
				OnNavOverlayKeepsUpChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavOverlayKeepsUp);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NavSurfaceDistance
	{
		get
		{
			return _navSurfaceDistance;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_navSurfaceDistance, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavSurfaceDistance);
				_navSurfaceDistance = value;
				OnNavSurfaceDistanceChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavSurfaceDistance);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NavigationMap
	{
		get
		{
			return _navigationMap;
		}
		[MemberNotNull("_navigationMap")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_navigationMap, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavigationMap);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedNavigationMap);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceFinishes);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedRaceFinish);
				_navigationMap = value;
				OnNavigationMapChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavigationMap);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedNavigationMap);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceFinishes);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedRaceFinish);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<NavigationMapChoice> NavigationMaps
	{
		get
		{
			return _navigationMaps;
		}
		[MemberNotNull("_navigationMaps")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<NavigationMapChoice>>.Default.Equals(_navigationMaps, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavigationMaps);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedNavigationMap);
				_navigationMaps = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavigationMaps);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedNavigationMap);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int RaceCountdownSeconds
	{
		get
		{
			return _raceCountdownSeconds;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_raceCountdownSeconds, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceCountdownSeconds);
				_raceCountdownSeconds = value;
				OnRaceCountdownSecondsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceCountdownSeconds);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RaceTones
	{
		get
		{
			return _raceTones;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_raceTones, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceTones);
				_raceTones = value;
				OnRaceTonesChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceTones);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RaceFinish
	{
		get
		{
			return _raceFinish;
		}
		[MemberNotNull("_raceFinish")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_raceFinish, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceFinish);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedRaceFinish);
				_raceFinish = value;
				OnRaceFinishChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceFinish);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedRaceFinish);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ObjectContainersCsvPath
	{
		get
		{
			return _objectContainersCsvPath;
		}
		[MemberNotNull("_objectContainersCsvPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_objectContainersCsvPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ObjectContainersCsvPath);
				_objectContainersCsvPath = value;
				OnObjectContainersCsvPathChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ObjectContainersCsvPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HudVisible
	{
		get
		{
			return _hudVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hudVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudVisible);
				_hudVisible = value;
				OnHudVisibleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double HudOpacity
	{
		get
		{
			return _hudOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_hudOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudOpacity);
				_hudOpacity = value;
				OnHudOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HudClickThrough
	{
		get
		{
			return _hudClickThrough;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hudClickThrough, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudClickThrough);
				_hudClickThrough = value;
				OnHudClickThroughChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudClickThrough);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StartStopHotkey
	{
		get
		{
			return _startStopHotkey;
		}
		[MemberNotNull("_startStopHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_startStopHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartStopHotkey);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartStopHotkeyDisplay);
				_startStopHotkey = value;
				OnStartStopHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartStopHotkey);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartStopHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StartStopModifiers
	{
		get
		{
			return _startStopModifiers;
		}
		[MemberNotNull("_startStopModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_startStopModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartStopModifiers);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartStopHotkeyDisplay);
				_startStopModifiers = value;
				OnStartStopModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartStopModifiers);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartStopHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HudToggleHotkey
	{
		get
		{
			return _hudToggleHotkey;
		}
		[MemberNotNull("_hudToggleHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_hudToggleHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudToggleHotkey);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudToggleHotkeyDisplay);
				_hudToggleHotkey = value;
				OnHudToggleHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudToggleHotkey);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudToggleHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HudToggleModifiers
	{
		get
		{
			return _hudToggleModifiers;
		}
		[MemberNotNull("_hudToggleModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_hudToggleModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudToggleModifiers);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudToggleHotkeyDisplay);
				_hudToggleModifiers = value;
				OnHudToggleModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudToggleModifiers);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudToggleHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MarkHotkey
	{
		get
		{
			return _markHotkey;
		}
		[MemberNotNull("_markHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_markHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MarkHotkey);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MarkHotkeyDisplay);
				_markHotkey = value;
				OnMarkHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MarkHotkey);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MarkHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MarkModifiers
	{
		get
		{
			return _markModifiers;
		}
		[MemberNotNull("_markModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_markModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MarkModifiers);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MarkHotkeyDisplay);
				_markModifiers = value;
				OnMarkModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MarkModifiers);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MarkHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ReadyHotkey
	{
		get
		{
			return _readyHotkey;
		}
		[MemberNotNull("_readyHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_readyHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReadyHotkey);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReadyHotkeyDisplay);
				_readyHotkey = value;
				OnReadyHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReadyHotkey);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReadyHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ReadyModifiers
	{
		get
		{
			return _readyModifiers;
		}
		[MemberNotNull("_readyModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_readyModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReadyModifiers);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReadyHotkeyDisplay);
				_readyModifiers = value;
				OnReadyModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReadyModifiers);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReadyHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AnswerHotkey
	{
		get
		{
			return _answerHotkey;
		}
		[MemberNotNull("_answerHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_answerHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnswerHotkey);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnswerHotkeyDisplay);
				_answerHotkey = value;
				OnAnswerHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnswerHotkey);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnswerHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AnswerModifiers
	{
		get
		{
			return _answerModifiers;
		}
		[MemberNotNull("_answerModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_answerModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnswerModifiers);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnswerHotkeyDisplay);
				_answerModifiers = value;
				OnAnswerModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnswerModifiers);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnswerHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OcrHotkey
	{
		get
		{
			return _ocrHotkey;
		}
		[MemberNotNull("_ocrHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_ocrHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OcrHotkey);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OcrHotkeyDisplay);
				_ocrHotkey = value;
				OnOcrHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OcrHotkey);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OcrHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OcrModifiers
	{
		get
		{
			return _ocrModifiers;
		}
		[MemberNotNull("_ocrModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_ocrModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OcrModifiers);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OcrHotkeyDisplay);
				_ocrModifiers = value;
				OnOcrModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OcrModifiers);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OcrHotkeyDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PanelMode Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			if (!EqualityComparer<PanelMode>.Default.Equals(_mode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Mode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeDescription);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PublishesToACore);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedMode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRaceMode);
				_mode = value;
				OnModeChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Mode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeDescription);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PublishesToACore);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedMode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRaceMode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RemoteRecordsLocally
	{
		get
		{
			return _remoteRecordsLocally;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_remoteRecordsLocally, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RemoteRecordsLocally);
				_remoteRecordsLocally = value;
				OnRemoteRecordsLocallyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RemoteRecordsLocally);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ModePickerOpen
	{
		get
		{
			return _modePickerOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_modePickerOpen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModePickerOpen);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeWarning);
				_modePickerOpen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModePickerOpen);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeWarning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ModeChoice? PendingMode
	{
		get
		{
			return _pendingMode;
		}
		set
		{
			if (!EqualityComparer<ModeChoice>.Default.Equals(_pendingMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PendingMode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeWarning);
				_pendingMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PendingMode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeWarning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ModeRefusal
	{
		get
		{
			return _modeRefusal;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_modeRefusal, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeRefusal);
				_modeRefusal = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeRefusal);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AttackHotkey
	{
		get
		{
			return _attackHotkey;
		}
		[MemberNotNull("_attackHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_attackHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AttackHotkey);
				_attackHotkey = value;
				OnAttackHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AttackHotkey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AttackModifiers
	{
		get
		{
			return _attackModifiers;
		}
		[MemberNotNull("_attackModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_attackModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AttackModifiers);
				_attackModifiers = value;
				OnAttackModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AttackModifiers);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RadarHotkey
	{
		get
		{
			return _radarHotkey;
		}
		[MemberNotNull("_radarHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_radarHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RadarHotkey);
				_radarHotkey = value;
				OnRadarHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RadarHotkey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RadarModifiers
	{
		get
		{
			return _radarModifiers;
		}
		[MemberNotNull("_radarModifiers")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_radarModifiers, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RadarModifiers);
				_radarModifiers = value;
				OnRadarModifiersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RadarModifiers);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double HudScale
	{
		get
		{
			return _hudScale;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_hudScale, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudScale);
				_hudScale = value;
				OnHudScaleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudScale);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HudShowsPosition
	{
		get
		{
			return _hudShowsPosition;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hudShowsPosition, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudShowsPosition);
				_hudShowsPosition = value;
				OnHudShowsPositionChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudShowsPosition);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HudShowsKeys
	{
		get
		{
			return _hudShowsKeys;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hudShowsKeys, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudShowsKeys);
				_hudShowsKeys = value;
				OnHudShowsKeysChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudShowsKeys);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool KeepMissDecodes
	{
		get
		{
			return _keepMissDecodes;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_keepMissDecodes, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.KeepMissDecodes);
				_keepMissDecodes = value;
				OnKeepMissDecodesChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.KeepMissDecodes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenModePickerCommand => openModePickerCommand ?? (openModePickerCommand = new RelayCommand(OpenModePicker));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CloseModePickerCommand => closeModePickerCommand ?? (closeModePickerCommand = new RelayCommand(CloseModePicker));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand UseModeCommand => useModeCommand ?? (useModeCommand = new RelayCommand(UseMode));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenRunsFolderCommand => openRunsFolderCommand ?? (openRunsFolderCommand = new RelayCommand(OpenRunsFolder));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ResetHotkeysCommand => resetHotkeysCommand ?? (resetHotkeysCommand = new RelayCommand(ResetHotkeys));

	public SettingsViewModel(PanelSettingsStore store, PanelSettings settings, Action<PanelSettings> applied)
	{
		_store = store;
		_applied = applied;
		_settings = settings;
		_loading = true;
		_view = settings.View;
		_captureMethod = settings.CaptureMethod;
		_navOverlayVisible = settings.NavOverlayVisible;
		_navOverlayOpacity = settings.NavOverlayOpacity;
		_navOverlayKeepsUp = settings.NavOverlayKeepsUp;
		_navSurfaceDistance = settings.NavSurfaceDistance;
		_navigationMap = settings.NavigationMap;
		_raceCountdownSeconds = settings.RaceCountdownSeconds;
		_raceFinish = settings.RaceFinish;
		_raceTones = settings.RaceTones;
		_mode = settings.Mode;
		_remoteRecordsLocally = settings.RemoteRecordsLocally;
		_trackingHz = settings.TrackingHz;
		_runsRoot = settings.RunsRoot;
		_objectContainersCsvPath = settings.ObjectContainersCsvPath;
		_hudVisible = settings.HudVisible;
		_hudOpacity = settings.HudOpacity;
		_hudClickThrough = settings.HudClickThrough;
		_keepMissDecodes = settings.KeepMissDecodes;
		_startStopHotkey = settings.StartStopHotkey;
		_startStopModifiers = settings.StartStopModifiers;
		_ocrHotkey = settings.OcrHotkey;
		_ocrModifiers = settings.OcrModifiers;
		_hudToggleHotkey = settings.HudToggleHotkey;
		_hudToggleModifiers = settings.HudToggleModifiers;
		_markHotkey = settings.MarkHotkey;
		_markModifiers = settings.MarkModifiers;
		_readyHotkey = settings.ReadyHotkey;
		_readyModifiers = settings.ReadyModifiers;
		_answerHotkey = settings.AnswerHotkey;
		_answerModifiers = settings.AnswerModifiers;
		_attackHotkey = settings.AttackHotkey;
		_attackModifiers = settings.AttackModifiers;
		_radarHotkey = settings.RadarHotkey;
		_radarModifiers = settings.RadarModifiers;
		_hudScale = settings.HudScale;
		_hudShowsPosition = settings.HudShowsPosition;
		_hudShowsKeys = settings.HudShowsKeys;
		_loading = false;
		SettingsFilePath = store.FilePath;
		if (store.LastLoadError != null)
		{
			Status = store.LastLoadError;
		}
		else if (store.LastLoadNote != null)
		{
			Status = store.LastLoadNote;
		}
	}

	/// <summary>The "No Track" choice (an empty id, which no track has).</summary>
	public static readonly NavigationMapChoice NoTrack = new NavigationMapChoice(Guid.Empty, "No Track", "");

	public void UseMaps(IReadOnlyList<MapDefinition> maps)
	{
		_maps = maps;
		List<NavigationMapChoice> list = new List<NavigationMapChoice>();
		// v1.5.4: "No Track" - practice and navigate anywhere (e.g. a flight course on Bloom), with no track's places.
		list.Add(NoTrack);
		list.AddRange(maps.Select((MapDefinition m) => new NavigationMapChoice(m.Id, m.Name, m.Location)));
		NavigationMaps = new _003C_003Ez__ReadOnlyList<NavigationMapChoice>(list);
		OnPropertyChanged("RaceFinishes");
		OnPropertyChanged("SelectedRaceFinish");
	}

	public CaptureAreaViewModel CreateCaptureAreaViewModel()
	{
		return new CaptureAreaViewModel(() => _store.Load().ToLayout(), (HudLayout layout, string? windowSize) =>
		{
			PanelSettings panelSettings = _store.Load().WithLayout(layout);
			if (windowSize != null)
			{
				panelSettings = panelSettings with
				{
					CaptureHudFoundOn = windowSize
				};
			}
			_store.TrySave(panelSettings, out string _);
			_settings = panelSettings;
			_applied(_settings);
			return CaptureBoxApplied?.Invoke() ?? "Saved. The next engine start will use this box.";
		}, new CaptureProbe
		{
			Method = () => _store.Load().CaptureMethod
		});
	}

	public void RememberHudFound(HudFound found)
	{
		_settings = _store.Load().WithHudFound(found);
		_store.TrySave(_settings, out string _);
		_applied(_settings);
	}

	public void OfferModes(bool locked)
	{
		Modes = (from m in PanelModes.OfferedWith(locked)
			select new ModeChoice(m, PanelModes.Name(m), PanelModes.Description(m))).ToArray();
		OnPropertyChanged("Modes");
	}

	[RelayCommand]
	private void OpenModePicker()
	{
		PendingMode = SelectedMode;
		ModeRefusal = ModeLock();
		ModePickerOpen = true;
	}

	[RelayCommand]
	private void CloseModePicker()
	{
		ModePickerOpen = false;
		ModeRefusal = null;
	}

	[RelayCommand]
	private void UseMode()
	{
		string text = ModeLock();
		if (text != null)
		{
			ModeRefusal = text;
			return;
		}
		bool flag = ModeWarning != null;
		SelectedMode = PendingMode;
		CloseModePicker();
		if (flag)
		{
			View = PanelView.Advanced;
		}
	}

	[RelayCommand]
	private void OpenRunsFolder()
	{
		RevealResult revealResult = FolderLauncher.Reveal(EffectiveRunsRoot, create: true, "runs folder");
		StorageStatus = revealResult.Message;
	}

	[RelayCommand]
	private void ResetHotkeys()
	{
		StartStopHotkey = "F9";
		StartStopModifiers = "Control";
		HudToggleHotkey = "F10";
		HudToggleModifiers = "Control";
		MarkHotkey = "F8";
		MarkModifiers = "Control";
		ReadyHotkey = "F6";
		ReadyModifiers = "Control";
		AnswerHotkey = "F7";
		AnswerModifiers = "Control";
		AttackHotkey = "F4";
		AttackModifiers = "Control";
		RadarHotkey = "F5";
		RadarModifiers = "Control";
	}

	public void RememberHudPosition(double x, double y)
	{
		_settings = _settings with
		{
			HudX = x,
			HudY = y
		};
		_store.TrySave(_settings, out string _);
	}

	public void RememberWindow(RememberedWindow which, WindowPlacement placement)
	{
		_settings = _settings.With(which, placement);
		_store.TrySave(_settings, out string _);
	}

	public void Replace(PanelSettings settings)
	{
		_settings = settings;
		_store.TrySave(_settings, out string _);
	}

	public void ApplyCoreLink(string pairing, string fingerprint, string host, string port, bool offerRuns, (string Host, string Port, string Fingerprint)? home = null)
	{
		_settings = (_settings with
		{
			CorePairing = pairing.Trim(),
			CoreFingerprint = fingerprint.Trim(),
			CoreHost = host.Trim(),
			CorePort = (int.TryParse(port, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 1883),
			OfferRuns = offerRuns,
			HomeHost = (home?.Host.Trim() ?? _settings.HomeHost),
			HomePort = ((home.HasValue && int.TryParse(home.GetValueOrDefault().Port, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2)) ? result2 : _settings.HomePort),
			HomeFingerprint = (home?.Fingerprint.Trim() ?? _settings.HomeFingerprint)
		}).Clamp();
		_store.TrySave(_settings, out string _);
	}

	private void Persist()
	{
		if (_loading)
		{
			return;
		}
		_settings = _settings with
		{
			TrackingHz = TrackingHz,
			RunsRoot = RunsRoot,
			ObjectContainersCsvPath = ObjectContainersCsvPath,
			HudVisible = HudVisible,
			HudOpacity = HudOpacity,
			HudClickThrough = HudClickThrough,
			View = View,
			CaptureMethod = CaptureMethod,
			NavOverlayVisible = NavOverlayVisible,
			NavOverlayOpacity = NavOverlayOpacity,
			NavOverlayKeepsUp = NavOverlayKeepsUp,
			NavSurfaceDistance = NavSurfaceDistance,
			NavigationMap = NavigationMap,
			RaceCountdownSeconds = RaceCountdownSeconds,
			RaceFinish = RaceFinish,
			RaceTones = RaceTones,
			Mode = Mode,
			RemoteRecordsLocally = RemoteRecordsLocally,
			StartStopHotkey = StartStopHotkey,
			StartStopModifiers = StartStopModifiers,
			OcrHotkey = OcrHotkey,
			OcrModifiers = OcrModifiers,
			HudToggleHotkey = HudToggleHotkey,
			HudToggleModifiers = HudToggleModifiers,
			MarkHotkey = MarkHotkey,
			MarkModifiers = MarkModifiers,
			ReadyHotkey = ReadyHotkey,
			ReadyModifiers = ReadyModifiers,
			AnswerHotkey = AnswerHotkey,
			AnswerModifiers = AnswerModifiers,
			AttackHotkey = AttackHotkey,
			AttackModifiers = AttackModifiers,
			RadarHotkey = RadarHotkey,
			RadarModifiers = RadarModifiers,
			HudScale = HudScale,
			HudShowsPosition = HudShowsPosition,
			HudShowsKeys = HudShowsKeys,
			KeepMissDecodes = KeepMissDecodes
		};
		OnPropertyChanged("EffectiveRunsRoot");
		OnPropertyChanged("EffectiveContainerList");
		if (!_store.TrySave(_settings, out string error))
		{
			Status = "could not save settings: " + error;
		}
		else
		{
			string lastSaveNote = _store.LastSaveNote;
			if (lastSaveNote != null)
			{
				Status = lastSaveNote;
			}
			else if (Status != null && Status.StartsWith("could not save", StringComparison.Ordinal))
			{
				Status = null;
			}
		}
		_applied(_settings);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnTrackingHzChanged(int value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRunsRootChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnViewChanged(PanelView value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCaptureMethodChanged(CaptureMethod value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNavOverlayVisibleChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNavOverlayOpacityChanged(double value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNavOverlayKeepsUpChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNavSurfaceDistanceChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNavigationMapChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRaceCountdownSecondsChanged(int value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRaceTonesChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRaceFinishChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnObjectContainersCsvPathChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudVisibleChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudOpacityChanged(double value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudClickThroughChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnStartStopHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnStartStopModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudToggleHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudToggleModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnMarkHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnMarkModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnReadyHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnReadyModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAnswerHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAnswerModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnOcrHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnOcrModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnModeChanged(PanelMode value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRemoteRecordsLocallyChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAttackHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAttackModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRadarHotkeyChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRadarModifiersChanged(string value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudScaleChanged(double value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudShowsPositionChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHudShowsKeysChanged(bool value)
	{
		Persist();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnKeepMissDecodesChanged(bool value)
	{
		Persist();
	}
}
