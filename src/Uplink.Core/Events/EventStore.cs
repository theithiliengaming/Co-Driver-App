using Uplink.Core.Storage;

namespace Uplink.Core.Events;

/// <summary>How the field starts. The fastest time wins in both.</summary>
public enum EventType
{
	/// <summary>Everyone starts together on one countdown and races to the finish.</summary>
	PointToPoint,
	/// <summary>WRC-style: each driver starts alone in their own slot, a fixed gap apart; each is timed from their own start.</summary>
	Staggered
}

public enum EventStatus
{
	/// <summary>Being set up; not shown on the website.</summary>
	Draft,
	/// <summary>Shown on the website and taking registrations.</summary>
	Registration,
	/// <summary>Registration closed; start list being finalized.</summary>
	Closed,
	/// <summary>Prepared or running: racers' apps are linked to it.</summary>
	Live,
	/// <summary>Over; results stored.</summary>
	Finished
}

public sealed class EventEntry
{
	/// <summary>v2.0: the Interstellar Uplink version this driver last entered or asked with ("2.0.0", "dev"; null: v1.x).</summary>
	public string? AppVersion { get; set; }
	/// <summary>Registered with the key (v1.5): the account that registered this name - only it can enter the event as it.</summary>
	public string? OwnerUuid { get; set; }
	public bool SelfRegistered { get; set; }
	/// <summary>The driver's account; empty until they link (events made in Co-Driver list names first).</summary>
	public string Uuid { get; set; } = "";
	/// <summary>Events made in Co-Driver: the name the coordinator wrote, which the driver types to link.</summary>
	public string? GivenName { get; set; }
	/// <summary>Events made in Co-Driver: this driver's VDO.Ninja stream id (their game feed).</summary>
	public string? StreamId { get; set; }
	public string RsiHandle { get; set; } = "";
	public string DiscordHandle { get; set; } = "";
	public string DisplayName { get; set; } = "";
	public DateTime RegisteredUtc { get; set; }
	/// <summary>1-based start position; null until the start list is set (registration order is used).</summary>
	public int? StartOrder { get; set; }
	/// <summary>Heats events: which heat (1, 2, ...).</summary>
	public int Heat { get; set; } = 1;
	/// <summary>The video of their run the driver sent (https link), and when.</summary>
	public string? VideoUrl { get; set; }
	public DateTime? VideoUtc { get; set; }
	public bool Withdrawn { get; set; }
	/// <summary>Time added by officials.</summary>
	public long PenaltyMs { get; set; }
	public string? PenaltyReason { get; set; }
	/// <summary>Events made in Co-Driver: how many of each of the event's penalty types (their total is part of <see cref="PenaltyMs"/>).</summary>
	public List<int> PenaltyCounts { get; set; } = [];
	/// <summary>A coordinator checked this driver's run against the course and confirmed it.</summary>
	public bool Verified { get; set; }
	public string? VerifiedBy { get; set; }
	public DateTime? VerifiedUtc { get; set; }
	/// <summary>The driver's last status report (RacerStatuses id) and when; every report is also in the event log.</summary>
	public string? Report { get; set; }
	public DateTime? ReportUtc { get; set; }
	/// <summary>Transponder events: r_DisplayInfo seen over the game; the driver's Co-Driver is watching; when it last said so.</summary>
	public bool DisplayInfo { get; set; }
	public bool Watching { get; set; }
	public DateTime? WatchUtc { get; set; }
	/// <summary>The DisplayInfo light (WatchLights), since when, and the totals spent yellow and gray.</summary>
	public string? Light { get; set; }
	public DateTime? LightSinceUtc { get; set; }
	/// <summary>What the light comes from: "co-driver" (the driver's own app) or "feed" (race control's check on their VDO.Ninja feed).</summary>
	public string? LightSource { get; set; }
	public long YellowMs { get; set; }
	public long GreyMs { get; set; }
	/// <summary>The Rally Cards deck the driver said they use (name only).</summary>
	public string? DeckName { get; set; }
	/// <summary>
	/// Team events: the team (its id in TeamStore), everyone's seat, who is driving now, and the race class. <see cref="Uuid"/> is then a
	/// stand-in ("tm-…"): the race times the team, and whatever the server sends to it goes to every member.
	/// </summary>
	public string? TeamId { get; set; }
	public List<Uplink.Protocol.TeamSeat> Seats { get; set; } = [];
	public string? DriverUuid { get; set; }
	public string? Class { get; set; }
	/// <summary>Transponder events and disconnected drivers: station index → marshal who marked it.</summary>
	public Dictionary<int, string> MarkedBy { get; set; } = new();
	/// <summary>
	/// Races disconnected: no Co-Driver. <see cref="Uuid"/> is then a stand-in ("dc-…", no account) so the race times them like
	/// anyone else; race control sets them ready from their voice confirmation and marks their checkpoints from their voice calls.
	/// </summary>
	public bool Disconnected { get; set; }
	/// <summary>Stations whose time race control set after video review → who set it.</summary>
	public Dictionary<int, string> AdjustedBy { get; set; } = new();
}

