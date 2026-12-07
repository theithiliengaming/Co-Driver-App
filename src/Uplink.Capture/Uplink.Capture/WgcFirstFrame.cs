using System;

namespace Uplink.Capture;

public static class WgcFirstFrame
{
	public static readonly TimeSpan Limit = TimeSpan.FromSeconds(1.5);

	public static bool Await(Func<bool> update, Func<TimeSpan> elapsed, TimeSpan limit, Action pause)
	{
		while (true)
		{
			if (update())
			{
				return true;
			}
			if (elapsed() >= limit)
			{
				break;
			}
			pause();
		}
		return false;
	}
}
