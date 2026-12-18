using System.Text.Json;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// Co-Driver parties. A party is a lobby marked <see cref="Lobby.Party"/>: the host makes it from the app and shares
/// its key; anyone with the key joins (as a guest account when they have none). Each member is sent the others'
/// positions on their own topic (<see cref="Topics.PartyPositions"/>), so the Core decides exactly who sees whom:
/// a racer in a live event that does not allow party markers is neither sent nor shown.
/// </summary>
public sealed partial class CoreHub
{
	public const int MinPartySize = 2;
	public const int MaxPartySize = 32;
	public const int DefaultPartySize = 8;

	/// <summary>No more guest accounts than this at once (a guard against someone flooding the join page).</summary>
	public const int MaxGuests = 500;

	private long _partyRevision;
	private DateTime _lastPartyFrames;
	private DateTime _lastPartyHousekeeping;
	private readonly Dictionary<string, bool> _partyHiddenWas = new(StringComparer.Ordinal);

	private Lobby? PartyOf(string uuid) => _lobbies.Of(uuid).FirstOrDefault(l => l.Party);

	private Lobby? PartyWithKey(string key) => _lobbies.All.FirstOrDefault(l => l.Party && l.PartyKey == key);

	private string NewPartyKey()
	{
		string key;
		do key = PartyKeys.New();
		while (PartyWithKey(key) != null);
		return key;
	}

	// ================================================================ requests from the app

	private void PartyRequestIn(string uuid, ReadOnlySpan<byte> payload)
	{
		var request = PartyRequest.FromBytes(payload);
		if (request == null) return;
		var outbound = new List<Outbound>();
		PartyReply reply;
		lock (_gate) reply = ExecuteParty(uuid, request, outbound);
		reply.RequestId = request.RequestId;
		outbound.Insert(0, new Outbound(Topics.PartyAck(uuid), reply.ToBytes(), Retain: false, Reliable: true));
		if (!reply.Ok) _log.LogInformation("{Racer}: party {Action} refused - {Error}", Name(uuid), request.Action, reply.Error);
		Send(outbound);
	}

