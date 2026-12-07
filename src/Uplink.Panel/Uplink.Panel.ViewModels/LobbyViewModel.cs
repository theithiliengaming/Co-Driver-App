using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Protocol;
using Uplink.ViewHost;

namespace Uplink.Panel.ViewModels;

public sealed class LobbyViewModel : ObservableObject
{
	private readonly ILobbyViewSurface _surface;

	private readonly Action<ViewSettings> _saveSettings;

	private IReadOnlyList<MapBody> _bodies = Array.Empty<MapBody>();

	private PartitionAssignment? _assignment;

	private bool _loading;

	[ObservableProperty]
	private bool _isServing;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanStartLive")]
	private bool _isWatchingLive;

	[ObservableProperty]
	[NotifyPropertyChangedFor("LiveRefused")]
	[NotifyPropertyChangedFor("CanStartLive")]
	[NotifyPropertyChangedFor("HasLiveNote")]
	private bool _liveAllowed = true;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanStartLive")]
	private bool _lobbyShowsLive;

	[ObservableProperty]
	[NotifyPropertyChangedFor("HasLiveNote")]
	private string _liveNote = "";

	[ObservableProperty]
	private string _url = "";

	[ObservableProperty]
	private string _status = "";

	[ObservableProperty]
	private string _watching = "not in any lobby yet";

	[ObservableProperty]
	private string _activity = "nothing has arrived yet";

	[ObservableProperty]
	[NotifyPropertyChangedFor("HasWarning")]
	private string _warning = "";

	[ObservableProperty]
	private bool _showTrails = true;

	[ObservableProperty]
	private bool _showTrace = true;

	[ObservableProperty]
	private bool _showMap = true;

	[ObservableProperty]
	private double _traceSeconds = 8.0;

	[ObservableProperty]
	private bool _labelsOff;

	[ObservableProperty]
	private bool _labelsName;

	[ObservableProperty]
	private bool _labelsNameAndSpeed = true;

	[ObservableProperty]
	private bool _useGlobal;

	[ObservableProperty]
	private bool _skipMisdecoded = true;

	[ObservableProperty]
	private string _reportSummary = "no recording loaded in the view";

	[ObservableProperty]
	private string _reportDetail = "";

	[ObservableProperty]
	private bool _reportIsBad;

	[ObservableProperty]
	private bool _mayWatchRecords;

	[ObservableProperty]
	private string _replaysStatus = "";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? startCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? stopCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? refreshReplaysCommand;

	public bool LiveRefused => !LiveAllowed;

	public bool CanStartLive
	{
		get
		{
			if (LiveAllowed && LobbyShowsLive)
			{
				return !IsWatchingLive;
			}
			return false;
		}
	}

	public bool HasLiveNote
	{
		get
		{
			if (LiveAllowed)
			{
				return LiveNote.Length > 0;
			}
			return false;
		}
	}

	public bool HasWarning => Warning.Length > 0;

	public PresentationDocument Look => ComposeLook(_assignment, _bodies);

	public ViewSettings Settings => new ViewSettings
	{
		ShowTrails = ShowTrails,
		ShowTrace = ShowTrace,
		ShowMap = ShowMap,
		TraceSeconds = TraceSeconds,
		Labels = ((!LabelsOff) ? (LabelsName ? LabelMode.Name : LabelMode.NameAndSpeed) : LabelMode.Off),
		Set = (UseGlobal ? CoordinateSet.Global : CoordinateSet.Local),
		SkipMisdecoded = SkipMisdecoded
	};

