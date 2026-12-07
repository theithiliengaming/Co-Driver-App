using System;
using System.Collections.Generic;
using Uplink.Navigation;
using Uplink.Protocol;

namespace Uplink.Panel;

public sealed class LobbyRacers
{
	public static readonly TimeSpan Stale = TimeSpan.FromSeconds(3L);

	private readonly object _gate = new object();

	private readonly Dictionary<string, PositionUpdate> _latest = new Dictionary<string, PositionUpdate>(StringComparer.Ordinal);

	public static bool IsRacer(NavPoint point)
	{
		return point.Id.StartsWith("racer:", StringComparison.Ordinal);
	}

	public void Observe(PositionFrame frame)
	{
		lock (_gate)
		{
			foreach (PositionUpdate racer in frame.Racers)
			{
				if (!_latest.TryGetValue(racer.Uuid, out PositionUpdate value) || value.TUtcMicros < racer.TUtcMicros)
				{
					_latest[racer.Uuid] = racer;
				}
			}
		}
	}

	public void Clear()
	{
		lock (_gate)
		{
			_latest.Clear();
		}
	}

	public IReadOnlyList<NavPoint> Targets(DateTime nowUtc, string selfUuid, IReadOnlyDictionary<string, string> names, Func<string?, string?> classificationOf)
	{
		long num = ProtocolTime.ToMicros(nowUtc - Stale);
		List<NavPoint> list = new List<NavPoint>();
		lock (_gate)
		{
			foreach (PositionUpdate value2 in _latest.Values)
			{
				if (value2.TUtcMicros >= num && !string.Equals(value2.Uuid, selfUuid, StringComparison.OrdinalIgnoreCase))
				{
					bool flag = value2.Set == CoordinateSet.Local;
					list.Add(new NavPoint
					{
						Id = "racer:" + value2.Uuid,
						Name = ((names.TryGetValue(value2.Uuid, out string value) && value.Length > 0) ? value : ((value2.Uuid.Length >= 8) ? value2.Uuid.Substring(0, 8) : value2.Uuid)),
						Comment = "in your lobby",
						Kind = NavPointKind.Target,
						Frame = (flag ? NavFrame.Local : NavFrame.Global),
						Container = (flag ? (classificationOf(value2.Container) ?? value2.Container ?? "") : ""),
						X = value2.X,
						Y = value2.Y,
						Z = value2.Z
					});
				}
			}
			return list;
		}
	}
}
