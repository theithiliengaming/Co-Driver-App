using System;
using Uplink.Contracts;

namespace Uplink.Capture;

public sealed class DecodeQuality(MissDecodePolicy policy = MissDecodePolicy.Drop)
{
	private int _global;

	private int _local;

	private int _orientation;

	private int _jumps;

	private int _dropped;

	private DateTime? _last;

	private Vec3? _previous;

	private DateTime _previousAt;

	public MissDecodePolicy Policy { get; } = policy;

	public DecodeErrorCounts Counts => new DecodeErrorCounts
	{
		Global = _global,
		Local = _local,
		Orientation = _orientation,
		ImplausibleJumps = _jumps,
		Dropped = _dropped,
		LastUtc = _last
	};

	public MissDecodeKind Inspect(PositionSample sample)
	{
		MissDecodeKind missDecodeKind = MissDecodeKind.None;
		if (!sample.Global.HasValue)
		{
			missDecodeKind |= MissDecodeKind.Global;
		}
		if (!sample.Local.HasValue && !sample.Flags.HasFlag(SampleFlags.NoContainer))
		{
			missDecodeKind |= MissDecodeKind.Local;
		}
		if (!sample.Pitch.HasValue || !sample.Yaw.HasValue || !sample.Roll.HasValue)
		{
			missDecodeKind |= MissDecodeKind.Orientation;
		}
		Vec3? vec = sample.Global ?? sample.Local;
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			Vec3? previous = _previous;
			if (previous.HasValue)
			{
				Vec3 valueOrDefault2 = previous.GetValueOrDefault();
				double totalSeconds = (sample.TimestampUtc - _previousAt).TotalSeconds;
				if (totalSeconds > 0.0 && Distance(valueOrDefault, valueOrDefault2) / totalSeconds > 200.0)
				{
					missDecodeKind |= MissDecodeKind.ImplausibleJump;
				}
			}
		}
		return missDecodeKind;
	}

	public bool Accept(PositionSample sample, out MissDecodeKind kind)
	{
		kind = Inspect(sample);
		if (kind != MissDecodeKind.None)
		{
			if (kind.HasFlag(MissDecodeKind.Global))
			{
				_global++;
			}
			if (kind.HasFlag(MissDecodeKind.Local))
			{
				_local++;
			}
			if (kind.HasFlag(MissDecodeKind.Orientation))
			{
				_orientation++;
			}
			if (kind.HasFlag(MissDecodeKind.ImplausibleJump))
			{
				_jumps++;
			}
			_last = sample.TimestampUtc;
		}
		bool flag = kind.HasFlag(MissDecodeKind.Global) && kind.HasFlag(MissDecodeKind.Local);
		int num;
		if (Policy != MissDecodePolicy.Keep)
		{
			num = ((!flag) ? 1 : 0);
			if (num == 0)
			{
				_dropped++;
				return (byte)num != 0;
			}
		}
		else
		{
			num = 1;
		}
		if ((sample.Global ?? sample.Local).HasValue)
		{
			_previous = sample.Global ?? sample.Local;
			_previousAt = sample.TimestampUtc;
		}
		return (byte)num != 0;
	}

	private static double Distance(Vec3 a, Vec3 b)
	{
		double num = a.X - b.X;
		double num2 = a.Y - b.Y;
		double num3 = a.Z - b.Z;
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}
}
