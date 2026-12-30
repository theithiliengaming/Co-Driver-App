using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Uplink.Protocol;

/// <summary>Short keys read out or pasted between people: no 0, 1, O, I or L, grouped in fours behind a prefix.</summary>
public static class ShortKeys
{
	public static string New(int length)
	{
		var chars = new char[length];
		for (int i = 0; i < length; i++) chars[i] = PartyKeys.Alphabet[RandomNumberGenerator.GetInt32(PartyKeys.Alphabet.Length)];
		return new string(chars);
	}

	/// <summary>The bare key from what someone typed (any case, spaces or dashes, with or without the prefix), or null.</summary>
	public static string? Normalise(string? text, string prefix, int length)
	{
		if (string.IsNullOrWhiteSpace(text)) return null;
		var s = new StringBuilder();
		foreach (char c in text.Trim().ToUpperInvariant())
			if (char.IsAsciiLetterOrDigit(c)) s.Append(c);
		var key = s.ToString();
		if (key.StartsWith(prefix, StringComparison.Ordinal) && key.Length == length + prefix.Length) key = key[prefix.Length..];
		return key.Length == length && key.All(c => PartyKeys.Alphabet.Contains(c)) ? key : null;
	}

	public static string Format(string key, string prefix)
	{
		var groups = Enumerable.Range(0, (key.Length + 3) / 4).Select(i => key.Substring(i * 4, Math.Min(4, key.Length - i * 4)));
		return prefix + "-" + string.Join("-", groups);
	}
}

/// <summary>An event's key, handed to its drivers: EV-XXXX-XXXX.</summary>
public static class EventKeys
{
	public const string Prefix = "EV";
	public const int Length = 8;
	public static string New() => ShortKeys.New(Length);
	public static string? Normalise(string? text) => ShortKeys.Normalise(text, Prefix, Length);
	public static string Format(string key) => ShortKeys.Format(key, Prefix);
}

/// <summary>A one-time key that makes someone an event coordinator: CO-XXXX-XXXX-XXXX.</summary>
public static class CoordinatorKeys
{
	public const string Prefix = "CO";
	public const int Length = 12;
	public static string New() => ShortKeys.New(Length);
	public static string? Normalise(string? text) => ShortKeys.Normalise(text, Prefix, Length);
	public static string Format(string key) => ShortKeys.Format(key, Prefix);
}

public static class EventFormats
{
	/// <summary>One driver at a time, a gap apart, each timed from their own start (STANDBY for the next).</summary>
	public const string Staggered = "staggered";
	/// <summary>Everyone starts together on one countdown.</summary>
	public const string Together = "together";
	/// <summary>Heats: one heat (a group of drivers) starts together, then the next heat a gap later (STANDBY for the next).</summary>
	public const string Heats = "heats";

	public static string Normalise(string? text) =>
		string.Equals(text, Together, StringComparison.OrdinalIgnoreCase) ? Together
		: string.Equals(text, Heats, StringComparison.OrdinalIgnoreCase) ? Heats
		: Staggered;
}

/// <summary>When each driver's clock starts and how their run ends (event settings, ground and flight).</summary>
public static class EventClock
{
	/// <summary>Clock starts at 3·2·1 GO.</summary>
	public const int StartAtGo = -1;
	/// <summary>The run ends passing the finish gate.</summary>
	public const string EndGate = "gate";
	/// <summary>Race control ends each run with a Finish button on the driver's line.</summary>
	public const string EndStaff = "staff";
	/// <summary>The driver ends their own run with a Finish button.</summary>
	public const string EndRacer = "racer";

	public static string Normalise(string? text) => text is EndStaff or EndRacer ? text : EndGate;
}

/// <summary>Where an event stands, as the coordinator sees it.</summary>
public static class EventPhases
{
	/// <summary>Being set up: course, names, key. Drivers can link.</summary>
	public const string Setup = "setup";
	/// <summary>Drivers have been asked to mark themselves ready.</summary>
	public const string ReadyCheck = "ready-check";
	/// <summary>Start Race was pressed: countdowns and starts are under way.</summary>
	public const string Started = "started";
	/// <summary>Stop Event was pressed, or everyone is done: nothing more is timed; End Event saves the results.</summary>
	public const string Stopped = "stopped";
	public const string Finished = "finished";
}

public static class CoursePointRoles
{
	/// <summary>Where drivers line up. Not timed: the clock starts at the start signal.</summary>
	public const string Start = "start";
	/// <summary>A locked checkpoint: drivers must pass through it, in order.</summary>
	public const string Checkpoint = "checkpoint";
	/// <summary>Shown to drivers as a guide, not required.</summary>
	public const string Pass = "pass";
	/// <summary>The finish line: the clock stops here.</summary>
	public const string Finish = "finish";

	public static readonly IReadOnlyList<string> All = new[] { Start, Checkpoint, Pass, Finish };

