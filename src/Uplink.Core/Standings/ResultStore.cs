using Uplink.Core.Storage;

namespace Uplink.Core.Standings;

public sealed class RaceEntry
{
	public string Uuid { get; set; } = "";
	public string RsiHandle { get; set; } = "";
	public string DisplayName { get; set; } = "";
	/// <summary>Finished, DidNotFinish, DidNotStart, Withdrawn, Dead, Stranded.</summary>
	public string Outcome { get; set; } = "";
	public int? Position { get; set; }
	/// <summary>From this racer's own start to the finish gate, in milliseconds, penalties included.</summary>
	public long? ElapsedMs { get; set; }
	/// <summary>This racer's start (the shared start, or their slot in a staggered event).</summary>
	public DateTime? StartUtc { get; set; }
	/// <summary>Officials' time penalty, included in ElapsedMs.</summary>
	public long PenaltyMs { get; set; }
	public string? PenaltyReason { get; set; }
	public int? StartOrder { get; set; }
	public string? DiscordHandle { get; set; }
	public List<long> SplitsMs { get; set; } = [];
}

public sealed class RaceResult
{
	public string RaceId { get; set; } = "";
	public string LobbyId { get; set; } = "";
	public string LobbyName { get; set; } = "";
	public string? EventId { get; set; }
	public string? SeriesId { get; set; }
	/// <summary>"Lobby", "PointToPoint" or "Staggered".</summary>
	public string Format { get; set; } = "Lobby";
	public string Name { get; set; } = "";
	public Guid? MapId { get; set; }
	public string? MapName { get; set; }
	public string? Location { get; set; }
	public int GateCount { get; set; }
	public DateTime StartUtc { get; set; }
	public DateTime EndUtc { get; set; }
	public bool Public { get; set; } = true;
	public List<RaceEntry> Entries { get; set; } = [];
}

public sealed class ResultFile
{
	public List<RaceResult> Races { get; set; } = [];
}

public sealed record SeriesRow(int Rank, string Uuid, string RsiHandle, string DisplayName, int EventsFinished, int EventsEntered, long TotalMs, IReadOnlyList<long?> EventTimesMs);

public sealed record LeaderboardRow(int Rank, string RsiHandle, string DisplayName, long BestMs, string RaceId, DateTime SetUtc, int Finishes);

/// <summary>Finished races, kept for the website's results and leaderboard pages.</summary>
public sealed class ResultStore
{
	private readonly JsonFile<ResultFile> _file;
	private readonly List<RaceResult> _races;
	private readonly object _gate = new();

	public ResultStore(CoreOptions options)
	{
		_file = new JsonFile<ResultFile>(options.PathIn("results.json"));
		_races = _file.Load().Races;
	}

	/// <summary>Raised after results change (a race stored, or made public or private).</summary>
	public event Action? Changed;

	public void Add(RaceResult result)
	{
		lock (_gate)
		{
			_races.RemoveAll(r => r.RaceId == result.RaceId); // re-stored after a penalty
			_races.Add(result);
			_file.Save(new ResultFile { Races = _races });
		}
		Changed?.Invoke();
	}

	/// <summary>Every public result, oldest first.</summary>
	public IReadOnlyList<RaceResult> AllPublic()
	{
		lock (_gate) return _races.Where(r => r.Public).OrderBy(r => r.StartUtc).ToList();
	}

	public bool SetPublic(string raceId, bool isPublic)
	{
		lock (_gate)
		{
			var race = _races.FirstOrDefault(r => r.RaceId == raceId);
			if (race == null) return false;
			race.Public = isPublic;
			_file.Save(new ResultFile { Races = _races });
		}
		Changed?.Invoke();
		return true;
	}

	public IReadOnlyList<RaceResult> Recent(int limit, string? eventId = null, Guid? mapId = null, bool includePrivate = false)
	{
		lock (_gate)
		{
			return _races
				.Where(r => includePrivate || r.Public)
				.Where(r => eventId == null || r.EventId == eventId)
				.Where(r => mapId == null || r.MapId == mapId)
				.OrderByDescending(r => r.EndUtc)
				.Take(Math.Clamp(limit, 1, 500))
				.ToList();
		}
	}

	public RaceResult? Find(string raceId)
	{
		lock (_gate) return _races.FirstOrDefault(r => r.RaceId == raceId);
	}

	/// <summary>
	/// Season standings: each racer's times added up over the series' events, in event order. Ranked by
	/// events finished (most first), then total time. How a missed race or DNF should count is still an
	/// open decision for the series; until it is made, it simply counts as not finished.
	/// </summary>
	public (IReadOnlyList<RaceResult> Events, IReadOnlyList<SeriesRow> Rows) Series(string seriesId)
	{
		lock (_gate)
		{
			var events = _races.Where(r => r.Public && r.SeriesId == seriesId).OrderBy(r => r.StartUtc).ToList();
			var racers = events.SelectMany(r => r.Entries).GroupBy(e => e.Uuid);
			var rows = racers.Select(g =>
			{
				var first = g.First();
				var times = events.Select(r => r.Entries.FirstOrDefault(e => e.Uuid == g.Key && e.Outcome == "Finished")?.ElapsedMs).ToList();
				return (Uuid: g.Key, first.RsiHandle, first.DisplayName, Finished: times.Count(t => t.HasValue), Entered: g.Count(), Total: times.Sum(t => t ?? 0), Times: times);
			})
			.OrderByDescending(x => x.Finished).ThenBy(x => x.Total)
			.Select((x, i) => new SeriesRow(i + 1, x.Uuid, x.RsiHandle, x.DisplayName, x.Finished, x.Entered, x.Total, x.Times))
			.ToList();
			return (events, rows);
		}
	}

	/// <summary>Each racer's best finishing time on one track, fastest first.</summary>
	public IReadOnlyList<LeaderboardRow> Leaderboard(Guid mapId, int limit, string? eventId = null)
	{
		lock (_gate)
		{
			var finishes = _races
				.Where(r => r.Public && r.MapId == mapId && (eventId == null || r.EventId == eventId))
				.SelectMany(r => r.Entries.Where(e => e.Outcome == "Finished" && e.ElapsedMs.HasValue).Select(e => (Race: r, Entry: e)))
				.GroupBy(x => x.Entry.Uuid)
				.Select(g =>
				{
					var best = g.OrderBy(x => x.Entry.ElapsedMs).First();
					return (best.Entry, best.Race, Count: g.Count());
				})
				.OrderBy(x => x.Entry.ElapsedMs)
				.Take(Math.Clamp(limit, 1, 500))
				.ToList();
			return finishes.Select((x, i) => new LeaderboardRow(i + 1, x.Entry.RsiHandle, x.Entry.DisplayName, x.Entry.ElapsedMs!.Value, x.Race.RaceId, x.Race.StartUtc, x.Count)).ToList();
		}
	}
}
