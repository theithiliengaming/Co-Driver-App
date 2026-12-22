using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Uplink.Link;

/// <summary>An event the relay may show: its id, its stream key, and how far behind overlays without the key run.</summary>
public sealed record RelayEvent(string Id, string? StreamKey, int DelaySeconds);

/// <summary>
/// Overlays on this PC: serves the stream overlays to OBS from Co-Driver itself, at http://localhost:47810/overlay/….
/// However many overlays are open, the event server sees one connection per event, in real time; this PC keeps the
/// history for the stream delay, draws the pages and feeds every overlay. The server is only asked while at least one
/// overlay is open. The addresses are the same as the server's, so a link works on either by changing its start.
/// <para>
/// It listens on this PC only (the loopback address) and answers only requests addressed to this PC, so neither another
/// computer nor a web page can read it.
/// </para>
/// </summary>
public sealed class OverlayRelay : IDisposable
{
	public const int DefaultPort = 47810;
	private const int MaxRequestBytes = 16 * 1024;
	private static readonly TimeSpan LingerAfterLastViewer = TimeSpan.FromSeconds(30);

	private sealed class Viewer(bool realTime, int every)
	{
		public readonly Channel<string> Updates = Channel.CreateBounded<string>(new BoundedChannelOptions(4) { FullMode = BoundedChannelFullMode.DropOldest });
		public readonly bool RealTime = realTime;
		public readonly int Every = every;
		public int Wait;
	}

	private sealed class Feed(string id)
	{
		public readonly string Id = id;
		public readonly List<(DateTime At, string Json)> History = [];
		public readonly List<Viewer> Viewers = [];
		public CancellationTokenSource? Upstream;
		public bool Connected;
		public DateTime LastAsked = DateTime.UtcNow;
	}

	private readonly HttpClient _http;
	private readonly object _gate = new();
	private readonly Dictionary<string, RelayEvent> _events = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Feed> _feeds = new(StringComparer.Ordinal);
	private string? _server;
	private string? _current;
	private TcpListener? _listener;
	private CancellationTokenSource? _stop;
	private Timer? _tidy;

	public OverlayRelay(HttpClient? http = null)
	{
		_http = http ?? new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
	}

	public bool Running => _listener != null;
	public int Port { get; private set; } = DefaultPort;
	/// <summary>The start of every overlay link on this PC, e.g. http://localhost:47810.</summary>
	public string Address => $"http://localhost:{Port}";

	/// <summary>Overlays open now, and connections to the event server behind them.</summary>
	public (int Overlays, int ServerLinks) Counts
	{
		get { lock (_gate) return (_feeds.Values.Sum(f => f.Viewers.Count), _feeds.Values.Count(f => f.Connected)); }
	}

	/// <summary>
	/// The server, the events this person runs, and the event overlays set to "current" show. Call it whenever they change;
	/// an event whose key changed is asked for again with the new one.
	/// </summary>
	public void SetEvents(string? serverWeb, IEnumerable<RelayEvent> events, string? current)
	{
		var list = events.ToList();
		lock (_gate)
		{
			bool moved = _server != serverWeb?.TrimEnd('/');
			_server = serverWeb?.TrimEnd('/');
			foreach (var feed in _feeds.Values)
			{
				var was = _events.GetValueOrDefault(feed.Id);
				var now = list.FirstOrDefault(e => e.Id == feed.Id);
				if (moved || now == null || was?.StreamKey != now.StreamKey) Disconnect(feed);
			}
			_events.Clear();
			foreach (var e in list) _events[e.Id] = e;
			_current = current;
		}
	}

	/// <summary>Starts serving on this PC. False, with the reason, when the port is taken by another program.</summary>
	public bool Start(int port, out string? problem)
	{
		Stop();
		problem = null;
		try
		{
			var listener = new TcpListener(IPAddress.Loopback, port);
			listener.Start();
			Port = ((IPEndPoint)listener.LocalEndpoint).Port;
			_listener = listener;
		}
		catch (SocketException ex)
		{
			problem = ex.SocketErrorCode == SocketError.AddressAlreadyInUse ? $"another program (or another Co-Driver) is using port {port}" : ex.Message;
			return false;
		}
		_stop = new CancellationTokenSource();
		_ = AcceptAsync(_listener, _stop.Token);
		_tidy = new Timer(_ => Tidy(), null, 5000, 5000);
		return true;
	}