	public ObservableCollection<ReplayRow> Replays { get; } = new ObservableCollection<ReplayRow>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsServing
	{
		get
		{
			return _isServing;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isServing, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsServing);
				_isServing = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsServing);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsWatchingLive
	{
		get
		{
			return _isWatchingLive;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isWatchingLive, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsWatchingLive);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanStartLive);
				_isWatchingLive = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsWatchingLive);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanStartLive);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LiveAllowed
	{
		get
		{
			return _liveAllowed;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_liveAllowed, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LiveAllowed);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LiveRefused);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanStartLive);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasLiveNote);
				_liveAllowed = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LiveAllowed);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LiveRefused);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanStartLive);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasLiveNote);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LobbyShowsLive
	{
		get
		{
			return _lobbyShowsLive;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_lobbyShowsLive, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LobbyShowsLive);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanStartLive);
				_lobbyShowsLive = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LobbyShowsLive);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanStartLive);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LiveNote
	{
		get
		{
			return _liveNote;
		}
		[MemberNotNull("_liveNote")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_liveNote, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LiveNote);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasLiveNote);
				_liveNote = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LiveNote);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasLiveNote);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Url
	{
		get
		{
			return _url;
		}
		[MemberNotNull("_url")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_url, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Url);
				_url = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Url);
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
	public string Watching
	{
		get
		{
			return _watching;
		}
		[MemberNotNull("_watching")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_watching, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Watching);
				_watching = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Watching);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Activity
	{
		get
		{
			return _activity;
		}
		[MemberNotNull("_activity")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_activity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Activity);
				_activity = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Activity);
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
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasWarning);
				_warning = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Warning);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasWarning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowTrails
	{
		get
		{
			return _showTrails;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showTrails, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowTrails);
				_showTrails = value;
				OnShowTrailsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowTrails);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowTrace
	{
		get
		{
			return _showTrace;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showTrace, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowTrace);
				_showTrace = value;
				OnShowTraceChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowTrace);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowMap
	{
		get
		{
			return _showMap;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showMap, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowMap);
				_showMap = value;
				OnShowMapChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowMap);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double TraceSeconds
	{
		get
		{
			return _traceSeconds;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_traceSeconds, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TraceSeconds);
				_traceSeconds = value;
				OnTraceSecondsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TraceSeconds);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LabelsOff
	{
		get
		{
			return _labelsOff;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_labelsOff, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LabelsOff);
				_labelsOff = value;
				OnLabelsOffChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LabelsOff);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LabelsName
	{
		get
		{
			return _labelsName;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_labelsName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LabelsName);
				_labelsName = value;
				OnLabelsNameChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LabelsName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LabelsNameAndSpeed
	{
		get
		{
			return _labelsNameAndSpeed;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_labelsNameAndSpeed, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LabelsNameAndSpeed);
				_labelsNameAndSpeed = value;
				OnLabelsNameAndSpeedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LabelsNameAndSpeed);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool UseGlobal
	{
		get
		{
			return _useGlobal;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_useGlobal, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UseGlobal);
				_useGlobal = value;
				OnUseGlobalChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UseGlobal);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SkipMisdecoded
	{
		get
		{
			return _skipMisdecoded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_skipMisdecoded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkipMisdecoded);
				_skipMisdecoded = value;
				OnSkipMisdecodedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkipMisdecoded);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ReportSummary
	{
		get
		{
			return _reportSummary;
		}
		[MemberNotNull("_reportSummary")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_reportSummary, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReportSummary);
				_reportSummary = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReportSummary);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ReportDetail
	{
		get
		{
			return _reportDetail;
		}
		[MemberNotNull("_reportDetail")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_reportDetail, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReportDetail);
				_reportDetail = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReportDetail);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ReportIsBad
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_reportIsBad, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReportIsBad);
				_reportIsBad = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReportIsBad);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool MayWatchRecords
	{
		get
		{
			return _mayWatchRecords;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_mayWatchRecords, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MayWatchRecords);
				_mayWatchRecords = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MayWatchRecords);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ReplaysStatus
	{
		get
		{
			return _replaysStatus;
		}
		[MemberNotNull("_replaysStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_replaysStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReplaysStatus);
				_replaysStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReplaysStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand StartCommand => startCommand ?? (startCommand = new AsyncRelayCommand(StartAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand StopCommand => stopCommand ?? (stopCommand = new AsyncRelayCommand(StopAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenCommand => openCommand ?? (openCommand = new RelayCommand(Open));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshReplaysCommand => refreshReplaysCommand ?? (refreshReplaysCommand = new AsyncRelayCommand(RefreshReplaysAsync));

	public LobbyViewModel(ILobbyViewSurface surface, Action<ViewSettings>? saveSettings = null)
	{
		_surface = surface;
		_saveSettings = saveSettings ?? ((Action<ViewSettings>)((ViewSettings _) =>
		{
		}));
		_surface.ReportReceived += Apply;
	}

	[RelayCommand]
	public async Task StartAsync()
	{
		if (!LiveAllowed)
		{
			Status = "In an event the operator runs the view and racers race - there is no live view of the field here. A finished race can be watched back when the event allows it.";
		}
		else
		{
			if (IsWatchingLive)
			{
				return;
			}
			if (!LobbyShowsLive)
			{
				Status = ((LiveNote.Length > 0) ? LiveNote : "You are not in a lobby you may watch live.");
			}
			else
			{
				if (!(await EnsureServingAsync().ConfigureAwait(continueOnCapturedContext: true)))
				{
					return;
				}
				try
				{
					await _surface.WatchAsync(watching: true).ConfigureAwait(continueOnCapturedContext: true);
					IsWatchingLive = true;
					Status = "Serving the view at " + Url;
				}
				catch (Exception ex)
				{
					Status = "Could not ask for the lobby's frames: " + ex.Message;
					try
					{
						await _surface.WatchAsync(watching: false).ConfigureAwait(continueOnCapturedContext: true);
					}
					catch (Exception)
					{
					}
				}
			}
		}
	}

	private async Task<bool> EnsureServingAsync()
	{
		if (IsServing)
		{
			return true;
		}
		try
		{
			Url = await _surface.StartAsync().ConfigureAwait(continueOnCapturedContext: true);
			IsServing = true;
			_surface.ShowSettings(Settings);
			ShowLook();
			return true;
		}
		catch (Exception ex)
		{
			IsServing = false;
			Url = "";
			Status = "Could not serve the view: " + ex.Message;
			return false;
		}
	}

	[RelayCommand]
	public async Task StopAsync()
	{
		if (!IsServing)
		{
			return;
		}
		if (IsWatchingLive)
		{
			try
			{
				await _surface.WatchAsync(watching: false).ConfigureAwait(continueOnCapturedContext: true);
			}
			catch (Exception ex)
			{
				Status = "Could not stop asking for frames: " + ex.Message;
			}
		}
		try
		{
			await _surface.StopAsync().ConfigureAwait(continueOnCapturedContext: true);
		}
		catch (Exception ex2)
		{
			Status = "Could not stop serving: " + ex2.Message;
		}
		IsServing = false;
		IsWatchingLive = false;
		Url = "";
		Activity = "nothing has arrived yet";
		if (!Status.StartsWith("Could not", StringComparison.Ordinal))
		{
			Status = "The view is stopped.";
		}
	}

	[RelayCommand]
	public void Open()
	{
		if (!IsServing)
		{
			Status = "Start the view first - there is nothing being served yet.";
			return;
		}
		ViewLaunchResult viewLaunchResult = _surface.Launch(Url);
		Status = viewLaunchResult.Message;
	}

	public void Apply(string partitionId, PositionFrame frame)
	{
		if (IsWatchingLive)
		{
			_surface.Show(partitionId, frame);
			int count = frame.Racers.Count;
			string text = NameOf(partitionId);
			Activity = ((count == 0) ? (text + ": a frame with nobody in it") : (text + ": " + count.ToString(CultureInfo.InvariantCulture) + " racer(s)"));
		}
	}

	public void Apply(PartitionAssignment assignment)
	{
		_assignment = assignment;
		List<LobbyDescriptor> list = assignment.Lobbies.Concat(assignment.Joined).ToList();
		List<LobbyDescriptor> list2 = list.Where((LobbyDescriptor l) => assignment.Watches.Contains(l.PartitionId)).ToList();
		string watching;
		if (list.Count != 0)
		{
			watching = ((list2.Count == 0) ? "no lobby you may watch live" : string.Join(", ", list2.Select((LobbyDescriptor l) => l.Name)));
		}
		else
		{
			watching = "not in any lobby";
		}
		Watching = watching;
		bool lobbyShowsLive = LobbyShowsLive;
		LobbyShowsLive = list2.Count > 0;
		LiveNote = ((list2.Count > 0) ? "" : WhyNoLiveView(assignment, list));
		if ((IsWatchingLive & lobbyShowsLive) && !LobbyShowsLive)
		{
			Activity = LiveNote;
		}
		Warning = (assignment.DebugUploadForced ? assignment.DebugUploadNotice : "");
		MayWatchRecords = assignment.MayWatchRecords;
		ShowLook();
	}

	private static string WhyNoLiveView(PartitionAssignment assignment, IReadOnlyList<LobbyDescriptor> lobbies)
	{
		if (lobbies.Count == 0)
		{
			return "You are not in a lobby yet - make one, or accept an invitation, on the LOBBY page.";
		}
		return string.Join(" ", lobbies.Select((LobbyDescriptor lobby) =>
		{
			bool flag = assignment.Lobbies.Any((LobbyDescriptor l) => l.PartitionId == lobby.PartitionId);
			switch (lobby.LiveView)
			{
			case LobbyLiveView.Nobody:
				if (flag)
				{
					return "'" + lobby.Name + "' is set so that nobody watches it live - change who does under LOBBY SETTINGS on the LOBBY page.";
				}
				return "Nobody watches '" + lobby.Name + "' live - only the Core's officials.";
			case LobbyLiveView.Lead:
				if (!flag)
				{
					return "The host of '" + lobby.Name + "' keeps the live view to themselves.";
				}
				break;
			}
			return "'" + lobby.Name + "' is not shared live with you.";
		}));
	}

	public void Apply(RaceState race)
	{
		_surface.ShowRace(race);
	}

	public void UseBodies(IReadOnlyList<MapBody> bodies)
	{
		_bodies = bodies;
		ShowLook();
	}

	public static PresentationDocument ComposeLook(PartitionAssignment? assignment, IReadOnlyList<MapBody> bodies)
	{
		List<RacerPresentation> list = new List<RacerPresentation>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (LobbyDescriptor item in (assignment?.Lobbies ?? Array.Empty<LobbyDescriptor>()).Concat(assignment?.Joined ?? Array.Empty<LobbyDescriptor>()))
		{
			foreach (LobbyMember member in item.Members)
			{
				if (hashSet.Add(member.Uuid))
				{
					list.Add(PresentationRules.LobbyRacer(member));
				}
			}
		}
		return new PresentationDocument
		{
			DefaultShape = MarkerShape.Dot,
			Bodies = bodies,
			Racers = list
		};
	}

	private void ShowLook()
	{
		_surface.ShowLook(Look);
	}

	private string NameOf(string partitionId)
	{
		return (_assignment?.Lobbies ?? Array.Empty<LobbyDescriptor>()).Concat(_assignment?.Joined ?? Array.Empty<LobbyDescriptor>()).FirstOrDefault((LobbyDescriptor l) => l.PartitionId == partitionId)?.Name ?? partitionId;
	}

	public void Load(ViewSettings settings)
	{
		_loading = true;
		try
		{
			ShowTrails = settings.ShowTrails;
			ShowTrace = settings.ShowTrace;
			ShowMap = settings.ShowMap;
			TraceSeconds = settings.TraceSeconds;
			LabelsOff = settings.Labels == LabelMode.Off;
			LabelsName = settings.Labels == LabelMode.Name;
			LabelsNameAndSpeed = settings.Labels == LabelMode.NameAndSpeed;
			UseGlobal = settings.Set == CoordinateSet.Global;
			SkipMisdecoded = settings.SkipMisdecoded;
		}
		finally
		{
			_loading = false;
		}
		_surface.ShowSettings(Settings);
	}

	private void Push()
	{
		if (!_loading)
		{
			ViewSettings settings = Settings;
			_surface.ShowSettings(settings);
			_saveSettings(settings);
		}
	}

	public void Apply(ViewerReport report)
	{
		ViewerReportWords viewerReportWords = ViewerReportText.Describe(report);
		ReportSummary = viewerReportWords.Summary;
		ReportDetail = viewerReportWords.Detail;
		ReportIsBad = viewerReportWords.IsBad;
	}

	[RelayCommand]
	public async Task RefreshReplaysAsync()
	{
		ReplaysStatus = "Asking the Core…";
		ReplayLibrary replayLibrary = await _surface.AskReplaysAsync().ConfigureAwait(continueOnCapturedContext: true);
		Replays.Clear();
		if ((object)replayLibrary == null)
		{
			ReplaysStatus = "The Core did not answer - is this panel connected?";
			return;
		}
		foreach (MatchRecord match in replayLibrary.Matches)
		{
			Replays.Add(new ReplayRow(match, WatchBackAsync));
		}
		ReplaysStatus = ((replayLibrary.Matches.Count == 0) ? "Nothing to watch back. A lead sees their lobby's races here; an event's racer sees a finished race they flew in when the event allows it." : $"{replayLibrary.Matches.Count} race(s) to watch back.");
	}

	private async Task WatchBackAsync(MatchRecord match)
	{
		if (!(await EnsureServingAsync().ConfigureAwait(continueOnCapturedContext: true)))
		{
			ReplaysStatus = Status;
			return;
		}
		ILobbyViewSurface surface = _surface;
		MatchReplay matchReplay = new MatchReplay
		{
			RunId = match.RunId
		};
		List<MatchRacer> list = new List<MatchRacer>();
		list.AddRange(match.Field.Select((MatchParticipant p) => new MatchRacer
		{
			Uuid = p.Uuid,
			Name = p.Name
		}));
		matchReplay.Racers = new _003C_003Ez__ReadOnlyList<MatchRacer>(list);
		matchReplay.StartsAtUtcMicros = match.StartsAtUtcMicros;
		matchReplay.Presentation = match.Look;
		surface.WatchBack(matchReplay);
		ViewLaunchResult viewLaunchResult = _surface.Launch(Url);
		ReplaysStatus = "Watching '" + match.Name + "' back. " + viewLaunchResult.Message;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowTrailsChanged(bool value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowTraceChanged(bool value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowMapChanged(bool value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnTraceSecondsChanged(double value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLabelsOffChanged(bool value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLabelsNameChanged(bool value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLabelsNameAndSpeedChanged(bool value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnUseGlobalChanged(bool value)
	{
		Push();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSkipMisdecodedChanged(bool value)
	{
		Push();
	}
}
