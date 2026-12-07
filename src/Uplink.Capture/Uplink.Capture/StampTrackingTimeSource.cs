using System;
using System.Threading;
using Uplink.Protocol;

namespace Uplink.Capture;

public sealed class StampTrackingTimeSource(ITimeSource inner) : ITimeSource
{
	private long _lastTicks = DateTime.UtcNow.Ticks;

	public DateTime UtcNow
	{
		get
		{
			DateTime utcNow = inner.UtcNow;
			Volatile.Write(ref _lastTicks, utcNow.Ticks);
			return utcNow;
		}
	}

	public DateTime LastUtc => new DateTime(Volatile.Read(in _lastTicks), DateTimeKind.Utc);

	public string Detail => inner.Detail;
}
