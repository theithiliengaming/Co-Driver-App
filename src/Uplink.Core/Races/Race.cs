using Uplink.Contracts;
using Uplink.Protocol;
using Uplink.Core.Maps;

namespace Uplink.Core.Races;

/// <summary>
/// One lobby's race, as a small state machine:
/// Idle → Preparing (racers confirm ready) → CountingDown → Running → Ended → (Reset) Idle.
///
/// Timing is decided here, from the positions racers publish: the clock starts at the start signal
/// and stops when a racer passes the map's last gate, having passed every gate before it in order.
/// A map with one gate is a point-to-point sprint to that gate.
/// </summary>
public sealed class Race(string groupId, string lobbyId)
{
	/// <summary>The race group racers follow (race/g/&lt;group&gt;/state). For a lobby race or a point-to-point
	/// event it is the lobby's id; in a staggered event each driver has a group of their own.</summary>
	public string GroupId { get; } = groupId;
	public string LobbyId { get; } = lobbyId;
	/// <summary>Racers may confirm ready right up to their start (staggered events).</summary>
	public bool ReadyAnyTime { get; private set; }
	public string RaceId { get; private set; } = "";
	public long Generation { get; private set; }
	public RacePhase Phase { get; private set; } = RacePhase.Idle;
	public DateTime? StartsUtc { get; private set; }
	/// <summary>The start this group is armed for, before its countdown is shown (staggered events).</summary>
	public DateTime? PlannedStartUtc { get; private set; }
	/// <summary>How long before the start the countdown is shown.</summary>
	public TimeSpan CountdownLead { get; private set; } = TimeSpan.FromSeconds(30);
	public DateTime? EndedUtc { get; private set; }
	public string? MatchName { get; private set; }
	public HeldMap? Map { get; private set; }
	public IReadOnlyList<GateGeometry> Gates { get; private set; } = [];
	/// <summary>The last gate a racer was timed through: who, which (0-based), the crossing, and the two positions it fell between.</summary>
	public (string Uuid, int Gate, GateCrossing Crossing, Vec3 FromKm, Vec3 ToKm)? LastPass { get; private set; }

	private readonly Dictionary<string, RacerRaceState> _states = new(StringComparer.Ordinal);
	private readonly HashSet<string> _awaiting = new(StringComparer.Ordinal);
	private readonly List<string> _field = [];
	private readonly Dictionary<string, int> _nextGate = new(StringComparer.Ordinal);
	private readonly Dictionary<string, (Vec3 Km, DateTime Utc)> _last = new(StringComparer.Ordinal);
	private readonly Dictionary<string, List<DateTime>> _splits = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Vec3> _startKm = new(StringComparer.Ordinal);
	private readonly Dictionary<string, double?> _speed = new(StringComparer.Ordinal);

	private readonly Dictionary<string, Vec3> _frozenAt = new(StringComparer.Ordinal);
	private readonly Dictionary<string, double> _movedKm = new(StringComparer.Ordinal);
	private readonly Dictionary<string, DateTime> _movingUtc = new(StringComparer.Ordinal);
	private readonly Dictionary<string, DateTime> _movingToldUtc = new(StringComparer.Ordinal);
	/// <summary>Transponder events: station index → when a marshal marked the racer through.</summary>
	private readonly Dictionary<string, SortedDictionary<int, DateTime>> _marks = new(StringComparer.Ordinal);

	/// <summary>The last Tick that returned true did so because a frozen group's clock ran again.</summary>
	public bool Resumed { get; private set; }

	/// <summary>When this racer was last seen moving under the freeze.</summary>
	public DateTime? MovingSeenUtc(string uuid) => FrozenUtc != null && _movingUtc.TryGetValue(uuid, out var t) ? t : null;

	/// <summary>Under a freeze: is this racer still moving (seen moving in the last few seconds)?</summary>
	public bool MovingUnderFreeze(string uuid, DateTime nowUtc) =>
		FrozenUtc != null && _movingUtc.TryGetValue(uuid, out var seen) && nowUtc - seen < TimeSpan.FromSeconds(4);