	public static string Normalise(string? role) =>
		All.FirstOrDefault(r => string.Equals(r, role?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? Pass;
}

public sealed class CoursePoint
{
	public string Name { get; set; } = "";
	public string Role { get; set; } = CoursePointRoles.Pass;
	/// <summary>Position local to the moon or planet, in km (as a map point).</summary>
	public double X { get; set; }
	public double Y { get; set; }
	public double Z { get; set; }
}

/// <summary>An event's course: a start, locked checkpoints and a finish on one moon or planet. The server makes it into a track.</summary>
public sealed class EventCourse
{
	public const int MaxPoints = 200;
	public const double MinGateM = 10;
	public const double MaxGateM = 5000;

	/// <summary>The body's frame and place, copied from the track the route was made on.</summary>
	public string Container { get; set; } = "";
	public int ContainerId { get; set; }
	public string Location { get; set; } = "";
	public double RangeKm { get; set; } = 320;
	/// <summary>How wide and tall each checkpoint and the finish are: a driver must pass within this.</summary>
	public double GateWidthM { get; set; } = 150;
	public double GateHeightM { get; set; } = 200;
	/// <summary>The route it came from, for the coordinator's own reference.</summary>
	public string RouteName { get; set; } = "";
	public List<CoursePoint> Points { get; set; } = new();

	public int Checkpoints => Points.Count(p => p.Role == CoursePointRoles.Checkpoint);

	/// <summary>What is wrong with the course, or null.</summary>
	public string? Problem()
	{
		if (string.IsNullOrWhiteSpace(Container) || string.IsNullOrWhiteSpace(Location)) return "the course has no moon or planet - make it from a route on a track";
		if (Points.Count < 2) return "a course needs at least a start and a finish";
		if (Points.Count > MaxPoints) return $"a course has at most {MaxPoints} points";
		if (Points.Any(p => !double.IsFinite(p.X) || !double.IsFinite(p.Y) || !double.IsFinite(p.Z) || Math.Sqrt(p.X * p.X + p.Y * p.Y + p.Z * p.Z) < 1)) return "a course point has no position";
		if (Points[^1].Role != CoursePointRoles.Finish) return "the last point is the finish";
		if (Points.Count(p => p.Role == CoursePointRoles.Finish) != 1) return "a course has one finish";
		if (Points.Count(p => p.Role == CoursePointRoles.Start) > 1) return "a course has one start";
		if (Points.Any(p => p.Role == CoursePointRoles.Start) && Points[0].Role != CoursePointRoles.Start) return "the start is the first point";
		if (!double.IsFinite(GateWidthM) || !double.IsFinite(GateHeightM) || GateWidthM < MinGateM || GateWidthM > MaxGateM || GateHeightM < MinGateM || GateHeightM > MaxGateM)
			return $"checkpoints are {MinGateM:0} to {MaxGateM:0} m wide and tall";
		return null;
	}
}

/// <summary>Something asked of the server's event desk: by coordinators (make and run events) or by a driver (link to one).</summary>
/// <summary>
/// The panels Co-Driver can draw on the game, by id, for an event's "panels on the game" list. An event hides the ones
/// it lists; with no list, a transponder event hides everything but the race panel, Rally Cards, the trip meter and the
/// heading tape (no route or position aids).
/// </summary>
public static class EventPanels
{
	public static readonly (string Id, string Name)[] All =
	{
		("hud", "Game HUD"),
		("overlay", "Game Overlay (markers over the game)"),
		("routebar", "Route bar (turn card, notes, position)"),
		("navmap", "Nav Map"),
		("racepanel", "Race panel (STANDBY, GO, clock)"),
		("rallycards", "Rally Cards"),
		("tripmeter", "Trip meter"),
		("heading", "Heading tape"),
		("flighthud", "Flight HUD (Co-Pilot: next gate, splits, ceiling and floor)"),
		("party", "Party status"),
		("team", "Team status"),
		("speedo", "Speedometer"),
		("telemetry", "Telemetry panels (game readouts)")
	};

	// ── Where a panel may be (v1.4.3): an event can allow a panel anywhere, only inside the app (not drawn over the game),
	// or not at all - per panel, or for all of a plugin's panels ("plugin:codriver"). The strictest rule in force wins.
	public const string Any = "any";
	public const string AppOnly = "app";
	public const string None = "none";
	public static readonly string[] Rules = { Any, AppOnly, None };

	public static string RuleLabel(string? rule) => rule switch { AppOnly => "In the App Only", None => "Not Allowed", _ => "Allowed Anywhere" };

	/// <summary>The panel an event rule covers: the route bar's parts go with the route bar, every telemetry panel with "telemetry".</summary>
	public static string Owner(string panelId) =>
		panelId is "position" or "notes" or "turn" ? "routebar" : panelId.StartsWith("tele-", StringComparison.Ordinal) ? "telemetry" : panelId;

	/// <summary>
	/// The plugin a panel belongs to (v2.0): Uplink's own race panels (route bar and position, Nav Map, Rally Cards, trip
	/// meter, speedometer, heading tape) are "uplink", so every event works with no plugin on; Co-Driver's extras are the
	/// route notes and Turn Arrow; Co-Pilot's is the Flight HUD; Dashes' is the Dash; a plugin file's panels are named
	/// tele-&lt;its id&gt;-... . A "plugin:codriver" rule from before v2.0 so covers fewer panels now: set the race panels one by one.
	/// </summary>
	public static string PluginOf(string panelId) => panelId switch
	{
		// v2.0.1 (owner, 27 Dec): the Nav Map, Rally Cards and the speedometer are Co-Driver's too.
		"notes" or "turn" or "navmap" or "rallycards" or "speedo" => "codriver",
		"flighthud" => "copilot",
		"tele-dash" => "dashes",
		_ when panelId.StartsWith("tele-", StringComparison.Ordinal) && panelId.IndexOf('-', 5) is > 5 and var dash => panelId[5..dash],
		_ => "uplink"
	};

	/// <summary>
	/// Every plugin that offers a panel: the Nav Map and the heading tape are one panel each, offered by both Co-Driver and
	/// Co-Pilot; the rest by one plugin.
	/// </summary>
	public static IReadOnlyList<string> PluginsOf(string panelId) => new[] { PluginOf(panelId) };

	public static readonly (string Id, string Name)[] Plugins = { ("uplink", "Interstellar Uplink"), ("codriver", "Co-Driver"), ("copilot", "Co-Pilot"), ("surveyor", "Surveyor"), ("dashes", "Dashes") };

	/// <summary>
	/// What an event allows for a panel: its rule for the panel, else for the panel's plugin, else allowed anywhere. The older
	/// hidden-panels list (and a transponder event's defaults when there are no rules at all) mean "not allowed".
	/// </summary>
	public static string RuleFor(Dictionary<string, string>? rules, List<string>? hidden, string mode, string panelId)
	{
		string owner = Owner(panelId);
		if (rules == null && Hidden(hidden, mode).Contains(owner)) return None;
		if (hidden != null && hidden.Contains(owner)) return None;
		if (rules == null) return Any;
		if (rules.TryGetValue(owner, out var r) && Rules.Contains(r)) return r;
		// A panel both plugins offer follows the strictest of their plugin-wide rules.
		string? byPlugin = null;
		foreach (string plugin in PluginsOf(panelId))
			if (rules.TryGetValue("plugin:" + plugin, out var pr) && Rules.Contains(pr)) byPlugin = byPlugin == null ? pr : Strictest(byPlugin, pr);
		return byPlugin ?? Any;
	}

	/// <summary>The stricter of two rules (none over app over any).</summary>
	public static string Strictest(string a, string b) => a == None || b == None ? None : a == AppOnly || b == AppOnly ? AppOnly : Any;

	/// <summary>Keeps known panels ("plugin:" ones too) and known rules.</summary>
	public static Dictionary<string, string> CleanRules(Dictionary<string, string>? rules)
	{
		var clean = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var (k, v) in rules ?? new())
			if ((All.Any(p => p.Id == k) || Plugins.Any(p => "plugin:" + p.Id == k)) && Rules.Contains(v) && clean.Count < 64) clean[k] = v;
		return clean;
	}

	public static readonly string[] TransponderHidden = { "hud", "overlay", "routebar", "navmap", "party", "team", "flighthud" };

	/// <summary>What an event hides: its own list, or the defaults for its mode.</summary>
	public static IReadOnlyCollection<string> Hidden(List<string>? list, string mode) =>
		list != null ? list : mode == EventModes.Transponder ? TransponderHidden : Array.Empty<string>();

	/// <summary>Keeps only known ids, once each.</summary>
	public static List<string> Clean(IEnumerable<string>? ids) =>
		(ids ?? Array.Empty<string>()).Where(id => All.Any(p => p.Id == id)).Distinct(StringComparer.Ordinal).ToList();
}

public sealed class EventRequest
{
	/// <summary>v2.0: the app's version ("2.0.0", or "dev"); v1.x apps send none. Checked against an event's minimum.</summary>
	public string? AppVersion { get; set; }

	// anyone
	/// <summary>Link to an event with its key and the name you gave the coordinator.</summary>
	public const string Link = "link";
	/// <summary>Become a coordinator with a coordinator key.</summary>
	public const string Claim = "claim";
	// coordinators
	public const string Save = "save";
	public const string Delete = "delete";
	public const string NewEventKey = "eventkey";
	public const string Unlink = "unlink";
	/// <summary>Ask every linked driver to mark themselves ready (their apps switch to the event).</summary>
	public const string RequestReady = "ready";
	/// <summary>Back to setup from the ready check.</summary>
	public const string BackToSetup = "setup";
	public const string Start = "start";
	public const string Finish = "finish";
	public const string Dnf = "dnf";
	public const string Penalty = "penalty";
	/// <summary>Owner or lead: add (On = true) or remove a coordinator as a marshal on this event.</summary>
	public const string Staff = "staff";
	/// <summary>Check each driver's recorded trail against the course (Reply.Checks).</summary>
	public const string Verify = "verify";
	/// <summary>A one-time download link for the event's files (Reply.Key = the token for GET /api/event-files/{token}).</summary>
	public const string Download = "download";
	/// <summary>Owner or lead, finished events: remove the event's log and trails from the server (results stay).</summary>
	public const string Prune = "prune";
	/// <summary>Anyone: the server's clock, to measure the round trip.</summary>
	public const string Ping = "ping";

	/// <summary>v2.1, staff: the server reads its tracks folder again (tracks added on the droplet) and sends everyone the list.</summary>
	public const string TracksReload = "tracks-reload";

