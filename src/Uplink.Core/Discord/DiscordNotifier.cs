using Uplink.Protocol;
using System.Net.Http.Json;
using System.Threading.Channels;
using Uplink.Core.Broadcast;
using Uplink.Core.Events;
using Uplink.Core.Standings;

namespace Uplink.Core.Discord;

/// <summary>
/// Posts to a Discord channel through a webhook: "event is live" when officials press Start Race, the
/// classification when an event's result is stored (again, marked updated, after a penalty), and the season
/// standings after each result. Interstellar colours: orange #F58A42, cyan #5CE1E6.
/// </summary>
public sealed class DiscordNotifier : BackgroundService
{
	private const int Orange = 0xF58A42, Cyan = 0x5CE1E6;
	private readonly CoreOptions _options;
	private readonly ResultStore _results;
	private readonly MapsFacade _maps;
	private readonly ILogger<DiscordNotifier> _log;
	private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(20) };
	private readonly Channel<object> _queue = Channel.CreateUnbounded<object>();
	private readonly HashSet<string> _posted = new(StringComparer.Ordinal);

	public bool Enabled => !string.IsNullOrWhiteSpace(_options.DiscordWebhookUrl);

	/// <summary>The two things the notifier needs from the map library, kept small for testing.</summary>
	public sealed record MapsFacade(Func<Guid?, string?> TrackName);

	public DiscordNotifier(CoreOptions options, CoreHub hub, ResultStore results, MapsFacade maps, ILogger<DiscordNotifier> log)
	{
		_options = options;
		_results = results;
		_maps = maps;
		_log = log;
		if (!string.IsNullOrWhiteSpace(_options.DiscordSupportWebhookUrl))
			hub.SupportRequested += t => _queue.Writer.TryWrite(new SupportPost(t));
		if (!Enabled) return;
		hub.RaceFinished += r => { if (r.EventId != null && r.Public) _queue.Writer.TryWrite(r); };
		hub.EventStarted += e => _queue.Writer.TryWrite(Started(e));
	}

	protected override async Task ExecuteAsync(CancellationToken token)
	{
		if (!Enabled && string.IsNullOrWhiteSpace(_options.DiscordSupportWebhookUrl)) { _log.LogInformation("Discord posts are off (Core:DiscordWebhookUrl is empty)"); return; }
		await foreach (var item in _queue.Reader.ReadAllAsync(token))
		{
			try
			{
				if (item is RaceResult result)
				{
					await Post(ResultsMessage(result), token);
					if (result.SeriesId != null) await Post(SeasonMessage(result.SeriesId), token);
				}
				else if (item is SupportPost support) await Post(SupportMessage(support.Ticket), token, _options.DiscordSupportWebhookUrl);
				else await Post(item, token);
			}
			catch (Exception ex) when (ex is not OperationCanceledException)
			{
				_log.LogWarning("Discord post failed: {Message}", ex.Message);
			}
			await Task.Delay(1000, token); // stay well inside Discord's webhook rate limit
		}
	}

	private sealed record SupportPost(SupportTicket Ticket);

	/// <summary>A support request, for the staff channel: who, the topic, and what they wrote (mentions in it can't ping anyone).</summary>
	private object SupportMessage(SupportTicket t) => new
	{
		content = string.IsNullOrWhiteSpace(_options.DiscordSupportMention) ? null : _options.DiscordSupportMention,
		allowed_mentions = new { parse = new[] { "roles" } },
		embeds = new[]
		{
			new
			{
				title = $"🆘 Support request · {t.Topic}",
				description = (t.Message.Length > 1800 ? t.Message[..1800] + "…" : t.Message).Replace("@", "@\u200b"),
				color = Orange,
				fields = new[] { new { name = "From", value = $"{t.RsiHandle} ({t.Name})", inline = true }, new { name = "Request", value = t.Id, inline = true } },
				footer = Footer
			}
		}
	};

	private async Task Post(object message, CancellationToken token, string? url = null)
	{
		using var response = await _http.PostAsJsonAsync(url ?? _options.DiscordWebhookUrl, message, token);
		if (!response.IsSuccessStatusCode)
			_log.LogWarning("Discord answered {Status}: {Body}", (int)response.StatusCode, await response.Content.ReadAsStringAsync(token));
	}

	private object Started(RaceEvent ev)
	{
		var first = ev.FirstStartUtc ?? DateTime.UtcNow;
		var unix = new DateTimeOffset(first, TimeSpan.Zero).ToUnixTimeSeconds();
		var field = ev.Field.Count();
		var lines = new List<string>
		{
			ev.Type == EventType.Staggered
				? $"Staggered start · {field} drivers, one every {ev.StartGapSeconds} s · first away <t:{unix}:t> (<t:{unix}:R>)"
				: $"Everyone starts together <t:{unix}:t> (<t:{unix}:R>) · {field} drivers"
		};
		if (_maps.TrackName(ev.Track) is { } track) lines.Add($"Track: **{track}**");
		if (!string.IsNullOrWhiteSpace(ev.Vehicle)) lines.Add($"Vehicle: {ev.Vehicle}");
		if (!string.IsNullOrWhiteSpace(ev.StreamUrl)) lines.Add($"Watch: {ev.StreamUrl}");
		return new
		{
			content = string.IsNullOrWhiteSpace(_options.DiscordMention) ? null : _options.DiscordMention,
			allowed_mentions = new { parse = new[] { "roles", "everyone" } },
			embeds = new[] { new { title = $"🟢 {ev.Name} is live", description = string.Join("\n", lines), color = Cyan, url = Link(), footer = Footer } }
		};
	}

	private object ResultsMessage(RaceResult r)
	{
		var again = !_posted.Add(r.RaceId);
		var leader = r.Entries.FirstOrDefault(e => e.Position == 1)?.ElapsedMs;
		var lines = r.Entries.OrderBy(e => e.Position ?? int.MaxValue).ThenBy(e => e.StartOrder).Take(30).Select(e =>
			e.Position is { } p && e.ElapsedMs is { } t
				? $"`{p,2}` **{Name(e)}** · {BroadcastService.Time(t)}{(leader is { } l && t > l ? $" · +{BroadcastService.Time(t - l)}" : "")}{(e.PenaltyMs > 0 ? $" (incl. {e.PenaltyMs / 1000.0:0.#} s penalty)" : "")}"
				: $"`--` {Name(e)} · {Outcome(e.Outcome)}");
		var finished = r.Entries.Count(e => e.Outcome == "Finished");
		return new
		{
			embeds = new[]
			{
				new
				{
					title = $"🏁 {r.Name} · {(again ? "results updated" : "results")}",
					description = string.Join("\n", lines),
					color = Orange,
					url = Link(),
					fields = new[]
					{
						new { name = "Track", value = $"{r.MapName ?? "—"}{(r.Location != null ? $" · {r.Location}" : "")}", inline = true },
						new { name = "Format", value = r.Format == "Staggered" ? "Staggered start" : r.Format == "PointToPoint" ? "Point-to-point" : r.Format, inline = true },
						new { name = "Finished", value = $"{finished} of {r.Entries.Count}", inline = true }
					},
					footer = Footer
				}
			}
		};
	}

	private object SeasonMessage(string seriesId)
	{
		var (events, rows) = _results.Series(seriesId);
		var leader = rows.FirstOrDefault();
		var lines = rows.Take(15).Select(x =>
			$"`{x.Rank,2}` **{x.DisplayName}** · {BroadcastService.Time(x.TotalMs)} · {x.EventsFinished}/{events.Count}" +
			(leader != null && x.Rank > 1 && x.EventsFinished == leader.EventsFinished ? $" · +{BroadcastService.Time(x.TotalMs - leader.TotalMs)}" : ""));
		return new
		{
			embeds = new[] { new { title = $"🏆 Season standings · {seriesId} · after {events.Count} event{(events.Count == 1 ? "" : "s")}", description = string.Join("\n", lines), color = Orange, url = Link(), footer = Footer } }
		};
	}

	private static object Footer => new { text = "Uplink · Interstellar eSports" };
	private string? Link() => string.IsNullOrWhiteSpace(_options.WebsiteUrl) ? null : _options.WebsiteUrl;
	private static string Name(RaceEntry e) => string.IsNullOrWhiteSpace(e.DisplayName) ? e.RsiHandle : e.DisplayName;
	private static string Outcome(string o) => o switch
	{
		"DidNotFinish" => "DNF",
		"DidNotStart" => "DNS",
		"Withdrawn" => "retired",
		"Dead" => "destroyed",
		"Stranded" => "stranded",
		_ => o
	};
}
