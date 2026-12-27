using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Link;
using Uplink.Protocol;
using Uplink.Recording;
using Uplink.Time;

namespace Uplink.Panel.ViewModels;

public sealed class CoreLinkViewModel : ObservableObject, IAsyncDisposable, IRallySource
{
	private RacerLink? _link;

	private readonly Func<string> _runsRoot;

	private readonly SynchronisedClock _clock;

	[ObservableProperty]
	private string _signedInAs = "";

	[ObservableProperty]
	private string _coreVersion = "";

	[ObservableProperty]
	private string _eventMatch = "";

	private bool _watching;

	private bool _navigationWatches;

	[ObservableProperty]
	private string _pairing = "";

	[ObservableProperty]
	private string _pairedAs = "";

	[ObservableProperty]
	private bool _hasKey;

	[ObservableProperty]
	private string _host = "127.0.0.1";

	[ObservableProperty]
	private string _port = "1883";

	[ObservableProperty]
	private bool _offerRuns = true;

	[ObservableProperty]
	private string _linkText = "not connected";

	[ObservableProperty]
	private bool _isConnected;

	[ObservableProperty]
	private bool _isRejected;

	[ObservableProperty]
	private string _clockText = "no time source yet";

	[ObservableProperty]
	private bool _clockIsBad = true;

	[ObservableProperty]
	private string _phase = "no race";

	[ObservableProperty]
	private string _phaseDetail = "connect to a Core to take part";

	[ObservableProperty]
	private string _countdown = "";

	[ObservableProperty]
	private bool _isCountingDown;

	[ObservableProperty]
	private bool _canConfirmReady;

	[ObservableProperty]
	private bool _isAwaitingYou;

	[ObservableProperty]
	private Guid? _raceMapId;

	[ObservableProperty]
	private bool _raceCollectsRuns;

	[ObservableProperty]
	private bool _hasConfirmedReady;

	[ObservableProperty]
	private string _status = "";

	[ObservableProperty]
	private bool _statusIsBad;

	[ObservableProperty]
	private int _offeredRuns;

	private CaptureWish _fromOperator = CaptureWish.Nothing;

	[ObservableProperty]
	private string _fingerprint = "";

	[ObservableProperty]
	private string _transportText = "not connected";

	[ObservableProperty]
	private string _liveRateText = "";

	[ObservableProperty]
	private bool _isUnpinned;

	private RacerControl? _heldControl;

	private bool _raceWantsEngine;

	private long _raceGeneration = -1L;

	private long _refusedGeneration = -1L;

	private CoreHandoff? _handoff;

	private readonly Dictionary<string, DateTime> _refused = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	[ObservableProperty]
	private bool _hasHandoff;

	[ObservableProperty]
	private string _handoffText = "";

	public static readonly bool OffersCoreChange;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanGoHome")]
	private string _homeHost = "";

	[ObservableProperty]
	private string _homePort = "";

	[ObservableProperty]
	private string _homeFingerprint = "";

	private RacerNotice? _notice;

	private DateTime _noticeArrived;

	[ObservableProperty]
	private bool _hasNoticeToAnswer;

	[ObservableProperty]
	private string _noticeText = "";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? forgetKeyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? connectCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? disconnectCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? confirmReadyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? withdrawReadyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? acceptHandoffCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? declineHandoffCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? goHomeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? acknowledgeNoticeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? refreshCatalogueCommand;

	public ITimeSource Time { get; }

	public string Uuid => _link?.Uuid ?? "";

	public IReadOnlyList<CoreAddress> FixedCores { get; init; } = Array.Empty<CoreAddress>();

	public bool MayConfigureCore => FixedCores.Count == 0;

	public string FixedCoreText => PanelCores.FixedText(FixedCores, locked: false);

	public ClockQuality ClockQuality => _clock.Quality;

	public RaceState? LinkRace => _link?.Race;

	public RallyBrief? Brief => _link?.Brief;

	public TeamCrew? Crew => _link?.Crew;

	public PartitionAssignment? CurrentMembership => _link?.Membership;

	public string? RaceGroup => _link?.Membership?.RaceControlGroup;

	public LobbyControlViewModel LobbyControl { get; }

	public Action? Remember { get; set; }

	public string StoredPairing
	{
		get;
		set
		{
			field = value ?? "";
			Describe();
		}
	} = "";

	private RaceRecordingIntent Intent { get; set; }

	public string? RaceContainer { get; private set; }

	public string? MatchRunId { get; private set; }

	public CaptureWish Wish { get; private set; } = CaptureWish.Nothing;

	public bool EngineWish { get; private set; }

	public bool RaceWantsEngine
	{
		get
		{
			if (_raceWantsEngine)
			{
				return _refusedGeneration != _raceGeneration;
			}
			return false;
		}
	}

	public CoreAddress? Where => _link?.Where;

	public string HandoffPrompt
	{
		get
		{
			if (!HasHandoff)
			{
				return "";
			}
			return HandoffText;
		}
	}

	public bool CanGoHome
	{
		get
		{
			if (OffersCoreChange)
			{
				return HomeHost.Length > 0;
			}
			return false;
		}
	}

	public RacePhase? RacePhaseNow { get; private set; }

	public DateTime? RaceStartUtc { get; private set; }

