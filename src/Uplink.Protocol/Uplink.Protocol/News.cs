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
			ExpiresUtc = raw.ExpiresUtc is { } e ? DateTime.SpecifyKind(e, DateTimeKind.Utc) : null
		}, null);
	}

	private static string Cut(string s, int max) => s.Length <= max ? s : s[..max];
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
