using System;

namespace Uplink.Protocol;

public sealed record MapUpload
{
	public required string RequestId { get; init; }

	public required string UploadId { get; init; }

	public string Lobby { get; init; } = "";

	public long Offset { get; init; }

	public long TotalBytes { get; init; }

	public string Data { get; init; } = "";

	public Guid? Remove { get; init; }
}
