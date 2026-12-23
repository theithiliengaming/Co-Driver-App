using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>
/// Home ▸ News (v1.5.3): Interstellar eSports posts, read from the server's <c>/api/news</c> at launch and every 10 minutes,
/// whether or not this PC is signed in. What's been read is kept in news-read.json.
/// </summary>
public static class NewsFeed
{
	private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
	private static readonly object Gate = new();
	private static HashSet<string>? _read;
	private static Timer? _timer;

	/// <summary>The posts as last fetched (pinned first, then newest).</summary>
	public static IReadOnlyList<NewsPost> Posts { get; private set; } = Array.Empty<NewsPost>();

	/// <summary>Raised (on a worker thread) when the posts or what's read change.</summary>
	public static event Action? Changed;

	/// <summary>Where the server is (set by the app); null: no server set up.</summary>
	public static Func<string?> Server { get; set; } = () => null;

	/// <summary>Posts only this person gets (staff posts, their events' posts), from their desk; set by the app.</summary>
	public static Func<IReadOnlyList<NewsPost>?> Personal { get; set; } = () => null;

	private static List<NewsPost> _public = new();
	private static string _personalShape = "";

	/// <summary>The desk changed: take in its personal posts (only when they differ).</summary>
	public static void DeskChanged()
	{
		IReadOnlyList<NewsPost> mine = Personal() ?? Array.Empty<NewsPost>();
		string shape = string.Join(";", mine.Select(p => p.Id + p.Title + p.Body.Length + p.Pinned));
		if (shape == _personalShape) return;
		_personalShape = shape;
		Merge();
	}

	private static void Merge()
	{
		IEnumerable<NewsPost> all = _public.Concat(Personal() ?? Array.Empty<NewsPost>()).GroupBy(p => p.Id).Select(g => g.First());
		Posts = all.OrderByDescending(p => p.Pinned).ThenByDescending(p => p.PublishAtUtc ?? p.PostedUtc).ToList();
		Changed?.Invoke();
	}

	/// <summary>Important posts that pop up and haven't been shown on this PC yet.</summary>
	public static List<NewsPost> ToPopUp() => Posts.Where(p => p.PopUp && !IsRead(p)).ToList();

	private static string ReadPath => Path.Combine(Uplink.Contracts.UserData.Folder, "news-read.json");

	public static void Start()
	{
		_timer ??= new Timer(_ => _ = RefreshAsync(), null, TimeSpan.FromSeconds(5), TimeSpan.FromMinutes(10));
	}

	/// <summary>Fetches the posts now; the reason when it couldn't.</summary>
	public static async Task<string?> RefreshAsync()
	{
		string? web = Server();
		if (web == null) return "no server set up";
		try
		{
			string text = await Http.GetStringAsync(web.TrimEnd('/') + "/api/news");
			List<NewsPost> posts = JsonSerializer.Deserialize<List<NewsPost>>(text, Json) ?? new();
			Set(posts);
			return null;
		}
		catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
		{
			return "couldn't reach the server for news";
		}
	}

	/// <summary>Previews and tests: shows these posts instead of the server's.</summary>
	public static void Set(IEnumerable<NewsPost> posts)
	{
		_public = posts.Select(p => NewsPost.Clean(p).Post).Where(p => p != null).Cast<NewsPost>()
			.Select((p, i) => { if (p.Id.Length == 0) p.Id = "local-" + i; return p; }).ToList();
		Merge();
	}

	public static bool IsRead(NewsPost post) { lock (Gate) return Read().Contains(post.Id); }

	public static int Unread => Posts.Count(p => !IsRead(p));

	public static void MarkRead(IEnumerable<NewsPost> posts)
	{
		lock (Gate)
		{
			HashSet<string> read = Read();
			bool changed = false;
			foreach (NewsPost p in posts) changed |= read.Add(p.Id);
			if (!changed) return;
			// Keep only ids that are still posted (plus a few), so the file stays small.
			if (read.Count > 200) read.IntersectWith(Posts.Select(p => p.Id));
			try { File.WriteAllText(ReadPath, JsonSerializer.Serialize(read)); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		}
		Changed?.Invoke();
	}

	private static HashSet<string> Read()
	{
		if (_read != null) return _read;
		try { _read = File.Exists(ReadPath) ? JsonSerializer.Deserialize<HashSet<string>>(File.ReadAllText(ReadPath)) : null; }
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return _read ??= new HashSet<string>();
	}
}