	/// <summary>Held: this group's start is on hold (no planned start) until race control continues.</summary>
	public bool Held { get; private set; }

	/// <summary>Frozen (red flag): the clock is stopped for everyone racing in this group since this time.</summary>
	public DateTime? FrozenUtc { get; private set; }

	/// <summary>When a frozen group's clock runs again (after the 10 s countdown).</summary>
	public DateTime? ResumeUtc { get; private set; }

	/// <summary>How far each racer has moved since the freeze (km); more than <see cref="FreezeSlackKm"/> earns a warning.</summary>
	public IReadOnlyDictionary<string, double> MovedUnderFreeze => _movedKm;

	/// <summary>Drift allowed under a freeze before the racer is warned (ground vehicles settle, ships drift).</summary>
	public const double FreezeSlackKm = 0.05;

	/// <summary>The race clock: stopped at the freeze while frozen.</summary>
	public DateTime ClockUtc(DateTime nowUtc) => FrozenUtc is { } f && f < nowUtc ? f : nowUtc;

	/// <summary>
	/// Puts a start that hasn't happened on hold: armed or counting down goes back to armed with no start time. Racers who
	/// confirmed ready stay ready. Nothing changes for a group already running.
	/// </summary>
	public bool Hold()
	{
		if (Phase is not (RacePhase.Armed or RacePhase.CountingDown)) return false;
		Phase = RacePhase.Armed;
		PlannedStartUtc = null;
		StartsUtc = null;
		Held = true;
		return true;
	}

	/// <summary>Stops the clock of a running group (red flag). Gates aren't timed while frozen; movement is watched.</summary>
	public bool Freeze(DateTime nowUtc)
	{
		if (Phase != RacePhase.Running || FrozenUtc != null) return false;
		FrozenUtc = nowUtc;
		ResumeUtc = null;
		_frozenAt.Clear();
		_movedKm.Clear();
		foreach (var (uuid, last) in _last) if (_states.GetValueOrDefault(uuid) == RacerRaceState.Racing) _frozenAt[uuid] = last.Km;
		return true;
	}

	/// <summary>Sets when a frozen group runs again; the clock picks up exactly where it stopped.</summary>
	public bool ResumeAt(DateTime resumeUtc)
	{
		if (FrozenUtc == null) return false;
		ResumeUtc = resumeUtc;
		return true;
	}

	public IReadOnlyDictionary<string, RacerRaceState> States => _states;
	public IReadOnlyList<string> Field => _field;
	public IReadOnlyDictionary<string, List<DateTime>> Splits => _splits;

	/// <summary>
	/// The racer's clock starts when they pass this gate (0-based), not at GO. Null: at GO. Lets an event say "GO" while
	/// each driver's time only starts at the first checkpoint or gate.
	/// </summary>
	public int? ClockStartGate { get; set; }

	/// <summary>
	/// v2.1: checkpoints are reached within this distance (km) of their centre instead of crossed - for tracks made from
	/// routes, whose points have no gates. Null: gates are crossed.
	/// </summary>
	public double? ReachKm { get; set; }

	/// <summary>v2.1: times this race on these checkpoints instead of the map's gates (after <see cref="Prepare"/>).</summary>
	public void UseGates(IReadOnlyList<GateGeometry> gates) => Gates = gates;

	/// <summary>How a run ends: <see cref="Uplink.Protocol.EventClock.EndGate"/> (passing the finish gate), staff (race control's Finish button) or racer (the driver's own Finish button).</summary>
	public string FinishBy { get; set; } = Uplink.Protocol.EventClock.EndGate;

	/// <summary>When this racer's clock started: GO, or their pass of <see cref="ClockStartGate"/> (null until they pass it).</summary>
	public DateTime? ClockStartOf(string uuid)
	{
		if (ClockStartGate is not int k) return StartsUtc;
		if (_marks.TryGetValue(uuid, out var marks) && marks.Count > 0) return marks.TryGetValue(k, out var m) ? m : null;
		return _splits.TryGetValue(uuid, out var l) && l.Count > k ? l[k] : null;
	}

