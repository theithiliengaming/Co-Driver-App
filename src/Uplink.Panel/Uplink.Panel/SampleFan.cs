using Uplink.Capture;
using Uplink.Contracts;

namespace Uplink.Panel;

public sealed class SampleFan(LivePublisher live, SoloRace race, RallyGates gates) : IRecorderObserver
{
	public void Sample(PositionSample sample, bool accepted)
	{
		live.Sample(sample, accepted);
		race.Observe(sample);
		gates.Observe(sample);
	}

	public void Notice(RecorderNotice kind, string message)
	{
		live.Notice(kind, message);
	}

	public void Timing(string report)
	{
		live.Timing(report);
	}
}