/// <summary>An Interstellar eSports event: one timed stage on one track.</summary>
public sealed class RaceEvent
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string? Description { get; set; }
	public EventType Type { get; set; } = EventType.Staggered;
	public EventStatus Status { get; set; } = EventStatus.Draft;
	/// <summary>When the event is planned to start (shown on the website). The actual start is set when officials start it.</summary>
	public DateTime StartsUtc { get; set; }
	public DateTime? EndsUtc { get; set; }
	/// <summary>Star system, e.g. "Nyx", "Stanton", "Pyro".</summary>
	public string? System { get; set; }
	/// <summary>The track (a Core map). Its gates are the checkpoints, in order; the last is the finish.</summary>
	public Guid? TrackId { get; set; }
	/// <summary>Kept for older event records; the first entry is used if TrackId is empty.</summary>
	public List<Guid> MapIds { get; set; } = [];
	/// <summary>Staggered only: seconds between one driver's start and the next.</summary>
	public int StartGapSeconds { get; set; } = 60;
	/// <summary>Point-to-point only: length of the shared countdown, in seconds.</summary>
	public int CountdownSeconds { get; set; } = 30;
	/// <summary>Vehicle class, for the website and the racers' brief (not checked by the app).</summary>
	public string? Vehicle { get; set; }
	public int? MaxEntrants { get; set; }
	/// <summary>Whether racers see each other on their overlay. Off protects against stream sniping; officials always see everyone.</summary>
	public bool RacersSeeEachOther { get; set; }
	/// <summary>Whether Co-Driver party markers stay on for racers while this event is live (off by default, for fairness).
	/// When off, the Core stops sending a racer's position to their party, and the party's to them, while they race it.</summary>
	public bool PartyMarkers { get; set; }
	/// <summary>Groups events into a season for the standings, e.g. "enduro-2957".</summary>
	public string? SeriesId { get; set; }
	/// <summary>How far behind real time the public broadcast feed runs (stream-sniper protection). 0 = live.
	/// Overlays given the Core's overlay key always get real time (for OBS with its own stream delay).</summary>
	public int BroadcastDelaySeconds { get; set; }
	public string? SignupUrl { get; set; }
	public string? StreamUrl { get; set; }
	public List<EventEntry> Entries { get; set; } = [];
	/// <summary>The lobby that carries this event to racers' apps.</summary>
	public string? LobbyId { get; set; }
	/// <summary>Set when officials start it: the first (or only) start.</summary>
	public DateTime? FirstStartUtc { get; set; }
	public string? ResultRaceId { get; set; }
	public DateTime CreatedUtc { get; set; }
	/// <summary>Events made in Co-Driver: the coordinator who runs it.</summary>
	public string? CoordinatorUuid { get; set; }
	/// <summary>Events made in Co-Driver: the key handed to drivers (bare, see EventKeys).</summary>
	public string? EventKey { get; set; }
	/// <summary>Events made in Co-Driver: the course the track was made from.</summary>
	public Uplink.Protocol.EventCourse? Course { get; set; }
	/// <summary>Coordinators added as marshals: they see the board and can set penalties, DNFs and check courses.</summary>
	public List<string> Staff { get; set; } = [];
	/// <summary>The stream kit: real-time overlays for this event, and the password of its driver cameras.</summary>
	public string? StreamKey { get; set; }
	public string? VdoPassword { get; set; }
	/// <summary>Events made in Co-Driver: the penalty types (name and seconds); empty means the defaults (5, 30, 60 s).</summary>
	public List<Uplink.Protocol.PenaltyType> PenaltyTypes { get; set; } = [];
	/// <summary>"full" or "transponder" (Uplink.Protocol.EventModes): transponder events are timed by marshals, with no positions.</summary>
	public string Mode { get; set; } = Uplink.Protocol.EventModes.Full;
	/// <summary>Rally Cards may be used in this event (on by default).</summary>
	public bool RallyCards { get; set; } = true;
	/// <summary>Panels this event switches off on drivers' screens (null: the defaults for its mode).</summary>
	public List<string>? HiddenPanels { get; set; }
	/// <summary>Where panels may be on drivers' screens (any, app, none per panel or "plugin:id"); null: none set.</summary>
	public Dictionary<string, string>? PanelRules { get; set; }
	/// <summary>v2.0: the oldest Interstellar Uplink that may enter (null: any). New events get UplinkVersions.Recommended.</summary>
	public string? MinUplink { get; set; }
	/// <summary>Team events: when captains can no longer enter or change their team (null: until the start). Staff can still.</summary>
	public DateTime? RegistrationClosesUtc { get; set; }
	/// <summary>The kind of event (Uplink.Protocol.EventKinds), picked first in Race Control (v1.5).</summary>
	public string Kind { get; set; } = Uplink.Protocol.EventKinds.Rally;
	/// <summary>Racers register themselves with the key while registration is open (v1.5).</summary>
	public bool SelfRegister { get; set; }
	/// <summary>When registration opens (null: as soon as the event is made).</summary>
	public DateTime? RegistrationOpensUtc { get; set; }
	/// <summary>Race control closed registration by hand: open registration takes racers until this.</summary>
	public bool RegistrationClosed { get; set; }
	/// <summary>When registered racers can enter with the key (null: any time).</summary>
	public DateTime? EntryOpensUtc { get; set; }
	/// <summary>Solo events: the classes a racer picks from when registering.</summary>
	public List<string> Classes { get; set; } = [];
	/// <summary>Post in News by itself when registration opens (v1.5.3, if News ▸ Settings allows).</summary>
	public bool AnnounceNews { get; set; } = true;
	/// <summary>Registration has opened once already (so it's announced at most once).</summary>
	public bool RegistrationAnnounced { get; set; }
	/// <summary>Heats: drivers start a heat at a time (each entry's <see cref="EventEntry.Heat"/>), a gap apart.</summary>
	public bool HeatStart { get; set; }
	/// <summary>The station whose pass starts each driver's clock (null: GO).</summary>
	public int? ClockStartGate { get; set; }
	/// <summary>How runs end (Uplink.Protocol.EventClock).</summary>
	public string FinishBy { get; set; } = Uplink.Protocol.EventClock.EndGate;
	/// <summary>Team events: the coordinator's rules (null for a solo event).</summary>
	public Uplink.Protocol.TeamRules? TeamRules { get; set; }
	public bool Transponder => Mode == Uplink.Protocol.EventModes.Transponder;
	/// <summary>Paused by race control: "hold" or "freeze" (null: running normally).</summary>
	public string? Paused { get; set; }
	public DateTime? PausedUtc { get; set; }
	/// <summary>Continue was pressed: clocks run and starts carry on from here.</summary>
	public DateTime? ResumeUtc { get; set; }
	/// <summary>Stop Event was pressed (or everyone was done): nothing more is timed; End Event saves results.</summary>
	public bool Stopped { get; set; }

	/// <summary>The penalty types in force.</summary>
	public List<Uplink.Protocol.PenaltyType> PenaltyTypesOrDefault => PenaltyTypes.Count > 0 ? PenaltyTypes : Uplink.Protocol.PenaltyType.Defaults();

	/// <summary>Kept for compatibility with the website code that reads "published".</summary>
	public bool Published => Status != EventStatus.Draft;

	public Guid? Track => TrackId ?? (MapIds.Count > 0 ? MapIds[0] : null);

	/// <summary>Entrants who will race: not withdrawn, and linked to an account.</summary>
	public IEnumerable<EventEntry> Field => Entries.Where(e => !e.Withdrawn && e.Uuid.Length > 0);

	/// <summary>The start list: explicit order first, then registration order.</summary>
	public List<EventEntry> StartList() => Field
		.OrderBy(e => e.StartOrder ?? int.MaxValue)
		.ThenBy(e => e.RegisteredUtc)
		.ToList();
}

