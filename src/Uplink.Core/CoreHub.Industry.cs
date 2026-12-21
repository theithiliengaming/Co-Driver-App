using Uplink.Core.Industry;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// Industry events (Industry Series, Industrial Sprint Series): Race Control makes an event from a preset, teams register with
/// its key (solo, or a team from Account ▸ Teams with the members who fly), and log runs with a screenshot each while the clock
/// runs. Staff review runs; the standings (Industry.cs) count every run that isn't rejected and has its screenshot.
/// </summary>
public sealed partial class CoreHub
{
	private readonly IndustryStore _industry;
	/// <summary>One-time screenshot links: token → (event, run, upload or view, expires).</summary>
	private readonly Dictionary<string, (string EventId, string RunId, bool Upload, DateTime Expires)> _shotTokens = new(StringComparer.Ordinal);

	/// <summary>A run is ready for the event-log channel (its screenshot arrived, or none is needed): event, team, run, screenshot file.</summary>
	public event Action<IndustryEvent, IndustryTeam, IndustryRun, string?>? IndustryRunReady;

	private bool IsIndustryStaff(IndustryEvent ev, Racers.Racer racer) =>
		racer.Owner || racer.LeadCoordinator || ev.CoordinatorUuid == racer.Uuid || ev.Staff.Contains(racer.Uuid);

	private static IndustryTeam? TeamOfMember(IndustryEvent ev, string uuid) =>
		ev.Teams.FirstOrDefault(t => t.CaptainUuid == uuid || t.Members.Any(m => m.Uuid == uuid));

	private static string Clip(string? text, int max)
	{
		var t = string.Join(" ", new string((text ?? "").Where(c => !char.IsControl(c)).ToArray()).Split(' ', StringSplitOptions.RemoveEmptyEntries));
		return t.Length > max ? t[..max] : t;
	}

	private static string? ClipOrNull(string? text, int max) => Clip(text, max) is { Length: > 0 } t ? t : null;

