using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// Registration (v1.5): racers and teams sign up for an event with its key while its registration window is open. Once it closes,
/// the key no longer registers anyone - it only lets registered racers enter (link) for the race, and race control confirms,
/// verifies and logs results as before. Home ▸ My Events lists everything a racer is registered or entered in.
/// </summary>
public sealed partial class CoreHub
{
	/// <summary>Where an event's registration stands now (<see cref="RegistrationStates"/>).</summary>
	private string RegistrationOf(RaceEvent ev)
	{
		if (!ev.SelfRegister) return RegistrationStates.None;
		if (ev.FirstStartUtc != null || ev.Status == EventStatus.Finished || ev.RegistrationClosed) return RegistrationStates.Closed;
		if (ev.RegistrationClosesUtc is { } closes && Now >= closes) return RegistrationStates.Closed;
		if (ev.RegistrationOpensUtc is { } opens && Now < opens) return RegistrationStates.NotYet;
		return RegistrationStates.Open;
	}

	/// <summary>Why a registration can't be made or changed now, or null while it can.</summary>
	private string? RegistrationShut(RaceEvent ev)
	{
		return RegistrationOf(ev) switch
		{
			RegistrationStates.None => $"{ev.Name} doesn't take registrations - race control lists its drivers; enter with the key and the name you gave them",
			RegistrationStates.NotYet => $"registration for {ev.Name} opens {ev.RegistrationOpensUtc:yyyy-MM-dd HH:mm} UTC",
			RegistrationStates.Closed => ev.FirstStartUtc != null ? $"{ev.Name} has already started" : $"registration for {ev.Name} has closed - the key now only enters racers who registered",
			_ => null
		};
	}

	private static List<string> CleanClasses(IEnumerable<string>? classes) =>
		(classes ?? []).Select(c => EventNames.Clean(c, 1, 32)).Where(c => c != null).Cast<string>()
			.Distinct(StringComparer.OrdinalIgnoreCase).Take(12).ToList();

