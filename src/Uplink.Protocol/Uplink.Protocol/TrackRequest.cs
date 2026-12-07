namespace Uplink.Protocol;

public sealed record TrackRequest
{
	public required string RequestId { get; init; }

	public required string Uuid { get; init; }

	public required string RunId { get; init; }

	public long FromUtcMicros { get; init; }

	public long ToUtcMicros { get; init; }

	public CoordinateSet Set { get; init; }
}