	// v2.1: Community Tracks (claude/uplink-community-tracks.md).
	/// <summary>Staff: save a community track's settings (<see cref="Community"/>).</summary>
	public const string CommunitySave = "community-save";
	/// <summary>A racer picks a community track to race (<see cref="TrackId"/>): the pre-start steps begin.</summary>
	public const string CommunityPick = "community-pick";
	/// <summary>The app's word on its own steps (<see cref="StepsDone"/>: on foot, in a vehicle, ticked boxes).</summary>
	public const string CommunitySteps = "community-steps";
	/// <summary>Every step is met: the countdown begins, and the clock starts on go.</summary>
	public const string CommunityStart = "community-start";
	/// <summary>Stop the run (or leave the steps): nothing is kept.</summary>
	public const string CommunityStop = "community-stop";
	/// <summary>Follow a track (<see cref="TrackId"/>, or none for every track) for alerts on a new record; <see cref="On"/> false stops.</summary>
	public const string CommunityFollow = "community-follow";
	// lead coordinators
	/// <summary>Remove the log and trails of every finished event from the server (results stay).</summary>
	public const string PruneAll = "pruneall";
	/// <summary>A lead, while the server has no owner: become its owner (the highest admin).</summary>
	public const string TakeOwnership = "own";
	/// <summary>Lead or owner: stop an unused coordinator key working (Key = its id).</summary>
	public const string RevokeKey = "revokekey";
	/// <summary>Set (or change) your passphrase: Passphrase = the new one, OldPassphrase = the current one if set.</summary>
	public const string SetPassphrase = "passphrase";
	/// <summary>Owner: make someone a moderator (Lead = true) or staff (Lead = false).</summary>
	public const string SetRole = "role";
	/// <summary>
	/// Owner (v1.5.2): upgrade an existing racer's account to staff (Lead = false) or moderator (Lead = true), found by
	/// <see cref="Uuid"/> (their account ID) or <see cref="Name"/> (their RSI handle or display name). They get a key of
	/// their own at once and Race Control opens for them straight away (or on their next launch); no key to hand over.
	/// </summary>
	public const string Promote = "promote";
	/// <summary>Owner (v1.5.3): publish <see cref="News"/> to every racer's Home ▸ News (same id again replaces it).</summary>
	public const string NewsPost = "newspost";
	/// <summary>Owner: take a news post (<see cref="NewsId"/>) down.</summary>
	public const string NewsRemove = "newsremove";
	/// <summary>Owner: News ▸ Settings (<see cref="NewsSettings"/>).</summary>
	public const string NewsSetup = "newssettings";
	/// <summary>Owner (v1.5.4): link the news Discord channel (<see cref="NewsWebhook"/>), or unlink it when that is empty.</summary>
	public const string NewsDiscord = "newsdiscord";
	public const string MakeCoordinatorKey = "coordkey";
	public const string RemoveCoordinator = "uncoord";
	/// <summary>Pause the event: <see cref="Mode"/> "hold" (no more starts) or "freeze" (also stops the clocks: red flag).</summary>
	public const string Pause = "pause";
	/// <summary>Continue after a pause: a 10 s countdown, then clocks run and starts carry on.</summary>
	public const string Resume = "resume";
	/// <summary>Stop the event: nothing more is timed (anyone still racing is DNF, anyone not started DNS). End Event then saves the results.</summary>
	public const string Stop = "stop";
	/// <summary>Set how many of penalty type <see cref="Index"/> driver <see cref="Name"/> has (<see cref="Count"/>).</summary>
	public const string PenaltyCount = "pencount";
	/// <summary>Check one driver's run against the course (<see cref="Name"/>); the reply carries the check.</summary>
	public const string VerifyDriver = "verifydriver";
	/// <summary>Mark one driver's result as verified (<see cref="On"/> false takes it back).</summary>
	public const string Confirm = "confirm";
	/// <summary>A driver reports their status during the race (stuck, repairing...): logged with the time and place, see <see cref="RacerStatuses"/>.</summary>
	public const string Report = "report";
	/// <summary>Transponder events: a marshal marks a driver through a station (<see cref="Index"/>: 0-based checkpoint, the last is the finish; <see cref="On"/> false takes it back).</summary>
	public const string Mark = "mark";
	/// <summary>A driver ends their own run (events whose runs end by the driver's Finish button).</summary>
	public const string FinishMe = "finishme";
	/// <summary>A driver attaches a video of their run (<see cref="Note"/>: an https link, e.g. unlisted YouTube); event staff are told.</summary>
	public const string VideoLink = "videolink";
	/// <summary>Transponder events: the driver's Co-Driver reports whether r_DisplayInfo is showing over the game (<see cref="On"/>) and whether it is watching (<see cref="Watching"/>).</summary>
	public const string Watch = "watch";
	/// <summary>A driver says which Rally Cards deck they use (<see cref="Name"/>; empty clears it). Locked once they are ready.</summary>
	public const string Deck = "deck";
	/// <summary>
	/// Race control's feed check: whether r_DisplayInfo is seen on a driver's VDO.Ninja feed (<see cref="On"/>) and whether the
	/// check is running for them (<see cref="Watching"/>). Moves the same green / yellow / gray light as Co-Driver's own check.
	/// </summary>
	public const string FeedLight = "feedlight";
	/// <summary>Teams (Account ▸ Teams): make one (<see cref="Name"/>), join with its key, leave, remove a member (<see cref="Uuid"/>), new key, rename, disband.</summary>
	public const string TeamCreate = "teamcreate";
	public const string TeamJoin = "teamjoin";
	public const string TeamLeave = "teamleave";
	public const string TeamRemove = "teamremove";
	public const string TeamNewKey = "teamnewkey";
	public const string TeamRename = "teamrename";
	public const string TeamDisband = "teamdisband";
	/// <summary>A team event's rules by its event key (before registering): reply <see cref="EventReply.Rules"/>.</summary>
	public const string TeamLookup = "teamlookup";
	/// <summary>The captain registers their team for a team event: <see cref="Key"/> (event key), <see cref="TeamId"/>, <see cref="Seats"/>, <see cref="Class"/>.</summary>
	public const string TeamRegister = "teamregister";
	/// <summary>"I'm driving": a team member whose role may drive takes over the race vehicle.</summary>
	public const string TeamDrive = "teamdrive";
	/// <summary>Race control (staff, marshals) sets who is driving a team: <see cref="Name"/> (the team on the board) and <see cref="Uuid"/> (the member).</summary>
	public const string TeamSetDriver = "teamsetdriver";
	/// <summary>Race control re-seats a team (<see cref="Name"/>: the team on the list; <see cref="Seats"/>, <see cref="Class"/>), at any time before its start.</summary>
	public const string TeamStaffSeat = "teamstaffseat";
	/// <summary>Settings ▸ Support: ask Interstellar for help (<see cref="Status"/> = the topic, <see cref="Note"/> = what happened).</summary>
	public const string Support = "support";
	/// <summary>Moderators and the owner: mark a support request handled (<see cref="TicketId"/>).</summary>
	public const string SupportClose = "supportclose";
	/// <summary>
	/// Before the start: how a driver races (<see cref="Name"/>). <see cref="On"/> true: disconnected - no Co-Driver; they don't link,
	/// race control sets them ready when they confirm in voice and marks their checkpoints from their voice calls. False: connected (they link with the key).
	/// Owner, lead or a marshal.
	/// </summary>
	public const string Connection = "connection";
	/// <summary>
	/// Video review: set when driver <see cref="Name"/> passed station <see cref="Index"/> (0-based; the last is the finish), as race clock
	/// from their start in <see cref="Seconds"/>, with an optional reason in <see cref="Note"/>. Any driver, during or after the race.
	/// Hand-marked drivers (disconnected, or in a transponder event) may get a station that was never marked; Co-Driver-timed drivers only
	/// stations their gates logged. Owner, lead or a marshal; logged with the old and new time.
	/// </summary>
	public const string Adjust = "adjust";
	/// <summary>
	/// A disconnected driver (<see cref="Name"/>) confirmed ready in voice: race control marks them ready (<see cref="On"/> false takes it
	/// back). From the ready check until their start. Owner, lead or a marshal.
	/// </summary>
	public const string SetReady = "setready";

	// Registration (v1.5): racers sign up themselves while the event's registration window is open.
	/// <summary>Anyone: what registering for the event with this key (<see cref="Key"/>) asks for. The reply carries <see cref="EventReply.Registration"/>.</summary>
	public const string RegLookup = "reglookup";
	/// <summary>
	/// A racer registers on their own (<see cref="Key"/>, <see cref="Name"/>, <see cref="Class"/>) while registration is open, or changes
	/// their class (same key again). Teams register with <see cref="TeamRegister"/>.
	/// </summary>
	public const string Register = "register";
	/// <summary>A racer takes their registration back (<see cref="EventId"/>), or a captain their team's (<see cref="TeamId"/>), before the start.</summary>
	public const string Unregister = "unregister";
	/// <summary>Staff: open (<see cref="On"/> true) or close (false) the event's registration now.</summary>
	public const string RegistrationState = "regstate";

