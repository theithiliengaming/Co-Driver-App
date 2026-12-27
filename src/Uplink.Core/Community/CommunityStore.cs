using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.Community;

public sealed class CommunityFile
{
	public Dictionary<Guid, CommunityTrackSettings> Tracks { get; set; } = [];
	/// <summary>Each racer's best on each track (one time per racer).</summary>
	public Dictionary<Guid, List<CommunityTime>> Bests { get; set; } = [];
	/// <summary>Finished runs on each track, counted.</summary>
	public Dictionary<Guid, int> Runs { get; set; } = [];
	/// <summary>Who follows each track (alerts on a new record).</summary>
	public Dictionary<Guid, List<string>> Followers { get; set; } = [];
	/// <summary>Who wants alerts for every track.</summary>
	public List<string> AlertsAll { get; set; } = [];
	/// <summary>The latest new records, newest first.</summary>
	public List<CommunityAlert> Alerts { get; set; } = [];
}

/// <summary>What a finished run did to the board.</summary>
public sealed record CommunityRecordOutcome(bool PersonalBest, bool TrackRecord, long? PreviousRecordMs, long? PreviousBestMs, int Rank);

/// <summary>
/// v2.1 Community Tracks, kept in community.json in the data folder: each track's settings, every racer's best on each
/// track (the leaderboards), run counts, followers and the latest new records.
/// </summary>
public sealed class CommunityStore
{
	public const int KeepAlerts = 50;
	private readonly JsonFile<CommunityFile> _file;
	private readonly CommunityFile _data;
	private readonly object _gate = new();

	public CommunityStore(CoreOptions options)
	{
		_file = new JsonFile<CommunityFile>(options.PathIn("community.json"));
		_data = _file.Load();
	}

	private void Save() => _file.Save(_data);

	public IReadOnlyList<CommunityTrackSettings> All { get { lock (_gate) return _data.Tracks.Values.ToList(); } }

	public CommunityTrackSettings? Settings(Guid track) { lock (_gate) return _data.Tracks.GetValueOrDefault(track); }

	public void Put(CommunityTrackSettings settings) { lock (_gate) { _data.Tracks[settings.TrackId] = settings; Save(); } }

	/// <summary>The board, best first (ties: whoever set it first).</summary>
	public List<CommunityTime> Board(Guid track, int top = int.MaxValue)
	{
		lock (_gate) return (_data.Bests.GetValueOrDefault(track) ?? []).OrderBy(t => t.TimeMs).ThenBy(t => t.SetUtc).Take(top).ToList();
	}

	public CommunityTime? BestOf(Guid track, string uuid) { lock (_gate) return _data.Bests.GetValueOrDefault(track)?.FirstOrDefault(t => t.Uuid == uuid); }

	public int Runs(Guid track) { lock (_gate) return _data.Runs.GetValueOrDefault(track); }

	public int Racers(Guid track) { lock (_gate) return _data.Bests.GetValueOrDefault(track)?.Count ?? 0; }

	/// <summary>A finished run: counted, and kept when it's the racer's best. Says whether it beat their best or the track's record.</summary>
	public CommunityRecordOutcome Finished(Guid track, CommunityTime run)
	{
		lock (_gate)
		{
			_data.Runs[track] = _data.Runs.GetValueOrDefault(track) + 1;
			if (!_data.Bests.TryGetValue(track, out var bests)) _data.Bests[track] = bests = [];
			long? record = bests.Count == 0 ? null : bests.Min(t => t.TimeMs);
			var mine = bests.FirstOrDefault(t => t.Uuid == run.Uuid);
			long? previous = mine?.TimeMs;
			bool personal = mine == null || run.TimeMs < mine.TimeMs;
			if (personal)
			{
				if (mine != null) bests.Remove(mine);
				bests.Add(run);
			}
			bool trackRecord = personal && (record == null || run.TimeMs < record);
			Save();
			return new CommunityRecordOutcome(personal, trackRecord, record, previous, CommunityRules.Rank(bests.Where(t => t.Uuid != run.Uuid), Math.Min(run.TimeMs, previous ?? long.MaxValue)));
		}
	}

	/// <summary>Takes a racer's time off a track's board (staff).</summary>
	public bool RemoveTime(Guid track, string uuid)
	{
		lock (_gate)
		{
			if (_data.Bests.GetValueOrDefault(track)?.RemoveAll(t => t.Uuid == uuid) is not > 0) return false;
			Save();
			return true;
		}
	}

	public void Alert(CommunityAlert alert)
	{
		lock (_gate)
		{
			_data.Alerts.Insert(0, alert);
			if (_data.Alerts.Count > KeepAlerts) _data.Alerts.RemoveRange(KeepAlerts, _data.Alerts.Count - KeepAlerts);
			Save();
		}
	}

	/// <summary>Follow (or stop following) one track, or every track when <paramref name="track"/> is null.</summary>
	public void Follow(string uuid, Guid? track, bool on)
	{
		lock (_gate)
		{
			List<string> list;
			if (track is { } t)
			{
				if (_data.Followers.TryGetValue(t, out var had)) list = had;
				else _data.Followers[t] = list = [];
			}
			else list = _data.AlertsAll;
			list.Remove(uuid);
			if (on) list.Add(uuid);
			Save();
		}
	}

	public bool Follows(string uuid, Guid track) { lock (_gate) return _data.Followers.GetValueOrDefault(track)?.Contains(uuid) == true; }

	public bool FollowsAll(string uuid) { lock (_gate) return _data.AlertsAll.Contains(uuid); }

	/// <summary>The latest new records on tracks this racer follows (or every track when they follow all).</summary>
	public List<CommunityAlert> AlertsFor(string uuid, int take = 10)
	{
		lock (_gate)
		{
			bool all = _data.AlertsAll.Contains(uuid);
			return _data.Alerts.Where(a => all || _data.Followers.GetValueOrDefault(a.TrackId)?.Contains(uuid) == true).Take(take).ToList();
		}
	}
}
