using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Uplink.Protocol;
using Uplink.Core.Lobbies;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Core.Races;
using Uplink.Core.Standings;

namespace Uplink.Core;

/// <summary>A message for the broker to deliver.</summary>
public sealed record Outbound(string Topic, byte[] Payload, bool Retain, bool Reliable);

/// <summary>A racer the Core is talking to right now.</summary>
public sealed record Presence(string Uuid, string DisplayName, string? Version, RacerActivity Activity, string? Container, DateTime SinceUtc, DateTime LastHeardUtc);

/// <summary>
/// The Core's brain. Every message from a racer comes through here, under one lock, and every
/// answer goes back out through <see cref="Send"/> after the lock is released. One lock is plenty:
/// the work per message is small, and it keeps lobbies, races and memberships consistent.
/// </summary>
public sealed class CoreHub
{
	public const string Version = "Uplink Core 0.1.0";

	private readonly object _gate = new();
	private readonly CoreOptions _options;
	private readonly RacerRegistry _racers;
	private readonly LobbyStore _lobbies;
	private readonly MapLibrary _maps;
	private readonly ResultStore _results;
	private readonly ILogger<CoreHub> _log;
	private readonly TimeProvider _time;
	private readonly Dictionary<string, Race> _races = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Presence> _online = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Dictionary<string, PositionUpdate>> _latest = new(StringComparer.Ordinal);
	private readonly Dictionary<string, long> _lastRevisionSent = new(StringComparer.Ordinal);
	private long _revision;
	private long _controlGeneration;

	public CoreHub(CoreOptions options, RacerRegistry racers, LobbyStore lobbies, MapLibrary maps, ResultStore results, ILogger<CoreHub> log, TimeProvider? time = null)
	{
		_options = options;
		_racers = racers;
		_lobbies = lobbies;
		_maps = maps;
		_results = results;
		_log = log;
		_time = time ?? TimeProvider.System;
		_maps.CoreMapsChanged += () => Send(RefreshEveryoneOnline());
		_racers.Changed += racer => Send(RefreshMembership(Everyone(racer.Uuid)));
	}

	/// <summary>Set by the broker: delivers messages to racers.</summary>
	public Func<IReadOnlyList<Outbound>, Task>? Deliver { get; set; }

	/// <summary>Each lobby's position frame, for the website's live feed.</summary>
	public event Action<string, PositionFrame>? FrameReady;

	/// <summary>Raised when a race ends and its result is stored.</summary>
	public event Action<RaceResult>? RaceFinished;

	private DateTime Now => _time.GetUtcNow().UtcDateTime;

	public IReadOnlyList<Presence> Online { get { lock (_gate) return _online.Values.ToList(); } }

	public IReadOnlyList<(Lobby Lobby, RaceState Race)> Lobbies
	{
		get
		{
			lock (_gate) return _lobbies.All.Select(l => (l, RaceOf(l.Id).ToWire(l.CollectRuns, Now))).ToList();
		}
	}

	// ---------------------------------------------------------------- connection

	public void Connected(string uuid)
	{
		_racers.Seen(uuid, null);
		List<Outbound> outbound;
		lock (_gate)
		{
			var racer = _racers.Find(uuid);
			_online[uuid] = new Presence(uuid, racer?.DisplayName ?? uuid, null, RacerActivity.Idle, null, Now, Now);
			_lastRevisionSent.Remove(uuid);
			outbound = RefreshMembership([uuid], force: true);
			foreach (var lobby in _lobbies.Of(uuid)) outbound.Add(RaceStateMessage(lobby));
		}
		_log.LogInformation("{Racer} connected", Name(uuid));
		Send(outbound);
	}

	public void Disconnected(string uuid)
	{
		lock (_gate)
		{
			_online.Remove(uuid);
			foreach (var latest in _latest.Values) latest.Remove(uuid);
		}
		_log.LogInformation("{Racer} disconnected", Name(uuid));
	}

	// ---------------------------------------------------------------- inbound

