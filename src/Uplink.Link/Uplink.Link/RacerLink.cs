using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MQTTnet;
using MQTTnet.Protocol;
using Uplink.Mqtt;
using Uplink.Protocol;
using Uplink.Recording;

namespace Uplink.Link;

public sealed class RacerLink : IAsyncDisposable
{
	private readonly LinkOptions _options;

	private readonly ILogger _log;

	private readonly IMqttClient _client;

	private readonly Channel<PositionUpdate> _outbound;

	private readonly ConcurrentQueue<PositionUpdate> _gap = new ConcurrentQueue<PositionUpdate>();

	private CancellationTokenSource? _cts;

	private Task? _pump;

	private DateTime _lastLivePublish = DateTime.MinValue;

	private volatile LinkState _state;

	private string? _runId;

	private string? _container;

	private bool _replaying;

	private readonly CompanionClock _clock;

	private readonly RunLibrary? _library;

	private readonly ConcurrentDictionary<string, bool> _mustOffer = new ConcurrentDictionary<string, bool>(StringComparer.Ordinal);

	private readonly ArrivalQueue _arrivals;

	private readonly CrewQueue _crewEvents;

	private string? _crewTeam;

	private readonly Timer _resend;

	private static readonly TimeSpan ResendEvery = TimeSpan.FromSeconds(15L);

	[CompilerGenerated]
	private Action<NearFrame>? NearChanged;

	private RaceState? _race;

	private bool _ready;

	private long _readyGeneration = -1L;

	private double _liveHz;

	private ReportingPolicy _reporting = new ReportingPolicy();

	private readonly Failover<CoreAddress> _cores;

	private bool _restartCores;

	private long _readyByCoreGeneration = -1L;

	private string? _raceGroup;

	private readonly HashSet<string> _watched = new HashSet<string>(StringComparer.Ordinal);

	private readonly SemaphoreSlim _watchGate = new SemaphoreSlim(1, 1);

	private PartitionAssignment? _membershipToWatch;

	private readonly ConcurrentDictionary<string, TaskCompletionSource<OperatorResult>> _leadWaiting = new ConcurrentDictionary<string, TaskCompletionSource<OperatorResult>>(StringComparer.Ordinal);

	private readonly ConcurrentDictionary<string, TaskCompletionSource<ReplayLibrary>> _replaysWaiting = new ConcurrentDictionary<string, TaskCompletionSource<ReplayLibrary>>(StringComparer.Ordinal);

	private readonly ConcurrentDictionary<string, TaskCompletionSource<TrackSegment>> _tracksWaiting = new ConcurrentDictionary<string, TaskCompletionSource<TrackSegment>>(StringComparer.Ordinal);

	private readonly ConcurrentDictionary<string, TaskCompletionSource<MapPackageChunk>> _mapChunksWaiting = new ConcurrentDictionary<string, TaskCompletionSource<MapPackageChunk>>(StringComparer.Ordinal);

	private readonly ConcurrentDictionary<string, TaskCompletionSource<MapUploadAnswer>> _mapUploadsWaiting = new ConcurrentDictionary<string, TaskCompletionSource<MapUploadAnswer>>(StringComparer.Ordinal);

	private volatile TaskCompletionSource? _wake;

	private Task<PositionUpdate>? _pendingRead;

	public TeamCrew? Crew { get; private set; }

	public RallyBrief? Brief { get; private set; }

	private string? OfferedPath
	{
		get
		{
			string runsRoot = _options.RunsRoot;
			if (runsRoot == null || runsRoot.Length <= 0)
			{
				return null;
			}
			return Path.Combine(runsRoot, "offered-to-races.txt");
		}
	}

	public string Uuid => _options.Credential.Uuid;

	public double LiveHz
	{
		get
		{
			return _liveHz;
		}
		set
		{
			double num = ReportingPolicy.ClampHz(value);
			if (!(Math.Abs(num - _liveHz) < 0.0001))
			{
				_liveHz = num;
				_log.LogInformation("live rate is now {Hz:0.##} Hz", num);
				LiveRateChanged?.Invoke(num);
			}
		}
	}

	public long LivePublished { get; private set; }

	public ReportingPolicy Reporting
	{
		get
		{
			return _reporting;
		}
		private set
		{
			_reporting = value;
			_log.LogInformation("reporting policy is now {Policy}", value);
			ReportingChanged?.Invoke(value);
		}
	}

	public TlsPolicy Tls
	{
		get
		{
			IReadOnlyList<CoreAddress> cores = _options.Cores;
			TlsPolicy tlsPolicy;
			if (cores == null || cores.Count <= 0)
			{
				tlsPolicy = _options.Tls;
				if ((object)tlsPolicy == null)
				{
					string fingerprint = _options.Credential.Fingerprint;
					return TlsPolicy.From(fingerprint != null && fingerprint.Length > 0, _options.Credential.Fingerprint);
				}
			}
			else
			{
				tlsPolicy = TlsPolicy.From(enabled: true, _cores.Current.Fingerprint);
			}
			return tlsPolicy;
		}
	}

	public RaceState? Race => _race;

	public bool IsReadyForCurrentGeneration
	{
		get
		{
			if ((object)_race != null)
			{
				if (!_ready || _readyGeneration != _race.Generation)
				{
					return _readyByCoreGeneration == _race.Generation;
				}
				return true;
			}
			return false;
		}
	}

	public bool IsReadiedByOfficial
	{
		get
		{
			if (IsReadyForCurrentGeneration)
			{
				if (_ready)
				{
					return _readyGeneration != _race.Generation;
				}
				return true;
			}
			return false;
		}
	}

	public CoreAddress Where
	{
		get
		{
			CoreAddress current = _cores.Current;
			TlsPolicy tls = Tls;
			return new CoreAddress
			{
				Host = current.Host,
				Port = current.Port,
				Fingerprint = (tls.IsPinned ? tls.Fingerprint : null),
				Label = current.Label
			};
		}
	}

	public PartitionAssignment? Membership { get; private set; }

	public bool Watching { get; private set; }

	internal Func<Task>? BeforeMembershipIsPublished { get; }

	public TimeSpan LeadReplyTimeout { get; } = TimeSpan.FromSeconds(10L);

	public TimeSpan ReplayReplyTimeout { get; } = TimeSpan.FromSeconds(15L);

	private IReadOnlyList<MapSummary> CoreMaps { get; set; } = Array.Empty<MapSummary>();

	public event Action<TeamCrew?>? CrewChanged;

	public event Action<CrewAck>? CrewAnswered;

	public event Action<RallyBrief?>? BriefChanged;

	public event Action<ArrivalAck>? ArrivalAnswered;

	public event Action<RadarResult>? RadarAnswered;

	public event Action<LinkState>? StateChanged;

	public event Action<double>? LiveRateChanged;