	// Industry events (Industry.cs): Race Control makes and runs them, teams log runs from the Industry panel.
	/// <summary>Staff: make or change an Industry event (<see cref="Industry"/>; <see cref="EventId"/> empty makes a new one).</summary>
	public const string IndustrySave = "insave";
	public const string IndustryDelete = "indelete";
	/// <summary>Staff: move the event on (<see cref="Status"/>: registration, staging, start, close, reopen, final, setup).</summary>
	public const string IndustryPhase = "inphase";
	/// <summary>A captain registers with the event key (<see cref="Key"/>): solo (<see cref="TeamId"/> empty) or one of their teams with the members who fly (<see cref="Members"/>).</summary>
	public const string IndustryJoin = "injoin";
	/// <summary>The captain takes the team out, before the start.</summary>
	public const string IndustryLeave = "inleave";
	/// <summary>Staff: add a team by name (<see cref="Name"/>, size <see cref="Count"/>) for pilots without Co-Driver - staff log their runs.</summary>
	public const string IndustryAddTeam = "inaddteam";
	/// <summary>Staff: remove a team (<see cref="TeamId"/>), or disqualify it (<see cref="On"/> true, reason <see cref="Note"/>; false clears it), or check it in (<see cref="Mode"/> "checkin").</summary>
	public const string IndustryTeam = "inteam";
	/// <summary>A team member (or staff, for <see cref="TeamId"/>) logs a run (<see cref="Run"/>). The reply's <see cref="EventReply.Key"/> uploads its screenshot.</summary>
	public const string IndustryLog = "inlog";
	/// <summary>Delete a run (<see cref="RunId"/>): its team while it's pending and the event is live, or staff.</summary>
	public const string IndustryDeleteRun = "indelrun";
	/// <summary>Staff: accept (<see cref="On"/> true) or reject (false, reason <see cref="Note"/>) a run; <see cref="Mode"/> "pending" puts it back.</summary>
	public const string IndustryReview = "inreview";
	/// <summary>A one-time link for a run's screenshot (<see cref="RunId"/>): <see cref="Mode"/> "upload" (its team, or staff) or "view" (staff, or its team).</summary>
	public const string IndustryShot = "inshot";
	/// <summary>Owner, lead or the event's coordinator: add (<see cref="On"/> true) or remove a coordinator (<see cref="Uuid"/>) as staff.</summary>
	public const string IndustryStaff = "instaff";

	public string RequestId { get; set; } = "";
	public string Action { get; set; } = "";
	public string? EventId { get; set; }
	public string? Key { get; set; }
	/// <summary>A name: the event's (save), yours (link, claim), or an entrant's (unlink, dnf, penalty).</summary>
	public string? Name { get; set; }
	/// <summary>Save: the drivers' names, in start order.</summary>
	public List<string>? Names { get; set; }
	public string? Format { get; set; }
	public int? GapSeconds { get; set; }
	public int? CountdownSeconds { get; set; }
	public bool? SeeEachOther { get; set; }
	public bool? PartyMarkers { get; set; }
	/// <summary>Save: the course (null keeps the one the event has).</summary>
	public EventCourse? Course { get; set; }
	public double? Seconds { get; set; }
	public string? Uuid { get; set; }
	/// <summary>Make a coordinator key that may itself make keys.</summary>
	public bool Lead { get; set; }
	/// <summary>Staff: add (true) or remove (false).</summary>
	public bool? On { get; set; }
	/// <summary>Sign-in (moderators and the owner) or the new passphrase.</summary>
	public string? Passphrase { get; set; }
	public string? OldPassphrase { get; set; }
	/// <summary>Save: the public feed's delay for stream-sniper protection, in seconds.</summary>
	public int? BroadcastDelaySeconds { get; set; }
	/// <summary>Pause: "hold" or "freeze".</summary>
	public string? Mode { get; set; }
	/// <summary>Penalty count: which penalty type (0-based).</summary>
	public int? Index { get; set; }
	/// <summary>Penalty count: how many.</summary>
	public int? Count { get; set; }
	/// <summary>Save: each driver's VDO.Ninja stream id, in the same order as <see cref="Names"/> (empty: keep or make one).</summary>
	public List<string?>? StreamIds { get; set; }
	/// <summary>Save: whether each driver races disconnected (no Co-Driver, marked from voice calls), in the same order as <see cref="Names"/> (null: keep each as it was).</summary>
	public List<bool>? Disconnected { get; set; }

	/// <summary>Report: which status (<see cref="RacerStatuses"/>) and an optional short note.</summary>
	public string? Status { get; set; }
	public string? Note { get; set; }

	/// <summary>SupportClose: which request.</summary>
	public string? TicketId { get; set; }

	/// <summary>Save: "full" or "transponder" (<see cref="EventModes"/>). Watch: whether Co-Driver's screen check is running.</summary>
	public string? EventMode { get; set; }
	/// <summary>Teams.</summary>
	public string? TeamId { get; set; }
	public List<TeamSeat>? Seats { get; set; }
	public string? Class { get; set; }
	/// <summary>Save: the event's team rules (null: not a team event; send with <see cref="TeamEvent"/> false to switch teams off).</summary>
	public TeamRules? Rules { get; set; }
	public bool? TeamEvent { get; set; }
	/// <summary>Save: whether Rally Cards may be used in this event.</summary>
	public bool? RallyCards { get; set; }
	/// <summary>Save: each driver's heat (1, 2, ...), in the same order as <see cref="Names"/> (heats events).</summary>
	public List<int>? HeatOf { get; set; }
	/// <summary>Save: the station (0-based) whose pass starts each driver's clock; <see cref="EventClock.StartAtGo"/> for GO.</summary>
	public int? ClockStartGate { get; set; }
	/// <summary>Save: how runs end (<see cref="EventClock"/>).</summary>
	public string? FinishBy { get; set; }
	/// <summary>Save: when captains can no longer enter or change their team (null: keep; <see cref="DateTime.MinValue"/>: until the start).</summary>
	public DateTime? RegistrationClosesUtc { get; set; }
	/// <summary>Save: the panels this event switches off on the drivers' screens (<see cref="EventPanels"/> ids).</summary>
	public List<string>? HiddenPanels { get; set; }
	/// <summary>Save: where each panel (or plugin, "plugin:id") may be during the event: any, app or none (<see cref="EventPanels"/>).</summary>
	public Dictionary<string, string>? PanelRules { get; set; }
	/// <summary>Save (v2.0): the oldest Interstellar Uplink that may enter ("2.0.0"; "" for none; null: keep).</summary>
	public string? MinUplink { get; set; }
	public bool? Watching { get; set; }
	/// <summary>Save: the event's penalty types (name and seconds each).</summary>
	public List<PenaltyType>? PenaltyTypes { get; set; }
	/// <summary>Industry: the event being saved.</summary>
	public IndustryEvent? Industry { get; set; }
	/// <summary>Industry: the run being logged.</summary>
	public IndustryRun? Run { get; set; }
	public string? RunId { get; set; }
	/// <summary>Industry join: the members of the captain's team who fly (account ids, the captain included).</summary>
	public List<string>? Members { get; set; }
	/// <summary>NewsPost: the post to publish.</summary>
	public Uplink.Protocol.NewsPost? News { get; set; }
	/// <summary>NewsRemove: the post to take down.</summary>
	public string? NewsId { get; set; }
	/// <summary>NewsSetup: the new settings.</summary>
	public Uplink.Protocol.NewsSettings? NewsSettings { get; set; }
	/// <summary>NewsDiscord: the channel's webhook link. Sent once, kept only on the server, never sent back to any app.</summary>
	public string? NewsWebhook { get; set; }
	/// <summary>Save: post in News by itself when this event's registration opens (if News ▸ Settings allows).</summary>
	public bool? AnnounceNews { get; set; }

	/// <summary>Save: the kind of event (<see cref="EventKinds"/>).</summary>
	public string? Kind { get; set; }
	/// <summary>Save: racers register themselves with the key while registration is open (false: only the drivers race control lists).</summary>
	public bool? SelfRegister { get; set; }
	/// <summary>Save: when registration opens (null: keep; <see cref="DateTime.MinValue"/>: open now).</summary>
	public DateTime? RegistrationOpensUtc { get; set; }
	/// <summary>Save: when registered racers can enter with the key, to get ready for the start (null: keep; <see cref="DateTime.MinValue"/>: any time).</summary>
	public DateTime? EntryOpensUtc { get; set; }
	/// <summary>Save: the classes a solo racer picks from when registering (team events use <see cref="TeamRules.Classes"/>).</summary>
	public List<string>? Classes { get; set; }

