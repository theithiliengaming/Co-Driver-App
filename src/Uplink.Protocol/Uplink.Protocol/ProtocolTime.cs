using System;

namespace Uplink.Protocol;

public static class ProtocolTime
{
	private static readonly DateTime Epoch = DateTime.UnixEpoch;

	private static readonly long MaxMicros = (DateTime.MaxValue - Epoch).Ticks / 10;

	private static readonly long MinMicros = (DateTime.MinValue - Epoch).Ticks / 10;

	public static long ToMicros(DateTime utc)
	{
		return (utc - Epoch).Ticks / 10;
	}

	public static DateTime FromMicros(long micros)
	{
		if (micros < MaxMicros)
		{
			if (micros > MinMicros)
			{
				return Epoch.AddTicks(micros * 10);
			}
			return DateTime.MinValue;
		}
		return DateTime.MaxValue;
	}
}
