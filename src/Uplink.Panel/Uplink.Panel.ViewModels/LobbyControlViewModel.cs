using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class LobbyControlViewModel : ObservableObject
{
	private readonly Func<OperatorCommand, Task<OperatorResult>> _ask;

	[ObservableProperty]
	private bool _isOffered;

	[ObservableProperty]
	private string _memberOf = "not in any lobby";

	[ObservableProperty]
	[NotifyPropertyChangedFor("RunFor")]
	private LobbyDescriptor? _chosen;

	[ObservableProperty]
	private bool _isAlone;

	private IReadOnlyList<MapSummary> _coreMaps = Array.Empty<MapSummary>();

	private Guid? _lastMap;

	[ObservableProperty]
	private MapSummary? _chosenMap;

	[ObservableProperty]
	private bool _noMaps = true;

	[ObservableProperty]
	private bool _isLead;

	[ObservableProperty]
	private string _status = "";

	[ObservableProperty]
	private bool _statusIsBad;

	[ObservableProperty]
	private string _warning = "";

	private bool _applying;

	private string _self = "";

	private string _suggestedRunName = "";

	[ObservableProperty]
	private bool _isGuest;

	[ObservableProperty]
	private LobbyDescriptor? _chosenJoined;

	[ObservableProperty]
	private string _joinedHost = "";

	[ObservableProperty]
	private LookChoice? _myLook;

	[ObservableProperty]
	private string _joinedLiveView = "";

	[ObservableProperty]
	private bool _joinedCollectsRuns;

	[ObservableProperty]
	private string _joinedRecordings = "";

	[ObservableProperty]
	private LiveViewOption _chosenLiveView = LiveViewOptions[0];

	[ObservableProperty]
	private RecordingsOption _chosenRecordings = RecordingsOptions[0];

	[ObservableProperty]
	private string _newName = "";

	[ObservableProperty]
	private string _handle = "";

	[ObservableProperty]
	private bool _mayPublish = true;

	[ObservableProperty]
	private string _runName = "";

	[ObservableProperty]
	private bool _fieldPublishing;

	[ObservableProperty]
	private string _runStatus = "";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? leaveJoinedCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? createCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? inviteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? leaveCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? prepareCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? countdownCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? finishCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? resetCommand;

	public ObservableCollection<LobbyDescriptor> Leads { get; } = new ObservableCollection<LobbyDescriptor>();

	public ObservableCollection<MemberRow> Members { get; } = new ObservableCollection<MemberRow>();

	public ObservableCollection<MapSummary> Maps { get; } = new ObservableCollection<MapSummary>();

	public ObservableCollection<LobbyDescriptor> Joined { get; } = new ObservableCollection<LobbyDescriptor>();

	public ObservableCollection<MemberRow> JoinedMembers { get; } = new ObservableCollection<MemberRow>();

	public static IReadOnlyList<LiveViewOption> LiveViewOptions { get; } = new _003C_003Ez__ReadOnlyArray<LiveViewOption>(new LiveViewOption[3]
	{
		new LiveViewOption(LobbyLiveView.Lead, "only you, the host"),
		new LiveViewOption(LobbyLiveView.Everyone, "everybody in the lobby"),
		new LiveViewOption(LobbyLiveView.Nobody, "nobody - only the Core's operators")
	});

	public IReadOnlyList<LiveViewOption> LiveViews => LiveViewOptions;

	public static IReadOnlyList<RecordingsOption> RecordingsOptions { get; } = new _003C_003Ez__ReadOnlyArray<RecordingsOption>(new RecordingsOption[3]
	{
		new RecordingsOption(LobbyRecordings.StayWithRacers, "stay on each racer's machine"),
		new RecordingsOption(LobbyRecordings.ServerPrivate, "go to the server - kept private"),
		new RecordingsOption(LobbyRecordings.ServerPublic, "go to the server - may be shown publicly")
	});

	public IReadOnlyList<RecordingsOption> Recordings => RecordingsOptions;

	public string RunFor
	{
		get
		{
			LobbyDescriptor chosen = Chosen;
			if ((object)chosen == null)
			{
				return "";
			}
			return "for '" + chosen.Name + "'";
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOffered
	{
		get
		{
			return _isOffered;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isOffered, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOffered);
				_isOffered = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOffered);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MemberOf
	{
		get
		{
			return _memberOf;
		}
		[MemberNotNull("_memberOf")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_memberOf, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MemberOf);
				_memberOf = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MemberOf);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public LobbyDescriptor? Chosen
	{
		get
		{
			return _chosen;
		}
		set
		{
			if (!EqualityComparer<LobbyDescriptor>.Default.Equals(_chosen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Chosen);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunFor);
				_chosen = value;
				OnChosenChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Chosen);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunFor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAlone
	{
		get
		{
			return _isAlone;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAlone, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAlone);
				_isAlone = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAlone);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public MapSummary? ChosenMap
	{
		get
		{
			return _chosenMap;
		}
		set
		{
			if (!EqualityComparer<MapSummary>.Default.Equals(_chosenMap, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenMap);
				_chosenMap = value;
				OnChosenMapChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenMap);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NoMaps
	{
		get
		{
			return _noMaps;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_noMaps, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoMaps);
				_noMaps = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoMaps);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLead
	{
		get
		{
			return _isLead;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLead, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLead);
				_isLead = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLead);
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
	public string Warning
	{
		get
		{
			return _warning;
		}
		[MemberNotNull("_warning")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_warning, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Warning);
				_warning = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Warning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGuest
	{
		get
		{
			return _isGuest;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGuest, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGuest);
				_isGuest = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGuest);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public LobbyDescriptor? ChosenJoined
	{
		get
		{
			return _chosenJoined;
		}
		set
		{
			if (!EqualityComparer<LobbyDescriptor>.Default.Equals(_chosenJoined, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenJoined);
				_chosenJoined = value;
				OnChosenJoinedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenJoined);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string JoinedHost
	{
		get
		{
			return _joinedHost;
		}
		[MemberNotNull("_joinedHost")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_joinedHost, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.JoinedHost);
				_joinedHost = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.JoinedHost);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public LookChoice? MyLook
	{
		get
		{
			return _myLook;
		}
		set
		{
			if (!EqualityComparer<LookChoice>.Default.Equals(_myLook, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MyLook);
				_myLook = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MyLook);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string JoinedLiveView
	{
		get
		{
			return _joinedLiveView;
		}
		[MemberNotNull("_joinedLiveView")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_joinedLiveView, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.JoinedLiveView);
				_joinedLiveView = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.JoinedLiveView);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool JoinedCollectsRuns
	{
		get
		{
			return _joinedCollectsRuns;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_joinedCollectsRuns, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.JoinedCollectsRuns);
				_joinedCollectsRuns = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.JoinedCollectsRuns);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string JoinedRecordings
	{
		get
		{
			return _joinedRecordings;
		}
		[MemberNotNull("_joinedRecordings")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_joinedRecordings, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.JoinedRecordings);
				_joinedRecordings = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.JoinedRecordings);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public LiveViewOption ChosenLiveView
	{
		get
		{
			return _chosenLiveView;
		}
		[MemberNotNull("_chosenLiveView")]
		set
		{
			if (!EqualityComparer<LiveViewOption>.Default.Equals(_chosenLiveView, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenLiveView);
				_chosenLiveView = value;
				OnChosenLiveViewChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenLiveView);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public RecordingsOption ChosenRecordings
	{
		get
		{
			return _chosenRecordings;
		}
		[MemberNotNull("_chosenRecordings")]
		set
		{
			if (!EqualityComparer<RecordingsOption>.Default.Equals(_chosenRecordings, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChosenRecordings);
				_chosenRecordings = value;
				OnChosenRecordingsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChosenRecordings);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NewName
	{
		get
		{
			return _newName;
		}
		[MemberNotNull("_newName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_newName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NewName);
				_newName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NewName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Handle
	{
		get
		{
			return _handle;
		}
		[MemberNotNull("_handle")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_handle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Handle);
				_handle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Handle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool MayPublish
	{
		get
		{
			return _mayPublish;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_mayPublish, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MayPublish);
				_mayPublish = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MayPublish);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RunName
	{
		get
		{
			return _runName;
		}
		[MemberNotNull("_runName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_runName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunName);
				_runName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool FieldPublishing
	{
		get
		{
			return _fieldPublishing;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_fieldPublishing, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FieldPublishing);
				_fieldPublishing = value;
				OnFieldPublishingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FieldPublishing);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RunStatus
	{
		get
		{
			return _runStatus;
		}
		[MemberNotNull("_runStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_runStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunStatus);
				_runStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LeaveJoinedCommand => leaveJoinedCommand ?? (leaveJoinedCommand = new AsyncRelayCommand(LeaveJoined));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CreateCommand => createCommand ?? (createCommand = new AsyncRelayCommand(Create));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand InviteCommand => inviteCommand ?? (inviteCommand = new AsyncRelayCommand(Invite));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LeaveCommand => leaveCommand ?? (leaveCommand = new AsyncRelayCommand(Leave));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand DeleteCommand => deleteCommand ?? (deleteCommand = new AsyncRelayCommand(Delete));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand PrepareCommand => prepareCommand ?? (prepareCommand = new AsyncRelayCommand(Prepare));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CountdownCommand => countdownCommand ?? (countdownCommand = new AsyncRelayCommand(Countdown));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand FinishCommand => finishCommand ?? (finishCommand = new AsyncRelayCommand(Finish));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ResetCommand => resetCommand ?? (resetCommand = new AsyncRelayCommand(Reset));

	public LobbyControlViewModel(Func<OperatorCommand, Task<OperatorResult>> ask)
	{
		_ask = ask;
	}

	private void RebuildMaps()
	{
		IReadOnlyList<MapSummary> shared = Chosen?.Maps ?? Array.Empty<MapSummary>();
		Maps.Clear();
		foreach (MapSummary item in shared)
		{
			Maps.Add(item);
		}
		foreach (MapSummary item2 in _coreMaps.Where((MapSummary c) => shared.All((MapSummary s) => s.Id != c.Id)))
		{
			Maps.Add(item2);
		}
		NoMaps = Maps.Count == 0;
		ChosenMap = Maps.FirstOrDefault((MapSummary m) =>
		{
			Guid id = m.Id;
			Guid? lastMap = _lastMap;
			return id == lastMap;
		}) ?? Maps.FirstOrDefault();
	}

	public void Apply(PartitionAssignment assignment)
	{
		_self = assignment.Uuid;
		List<string> list = (from l in assignment.Lobbies.Concat(assignment.Joined)
			select l.Name).ToList();
		List<string> list2 = ((list.Count > 0) ? list : assignment.Partitions.Where((string p) => !string.Equals(p, "pf-default", StringComparison.Ordinal)).ToList());
		MemberOf = ((list2.Count == 0) ? "not in any lobby" : string.Join(", ", list2));
		string wasJoined = ChosenJoined?.PartitionId;
		Joined.Clear();
		foreach (LobbyDescriptor item in assignment.Joined)
		{
			Joined.Add(item);
		}
		IsGuest = Joined.Count > 0;
		ChosenJoined = Joined.FirstOrDefault((LobbyDescriptor l) => l.PartitionId == wasJoined) ?? Joined.FirstOrDefault();
		string was = Chosen?.PartitionId;
		Leads.Clear();
		foreach (LobbyDescriptor lobby in assignment.Lobbies)
		{
			Leads.Add(lobby);
		}
		IsLead = Leads.Count > 0;
		Chosen = Leads.FirstOrDefault((LobbyDescriptor l) => l.PartitionId == was) ?? Leads.FirstOrDefault();
		if (Chosen?.PartitionId != was)
		{
			ForgetInstructions();
		}
		_coreMaps = assignment.Maps;
		RebuildMaps();
		Warning = (assignment.DebugUploadForced ? assignment.DebugUploadNotice : "");
	}

	public static LobbyRecordings RecordingsOf(bool collectRuns, bool publishConsent)
	{
		if (collectRuns)
		{
			if (!publishConsent)
			{
				return LobbyRecordings.ServerPrivate;
			}
			return LobbyRecordings.ServerPublic;
		}
		return LobbyRecordings.StayWithRacers;
	}

	private async Task SetLiveViewAsync(LobbyLiveView liveView)
	{
		string text = Lobby();
		if (text != null)
		{
			OperatorResult operatorResult = await _ask(new OperatorCommand
			{
				Action = OperatorAction.SetLobbySettings,
				PartitionId = text,
				LiveView = liveView
			}).ConfigureAwait(continueOnCapturedContext: true);
			if (!operatorResult.Ok)
			{
				PutSettingsBack();
			}
			Report(operatorResult);
		}
	}

	private async Task SetRecordingsAsync(LobbyRecordings recordings)
	{
		string partition = Lobby();
		if (partition != null)
		{
			OperatorResult operatorResult = await _ask(new OperatorCommand
			{
				Action = OperatorAction.SetLobbySettings,
				PartitionId = partition,
				CollectRuns = (recordings != LobbyRecordings.StayWithRacers)
			}).ConfigureAwait(continueOnCapturedContext: true);
			if (operatorResult.Ok)
			{
				operatorResult = await _ask(new OperatorCommand
				{
					Action = OperatorAction.SetPublishConsent,
					PartitionId = partition,
					Granted = (recordings == LobbyRecordings.ServerPublic)
				}).ConfigureAwait(continueOnCapturedContext: true);
			}
			if (!operatorResult.Ok)
			{
				PutSettingsBack();
			}
			Report(operatorResult);
		}
	}

	private void PutSettingsBack()
	{
		_applying = true;
		ChosenLiveView = LiveViewOptions.First((LiveViewOption o) => o.Value == (Chosen?.LiveView ?? LobbyLiveView.Lead));
		ChosenRecordings = RecordingsOptions.First((RecordingsOption o) => o.Value == RecordingsOf(Chosen?.CollectRuns ?? false, Chosen?.PublishConsent ?? false));
		_applying = false;
	}

	[RelayCommand]
	private async Task LeaveJoined()
	{
		string text = ChosenJoined?.PartitionId;
		if (text == null || text.Length <= 0)
		{
			Report("You are not in anybody's lobby.", bad: true);
			return;
		}
		Report(await _ask(new OperatorCommand
		{
			Action = OperatorAction.LeaveLobby,
			PartitionId = text
		}).ConfigureAwait(continueOnCapturedContext: true));
	}

	private async Task SetLookAsync(string partition, string uuid, string? colour, MarkerShape? shape)
	{
		Report(await _ask(new OperatorCommand
		{
			Action = OperatorAction.SetLobbyLook,
			PartitionId = partition,
			Uuid = uuid,
			Colour = colour,
			Shape = shape
		}).ConfigureAwait(continueOnCapturedContext: true));
	}

	public static string RunNameFrom(string? lobbyName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string text = lobbyName ?? "";
		foreach (char c in text)
		{
			bool flag2 = char.IsAsciiLetterOrDigit(c);
			if (!flag2)
			{
				bool flag3 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				if (flag && stringBuilder.Length > 0)
				{
					stringBuilder.Append('-');
				}
				flag = false;
				stringBuilder.Append(c);
			}
			else
			{
				flag = true;
			}
		}
		string text2 = stringBuilder.ToString().Trim('.', '-');
		if (text2.Length > 60)
		{
			text2 = text2.Substring(0, 60).Trim('.', '-');
		}
		if (text2.Length <= 0)
		{
			return "lobby";
		}
		return text2;
	}

	[RelayCommand]
	private async Task Create()
	{
		string name = NewName.Trim();
		if (name == null || name.Length <= 0)
		{
			Report("Give the lobby a name first.", bad: true);
			return;
		}
		OperatorResult operatorResult = await _ask(new OperatorCommand
		{
			Action = OperatorAction.CreatePartition,
			Name = name
		}).ConfigureAwait(continueOnCapturedContext: true);
		if (operatorResult.Ok)
		{
			NewName = "";
			string made = operatorResult.PartitionId;
			if (made != null && made.Length > 0 && !Leads.Any((LobbyDescriptor l) => l.PartitionId == made))
			{
				LobbyDescriptor lobbyDescriptor = new LobbyDescriptor
				{
					PartitionId = made,
					Name = name
				};
				Leads.Add(lobbyDescriptor);
				Chosen = lobbyDescriptor;
				IsLead = true;
			}
		}
		Report(operatorResult);
	}

	[RelayCommand]
	private Task Invite()
	{
		return WithLobbyAndHandle((string partition) => new OperatorCommand
		{
			Action = OperatorAction.Invite,
			PartitionId = partition,
			RsiHandle = Handle.Trim(),
			Granted = MayPublish
		});
	}

	private async Task RemoveByHandle(string handle)
	{
		string text = Lobby();
		if (text != null && handle.Trim().Length != 0)
		{
			Report(await _ask(new OperatorCommand
			{
				Action = OperatorAction.Kick,
				PartitionId = text,
				RsiHandle = handle.Trim()
			}).ConfigureAwait(continueOnCapturedContext: true));
		}
	}

	[RelayCommand]
	private Task Leave()
	{
		return Send(OperatorAction.LeaveLobby);
	}

	[RelayCommand]
	private Task Delete()
	{
		return Send(OperatorAction.DeleteLobby);
	}

	[RelayCommand]
	private Task Prepare()
	{
		return Send(OperatorAction.Prepare, (OperatorCommand c) =>
		{
			OperatorCommand operatorCommand = c with { };
			string text = RunName.Trim();
			var __operatorCommand_MatchName = ((text != null && text.Length > 0) ? text : RunNameFrom(Chosen?.Name));
			var __operatorCommand_MapId = ChosenMap?.Id;
			operatorCommand = operatorCommand with { MatchName = __operatorCommand_MatchName, MapId = __operatorCommand_MapId };
			return operatorCommand;
		});
	}

	[RelayCommand]
	private Task Countdown()
	{
		return Send(OperatorAction.Countdown, (OperatorCommand c) => c with
		{
			Seconds = 10.0
		});
	}

	[RelayCommand]
	private Task Finish()
	{
		return Send(OperatorAction.Finish);
	}

	[RelayCommand]
	private Task Reset()
	{
		return Send(OperatorAction.Reset);
	}

	public void ForgetInstructions()
	{
		_applying = true;
		FieldPublishing = false;
		_applying = false;
	}

	private async Task Send(OperatorAction action, Func<OperatorCommand, OperatorCommand>? fill = null)
	{
		string text = Lobby();
		if (text == null)
		{
			RunStatus = Status;
			return;
		}
		OperatorCommand operatorCommand = new OperatorCommand
		{
			Action = action,
			PartitionId = text
		};
		OperatorResult operatorResult = await _ask((fill == null) ? operatorCommand : fill(operatorCommand)).ConfigureAwait(continueOnCapturedContext: true);
		Report(operatorResult);
		RunStatus = (operatorResult.Ok ? (operatorResult.Detail ?? "Done.") : (operatorResult.Error ?? "The Core refused that."));
	}

	private async Task WithLobbyAndHandle(Func<string, OperatorCommand> build)
	{
		string text = Lobby();
		if (text == null)
		{
			return;
		}
		if (Handle.Trim().Length == 0)
		{
			Report("Type the RSI handle first.", bad: true);
			return;
		}
		OperatorResult operatorResult = await _ask(build(text)).ConfigureAwait(continueOnCapturedContext: true);
		if (operatorResult.Ok)
		{
			Handle = "";
		}
		Report(operatorResult);
	}

	private string? Lobby()
	{
		string text = Chosen?.PartitionId;
		if (text != null && text.Length > 0)
		{
			return text;
		}
		Report(IsLead ? "Choose which of your lobbies this is for." : "You do not host a lobby yet. Make one first, or ask whoever does.", bad: true);
		return null;
	}

	private void Report(OperatorResult result)
	{
		Report(result.Ok ? (result.Detail ?? "Done.") : (result.Error ?? "The Core refused that."), !result.Ok);
	}

	private void Report(string message, bool bad)
	{
		Status = message;
		StatusIsBad = bad;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnChosenChanged(LobbyDescriptor? value)
	{
		RebuildMaps();
		Members.Clear();
		foreach (LobbyMember member in value?.Members ?? Array.Empty<LobbyMember>())
		{
			string partition = value.PartitionId;
			Members.Add(MemberRow.From(member, RemoveByHandle, (string? colour, MarkerShape? shape) => SetLookAsync(partition, member.Uuid, colour, shape)));
		}
		IsAlone = Members.Count <= 1;
		PutSettingsBack();
		if (string.IsNullOrWhiteSpace(RunName) || RunName == _suggestedRunName)
		{
			_suggestedRunName = RunNameFrom(value?.Name);
			RunName = (((object)value == null) ? "" : _suggestedRunName);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnChosenMapChanged(MapSummary? value)
	{
		if ((object)value != null)
		{
			_lastMap = value.Id;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnChosenJoinedChanged(LobbyDescriptor? value)
	{
		JoinedMembers.Clear();
		foreach (LobbyMember item in value?.Members ?? Array.Empty<LobbyMember>())
		{
			JoinedMembers.Add(MemberRow.From(item, null));
		}
		List<string> list = (from m in value?.Members ?? Array.Empty<LobbyMember>()
			where m.IsLead
			select m.RsiHandle ?? m.DisplayName ?? m.Uuid).ToList();
		JoinedHost = ((list.Count == 0) ? "" : ("hosted by " + string.Join(", ", list)));
		LobbyMember lobbyMember = value?.Members.FirstOrDefault((LobbyMember m) => m.Uuid == _self);
		string partition = value?.PartitionId;
		MyLook = (((object)lobbyMember == null || partition == null) ? null : new LookChoice(lobbyMember.Colour, lobbyMember.Shape, (string? colour, MarkerShape? shape) => SetLookAsync(partition, _self, colour, shape)));
		JoinedLiveView = value?.LiveView switch
		{
			null => "", 
			LobbyLiveView.Everyone => "everybody in it watches it live - you included", 
			LobbyLiveView.Nobody => "nobody in it watches it live - only the Core's operators", 
			_ => "only its host watches it live", 
		};
		JoinedCollectsRuns = value?.CollectRuns ?? false;
		JoinedRecordings = RecordingsOf(value?.CollectRuns ?? false, value?.PublishConsent ?? false) switch
		{
			LobbyRecordings.ServerPublic => "This lobby sends your full recording of each race to the server when it ends, and its host has agreed it may be shown publicly - a stream, a replay, a results page - without your name. It applies whatever your own settings say, and confirming ready for a race agrees to it.", 
			LobbyRecordings.ServerPrivate => "This lobby sends your full recording of each race to the server when it ends, kept private. It applies whatever your own settings say, and confirming ready for a race agrees to it.", 
			_ => "", 
		};
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnChosenLiveViewChanged(LiveViewOption value)
	{
		if (!_applying && (object)value != null)
		{
			SetLiveViewAsync(value.Value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnChosenRecordingsChanged(RecordingsOption value)
	{
		if (!_applying && (object)value != null)
		{
			SetRecordingsAsync(value.Value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnFieldPublishingChanged(bool value)
	{
		if (!_applying)
		{
			Send(value ? OperatorAction.StartPublishing : OperatorAction.StopPublishing);
		}
	}
}
