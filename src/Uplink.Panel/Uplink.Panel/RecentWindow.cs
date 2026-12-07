using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Panel;

public sealed class RecentWindow(TimeSpan span)
{
	private readonly Queue<SessionCounters> _history = new Queue<SessionCounters>();

	public TimeSpan Span { get; } = span;

	public SessionCounters Add(SessionCounters now)
	{
		if (_history.Count > 0 && now.Seen + now.Dropped < _history.Last().Seen + _history.Last().Dropped)
		{
			_history.Clear();
		}
		_history.Enqueue(now);
		while (_history.Count > 1 && now.At - _history.ElementAt(1).At >= Span)
		{
			_history.Dequeue();
		}
		return now - _history.Peek();
	}
}
