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
public sealed class Race(string lobbyId)
{
	public string LobbyId { get; } = lobbyId;
	public string RaceId { get; private set; } = "";
	public long Generation { get; private set; }
	public RacePhase Phase { get; private set; } = RacePhase.Idle;
	public DateTime? StartsUtc { get; private set; }
	public DateTime? EndedUtc { get; private set; }
	public string? MatchName { get; private set; }
	public HeldMap? Map { get; private set; }
	public IReadOnlyList<GateGeometry> Gates { get; private set; } = [];

	private readonly Dictionary<string, RacerRaceState> _states = new(StringComparer.Ordinal);
	private readonly HashSet<string> _awaiting = new(StringComparer.Ordinal);
	private readonly List<string> _field = [];
	private readonly Dictionary<string, int> _nextGate = new(StringComparer.Ordinal);
	private readonly Dictionary<string, (Vec3 Km, DateTime Utc)> _last = new(StringComparer.Ordinal);
	private readonly Dictionary<string, List<DateTime>> _splits = new(StringComparer.Ordinal);

	public IReadOnlyDictionary<string, RacerRaceState> States => _states;
	public IReadOnlyList<string> Field => _field;
	public IReadOnlyDictionary<string, List<DateTime>> Splits => _splits;

	public string? Prepare(IEnumerable<string> racers, string? matchName, HeldMap? map, DateTime nowUtc)
	{
		if (Phase is RacePhase.CountingDown or RacePhase.Running) return "a race is under way - finish or reset it first";
		Clear();
		Generation++;
		RaceId = $"{nowUtc:yyyyMMdd-HHmmss}-{LobbyId[..6]}";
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
		if (!RacePhases.CollectsReadiness(Phase)) return "this race is not taking confirmations now";
		if (!_states.ContainsKey(uuid)) return "you are not in this race";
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

	public string? Countdown(double seconds, DateTime nowUtc)
	{
		if (Phase != RacePhase.Preparing && Phase != RacePhase.Armed) return "prepare the race first";
		var ready = _field.Where(u => _states[u] == RacerRaceState.Ready).ToList();
		if (ready.Count == 0) return "nobody has confirmed ready yet";
		foreach (var uuid in _field.Where(u => _states[u] != RacerRaceState.Ready).ToList())
			_states[uuid] = RacerRaceState.DidNotStart;
		_awaiting.Clear();
		StartsUtc = nowUtc.AddSeconds(Math.Clamp(seconds, 3, 120));
		Phase = RacePhase.CountingDown;
		return null;
	}

	/// <summary>Moves the clock on. True when something changed that racers should hear about.</summary>
	public bool Tick(DateTime nowUtc)
	{
		if (Phase == RacePhase.CountingDown && StartsUtc is { } start && nowUtc >= start)
		{
			Phase = RacePhase.Running;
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
		var had = _last.TryGetValue(update.Uuid, out var previous);
		_last[update.Uuid] = (here, at);
		if (!had || at <= previous.Utc || (at - previous.Utc).TotalSeconds > 10) return false;

		var index = _nextGate[update.Uuid];
		var crossed = Gates[index].Crossed(previous.Km, previous.Utc, here, at);
		if (crossed is not { } crossing || crossing.Utc < start) return false;

		_splits[update.Uuid].Add(crossing.Utc);
		_nextGate[update.Uuid] = index + 1;
		if (index + 1 >= Gates.Count) _states[update.Uuid] = RacerRaceState.Finished;
		return true;
	}

	public bool EveryoneDone => Phase == RacePhase.Running && _field.All(u => _states[u] != RacerRaceState.Racing);

	public string? SetState(string uuid, RacerRaceState state)
	{
		if (!_states.ContainsKey(uuid)) return "not in this race";
		_states[uuid] = state;
		return null;
	}

	public string? Finish(DateTime nowUtc)
	{
		if (Phase is not (RacePhase.Running or RacePhase.CountingDown)) return "no race is running";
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
		GroupId = LobbyId,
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
		ReadyAnyTime = false,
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
		StartsUtc = null;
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
