using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Core.Races;
using Uplink.Core.Standings;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>A message for the broker to deliver.</summary>
public sealed record Outbound(string Topic, byte[] Payload, bool Retain, bool Reliable);

/// <summary>A racer the Core is talking to right now.</summary>
public sealed record Presence(string Uuid, string DisplayName, string? Version, RacerActivity Activity, string? Container, DateTime SinceUtc, DateTime LastHeardUtc);

/// <summary>What an admin action on an event did.</summary>
public sealed record AdminOutcome(bool Ok, string Message, object? Data = null)
{
	public static AdminOutcome Fail(string why) => new(false, why);
}

/// <summary>One driver's line on the officials' live board.</summary>
public sealed record LiveEntry(int Order, string Uuid, string RsiHandle, string DiscordHandle, string GroupId, DateTime? StartUtc,
	string State, int CheckpointsPassed, int Checkpoints, long? ElapsedMs, long PenaltyMs, bool Online, DateTime? LastHeardUtc, string? Container);

/// <summary>
/// The Core's brain. Every message from a racer comes through here, under one lock, and every
/// answer goes back out through <see cref="Send"/> after the lock is released. One lock is plenty:
/// the work per message is small, and it keeps lobbies, events, races and memberships consistent.
///
/// Races are kept per race group. A lobby race or a point-to-point event has one group (the lobby's
/// id) that every racer follows; a staggered event gives each driver a group of their own, so each
/// driver's app counts down to their own start and is timed from it.
/// </summary>
public sealed partial class CoreHub
{
	public const string Version = "Uplink Core 0.3.0";

	private readonly object _gate = new();
	private readonly RacerRegistry _racers;
	private readonly LobbyStore _lobbies;
	private readonly MapLibrary _maps;
	private readonly Uplink.Core.Community.CommunityStore _community;
	private readonly ResultStore _results;
	private readonly EventStore _events;
	private readonly Uplink.Core.News.NewsStore _news;
	/// <summary>Interstellar eSports news for every racer (GET /api/news).</summary>
	public IReadOnlyList<NewsPost> News => _news.Current(Now);
	private readonly ILogger<CoreHub> _log;
	private readonly TimeProvider _time;
	private readonly Dictionary<string, Race> _races = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Presence> _online = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Dictionary<string, PositionUpdate>> _latest = new(StringComparer.Ordinal);

	/// <summary>
	/// When the Core last got each racer's position, on its own clock. Whether a position is still fresh is judged by
	/// this, not by the time stamped on the racer's PC: a PC whose clock is a few seconds slow would otherwise never be
	/// shown to anyone (live map, party markers).
	/// </summary>
	private readonly Dictionary<string, DateTime> _positionHeard = new(StringComparer.OrdinalIgnoreCase);

	private bool PositionFresh(string uuid, DateTime now, double seconds = 5) =>
		_positionHeard.TryGetValue(uuid, out var heard) && (now - heard).TotalSeconds <= seconds;
	private long _revision;
	private long _controlGeneration;
	private readonly Dictionary<string, (DateTime At, string Key)> _lastNotice = new(StringComparer.Ordinal);
	private readonly HashSet<string> _noticesSent = new(StringComparer.Ordinal);

	private readonly CoordinatorKeyStore _coordinatorKeys;
	private readonly EventFiles _files;

	public CoreHub(RacerRegistry racers, LobbyStore lobbies, MapLibrary maps, ResultStore results, EventStore events, CoordinatorKeyStore coordinatorKeys, EventFiles files, TeamStore teams, Uplink.Core.Support.SupportStore support, Uplink.Core.Industry.IndustryStore industry, Uplink.Core.News.NewsStore news, Uplink.Core.Community.CommunityStore community, ILogger<CoreHub> log, TimeProvider? time = null)
	{
		_support = support;
		_community = community;
		_news = news;
		_industry = industry;
		_teams = teams;
		_files = files;
		_coordinatorKeys = coordinatorKeys;
		_racers = racers;
		_lobbies = lobbies;
		_maps = maps;
		_results = results;
		_events = events;
		_log = log;
		_time = time ?? TimeProvider.System;
		_maps.CoreMapsChanged += () => Send(RefreshEveryoneOnline());
		_racers.Changed += racer => Send(RefreshMembership(Everyone(racer.Uuid)));
		if (_coordinatorKeys.EnsureFirst(_racers.All.Any(r => r.LeadCoordinator)) != null)
			_log.LogWarning("No event coordinator yet: the first coordinator key is in {Path} - enter it in Co-Driver ▸ Events", _coordinatorKeys.FirstKeyPath);
	}

	/// <summary>Set by the broker: delivers messages to racers.</summary>
	public Func<IReadOnlyList<Outbound>, Task>? Deliver { get; set; }

	/// <summary>Each lobby's position frame, for the website's live feed.</summary>
	public event Action<string, PositionFrame>? FrameReady;

	/// <summary>Raised when a race or event ends and its result is stored.</summary>
	public event Action<RaceResult>? RaceFinished;
	/// <summary>Raised when officials press Start Race (inside the hub's lock: handlers only queue work).</summary>
	public event Action<RaceEvent>? EventStarted;

	private DateTime Now => _time.GetUtcNow().UtcDateTime;

	public IReadOnlyList<Presence> Online { get { lock (_gate) return _online.Values.ToList(); } }

	public IReadOnlyList<(Lobby Lobby, RaceState Race)> Lobbies
	{
		get
		{
			lock (_gate) return _lobbies.All.Where(l => !l.Party).Select(l => (l, RaceOf(l.Id, l.Id).ToWire(l.CollectRuns, Now))).ToList();
		}
	}

	// ================================================================ connection

	public void Connected(string uuid)
	{
		_racers.Seen(uuid, null);
		List<Outbound> outbound;
		lock (_gate)
		{
			var racer = _racers.Find(uuid);
			_online[uuid] = new Presence(uuid, racer?.DisplayName ?? uuid, null, RacerActivity.Idle, null, Now, Now);
			outbound = RefreshMembership([uuid], force: true);
			PartyPresence(uuid, outbound);
			DeskPresence(uuid, outbound);
			foreach (var lobby in _lobbies.Of(uuid)) outbound.Add(RaceStateMessage(lobby, RaceOf(lobby.GroupFor(uuid), lobby.Id)));
			if (RunFor(uuid) is { } run) outbound.Add(run);
		}
		_log.LogInformation("{Racer} connected", Name(uuid));
		Send(outbound);
	}

	public void Disconnected(string uuid)
	{
		var outbound = new List<Outbound>();
		lock (_gate)
		{
			_online.Remove(uuid);
			foreach (var latest in _latest.Values) latest.Remove(uuid);
			if (PartyOf(uuid) is { } party) PartyChanged(party, outbound);
			_deskSent.Remove(uuid);
			DeskChanged(outbound);
		}
		_log.LogInformation("{Racer} disconnected", Name(uuid));
		Send(outbound);
	}

