using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Navigation;

namespace Uplink.Panel;

public sealed class MarkerSmoother
{
	public static readonly TimeSpan Settle = TimeSpan.FromMilliseconds(150L);

	public static readonly TimeSpan Gap = TimeSpan.FromMilliseconds(500L);

	private readonly Dictionary<string, (ScreenPoint At, DateTime Utc)> _last = new Dictionary<string, (ScreenPoint, DateTime)>(StringComparer.Ordinal);

	public ScreenPoint Smooth(string id, ScreenPoint raw, DateTime utc, int viewportWidth)
	{
		if (!_last.TryGetValue(id, out (ScreenPoint, DateTime) value) || utc - value.Item2 > Gap || value.Item1.OnScreen != raw.OnScreen || Math.Abs(raw.X - value.Item1.X) > (double)viewportWidth / 4.0 || Math.Abs(raw.Y - value.Item1.Y) > (double)viewportWidth / 4.0)
		{
			_last[id] = (raw, utc);
			return raw;
		}
		double totalSeconds = (utc - value.Item2).TotalSeconds;
		if (totalSeconds <= 0.0)
		{
			return value.Item1;
		}
		double num = 1.0 - Math.Exp((0.0 - totalSeconds) / Settle.TotalSeconds);
		ScreenPoint screenPoint = raw with
		{
			X = value.Item1.X + (raw.X - value.Item1.X) * num,
			Y = value.Item1.Y + (raw.Y - value.Item1.Y) * num
		};
		_last[id] = (screenPoint, utc);
		return screenPoint;
	}

	public void Keep(IReadOnlySet<string> shown)
	{
		foreach (string item in _last.Keys.Where((string k) => !shown.Contains(k)).ToList())
		{
			_last.Remove(item);
		}
	}
}
