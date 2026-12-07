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
	/// <summary>From the start signal to the finish gate, in milliseconds.</summary>
	public long? ElapsedMs { get; set; }
	public List<long> SplitsMs { get; set; } = [];
}

public sealed class RaceResult
{
	public string RaceId { get; set; } = "";
	public string LobbyId { get; set; } = "";
	public string LobbyName { get; set; } = "";
	public string? EventId { get; set; }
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

	public void Add(RaceResult result)
	{
		lock (_gate)
		{
			_races.Add(result);
			_file.Save(new ResultFile { Races = _races });
		}
	}

	public bool SetPublic(string raceId, bool isPublic)
	{
		lock (_gate)
		{
			var race = _races.FirstOrDefault(r => r.RaceId == raceId);
			if (race == null) return false;
			race.Public = isPublic;
			_file.Save(new ResultFile { Races = _races });
			return true;
		}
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
