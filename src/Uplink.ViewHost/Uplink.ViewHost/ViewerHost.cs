using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.ViewHost;

public sealed class ViewerHost : IAsyncDisposable
{
	private sealed class Subscriber
	{
		private readonly ConcurrentDictionary<string, string> _newestFrame = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);

		private readonly Channel<string> _frameSignals = Channel.CreateBounded<string>(new BoundedChannelOptions(256)
		{
			FullMode = BoundedChannelFullMode.DropOldest,
			SingleReader = true
		});

		public ChannelReader<string> FrameSignals => _frameSignals.Reader;

		public Channel<string> Events { get; } = Channel.CreateBounded<string>(new BoundedChannelOptions(64)
		{
			FullMode = BoundedChannelFullMode.DropOldest,
			SingleReader = true
		});

		public void OfferFrame(string partitionId, string payload)
		{
			_newestFrame[partitionId] = payload;
			_frameSignals.Writer.TryWrite(partitionId);
		}

		public bool TryTakeFrame(out string payload)
		{
			string item;
			while (_frameSignals.Reader.TryRead(out item))
			{
				if (_newestFrame.TryRemove(item, out payload))
				{
					return true;
				}
			}
			foreach (string key in _newestFrame.Keys)
			{
				if (_newestFrame.TryRemove(key, out payload))
				{
					return true;
				}
			}
			payload = "";
			return false;
		}

