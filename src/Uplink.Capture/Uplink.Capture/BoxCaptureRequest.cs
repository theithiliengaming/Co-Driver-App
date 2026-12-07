namespace Uplink.Capture;

public sealed record BoxCaptureRequest
{
	public required string Root { get; init; }

	public double Fps { get; init; } = 10.0;

	public bool Loose { get; init; }

	public string? CaptureId { get; }

	public string? Zone { get; init; }
}
