using System;

namespace Uplink.Protocol;

public sealed record MapPackageRequest
{
	public required string RequestId { get; init; }

	public required Guid MapId { get; init; }

	public string Revision { get; init; } = "";

	public string Lobby { get; init; } = "";

	public long Offset { get; init; }

	public int MaxBytes { get; init; } = 196608;
}