	/// <summary>
	/// Ends a racer's run now (race control's Finish button, or the driver's own): the finish is logged at this time and
	/// they are finished, whatever checkpoints they passed.
	/// </summary>
	public string? FinishNow(string uuid, DateTime atUtc)
	{
		if (Phase != RacePhase.Running) return "the race isn't running";
		if (!_states.TryGetValue(uuid, out var state)) return "not in this race";
		if (state != RacerRaceState.Racing) return state == RacerRaceState.Finished ? "already finished" : "not on the course";
		if (StartsUtc is not { } start || atUtc <= start) return "before their start";
		if (Gates.Count == 0) return "the course has no stations";
		if (!_marks.TryGetValue(uuid, out var marks))
		{
			marks = new SortedDictionary<int, DateTime>();
			var have = _splits.GetValueOrDefault(uuid) ?? [];
			for (int i = 0; i < have.Count && i < Gates.Count - 1; i++) marks[i] = have[i];
			_marks[uuid] = marks;
		}
		marks[Gates.Count - 1] = FrozenUtc is { } f && f < atUtc ? f : atUtc;
		_splits[uuid] = marks.Values.ToList();
		_nextGate[uuid] = Gates.Count;
		_states[uuid] = RacerRaceState.Finished;
		return null;
	}

	public string? Prepare(IEnumerable<string> racers, string? matchName, HeldMap? map, DateTime nowUtc, bool readyAnyTime = false, string? raceId = null)
	{
		if (Phase is RacePhase.CountingDown or RacePhase.Running) return "a race is under way - finish or reset it first";
		Clear();
		Generation++;
		ReadyAnyTime = readyAnyTime;
		RaceId = raceId ?? $"{nowUtc:yyyyMMdd-HHmmss}-{LobbyId[..6]}";
		Phase = RacePhase.Preparing;
		MatchName = string.IsNullOrWhiteSpace(matchName) ? "Race" : matchName.Trim();
		Map = map;
		Gates = map?.Gates() ?? [];
		foreach (var uuid in racers)
		{
			_field.Add(uuid);
			_awaiting.Add(uuid);
			_states[uuid] = RacerRaceState.Entered;
		}
		return null;
	}

	public string? Ready(string uuid, long generation, bool ready)
	{
		if (generation != Generation) return "that was for another race";
		if (!RacePhases.CollectsReadiness(Phase, ReadyAnyTime) || Phase == RacePhase.Running) return "this race is not taking confirmations now";
		if (!_states.TryGetValue(uuid, out var current)) return "you are not in this race";
		if (current is not (RacerRaceState.Entered or RacerRaceState.Ready)) return "your standing is already decided";
		if (ready)
		{
			_awaiting.Remove(uuid);
			_states[uuid] = RacerRaceState.Ready;
		}
		else
		{
			_awaiting.Add(uuid);
			_states[uuid] = RacerRaceState.Entered;
		}
		return null;
	}

	public string? Countdown(double seconds, DateTime nowUtc) => ScheduleStart(nowUtc.AddSeconds(Math.Clamp(seconds, 3, 120)), nowUtc);

	/// <summary>
	/// Sets the start. Without ready-any-time, whoever has not confirmed by now does not start. With it
	/// (staggered events), confirmations are taken until the start itself, and decided then.
	/// </summary>
	public string? ScheduleStart(DateTime startUtc, DateTime nowUtc)
	{
		if (Phase != RacePhase.Preparing && Phase != RacePhase.Armed) return "prepare the race first";
		if (startUtc < nowUtc) return "the start is in the past";
		if (!ReadyAnyTime)
		{
			var ready = _field.Where(u => _states[u] == RacerRaceState.Ready).ToList();
			if (ready.Count == 0) return "nobody has confirmed ready yet";
			foreach (var uuid in _field.Where(u => _states[u] != RacerRaceState.Ready).ToList())
				_states[uuid] = RacerRaceState.DidNotStart;
			_awaiting.Clear();
		}
		StartsUtc = startUtc;
		Phase = RacePhase.CountingDown;
		return null;
	}

