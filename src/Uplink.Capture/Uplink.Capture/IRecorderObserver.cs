using Uplink.Contracts;

namespace Uplink.Capture;

public interface IRecorderObserver
{
	void Sample(PositionSample sample, bool accepted);

	void Notice(RecorderNotice kind, string message);

	void Timing(string report);
}