	/// <summary>A message a racer published on racer/&lt;uuid&gt;/&lt;kind&gt;. The broker has already checked the uuid is theirs.</summary>
	public void Inbound(string uuid, string kind, ReadOnlySpan<byte> payload)
	{
		try
		{
			switch (kind)
			{
				case "hello": Hello(uuid, Read(payload, ProtocolJsonContext.Default.RacerHello)); break;
				case "status": Status(uuid, Read(payload, ProtocolJsonContext.Default.RacerStatus)); break;
				case "pos": Position(uuid, Read(payload, ProtocolJsonContext.Default.PositionUpdate)); break;
				case "posgap": break; // back-filled samples: kept by the racer's own recording
				case "ready": Ready(uuid, Read(payload, ProtocolJsonContext.Default.ReadyConfirmation)); break;
				case "cmd": Command(uuid, Read(payload, ProtocolJsonContext.Default.OperatorCommand)); break;
				case "map/req": MapRequest(uuid, Read(payload, ProtocolJsonContext.Default.MapPackageRequest)); break;
				case "map/up": MapUpload(uuid, Read(payload, ProtocolJsonContext.Default.MapUpload)); break;
				default: _log.LogDebug("{Racer} sent {Kind}, which this Core does not handle yet", Name(uuid), kind); break;
			}
		}
		catch (JsonException ex)
		{
			_log.LogWarning("bad {Kind} from {Racer}: {Message}", kind, Name(uuid), ex.Message);
		}
	}

	private static T Read<T>(ReadOnlySpan<byte> payload, JsonTypeInfo<T> info) =>
		JsonSerializer.Deserialize(payload, info) ?? throw new JsonException("empty payload");

	private void Hello(string uuid, RacerHello hello)
	{
		_racers.Seen(uuid, hello.Version);
		lock (_gate)
		{
			if (_online.TryGetValue(uuid, out var p))
				_online[uuid] = p with { Version = hello.Version, LastHeardUtc = Now };
		}
	}

	private void Status(string uuid, RacerStatus status)
	{
		lock (_gate)
		{
			if (status.Activity == RacerActivity.Offline) { _online.Remove(uuid); return; }
			if (_online.TryGetValue(uuid, out var p))
				_online[uuid] = p with { Activity = status.Activity, Container = status.Container, LastHeardUtc = Now };
		}
	}

	private void Position(string uuid, PositionUpdate update)
	{
		if (!string.Equals(update.Uuid, uuid, StringComparison.OrdinalIgnoreCase)) return;
		var outbound = new List<Outbound>();
		lock (_gate)
		{
			if (_online.TryGetValue(uuid, out var p)) _online[uuid] = p with { LastHeardUtc = Now, Container = update.Container ?? p.Container };
			foreach (var lobby in _lobbies.Of(uuid))
			{
				if (!MayPublish(lobby, uuid)) continue;
				if (!_latest.TryGetValue(lobby.Id, out var latest)) _latest[lobby.Id] = latest = new(StringComparer.Ordinal);
				latest[uuid] = update;
				var race = RaceOf(lobby.Id);
				if (race.Observe(update, Now))
				{
					_log.LogInformation("{Racer} passed a gate in {Lobby}: {State}", Name(uuid), lobby.Name, race.States[uuid]);
					if (race.EveryoneDone) outbound.AddRange(EndRace(lobby, race));
					else outbound.Add(RaceStateMessage(lobby));
				}
			}
		}
		Send(outbound);
	}

	private void Ready(string uuid, ReadyConfirmation ready)
	{
		var outbound = new List<Outbound>();
		lock (_gate)
		{
			foreach (var lobby in _lobbies.Of(uuid))
			{
				var race = RaceOf(lobby.Id);
				if (race.Generation != ready.Generation) continue;
				var problem = race.Ready(uuid, ready.Generation, ready.Ready);
				if (problem == null) outbound.Add(RaceStateMessage(lobby));
				else _log.LogDebug("ready from {Racer} ignored: {Problem}", Name(uuid), problem);
			}
		}
		Send(outbound);
	}

