using System;

namespace Uplink.Capture;

public readonly record struct CaptureResult(bool Ok, int Width, int Height, int Stride, string? Failure, TimeSpan? FrameAge = null)
{
	public static CaptureResult Failed(string reason)
	{
		return new CaptureResult(Ok: false, 0, 0, 0, reason);
	}

	public DateTime StampOf(DateTime grabStamp)
	{
		TimeSpan? frameAge = FrameAge;
		if (frameAge.HasValue)
		{
			TimeSpan valueOrDefault = frameAge.GetValueOrDefault();
			return grabStamp - valueOrDefault;
		}
		return grabStamp;
	}
}
