using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Channels;

namespace Uplink.Core.Broadcast;

/// <summary>
/// Builds each live event's broadcast snapshot once a second, keeps the last few minutes so the public
/// feed can run behind real time (an event's broadcast delay), writes the ticker by comparing one
/// second with the next, and streams snapshots to overlays as Server-Sent Events.
/// </summary>
public sealed class BroadcastService(CoreHub hub, CoreOptions options, ILogger<BroadcastService> log) : BackgroundService
{
	public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

	private sealed class Feed
	{
		public readonly List<(DateTime Utc, string Json)> History = [];
		public readonly List<BroadcastHappening> Ticker = [];
		public BroadcastSnapshot? Previous;
		public int DelaySeconds;
		public readonly List<(Channel<string> Channel, bool RealTime)> Watchers = [];
	}

	private readonly object _gate = new();
	private readonly Dictionary<string, Feed> _feeds = new(StringComparer.Ordinal);

	/// <summary>True when the caller may skip the delay.</summary>
	public bool IsRealTime(string? key) => !string.IsNullOrEmpty(options.OverlayKey) && key == options.OverlayKey;

	/// <summary>The Core's overlay key, or this event's stream key (from the coordinator's stream kit).</summary>
	public bool IsRealTime(string? key, string? eventId) => IsRealTime(key) || hub.StreamKeyMatches(eventId, key);

	/// <summary>The event an overlay set to "current" shows: the live event that started last, else the one finished last.</summary>
	public string? Current()
	{
		var events = hub.BroadcastableEvents();
		return events.Where(e => e.Status == Events.EventStatus.Live).OrderByDescending(e => e.FirstStartUtc ?? DateTime.MaxValue).ThenBy(e => e.StartsUtc).FirstOrDefault()?.Id
			?? events.OrderByDescending(e => e.FirstStartUtc).FirstOrDefault()?.Id;
	}

	/// <summary>The snapshot as JSON, delayed unless real time; null for an unknown or unpublished event.</summary>
	public string? Snapshot(string eventId, bool realTime)
	{
		lock (_gate)
		{
			if (_feeds.TryGetValue(eventId, out var feed) && feed.History.Count > 0) return Pick(feed, realTime);
		}
		var snapshot = hub.Broadcast(eventId);
		if (snapshot == null || snapshot.Status == "Draft") return null;
		return JsonSerializer.Serialize(snapshot, Json);
	}

	public async Task StreamAsync(string eventId, bool realTime, HttpResponse response, CancellationToken token)
	{
		var channel = Channel.CreateBounded<string>(new BoundedChannelOptions(4) { FullMode = BoundedChannelFullMode.DropOldest });
		lock (_gate)
		{
			if (!_feeds.TryGetValue(eventId, out var feed)) _feeds[eventId] = feed = new Feed();
			feed.Watchers.Add((channel, realTime));
		}
		try
		{
			response.Headers.ContentType = "text/event-stream";
			response.Headers.CacheControl = "no-cache";
			response.Headers["X-Accel-Buffering"] = "no";
			await response.WriteAsync(": connected\n\n", token);
			if (Snapshot(eventId, realTime) is { } first) await response.WriteAsync("event: snapshot\ndata: " + first + "\n\n", token);
			await response.Body.FlushAsync(token);
			await foreach (var json in channel.Reader.ReadAllAsync(token))
			{
				await response.WriteAsync("event: snapshot\ndata: " + json + "\n\n", token);
				await response.Body.FlushAsync(token);
			}
		}
		catch (OperationCanceledException) { }
		finally
		{
			lock (_gate) if (_feeds.TryGetValue(eventId, out var feed)) feed.Watchers.RemoveAll(w => w.Channel == channel);
		}
	}

	protected override async Task ExecuteAsync(CancellationToken token)
	{
		using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
		while (await timer.WaitForNextTickAsync(token))
		{
			try { Step(); }
			catch (Exception ex) { log.LogWarning(ex, "broadcast step failed"); }
		}
	}

