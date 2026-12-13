using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Capture;
using Uplink.Contracts;
using Uplink.Recording;

namespace Uplink.Panel.ViewModels;

public sealed class ControlViewModel : ObservableObject, IDisposable
{
	private readonly OcrSession _session;

	private readonly ISessionEnvironment _environment;

	private readonly bool _ownsSession;

	[ObservableProperty]
	private string _gameStatus = "checking...";

	[ObservableProperty]
	[NotifyPropertyChangedFor("GameStatusBrush")]
	private bool _gamePresent;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsEngineRunning")]
	private SessionState _state;

	[ObservableProperty]
	[NotifyPropertyChangedFor("EngineBrush")]
	private string _engineText = "OFF";

	[ObservableProperty]
	private string _engineDetail = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("EngineBrush")]
	private EngineTone _engineTone;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ModeBrush")]
	private string _modeText = "RACE";

	[ObservableProperty]
	private string _modeDetail = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("ModeBrush")]
	private ModeTone _modeTone;

	[ObservableProperty]
	private bool _modeActive;

	[ObservableProperty]
	private bool _engineOn;

	private bool _pushing;

	[ObservableProperty]
	private string? _error;

	[ObservableProperty]
	[NotifyPropertyChangedFor("StatusLine", new string[] { "StatusFull", "StatusBrush" })]
	private string? _hudScale;

	private IReadOnlyList<Alert> _shown = Array.Empty<Alert>();

	private SessionCounters _lastWindow;

	private long _refusalsSeen;

	private string? _captureLostText;

	private readonly HashSet<AlertKind> _measuredActive = new HashSet<AlertKind>();

	private readonly Dictionary<AlertKind, DateTime> _measuredSince = new Dictionary<AlertKind, DateTime>();

	public static readonly TimeSpan GroupWindow = TimeSpan.FromSeconds(60L);

	private long _messagesSeen;

	private string? _lastRefusal;

	private readonly Dictionary<string, Dictionary<string, string>> _groupParts = new Dictionary<string, Dictionary<string, string>>();

	[ObservableProperty]
	private string _globalText = "—";

	[ObservableProperty]
	private string _localText = "—";

	[ObservableProperty]
	private string _orientationText = "—";

	[ObservableProperty]
	private string _cameraText = "—";

	[ObservableProperty]
	private string _samplesText = "0";

	[ObservableProperty]
	private string _runSamplesText = "—";

	[ObservableProperty]
	private string _rateText = "—";

	[ObservableProperty]
	private string _droppedText = "—";

	[ObservableProperty]
	private string _unreadableText = "0";

	[ObservableProperty]
	[NotifyPropertyChangedFor("LayoutBrush")]
	private string _layoutText = "—";

	[ObservableProperty]
	[NotifyPropertyChangedFor("LayoutBrush")]
	private bool _layoutSettled = true;

	[ObservableProperty]
	private string _containerText = "—";

	[ObservableProperty]
	private string _unresolvedLayoutText = "0";

	[ObservableProperty]
	private string? _runDirectory;

	[ObservableProperty]
	private bool _isRecording;

	[ObservableProperty]
	private bool _keepMissDecodes;

	[ObservableProperty]
	private string _decodeErrors = "";

	[ObservableProperty]
	private string _frameCostText = "—";

	private readonly RecentWindow _recent = new RecentWindow(TimeSpan.FromSeconds(10L));

	[ObservableProperty]
	private bool _showsRace;

	[ObservableProperty]
	private string _raceLine = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("RaceClockBrush")]
	private bool _raceUrgent;

	[ObservableProperty]
	private string _raceClock = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("RaceClockBrush")]
	private bool _raceIdle;

	private static readonly IBrush Ok = new SolidColorBrush(UiTheme.Parse("#5FE0A0"));

	private static readonly IBrush Warn = new SolidColorBrush(UiTheme.Parse("#FF7700"));

	private static readonly IBrush Bad = new SolidColorBrush(UiTheme.Parse("#FF5F6D"));

	private static readonly IBrush Dim = new SolidColorBrush(UiTheme.Parse("#908C80"));

	private static readonly IBrush Faint = new SolidColorBrush(UiTheme.Parse("#666258"));

	private static readonly IBrush Wire = new SolidColorBrush(UiTheme.Parse("#5CE1E6"));

	public static readonly TimeSpan HealthEvery = TimeSpan.FromSeconds(60L);

	private DateTime _nextHealth;

	[ObservableProperty]
	private string _agreementText = "not checked";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? dismissAlertsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? clearMessagesCommand;

	public Func<PanelMode> ModeProvider { get; init; } = () => PanelMode.Race;

	public Func<bool> RemoteRecordsLocallyProvider { get; init; } = () => true;

	public Func<bool> ModeActiveProvider { get; init; } = () => false;

	public Func<string?>? RefusalProvider { get; init; }

	public Func<long>? RefusalCountProvider { get; init; }

	public Action? ToggleEngine { get; init; }

	public Action? ToggleMode { get; init; }

	public string RunsRoot { get; set; }

	public IBrush EngineBrush => EngineTone switch
	{
		EngineTone.Running => Ok, 
		EngineTone.Starting => Warn, 
		EngineTone.NoGame => Warn, 
		EngineTone.Failed => Bad, 
		_ => Dim, 
	};

	public IBrush ModeBrush
	{
		get
		{
			switch (ModeTone)
			{
			case ModeTone.Race:
				return Bad;
			case ModeTone.Remote:
			case ModeTone.Lobby:
				return Wire;
			case ModeTone.Nav:
				return Ok;
			default:
				return Dim;
			}
		}
	}

	public AlertBoard Alerts { get; } = new AlertBoard();

	public string StatusLine
	{
		get
		{
			if (_shown.Count != 0)
			{
				return AlertLine;
			}
			return FirstLine(HudScale ?? "");
		}
	}

	public string StatusFull
	{
		get
		{
			if (_shown.Count != 0)
			{
				return string.Join("\r\n" + "\r\n", _shown.Select((Alert a) => a.Text));
			}
			return HudScale ?? "";
		}
	}

	public IBrush StatusBrush
	{
		get
		{
			if (_shown.Count != 0)
			{
				if (_shown[0].Tone != AlertTone.Bad)
				{
					return Warn;
				}
				return Bad;
			}
			return Dim;
		}
	}

	public string AlertLine
	{
		get
		{
			if (_shown.Count != 0)
			{
				string text = FirstLine(_shown[0].Text);
				string text2;
				if (_shown.Count <= 1)
				{
					text2 = "";
				}
				else
				{
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(11, 1, invariantCulture);
					handler.AppendLiteral("   (+");
					handler.AppendFormatted(_shown.Count - 1);
					handler.AppendLiteral(" more)");
					text2 = string.Create(invariantCulture, ref handler);
				}
				return text + text2;
			}
			return "";
		}
	}

	public bool HasAlert => _shown.Count > 0;

	public bool HudMissing { get; private set; }

	public ObservableCollection<MessageRow> Messages { get; } = new ObservableCollection<MessageRow>();

	public IBrush LayoutBrush
	{
		get
		{
			if (!LayoutSettled)
			{
				return Warn;
			}
			return Ok;
		}
	}

	public bool IsEngineRunning
	{
		get
		{
			SessionState state = State;
			if ((uint)(state - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public IBrush GameStatusBrush
	{
		get
		{
			if (!GamePresent)
			{
				return Warn;
			}
			return Ok;
		}
	}

	public IBrush RaceClockBrush
	{
		get
		{
			if (!RaceIdle)
			{
				if (!RaceUrgent)
				{
					return Ok;
				}
				return Warn;
			}
			return Faint;
		}
	}

	public Func<(int Graded, int Suspect)>? CoordinateAgreement { get; init; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GameStatus
	{
		get
		{
			return _gameStatus;
		}
		[MemberNotNull("_gameStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gameStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameStatus);
				_gameStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool GamePresent
	{
		get
		{
			return _gamePresent;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_gamePresent, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GamePresent);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameStatusBrush);
				_gamePresent = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GamePresent);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameStatusBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SessionState State
	{
		get
		{
			return _state;
		}
		set
		{
			if (!EqualityComparer<SessionState>.Default.Equals(_state, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.State);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsEngineRunning);
				_state = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.State);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsEngineRunning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EngineText
	{
		get
		{
			return _engineText;
		}
		[MemberNotNull("_engineText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_engineText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineBrush);
				_engineText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EngineDetail
	{
		get
		{
			return _engineDetail;
		}
		[MemberNotNull("_engineDetail")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_engineDetail, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineDetail);
				_engineDetail = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineDetail);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public EngineTone EngineTone
	{
		get
		{
			return _engineTone;
		}
		set
		{
			if (!EqualityComparer<EngineTone>.Default.Equals(_engineTone, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineTone);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineBrush);
				_engineTone = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineTone);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ModeText
	{
		[MemberNotNull("_modeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_modeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeBrush);
				_modeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ModeDetail
	{
		get
		{
			return _modeDetail;
		}
		[MemberNotNull("_modeDetail")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_modeDetail, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeDetail);
				_modeDetail = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeDetail);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ModeTone ModeTone
	{
		get
		{
			return _modeTone;
		}
		set
		{
			if (!EqualityComparer<ModeTone>.Default.Equals(_modeTone, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeTone);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeBrush);
				_modeTone = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeTone);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ModeActive
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_modeActive, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeActive);
				_modeActive = value;
				OnModeActiveChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeActive);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool EngineOn
	{
		get
		{
			return _engineOn;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_engineOn, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineOn);
				_engineOn = value;
				OnEngineOnChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineOn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Error
	{
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_error, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Error);
				_error = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Error);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? HudScale
	{
		get
		{
			return _hudScale;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_hudScale, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudScale);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusLine);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusFull);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusBrush);
				_hudScale = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudScale);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusLine);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusFull);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GlobalText
	{
		get
		{
			return _globalText;
		}
		[MemberNotNull("_globalText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_globalText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlobalText);
				_globalText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlobalText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LocalText
	{
		get
		{
			return _localText;
		}
		[MemberNotNull("_localText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_localText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LocalText);
				_localText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LocalText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OrientationText
	{
		get
		{
			return _orientationText;
		}
		[MemberNotNull("_orientationText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_orientationText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OrientationText);
				_orientationText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OrientationText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CameraText
	{
		get
		{
			return _cameraText;
		}
		[MemberNotNull("_cameraText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cameraText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CameraText);
				_cameraText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CameraText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SamplesText
	{
		get
		{
			return _samplesText;
		}
		[MemberNotNull("_samplesText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_samplesText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SamplesText);
				_samplesText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SamplesText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RunSamplesText
	{
		get
		{
			return _runSamplesText;
		}
		[MemberNotNull("_runSamplesText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_runSamplesText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunSamplesText);
				_runSamplesText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunSamplesText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RateText
	{
		get
		{
			return _rateText;
		}
		[MemberNotNull("_rateText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_rateText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RateText);
				_rateText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RateText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DroppedText
	{
		get
		{
			return _droppedText;
		}
		[MemberNotNull("_droppedText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_droppedText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DroppedText);
				_droppedText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DroppedText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UnreadableText
	{
		get
		{
			return _unreadableText;
		}
		[MemberNotNull("_unreadableText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_unreadableText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UnreadableText);
				_unreadableText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UnreadableText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LayoutText
	{
		get
		{
			return _layoutText;
		}
		[MemberNotNull("_layoutText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_layoutText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LayoutText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LayoutBrush);
				_layoutText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LayoutText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LayoutBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LayoutSettled
	{
		get
		{
			return _layoutSettled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_layoutSettled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LayoutSettled);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LayoutBrush);
				_layoutSettled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LayoutSettled);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LayoutBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ContainerText
	{
		get
		{
			return _containerText;
		}
		[MemberNotNull("_containerText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_containerText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ContainerText);
				_containerText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ContainerText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UnresolvedLayoutText
	{
		get
		{
			return _unresolvedLayoutText;
		}
		[MemberNotNull("_unresolvedLayoutText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_unresolvedLayoutText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UnresolvedLayoutText);
				_unresolvedLayoutText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UnresolvedLayoutText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? RunDirectory
	{
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_runDirectory, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunDirectory);
				_runDirectory = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunDirectory);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsRecording
	{
		get
		{
			return _isRecording;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isRecording, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRecording);
				_isRecording = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRecording);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool KeepMissDecodes
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_keepMissDecodes, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.KeepMissDecodes);
				_keepMissDecodes = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.KeepMissDecodes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DecodeErrors
	{
		get
		{
			return _decodeErrors;
		}
		[MemberNotNull("_decodeErrors")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_decodeErrors, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DecodeErrors);
				_decodeErrors = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DecodeErrors);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string FrameCostText
	{
		get
		{
			return _frameCostText;
		}
		[MemberNotNull("_frameCostText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_frameCostText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FrameCostText);
				_frameCostText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FrameCostText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowsRace
	{
		get
		{
			return _showsRace;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showsRace, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowsRace);
				_showsRace = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowsRace);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RaceLine
	{
		get
		{
			return _raceLine;
		}
		[MemberNotNull("_raceLine")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_raceLine, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceLine);
				_raceLine = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceLine);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RaceUrgent
	{
		get
		{
			return _raceUrgent;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_raceUrgent, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceUrgent);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceClockBrush);
				_raceUrgent = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceUrgent);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceClockBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RaceClock
	{
		get
		{
			return _raceClock;
		}
		[MemberNotNull("_raceClock")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_raceClock, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceClock);
				_raceClock = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceClock);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RaceIdle
	{
		get
		{
			return _raceIdle;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_raceIdle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceIdle);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceClockBrush);
				_raceIdle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceIdle);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceClockBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AgreementText
	{
		get
		{
			return _agreementText;
		}
		[MemberNotNull("_agreementText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_agreementText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementText);
				_agreementText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DismissAlertsCommand => dismissAlertsCommand ?? (dismissAlertsCommand = new RelayCommand(DismissAlerts));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ClearMessagesCommand => clearMessagesCommand ?? (clearMessagesCommand = new RelayCommand(ClearMessages));

	public ControlViewModel(ISessionEnvironment environment, string runsRoot, OcrSession? session = null)
	{
		_environment = environment;
		_ownsSession = session == null;
		_session = session ?? new OcrSession(environment);
		RunsRoot = runsRoot;
	}

	private void Pressed(Action? act)
	{
		if (!_pushing && act != null)
		{
			act();
			string text = RefusalProvider?.Invoke();
			Error = text ?? _session.LastError;
			PullMessages(text);
			UpdateAlerts(_lastWindow);
			PushSwitches();
		}
	}

	private void PushSwitches()
	{
		_pushing = true;
		try
		{
			ModeActive = ModeActiveProvider();
			EngineOn = IsEngineRunning;
		}
		finally
		{
			_pushing = false;
		}
	}

	[RelayCommand]
	private void DismissAlerts()
	{
		Alerts.Dismiss();
		ShowAlerts();
	}

	private void ShowAlerts()
	{
		_shown = Alerts.Shown;
		OnPropertyChanged("StatusLine");
		OnPropertyChanged("StatusFull");
		OnPropertyChanged("StatusBrush");
		OnPropertyChanged("AlertLine");
		OnPropertyChanged("HasAlert");
	}

	private void UpdateAlerts(SessionCounters window)
	{
		DateTime utcNow = DateTime.UtcNow;
		string text = RefusalProvider?.Invoke();
		long num = RefusalCountProvider?.Invoke() ?? 0;
		if (text == null)
		{
			Alerts.Withdraw(AlertKind.Refusal);
		}
		else if (num != _refusalsSeen || text != _lastRefusal)
		{
			Alerts.Raise(AlertKind.Refusal, text, AlertTone.Bad, utcNow, again: true);
		}
		_refusalsSeen = num;
		Alerts.Hold(AlertKind.Error, _session.LastError, AlertTone.Bad, utcNow, sameEpisodeIfTextChanges: false);
		bool flag = State == SessionState.Running;
		Alerts.Hold(AlertKind.CaptureLost, (flag && _session.CaptureFailing) ? (_captureLostText ?? "The game cannot be grabbed") : null, AlertTone.Warn, utcNow);
		Measured(AlertKind.FramesDropped, flag ? AlertBoard.DescribeDrops(window, (FrameCostText == "—") ? null : FrameCostText) : null, utcNow);
		string text2 = (flag ? AlertBoard.DescribeHudMissing(window, _session.IsRecording || _session.Boxes != null) : null);
		HudMissing = text2 != null;
		Measured(AlertKind.HudMissing, text2, utcNow, AlertTone.Bad);
		Measured(AlertKind.Unreadable, (flag && !HudMissing) ? AlertBoard.DescribeUnreadable(window) : null, utcNow);
		Alerts.Expire(utcNow);
		ShowAlerts();
	}

	private void Measured(AlertKind kind, string? text, DateTime now, AlertTone tone = AlertTone.Warn)
	{
		Alerts.Hold(kind, text, tone, now);
		if (text != null && _measuredActive.Add(kind))
		{
			_measuredSince[kind] = now;
			Show(DateTime.Now, MessageLevel.Warning, text, GroupOf(kind));
			_session.Messages.Trace("warning: " + text.Replace('\n', ' '));
		}
		else if (text == null && _measuredActive.Remove(kind))
		{
			TimeSpan timeSpan = now - _measuredSince[kind];
			SessionLog messages = _session.Messages;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(16, 2, invariantCulture);
			handler.AppendLiteral("ended after ");
			handler.AppendFormatted(timeSpan.TotalSeconds, "0");
			handler.AppendLiteral(" s: ");
			handler.AppendFormatted(kind);
			messages.Trace(string.Create(invariantCulture, ref handler));
		}
	}

	[RelayCommand]
	private void ClearMessages()
	{
		Messages.Clear();
		_groupParts.Clear();
		DismissAlerts();
	}

	private static string? GroupOf(RecorderNotice? kind)
	{
		switch (kind)
		{
		case RecorderNotice.CaptureLate:
		case RecorderNotice.DecodeBehind:
			return "frames";
		case RecorderNotice.CaptureLost:
		case RecorderNotice.CaptureRecovered:
			return "capture";
		case RecorderNotice.SampleRejected:
			return "rejected";
		default:
			return null;
		}
	}

	private static string? GroupOf(AlertKind kind)
	{
		return kind switch
		{
			AlertKind.FramesDropped => "frames", 
			AlertKind.Unreadable => "unreadable", 
			AlertKind.HudMissing => "hud", 
			_ => null, 
		};
	}

	private void PullMessages(string? refusal)
	{
		if (refusal != null && refusal != _lastRefusal && refusal != _session.LastError)
		{
			_session.Messages.Add(MessageLevel.Warning, refusal);
		}
		_lastRefusal = refusal;
		foreach (SessionMessage item in _session.Messages.Since(_messagesSeen, out _messagesSeen))
		{
			if (item.Kind == RecorderNotice.CaptureLost)
			{
				_captureLostText = item.Text;
			}
			if (item.Kind == RecorderNotice.SampleRejected)
			{
				Alerts.Raise(AlertKind.SampleRejected, item.Text, AlertTone.Warn, DateTime.UtcNow);
			}
			Show(item.At, item.Level, item.Text, GroupOf(item.Kind), item.Kind?.ToString());
		}
	}

	private void Show(DateTime at, MessageLevel level, string text, string? group = null, string? part = null)
	{
		IBrush brush = level switch
		{
			MessageLevel.Error => Bad, 
			MessageLevel.Warning => Warn, 
			_ => Dim, 
		};
		string time = at.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
		if (group != null)
		{
			MessageRow messageRow = Messages.FirstOrDefault((MessageRow r) => r.Group == group);
			if ((object)messageRow != null && at - messageRow.LastAt < GroupWindow && _groupParts.TryGetValue(group, out Dictionary<string, string> value))
			{
				value[part ?? ""] = text;
				Messages.Remove(messageRow);
				Messages.Insert(0, messageRow with
				{
					Time = time,
					Text = string.Join("\r\n", value.Values),
					Brush = brush,
					Count = messageRow.Count + 1,
					LastAt = at
				});
				return;
			}
			_groupParts[group] = new Dictionary<string, string> { [part ?? ""] = text };
		}
		Messages.Insert(0, new MessageRow(time, text, brush)
		{
			Group = group,
			LastAt = at
		});
		while (Messages.Count > 60)
		{
			Messages.RemoveAt(Messages.Count - 1);
		}
	}

	private static string FirstLine(string text)
	{
		int num = text.IndexOfAny(new char[2] { '\r', '\n' });
		if (num >= 0)
		{
			return text.Substring(0, num);
		}
		return text;
	}

	private static string DescribeContainer(PositionSample sample)
	{
		if (sample.ContainerClassification == null)
		{
			if (!sample.Flags.HasFlag(SampleFlags.NoContainer))
			{
				return "not identified";
			}
			return "—  (open space)";
		}
		int? containerId = sample.ContainerId;
		string value = ((!containerId.HasValue) ? "" : ("#" + containerId.GetValueOrDefault().ToString(CultureInfo.InvariantCulture) + "  "));
		string containerName = sample.ContainerName;
		if (containerName == null || containerName.Length <= 0)
		{
			return sample.ContainerClassification;
		}
		return $"{value}{containerName}   ({sample.ContainerClassification})";
	}

	internal static string DropCauses(SessionCounters c)
	{
		List<string> list = new List<string>(3);
		if (c.Late > 0)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 1, invariantCulture);
			handler.AppendFormatted(c.Late, "N0");
			handler.AppendLiteral(" late");
			list.Add(string.Create(provider, ref handler));
		}
		if (c.Failed > 0)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider2 = invariantCulture;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(12, 1, invariantCulture);
			handler2.AppendFormatted(c.Failed, "N0");
			handler2.AppendLiteral(" grab failed");
			list.Add(string.Create(provider2, ref handler2));
		}
		if (c.Behind > 0)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider3 = invariantCulture;
			DefaultInterpolatedStringHandler handler3 = new DefaultInterpolatedStringHandler(14, 1, invariantCulture);
			handler3.AppendFormatted(c.Behind, "N0");
			handler3.AppendLiteral(" decode behind");
			list.Add(string.Create(provider3, ref handler3));
		}
		if (list.Count != 0)
		{
			return " (" + string.Join(", ", list) + ")";
		}
		return "";
	}

	public void ShowRace(RaceReadout race, bool shown)
	{
		ShowsRace = shown;
		RaceIdle = shown && race.Clock.Length == 0;
		string raceLine;
		if (shown)
		{
			raceLine = ((RaceIdle && race.Line.Length == 0) ? "not started - START RACE or the race key starts it" : race.Line);
		}
		else
		{
			raceLine = "";
		}
		RaceLine = raceLine;
		string raceClock;
		if (shown)
		{
			raceClock = (RaceIdle ? "0:00.0" : race.Clock);
		}
		else
		{
			raceClock = "";
		}
		RaceClock = raceClock;
		RaceUrgent = shown && race.Urgent;
	}

	public void PollGame()
	{
		GamePresent = _environment.IsGamePresent(out string description);
		GameStatus = description;
	}

	public void Refresh(EngineReadout engine, ModeReadout mode)
	{
		PollGame();
		State = _session.State;
		string text = RefusalProvider?.Invoke();
		Error = text ?? _session.LastError;
		PullMessages(text);
		HudScale = ((_session.State == SessionState.Off) ? null : _session.HudNote);
		RunDirectory = _session.RunDirectory;
		EngineText = engine.Text;
		EngineDetail = engine.Detail;
		EngineTone = engine.Tone;
		ModeText = mode.Text;
		ModeDetail = mode.Detail;
		ModeTone = mode.Tone;
		IsRecording = _session.IsRecording;
		PushSwitches();
		DecodeErrors = _session.DecodeErrors?.Describe() ?? "";
		if (_session.TryGetLatest(out PositionSample sample))
		{
			GlobalText = Format(sample.Global);
			LocalText = Format(sample.Local);
			OrientationText = ((!sample.Pitch.HasValue && !sample.Yaw.HasValue && !sample.Roll.HasValue) ? "—" : $"p {Angle(sample.Pitch)}  y {Angle(sample.Yaw)}  r {Angle(sample.Roll)}");
			CameraText = ((!sample.Fov.HasValue) ? "—" : $"fov {sample.Fov.Value.ToString("0", CultureInfo.InvariantCulture)}  focal {sample.Focal?.ToString("0.00", CultureInfo.InvariantCulture) ?? "-"}  f/{sample.FStop?.ToString("0.0", CultureInfo.InvariantCulture) ?? "-"}");
			LayoutSettled = !sample.Flags.HasFlag(SampleFlags.LayoutUnresolved);
			LayoutText = DescribeLayout(sample);
			ContainerText = DescribeContainer(sample);
		}
		long samplesSeen = _session.SamplesSeen;
		SamplesText = samplesSeen.ToString("N0", CultureInfo.InvariantCulture);
		RunSamplesText = (IsRecording ? _session.RunSamples.ToString("N0", CultureInfo.InvariantCulture) : "—");
		FrameTimings timings = _session.Timings;
		long num = timings?.Dropped ?? 0;
		long samplesWithoutPosition = _session.SamplesWithoutPosition;
		long samplesWithUnresolvedLayout = _session.SamplesWithUnresolvedLayout;
		SessionCounters now = new SessionCounters(DateTime.UtcNow, samplesSeen, num, timings?.DroppedLate ?? 0, timings?.DroppedCaptureFailed ?? 0, timings?.DroppedQueueFull ?? 0, samplesWithoutPosition, samplesWithUnresolvedLayout);
		SessionCounters sessionCounters = _recent.Add(now);
		string unreadableText;
		if (samplesWithoutPosition != 0L)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(17, 2, invariantCulture);
			handler.AppendFormatted(sessionCounters.NoPositionPercent, "0.0");
			handler.AppendLiteral(" % now  ·  ");
			handler.AppendFormatted(samplesWithoutPosition, "N0");
			handler.AppendLiteral(" total");
			unreadableText = string.Create(provider, ref handler);
		}
		else
		{
			unreadableText = "0";
		}
		UnreadableText = unreadableText;
		string unresolvedLayoutText;
		if (samplesWithUnresolvedLayout != 0L)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider2 = invariantCulture;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(17, 2, invariantCulture);
			handler2.AppendFormatted(sessionCounters.UnresolvedPercent, "0.0");
			handler2.AppendLiteral(" % now  ·  ");
			handler2.AppendFormatted(samplesWithUnresolvedLayout, "N0");
			handler2.AppendLiteral(" total");
			unresolvedLayoutText = string.Create(provider2, ref handler2);
		}
		else
		{
			unresolvedLayoutText = "0";
		}
		UnresolvedLayoutText = unresolvedLayoutText;
		double effectiveHz = _session.EffectiveHz;
		RateText = ((effectiveHz > 0.0) ? (effectiveHz.ToString("0.0", CultureInfo.InvariantCulture) + " Hz") : "—");
		string droppedText;
		if (samplesSeen != 0L || num != 0L)
		{
			if (num != 0L)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				IFormatProvider provider3 = invariantCulture;
				DefaultInterpolatedStringHandler handler3 = new DefaultInterpolatedStringHandler(6, 1, invariantCulture);
				handler3.AppendFormatted(sessionCounters.DroppedPercent, "0.0");
				handler3.AppendLiteral(" % now");
				string text2 = string.Create(provider3, ref handler3);
				string text3 = DropCauses(sessionCounters);
				invariantCulture = CultureInfo.InvariantCulture;
				IFormatProvider provider4 = invariantCulture;
				DefaultInterpolatedStringHandler handler4 = new DefaultInterpolatedStringHandler(11, 1, invariantCulture);
				handler4.AppendLiteral("  ·  ");
				handler4.AppendFormatted(num, "N0");
				handler4.AppendLiteral(" total");
				droppedText = text2 + text3 + string.Create(provider4, ref handler4);
			}
			else
			{
				droppedText = "0";
			}
		}
		else
		{
			droppedText = "—";
		}
		DroppedText = droppedText;
		(FrameTimings.Stats, FrameTimings.Stats)? tuple = timings?.Recent(300);
		if (tuple.HasValue)
		{
			(FrameTimings.Stats, FrameTimings.Stats) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1.Count > 0)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				IFormatProvider provider5 = invariantCulture;
				DefaultInterpolatedStringHandler handler5 = new DefaultInterpolatedStringHandler(27, 4, invariantCulture);
				handler5.AppendLiteral("capture ");
				handler5.AppendFormatted(valueOrDefault.Item1.P50, "0.0");
				handler5.AppendLiteral(" / ");
				handler5.AppendFormatted(valueOrDefault.Item1.P95, "0.0");
				handler5.AppendLiteral("   decode ");
				handler5.AppendFormatted(valueOrDefault.Item2.P50, "0.0");
				handler5.AppendLiteral(" / ");
				handler5.AppendFormatted(valueOrDefault.Item2.P95, "0.0");
				handler5.AppendLiteral(" ms");
				FrameCostText = string.Create(provider5, ref handler5);
				goto IL_06d0;
			}
		}
		FrameCostText = "—";
		goto IL_06d0;
		IL_06d0:
		(int Graded, int Suspect) valueTuple = CoordinateAgreement?.Invoke() ?? (0, 0);
		int item = valueTuple.Graded;
		int item2 = valueTuple.Suspect;
		string agreementText;
		if (item != 0)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider6 = invariantCulture;
			DefaultInterpolatedStringHandler handler6 = new DefaultInterpolatedStringHandler(13, 2, invariantCulture);
			handler6.AppendFormatted(item2, "N0");
			handler6.AppendLiteral(" of ");
			handler6.AppendFormatted(item, "N0");
			handler6.AppendLiteral(" disagree");
			agreementText = string.Create(provider6, ref handler6);
		}
		else
		{
			agreementText = "not checked";
		}
		AgreementText = agreementText;
		_lastWindow = sessionCounters;
		UpdateAlerts(sessionCounters);
		LogHealth();
	}

	private void LogHealth()
	{
		if (State != SessionState.Running)
		{
			_nextHealth = default;
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (_nextHealth == default(DateTime))
		{
			_nextHealth = utcNow + HealthEvery;
		}
		if (!(utcNow < _nextHealth))
		{
			_nextHealth = utcNow + HealthEvery;
			_session.Messages.Trace($"health: rate {RateText}, dropped {DroppedText}, frame cost {FrameCostText}, no position {UnreadableText}, layout unset {UnresolvedLayoutText}, cross-check {AgreementText}" + (IsRecording ? (", rows in run " + RunSamplesText) : ""));
		}
	}

	private static string Format(Vec3? v)
	{
		if (v.HasValue)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
			handler.AppendFormatted(v.Value.X, 15, "0.00000");
			handler.AppendLiteral(" ");
			handler.AppendFormatted(v.Value.Y, 15, "0.00000");
			handler.AppendLiteral(" ");
			handler.AppendFormatted(v.Value.Z, 15, "0.00000");
			return string.Create(invariantCulture, ref handler);
		}
		return "—";
	}

	private static string Angle(double? a)
	{
		if (a.HasValue)
		{
			return a.Value.ToString("0", CultureInfo.InvariantCulture).PadLeft(4);
		}
		return "—";
	}

	public static string DescribeLayout(PositionSample sample)
	{
		if (sample.Flags.HasFlag(SampleFlags.NoContainer))
		{
			return "no container - in open space, so local is empty";
		}
		int? containerDepth = sample.ContainerDepth;
		string text = ((!containerDepth.HasValue) ? "depth unknown" : (containerDepth.GetValueOrDefault().ToString(CultureInfo.InvariantCulture) + " deep"));
		if (!sample.Flags.HasFlag(SampleFlags.LayoutUnresolved))
		{
			return "settled, stack " + text;
		}
		return "NOT ESTABLISHED (" + text + ") - the root line is not in the box";
	}

	public void Dispose()
	{
		if (_ownsSession)
		{
			_session.Dispose();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnModeActiveChanged(bool value)
	{
		Pressed(ToggleMode);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnEngineOnChanged(bool value)
	{
		Pressed(ToggleEngine);
	}
}