	private void MapRequest(string uuid, MapPackageRequest request)
	{
		if (!string.IsNullOrEmpty(request.Lobby))
		{
			lock (_gate)
			{
				if (_lobbies.Find(request.Lobby)?.Has(uuid) != true)
				{
					Send([Message(Topics.MapResponse(uuid), new MapPackageChunk { RequestId = request.RequestId, MapId = request.MapId, Error = "you are not in that lobby" }, ProtocolJsonContext.Default.MapPackageChunk)]);
					return;
				}
			}
		}
		Send([Message(Topics.MapResponse(uuid), _maps.Serve(request), ProtocolJsonContext.Default.MapPackageChunk)]);
	}

	private void MapUpload(string uuid, MapUpload upload)
	{
		var (answer, changed) = _maps.Receive(upload, uuid, Name(uuid),
			lobby => { lock (_gate) return _lobbies.Find(lobby)?.Has(uuid) == true; },
			(lobby, mapId) =>
			{
				lock (_gate)
				{
					var l = _lobbies.Find(lobby);
					if (l == null) return false;
					return l.LeadUuid == uuid || _maps.Find(mapId, lobby)?.SharedBy == uuid;
				}
			});
		var outbound = new List<Outbound> { Message(Topics.MapUploadResponse(uuid), answer, ProtocolJsonContext.Default.MapUploadAnswer) };
		if (changed)
		{
			lock (_gate)
			{
				var lobby = _lobbies.Find(upload.Lobby);
				if (lobby != null) outbound.AddRange(RefreshMembership(lobby.Everyone()));
			}
		}
		Send(outbound);
	}

	// ---------------------------------------------------------------- lobby and race commands

	private void Command(string uuid, OperatorCommand command)
	{
		var outbound = new List<Outbound>();
		OperatorResult result;
		lock (_gate)
		{
			result = Execute(uuid, command, outbound);
		}
		result = new OperatorResult { Ok = result.Ok, RequestId = command.RequestId, Error = result.Error, Detail = result.Detail, PartitionId = result.PartitionId };
		outbound.Insert(0, Message(Topics.LeadResult(uuid), result, ProtocolJsonContext.Default.OperatorResult));
		if (!result.Ok) _log.LogInformation("{Racer}: {Action} refused - {Error}", Name(uuid), command.Action, result.Error);
		Send(outbound);
	}