	/// <summary>
	/// Arms the group for a start: it waits (phase Armed, still taking confirmations) and shows its
	/// countdown only for the last <paramref name="countdownLead"/> before the start. A point-to-point
	/// start whose countdown begins now goes straight to counting down.
	/// </summary>
	public string? ArmStart(DateTime startUtc, TimeSpan countdownLead, DateTime nowUtc)
	{
		if (Phase != RacePhase.Preparing && Phase != RacePhase.Armed) return "prepare the race first";
		if (startUtc < nowUtc) return "the start is in the past";
		Held = false;
		PlannedStartUtc = startUtc;
		CountdownLead = countdownLead;
		Phase = RacePhase.Armed;
		Tick(nowUtc);
		return null;
	}

	public TimeSpan? UntilStart(DateTime nowUtc) => (StartsUtc ?? PlannedStartUtc) is { } s ? s - nowUtc : null;

	/// <summary>Moves the clock on. True when something changed that racers should hear about.</summary>
	public bool Tick(DateTime nowUtc)
	{
		Resumed = false;
		if (FrozenUtc is { } frozen && ResumeUtc is { } resume && nowUtc >= resume)
		{
			// The clock picks up where it stopped: the start and every split move on by the time stood still.
			var stood = resume - frozen;
			if (StartsUtc is { } s) StartsUtc = s + stood;
			foreach (var list in _splits.Values) for (int i = 0; i < list.Count; i++) list[i] += stood;
			foreach (var marks in _marks.Values) foreach (var k in marks.Keys.ToList()) marks[k] += stood;
			_last.Clear(); // a crossing is never worked out across the freeze
			FrozenUtc = null;
			ResumeUtc = null;
			_frozenAt.Clear();
			_movedKm.Clear();
			_movingUtc.Clear();
			_movingToldUtc.Clear();
			Resumed = true;
			return true;
		}
		if (Phase == RacePhase.Armed && PlannedStartUtc is { } planned && nowUtc >= planned - CountdownLead)
		{
			Phase = RacePhase.CountingDown;
			StartsUtc = planned;
			return true;
		}
		if (Phase == RacePhase.CountingDown && StartsUtc is { } start && nowUtc >= start)
		{
			Phase = RacePhase.Running;
			foreach (var uuid in _field.Where(u => _states[u] is RacerRaceState.Entered).ToList())
				_states[uuid] = RacerRaceState.DidNotStart;
			_awaiting.Clear();
			foreach (var uuid in _field.Where(u => _states[u] == RacerRaceState.Ready).ToList())
			{
				_states[uuid] = RacerRaceState.Racing;
				_nextGate[uuid] = 0;
				_splits[uuid] = [];
			}
			return true;
		}
		return false;
	}

