using Uplink.Contracts;

namespace Uplink.Capture;

public sealed class NullRecorderObserver : IRecorderObserver
{
	public static readonly NullRecorderObserver Instance = new NullRecorderObserver();

	public void Sample(PositionSample sample, bool accepted)
	{
	}

	public void Notice(RecorderNotice kind, string message)
	{
	}

	public void Timing(string report)
	{
	}
}