	private PartyReply ExecuteParty(string uuid, PartyRequest r, List<Outbound> outbound)
	{
		static PartyReply Fail(string error) => new() { Ok = false, Error = error };
		static PartyReply Done(string detail) => new() { Ok = true, Detail = detail };
		var racer = _racers.Find(uuid);
		if (racer == null) return Fail("no account");
		var party = PartyOf(uuid);
		bool isHost = party != null && party.LeadUuid == uuid;

		switch (r.Action)
		{
			case PartyRequest.Create:
			{
				if (racer.Guest) return Fail("a guest can't host a party - ask your host for a key");
				if (party != null) return Fail($"you are in {party.Name} - leave it first");
				var name = PartyJson.Name(r.Text) ?? Trim(racer.DisplayName + "'s party", 24);
				var made = _lobbies.Create(uuid, name);
				made.Party = true;
				made.LiveView = LobbyLiveView.Nobody;
				made.PublishConsent = false;
				made.MaxSize = Math.Clamp(r.MaxSize ?? DefaultPartySize, MinPartySize, MaxPartySize);
				made.PartyKey = NewPartyKey();
				made.Members.Add(new LobbyMemberRecord { Uuid = uuid, JoinedUtc = Now, MayPublish = true, Role = PartyRoles.Driver });
				_lobbies.Save();
				PartyChanged(made, outbound);
				_log.LogInformation("{Racer} made party {Party} (up to {Size})", Name(uuid), name, made.MaxSize);
				return Done($"{name} is ready - share the key {PartyKeys.Format(made.PartyKey)}.");
			}
			case PartyRequest.Join:
			{
				var key = PartyKeys.Normalise(r.Key);
				if (key == null) return Fail("that is not a party key - it looks like CD-XXXX-XXXX");
				var target = PartyWithKey(key);
				if (target == null) return Fail("no party has that key (the host may have made a new one)");
				if (party == target) return Done($"You are in {target.Name}.");
				if (party != null) return Fail($"you are in {party.Name} - leave it first");
				if (target.Everyone().Count() >= target.MaxSize) return Fail($"{target.Name} is full ({target.MaxSize})");
				target.Members.Add(new LobbyMemberRecord { Uuid = uuid, JoinedUtc = Now, MayPublish = true });
				_lobbies.Save();
				PartyChanged(target, outbound);
				return Done($"You joined {target.Name}.");
			}
		}

		if (party == null) return Fail("you are not in a party");
		switch (r.Action)
		{
			case PartyRequest.Leave:
				LeaveParty(uuid, party, outbound);
				return Done($"You left {party.Name}.");
			case PartyRequest.Name:
			{
				var name = PartyJson.Name(r.Text);
				if (name == null) return Fail("a name is 2 to 24 characters");
				MemberRecord(party, uuid).Nickname = name;
				if (racer.Guest) _racers.Rename(uuid, name);
				_lobbies.Save();
				PartyChanged(party, outbound);
				return Done($"You are {name} in {party.Name}.");
			}
			case PartyRequest.Colour:
				MemberRecord(party, uuid).Colour = PartyJson.Colour(r.ColourHex);
				_lobbies.Save();
				PartyChanged(party, outbound);
				return Done("Colour saved.");
			case PartyRequest.Ready:
			{
				var race = RaceOf(party.Id, party.Id);
				if (race.Phase is not (RacePhase.Preparing or RacePhase.CountingDown)) return Fail("there is no ready check right now");
				var problem = race.Ready(uuid, race.Generation, r.IsReady ?? true);
				if (problem != null) return Fail(problem);
				PartyRaceChanged(party, race, outbound);
				return Done(r.IsReady ?? true ? "Ready - the host starts the countdown." : "Not ready.");
			}
		}

		if (!isHost) return Fail("only the party's host can do that");
		switch (r.Action)
		{
			case PartyRequest.NewKey:
				party.PartyKey = NewPartyKey();
				_lobbies.Save();
				PartyChanged(party, outbound);
				return Done($"New key {PartyKeys.Format(party.PartyKey)} - the old one no longer works.");
			case PartyRequest.Size:
			{
				int size = Math.Clamp(r.MaxSize ?? party.MaxSize, MinPartySize, MaxPartySize);
				int now = party.Everyone().Count();
				if (size < now) return Fail($"there are {now} people in the party already");
				party.MaxSize = size;
				_lobbies.Save();
				PartyChanged(party, outbound);
				return Done($"Up to {size} people.");
			}
			case PartyRequest.Role:
			{
				if (r.Uuid == null || !party.Has(r.Uuid)) return Fail("they are not in your party");
				var role = PartyRoles.Normalise(r.RoleName);
				if (role == null && !string.IsNullOrWhiteSpace(r.RoleName)) return Fail("roles are " + string.Join(", ", PartyRoles.All));
				MemberRecord(party, r.Uuid).Role = role;
				_lobbies.Save();
				PartyChanged(party, outbound);
				return Done(role == null ? "Role cleared." : $"{MemberName(party, r.Uuid)} is {role}.");
			}
			case PartyRequest.Disband:
			{
				var everyone = party.Everyone().ToList();
				var name = party.Name;
				EndParty(party, everyone, outbound);
				_lobbies.Save();
				return Done($"{name} is disbanded - everyone has left.");
			}
			case PartyRequest.Kick:
			{
				if (r.Uuid == null || !party.Has(r.Uuid)) return Fail("they are not in your party");
				if (r.Uuid == uuid) return Fail("to leave your own party, use Leave");
				var name = MemberName(party, r.Uuid);
				LeaveParty(r.Uuid, party, outbound);
				return Done($"{name} removed.");
			}
			case PartyRequest.SetCourse:
			{
				var race = RaceOf(party.Id, party.Id);
				if (race.Phase is RacePhase.Preparing or RacePhase.CountingDown or RacePhase.Running) return Fail("a party race is on - end or reset it first");
				if (r.Course == null)
				{
					party.PartyCourse = null;
					_partyMaps.Remove(party.Id);
					_lobbies.Save();
					PartyChanged(party, outbound);
					return Done("Course cleared.");
				}
				var (map, problem) = PartyMap(party.Id, r.Course);
				if (map == null) return Fail(problem ?? "the course could not be used");
				party.PartyCourse = r.Course;
				_lobbies.Save();
				PartyChanged(party, outbound);
				int cps = r.Course.Checkpoints;
				return Done($"Course set: {cps} checkpoint{(cps == 1 ? "" : "s")} and the finish. Everyone can add it to their routes.");
			}
			case PartyRequest.Prepare:
			{
				if (party.PartyCourse == null) return Fail("set a course first (one of your routes)");
				var (map, problem) = PartyMap(party.Id, party.PartyCourse);
				if (map == null) return Fail(problem ?? "the course could not be used");
				var field = PartyField(party);
				if (field.Count == 0) return Fail("nobody online can race (drivers, or members with no role)");
				var race = RaceOf(party.Id, party.Id);
				problem = race.Prepare(field, string.IsNullOrWhiteSpace(r.Text) ? party.PartyCourse.RouteName is { Length: > 0 } rn ? rn : party.Name : r.Text, map, Now);
				if (problem != null) return Fail(problem);
				PartyRaceChanged(party, race, outbound);
				return Done($"Ready check: {field.Count} racer{(field.Count == 1 ? "" : "s")} - go to the start and press ready.");
			}
			case PartyRequest.Go:
			{
				var race = RaceOf(party.Id, party.Id);
				var problem = race.Countdown(r.Seconds ?? 10, Now);
				if (problem != null) return Fail(problem);
				PartyRaceChanged(party, race, outbound);
				return Done($"Countdown started: {race.Field.Count(u => race.States[u] == RacerRaceState.Ready)} racing.");
			}
			case PartyRequest.Finish:
			{
				var race = RaceOf(party.Id, party.Id);
				if (race.Phase is not (RacePhase.Running or RacePhase.CountingDown)) return Fail("no party race is running");
				outbound.AddRange(EndRace(party, race));
				PartyRaceChanged(party, race, outbound);
				return Done("Race ended and logged.");
			}
			case PartyRequest.Reset:
			{
				var race = RaceOf(party.Id, party.Id);
				var field = race.Field.ToList();
				race.Reset();
				foreach (var u in field) outbound.Add(new Outbound(Topics.Run(u), new RacerRun { EventName = party.Name, GroupId = race.GroupId, Phase = "Idle", State = "Entered", ServerUtc = Now }.ToBytes(), Retain: true, Reliable: true));
				PartyChanged(party, outbound);
				return Done("Race cleared.");
			}
		}
		return Fail("Co-Driver sent a party request this server does not know: " + r.Action);
	}

