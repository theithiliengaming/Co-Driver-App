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
	private readonly CoreHub _hub;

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
		if (!string.IsNullOrWhiteSpace(_options.DiscordIndustryWebhookUrl))
			hub.IndustryRunReady += (ev, team, run, shot) => _queue.Writer.TryWrite(IndustryLog(ev, team, run, shot));
		// News (v1.5.3): posts for everyone are copied to the news channel, and edited or deleted there with them.
		// v1.5.4: the channel can also be linked from the app (Race Control ▸ News), so these always listen; the hub only
		// raises them when a webhook is set.
		_hub = hub;
		hub.NewsEnvWebhook = (_options.DiscordNewsWebhookUrl ?? "").Trim();
		hub.NewsWentOut += p => _queue.Writer.TryWrite(new NewsOut(p, null, false));
		hub.NewsEdited += (p, message) => _queue.Writer.TryWrite(new NewsOut(p, message, false));
		hub.NewsRemoved += message => _queue.Writer.TryWrite(new NewsOut(null, message, true));
		hub.NewsDiscordLinked += who => _queue.Writer.TryWrite(new NewsHello(who));
		// v2.1: a new community track record, in the community channel (or the race channel), when the track posts to Discord.
		hub.CommunityRecordSet += (track, record) =>
		{
			if (track.DiscordPosts && CommunityWebhook.Length > 0) _queue.Writer.TryWrite(new CommunityPost(track, record));
		};
		if (!Enabled) return;
		hub.RaceFinished += r => { if (r.EventId != null && r.Public) _queue.Writer.TryWrite(r); };
		hub.EventStarted += e => _queue.Writer.TryWrite(Started(e));
	}

	protected override async Task ExecuteAsync(CancellationToken token)
	{
		// The news channel can be linked from the app at any time, so the queue always runs.
		if (!Enabled && string.IsNullOrWhiteSpace(_options.DiscordSupportWebhookUrl) && string.IsNullOrWhiteSpace(_options.DiscordIndustryWebhookUrl)) _log.LogInformation("Discord race posts are off (Core:DiscordWebhookUrl is empty)");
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
				else if (item is IndustryPost industry) await PostIndustry(industry, token);
				else if (item is NewsOut news) await PostNews(news, token);
				else if (item is NewsHello hello) await PostHello(hello, token);
				else if (item is CommunityPost community) await Post(CommunityMessage(community), token, CommunityWebhook);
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

	/// <summary>A news post to copy (Message null), edit (Message set) or delete (Delete).</summary>
	private sealed record NewsOut(NewsPost? Post, string? Message, bool Delete);

	/// <summary>The owner linked the news channel in the app.</summary>
	private sealed record NewsHello(string Who);

	private async Task PostHello(NewsHello item, CancellationToken token)
	{
		string hook = _hub.NewsWebhook.TrimEnd('/');
		if (hook.Length == 0) return;
		var payload = new
		{
			embeds = new[] { new { title = "Interstellar Uplink news is linked", description = "News posts for every racer will be copied to this channel.", color = Cyan, footer = Footer } },
			allowed_mentions = new { parse = Array.Empty<string>() }
		};
		using var response = await _http.PostAsJsonAsync(hook, payload, token);
		if (!response.IsSuccessStatusCode) _log.LogWarning("Discord answered {Status} to the news channel hello - check the webhook link", (int)response.StatusCode);
	}

	private async Task PostNews(NewsOut item, CancellationToken token)
	{
		string hook = _hub.NewsWebhook.TrimEnd('/');
		if (hook.Length == 0) return;
		if (item.Delete)
		{
			using var gone = await _http.DeleteAsync($"{hook}/messages/{item.Message}", token);
			if (!gone.IsSuccessStatusCode && (int)gone.StatusCode != 404) _log.LogWarning("Discord answered {Status} deleting news", (int)gone.StatusCode);
			return;
		}
		var p = item.Post!;
		int color = Convert.ToInt32((p.Color ?? NewsKinds.Color(p.Kind)).TrimStart('#'), 16);
		string Safe(string s) => s.Replace("@", "@\u200b");
		var embed = new
		{
			author = new { name = $"{p.Author} · {NewsKinds.Label(p.Kind)}" },
			title = Safe(p.Title),
			description = Safe(p.Body.Length > 3900 ? p.Body[..3900] : p.Body),
			url = p.Url,
			color,
			fields = p.Fields.Select(f => new { name = Safe(f.Name), value = Safe(f.Value), inline = true }).ToArray(),
			footer = Footer,
			timestamp = (p.PublishAtUtc ?? p.PostedUtc).ToString("o")
		};
		var payload = new { embeds = new[] { embed }, allowed_mentions = new { parse = Array.Empty<string>() } };
		if (item.Message != null)
		{
			using var edited = await _http.PatchAsync($"{hook}/messages/{item.Message}", JsonContent.Create(payload), token);
			if (!edited.IsSuccessStatusCode) _log.LogWarning("Discord answered {Status} editing news", (int)edited.StatusCode);
			return;
		}
		using var response = await _http.PostAsJsonAsync(hook + "?wait=true", payload, token);
		if (!response.IsSuccessStatusCode) { _log.LogWarning("Discord answered {Status} posting news: {Body}", (int)response.StatusCode, await response.Content.ReadAsStringAsync(token)); return; }
		using var doc = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
		if (doc.RootElement.TryGetProperty("id", out var id) && id.GetString() is { } message) _hub.NewsDiscordPosted(p.Id, message);
	}

	/// <summary>A logged Industry run, copied when it was ready, and its screenshot file (or null).</summary>
	private sealed record IndustryPost(string Title, string Description, string? Shot);

	/// <summary>The run in the event-log format: [Run #] - [what] - [Team], then team size, ship, amounts and the score.</summary>
	private static IndustryPost IndustryLog(IndustryEvent ev, IndustryTeam team, IndustryRun run, string? shot)
	{
		string what = ev.Rules.Kind switch
		{
			IndustryKinds.Cargo => run.Contract ?? "Contract",
			IndustryKinds.Mining => run.Ore ?? run.Tier ?? "Ore",
			_ => run.Material ?? "Salvage"
		};
		var lines = new List<string> { $"Team Size: {IndustryTables.TeamSize(team.Size)}" };
		if (run.Ship != null) lines.Add($"Ship: {run.Ship}");
		lines.Add(run.Summary(ev.Rules.Kind));
		if (run.Location != null) lines.Add($"Location: {run.Location}");
		lines.Add(run.NotCounted != null ? $"Doesn't count: {run.NotCounted}" : $"Score: {IndustryScoring.Show(run.Score)}");
		lines.Add($"Logged by {run.ByName} in Co-Driver");
		return new IndustryPost($"[{run.Number}] - {what} - {team.Name} · {ev.Code}", string.Join("\n", lines).Replace("@", "@\u200b"), shot);
	}

	private async Task PostIndustry(IndustryPost post, CancellationToken token)
	{
		var embed = new { title = post.Title.Length > 250 ? post.Title[..250] : post.Title, description = post.Description, color = Cyan, footer = Footer, image = post.Shot != null ? new { url = "attachment://shot" + Path.GetExtension(post.Shot) } : null };
		var payload = new { embeds = new[] { embed }, allowed_mentions = new { parse = Array.Empty<string>() } };
		if (post.Shot == null || !File.Exists(post.Shot)) { await Post(payload, token, _options.DiscordIndustryWebhookUrl); return; }
		using var form = new MultipartFormDataContent();
		form.Add(new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json"), "payload_json");
		var file = new ByteArrayContent(await File.ReadAllBytesAsync(post.Shot, token));
		file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(post.Shot.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "image/jpeg");
		form.Add(file, "files[0]", "shot" + Path.GetExtension(post.Shot));
		using var response = await _http.PostAsync(_options.DiscordIndustryWebhookUrl, form, token);
		if (!response.IsSuccessStatusCode)
			_log.LogWarning("Discord answered {Status}: {Body}", (int)response.StatusCode, await response.Content.ReadAsStringAsync(token));
	}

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

	private sealed record CommunityPost(Uplink.Protocol.CommunityTrackSettings Track, Uplink.Protocol.CommunityAlert Record);

	private string CommunityWebhook => (string.IsNullOrWhiteSpace(_options.DiscordCommunityWebhookUrl) ? _options.DiscordWebhookUrl : _options.DiscordCommunityWebhookUrl).Trim();

	private object CommunityMessage(CommunityPost p)
	{
		string time = Uplink.Protocol.CommunityRules.Clock(p.Record.TimeMs);
		var fields = new List<object>
		{
			new { name = "Time", value = time, inline = true },
			new { name = "Driver", value = p.Record.Name.Replace("@", "@\u200b"), inline = true },
			new { name = "Race", value = Uplink.Protocol.CommunityRaceTypes.Words(p.Track.RaceType), inline = true }
		};
		if (p.Record.PreviousMs is { } before) fields.Add(new { name = "Beat", value = $"{Uplink.Protocol.CommunityRules.Clock(before)} (by {Uplink.Protocol.CommunityRules.Clock(before - p.Record.TimeMs)})", inline = true });
		if (p.Track.Prize.Length > 0) fields.Add(new { name = "Prize", value = p.Track.Prize, inline = false });
		return new
		{
			allowed_mentions = new { parse = Array.Empty<string>() },
			embeds = new[]
			{
				new
				{
					title = $"🏁 New track record · {p.Record.TrackName}",
					description = $"**{p.Record.Name.Replace("@", "@\u200b")}** set a new record of **{time}** on the Interstellar Community Leaderboard. Timed by the server - race it yourself in Uplink ▸ Community Tracks.",
					color = Cyan,
					fields,
					footer = Footer
				}
			}
		};
	}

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
