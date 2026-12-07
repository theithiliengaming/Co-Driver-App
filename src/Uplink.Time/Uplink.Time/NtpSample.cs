using System;

namespace Uplink.Time;

public readonly record struct NtpSample(DateTime ClientTransmit, DateTime ServerReceive, DateTime ServerTransmit, DateTime ClientReceive)
{
	public TimeSpan Offset => (ServerReceive - ClientTransmit + (ServerTransmit - ClientReceive)) / 2.0;

	public TimeSpan RoundTripDelay => ClientReceive - ClientTransmit - (ServerTransmit - ServerReceive);
}