	private OperatorResult Execute(string uuid, OperatorCommand c, List<Outbound> outbound)
	{
		static OperatorResult Fail(string why) => new() { Ok = false, Error = why };
		static OperatorResult Done(string detail, string? partition = null) => new() { Ok = true, Detail = detail, PartitionId = partition };

		if (c.Action == OperatorAction.CreatePartition)
		{
			var name = (c.Name ?? "").Trim();
			if (name.Length is < 1 or > 40) return Fail("a lobby name is 1 to 40 characters");
			if (_lobbies.All.Count(l => l.LeadUuid == uuid) >= LobbyStore.MaxLobbiesPerLead) return Fail($"you already host {LobbyStore.MaxLobbiesPerLead} lobbies");
			var made = _lobbies.Create(uuid, name);
			outbound.AddRange(RefreshMembership([uuid]));
			_log.LogInformation("{Racer} made lobby {Lobby}", Name(uuid), name);
			return Done($"Made {name}.", made.Id);
		}

		var lobby = _lobbies.Find(c.PartitionId);
		if (lobby == null || !lobby.Has(uuid)) return Fail("you are not in that lobby");
		var isLead = lobby.LeadUuid == uuid;

		switch (c.Action)
		{
			case OperatorAction.LeaveLobby:
			{
				var everyone = lobby.Everyone().ToList();
				if (isLead)
				{
					var heir = lobby.Members.Where(m => m.Uuid != uuid).OrderBy(m => m.JoinedUtc).FirstOrDefault();
					if (heir == null) return Delete(lobby, everyone, outbound);
					lobby.LeadUuid = heir.Uuid;
					lobby.Members.Remove(heir);
				}
				lobby.Members.RemoveAll(m => m.Uuid == uuid);
				_lobbies.Save();
				outbound.AddRange(RefreshMembership(everyone));
				return Done($"Left {lobby.Name}.");
			}
			case OperatorAction.SetLobbyLook:
			{
				var target = c.Uuid ?? uuid;
				if (target != uuid && !isLead) return Fail("only the host changes how others are drawn");
				if (!lobby.Has(target)) return Fail("they are not in this lobby");
				var member = lobby.Member(target);
				if (member == null && target == lobby.LeadUuid)
				{
					member = new LobbyMemberRecord { Uuid = target, JoinedUtc = lobby.CreatedUtc };
					lobby.Members.Add(member);
				}
				member!.Colour = ValidColour(c.Colour) ? c.Colour : null;
				member.Shape = c.Shape;
				_lobbies.Save();
				outbound.AddRange(RefreshMembership(lobby.Everyone()));
				return Done("Look saved.");
			}
		}

		if (!isLead) return Fail("only the lobby's host can do that");

		switch (c.Action)
		{
			case OperatorAction.Invite:
			{
				var racer = _racers.FindByHandle(c.RsiHandle);
				if (racer == null) return Fail($"{c.RsiHandle} has no Uplink account on this Core - they sign up on the website first");
				if (lobby.Has(racer.Uuid)) return Fail($"{racer.RsiHandle} is already in {lobby.Name}");
				if (lobby.Members.Count >= LobbyStore.MaxMembers) return Fail("the lobby is full");
				lobby.Members.Add(new LobbyMemberRecord { Uuid = racer.Uuid, MayPublish = c.Granted ?? true, JoinedUtc = Now });
				_lobbies.Save();
				outbound.AddRange(RefreshMembership(lobby.Everyone()));
				return Done($"{racer.RsiHandle} is in {lobby.Name}.");
			}
			case OperatorAction.Kick:
			{
				var racer = _racers.FindByHandle(c.RsiHandle);
				if (racer == null || lobby.Member(racer.Uuid) == null || racer.Uuid == uuid) return Fail($"{c.RsiHandle} is not a member of {lobby.Name}");
				var everyone = lobby.Everyone().ToList();
				lobby.Members.RemoveAll(m => m.Uuid == racer.Uuid);
				_lobbies.Save();
				outbound.AddRange(RefreshMembership(everyone));
				return Done($"{racer.RsiHandle} removed.");
			}
			case OperatorAction.DeleteLobby:
				return Delete(lobby, lobby.Everyone().ToList(), outbound);
			case OperatorAction.SetLobbySettings:
				if (c.LiveView is { } view) lobby.LiveView = view;
				if (c.CollectRuns is { } collect) lobby.CollectRuns = collect;
				_lobbies.Save();
				outbound.AddRange(RefreshMembership(lobby.Everyone()));
				return Done("Settings saved.");
			case OperatorAction.SetPublishConsent:
				lobby.PublishConsent = c.Granted ?? false;
				_lobbies.Save();
				outbound.AddRange(RefreshMembership(lobby.Everyone()));
				return Done(lobby.PublishConsent ? "Races here may be shown publicly." : "Races here stay private.");
			case OperatorAction.StartPublishing:
			case OperatorAction.StopPublishing:
			{
				var command = c.Action == OperatorAction.StartPublishing ? RacerCommand.StartPublishing : RacerCommand.StopPublishing;
				foreach (var member in lobby.Everyone())
				{
					outbound.Add(Message(Topics.Control(member), new RacerControl
					{
						Uuid = member,
						Command = command,
						Generation = ++_controlGeneration,
						LiveHz = c.LiveHz,
						SentUtcMicros = ProtocolTime.ToMicros(Now)
					}, ProtocolJsonContext.Default.RacerControl));
				}
				return Done(command == RacerCommand.StartPublishing ? "Asked everyone to go live." : "Asked everyone to stop going live.");
			}
			case OperatorAction.Prepare:
			{
				HeldMap? map = null;
				if (c.MapId is { } mapId)
				{
					map = _maps.Find(mapId, lobby.Id);
					if (map == null) return Fail("that map is not on the Core or shared into this lobby");
				}
				var race = RaceOf(lobby.Id);
				var problem = race.Prepare(lobby.Everyone(), c.MatchName ?? c.SessionName, map, Now);
				if (problem != null) return Fail(problem);
				outbound.AddRange(RefreshMembership(lobby.Everyone()));
				outbound.Add(RaceStateMessage(lobby));
				var gates = race.Gates.Count;
				return Done(map == null
					? $"{race.MatchName} prepared with no map - timing needs a map with gates."
					: $"{race.MatchName} prepared on {map.Map.Name} ({gates} gate{(gates == 1 ? "" : "s")}). Racers confirm ready.");
			}
			case OperatorAction.Countdown:
			{
				var race = RaceOf(lobby.Id);
				var problem = race.Countdown(c.Seconds ?? 10, Now);
				if (problem != null) return Fail(problem);
				outbound.Add(RaceStateMessage(lobby));
				return Done($"Countdown started: {race.Field.Count(u => race.States[u] == RacerRaceState.Ready)} racing.");
			}
			case OperatorAction.Finish:
			{
				var race = RaceOf(lobby.Id);
				if (race.Phase is not (RacePhase.Running or RacePhase.CountingDown)) return Fail("no race is running");
				outbound.AddRange(EndRace(lobby, race));
				return Done("Race finished and results saved.");
			}
			case OperatorAction.Reset:
				RaceOf(lobby.Id).Reset();
				outbound.Add(RaceStateMessage(lobby));
				return Done("Race reset.");
			case OperatorAction.SetRacerRaceState:
			{
				if (c.Uuid == null || c.RacerState is not { } state) return Fail("which racer, and what state?");
				var problem = RaceOf(lobby.Id).SetState(c.Uuid, state);
				if (problem != null) return Fail(problem);
				outbound.Add(RaceStateMessage(lobby));
				return Done("Standing set.");
			}
			default:
				return Fail($"{c.Action} is not supported by this Core yet");
		}
	}

