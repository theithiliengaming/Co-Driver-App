using System;
using Uplink.Contracts;

namespace Uplink.Ocr;

public interface IFrameDecoder
{
	PositionSample Decode(ReadOnlySpan<byte> bgra, int stride, DateTime timestampUtc, out FrameStageTimings timings);
}