	/// <summary>Takes a member out (leaving, or removed by the host); the host's leaving hands the party on, or ends it.</summary>
	private void LeaveParty(string uuid, Lobby party, List<Outbound> outbound)
	{
		var everyone = party.Everyone().ToList();
		party.Members.RemoveAll(m => m.Uuid == uuid);
		if (party.LeadUuid == uuid)
		{
			var heir = party.Members.Where(m => !(_racers.Find(m.Uuid)?.Guest ?? true)).OrderBy(m => m.JoinedUtc).FirstOrDefault()
				?? party.Members.OrderBy(m => m.JoinedUtc).FirstOrDefault();
			if (heir == null)
			{
				EndParty(party, everyone, outbound);
				return;
			}
			party.LeadUuid = heir.Uuid;
		}
		_lobbies.Save();
		if (_latest.TryGetValue(party.Id, out var latest)) latest.Remove(uuid);
		outbound.Add(NoPartyMessage(uuid));
		PartyChanged(party, outbound);
		// A guest linked to an event (or in another lobby) keeps their login.
		if (_racers.Find(uuid)?.Guest == true && !_lobbies.Of(uuid).Any()) _racers.RemoveGuest(uuid);
	}

	private void EndParty(Lobby party, List<string> everyone, List<Outbound> outbound)
	{
		_lobbies.Remove(party.Id);
		_latest.Remove(party.Id);
		foreach (var u in everyone)
		{
			outbound.Add(NoPartyMessage(u));
			if (_racers.Find(u)?.Guest == true && !_lobbies.Of(u).Any()) _racers.RemoveGuest(u);
		}
	}

