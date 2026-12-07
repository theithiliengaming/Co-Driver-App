using System;
using System.Globalization;
using Uplink.Protocol;

namespace Uplink.Time;

/// <summary>
/// The state of the NTP-synchronised clock. Rewritten as a record: the published build had its
/// record members trimmed away, which left the decompiled class without its `with` support.
/// </summary>
public sealed record ClockStatus
{
	public required ClockHealth Health { get; init; }

	public required TimeSpan Offset { get; init; }

	public required TimeSpan RoundTripDelay { get; init; }

	public DateTime? LastSyncUtc { get; init; }

	public string? LastError { get; init; }

	public string Server { get; init; } = "";

	public TimeSpan Uncertainty => RoundTripDelay / 2.0;

	public ClockQuality Quality => Health switch
	{
		ClockHealth.Synchronised => ClockQuality.Synchronised,
		ClockHealth.Stale => ClockQuality.Stale,
		_ => ClockQuality.Unsynchronised,
	};

	public long UncertaintyMicros => (long)(Uncertainty.TotalMilliseconds * 1000.0);

	public static ClockStatus Never(string server) => new()
	{
		Health = ClockHealth.Unsynchronised,
		Offset = TimeSpan.Zero,
		RoundTripDelay = TimeSpan.Zero,
		Server = server
	};

	public override string ToString()
	{
		if (Health == ClockHealth.Unsynchronised)
		{
			return LastError == null ? "not synchronised" : "not synchronised: " + LastError;
		}
		return string.Create(CultureInfo.InvariantCulture,
			$"{(Health == ClockHealth.Synchronised ? "ok" : "stale")} {Offset.TotalMilliseconds:+0.0;-0.0}ms ±{Uncertainty.TotalMilliseconds:0.0}ms");
	}
}