	private OperatorResult Delete(Lobby lobby, List<string> everyone, List<Outbound> outbound)
	{
		_lobbies.Remove(lobby.Id);
		_races.Remove(lobby.Id);
		_latest.Remove(lobby.Id);
		_maps.DropLobby(lobby.Id);
		outbound.Add(new Outbound(Topics.GroupState(lobby.Id), [], Retain: true, Reliable: true)); // clears the retained race
		outbound.AddRange(RefreshMembership(everyone));
		return new OperatorResult { Ok = true, Detail = $"{lobby.Name} deleted." };
	}

	private List<Outbound> EndRace(Lobby lobby, Race race)
	{
		race.Finish(Now);
		var start = race.StartsUtc ?? Now;
		var entries = race.Field.Select(u =>
		{
			var racer = _racers.Find(u);
			var state = race.States[u];
			var splits = race.Splits.GetValueOrDefault(u) ?? [];
			return new RaceEntry
			{
				Uuid = u,
				RsiHandle = racer?.RsiHandle ?? u,
				DisplayName = racer?.DisplayName ?? u,
				Outcome = state switch
				{
					RacerRaceState.Finished => "Finished",
					RacerRaceState.Racing => "DidNotFinish",
					RacerRaceState.DidNotStart or RacerRaceState.Entered or RacerRaceState.Ready => "DidNotStart",
					_ => state.ToString()
				},
				ElapsedMs = state == RacerRaceState.Finished && splits.Count > 0 ? (long)(splits[^1] - start).TotalMilliseconds : null,
				SplitsMs = splits.Select(s => (long)(s - start).TotalMilliseconds).ToList()
			};
		}).OrderBy(e => e.ElapsedMs ?? long.MaxValue).ToList();
		var position = 1;
		foreach (var e in entries.Where(e => e.ElapsedMs.HasValue)) e.Position = position++;

		var result = new RaceResult
		{
			RaceId = race.RaceId,
			LobbyId = lobby.Id,
			LobbyName = lobby.Name,
			EventId = lobby.EventId,
			Name = race.MatchName ?? "Race",
			MapId = race.Map?.Map.Id,
			MapName = race.Map?.Map.Name,
			Location = race.Map?.Map.Location,
			GateCount = race.Gates.Count,
			StartUtc = start,
			EndUtc = Now,
			Public = lobby.PublishConsent,
			Entries = entries
		};
		_results.Add(result);
		_log.LogInformation("race {Race} in {Lobby} ended: {Finished} of {Field} finished", result.RaceId, lobby.Name, entries.Count(e => e.Outcome == "Finished"), entries.Count);
		RaceFinished?.Invoke(result);
		return [RaceStateMessage(lobby)];
	}

