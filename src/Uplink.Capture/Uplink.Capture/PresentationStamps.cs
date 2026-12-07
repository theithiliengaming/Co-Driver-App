using System;

namespace Uplink.Capture;

public sealed class PresentationStamps
{
	public static readonly long Margin = TimeSpan.FromMilliseconds(1L).Ticks;

	private long _lastPresented;

	private long _floor;

	public TimeSpan? Next(long began, long presented)
	{
		if (presented <= 0 || presented == _lastPresented)
		{
			_floor = Math.Max(_floor, began);
			return null;
		}
		_lastPresented = presented;
		long num = ((presented <= _floor) ? (_floor + Margin) : presented);
		TimeSpan value = TimeSpan.FromTicks(began - num);
		if (value.Duration() > WgcRoiCapture.StaleAfter)
		{
			_floor = Math.Max(_floor, began);
			return null;
		}
		_floor = num;
		return value;
	}
}
