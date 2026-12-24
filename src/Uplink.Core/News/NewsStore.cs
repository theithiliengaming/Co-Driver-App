using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.News;

public sealed class NewsFile
{
	public List<NewsPost> Posts { get; set; } = [];
	public NewsSettings Settings { get; set; } = new();
	/// <summary>Posts that have gone out (their time came): the Discord copy is made once.</summary>
	public List<string> WentOut { get; set; } = [];
	/// <summary>The Discord message for each post copied there (post id → message id), to edit or delete it.</summary>
	public Dictionary<string, string> DiscordMessages { get; set; } = [];
	/// <summary>v1.5.4: the news channel's webhook, linked by the owner in Race Control ▸ News (wins over Core__DiscordNewsWebhookUrl).</summary>
	public string DiscordWebhook { get; set; } = "";
}

/// <summary>
/// Interstellar eSports news (v1.5.3), kept in news.json in the data folder: the last 30 posts, News ▸ Settings, and which
/// posts went out (scheduled ones go out when their time comes) and their Discord copies.
/// </summary>
public sealed class NewsStore
{
	public const int Keep = 30;
	private readonly JsonFile<NewsFile> _file;
	private readonly NewsFile _data;
	private readonly object _gate = new();

	public NewsStore(CoreOptions options)
	{
		_file = new JsonFile<NewsFile>(options.PathIn("news.json"));
		_data = _file.Load();
	}

	private void Save() => _file.Save(_data);

	public NewsSettings Settings { get { lock (_gate) return _data.Settings; } }

	public void SetSettings(NewsSettings settings) { lock (_gate) { _data.Settings = settings; Save(); } }

	/// <summary>The news channel webhook linked in the app ("" when none).</summary>
	public string DiscordWebhook { get { lock (_gate) return _data.DiscordWebhook ?? ""; } }

	/// <summary>Links (or with "" unlinks) the news channel. Copies made through another webhook can't be edited by this one, so they're forgotten.</summary>
	public void SetDiscordWebhook(string url) { lock (_gate) { if (url != (_data.DiscordWebhook ?? "")) _data.DiscordMessages.Clear(); _data.DiscordWebhook = url; Save(); } }

	private static bool Live(NewsPost p, DateTime now) => (p.PublishAtUtc is not { } at || at <= now) && (p.ExpiresUtc is not { } e || e > now);

	private IEnumerable<NewsPost> Ordered(IEnumerable<NewsPost> posts) => posts.OrderByDescending(p => p.Pinned).ThenByDescending(p => p.PublishAtUtc ?? p.PostedUtc);

	private NewsPost Shown(NewsPost p) { p.PopUp = p.Kind == NewsKinds.Alert && _data.Settings.PopUpImportant; return p; }

	/// <summary>What every racer sees (GET /api/news): live posts for everyone.</summary>
	public IReadOnlyList<NewsPost> Current(DateTime now)
	{
		lock (_gate) return Ordered(_data.Posts.Where(p => p.Audience == NewsAudiences.Everyone && Live(p, now))).Select(Shown).ToList();
	}

	/// <summary>The posts for one person beyond everyone's: staff posts (staff only) and their events' posts.</summary>
	public List<NewsPost> For(bool staff, ISet<string> events, DateTime now)
	{
		lock (_gate)
			return Ordered(_data.Posts.Where(p => Live(p, now) && (p.Audience == NewsAudiences.Staff && staff || p.Audience == NewsAudiences.Event && p.EventId != null && events.Contains(p.EventId)))).Select(Shown).ToList();
	}

	/// <summary>The owner's list: every post, scheduled and ended ones too.</summary>
	public List<NewsPost> All() { lock (_gate) return Ordered(_data.Posts).Select(Shown).ToList(); }

	public bool Has(string id) { lock (_gate) return _data.Posts.Any(p => p.Id == id); }

	/// <summary>Publishes a cleaned post: a new one, or a replacement for the post with the same id (keeping its date).</summary>
	public NewsPost Publish(NewsPost post, DateTime now)
	{
		lock (_gate)
		{
			var old = post.Id.Length > 0 ? _data.Posts.FirstOrDefault(p => p.Id == post.Id) : null;
			if (old != null)
			{
				post.PostedUtc = old.PostedUtc;
				post.Auto = old.Auto;
				_data.Posts.Remove(old);
			}
			else
			{
				post.Id = Guid.NewGuid().ToString("N")[..10];
				post.PostedUtc = now;
			}
			_data.Posts.Add(post);
			while (_data.Posts.Count > Keep)
			{
				var gone = _data.Posts.Where(p => !p.Pinned).OrderBy(p => p.PostedUtc).FirstOrDefault() ?? _data.Posts.OrderBy(p => p.PostedUtc).First();
				_data.Posts.Remove(gone);
				_data.WentOut.Remove(gone.Id);
				_data.DiscordMessages.Remove(gone.Id);
			}
			Save();
			return post;
		}
	}

	/// <summary>Takes a post down; its Discord message id (to delete there too), if it had one.</summary>
	public (bool Removed, string? DiscordMessage) Remove(string? id)
	{
		lock (_gate)
		{
			if (_data.Posts.RemoveAll(p => p.Id == id) == 0) return (false, null);
			_data.WentOut.Remove(id!);
			_data.DiscordMessages.Remove(id!, out string? message);
			Save();
			return (true, message);
		}
	}

	/// <summary>Posts whose time has come and that haven't gone out yet; marks them as gone out.</summary>
	public List<NewsPost> GoingOut(DateTime now)
	{
		lock (_gate)
		{
			var due = _data.Posts.Where(p => Live(p, now) && !_data.WentOut.Contains(p.Id)).ToList();
			if (due.Count == 0) return due;
			_data.WentOut.AddRange(due.Select(p => p.Id));
			Save();
			return due.Select(Shown).ToList();
		}
	}

	public bool WentOut(string id) { lock (_gate) return _data.WentOut.Contains(id); }

	public string? DiscordMessage(string id) { lock (_gate) return _data.DiscordMessages.GetValueOrDefault(id); }

	public void SetDiscordMessage(string id, string message) { lock (_gate) { if (_data.Posts.Any(p => p.Id == id)) { _data.DiscordMessages[id] = message; Save(); } } }
}
