using System;
using System.Collections.Generic;

namespace Uplink.Protocol;

public sealed class Failover<T>
{
	private readonly IReadOnlyList<T> _candidates;

	private int _index;

	public T Current => _candidates[_index];

	public Failover(IReadOnlyList<T> candidates)
	{
		if (candidates.Count == 0)
		{
			throw new ArgumentException("nothing to connect to", "candidates");
		}
		_candidates = candidates;
	}

	public bool Failed()
	{
		_index++;
		if (_index < _candidates.Count)
		{
			return false;
		}
		_index = 0;
		return true;
	}

	public void Restart()
	{
		_index = 0;
	}
}