	/// <summary>v2.1: a community track's settings (community-save).</summary>
	public CommunityTrackSettings? Community { get; set; }

	/// <summary>v2.1: the community track (community-pick, community-follow).</summary>
	public Guid? TrackId { get; set; }

	/// <summary>v2.1: the pre-start steps the app says are done (indexes): on foot, in a vehicle, ticked boxes.</summary>
	public List<int>? StepsDone { get; set; }

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, PartyJson.Options);
	public static EventRequest? FromBytes(ReadOnlySpan<byte> bytes) => PartyJson.Read<EventRequest>(bytes);
}

public sealed class EventReply
{
	public string RequestId { get; set; } = "";
	public bool Ok { get; set; }
	public string? Error { get; set; }
	public string? Detail { get; set; }
	public string? EventId { get; set; }
	/// <summary>A coordinator key just made (shown once), or a download token.</summary>
	public string? Key { get; set; }
	public DateTime? ServerUtc { get; set; }
	/// <summary>Claim with a key that belongs to another account: that account's login for this PC (the app switches to it).</summary>
	public string? Pairing { get; set; }
	/// <summary>Verify: one check per linked driver.</summary>
	public List<DriverCheck>? Checks { get; set; }
	/// <summary>TeamLookup: the event's name and team rules.</summary>
	public TeamRules? Rules { get; set; }
	public string? EventName { get; set; }
	/// <summary>Industry log: the run just made.</summary>
	public string? RunId { get; set; }
	/// <summary>RegLookup: what the event asks of a racer registering.</summary>
	public RegistrationInfo? Registration { get; set; }

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, PartyJson.Options);
	public static EventReply? FromBytes(ReadOnlySpan<byte> bytes) => PartyJson.Read<EventReply>(bytes);
}

/// <summary>One driver on the coordinator's board.</summary>
/// <summary>One kind of time penalty an event hands out, e.g. "Pen.1" = 5 s.</summary>
public sealed class PenaltyType
{
	public string Name { get; set; } = "";
	public int Seconds { get; set; }

	/// <summary>The three an event starts with: 5 s, 30 s and 60 s.</summary>
	public static List<PenaltyType> Defaults() => new()
	{
		new PenaltyType { Name = "Pen.1", Seconds = 5 },
		new PenaltyType { Name = "Pen.2", Seconds = 30 },
		new PenaltyType { Name = "Pen.3", Seconds = 60 }
	};
}

public static class PauseModes
{
	/// <summary>No more starts; drivers already racing carry on.</summary>
	public const string Hold = "hold";
	/// <summary>Red flag: no more starts, and every running clock stops; drivers must stop where they are.</summary>
	public const string Freeze = "freeze";
}

public sealed class DeskEntrant
{
	/// <summary>Team events: everyone in the team (seated or not), for race control to re-seat.</summary>
	public List<TeamSeat> TeamMembers { get; set; } = new();
	/// <summary>The video of their run they sent (https link), and when.</summary>
	public string? VideoUrl { get; set; }
	public DateTime? VideoUtc { get; set; }
	/// <summary>Heats events: the driver's heat (1, 2, ...).</summary>
	public int Heat { get; set; } = 1;
	public string Name { get; set; } = "";
	public int Order { get; set; }
	public bool Linked { get; set; }
	public bool Online { get; set; }
	/// <summary>Entered, Ready, Racing, Finished, Withdrawn (DNF), DidNotStart...; "Unlinked" before they link.</summary>
	public string State { get; set; } = "Unlinked";
	/// <summary>Their start group's phase: Preparing, Armed, CountingDown, Running, Ended.</summary>
	public string? Phase { get; set; }
	public DateTime? StartUtc { get; set; }
	/// <summary>Staggered: the next driver to start.</summary>
	public bool Next { get; set; }
	public int Gates { get; set; }
	public int GateCount { get; set; }
	public long? ElapsedMs { get; set; }
	public long PenaltyMs { get; set; }
	public int? Position { get; set; }
	/// <summary>Their VDO.Ninja stream id (coordinators and marshals only).</summary>
	public string? StreamId { get; set; }
	/// <summary>How many of each of the event's penalty types they have (same order as <see cref="DeskEvent.PenaltyTypes"/>).</summary>
	public List<int> PenaltyCounts { get; set; } = new();
	/// <summary>A coordinator checked their run and confirmed it.</summary>
	public bool Verified { get; set; }
	public string? VerifiedBy { get; set; }
	/// <summary>Under a red flag: still moving (seen in the last few seconds).</summary>
	public bool Moving { get; set; }
	/// <summary>Under a red flag: how far they have moved since the freeze, in meters.</summary>
	public double? MovedM { get; set; }
	/// <summary>The driver's last status report (a <see cref="RacerStatuses"/> id) and when it was sent.</summary>
	public string? Report { get; set; }
	public DateTime? ReportUtc { get; set; }
	/// <summary>Transponder events: r_DisplayInfo seen over the driver's game now; whether their Co-Driver is watching; when it last said so.</summary>
	public bool DisplayInfo { get; set; }
	public bool Watching { get; set; }
	public DateTime? WatchUtc { get; set; }
	/// <summary>
	/// The DisplayInfo light (<see cref="WatchLights"/>): green, yellow (r_DisplayInfo showing) or gray (no signal), since when,
	/// and the total time spent yellow and gray so far. Null when the event has no check for this driver.
	/// </summary>
	public string? Light { get; set; }
	public DateTime? LightSinceUtc { get; set; }
	/// <summary>"co-driver" (the driver's own app) or "feed" (race control's check on their VDO.Ninja feed).</summary>
	public string? LightSource { get; set; }
	public long YellowMs { get; set; }
	public long GreyMs { get; set; }
	/// <summary>The Rally Cards deck the driver said they use (name only; race control never sees its cards).</summary>
	public string? DeckName { get; set; }
	/// <summary>Team events: the row is a team; its members with their roles, and who is driving.</summary>
	public bool Team { get; set; }
	public List<TeamSeat> Seats { get; set; } = new();
	public string? DriverName { get; set; }
	public string? Class { get; set; }
	/// <summary>Transponder events: which stations (0-based; the last is the finish) a marshal has marked, and who marked each.</summary>
	public List<int> Marked { get; set; } = new();
	public List<string> MarkedBy { get; set; } = new();
	/// <summary>Each marked station's split from the driver's start, in ms (same order as <see cref="Marked"/>; null if not known).</summary>
	public List<long?> MarkedMs { get; set; } = new();
	/// <summary>Races disconnected: no Co-Driver; race control sets them ready (voice confirmation) and marks their checkpoints from their voice calls.</summary>
	public bool Disconnected { get; set; }
	/// <summary>Every station's split from the driver's start, in ms, one per <see cref="DeskEvent.Stations"/> (null: not logged), however it was timed.</summary>
	public List<long?> StationMs { get; set; } = new();
	/// <summary>Stations whose time race control set by hand after video review, and who set each.</summary>
	public List<int> Adjusted { get; set; } = new();
	public List<string> AdjustedBy { get; set; } = new();
}