	public event Action<ReportingPolicy>? ReportingChanged;

	public event Action<RaceState>? RaceChanged;

	/// <summary>The racer's place in a live event, about once a second.</summary>
	public event Action<RacerPlace>? PlaceChanged;

	/// <summary>The Co-Driver party this racer is in (empty PartyId: none), as the Core last said.</summary>
	public PartyState? Party { get; private set; }

	public event Action<PartyState>? PartyChanged;

	/// <summary>Where the rest of the party is, about twice a second.</summary>
	public event Action<PositionFrame>? PartyPositions;

	private readonly System.Collections.Concurrent.ConcurrentDictionary<string, TaskCompletionSource<PartyReply>> _partyWaiting = new System.Collections.Concurrent.ConcurrentDictionary<string, TaskCompletionSource<PartyReply>>(StringComparer.Ordinal);

	/// <summary>Asks the Core to make, join or change a party, and waits for its answer.</summary>
	public async Task<PartyReply> PartyAsync(PartyRequest request, CancellationToken token = default(CancellationToken))
	{
		if (!_client.IsConnected)
		{
			return new PartyReply { Ok = false, Error = "not connected to the server" };
		}
		string id = Guid.NewGuid().ToString("N").Substring(0, 12);
		request.RequestId = id;
		TaskCompletionSource<PartyReply> waiter = new TaskCompletionSource<PartyReply>(TaskCreationOptions.RunContinuationsAsynchronously);
		_partyWaiting[id] = waiter;
		try
		{
			await _client.PublishBinaryAsync(Topics.PartyRequest(Uuid), request.ToBytes(), MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
			timeout.CancelAfter(LeadReplyTimeout);
			try
			{
				return await waiter.Task.WaitAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				return new PartyReply { Ok = false, Error = $"the server did not answer within {LeadReplyTimeout.TotalSeconds:0} s" };
			}
		}
		catch (Exception ex)
		{
			return new PartyReply { Ok = false, Error = "could not ask the server: " + ex.Message };
		}
		finally
		{
			_partyWaiting.TryRemove(id, out TaskCompletionSource<PartyReply> _);
		}
	}

	/// <summary>The event desk, as the Core last said: events this person runs (coordinators) and events they are linked to.</summary>
	public EventDeskState? EventDesk { get; private set; }

	public event Action<EventDeskState>? EventDeskChanged;

	/// <summary>This racer's own run, as the server last said: every checkpoint it has timed them through.</summary>
	public RacerRun? Run { get; private set; }

	public event Action<RacerRun>? RunChanged;

	private readonly System.Collections.Concurrent.ConcurrentDictionary<string, TaskCompletionSource<EventReply>> _eventWaiting = new System.Collections.Concurrent.ConcurrentDictionary<string, TaskCompletionSource<EventReply>>(StringComparer.Ordinal);

	/// <summary>
	/// v2.0: the version every event request carries when the request names none, so the server can check an event's
	/// minimum. The app sets its own; tools and tests can set "dev".
	/// </summary>
	public static string? DefaultAppVersion { get; set; }

	/// <summary>Asks the Core's event desk (link to an event; coordinators make and run events), and waits for its answer.</summary>
	public async Task<EventReply> EventAsync(EventRequest request, CancellationToken token = default(CancellationToken))
	{
		request.AppVersion ??= DefaultAppVersion;
		if (!_client.IsConnected)
		{
			return new EventReply { Ok = false, Error = "not connected to the server" };
		}
		string id = Guid.NewGuid().ToString("N").Substring(0, 12);
		request.RequestId = id;
		TaskCompletionSource<EventReply> waiter = new TaskCompletionSource<EventReply>(TaskCreationOptions.RunContinuationsAsynchronously);
		_eventWaiting[id] = waiter;
		try
		{
			await _client.PublishBinaryAsync(Topics.EventRequest(Uuid), request.ToBytes(), MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
			timeout.CancelAfter(LeadReplyTimeout);
			try
			{
				return await waiter.Task.WaitAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				return new EventReply { Ok = false, Error = $"the server did not answer within {LeadReplyTimeout.TotalSeconds:0} s" };
			}
		}
		catch (Exception ex)
		{
			return new EventReply { Ok = false, Error = "could not ask the server: " + ex.Message };
		}
		finally
		{
			_eventWaiting.TryRemove(id, out TaskCompletionSource<EventReply> _);
		}
	}

	public event Action<RacerControl>? ControlReceived;

	public event Action<string, long>? RunServed;

	public event Action<RacerNotice>? NoticeReceived;

	public event Action<CoreHandoff>? HandoffReceived;

	public event Action<PartitionAssignment>? MembershipChanged;

	public event Action<string, PositionFrame>? FrameReceived;

	public event Action<IReadOnlyList<MapSummary>>? CoreMapsChanged;

	public void MustOffer(string runId)
	{
		if (RunLayout.IsSafeRunId(runId) && _mustOffer.TryAdd(runId, value: true))
		{
			RememberOffered();
			if (_client.IsConnected)
			{
				PublishCatalogueAsync();
			}
		}
	}

	public CrewEvent OfferCrewEvent(CrewEvent change)
	{
		if (change.Id.Length == 0)
		{
			change = change with
			{
				Id = "pf-" + Guid.NewGuid().ToString("N")
			};
		}
		if (_crewEvents.Add(change) && _client.IsConnected)
		{
			SendCrewEventAsync(change);
		}
		return change;
	}

	private async Task SendCrewEventAsync(CrewEvent change)
	{
		try
		{
			await PublishAsync(Topics.Crew(Uuid), change, ProtocolJsonContext.Default.CrewEvent, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			_log.LogWarning("crew event {Id} could not be sent yet: {Message}", change.Id, ex.Message);
		}
	}

	private void OnCrewAck(ReadOnlyMemory<byte> payload)
	{
		CrewAck crewAck = JsonSerializer.Deserialize(payload.Span, ProtocolJsonContext.Default.CrewAck);
		if ((object)crewAck != null)
		{
			_crewEvents.Remove(crewAck.Id);
			_log.LogInformation("crew event {Id}: {Outcome}{Reason}", crewAck.Id, crewAck.Outcome, (crewAck.Reason == null) ? "" : (" - " + crewAck.Reason));
			CrewAnswered?.Invoke(crewAck);
		}
	}

	private void OnTeamCrew(ReadOnlyMemory<byte> payload)
	{
		Crew = ((payload.Length == 0) ? null : JsonSerializer.Deserialize(payload.Span, ProtocolJsonContext.Default.TeamCrew));
		CrewChanged?.Invoke(Crew);
	}

	private async Task FollowCrewAsync(RallyBrief? brief)
	{
		RallyBriefTeam rallyBriefTeam = brief?.Team;
		string team = (((object)rallyBriefTeam != null) ? RosterIds.PartitionFor(rallyBriefTeam.TeamId) : null);
		if (team == _crewTeam || !_client.IsConnected)
		{
			return;
		}
		try
		{
			string crewTeam = _crewTeam;
			if (crewTeam != null)
			{
				await _client.UnsubscribeAsync(Topics.TeamCrew(crewTeam)).ConfigureAwait(continueOnCapturedContext: false);
			}
			_crewTeam = team;
			if (team == null)
			{
				Crew = null;
				CrewChanged?.Invoke(null);
			}
			else
			{
				await _client.SubscribeAsync(new MqttTopicFilterBuilder().WithTopic(Topics.TeamCrew(team)).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce).Build()).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			_log.LogWarning("could not follow the team's crew: {Message}", ex.Message);
		}
	}

	public async Task<string?> PingRadarAsync(IReadOnlyList<double> lookLocal)
	{
		if (!_client.IsConnected)
		{
			return null;
		}
		string id = "radar-" + Guid.NewGuid().ToString("N");
		await PublishAsync(Topics.RadarRequest(Uuid), new RadarRequest
		{
			RequestId = id,
			Look = lookLocal,
			TUtcMicros = ProtocolTime.ToMicros(_clock.UtcNow)
		}, ProtocolJsonContext.Default.RadarRequest, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
		return id;
	}

	public void OfferArrival(RallyArrival arrival)
	{
		if (_arrivals.Add(arrival))
		{
			_log.LogInformation("arrival {Id} at {Place} kept, {Pending} unanswered", arrival.Id, arrival.PlaceId, _arrivals.Pending.Count);
			if (_client.IsConnected)
			{
				SendArrivalAsync(arrival);
			}
		}
	}

	public async Task ResendPendingAsync()
	{
		foreach (RallyArrival item in _arrivals.Pending)
		{
			await SendArrivalAsync(item).ConfigureAwait(continueOnCapturedContext: false);
		}
		foreach (CrewEvent item2 in _crewEvents.Pending)
		{
			await SendCrewEventAsync(item2).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SendArrivalAsync(RallyArrival arrival)
	{
		try
		{
			await PublishAsync(Topics.Arrival(Uuid), arrival, ProtocolJsonContext.Default.RallyArrival, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			_log.LogWarning("arrival {Id} could not be sent yet: {Message}", arrival.Id, ex.Message);
		}
	}

	private void OnArrivalAck(ReadOnlyMemory<byte> payload)
	{
		ArrivalAck arrivalAck = JsonSerializer.Deserialize(payload.Span, ProtocolJsonContext.Default.ArrivalAck);
		if ((object)arrivalAck != null)
		{
			_arrivals.Remove(arrivalAck.Id);
			_log.LogInformation("arrival {Id}: {Outcome}{Reason}", arrivalAck.Id, arrivalAck.Outcome, (arrivalAck.Reason == null) ? "" : (" - " + arrivalAck.Reason));
			ArrivalAnswered?.Invoke(arrivalAck);
		}
	}

	private void OnBrief(ReadOnlyMemory<byte> payload)
	{
		Brief = ((payload.Length == 0) ? null : JsonSerializer.Deserialize(payload.Span, ProtocolJsonContext.Default.RallyBrief));
		BriefChanged?.Invoke(Brief);
		FollowCrewAsync(Brief);
	}

	private void LoadOffered()
	{
		string offeredPath = OfferedPath;
		if (offeredPath == null || !File.Exists(offeredPath))
		{
			return;
		}
		try
		{
			string[] array = File.ReadAllLines(offeredPath);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (RunLayout.IsSafeRunId(text))
				{
					_mustOffer.TryAdd(text, value: true);
				}
			}
		}
		catch (IOException ex)
		{
			_log.LogWarning("could not read {Path}: {Message}", offeredPath, ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			_log.LogWarning("could not read {Path}: {Message}", offeredPath, ex2.Message);
		}
	}

	private void RememberOffered()
	{
		string offeredPath = OfferedPath;
		if (offeredPath == null)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(offeredPath));
			File.WriteAllLines(offeredPath, _mustOffer.Keys.Order(StringComparer.Ordinal));
		}
		catch (IOException ex)
		{
			_log.LogWarning("could not write {Path}: {Message}", offeredPath, ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			_log.LogWarning("could not write {Path}: {Message}", offeredPath, ex2.Message);
		}
	}

	private bool Offers(string? runId)
	{
		if (!_options.OfferAll)
		{
			if (runId != null && runId.Length > 0)
			{
				return _mustOffer.ContainsKey(runId);
			}
			return false;
		}
		return true;
	}

	public RacerLink(LinkOptions options, ILogger? logger = null)
	{
		_options = options;
		IReadOnlyList<CoreAddress> cores = options.Cores;
		IReadOnlyList<CoreAddress> candidates;
		if (cores == null || cores.Count <= 0)
		{
			IReadOnlyList<CoreAddress> readOnlyList = new _003C_003Ez__ReadOnlySingleElementList<CoreAddress>(new CoreAddress
			{
				Host = options.Host,
				Port = options.Port,
				Fingerprint = options.Credential.Fingerprint
			});
			candidates = readOnlyList;
		}
		else
		{
			candidates = cores;
		}
		_cores = new Failover<CoreAddress>(candidates);
		_log = logger ?? NullLogger.Instance;
		_clock = new CompanionClock(options.Clock);
		string runsRoot = options.RunsRoot;
		_library = ((runsRoot != null && runsRoot.Length > 0) ? new RunLibrary(runsRoot) : null);
		LoadOffered();
		string runsRoot2 = options.RunsRoot;
		_arrivals = new ArrivalQueue((runsRoot2 != null && runsRoot2.Length > 0) ? Path.Combine(runsRoot2, "pending-arrivals.json") : null, _log);
		string runsRoot3 = options.RunsRoot;
		_crewEvents = new CrewQueue((runsRoot3 != null && runsRoot3.Length > 0) ? Path.Combine(runsRoot3, "pending-crew.json") : null, _log);
		_client = new MqttClientFactory().CreateMqttClient();
		_client.ApplicationMessageReceivedAsync += OnInboundAsync;
		_resend = new Timer((object? _) =>
		{
			if (_client.IsConnected)
			{
				_ = ResendPendingAsync();
			}
		}, null, ResendEvery, ResendEvery);
		_client.DisconnectedAsync += OnDisconnectedAsync;
		_liveHz = Math.Max(0.01, options.LiveHz);
		_outbound = Channel.CreateBounded<PositionUpdate>(new BoundedChannelOptions(64)
		{
			FullMode = BoundedChannelFullMode.DropOldest,
			SingleReader = true
		});
	}

	public void Start(string? runId = null, string? container = null, bool replaying = false)
	{
		_runId = runId;
		_container = container;
		_replaying = replaying;
		_cts = new CancellationTokenSource();
		_pump = Task.Run(() => PumpAsync(_cts.Token));
	}

	public void Offer(PositionUpdate update)
	{
		DateTime utcNow = _clock.UtcNow;
		if (!ShouldPublish(utcNow))
		{
			return;
		}
		_lastLivePublish = utcNow;
		if (_state == LinkState.Connected)
		{
			_outbound.Writer.TryWrite(update);
			LivePublished++;
			return;
		}
		_gap.Enqueue(update);
		while (_gap.Count > _options.GapBufferSamples)
		{
			_gap.TryDequeue(out PositionUpdate _);
		}
	}

	private bool ShouldPublish(DateTime now)
	{
		if (_reporting.Mode == ReportingMode.Aligned)
		{
			if (!(_lastLivePublish == default(DateTime)))
			{
				return _reporting.CrossedBoundary(_lastLivePublish, now);
			}
			return true;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(1.0 / Math.Max(0.01, _liveHz));
		return now - _lastLivePublish >= timeSpan;
	}

	private async Task PumpAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			if (!_client.IsConnected && !(await TryConnectAsync(token).ConfigureAwait(continueOnCapturedContext: false)))
			{
				if (_state == LinkState.Rejected)
				{
					break;
				}
				if (_cores.Failed())
				{
					try
					{
						await Task.Delay(_options.ReconnectDelay, token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException)
					{
						break;
					}
				}
				continue;
			}
			try
			{
				TaskCompletionSource taskCompletionSource = (_wake = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously));
				if (_pendingRead == null)
				{
					_pendingRead = _outbound.Reader.ReadAsync(token).AsTask();
				}
				if (await Task.WhenAny(_pendingRead, taskCompletionSource.Task).ConfigureAwait(continueOnCapturedContext: false) == _pendingRead)
				{
					PositionUpdate payload = await _pendingRead.ConfigureAwait(continueOnCapturedContext: false);
					_pendingRead = null;
					await PublishAsync(Topics.Position(Uuid), payload, ProtocolJsonContext.Default.PositionUpdate, MqttQualityOfServiceLevel.AtMostOnce).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex3)
			{
				_log.LogDebug("publish failed: {Message}", ex3.Message);
				SetState(LinkState.Disconnected);
			}
		}
	}

	private async Task<bool> TryConnectAsync(CancellationToken token)
	{
		if (_restartCores)
		{
			_cores.Restart();
			_restartCores = false;
		}
		CoreAddress core = _cores.Current;
		SetState(LinkState.Connecting);
		try
		{
			byte[] willPayload = JsonSerializer.SerializeToUtf8Bytes(OfflineStatus(), ProtocolJsonContext.Default.RacerStatus);
			using CancellationTokenSource attempt = CancellationTokenSource.CreateLinkedTokenSource(token);
			attempt.CancelAfter(_options.ConnectTimeout);
			MqttClientConnectResult mqttClientConnectResult = await _client.ConnectAsync(new MqttClientOptionsBuilder().WithTcpServer(core.Host, core.Port).WithPolicy(Tls).WithClientId(Uuid)
				.WithCredentials(Uuid, _options.Credential.Key)
				.WithCleanSession()
				.WithWillTopic(Topics.Status(Uuid))
				.WithWillPayload(willPayload)
				.WithWillQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
				.WithWillRetain()
				.Build(), attempt.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (mqttClientConnectResult.ResultCode != MqttClientConnectResultCode.Success)
			{
				_log.LogWarning("Core refused the connection: {Code}", mqttClientConnectResult.ResultCode);
				SetState(LinkState.Rejected);
				return false;
			}
		}
		catch (Exception ex)
		{
			_log.LogDebug("could not reach the Core at {Core}: {Message}", core.Describe(), ex.Message);
			SetState(LinkState.Disconnected);
			return false;
		}
		_restartCores = true;
		await AnnounceAsync().ConfigureAwait(continueOnCapturedContext: false);
		_crewTeam = null;
		await SubscribeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await ReconcileWatchedAsync(fresh: true).ConfigureAwait(continueOnCapturedContext: false);
		await PublishCatalogueAsync().ConfigureAwait(continueOnCapturedContext: false);
		await DrainGapAsync().ConfigureAwait(continueOnCapturedContext: false);
		SetState(LinkState.Connected);
		ResendPendingAsync();
		return true;
	}

	private async Task AnnounceAsync()
	{
		await PublishAsync(Topics.Hello(Uuid), new RacerHello
		{
			Uuid = Uuid,
			DisplayName = _options.DisplayName,
			Version = _options.Version,
			RecordRateHz = _options.RecordRateHz,
			LiveRateHz = (int)Math.Max(1.0, _liveHz),
			SentUtcMicros = ProtocolTime.ToMicros(_clock.UtcNow)
		}, ProtocolJsonContext.Default.RacerHello, MqttQualityOfServiceLevel.AtLeastOnce, retain: true).ConfigureAwait(continueOnCapturedContext: false);
		await PublishStatusAsync(RacerActivity.Recording, 0L).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task DrainGapAsync()
	{
		if (!_gap.IsEmpty)
		{
			List<PositionUpdate> samples = new List<PositionUpdate>();
			PositionUpdate result;
			while (_gap.TryDequeue(out result))
			{
				samples.Add(result);
			}
			if (samples.Count != 0)
			{
				bool complete = samples.Count < _options.GapBufferSamples;
				RacerLink racerLink = this;
				string topic = Topics.PositionGap(Uuid);
				PositionGap positionGap = new PositionGap
				{
					Uuid = Uuid,
					FromUtcMicros = samples[0].TUtcMicros,
					ToUtcMicros = samples[samples.Count - 1].TUtcMicros,
					Samples = samples,
					Complete = complete
				};
				await racerLink.PublishAsync(topic, positionGap, ProtocolJsonContext.Default.PositionGap, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
				_log.LogInformation("backfilled {Count} samples{Partial}", samples.Count, complete ? "" : " (partial)");
			}
		}
	}

	public Task PublishStatusAsync(RacerActivity activity, long samplesRecorded = 0L)
	{
		return PublishAsync(Topics.Status(Uuid), new RacerStatus
		{
			Uuid = Uuid,
			Activity = activity,
			Container = _container,
			Clock = _clock.Quality,
			ClockUncertaintyMicros = _clock.UncertaintyMicros,
			RunId = _runId,
			SamplesRecorded = samplesRecorded,
			Replayed = _replaying,
			SentUtcMicros = ProtocolTime.ToMicros(_clock.UtcNow)
		}, ProtocolJsonContext.Default.RacerStatus, MqttQualityOfServiceLevel.AtLeastOnce, retain: true);
	}

	private RacerStatus OfflineStatus()
	{
		return new RacerStatus
		{
			Uuid = Uuid,
			Activity = RacerActivity.Offline,
			Clock = _clock.Quality,
			ClockUncertaintyMicros = _clock.UncertaintyMicros,
			Replayed = _replaying,
			SentUtcMicros = ProtocolTime.ToMicros(_clock.UtcNow)
		};
	}

	public static bool CoreCountsReady(RaceState race, string uuid)
	{
		if (RacePhases.CollectsReadiness(race) && race.Field.Contains(uuid, StringComparer.Ordinal))
		{
			return !race.AwaitingReady.Contains(uuid, StringComparer.Ordinal);
		}
		return false;
	}

	private void OnHandoff(ReadOnlySequence<byte> payload)
	{
		CoreHandoff coreHandoff = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.CoreHandoff);
		if ((object)coreHandoff != null)
		{
			_log.LogInformation("Asked to join {Target}: {Reason}", coreHandoff.Target.Describe(), coreHandoff.Reason);
			HandoffReceived?.Invoke(coreHandoff);
		}
	}

	private async Task OnNoticeAsync(ReadOnlySequence<byte> payload)
	{
		RacerNotice notice = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.RacerNotice);
		if ((object)notice != null)
		{
			_log.LogInformation("Notice {Id} ({Kind}): {Text}", notice.NoticeId, notice.Kind, notice.Text);
			await ReportAsync(notice.NoticeId, AckState.Delivered, null).ConfigureAwait(continueOnCapturedContext: false);
			NoticeReceived?.Invoke(notice);
		}
	}

	public async Task<bool> AnswerNoticeAsync(string noticeId, AckState state, string? reason = null)
	{
		if (!NoticeRules.MayBeReportedByARacer(state))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(noticeId))
		{
			return false;
		}
		await ReportAsync(noticeId, state, reason).ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	private Task ReportAsync(string noticeId, AckState state, string? reason)
	{
		return PublishAsync(Topics.NoticeAck(Uuid), new NoticeAck
		{
			NoticeId = noticeId,
			Uuid = Uuid,
			State = state,
			Reason = reason,
			AtUtcMicros = ProtocolTime.ToMicros(_clock.UtcNow)
		}, ProtocolJsonContext.Default.NoticeAck, MqttQualityOfServiceLevel.AtLeastOnce);
	}

	private async Task SubscribeAsync()
	{
		string[] array = new string[25]
		{
			Topics.Run(Uuid),
			Topics.EventDesk(Uuid),
			Topics.EventAck(Uuid),
			Topics.Control(Uuid),
			Topics.Place(Uuid),
			Topics.PartyState(Uuid),
			Topics.PartyAck(Uuid),
			Topics.PartyPositions(Uuid),
			Topics.SnapshotRequest(Uuid),
			Topics.FileRequest(Uuid),
			Topics.Membership(Uuid),
			"race/reporting",
			Topics.Notice(Uuid),
			Topics.Handoff(Uuid),
			Topics.LeadResult(Uuid),
			Topics.ReplayLibraryResponse(Uuid),
			Topics.ReplayTrackResponse(Uuid),
			Topics.Brief(Uuid),
			Topics.ArrivalAck(Uuid),
			Topics.RadarResponse(Uuid),
			Topics.Near(Uuid),
			Topics.CrewAck(Uuid),
			"core/maps",
			Topics.MapResponse(Uuid),
			Topics.MapUploadResponse(Uuid)
		};
		foreach (string filter in array)
		{
			try
			{
				await _client.SubscribeAsync(new MqttTopicFilterBuilder().WithTopic(filter).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce).Build()).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				_log.LogError(exception, "could not subscribe to {Filter} - this racer cannot be controlled", filter);
			}
		}
	}

	private async Task OnInboundAsync(MqttApplicationMessageReceivedEventArgs args)
	{
		string topic = args.ApplicationMessage.Topic;
		ReadOnlySequence<byte> sequence = args.ApplicationMessage.Payload;
		_log.LogDebug("inbound {Topic} ({Bytes} bytes)", topic, sequence.Length);
		try
		{
			if (topic == Topics.Membership(Uuid))
			{
				await OnMembershipAsync(sequence).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			string raceGroup = _raceGroup;
			if (raceGroup != null && raceGroup.Length > 0 && topic == Topics.GroupState(raceGroup))
			{
				OnRaceState(sequence);
				return;
			}
			string text = _watched.FirstOrDefault((string p) => topic == Topics.PartitionPositions(p));
			if (text != null)
			{
				OnPartitionFrame(text, sequence);
				return;
			}
			if (topic == "race/reporting")
			{
				OnReporting(sequence);
				return;
			}
			if (topic == Topics.PartyPositions(Uuid))
			{
				PositionFrame partyFrame;
				try
				{
					partyFrame = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in sequence), ProtocolJsonContext.Default.PositionFrame);
				}
				catch (JsonException)
				{
					partyFrame = null;
				}
				if (partyFrame != null)
				{
					PartyPositions?.Invoke(partyFrame);
				}
				return;
			}
			if (topic == Topics.PartyState(Uuid))
			{
				PartyState partyState = Uplink.Protocol.PartyState.FromBytes(BuffersExtensions.ToArray(in sequence));
				if (partyState != null)
				{
					Party = partyState;
					PartyChanged?.Invoke(partyState);
				}
				return;
			}
			if (topic == Topics.PartyAck(Uuid))
			{
				PartyReply partyReply = PartyReply.FromBytes(BuffersExtensions.ToArray(in sequence));
				if (partyReply != null && _partyWaiting.TryRemove(partyReply.RequestId, out TaskCompletionSource<PartyReply> waiting))
				{
					waiting.TrySetResult(partyReply);
				}
				return;
			}
			if (topic == Topics.Run(Uuid))
			{
				RacerRun racerRun = RacerRun.FromBytes(BuffersExtensions.ToArray(in sequence));
				if (racerRun != null)
				{
					Run = racerRun;
					RunChanged?.Invoke(racerRun);
				}
				return;
			}
			if (topic == Topics.EventDesk(Uuid))
			{
				EventDeskState deskState = EventDeskState.FromBytes(BuffersExtensions.ToArray(in sequence));
				if (deskState != null)
				{
					EventDesk = deskState;
					EventDeskChanged?.Invoke(deskState);
				}
				return;
			}
			if (topic == Topics.EventAck(Uuid))
			{
				EventReply eventReply = EventReply.FromBytes(BuffersExtensions.ToArray(in sequence));
				if (eventReply != null && _eventWaiting.TryRemove(eventReply.RequestId, out TaskCompletionSource<EventReply> eventWaiter))
				{
					eventWaiter.TrySetResult(eventReply);
				}
				return;
			}
			if (topic == Topics.Place(Uuid))
			{
				RacerPlace place = RacerPlace.FromBytes(BuffersExtensions.ToArray(in sequence));
				if (place != null)
				{
					PlaceChanged?.Invoke(place);
				}
				return;
			}
			if (topic == Topics.Notice(Uuid))
			{
				await OnNoticeAsync(sequence).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			if (topic == Topics.Handoff(Uuid))
			{
				OnHandoff(sequence);
				return;
			}
			if (topic == Topics.Control(Uuid))
			{
				OnControl(sequence);
				return;
			}
			if (topic == Topics.LeadResult(Uuid))
			{
				OnLeadResult(sequence);
				return;
			}
			if (topic == Topics.ReplayLibraryResponse(Uuid))
			{
				OnReplayLibrary(sequence);
				return;
			}
			if (topic == Topics.ReplayTrackResponse(Uuid))
			{
				OnReplayTrack(sequence);
				return;
			}
			if (topic == "core/maps")
			{
				OnCoreMaps(sequence);
				return;
			}
			if (topic == Topics.MapResponse(Uuid))
			{
				OnMapChunk(sequence);
				return;
			}
			if (topic == Topics.MapUploadResponse(Uuid))
			{
				OnMapUploadAnswer(sequence);
				return;
			}
			if (topic == Topics.Brief(Uuid))
			{
				OnBrief(BuffersExtensions.ToArray(in sequence));
				return;
			}
			if (topic == Topics.ArrivalAck(Uuid))
			{
				OnArrivalAck(BuffersExtensions.ToArray(in sequence));
				return;
			}
			if (topic == Topics.CrewAck(Uuid))
			{
				OnCrewAck(BuffersExtensions.ToArray(in sequence));
				return;
			}
			string crewTeam = _crewTeam;
			if (crewTeam != null && topic == Topics.TeamCrew(crewTeam))
			{
				OnTeamCrew(BuffersExtensions.ToArray(in sequence));
			}
			else if (topic == Topics.RadarResponse(Uuid))
			{
				RadarResult radarResult = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in sequence), ProtocolJsonContext.Default.RadarResult);
				if ((object)radarResult != null)
				{
					RadarAnswered?.Invoke(radarResult);
				}
			}
			else if (topic == Topics.Near(Uuid))
			{
				NearFrame nearFrame = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in sequence), ProtocolJsonContext.Default.NearFrame);
				if ((object)nearFrame != null)
				{
					NearChanged?.Invoke(nearFrame);
				}
			}
			else if (topic == Topics.SnapshotRequest(Uuid))
			{
				await OnSnapshotRequestAsync(sequence).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (topic == Topics.FileRequest(Uuid))
			{
				await OnFileRequestAsync(sequence).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (JsonException ex)
		{
			_log.LogWarning("bad payload on {Topic}: {Message}", topic, ex.Message);
		}
		catch (Exception exception)
		{
			_log.LogError(exception, "handling {Topic} failed", topic);
		}
	}

	private async Task OnMembershipAsync(ReadOnlySequence<byte> payload)
	{
		PartitionAssignment assignment = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.PartitionAssignment);
		if ((object)assignment != null)
		{
			_membershipToWatch = assignment;
			await ReconcileWatchedAsync().ConfigureAwait(continueOnCapturedContext: false);
			await FollowRaceGroupAsync(assignment.RaceControlGroup).ConfigureAwait(continueOnCapturedContext: false);
			Func<Task> beforeMembershipIsPublished = BeforeMembershipIsPublished;
			if (beforeMembershipIsPublished != null)
			{
				await beforeMembershipIsPublished().ConfigureAwait(continueOnCapturedContext: false);
			}
			Membership = assignment;
			MembershipChanged?.Invoke(assignment);
		}
	}

	private async Task FollowRaceGroupAsync(string? group)
	{
		if (string.Equals(group, _raceGroup, StringComparison.Ordinal))
		{
			return;
		}
		string previous = _raceGroup;
		if (previous != null && previous.Length > 0)
		{
			try
			{
				await _client.UnsubscribeAsync(Topics.GroupState(previous)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				_log.LogWarning(exception, "could not leave the race in {Group}", previous);
			}
		}
		_raceGroup = group;
		if (group == null || group.Length <= 0)
		{
			_race = null;
			return;
		}
		try
		{
			await _client.SubscribeAsync(new MqttTopicFilterBuilder().WithTopic(Topics.GroupState(group)).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce).Build()).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception2)
		{
			_log.LogError(exception2, "could not join the race in {Group} - this racer will not hear its countdown", group);
		}
	}

	public async Task WatchPartitionsAsync(bool watching)
	{
		Watching = watching;
		await ReconcileWatchedAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task ReconcileWatchedAsync(bool fresh = false)
	{
		await _watchGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (fresh)
			{
				_watched.Clear();
			}
			await ReconcileWatchedLockedAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_watchGate.Release();
		}
	}

	private async Task ReconcileWatchedLockedAsync()
	{
		if (!_client.IsConnected)
		{
			return;
		}
		HashSet<string> hashSet;
		if (Watching)
		{
			PartitionAssignment partitionAssignment = _membershipToWatch ?? Membership;
			if ((object)partitionAssignment != null)
			{
				hashSet = new HashSet<string>(partitionAssignment.Watches, StringComparer.Ordinal);
				goto IL_0061;
			}
		}
		hashSet = new HashSet<string>();
		goto IL_0061;
		IL_0061:
		HashSet<string> wanted = hashSet;
		string[] array = _watched.Except(wanted).ToArray();
		foreach (string gone in array)
		{
			try
			{
				await _client.UnsubscribeAsync(Topics.PartitionPositions(gone)).ConfigureAwait(continueOnCapturedContext: false);
				_watched.Remove(gone);
			}
			catch (Exception exception)
			{
				_log.LogWarning(exception, "could not stop watching {Partition}", gone);
			}
		}
		array = wanted.Except(_watched).ToArray();
		foreach (string gone in array)
		{
			try
			{
				await _client.SubscribeAsync(new MqttTopicFilterBuilder().WithTopic(Topics.PartitionPositions(gone)).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtMostOnce).Build()).ConfigureAwait(continueOnCapturedContext: false);
				_watched.Add(gone);
			}
			catch (Exception exception2)
			{
				_log.LogError(exception2, "could not watch {Partition} - its view will stay empty", gone);
			}
		}
	}

	private void OnPartitionFrame(string partitionId, ReadOnlySequence<byte> payload)
	{
		PositionFrame positionFrame = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.PositionFrame);
		if ((object)positionFrame != null)
		{
			FrameReceived?.Invoke(partitionId, positionFrame);
		}
	}

	private void OnRaceState(ReadOnlySequence<byte> payload)
	{
		RaceState raceState = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.RaceState);
		if ((object)raceState != null)
		{
			if (RacePhases.CollectsReadiness(raceState))
			{
				_readyByCoreGeneration = (CoreCountsReady(raceState, Uuid) ? raceState.Generation : (-1));
			}
			_race = raceState;
			_log.LogInformation("race is {Phase} (generation {Generation})", raceState.Phase, raceState.Generation);
			RaceChanged?.Invoke(raceState);
		}
	}

	private void OnReporting(ReadOnlySequence<byte> payload)
	{
		ReportingPolicy reportingPolicy = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.ReportingPolicy);
		if ((object)reportingPolicy != null)
		{
			Reporting = reportingPolicy;
		}
	}

