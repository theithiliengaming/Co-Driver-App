using Uplink.Contracts;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Races;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// The event desk: events made and run from Co-Driver itself.
/// <list type="bullet">
/// <item>A coordinator key (one use) makes someone a coordinator. The server's first one is a lead key, written to
/// first-coordinator-key.txt; lead coordinators make more keys in the app.</item>
/// <item>A coordinator makes an event from one of their routes (a start, locked checkpoints, a finish), writes their drivers'
/// names, and hands out the event key. Each driver links with the key and the name they gave.</item>
/// <item>Request ready links every driver's app to the event (they confirm ready); Start Race starts it - staggered
/// (STANDBY, then each driver's own countdown) or everyone together. Timing, results and the season are the same as
/// for website events.</item>
/// </list>
/// Each person is sent their desk on racer/&lt;uuid&gt;/events, about once a second while one of their events is live.
/// </summary>
public sealed partial class CoreHub
{
	public const int MaxDeskEntrants = 150;
	public const int MaxEventsPerCoordinator = 20;
	private readonly Dictionary<string, string> _deskSent = new(StringComparer.Ordinal);
	private DateTime _lastDesk;

	private bool IsDeskEvent(RaceEvent ev) => ev.EventKey != null;

	/// <summary>What this coordinator may do on the event: owner, lead, marshal, or nothing.</summary>
	private static string? DeskRole(RaceEvent ev, Racers.Racer racer)
	{
		if (!racer.Coordinator) return null;
		if (ev.CoordinatorUuid == racer.Uuid) return DeskRoles.Owner;
		if (racer.LeadCoordinator) return DeskRoles.Lead;
		return ev.Staff.Contains(racer.Uuid) ? DeskRoles.Marshal : null;
	}

	public const int MinPassphrase = 10;
	private readonly Dictionary<string, (int Fails, DateTime Until)> _signInFails = new(StringComparer.Ordinal);

	/// <summary>
	/// Signs a new PC in as a key's holder: their name must match, and moderators and the owner give their passphrase.
	/// Five wrong tries lock the key for 15 minutes. One answer for any wrong part, so it doesn't say which was wrong.
	/// </summary>
	private (string? Pairing, string? Problem) SignInAs(CoordinatorKeyRecord rec, string? name, string? passphrase)
	{
		if (_signInFails.TryGetValue(rec.Id, out var f) && f.Fails >= 5 && f.Until > Now)
			return (null, $"too many wrong tries with this key - wait {Math.Ceiling((f.Until - Now).TotalMinutes):0} minutes");
		var holder = _racers.Find(rec.UsedBy);
		if (holder == null) return (null, "that key's account no longer exists - ask the owner for a new key");
		bool needsPass = holder.LeadCoordinator || holder.Owner;
		bool ok = EventNames.Same(name, holder.DisplayName) && (!needsPass || _racers.CheckPassphrase(holder.Uuid, passphrase));
		if (!ok)
		{
			var fails = _signInFails.TryGetValue(rec.Id, out var g) && g.Until > Now ? g.Fails + 1 : 1;
			_signInFails[rec.Id] = (fails, Now.AddMinutes(15));
			_log.LogWarning("a sign-in with {Holder}'s key failed ({Fails} of 5)", holder.DisplayName, fails);
			return (null, needsPass ? "the name, key or passphrase is wrong" : "the name or key is wrong - use the name you gave the owner");
		}
		_signInFails.Remove(rec.Id);
		if (!holder.Coordinator) GrantFromKey(holder, rec);
		_log.LogInformation("{Racer} signed in on another PC with their coordinator key", holder.DisplayName);
		return (_racers.AddDevice(holder.Uuid, rec.Id), null);
	}

	/// <summary>The owner manages moderators; while a server has no owner, moderators manage each other.</summary>
	private bool MayManageModerators(Racers.Racer racer) => racer.Owner || (racer.LeadCoordinator && !_racers.All.Any(x => x.Owner));

	/// <summary>The server owner's reset (on the droplet): clears the passphrase of the staff with this name; returns who.</summary>
	public List<string> ResetPassphrase(string name)
	{
		lock (_gate)
		{
			var who = _racers.All.Where(x => x.Coordinator && EventNames.Same(x.DisplayName, name)).ToList();
			foreach (var x in who)
			{
				_racers.SetPassphrase(x.Uuid, null);
				_deskSent.Remove(x.Uuid);
			}
			foreach (var k in _signInFails.Keys.ToList()) _signInFails.Remove(k);
			return who.Select(x => $"{x.DisplayName} ({(x.Owner ? "owner" : x.LeadCoordinator ? "moderator" : "staff")})").ToList();
		}
	}

	/// <summary>Gives someone the role their key carries (never lowers it).</summary>
	private void GrantFromKey(Racers.Racer racer, CoordinatorKeyRecord rec)
	{
		if (rec.Owner) _racers.SetOwner(racer.Uuid);
		else if (!racer.Coordinator || (rec.Lead && !racer.LeadCoordinator)) _racers.SetCoordinator(racer.Uuid, true, rec.Lead || racer.LeadCoordinator);
		_log.LogInformation("{Racer} is {Role} (key …{Ends})", racer.DisplayName, rec.Owner ? "the owner" : rec.Lead ? "a moderator" : "staff", rec.Ends);
	}

	private static string RoleText(Racers.Racer racer) => racer.Owner
		? "You are this server's owner: the highest admin of Race Control. Your key signs you in on any PC."
		: racer.LeadCoordinator
			? "You are a moderator: you can make and run events and manage staff. Your key signs you in on any PC."
			: "You are event staff: you can make and run events. Your key signs you in on any PC.";

