using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Uplink.Capture;

public sealed class SessionLog
{
	private sealed class Detacher(SessionLog log, ISessionLogSink sink) : IDisposable
	{
		private int _done;

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _done, 1) == 0)
			{
				log.Detach(sink);
			}
		}
	}

	private readonly object _gate = new object();

	private readonly Queue<SessionMessage> _kept = new Queue<SessionMessage>();

	private long _count;

	private ISessionLogSink[] _sinks = Array.Empty<ISessionLogSink>();

	public void Add(MessageLevel level, string text, RecorderNotice? kind = null)
	{
		SessionMessage sessionMessage = new SessionMessage(DateTime.Now, level, text, kind);
		ISessionLogSink[] sinks;
		lock (_gate)
		{
			_kept.Enqueue(sessionMessage);
			if (_kept.Count > 100)
			{
				_kept.Dequeue();
			}
			_count++;
			sinks = _sinks;
		}
		ISessionLogSink[] array = sinks;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Write(sessionMessage);
		}
	}

	public void Trace(string text)
	{
		SessionMessage message = new SessionMessage(DateTime.Now, MessageLevel.Info, text);
		ISessionLogSink[] sinks;
		lock (_gate)
		{
			sinks = _sinks;
		}
		ISessionLogSink[] array = sinks;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Write(message);
		}
	}

	public IDisposable Attach(ISessionLogSink sink)
	{
		lock (_gate)
		{
			ISessionLogSink[] sinks = _sinks;
			int num = 0;
			ISessionLogSink[] array = new ISessionLogSink[1 + sinks.Length];
			ReadOnlySpan<ISessionLogSink> readOnlySpan = new ReadOnlySpan<ISessionLogSink>(sinks);
			readOnlySpan.CopyTo(new Span<ISessionLogSink>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			array[num] = sink;
			_sinks = array;
		}
		return new Detacher(this, sink);
	}

	private void Detach(ISessionLogSink sink)
	{
		lock (_gate)
		{
			_sinks = _sinks.Where((ISessionLogSink s) => s != sink).ToArray();
		}
	}

	public IReadOnlyList<SessionMessage> Since(long seen, out long count)
	{
		lock (_gate)
		{
			count = _count;
			long num = Math.Min(_count - seen, _kept.Count);
			return (num <= 0) ? Array.Empty<SessionMessage>() : _kept.Skip(_kept.Count - (int)num).ToArray();
		}
	}
}
