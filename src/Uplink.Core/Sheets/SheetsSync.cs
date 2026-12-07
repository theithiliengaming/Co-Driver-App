using System.Net.Http.Json;
using System.Text.Json;
using Uplink.Core.Broadcast;
using Uplink.Core.Events;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Core.Standings;

namespace Uplink.Core.Sheets;

/// <summary>
/// Keeps a Google Sheet in step with the Core: racers, events, entries, results, season standings and
/// track leaderboards, one tab each. The Core sends whole tables to an Apps Script web app bound to the
/// sheet (website/google-sheets/Code.gs), a few seconds after anything changes and once an hour.
/// The Core stays the source of truth; the sheet is a copy for embeds, Discord bots and spreadsheets.
/// </summary>
public sealed class SheetsSync : BackgroundService
{
	public sealed record Table(string[] Headers, List<object?[]> Rows);

	private readonly CoreOptions _options;
	private readonly RacerRegistry _racers;
	private readonly EventStore _events;
	private readonly ResultStore _results;
	private readonly MapLibrary _maps;
	private readonly ILogger<SheetsSync> _log;
	private readonly HttpClient _http;
	private readonly object _gate = new();
	private DateTime? _dirtySince = DateTime.UtcNow; // push once at start
	private DateTime _lastPush = DateTime.MinValue;
	private DateTime _retryAfter = DateTime.MinValue;

	public string? LastError { get; private set; }
	public DateTime? LastSuccessUtc { get; private set; }
	public bool Enabled => !string.IsNullOrWhiteSpace(_options.SheetsWebhookUrl);

	public SheetsSync(CoreOptions options, RacerRegistry racers, EventStore events, ResultStore results, MapLibrary maps, ILogger<SheetsSync> log, HttpClient? http = null)
	{
		_options = options;
		_racers = racers;
		_events = events;
		_results = results;
		_maps = maps;
		_log = log;
		_http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
		racers.Changed += _ => MarkDirty();
		events.Changed += MarkDirty;
		results.Changed += MarkDirty;
	}

	public void MarkDirty()
	{
		lock (_gate) _dirtySince ??= DateTime.UtcNow;
	}