	/// <summary>A position from a racer. True when it changed their standing (a gate, or the finish).</summary>
	public bool Observe(PositionUpdate update, DateTime receivedUtc)
	{
		if (Phase != RacePhase.Running || Gates.Count == 0 || StartsUtc is not { } start) return false;
		if (!_states.TryGetValue(update.Uuid, out var state) || state != RacerRaceState.Racing) return false;
		if (Map is { } map && !SameFrame(update, map)) return false;

		var here = new Vec3(update.X, update.Y, update.Z);
		var at = ProtocolTime.FromMicros(update.TUtcMicros);
		if (at > receivedUtc.AddSeconds(5)) at = receivedUtc; // a clock far ahead is not trusted
		if (FrozenUtc != null)
		{
			// Red flag: no gates; note how far they have moved since the freeze.
			if (!_frozenAt.TryGetValue(update.Uuid, out var held)) _frozenAt[update.Uuid] = held = here;
			var moved = Km(held, here);
			bool movingNow = (update.SpeedMps ?? 0) > 2.0
				|| (_last.TryGetValue(update.Uuid, out var before) && at > before.Utc && Km(before.Km, here) / (at - before.Utc).TotalSeconds > 0.002);
			if (movingNow) _movingUtc[update.Uuid] = receivedUtc;
			// Tell the racer (and race control) at once, then every 2 s while they keep moving.
			bool tell = movingNow && (!_movingToldUtc.TryGetValue(update.Uuid, out var told) || receivedUtc - told > TimeSpan.FromSeconds(2));
			if (tell) _movingToldUtc[update.Uuid] = receivedUtc;
			bool wasOver = _movedKm.GetValueOrDefault(update.Uuid) > FreezeSlackKm;
			_movedKm[update.Uuid] = Math.Max(_movedKm.GetValueOrDefault(update.Uuid), moved);
			_last[update.Uuid] = (here, at);
			return (!wasOver && moved > FreezeSlackKm) || tell;
		}
		var had = _last.TryGetValue(update.Uuid, out var previous);
		_last[update.Uuid] = (here, at);
		_speed[update.Uuid] = update.SpeedMps;
		if (!_startKm.ContainsKey(update.Uuid)) _startKm[update.Uuid] = here;
		if (!had || at <= previous.Utc || (at - previous.Utc).TotalSeconds > 10) return false;

		var index = _nextGate[update.Uuid];
		// Ended by a button, not the finish gate: the finish gate doesn't end the run.
		if (index >= Gates.Count - 1 && FinishBy != Uplink.Protocol.EventClock.EndGate) return false;
		if (index >= Gates.Count) return false;
		// v2.1 (community tracks made from routes): a checkpoint is reached within ReachKm of its centre, not crossed.
		var crossed = ReachKm is { } reach
			? (Km(here, Gates[index].CentreKm) <= reach ? (GateCrossing?)new GateCrossing(at, 0, 0) : null)
			: Gates[index].Crossed(previous.Km, previous.Utc, here, at);
		if (crossed is not { } crossing || crossing.Utc < start) return false;

		_splits[update.Uuid].Add(crossing.Utc);
		_nextGate[update.Uuid] = index + 1;
		LastPass = (update.Uuid, index, crossing, previous.Km, here);
		if (index + 1 >= Gates.Count) _states[update.Uuid] = RacerRaceState.Finished;
		return true;
	}

	/// <summary>
	/// Transponder events: a marshal marks a racer through station <paramref name="index"/> (the last is the finish), or takes it back.
	/// Marshals at different stations work independently, so marks may come in any order; the splits are the marked
	/// stations in course order. Marking the finish finishes the racer; taking it back puts them back on the course.
	/// </summary>
	public string? Mark(string uuid, int index, bool on, DateTime atUtc)
	{
		if (Phase != RacePhase.Running && Phase != RacePhase.Ended) return "the race has not started";
		if (Gates.Count == 0 || index < 0 || index >= Gates.Count) return "no such station";
		if (!_states.TryGetValue(uuid, out var state)) return "not in this race";
		if (state is not (RacerRaceState.Racing or RacerRaceState.Finished)) return "this driver is not on the course";
		if (StartsUtc is not { } start || atUtc < start) return "before their start";
		if (!_marks.TryGetValue(uuid, out var marks)) _marks[uuid] = marks = new SortedDictionary<int, DateTime>();
		if (on)
		{
			if (marks.ContainsKey(index)) return "already marked";
			marks[index] = FrozenUtc is { } f && f < atUtc ? f : atUtc;
		}
		else if (!marks.Remove(index)) return "not marked";
		_splits[uuid] = marks.Values.ToList();
		_nextGate[uuid] = marks.Count == 0 ? 0 : marks.Keys.Max() + 1;
		bool finished = marks.ContainsKey(Gates.Count - 1);
		if (finished) _states[uuid] = RacerRaceState.Finished;
		else if (state == RacerRaceState.Finished) _states[uuid] = RacerRaceState.Racing;
		return null;
	}

