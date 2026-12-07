using System;
using Uplink.Protocol;

namespace Uplink.Capture;

public sealed class CapturePlayTimeSource(CapturePlayCapture capture) : ITimeSource
{
	public DateTime UtcNow => capture.PeekNextStampUtc();

	public string Detail => "replayed from " + capture.Manifest.CaptureId + "; original clock: " + ((capture.Manifest.ClockNote.Length > 0) ? capture.Manifest.ClockNote : "not recorded");
}