public sealed class DeskEvent
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string Key { get; set; } = "";
	public string Format { get; set; } = EventFormats.Staggered;
	public int GapSeconds { get; set; }
	public int CountdownSeconds { get; set; }
	public bool SeeEachOther { get; set; }
	public bool PartyMarkers { get; set; }
	public string Phase { get; set; } = EventPhases.Setup;
	public string Coordinator { get; set; } = "";
	public bool Mine { get; set; }
	public EventCourse? Course { get; set; }
	public string? TrackName { get; set; }
	public DateTime? FirstStartUtc { get; set; }
	public DateTime? LastStartUtc { get; set; }
	/// <summary>What this person may do here: owner, lead or marshal.</summary>
	public string Role { get; set; } = "owner";
	/// <summary>Marshals on this event.</summary>
	public List<DeskCoordinator> Staff { get; set; } = new();
	/// <summary>For the stream kit: real-time overlays and the driver cameras.</summary>
	public string? StreamKey { get; set; }
	public string? VdoPassword { get; set; }
	public int BroadcastDelaySeconds { get; set; }
	/// <summary>The newest lines of the event log, newest last.</summary>
	public List<EventLogLine> Log { get; set; } = new();
	/// <summary>Bytes of log and trails kept on the server for this event.</summary>
	public long FilesBytes { get; set; }
	public List<DeskEntrant> Entrants { get; set; } = new();
	/// <summary>The event's penalty types; each is a column on the board.</summary>
	/// <summary>"full" or "transponder" (<see cref="EventModes"/>).</summary>
	public string Mode { get; set; } = EventModes.Full;
	/// <summary>Rally Cards may be used (set per event; on by default).</summary>
	public bool RallyCards { get; set; } = true;
	/// <summary>Panels this event switches off (null: the defaults for its mode, <see cref="EventPanels"/>).</summary>
	public List<string>? HiddenPanels { get; set; }
	/// <summary>Where panels may be during the event (<see cref="EventPanels.RuleFor"/>).</summary>
	public Dictionary<string, string>? PanelRules { get; set; }
	/// <summary>v2.0: the oldest Interstellar Uplink that may enter (null: any).</summary>
	public string? MinUplink { get; set; }
	/// <summary>Team events: the rules (null for a solo event).</summary>
	/// <summary>The station whose pass starts each driver's clock (null: GO).</summary>
	public int? ClockStartGate { get; set; }
	/// <summary>How runs end (<see cref="EventClock"/>).</summary>
	public string FinishBy { get; set; } = EventClock.EndGate;
	/// <summary>Team events: when captains can no longer enter or change their team (null: until the start).</summary>
	public DateTime? RegistrationClosesUtc { get; set; }
	/// <summary>The kind of event (<see cref="EventKinds"/>).</summary>
	public string Kind { get; set; } = EventKinds.Rally;
	/// <summary>Racers register themselves with the key (<see cref="EventRequest.Register"/>).</summary>
	public bool SelfRegister { get; set; }
	public DateTime? RegistrationOpensUtc { get; set; }
	/// <summary>Race control closed registration by hand (open registration takes racers until this).</summary>
	public bool RegistrationClosed { get; set; }
	/// <summary>Whether the key registers racers right now.</summary>
	public bool RegistrationOpen { get; set; }
	public DateTime? EntryOpensUtc { get; set; }
	public List<string> Classes { get; set; } = new();
	/// <summary>Posts in News by itself when registration opens.</summary>
	public bool AnnounceNews { get; set; } = true;
	public TeamRules? TeamRules { get; set; }
	/// <summary>The course's stations in order (checkpoints, then the finish), for marshals marking drivers through (and the voice-call grid for disconnected drivers).</summary>
	public List<string> Stations { get; set; } = new();
	public List<PenaltyType> PenaltyTypes { get; set; } = new();
	/// <summary>Paused: "hold" or "freeze"; null when running normally.</summary>
	public string? Paused { get; set; }
	public DateTime? PausedUtc { get; set; }
	/// <summary>After Continue: when clocks run again and starts carry on.</summary>
	public DateTime? ResumeUtc { get; set; }

	public int LinkedCount => Entrants.Count(e => e.Linked);
	public int ReadyCount => Entrants.Count(e => e.State is "Ready" or "Racing" or "Finished");
}

public sealed class DeskCoordinator
{
	public string Uuid { get; set; } = "";
	public string Name { get; set; } = "";
	public bool Lead { get; set; }
	/// <summary>The server's owner: the highest admin, who can't be removed.</summary>
	public bool Owner { get; set; }
	public bool Online { get; set; }
	public DateTime? LastSeenUtc { get; set; }
	/// <summary>Moderators and the owner: whether they have set their passphrase.</summary>
	public bool HasPassphrase { get; set; }
}

/// <summary>A coordinator key that was handed out (the key itself is never kept, only its last four characters).</summary>
public sealed class DeskKey
{
	public string Id { get; set; } = "";
	public string Ends { get; set; } = "";
	public bool Lead { get; set; }
	public bool Owner { get; set; }
	public string MadeBy { get; set; } = "";
	public DateTime MadeUtc { get; set; }
	public string? UsedBy { get; set; }
	/// <summary>Whose key it is (account id), once used.</summary>
	public string? HolderUuid { get; set; }
	public DateTime? UsedUtc { get; set; }
	public bool Revoked { get; set; }
	public bool Expired { get; set; }
	/// <summary>Who an unused key was made for (a note from whoever made it).</summary>
	public string? Label { get; set; }
}

/// <summary>An event this driver is linked to.</summary>
/// <summary>The kinds of event Race Control makes (v1.5). The kind is picked first; it sets the fields that follow and the panels' defaults.</summary>
public static class EventKinds
{
	/// <summary>Rally or ground race: a course of gates driven on the ground.</summary>
	public const string Rally = "rally";
	/// <summary>Flight Course Race: Sprint.</summary>
	public const string FlightSprint = "flight-sprint";
	/// <summary>Flight Course Race: Pyromaniac.</summary>
	public const string FlightPyro = "flight-pyro";
	/// <summary>Ultra Marathon (Exo Terra Series).</summary>
	public const string Ultra = "ultra";
	/// <summary>Industry Series Event (made and run in the Industry editor, <see cref="IndustryEvent"/>).</summary>
	public const string Industry = "industry";

	public static readonly string[] All = { Rally, FlightSprint, FlightPyro, Ultra, Industry };