	/// <summary>
	/// Video review: race control sets when a racer passed station <paramref name="index"/>. Hand-marked racers (<paramref name="byHand"/>):
	/// their mark, made if it was never marked. Gate-timed racers: a split their gates already logged. The time must fall after their
	/// start and between the stations either side of it.
	/// </summary>
	public string? SetTime(string uuid, int index, DateTime atUtc, bool byHand)
	{
		if (Phase != RacePhase.Running && Phase != RacePhase.Ended) return "the race has not started";
		if (Gates.Count == 0 || index < 0 || index >= Gates.Count) return "no such station";
		if (!_states.TryGetValue(uuid, out var state)) return "not in this race";
		if (StartsUtc is not { } start || atUtc <= start) return "the time must be after their start";
		if (byHand)
		{
			if (!_marks.TryGetValue(uuid, out var marks)) _marks[uuid] = marks = new SortedDictionary<int, DateTime>();
			if (!marks.ContainsKey(index) && state is not (RacerRaceState.Racing or RacerRaceState.Finished)) return "add a missing station only for a driver on the course or finished";
			if (marks.Where(m => m.Key < index).Select(m => (DateTime?)m.Value).Max() is { } before && atUtc <= before) return "that is before the station ahead of it";
			if (marks.Where(m => m.Key > index).Select(m => (DateTime?)m.Value).Min() is { } after && atUtc >= after) return "that is after the station behind it";
			marks[index] = atUtc;
			_splits[uuid] = marks.Values.ToList();
			_nextGate[uuid] = marks.Keys.Max() + 1;
			if (marks.ContainsKey(Gates.Count - 1) && state == RacerRaceState.Racing) _states[uuid] = RacerRaceState.Finished;
			return null;
		}
		if (!_splits.TryGetValue(uuid, out var splits) || index >= splits.Count) return "their Co-Driver did not log that station - only logged times can be changed";
		if (index > 0 && atUtc <= splits[index - 1]) return "that is before the station ahead of it";
		if (index + 1 < splits.Count && atUtc >= splits[index + 1]) return "that is after the station behind it";
		splits[index] = atUtc;
		return null;
	}

	/// <summary>Transponder events: the stations a marshal has marked for this racer, and when.</summary>
	public IReadOnlyDictionary<int, DateTime> MarksOf(string uuid) => _marks.TryGetValue(uuid, out var m) ? m : new SortedDictionary<int, DateTime>();

	/// <summary>Where a racer is on the course, for the broadcast: straight-line distances through the remaining gates.</summary>
	public RaceProgress ProgressOf(string uuid)
	{
		var next = _nextGate.GetValueOrDefault(uuid);
		double legs = 0;
		for (var i = Math.Max(next, 0); i + 1 < Gates.Count; i++) legs += Km(Gates[i].CentreKm, Gates[i + 1].CentreKm);
		double allLegs = 0;
		for (var i = 0; i + 1 < Gates.Count; i++) allLegs += Km(Gates[i].CentreKm, Gates[i + 1].CentreKm);
		double? course = Gates.Count == 0 ? null : allLegs + (_startKm.TryGetValue(uuid, out var s0) ? Km(s0, Gates[0].CentreKm) : 0);
		var finished = _states.GetValueOrDefault(uuid) == RacerRaceState.Finished;
		if (!_last.TryGetValue(uuid, out var last) || Gates.Count == 0)
			return new RaceProgress(null, null, finished ? 0 : null, course, null, next);
		if (finished || next >= Gates.Count) return new RaceProgress(last.Km, 0, 0, course, _speed.GetValueOrDefault(uuid), Gates.Count);
		var toNext = Km(last.Km, Gates[next].CentreKm);
		return new RaceProgress(last.Km, toNext, toNext + legs, course, _speed.GetValueOrDefault(uuid), next);
	}