	private static string Secret(int bytes) => Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(bytes)).ToLowerInvariant();

	/// <summary>The event's stream kit secrets, and each driver's camera id (made on first need).</summary>
	private bool EnsureStreamKit(RaceEvent ev)
	{
		bool changed = false;
		if (ev.StreamKey == null) { ev.StreamKey = Secret(12); changed = true; }
		if (ev.VdoPassword == null) { ev.VdoPassword = Secret(5); changed = true; }
		foreach (var e in ev.Entries.Where(e => e.StreamId == null)) { e.StreamId = "cd" + Secret(6); changed = true; }
		return changed;
	}

	/// <summary>The stream key of a published event, for real-time overlays and the driver cameras.</summary>
	public bool StreamKeyMatches(string? eventId, string? key)
	{
		if (string.IsNullOrEmpty(key) || eventId == null) return false;
		var ev = _events.Find(eventId);
		return ev?.StreamKey is { } k && System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(k), System.Text.Encoding.UTF8.GetBytes(key));
	}

	/// <summary>GET /api/broadcast/{event}/cams: each driver's camera link (needs the event's stream key).</summary>
	public object? Cams(string eventId)
	{
		lock (_gate)
		{
			var ev = _events.Find(eventId);
			if (ev?.VdoPassword == null) return null;
			return new
			{
				ev.Id,
				ev.Name,
				drivers = ev.Entries.Where(e => !e.Withdrawn && e.StreamId != null).Select(e => new
				{
					name = e.GivenName ?? e.RsiHandle,
					rsiHandle = e.RsiHandle,
					view = StreamLinks.View(e.StreamId!, ev.VdoPassword)
				})
			};
		}
	}

	private RaceEvent? DeskEventWithKey(string key) => _events.List(includeUnpublished: true).FirstOrDefault(e => e.EventKey == key && e.Status != EventStatus.Finished);

	private string NewEventKey()
	{
		string key;
		do key = EventKeys.New();
		while (_events.List(includeUnpublished: true).Any(e => e.EventKey == key));
		return key;
	}

	private string PhaseOf(RaceEvent ev) => ev.Status switch
	{
		EventStatus.Finished => EventPhases.Finished,
		EventStatus.Live when ev.FirstStartUtc != null && (ev.Stopped || AllDone(ev)) => EventPhases.Stopped,
		EventStatus.Live when ev.FirstStartUtc != null => EventPhases.Started,
		EventStatus.Live => EventPhases.ReadyCheck,
		_ => EventPhases.Setup
	};

	// ================================================================ requests from the app

	private void EventRequestIn(string uuid, ReadOnlySpan<byte> payload)
	{
		var request = EventRequest.FromBytes(payload);
		if (request == null) return;
		var outbound = new List<Outbound>();
		EventReply reply;
		lock (_gate)
		{
			_deskActor = _racers.Find(uuid)?.DisplayName ?? Name(uuid);
			try { reply = ExecuteDesk(uuid, request, outbound); }
			finally { _deskActor = null; }
			DeskChanged(outbound);
		}
		reply.RequestId = request.RequestId;
		outbound.Insert(0, new Outbound(Topics.EventAck(uuid), reply.ToBytes(), Retain: false, Reliable: true));
		if (!reply.Ok) _log.LogInformation("{Racer}: event {Action} refused - {Error}", Name(uuid), request.Action, reply.Error);
		Send(outbound);
	}

	private EventReply ExecuteDesk(string uuid, EventRequest r, List<Outbound> outbound)
	{
		static EventReply Fail(string error) => new() { Ok = false, Error = error };
		static EventReply Done(string detail, string? eventId = null) => new() { Ok = true, Detail = detail, EventId = eventId };
		var racer = _racers.Find(uuid);
		if (racer == null) return Fail("no account");
		NoteAppVersion(uuid, r.AppVersion);
		if (TeamRequest(uuid, r, outbound) is { } teamReply) return teamReply;
		if (IndustryRequest(racer, r, outbound) is { } industryReply) return industryReply;
		if (RegistrationRequest(racer, r, outbound) is { } registrationReply) return registrationReply;
		if (NewsRequest(racer, r) is { } newsReply) return newsReply;
		if (CommunityRequest(racer, r, outbound) is { } communityReply) return communityReply;

		switch (r.Action)
		{
			case EventRequest.Link:
				return LinkDriver(uuid, r.Key, r.Name, outbound, r.AppVersion) is { } problem ? Fail(problem) : Done(LinkedText(uuid, r.Key));
			case EventRequest.Ping:
				return new EventReply { Ok = true, Detail = "pong", ServerUtc = Now };
			case EventRequest.TracksReload:
			{
				if (!racer.Coordinator) return Fail("only event staff (with a staff key) can refresh Race Control's tracks");
				// ReloadCore tells everyone online (CoreMapsChanged) once it has read the folder; it takes its own lock.
				ThreadPool.QueueUserWorkItem(_ => _maps.ReloadCore());
				return Done($"the server is reading its tracks again ({_maps.CoreMaps.Count} now)");
			}
			case EventRequest.Watch:
			{
				var watchProblem = WatchReport(uuid, r.EventId, r.On == true, r.Watching != false);
				return watchProblem != null ? Fail(watchProblem) : Done("noted");
			}
			case EventRequest.Deck:
			{
				var deckProblem = SetDeck(uuid, r.EventId, r.Name);
				return deckProblem != null ? Fail(deckProblem) : Done(string.IsNullOrWhiteSpace(r.Name) ? "no deck" : "deck noted");
			}
			case EventRequest.Support:
				return SupportIn(racer, r, outbound);
			case EventRequest.VideoLink:
			{
				string url = (r.Note ?? "").Trim();
				if (url.Length > 300 || !Uri.TryCreate(url, UriKind.Absolute, out var link) || link.Scheme != Uri.UriSchemeHttps) return Fail("paste the video's https link (an unlisted YouTube link is fine)");
				var withVideo = _events.List(includeUnpublished: true).Where(e => e.EventKey != null && (r.EventId == null || e.Id == r.EventId) && e.FirstStartUtc != null)
					.FirstOrDefault(e => EntryOf(e, uuid) != null);
				if (withVideo == null) return Fail("you are not in an event that has started");
				var mine = EntryOf(withVideo, uuid)!;
				mine.VideoUrl = link.ToString();
				mine.VideoUtc = Now;
				_events.Save();
				LogEvent(withVideo, "video", $"{mine.GivenName ?? mine.RsiHandle} sent a video of their run: {mine.VideoUrl}", uuid);
				// The event's staff online now are told.
				var staff = withVideo.Staff.Append(withVideo.CoordinatorUuid).Concat(_racers.All.Where(x => x.LeadCoordinator || x.Owner).Select(x => x.Uuid)).Distinct();
				foreach (var who in staff.Where(_online.ContainsKey))
					outbound.AddRange(Notice(who, "video-" + withVideo.Id + "-" + uuid, $"{withVideo.Name}: {mine.GivenName ?? mine.RsiHandle} sent a video of their run (Race Control ▸ the driver's line)", Now));
				DeskChanged(outbound);
				return Done("Video link sent - race control can see it on your line.");
			}
			case EventRequest.FinishMe:
			{
				var mine = _events.List(includeUnpublished: true).Where(e => e.EventKey != null && e.Status == EventStatus.Live && e.FirstStartUtc != null && (r.EventId == null || e.Id == r.EventId))
					.FirstOrDefault(e => EntryOf(e, uuid) != null);
				if (mine == null) return Fail("you are not in a race that has started");
				if (mine.FinishBy != EventClock.EndRacer) return Fail("in this event your run ends at the finish" + (mine.FinishBy == EventClock.EndStaff ? " when race control ends it" : " gate"));
				var finishProblem = FinishRun(mine, EntryOf(mine, uuid)!, "the driver", outbound);
				return finishProblem != null ? Fail(finishProblem) : Done("Finish logged.");
			}
			case EventRequest.Report:
			{
				var (error, logged) = ReportStatus(uuid, r.EventId, r.Status, r.Note);
				return error != null ? Fail(error) : Done(logged ?? "logged");
			}
			case EventRequest.Claim:
			{
				var rec = _coordinatorKeys.Find(r.Key);
				if (rec == null) return Fail("that coordinator key does not work - it may be mistyped or revoked, or (never used) more than 30 days old");
				if (rec.UsedBy != null && rec.UsedBy != uuid)
				{
					// The key is someone's: sign this PC in as them - with their name, and their passphrase if they are a moderator or the owner.
					var (pairing, signInProblem) = SignInAs(rec, r.Name, r.Passphrase);
					if (pairing == null) return Fail(signInProblem!);
					return new EventReply { Ok = true, Pairing = pairing, Detail = $"Signed in as {_racers.Find(rec.UsedBy)!.DisplayName}." };
				}
				if (rec.UsedBy == null) _coordinatorKeys.Bind(rec, uuid);
				bool wasGuest = racer.Guest;
				GrantFromKey(racer, rec);
				if (EventNames.Clean(r.Name) is { } name && wasGuest) _racers.Rename(uuid, name);
				return Done(RoleText(_racers.Find(uuid)!));
			}
		}

		if (!racer.Coordinator) return Fail("that needs an event coordinator - enter a coordinator key first");
		bool lead = racer.LeadCoordinator;

		switch (r.Action)
		{
			case EventRequest.SetPassphrase:
			{
				if (!lead) return Fail("passphrases are for moderators and the owner");
				if (r.Passphrase is not { Length: >= MinPassphrase and <= 200 }) return Fail($"a passphrase is at least {MinPassphrase} characters");
				if (racer.HasPassphrase && !_racers.CheckPassphrase(uuid, r.OldPassphrase)) return Fail("your current passphrase is wrong");
				_racers.SetPassphrase(uuid, r.Passphrase);
				_log.LogInformation("{Racer} set a passphrase", Name(uuid));
				return Done("Passphrase saved. On a new PC you sign in with your name, your key and this passphrase.");
			}
			case EventRequest.SetRole:
			{
				if (!racer.Owner) return Fail("only the owner changes roles");
				if (r.Uuid == null || _racers.Find(r.Uuid) is not { Coordinator: true } who) return Fail("they are not staff");
				if (who.Owner) return Fail("the owner's role doesn't change");
				_racers.SetCoordinator(who.Uuid, true, r.Lead);
				_deskSent.Remove(who.Uuid);
				return Done(r.Lead ? $"{who.DisplayName} is now a moderator" + (who.HasPassphrase ? "." : " - they will be asked to set a passphrase.") : $"{who.DisplayName} is now staff.");
			}
			case EventRequest.Promote:
			{
				if (!racer.Owner) return Fail("only the owner upgrades accounts to staff");
				string? wanted = r.Uuid?.Trim() is { Length: > 0 } id ? id : r.Name?.Trim();
				if (string.IsNullOrEmpty(wanted)) return Fail("give their RSI handle, name or account ID");
				var matches = _racers.Find(wanted) is { } byId ? new List<Racers.Racer> { byId }
					: _racers.FindByHandle(wanted) is { } byHandle ? new List<Racers.Racer> { byHandle }
					: _racers.All.Where(x => string.Equals(x.DisplayName, wanted, StringComparison.OrdinalIgnoreCase)).ToList();
				if (matches.Count == 0) return Fail($"no account called \"{wanted}\" - they need to sign in to the app once first (or give their account ID)");
				if (matches.Count > 1) return Fail($"{matches.Count} accounts are called \"{wanted}\" - give their RSI handle or account ID instead");
				var who = matches[0];
				if (who.Owner) return Fail("that's the owner");
				if (who.Coordinator && who.LeadCoordinator == r.Lead) return Done($"{who.DisplayName} is already {(r.Lead ? "a moderator" : "staff")}.");
				_racers.SetCoordinator(who.Uuid, true, r.Lead);
				// A key of their own (it counts as theirs at once), so revoking keys later takes the role away as usual.
				if (_coordinatorKeys.Of(who.Uuid).Count == 0) _coordinatorKeys.Make(r.Lead, uuid, false, who.DisplayName, who.Uuid);
				_deskSent.Remove(who.Uuid);
				_log.LogInformation("{Owner} upgraded {Racer} to {Role}", Name(uuid), who.DisplayName, r.Lead ? "moderator" : "staff");
				return Done($"{who.DisplayName} is now {(r.Lead ? "a moderator" : "staff")}. Race Control opens for them now if they're online, otherwise on their next launch." + (r.Lead && !who.HasPassphrase ? " They'll be asked to set a passphrase." : ""));
			}
			case EventRequest.MakeCoordinatorKey:
			{
				if (!lead) return Fail("only moderators and the owner hand out coordinator keys");
				if (r.Lead && !MayManageModerators(racer)) return Fail("only the owner hands out moderator keys");
				if (r.Uuid != null)
				{
					// A new key for someone who already has an account (theirs from the start; their old keys keep working until revoked).
					if (_racers.Find(r.Uuid) is not { Coordinator: true } holder) return Fail("they are not staff");
					if (holder.Owner && holder.Uuid != uuid) return Fail("only the owner makes the owner's keys");
					if (holder.LeadCoordinator && !MayManageModerators(racer) && holder.Uuid != uuid) return Fail("only the owner makes moderators' keys");
					return new EventReply { Ok = true, Key = _coordinatorKeys.Make(holder.LeadCoordinator, uuid, holder.Owner, holder.DisplayName, holder.Uuid), Detail = $"A new key for {holder.DisplayName}. It is theirs already: they sign in with it and their name." };
				}
				return new EventReply { Ok = true, Key = _coordinatorKeys.Make(r.Lead, uuid, label: EventNames.Clean(r.Name)), Detail = "Give this key to the person. It becomes theirs the first time they use it (within 30 days), and signs them in on any PC, with their name, until you revoke it." };
			}
			case EventRequest.RevokeKey:
			{
				if (!lead) return Fail("only moderators and the owner revoke keys");
				var key = _coordinatorKeys.List(int.MaxValue).FirstOrDefault(k => k.Id == r.Key && k.RevokedUtc == null);
				if (key == null) return Fail("no such active key");
				var holder = key.UsedBy == null ? null : _racers.Find(key.UsedBy);
				if (key.Owner || holder?.Owner == true) return Fail("the owner's key can't be revoked");
				if (holder?.Uuid == uuid) return Fail("you can't revoke your own key");
				if ((key.Lead || holder?.LeadCoordinator == true) && !MayManageModerators(racer)) return Fail("only the owner revokes moderators' keys");
				_coordinatorKeys.Revoke(key.Id);
				if (holder != null && _coordinatorKeys.Of(holder.Uuid).Count == 0)
				{
					_racers.SetCoordinator(holder.Uuid, false, false);
					foreach (var staffed in _events.List(includeUnpublished: true).Where(e => e.Staff.Remove(holder.Uuid))) LogEvent(staffed, "staff", $"{holder.DisplayName} removed as a marshal (key revoked)");
					_events.Save();
					_deskSent.Remove(holder.Uuid);
				}
				return Done(holder == null ? $"The key ending {key.Ends} no longer works." : $"{holder.DisplayName}'s key (…{key.Ends}) is revoked - they are no longer staff.");
			}
			case EventRequest.SupportClose:
			{
				if (!lead) return Fail("only moderators and the owner handle support requests");
				var ticket = _support.Find(r.TicketId);
				if (ticket == null) return Fail("no such support request");
				if (!ticket.Open) return Done("Already handled.");
				ticket.Open = false;
				ticket.ClosedBy = racer.DisplayName;
				ticket.ClosedUtc = Now;
				_support.Save();
				_log.LogInformation("{Racer} handled support request {Id} from {From}", Name(uuid), ticket.Id, ticket.RsiHandle);
				SupportChanged(ticket.Uuid);
				return Done($"Marked handled - {ticket.Name} sees it as handled by you.");
			}
			case EventRequest.TakeOwnership:
			{
				if (_racers.All.Any(x => x.Owner)) return Fail("this server already has an owner");
				if (!lead) return Fail("only a moderator can take ownership");
				_racers.SetOwner(uuid);
				_log.LogInformation("{Racer} took ownership of Race Control", Name(uuid));
				return Done("You are this server's owner: the highest admin. No one else can remove you or revoke your key; only you can remove moderators or hand out moderator keys.");
			}
			case EventRequest.RemoveCoordinator:
			{
				if (!lead) return Fail("only moderators and the owner remove staff");
				if (r.Uuid == null || _racers.Find(r.Uuid) is not { Coordinator: true } who) return Fail("they are not staff");
				if (r.Uuid == uuid) return Fail("you can't remove yourself");
				if (who.Owner) return Fail("the owner can't be removed");
				if (who.LeadCoordinator && !MayManageModerators(racer)) return Fail("only the owner removes moderators");
				foreach (var k in _coordinatorKeys.Of(who.Uuid)) _coordinatorKeys.Revoke(k.Id);
				_racers.SetCoordinator(who.Uuid, false, false);
				foreach (var staffed in _events.List(includeUnpublished: true).Where(e => e.Staff.Remove(who.Uuid))) LogEvent(staffed, "staff", $"{who.DisplayName} removed as a marshal (no longer staff)");
				_events.Save();
				_deskSent.Remove(who.Uuid);
				return Done($"{who.DisplayName} is no longer staff, and their key is revoked. Their events stay; you can still run them.");
			}
			case EventRequest.Save:
				return SaveDeskEvent(uuid, r, outbound, out var savedId) is { } saveProblem ? Fail(saveProblem) : Done("Event saved.", savedId);
			case EventRequest.PruneAll:
			{
				if (!lead) return Fail("only a lead coordinator cleans up every event");
				long freed = 0;
				int count = 0;
				foreach (var done in _events.List(includeUnpublished: true).Where(e => e.Status == EventStatus.Finished))
				{
					var n = _files.Remove(done.Id);
					if (n > 0) { freed += n; count++; }
				}
				return Done($"Removed the logs and trails of {count} finished event(s) from the server ({freed / 1024.0 / 1024.0:0.0} MB). Results stay.");
			}
		}

		var ev = _events.Find(r.EventId);
		if (ev == null || !IsDeskEvent(ev)) return Fail("no such event");
		var role = DeskRole(ev, racer);
		if (role == null) return Fail("that event is run by another coordinator - ask them to add you as a marshal");
		bool started = ev.FirstStartUtc != null || ev.Status == EventStatus.Finished;
		if (role == DeskRoles.Marshal && r.Action is not (EventRequest.Unlink or EventRequest.Dnf or EventRequest.Penalty or EventRequest.Verify or EventRequest.Download
			or EventRequest.PenaltyCount or EventRequest.VerifyDriver or EventRequest.Confirm or EventRequest.Mark or EventRequest.FeedLight or EventRequest.Connection or EventRequest.Adjust or EventRequest.SetReady or EventRequest.TeamSetDriver or EventRequest.TeamStaffSeat))
			return Fail("marshals can mark stations, adjust times, set who races disconnected, set penalties and DNFs, unlink, check courses and download files - the coordinator runs the rest");

		switch (r.Action)
		{
			case EventRequest.Staff:
			{
				if (r.Uuid == null || _racers.Find(r.Uuid) is not { Coordinator: true } who) return Fail("pick a coordinator - staff need a coordinator key first");
				if (r.On != false)
				{
					if (who.Uuid == ev.CoordinatorUuid) return Fail($"{who.DisplayName} runs this event already");
					if (!ev.Staff.Contains(who.Uuid)) ev.Staff.Add(who.Uuid);
					LogEvent(ev, "staff", $"{who.DisplayName} added as a marshal");
				}
				else
				{
					ev.Staff.Remove(who.Uuid);
					LogEvent(ev, "staff", $"{who.DisplayName} removed as a marshal");
				}
				_events.Save();
				return Done(r.On != false ? $"{who.DisplayName} is a marshal on {ev.Name}." : $"{who.DisplayName} is no longer a marshal on {ev.Name}.", ev.Id);
			}
			case EventRequest.Verify:
				return new EventReply { Ok = true, EventId = ev.Id, Checks = VerifyEvent(ev), Detail = "Checked against the course." };
			case EventRequest.VerifyDriver:
			{
				var one = EntryNamed(ev, r.Name);
				if (one == null || one.Uuid.Length == 0) return Fail("no such linked driver");
				var checks = VerifyEvent(ev).Where(c => EventNames.Same(c.Name, one.GivenName ?? one.RsiHandle)).ToList();
				return new EventReply { Ok = true, EventId = ev.Id, Checks = checks, Detail = checks.Count == 0 ? "No run to check yet." : $"{one.GivenName}: {checks[0].Verdict}." };
			}
			case EventRequest.Confirm:
			{
				var one = EntryNamed(ev, r.Name);
				if (one == null || one.Uuid.Length == 0) return Fail("no such linked driver");
				var problem = ConfirmDriver(ev, one, r.On != false, racer?.DisplayName ?? "?");
				return problem == null ? Done(r.On != false ? $"{one.GivenName}'s result is verified." : $"{one.GivenName}: verification taken back.", ev.Id) : Fail(problem);
			}
			case EventRequest.TeamStaffSeat:
			{
				var teamEntry = EntryNamed(ev, r.Name);
				if (teamEntry?.TeamId == null || _teams.Find(teamEntry.TeamId) is not { } staffTeam) return Fail("no such team");
				if (r.Seats is not { Count: > 0 }) return Fail("seat at least one member (to take a team out, use the list)");
				var seatProblem = SeatTeam(ev, staffTeam, teamEntry, r.Seats, r.Class, racer.DisplayName + " (race control)", outbound, out var seatDetail);
				return seatProblem != null ? Fail(seatProblem) : Done(seatDetail!, ev.Id);
			}
			case EventRequest.TeamSetDriver:
			{
				var team = EntryNamed(ev, r.Name);
				if (team?.TeamId == null) return Fail("no such team");
				var problem = SetTeamDriver(ev, team, r.Uuid, racer.DisplayName + " (race control)", outbound, out var detail);
				return problem != null ? Fail(problem) : Done(detail!, ev.Id);
			}
			case EventRequest.FeedLight:
			{
				var one = EntryNamed(ev, r.Name);
				if (one == null) return Fail("no such driver");
				if (ev.Status != EventStatus.Live || ev.Stopped) return Fail("the feed check runs from the ready check until the event stops");
				one.DisplayInfo = r.On == true;
				one.Watching = r.Watching != false;
				one.WatchUtc = Now;
				one.LightSource = "feed";
				if (SetLight(ev, one, WatchLights.Of(one.DisplayInfo, one.Watching, Now, Now))) _events.Save();
				return Done("noted", ev.Id);
			}
			case EventRequest.Mark:
			{
				var one = EntryNamed(ev, r.Name);
				if (one == null || one.Uuid.Length == 0) return Fail("no such linked driver");
				var problem = MarkStation(ev, one, r.Index ?? -1, r.On != false, racer?.DisplayName ?? "?", outbound);
				return problem == null ? Done(r.On != false ? $"{one.GivenName} marked." : $"{one.GivenName}: mark taken back.", ev.Id) : Fail(problem);
			}
			case EventRequest.SetReady:
			{
				var one = EntryNamed(ev, r.Name);
				if (one == null) return Fail("no such driver in the event");
				if (!one.Disconnected) return Fail($"{one.GivenName} confirms ready in their own Co-Driver");
				var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
				if (ev.Status != EventStatus.Live || lobby == null || !lobby.Has(one.Uuid) || !_races.TryGetValue(lobby.GroupFor(one.Uuid), out var readyRace))
					return Fail("send the ready check first (Ping Racers)");
				bool on = r.On != false;
				var problem = readyRace.Ready(one.Uuid, readyRace.Generation, on);
				if (problem != null) return Fail(problem == "this race is not taking confirmations now" ? $"{one.GivenName}'s start has already gone" : problem);
				LogEvent(ev, "ready", on ? $"{one.GivenName} confirmed ready in voice (marked by {racer?.DisplayName})" : $"{one.GivenName}: ready taken back by {racer?.DisplayName}", one.Uuid, by: racer?.DisplayName);
				outbound.Add(RaceStateMessage(lobby, readyRace));
				return Done(on ? $"{one.GivenName} is ready." : $"{one.GivenName} is not ready.", ev.Id);
			}
			case EventRequest.Adjust:
			{
				var one = EntryNamed(ev, r.Name);
				if (one == null || one.Uuid.Length == 0) return Fail("no such driver in the race");
				var problem = AdjustTime(ev, one, r.Index ?? -1, r.Seconds ?? 0, r.Note, racer?.DisplayName ?? "?", outbound);
				return problem == null ? Done($"{one.GivenName}: time set to {Elapsed((long)Math.Round((r.Seconds ?? 0) * 1000))}.", ev.Id) : Fail(problem);
			}
			case EventRequest.Connection:
			{
				if (started) return Fail("the race has started - who races disconnected is fixed");
				var one = EntryNamed(ev, r.Name);
				if (one == null) return Fail("no such driver in the event");
				bool off = r.On != false;
				string who = one.GivenName ?? one.RsiHandle;
				if (one.Disconnected == off) return Done(off ? $"{who} already races disconnected." : $"{who} already races connected.", ev.Id);
				SetDisconnected(ev, one, off, outbound);
				_events.Save();
				LogEvent(ev, "connection", off ? $"{who} races disconnected: no Co-Driver, marked from voice calls" : $"{who} races connected: links with the event key");
				if (ev.Status == EventStatus.Live) PrepareEvent(ev.Id);
				return Done(off ? $"{who} races disconnected: they need no app. Set them ready when they confirm in voice, and click their checkpoint boxes as they call them." : $"{who} races connected: they link in Co-Driver with the event key and their name.", ev.Id);
			}
			case EventRequest.PenaltyCount:
			{
				var one = EntryNamed(ev, r.Name);
				if (one == null) return Fail("no such driver");
				var problem = SetPenaltyCount(ev, one, r.Index ?? -1, r.Count ?? 0, racer?.DisplayName ?? "?");
				return problem == null ? Done($"{one.GivenName}: penalties updated.", ev.Id) : Fail(problem);
			}
			case EventRequest.Download:
				LogEvent(ev, "download", "event files downloaded");
				return new EventReply { Ok = true, EventId = ev.Id, Key = NewDownload(ev), Detail = "Download ready." };
			case EventRequest.Prune:
			{
				if (ev.Status != EventStatus.Finished) return Fail("remove files once the event is finished (download them first)");
				var freed = _files.Remove(ev.Id);
				return Done($"Removed {freed / 1024.0:0} KB of log and trails from the server. The results stay.", ev.Id);
			}
		}

		switch (r.Action)
		{
			case EventRequest.NewEventKey:
				if (ev.Status == EventStatus.Finished) return Fail("the event is over");
				ev.EventKey = NewEventKey();
				_events.Save();
				return Done($"New key {EventKeys.Format(ev.EventKey)} - the old one no longer works. Drivers already linked stay linked.", ev.Id);
			case EventRequest.Unlink:
			{
				if (started) return Fail("the race has started - mark them DNF instead");
				var entry = EntryNamed(ev, r.Name);
				if (entry == null) return Fail("no such driver in the event");
				if (entry.Disconnected) return Fail($"{entry.GivenName} races disconnected - switch them to connected instead");
				if (entry.Uuid.Length == 0) return Fail($"{entry.GivenName} is not linked");
				LogEvent(ev, "unlinked", "unlinked", entry.Uuid);
				UnlinkEntry(ev, entry, outbound);
				return Done($"{entry.GivenName} unlinked - they can link again with the key.", ev.Id);
			}
			case EventRequest.RequestReady:
			{
				if (started) return Fail("the race has already started");
				if (ev.Track == null) return Fail("give the event a course first");
				if (!ev.Field.Any()) return Fail("no driver has linked yet");
				var outcome = PrepareEvent(ev.Id);
				if (!outcome.Ok) return Fail(outcome.Message);
				int waiting = ev.Entries.Count(e => !e.Withdrawn && e.Uuid.Length == 0);
				return Done($"Ready check sent to {ev.Field.Count()} driver(s). They mark themselves ready in Co-Driver (Ctrl+F6 or the Ready button)."
					+ (waiting > 0 ? $" {waiting} not linked yet - they join the ready check when they link." : ""), ev.Id);
			}
			case EventRequest.BackToSetup:
			{
				if (ev.Status != EventStatus.Live || ev.FirstStartUtc != null) return Fail("only a ready check can go back to setup");
				EndReadyCheck(ev, outbound);
				return Done("Back to setup: drivers' apps are no longer in the ready check.", ev.Id);
			}
			case EventRequest.Start:
			{
				if (ev.Status != EventStatus.Live) return Fail("send the ready check first");
				var outcome = StartEvent(ev.Id, null);
				return outcome.Ok ? Done(outcome.Message, ev.Id) : Fail(outcome.Message);
			}
			case EventRequest.Pause:
			{
				var problem = PauseEvent(ev, r.Mode ?? PauseModes.Hold, racer?.DisplayName ?? "?", outbound);
				return problem == null ? Done(ev.Paused == PauseModes.Freeze ? "RED FLAG: every clock is frozen and the starts are held. Drivers must stop where they are." : "On hold: no more starts until you Continue. Drivers racing carry on.", ev.Id) : Fail(problem);
			}
			case EventRequest.Resume:
			{
				var problem = ResumeEvent(ev, racer?.DisplayName ?? "?", outbound);
				return problem == null ? Done("Continuing: 10 s countdown, then clocks run and the starts carry on.", ev.Id) : Fail(problem);
			}
			case EventRequest.Stop:
			{
				var problem = StopEvent(ev, racer?.DisplayName ?? "?", outbound);
				return problem == null ? Done("Event stopped: nothing more is timed. Check the results, then End Event saves them.", ev.Id) : Fail(problem);
			}
			case EventRequest.Finish:
			{
				if (ev.Status == EventStatus.Live && ev.FirstStartUtc != null && !ev.Stopped && !AllDone(ev)) return Fail("Stop the event first (or wait for the last driver) - End Event saves the results");
				var outcome = FinishEvent(ev.Id);
				return outcome.Ok ? Done(outcome.Message, ev.Id) : Fail(outcome.Message);
			}
			case EventRequest.Dnf:
			case EventRequest.Penalty:
			{
				var entry = EntryNamed(ev, r.Name);
				if (entry == null || entry.Uuid.Length == 0) return Fail("no such linked driver");
				var outcome = r.Action == EventRequest.Dnf
					? RuleOnDriver(ev.Id, entry.Uuid, RacerRaceState.Withdrawn, null, null)
					: RuleOnDriver(ev.Id, entry.Uuid, null, Math.Clamp(r.Seconds ?? 0, 0, 36000), "coordinator");
				return outcome.Ok ? Done(outcome.Message, ev.Id) : Fail(outcome.Message);
			}
			case EventRequest.Delete:
			{
				if (ev.Status == EventStatus.Live && ev.FirstStartUtc != null) return Fail("the race is running - Finish it first");
				if (ev.Status == EventStatus.Live) EndReadyCheck(ev, outbound);
				var drivers = ev.Field.Select(e => e.Uuid).ToList();
				if (ev.LobbyId != null)
				{
					foreach (var group in _lobbies.Find(ev.LobbyId)?.Groups() ?? []) _races.Remove(group);
					_lobbies.Remove(ev.LobbyId);
					_latest.Remove(ev.LobbyId);
				}
				if (!_events.Delete(ev.Id)) return Fail("could not delete it");
				// The track goes with the event, unless a stored result still names it.
				if (ev.TrackId is { } track && ev.ResultRaceId == null && MapPackage.TryRemove(track, _maps.CoreRoot, out _)) _maps.ReloadCore();
				outbound.AddRange(RefreshMembership(drivers));
				return Done($"{ev.Name} deleted.");
			}
		}
		return Fail("Co-Driver sent an event request this server does not know: " + r.Action);
	}

	private string LinkedText(string uuid, string? key)
	{
		var ev = EventKeys.Normalise(key) is { } k ? _events.List(includeUnpublished: true).FirstOrDefault(e => e.EventKey == k) : null;
		var entry = ev?.Entries.FirstOrDefault(e => e.Uuid == uuid);
		return ev == null || entry == null ? "Linked." : $"You are linked to {ev.Name} as {entry.GivenName}.";
	}

	private static EventEntry? EntryNamed(RaceEvent ev, string? name) =>
		ev.Entries.FirstOrDefault(e => !e.Withdrawn && EventNames.Same(e.GivenName ?? e.RsiHandle, name));

	/// <summary>Makes or changes a coordinator's event: settings, course (made into its track) and drivers' names.</summary>
	private string? SaveDeskEvent(string uuid, EventRequest r, List<Outbound> outbound, out string? id)
	{
		id = r.EventId;
		var name = EventNames.Clean(r.Name, 2, 60);
		if (name == null) return "an event's name is 2 to 60 characters";
		var names = (r.Names ?? []).Select(n => EventNames.Clean(n)).ToList();
		if (names.Any(n => n == null)) return "each driver's name is 2 to 32 characters";
		var clean = names.Cast<string>().ToList();
		if (clean.Count > MaxDeskEntrants) return $"an event has at most {MaxDeskEntrants} drivers";
		var twice = clean.GroupBy(n => n.TrimStart('@').Replace(" ", "").ToUpperInvariant()).FirstOrDefault(g => g.Count() > 1);
		if (twice != null) return $"\"{twice.First()}\" is on the list twice - each driver links with their own name";
		var racer = _racers.Find(uuid)!;

		RaceEvent ev;
		if (string.IsNullOrEmpty(r.EventId))
		{
			if (r.Course == null) return "a new event needs its course - pick a route";
			if (_events.List(includeUnpublished: true).Count(e => e.CoordinatorUuid == uuid && e.Status != EventStatus.Finished) >= MaxEventsPerCoordinator)
				return $"you have {MaxEventsPerCoordinator} events that are not finished - delete some first";
			ev = _events.Upsert(new RaceEvent
			{
				Name = name,
				// v2.0: new events need Uplink v2.0 by default (event plugin rules need it); staff can change it.
				MinUplink = Uplink.Protocol.UplinkVersions.Recommended,
				Status = EventStatus.Draft, // not on the website until its ready check
				StartsUtc = Now,
				CoordinatorUuid = uuid,
				EventKey = NewEventKey(),
				Description = "Made in Co-Driver by " + racer.DisplayName
			});
		}
		else
		{
			var found = _events.Find(r.EventId);
			if (found == null || !IsDeskEvent(found)) return "no such event";
			if (found.CoordinatorUuid != uuid && !racer.LeadCoordinator) return "that event is run by another coordinator";
			if (found.FirstStartUtc != null || found.Status == EventStatus.Finished) return "the race has started - its settings are fixed";
			ev = found;
		}
		id = ev.Id;
		bool readyCheck = ev.Status == EventStatus.Live;
		ev.Name = name;
		if (r.Format != null)
		{
			string format = EventFormats.Normalise(r.Format);
			ev.Type = format == EventFormats.Together ? EventType.PointToPoint : EventType.Staggered;
			ev.HeatStart = format == EventFormats.Heats;
		}
		if (r.ClockStartGate is int csg) ev.ClockStartGate = csg < 0 ? null : Math.Min(csg, EventCourse.MaxPoints);
		if (r.FinishBy != null) ev.FinishBy = EventClock.Normalise(r.FinishBy);
		if (r.RegistrationClosesUtc is { } closes) ev.RegistrationClosesUtc = closes == DateTime.MinValue ? null : DateTime.SpecifyKind(closes, DateTimeKind.Utc);
		// Registration (v1.5).
		if (r.Kind != null) ev.Kind = Uplink.Protocol.EventKinds.Normalise(r.Kind) is var kind && kind == Uplink.Protocol.EventKinds.Industry ? Uplink.Protocol.EventKinds.Rally : kind;
		if (r.SelfRegister is { } self) ev.SelfRegister = self;
		if (r.RegistrationOpensUtc is { } opens) ev.RegistrationOpensUtc = opens == DateTime.MinValue ? null : DateTime.SpecifyKind(opens, DateTimeKind.Utc);
		if (r.EntryOpensUtc is { } entryFrom) ev.EntryOpensUtc = entryFrom == DateTime.MinValue ? null : DateTime.SpecifyKind(entryFrom, DateTimeKind.Utc);
		if (r.Classes is { } classes) ev.Classes = CleanClasses(classes);
		if (r.AnnounceNews is { } announce) ev.AnnounceNews = announce;
		if (ev.RegistrationOpensUtc is { } o2 && ev.RegistrationClosesUtc is { } c2 && c2 <= o2) return "registration must close after it opens";
		if (r.GapSeconds is { } gap) ev.StartGapSeconds = Math.Clamp(gap, 5, 3600);
		if (r.CountdownSeconds is { } countdown) ev.CountdownSeconds = Math.Clamp(countdown, 5, 600);
		if (r.SeeEachOther is { } see) ev.RacersSeeEachOther = see;
		if (r.PartyMarkers is { } party) ev.PartyMarkers = party;
		if (r.BroadcastDelaySeconds is { } delay) ev.BroadcastDelaySeconds = Math.Clamp(delay, 0, 600);
		if (r.EventMode is { } mode) ev.Mode = mode == EventModes.Transponder ? EventModes.Transponder : EventModes.Full;
		if (r.RallyCards is { } cards) ev.RallyCards = cards;
		if (r.HiddenPanels is { } hidden) ev.HiddenPanels = Uplink.Protocol.EventPanels.Clean(hidden);
		if (r.PanelRules is { } panelRules) ev.PanelRules = Uplink.Protocol.EventPanels.CleanRules(panelRules) is { Count: > 0 } cleanRules ? cleanRules : null;
		if (r.MinUplink is { } minUplink)
		{
			if (Uplink.Protocol.UplinkVersions.Clean(minUplink) is not { } cleanMin) return $"\"{minUplink}\" isn't a version - write it like 2.0.0, or leave it empty for any Uplink";
			ev.MinUplink = cleanMin.Length == 0 ? null : cleanMin;
		}
		if (r.TeamEvent == false) ev.TeamRules = null;
		else if (r.Rules != null)
		{
			var (rules, rulesProblem) = TeamRules.Clean(r.Rules);
			if (rules == null) return "team rules: " + rulesProblem;
			ev.TeamRules = rules;
		}
		if (r.PenaltyTypes is { } types)
		{
			var cleanTypes = types.Where(t => t != null && t.Seconds > 0).Take(6)
				.Select((t, i) => new PenaltyType { Name = EventNames.Clean(t.Name, 1, 16) ?? $"Pen.{i + 1}", Seconds = Math.Clamp(t.Seconds, 1, 3600) }).ToList();
			ev.PenaltyTypes = cleanTypes.Count > 0 ? cleanTypes : PenaltyType.Defaults();
		}
		else if (ev.PenaltyTypes.Count == 0) ev.PenaltyTypes = PenaltyType.Defaults();

		if (r.Course != null)
		{
			var trackId = ev.TrackId ?? Guid.NewGuid();
			var (json, problem) = EventCourseMap.Build(r.Course, trackId, name);
			if (json == null) return problem;
			if (ev.TrackId == null && _maps.Find(trackId) != null) return "that track already exists";
			if (!MapPackage.TryUnpack(MapPackage.Pack(json, new Dictionary<string, byte[]>()), out var content, out problem) || content == null) return problem ?? "the course could not be packed";
			if (!MapPackage.TryInstall(content, _maps.CoreRoot, out _, out problem)) return problem ?? "the course could not be stored";
			ev.TrackId = trackId;
			ev.Course = r.Course;
			ev.System ??= r.Course.Location;
			_maps.ReloadCore();
		}
		else if (ev.Name != name && ev.Course != null && ev.TrackId is { } renamedTrack)
		{
			// Keep the track's name in step with the event's.
			var (json, _) = EventCourseMap.Build(ev.Course, renamedTrack, name);
			if (json != null && MapPackage.TryUnpack(MapPackage.Pack(json, new Dictionary<string, byte[]>()), out var content, out _) && content != null
				&& MapPackage.TryInstall(content, _maps.CoreRoot, out _, out _)) _maps.ReloadCore();
		}

		if (r.Names != null)
		{
			var keep = new List<EventEntry>();
			var t0 = ev.CreatedUtc == default ? Now : ev.CreatedUtc;
			for (int i = 0; i < clean.Count; i++)
			{
				var entry = ev.Entries.FirstOrDefault(e => !e.Withdrawn && EventNames.Same(e.GivenName ?? e.RsiHandle, clean[i]))
					?? new EventEntry { RegisteredUtc = t0.AddMilliseconds(i) };
				entry.GivenName = clean[i];
				entry.RsiHandle = clean[i];
				entry.DisplayName = clean[i];
				entry.StartOrder = i + 1;
				if (r.HeatOf is { } heats && i < heats.Count) entry.Heat = Math.Clamp(heats[i], 1, 50);
				if (r.StreamIds is { } ids && i < ids.Count && ids[i] is { } sid && !string.IsNullOrWhiteSpace(sid))
				{
					var streamId = sid.Trim();
					if (streamId.Length is < 3 or > 48 || !streamId.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-')) return $"{clean[i]}'s VDO.Ninja id: 3 to 48 letters, digits, _ or -";
					entry.StreamId = streamId;
				}
				keep.Add(entry);
			}
			foreach (var gone in ev.Entries.Where(e => !keep.Contains(e) && e.Uuid.Length > 0).ToList()) UnlinkEntry(ev, gone, outbound);
			ev.Entries.Clear();
			ev.Entries.AddRange(keep);
			if (r.Disconnected is { } flags)
				for (int i = 0; i < keep.Count && i < flags.Count; i++)
					if (keep[i].Disconnected != flags[i])
					{
						SetDisconnected(ev, keep[i], flags[i], outbound);
						LogEvent(ev, "connection", flags[i] ? $"{keep[i].GivenName} races disconnected: no Co-Driver, marked from voice calls" : $"{keep[i].GivenName} races connected: links with the event key");
					}
		}
		EnsureStreamKit(ev);
		_events.Save();
		LogEvent(ev, "saved", string.IsNullOrEmpty(r.EventId) ? $"event made with {ev.Entries.Count} driver(s)" : $"event saved: {ev.Entries.Count} driver(s)" + (r.Course != null ? ", course updated" : ""));
		// In a ready check, the start list follows the change (ready drivers stay ready).
		if (readyCheck) PrepareEvent(ev.Id);
		return null;
	}

	/// <summary>A driver links to an event with its key and the name they gave the coordinator.</summary>
	/// <summary>
	/// Transponder events: a marshal marks a driver through a station (or takes the mark back). The time is the server's
	/// clock when the mark arrives. Marking the finish finishes the driver; the event stops by itself after the last one.
	/// </summary>
	/// <summary>Ends a driver's run now (race control's Finish button, or the driver's own): logged with who ended it.</summary>
	private string? FinishRun(RaceEvent ev, EventEntry entry, string by, List<Outbound> outbound)
	{
		var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
		if (lobby == null || !lobby.Has(entry.Uuid) || !_races.TryGetValue(lobby.GroupFor(entry.Uuid), out var race)) return "the race has not started";
		var problem = race.FinishNow(entry.Uuid, Now);
		if (problem != null) return problem;
		var clock = race.ClockStartOf(entry.Uuid) ?? race.StartsUtc;
		long ms = clock is { } c ? (long)(Now - c).TotalMilliseconds : 0;
		LogEvent(ev, "finish", $"FINISH at {Elapsed(ms)} (ended by {by})", entry.Uuid, by: by, data: new { finishMs = ms, by });
		if (RunMessage(lobby, race, entry.Uuid) is { } run) outbound.Add(run);
		outbound.AddRange(race.EveryoneDone ? EndRace(lobby, race) : [RaceStateMessage(lobby, race)]);
		DeskChanged(outbound);
		return null;
	}

	private string? MarkStation(RaceEvent ev, EventEntry entry, int index, bool on, string by, List<Outbound> outbound)
	{
		if (!ev.Transponder && !entry.Disconnected)
		{
			// Runs ended by race control: the Finish button on a Co-Driver-timed driver's line.
			if (ev.FinishBy == EventClock.EndStaff && on) return FinishRun(ev, entry, "race control (" + by + ")", outbound);
			return "this driver is timed by their Co-Driver - only transponder events and disconnected drivers are marked by hand";
		}
		var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
		if (lobby == null || !lobby.Has(entry.Uuid) || !_races.TryGetValue(lobby.GroupFor(entry.Uuid), out var race)) return "the race has not started";
		var problem = race.Mark(entry.Uuid, index, on, Now);
		if (problem != null) return problem;
		bool finish = index == race.Gates.Count - 1;
		string label = finish ? "FINISH" : $"CP{index + 1}/{race.Gates.Count - 1}";
		if (on) entry.MarkedBy[index] = by;
		else entry.MarkedBy.Remove(index);
		_events.Save();
		var at = race.MarksOf(entry.Uuid).TryGetValue(index, out var t) ? t : Now;
		long splitMs = race.StartsUtc is { } s ? (long)(at - s).TotalMilliseconds : 0;
		LogEvent(ev, on ? (finish ? "finish" : "checkpoint") : "unmark", on ? $"{label} {race.Gates[index].Name} at {Elapsed(splitMs)} (marked by {by})" : $"{label} mark taken back by {by}",
			entry.Uuid, by: by, data: new { gate = index + 1, of = race.Gates.Count, marked = on, splitMs, atUtc = at });
		if (RunMessage(lobby, race, entry.Uuid) is { } run) outbound.Add(run);
		outbound.AddRange(race.EveryoneDone ? EndRace(lobby, race) : [RaceStateMessage(lobby, race)]);
		return null;
	}

	/// <summary>
	/// Video review: race control sets when a driver passed a station (race clock from their start). Works during the race and after
	/// it (a finished event's stored result is updated). Logged with the old and new time, who, and why.
	/// </summary>
	private string? AdjustTime(RaceEvent ev, EventEntry entry, int index, double seconds, string? note, string by, List<Outbound> outbound)
	{
		if (ev.FirstStartUtc == null) return "the race has not started";
		if (!double.IsFinite(seconds) || seconds <= 0 || seconds > 36000) return "give the time as race clock from their start, e.g. 4:35.0";
		long ms = (long)Math.Round(seconds * 1000);
		bool byHand = ev.Transponder || entry.Disconnected;
		var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
		string reason = (note ?? "").Trim();
		if (reason.Length > 120) reason = reason[..120];
		long? oldMs = null;
		int stations;
		if (lobby != null && lobby.Has(entry.Uuid) && _races.TryGetValue(lobby.GroupFor(entry.Uuid), out var race) && race.States.ContainsKey(entry.Uuid) && race.StartsUtc is { } start)
		{
			stations = race.Gates.Count;
			if (byHand) { if (race.MarksOf(entry.Uuid).TryGetValue(index, out var was)) oldMs = (long)(was - start).TotalMilliseconds; }
			else if (race.Splits.GetValueOrDefault(entry.Uuid) is { } list && index >= 0 && index < list.Count) oldMs = (long)(list[index] - start).TotalMilliseconds;
			var problem = race.SetTime(entry.Uuid, index, start.AddMilliseconds(ms), byHand);
			if (problem != null) return problem;
			if (byHand && !entry.MarkedBy.ContainsKey(index)) entry.MarkedBy[index] = by;
			if (RunMessage(lobby, race, entry.Uuid) is { } run) outbound.Add(run);
			outbound.AddRange(race.EveryoneDone ? EndRace(lobby, race) : [RaceStateMessage(lobby, race)]);
			if (ev.Status == EventStatus.Finished) StoreEventResult(ev, lobby);
		}
		else
		{
			// The race is no longer in memory (the server restarted): change the stored result.
			var result = ev.ResultRaceId == null ? null : _results.Find(ev.ResultRaceId);
			var stored = result?.Entries.FirstOrDefault(x => x.Uuid == entry.Uuid);
			if (result == null || stored == null) return "no result to change for this driver";
			stations = result.GateCount;
			int at = byHand ? entry.MarkedBy.Keys.OrderBy(k => k).ToList().IndexOf(index) : index;
			if (at < 0 || at >= stored.SplitsMs.Count) return "only stations that were logged can be changed after a restart";
			if (at > 0 && ms <= stored.SplitsMs[at - 1]) return "that is before the station ahead of it";
			if (at + 1 < stored.SplitsMs.Count && ms >= stored.SplitsMs[at + 1]) return "that is after the station behind it";
			oldMs = stored.SplitsMs[at];
			stored.SplitsMs[at] = ms;
			if (at == stored.SplitsMs.Count - 1 && stored.Outcome == "Finished") stored.ElapsedMs = ms + stored.PenaltyMs;
			Rank(result.Entries);
			_results.Add(result);
		}
		entry.AdjustedBy[index] = by;
		_events.Save();
		string label = index == stations - 1 ? "FINISH" : $"CP{index + 1}";
		LogEvent(ev, "adjust", $"{label} time {(oldMs is { } o ? Elapsed(o) : "not logged")} → {Elapsed(ms)} (video review{(reason.Length > 0 ? ": " + reason : "")}) - by {by}",
			entry.Uuid, by: by, data: new { station = index + 1, oldMs, newMs = ms, note = reason.Length > 0 ? reason : null });
		return null;
	}

	/// <summary>
	/// Transponder events: the driver's Co-Driver says whether r_DisplayInfo shows over the game and whether it is watching.
	/// Logged when either changes; race control sees it on the board.
	/// </summary>
	private string? WatchReport(string uuid, string? eventId, bool displayInfo, bool watching)
	{
		var ev = _events.List(includeUnpublished: true).Where(e => e.EventKey != null && e.Transponder && e.Status == EventStatus.Live && (eventId == null || e.Id == eventId))
			.FirstOrDefault(e => EntryOf(e, uuid) != null);
		if (ev == null) return "not in a transponder event";
		var entry = EntryOf(ev, uuid)!;
		entry.DisplayInfo = displayInfo;
		entry.Watching = watching;
		entry.WatchUtc = Now;
		entry.LightSource = "co-driver";
		if (SetLight(ev, entry, WatchLights.Of(displayInfo, watching, Now, Now))) _events.Save();
		return null;
	}

	/// <summary>A driver names the Rally Cards deck they use (race control sees the name, never the cards). Locked once they are ready.</summary>
	private string? SetDeck(string uuid, string? eventId, string? name)
	{
		var ev = _events.List(includeUnpublished: true).Where(e => e.EventKey != null && e.Status != EventStatus.Finished && (eventId == null || e.Id == eventId))
			.FirstOrDefault(e => EntryOf(e, uuid) != null);
		if (ev == null) return "not linked to that event";
		if (!ev.RallyCards) return "Rally Cards are not allowed in this event";
		var entry = EntryOf(ev, uuid)!;
		var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
		if (lobby != null && lobby.Has(entry.Uuid) && _races.TryGetValue(lobby.GroupFor(entry.Uuid), out var race) && race.States.TryGetValue(entry.Uuid, out var st) && st != RacerRaceState.Entered)
			return "your deck is locked once you are ready";
		string? clean = string.IsNullOrWhiteSpace(name) ? null : new string(name.Trim().Where(c => !char.IsControl(c)).Take(60).ToArray());
		if (entry.DeckName == clean) return null;
		entry.DeckName = clean;
		_events.Save();
		LogEvent(ev, "deck", clean == null ? "no Rally Cards deck" : $"Rally Cards deck: {clean}", uuid, by: EntryName(ev, uuid));
		return null;
	}

	/// <summary>
	/// Moves a driver's DisplayInfo light, logging every switch to yellow or gray, and how long each lasted when it ends.
	/// Returns true when it changed (the caller saves).
	/// </summary>
	private bool SetLight(RaceEvent ev, EventEntry entry, string light)
	{
		if (entry.Light == light) return false;
		var now = Now;
		string by = EntryName(ev, entry.Uuid);
		if (entry.Light is { } was && entry.LightSinceUtc is { } since)
		{
			long ms = Math.Max(0, (long)(now - since).TotalMilliseconds);
			if (was == WatchLights.Yellow) entry.YellowMs += ms;
			if (was == WatchLights.Grey) entry.GreyMs += ms;
			if (was != WatchLights.Green)
				LogEvent(ev, "light", $"{was.ToUpperInvariant()} for {Elapsed(ms)} - now {light.ToUpperInvariant()}", entry.Uuid, by: by,
					data: new { from = was, to = light, ms, sinceUtc = since });
		}
		if (light != WatchLights.Green)
			LogEvent(ev, "light", entry.LightSource == "feed"
					? (light == WatchLights.Yellow ? "YELLOW - r_DisplayInfo seen on their VDO.Ninja feed (race control's feed check)" : "GRAY - the feed check has no usable picture of them")
					: (light == WatchLights.Yellow ? "YELLOW - r_DisplayInfo is showing over their game" : "GRAY - no signal from their Co-Driver's check"),
				entry.Uuid, by: by, data: new { to = light });
		else if (entry.Light == null) LogEvent(ev, "light", "GREEN - Co-Driver's check is running, no r_DisplayInfo", entry.Uuid, by: by, data: new { to = light });
		entry.Light = light;
		entry.LightSinceUtc = now;
		return true;
	}

	/// <summary>Once a second: drivers whose Co-Driver has gone quiet for 60 s turn gray (transponder events, ready check to finish).</summary>
	private void LightTick()
	{
		bool any = false;
		foreach (var ev in _events.List(includeUnpublished: true).Where(e => e.EventKey != null && e.Transponder))
		{
			// From the ready check, every linked Co-Driver driver has a light: gray until their Co-Driver says otherwise.
			if (ev.Status == EventStatus.Live && !ev.Stopped && PhaseOf(ev) is EventPhases.ReadyCheck or EventPhases.Started)
				foreach (var entry in ev.Entries.Where(x => x.Light == null && !x.Withdrawn && !x.Disconnected && x.Uuid.Length > 0 && !x.Uuid.StartsWith("dc-", StringComparison.Ordinal)))
					any |= SetLight(ev, entry, WatchLights.Of(entry.DisplayInfo, entry.Watching, entry.WatchUtc, Now));
		}
		foreach (var ev in _events.List(includeUnpublished: true).Where(e => e.EventKey != null && e.Entries.Any(x => x.Light != null)))
			foreach (var entry in ev.Entries.Where(x => x.Light != null))
			{
				if (ev.Stopped || ev.Status != EventStatus.Live || entry.Withdrawn) any |= CloseLight(ev, entry);
				else any |= SetLight(ev, entry, WatchLights.Of(entry.DisplayInfo, entry.Watching, entry.WatchUtc, Now));
			}
		if (any) _events.Save();
	}

	/// <summary>The event is over for this driver: the open yellow or gray is logged with its length, and the light switches off (totals stay).</summary>
	private bool CloseLight(RaceEvent ev, EventEntry entry)
	{
		if (entry.Light is not { } was) return false;
		if (entry.LightSinceUtc is { } since)
		{
			long ms = Math.Max(0, (long)(Now - since).TotalMilliseconds);
			if (was == WatchLights.Yellow) entry.YellowMs += ms;
			if (was == WatchLights.Grey) entry.GreyMs += ms;
			if (was != WatchLights.Green) LogEvent(ev, "light", $"{was.ToUpperInvariant()} for {Elapsed(ms)} - check ended", entry.Uuid, by: EntryName(ev, entry.Uuid), data: new { from = was, ms, sinceUtc = since });
		}
		LogEvent(ev, "light", $"Check over: yellow {Elapsed(entry.YellowMs)} in all, gray {Elapsed(entry.GreyMs)}", entry.Uuid, by: EntryName(ev, entry.Uuid), data: new { yellowMs = entry.YellowMs, greyMs = entry.GreyMs });
		entry.Light = null;
		entry.LightSinceUtc = null;
		return true;
	}

	/// <summary>
	/// A driver's status report during a race: logged with the race clock, the time and their last known place.
	/// Logged only (race control makes any ruling); the clock keeps running.
	/// </summary>
	private (string? Error, string? Logged) ReportStatus(string uuid, string? eventId, string? status, string? note)
	{
		string? label = RacerStatuses.Label(status);
		if (label == null) return ("unknown status", null);
		var ev = _events.List(includeUnpublished: true).Where(e => e.EventKey != null && e.Status == EventStatus.Live && e.FirstStartUtc != null && (eventId == null || e.Id == eventId))
			.FirstOrDefault(e => EntryOf(e, uuid) != null);
		if (ev == null) return ("you are not in a race that has started", null);
		var entry = EntryOf(ev, uuid)!;
		var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
		string clock = "-";
		if (lobby != null && _races.TryGetValue(lobby.GroupFor(uuid), out var race) && race.StartsUtc is { } s)
		{
			var t = race.ClockUtc(Now) - s;
			if (t > TimeSpan.Zero) clock = Elapsed((long)t.TotalMilliseconds);
		}
		PositionUpdate? at = null;
		if (lobby != null && _latest.TryGetValue(lobby.Id, out var latest)) latest.TryGetValue(uuid, out at);
		string where = at == null ? "no position yet" : $"{at.Container ?? "?"} ({at.X:0.000}, {at.Y:0.000}, {at.Z:0.000}) km";
		string cleanNote = (note ?? "").Trim();
		if (cleanNote.Length > 120) cleanNote = cleanNote[..120];
		entry.Report = status;
		entry.ReportUtc = Now;
		_events.Save();
		LogEvent(ev, "report", $"{label} at {clock} · {where}" + (cleanNote.Length > 0 ? $" · \"{cleanNote}\"" : ""), uuid, by: EntryName(ev, uuid), data: new
		{
			status,
			clock,
			container = at?.Container,
			km = at == null ? null : new[] { at.X, at.Y, at.Z },
			positionUtc = at == null ? (DateTime?)null : ProtocolTime.FromMicros(at.TUtcMicros),
			note = cleanNote.Length > 0 ? cleanNote : null
		});
		return (null, $"{label} logged at {clock}");
	}

	/// <summary>
	/// v2.0: remembers the version a driver's Uplink sent on their entries in events not yet over, so the ready check can
	/// hold back an app that is too old. A request with no version (v1.x) changes nothing.
	/// </summary>
	private void NoteAppVersion(string uuid, string? appVersion)
	{
		if (string.IsNullOrWhiteSpace(appVersion) || appVersion.Length > 32) return;
		bool changed = false;
		foreach (var ev in _events.List(includeUnpublished: true))
		{
			if (ev.Status == EventStatus.Finished) continue;
			foreach (var e in ev.Entries)
				if ((e.Uuid == uuid || e.Seats.Any(s => s.Uuid == uuid)) && e.AppVersion != appVersion) { e.AppVersion = appVersion; changed = true; }
		}
		if (changed) _events.Save();
	}

	/// <summary>
	/// v2.0: why a driver can't be ready in this event: the Uplink they last asked with is older than its minimum (staff can
	/// raise it after they entered). Entering is the main gate; a version not known yet doesn't hold a driver back here.
	/// </summary>
	private static string? TooOldFor(RaceEvent ev, EventEntry? entry) =>
		ev.MinUplink is { } min && entry?.AppVersion is { } have && !Uplink.Protocol.UplinkVersions.Meets(have, min)
			? Uplink.Protocol.UplinkVersions.TooOld(ev.Name, min, entry.AppVersion) : null;

	private string? LinkDriver(string uuid, string? keyText, string? nameText, List<Outbound> outbound, string? appVersion = null)
	{
		var key = EventKeys.Normalise(keyText);
		if (key == null) return "that is not an event key - it looks like EV-XXXX-XXXX";
		var ev = DeskEventWithKey(key);
		if (ev == null) return "no event has that key (the coordinator may have made a new one)";
		// v2.0: an Uplink older than the event's minimum can't enter (a v1.x app sends no version, so it counts as older).
		if (ev.MinUplink is { } minUplink && !Uplink.Protocol.UplinkVersions.Meets(appVersion, minUplink))
			return Uplink.Protocol.UplinkVersions.TooOld(ev.Name, minUplink, appVersion);
		var entry = EntryNamed(ev, nameText);
		if (entry == null) return $"\"{nameText?.Trim()}\" is not on the list for {ev.Name} - use the name you gave the coordinator";
		if (entry.Disconnected) return $"{entry.GivenName} races disconnected (no Co-Driver) in {ev.Name} - ask race control to switch them to connected first";
		if (entry.Uuid == uuid) return null;
		if (entry.Uuid.Length > 0) return $"{entry.GivenName} is already linked to someone else - ask the coordinator to unlink it";
		if (entry.OwnerUuid != null && entry.OwnerUuid != uuid) return $"{entry.GivenName} was registered from another account - enter from the account that registered it";
		if (ev.EntryOpensUtc is { } entryOpens && Now < entryOpens) return $"racers can enter {ev.Name} from {entryOpens:yyyy-MM-dd HH:mm} UTC - you're registered; come back then to get ready";
		if (EntryOf(ev, uuid) is { } other) return $"you are already in {ev.Name} as {other.GivenName}";
		if (entry.TeamId != null || ev.TeamRules != null && entry.Uuid.Length == 0 && _teams.All.Any(t => EventNames.Same(t.Name, entry.GivenName)))
			return $"{entry.GivenName} is a team - its captain enters it under Race ▸ Event ▸ Enter a team";
		if (ev.FirstStartUtc != null) return $"{ev.Name} has already started";
		entry.Uuid = uuid;
		var lobby = EventLobby(ev);
		if (!lobby.Has(uuid)) lobby.Members.Add(new LobbyMemberRecord { Uuid = uuid, MayPublish = true, JoinedUtc = Now });
		_lobbies.Save();
		_events.Save();
		outbound.AddRange(RefreshMembership([uuid]));
		if (ev.Status == EventStatus.Live) PrepareEvent(ev.Id); // joins the ready check under way
		_log.LogInformation("{Racer} linked to {Event} as {Name}", Name(uuid), ev.Name, entry.GivenName);
		LogEvent(ev, "linked", "linked with the event key", uuid, by: entry.GivenName);
		return null;
	}

	/// <summary>Someone with no account links with the key (POST /api/event/join): a guest account, already linked.</summary>
	public EventJoinAnswer GuestLink(string? keyText, string? nameText, string? appVersion = null)
	{
		var key = EventKeys.Normalise(keyText);
		if (key == null) return new EventJoinAnswer { Error = "that is not an event key - it looks like EV-XXXX-XXXX" };
		var outbound = new List<Outbound>();
		EventJoinAnswer answer;
		lock (_gate)
		{
			var ev = DeskEventWithKey(key);
			if (ev == null) return new EventJoinAnswer { Error = "no event has that key (the coordinator may have made a new one)" };
			var entry = EntryNamed(ev, nameText);
			if (entry == null) return new EventJoinAnswer { Error = $"\"{nameText?.Trim()}\" is not on the list for {ev.Name} - use the name you gave the coordinator" };
			if (entry.Disconnected) return new EventJoinAnswer { Error = $"{entry.GivenName} races disconnected (no Co-Driver) in {ev.Name} - ask race control to switch them to connected first" };
			if (entry.Uuid.Length > 0) return new EventJoinAnswer { Error = $"{entry.GivenName} is already linked - ask the coordinator to unlink it" };
			if (ev.FirstStartUtc != null) return new EventJoinAnswer { Error = $"{ev.Name} has already started" };
			if (_racers.All.Count(x => x.Guest) >= MaxGuests) return new EventJoinAnswer { Error = "this server has too many guests right now - try again later" };
			var guest = _racers.RegisterGuest(entry.GivenName ?? entry.RsiHandle);
			var problem = LinkDriver(guest.Racer.Uuid, key, entry.GivenName, outbound, appVersion);
			if (problem != null)
			{
				_racers.RemoveGuest(guest.Racer.Uuid);
				return new EventJoinAnswer { Error = problem };
			}
			DeskChanged(outbound);
			answer = new EventJoinAnswer { Ok = true, Pairing = guest.Pairing, Detail = $"You are linked to {ev.Name} as {entry.GivenName}." };
		}
		Send(outbound);
		return answer;
	}

	/// <summary>Someone with no account becomes a coordinator with a key (POST /api/coordinator/claim): an account, made for them.</summary>
	public EventJoinAnswer ClaimCoordinator(string? keyText, string? nameText, string? passphrase = null)
	{
		if (CoordinatorKeys.Normalise(keyText) == null) return new EventJoinAnswer { Error = "that is not a coordinator key - it looks like CO-XXXX-XXXX-XXXX" };
		lock (_gate)
		{
			var rec = _coordinatorKeys.Find(keyText);
			if (rec == null) return new EventJoinAnswer { Error = "that coordinator key does not work - it may be mistyped or revoked, or (never used) more than 30 days old" };
			if (rec.UsedBy != null)
			{
				// Already someone's: sign this PC in as them (their other PCs stay signed in).
				var (pairing, problem) = SignInAs(rec, nameText, passphrase);
				return pairing == null ? new EventJoinAnswer { Error = problem } : new EventJoinAnswer { Ok = true, Pairing = pairing, Detail = $"Signed in as {_racers.Find(rec.UsedBy)!.DisplayName}." };
			}
			var name = EventNames.Clean(nameText);
			if (name == null) return new EventJoinAnswer { Error = "this key is new: put your name in too (2 to 32 characters)" };
			var made = _racers.RegisterNamed(name);
			_coordinatorKeys.Bind(rec, made.Racer.Uuid);
			GrantFromKey(made.Racer, rec);
			return new EventJoinAnswer { Ok = true, Pairing = made.Pairing, Detail = RoleText(_racers.Find(made.Racer.Uuid)!) };
		}
	}

	private void UnlinkEntry(RaceEvent ev, EventEntry entry, List<Outbound> outbound)
	{
		var who = entry.Uuid;
		var seats = entry.Seats.Select(s => s.Uuid).ToList();
		entry.Uuid = "";
		// A team: its members leave the event too; the name stays on the list for the captain to enter again.
		entry.Seats = [];
		entry.TeamId = null;
		entry.DriverUuid = null;
		if (ev.LobbyId != null && _lobbies.Find(ev.LobbyId) is { } lobby)
		{
			lobby.Members.RemoveAll(m => m.Uuid == who || seats.Contains(m.Uuid) && !ev.Entries.Any(x => x.Uuid == m.Uuid));
			lobby.Slots.RemoveAll(s => s.Uuid == who);
			_lobbies.Save();
		}
		_events.Save();
		outbound.AddRange(RefreshMembership(seats.Prepend(who)));
		foreach (var seat in seats) _deskSent.Remove(seat);
		_deskSent.Remove(who);
		if (ev.Status == EventStatus.Live && ev.FirstStartUtc == null) PrepareEvent(ev.Id);
	}

	/// <summary>Stand-ins for disconnected drivers start with this; real accounts never do.</summary>
	public const string StandInPrefix = "dc-";

	/// <summary>A disconnected driver's stand-in id: no account, no app, nothing is ever sent to it.</summary>
	public static bool IsStandIn(string? uuid) => uuid != null && uuid.StartsWith(StandInPrefix, StringComparison.Ordinal);

	/// <summary>
	/// A driver races disconnected (no Co-Driver; a stand-in id so the race times them, marked from voice calls) or connected again
	/// (the stand-in goes; they link with the key). A linked driver who is made disconnected is unlinked first.
	/// </summary>
	private void SetDisconnected(RaceEvent ev, EventEntry entry, bool on, List<Outbound> outbound)
	{
		if (on)
		{
			if (entry.Uuid.Length > 0 && !IsStandIn(entry.Uuid))
			{
				LogEvent(ev, "unlinked", "unlinked: now racing disconnected", entry.Uuid);
				UnlinkEntry(ev, entry, outbound);
			}
			entry.Disconnected = true;
			if (!IsStandIn(entry.Uuid))
			{
				entry.Uuid = StandInPrefix + Secret(8);
				var lobby = EventLobby(ev);
				if (!lobby.Has(entry.Uuid)) lobby.Members.Add(new LobbyMemberRecord { Uuid = entry.Uuid, MayPublish = false, JoinedUtc = Now });
				_lobbies.Save();
			}
		}
		else
		{
			entry.Disconnected = false;
			if (IsStandIn(entry.Uuid))
			{
				var who = entry.Uuid;
				entry.Uuid = "";
				if (ev.LobbyId != null && _lobbies.Find(ev.LobbyId) is { } lobby)
				{
					lobby.Members.RemoveAll(m => m.Uuid == who);
					lobby.Slots.RemoveAll(s => s.Uuid == who);
					_lobbies.Save();
				}
			}
		}
	}

	/// <summary>The course's stations (checkpoints, then the finish) before there is a race to read them from.</summary>
	private static List<string> StationsOf(EventCourse course)
	{
		var list = new List<string>();
		int k = 0;
		foreach (var p in course.Points)
		{
			var role = CoursePointRoles.Normalise(p.Role);
			if (role == CoursePointRoles.Checkpoint) list.Add($"CP{++k}" + (string.IsNullOrWhiteSpace(p.Name) ? "" : " · " + p.Name.Trim()));
			else if (role == CoursePointRoles.Finish) list.Add("Finish");
		}
		return list;
	}

	private static string FormatOf(RaceEvent ev) => ev.HeatStart ? EventFormats.Heats : ev.Type == EventType.PointToPoint ? EventFormats.Together : EventFormats.Staggered;

	/// <summary>The name of the station whose pass starts the clock (null: GO).</summary>
	private static string? ClockStartName(RaceEvent ev)
	{
		if (ev.ClockStartGate is not int k || ev.Course == null) return null;
		var stations = StationsOf(ev.Course);
		return k < stations.Count ? stations[k] : $"station {k + 1}";
	}

	/// <summary>Ends a ready check: the race groups go, the event is back in setup, drivers stay linked.</summary>
	private void EndReadyCheck(RaceEvent ev, List<Outbound> outbound)
	{
		if (ev.LobbyId != null && _lobbies.Find(ev.LobbyId) is { } lobby)
		{
			foreach (var group in lobby.Groups().ToList())
			{
				if (_races.TryGetValue(group, out var race))
				{
					race.Reset();
					outbound.Add(RaceStateMessage(lobby, race));
				}
				_races.Remove(group);
			}
			lobby.Slots.Clear();
			_lobbies.Save();
			outbound.AddRange(RefreshMembership(lobby.Everyone()));
		}
		ev.Status = EventStatus.Draft;
		_events.Save();
	}

	// ================================================================ what each person is shown

	/// <summary>The desk changed: everyone online is sent theirs again (only if it differs from what they have).</summary>
	private void DeskChanged(List<Outbound> outbound) => DeskFrames(outbound, force: false);

	private void DeskTick(DateTime now, List<Outbound> outbound)
	{
		if (now - _lastDesk < TimeSpan.FromSeconds(1)) return;
		_lastDesk = now;
		LightTick();
		IndustryTick(outbound);
		NewsTick(now);
		DeskFrames(outbound, force: false);
	}

	private void DeskFrames(List<Outbound> outbound, bool force)
	{
		foreach (var uuid in _online.Keys.ToList())
		{
			var state = DeskFor(uuid);
			if (state == null)
			{
				if (_deskSent.Remove(uuid)) outbound.Add(new Outbound(Topics.EventDesk(uuid), new EventDeskState { ServerUtc = Now }.ToBytes(), Retain: true, Reliable: true));
				continue;
			}
			// Compare without the clock, so an unchanged desk is not sent again.
			var serverUtc = state.ServerUtc;
			state.ServerUtc = default;
			var shape = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(state.ToBytes()));
			if (!force && _deskSent.TryGetValue(uuid, out var was) && was == shape) continue;
			_deskSent[uuid] = shape;
			state.ServerUtc = serverUtc;
			outbound.Add(new Outbound(Topics.EventDesk(uuid), state.ToBytes(), Retain: true, Reliable: true));
		}
	}

	private void DeskPresence(string uuid, List<Outbound> outbound)
	{
		_deskSent.Remove(uuid);
		SupportOnSignIn(uuid, outbound);
		if (DeskFor(uuid) is { } state) outbound.Add(new Outbound(Topics.EventDesk(uuid), state.ToBytes(), Retain: true, Reliable: true));
		else outbound.Add(new Outbound(Topics.EventDesk(uuid), new EventDeskState { ServerUtc = Now }.ToBytes(), Retain: true, Reliable: true));
	}

	/// <summary>This person's desk, or null when they neither run nor are linked to a desk event.</summary>
	private EventDeskState? DeskFor(string uuid)
	{
		var racer = _racers.Find(uuid);
		if (racer == null) return null;
		var state = new EventDeskState
		{
			IsCoordinator = racer.Coordinator,
			IsLead = racer.LeadCoordinator,
			IsOwner = racer.Owner,
			HasOwner = _racers.All.Any(x => x.Owner),
			NeedsPassphrase = racer.LeadCoordinator && !racer.HasPassphrase,
			Uuid = racer.Uuid,
			Name = racer.DisplayName,
			ServerUtc = Now,
			MySupport = _support.Of(uuid).ToList()
		};
		if (racer.LeadCoordinator || racer.Owner) state.Support = _support.Open.ToList();
		state.Mine = MyEventsOf(uuid);
		NewsFor(racer, state);
		CommunityFor(racer, state);
		foreach (var ev in _events.List(includeUnpublished: true))
		{
			if (!IsDeskEvent(ev)) continue;
			bool mine = ev.CoordinatorUuid == uuid;
			bool recent = ev.Status != EventStatus.Finished || Now - (ev.FirstStartUtc ?? ev.CreatedUtc) < TimeSpan.FromDays(30);
			if (DeskRole(ev, racer) is { } role && recent)
			{
				var desk = DeskEventOf(ev, mine);
				desk.Role = role;
				state.Events.Add(desk);
			}
			var entry = EntryOf(ev, uuid);
			if (entry != null && recent)
			{
				var list = ev.Entries.Where(e => !e.Withdrawn).ToList();
				var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
				var slot = lobby?.Slots.FirstOrDefault(s => s.Uuid == entry.Uuid || s.Members.Contains(entry.Uuid));
				var mySeat = entry.Seats.FirstOrDefault(s => s.Uuid == uuid);
				state.Linked.Add(new LinkedEvent
				{
					EventId = ev.Id,
					EventName = ev.Name,
					Name = entry.GivenName ?? entry.RsiHandle,
					Format = FormatOf(ev),
					Phase = PhaseOf(ev),
					Heat = ev.HeatStart ? entry.Heat : 0,
					HeatCount = ev.HeatStart ? list.Select(x => x.Heat).Distinct().Count() : 0,
					ClockStartsAt = ClockStartName(ev),
					VideoUrl = entry.VideoUrl,
					FinishBy = ev.FinishBy,
					Order = slot?.Order ?? list.IndexOf(entry) + 1,
					Of = slot != null ? lobby!.Slots.Count : list.Count,
					Coordinator = _racers.Find(ev.CoordinatorUuid)?.DisplayName ?? "",
					StartUtc = slot?.StartUtc ?? (ev.Type == EventType.PointToPoint ? ev.FirstStartUtc : null),
					Report = entry.Report,
					ReportUtc = entry.ReportUtc,
					Mode = ev.Mode,
					RallyCards = ev.RallyCards,
					HiddenPanels = ev.HiddenPanels,
					PanelRules = ev.PanelRules,
					MinUplink = ev.MinUplink,
					DeckName = entry.DeckName,
					Ready = lobby != null && lobby.Has(entry.Uuid) && _races.TryGetValue(lobby.GroupFor(entry.Uuid), out var myRace) && myRace.States.TryGetValue(entry.Uuid, out var mySt) && mySt != RacerRaceState.Entered,
					TeamName = entry.TeamId != null ? entry.GivenName : null,
					Seats = entry.Seats,
					DriverUuid = entry.DriverUuid,
					MyRole = mySeat?.Role,
					MayDrive = mySeat != null && ev.TeamRules?.MayDrive(mySeat.Role) == true,
					Class = entry.Class,
					PushUrl = entry.StreamId != null && ev.VdoPassword != null ? StreamLinks.Push(entry.StreamId, ev.VdoPassword, entry.GivenName ?? entry.RsiHandle) : null
				});
			}
		}
		if (racer.Coordinator)
			state.Coordinators = _racers.All.Where(x => x.Coordinator).OrderByDescending(x => x.Owner).ThenByDescending(x => x.LeadCoordinator).ThenBy(x => x.DisplayName)
				.Select(x => new DeskCoordinator { Uuid = x.Uuid, Name = x.DisplayName, Lead = x.LeadCoordinator, Owner = x.Owner, Online = _online.ContainsKey(x.Uuid), LastSeenUtc = x.LastSeenUtc, HasPassphrase = x.HasPassphrase }).ToList();
		if (racer.LeadCoordinator)
			state.Keys = _coordinatorKeys.List().Select(k => new DeskKey
			{
				Id = k.Id,
				Ends = k.Ends,
				Lead = k.Lead,
				Owner = k.Owner,
				MadeBy = k.MadeBy == "server" || k.MadeBy == "admin" ? k.MadeBy : _racers.Find(k.MadeBy)?.DisplayName ?? "?",
				MadeUtc = k.MadeUtc,
				UsedBy = k.UsedBy == null ? null : _racers.Find(k.UsedBy)?.DisplayName ?? "(removed account)",
				HolderUuid = k.UsedBy,
				Label = k.Label,
				UsedUtc = k.UsedUtc,
				Revoked = k.RevokedUtc != null,
				Expired = k.UsedBy == null && Now - k.MadeUtc > CoordinatorKeyStore.Lifetime
			}).ToList();
		state.Teams = TeamsOf(uuid);
		state.Industry = IndustryFor(racer);
		// v2.1: every racer sees the community tracks (and their own run and alerts), event or not.
		bool community = state.Community.Count > 0 || state.MyCommunityRun != null || state.CommunityAlerts.Count > 0;
		if (!racer.Coordinator && !community && state.Linked.Count == 0 && state.Teams.Count == 0 && state.MySupport.Count == 0 && state.Industry.Count == 0) return null;
		return state;
	}

	private DeskEvent DeskEventOf(RaceEvent ev, bool mine)
	{
		var lobby = ev.LobbyId == null ? null : _lobbies.Find(ev.LobbyId);
		var phase = PhaseOf(ev);
		var result = ev.ResultRaceId == null ? null : _results.Find(ev.ResultRaceId);
		var desk = new DeskEvent
		{
			Id = ev.Id,
			Name = ev.Name,
			Key = ev.EventKey == null ? "" : EventKeys.Format(ev.EventKey),
			Format = FormatOf(ev),
			ClockStartGate = ev.ClockStartGate,
			FinishBy = ev.FinishBy,
			RegistrationClosesUtc = ev.RegistrationClosesUtc,
			Kind = ev.Kind,
			SelfRegister = ev.SelfRegister,
			RegistrationOpensUtc = ev.RegistrationOpensUtc,
			RegistrationClosed = ev.RegistrationClosed,
			RegistrationOpen = RegistrationOf(ev) == Uplink.Protocol.RegistrationStates.Open,
			EntryOpensUtc = ev.EntryOpensUtc,
			Classes = ev.Classes,
			AnnounceNews = ev.AnnounceNews,
			GapSeconds = ev.StartGapSeconds,
			CountdownSeconds = ev.CountdownSeconds,
			SeeEachOther = ev.RacersSeeEachOther,
			PartyMarkers = ev.PartyMarkers,
			Phase = phase,
			Coordinator = _racers.Find(ev.CoordinatorUuid)?.DisplayName ?? "",
			Mine = mine,
			Course = ev.Course,
			TrackName = ev.Track is { } t ? _maps.Find(t)?.Map.Name : null,
			FirstStartUtc = ev.FirstStartUtc,
			LastStartUtc = lobby?.Slots.Max(s => s.StartUtc) ?? ev.FirstStartUtc,
			StreamKey = ev.StreamKey,
			VdoPassword = ev.VdoPassword,
			BroadcastDelaySeconds = ev.BroadcastDelaySeconds,
			Log = _files.Recent(ev.Id),
			FilesBytes = _files.Bytes(ev.Id),
			Staff = ev.Staff.Select(u => _racers.Find(u)).OfType<Racers.Racer>()
				.Select(x => new DeskCoordinator { Uuid = x.Uuid, Name = x.DisplayName, Online = _online.ContainsKey(x.Uuid) }).ToList(),
			PenaltyTypes = ev.PenaltyTypesOrDefault,
			Paused = ev.Paused,
			PausedUtc = ev.PausedUtc,
			ResumeUtc = ev.ResumeUtc is { } resume && resume > Now ? resume : null,
			Mode = ev.Mode,
			RallyCards = ev.RallyCards,
			HiddenPanels = ev.HiddenPanels,
					PanelRules = ev.PanelRules,
			MinUplink = ev.MinUplink,
			TeamRules = ev.TeamRules
		};
		if (lobby != null && lobby.Groups().Select(g => _races.GetValueOrDefault(g)).FirstOrDefault(x => x is { Gates.Count: > 0 }) is { } anyRace)
			desk.Stations = anyRace.Gates.Select((g, k) => k == anyRace.Gates.Count - 1 ? "Finish" : (g.Name.StartsWith("CP", StringComparison.OrdinalIgnoreCase) ? g.Name : $"CP{k + 1}" + (string.IsNullOrWhiteSpace(g.Name) ? "" : " · " + g.Name))).ToList();
		else if (ev.Course != null)
			desk.Stations = StationsOf(ev.Course); // laid out before the ready check
		int typeCount = desk.PenaltyTypes.Count;
		// The coordinator's order (the list as they wrote it); the start list is the linked drivers in this order.
		var list = ev.Entries.Where(e => !e.Withdrawn).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			var e = list[i];
			var row = new DeskEntrant
			{
				Name = e.GivenName ?? e.RsiHandle,
				Order = i + 1,
				Heat = e.Heat,
				VideoUrl = e.VideoUrl,
				VideoUtc = e.VideoUtc,
				Linked = e.Uuid.Length > 0,
				Online = e.Uuid.Length > 0 && (_online.ContainsKey(e.Uuid) || e.Seats.Any(t => _online.ContainsKey(t.Uuid))),
				State = e.Uuid.Length > 0 ? "Entered" : "Unlinked",
				PenaltyMs = e.PenaltyMs,
				StreamId = e.StreamId,
				PenaltyCounts = Enumerable.Range(0, typeCount).Select(k => k < e.PenaltyCounts.Count ? e.PenaltyCounts[k] : 0).ToList(),
				Verified = e.Verified,
				Report = e.Report,
				ReportUtc = e.ReportUtc,
				VerifiedBy = e.VerifiedBy,
				DisplayInfo = e.DisplayInfo,
				Watching = e.Watching,
				WatchUtc = e.WatchUtc,
				Light = e.Light,
				LightSinceUtc = e.LightSinceUtc,
				LightSource = e.LightSource,
				YellowMs = e.YellowMs + (e.Light == WatchLights.Yellow && e.LightSinceUtc is { } ys ? (long)(Now - ys).TotalMilliseconds : 0),
				GreyMs = e.GreyMs + (e.Light == WatchLights.Grey && e.LightSinceUtc is { } gs ? (long)(Now - gs).TotalMilliseconds : 0),
				Marked = e.MarkedBy.Keys.OrderBy(k => k).ToList(),
				MarkedBy = e.MarkedBy.OrderBy(k => k.Key).Select(k => k.Value).ToList(),
				Disconnected = e.Disconnected,
				DeckName = e.DeckName,
				Team = e.TeamId != null,
				Seats = e.Seats,
				TeamMembers = e.TeamId != null && _teams.Find(e.TeamId) is { } tm
					? tm.Everyone().Select(m => new TeamSeat { Uuid = m, Name = _racers.Find(m)?.DisplayName ?? Name(m), Role = e.Seats.FirstOrDefault(s => s.Uuid == m)?.Role ?? "" }).ToList()
					: new List<TeamSeat>(),
				DriverName = e.Seats.FirstOrDefault(s => s.Uuid == e.DriverUuid)?.Name,
				Class = e.Class,
				Adjusted = e.AdjustedBy.Keys.OrderBy(k => k).ToList(),
				AdjustedBy = e.AdjustedBy.OrderBy(k => k.Key).Select(k => k.Value).ToList()
			};
			bool byHand = ev.Transponder || e.Disconnected;
			int stationCount = desk.Stations.Count;
			var stored = result?.Entries.FirstOrDefault(x => x.Uuid == e.Uuid && e.Uuid.Length > 0);
			if (lobby != null && row.Linked && lobby.Has(e.Uuid) && _races.TryGetValue(lobby.GroupFor(e.Uuid), out var race) && race.States.TryGetValue(e.Uuid, out var st))
			{
				row.State = st.ToString();
				row.Phase = race.Phase.ToString();
				row.StartUtc = lobby.Slots.FirstOrDefault(s => s.Uuid == e.Uuid || s.Members.Contains(e.Uuid))?.StartUtc ?? race.StartsUtc ?? race.PlannedStartUtc;
				var splits = race.Splits.GetValueOrDefault(e.Uuid);
				row.Gates = splits?.Count ?? 0;
				row.GateCount = race.Gates.Count;
				var start = race.ClockStartOf(e.Uuid);
				var marks = race.MarksOf(e.Uuid);
				row.MarkedMs = row.Marked.Select(k => marks.TryGetValue(k, out var markedAt) && start is { } m0 ? (long?)(long)(markedAt - m0).TotalMilliseconds : null).ToList();
				row.StationMs = Enumerable.Range(0, stationCount).Select(k =>
					start is not { } t0 ? null
					: byHand ? (marks.TryGetValue(k, out var mk) ? (long?)(long)(mk - t0).TotalMilliseconds : null)
					: splits is { } sp && k < sp.Count ? (long?)(long)(sp[k] - t0).TotalMilliseconds : null).ToList();
				var clock = race.ClockUtc(Now);
				row.ElapsedMs = start is { } s0 && clock > s0 && race.Phase == RacePhase.Running && st == RacerRaceState.Racing ? (long)(clock - s0).TotalMilliseconds
					: splits is { Count: > 0 } && start is { } s1 && st == RacerRaceState.Finished ? (long)(splits[^1] - s1).TotalMilliseconds : null;
				if (race.FrozenUtc != null && st == RacerRaceState.Racing)
				{
					row.Moving = race.MovingUnderFreeze(e.Uuid, Now);
					row.MovedM = race.MovedUnderFreeze.TryGetValue(e.Uuid, out var km) ? Math.Round(km * 1000) : null;
				}
			}
			else if (stored != null)
			{
				row.State = stored.Outcome.Length > 0 ? stored.Outcome : row.State;
				row.StartUtc = stored.StartUtc;
				row.Gates = stored.SplitsMs.Count;
				row.ElapsedMs = stored.ElapsedMs is { } ms ? ms - stored.PenaltyMs : null;
				// Marked stations' splits are the stored splits, in course order.
				if (stored.SplitsMs.Count == row.Marked.Count) row.MarkedMs = stored.SplitsMs.Select(x => (long?)x).ToList();
				row.StationMs = Enumerable.Range(0, stationCount).Select(k =>
				{
					int at = byHand ? row.Marked.IndexOf(k) : k;
					return at >= 0 && at < stored.SplitsMs.Count ? (long?)stored.SplitsMs[at] : null;
				}).ToList();
			}
			desk.Entrants.Add(row);
		}
		int place = 1;
		foreach (var row in desk.Entrants.Where(x => x.State == "Finished" && x.ElapsedMs != null).OrderBy(x => x.ElapsedMs + x.PenaltyMs))
			row.Position = place++;
		if (phase == EventPhases.Started && ev.Type == EventType.Staggered)
		{
			var next = desk.Entrants.Where(x => x.StartUtc > Now && x.State is "Ready" or "Entered").OrderBy(x => x.StartUtc).FirstOrDefault();
			if (next != null) next.Next = true;
		}
		return desk;
	}

	// ================================================================ support requests (Settings ▸ Support)

	private readonly Uplink.Core.Support.SupportStore _support;

	/// <summary>Raised for each new support request (the Discord notifier posts it to the staff channel).</summary>
	public event Action<SupportTicket>? SupportRequested;

	private EventReply SupportIn(Uplink.Core.Racers.Racer racer, EventRequest r, List<Outbound> outbound)
	{
		var message = new string((r.Note ?? "").Where(c => c == '\n' || !char.IsControl(c)).ToArray()).Trim();
		if (message.Length < 10) return new EventReply { Ok = false, Error = "say a little more about what happened (at least 10 characters)" };
		if (message.Length > SupportTicket.MaxMessage) message = message[..SupportTicket.MaxMessage];
		if (_support.Of(racer.Uuid).Count(t => t.Open) >= Uplink.Core.Support.SupportStore.MaxOpenPerRacer)
			return new EventReply { Ok = false, Error = "you have 3 open requests already - staff will get back to you; ask in the Interstellar Discord if it's urgent" };
		var topic = SupportTicket.Subjects.FirstOrDefault(t => string.Equals(t, r.Status, StringComparison.OrdinalIgnoreCase)) ?? "Something else";
		var ticket = _support.Add(new SupportTicket { Uuid = racer.Uuid, Name = racer.DisplayName, RsiHandle = racer.RsiHandle, Topic = topic, Message = message, CreatedUtc = Now });
		_log.LogInformation("support request {Id} from {Racer}: {Topic}", ticket.Id, racer.RsiHandle, topic);
		SupportRequested?.Invoke(ticket);
		// Every moderator and the owner online now gets a notice and the request on their desk; the rest see it when they sign in.
		foreach (var staff in _racers.All.Where(x => (x.LeadCoordinator || x.Owner) && _online.ContainsKey(x.Uuid)))
			outbound.AddRange(Notice(staff.Uuid, "support-" + ticket.Id, $"Support request from {racer.RsiHandle}: {topic} - see Settings ▸ Support", Now));
		SupportChanged(racer.Uuid);
		return new EventReply { Ok = true, Detail = "Sent. Interstellar's moderators are told now (and in Discord); you'll see here when it's handled." };
	}

	/// <summary>The sender's and every moderator's desk show the change.</summary>
	private void SupportChanged(string sender)
	{
		_deskSent.Remove(sender);
		foreach (var staff in _racers.All.Where(x => x.LeadCoordinator || x.Owner)) _deskSent.Remove(staff.Uuid);
	}

	/// <summary>A moderator or the owner signs in with support requests waiting: tell them.</summary>
	private void SupportOnSignIn(string uuid, List<Outbound> outbound)
	{
		var racer = _racers.Find(uuid);
		if (racer is not ({ LeadCoordinator: true } or { Owner: true })) return;
		var open = _support.Open;
		if (open.Count == 0) return;
		var newest = open[0];
		outbound.AddRange(Notice(uuid, "support-waiting", open.Count == 1
			? $"1 open support request: {newest.RsiHandle} - {newest.Topic} (Settings ▸ Support)"
			: $"{open.Count} open support requests, newest from {newest.RsiHandle} (Settings ▸ Support)", Now));
	}
}
