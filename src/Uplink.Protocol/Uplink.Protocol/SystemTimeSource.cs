using System;

namespace Uplink.Protocol;

public sealed class SystemTimeSource : ITimeSource
{
	public static readonly SystemTimeSource Instance = new SystemTimeSource();

	public DateTime UtcNow => DateTime.UtcNow;

	public string Detail => "system clock, uncorrected";
}
