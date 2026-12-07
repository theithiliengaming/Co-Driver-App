using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RadarSettings : IEquatable<RadarSettings>
{
	[CompilerGenerated]
	private readonly double RangeKm__BackingField;

	[CompilerGenerated]
	private readonly double StartDeg__BackingField;

	[CompilerGenerated]
	private readonly int Limit__BackingField;

	[CompilerGenerated]
	private readonly double MinIntervalSec__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RadarSettings);
		}
	}

	public double RangeKm
	{
		[CompilerGenerated]
		get
		{
			return RangeKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RangeKm__BackingField = value;
		}
	}

	public double StartDeg
	{
		[CompilerGenerated]
		get
		{
			return StartDeg__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StartDeg__BackingField = value;
		}
	}

	public int Limit
	{
		[CompilerGenerated]
		get
		{
			return Limit__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Limit__BackingField = value;
		}
	}

	public double MinIntervalSec
	{
		[CompilerGenerated]
		get
		{
			return MinIntervalSec__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MinIntervalSec__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RadarSettings");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("RangeKm = ");
		builder.Append(RangeKm.ToString());
		builder.Append(", StartDeg = ");
		builder.Append(StartDeg.ToString());
		builder.Append(", Limit = ");
		builder.Append(Limit.ToString());
		builder.Append(", MinIntervalSec = ");
		builder.Append(MinIntervalSec.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RadarSettings? left, RadarSettings? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RadarSettings? left, RadarSettings? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RangeKm__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(StartDeg__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Limit__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(MinIntervalSec__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RadarSettings);
	}

	[CompilerGenerated]
	public bool Equals(RadarSettings? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(RangeKm__BackingField, other.RangeKm__BackingField) && EqualityComparer<double>.Default.Equals(StartDeg__BackingField, other.StartDeg__BackingField) && EqualityComparer<int>.Default.Equals(Limit__BackingField, other.Limit__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(MinIntervalSec__BackingField, other.MinIntervalSec__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RadarSettings(RadarSettings original)
	{
		RangeKm__BackingField = original.RangeKm__BackingField;
		StartDeg__BackingField = original.StartDeg__BackingField;
		Limit__BackingField = original.Limit__BackingField;
		MinIntervalSec__BackingField = original.MinIntervalSec__BackingField;
	}

	public RadarSettings()
	{
		RangeKm__BackingField = 20.0;
		StartDeg__BackingField = 4.0;
		Limit__BackingField = 20;
		MinIntervalSec__BackingField = 2.0;
	}
}