	// ---------------------------------------------------------------- clock

	/// <summary>Called a few times a second: starts countdowns that have run out, and sends live frames.</summary>
	public void Tick()
	{
		var outbound = new List<Outbound>();
		var frames = new List<(string, PositionFrame)>();
		lock (_gate)
		{
			var now = Now;
			foreach (var lobby in _lobbies.All)
			{
				if (_races.TryGetValue(lobby.Id, out var race) && race.Tick(now))
				{
					_log.LogInformation("race in {Lobby} started", lobby.Name);
					outbound.Add(RaceStateMessage(lobby));
				}
				if (!_latest.TryGetValue(lobby.Id, out var latest) || latest.Count == 0) continue;
				var cutoff = ProtocolTime.ToMicros(now.AddSeconds(-5));
				var fresh = latest.Values.Where(u => u.TUtcMicros >= cutoff).ToList();
				foreach (var stale in latest.Where(kv => kv.Value.TUtcMicros < cutoff).Select(kv => kv.Key).ToList()) latest.Remove(stale);
				if (fresh.Count == 0) continue;
				var set = fresh.GroupBy(u => u.Set).OrderByDescending(g => g.Count()).First().Key;
				var frame = new PositionFrame { TUtcMicros = ProtocolTime.ToMicros(now), Set = set, Racers = fresh.Where(u => u.Set == set).ToList() };
				if (lobby.LiveView != LobbyLiveView.Nobody)
					outbound.Add(new Outbound(Topics.PartitionPositions(lobby.Id), JsonSerializer.SerializeToUtf8Bytes(frame, ProtocolJsonContext.Default.PositionFrame), Retain: false, Reliable: false));
				frames.Add((lobby.Id, frame));
			}
		}
		Send(outbound);
		foreach (var (lobby, frame) in frames) FrameReady?.Invoke(lobby, frame);
	}

	// ---------------------------------------------------------------- what each racer is told

	private Race RaceOf(string lobbyId)
	{
		if (!_races.TryGetValue(lobbyId, out var race)) _races[lobbyId] = race = new Race(lobbyId);
		return race;
	}

	private static bool MayPublish(Lobby lobby, string uuid) => lobby.LeadUuid == uuid || lobby.Member(uuid)?.MayPublish == true;

	private static bool Watches(Lobby lobby, string uuid) => lobby.LiveView switch
	{
		LobbyLiveView.Everyone => true,
		LobbyLiveView.Lead => lobby.LeadUuid == uuid,
		_ => false
	};

	/// <summary>The partition list this racer is subscribed to; the broker checks subscriptions against it.</summary>
	public bool MayWatch(string uuid, string lobbyId)
	{
		lock (_gate) return _lobbies.Find(lobbyId) is { } l && l.Has(uuid) && Watches(l, uuid);
	}

	public bool InLobby(string uuid, string lobbyId)
	{
		lock (_gate) return _lobbies.Find(lobbyId)?.Has(uuid) == true;
	}

