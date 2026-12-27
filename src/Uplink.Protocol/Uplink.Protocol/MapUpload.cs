using System;

namespace Uplink.Protocol;

public sealed record MapUpload
{
	/// <summary>
	/// v2.1: the "lobby" that is Race Control's Track Library. Only event staff (a staff key) may send or take out a track
	/// there; it becomes an official track on the server, listed to every racer.
	/// </summary>
	public const string RaceControlLibrary = "race-control";

	public required string RequestId { get; init; }

	public required string UploadId { get; init; }

	public string Lobby { get; init; } = "";

	public long Offset { get; init; }

	public long TotalBytes { get; init; }

	public string Data { get; init; } = "";

	public Guid? Remove { get; init; }
}