	private static double Km(Vec3 a, Vec3 b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));

	public bool EveryoneDone => Phase == RacePhase.Running && _field.All(u => _states[u] != RacerRaceState.Racing);

	public string? SetState(string uuid, RacerRaceState state)
	{
		if (!_states.ContainsKey(uuid)) return "not in this race";
		_states[uuid] = state;
		return null;
	}

	public string? Finish(DateTime nowUtc)
	{
		if (Phase is RacePhase.CountingDown or RacePhase.Preparing or RacePhase.Armed)
		{
			foreach (var uuid in _field.Where(u => _states[u] is RacerRaceState.Entered or RacerRaceState.Ready).ToList())
				_states[uuid] = RacerRaceState.DidNotStart;
		}
		if (Phase is not (RacePhase.Running or RacePhase.CountingDown or RacePhase.Preparing or RacePhase.Armed)) return "no race is running";
		Phase = RacePhase.Ended;
		EndedUtc = nowUtc;
		return null;
	}

	public void Reset()
	{
		Clear();
		Generation++;
		Phase = RacePhase.Idle;
	}

	public RaceState ToWire(bool collectsRuns, DateTime nowUtc) => new()
	{
		GroupId = GroupId,
		Phase = Phase,
		Generation = Generation,
		StartsAtUtcMicros = StartsUtc is { } s ? ProtocolTime.ToMicros(s) : null,
		SessionName = MatchName,
		MatchName = MatchName,
		Container = Map?.Map.Frame.Container,
		MapId = Map?.Map.Id,
		AwaitingReady = _awaiting.ToList(),
		Field = _field.ToList(),
		Standings = _field.Select(u => new RacerStanding { Uuid = u, State = _states[u], Source = StateSource.System }).ToList(),
		CollectsRuns = collectsRuns,
		ReadyAnyTime = ReadyAnyTime,
		SentUtcMicros = ProtocolTime.ToMicros(nowUtc)
	};

	private void Clear()
	{
		_states.Clear();
		_awaiting.Clear();
		_field.Clear();
		_nextGate.Clear();
		_last.Clear();
		_splits.Clear();
		_marks.Clear();
		_startKm.Clear();
		_speed.Clear();
		_frozenAt.Clear();
		_movedKm.Clear();
		_movingUtc.Clear();
		_movingToldUtc.Clear();
		Held = false;
		FrozenUtc = null;
		ResumeUtc = null;
		StartsUtc = null;
		PlannedStartUtc = null;
		EndedUtc = null;
		MatchName = null;
		Map = null;
		Gates = [];
	}

	/// <summary>Gates are in the map's frame: local coordinates of the map's container, in km.</summary>
	private static bool SameFrame(PositionUpdate update, HeldMap map)
	{
		if (update.Set != CoordinateSet.Local) return false;
		return SameContainer(update.Container, map.Map.Frame.Container);
	}

	/// <summary>
	/// The app names its zone as the HUD shows it ("Stanton2b Daymar"); a map names its container as the
	/// game does ("OOC_Stanton_2b_Daymar"). Same place if one contains the other once punctuation is
	/// gone, or if both end in the same body name. Unknown on either side is given the benefit of the doubt.
	/// </summary>
	public static bool SameContainer(string? zone, string? container)
	{
		if (string.IsNullOrWhiteSpace(zone) || string.IsNullOrWhiteSpace(container)) return true;
		static string Squash(string s) => new(s.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
		static string Last(string s) => s.Split([' ', '_', '-'], StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?.ToLowerInvariant() ?? "";
		string a = Squash(zone), b = Squash(container);
		return a.Contains(b) || b.Contains(a) || Last(zone) == Last(container);
	}
}

/// <summary>A racer's place on the course: position (map frame, km), distance to the next gate and to the finish, course length, speed.</summary>
public readonly record struct RaceProgress(Vec3? HereKm, double? ToNextKm, double? RemainingKm, double? CourseKm, double? SpeedMps, int NextGate);