	public static string Normalise(string? kind) => All.FirstOrDefault(k => string.Equals(k, kind?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? Rally;

	public static string Label(string? kind) => Normalise(kind) switch
	{
		FlightSprint => "Flight Course Race · Sprint",
		FlightPyro => "Flight Course Race · Pyromaniac",
		Ultra => "Ultra Marathon · Exo Terra Series",
		Industry => "Industry Series Event",
		_ => "Rally / Ground Race"
	};

	/// <summary>Flight kinds fly a flight course; the others drive.</summary>
	public static bool Flies(string? kind) => Normalise(kind) is FlightSprint or FlightPyro;
}

/// <summary>Where an event's registration stands (<see cref="RegistrationInfo.State"/>).</summary>
public static class RegistrationStates
{
	/// <summary>The event doesn't take registrations: race control lists its drivers.</summary>
	public const string None = "none";
	public const string NotYet = "not-yet";
	public const string Open = "open";
	public const string Closed = "closed";
}

/// <summary>What registering for an event asks of a racer (the reply to <see cref="EventRequest.RegLookup"/>).</summary>
public sealed class RegistrationInfo
{
	public string EventId { get; set; } = "";
	public string EventName { get; set; } = "";
	public string Kind { get; set; } = EventKinds.Rally;
	public string Coordinator { get; set; } = "";
	/// <summary><see cref="RegistrationStates"/>.</summary>
	public string State { get; set; } = RegistrationStates.None;
	public DateTime? OpensUtc { get; set; }
	public DateTime? ClosesUtc { get; set; }
	/// <summary>When registered racers can enter with the key (null: any time).</summary>
	public DateTime? EntryOpensUtc { get; set; }
	/// <summary>Team events: the rules teams register by (null: solo).</summary>
	public TeamRules? TeamRules { get; set; }
	/// <summary>Solo events: the classes to pick from (none: no class).</summary>
	public List<string> Classes { get; set; } = new();
	/// <summary>Already registered: the name, class and team they registered with.</summary>
	public string? MyName { get; set; }
	public string? MyClass { get; set; }
	public string? MyTeamId { get; set; }
	public int Registered { get; set; }
	public int? MaxEntrants { get; set; }
}

/// <summary>One row of Home ▸ My Events.</summary>
public sealed class MyEvent
{
	public string EventId { get; set; } = "";
	public string EventName { get; set; } = "";
	public string Kind { get; set; } = EventKinds.Rally;
	public string Key { get; set; } = "";
	public string Coordinator { get; set; } = "";
	/// <summary>The name they registered (or entered) with.</summary>
	public string Name { get; set; } = "";
	public DateTime RegisteredUtc { get; set; }
	public string? Class { get; set; }
	/// <summary>Team events: the team, its seats, and whether this racer is its captain (who edits or withdraws it).</summary>
	public string? TeamId { get; set; }
	public string? TeamName { get; set; }
	public List<TeamSeat> Seats { get; set; } = new();
	public bool Captain { get; set; }
	/// <summary>Registered with the key (rather than listed by race control).</summary>
	public bool SelfRegistered { get; set; }
	/// <summary>Entered: linked to the event with the key and their name (ready to race).</summary>
	public bool Entered { get; set; }
	public string Phase { get; set; } = EventPhases.Setup;
	/// <summary><see cref="RegistrationStates"/>: a registration can be changed or deleted only while it is open.</summary>
	public string Registration { get; set; } = RegistrationStates.None;
	public DateTime? ClosesUtc { get; set; }
	public DateTime? EntryOpensUtc { get; set; }
	/// <summary>Finished: their place and time.</summary>
	public int? Position { get; set; }
	public long? ElapsedMs { get; set; }
}

public sealed class LinkedEvent
{
	public string EventId { get; set; } = "";
	public string EventName { get; set; } = "";
	public string Name { get; set; } = "";
	public string Format { get; set; } = EventFormats.Staggered;
	public string Phase { get; set; } = EventPhases.Setup;
	public int Order { get; set; }
	public int Of { get; set; }
	public string Coordinator { get; set; } = "";
	public DateTime? StartUtc { get; set; }
	/// <summary>"Send my game feed": this driver's VDO.Ninja publish link, if the event has a stream kit.</summary>
	public string? PushUrl { get; set; }
	/// <summary>This driver's last status report, as the server logged it.</summary>
	public string? Report { get; set; }
	public DateTime? ReportUtc { get; set; }
	/// <summary>"full" or "transponder": in a transponder event Co-Driver shows only STANDBY/GO and the clock, sends no positions, and marshals time the stations.</summary>
	public string Mode { get; set; } = EventModes.Full;
	/// <summary>Rally Cards may be used in this event (transponder events: the one aid allowed, if the coordinator allows it).</summary>
	public bool RallyCards { get; set; } = true;
	/// <summary>Panels this event switches off on this driver's screen (null: the defaults for its mode, <see cref="EventPanels"/>).</summary>
	public List<string>? HiddenPanels { get; set; }
	/// <summary>Where panels may be on this driver's screen during the event (<see cref="EventPanels.RuleFor"/>).</summary>
	public Dictionary<string, string>? PanelRules { get; set; }
	/// <summary>v2.0: the oldest Interstellar Uplink that may enter (null: any).</summary>
	public string? MinUplink { get; set; }
	/// <summary>The video of their run this driver sent (https link), if any.</summary>
	public string? VideoUrl { get; set; }
	/// <summary>Heats events: this driver's heat and how many heats there are (0 when not a heats event).</summary>
	public int Heat { get; set; }
	public int HeatCount { get; set; }
	/// <summary>Where the driver's clock starts (a station's name), or null: at GO.</summary>
	public string? ClockStartsAt { get; set; }
	/// <summary>How runs end (<see cref="EventClock"/>): the finish gate, race control's Finish button or the driver's own.</summary>
	public string FinishBy { get; set; } = EventClock.EndGate;
	/// <summary>This driver is marked ready (or past it): their Rally Cards deck is locked until the event is over.</summary>
	public bool Ready { get; set; }
	/// <summary>The Rally Cards deck this driver said they use (its name only).</summary>
	public string? DeckName { get; set; }
	/// <summary>Team events: the team's name, everyone's seat, who is driving now, my role and whether it may drive, the race class.</summary>
	public string? TeamName { get; set; }
	public List<TeamSeat> Seats { get; set; } = new();
	public string? DriverUuid { get; set; }
	public string? MyRole { get; set; }
	public bool MayDrive { get; set; }
	public string? Class { get; set; }
}

/// <summary>
/// How an event is timed. Full: Co-Driver reads the driver's position and times the gates.
/// Transponder: Co-Driver reads no position at all; it shows only STANDBY/GO and the race clock, watches the game window for
/// r_DisplayInfo (and tells race control if it shows), and marshals at the stations mark each driver through.
/// </summary>
/// <summary>
/// The DisplayInfo light marshals see per driver. Green: r_DisplayInfo not showing. Yellow: showing. Gray: no signal (Co-Driver not
/// connected or not checking, or the game window can't be seen). Every yellow and gray is logged with how long it lasted; nothing
/// is decided automatically.
/// </summary>
public static class WatchLights
{
	public const string Green = "green";
	public const string Yellow = "yellow";
	public const string Grey = "grey";

	/// <summary>What the light is from what the driver's Co-Driver last said, and when (gray after 60 s of silence).</summary>
	public static string Of(bool displayInfo, bool watching, DateTime? heardUtc, DateTime now) =>
		heardUtc is not { } heard || now - heard > TimeSpan.FromSeconds(60) || !watching ? Grey : displayInfo ? Yellow : Green;
}

public static class EventModes
{
	public const string Full = "full";
	public const string Transponder = "transponder";
}

/// <summary>What a driver can report during a race. Logged only: race control makes any ruling. The clock keeps running.</summary>
public static class RacerStatuses
{
	public const string Stuck = "stuck";
	public const string Destroyed = "destroyed";
	public const string Repair = "repair";
	public const string SwapVehicle = "swapvehicle";
	public const string SwapDriver = "swapdriver";
	public const string Racing = "racing";
	public const string Retiring = "retiring";

	public static readonly (string Id, string Label, string Board)[] All =
	{
		(Stuck, "Stuck / need help", "STUCK"),
		(Destroyed, "Vehicle destroyed", "DESTROYED"),
		(Repair, "Mechanical / repairing", "REPAIRING"),
		(SwapVehicle, "Swapping vehicle", "SWAPPING VEHICLE"),
		(SwapDriver, "Swapping driver", "SWAPPING DRIVER"),
		(Racing, "Back racing", "BACK RACING"),
		(Retiring, "Retiring", "RETIRING")
	};

	public static string? Label(string? id) => All.FirstOrDefault(x => x.Id == id).Label;
	public static string? Board(string? id) => All.FirstOrDefault(x => x.Id == id).Board;
}

/// <summary>One line of an event's log: who did what, when.</summary>
public sealed class EventLogLine
{
	public DateTime Utc { get; set; }
	public string Kind { get; set; } = "";
	public string Text { get; set; } = "";
	public string? Driver { get; set; }
	public string? By { get; set; }
}

/// <summary>One checkpoint in a driver's check.</summary>
public sealed class CheckpointCheck
{
	public string Name { get; set; } = "";
	/// <summary>The server timed them through it (the gate was crossed, in order).</summary>
	public bool Logged { get; set; }
	public long? SplitMs { get; set; }
	/// <summary>The closest their recorded trail came to the checkpoint's center, in meters (null: no trail).</summary>
	public double? ClosestM { get; set; }
}

/// <summary>A driver's recorded trail checked against the course.</summary>
public sealed class DriverCheck
{
	public string Name { get; set; } = "";
	/// <summary>"clean", "check" (something to look at) or "no data".</summary>
	public string Verdict { get; set; } = "no data";
	public string State { get; set; } = "";
	public List<CheckpointCheck> Checkpoints { get; set; } = new();
	public int Samples { get; set; }
	public double CoveredSeconds { get; set; }
	public double MaxGapSeconds { get; set; }
	/// <summary>Stretches of more than 10 s with no position.</summary>
	public int Gaps { get; set; }
	public double MaxSpeedKph { get; set; }
	/// <summary>Moves faster than the event allows between two positions (a teleport or a quantum jump).</summary>
	public int Jumps { get; set; }
	/// <summary>Farthest from the straight lines between course points, in km (roads curve: a guide, not a rule).</summary>
	public double MaxOffCourseKm { get; set; }
	public List<string> Notes { get; set; } = new();
}

/// <summary>A driver's own run, from the server: every checkpoint it has timed them through. Retained on racer/&lt;uuid&gt;/run.</summary>
public sealed class RacerRun
{
	/// <summary>When this driver's clock started (GO, or their pass of the clock-start station); null while waiting for that pass.</summary>
	public DateTime? ClockStartUtc { get; set; }
	/// <summary>The station whose pass starts the clock (null: GO).</summary>
	public string? ClockStartsAt { get; set; }
	/// <summary>How the run ends (<see cref="EventClock"/>).</summary>
	public string FinishBy { get; set; } = EventClock.EndGate;
	/// <summary>Heats events: the driver's heat (0 otherwise).</summary>
	public int Heat { get; set; }
	public string EventName { get; set; } = "";
	public string GroupId { get; set; } = "";
	public string Phase { get; set; } = "";
	public string State { get; set; } = "";
	public DateTime? StartUtc { get; set; }
	/// <summary>Start number and field size (staggered: the start order).</summary>
	public int Order { get; set; }
	public int Of { get; set; }
	public int GateCount { get; set; }
	public List<RunGate> Passed { get; set; } = new();
	public long? ElapsedMs { get; set; }
	public long PenaltyMs { get; set; }
	public DateTime ServerUtc { get; set; }
	/// <summary>Race control paused the event: "hold" (your start waits) or "freeze" (red flag: stop where you are).</summary>
	public string? Pause { get; set; }
	/// <summary>Red flag: when your clock stopped.</summary>
	public DateTime? FrozenUtc { get; set; }
	/// <summary>Red flag lifted: when your clock runs again.</summary>
	public DateTime? ResumeUtc { get; set; }
	/// <summary>Red flag: when you were last seen moving (the race panel flashes a warning).</summary>
	public DateTime? MovingUtc { get; set; }
	/// <summary>A transponder event: show only STANDBY/GO and the clock; send no positions.</summary>
	public bool Transponder { get; set; }
	/// <summary>Team events: the team's name, its members ("Name · Role") and who is driving now.</summary>
	public string? TeamName { get; set; }
	public List<string>? TeamMembers { get; set; }
	public string? DriverName { get; set; }
	/// <summary>Team events: the members with their ids, for team markers (their positions come on the party topic).</summary>
	public List<TeamSeat>? TeamSeats { get; set; }

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, PartyJson.Options);
	public static RacerRun? FromBytes(ReadOnlySpan<byte> bytes) => PartyJson.Read<RacerRun>(bytes);
}

public sealed class RunGate
{
	/// <summary>1-based.</summary>
	public int Number { get; set; }
	public string Name { get; set; } = "";
	public DateTime AtUtc { get; set; }
	public long SplitMs { get; set; }
	public bool Finish { get; set; }
}

/// <summary>VDO.Ninja links for an event's driver cameras.</summary>
public static class StreamLinks
{
	public const string Host = "https://vdo.ninja/";