	private void OnControl(ReadOnlySequence<byte> payload)
	{
		RacerControl racerControl = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.RacerControl);
		if ((object)racerControl != null)
		{
			double? liveHz = racerControl.LiveHz;
			if (liveHz.HasValue)
			{
				double valueOrDefault = liveHz.GetValueOrDefault();
				LiveHz = valueOrDefault;
			}
			if (racerControl.Command != RacerCommand.None)
			{
				_log.LogInformation("Core says {Command}", racerControl.Command);
				ControlReceived?.Invoke(racerControl);
			}
		}
	}

	private async Task OnSnapshotRequestAsync(ReadOnlySequence<byte> payload)
	{
		SnapshotRequest request = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.SnapshotRequest);
		if ((object)request == null)
		{
			return;
		}
		if (_library == null)
		{
			await PublishAsync(Topics.SnapshotResponse(Uuid), new SnapshotChunk
			{
				RequestId = request.RequestId,
				Uuid = Uuid,
				RunId = request.RunId,
				Sequence = 0,
				Final = true,
				Samples = Array.Empty<PositionUpdate>(),
				Error = "this companion has no runs folder configured, so it can serve nothing"
			}, ProtocolJsonContext.Default.SnapshotChunk, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		if (!Offers(request.RunId))
		{
			await PublishAsync(Topics.SnapshotResponse(Uuid), new SnapshotChunk
			{
				RequestId = request.RequestId,
				Uuid = Uuid,
				RunId = request.RunId,
				Sequence = 0,
				Final = true,
				Samples = Array.Empty<PositionUpdate>(),
				Error = "this racer does not offer that run"
			}, ProtocolJsonContext.Default.SnapshotChunk, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		long sent = 0L;
		foreach (SnapshotChunk chunk in _library.Serve(request, _clock.Quality))
		{
			await PublishAsync(Topics.SnapshotResponse(Uuid), chunk, ProtocolJsonContext.Default.SnapshotChunk, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			sent += chunk.Samples.Count;
			if (!_client.IsConnected)
			{
				break;
			}
		}
		_log.LogInformation("served {Count} samples for {Run} (request {Request})", sent, request.RunId ?? "a range", request.RequestId);
		RunServed?.Invoke(request.RunId ?? "", sent);
	}

	private async Task OnFileRequestAsync(ReadOnlySequence<byte> payload)
	{
		RunFileRequest request = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.RunFileRequest);
		if ((object)request != null)
		{
			RunFileChunk chunk;
			if (_library == null)
			{
				chunk = new RunFileChunk
				{
					RequestId = request.RequestId,
					Uuid = Uuid,
					RunId = request.RunId,
					FileName = request.FileName,
					Offset = request.Offset,
					TotalBytes = 0L,
					Error = "this companion has no runs folder configured, so it can serve nothing"
				};
			}
			else
			{
				chunk = ((!Offers(request.RunId)) ? new RunFileChunk
				{
					RequestId = request.RequestId,
					Uuid = Uuid,
					RunId = request.RunId,
					FileName = request.FileName,
					Offset = request.Offset,
					TotalBytes = 0L,
					Error = "this racer does not offer that run"
				} : _library.ReadFile(request));
			}
			await PublishAsync(Topics.FileResponse(Uuid), chunk, ProtocolJsonContext.Default.RunFileChunk, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			if (chunk.Error != null)
			{
				_log.LogWarning("refused {File} of {Run}: {Error}", request.FileName, request.RunId, chunk.Error);
			}
		}
	}

	public async Task<bool> ConfirmReadyAsync(bool ready, string? reason = null)
	{
		RaceState race = _race;
		if ((object)race == null || !RacePhases.CollectsReadiness(race))
		{
			return false;
		}
		_ready = ready;
		_readyGeneration = race.Generation;
		await PublishAsync(Topics.Ready(Uuid), new ReadyConfirmation
		{
			Uuid = Uuid,
			Generation = race.Generation,
			Ready = ready,
			Reason = reason,
			SentUtcMicros = ProtocolTime.ToMicros(_clock.UtcNow)
		}, ProtocolJsonContext.Default.ReadyConfirmation, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
		_log.LogInformation("confirmed {Ready} for generation {Generation}", ready ? "ready" : "not ready", race.Generation);
		return true;
	}

	public async Task<OperatorResult> AskAsync(OperatorCommand command, CancellationToken token = default(CancellationToken))
	{
		if (!_client.IsConnected)
		{
			return new OperatorResult
			{
				Ok = false,
				Error = "this panel is not connected to a Core"
			};
		}
		string id = Guid.NewGuid().ToString("N").Substring(0, 12);
		TaskCompletionSource<OperatorResult> waiter = new TaskCompletionSource<OperatorResult>(TaskCreationOptions.RunContinuationsAsynchronously);
		_leadWaiting[id] = waiter;
		try
		{
			await PublishAsync(Topics.LeadCommand(Uuid), command with
			{
				RequestId = id
			}, ProtocolJsonContext.Default.OperatorCommand, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
			timeout.CancelAfter(LeadReplyTimeout);
			try
			{
				return await waiter.Task.WaitAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				return new OperatorResult
				{
					Ok = false,
					Error = $"the Core did not answer within {LeadReplyTimeout.TotalSeconds:0} s"
				};
			}
		}
		catch (Exception ex2)
		{
			return new OperatorResult
			{
				Ok = false,
				Error = "could not ask the Core: " + ex2.Message
			};
		}
		finally
		{
			_leadWaiting.TryRemove(id, out TaskCompletionSource<OperatorResult> _);
		}
	}

	private void OnLeadResult(ReadOnlySequence<byte> payload)
	{
		OperatorResult operatorResult = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.OperatorResult);
		if ((object)operatorResult != null)
		{
			if (_leadWaiting.TryRemove(operatorResult.RequestId, out TaskCompletionSource<OperatorResult> value))
			{
				value.TrySetResult(operatorResult);
				return;
			}
			_log.LogDebug("a lobby answer arrived for {Id}, which nobody is waiting for", operatorResult.RequestId);
		}
	}

	public Task<ReplayLibrary?> AskReplaysAsync(CancellationToken token = default(CancellationToken))
	{
		return QuestionAsync(_replaysWaiting, Topics.ReplayLibraryRequest(Uuid), (string id) => new LibraryRequest
		{
			RequestId = id
		}, ProtocolJsonContext.Default.LibraryRequest, token);
	}

	public Task<TrackSegment?> GetReplayTrackAsync(TrackRequest request, CancellationToken token = default(CancellationToken))
	{
		return QuestionAsync(_tracksWaiting, Topics.ReplayTrackRequest(Uuid), (string id) => request with
		{
			RequestId = id
		}, ProtocolJsonContext.Default.TrackRequest, token);
	}

	private async Task<TAnswer?> QuestionAsync<TQuestion, TAnswer>(ConcurrentDictionary<string, TaskCompletionSource<TAnswer>> waiting, string topic, Func<string, TQuestion> question, JsonTypeInfo<TQuestion> info, CancellationToken token) where TAnswer : class
	{
		if (!_client.IsConnected)
		{
			return null;
		}
		string id = Guid.NewGuid().ToString("N").Substring(0, 12);
		TaskCompletionSource<TAnswer> waiter = (waiting[id] = new TaskCompletionSource<TAnswer>(TaskCreationOptions.RunContinuationsAsynchronously));
		try
		{
			await PublishAsync(topic, question(id), info, MqttQualityOfServiceLevel.AtLeastOnce).ConfigureAwait(continueOnCapturedContext: false);
			using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
			timeout.CancelAfter(ReplayReplyTimeout);
			try
			{
				return await waiter.Task.WaitAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				return null;
			}
		}
		catch (Exception exception)
		{
			_log.LogWarning(exception, "could not ask the Core on {Topic}", topic);
			return null;
		}
		finally
		{
			waiting.TryRemove(id, out TaskCompletionSource<TAnswer> _);
		}
	}

	private void OnCoreMaps(ReadOnlySequence<byte> payload)
	{
		CoreMapList coreMapList = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.CoreMapList);
		if ((object)coreMapList != null)
		{
			CoreMaps = coreMapList.Maps;
			CoreMapsChanged?.Invoke(coreMapList.Maps);
		}
	}

	public Task<(byte[]? Package, string Revision, string? Error)> FetchMapAsync(Guid mapId, string revision = "", string lobby = "", CancellationToken token = default(CancellationToken))
	{
		return MapTransfers.FetchAsync((MapPackageRequest request, CancellationToken t) => QuestionAsync(_mapChunksWaiting, Topics.MapRequest(Uuid), (string id) => request with
		{
			RequestId = id
		}, ProtocolJsonContext.Default.MapPackageRequest, t), mapId, revision, lobby, token);
	}

	public Task<MapUploadAnswer> ShareMapAsync(byte[] package, string lobby, CancellationToken token = default(CancellationToken))
	{
		return MapTransfers.PutAsync(SendMapUploadAsync, package, lobby, token);
	}

	public Task<MapUploadAnswer> UnshareMapAsync(Guid mapId, string lobby, CancellationToken token = default(CancellationToken))
	{
		return MapTransfers.RemoveAsync(SendMapUploadAsync, mapId, lobby, token);
	}

	private Task<MapUploadAnswer?> SendMapUploadAsync(MapUpload upload, CancellationToken token)
	{
		return QuestionAsync(_mapUploadsWaiting, Topics.MapUpload(Uuid), (string id) => upload with
		{
			RequestId = id
		}, ProtocolJsonContext.Default.MapUpload, token);
	}

	private void OnMapChunk(ReadOnlySequence<byte> payload)
	{
		MapPackageChunk mapPackageChunk = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.MapPackageChunk);
		if ((object)mapPackageChunk != null && _mapChunksWaiting.TryRemove(mapPackageChunk.RequestId, out TaskCompletionSource<MapPackageChunk> value))
		{
			value.TrySetResult(mapPackageChunk);
		}
	}

	private void OnMapUploadAnswer(ReadOnlySequence<byte> payload)
	{
		MapUploadAnswer mapUploadAnswer = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.MapUploadAnswer);
		if ((object)mapUploadAnswer != null && _mapUploadsWaiting.TryRemove(mapUploadAnswer.RequestId, out TaskCompletionSource<MapUploadAnswer> value))
		{
			value.TrySetResult(mapUploadAnswer);
		}
	}

	private void OnReplayLibrary(ReadOnlySequence<byte> payload)
	{
		ReplayLibrary replayLibrary = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.ReplayLibrary);
		if ((object)replayLibrary != null && _replaysWaiting.TryRemove(replayLibrary.RequestId, out TaskCompletionSource<ReplayLibrary> value))
		{
			value.TrySetResult(replayLibrary);
		}
	}

	private void OnReplayTrack(ReadOnlySequence<byte> payload)
	{
		TrackSegment trackSegment = JsonSerializer.Deserialize(BuffersExtensions.ToArray(in payload), ProtocolJsonContext.Default.TrackSegment);
		if ((object)trackSegment != null && _tracksWaiting.TryRemove(trackSegment.RequestId, out TaskCompletionSource<TrackSegment> value))
		{
			value.TrySetResult(trackSegment);
		}
	}

	public Task PublishCatalogueAsync()
	{
		RunCatalogue runCatalogue = _library?.Catalogue(Uuid, _clock.UtcNow) ?? new RunCatalogue
		{
			Uuid = Uuid,
			Runs = Array.Empty<RunSummary>(),
			SentUtcMicros = ProtocolTime.ToMicros(_clock.UtcNow)
		};
		runCatalogue = runCatalogue with { Runs = runCatalogue.Runs.Where((RunSummary run) => Offers(run.RunId)).ToList() };
		return PublishAsync(Topics.Runs(Uuid), runCatalogue, ProtocolJsonContext.Default.RunCatalogue, MqttQualityOfServiceLevel.AtLeastOnce, retain: true);
	}

	private async Task PublishAsync<T>(string topic, T payload, JsonTypeInfo<T> info, MqttQualityOfServiceLevel qos, bool retain = false)
	{
		if (_client.IsConnected)
		{
			await _client.PublishBinaryAsync(topic, JsonSerializer.SerializeToUtf8Bytes(payload, info), qos, retain).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs args)
	{
		if (_state != LinkState.Rejected)
		{
			SetState(LinkState.Disconnected);
		}
		_wake?.TrySetResult();
		return Task.CompletedTask;
	}

	private void SetState(LinkState state)
	{
		if (_state != state)
		{
			_state = state;
			StateChanged?.Invoke(state);
		}
	}

	public async ValueTask DisposeAsync()
	{
		await _resend.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (_cts != null)
		{
			await _cts.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (_pump != null)
			{
				try
				{
					await _pump.ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception)
				{
				}
			}
			_cts.Dispose();
			_cts = null;
		}
		_client.DisconnectedAsync -= OnDisconnectedAsync;
		if (_client.IsConnected)
		{
			try
			{
				await PublishStatusAsync(RacerActivity.Offline, 0L).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
			}
			try
			{
				await _client.DisconnectAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
			}
		}
		_client.Dispose();
	}
}
