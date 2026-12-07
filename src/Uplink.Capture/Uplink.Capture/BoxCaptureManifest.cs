using System;

namespace Uplink.Capture;

public sealed record BoxCaptureManifest
{
	public int Version { get; init; } = 1;

	public string CaptureId { get; init; } = "";

	public DateTime StartedAtUtc { get; init; }

	public DateTime? EndedAtUtc { get; init; }

	public int FrameCount { get; init; }

	public int DroppedFrames { get; init; }

	public int SessionRateHz { get; init; } = 30;

	public double BoxRateHz { get; init; } = 30.0;

	public int EveryNth { get; init; } = 1;

	public bool Loose { get; init; }

	public string PixelFormat { get; init; } = "bgra8888";

	public string ClockNote { get; init; } = "";

	public string DecoderVersion { get; init; } = "";

	public string CaptureBackend { get; init; } = "";

	public string Zone { get; init; } = "";

	public int WindowWidth { get; init; }

	public int WindowHeight { get; init; }

	public BoxLayout Layout { get; init; } = new BoxLayout();

	public string CalibrationReport { get; init; } = "";
}