	protected override async Task ExecuteAsync(CancellationToken token)
	{
		if (!Enabled)
		{
			_log.LogInformation("Google Sheet sync is off (Core:SheetsWebhookUrl is empty)");
			return;
		}
		using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));
		while (await timer.WaitForNextTickAsync(token))
		{
			var now = DateTime.UtcNow;
			bool due;
			lock (_gate) due = now >= _retryAfter && ((_dirtySince is { } d && now - d >= TimeSpan.FromSeconds(5)) || now - _lastPush >= TimeSpan.FromHours(1));
			if (due) await PushAsync(token);
		}
	}

	/// <summary>Sends every table now. Returns null on success, else the problem.</summary>
	public async Task<string?> PushAsync(CancellationToken token = default)
	{
		if (!Enabled) return "Google Sheet sync is off: set Core__SheetsWebhookUrl and Core__SheetsWebhookSecret";
		DateTime? marked;
		lock (_gate) { marked = _dirtySince; _dirtySince = null; }
		try
		{
			var body = new { secret = _options.SheetsWebhookSecret, generatedUtc = DateTime.UtcNow, tables = Tables() };
			using var response = await _http.PostAsJsonAsync(_options.SheetsWebhookUrl, body, BroadcastService.Json, token);
			var text = await response.Content.ReadAsStringAsync(token);
			if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"HTTP {(int)response.StatusCode}");
			using var doc = JsonDocument.Parse(text);
			if (!doc.RootElement.TryGetProperty("ok", out var ok) || !ok.GetBoolean())
				throw new InvalidOperationException(doc.RootElement.TryGetProperty("error", out var e) ? e.GetString() : "the sheet said no");
			lock (_gate) { _lastPush = DateTime.UtcNow; _retryAfter = DateTime.MinValue; }
			LastSuccessUtc = DateTime.UtcNow;
			LastError = null;
			return null;
		}
		catch (Exception ex) when (ex is not OperationCanceledException || !token.IsCancellationRequested)
		{
			var message = ex is JsonException ? "the web app did not answer with JSON - check its URL and that it is deployed for \"Anyone\"" : ex.Message;
			LastError = message;
			lock (_gate) { _dirtySince ??= marked ?? DateTime.UtcNow; _retryAfter = DateTime.UtcNow.AddMinutes(1); }
			_log.LogWarning("Google Sheet sync failed: {Message} (retrying in a minute)", message);
			return message;
		}
	}

	/// <summary>The tables, as the sheet shows them. Times come as text (m:ss.fff) and as milliseconds.</summary>
	public Dictionary<string, Table> Tables()
	{
		var racers = _racers.All.OrderBy(r => r.RsiHandle, StringComparer.OrdinalIgnoreCase).ToList();
		var events = _events.List(true);
		var results = _results.AllPublic();
		static string? T(long? ms) => ms is { } v ? BroadcastService.Time(v) : null;
		static string D(DateTime? d) => d is { } v ? v.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";

		var finishesBy = results.SelectMany(r => r.Entries).GroupBy(e => e.Uuid).ToDictionary(g => g.Key, g => (Entered: g.Count(), Finished: g.Count(e => e.Outcome == "Finished")));
		var tables = new Dictionary<string, Table>
		{
			["Racers"] = new(["RSI handle", "Display name", "Discord", "Uplink id", "Website member", "Enabled", "Joined (UTC)", "Last seen (UTC)", "Races entered", "Races finished"],
				racers.Select(r => new object?[]
				{
					r.RsiHandle, r.DisplayName, r.DiscordHandle, r.Uuid, r.WebsiteMemberId, r.Enabled, D(r.CreatedUtc), D(r.LastSeenUtc),
					finishesBy.GetValueOrDefault(r.Uuid).Entered, finishesBy.GetValueOrDefault(r.Uuid).Finished
				}).ToList()),

			["Events"] = new(["Event id", "Name", "Type", "Status", "Starts (UTC)", "Track", "Location", "Vehicle", "Series", "Entrants", "Start gap (s)", "Countdown (s)", "Broadcast delay (s)", "Result race id"],
				events.Select(e =>
				{
					var map = e.Track is { } t ? _maps.Find(t) : null;
					return new object?[]
					{
						e.Id, e.Name, e.Type.ToString(), e.Status.ToString(), D(e.StartsUtc), map?.Map.Name, map?.Map.Location, e.Vehicle, e.SeriesId,
						e.Field.Count(), e.StartGapSeconds, e.CountdownSeconds, e.BroadcastDelaySeconds, e.ResultRaceId
					};
				}).ToList()),

			["Entries"] = new(["Event id", "Event", "Start order", "RSI handle", "Display name", "Discord", "Registered (UTC)", "Withdrawn", "Penalty (s)", "Penalty reason"],
				events.SelectMany(e => e.Entries.OrderBy(x => x.Withdrawn).ThenBy(x => x.StartOrder ?? int.MaxValue).ThenBy(x => x.RegisteredUtc).Select(x => new object?[]
				{
					e.Id, e.Name, x.StartOrder, x.RsiHandle, x.DisplayName, x.DiscordHandle, D(x.RegisteredUtc), x.Withdrawn, x.PenaltyMs / 1000.0, x.PenaltyReason
				})).ToList()),

			["Results"] = new(["Race id", "Event id", "Series", "Format", "Race", "Track", "Location", "Date (UTC)", "Position", "RSI handle", "Display name", "Outcome",
				"Time", "Time (ms)", "Gap", "Penalty (s)", "Penalty reason", "Start order", "Start (UTC)", "Splits"],
				results.SelectMany(r =>
				{
					var winner = r.Entries.Where(e => e.Position == 1).Select(e => e.ElapsedMs).FirstOrDefault();
					return r.Entries.OrderBy(e => e.Position ?? int.MaxValue).ThenBy(e => e.StartOrder).Select(e => new object?[]
					{
						r.RaceId, r.EventId, r.SeriesId, r.Format, r.Name, r.MapName, r.Location, D(r.StartUtc), e.Position, e.RsiHandle, e.DisplayName, e.Outcome,
						T(e.ElapsedMs), e.ElapsedMs, e.ElapsedMs is { } t && winner is { } w && t > w ? "+" + T(t - w) : null,
						e.PenaltyMs / 1000.0, e.PenaltyReason, e.StartOrder, D(e.StartUtc), string.Join(" | ", e.SplitsMs.Select(s => T(s)))
					});
				}).ToList()),

			["Standings"] = new(["Series", "Rank", "RSI handle", "Display name", "Events finished", "Events entered", "Total time", "Total (ms)", "Gap", "Event times"],
				results.Where(r => r.SeriesId != null).Select(r => r.SeriesId!).Distinct().SelectMany(series =>
				{
					var (evs, rows) = _results.Series(series);
					var leader = rows.FirstOrDefault();
					return rows.Select(x => new object?[]
					{
						series, x.Rank, x.RsiHandle, x.DisplayName, x.EventsFinished, x.EventsEntered, T(x.TotalMs), x.TotalMs,
						leader != null && x.EventsFinished == leader.EventsFinished && x.TotalMs > leader.TotalMs ? "+" + T(x.TotalMs - leader.TotalMs) : null,
						string.Join(" | ", x.EventTimesMs.Select((t, i) => $"{evs[i].Name}: {(t is { } v ? T(v) : "—")}"))
					});
				}).ToList()),

			["Leaderboards"] = new(["Track id", "Track", "Location", "Rank", "RSI handle", "Display name", "Best time", "Best (ms)", "Race id", "Set (UTC)", "Finishes"],
				results.Where(r => r.MapId != null).GroupBy(r => r.MapId!.Value).SelectMany(g =>
				{
					var first = g.Last();
					return _results.Leaderboard(g.Key, 100).Select(x => new object?[]
					{
						g.Key.ToString(), first.MapName, first.Location, x.Rank, x.RsiHandle, x.DisplayName, T(x.BestMs), x.BestMs, x.RaceId, D(x.SetUtc), x.Finishes
					});
				}).ToList())
		};
		return tables;
	}
}