	/// <summary>
	/// Someone without an account joins with the key (POST /api/party/join): a guest account, already in the party.
	/// The answer carries the pairing string their app connects with.
	/// </summary>
	public PartyJoinAnswer GuestJoin(string? keyText, string? nameText)
	{
		var key = PartyKeys.Normalise(keyText);
		if (key == null) return new PartyJoinAnswer { Error = "that is not a party key - it looks like CD-XXXX-XXXX" };
		var name = PartyJson.Name(nameText);
		if (name == null) return new PartyJoinAnswer { Error = "a name is 2 to 24 characters" };
		var outbound = new List<Outbound>();
		PartyJoinAnswer answer;
		lock (_gate)
		{
			var party = PartyWithKey(key);
			if (party == null) return new PartyJoinAnswer { Error = "no party has that key (the host may have made a new one)" };
			if (party.Everyone().Count() >= party.MaxSize) return new PartyJoinAnswer { Error = $"{party.Name} is full ({party.MaxSize})" };
			if (_racers.All.Count(x => x.Guest) >= MaxGuests) return new PartyJoinAnswer { Error = "this server has too many guests right now - try again later" };
			var guest = _racers.RegisterGuest(name);
			party.Members.Add(new LobbyMemberRecord { Uuid = guest.Racer.Uuid, JoinedUtc = Now, MayPublish = true, Nickname = name });
			_lobbies.Save();
			PartyChanged(party, outbound);
			answer = new PartyJoinAnswer { Ok = true, Pairing = guest.Pairing, Party = party.Name, Host = MemberName(party, party.LeadUuid) };
			_log.LogInformation("guest {Name} joined party {Party}", name, party.Name);
		}
		Send(outbound);
		return answer;
	}

	// ================================================================ what each member is told

	private LobbyMemberRecord MemberRecord(Lobby party, string uuid)
	{
		var member = party.Member(uuid);
		if (member == null)
		{
			member = new LobbyMemberRecord { Uuid = uuid, JoinedUtc = party.CreatedUtc, MayPublish = true };
			party.Members.Add(member);
		}
		return member;
	}

	private string MemberName(Lobby party, string uuid)
	{
		var nickname = party.Member(uuid)?.Nickname;
		if (!string.IsNullOrWhiteSpace(nickname)) return nickname;
		var racer = _racers.Find(uuid);
		return racer?.DisplayName is { Length: > 0 } d ? d : racer?.RsiHandle ?? uuid[..Math.Min(8, uuid.Length)];
	}

	/// <summary>Whether a racer is in a live event that hides party markers (and which one).</summary>
	private (bool Hidden, string? Reason) PartyHidden(string uuid)
	{
		foreach (var lobby in _lobbies.Of(uuid))
		{
			if (lobby.Party || lobby.EventId == null) continue;
			var ev = _events.Find(lobby.EventId);
			if (ev is { Status: EventStatus.Live, PartyMarkers: false }) return (true, $"Party markers are off during {ev.Name}");
		}
		return (false, null);
	}

	private PartyState PartyStateFor(string uuid)
	{
		var party = PartyOf(uuid);
		if (party == null) return new PartyState { Revision = ++_partyRevision };
		var (hidden, reason) = PartyHidden(uuid);
		return new PartyState
		{
			PartyId = party.Id,
			Name = party.Name,
			HostUuid = party.LeadUuid,
			Key = uuid == party.LeadUuid && party.PartyKey != null ? PartyKeys.Format(party.PartyKey) : null,
			MaxSize = party.MaxSize,
			Hidden = hidden,
			HiddenReason = reason,
			Revision = ++_partyRevision,
			Course = party.PartyCourse,
			Race = PartyRaceFor(party),
			Members = party.Everyone().Select(u => new PartyMemberInfo
			{
				Uuid = u,
				Name = MemberName(party, u),
				Role = party.Member(u)?.Role,
				Colour = party.Member(u)?.Colour,
				IsHost = u == party.LeadUuid,
				Guest = _racers.Find(u)?.Guest ?? false,
				Online = _online.ContainsKey(u),
				Hidden = PartyHidden(u).Hidden
			}).OrderByDescending(m => m.IsHost).ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToList()
		};
	}

	private Outbound PartyStateMessage(string uuid) => new(Topics.PartyState(uuid), PartyStateFor(uuid).ToBytes(), Retain: true, Reliable: true);

	private Outbound NoPartyMessage(string uuid) => new(Topics.PartyState(uuid), new PartyState { Revision = ++_partyRevision }.ToBytes(), Retain: true, Reliable: true);

