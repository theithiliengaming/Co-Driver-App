namespace Uplink.Protocol;

public sealed record RacerNotice
{
	public required string NoticeId { get; init; }

	public required string Uuid { get; init; }

	public required NoticeKind Kind { get; init; }

	public required string Text { get; init; }

	public bool RequiresAcknowledgement { get; init; }

	public long SentUtcMicros { get; init; }
}
