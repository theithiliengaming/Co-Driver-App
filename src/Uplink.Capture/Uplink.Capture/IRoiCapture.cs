using System;

namespace Uplink.Capture;

public interface IRoiCapture : IDisposable
{
	string Name { get; }

	bool IsLive => true;

	bool StampsAtPresentation => false;

	CaptureResult Capture(out ReadOnlySpan<byte> bgra);
}