		public void Complete()
		{
			_frameSignals.Writer.TryComplete();
			Events.Writer.TryComplete();
		}
	}

	private readonly ViewerHostOptions _options;

	private readonly ILogger _log;

	private readonly ViewerAssets _assets;

	private volatile MapAssets _maps;

	private readonly HttpListener _listener = new HttpListener();

	private readonly ConcurrentDictionary<Guid, Subscriber> _subscribers = new ConcurrentDictionary<Guid, Subscriber>();

	private CancellationTokenSource? _cts;

	private Task? _acceptLoop;

	private int _port;

	private ViewSettings _viewSettings = new ViewSettings();

	private double _clockOffsetMs;

	private bool _clockOffsetKnown;

	private MatchReplay? _lastMatch;

	public Func<TrackRequest, CancellationToken, Task<TrackSegment?>>? TrackSource { get; set; }

	public Func<CoreState?>? StateSource { get; }

	public Func<RaceState?>? RaceSource { get; set; }

	public Func<RallyRace?>? RallySource { get; }

	public Func<RallyStanding?>? StandingSource { get; }

	public Func<PresentationDocument?>? PresentationSource { get; set; }

	public Func<string?>? SelfSource { get; set; }

	public ViewSettings ViewSettings
	{
		set
		{
			_viewSettings = value;
			BroadcastView(value);
		}
	}

	public double ClockOffsetMs
	{
		set
		{
			if (_clockOffsetKnown && Math.Abs(value - _clockOffsetMs) < 5.0)
			{
				return;
			}
			_clockOffsetMs = value;
			_clockOffsetKnown = true;
			if (_subscribers.IsEmpty)
			{
				return;
			}
			string item = ClockEvent(value);
			foreach (KeyValuePair<Guid, Subscriber> subscriber in _subscribers)
			{
				subscriber.Deconstruct(out var _, out var value2);
				value2.Events.Writer.TryWrite(item);
			}
		}
	}

	public int Port => _port;

	public string Url
	{
		get
		{
			if (_port != 0)
			{
				return $"http://{_options.BindAddress}:{_port}/";
			}
			return "";
		}
	}

	public event Action<ViewerReport>? ReportReceived;

	private static string ClockEvent(double offsetMs)
	{
		return "event: clock\ndata: " + JsonSerializer.Serialize(new ClockOffset
		{
			OffsetMs = offsetMs
		}, ViewerJsonContext.Default.ClockOffset) + "\n\n";
	}

	public ViewerHost(ViewerHostOptions? options = null, ILogger? logger = null)
	{
		_options = options ?? new ViewerHostOptions();
		_log = logger ?? NullLogger.Instance;
		_assets = new ViewerAssets(_options.ViewerRoot);
		string mapsRoot = _options.MapsRoot;
		_maps = ((mapsRoot != null && mapsRoot.Length > 0) ? new MapAssets(MapCatalogue.Read(mapsRoot)) : MapAssets.None);
	}

	public void UseMaps(IReadOnlyList<MapDefinition> maps)
	{
		_maps = new MapAssets(maps);
	}

	public void Start()
	{
		_port = ((_options.Port > 0) ? _options.Port : FreePort(_options.BindAddress));
		_listener.Prefixes.Add($"http://{_options.BindAddress}:{_port}/");
		_listener.Start();
		_cts = new CancellationTokenSource();
		_acceptLoop = Task.Run(() => AcceptLoopAsync(_cts.Token));
		_log.LogInformation("View served on {Url} (loopback only, no credential needed)", Url);
	}

	private static int FreePort(string address)
	{
		using TcpListener tcpListener = new TcpListener(IPAddress.Parse(address), 0);
		tcpListener.Start();
		int port = ((IPEndPoint)tcpListener.LocalEndpoint).Port;
		tcpListener.Stop();
		return port;
	}

	public void Broadcast(string partitionId, PositionFrame frame)
	{
		if (_subscribers.IsEmpty)
		{
			return;
		}
		string text = JsonSerializer.Serialize(frame, ProtocolJsonContext.Default.PositionFrame);
		string payload = "event: frame\ndata: " + text + "\n\n";
		foreach (KeyValuePair<Guid, Subscriber> subscriber in _subscribers)
		{
			subscriber.Deconstruct(out var _, out var value);
			value.OfferFrame(partitionId, payload);
		}
	}

	public void BroadcastRace(RaceState race)
	{
		if (_subscribers.IsEmpty)
		{
			return;
		}
		string item = RaceEvent(race);
		foreach (KeyValuePair<Guid, Subscriber> subscriber in _subscribers)
		{
			subscriber.Deconstruct(out var _, out var value);
			value.Events.Writer.TryWrite(item);
		}
	}

	private static string RaceEvent(RaceState race)
	{
		return "event: race\ndata: " + JsonSerializer.Serialize(race, ProtocolJsonContext.Default.RaceState) + "\n\n";
	}

	private static string RallyEvent(RallyRace? rally)
	{
		return "event: rally\ndata: " + (((object)rally == null) ? "null" : JsonSerializer.Serialize(rally, ProtocolJsonContext.Default.RallyRace)) + "\n\n";
	}

	private static string StandingEvent(RallyStanding standing)
	{
		return "event: standing\ndata: " + JsonSerializer.Serialize(standing, ProtocolJsonContext.Default.RallyStanding) + "\n\n";
	}

	public void BroadcastPresentation(PresentationDocument document)
	{
		if (_subscribers.IsEmpty)
		{
			return;
		}
		string text = JsonSerializer.Serialize(document, ProtocolJsonContext.Default.PresentationDocument);
		string item = "event: presentation\ndata: " + text + "\n\n";
		foreach (KeyValuePair<Guid, Subscriber> subscriber in _subscribers)
		{
			subscriber.Deconstruct(out var _, out var value);
			value.Events.Writer.TryWrite(item);
		}
	}

	public void BroadcastMatch(MatchReplay match)
	{
		_lastMatch = match;
		if (_subscribers.IsEmpty)
		{
			return;
		}
		string item = MatchEvent(match);
		foreach (KeyValuePair<Guid, Subscriber> subscriber in _subscribers)
		{
			subscriber.Deconstruct(out var _, out var value);
			value.Events.Writer.TryWrite(item);
		}
	}

	private static string MatchEvent(MatchReplay match)
	{
		return "event: match\ndata: " + JsonSerializer.Serialize(match, ViewerJsonContext.Default.MatchReplay) + "\n\n";
	}

	private void BroadcastView(ViewSettings settings)
	{
		if (_subscribers.IsEmpty)
		{
			return;
		}
		string text = JsonSerializer.Serialize(settings, ViewerJsonContext.Default.ViewSettings);
		string item = "event: view\ndata: " + text + "\n\n";
		foreach (KeyValuePair<Guid, Subscriber> subscriber in _subscribers)
		{
			subscriber.Deconstruct(out var _, out var value);
			value.Events.Writer.TryWrite(item);
		}
	}

	private async Task AcceptLoopAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			HttpListenerContext context;
			try
			{
				context = await _listener.GetContextAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (HttpListenerException)
			{
				break;
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			Task.Run(() => HandleAsync(context, token), CancellationToken.None);
		}
	}

	private async Task HandleAsync(HttpListenerContext context, CancellationToken token)
	{
		_ = 6;
		try
		{
			string text = context.Request.Url?.AbsolutePath ?? "/";
			if (_assets.TryGet(text, out byte[] content, out string etag, out string contentType))
			{
				await WriteAssetAsync(context, content, etag, contentType).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			if (_maps.TryGet(text, out byte[] content2, out string contentType2))
			{
				await WriteMapAsync(context, content2, contentType2).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			switch (text)
			{
			case "/live":
				await StreamAsync(context, token).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "/track":
				await TrackAsync(context, token).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "/report":
				await ReportAsync(context).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "/health":
				await WriteJsonAsync(context, 200, "{\"ok\":true}").ConfigureAwait(continueOnCapturedContext: false);
				break;
			default:
				await WriteJsonAsync(context, 404, "{\"error\":\"no such endpoint\"}").ConfigureAwait(continueOnCapturedContext: false);
				break;
			}
		}
		catch (Exception ex)
		{
			_log.LogWarning("View request failed: {Message}", ex.Message);
			try
			{
				context.Response.Abort();
			}
			catch (Exception)
			{
			}
		}
	}

	private async Task StreamAsync(HttpListenerContext context, CancellationToken token)
	{
		context.Response.ContentType = "text/event-stream; charset=utf-8";
		context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
		context.Response.Headers["X-Accel-Buffering"] = "no";
		context.Response.SendChunked = true;
		StreamWriter writer = new StreamWriter(context.Response.OutputStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
		{
			AutoFlush = false
		};
		try
		{
			await writer.WriteAsync($"retry: {(int)_options.Retry.TotalMilliseconds}\n\n: connected\n\n").ConfigureAwait(continueOnCapturedContext: false);
			await writer.FlushAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			try
			{
				context.Response.Close();
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		Subscriber subscriber = new Subscriber();
		Guid id = Guid.NewGuid();
		_subscribers[id] = subscriber;
		_log.LogInformation("View connected ({Count} open)", _subscribers.Count);
		CoreState coreState = StateSource?.Invoke();
		if ((object)coreState != null)
		{
			subscriber.Events.Writer.TryWrite("event: state\ndata: " + JsonSerializer.Serialize(coreState, ProtocolJsonContext.Default.CoreState) + "\n\n");
		}
		RaceState raceState = RaceSource?.Invoke();
		if ((object)raceState != null)
		{
			subscriber.Events.Writer.TryWrite(RaceEvent(raceState));
		}
		RallyRace rallyRace = RallySource?.Invoke();
		if ((object)rallyRace != null)
		{
			subscriber.Events.Writer.TryWrite(RallyEvent(rallyRace));
		}
		RallyStanding rallyStanding = StandingSource?.Invoke();
		if ((object)rallyStanding != null)
		{
			subscriber.Events.Writer.TryWrite(StandingEvent(rallyStanding));
		}
		string text = SelfSource?.Invoke();
		if (text != null && text.Length > 0)
		{
			subscriber.Events.Writer.TryWrite("event: self\ndata: " + JsonSerializer.Serialize(new ViewerSelf
			{
				Uuid = text
			}, ViewerJsonContext.Default.ViewerSelf) + "\n\n");
		}
		PresentationDocument presentationDocument = PresentationSource?.Invoke();
		if ((object)presentationDocument != null)
		{
			subscriber.Events.Writer.TryWrite("event: presentation\ndata: " + JsonSerializer.Serialize(presentationDocument, ProtocolJsonContext.Default.PresentationDocument) + "\n\n");
		}
		subscriber.Events.Writer.TryWrite("event: view\ndata: " + JsonSerializer.Serialize(_viewSettings, ViewerJsonContext.Default.ViewSettings) + "\n\n");
		if (_clockOffsetKnown)
		{
			subscriber.Events.Writer.TryWrite(ClockEvent(_clockOffsetMs));
		}
		MatchReplay lastMatch = _lastMatch;
		if ((object)lastMatch != null)
		{
			subscriber.Events.Writer.TryWrite(MatchEvent(lastMatch));
		}
		try
		{
			while (!token.IsCancellationRequested)
			{
				string text2 = await NextAsync(subscriber, token).ConfigureAwait(continueOnCapturedContext: false);
				if (text2 == null)
				{
					break;
				}
				await writer.WriteAsync(text2).ConfigureAwait(continueOnCapturedContext: false);
				await writer.FlushAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_subscribers.TryRemove(id, out Subscriber _);
			subscriber.Complete();
			_log.LogInformation("View disconnected ({Count} open)", _subscribers.Count);
			try
			{
				writer.Dispose();
			}
			catch (Exception)
			{
			}
			try
			{
				context.Response.Close();
			}
			catch (Exception)
			{
			}
		}
	}

	private async Task<string?> NextAsync(Subscriber subscriber, CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			if (subscriber.Events.Reader.TryRead(out string item))
			{
				return item;
			}
			if (subscriber.TryTakeFrame(out string payload))
			{
				return payload;
			}
			using CancellationTokenSource wait = CancellationTokenSource.CreateLinkedTokenSource(token);
			wait.CancelAfter(_options.KeepAlive);
			Task<bool> events = subscriber.Events.Reader.WaitToReadAsync(wait.Token).AsTask();
			Task<bool> frames = subscriber.FrameSignals.WaitToReadAsync(wait.Token).AsTask();
			Task<bool> task = await Task.WhenAny(events, frames).ConfigureAwait(continueOnCapturedContext: false);
			Observe(events);
			Observe(frames);
			if (token.IsCancellationRequested)
			{
				return null;
			}
			if (task.IsCanceled || wait.IsCancellationRequested)
			{
				return ": keep-alive\n\n";
			}
			if (task.IsCompletedSuccessfully && !task.Result)
			{
				return null;
			}
		}
		return null;
	}

	private static void Observe(Task task)
	{
		task.ContinueWith((Task t) => t.Exception, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
	}

	private async Task TrackAsync(HttpListenerContext context, CancellationToken token)
	{
		NameValueCollection queryString = context.Request.QueryString;
		string text = queryString["uuid"];
		string text2 = queryString["run"];
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			await WriteJsonAsync(context, 400, "{\"error\":\"uuid and run are required\"}").ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		if (TrackSource == null)
		{
			await WriteJsonAsync(context, 503, "{\"error\":\"this panel is not connected to a Core\"}").ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		if (!long.TryParse(queryString["from"], out var result))
		{
			result = 0L;
		}
		if (!long.TryParse(queryString["to"], out var result2))
		{
			result2 = 0L;
		}
		TrackRequest arg = new TrackRequest
		{
			RequestId = Guid.NewGuid().ToString("N").Substring(0, 12),
			Uuid = text,
			RunId = text2,
			FromUtcMicros = result,
			ToUtcMicros = result2,
			Set = (string.Equals(queryString["set"], "global", StringComparison.OrdinalIgnoreCase) ? CoordinateSet.Global : CoordinateSet.Local)
		};
		TrackSegment trackSegment = await TrackSource(arg, token).ConfigureAwait(continueOnCapturedContext: false);
		if ((object)trackSegment == null)
		{
			await WriteJsonAsync(context, 504, "{\"error\":\"the Core did not answer in time\"}").ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (trackSegment.Error != null)
		{
			await WriteJsonAsync(context, 404, JsonSerializer.Serialize(trackSegment, ProtocolJsonContext.Default.TrackSegment)).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await WriteJsonAsync(context, 200, JsonSerializer.Serialize(trackSegment, ProtocolJsonContext.Default.TrackSegment)).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task ReportAsync(HttpListenerContext context)
	{
		if (!string.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
		{
			await WriteJsonAsync(context, 405, "{\"error\":\"POST a report here\"}").ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		byte[] buffer = new byte[65536];
		int filled;
		int num;
		for (filled = 0; filled < buffer.Length; filled += num)
		{
			num = await context.Request.InputStream.ReadAsync(buffer.AsMemory(filled)).ConfigureAwait(continueOnCapturedContext: false);
			if (num == 0)
			{
				break;
			}
		}
		if (filled == buffer.Length && context.Request.InputStream.ReadByte() != -1)
		{
			await WriteJsonAsync(context, 413, "{\"error\":\"that report is too large\"}").ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		try
		{
			ViewerReport viewerReport = JsonSerializer.Deserialize(buffer.AsSpan(0, filled), ViewerJsonContext.Default.ViewerReport);
			if ((object)viewerReport != null)
			{
				ReportReceived?.Invoke(viewerReport);
			}
		}
		catch (JsonException ex)
		{
			await WriteJsonAsync(context, 400, $"{{\"error\":\"{JsonEncodedText.Encode(ex.Message)}\"}}").ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		await WriteJsonAsync(context, 200, "{\"ok\":true}").ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task WriteAssetAsync(HttpListenerContext context, byte[] content, string etag, string contentType)
	{
		context.Response.Headers["ETag"] = etag;
		context.Response.Headers["Cache-Control"] = "no-cache";
		if (context.Request.Headers["If-None-Match"] == etag)
		{
			context.Response.StatusCode = 304;
			context.Response.ContentLength64 = 0L;
			context.Response.Close();
		}
		else
		{
			context.Response.StatusCode = 200;
			context.Response.ContentType = contentType;
			context.Response.ContentLength64 = content.Length;
			await context.Response.OutputStream.WriteAsync(content).ConfigureAwait(continueOnCapturedContext: false);
			context.Response.Close();
		}
	}

	private static async Task WriteMapAsync(HttpListenerContext context, byte[] content, string contentType)
	{
		context.Response.StatusCode = 200;
		context.Response.ContentType = contentType;
		context.Response.Headers["Cache-Control"] = "public, max-age=3600";
		context.Response.ContentLength64 = content.Length;
		await context.Response.OutputStream.WriteAsync(content).ConfigureAwait(continueOnCapturedContext: false);
		context.Response.Close();
	}

	private static async Task WriteJsonAsync(HttpListenerContext context, int status, string json)
	{
		context.Response.StatusCode = status;
		context.Response.ContentType = "application/json";
		byte[] bytes = Encoding.UTF8.GetBytes(json);
		context.Response.ContentLength64 = bytes.Length;
		await context.Response.OutputStream.WriteAsync(bytes).ConfigureAwait(continueOnCapturedContext: false);
		context.Response.Close();
	}

	public async ValueTask DisposeAsync()
	{
		if (_cts != null)
		{
			await _cts.CancelAsync().ConfigureAwait(continueOnCapturedContext: false);
			_cts.Dispose();
			_cts = null;
		}
		foreach (KeyValuePair<Guid, Subscriber> subscriber in _subscribers)
		{
			subscriber.Deconstruct(out var _, out var value);
			value.Complete();
		}
		_subscribers.Clear();
		try
		{
			if (_listener.IsListening)
			{
				_listener.Stop();
			}
		}
		catch (Exception)
		{
		}
		_listener.Close();
		if (_acceptLoop != null)
		{
			try
			{
				await _acceptLoop.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
			}
			_acceptLoop = null;
		}
	}
}