	public TimeSpan? CountdownRemaining { get; private set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SignedInAs
	{
		get
		{
			return _signedInAs;
		}
		[MemberNotNull("_signedInAs")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_signedInAs, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SignedInAs);
				_signedInAs = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SignedInAs);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CoreVersion
	{
		get
		{
			return _coreVersion;
		}
		[MemberNotNull("_coreVersion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_coreVersion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CoreVersion);
				_coreVersion = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CoreVersion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EventMatch
	{
		get
		{
			return _eventMatch;
		}
		[MemberNotNull("_eventMatch")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_eventMatch, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EventMatch);
				_eventMatch = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EventMatch);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Pairing
	{
		get
		{
			return _pairing;
		}
		[MemberNotNull("_pairing")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_pairing, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Pairing);
				_pairing = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Pairing);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PairedAs
	{
		get
		{
			return _pairedAs;
		}
		[MemberNotNull("_pairedAs")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_pairedAs, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PairedAs);
				_pairedAs = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PairedAs);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasKey
	{
		get
		{
			return _hasKey;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasKey);
				_hasKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Host
	{
		get
		{
			return _host;
		}
		[MemberNotNull("_host")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_host, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Host);
				_host = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Host);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Port
	{
		get
		{
			return _port;
		}
		[MemberNotNull("_port")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_port, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Port);
				_port = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Port);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool OfferRuns
	{
		get
		{
			return _offerRuns;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_offerRuns, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OfferRuns);
				_offerRuns = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OfferRuns);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LinkText
	{
		get
		{
			return _linkText;
		}
		[MemberNotNull("_linkText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_linkText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LinkText);
				_linkText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LinkText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsConnected
	{
		get
		{
			return _isConnected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isConnected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsConnected);
				_isConnected = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsConnected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsRejected
	{
		get
		{
			return _isRejected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isRejected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRejected);
				_isRejected = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRejected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ClockText
	{
		get
		{
			return _clockText;
		}
		[MemberNotNull("_clockText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_clockText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ClockText);
				_clockText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ClockText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ClockIsBad
	{
		get
		{
			return _clockIsBad;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_clockIsBad, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ClockIsBad);
				_clockIsBad = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ClockIsBad);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Phase
	{
		get
		{
			return _phase;
		}
		[MemberNotNull("_phase")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_phase, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Phase);
				_phase = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Phase);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PhaseDetail
	{
		get
		{
			return _phaseDetail;
		}
		[MemberNotNull("_phaseDetail")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_phaseDetail, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PhaseDetail);
				_phaseDetail = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PhaseDetail);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Countdown
	{
		get
		{
			return _countdown;
		}
		[MemberNotNull("_countdown")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_countdown, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Countdown);
				_countdown = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Countdown);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCountingDown
	{
		get
		{
			return _isCountingDown;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCountingDown, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCountingDown);
				_isCountingDown = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCountingDown);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanConfirmReady
	{
		get
		{
			return _canConfirmReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_canConfirmReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanConfirmReady);
				_canConfirmReady = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanConfirmReady);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAwaitingYou
	{
		get
		{
			return _isAwaitingYou;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAwaitingYou, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAwaitingYou);
				_isAwaitingYou = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAwaitingYou);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Guid? RaceMapId
	{
		get
		{
			return _raceMapId;
		}
		set
		{
			if (!EqualityComparer<Guid?>.Default.Equals(_raceMapId, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceMapId);
				_raceMapId = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceMapId);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RaceCollectsRuns
	{
		get
		{
			return _raceCollectsRuns;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_raceCollectsRuns, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceCollectsRuns);
				_raceCollectsRuns = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceCollectsRuns);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasConfirmedReady
	{
		get
		{
			return _hasConfirmedReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasConfirmedReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasConfirmedReady);
				_hasConfirmedReady = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasConfirmedReady);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Status
	{
		get
		{
			return _status;
		}
		[MemberNotNull("_status")]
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
	public bool StatusIsBad
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_statusIsBad, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusIsBad);
				_statusIsBad = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusIsBad);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int OfferedRuns
	{
		get
		{
			return _offeredRuns;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_offeredRuns, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OfferedRuns);
				_offeredRuns = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OfferedRuns);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Fingerprint
	{
		get
		{
			return _fingerprint;
		}
		[MemberNotNull("_fingerprint")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_fingerprint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Fingerprint);
				_fingerprint = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Fingerprint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TransportText
	{
		get
		{
			return _transportText;
		}
		[MemberNotNull("_transportText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_transportText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TransportText);
				_transportText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TransportText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LiveRateText
	{
		get
		{
			return _liveRateText;
		}
		[MemberNotNull("_liveRateText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_liveRateText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LiveRateText);
				_liveRateText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LiveRateText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsUnpinned
	{
		get
		{
			return _isUnpinned;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isUnpinned, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsUnpinned);
				_isUnpinned = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsUnpinned);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasHandoff
	{
		get
		{
			return _hasHandoff;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasHandoff, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasHandoff);
				_hasHandoff = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasHandoff);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HandoffText
	{
		get
		{
			return _handoffText;
		}
		[MemberNotNull("_handoffText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_handoffText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HandoffText);
				_handoffText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HandoffText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HomeHost
	{
		get
		{
			return _homeHost;
		}
		[MemberNotNull("_homeHost")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_homeHost, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HomeHost);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanGoHome);
				_homeHost = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HomeHost);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanGoHome);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HomePort
	{
		get
		{
			return _homePort;
		}
		[MemberNotNull("_homePort")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_homePort, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HomePort);
				_homePort = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HomePort);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HomeFingerprint
	{
		get
		{
			return _homeFingerprint;
		}
		[MemberNotNull("_homeFingerprint")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_homeFingerprint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HomeFingerprint);
				_homeFingerprint = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HomeFingerprint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasNoticeToAnswer
	{
		get
		{
			return _hasNoticeToAnswer;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasNoticeToAnswer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasNoticeToAnswer);
				_hasNoticeToAnswer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasNoticeToAnswer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NoticeText
	{
		get
		{
			return _noticeText;
		}
		[MemberNotNull("_noticeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_noticeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoticeText);
				_noticeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoticeText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ForgetKeyCommand => forgetKeyCommand ?? (forgetKeyCommand = new RelayCommand(ForgetKey));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ConnectCommand => connectCommand ?? (connectCommand = new AsyncRelayCommand(Connect));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand DisconnectCommand => disconnectCommand ?? (disconnectCommand = new AsyncRelayCommand(Disconnect));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ConfirmReadyCommand => confirmReadyCommand ?? (confirmReadyCommand = new AsyncRelayCommand(ConfirmReady));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand WithdrawReadyCommand => withdrawReadyCommand ?? (withdrawReadyCommand = new AsyncRelayCommand(WithdrawReady));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand AcceptHandoffCommand => acceptHandoffCommand ?? (acceptHandoffCommand = new AsyncRelayCommand(AcceptHandoff));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DeclineHandoffCommand => declineHandoffCommand ?? (declineHandoffCommand = new RelayCommand(DeclineHandoff));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand GoHomeCommand => goHomeCommand ?? (goHomeCommand = new AsyncRelayCommand(GoHome));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand AcknowledgeNoticeCommand => acknowledgeNoticeCommand ?? (acknowledgeNoticeCommand = new AsyncRelayCommand(AcknowledgeNotice));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshCatalogueCommand => refreshCatalogueCommand ?? (refreshCatalogueCommand = new AsyncRelayCommand(RefreshCatalogue));

	public event Action<string, PositionFrame>? FrameReceived;

	public event Action<PartitionAssignment>? MembershipChanged;

	public event Action? RallyChanged;

	public event Action<CrewAck>? CrewAnswered;

	public event Action<ArrivalAck>? ArrivalAnswered;

	public event Action<RadarResult>? RadarAnswered;

	public event Action<RacerNotice>? RallyNotice;

	public event Action<IReadOnlyList<MapSummary>>? CoreMapsChanged;

	public event Action<RaceState>? RaceChanged;

	/// <summary>The racer's latest place in a live event (from the Core, about once a second).</summary>
	public RacerPlace? Place { get; private set; }

	public DateTime PlaceReceivedUtc { get; private set; }

	/// <summary>The place, while it is fresh (a few seconds old at most) and the link is up.</summary>
	public RacerPlace? LivePlace => Place != null && DateTime.UtcNow - PlaceReceivedUtc < TimeSpan.FromSeconds(5) ? Place : null;

	/// <summary>The Co-Driver party this racer is in (null or empty PartyId: none).</summary>
	public PartyState? Party { get; private set; }

	public bool InParty => Party is { InParty: true } && IsConnected;

	/// <summary>Raised (on the UI thread) when the party changes: members, names, roles, colours, the key.</summary>
	public event Action? PartyUpdated;

	/// <summary>Raised (on the link's thread) with the rest of the party's positions.</summary>
	public event Action<PositionFrame>? PartyFrame;

	/// <summary>Asks the server to make, join or change a party.</summary>
	/// <summary>When the last party state arrived (its ServerUtc lines the party race clock up with the server's).</summary>
	public DateTime PartyReceivedUtc { get; private set; }

	public Task<PartyReply> PartyAsync(PartyRequest request)
	{
		if (_link == null)
		{
			return Task.FromResult(new PartyReply { Ok = false, Error = "not connected to the server - Uplink connects when it has a key (SETUP)" });
		}
		return _link.PartyAsync(request);
	}

	/// <summary>The server's web address (for joining a party without an account).</summary>
	public string? ServerWebAddress
	{
		get
		{
			string host = (FixedCores.Count > 0) ? FixedCores[0].Host : Host.Trim();
			if (host.Length == 0 || host == "127.0.0.1" || host == "localhost")
			{
				return null;
			}
			return "https://" + host;
		}
	}

	/// <summary>
	/// Joins a party with its key without an account: the server makes a guest login for it, and Co-Driver connects
	/// with that login. Returns what to tell the racer.
	/// </summary>
	public async Task<(bool Ok, string Message)> JoinPartyAsGuestAsync(string key, string name)
	{
		string? web = ServerWebAddress;
		if (web == null)
		{
			return (false, "This Uplink has no server set up - download it from your server's page, or set the server under SETUP.");
		}
		PartyJoinAnswer? answer;
		try
		{
			using System.Net.Http.HttpClient http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(15) };
			using System.Net.Http.HttpResponseMessage response = await http.PostAsync(web + "/api/party/join",
				new System.Net.Http.ByteArrayContent(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new PartyJoinRequest { Key = key, Name = name }, PartyJson.Options))
				{
					Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json") }
				}).ConfigureAwait(continueOnCapturedContext: true);
			answer = PartyJson.Read<PartyJoinAnswer>(await response.Content.ReadAsByteArrayAsync().ConfigureAwait(continueOnCapturedContext: true));
		}
		catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException)
		{
			return (false, "Could not reach the server: " + ex.Message);
		}
		if (answer == null || !answer.Ok || answer.Pairing == null)
		{
			return (false, answer?.Error ?? "The server did not answer the join.");
		}
		Pairing = answer.Pairing;
		await Connect().ConfigureAwait(continueOnCapturedContext: true);
		return (true, "You joined " + answer.Party + (answer.Host != null ? (" (host: " + answer.Host + ")") : "") + ".");
	}

	/// <summary>The event desk: events this person runs (coordinators, with live boards) and events they are linked to.</summary>
	public EventDeskState? EventDesk { get; private set; }

	/// <summary>Raised (on the UI thread) when the event desk changes.</summary>
	public event Action? EventDeskUpdated;

	/// <summary>The racer's own run from the server (checkpoints it timed), and when it arrived (for the clock offset).</summary>
	public RacerRun? Run { get; private set; }

	public DateTime RunReceivedUtc { get; private set; }

	/// <summary>When the server last said STANDBY (the driver ahead has gone).</summary>
	public DateTime LastStandbyUtc { get; private set; }

	public event Action? RunUpdated;

	/// <summary>Asks the server's event desk (link to an event; coordinators make and run events).</summary>
	public Task<EventReply> EventAsync(EventRequest request)
	{
		// v2.0: the server checks an event's minimum Uplink version against this.
		request.AppVersion ??= AppUpdate.Current.Version;
		if (_link == null)
		{
			return Task.FromResult(new EventReply { Ok = false, Error = "not connected to the server - Uplink connects when it has a key (SETUP)" });
		}
		return _link.EventAsync(request);
	}

	/// <summary>Links to an event with its key and the name given to the coordinator, without an account: the server makes a login.</summary>
	public Task<(bool Ok, string Message)> LinkEventWithoutAccountAsync(string key, string name) => PostForLoginAsync("/api/event/join", key, name);

	/// <summary>Becomes an event coordinator with a coordinator key, without an account: the server makes one.</summary>
	public Task<(bool Ok, string Message)> ClaimCoordinatorWithoutAccountAsync(string key, string name, string? passphrase = null) => PostForLoginAsync("/api/coordinator/claim", key, name, passphrase);

	private async Task<(bool Ok, string Message)> PostForLoginAsync(string path, string key, string name, string? passphrase = null)
	{
		string? web = ServerWebAddress;
		if (web == null)
		{
			return (false, "This Uplink has no server set up - download it from your server's page, or set the server under SETUP.");
		}
		EventJoinAnswer? answer;
		try
		{
			using System.Net.Http.HttpClient http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(15) };
			using System.Net.Http.HttpResponseMessage response = await http.PostAsync(web + path,
				new System.Net.Http.ByteArrayContent(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new EventJoinRequest { Key = key, Name = name, Passphrase = passphrase, AppVersion = AppUpdate.Current.Version }, PartyJson.Options))
				{
					Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json") }
				}).ConfigureAwait(continueOnCapturedContext: true);
			answer = PartyJson.Read<EventJoinAnswer>(await response.Content.ReadAsByteArrayAsync().ConfigureAwait(continueOnCapturedContext: true));
		}
		catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException)
		{
			return (false, "Could not reach the server: " + ex.Message);
		}
		if (answer == null || !answer.Ok || answer.Pairing == null)
		{
			return (false, answer?.Error ?? "The server did not answer.");
		}
		Pairing = answer.Pairing;
		await Connect().ConfigureAwait(continueOnCapturedContext: true);
		return (true, answer.Detail ?? "Done.");
	}

	/// <summary>The live link is being opened (or re-opened).</summary>
	public bool LinkConnecting { get; private set; }

	/// <summary>The server's name for people ("Interstellar Core").</summary>
	public string CoreDisplayName => ConnectPolicy.CoreName(_link?.Where.Label ?? (FixedCores.Count > 0 ? FixedCores[0].Label : null));

	/// <summary>The live link's address: the server this build is locked to, or the one set on SETUP.</summary>
	public (string Host, int Port) LiveEndpoint =>
		FixedCores.Count > 0 ? (FixedCores[0].Host, FixedCores[0].Port)
		: (string.IsNullOrWhiteSpace(Host) ? "127.0.0.1" : Host.Trim(), int.TryParse(Port, NumberStyles.Integer, CultureInfo.InvariantCulture, out int p) && p > 0 && p < 65536 ? p : 1883);

	/// <summary>
	/// Opens the live link with the saved login if it is down, whatever the racer mode, and waits up to
	/// <paramref name="waitSeconds"/> for it. True once connected.
	/// </summary>
	public async Task<bool> EnsureConnectedAsync(double waitSeconds = 10.0)
	{
		if (IsConnected) return true;
		if (!HasKey && Pairing.Trim().Length == 0) return false;
		if (_link == null || IsRejected) await ConnectCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
		for (int i = 0; i < waitSeconds * 4 && !IsConnected; i++) await Task.Delay(250).ConfigureAwait(continueOnCapturedContext: true);
		return IsConnected;
	}

	public void Offer(PositionUpdate update)
	{
		if (TransponderLocked)
		{
			// A transponder event: no positions leave this PC. A position read at all means r_DisplayInfo is on the game screen.
			_displayInfoSeenUtc = DateTime.UtcNow;
			return;
		}
		_link?.Offer(update);
	}

	/// <summary>The linked transponder event from its ready check until it is over, or null.</summary>
	public LinkedEvent? TransponderEvent => EventDesk?.Linked.FirstOrDefault(l => l.Mode == EventModes.Transponder && l.Phase is EventPhases.ReadyCheck or EventPhases.Started or EventPhases.Stopped);

	/// <summary>
	/// The event that locks the panels and their settings now (its name), or null: from "I'm ready" until ready is
	/// turned off or this driver's run is done. Nothing on the game can be switched or moved in that time.
	/// </summary>
	public string? ConfigLockedBy =>
		!IsConnected || Run?.State is "Finished" or "DidNotStart" or "Withdrawn" or "Dead" or "Stranded" ? null
		: EventDesk?.Linked.FirstOrDefault(l => l.Ready && l.Phase is EventPhases.ReadyCheck or EventPhases.Started)?.EventName;

	/// <summary>The linked event (any mode) from its ready check until it is over: its panel rules apply to this screen.</summary>
	public LinkedEvent? EventInForce => !IsConnected ? null : EventDesk?.Linked.FirstOrDefault(l => l.Phase is EventPhases.ReadyCheck or EventPhases.Started or EventPhases.Stopped);

	/// <summary>
	/// What the events in force allow for a panel right now, and which event sets it (the strictest wins): the linked race
	/// event from its ready check until it is over, and an Industry event your team is in while it stages or runs.
	/// </summary>
	public (string Rule, string? By) PanelRule(string id)
	{
		string rule = EventPanels.Any;
		string? by = null;
		void Take(string r, string name)
		{
			string was = rule;
			rule = EventPanels.Strictest(rule, r);
			if (rule != was) by = name;
		}
		if (EventInForce is { } ev)
		{
			Take(EventPanels.RuleFor(ev.PanelRules, ev.HiddenPanels, ev.Mode, id), ev.EventName);
			if (EventPanels.Owner(id) == "rallycards" && !ev.RallyCards) Take(EventPanels.None, ev.EventName);
		}
		if (IsConnected && EventDesk?.Industry is { } industry)
			foreach (var v in industry.Where(v => v.MyTeamId != null && v.Event.Phase is IndustryPhases.Staging or IndustryPhases.Running))
				Take(EventPanels.RuleFor(v.Event.PanelRules, null, EventModes.Full, id), v.Event.Code + " " + v.Event.Name);
		return (rule, by);
	}

	/// <summary>
	/// The event that keeps this panel off the game right now (its name), or null. "In the App Only" panels aren't blocked:
	/// they move into the app (<see cref="PanelPlaces.Effective"/>) - except ones that can only be drawn over the game.
	/// </summary>
	public string? PanelBlockedBy(string id)
	{
		var (rule, by) = PanelRule(id);
		if (rule == EventPanels.None) return by;
		if (rule == EventPanels.AppOnly && PanelPlaces.GameOnly(id)) return by;
		return null;
	}

	/// <summary>
	/// In a transponder event Co-Driver shows only STANDBY/GO and the race clock, sends no positions, and tells race control
	/// whether r_DisplayInfo is showing over the game (the event is self-navigated).
	/// </summary>
	public bool TransponderLocked => IsConnected && TransponderEvent != null;

	private DateTime _displayInfoSeenUtc;
	private bool? _sentShowing;
	private bool? _sentWatching;
	private DateTime _sentWatchUtc;

	/// <summary>r_DisplayInfo was read on the game screen in the last 3 seconds.</summary>
	public bool DisplayInfoShowing => DateTime.UtcNow - _displayInfoSeenUtc < TimeSpan.FromSeconds(3);

	/// <summary>Once a second: tells race control when r_DisplayInfo appears or goes, or the screen check stops (and every 20 s anyway).</summary>
	public void TransponderTick(bool readerRunning)
	{
		if (!TransponderLocked || TransponderEvent is not { } linked)
		{
			_sentShowing = null;
			_sentWatching = null;
			return;
		}
		bool showing = readerRunning && DisplayInfoShowing;
		DateTime now = DateTime.UtcNow;
		if (showing == _sentShowing && readerRunning == _sentWatching && now - _sentWatchUtc < TimeSpan.FromSeconds(20)) return;
		_sentShowing = showing;
		_sentWatching = readerRunning;
		_sentWatchUtc = now;
		_ = EventAsync(new EventRequest { Action = EventRequest.Watch, EventId = linked.EventId, On = showing, Watching = readerRunning });
	}

	public Task WatchPartitionsAsync(bool watching)
	{
		_watching = watching;
		return _link?.WatchPartitionsAsync(_watching || _navigationWatches) ?? Task.CompletedTask;
	}

	public void OfferArrival(RallyArrival arrival)
	{
		_link?.OfferArrival(arrival);
	}

	public CrewEvent? OfferCrewEvent(CrewEvent change)
	{
		return _link?.OfferCrewEvent(change);
	}

	public Task<string?> PingRadarAsync(IReadOnlyList<double> look)
	{
		return _link?.PingRadarAsync(look) ?? Task.FromResult<string>(null);
	}

	public Task ConfirmTeamReadyAsync()
	{
		return ConfirmReadyCommand.ExecuteAsync(null);
	}

	public Task WatchForNavigationAsync(bool watching)
	{
		if (_navigationWatches == watching)
		{
			return Task.CompletedTask;
		}
		_navigationWatches = watching;
		return _link?.WatchPartitionsAsync(_watching || _navigationWatches) ?? Task.CompletedTask;
	}

	public IReadOnlyDictionary<string, string> LobbyMemberNames()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		PartitionAssignment partitionAssignment = _link?.Membership;
		if ((object)partitionAssignment == null)
		{
			return dictionary;
		}
		foreach (LobbyDescriptor item in partitionAssignment.Lobbies.Concat(partitionAssignment.Joined))
		{
			foreach (LobbyMember member in item.Members)
			{
				string displayName = member.DisplayName;
				string text = ((displayName != null && displayName.Length > 0) ? displayName : member.RsiHandle);
				if (text != null && text.Length > 0)
				{
					dictionary[member.Uuid] = text;
				}
			}
		}
		return dictionary;
	}

	public Task<OperatorResult> AskAsync(OperatorCommand command)
	{
		return _link?.AskAsync(command) ?? Task.FromResult(new OperatorResult
		{
			Ok = false,
			Error = "this panel is not connected to a Core"
		});
	}

	public Task<ReplayLibrary?> AskReplaysAsync()
	{
		return _link?.AskReplaysAsync() ?? Task.FromResult<ReplayLibrary>(null);
	}

	public Task<TrackSegment?> GetReplayTrackAsync(TrackRequest request, CancellationToken token)
	{
		return _link?.GetReplayTrackAsync(request, token) ?? Task.FromResult<TrackSegment>(null);
	}

	public Task<(byte[]? Package, string Revision, string? Error)> FetchMapAsync(Guid mapId, string revision, string lobby, CancellationToken token)
	{
		return _link?.FetchMapAsync(mapId, revision, lobby, token) ?? Task.FromResult<(byte[], string, string)>((null, "", "not connected to a Core"));
	}

	public Task<MapUploadAnswer> ShareMapAsync(byte[] package, string lobby)
	{
		return _link?.ShareMapAsync(package, lobby) ?? Task.FromResult(NotConnected());
	}

	public Task<MapUploadAnswer> UnshareMapAsync(Guid mapId, string lobby)
	{
		return _link?.UnshareMapAsync(mapId, lobby) ?? Task.FromResult(NotConnected());
	}

	private static MapUploadAnswer NotConnected()
	{
		return new MapUploadAnswer
		{
			RequestId = "",
			UploadId = "",
			Error = "not connected to a Core"
		};
	}

	public CoreLinkViewModel(Func<string> runsRoot, ClockOptions? clock = null)
	{
		_runsRoot = runsRoot;
		LobbyControl = new LobbyControlViewModel(AskAsync);
		_clock = new SynchronisedClock(clock ?? new ClockOptions());
		Time = _clock;
		_clock.StatusChanged += (ClockStatus status) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				ClockText = status.ToString();
				ClockIsBad = status.Health == ClockHealth.Unsynchronised;
			});
		};
		_clock.Start();
	}

	private void Describe()
	{
		HasKey = StoredPairing.Length > 0;
		PairedAs = ((HasKey && RacerCredential.TryParsePairingString(StoredPairing, out RacerCredential credential, out string _)) ? credential.Uuid : "");
	}

	[RelayCommand]
	private void ForgetKey()
	{
		StoredPairing = "";
		Pairing = "";
		Remember?.Invoke();
		Report("The stored key is gone from this machine. Paste it again to connect after a restart.", bad: false);
	}

	public void DropEngineWish()
	{
		EngineWish = false;
		_refusedGeneration = _raceGeneration;
	}

	[RelayCommand]
	private async Task Connect()
	{
		await DisconnectAsync().ConfigureAwait(continueOnCapturedContext: true);
		string text = ((Pairing.Trim().Length > 0) ? Pairing.Trim() : StoredPairing);
		if (text.Length == 0)
		{
			Report("There is no key here. Paste the pairing string the organiser gave you.", bad: true);
			return;
		}
		if (!RacerCredential.TryParsePairingString(text, out RacerCredential credential, out string error))
		{
			Report("That pairing string is not usable: " + error, bad: true);
			return;
		}
		if (FixedCores.Count <= 0)
		{
			string text2 = Fingerprint.Trim();
			if (text2 != null && text2.Length > 0)
			{
				string text3 = TlsTrust.Normalise(text2);
				if (text3 == null)
				{
					Report("That fingerprint is not a SHA-256 one - it should be 64 hex characters.", bad: true);
					return;
				}
				credential = credential.WithFingerprint(text3);
			}
			else
			{
				string fingerprint = credential.Fingerprint;
				if (fingerprint != null && fingerprint.Length > 0)
				{
					Fingerprint = fingerprint;
				}
			}
		}
		StoredPairing = credential.Uuid + ":" + credential.Key;
		Pairing = "";
		_link = new RacerLink(new LinkOptions
		{
			Credential = credential,
			Host = (string.IsNullOrWhiteSpace(Host) ? "127.0.0.1" : Host.Trim()),
			Port = ((int.TryParse(Port, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0 && result < 65536) ? result : 1883),
			Cores = ((FixedCores.Count > 0) ? FixedCores : null),
			DisplayName = Environment.MachineName,
			Clock = _clock,
			RunsRoot = _runsRoot(),
			OfferAll = OfferRuns
		});
		_link.StateChanged += (LinkState state) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				OnLinkState(state);
			});
		};
		_link.LiveRateChanged += (double hz) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				ShowLiveRate();
			});
		};
		_link.ReportingChanged += (ReportingPolicy policy) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				ShowLiveRate();
			});
		};
		_link.PartyChanged += (PartyState state) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				Party = state;
				PartyReceivedUtc = DateTime.UtcNow;
				if (state.InParty) PartyMemory.Remember(true);
				else if (IsConnected) PartyMemory.Remember(false);
				PartyUpdated?.Invoke();
			});
		};
		_link.RunChanged += (RacerRun run) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				Run = run;
				RunReceivedUtc = DateTime.UtcNow;
				RunUpdated?.Invoke();
			});
		};
		_link.EventDeskChanged += (EventDeskState desk) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				EventDesk = desk;
				EventDeskUpdated?.Invoke();
			});
		};
		_link.PartyPositions += (PositionFrame frame) =>
		{
			PartyFrame?.Invoke(frame);
		};
		_link.PlaceChanged += (RacerPlace place) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				Place = place;
				PlaceReceivedUtc = DateTime.UtcNow;
			});
		};
		_link.RaceChanged += (RaceState race) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				OnRace(race);
			});
		};
		_link.ControlReceived += (RacerControl control) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				OnControl(control);
			});
		};
		_link.RunServed += (string run, long samples) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				Report($"Handed over {samples} samples of {((run.Length == 0) ? "a range" : run)}.", bad: false);
			});
		};
		_link.FrameReceived += (string partition, PositionFrame frame) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				FrameReceived?.Invoke(partition, frame);
			});
		};
		_link.MembershipChanged += (PartitionAssignment assignment) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				CoreLinkViewModel coreLinkViewModel = this;
				string rsiHandle = assignment.RsiHandle;
				string signedInAs;
				if (rsiHandle == null || rsiHandle.Length <= 0)
				{
					string displayName = assignment.DisplayName;
					signedInAs = ((displayName != null && displayName.Length > 0) ? displayName : "");
				}
				else
				{
					signedInAs = rsiHandle;
				}
				coreLinkViewModel.SignedInAs = signedInAs;
				EventMatch = assignment.EventMatch ?? "";
				CoreVersion = assignment.CoreVersion ?? "";
				LobbyControl.Apply(assignment);
				MembershipChanged?.Invoke(assignment);
			});
		};
		_link.NoticeReceived += (RacerNotice notice) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				if (notice.Text.StartsWith("STANDBY", StringComparison.Ordinal)) LastStandbyUtc = DateTime.UtcNow;
				OnNotice(notice);
				if ((object)_link?.Brief != null)
				{
					RallyNotice?.Invoke(notice);
				}
			});
		};
		_link.BriefChanged += (RallyBrief? _) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				RallyChanged?.Invoke();
			});
		};
		_link.CrewChanged += (TeamCrew? _) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				RallyChanged?.Invoke();
			});
		};
		_link.CrewAnswered += (CrewAck ack) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				CrewAnswered?.Invoke(ack);
			});
		};
		_link.ArrivalAnswered += (ArrivalAck ack) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				ArrivalAnswered?.Invoke(ack);
			});
		};
		_link.RadarAnswered += (RadarResult obj) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				RadarAnswered?.Invoke(obj);
			});
		};
		_link.HandoffReceived += (CoreHandoff handoff) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				OnHandoff(handoff);
			});
		};
		_link.CoreMapsChanged += (IReadOnlyList<MapSummary> maps) =>
		{
			CoreMapsChanged?.Invoke(maps);
		};
		if (_watching || _navigationWatches)
		{
			_link.WatchPartitionsAsync(watching: true);
		}
		TransportText = _link.Tls.Describe();
		IsUnpinned = _link.Tls.Enabled && !_link.Tls.IsPinned;
		_link.Start();
		Remember?.Invoke();
		Report("Connecting to " + Named(_link.Where) + "…", bad: false);
	}

	public static string Named(CoreAddress core)
	{
		string text = core.Host + ":" + core.Port.ToString(CultureInfo.InvariantCulture);
		string label = core.Label;
		if (label == null || label.Length <= 0)
		{
			return text;
		}
		return label + " (" + text + ")";
	}

	private void ShowLiveRate()
	{
		if (_link == null)
		{
			LiveRateText = "";
			return;
		}
		string liveRateText;
		if (_link.Reporting.Mode != ReportingMode.Aligned)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(40, 1, invariantCulture);
			handler.AppendLiteral("publishing live at ");
			handler.AppendFormatted(_link.LiveHz, "0.##");
			handler.AppendLiteral(" Hz (set by the Core)");
			liveRateText = string.Create(invariantCulture, ref handler);
		}
		else
		{
			liveRateText = $"publishing on the clock, every {_link.Reporting.IntervalSeconds} s (set by the Core)";
		}
		LiveRateText = liveRateText;
	}

	[RelayCommand]
	private Task Disconnect()
	{
		return DisconnectAsync();
	}

	private async Task DisconnectAsync()
	{
		if (_link != null)
		{
			await _link.DisposeAsync().ConfigureAwait(continueOnCapturedContext: true);
			_link = null;
		}
		IsConnected = false;
		IsRejected = false;
		LinkText = "Not connected";
		LinkConnecting = false;
		Phase = "no race";
		PhaseDetail = "connect to a Core to take part";
		Countdown = "";
		IsCountingDown = false;
		CanConfirmReady = false;
		HasConfirmedReady = false;
		IsAwaitingYou = false;
		RaceMapId = null;
		OfferedRuns = 0;
		_heldControl = null;
		SignedInAs = "";
		CoreVersion = "";
		Intent = RaceRecordingIntent.Stop;
	}

	private void OnLinkState(LinkState state)
	{
		IsConnected = state == LinkState.Connected;
		IsRejected = state == LinkState.Rejected;
		RacerLink link = _link;
		// v1.1: people see "Connected to Interstellar Core"; the address is under Settings ▸ Server ▸ Details.
		string? label = link?.Where.Label ?? (FixedCores.Count > 0 ? FixedCores[0].Label : null);
		LinkText = ConnectPolicy.LinkLine(label, state == LinkState.Connected, state == LinkState.Connecting, state == LinkState.Rejected);
		LinkConnecting = state == LinkState.Connecting;
		if (state == LinkState.Connected)
		{
			OfferedRuns = CountOffered();
			RaceState raceState = _link?.Race;
			if ((object)raceState != null)
			{
				OnRace(raceState);
			}
			RacerControl heldControl = _heldControl;
			if ((object)heldControl != null)
			{
				_heldControl = null;
				OnControl(heldControl);
			}
		}
		if ((state == LinkState.Disconnected || state == LinkState.Rejected) ? true : false)
		{
			Intent = RaceRecordingIntent.Stop;
			_heldControl = null;
			LobbyControl.ForgetInstructions();
		}
	}

	private int CountOffered()
	{
		if (!OfferRuns)
		{
			return 0;
		}
		try
		{
			return RunLayout.RunIds(_runsRoot(), RunVisibility.Public).Count;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return 0;
		}
	}

	private void OnControl(RacerControl control)
	{
		if (!IsConnected)
		{
			_heldControl = control;
			return;
		}
		string container = control.Container;
		if (container != null && container.Length > 0)
		{
			RaceContainer = container;
		}
		CaptureWish fromOperator = _fromOperator;
		bool engineWish = EngineWish;
		_fromOperator = RaceRecordingRule.Apply(_fromOperator, control, _clock.UtcNow);
		EngineWish = RaceRecordingRule.ApplyEngine(EngineWish, control, _clock.UtcNow);
		RecomputeWish();
		if (EngineWish != engineWish)
		{
			Report(EngineWish ? "The Core armed you: the OCR engine is starting, but nothing is being recorded or published." : "The Core disarmed you.", bad: false);
			return;
		}
		Report((_fromOperator == fromOperator) ? $"The Core sent {control.Command}." : $"The Core asked for: {_fromOperator}.", bad: false);
	}

	private void RecomputeWish()
	{
		RaceState raceState = _link?.Race;
		CaptureWish captureWish = (((object)raceState != null) ? RaceRecordingRule.WishForRace(raceState, IsConnected, HasConfirmedReady, _clock.UtcNow) : CaptureWish.Nothing);
		if (!IsConnected)
		{
			_fromOperator = CaptureWish.Nothing;
			EngineWish = false;
			_raceWantsEngine = false;
		}
		Wish = captureWish.Or(_fromOperator);
	}

	private void OnRace(RaceState race)
	{
		Phase = race.Phase.ToString().ToUpperInvariant();
		IsCountingDown = race.Phase == RacePhase.CountingDown;
		bool flag = race.AwaitingReady.Contains(_link?.Uuid ?? "", StringComparer.Ordinal);
		CanConfirmReady = RacePhases.CollectsReadiness(race);
		HasConfirmedReady = _link?.IsReadyForCurrentGeneration ?? false;
		IsAwaitingYou = flag && !HasConfirmedReady;
		RaceContainer = race.Container;
		RaceMapId = race.MapId;
		_raceGeneration = race.Generation;
		_raceWantsEngine = RaceRecordingRule.EngineForRace(race, IsConnected, flag, HasConfirmedReady);
		string matchName = race.MatchName;
		object matchRunId;
		if (matchName == null || matchName.Length <= 0)
		{
			matchRunId = null;
		}
		else
		{
			int round = race.Round ?? 1;
			long? startsAtUtcMicros = race.StartsAtUtcMicros;
			DateTime? startedAtUtc;
			if (startsAtUtcMicros.HasValue)
			{
				long valueOrDefault = startsAtUtcMicros.GetValueOrDefault();
				startedAtUtc = ProtocolTime.FromMicros(valueOrDefault);
			}
			else
			{
				startedAtUtc = null;
			}
			matchRunId = RunLayout.RunIdFor(matchName, round, startedAtUtc);
		}
		MatchRunId = (string?)matchRunId;
		PartitionAssignment partitionAssignment = _link?.Membership;
		LobbyDescriptor lobbyDescriptor = partitionAssignment?.Lobbies.Concat(partitionAssignment.Joined).FirstOrDefault((LobbyDescriptor l) => l.PartitionId == race.GroupId);
		RaceCollectsRuns = race.CollectsRuns || (lobbyDescriptor?.CollectRuns ?? false);
		if (RaceCollectsRuns)
		{
			string matchRunId2 = MatchRunId;
			if (matchRunId2 != null && matchRunId2.Length > 0)
			{
				_link?.MustOffer(matchRunId2);
			}
		}
		RaceChanged?.Invoke(race);
		bool flag2 = _link?.IsReadiedByOfficial ?? false;
		PhaseDetail = race.Phase switch
		{
			RacePhase.Idle => "no session", 
			RacePhase.Preparing => flag ? "the Core is waiting for you to confirm you are ready" : (flag2 ? "an official confirmed you ready - waiting for the rest of the field" : "waiting for the rest of the field"), 
			RacePhase.Armed => flag2 ? "an official confirmed you ready; the countdown may start at any moment" : "everyone is ready; the countdown may start at any moment", 
			RacePhase.CountingDown => "counting down", 
			RacePhase.Running => HasConfirmedReady ? "running - your run is being recorded" : "running, but you did not confirm ready, so nothing is recorded", 
			RacePhase.Ended => "finished", 
			_ => "", 
		};
		ApplyRaceRule(race);
	}

	private void ApplyRaceRule(RaceState race)
	{
		RecomputeWish();
	}

	[RelayCommand]
	private async Task ConfirmReady()
	{
		if (_link == null)
		{
			Report("Not connected.", bad: true);
			return;
		}
		if (!(await _link.ConfirmReadyAsync(ready: true).ConfigureAwait(continueOnCapturedContext: true)))
		{
			Report("There is no race to be ready for yet.", bad: true);
			return;
		}
		HasConfirmedReady = true;
		IsAwaitingYou = false;
		Report("Told the Core you are ready.", bad: false);
	}

	[RelayCommand]
	private async Task WithdrawReady()
	{
		if (_link != null)
		{
			await _link.ConfirmReadyAsync(ready: false, "withdrawn from the panel").ConfigureAwait(continueOnCapturedContext: true);
			HasConfirmedReady = false;
			IsAwaitingYou = CanConfirmReady;
			Report("Told the Core you are not ready.", bad: false);
		}
	}

	private void OnHandoff(CoreHandoff handoff)
	{
		if (!OffersCoreChange)
		{
			Report("An invitation to " + handoff.Target.Describe() + " arrived and was not offered: moving to another Core is not in use yet.", bad: false);
			return;
		}
		DateTime utcNow = _clock.UtcNow;
		HandoffVerdict handoffVerdict = HandoffRules.Check(handoff, utcNow, _link?.Tls.IsPinned ?? false, Where);
		if (handoffVerdict != HandoffVerdict.Offer)
		{
			Report("An invitation to " + handoff.Target.Describe() + " was not acted on: " + HandoffRules.Explain(handoffVerdict), handoffVerdict != HandoffVerdict.AlreadyThere);
			return;
		}
		if (_refused.TryGetValue(Key(handoff.Target), out var value) && utcNow < value)
		{
			Report(handoff.Target.Describe() + " is asking again; the last attempt failed, so this one is not being offered on the HUD.", bad: false);
			return;
		}
		_handoff = handoff;
		HasHandoff = true;
		HandoffText = HandoffRules.Describe(handoff);
		Report(HandoffText, bad: false);
	}

	private static string Key(CoreAddress address)
	{
		return address.Host + ":" + address.Port.ToString(CultureInfo.InvariantCulture);
	}

	[RelayCommand]
	private async Task AcceptHandoff()
	{
		CoreHandoff handoff = _handoff;
		if ((object)handoff != null)
		{
			HandoffVerdict handoffVerdict = HandoffRules.Check(handoff, _clock.UtcNow, _link?.Tls.IsPinned ?? false, Where);
			if (handoffVerdict != HandoffVerdict.Offer)
			{
				Dismiss();
				Report("Too late: " + HandoffRules.Explain(handoffVerdict), bad: true);
			}
			else
			{
				Dismiss();
				await SwitchToAsync(handoff.Target, handoff.ReturnTo).ConfigureAwait(continueOnCapturedContext: true);
			}
		}
	}

	[RelayCommand]
	private void DeclineHandoff()
	{
		CoreHandoff handoff = _handoff;
		if ((object)handoff != null)
		{
			_refused[Key(handoff.Target)] = _clock.UtcNow + HandoffRules.Cooldown;
		}
		Dismiss();
		Report("Stayed where you are.", bad: false);
	}

	private void Dismiss()
	{
		_handoff = null;
		HasHandoff = false;
		HandoffText = "";
	}

	public async Task SwitchToAsync(CoreAddress target, CoreAddress? returnTo)
	{
		if (HandoffRules.IsUsable(target))
		{
			if ((object)returnTo != null && HandoffRules.IsUsable(returnTo))
			{
				HomeHost = returnTo.Host;
				HomePort = returnTo.Port.ToString(CultureInfo.InvariantCulture);
				HomeFingerprint = returnTo.Fingerprint ?? "";
			}
			await DisconnectAsync().ConfigureAwait(continueOnCapturedContext: true);
			Host = target.Host;
			Port = target.Port.ToString(CultureInfo.InvariantCulture);
			Fingerprint = target.Fingerprint ?? "";
			Remember?.Invoke();
			Report("Joining " + target.Describe() + "...", bad: false);
			await ConnectCommand.ExecuteAsync(null).ConfigureAwait(continueOnCapturedContext: true);
		}
	}

	[RelayCommand]
	private async Task GoHome()
	{
		string homeHost = HomeHost;
		if (homeHost == null || homeHost.Length <= 0)
		{
			Report("Nowhere recorded to go back to.", bad: true);
			return;
		}
		CoreLinkViewModel coreLinkViewModel = this;
		string homeFingerprint = HomeFingerprint;
		CoreAddress coreAddress = new CoreAddress
		{
			Host = HomeHost,
			Port = (int.TryParse(HomePort, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 1883),
			Fingerprint = ((homeFingerprint != null && homeFingerprint.Length > 0) ? homeFingerprint : null)
		};
		await coreLinkViewModel.SwitchToAsync(coreAddress, null).ConfigureAwait(continueOnCapturedContext: true);
	}

	private void OnNotice(RacerNotice notice)
	{
		_notice = notice;
		_noticeArrived = _clock.UtcNow;
		HasNoticeToAnswer = notice.RequiresAcknowledgement;
		NoticeText = notice.Text;
		string message = "The Core says: " + notice.Text;
		NoticeKind kind = notice.Kind;
		bool bad = (uint)(kind - 1) <= 1u;
		Report(message, bad);
	}

	public NoticeReadout NoticeReadout(string answerKey)
	{
		return NoticePrompts.For(_notice, _noticeArrived, _clock.UtcNow, answerKey);
	}

	[RelayCommand]
	private async Task AcknowledgeNotice()
	{
		if (_link != null && (object)_notice != null && await _link.AnswerNoticeAsync(_notice.NoticeId, AckState.Acknowledged).ConfigureAwait(continueOnCapturedContext: true))
		{
			HasNoticeToAnswer = false;
			_notice = _notice with
			{
				RequiresAcknowledgement = false
			};
			_noticeArrived = _clock.UtcNow;
			Report("Acknowledged.", bad: false);
		}
	}

	[RelayCommand]
	private async Task RefreshCatalogue()
	{
		if (_link == null)
		{
			Report("Not connected.", bad: true);
			return;
		}
		await _link.PublishCatalogueAsync().ConfigureAwait(continueOnCapturedContext: true);
		OfferedRuns = CountOffered();
		Report($"Offered {OfferedRuns} run(s) to the Core.", bad: false);
	}

	public void OfferCatalogue()
	{
		RacerLink link = _link;
		if (link == null)
		{
			return;
		}
		Task.Run(async () =>
		{
			try
			{
				await link.PublishCatalogueAsync().ConfigureAwait(continueOnCapturedContext: false);
				Dispatcher.UIThread.Post(() =>
				{
					OfferedRuns = CountOffered();
				});
			}
			catch (Exception)
			{
			}
		});
	}

	public void Refresh()
	{
		RaceState raceState = _link?.Race;
		if ((object)raceState != null)
		{
			Countdown = CountdownOf(raceState, _clock.UtcNow);
			long? startsAtUtcMicros = raceState.StartsAtUtcMicros;
			TimeSpan? countdownRemaining;
			if (startsAtUtcMicros.HasValue)
			{
				long valueOrDefault = startsAtUtcMicros.GetValueOrDefault();
				countdownRemaining = ProtocolTime.FromMicros(valueOrDefault) - _clock.UtcNow;
			}
			else
			{
				countdownRemaining = null;
			}
			CountdownRemaining = countdownRemaining;
			HasConfirmedReady = _link.IsReadyForCurrentGeneration;
			RacePhaseNow = raceState.Phase;
			startsAtUtcMicros = raceState.StartsAtUtcMicros;
			DateTime? raceStartUtc;
			if (startsAtUtcMicros.HasValue)
			{
				long valueOrDefault2 = startsAtUtcMicros.GetValueOrDefault();
				raceStartUtc = ProtocolTime.FromMicros(valueOrDefault2);
			}
			else
			{
				raceStartUtc = null;
			}
			RaceStartUtc = raceStartUtc;
			ApplyRaceRule(raceState);
		}
		else
		{
			Countdown = "";
			CountdownRemaining = null;
			RacePhaseNow = null;
			RaceStartUtc = null;
		}
	}

	public static string CountdownOf(RaceState race, DateTime nowUtc)
	{
		if (race.Phase == RacePhase.CountingDown)
		{
			long? startsAtUtcMicros = race.StartsAtUtcMicros;
			if (startsAtUtcMicros.HasValue)
			{
				long valueOrDefault = startsAtUtcMicros.GetValueOrDefault();
				return SoloRace.Countdown(ProtocolTime.FromMicros(valueOrDefault) - nowUtc);
			}
		}
		return "";
	}

	private void Report(string message, bool bad)
	{
		Status = message;
		StatusIsBad = bad;
	}

	public async ValueTask DisposeAsync()
	{
		await DisconnectAsync().ConfigureAwait(continueOnCapturedContext: false);
		_clock.Dispose();
	}
}