	/// <summary>The driver's link to send their game screen (the password rides after #, so it never reaches a server log).</summary>
	public static string Push(string streamId, string password, string label) =>
		$"{Host}?push={Uri.EscapeDataString(streamId)}&screenshare&label={Uri.EscapeDataString(label)}#p={Uri.EscapeDataString(password)}";

	/// <summary>The link OBS (or the cam overlay) shows the driver's screen with.</summary>
	public static string View(string streamId, string password) =>
		$"{Host}?view={Uri.EscapeDataString(streamId)}&cleanoutput#p={Uri.EscapeDataString(password)}";
}

/// <summary>What a person may do on an event.</summary>
public static class DeskRoles
{
	public const string Owner = "owner";
	public const string Lead = "lead";
	public const string Marshal = "marshal";
}

/// <summary>What the event desk shows this person: their events to run (coordinators) and the events they are linked to.</summary>
/// <summary>A request for help sent from Co-Driver (Settings ▸ Support); moderators and the owner see it when they sign in.</summary>
public sealed class SupportTicket
{
	public const int MaxMessage = 2000;
	public static readonly string[] Subjects = { "Can't connect or sign in", "Timing or results", "An event or my entry", "Teams or party", "Something else" };

	public string Id { get; set; } = "";
	public string Uuid { get; set; } = "";
	public string Name { get; set; } = "";
	public string RsiHandle { get; set; } = "";
	public string Topic { get; set; } = "";
	public string Message { get; set; } = "";
	public DateTime CreatedUtc { get; set; }
	public bool Open { get; set; } = true;
	public string? ClosedBy { get; set; }
	public DateTime? ClosedUtc { get; set; }
}

public sealed class EventDeskState
{
	public bool IsCoordinator { get; set; }
	public bool IsLead { get; set; }
	/// <summary>This person owns the server's Race Control: the highest admin.</summary>
	public bool IsOwner { get; set; }
	/// <summary>Whether the server has an owner at all (a lead can take ownership while it has none).</summary>
	public bool HasOwner { get; set; }
	/// <summary>A moderator or the owner without a passphrase yet: Co-Driver asks them to set one.</summary>
	public bool NeedsPassphrase { get; set; }
	/// <summary>This person's account id (to tell "you" apart from someone with the same name).</summary>
	public string Uuid { get; set; } = "";
	/// <summary>Leads and the owner: coordinator keys handed out, newest first.</summary>
	public List<DeskKey> Keys { get; set; } = new();
	public string Name { get; set; } = "";
	public List<DeskEvent> Events { get; set; } = new();
	public List<DeskCoordinator> Coordinators { get; set; } = new();
	public List<LinkedEvent> Linked { get; set; } = new();
	/// <summary>Home ▸ My Events: every event this racer is registered or entered in (or was), newest registration first.</summary>
	public List<MyEvent> Mine { get; set; } = new();
	/// <summary>News for this racer beyond what everyone sees (staff posts, their events' posts).</summary>
	public List<NewsPost> News { get; set; } = new();
	/// <summary>The owner's Race Control ▸ News: settings and every post.</summary>
	public NewsAdmin? NewsAdmin { get; set; }
	/// <summary>My teams (Account ▸ Teams).</summary>
	public List<RacingTeamInfo> Teams { get; set; } = new();
	/// <summary>Moderators and the owner: open support requests (newest first).</summary>
	public List<SupportTicket> Support { get; set; } = new();
	/// <summary>This person's own support requests, recent first.</summary>
	public List<SupportTicket> MySupport { get; set; } = new();

	/// <summary>v2.1: the community tracks (published ones; staff also see those being set up).</summary>
	public List<CommunityTrackInfo> Community { get; set; } = new();

	/// <summary>v2.1: this racer's community run, while they're on one.</summary>
	public CommunityRunState? MyCommunityRun { get; set; }

	/// <summary>v2.1: recent new records on tracks this racer follows (newest first).</summary>
	public List<CommunityAlert> CommunityAlerts { get; set; } = new();

	/// <summary>v2.1: alerts for every community track's new records.</summary>
	public bool CommunityAlertsAll { get; set; }
	/// <summary>Industry events this person runs or whose team is in one.</summary>
	public List<IndustryView> Industry { get; set; } = new();
	public DateTime ServerUtc { get; set; }

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, PartyJson.Options);
	public static EventDeskState? FromBytes(ReadOnlySpan<byte> bytes) => PartyJson.Read<EventDeskState>(bytes);
}

/// <summary>Link to an event (or become a coordinator) without an account yet: POST /api/event/join or /api/coordinator/claim.</summary>
public sealed class EventJoinRequest
{
	public string Key { get; set; } = "";
	public string Name { get; set; } = "";
	/// <summary>Coordinator sign-in on a new PC: moderators' and the owner's passphrase.</summary>
	public string? Passphrase { get; set; }
	/// <summary>v2.0: the app's version, checked against the event's minimum (v1.x apps send none).</summary>
	public string? AppVersion { get; set; }
}

public sealed class EventJoinAnswer
{
	public bool Ok { get; set; }
	public string? Error { get; set; }
	public string? Pairing { get; set; }
	public string? Detail { get; set; }
}

public static class EventNames
{
	/// <summary>A driver's or event's name: no control characters, trimmed, inner spaces single; null if outside the length.</summary>
	public static string? Clean(string? text, int min = 2, int max = 32)
	{
		var t = string.Join(" ", new string((text ?? "").Where(c => !char.IsControl(c)).ToArray()).Split(' ', StringSplitOptions.RemoveEmptyEntries));
		return t.Length >= min && t.Length <= max ? t : null;
	}

	/// <summary>Whether a name typed by a driver is the one the coordinator wrote (case, spaces and a leading @ do not matter).</summary>
	public static bool Same(string? a, string? b)
	{
		static string K(string? s) => (Clean(s, 1, 200) ?? "").TrimStart('@').Replace(" ", "").ToUpperInvariant();
		var ka = K(a);
		return ka.Length > 0 && ka == K(b);
	}
}
