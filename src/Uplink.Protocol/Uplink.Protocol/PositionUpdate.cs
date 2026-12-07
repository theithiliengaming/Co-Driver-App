using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PositionUpdate : IEquatable<PositionUpdate>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly long TUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly CoordinateSet Set__BackingField;

	[CompilerGenerated]
	private readonly double X__BackingField;

	[CompilerGenerated]
	private readonly double Y__BackingField;

	[CompilerGenerated]
	private readonly double Z__BackingField;

	[CompilerGenerated]
	private readonly double? Pitch__BackingField;

	[CompilerGenerated]
	private readonly double? Yaw__BackingField;

	[CompilerGenerated]
	private readonly double? Roll__BackingField;

	[CompilerGenerated]
	private readonly double? SpeedMps__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly ClockQuality Clock__BackingField;

	[CompilerGenerated]
	private readonly bool Replayed__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PositionUpdate);
		}
	}

	public required string Uuid
	{
		[CompilerGenerated]
		get
		{
			return Uuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Uuid__BackingField = value;
		}
	}

	public required long TUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return TUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TUtcMicros__BackingField = value;
		}
	}

	public required CoordinateSet Set
	{
		[CompilerGenerated]
		get
		{
			return Set__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Set__BackingField = value;
		}
	}

	public required double X
	{
		[CompilerGenerated]
		get
		{
			return X__BackingField;
		}
		[CompilerGenerated]
		init
		{
			X__BackingField = value;
		}
	}

	public required double Y
	{
		[CompilerGenerated]
		get
		{
			return Y__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Y__BackingField = value;
		}
	}

	public required double Z
	{
		[CompilerGenerated]
		get
		{
			return Z__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Z__BackingField = value;
		}
	}

	public double? Pitch
	{
		[CompilerGenerated]
		get
		{
			return Pitch__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Pitch__BackingField = value;
		}
	}

	public double? Yaw
	{
		[CompilerGenerated]
		get
		{
			return Yaw__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Yaw__BackingField = value;
		}
	}

	public double? Roll
	{
		[CompilerGenerated]
		get
		{
			return Roll__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Roll__BackingField = value;
		}
	}

	public double? SpeedMps
	{
		[CompilerGenerated]
		get
		{
			return SpeedMps__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SpeedMps__BackingField = value;
		}
	}

	public string? Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Container__BackingField = value;
		}
	}

	public required ClockQuality Clock
	{
		[CompilerGenerated]
		get
		{
			return Clock__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Clock__BackingField = value;
		}
	}

	public bool Replayed
	{
		[CompilerGenerated]
		get
		{
			return Replayed__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Replayed__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PositionUpdate");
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
		builder.Append("Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", TUtcMicros = ");
		builder.Append(TUtcMicros.ToString());
		builder.Append(", Set = ");
		builder.Append(Set.ToString());
		builder.Append(", X = ");
		builder.Append(X.ToString());
		builder.Append(", Y = ");
		builder.Append(Y.ToString());
		builder.Append(", Z = ");
		builder.Append(Z.ToString());
		builder.Append(", Pitch = ");
		builder.Append(Pitch.ToString());
		builder.Append(", Yaw = ");
		builder.Append(Yaw.ToString());
		builder.Append(", Roll = ");
		builder.Append(Roll.ToString());
		builder.Append(", SpeedMps = ");
		builder.Append(SpeedMps.ToString());
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", Clock = ");
		builder.Append(Clock.ToString());
		builder.Append(", Replayed = ");
		builder.Append(Replayed.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PositionUpdate? left, PositionUpdate? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PositionUpdate? left, PositionUpdate? right)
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
		return ((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TUtcMicros__BackingField)) * -1521134295 + EqualityComparer<CoordinateSet>.Default.GetHashCode(Set__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(X__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Y__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Z__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Pitch__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Yaw__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Roll__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(SpeedMps__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<ClockQuality>.Default.GetHashCode(Clock__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Replayed__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PositionUpdate);
	}

	[CompilerGenerated]
	public bool Equals(PositionUpdate? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<long>.Default.Equals(TUtcMicros__BackingField, other.TUtcMicros__BackingField) && EqualityComparer<CoordinateSet>.Default.Equals(Set__BackingField, other.Set__BackingField) && EqualityComparer<double>.Default.Equals(X__BackingField, other.X__BackingField) && EqualityComparer<double>.Default.Equals(Y__BackingField, other.Y__BackingField) && EqualityComparer<double>.Default.Equals(Z__BackingField, other.Z__BackingField) && EqualityComparer<double?>.Default.Equals(Pitch__BackingField, other.Pitch__BackingField) && EqualityComparer<double?>.Default.Equals(Yaw__BackingField, other.Yaw__BackingField) && EqualityComparer<double?>.Default.Equals(Roll__BackingField, other.Roll__BackingField) && EqualityComparer<double?>.Default.Equals(SpeedMps__BackingField, other.SpeedMps__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<ClockQuality>.Default.Equals(Clock__BackingField, other.Clock__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(Replayed__BackingField, other.Replayed__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private PositionUpdate(PositionUpdate original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		TUtcMicros__BackingField = original.TUtcMicros__BackingField;
		Set__BackingField = original.Set__BackingField;
		X__BackingField = original.X__BackingField;
		Y__BackingField = original.Y__BackingField;
		Z__BackingField = original.Z__BackingField;
		Pitch__BackingField = original.Pitch__BackingField;
		Yaw__BackingField = original.Yaw__BackingField;
		Roll__BackingField = original.Roll__BackingField;
		SpeedMps__BackingField = original.SpeedMps__BackingField;
		Container__BackingField = original.Container__BackingField;
		Clock__BackingField = original.Clock__BackingField;
		Replayed__BackingField = original.Replayed__BackingField;
	}

	public PositionUpdate()
	{
	}
}
