using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Racers;
using Uplink.Core.Races;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// Teams: made under Account ▸ Teams and joined with an invite key; a captain registers the team for a team event, seating its
/// members in the event's roles. In the race the team is one entry with a stand-in id ("tm-…"): the race times the team from its
/// current driver's positions only, every member's positions go into the event files, anything sent to the stand-in goes to every
/// member, and any member whose role may drive takes over with "I'm driving". The team's time stops when its driver finishes.
/// </summary>
public sealed partial class CoreHub
{
	private readonly TeamStore _teams;

	/// <summary>Team entries' stand-ins start with this; real accounts never do.</summary>
	public const string TeamPrefix = "tm-";

	public static bool IsTeamStandIn(string? uuid) => uuid != null && uuid.StartsWith(TeamPrefix, StringComparison.Ordinal);

	/// <summary>The entry this account races under in an event: their own, or their team's.</summary>
	private static EventEntry? EntryOf(RaceEvent ev, string uuid) =>
		ev.Entries.FirstOrDefault(e => !e.Withdrawn && (e.Uuid == uuid || e.Seats.Any(s => s.Uuid == uuid)));

	/// <summary>The team entry a member races under in this lobby's event (null for solo drivers, parties and other lobbies).</summary>
	private EventEntry? TeamEntryOfMember(Lobby lobby, string uuid) =>
		lobby.Party || EventOfLobby(lobby) is not { } ev ? null : ev.Entries.FirstOrDefault(e => e.TeamId != null && !e.Withdrawn && e.Seats.Any(s => s.Uuid == uuid));

	/// <summary>Who the race knows this account as: the team's stand-in for a team member, else themselves.</summary>
	private string RacerIdFor(Lobby lobby, string uuid) => TeamEntryOfMember(lobby, uuid)?.Uuid ?? uuid;

	private static PositionUpdate As(PositionUpdate u, string uuid) => new()
	{
		Uuid = uuid, TUtcMicros = u.TUtcMicros, Set = u.Set, X = u.X, Y = u.Y, Z = u.Z, Pitch = u.Pitch, Yaw = u.Yaw, Roll = u.Roll,
		SpeedMps = u.SpeedMps, Container = u.Container, Clock = u.Clock, Replayed = u.Replayed
	};

	/// <summary>Everything addressed to a team's stand-in goes to each of its members instead.</summary>
	private List<Outbound> FanOutTeams(IReadOnlyList<Outbound> outbound)
	{
		var result = new List<Outbound>(outbound.Count);
		Dictionary<string, List<string>>? members = null;
		foreach (var o in outbound)
		{
			if (!o.Topic.StartsWith("racer/" + TeamPrefix, StringComparison.Ordinal)) { result.Add(o); continue; }
			if (members == null)
			{
				lock (_gate)
					members = _events.List(includeUnpublished: true).SelectMany(e => e.Entries).Where(e => e.TeamId != null && IsTeamStandIn(e.Uuid))
						.GroupBy(e => e.Uuid).ToDictionary(g => g.Key, g => g.First().Seats.Select(s => s.Uuid).ToList());
			}
			int slash = o.Topic.IndexOf('/', "racer/".Length);
			string standIn = slash < 0 ? o.Topic["racer/".Length..] : o.Topic["racer/".Length..slash];
			string rest = slash < 0 ? "" : o.Topic[slash..];
			if (members.TryGetValue(standIn, out var seats))
				foreach (var member in seats) result.Add(o with { Topic = "racer/" + member + rest });
		}
		return result;
	}

	// ================================================================ Account ▸ Teams

