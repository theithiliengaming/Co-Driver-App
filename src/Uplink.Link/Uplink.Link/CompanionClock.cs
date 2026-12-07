using System;
using Uplink.Protocol;
using Uplink.Time;

namespace Uplink.Link;

public sealed class CompanionClock(SynchronisedClock? clock) : ITimeSource
{
	public DateTime UtcNow => clock?.UtcNow ?? DateTime.UtcNow;

	public ClockQuality Quality => clock?.Quality ?? ClockQuality.Unsynchronised;

	public long UncertaintyMicros => clock?.UncertaintyMicros ?? 0;

	public string Detail => clock?.Detail ?? "no time source - using the system clock as-is";
}
