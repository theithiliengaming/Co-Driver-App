using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.News;

public sealed class NewsFile
{
	public List<NewsPost> Posts { get; set; } = [];
}

/// <summary>Interstellar eSports news (v1.5.3), kept in news.json in the data folder: the last 30 posts.</summary>
public sealed class NewsStore
{
	public const int Keep = 30;
	private readonly JsonFile<NewsFile> _file;
	private readonly List<NewsPost> _posts;
	private readonly object _gate = new();

	public NewsStore(CoreOptions options)
	{
		_file = new JsonFile<NewsFile>(options.PathIn("news.json"));
		_posts = _file.Load().Posts;
	}

	/// <summary>What racers see: not expired, pinned first, then newest first.</summary>
	public IReadOnlyList<NewsPost> Current(DateTime now)
	{
		lock (_gate)
			return _posts.Where(p => p.ExpiresUtc is not { } e || e > now).OrderByDescending(p => p.Pinned).ThenByDescending(p => p.PostedUtc).ToList();
	}

	/// <summary>Publishes a cleaned post: a new one, or a replacement for the post with the same id (keeping its date).</summary>
	public NewsPost Publish(NewsPost post, DateTime now)
	{
		lock (_gate)
		{
			var old = post.Id.Length > 0 ? _posts.FirstOrDefault(p => p.Id == post.Id) : null;
			if (old != null)
			{
				post.PostedUtc = old.PostedUtc;
				_posts.Remove(old);
			}
			else
			{
				post.Id = Guid.NewGuid().ToString("N")[..10];
				post.PostedUtc = now;
			}
			_posts.Add(post);
			while (_posts.Count > Keep) _posts.Remove(_posts.Where(p => !p.Pinned).OrderBy(p => p.PostedUtc).FirstOrDefault() ?? _posts.OrderBy(p => p.PostedUtc).First());
			_file.Save(new NewsFile { Posts = _posts });
			return post;
		}
	}

	public bool Remove(string? id)
	{
		lock (_gate)
		{
			if (_posts.RemoveAll(p => p.Id == id) == 0) return false;
			_file.Save(new NewsFile { Posts = _posts });
			return true;
		}
	}
}