	private PartitionAssignment AssignmentFor(string uuid)
	{
		var racer = _racers.Find(uuid);
		var mine = _lobbies.Of(uuid).OrderBy(l => l.CreatedUtc).ToList();
		var raceGroup = mine.FirstOrDefault(l => _races.TryGetValue(l.Id, out var r) && r.Phase != RacePhase.Idle && r.Field.Contains(uuid))
			?? mine.OrderByDescending(l => l.Member(uuid)?.JoinedUtc ?? l.CreatedUtc).FirstOrDefault();
		var coreMaps = _maps.CoreMaps.Select(m => m.Summary()).ToList();
		return new PartitionAssignment
		{
			Uuid = uuid,
			CoreVersion = Version,
			Partitions = mine.Select(l => l.Id).ToList(),
			PublishesIn = mine.Where(l => MayPublish(l, uuid)).Select(l => l.Id).ToList(),
			Leads = mine.Where(l => l.LeadUuid == uuid).Select(l => l.Id).ToList(),
			Watches = mine.Where(l => Watches(l, uuid)).Select(l => l.Id).ToList(),
			RaceControlGroup = raceGroup?.Id,
			Revision = ++_revision,
			RsiHandle = racer?.RsiHandle,
			DisplayName = racer?.DisplayName,
			MayWatchRecords = true,
			Lobbies = mine.Where(l => l.LeadUuid == uuid).Select(Describe).ToList(),
			Joined = mine.Where(l => l.LeadUuid != uuid).Select(Describe).ToList(),
			Maps = coreMaps,
			SentUtcMicros = ProtocolTime.ToMicros(Now)
		};
	}

	private LobbyDescriptor Describe(Lobby lobby) => new()
	{
		PartitionId = lobby.Id,
		Name = lobby.Name,
		PublishConsent = lobby.PublishConsent,
		LiveView = lobby.LiveView,
		CollectRuns = lobby.CollectRuns,
		Maps = _maps.LobbyMaps(lobby.Id).Select(m => m.Summary()).ToList(),
		Members = lobby.Everyone().Select(u =>
		{
			var racer = _racers.Find(u);
			var member = lobby.Member(u);
			return new LobbyMember
			{
				Uuid = u,
				RsiHandle = racer?.RsiHandle,
				DisplayName = racer?.DisplayName,
				IsLead = u == lobby.LeadUuid,
				MayPublish = MayPublish(lobby, u),
				Colour = member?.Colour,
				Shape = member?.Shape
			};
		}).ToList()
	};

	private List<Outbound> RefreshMembership(IEnumerable<string> uuids, bool force = false)
	{
		var outbound = new List<Outbound>();
		foreach (var uuid in uuids.Distinct())
		{
			if (!force && !_online.ContainsKey(uuid)) continue; // retained: they get it when they connect
			var assignment = AssignmentFor(uuid);
			_lastRevisionSent[uuid] = assignment.Revision;
			outbound.Add(Message(Topics.Membership(uuid), assignment, ProtocolJsonContext.Default.PartitionAssignment, retain: true));
		}
		return outbound;
	}

	private List<Outbound> RefreshEveryoneOnline()
	{
		lock (_gate) return RefreshMembership(_online.Keys.ToList());
	}

	private IEnumerable<string> Everyone(string uuid)
	{
		lock (_gate) return _lobbies.Of(uuid).SelectMany(l => l.Everyone()).Append(uuid).Distinct().ToList();
	}

	private Outbound RaceStateMessage(Lobby lobby) =>
		Message(Topics.GroupState(lobby.Id), RaceOf(lobby.Id).ToWire(lobby.CollectRuns, Now), ProtocolJsonContext.Default.RaceState, retain: true);

	private static Outbound Message<T>(string topic, T payload, JsonTypeInfo<T> info, bool retain = false) =>
		new(topic, JsonSerializer.SerializeToUtf8Bytes(payload, info), retain, Reliable: true);

	private static bool ValidColour(string? colour) =>
		colour is { Length: 7 } && colour[0] == '#' && colour.Skip(1).All(char.IsAsciiHexDigit);

	private string Name(string uuid) => _racers.Find(uuid)?.RsiHandle ?? uuid;

	private void Send(IReadOnlyList<Outbound> outbound)
	{
		if (outbound.Count == 0 || Deliver == null) return;
		_ = Deliver(outbound).ContinueWith(t => _log.LogError(t.Exception, "delivery failed"), TaskContinuationOptions.OnlyOnFaulted);
	}
}
