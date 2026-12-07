using System.Text.Json;
using System.Threading.Channels;
using Uplink.Protocol;

namespace Uplink.Core.Api;

/// <summary>
/// The hook for the website's live radar. Every lobby frame that is public (live view "Everyone" and
/// the host has agreed races may be shown publicly) is streamed to browsers as Server-Sent Events at
/// GET /api/live/{lobbyId}. A page can draw it with a few lines of JavaScript; the full 3D radar
/// (the viewer from the app) is a later step.
/// </summary>
public sealed class LiveFeed
{
	private readonly object _gate = new();
	private readonly Dictionary<string, List<Channel<string>>> _watchers = new(StringComparer.Ordinal);

	public LiveFeed(CoreHub hub)
	{
		hub.FrameReady += Publish;
	}

	public int Watching(string lobby) { lock (_gate) return _watchers.GetValueOrDefault(lobby)?.Count ?? 0; }

	private void Publish(string lobby, PositionFrame frame)
	{
		List<Channel<string>>? watchers;
		lock (_gate) watchers = _watchers.GetValueOrDefault(lobby)?.ToList();
		if (watchers == null || watchers.Count == 0) return;
		var json = JsonSerializer.Serialize(frame, ProtocolJsonContext.Default.PositionFrame);
		foreach (var w in watchers) w.Writer.TryWrite(json);
	}

	public async Task StreamAsync(string lobby, HttpResponse response, CancellationToken token)
	{
		var channel = Channel.CreateBounded<string>(new BoundedChannelOptions(8) { FullMode = BoundedChannelFullMode.DropOldest });
		lock (_gate)
		{
			if (!_watchers.TryGetValue(lobby, out var list)) _watchers[lobby] = list = [];
			list.Add(channel);
		}
		try
		{
			response.Headers.ContentType = "text/event-stream";
			response.Headers.CacheControl = "no-cache";
			await response.WriteAsync(": connected\n\n", token);
			await response.Body.FlushAsync(token);
			await foreach (var json in channel.Reader.ReadAllAsync(token))
			{
				await response.WriteAsync("event: frame\ndata: " + json + "\n\n", token);
				await response.Body.FlushAsync(token);
			}
		}
		catch (OperationCanceledException) { }
		finally
		{
			lock (_gate) _watchers.GetValueOrDefault(lobby)?.Remove(channel);
		}
	}
}