public sealed class EventFile
{
	public List<RaceEvent> Events { get; set; } = [];
}

/// <summary>Events on disk. Callers that change an event hold <see cref="CoreHub"/>'s lock and call <see cref="Save"/>.</summary>
public sealed class EventStore
{
	private readonly JsonFile<EventFile> _file;
	private readonly List<RaceEvent> _events;
	private readonly object _gate = new();

	public EventStore(CoreOptions options)
	{
		_file = new JsonFile<EventFile>(options.PathIn("events.json"));
		_events = _file.Load().Events;
	}

	public IReadOnlyList<RaceEvent> List(bool includeUnpublished)
	{
		lock (_gate) return _events.Where(e => includeUnpublished || e.Published).OrderBy(e => e.StartsUtc).ToList();
	}

	public RaceEvent? Find(string? id)
	{
		if (id == null) return null;
		lock (_gate) return _events.FirstOrDefault(e => e.Id == id);
	}

	public RaceEvent? ByLobby(string lobbyId)
	{
		lock (_gate) return _events.FirstOrDefault(e => e.LobbyId == lobbyId);
	}

	/// <summary>Creates an event or updates the settings of one; entries, status and live state are kept.</summary>
	public RaceEvent Upsert(RaceEvent incoming)
	{
		lock (_gate)
		{
			var existing = string.IsNullOrEmpty(incoming.Id) ? null : _events.FirstOrDefault(e => e.Id == incoming.Id);
			if (existing == null)
			{
				if (string.IsNullOrEmpty(incoming.Id)) incoming.Id = Guid.NewGuid().ToString("N")[..12];
				incoming.CreatedUtc = DateTime.UtcNow;
				incoming.Entries = [];
				incoming.LobbyId = null;
				incoming.ResultRaceId = null;
				incoming.FirstStartUtc = null;
				if (incoming.Status is EventStatus.Live or EventStatus.Finished) incoming.Status = EventStatus.Draft;
				_events.Add(incoming);
				SaveLocked();
				return incoming;
			}
			existing.Name = incoming.Name;
			existing.Description = incoming.Description;
			existing.StartsUtc = incoming.StartsUtc;
			existing.EndsUtc = incoming.EndsUtc;
			existing.System = incoming.System;
			existing.SignupUrl = incoming.SignupUrl;
			existing.StreamUrl = incoming.StreamUrl;
			existing.SeriesId = incoming.SeriesId;
			existing.Vehicle = incoming.Vehicle;
			existing.MaxEntrants = incoming.MaxEntrants;
			existing.BroadcastDelaySeconds = Math.Clamp(incoming.BroadcastDelaySeconds, 0, 600);
			if (existing.Status is not (EventStatus.Live or EventStatus.Finished))
			{
				// What shapes the race itself can only change before it is prepared.
				existing.Type = incoming.Type;
				existing.TrackId = incoming.TrackId;
				existing.MapIds = incoming.MapIds;
				existing.StartGapSeconds = incoming.StartGapSeconds;
				existing.CountdownSeconds = incoming.CountdownSeconds;
				existing.RacersSeeEachOther = incoming.RacersSeeEachOther;
				if (incoming.Status is EventStatus.Draft or EventStatus.Registration or EventStatus.Closed) existing.Status = incoming.Status;
			}
			SaveLocked();
			return existing;
		}
	}

	public bool Delete(string id)
	{
		lock (_gate)
		{
			var removed = _events.RemoveAll(e => e.Id == id && e.Status != EventStatus.Live) > 0;
			if (removed) SaveLocked();
			return removed;
		}
	}

	public void Save()
	{
		lock (_gate) SaveLocked();
	}

	/// <summary>Raised after every save (events or their entries changed).</summary>
	public event Action? Changed;

	private void SaveLocked()
	{
		_file.Save(new EventFile { Events = _events });
		Changed?.Invoke();
	}
}