	/// <summary>One second of broadcast: snapshot every event worth showing, and every event someone is watching.</summary>
	public void Step()
	{
		List<string> ids;
		lock (_gate) ids = _feeds.Where(f => f.Value.Watchers.Count > 0).Select(f => f.Key).ToList();
		ids = ids.Union(hub.BroadcastableEvents().Select(e => e.Id)).ToList();
		foreach (var id in ids)
		{
			var snapshot = hub.Broadcast(id);
			if (snapshot == null || snapshot.Status == "Draft") continue;
			try { hub.SendPlaces(snapshot); }
			catch (Exception ex) { log.LogWarning(ex, "sending places failed"); }
			lock (_gate)
			{
				if (!_feeds.TryGetValue(id, out var feed)) _feeds[id] = feed = new Feed();
				feed.Ticker.InsertRange(0, Happenings(feed.Previous, snapshot));
				if (feed.Ticker.Count > 40) feed.Ticker.RemoveRange(40, feed.Ticker.Count - 40);
				feed.Previous = snapshot;
				snapshot.Ticker = feed.Ticker.ToList();
				feed.DelaySeconds = hub.EventDelaySeconds(id);
				feed.History.Add((snapshot.NowUtc, JsonSerializer.Serialize(snapshot, Json)));
				var keep = snapshot.NowUtc.AddSeconds(-(feed.DelaySeconds + 5));
				feed.History.RemoveAll(h => h.Utc < keep);
				foreach (var (channel, realTime) in feed.Watchers)
					if (Pick(feed, realTime) is { } json) channel.Writer.TryWrite(json);
			}
		}
		lock (_gate)
		{
			// Forget feeds nobody watches and that have gone quiet.
			foreach (var gone in _feeds.Where(f => f.Value.Watchers.Count == 0 && !ids.Contains(f.Key)).Select(f => f.Key).ToList()) _feeds.Remove(gone);
		}
	}

	private static string? Pick(Feed feed, bool realTime)
	{
		if (feed.History.Count == 0) return null;
		if (realTime || feed.DelaySeconds <= 0) return feed.History[^1].Json;
		var target = feed.History[^1].Utc.AddSeconds(-feed.DelaySeconds);
		var pick = feed.History.LastOrDefault(h => h.Utc <= target);
		if (pick.Json == null) return null; // not enough history yet: show nothing rather than real time
		// Mark how far behind it is.
		var snapshot = JsonSerializer.Deserialize<BroadcastSnapshot>(pick.Json, Json)!;
		snapshot.DelaySeconds = feed.DelaySeconds;
		return JsonSerializer.Serialize(snapshot, Json);
	}

	private static IEnumerable<BroadcastHappening> Happenings(BroadcastSnapshot? before, BroadcastSnapshot now)
	{
		if (before == null) yield break;
		var old = before.Drivers.ToDictionary(d => d.RsiHandle, StringComparer.OrdinalIgnoreCase);
		var list = new List<BroadcastHappening>();
		foreach (var d in now.Drivers)
		{
			if (!old.TryGetValue(d.RsiHandle, out var was)) continue;
			if (d.State == "Racing" && was.State != "Racing")
				list.Add(new(now.NowUtc, "start", d.RsiHandle, $"{d.DisplayName} is away (start #{d.StartOrder})"));
			if (d.CheckpointsPassed > was.CheckpointsPassed && d.State != "Finished" && d.SplitsMs.Count > 0)
				list.Add(new(now.NowUtc, "checkpoint", d.RsiHandle,
					$"{d.DisplayName} · checkpoint {d.CheckpointsPassed}/{d.Checkpoints} · {Time(d.SplitsMs[^1])}{Delta(d.LastSplitDeltaMs)}"));
			if (d.State == "Finished" && was.State != "Finished" && d.ElapsedMs is { } t)
				list.Add(new(now.NowUtc, "finish", d.RsiHandle,
					$"{d.DisplayName} finishes P{d.Position} · {Time(t)}{(d.GapToLeaderMs is > 0 ? $" · +{Time(d.GapToLeaderMs.Value)}" : d.Position == 1 ? " · fastest" : "")}"));
			if (d.State is "DidNotFinish" or "Withdrawn" or "Dead" or "Stranded" && d.State != was.State)
				list.Add(new(now.NowUtc, "out", d.RsiHandle, $"{d.DisplayName} is out ({Words(d.State)})"));
			if (d.PenaltyMs != was.PenaltyMs && d.PenaltyMs > 0)
				list.Add(new(now.NowUtc, "penalty", d.RsiHandle, $"{d.DisplayName} · {d.PenaltyMs / 1000.0:0.#} s penalty"));
		}
		list.Reverse();
		foreach (var h in list) yield return h;
	}

	public static string Time(long ms)
	{
		var t = TimeSpan.FromMilliseconds(Math.Abs(ms));
		return (ms < 0 ? "-" : "") + (t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}.{t.Milliseconds:000}" : $"{t.Minutes}:{t.Seconds:00}.{t.Milliseconds:000}");
	}

	private static string Delta(long? ms) => ms is not { } d ? "" : d == 0 ? " · fastest" : $" · +{d / 1000.0:0.000}";

	private static string Words(string state) => state switch
	{
		"DidNotFinish" => "did not finish",
		"Withdrawn" => "withdrawn",
		"Dead" => "destroyed",
		"Stranded" => "stranded",
		_ => state
	};
}
