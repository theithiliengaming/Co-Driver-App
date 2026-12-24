using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Uplink.Protocol;

/// <summary>
/// News from Interstellar eSports (v1.5.3): a post shown to every racer in Home ▸ News, written as a small JSON file (like a
/// Discord embed) and published by the server's owner. Anyone's app reads them from <c>GET /api/news</c>, signed in or not.
/// </summary>
public sealed class NewsPost
{
	/// <summary>Set by the server when it's published (a new post), or the post to replace (same id).</summary>
	public string Id { get; set; } = "";
	/// <summary><see cref="NewsKinds"/>: sets the tag and the default color.</summary>
	public string Kind { get; set; } = NewsKinds.News;
	public string Title { get; set; } = "";
	/// <summary>The text, plain; blank lines start new paragraphs.</summary>
	public string Body { get; set; } = "";
	/// <summary>The left edge, #RRGGBB (empty: the kind's color).</summary>
	public string? Color { get; set; }
	public string Author { get; set; } = "Interstellar eSports";
	/// <summary>Short name / value pairs under the text, like an embed's fields (dates, prizes, where).</summary>
	public List<NewsField> Fields { get; set; } = new();
	/// <summary>One https link with its button text (sign-up page, rulebook, Discord).</summary>
	public string? Url { get; set; }
	public string? UrlLabel { get; set; }
	/// <summary>Pinned posts stay at the top.</summary>
	public bool Pinned { get; set; }
	public DateTime PostedUtc { get; set; }
	/// <summary>When it stops showing (null: until removed).</summary>
	public DateTime? ExpiresUtc { get; set; }
	/// <summary>Who sees it (<see cref="NewsAudiences"/>).</summary>
	public string Audience { get; set; } = NewsAudiences.Everyone;
	/// <summary>Audience "event": the event whose registered racers (and its staff) see it.</summary>
	public string? EventId { get; set; }
	/// <summary>Scheduled: when it goes out (null: as soon as it's published).</summary>
	public DateTime? PublishAtUtc { get; set; }
	/// <summary>Copy it to the news Discord channel when it goes out (null: as News ▸ Settings says).</summary>
	public bool? Discord { get; set; }
	/// <summary>Set by the server: an Important post that opens by itself once in each racer's app (News ▸ Settings).</summary>
	public bool PopUp { get; set; }
	/// <summary>Set by the server: made automatically (registration opening).</summary>
	public bool Auto { get; set; }

	public const int MaxTitle = 90;
	public const int MaxBody = 2000;
	public const int MaxFields = 8;

	/// <summary>Tidies a post from a file or a request; null with the reason when it can't be published.</summary>
	public static (NewsPost? Post, string? Problem) Clean(NewsPost? raw)
	{
		if (raw == null) return (null, "no post");
		string title = (raw.Title ?? "").Trim();
		string body = (raw.Body ?? "").Replace("\r\n", "\n").Trim();
		if (title.Length == 0) return (null, "the post needs a title");
		if (title.Length > MaxTitle) return (null, $"the title is {title.Length} characters (at most {MaxTitle})");
		if (body.Length > MaxBody) return (null, $"the text is {body.Length} characters (at most {MaxBody})");
		string? color = raw.Color?.Trim();
		if (!string.IsNullOrEmpty(color) && !Regex.IsMatch(color, "^#[0-9A-Fa-f]{6}$")) return (null, "color must look like #3DC9D6");
		string? url = raw.Url?.Trim();
		if (!string.IsNullOrEmpty(url) && (!Uri.TryCreate(url, UriKind.Absolute, out Uri? u) || u.Scheme != Uri.UriSchemeHttps)) return (null, "the link must be a full https:// address");
		if ((raw.Fields?.Count ?? 0) > MaxFields) return (null, $"at most {MaxFields} fields");
		if (NewsAudiences.Normalise(raw.Audience) == NewsAudiences.Event && string.IsNullOrWhiteSpace(raw.EventId)) return (null, "pick the event whose racers should see it");
		if (raw.ExpiresUtc is { } ends && raw.PublishAtUtc is { } starts && ends <= starts) return (null, "it would end before it goes out");
		List<NewsField> fields = (raw.Fields ?? new()).Select(f => new NewsField { Name = (f.Name ?? "").Trim(), Value = (f.Value ?? "").Trim() })
			.Where(f => f.Name.Length > 0 && f.Value.Length > 0).Select(f => new NewsField { Name = Cut(f.Name, 40), Value = Cut(f.Value, 200) }).ToList();
		return (new NewsPost
		{
			Id = (raw.Id ?? "").Trim(),
			Kind = NewsKinds.Normalise(raw.Kind),
			Title = title,
			Body = body,
			Color = string.IsNullOrEmpty(color) ? null : color.ToUpperInvariant(),
			Author = Cut(string.IsNullOrWhiteSpace(raw.Author) ? "Interstellar eSports" : raw.Author.Trim(), 40),
			Fields = fields,
			Url = string.IsNullOrEmpty(url) ? null : url,
			UrlLabel = string.IsNullOrEmpty(url) ? null : Cut(string.IsNullOrWhiteSpace(raw.UrlLabel) ? "Open" : raw.UrlLabel.Trim(), 30),
			Pinned = raw.Pinned,
			PostedUtc = raw.PostedUtc,
			ExpiresUtc = raw.ExpiresUtc is { } e ? DateTime.SpecifyKind(e, DateTimeKind.Utc) : null,
			Audience = NewsAudiences.Normalise(raw.Audience),
			EventId = NewsAudiences.Normalise(raw.Audience) == NewsAudiences.Event ? raw.EventId?.Trim() : null,
			PublishAtUtc = raw.PublishAtUtc is { } at ? DateTime.SpecifyKind(at, DateTimeKind.Utc) : null,
			Discord = raw.Discord,
			PopUp = raw.PopUp,
			Auto = raw.Auto
		}, null);
	}