	public void Stop()
	{
		_stop?.Cancel();
		_tidy?.Dispose();
		_listener?.Stop();
		_listener = null;
		_stop = null;
		_tidy = null;
		lock (_gate)
		{
			foreach (var feed in _feeds.Values) Disconnect(feed);
			_feeds.Clear();
		}
	}

	public void Dispose() => Stop();

	// ───────────────────────── from the server

	/// <summary>The feed for an event, connecting to the server if nothing was. Null for an event this person doesn't run.</summary>
	private Feed? Ask(string eventId)
	{
		lock (_gate)
		{
			string? id = eventId == "current" ? _current : eventId;
			if (id == null || _server == null || !_events.TryGetValue(id, out var e)) return null;
			if (!_feeds.TryGetValue(id, out var feed)) _feeds[id] = feed = new Feed(id);
			feed.LastAsked = DateTime.UtcNow;
			if (feed.Upstream == null)
			{
				feed.Upstream = new CancellationTokenSource();
				_ = ReadServerAsync(feed, _server, e.StreamKey, feed.Upstream.Token);
			}
			return feed;
		}
	}

	private static void Disconnect(Feed feed)
	{
		feed.Upstream?.Cancel();
		feed.Upstream = null;
		feed.Connected = false;
	}

	private void Tidy()
	{
		lock (_gate)
			foreach (var feed in _feeds.Values.Where(f => f.Viewers.Count == 0 && DateTime.UtcNow - f.LastAsked > LingerAfterLastViewer).ToList())
			{
				Disconnect(feed);
				_feeds.Remove(feed.Id);
			}
	}

