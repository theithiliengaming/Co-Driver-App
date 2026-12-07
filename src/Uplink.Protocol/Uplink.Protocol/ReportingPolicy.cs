using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Uplink.Protocol;

public sealed class ReportingPolicy : IEquatable<ReportingPolicy>
{
	[CompilerGenerated]
	private readonly ReportingMode Mode__BackingField;

	[CompilerGenerated]
	private readonly int IntervalSeconds__BackingField;

	[CompilerGenerated]
	private readonly double DefaultLiveHz__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ReportingPolicy);
		}
	}

	public ReportingMode Mode
	{
		[CompilerGenerated]
		get
		{
			return Mode__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Mode__BackingField = value;
		}
	}

	public int IntervalSeconds
	{
		[CompilerGenerated]
		get
		{
			return IntervalSeconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			IntervalSeconds__BackingField = value;
		}
	}

	public double DefaultLiveHz
	{
		[CompilerGenerated]
		get
		{
			return DefaultLiveHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DefaultLiveHz__BackingField = value;
		}
	}

	public long SentUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return SentUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SentUtcMicros__BackingField = value;
		}
	}

	public static double ClampHz(double hz)
	{
		return Math.Clamp(hz, 0.1, 30.0);
	}

	public static int ClampInterval(int seconds)
	{
		return Math.Clamp(seconds, 1, 60);
	}

	public bool CrossedBoundary(DateTime lastUtc, DateTime nowUtc)
	{
		long ticks = TimeSpan.FromSeconds(ClampInterval(IntervalSeconds)).Ticks;
		return (nowUtc.Ticks - DateTime.UnixEpoch.Ticks) / ticks != (lastUtc.Ticks - DateTime.UnixEpoch.Ticks) / ticks;
	}

	public override string ToString()
	{
		if (Mode == ReportingMode.Aligned)
		{
			return $"aligned, every {ClampInterval(IntervalSeconds)} s on the clock";
		}
		return $"continuous, {ClampHz(DefaultLiveHz):0.##} Hz by default";
	}

	[CompilerGenerated]
	public static bool operator !=(ReportingPolicy? left, ReportingPolicy? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ReportingPolicy? left, ReportingPolicy? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<ReportingMode>.Default.GetHashCode(Mode__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(IntervalSeconds__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(DefaultLiveHz__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ReportingPolicy);
	}

	[CompilerGenerated]
	public bool Equals(ReportingPolicy? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<ReportingMode>.Default.Equals(Mode__BackingField, other.Mode__BackingField) && EqualityComparer<int>.Default.Equals(IntervalSeconds__BackingField, other.IntervalSeconds__BackingField) && EqualityComparer<double>.Default.Equals(DefaultLiveHz__BackingField, other.DefaultLiveHz__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ReportingPolicy(ReportingPolicy original)
	{
		Mode__BackingField = original.Mode__BackingField;
		IntervalSeconds__BackingField = original.IntervalSeconds__BackingField;
		DefaultLiveHz__BackingField = original.DefaultLiveHz__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public ReportingPolicy()
	{
		IntervalSeconds__BackingField = 1;
		DefaultLiveHz__BackingField = 1.0;
	}
}