	private static string Cut(string s, int max) => s.Length <= max ? s : s[..max];
}

/// <summary>Who a post is for.</summary>
public static class NewsAudiences
{
	/// <summary>Every racer (also on /api/news and Discord).</summary>
	public const string Everyone = "everyone";
	/// <summary>Event staff only (owner, moderators, staff, marshals).</summary>
	public const string Staff = "staff";
	/// <summary>Racers registered or entered in one event (<see cref="NewsPost.EventId"/>), and its staff.</summary>
	public const string Event = "event";

	public static readonly string[] All = { Everyone, Staff, Event };

	public static string Normalise(string? a) => All.FirstOrDefault(k => string.Equals(k, a?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? Everyone;

	public static string Label(string? a) => Normalise(a) switch { Staff => "Staff only", Event => "One event's racers", _ => "Everyone" };
}

/// <summary>News ▸ Settings (owner): what happens by itself.</summary>
public sealed class NewsSettings
{
	/// <summary>Posts for everyone are copied to the news Discord channel (when the server has its webhook).</summary>
	public bool PostToDiscord { get; set; } = true;
	/// <summary>An Event post goes out by itself when an event's registration opens (each event can opt out).</summary>
	public bool AutoRegistration { get; set; } = true;
	/// <summary>Those automatic posts show the event key, so anyone can register from the post.</summary>
	public bool AutoIncludesKey { get; set; } = true;
	/// <summary>Important posts open by themselves once in each racer's app.</summary>
	public bool PopUpImportant { get; set; } = true;
}

/// <summary>What the owner sees in Race Control ▸ News: the settings, and every post including scheduled and ended ones.</summary>
public sealed class NewsAdmin
{
	public NewsSettings Settings { get; set; } = new();
	public List<NewsPost> Posts { get; set; } = new();
	/// <summary>Whether the server has a news Discord webhook (linked in the app, or Core__DiscordNewsWebhookUrl).</summary>
	public bool DiscordReady { get; set; }
	/// <summary>Where it comes from: "app" (linked in Race Control ▸ News), "server" (Core__DiscordNewsWebhookUrl), or "".</summary>
	public string DiscordFrom { get; set; } = "";
	/// <summary>The webhook's number (not its secret part), to tell which one is linked.</summary>
	public string DiscordHook { get; set; } = "";
}

/// <summary>Discord webhook links (v1.5.4): what a channel's webhook link looks like.</summary>
public static class DiscordWebhooks
{
	private static readonly System.Text.RegularExpressions.Regex Shape = new(@"^https://(?:ptb\.|canary\.)?discord(?:app)?\.com/api/webhooks/(\d{5,25})/[A-Za-z0-9_\-]{20,100}/?$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>The webhook's number when <paramref name="url"/> is a Discord webhook link, otherwise null.</summary>
	public static string? IdOf(string? url) => url == null ? null : Shape.Match(url.Trim()) is { Success: true } m ? m.Groups[1].Value : null;
}

public sealed class NewsField
{
	public string Name { get; set; } = "";
	public string Value { get; set; } = "";
}

/// <summary>What kind of post: the tag on it and its default color.</summary>
public static class NewsKinds
{
	public const string News = "news";
	public const string Event = "event";
	public const string Update = "update";
	public const string Alert = "alert";

	public static readonly string[] All = { News, Event, Update, Alert };

	public static string Normalise(string? kind) => All.FirstOrDefault(k => string.Equals(k, kind?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? News;

	public static string Label(string? kind) => Normalise(kind) switch
	{
		Event => "Event",
		Update => "App Update",
		Alert => "Important",
		_ => "News"
	};

	/// <summary>The palette color for the kind (#RRGGBB).</summary>
	public static string Color(string? kind) => Normalise(kind) switch
	{
		Event => "#FD904C",
		Update => "#5FE0A0",
		Alert => "#FF5F6D",
		_ => "#3DC9D6"
	};
}
