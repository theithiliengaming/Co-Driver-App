using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class RallyViewModel : ObservableObject
{
	private readonly IRallySource _source;

	private readonly Func<IReadOnlyList<double>?> _look;

	private readonly Func<DateTime> _now;

	private readonly Dictionary<string, (string PlaceId, string State, int? HiddenOrder)> _arrivals = new Dictionary<string, (string, string, int?)>(StringComparer.Ordinal);

	private DateTime _lastPing = DateTime.MinValue;

	[ObservableProperty]
	private bool _hasRally;

	[ObservableProperty]
	private string _raceName = "";

	[ObservableProperty]
	private string _teamName = "";

	[ObservableProperty]
	private string _roleText = "";

	[ObservableProperty]
	private string _serverText = "";

	[ObservableProperty]
	private string _sessionLine = "";

	[ObservableProperty]
	private string _sessionClock = "";

	[ObservableProperty]
	private string _teamReadyText = "";

	[ObservableProperty]
	private bool _teamIsReady;

	[ObservableProperty]
	private bool _isOut;

	[ObservableProperty]
	private string _outText = "";

	[ObservableProperty]
	private IReadOnlyList<CourseRow> _course = Array.Empty<CourseRow>();

	[ObservableProperty]
	private string _nextPlace = "";

	[ObservableProperty]
	private IReadOnlyList<CrewVehicleRow> _vehicles = Array.Empty<CrewVehicleRow>();

	[ObservableProperty]
	private IReadOnlyList<string> _driverChoices = Array.Empty<string>();

	[ObservableProperty]
	private string? _chosenDriver;

	[ObservableProperty]
	private IReadOnlyList<string> _dnfChoices = new _003C_003Ez__ReadOnlySingleElementList<string>("the whole team");

	[ObservableProperty]
	private string? _chosenDnf = "the whole team";

	[ObservableProperty]
	private string _dnfNote = "";

	[ObservableProperty]
	private IReadOnlyList<string> _vehicleChoices = Array.Empty<string>();

	[ObservableProperty]
	private string? _chosenVehicle;

	[ObservableProperty]
	private string _crewAnswer = "";

	[ObservableProperty]
	private bool _crewAnswerBad;

	[ObservableProperty]
	private IReadOnlyList<RallyRequestType> _requestTypes = Array.Empty<RallyRequestType>();

	[ObservableProperty]
	private RallyRequestType? _chosenRequest;

	[ObservableProperty]
	private string _requestNote = "";

	[ObservableProperty]
	private bool _hasQuickRequest;

	[ObservableProperty]
	private string _quickRequestName = "";

	[ObservableProperty]
	private string _sayText = "";

	[ObservableProperty]
	private string _radarText = "";

	[ObservableProperty]
	private IReadOnlyList<RadarRow> _radar = Array.Empty<RadarRow>();

	public static readonly TimeSpan RequestLineLifetime = TimeSpan.FromMinutes(15L);

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? clearRequestsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? confirmTeamReadyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? tellDriverCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? reportDnfCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? boardCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? raiseCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? raiseQuickCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? sayCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? pingCommand;

	public ObservableCollection<FeedRow> Requests { get; } = new ObservableCollection<FeedRow>();

	public ObservableCollection<FeedRow> Team { get; } = new ObservableCollection<FeedRow>();

	private RallyRequestType? Quick => _source.Brief?.RequestTypes.FirstOrDefault((RallyRequestType t) => t.Quick);

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasRally
	{
		get
		{
			return _hasRally;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasRally, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasRally);
				_hasRally = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasRally);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RaceName
	{
		get
		{
			return _raceName;
		}
		[MemberNotNull("_raceName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_raceName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceName);
				_raceName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TeamName
	{
		get
		{
			return _teamName;
		}
		[MemberNotNull("_teamName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_teamName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TeamName);
				_teamName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TeamName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RoleText
	{
		get
		{
			return _roleText;
		}
		[MemberNotNull("_roleText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_roleText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RoleText);
				_roleText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RoleText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ServerText
	{
		get
		{
			return _serverText;
		}
		[MemberNotNull("_serverText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_serverText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ServerText);
				_serverText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ServerText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SessionLine
	{
		get
		{
			return _sessionLine;
		}
		[MemberNotNull("_sessionLine")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sessionLine, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SessionLine);
				_sessionLine = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SessionLine);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SessionClock
	{
		get
		{
			return _sessionClock;
		}
		[MemberNotNull("_sessionClock")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sessionClock, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SessionClock);
				_sessionClock = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SessionClock);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TeamReadyText
	{
		get
		{
			return _teamReadyText;
		}
		[MemberNotNull("_teamReadyText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_teamReadyText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TeamReadyText);
				_teamReadyText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TeamReadyText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool TeamIsReady
	{
		get
		{
			return _teamIsReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_teamIsReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TeamIsReady);
				_teamIsReady = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TeamIsReady);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOut
	{
		get
		{
			return _isOut;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isOut, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOut);
				_isOut = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOut);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OutText
	{
		get
		{
			return _outText;
		}
		[MemberNotNull("_outText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_outText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OutText);
				_outText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OutText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<CourseRow> Course
	{
		get
		{
			return _course;
		}
		[MemberNotNull("_course")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<CourseRow>>.Default.Equals(_course, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Course);
				_course = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Course);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NextPlace
	{
		get
		{
			return _nextPlace;
		}
		[MemberNotNull("_nextPlace")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_nextPlace, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NextPlace);
				_nextPlace = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NextPlace);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<CrewVehicleRow> Vehicles
	{
		get
		{
			return _vehicles;
		}
		[MemberNotNull("_vehicles")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<CrewVehicleRow>>.Default.Equals(_vehicles, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Vehicles);
				_vehicles = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Vehicles);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<string> DriverChoices
	{
		get
		{
			return _driverChoices;
		}
		[MemberNotNull("_driverChoices")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<string>>.Default.Equals(_driverChoices, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DriverChoices);
				_driverChoices = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DriverChoices);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ChosenDriver
	{
		get
		{
			return _chosenDriver;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_chosenDriver, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenDriver);
				_chosenDriver = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenDriver);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<string> DnfChoices
	{
		get
		{
			return _dnfChoices;
		}
		[MemberNotNull("_dnfChoices")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<string>>.Default.Equals(_dnfChoices, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DnfChoices);
				_dnfChoices = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DnfChoices);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ChosenDnf
	{
		get
		{
			return _chosenDnf;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_chosenDnf, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenDnf);
				_chosenDnf = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenDnf);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DnfNote
	{
		get
		{
			return _dnfNote;
		}
		[MemberNotNull("_dnfNote")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_dnfNote, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DnfNote);
				_dnfNote = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DnfNote);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<string> VehicleChoices
	{
		get
		{
			return _vehicleChoices;
		}
		[MemberNotNull("_vehicleChoices")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<string>>.Default.Equals(_vehicleChoices, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VehicleChoices);
				_vehicleChoices = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VehicleChoices);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ChosenVehicle
	{
		get
		{
			return _chosenVehicle;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_chosenVehicle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenVehicle);
				_chosenVehicle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenVehicle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CrewAnswer
	{
		get
		{
			return _crewAnswer;
		}
		[MemberNotNull("_crewAnswer")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_crewAnswer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CrewAnswer);
				_crewAnswer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CrewAnswer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CrewAnswerBad
	{
		get
		{
			return _crewAnswerBad;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_crewAnswerBad, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CrewAnswerBad);
				_crewAnswerBad = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CrewAnswerBad);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<RallyRequestType> RequestTypes
	{
		get
		{
			return _requestTypes;
		}
		[MemberNotNull("_requestTypes")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<RallyRequestType>>.Default.Equals(_requestTypes, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RequestTypes);
				_requestTypes = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RequestTypes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public RallyRequestType? ChosenRequest
	{
		get
		{
			return _chosenRequest;
		}
		set
		{
			if (!EqualityComparer<RallyRequestType>.Default.Equals(_chosenRequest, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenRequest);
				_chosenRequest = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenRequest);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RequestNote
	{
		get
		{
			return _requestNote;
		}
		[MemberNotNull("_requestNote")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_requestNote, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RequestNote);
				_requestNote = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RequestNote);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasQuickRequest
	{
		get
		{
			return _hasQuickRequest;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasQuickRequest, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasQuickRequest);
				_hasQuickRequest = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasQuickRequest);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string QuickRequestName
	{
		get
		{
			return _quickRequestName;
		}
		[MemberNotNull("_quickRequestName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_quickRequestName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.QuickRequestName);
				_quickRequestName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.QuickRequestName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SayText
	{
		get
		{
			return _sayText;
		}
		[MemberNotNull("_sayText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sayText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SayText);
				_sayText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SayText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RadarText
	{
		get
		{
			return _radarText;
		}
		[MemberNotNull("_radarText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_radarText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RadarText);
				_radarText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RadarText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<RadarRow> Radar
	{
		get
		{
			return _radar;
		}
		[MemberNotNull("_radar")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<RadarRow>>.Default.Equals(_radar, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Radar);
				_radar = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Radar);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ClearRequestsCommand => clearRequestsCommand ?? (clearRequestsCommand = new RelayCommand(ClearRequests));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ConfirmTeamReadyCommand => confirmTeamReadyCommand ?? (confirmTeamReadyCommand = new AsyncRelayCommand(ConfirmTeamReady));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand TellDriverCommand => tellDriverCommand ?? (tellDriverCommand = new RelayCommand(TellDriver));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ReportDnfCommand => reportDnfCommand ?? (reportDnfCommand = new RelayCommand(ReportDnf));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand BoardCommand => boardCommand ?? (boardCommand = new RelayCommand(Board));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RaiseCommand => raiseCommand ?? (raiseCommand = new RelayCommand(Raise));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RaiseQuickCommand => raiseQuickCommand ?? (raiseQuickCommand = new RelayCommand(RaiseQuick));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SayCommand => sayCommand ?? (sayCommand = new RelayCommand(Say));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand PingCommand => pingCommand ?? (pingCommand = new AsyncRelayCommand(Ping));

	public RallyViewModel(IRallySource source, Func<IReadOnlyList<double>?> look, Func<DateTime> now)
	{
		_source = source;
		_look = look;
		_now = now;
		source.RallyChanged += Rebuild;
		source.CrewAnswered += OnCrewAnswered;
		source.ArrivalAnswered += OnArrivalAnswered;
		source.RadarAnswered += OnRadar;
		source.RallyNotice += OnNotice;
		Rebuild();
	}

	[RelayCommand]
	private void ClearRequests()
	{
		Requests.Clear();
	}

	private void Rebuild()
	{
		RallyBrief brief = _source.Brief;
		HasRally = (object)brief != null;
		if ((object)brief == null)
		{
			return;
		}
		RaceName = brief.Race;
		TeamName = brief.Team?.Name ?? "";
		RoleText = brief.Role;
		RallyBriefGroup rallyBriefGroup = brief.Group;
		string serverText;
		if ((object)rallyBriefGroup == null)
		{
			serverText = "";
		}
		else
		{
			serverText = ((rallyBriefGroup.Leaders.Count > 0) ? (rallyBriefGroup.Name + " - leader: " + string.Join(", ", rallyBriefGroup.Leaders)) : rallyBriefGroup.Name);
		}
		ServerText = serverText;
		RequestTypes = brief.RequestTypes;
		if ((object)ChosenRequest == null)
		{
			RallyRequestType rallyRequestType = (ChosenRequest = RequestTypes.FirstOrDefault((RallyRequestType t) => !t.Quick));
		}
		HasQuickRequest = (object)Quick != null;
		QuickRequestName = Quick?.Name ?? "";
		TeamCrew crew = _source.Crew;
		string me = _source.SignedInAs;
		TeamCrew teamCrew = crew;
		TeamIsReady = (object)teamCrew != null && teamCrew.Ready?.Value == true;
		TeamReadiness teamReadiness = crew?.Ready;
		object teamReadyText;
		if ((object)teamReadiness == null || !teamReadiness.Value)
		{
			TeamReadiness teamReadiness2 = crew?.Ready;
			teamReadyText = (((object)teamReadiness2 != null && !teamReadiness2.Value) ? "not confirmed - you are timed either way" : "readiness is asked during a session");
		}
		else
		{
			string text = teamReadiness.By;
			teamReadyText = ((text != null && text.Length > 0) ? ("ready - " + Handle(text) + " confirmed for the team") : "ready");
		}
		TeamReadyText = (string)teamReadyText;
		IsOut = string.Equals(crew?.Status?.State, "dnf", StringComparison.OrdinalIgnoreCase);
		string outText;
		if (!IsOut)
		{
			outText = "";
		}
		else
		{
			string teamName = TeamName;
			string text2 = crew?.Status?.Note;
			outText = "The organisers recorded " + teamName + " as did not finish." + ((text2 != null && text2.Length > 0) ? (" " + text2) : "");
		}
		OutText = outText;
		List<CrewVehicleRow> list = new List<CrewVehicleRow>();
		list.AddRange(brief.Vehicles.Select((RallyVehicle v) =>
		{
			CrewVehicle held = crew?.Vehicles.FirstOrDefault((CrewVehicle c) => c.VehicleId == v.VehicleId);
			IEnumerable<CrewPersonRow> collection = (held?.Aboard ?? Array.Empty<string>()).Select((string u) => new CrewPersonRow(Handle(u), (u == held?.Driver) ? "driving" : "aboard", string.Equals(Handle(u), me, StringComparison.OrdinalIgnoreCase)));
			string name = v.Name;
			bool tracked = crew?.Tracked?.VehicleId == v.VehicleId || ((object)crew?.Tracked == null && v.Tracked);
			List<CrewPersonRow> list4 = new List<CrewPersonRow>();
			list4.AddRange(collection);
			return new CrewVehicleRow(name, tracked, new _003C_003Ez__ReadOnlyList<CrewPersonRow>(list4));
		}));
		Vehicles = new _003C_003Ez__ReadOnlyList<CrewVehicleRow>(list);
		List<string> list2 = new List<string>();
		list2.AddRange((crew?.People ?? Array.Empty<CrewPerson>()).Select((CrewPerson p) => p.RsiHandle));
		DriverChoices = new _003C_003Ez__ReadOnlyList<string>(list2);
		string text3 = "the whole team";
		IReadOnlyList<string> driverChoices = DriverChoices;
		int num = 0;
		string[] array = new string[1 + driverChoices.Count];
		array[num] = text3;
		num++;
		foreach (string item in driverChoices)
		{
			array[num] = item;
			num++;
		}
		DnfChoices = new _003C_003Ez__ReadOnlyArray<string>(array);
		if (ChosenDnf == null || !DnfChoices.Contains(ChosenDnf))
		{
			ChosenDnf = "the whole team";
		}
		if (ChosenDriver == null)
		{
			string? text4 = DriverChoices.FirstOrDefault((string h) => string.Equals(h, me, StringComparison.OrdinalIgnoreCase)) ?? DriverChoices.FirstOrDefault();
			text3 = text4;
			ChosenDriver = text4;
		}
		List<string> list3 = new List<string>();
		list3.AddRange(brief.Vehicles.Select((RallyVehicle v) => v.Name));
		VehicleChoices = new _003C_003Ez__ReadOnlyList<string>(list3);
		if (ChosenVehicle == null)
		{
			text3 = (ChosenVehicle = VehicleChoices.FirstOrDefault());
		}
		BuildCourse(brief);
		string Handle(string uuid)
		{
			return crew?.People.FirstOrDefault((CrewPerson p) => p.Uuid == uuid)?.RsiHandle ?? uuid.Substring(0, Math.Min(8, uuid.Length));
		}
	}

	private void BuildCourse(RallyBrief brief)
	{
		List<(int, CourseRow)> list = new List<(int, CourseRow)>();
		foreach (RallyBriefPlace place in brief.Places)
		{
			(string, string, int?) tuple = _arrivals.Values.FirstOrDefault(((string PlaceId, string State, int? HiddenOrder) a) => a.PlaceId == place.PlaceId);
			list.Add((place.Order, new CourseRow(place.Name, place.Kind + " · " + Km(place.DistanceKm) + " along", (place.DistanceKm == 0.0 && place.Order == 0) ? "start" : (tuple.Item2 ?? Km(place.DistanceKm)), tuple.Item2 != null, Next: false, Hidden: false)));
		}
		foreach (RallyBriefArea area in brief.HiddenAreas)
		{
			string item = _arrivals.Values.FirstOrDefault(((string PlaceId, string State, int? HiddenOrder) a) => a.HiddenOrder == area.Order).State;
			list.Add((area.Order, new CourseRow($"Checkpoint {area.Order}", "hidden - somewhere in the grey area", item ?? "hidden", item != null, Next: false, Hidden: true)));
		}
		List<CourseRow> list2 = list.OrderBy(((int Order, CourseRow Row) r) => r.Order).Select(((int Order, CourseRow Row) r) => r.Row).ToList();
		int num = list2.FindIndex((CourseRow r) => !r.Passed && r.Right != "start");
		if (num >= 0)
		{
			list2[num] = list2[num] with
			{
				Next = true
			};
		}
		Course = list2;
		string nextPlace;
		if (num < 0)
		{
			nextPlace = "the finish is behind you";
		}
		else
		{
			nextPlace = (list2[num].Hidden ? (list2[num].Name + " (hidden)") : list2[num].Name);
		}
		NextPlace = nextPlace;
	}

	public void Arrived(RallyArrival arrival)
	{
		_arrivals[arrival.Id] = (arrival.PlaceId, "sending…", null);
		RallyBrief brief = _source.Brief;
		if ((object)brief != null)
		{
			BuildCourse(brief);
		}
	}

	private void OnArrivalAnswered(ArrivalAck ack)
	{
		if (!_arrivals.TryGetValue(ack.Id, out (string, string, int?) value))
		{
			int? hiddenOrder = ack.HiddenOrder;
			if (!hiddenOrder.HasValue)
			{
				return;
			}
			int valueOrDefault = hiddenOrder.GetValueOrDefault();
			value = ("", "", valueOrDefault);
		}
		Dictionary<string, (string, string, int?)> arrivals = _arrivals;
		string id = ack.Id;
		string item = value.Item1;
		EventOutcome outcome = ack.Outcome;
		string item2 = (((uint)outcome > 1u) ? ("not counted: " + (ack.Reason ?? ack.Outcome.ToString())) : ("✓ " + _now().ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture)));
		arrivals[id] = (item, item2, value.Item3);
		RallyBrief brief = _source.Brief;
		if ((object)brief != null)
		{
			BuildCourse(brief);
		}
	}

	public void Refresh()
	{
		if (!HasRally)
		{
			return;
		}
		DateTime dateTime = _now();
		for (int num = Requests.Count - 1; num >= 0; num--)
		{
			if (dateTime - Requests[num].AtUtc > RequestLineLifetime)
			{
				Requests.RemoveAt(num);
			}
		}
		RacePhase? racePhaseNow = _source.RacePhaseNow;
		DateTime? raceStartUtc = _source.RaceStartUtc;
		(string, string) tuple;
		switch (racePhaseNow)
		{
		case RacePhase.Running:
			if (raceStartUtc.HasValue)
			{
				DateTime valueOrDefault = raceStartUtc.GetValueOrDefault();
				tuple = ("SESSION RUNNING FOR", Clock(dateTime - valueOrDefault));
				break;
			}
			goto default;
		case RacePhase.CountingDown:
			if (raceStartUtc.HasValue)
			{
				DateTime valueOrDefault = raceStartUtc.GetValueOrDefault();
				DateTime dateTime2 = valueOrDefault;
				tuple = ("GUN IN", Clock(dateTime2 - dateTime));
				break;
			}
			goto default;
		case RacePhase.Ended:
			tuple = ("SESSION ENDED", "");
			break;
		default:
			tuple = ("WAITING FOR THE GUN", "");
			break;
		}
		(SessionLine, SessionClock) = tuple;
	}

	[RelayCommand]
	private Task ConfirmTeamReady()
	{
		return _source.ConfirmTeamReadyAsync();
	}

	[RelayCommand]
	private void TellDriver()
	{
		string driver = ChosenDriver;
		if (driver == null || driver.Length <= 0)
		{
			return;
		}
		TeamCrew crew = _source.Crew;
		string uuid = crew?.People.FirstOrDefault((CrewPerson p) => string.Equals(p.RsiHandle, driver, StringComparison.OrdinalIgnoreCase))?.Uuid;
		if (uuid != null && crew.Vehicles.Any((CrewVehicle v) => v.VehicleId == crew.Tracked?.VehicleId && v.Driver == uuid))
		{
			CrewAnswer = driver + " drives already - nothing sent";
			CrewAnswerBad = false;
			return;
		}
		bool me = string.Equals(driver, _source.SignedInAs, StringComparison.OrdinalIgnoreCase);
		Offer("crew.driver", (CrewEvent c) => c with
		{
			Driver = (me ? null : driver),
			VehicleId = _source.Crew?.Tracked?.VehicleId
		});
		CrewAnswer = "asked: " + driver + " drives - waiting for the answer";
		CrewAnswerBad = false;
	}

	[RelayCommand]
	private void ReportDnf()
	{
		string chosenDnf = ChosenDnf;
		if (chosenDnf != null && chosenDnf.Length > 0)
		{
			string member = ((chosenDnf == "the whole team") ? null : chosenDnf);
			string text = DnfNote.Trim();
			string note = ((text != null && text.Length > 0) ? text : null);
			Offer("crew.dnf", (CrewEvent c) => c with
			{
				Member = member,
				Text = note
			});
			DnfNote = "";
			CrewAnswer = "reported: " + (member ?? "the team") + " DNF - waiting for the organisers";
			CrewAnswerBad = false;
		}
	}

	[RelayCommand]
	private void Board()
	{
		string vehicle = VehicleIdOf(ChosenVehicle);
		if (vehicle == null)
		{
			return;
		}
		TeamCrew crew = _source.Crew;
		string myUuid = crew?.People.FirstOrDefault((CrewPerson p) => string.Equals(p.RsiHandle, _source.SignedInAs, StringComparison.OrdinalIgnoreCase))?.Uuid;
		if (myUuid != null && crew.Vehicles.Any((CrewVehicle v) => v.VehicleId == vehicle && v.Aboard.Contains(myUuid)))
		{
			CrewAnswer = "you are in the " + ChosenVehicle + " already - nothing sent";
			CrewAnswerBad = false;
			return;
		}
		Offer("crew.board", (CrewEvent c) => c with
		{
			VehicleId = vehicle
		});
		CrewAnswer = "boarding the " + ChosenVehicle;
		CrewAnswerBad = false;
	}

	private string? VehicleIdOf(string? name)
	{
		return _source.Brief?.Vehicles.FirstOrDefault((RallyVehicle v) => v.Name == name)?.VehicleId;
	}

	[RelayCommand]
	private void Raise()
	{
		RallyRequestType type = ChosenRequest;
		if ((object)type == null)
		{
			return;
		}
		if (type.Asks.Contains("note") && string.IsNullOrWhiteSpace(RequestNote))
		{
			Add(Requests, "A " + type.Name + " request needs a note.", fromOrganisers: false);
			return;
		}
		Offer("request.raise", (CrewEvent c) =>
		{
			CrewEvent crewEvent = c with
			{
				RequestType = type.Slug
			};
			string text = RequestNote.Trim();
			crewEvent.Text = ((text != null && text.Length > 0) ? text : null);
			crewEvent.PlaceId = (type.Asks.Contains("place") ? NextPlaceId() : null);
			return crewEvent;
		});
		Add(Requests, "you asked for " + type.Name, fromOrganisers: false);
		RequestNote = "";
	}

	[RelayCommand]
	public void RaiseQuick()
	{
		RallyRequestType quick = Quick;
		if ((object)quick != null)
		{
			Offer("request.raise", (CrewEvent c) => c with
			{
				RequestType = quick.Slug
			});
			Add(Requests, "you called " + quick.Name + " - your position went with it", fromOrganisers: false);
		}
	}

	[RelayCommand]
	private void Say()
	{
		string text = SayText.Trim();
		if (text != null && text.Length > 0)
		{
			Offer("team.say", (CrewEvent c) => c with
			{
				Text = text
			});
			SayText = "";
		}
	}

	[RelayCommand]
	public async Task Ping()
	{
		double num = _source.Brief?.Radar.MinIntervalSec ?? 2.0;
		DateTime dateTime = _now();
		if ((dateTime - _lastPing).TotalSeconds < num)
		{
			RadarText = "again in a moment";
			return;
		}
		IReadOnlyList<double> readOnlyList = _look();
		if (readOnlyList == null)
		{
			RadarText = "needs a position - the OCR engine is not reading";
			return;
		}
		_lastPing = dateTime;
		RadarText = ((await _source.PingRadarAsync(readOnlyList).ConfigureAwait(continueOnCapturedContext: true) == null) ? "not connected" : "pinging…");
	}

	private void OnRadar(RadarResult result)
	{
		if (!result.Ok)
		{
			RadarText = result.Reason ?? "refused";
			Radar = Array.Empty<RadarRow>();
			return;
		}
		List<RadarRow> list = new List<RadarRow>();
		list.AddRange(result.Objects.Select((RadarObject o) =>
		{
			string teamName = o.TeamName;
			string kind = o.Kind;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(11, 2, invariantCulture);
			handler.AppendFormatted(o.DistKm, "0.0");
			handler.AppendLiteral(" km · ");
			handler.AppendFormatted(o.AngleDeg, "0");
			handler.AppendLiteral("° off");
			return new RadarRow(teamName, kind, string.Create(invariantCulture, ref handler));
		}));
		Radar = new _003C_003Ez__ReadOnlyList<RadarRow>(list);
		RadarText = ((Radar.Count == 0) ? $"nobody ahead within {result.RangeKm:0} km" : $"{Radar.Count} ahead · cone {result.ConeDeg:0}°");
	}

	private void OnCrewAnswered(CrewAck ack)
	{
		EventOutcome outcome = ack.Outcome;
		if ((uint)outcome <= 1u)
		{
			string reason = ack.Reason;
			if (reason != null && reason.Length > 0)
			{
				CrewAnswer = reason;
				CrewAnswerBad = false;
			}
		}
		else
		{
			CrewAnswer = "refused: " + (ack.Reason ?? ack.Outcome.ToString());
			CrewAnswerBad = true;
		}
	}

	private void OnNotice(RacerNotice notice)
	{
		switch (notice.Kind)
		{
		case NoticeKind.TeamMessage:
			Add(Team, notice.Text, fromOrganisers: false);
			break;
		case NoticeKind.RequestUpdate:
			Add(Requests, notice.Text, fromOrganisers: true);
			break;
		default:
			Add(Team, notice.Text, fromOrganisers: true);
			break;
		}
	}

	private CrewEvent? Offer(string type, Func<CrewEvent, CrewEvent> shape)
	{
		RallyBrief brief = _source.Brief;
		if ((object)brief == null)
		{
			return null;
		}
		return _source.OfferCrewEvent(shape(new CrewEvent
		{
			Id = "",
			RaceId = brief.RaceId,
			Type = type,
			TUtcMicros = ProtocolTime.ToMicros(_now())
		}));
	}

	private string? NextPlaceId()
	{
		return _source.Brief?.Places.FirstOrDefault((RallyBriefPlace p) => !_arrivals.Values.Any(((string PlaceId, string State, int? HiddenOrder) a) => a.PlaceId == p.PlaceId) && p.DistanceKm > 0.0)?.PlaceId;
	}

	private void Add(ObservableCollection<FeedRow> feed, string text, bool fromOrganisers)
	{
		DateTime atUtc = _now();
		FeedRow item = new FeedRow(atUtc.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture), text, fromOrganisers)
		{
			AtUtc = atUtc
		};
		if (feed == Requests)
		{
			feed.Insert(0, item);
			while (feed.Count > 60)
			{
				feed.RemoveAt(feed.Count - 1);
			}
		}
		else
		{
			feed.Add(item);
			while (feed.Count > 60)
			{
				feed.RemoveAt(0);
			}
		}
	}

	private static string Km(double km)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 1, invariantCulture);
		handler.AppendFormatted(km, "0.0");
		handler.AppendLiteral(" km");
		return string.Create(invariantCulture, ref handler);
	}

	private static string Clock(TimeSpan t)
	{
		if (t < TimeSpan.Zero)
		{
			t = TimeSpan.Zero;
		}
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
		handler.AppendFormatted((int)t.TotalHours);
		handler.AppendLiteral(":");
		handler.AppendFormatted(t.Minutes, "00");
		handler.AppendLiteral(":");
		handler.AppendFormatted(t.Seconds, "00");
		return string.Create(invariantCulture, ref handler);
	}
}