	// ================================================================ inbound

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
				case "party/req": PartyRequestIn(uuid, payload); break;
				case "event/req": EventRequestIn(uuid, payload); break;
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
			_positionHeard[uuid] = Now;
			// v2.1: community runs are timed from every position, in a lobby or not.
			CommunityPosition(uuid, update);
			foreach (var lobby in _lobbies.Of(uuid).ToList())
			{
				if (!MayPublish(lobby, uuid)) continue;
				if (!lobby.Party && EventOfLobby(lobby) is { Transponder: true }) continue; // transponder events take no positions (Co-Driver should not send any)
				if (!_latest.TryGetValue(lobby.Id, out var latest)) _latest[lobby.Id] = latest = new(StringComparer.Ordinal);
				latest[uuid] = update;
				// A party shares positions (see CoreHub.Party); it is timed only while a party race is on.
				if (lobby.Party && (!_races.TryGetValue(lobby.Id, out var partyRace) || partyRace.Phase is not (RacePhase.CountingDown or RacePhase.Running))) continue;
				// A team member: every member's positions go into the event files; only the current driver's time the team.
				var team = TeamEntryOfMember(lobby, uuid);
				var racerId = team?.Uuid ?? uuid;
				var observed = update;
				var race = RaceOf(lobby.GroupFor(racerId), lobby.Id);
				var ev = EventOfLobby(lobby);
				if (ev is { Status: EventStatus.Live } && race.Phase is RacePhase.CountingDown or RacePhase.Running
					&& race.States.TryGetValue(racerId, out var standing) && standing is RacerRaceState.Racing or RacerRaceState.Ready)
					_files.Trail(ev.Id, uuid, EntryName(ev, uuid), ProtocolTime.FromMicros(update.TUtcMicros), update.X, update.Y, update.Z, update.SpeedMps, update.Container);
				if (team != null)
				{
					if (team.DriverUuid != uuid) continue;
					observed = As(update, racerId);
					latest[racerId] = observed;
				}
				if (!race.Observe(observed, Now)) { }
				else if (race.FrozenUtc != null)
				{
					// Red flag: moving when they should be stopped.
					if (ev != null)
						LogEvent(ev, "moving", $"moving under the red flag ({race.MovedUnderFreeze.GetValueOrDefault(racerId) * 1000:0} m from where they stopped)", racerId);
					if (RunMessage(lobby, race, racerId) is { } warn) outbound.Add(warn);
				}
				else
				{
					_log.LogInformation("{Racer} passed a gate in {Lobby}: {State}", Name(uuid), lobby.Name, race.States[racerId]);
					CheckpointPassed(lobby, race, racerId, ev, outbound);
					outbound.AddRange(race.EveryoneDone ? EndRace(lobby, race) : [RaceStateMessage(lobby, race)]);
					if (lobby.Party) PartyChanged(lobby, outbound);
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
				var who = RacerIdFor(lobby, uuid); // any team member marks the team ready
				var race = RaceOf(lobby.GroupFor(who), lobby.Id);
				if (race.Generation != ready.Generation) continue;
				// v2.0: an Uplink older than the event's minimum isn't let through the ready check; race control sees why.
				if (ready.Ready && EventOfLobby(lobby) is { } minEvent && TooOldFor(minEvent, minEvent.Entries.FirstOrDefault(e => e.Uuid == uuid || e.Seats.Any(s => s.Uuid == uuid))) is { } tooOld)
				{
					LogEvent(minEvent, "not-ready", $"ready refused: {tooOld}", who);
					continue;
				}
				var problem = race.Ready(who, ready.Generation, ready.Ready);
				if (problem == null) outbound.Add(RaceStateMessage(lobby, race));
				if (problem == null && who != uuid && RunMessage(lobby, race, who) is { } teamRun) outbound.Add(teamRun);
				if (problem == null && EventOfLobby(lobby) is { } readyEvent)
					LogEvent(readyEvent, ready.Ready ? "ready" : "not-ready", (ready.Ready ? "marked ready" : "took back ready") + (who != uuid ? $" (by {EntryName(readyEvent, uuid)})" : ""), who);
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
			lobby =>
			{
				lock (_gate)
				{
					if (lobby == Uplink.Protocol.MapUpload.RaceControlLibrary) return _racers.Find(uuid) is { Coordinator: true };
					return _lobbies.Find(lobby) is { EventId: null } l && l.Has(uuid);
				}
			},
			(lobby, mapId) =>
			{
				lock (_gate)
				{
					if (lobby == Uplink.Protocol.MapUpload.RaceControlLibrary)
						return _racers.Find(uuid) is { Coordinator: true } staff && (staff.LeadCoordinator || staff.Owner || _maps.Find(mapId)?.SharedBy == uuid);
					var l = _lobbies.Find(lobby);
					if (l == null) return false;
					return l.LeadUuid == uuid || _maps.Find(mapId, lobby)?.SharedBy == uuid;
				}
			});
		var outbound = new List<Outbound> { Message(Topics.MapUploadResponse(uuid), answer, ProtocolJsonContext.Default.MapUploadAnswer) };
		if (changed && upload.Lobby == Uplink.Protocol.MapUpload.RaceControlLibrary)
		{
			// v2.1: a track sent to (or taken out of) Race Control's Track Library is an official track: read the folder again,
			// which sends every racer online the new list (CoreMapsChanged). Done outside both locks.
			Send(outbound);
			_maps.ReloadCore();
			return;
		}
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

	// ================================================================ lobby and race commands from the app

	private void Command(string uuid, OperatorCommand command)
	{
		var outbound = new List<Outbound>();
		OperatorResult result;
		lock (_gate)
		{
			result = _racers.Find(uuid)?.Guest == true
				? new OperatorResult { Ok = false, Error = "a guest can only be in their party - sign up to race" }
				: Execute(uuid, command, outbound);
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
			if (_lobbies.All.Count(l => l.LeadUuid == uuid && !l.Party) >= LobbyStore.MaxLobbiesPerLead) return Fail($"you already host {LobbyStore.MaxLobbiesPerLead} lobbies");
			var made = _lobbies.Create(uuid, name);
			outbound.AddRange(RefreshMembership([uuid]));
			_log.LogInformation("{Racer} made lobby {Lobby}", Name(uuid), name);
			return Done($"Made {name}.", made.Id);
		}

		var lobby = _lobbies.Find(c.PartitionId);
		if (lobby == null || !lobby.Has(uuid)) return Fail("you are not in that lobby");
		if (lobby.Party) return Fail("that is a party - use the Party window");
		if (lobby.EventId != null)
		{
			if (c.Action == OperatorAction.SetLobbyLook && (c.Uuid ?? uuid) == uuid) { /* own look is allowed */ }
			else if (c.Action == OperatorAction.LeaveLobby) return Fail("this is an Interstellar event - withdraw on the website");
			else return Fail("this event is run by its officials");
		}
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
		var race = RaceOf(lobby.Id, lobby.Id);

		switch (c.Action)
		{
			case OperatorAction.Invite:
			{
				var racer = _racers.FindByHandle(c.RsiHandle);
				if (racer == null || racer.Guest) return Fail($"{c.RsiHandle} has no account on this Core - they sign up on the website first");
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
				outbound.AddRange(Control(lobby.Everyone(), command, c.LiveHz));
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
				var problem = race.Prepare(lobby.Everyone(), c.MatchName ?? c.SessionName, map, Now);
				if (problem != null) return Fail(problem);
				outbound.AddRange(RefreshMembership(lobby.Everyone()));
				outbound.Add(RaceStateMessage(lobby, race));
				var gates = race.Gates.Count;
				return Done(map == null
					? $"{race.MatchName} prepared with no map - timing needs a map with gates."
					: $"{race.MatchName} prepared on {map.Map.Name} ({gates} gate{(gates == 1 ? "" : "s")}). Racers confirm ready.");
			}
			case OperatorAction.Countdown:
			{
				var problem = race.Countdown(c.Seconds ?? 10, Now);
				if (problem != null) return Fail(problem);
				outbound.Add(RaceStateMessage(lobby, race));
				return Done($"Countdown started: {race.Field.Count(u => race.States[u] == RacerRaceState.Ready)} racing.");
			}
			case OperatorAction.Finish:
				if (race.Phase is not (RacePhase.Running or RacePhase.CountingDown)) return Fail("no race is running");
				outbound.AddRange(EndRace(lobby, race));
				return Done("Race finished and results saved.");
			case OperatorAction.Reset:
				race.Reset();
				outbound.Add(RaceStateMessage(lobby, race));
				return Done("Race reset.");
			case OperatorAction.SetRacerRaceState:
			{
				if (c.Uuid == null || c.RacerState is not { } state) return Fail("which racer, and what state?");
				var problem = race.SetState(c.Uuid, state);
				if (problem != null) return Fail(problem);
				outbound.Add(RaceStateMessage(lobby, race));
				return Done("Standing set.");
			}
			default:
				return Fail($"{c.Action} is not supported by this Core yet");
		}
	}

	private OperatorResult Delete(Lobby lobby, List<string> everyone, List<Outbound> outbound)
	{
		foreach (var group in lobby.Groups().ToList())
		{
			_races.Remove(group);
			outbound.Add(new Outbound(Topics.GroupState(group), [], Retain: true, Reliable: true)); // clears the retained race
		}
		_lobbies.Remove(lobby.Id);
		_latest.Remove(lobby.Id);
		_maps.DropLobby(lobby.Id);
		outbound.AddRange(RefreshMembership(everyone));
		return new OperatorResult { Ok = true, Detail = $"{lobby.Name} deleted." };
	}

	/// <summary>A race group has ended. A lobby race is stored at once; an event is stored when its last group ends.</summary>
	private List<Outbound> EndRace(Lobby lobby, Race race)
	{
		if (race.Phase != RacePhase.Ended) race.Finish(Now);
		var outbound = new List<Outbound> { RaceStateMessage(lobby, race) };
		if (lobby.EventId != null)
		{
			var ev = _events.Find(lobby.EventId);
			if (ev != null && ev.Status == EventStatus.Live && lobby.Groups().All(g => RaceOf(g, lobby.Id).Phase == RacePhase.Ended))
			{
				if (IsDeskEvent(ev))
				{
					// Made in Co-Driver: the event stops by itself after the last driver; race control checks the
					// results and End Event saves them.
					if (!ev.Stopped)
					{
						ev.Stopped = true;
						_events.Save();
						LogEvent(ev, "stop", "everyone is done: timing stopped by itself - End Event saves the results");
					}
				}
				else StoreEventResult(ev, lobby);
			}
			return outbound;
		}

		var start = race.StartsUtc ?? Now;
		var entries = race.Field.Select(u => Entry(race, u, start, 0, null)).ToList();
		Rank(entries);
		var result = new RaceResult
		{
			RaceId = race.RaceId,
			LobbyId = lobby.Id,
			LobbyName = lobby.Name,
			Format = lobby.Party ? "Party" : "Lobby",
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
		return outbound;
	}

	private RaceEntry Entry(Race race, string uuid, DateTime start, long penaltyMs, string? penaltyReason)
	{
		var racer = _racers.Find(uuid);
		var state = race.States.TryGetValue(uuid, out var s) ? s : RacerRaceState.DidNotStart;
		var splits = race.Splits.GetValueOrDefault(uuid) ?? [];
		// The clock: GO, or their pass of the clock-start station.
		var clock = race.ClockStartGate != null ? race.ClockStartOf(uuid) ?? start : start;
		return new RaceEntry
		{
			Uuid = uuid,
			RsiHandle = racer?.RsiHandle ?? uuid,
			DisplayName = racer?.DisplayName ?? uuid,
			DiscordHandle = racer?.DiscordHandle,
			Outcome = state switch
			{
				RacerRaceState.Finished => "Finished",
				RacerRaceState.Racing or RacerRaceState.Stranded => "DidNotFinish",
				RacerRaceState.DidNotStart or RacerRaceState.Entered or RacerRaceState.Ready => "DidNotStart",
				_ => state.ToString()
			},
			StartUtc = race.StartsUtc,
			ElapsedMs = state == RacerRaceState.Finished && splits.Count > 0 ? (long)(splits[^1] - clock).TotalMilliseconds + penaltyMs : null,
			SplitsMs = splits.Select(x => Math.Max(0, (long)(x - clock).TotalMilliseconds)).ToList(),
			PenaltyMs = penaltyMs,
			PenaltyReason = penaltyReason
		};
	}

	private static void Rank(List<RaceEntry> entries)
	{
		entries.Sort((a, b) => (a.ElapsedMs ?? long.MaxValue).CompareTo(b.ElapsedMs ?? long.MaxValue));
		var position = 1;
		foreach (var e in entries) e.Position = e.ElapsedMs.HasValue ? position++ : null;
	}

	// ================================================================ events (called by the website's admin API)

	public AdminOutcome RegisterForEvent(string eventId, string memberId, string rsiHandle, string discordHandle, string? displayName)
	{
		var outbound = new List<Outbound>();
		AdminOutcome outcome;
		lock (_gate)
		{
			outcome = Register(eventId, memberId, rsiHandle, discordHandle, displayName, outbound);
		}
		Send(outbound);
		return outcome;
	}

	private AdminOutcome Register(string eventId, string memberId, string rsiHandle, string discordHandle, string? displayName, List<Outbound> outbound)
	{
		var ev = _events.Find(eventId);
		if (ev == null) return AdminOutcome.Fail("no such event");
		if (ev.Status != EventStatus.Registration) return AdminOutcome.Fail("registration for this event is not open");
		if (string.IsNullOrWhiteSpace(discordHandle) || discordHandle.Trim().Length > 40) return AdminOutcome.Fail("a Discord handle is required");
		if (string.IsNullOrWhiteSpace(memberId)) return AdminOutcome.Fail("sign in on the website first");

		string? pairing = null;
		var racer = _racers.FindByMember(memberId);
		if (racer == null)
		{
			var byHandle = _racers.FindByHandle(rsiHandle);
			if (byHandle != null) return AdminOutcome.Fail($"{byHandle.RsiHandle} is already registered to another website account");
			var (made, error) = _racers.Register(rsiHandle, displayName, memberId);
			if (made == null) return AdminOutcome.Fail(error ?? "could not create the Uplink account");
			racer = made.Racer;
			pairing = made.Pairing;
		}
		if (!racer.Enabled) return AdminOutcome.Fail("this Uplink account is disabled - contact the organisers");
		_racers.SetDiscord(racer.Uuid, discordHandle);

		var entry = ev.Entries.FirstOrDefault(e => e.Uuid == racer.Uuid);
		if (entry is { Withdrawn: false })
			return new AdminOutcome(true, $"{racer.RsiHandle} is already entered in {ev.Name}.", new { entry, pairing });
		if (ev.MaxEntrants is { } cap && ev.Field.Count() >= cap) return AdminOutcome.Fail($"{ev.Name} is full");

		if (entry == null)
		{
			entry = new EventEntry { Uuid = racer.Uuid, RegisteredUtc = Now };
			ev.Entries.Add(entry);
		}
		entry.Withdrawn = false;
		entry.RsiHandle = racer.RsiHandle;
		entry.DiscordHandle = discordHandle.Trim();
		entry.DisplayName = racer.DisplayName;
		var lobby = EventLobby(ev);
		if (!lobby.Has(racer.Uuid)) lobby.Members.Add(new LobbyMemberRecord { Uuid = racer.Uuid, MayPublish = true, JoinedUtc = Now });
		_lobbies.Save();
		_events.Save();
		outbound.AddRange(RefreshMembership([racer.Uuid]));
		_log.LogInformation("{Racer} entered {Event}", racer.RsiHandle, ev.Name);
		return new AdminOutcome(true, $"{racer.RsiHandle} is entered in {ev.Name}.", new { entry, pairing });
	}

	public AdminOutcome Withdraw(string eventId, string uuid) => EventAction(eventId, (ev, outbound) =>
	{
		var entry = ev.Entries.FirstOrDefault(e => e.Uuid == uuid);
		if (entry == null || entry.Withdrawn) return AdminOutcome.Fail("not entered");
		if (ev.Status is EventStatus.Live or EventStatus.Finished) return AdminOutcome.Fail("the event has started - officials can mark a DNF instead");
		entry.Withdrawn = true;
		if (ev.LobbyId != null && _lobbies.Find(ev.LobbyId) is { } lobby)
		{
			lobby.Members.RemoveAll(m => m.Uuid == uuid);
			_lobbies.Save();
		}
		outbound.AddRange(RefreshMembership([uuid]));
		return new AdminOutcome(true, $"{entry.RsiHandle} withdrawn.");
	});

	/// <summary>Sets the start order: a list of RSI handles or UUIDs (those left out go after, in registration order), or a random draw.</summary>
	public AdminOutcome SetStartOrder(string eventId, IReadOnlyList<string>? order, bool shuffle) => EventAction(eventId, (ev, _) =>
	{
		if (ev.Status is EventStatus.Live or EventStatus.Finished) return AdminOutcome.Fail("the start list is fixed once the event is prepared");
		var field = ev.Field.OrderBy(e => e.RegisteredUtc).ToList();
		List<EventEntry> ordered;
		if (shuffle)
		{
			ordered = field.OrderBy(_ => Random.Shared.Next()).ToList();
		}
		else
		{
			var named = (order ?? []).Select(key => field.FirstOrDefault(e => e.Uuid == key || string.Equals(e.RsiHandle, key, StringComparison.OrdinalIgnoreCase))).ToList();
			if (named.Any(n => n == null)) return AdminOutcome.Fail("the list names someone who is not entered");
			ordered = named.Cast<EventEntry>().Distinct().Concat(field.Where(e => !named.Contains(e))).ToList();
		}
		for (var i = 0; i < ordered.Count; i++) ordered[i].StartOrder = i + 1;
		return new AdminOutcome(true, "Start list set.", ordered.Select(e => new { e.StartOrder, e.RsiHandle }));
	});

	/// <summary>Links every entrant's app to the event: the race is prepared and racers can confirm ready (Ctrl+F6).</summary>
	public AdminOutcome PrepareEvent(string eventId) => EventAction(eventId, (ev, outbound) =>
	{
		if (ev.Status == EventStatus.Finished) return AdminOutcome.Fail($"{ev.Name} is already finished");
		if (ev.FirstStartUtc != null) return AdminOutcome.Fail($"{ev.Name} has already started");
		if (ev.Track is not { } trackId || _maps.Find(trackId) is not { } map) return AdminOutcome.Fail("choose a Core track for the event first");
		if (map.Gates().Count == 0) return AdminOutcome.Fail($"{map.Map.Name} has no gates - timing needs at least a finish gate");
		if (ev.EventKey != null)
		{
			// Made in Co-Driver: the start order is the coordinator's list.
			var n = 1;
			foreach (var e in ev.Entries.Where(x => !x.Withdrawn)) e.StartOrder = n++;
		}
		var startList = ev.StartList();
		if (startList.Count == 0) return AdminOutcome.Fail("nobody is entered");

		var lobby = EventLobby(ev);
		lobby.Members.RemoveAll(m => startList.All(e => e.Uuid != m.Uuid && e.Seats.All(t => t.Uuid != m.Uuid)));
		foreach (var e in startList.Where(e => !lobby.Has(e.Uuid)))
			lobby.Members.Add(new LobbyMemberRecord { Uuid = e.Uuid, MayPublish = !IsTeamStandIn(e.Uuid), JoinedUtc = Now });
		foreach (var seat in startList.SelectMany(e => e.Seats).Where(t => !lobby.Has(t.Uuid)))
			lobby.Members.Add(new LobbyMemberRecord { Uuid = seat.Uuid, MayPublish = true, JoinedUtc = Now });
		lobby.LiveView = ev.RacersSeeEachOther ? LobbyLiveView.Everyone : LobbyLiveView.Nobody;
		lobby.PublishConsent = true;
		// Prepared again (someone linked late, or the list changed): whoever had confirmed ready stays ready.
		var wasReady = new HashSet<string>(StringComparer.Ordinal);
		foreach (var group in lobby.Groups().ToList())
		{
			if (_races.TryGetValue(group, out var before))
				foreach (var (who, state) in before.States) if (state == RacerRaceState.Ready) wasReady.Add(who);
			_races.Remove(group);
		}
		lobby.Slots.Clear();

		var raceId = $"{ev.Id}-{Now:yyyyMMdd}";
		if (ev.HeatStart)
		{
			// Heats: one race group per heat, in heat order; each heat starts together, the next a gap later.
			int order = 0;
			foreach (var heat in startList.GroupBy(e => Math.Max(1, e.Heat)).OrderBy(g => g.Key))
			{
				var drivers = heat.ToList();
				order++;
				var slot = new StartSlot
				{
					Uuid = drivers[0].Uuid,
					GroupId = $"{lobby.Id}-h{heat.Key:00}",
					Order = order,
					Members = drivers.Skip(1).Select(d => d.Uuid).Concat(drivers.SelectMany(d => d.Seats.Select(t => t.Uuid))).ToList()
				};
				lobby.Slots.Add(slot);
				RaceOf(slot.GroupId, lobby.Id).Prepare(drivers.Select(d => d.Uuid), $"{ev.Name} · heat {heat.Key}", map, Now, readyAnyTime: true, raceId: raceId);
			}
			for (var i = 0; i < startList.Count; i++) startList[i].StartOrder = i + 1;
		}
		else if (ev.Type == EventType.Staggered)
		{
			for (var i = 0; i < startList.Count; i++)
			{
				var slot = new StartSlot { Uuid = startList[i].Uuid, GroupId = $"{lobby.Id}-s{i + 1:000}", Order = i + 1, Members = startList[i].Seats.Select(t => t.Uuid).ToList() };
				lobby.Slots.Add(slot);
				startList[i].StartOrder = i + 1;
				RaceOf(slot.GroupId, lobby.Id).Prepare([slot.Uuid], ev.Name, map, Now, readyAnyTime: true, raceId: raceId);
			}
		}
		else
		{
			for (var i = 0; i < startList.Count; i++) startList[i].StartOrder = i + 1;
			RaceOf(lobby.Id, lobby.Id).Prepare(startList.Select(e => e.Uuid), ev.Name, map, Now, readyAnyTime: true, raceId: raceId);
		}
		// When each driver's clock starts, and how runs end: the event's settings, on every race group.
		foreach (var group in lobby.Groups())
		{
			var r = RaceOf(group, lobby.Id);
			r.ClockStartGate = ev.ClockStartGate is int k && k < r.Gates.Count - 1 ? k : null;
			r.FinishBy = ev.Transponder ? EventClock.EndGate : ev.FinishBy;
		}
		foreach (var who in wasReady.Where(u => startList.Any(e => e.Uuid == u)))
		{
			var race = RaceOf(lobby.GroupFor(who), lobby.Id);
			race.Ready(who, race.Generation, true);
		}
		ev.Status = EventStatus.Live;
		ev.FirstStartUtc = null;
		ev.Stopped = false;
		ev.Paused = null;
		ev.PausedUtc = null;
		ev.ResumeUtc = null;
		foreach (var entry in ev.Entries)
		{
			entry.Report = null;
			entry.ReportUtc = null;
			entry.Light = null;
			entry.LightSinceUtc = null;
			entry.YellowMs = 0;
			entry.GreyMs = 0;
			entry.WatchUtc = null;
		}
		_lobbies.Save();
		outbound.AddRange(RefreshMembership(lobby.Everyone()));
		outbound.AddRange(lobby.Groups().Select(g => RaceStateMessage(lobby, RaceOf(g, lobby.Id))));
		_log.LogInformation("event {Event} prepared: {Count} drivers, {Type}", ev.Name, startList.Count, ev.Type);
		outbound.AddRange(RunsOf(lobby));
		LogEvent(ev, "ready-check", $"ready check sent to {startList.Count} driver(s): " + string.Join(", ", startList.Select(e => e.GivenName ?? e.RsiHandle)));
		return new AdminOutcome(true, $"{ev.Name} prepared on {map.Map.Name} for {startList.Count} drivers. They confirm ready with Ctrl+F6 until their start.");
	});

	/// <summary>
	/// Starts the event. Point-to-point: one start for everyone (default: the event's countdown from now).
	/// Staggered: the first driver at the given time (default: two minutes from now), then one every gap.
	/// </summary>
	public AdminOutcome StartEvent(string eventId, DateTime? firstStartUtc) => EventAction(eventId, (ev, outbound) =>
	{
		if (ev.Status != EventStatus.Live || ev.LobbyId == null || _lobbies.Find(ev.LobbyId) is not { } lobby) return AdminOutcome.Fail("prepare the event first");
		if (ev.FirstStartUtc != null) return AdminOutcome.Fail("the event has already been started");
		var lead = TimeSpan.FromSeconds(Math.Clamp(ev.CountdownSeconds, 3, 600));
		var first = firstStartUtc ?? Now + lead;
		if (first < Now.AddSeconds(1)) return AdminOutcome.Fail("the first start is in the past");
		var gap = TimeSpan.FromSeconds(Math.Clamp(ev.StartGapSeconds, 1, 3600));
		if (ev.Type == EventType.Staggered)
		{
			foreach (var slot in lobby.Slots.OrderBy(s => s.Order))
			{
				slot.StartUtc = first + gap * (slot.Order - 1);
				var problem = RaceOf(slot.GroupId, lobby.Id).ArmStart(slot.StartUtc.Value, lead, Now);
				if (problem != null) return AdminOutcome.Fail($"slot {slot.Order}: {problem}");
			}
		}
		else
		{
			var problem = RaceOf(lobby.Id, lobby.Id).ArmStart(first, lead, Now);
			if (problem != null) return AdminOutcome.Fail(problem);
		}
		ev.FirstStartUtc = first;
		EventStarted?.Invoke(ev);
		LogEvent(ev, "start", ev.Type == EventType.Staggered
			? $"Start race: first start {first:HH:mm:ss} UTC, one every {gap.TotalSeconds:0} s"
			: $"Start race: everyone starts {first:HH:mm:ss} UTC", data: new { firstStartUtc = first, slots = lobby.Slots.Select(sl => new { sl.Order, sl.StartUtc, driver = EntryName(ev, sl.Uuid) }) });
		_lobbies.Save();
		outbound.AddRange(lobby.Groups().Select(g => RaceStateMessage(lobby, RaceOf(g, lobby.Id))));
		outbound.AddRange(Control(lobby.Everyone(), RacerCommand.StartPublishing, null));
		var last = ev.Type == EventType.Staggered ? first + gap * (lobby.Slots.Count - 1) : first;
		if (ev.HeatStart)
			return new AdminOutcome(true, $"{lobby.Slots.Count} heats start from {first:HH:mm:ss} UTC, one every {gap.TotalSeconds:0} s; the last at {last:HH:mm:ss} UTC.", new { firstStartUtc = first, lastStartUtc = last });
		return new AdminOutcome(true, ev.Type == EventType.Staggered
			? $"{lobby.Slots.Count} drivers start from {first:HH:mm:ss} UTC, one every {gap.TotalSeconds:0} s; the last at {last:HH:mm:ss} UTC."
			: $"Everyone starts at {first:HH:mm:ss} UTC.",
			new { firstStartUtc = first, lastStartUtc = last });
	});

	/// <summary>Ends the event now: anyone still on the stage is a DNF; anyone who never started is a DNS.</summary>
	public AdminOutcome FinishEvent(string eventId) => EventAction(eventId, (ev, outbound) =>
	{
		if (ev.Status != EventStatus.Live || ev.LobbyId == null || _lobbies.Find(ev.LobbyId) is not { } lobby) return AdminOutcome.Fail("the event is not running");
		foreach (var group in lobby.Groups())
		{
			var race = RaceOf(group, lobby.Id);
			if (race.Phase != RacePhase.Ended) race.Finish(Now);
			outbound.Add(RaceStateMessage(lobby, race));
		}
		LogEvent(ev, "finish-event", "Finish event pressed: anyone still racing is DNF, anyone not started DNS");
		var result = StoreEventResult(ev, lobby);
		return new AdminOutcome(true, $"{ev.Name} finished: {result.Entries.Count(e => e.Outcome == "Finished")} of {result.Entries.Count} finished.", result);
	});

	/// <summary>Officials' call on one driver: a standing (Withdrawn, Dead, Stranded, DidNotStart...) and/or a time penalty.</summary>
	public AdminOutcome RuleOnDriver(string eventId, string driver, RacerRaceState? state, double? penaltySeconds, string? reason) => EventAction(eventId, (ev, outbound) =>
	{
		var entry = ev.Entries.FirstOrDefault(e => e.Uuid == driver || string.Equals(e.RsiHandle, driver, StringComparison.OrdinalIgnoreCase));
		if (entry == null) return AdminOutcome.Fail("not entered");
		if (penaltySeconds is { } p)
		{
			entry.PenaltyMs = (long)Math.Round(p * 1000);
			entry.PenaltyReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
		}
		if (state is { } s)
		{
			if (ev.LobbyId == null || _lobbies.Find(ev.LobbyId) is not { } lobby) return AdminOutcome.Fail("the event has not been prepared");
			var race = RaceOf(lobby.GroupFor(entry.Uuid), lobby.Id);
			var problem = race.SetState(entry.Uuid, s);
			if (problem != null) return AdminOutcome.Fail(problem);
			outbound.Add(RaceStateMessage(lobby, race));
			if (race.EveryoneDone) outbound.AddRange(EndRace(lobby, race));
		}
		LogEvent(ev, "ruling", (penaltySeconds is { } pen ? $"penalty {pen:0.###} s" + (string.IsNullOrWhiteSpace(reason) ? "" : $" ({reason.Trim()})") : "")
			+ (state is { } ruled ? (penaltySeconds != null ? ", " : "") + ruled : ""), entry.Uuid);
		if (ev.LobbyId != null && _lobbies.Find(ev.LobbyId) is { } ruledLobby) outbound.AddRange(RunsOf(ruledLobby));
		if (ev.Status == EventStatus.Finished && ev.LobbyId != null && _lobbies.Find(ev.LobbyId) is { } done) StoreEventResult(ev, done);
		return new AdminOutcome(true, $"{entry.RsiHandle}: {(state?.ToString() ?? "standing unchanged")}{(penaltySeconds is { } q ? $", penalty {q:0.###} s" : "")}.");
	});

	/// <summary>The officials' live board.</summary>
	public AdminOutcome LiveBoard(string eventId)
	{
		lock (_gate)
		{
			var ev = _events.Find(eventId);
			if (ev == null) return AdminOutcome.Fail("no such event");
			var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
			var rows = ev.StartList().Select((e, i) =>
			{
				var group = lobby?.GroupFor(e.Uuid) ?? "";
				var race = lobby == null ? null : RaceOf(group, lobby.Id);
				var state = race != null && race.States.TryGetValue(e.Uuid, out var st) ? st.ToString() : "Entered";
				var splits = race?.Splits.GetValueOrDefault(e.Uuid);
				var start = race?.StartsUtc;
				long? elapsed = start is { } s0 && race!.ClockUtc(Now) > s0 && race.Phase == RacePhase.Running && state == "Racing" ? (long)(race.ClockUtc(Now) - s0).TotalMilliseconds
					: splits is { Count: > 0 } && start is { } s1 && state == "Finished" ? (long)(splits[^1] - s1).TotalMilliseconds : null;
				var online = _online.TryGetValue(e.Uuid, out var p);
				return new LiveEntry(e.StartOrder ?? i + 1, e.Uuid, e.RsiHandle, e.DiscordHandle, group, start, state,
					splits?.Count ?? 0, race?.Gates.Count ?? 0, elapsed, e.PenaltyMs, online, online ? p!.LastHeardUtc : null, online ? p!.Container : null);
			}).ToList();
			var summary = new
			{
				entered = rows.Count,
				ready = rows.Count(r => r.State is "Ready" or "Racing" or "Finished"),
				notReady = rows.Where(r => r.State == "Entered").Select(r => r.RsiHandle).ToList(),
				online = rows.Count(r => r.Online),
				offline = rows.Where(r => !r.Online).Select(r => r.RsiHandle).ToList(),
				racing = rows.Count(r => r.State == "Racing"),
				finished = rows.Count(r => r.State == "Finished")
			};
			return new AdminOutcome(true, ev.Status.ToString(), new { ev.Id, ev.Name, ev.Type, ev.Status, ev.FirstStartUtc, ev.StartGapSeconds, ev.CountdownSeconds, summary, drivers = rows });
		}
	}

	private AdminOutcome EventAction(string eventId, Func<RaceEvent, List<Outbound>, AdminOutcome> action)
	{
		var outbound = new List<Outbound>();
		AdminOutcome outcome;
		lock (_gate)
		{
			var ev = _events.Find(eventId);
			outcome = ev == null ? AdminOutcome.Fail("no such event") : action(ev, outbound);
			if (outcome.Ok) _events.Save();
		}
		Send(outbound);
		return outcome;
	}

	/// <summary>The lobby that carries an event to its entrants' apps (made on first need).</summary>
	private Lobby EventLobby(RaceEvent ev)
	{
		if (ev.LobbyId != null && _lobbies.Find(ev.LobbyId) is { } existing)
		{
			existing.Name = ev.Name;
			return existing;
		}
		var lobby = _lobbies.Create("", ev.Name, ev.Id);
		ev.LobbyId = lobby.Id;
		return lobby;
	}

	private RaceResult StoreEventResult(RaceEvent ev, Lobby lobby)
	{
		var map = ev.Track is { } t ? _maps.Find(t) : null;
		var entries = new List<RaceEntry>();
		foreach (var e in ev.StartList())
		{
			var race = RaceOf(lobby.GroupFor(e.Uuid), lobby.Id);
			var entry = Entry(race, e.Uuid, race.StartsUtc ?? ev.FirstStartUtc ?? Now, e.PenaltyMs, e.PenaltyReason);
			entry.StartOrder = e.StartOrder;
			entry.DiscordHandle = e.DiscordHandle;
			if (e.Disconnected || _racers.Find(e.Uuid) == null)
			{
				// No account behind it (a disconnected driver): the name on the list.
				entry.RsiHandle = e.GivenName ?? e.RsiHandle;
				entry.DisplayName = e.GivenName ?? e.DisplayName;
			}
			entries.Add(entry);
		}
		Rank(entries);
		var result = new RaceResult
		{
			RaceId = ev.ResultRaceId ?? $"{ev.Id}-{(ev.FirstStartUtc ?? Now):yyyyMMdd-HHmm}",
			LobbyId = lobby.Id,
			LobbyName = ev.Name,
			EventId = ev.Id,
			SeriesId = ev.SeriesId,
			Format = ev.Type.ToString(),
			Name = ev.Name,
			MapId = map?.Map.Id,
			MapName = map?.Map.Name,
			Location = map?.Map.Location,
			GateCount = map?.Gates().Count ?? 0,
			StartUtc = ev.FirstStartUtc ?? Now,
			EndUtc = Now,
			Public = true,
			Entries = entries
		};
		_results.Add(result);
		ev.ResultRaceId = result.RaceId;
		ev.Status = EventStatus.Finished;
		_events.Save();
		_log.LogInformation("event {Event} finished: {Finished} of {Field} finished", ev.Name, entries.Count(x => x.Outcome == "Finished"), entries.Count);
		LogEvent(ev, "result", "result stored: " + string.Join(", ", entries.Select(x => $"{(x.Position is { } p ? "P" + p : x.Outcome)} {ev.Entries.FirstOrDefault(e => e.Uuid == x.Uuid)?.GivenName ?? x.RsiHandle}")));
		RaceFinished?.Invoke(result);
		return result;
	}

	// ================================================================ clock

	/// <summary>Called a few times a second: starts races whose start has come, and sends live frames.</summary>
	public void Tick()
	{
		var outbound = new List<Outbound>();
		var frames = new List<(string, PositionFrame)>();
		lock (_gate)
		{
			var now = Now;
			CommunityTick(now);
			foreach (var race in _races.Values.ToList())
			{
				if (!race.Tick(now)) continue;
				var lobby = _lobbies.Find(race.LobbyId);
				if (lobby == null) continue;
				if (race.Resumed)
				{
					// A red flag lifted: clocks run again from where they stopped.
					if (EventOfLobby(lobby) is { } resumed) LogEvent(resumed, "resumed", $"clocks running again (group {race.GroupId})");
					foreach (var who in race.Field) if (RunMessage(lobby, race, who) is { } again) outbound.Add(again);
					outbound.Add(RaceStateMessage(lobby, race));
					continue;
				}
				_log.LogInformation("race {Group} in {Lobby} started", race.GroupId, lobby.Name);
				if (race.Phase == RacePhase.Running)
				{
					var started = EventOfLobby(lobby);
					foreach (var who in race.Field)
					{
						if (started != null && race.States.GetValueOrDefault(who) == RacerRaceState.Racing)
							LogEvent(started, "go", $"started at {race.StartsUtc:HH:mm:ss.fff} UTC", who, data: new { startUtc = race.StartsUtc });
						else if (started != null && race.States.GetValueOrDefault(who) == RacerRaceState.DidNotStart)
							LogEvent(started, "dns", "did not start (not ready at the start)", who);
						if (RunMessage(lobby, race, who) is { } run) outbound.Add(run);
					}
				}
				outbound.AddRange(race.EveryoneDone ? EndRace(lobby, race) : [RaceStateMessage(lobby, race)]);
				if (lobby.Party) PartyChanged(lobby, outbound);
			}
			outbound.AddRange(EventNotices(now));
			foreach (var lobby in _lobbies.All)
			{
				if (lobby.Party) continue; // parties: per member, below
				if (!_latest.TryGetValue(lobby.Id, out var latest) || latest.Count == 0) continue;
				var fresh = latest.Values.Where(u => PositionFresh(u.Uuid, now)).ToList();
				foreach (var stale in latest.Where(kv => !PositionFresh(kv.Value.Uuid, now)).Select(kv => kv.Key).ToList()) latest.Remove(stale);
				if (fresh.Count == 0) continue;
				var set = fresh.GroupBy(u => u.Set).OrderByDescending(g => g.Count()).First().Key;
				var frame = new PositionFrame { TUtcMicros = ProtocolTime.ToMicros(now), Set = set, Racers = fresh.Where(u => u.Set == set).ToList() };
				if (lobby.LiveView != LobbyLiveView.Nobody)
					outbound.Add(new Outbound(Topics.PartitionPositions(lobby.Id), JsonSerializer.SerializeToUtf8Bytes(frame, ProtocolJsonContext.Default.PositionFrame), Retain: false, Reliable: false));
				frames.Add((lobby.Id, frame));
			}
			PartyFrames(now, outbound);
			DeskTick(now, outbound);
		}
		Send(outbound);
		foreach (var (lobby, frame) in frames) FrameReady?.Invoke(lobby, frame);
	}

	/// <summary>
	/// What drivers in a started event read on their HUD while they wait and count down:
	/// their start position (refreshed so it stays up), STANDBY once the driver ahead has gone,
	/// 30 and 10 seconds, and GO.
	/// </summary>
	private List<Outbound> EventNotices(DateTime now)
	{
		var outbound = new List<Outbound>();
		foreach (var lobby in _lobbies.All.Where(l => l.EventId != null).ToList())
		{
			var ev = _events.Find(lobby.EventId);
			if (ev is not { Status: EventStatus.Live, FirstStartUtc: not null }) continue;
			var slots = lobby.Slots.OrderBy(x => x.Order).ToList();
			var drivers = slots.Count > 0
				? slots.Select(x => (x.Uuid, x.GroupId, x.Order)).ToList()
				: ev.StartList().Select((e, i) => (e.Uuid, lobby.Id, e.StartOrder ?? i + 1)).ToList();
			foreach (var (uuid, group, order) in drivers)
			{
				var race = RaceOf(group, lobby.Id);
				if (!race.States.TryGetValue(uuid, out var state) || state is not (RacerRaceState.Entered or RacerRaceState.Ready or RacerRaceState.Racing)) continue;
				var until = race.UntilStart(now);
				var tag = $"{group}:{race.Generation}:{uuid}";
				if (race.Phase == RacePhase.Armed && until is { } wait)
				{
					var previous = slots.FirstOrDefault(x => x.Order == order - 1);
					var standby = previous == null || previous.StartUtc <= now;
					var ahead = slots.Count(x => x.Order < order && x.StartUtc > now);
					var ready = state == RacerRaceState.Ready ? "" : " · press Ctrl+F6 when ready";
					var text = standby
						? $"STANDBY · you are next · start #{order} in {Clock(wait)}{ready}"
						: $"Start #{order} of {drivers.Count} · {(now + wait):HH:mm:ss} UTC · {ahead} ahead of you{ready}";
					outbound.AddRange(Notice(uuid, standby ? "standby" : "position", text, now, repeatEvery: TimeSpan.FromSeconds(10)));
				}
				else if (race.Phase == RacePhase.CountingDown && until is { } left)
				{
					if (left <= TimeSpan.FromSeconds(30.5) && _noticesSent.Add(tag + ":30"))
						outbound.AddRange(Notice(uuid, "30", state == RacerRaceState.Ready ? "30 SECONDS" : "30 SECONDS · press Ctrl+F6 now or you will not start", now));
					if (left <= TimeSpan.FromSeconds(10.5) && _noticesSent.Add(tag + ":10"))
						outbound.AddRange(Notice(uuid, "10", "10 SECONDS", now));
				}
				else if (race.Phase == RacePhase.Running && state == RacerRaceState.Racing && _noticesSent.Add(tag + ":go"))
				{
					outbound.AddRange(Notice(uuid, "go", "GO · stage clock running", now));
				}
			}
		}
		return outbound;
	}

	private IEnumerable<Outbound> Notice(string uuid, string key, string text, DateTime now, TimeSpan? repeatEvery = null)
	{
		if (repeatEvery is { } every && _lastNotice.TryGetValue(uuid, out var last) && last.Key == key && now - last.At < every)
			return [];
		_lastNotice[uuid] = (now, key);
		return [Message(Topics.Notice(uuid), new RacerNotice
		{
			NoticeId = Guid.NewGuid().ToString("N"),
			Uuid = uuid,
			Kind = NoticeKind.Instruction,
			Text = text,
			RequiresAcknowledgement = false,
			SentUtcMicros = ProtocolTime.ToMicros(now)
		}, ProtocolJsonContext.Default.RacerNotice)];
	}

	private static string Clock(TimeSpan t) => t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{(int)t.TotalMinutes}:{t.Seconds:00}";

	// ================================================================ what each racer is told

	private Race RaceOf(string groupId, string lobbyId)
	{
		if (!_races.TryGetValue(groupId, out var race)) _races[groupId] = race = new Race(groupId, lobbyId);
		return race;
	}

	private static bool MayPublish(Lobby lobby, string uuid) => lobby.LeadUuid == uuid || lobby.Member(uuid)?.MayPublish == true;

	private static bool Watches(Lobby lobby, string uuid) => lobby.LiveView switch
	{
		LobbyLiveView.Everyone => true,
		LobbyLiveView.Lead => lobby.LeadUuid == uuid,
		_ => false
	};

	/// <summary>Whether a racer may watch a lobby's live positions; the broker checks subscriptions against it.</summary>
	public bool MayWatch(string uuid, string lobbyId)
	{
		lock (_gate) return _lobbies.Find(lobbyId) is { } l && l.Has(uuid) && Watches(l, uuid);
	}

	/// <summary>Whether a racer may follow a race group: their own group in a lobby they are in.</summary>
	public bool MayFollow(string uuid, string groupId)
	{
		lock (_gate) return _lobbies.OfGroup(groupId) is { } l && l.Has(uuid) && l.GroupFor(uuid) == groupId;
	}

	public bool PublicLive(string lobbyId, out Lobby? lobby)
	{
		lock (_gate)
		{
			lobby = _lobbies.Find(lobbyId);
			return lobby != null && lobby.PublishConsent && (lobby.LiveView == LobbyLiveView.Everyone || lobby.EventId != null);
		}
	}

	private PartitionAssignment AssignmentFor(string uuid)
	{
		var racer = _racers.Find(uuid);
		// Parties are not racing lobbies: they travel on their own topics (CoreHub.Party).
		var mine = _lobbies.Of(uuid).Where(l => !l.Party).OrderBy(l => l.CreatedUtc).ToList();
		var liveEvent = mine.Select(l => (Lobby: l, Event: l.EventId == null ? null : _events.Find(l.EventId)))
			.FirstOrDefault(x => x.Event is { Status: EventStatus.Live });
		var raceLobby = liveEvent.Lobby
			?? mine.FirstOrDefault(l => _races.TryGetValue(l.GroupFor(uuid), out var r) && r.Phase != RacePhase.Idle && r.Field.Contains(uuid))
			?? mine.OrderByDescending(l => l.Member(uuid)?.JoinedUtc ?? l.CreatedUtc).FirstOrDefault();
		return new PartitionAssignment
		{
			Uuid = uuid,
			CoreVersion = Version,
			Partitions = mine.Select(l => l.Id).ToList(),
			PublishesIn = mine.Where(l => MayPublish(l, uuid)).Select(l => l.Id).ToList(),
			Leads = mine.Where(l => l.LeadUuid == uuid).Select(l => l.Id).ToList(),
			Watches = mine.Where(l => Watches(l, uuid)).Select(l => l.Id).ToList(),
			RaceControlGroup = raceLobby?.GroupFor(uuid),
			EventMatch = liveEvent.Event?.Name,
			Revision = ++_revision,
			RsiHandle = racer?.RsiHandle,
			DisplayName = racer?.DisplayName,
			MayWatchRecords = true,
			Lobbies = mine.Where(l => l.LeadUuid == uuid).Select(Describe).ToList(),
			Joined = mine.Where(l => l.LeadUuid != uuid).Select(Describe).ToList(),
			Maps = _maps.CoreMaps.Select(m => m.Summary()).ToList(),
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
				HeldByEvent = lobby.EventId != null,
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
			outbound.Add(Message(Topics.Membership(uuid), AssignmentFor(uuid), ProtocolJsonContext.Default.PartitionAssignment, retain: true));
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

	private IEnumerable<Outbound> Control(IEnumerable<string> racers, RacerCommand command, double? liveHz) =>
		racers.Select(member => Message(Topics.Control(member), new RacerControl
		{
			Uuid = member,
			Command = command,
			Generation = ++_controlGeneration,
			LiveHz = liveHz,
			SentUtcMicros = ProtocolTime.ToMicros(Now)
		}, ProtocolJsonContext.Default.RacerControl)).ToList();

	private Outbound RaceStateMessage(Lobby lobby, Race race) =>
		Message(Topics.GroupState(race.GroupId), race.ToWire(lobby.CollectRuns, Now), ProtocolJsonContext.Default.RaceState, retain: true);

	private static Outbound Message<T>(string topic, T payload, JsonTypeInfo<T> info, bool retain = false) =>
		new(topic, JsonSerializer.SerializeToUtf8Bytes(payload, info), retain, Reliable: true);

	private static bool ValidColour(string? colour) =>
		colour is { Length: 7 } && colour[0] == '#' && colour.Skip(1).All(char.IsAsciiHexDigit);

	private string Name(string uuid) => _racers.Find(uuid)?.RsiHandle ?? uuid;

	private void Send(IReadOnlyList<Outbound> outbound)
	{
		// A team's stand-in: everything goes to each of its members.
		if (outbound.Any(o => o.Topic.StartsWith("racer/" + TeamPrefix, StringComparison.Ordinal))) outbound = FanOutTeams(outbound);
		// Nothing goes to a disconnected driver's stand-in: there is no app behind it.
		if (outbound.Any(o => o.Topic.StartsWith("racer/" + StandInPrefix, StringComparison.Ordinal)))
			outbound = outbound.Where(o => !o.Topic.StartsWith("racer/" + StandInPrefix, StringComparison.Ordinal)).ToList();
		if (outbound.Count == 0 || Deliver == null) return;
		_ = Deliver(outbound).ContinueWith(t => _log.LogError(t.Exception, "delivery failed"), TaskContinuationOptions.OnlyOnFaulted);
	}
}