	/// <summary>Team requests from Account ▸ Teams and the racer side of team events; null when it isn't one.</summary>
	private EventReply? TeamRequest(string uuid, EventRequest r, List<Outbound> outbound)
	{
		static EventReply Fail(string error) => new() { Ok = false, Error = error };
		static EventReply Done(string detail) => new() { Ok = true, Detail = detail };
		switch (r.Action)
		{
			case EventRequest.TeamCreate:
			{
				var name = TeamName(r.Name);
				if (name == null) return Fail("a team name is 2 to 32 letters, numbers or spaces");
				if (_teams.Of(uuid).Count() >= TeamStore.MaxTeamsPerRacer) return Fail($"you are in {TeamStore.MaxTeamsPerRacer} teams already");
				if (_teams.All.Any(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase))) return Fail("a team with that name already exists");
				var team = _teams.Create(uuid, name);
				_log.LogInformation("{Racer} made team {Team}", Name(uuid), name);
				return new EventReply { Ok = true, Detail = $"Team {name} made. Invite people with its key.", Key = TeamKeys.Format(team.Key) };
			}
			case EventRequest.TeamJoin:
			{
				var team = _teams.ByKey(r.Key);
				if (team == null) return Fail("no team has that key (the captain may have made a new one)");
				if (team.Has(uuid)) return Done($"You are already in {team.Name}.");
				if (team.Members.Count + 1 >= TeamStore.MaxMembers) return Fail($"{team.Name} is full ({TeamStore.MaxMembers})");
				if (_teams.Of(uuid).Count() >= TeamStore.MaxTeamsPerRacer) return Fail($"you are in {TeamStore.MaxTeamsPerRacer} teams already");
				team.Members.Add(uuid);
				_teams.Save();
				return Done($"You joined {team.Name}.");
			}
			case EventRequest.TeamLeave:
			{
				var team = _teams.Find(r.TeamId);
				if (team == null || !team.Has(uuid)) return Fail("you are not in that team");
				if (SeatedIn(team, uuid) is { } busy) return Fail($"you are seated for {busy} - the captain must take you off it first");
				if (team.CaptainUuid == uuid)
				{
					if (team.Members.Count == 0)
					{
						if (RegisteredIn(team) is { } ev) return Fail($"{team.Name} is entered in {ev} - withdraw it first");
						_teams.Remove(team);
						return Done($"You left {team.Name}; it had no one else, so it is gone.");
					}
					team.CaptainUuid = team.Members[0];
					team.Members.RemoveAt(0);
				}
				else team.Members.Remove(uuid);
				_teams.Save();
				return Done($"You left {team.Name}.");
			}
			case EventRequest.TeamRemove:
			{
				var team = _teams.Find(r.TeamId);
				if (team == null || team.CaptainUuid != uuid) return Fail("only the captain can remove people");
				if (r.Uuid == null || !team.Members.Contains(r.Uuid)) return Fail("they are not in the team");
				if (SeatedIn(team, r.Uuid) is { } busy) return Fail($"they are seated for {busy} - re-seat the team first");
				team.Members.Remove(r.Uuid);
				_teams.Save();
				return Done($"{Name(r.Uuid)} removed from {team.Name}.");
			}
			case EventRequest.TeamNewKey:
			{
				var team = _teams.Find(r.TeamId);
				if (team == null || team.CaptainUuid != uuid) return Fail("only the captain can make a new key");
				team.Key = TeamKeys.New();
				_teams.Save();
				return new EventReply { Ok = true, Detail = "New key made; the old one no longer works.", Key = TeamKeys.Format(team.Key) };
			}
			case EventRequest.TeamRename:
			{
				var team = _teams.Find(r.TeamId);
				if (team == null || team.CaptainUuid != uuid) return Fail("only the captain can rename the team");
				var name = TeamName(r.Name);
				if (name == null) return Fail("a team name is 2 to 32 letters, numbers or spaces");
				if (RegisteredIn(team) is { } ev) return Fail($"{team.Name} is entered in {ev} - rename it after the event");
				team.Name = name;
				_teams.Save();
				return Done($"Renamed to {name}.");
			}
			case EventRequest.TeamDisband:
			{
				var team = _teams.Find(r.TeamId);
				if (team == null || team.CaptainUuid != uuid) return Fail("only the captain can disband the team");
				if (RegisteredIn(team) is { } ev) return Fail($"{team.Name} is entered in {ev} - withdraw it first");
				_teams.Remove(team);
				return Done($"{team.Name} disbanded.");
			}
			case EventRequest.TeamLookup:
			{
				var key = EventKeys.Normalise(r.Key);
				if (key == null || DeskEventWithKey(key) is not { } ev) return Fail("no event has that key");
				if (ev.TeamRules == null) return Fail($"{ev.Name} is not a team event - link with your own name instead");
				return new EventReply { Ok = true, EventId = ev.Id, EventName = ev.Name, Rules = ev.TeamRules, Detail = ev.Name };
			}
			case EventRequest.TeamRegister:
			{
				var problem = RegisterTeam(uuid, r, outbound, out var detail);
				return problem != null ? Fail(problem) : Done(detail!);
			}
			case EventRequest.TeamDrive:
			{
				var problem = TakeTheWheel(uuid, r.EventId, outbound, out var detail);
				return problem != null ? Fail(problem) : Done(detail!);
			}
			default:
				return null;
		}
	}

	private static string? TeamName(string? text)
	{
		var name = new string((text ?? "").Trim().Where(c => !char.IsControl(c)).ToArray());
		return name.Length is >= 2 and <= 32 ? name : null;
	}

	/// <summary>A live or upcoming event this member is seated for (null when none).</summary>
	private string? SeatedIn(Team team, string uuid) =>
		_events.List(includeUnpublished: true).Where(e => e.Status != EventStatus.Finished)
			.FirstOrDefault(e => e.Entries.Any(x => x.TeamId == team.Id && !x.Withdrawn && x.Seats.Any(s => s.Uuid == uuid)))?.Name;

	private string? RegisteredIn(Team team) =>
		_events.List(includeUnpublished: true).Where(e => e.Status != EventStatus.Finished).FirstOrDefault(e => e.Entries.Any(x => x.TeamId == team.Id && !x.Withdrawn))?.Name;

	/// <summary>My teams, for the desk (Account ▸ Teams).</summary>
	private List<RacingTeamInfo> TeamsOf(string uuid) => _teams.Of(uuid).OrderBy(t => t.Name).Select(t => new RacingTeamInfo
	{
		Id = t.Id,
		Name = t.Name,
		IAmCaptain = t.CaptainUuid == uuid,
		Key = t.CaptainUuid == uuid ? TeamKeys.Format(t.Key) : null,
		Members = t.Everyone().Select(m => new RacingTeamMember { Uuid = m, Name = _racers.Find(m)?.DisplayName ?? Name(m), Captain = m == t.CaptainUuid, Online = _online.ContainsKey(m) }).ToList()
	}).ToList();

	// ================================================================ team events

	/// <summary>
	/// The captain enters their team (or re-seats it, or withdraws it with no seats) for a team event, by its event key.
	/// The team gets a stand-in id; its members join the event's lobby and follow the team's start.
	/// </summary>
	private string? RegisterTeam(string uuid, EventRequest r, List<Outbound> outbound, out string? detail)
	{
		detail = null;
		var key = EventKeys.Normalise(r.Key);
		if (key == null) return "that is not an event key - it looks like EV-XXXX-XXXX";
		var ev = DeskEventWithKey(key);
		if (ev == null) return "no event has that key (the coordinator may have made a new one)";
		if (ev.TeamRules is not { } rules) return $"{ev.Name} is not a team event";
		if (ev.MinUplink is { } minUplink && !Uplink.Protocol.UplinkVersions.Meets(r.AppVersion, minUplink))
			return Uplink.Protocol.UplinkVersions.TooOld(ev.Name, minUplink, r.AppVersion);
		var team = _teams.Find(r.TeamId);
		if (team == null || team.CaptainUuid != uuid) return "only the team's captain can enter it";
		if (ev.FirstStartUtc != null) return $"{ev.Name} has already started";
		if (ev.RegistrationClosesUtc is { } closed && Now > closed) return $"entries for {ev.Name} closed at {closed:yyyy-MM-dd HH:mm} UTC - ask race control to change your team";
		// Events that take registrations (v1.5): a team registers, changes or withdraws only while registration is open.
		if (ev.SelfRegister && RegistrationShut(ev) is { } shut) return shut;
		// The team's entry, or its name on the coordinator's list (not linked yet).
		var entry = ev.Entries.FirstOrDefault(e => e.TeamId == team.Id && !e.Withdrawn)
			?? ev.Entries.FirstOrDefault(e => !e.Withdrawn && e.Uuid.Length == 0 && EventNames.Same(e.GivenName ?? e.RsiHandle, team.Name));
		if (r.Seats is not { Count: > 0 })
		{
			if (entry == null || entry.TeamId != team.Id) return $"{team.Name} is not entered in {ev.Name}";
			LogEvent(ev, "team", $"{team.Name} withdrawn by the captain", entry.Uuid, by: Name(uuid));
			UnlinkEntry(ev, entry, outbound); // the name stays on the coordinator's list
			detail = $"{team.Name} withdrawn from {ev.Name}.";
			return null;
		}
		if (entry != null && ev.Status == EventStatus.Live && rules.RolesLocked) return "roles are locked once the ready check has started";
		return SeatTeam(ev, team, entry, r.Seats, r.Class, Name(uuid), outbound, out detail);
	}

	/// <summary>
	/// Seats a team for an event (new entry, or re-seated): by its captain, or by race control at any time before the
	/// team's start. Checks the event's team rules; the members join the event's lobby.
	/// </summary>
	private string? SeatTeam(RaceEvent ev, Team team, EventEntry? entry, List<TeamSeat> seatsIn, string? cls, string byName, List<Outbound> outbound, out string? detail)
	{
		detail = null;
		if (ev.TeamRules is not { } rules) return $"{ev.Name} is not a team event";
		if (ev.FirstStartUtc != null) return $"{ev.Name} has already started";
		var lobby = EventLobby(ev);
		var r = new { Seats = seatsIn, Class = cls };
		var seats = r.Seats.Where(s => s != null).Select(s => new TeamSeat { Uuid = s.Uuid, Role = (s.Role ?? "").Trim(), Name = _racers.Find(s.Uuid)?.DisplayName ?? Name(s.Uuid) }).ToList();
		if (seats.Any(s => !team.Has(s.Uuid))) return "everyone seated must be in the team";
		if (rules.Check(seats, r.Class) is { } problem) return problem;
		foreach (var s in seats)
		{
			if (ev.Entries.Any(x => !x.Withdrawn && x != entry && (x.Uuid == s.Uuid || x.Seats.Any(o => o.Uuid == s.Uuid))))
				return $"{s.Name} is already entered in {ev.Name} (on their own or with another team)";
		}
		bool fresh = entry == null || entry.TeamId == null;
		if (entry != null && entry.TeamId == null)
		{
			entry.Uuid = TeamPrefix + Secret(8);
			entry.TeamId = team.Id;
			entry.StreamId ??= Secret(6);
		}
		if (entry == null)
		{
			string name = team.Name;
			for (int n = 2; ev.Entries.Any(x => !x.Withdrawn && EventNames.Same(x.GivenName ?? x.RsiHandle, name)); n++) name = $"{team.Name} ({n})";
			entry = new EventEntry { Uuid = TeamPrefix + Secret(8), GivenName = name, RsiHandle = name, DisplayName = name, TeamId = team.Id, RegisteredUtc = Now, StreamId = Secret(6), SelfRegistered = ev.SelfRegister };
			ev.Entries.Add(entry);
		}
		var before = entry.Seats.Select(s => s.Uuid).ToList();
		entry.Seats = seats;
		entry.Class = rules.Classes.FirstOrDefault(c => string.Equals(c, r.Class, StringComparison.OrdinalIgnoreCase));
		if (entry.DriverUuid == null || !seats.Any(s => s.Uuid == entry.DriverUuid && rules.MayDrive(s.Role)))
			entry.DriverUuid = seats.First(s => rules.MayDrive(s.Role)).Uuid;
		if (!lobby.Has(entry.Uuid)) lobby.Members.Add(new LobbyMemberRecord { Uuid = entry.Uuid, MayPublish = false, JoinedUtc = Now });
		lobby.Members.RemoveAll(m => before.Contains(m.Uuid) && !seats.Any(s => s.Uuid == m.Uuid) && !ev.Entries.Any(x => x.Uuid == m.Uuid));
		foreach (var s in seats.Where(s => !lobby.Has(s.Uuid))) lobby.Members.Add(new LobbyMemberRecord { Uuid = s.Uuid, MayPublish = true, JoinedUtc = Now });
		foreach (var slot in lobby.Slots.Where(sl => sl.Uuid == entry.Uuid)) slot.Members = seats.Select(s => s.Uuid).ToList();
		_lobbies.Save();
		_events.Save();
		outbound.AddRange(RefreshMembership(seats.Select(s => s.Uuid).Concat(before).Distinct()));
		LogEvent(ev, "team", (fresh ? "entered: " : "re-seated: ") + string.Join(", ", seats.Select(s => $"{s.Name} ({s.Role})")) + (entry.Class != null ? $" · class {entry.Class}" : ""), entry.Uuid, by: byName);
		if (ev.Status == EventStatus.Live) PrepareEvent(ev.Id);
		detail = fresh ? $"{team.Name} entered in {ev.Name}." : $"{team.Name} re-seated for {ev.Name}.";
		return null;
	}

	/// <summary>"I'm driving": a member whose role may drive takes over the team's vehicle; logged with the time and place.</summary>
	private string? TakeTheWheel(string uuid, string? eventId, List<Outbound> outbound, out string? detail)
	{
		detail = null;
		var ev = _events.List(includeUnpublished: true).Where(e => e.EventKey != null && e.Status == EventStatus.Live && (eventId == null || e.Id == eventId))
			.FirstOrDefault(e => e.Entries.Any(x => x.TeamId != null && !x.Withdrawn && x.Seats.Any(s => s.Uuid == uuid)));
		if (ev == null || ev.TeamRules is not { } rules) return "you are not in a team event that is on";
		var entry = ev.Entries.First(x => x.TeamId != null && !x.Withdrawn && x.Seats.Any(s => s.Uuid == uuid));
		var seat = entry.Seats.First(s => s.Uuid == uuid);
		if (entry.DriverUuid == uuid) { detail = "You are already driving."; return null; }
		var problem = SetTeamDriver(ev, entry, uuid, seat.Name, outbound, out _);
		if (problem != null) return problem;
		detail = $"You are driving for {entry.GivenName}.";
		return null;
	}

	/// <summary>
	/// Changes who drives a team (the member, or race control for them): only a member whose role may drive. Logged with the race
	/// time and the new driver's place; everyone in the team gets the run again (the race panel names the driver).
	/// </summary>
	private string? SetTeamDriver(RaceEvent ev, EventEntry entry, string? memberUuid, string by, List<Outbound> outbound, out string? detail)
	{
		detail = null;
		if (ev.TeamRules is not { } rules) return "not a team event";
		if (ev.Status == EventStatus.Finished) return "the event is over";
		var seat = entry.Seats.FirstOrDefault(s => s.Uuid == memberUuid);
		if (seat == null) return "they are not in this team";
		if (!rules.MayDrive(seat.Role)) return $"{seat.Name}'s role ({seat.Role}) may not drive in this event";
		if (entry.DriverUuid == seat.Uuid) { detail = $"{seat.Name} is already driving."; return null; }
		var was = entry.Seats.FirstOrDefault(s => s.Uuid == entry.DriverUuid)?.Name ?? "nobody";
		entry.DriverUuid = seat.Uuid;
		_events.Save();
		var lobby = EventLobby(ev);
		string clock = "-";
		if (_races.TryGetValue(lobby.GroupFor(entry.Uuid), out var race) && race.StartsUtc is { } start && race.ClockUtc(Now) > start)
			clock = Elapsed((long)(race.ClockUtc(Now) - start).TotalMilliseconds);
		PositionUpdate? at = _latest.TryGetValue(lobby.Id, out var latest) && latest.TryGetValue(seat.Uuid, out var p) ? p : null;
		string where = at == null ? "no position yet" : $"{at.Container ?? "?"} ({at.X:0.000}, {at.Y:0.000}, {at.Z:0.000}) km";
		LogEvent(ev, "driver", $"driver swap at {clock}: {was} → {seat.Name} · {where}", entry.Uuid, by: by,
			data: new { from = was, to = seat.Name, clock, container = at?.Container, km = at == null ? null : new[] { at.X, at.Y, at.Z } });
		if (race != null && RunMessage(lobby, race, entry.Uuid) is { } run) outbound.Add(run);
		detail = $"{seat.Name} is driving for {entry.GivenName}.";
		return null;
	}
}