	/// <summary>Tells everyone in the party how it is now.</summary>
	private void PartyChanged(Lobby party, List<Outbound> outbound)
	{
		foreach (var u in party.Everyone()) outbound.Add(PartyStateMessage(u));
	}

	/// <summary>On connecting or leaving: the racer's own party state, and the others see them come and go.</summary>
	private void PartyPresence(string uuid, List<Outbound> outbound)
	{
		var party = PartyOf(uuid);
		if (party == null) outbound.Add(NoPartyMessage(uuid));
		else PartyChanged(party, outbound);
	}

	// ================================================================ positions, twice a second

	/// <summary>
	/// Team markers: in a live team event, each member gets their teammates' fresh positions on their party topic (the
	/// app shows them like party members). Not in transponder events, which take no positions.
	/// </summary>
	private void TeamFrames(DateTime now, List<Outbound> outbound)
	{
		foreach (var ev in _events.List(includeUnpublished: true).Where(e => e.Status == EventStatus.Live && e.TeamRules != null && !e.Transponder))
		{
			var lobby = EventLobby(ev);
			if (lobby == null || !_latest.TryGetValue(lobby.Id, out var latest)) continue;
			foreach (var entry in ev.Entries.Where(x => x.TeamId != null && !x.Withdrawn && x.Seats.Count > 1))
			{
				var shown = entry.Seats.Select(s => latest.GetValueOrDefault(s.Uuid)).Where(u => u != null && PositionFresh(u.Uuid, now)).Cast<PositionUpdate>().ToList();
				if (shown.Count == 0) continue;
				foreach (var seat in entry.Seats)
				{
					if (!_online.ContainsKey(seat.Uuid)) continue;
					var others = shown.Where(u => !string.Equals(u.Uuid, seat.Uuid, StringComparison.OrdinalIgnoreCase)).ToList();
					if (others.Count == 0) continue;
					var set = others.GroupBy(u => u.Set).OrderByDescending(g => g.Count()).First().Key;
					var frame = new PositionFrame { TUtcMicros = ProtocolTime.ToMicros(now), Set = set, Racers = others };
					outbound.Add(new Outbound(Topics.PartyPositions(seat.Uuid), JsonSerializer.SerializeToUtf8Bytes(frame, ProtocolJsonContext.Default.PositionFrame), Retain: false, Reliable: false));
				}
			}
		}
	}

	/// <summary>
	/// Each online member gets the fresh positions of the rest of their party on their own topic - except while
	/// either side is racing a live event that hides party markers. Called from Tick, inside the lock.
	/// </summary>
	private void PartyFrames(DateTime now, List<Outbound> outbound)
	{
		if ((now - _lastPartyFrames).TotalMilliseconds < 450) return;
		_lastPartyFrames = now;
		foreach (var party in _lobbies.All.Where(l => l.Party).ToList())
		{
			// A member starting or ending a hidden event: tell the party (their markers go or come back).
			bool changed = false;
			foreach (var u in party.Everyone())
			{
				bool hidden = PartyHidden(u).Hidden;
				if (!_partyHiddenWas.TryGetValue(u, out var was) || was != hidden) { _partyHiddenWas[u] = hidden; changed = true; }
			}
			if (changed) PartyChanged(party, outbound);

			if (!_latest.TryGetValue(party.Id, out var latest)) continue;
			foreach (var stale in latest.Where(kv => !PositionFresh(kv.Value.Uuid, now)).Select(kv => kv.Key).ToList()) latest.Remove(stale);
			var shown = latest.Values.Where(u => !PartyHidden(u.Uuid).Hidden).ToList();
			if (shown.Count == 0) continue;
			foreach (var recipient in party.Everyone())
			{
				if (!_online.ContainsKey(recipient) || PartyHidden(recipient).Hidden) continue;
				var others = shown.Where(u => !string.Equals(u.Uuid, recipient, StringComparison.OrdinalIgnoreCase)).ToList();
				if (others.Count == 0) continue;
				var set = others.GroupBy(u => u.Set).OrderByDescending(g => g.Count()).First().Key;
				var frame = new PositionFrame { TUtcMicros = ProtocolTime.ToMicros(now), Set = set, Racers = others };
				outbound.Add(new Outbound(Topics.PartyPositions(recipient), JsonSerializer.SerializeToUtf8Bytes(frame, ProtocolJsonContext.Default.PositionFrame), Retain: false, Reliable: false));
			}
		}
		TeamFrames(now, outbound);
		if ((now - _lastPartyHousekeeping).TotalMinutes >= 10)
		{
			_lastPartyHousekeeping = now;
			// Guests who are in no party any more (the party ended while the Core was down, say).
			foreach (var guest in _racers.All.Where(x => x.Guest && !_lobbies.Of(x.Uuid).Any() && (now - x.CreatedUtc).TotalMinutes > 10).ToList())
				_racers.RemoveGuest(guest.Uuid);
		}
	}

