using System;

namespace Uplink.Ocr;

public sealed class SignFlipGuard
{
	private sealed class Axis
	{
		private double? _trusted;

		private DateTime _trustedAt;

		private double _rate;

		private readonly bool[] _recent = new bool[45];

		private int _recentCount;

		private int _recentNext;

		private int _mirrors;

		private double? _jump;

		public void Reset()
		{
			_trusted = null;
			_rate = 0.0;
			_jump = null;
			ClearRecent();
		}

		public bool Judge(DateTime utc, ref double? value)
		{
			double? num = value;
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				num = _trusted;
				if (num.HasValue)
				{
					double valueOrDefault2 = num.GetValueOrDefault();
					double totalSeconds = (utc - _trustedAt).TotalSeconds;
					double num2 = valueOrDefault2 + ((totalSeconds > 0.0) ? (_rate * totalSeconds) : 0.0);
					double num3 = Math.Abs(Wrap(valueOrDefault - num2));
					double num4 = Math.Abs(Wrap(0.0 - valueOrDefault - num2));
					if (num4 <= 6.0 && num4 + 10.0 < num3)
					{
						if (Record(mirror: true) >= 30)
						{
							Anchor(utc, valueOrDefault);
							return false;
						}
						Trust(utc, 0.0 - valueOrDefault);
						value = 0.0 - valueOrDefault;
						return true;
					}
					if (num3 <= 20.0)
					{
						Record(mirror: false);
						Trust(utc, valueOrDefault);
						_jump = null;
						return false;
					}
					num = _jump;
					if (num.HasValue)
					{
						double valueOrDefault3 = num.GetValueOrDefault();
						if (Math.Abs(Wrap(valueOrDefault - valueOrDefault3)) <= 20.0)
						{
							Anchor(utc, valueOrDefault);
							goto IL_0157;
						}
					}
					_jump = valueOrDefault;
					goto IL_0157;
				}
				Anchor(utc, valueOrDefault);
				return false;
			}
			return false;
			IL_0157:
			return false;
		}

		private void Trust(DateTime utc, double angle)
		{
			double totalSeconds = (utc - _trustedAt).TotalSeconds;
			double? trusted = _trusted;
			if (trusted.HasValue)
			{
				double valueOrDefault = trusted.GetValueOrDefault();
				if (totalSeconds > 0.0)
				{
					_rate = Math.Clamp(Wrap(angle - valueOrDefault) / totalSeconds, -900.0, 900.0);
				}
			}
			_trusted = angle;
			_trustedAt = utc;
		}

		private void Anchor(DateTime utc, double angle)
		{
			_trusted = angle;
			_trustedAt = utc;
			_rate = 0.0;
			_jump = null;
			ClearRecent();
		}

		private int Record(bool mirror)
		{
			if (_recentCount == 45 && _recent[_recentNext])
			{
				_mirrors--;
			}
			_recent[_recentNext] = mirror;
			if (mirror)
			{
				_mirrors++;
			}
			_recentNext = (_recentNext + 1) % 45;
			if (_recentCount < 45)
			{
				_recentCount++;
			}
			return _mirrors;
		}

		private void ClearRecent()
		{
			Array.Clear(_recent);
			_recentCount = (_recentNext = (_mirrors = 0));
		}
	}

	public static readonly TimeSpan Forget = TimeSpan.FromSeconds(1L);

	private readonly Axis[] _axes = new Axis[3]
	{
		new Axis(),
		new Axis(),
		new Axis()
	};

	private DateTime _last;

	public bool Correct(DateTime utc, ref double? pitch, ref double? yaw, ref double? roll)
	{
		if (_last != default(DateTime) && (utc - _last).Duration() > Forget)
		{
			Axis[] axes = _axes;
			for (int i = 0; i < axes.Length; i++)
			{
				axes[i].Reset();
			}
		}
		_last = utc;
		return (byte)(0u | (_axes[0].Judge(utc, ref pitch) ? 1u : 0u) | (_axes[1].Judge(utc, ref yaw) ? 1u : 0u) | (_axes[2].Judge(utc, ref roll) ? 1u : 0u)) != 0;
	}

	internal static double Wrap(double degrees)
	{
		degrees %= 360.0;
		if (degrees > 180.0)
		{
			degrees -= 360.0;
		}
		if (degrees < -180.0)
		{
			degrees += 360.0;
		}
		return degrees;
	}
}