	private EventReply? RegistrationRequest(Racers.Racer racer, EventRequest r, List<Outbound> outbound)
	{
		static EventReply Fail(string error) => new() { Ok = false, Error = error };
		static EventReply Done(string detail, string? eventId = null) => new() { Ok = true, Detail = detail, EventId = eventId };
		string uuid = racer.Uuid;
		switch (r.Action)
		{
			case EventRequest.RegLookup:
			{
				var key = EventKeys.Normalise(r.Key);
				if (key == null) return Fail("that is not an event key - it looks like EV-XXXX-XXXX");
				if (DeskEventWithKey(key) is not { } ev) return Fail("no event has that key (race control may have made a new one)");
				var mine = MineIn(ev, uuid);
				var info = new RegistrationInfo
				{
					EventId = ev.Id,
					EventName = ev.Name,
					Kind = ev.Kind,
					Coordinator = _racers.Find(ev.CoordinatorUuid)?.DisplayName ?? "",
					State = RegistrationOf(ev),
					OpensUtc = ev.RegistrationOpensUtc,
					ClosesUtc = ev.RegistrationClosesUtc,
					EntryOpensUtc = ev.EntryOpensUtc,
					TeamRules = ev.TeamRules,
					Classes = ev.Classes,
					MyName = mine?.GivenName,
					MyClass = mine?.Class,
					MyTeamId = mine?.TeamId,
					Registered = ev.Entries.Count(e => !e.Withdrawn),
					MaxEntrants = ev.MaxEntrants
				};
				return new EventReply { Ok = true, EventId = ev.Id, EventName = ev.Name, Rules = ev.TeamRules, Registration = info, Detail = ev.Name };
			}
			case EventRequest.Register:
			{
				var key = EventKeys.Normalise(r.Key);
				if (key == null) return Fail("that is not an event key - it looks like EV-XXXX-XXXX");
				if (DeskEventWithKey(key) is not { } ev) return Fail("no event has that key (race control may have made a new one)");
				if (ev.TeamRules != null) return Fail($"{ev.Name} is a team event - the captain registers the team");
				if (RegistrationShut(ev) is { } shut) return Fail(shut);
				string? cls = null;
				if (ev.Classes.Count > 0)
				{
					cls = ev.Classes.FirstOrDefault(c => string.Equals(c, r.Class?.Trim(), StringComparison.OrdinalIgnoreCase));
					if (cls == null) return Fail("pick a class: " + string.Join(", ", ev.Classes));
				}
				var already = MineIn(ev, uuid);
				if (already != null)
				{
					// Registering again changes the class; the name stays.
					if (already.Class == cls) return Done($"You are already registered for {ev.Name} as {already.GivenName}.", ev.Id);
					already.Class = cls;
					_events.Save();
					LogEvent(ev, "registration", $"{already.GivenName} changed their class to {cls ?? "none"}", already.Uuid.Length > 0 ? already.Uuid : null, by: already.GivenName);
					return Done($"Registration changed: {already.GivenName} · {cls}.", ev.Id);
				}
				var name = EventNames.Clean(r.Name);
				if (name == null) return Fail("your name is 2 to 32 characters - use your RSI handle");
				if (EntryNamed(ev, name) is { } taken)
					return Fail(taken.OwnerUuid == null && taken.Uuid.Length == 0
						? $"\"{name}\" is already on race control's list for {ev.Name} - use Enter Event with the key and that name instead"
						: $"\"{name}\" is already registered for {ev.Name}");
				int count = ev.Entries.Count(e => !e.Withdrawn);
				if (count >= (ev.MaxEntrants ?? MaxDeskEntrants)) return Fail($"{ev.Name} is full ({count} registered)");
				var entry = new EventEntry
				{
					GivenName = name,
					RsiHandle = name,
					DisplayName = name,
					OwnerUuid = uuid,
					SelfRegistered = true,
					RegisteredUtc = Now,
					StartOrder = count + 1,
					Class = cls
				};
				ev.Entries.Add(entry);
				_events.Save();
				LogEvent(ev, "registration", $"{name} registered" + (cls != null ? $" · class {cls}" : ""), by: name);
				_deskSent.Remove(uuid);
				string enter = ev.EntryOpensUtc is { } from && from > Now ? $" Enter the event with the key from {from:yyyy-MM-dd HH:mm} UTC to get ready." : " Enter the event with the key when you're ready to race.";
				return Done($"Registered for {ev.Name} as {name}" + (cls != null ? $" · {cls}" : "") + "." + enter, ev.Id);
			}
			case EventRequest.Unregister:
			{
				var ev = _events.Find(r.EventId);
				if (ev == null || !IsDeskEvent(ev)) return Fail("no such event");
				if (ev.FirstStartUtc != null || ev.Status == EventStatus.Finished) return Fail($"{ev.Name} has started - ask race control");
				if (!string.IsNullOrEmpty(r.TeamId))
				{
					var teamEntry = ev.Entries.FirstOrDefault(e => !e.Withdrawn && e.TeamId == r.TeamId);
					var withdraw = new EventRequest { Action = EventRequest.TeamRegister, Key = ev.EventKey, TeamId = r.TeamId };
					var problem = RegisterTeam(uuid, withdraw, outbound, out var detail);
					if (problem != null) return Fail(problem);
					// A team that registered itself leaves the list too (a team race control listed stays on it).
					if (teamEntry is { SelfRegistered: true }) ev.Entries.Remove(teamEntry);
					_events.Save();
					return Done(detail!, ev.Id);
				}
				var entry = ev.Entries.FirstOrDefault(e => !e.Withdrawn && e.TeamId == null && (e.OwnerUuid == uuid || e.Uuid == uuid));
				if (entry == null) return Fail($"you are not registered for {ev.Name}");
				if (!entry.SelfRegistered) return Fail($"race control listed you for {ev.Name} - ask them to take you off");
				if (entry.Uuid.Length > 0) UnlinkEntry(ev, entry, outbound);
				ev.Entries.Remove(entry);
				_events.Save();
				LogEvent(ev, "registration", $"{entry.GivenName} took back their registration", by: entry.GivenName);
				_deskSent.Remove(uuid);
				return Done($"Your registration for {ev.Name} is deleted.", ev.Id);
			}
			case EventRequest.RegistrationState:
			{
				var ev = _events.Find(r.EventId);
				if (ev == null || !IsDeskEvent(ev)) return Fail("no such event");
				var role = DeskRole(ev, racer);
				if (role is null or DeskRoles.Marshal) return Fail("only the event's coordinator opens or closes registration");
				if (!ev.SelfRegister) return Fail($"{ev.Name} doesn't take registrations - switch it on in the event's settings");
				bool open = r.On == true;
				ev.RegistrationClosed = !open;
				if (open)
				{
					if (ev.RegistrationClosesUtc is { } c && c <= Now) ev.RegistrationClosesUtc = null;
					if (ev.RegistrationOpensUtc is { } o && o > Now) ev.RegistrationOpensUtc = null;
				}
				_events.Save();
				LogEvent(ev, "registration", open ? "registration opened by race control" : "registration closed by race control");
				return Done(open ? $"Registration for {ev.Name} is open." : $"Registration for {ev.Name} is closed - the key now only enters registered racers.", ev.Id);
			}
			default:
				return null;
		}
	}