	// ================================================================ party races

	/// <summary>Party courses made into tracks the Core can time, by party id (kept in memory; rebuilt from the saved course).</summary>
	private readonly Dictionary<string, (string Hash, HeldMap Map)> _partyMaps = new(StringComparer.Ordinal);

	private (HeldMap? Map, string? Problem) PartyMap(string partyId, EventCourse course)
	{
		var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(course, PartyJson.Options)))[..16];
		if (_partyMaps.TryGetValue(partyId, out var held) && held.Hash == hash) return (held.Map, null);
		var id = new Guid(System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes("party:" + partyId + ":" + hash)));
		var name = string.IsNullOrWhiteSpace(course.RouteName) ? "Party course" : course.RouteName.Trim();
		var (json, problem) = EventCourseMap.Build(course, id, name.Length > 60 ? name[..60] : name);
		if (json == null) return (null, problem);
		if (!Uplink.Contracts.MapFile.TryParse(json, "", out var map, out var why) || map == null) return (null, "the course could not be made into a track: " + why);
		var made = new HeldMap(map, Uplink.Contracts.MapPackage.Pack(json, new Dictionary<string, byte[]>()), hash, "party", "party", partyId);
		_partyMaps[partyId] = (hash, made);
		return (made, null);
	}

	/// <summary>Who races in a party race: members online now whose role is Driver or none (co-drivers, support and spectators watch).</summary>
	private List<string> PartyField(Lobby party) => party.Everyone()
		.Where(u => _online.ContainsKey(u))
		.Where(u => party.Member(u)?.Role is null or PartyRoles.Driver)
		.ToList();

	/// <summary>The party race as everyone in the party sees it, or null when there is none.</summary>
	private PartyRace? PartyRaceFor(Lobby party)
	{
		if (!_races.TryGetValue(party.Id, out var race) || race.Phase == RacePhase.Idle) return null;
		var start = race.StartsUtc;
		var racers = race.Field.Select(u =>
		{
			var splits = race.Splits.GetValueOrDefault(u) ?? [];
			var state = race.States.GetValueOrDefault(u);
			long? Ms(DateTime t) => start is { } s ? (long)(t - s).TotalMilliseconds : null;
			return new PartyRacer
			{
				Uuid = u,
				Name = MemberName(party, u),
				State = state.ToString(),
				Passed = splits.Count,
				LastSplitMs = splits.Count > 0 ? Ms(splits[^1]) : null,
				FinishMs = state == RacerRaceState.Finished && splits.Count > 0 ? Ms(splits[^1]) : null
			};
		}).ToList();
		int place = 0;
		foreach (var f in racers.Where(x => x.FinishMs != null).OrderBy(x => x.FinishMs)) f.Place = ++place;
		return new PartyRace
		{
			Phase = race.Phase.ToString(),
			Generation = race.Generation,
			Name = race.MatchName ?? "Party race",
			StartUtc = start,
			ServerUtc = Now,
			Gates = race.Gates.Count,
			Racers = racers.OrderBy(x => x.Place == 0 ? int.MaxValue : x.Place).ThenByDescending(x => x.Passed).ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList()
		};
	}

	/// <summary>A party race changed: the race panel of everyone in it, and the party's own view.</summary>
	private void PartyRaceChanged(Lobby party, Uplink.Core.Races.Race race, List<Outbound> outbound)
	{
		outbound.Add(RaceStateMessage(party, race));
		foreach (var who in race.Field) if (RunMessage(party, race, who) is { } run) outbound.Add(run);
		PartyChanged(party, outbound);
	}

	private static string Trim(string text, int max) => text.Length <= max ? text : text[..max];
}
