using System;

namespace Uplink.Panel;

public readonly record struct SessionCounters(DateTime At, long Seen, long Dropped, long Late, long Failed, long Behind, long NoPosition, long Unresolved)
{
	public double DroppedPercent
	{
		get
		{
			if (Seen + Dropped <= 0)
			{
				return 0.0;
			}
			return 100.0 * (double)Dropped / (double)(Seen + Dropped);
		}
	}

	public double NoPositionPercent
	{
		get
		{
			if (Seen <= 0)
			{
				return 0.0;
			}
			return 100.0 * (double)NoPosition / (double)Seen;
		}
	}

	public double UnresolvedPercent
	{
		get
		{
			if (Seen <= 0)
			{
				return 0.0;
			}
			return 100.0 * (double)Unresolved / (double)Seen;
		}
	}

	public static SessionCounters operator -(SessionCounters a, SessionCounters b)
	{
		return new SessionCounters(a.At, a.Seen - b.Seen, a.Dropped - b.Dropped, a.Late - b.Late, a.Failed - b.Failed, a.Behind - b.Behind, a.NoPosition - b.NoPosition, a.Unresolved - b.Unresolved);
	}
}