	/// <summary>Industry actions, or null when the request isn't one.</summary>
	private EventReply? IndustryRequest(Racers.Racer racer, EventRequest r, List<Outbound> outbound)
	{
		if (!r.Action.StartsWith("in", StringComparison.Ordinal) || r.Action is not (EventRequest.IndustrySave or EventRequest.IndustryDelete or EventRequest.IndustryPhase
			or EventRequest.IndustryJoin or EventRequest.IndustryLeave or EventRequest.IndustryAddTeam or EventRequest.IndustryTeam or EventRequest.IndustryLog
			or EventRequest.IndustryDeleteRun or EventRequest.IndustryReview or EventRequest.IndustryShot or EventRequest.IndustryStaff)) return null;
		static EventReply Fail(string error) => new() { Ok = false, Error = error };
		EventReply Done(string detail, IndustryEvent? ev) { IndustryChanged(ev); return new EventReply { Ok = true, Detail = detail, EventId = ev?.Id }; }

		if (r.Action == EventRequest.IndustrySave) return IndustrySave(racer, r, Fail, Done);
		if (r.Action == EventRequest.IndustryJoin) return IndustryJoin(racer, r, outbound, Fail, Done);

		var ev = _industry.Find(r.EventId);
		if (ev == null) return Fail("that Industry event isn't on this server any more");
		bool staff = IsIndustryStaff(ev, racer);
		switch (r.Action)
		{
			case EventRequest.IndustryDelete:
				if (!staff) return Fail("only the event's staff can delete it");
				if (ev.Phase is IndustryPhases.Running or IndustryPhases.Closed) return Fail("close the event and publish its results first (or delete it before the start)");
				_industry.Remove(ev);
				_log.LogInformation("industry event {Code} {Name} deleted by {By}", ev.Code, ev.Name, racer.DisplayName);
				return Done($"'{ev.Name}' deleted.", null);

			case EventRequest.IndustryPhase:
			{
				if (!staff) return Fail("only the event's staff can do that");
				var problem = IndustryMove(ev, r.Status, racer.DisplayName, outbound);
				return problem != null ? Fail(problem) : Done($"{ev.Code} · {IndustryPhases.Label(ev.Phase)}", ev);
			}

			case EventRequest.IndustryLeave:
			{
				var team = TeamOfMember(ev, racer.Uuid);
				if (team == null) return Fail("you're not in this event");
				if (team.CaptainUuid != racer.Uuid) return Fail("only your captain can take the team out");
				if (ev.Phase is not (IndustryPhases.Setup or IndustryPhases.Registration)) return Fail("registration has closed - ask the event's staff");
				ev.Teams.Remove(team);
				ev.Runs.RemoveAll(x => x.TeamId == team.Id);
				_industry.Save();
				return Done($"'{team.Name}' is out of {ev.Code}.", ev);
			}

			case EventRequest.IndustryAddTeam:
			{
				if (!staff) return Fail("only the event's staff can add teams");
				if (ev.Phase == IndustryPhases.Final) return Fail("results are final");
				var name = EventNames.Clean(r.Name, 2, 40);
				if (name == null) return Fail("give the team a name (2-40 characters)");
				if (ev.Teams.Any(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase))) return Fail("a team with that name is already in");
				if (ev.Teams.Count >= IndustryStore.MaxTeams) return Fail("the event is full");
				int size = Math.Clamp(r.Count ?? 1, 1, ev.Rules.MaxTeam);
				ev.Teams.Add(new IndustryTeam { Id = Guid.NewGuid().ToString("N")[..10], Name = name, Size = size, ByStaff = true, RegisteredUtc = Now });
				_industry.Save();
				return Done($"'{name}' added ({IndustryTables.TeamSize(size)}). Staff log its runs.", ev);
			}

			case EventRequest.IndustryTeam:
			{
				if (!staff) return Fail("only the event's staff can change teams");
				var team = ev.Teams.FirstOrDefault(t => t.Id == r.TeamId);
				if (team == null) return Fail("no such team");
				if (ev.Phase == IndustryPhases.Final) return Fail("results are final");
				if (r.Mode == "checkin") { team.CheckedIn = r.On != false; _industry.Save(); return Done($"{team.Name}: {(team.CheckedIn ? "checked in" : "not checked in")}.", ev); }
				if (r.Mode == "remove")
				{
					ev.Teams.Remove(team);
					foreach (var run in ev.Runs.Where(x => x.TeamId == team.Id)) _industry.DeleteShot(ev.Id, run.Id);
					ev.Runs.RemoveAll(x => x.TeamId == team.Id);
					_industry.Save();
					return Done($"'{team.Name}' removed with its runs.", ev);
				}
				if (r.Mode == "size")
				{
					team.Size = Math.Clamp(r.Count ?? team.Size, 1, ev.Rules.MaxTeam);
					_industry.Save();
					return Done($"{team.Name} is {IndustryTables.TeamSize(team.Size)}.", ev);
				}
				team.Disqualified = r.On == true ? (ClipOrNull(r.Note, 200) ?? "disqualified by staff") : null;
				_industry.Save();
				_log.LogInformation("industry {Code}: {Team} {What} by {By}", ev.Code, team.Name, team.Disqualified != null ? "disqualified" : "reinstated", racer.DisplayName);
				return Done(team.Disqualified != null ? $"{team.Name} disqualified: {team.Disqualified}" : $"{team.Name} reinstated.", ev);
			}

			case EventRequest.IndustryLog:
				return IndustryLog(ev, racer, staff, r, Fail, Done);

			case EventRequest.IndustryDeleteRun:
			{
				var run = ev.Runs.FirstOrDefault(x => x.Id == r.RunId);
				if (run == null) return Fail("no such run");
				var mine = TeamOfMember(ev, racer.Uuid);
				if (!staff && (mine == null || mine.Id != run.TeamId)) return Fail("that's another team's run");
				if (!staff && (run.State != IndustryRunStates.Pending || ev.Phase != IndustryPhases.Running)) return Fail("staff have reviewed it (or the event closed) - ask them to change it");
				if (ev.Phase == IndustryPhases.Final) return Fail("results are final");
				ev.Runs.Remove(run);
				_industry.DeleteShot(ev.Id, run.Id);
				_industry.Save();
				return Done($"Run #{run.Number} deleted.", ev);
			}

			case EventRequest.IndustryReview:
			{
				if (!staff) return Fail("only the event's staff review runs");
				if (ev.Phase == IndustryPhases.Final) return Fail("results are final");
				var run = ev.Runs.FirstOrDefault(x => x.Id == r.RunId);
				if (run == null) return Fail("no such run");
				run.State = r.Mode == "pending" ? IndustryRunStates.Pending : r.On == true ? IndustryRunStates.Accepted : IndustryRunStates.Rejected;
				run.Reason = run.State == IndustryRunStates.Rejected ? (ClipOrNull(r.Note, 200) ?? "rejected by staff") : null;
				run.ReviewedBy = run.State == IndustryRunStates.Pending ? null : racer.DisplayName;
				run.ReviewedUtc = run.State == IndustryRunStates.Pending ? null : Now;
				_industry.Save();
				var team = ev.Teams.FirstOrDefault(t => t.Id == run.TeamId);
				if (team != null && run.State == IndustryRunStates.Rejected)
					foreach (var who in team.Members.Select(m => m.Uuid).Where(_online.ContainsKey))
						outbound.AddRange(Notice(who, "inrej-" + run.Id, $"{ev.Code}: run #{run.Number} was rejected - {run.Reason}", Now));
				return Done($"Run #{run.Number} ({team?.Name}): {run.State}.", ev);
			}

			case EventRequest.IndustryShot:
			{
				var run = ev.Runs.FirstOrDefault(x => x.Id == r.RunId);
				if (run == null) return Fail("no such run");
				var mine = TeamOfMember(ev, racer.Uuid);
				bool own = mine != null && mine.Id == run.TeamId;
				bool upload = r.Mode != "view";
				if (!staff && !own) return Fail("that's another team's run");
				if (upload && ev.Phase == IndustryPhases.Final) return Fail("results are final");
				if (upload && !staff && ev.Phase is not (IndustryPhases.Running or IndustryPhases.Closed)) return Fail("the event isn't running");
				if (!upload && _industry.ShotPath(ev.Id, run.Id) == null) return Fail("no screenshot for that run yet");
				foreach (var old in _shotTokens.Where(t => t.Value.Expires < Now).Select(t => t.Key).ToList()) _shotTokens.Remove(old);
				var token = Secret(16);
				_shotTokens[token] = (ev.Id, run.Id, upload, Now.AddMinutes(10));
				return new EventReply { Ok = true, Key = token, EventId = ev.Id, RunId = run.Id, Detail = upload ? "upload link ready" : "view link ready" };
			}

			case EventRequest.IndustryStaff:
			{
				if (!(racer.Owner || racer.LeadCoordinator || ev.CoordinatorUuid == racer.Uuid)) return Fail("only the event's coordinator, a lead or the owner can add staff");
				var who = _racers.Find(r.Uuid);
				if (who == null || !who.Coordinator) return Fail("staff must be coordinators on this server");
				if (r.On == false) ev.Staff.Remove(who.Uuid);
				else if (!ev.Staff.Contains(who.Uuid)) ev.Staff.Add(who.Uuid);
				_industry.Save();
				_deskSent.Remove(who.Uuid);
				return Done($"{who.DisplayName} {(r.On == false ? "is no longer" : "is now")} staff on {ev.Code}.", ev);
			}
		}
		return Fail("unknown Industry action");
	}

	private EventReply IndustrySave(Racers.Racer racer, EventRequest r, Func<string, EventReply> Fail, Func<string, IndustryEvent?, EventReply> Done)
	{
		var draft = r.Industry;
		if (draft == null) return Fail("nothing to save");
		IndustryEvent? ev = string.IsNullOrEmpty(r.EventId) ? null : _industry.Find(r.EventId);
		if (ev == null && !string.IsNullOrEmpty(r.EventId)) return Fail("that Industry event isn't on this server any more");
		if (ev == null && !racer.Coordinator) return Fail("unlock Race Control with a coordinator key first");
		if (ev != null && !IsIndustryStaff(ev, racer)) return Fail("only the event's staff can change it");
		if (ev != null && ev.Phase == IndustryPhases.Final) return Fail("results are final");
		var name = EventNames.Clean(draft.Name, 2, 60);
		if (name == null) return Fail("give the event a name (2-60 characters)");
		var code = Clip(draft.Code, 24).Replace(' ', '_').ToUpperInvariant();
		if (code.Length < 2) return Fail("give the event a code, e.g. SS_001");
		var rules = draft.Rules ?? new IndustryRules();
		rules.Require ??= new();
		rules.Bonuses ??= new();
		rules.Ships = (rules.Ships ?? new()).Select(s => Clip(s, 40)).Where(s => s.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Take(30).ToList();
		rules.RequireText = ClipOrNull(rules.RequireText, 120);
		foreach (var b in rules.Bonuses) { b.Label = Clip(b.Label, 60); b.When ??= new(); }
		if (rules.Problem() is { } bad) return Fail(bad);
		if (ev != null && ev.Phase is IndustryPhases.Running or IndustryPhases.Closed && (rules.Kind != ev.Rules.Kind || rules.Format != ev.Rules.Format))
			return Fail("the event has started - its kind and format can't change now");
		double hours = Math.Clamp(draft.Hours, 0.25, 72);
		if (ev != null && ev.Teams.Any(t => t.Size > rules.MaxTeam)) return Fail("some teams are bigger than that - remove or resize them first");
		bool fresh = ev == null;
		if (ev == null)
		{
			if (_industry.All.Count(e => e.CoordinatorUuid == racer.Uuid && e.Phase != IndustryPhases.Final) >= MaxEventsPerCoordinator) return Fail($"you already run {MaxEventsPerCoordinator} events - finish or delete one");
			string key;
			do key = PartyKeys.New(); while (_industry.All.Any(e => e.Key == key));
			ev = new IndustryEvent { Id = Guid.NewGuid().ToString("N")[..12], Key = key, CoordinatorUuid = racer.Uuid, CoordinatorName = racer.DisplayName, CreatedUtc = Now };
		}
		ev.Name = name;
		ev.Code = code;
		ev.Theme = ClipOrNull(draft.Theme, 80);
		ev.Brief = ClipOrNull(draft.Brief?.Replace("\r", ""), 3000);
		ev.Prize = ClipOrNull(draft.Prize, 120);
		ev.SeriesId = ClipOrNull(draft.SeriesId, 40);
		ev.StartsUtc = draft.StartsUtc == default ? Now.AddDays(1) : DateTime.SpecifyKind(draft.StartsUtc, DateTimeKind.Utc);
		ev.Hours = hours;
		ev.StagingMinutes = Math.Clamp(draft.StagingMinutes, 0, 240);
		ev.Rules = rules;
		ev.PanelRules = EventPanels.CleanRules(draft.PanelRules) is { Count: > 0 } panelRules ? panelRules : null;
		if (ev.Phase == IndustryPhases.Running && ev.StartedUtc is { } started) ev.ClosesUtc = started.AddHours(hours);
		Rescore(ev);
		if (fresh) _industry.Add(ev); else _industry.Save();
		_log.LogInformation("industry event {Code} {Name} {What} by {By}", ev.Code, ev.Name, fresh ? "made" : "saved", racer.DisplayName);
		return Done(fresh ? $"'{ev.Name}' made. Key {IndustryEvent.ShowKey(ev.Key)} - open registration when you're ready." : "Saved.", ev);
	}

	private EventReply IndustryJoin(Racers.Racer racer, EventRequest r, List<Outbound> outbound, Func<string, EventReply> Fail, Func<string, IndustryEvent?, EventReply> Done)
	{
		var ev = _industry.ByKey(r.Key);
		if (ev == null) return Fail("no Industry event has that key (IN-XXXX-XXXX) - check it with the event's staff");
		if (ev.Phase != IndustryPhases.Registration) return Fail(ev.Phase == IndustryPhases.Setup ? "registration isn't open yet" : "registration has closed - ask the event's staff");
		var already = TeamOfMember(ev, racer.Uuid);
		if (already != null && already.CaptainUuid != racer.Uuid) return Fail($"you're already flying for '{already.Name}' - your captain registers the team");
		string name;
		var members = new List<IndustryMember>();
		if (string.IsNullOrEmpty(r.TeamId))
		{
			name = racer.DisplayName;
			members.Add(new IndustryMember { Uuid = racer.Uuid, Name = racer.DisplayName });
		}
		else
		{
			var team = _teams.Find(r.TeamId);
			if (team == null || !team.Has(racer.Uuid)) return Fail("that isn't one of your teams");
			if (team.CaptainUuid != racer.Uuid) return Fail("only the team's captain registers it");
			name = team.Name;
			var chosen = (r.Members ?? team.Everyone().ToList()).Distinct().Where(team.Has).ToList();
			if (!chosen.Contains(racer.Uuid)) chosen.Insert(0, racer.Uuid);
			if (chosen.Count > ev.Rules.MaxTeam) return Fail($"at most {ev.Rules.MaxTeam} pilots per team - pick who flies");
			foreach (var uuid in chosen)
			{
				var other = TeamOfMember(ev, uuid);
				if (other != null && other != already) return Fail($"{Name(uuid)} is already flying for '{other.Name}'");
				members.Add(new IndustryMember { Uuid = uuid, Name = _racers.Find(uuid)?.DisplayName ?? Name(uuid) });
			}
		}
		if (ev.Teams.Any(t => t != already && string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase))) return Fail($"a team called '{name}' is already in - rename yours (Account ▸ Teams)");
		if (already == null && ev.Teams.Count >= IndustryStore.MaxTeams) return Fail("the event is full");
		var entry = already ?? new IndustryTeam { Id = Guid.NewGuid().ToString("N")[..10], RegisteredUtc = Now };
		entry.Name = name;
		entry.CaptainUuid = racer.Uuid;
		entry.Members = members;
		entry.Size = members.Count;
		if (already == null) ev.Teams.Add(entry);
		_industry.Save();
		foreach (var m in members.Where(m => m.Uuid != racer.Uuid))
		{
			_deskSent.Remove(m.Uuid);
			if (_online.ContainsKey(m.Uuid)) outbound.AddRange(Notice(m.Uuid, "injoin-" + ev.Id, $"{racer.DisplayName} registered you for {ev.Code} {ev.Name} with '{name}' - see Race ▸ Industry", Now));
		}
		_log.LogInformation("industry {Code}: {Team} registered ({Size}) by {By}", ev.Code, name, members.Count, racer.DisplayName);
		return Done($"'{name}' is in {ev.Code} {ev.Name} as {IndustryTables.TeamSize(entry.Size)}" + (ev.Rules.TeamMultiplier ? $" (×{IndustryTables.TeamWeight(entry.Size):0.0})" : "") + ". Team size is now locked.", ev);
	}

	private EventReply IndustryLog(IndustryEvent ev, Racers.Racer racer, bool staff, EventRequest r, Func<string, EventReply> Fail, Func<string, IndustryEvent?, EventReply> Done)
	{
		var input = r.Run;
		if (input == null) return Fail("nothing to log");
		IndustryTeam? team = staff && !string.IsNullOrEmpty(r.TeamId) ? ev.Teams.FirstOrDefault(t => t.Id == r.TeamId) : TeamOfMember(ev, racer.Uuid);
		if (team == null) return Fail(staff ? "pick the team the run is for" : "you're not in this event - register your team first");
		if (team.Disqualified != null) return Fail("the team is disqualified");
		if (ev.Phase == IndustryPhases.Final) return Fail("results are final");
		if (!staff && ev.Phase != IndustryPhases.Running) return Fail(ev.Phase == IndustryPhases.Closed ? "the event has closed - no late submissions" : "the clock hasn't started yet");
		if (!staff && ev.ClosesUtc is { } closes && Now > closes) return Fail("the event has closed - no late submissions");
		if (ev.Runs.Count(x => x.TeamId == team.Id) >= IndustryStore.MaxRunsPerTeam) return Fail("that's the most runs a team can log");
		var run = new IndustryRun
		{
			Id = Guid.NewGuid().ToString("N")[..12],
			TeamId = team.Id,
			Number = ev.Runs.Where(x => x.TeamId == team.Id).Select(x => x.Number).DefaultIfEmpty(0).Max() + 1,
			ByUuid = racer.Uuid,
			ByName = racer.DisplayName + (staff && TeamOfMember(ev, racer.Uuid) != team ? " (staff)" : ""),
			LoggedUtc = Now,
			Ship = ClipOrNull(input.Ship, 60),
			Location = ClipOrNull(input.Location, 80),
			Note = ClipOrNull(input.Note, 200),
			Mission = ClipOrNull(input.Mission, 40),
			Wreck = ClipOrNull(input.Wreck, 20),
			SalvageType = ClipOrNull(input.SalvageType, 30),
			Material = ClipOrNull(input.Material, 30),
			Contract = ClipOrNull(input.Contract, 80),
			Contractor = ClipOrNull(input.Contractor, 40),
			Rank = ClipOrNull(input.Rank, 20),
			Distance = ClipOrNull(input.Distance, 20),
			Size = ClipOrNull(input.Size, 20),
			From = ClipOrNull(input.From, 60),
			FromSystem = ClipOrNull(input.FromSystem, 20),
			To = ClipOrNull(input.To, 60),
			ToSystem = ClipOrNull(input.ToSystem, 20),
			Method = ClipOrNull(input.Method, 20),
			Ore = ClipOrNull(input.Ore, 30),
			Tier = ClipOrNull(input.Tier, 20),
			Quality = input.Quality is { } q ? Math.Clamp(q, 0, 1000) : null,
			Scu = double.IsFinite(input.Scu) ? Math.Round(Math.Clamp(input.Scu, 0, 1_000_000), 3) : 0,
			ValueAuec = Math.Clamp(input.ValueAuec, 0, 100_000_000_000L)
		};
		(run.Score, run.NotCounted) = IndustryScoring.Score(ev.Rules, run);
		if (IndustryScoring.Missing(ev.Rules, run) is { } gap) return Fail("fill in " + gap);
		ev.Runs.Add(run);
		_industry.Save();
		if (!ev.Rules.ScreenshotRequired) IndustryRunReady?.Invoke(ev, team, run, null);
		IndustryChanged(ev);
		string token = Secret(16);
		_shotTokens[token] = (ev.Id, run.Id, true, Now.AddMinutes(10));
		string counted = run.NotCounted != null ? $" - it won't count: {run.NotCounted}" : $" · {IndustryScoring.Show(run.Score)}";
		return new EventReply { Ok = true, EventId = ev.Id, RunId = run.Id, Key = token, Detail = $"Run #{run.Number} logged for {team.Name}{counted}." + (ev.Rules.ScreenshotRequired ? " Add its screenshot - no screenshot, no count." : "") };
	}

	/// <summary>Moves the event on; the problem, or null.</summary>
	private string? IndustryMove(IndustryEvent ev, string? to, string by, List<Outbound> outbound)
	{
		string from = ev.Phase;
		switch (to)
		{
			case "setup":
				if (from != IndustryPhases.Registration) return "only from registration";
				ev.Phase = IndustryPhases.Setup;
				break;
			case "registration":
				if (from is not (IndustryPhases.Setup or IndustryPhases.Staging)) return "registration opens from setup (or back from staging)";
				ev.Phase = IndustryPhases.Registration;
				break;
			case "staging":
				if (from is not (IndustryPhases.Setup or IndustryPhases.Registration)) return "staging comes before the start";
				if (ev.Teams.Count == 0) return "no teams yet";
				ev.Phase = IndustryPhases.Staging;
				IndustryTell(ev, $"{ev.Code} {ev.Name}: staging - sign-ups are closed. Get in voice and share your screen; the clock starts soon.", outbound);
				break;
			case "start":
				if (from is not (IndustryPhases.Staging or IndustryPhases.Registration)) return "start from staging";
				if (ev.Teams.Count == 0) return "no teams yet";
				ev.Phase = IndustryPhases.Running;
				ev.StartedUtc = Now;
				ev.ClosesUtc = Now.AddHours(ev.Hours);
				ev.ClosedUtc = null;
				IndustryTell(ev, $"{ev.Code} {ev.Name}: GO! The {ev.Hours:0.#}-hour clock is running - log every run with its screenshot.", outbound);
				break;
			case "close":
				if (from != IndustryPhases.Running) return "the event isn't running";
				IndustryClose(ev, outbound);
				break;
			case "reopen":
				if (from != IndustryPhases.Closed) return "only a closed event reopens";
				ev.Phase = IndustryPhases.Running;
				if (ev.ClosesUtc is not { } c || c <= Now) ev.ClosesUtc = Now.AddMinutes(15);
				ev.ClosedUtc = null;
				break;
			case "final":
				if (from != IndustryPhases.Closed) return "close the event first";
				ev.Phase = IndustryPhases.Final;
				var top = IndustryScoring.Standings(ev).FirstOrDefault();
				IndustryTell(ev, $"{ev.Code} {ev.Name}: results are final" + (top != null ? $" - 1st {top.Team}" : "") + ".", outbound);
				break;
			default:
				return "unknown step";
		}
		_industry.Save();
		_log.LogInformation("industry {Code}: {From} → {To} by {By}", ev.Code, from, ev.Phase, by);
		return null;
	}

	private void IndustryClose(IndustryEvent ev, List<Outbound> outbound)
	{
		ev.Phase = IndustryPhases.Closed;
		ev.ClosedUtc = Now;
		IndustryTell(ev, $"{ev.Code} {ev.Name}: ⛔ closed - logging has stopped. Staff are checking the runs.", outbound);
	}

	/// <summary>Every team member online gets a notice.</summary>
	private void IndustryTell(IndustryEvent ev, string text, List<Outbound> outbound)
	{
		foreach (var uuid in ev.Teams.SelectMany(t => t.Members.Select(m => m.Uuid)).Distinct().Where(_online.ContainsKey))
			outbound.AddRange(Notice(uuid, "inphase-" + ev.Id + "-" + ev.Phase, text, Now));
	}

	/// <summary>The event's rules changed: every run is scored again.</summary>
	private static void Rescore(IndustryEvent ev)
	{
		foreach (var run in ev.Runs) (run.Score, run.NotCounted) = IndustryScoring.Score(ev.Rules, run);
	}

	/// <summary>Whoever sees the event gets a fresh desk.</summary>
	private void IndustryChanged(IndustryEvent? ev)
	{
		if (ev == null) { _deskSent.Clear(); return; }
		_deskSent.Remove(ev.CoordinatorUuid);
		foreach (var uuid in ev.Staff) _deskSent.Remove(uuid);
		foreach (var uuid in ev.Teams.SelectMany(t => t.Members.Select(m => m.Uuid))) _deskSent.Remove(uuid);
		foreach (var x in _racers.All.Where(x => x.LeadCoordinator || x.Owner)) _deskSent.Remove(x.Uuid);
	}

	/// <summary>Once a second (with the desk): closes events whose clock ran out.</summary>
	private void IndustryTick(List<Outbound> outbound)
	{
		foreach (var ev in _industry.All.Where(e => e.Phase == IndustryPhases.Running && e.ClosesUtc is { } c && Now >= c).ToList())
		{
			IndustryClose(ev, outbound);
			_industry.Save();
			IndustryChanged(ev);
			_log.LogInformation("industry {Code}: the clock ran out - closed", ev.Code);
		}
	}

	/// <summary>The Industry events this person sees on their desk.</summary>
	private List<IndustryView> IndustryFor(Racers.Racer racer)
	{
		var list = new List<IndustryView>();
		foreach (var ev in _industry.All)
		{
			bool recent = ev.Phase != IndustryPhases.Final || Now - (ev.ClosedUtc ?? ev.CreatedUtc) < TimeSpan.FromDays(14);
			if (!recent) continue;
			var standings = IndustryScoring.Standings(ev);
			if (IsIndustryStaff(ev, racer) && racer.Coordinator)
			{
				list.Add(new IndustryView { Event = ev, Standings = standings, Role = "staff", MyTeamId = TeamOfMember(ev, racer.Uuid)?.Id });
				continue;
			}
			var team = TeamOfMember(ev, racer.Uuid);
			if (team == null || ev.Phase == IndustryPhases.Setup) continue;
			list.Add(new IndustryView { Event = TeamCopy(ev, team), Standings = standings, Role = "team", MyTeamId = team.Id });
		}
		return list.OrderBy(v => v.Event.Phase == IndustryPhases.Final).ThenBy(v => v.Event.StartsUtc).ToList();
	}

	/// <summary>What a team sees: the event, every team's name and size (not their accounts), and only its own runs.</summary>
	private static IndustryEvent TeamCopy(IndustryEvent ev, IndustryTeam mine) => new()
	{
		Id = ev.Id, Key = ev.Key, Code = ev.Code, Name = ev.Name, Theme = ev.Theme, Brief = ev.Brief, Prize = ev.Prize, StartsUtc = ev.StartsUtc,
		Hours = ev.Hours, StagingMinutes = ev.StagingMinutes, Phase = ev.Phase, StartedUtc = ev.StartedUtc, ClosesUtc = ev.ClosesUtc, ClosedUtc = ev.ClosedUtc,
		SeriesId = ev.SeriesId, Rules = ev.Rules, PanelRules = ev.PanelRules, CoordinatorName = ev.CoordinatorName, CreatedUtc = ev.CreatedUtc,
		Teams = ev.Teams.Select(t => t.Id == mine.Id ? t : new IndustryTeam { Id = t.Id, Name = t.Name, Size = t.Size, CheckedIn = t.CheckedIn, Disqualified = t.Disqualified, RegisteredUtc = t.RegisteredUtc }).ToList(),
		Runs = ev.Runs.Where(x => x.TeamId == mine.Id).ToList()
	};

	// ================================================================ screenshots (HTTP, with a one-time link from IndustryShot / IndustryLog)

	/// <summary>POST /api/industry-shot/{token}: a run's screenshot (PNG or JPEG). The problem, or null.</summary>
	public string? IndustryShotIn(string token, byte[] bytes)
	{
		IndustryEvent? ev;
		IndustryTeam? team;
		IndustryRun? run;
		string path;
		lock (_gate)
		{
			if (!_shotTokens.Remove(token, out var t) || !t.Upload || t.Expires < Now) return "that upload link has expired - log the screenshot again from the Industry panel";
			ev = _industry.Find(t.EventId);
			run = ev?.Runs.FirstOrDefault(x => x.Id == t.RunId);
			if (ev == null || run == null) return "that run isn't there any more";
			if (bytes.Length == 0 || bytes.Length > IndustryStore.MaxShotBytes) return $"screenshots up to {IndustryStore.MaxShotBytes / 1024 / 1024} MB";
			var ext = IndustryStore.KindOf(bytes);
			if (ext == null) return "send a PNG or JPEG screenshot";
			try { path = _industry.SaveShot(ev.Id, run.Id, bytes, ext); }
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return "the server couldn't keep it: " + ex.Message; }
			bool first = !run.Shot;
			run.Shot = true;
			run.ShotUtc = Now;
			_industry.Save();
			IndustryChanged(ev);
			team = ev.Teams.FirstOrDefault(x => x.Id == run.TeamId);
			if (!first) team = null; // posted once, with the first screenshot
		}
		if (team != null) IndustryRunReady?.Invoke(ev, team, run, path);
		return null;
	}

	/// <summary>GET /api/industry-shot/{token}: the screenshot and its type, or null.</summary>
	public (byte[] Bytes, string Type)? IndustryShotOut(string token)
	{
		lock (_gate)
		{
			if (!_shotTokens.Remove(token, out var t) || t.Upload || t.Expires < Now) return null;
			var path = _industry.ShotPath(t.EventId, t.RunId);
			if (path == null) return null;
			try { return (File.ReadAllBytes(path), path.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "image/jpeg"); }
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
		}
	}

	/// <summary>GET /api/industry: public standings of events that are live or done (no accounts, no runs).</summary>
	public object IndustryPublic()
	{
		lock (_gate)
			return _industry.All.Where(e => e.Phase is not (IndustryPhases.Setup))
				.OrderByDescending(e => e.StartsUtc)
				.Select(e => new
				{
					id = e.Id, code = e.Code, name = e.Name, theme = e.Theme, kind = e.Rules.Kind, format = e.Rules.Format, phase = e.Phase,
					startsUtc = e.StartsUtc, startedUtc = e.StartedUtc, closesUtc = e.ClosesUtc, prize = e.Prize, seriesId = e.SeriesId,
					formula = e.Rules.Formula(),
					standings = IndustryScoring.Standings(e).Select(s => new { place = s.Place, team = s.Team, size = s.Size, multiplier = s.Multiplier, runs = s.Runs, scu = s.Scu, final = s.Final, points = s.Points, reachedUtc = s.ReachedUtc, disqualified = s.Disqualified })
				}).ToList();
	}
}
