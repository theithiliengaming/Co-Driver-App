namespace Uplink.Protocol;

public sealed record CrewEvent
{
	public required string Id { get; init; }

	public required string RaceId { get; init; }

	public required string Type { get; init; }

	public string? VehicleId { get; init; }

	public string? Driver { get; init; }

	public string? Text { get; init; }

	public string? RequestId { get; init; }

	public string? RequestType { get; init; }

	public string? PlaceId { get; init; }

	public string? Member { get; init; }

	public long TUtcMicros { get; init; }
}