	/// <summary>One long read of the event's real-time stream; tries again every 3 s if the link drops. Overlays keep their last picture meanwhile.</summary>
	private async Task ReadServerAsync(Feed feed, string server, string? key, CancellationToken token)
	{
		string url = $"{server}/api/broadcast/{Uri.EscapeDataString(feed.Id)}/stream" + (string.IsNullOrEmpty(key) ? "" : "?key=" + Uri.EscapeDataString(key));
		while (!token.IsCancellationRequested)
		{
			try
			{
				using var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
				if (response.IsSuccessStatusCode)
				{
					using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false), Encoding.UTF8);
					while (await ReadLineAsync(reader, token).ConfigureAwait(false) is { } line)
					{
						if (!line.StartsWith("data: ", StringComparison.Ordinal)) continue;
						lock (_gate)
						{
							if (token.IsCancellationRequested) return;
							feed.Connected = true;
							Take(feed, line[6..]);
						}
					}
				}
			}
			catch (Exception ex) when (ex is HttpRequestException or IOException or OperationCanceledException) { }
			lock (_gate) if (!token.IsCancellationRequested) feed.Connected = false;
			try { await Task.Delay(3000, token).ConfigureAwait(false); } catch (OperationCanceledException) { return; }
		}
	}

	/// <summary>A line, or an error when the server has said nothing for 30 s (a dead link looks like silence).</summary>
	private static async Task<string?> ReadLineAsync(StreamReader reader, CancellationToken token)
	{
		using var quiet = CancellationTokenSource.CreateLinkedTokenSource(token);
		quiet.CancelAfter(TimeSpan.FromSeconds(30));
		return await reader.ReadLineAsync(quiet.Token).ConfigureAwait(false);
	}

	private void Take(Feed feed, string json)
	{
		var now = DateTime.UtcNow;
		int delay = _events.TryGetValue(feed.Id, out var e) ? e.DelaySeconds : 0;
		feed.History.Add((now, json));
		feed.History.RemoveAll(h => h.At < now.AddSeconds(-(delay + 5)));
		string? late = null;
		foreach (var v in feed.Viewers)
		{
			if (--v.Wait > 0) continue;
			v.Wait = v.Every;
			if ((v.RealTime || delay <= 0 ? json : late ??= Late(feed, delay)) is { } pick) v.Updates.Writer.TryWrite(pick);
		}
	}

	private static string? Pick(Feed feed, bool realTime, int delay) =>
		feed.History.Count == 0 ? null : realTime || delay <= 0 ? feed.History[^1].Json : Late(feed, delay);

	/// <summary>The picture from <paramref name="delay"/> seconds ago, marked as such; null until there is that much history (never real time by mistake).</summary>
	private static string? Late(Feed feed, int delay)
	{
		var target = DateTime.UtcNow.AddSeconds(-delay);
		string? json = feed.History.LastOrDefault(h => h.At <= target).Json;
		if (json == null) return null;
		if (System.Text.Json.Nodes.JsonNode.Parse(json) is not System.Text.Json.Nodes.JsonObject o) return null;
		o["delaySeconds"] = delay;
		return o.ToJsonString();
	}

	// ───────────────────────── to OBS

	private async Task AcceptAsync(TcpListener listener, CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				var client = await listener.AcceptTcpClientAsync(token).ConfigureAwait(false);
				_ = ServeAsync(client, token);
			}
			catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException) { return; }
			catch (SocketException) { }
		}
	}

	private async Task ServeAsync(TcpClient client, CancellationToken token)
	{
		using (client)
		{
			try
			{
				client.NoDelay = true;
				var stream = client.GetStream();
				if (await ReadRequestAsync(stream, token).ConfigureAwait(false) is not { } request) return;
				await AnswerAsync(stream, request.Path, request.Query, request.ForThisPc, token).ConfigureAwait(false);
			}
			catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException or ObjectDisposedException or JsonException or HttpRequestException) { }
		}
	}

	private static async Task<(string Path, Dictionary<string, string> Query, bool ForThisPc)?> ReadRequestAsync(NetworkStream stream, CancellationToken token)
	{
		using var slow = CancellationTokenSource.CreateLinkedTokenSource(token);
		slow.CancelAfter(TimeSpan.FromSeconds(10));
		var bytes = new byte[MaxRequestBytes];
		int have = 0, end;
		while ((end = bytes.AsSpan(0, have).IndexOf("\r\n\r\n"u8)) < 0)
		{
			if (have == bytes.Length) return null;
			int n = await stream.ReadAsync(bytes.AsMemory(have), slow.Token).ConfigureAwait(false);
			if (n == 0) return null;
			have += n;
		}
		string[] lines = Encoding.ASCII.GetString(bytes, 0, end).Split("\r\n");
		string[] first = lines[0].Split(' ');
		if (first.Length < 2 || first[0] != "GET") return ("", [], true);
		string host = lines.Skip(1).FirstOrDefault(l => l.StartsWith("Host:", StringComparison.OrdinalIgnoreCase))?[5..].Trim() ?? "";
		int colon = host.LastIndexOf(':');
		if (colon > 0) host = host[..colon];
		int q = first[1].IndexOf('?');
		var query = new Dictionary<string, string>(StringComparer.Ordinal);
		if (q >= 0)
			foreach (string pair in first[1][(q + 1)..].Split('&', StringSplitOptions.RemoveEmptyEntries))
			{
				int eq = pair.IndexOf('=');
				query[Text(eq < 0 ? pair : pair[..eq])] = eq < 0 ? "" : Text(pair[(eq + 1)..]);
			}
		return (q < 0 ? first[1] : first[1][..q], query, host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || host == "127.0.0.1");

		static string Text(string s) => Uri.UnescapeDataString(s.Replace('+', ' '));
	}

	private async Task AnswerAsync(NetworkStream stream, string path, Dictionary<string, string> query, bool forThisPc, CancellationToken token)
	{
		// A web page could point its own name at this PC; such a request still carries that name, so it is refused.
		if (!forThisPc) { await SendAsync(stream, 403, "text/plain", "This is only for this PC.", token).ConfigureAwait(false); return; }
		if (path is "/" or "/overlay" or "/overlay/") path = "/overlay/index.html";
		if (path.StartsWith("/overlay/", StringComparison.Ordinal))
		{
			string? page = Page(path[9..]);
			await SendAsync(stream, page == null ? 404 : 200, page == null ? "text/plain" : "text/html; charset=utf-8", page ?? "No such page.", token).ConfigureAwait(false);
			return;
		}
		string key = query.GetValueOrDefault("key", "");
		if (path == "/api/broadcast")
		{
			string body;
			lock (_gate) body = JsonSerializer.Serialize(new { current = _current, events = Array.Empty<object>() });
			await SendAsync(stream, 200, "application/json", body, token).ConfigureAwait(false);
			return;
		}
		string[] parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length is not (3 or 4) || parts[0] != "api" || parts[1] != "broadcast" || Ask(Uri.UnescapeDataString(parts[2])) is not { } feed)
		{
			await SendAsync(stream, 404, "application/json", "{\"error\":\"no such event on this PC\"}", token).ConfigureAwait(false);
			return;
		}
		RelayEvent? e;
		string? server;
		lock (_gate) { e = _events.GetValueOrDefault(feed.Id); server = _server; }
		if (e == null) return;
		bool realTime = !string.IsNullOrEmpty(e.StreamKey) && key == e.StreamKey;
		switch (parts.Length == 3 ? "" : parts[3])
		{
			case "":
				string? now = null;
				for (int i = 0; i < 20 && now == null; i++) // the first ask: the server's answer is on its way
				{
					lock (_gate) now = Pick(feed, realTime, e.DelaySeconds);
					if (now == null && !realTime && e.DelaySeconds > 0) break;
					if (now == null) await Task.Delay(100, token).ConfigureAwait(false);
				}
				await SendAsync(stream, now == null ? 404 : 200, "application/json", now ?? "{\"error\":\"nothing from the server yet\"}", token).ConfigureAwait(false);
				return;
			case "cams" when realTime:
				using (var ask = CancellationTokenSource.CreateLinkedTokenSource(token))
				{
					ask.CancelAfter(TimeSpan.FromSeconds(15));
					using var cams = await _http.GetAsync($"{server}/api/broadcast/{Uri.EscapeDataString(feed.Id)}/cams?key={Uri.EscapeDataString(key)}", ask.Token).ConfigureAwait(false);
					await SendAsync(stream, (int)cams.StatusCode, "application/json", await cams.Content.ReadAsStringAsync(ask.Token).ConfigureAwait(false), token).ConfigureAwait(false);
				}
				return;
			case "stream":
				await StreamAsync(stream, feed, e, realTime, int.TryParse(query.GetValueOrDefault("every"), out int every) ? Math.Clamp(every, 1, 60) : 1, token).ConfigureAwait(false);
				return;
			default:
				await SendAsync(stream, 404, "application/json", "{\"error\":\"not here\"}", token).ConfigureAwait(false);
				return;
		}
	}

	private async Task StreamAsync(NetworkStream stream, Feed feed, RelayEvent e, bool realTime, int every, CancellationToken token)
	{
		var viewer = new Viewer(realTime, every);
		string? first;
		lock (_gate)
		{
			feed.Viewers.Add(viewer);
			first = Pick(feed, realTime, e.DelaySeconds);
		}
		using var gone = CancellationTokenSource.CreateLinkedTokenSource(token);
		try
		{
			_ = WatchForCloseAsync(stream, gone);
			await WriteAsync(stream, "HTTP/1.1 200 OK\r\nContent-Type: text/event-stream\r\nCache-Control: no-cache\r\nConnection: close\r\n\r\n: connected\n\n", gone.Token).ConfigureAwait(false);
			if (first != null) await WriteAsync(stream, "event: snapshot\ndata: " + first + "\n\n", gone.Token).ConfigureAwait(false);
			await foreach (string json in viewer.Updates.Reader.ReadAllAsync(gone.Token).ConfigureAwait(false))
				await WriteAsync(stream, "event: snapshot\ndata: " + json + "\n\n", gone.Token).ConfigureAwait(false);
		}
		finally
		{
			lock (_gate) { feed.Viewers.Remove(viewer); feed.LastAsked = DateTime.UtcNow; }
		}
	}

	/// <summary>An overlay sends nothing more after its request, so a read that ends means OBS closed it.</summary>
	private static async Task WatchForCloseAsync(NetworkStream stream, CancellationTokenSource gone)
	{
		try { byte[] one = new byte[1]; while (await stream.ReadAsync(one, gone.Token).ConfigureAwait(false) > 0) { } }
		catch (Exception ex) when (ex is IOException or OperationCanceledException or ObjectDisposedException) { }
		try { gone.Cancel(); } catch (ObjectDisposedException) { }
	}

	/// <summary>An overlay page built into Co-Driver (index, overlay or cam), or null.</summary>
	private static string? Page(string name)
	{
		using Stream? page = typeof(OverlayRelay).Assembly.GetManifestResourceStream("overlay/" + name);
		if (page == null) return null;
		using var reader = new StreamReader(page, Encoding.UTF8);
		return reader.ReadToEnd();
	}

	private static Task SendAsync(NetworkStream stream, int status, string type, string body, CancellationToken token) =>
		WriteAsync(stream, $"HTTP/1.1 {status} {(status == 200 ? "OK" : status == 403 ? "Forbidden" : "Not Found")}\r\nContent-Type: {type}\r\nContent-Length: {Encoding.UTF8.GetByteCount(body)}\r\nCache-Control: no-cache\r\nConnection: close\r\n\r\n{body}", token);

	private static async Task WriteAsync(NetworkStream stream, string text, CancellationToken token) => await stream.WriteAsync(Encoding.UTF8.GetBytes(text), token).ConfigureAwait(false);
}