	/// <summary>This racer's own entry in an event: registered by them, linked to them, or a seat in their team.</summary>
	private static EventEntry? MineIn(RaceEvent ev, string uuid) =>
		ev.Entries.FirstOrDefault(e => !e.Withdrawn && (e.OwnerUuid == uuid || e.Uuid == uuid || e.Seats.Any(s => s.Uuid == uuid)));

	/// <summary>Home ▸ My Events: every event this racer is registered or entered in, newest registration first (finished ones for 90 days).</summary>
	private List<MyEvent> MyEventsOf(string uuid)
	{
		var list = new List<MyEvent>();
		foreach (var ev in _events.List(includeUnpublished: true))
		{
			if (!IsDeskEvent(ev)) continue;
			if (ev.Status == EventStatus.Finished && Now - (ev.FirstStartUtc ?? ev.CreatedUtc) > TimeSpan.FromDays(90)) continue;
			var entry = MineIn(ev, uuid);
			if (entry == null) continue;
			var team = entry.TeamId != null ? _teams.Find(entry.TeamId) : null;
			var stored = ev.ResultRaceId == null ? null : _results.Find(ev.ResultRaceId);
			var result = entry.Uuid.Length > 0 ? stored?.Entries.FirstOrDefault(x => x.Uuid == entry.Uuid) : null;
			list.Add(new MyEvent
			{
				EventId = ev.Id,
				EventName = ev.Name,
				Kind = ev.Kind,
				Key = ev.EventKey == null ? "" : EventKeys.Format(ev.EventKey),
				Coordinator = _racers.Find(ev.CoordinatorUuid)?.DisplayName ?? "",
				Name = entry.GivenName ?? entry.RsiHandle,
				RegisteredUtc = entry.RegisteredUtc,
				Class = entry.Class,
				TeamId = entry.TeamId,
				TeamName = entry.TeamId != null ? entry.GivenName : null,
				Seats = entry.Seats,
				Captain = team?.CaptainUuid == uuid,
				SelfRegistered = entry.SelfRegistered,
				Entered = entry.Uuid == uuid || entry.Seats.Any(s => s.Uuid == uuid),
				Phase = PhaseOf(ev),
				Registration = RegistrationOf(ev),
				ClosesUtc = ev.RegistrationClosesUtc,
				EntryOpensUtc = ev.EntryOpensUtc,
				Position = result?.Position,
				ElapsedMs = result?.ElapsedMs
			});
		}
		return list.OrderByDescending(m => m.RegisteredUtc).ToList();
	}
}
