using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PositionFrame : IEquatable<PositionFrame>
{
	[CompilerGenerated]
	private readonly long TUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly CoordinateSet Set__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<PositionUpdate> Racers__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PositionFrame);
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

	public required IReadOnlyList<PositionUpdate> Racers
	{
		[CompilerGenerated]
		get
		{
			return Racers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Racers__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PositionFrame");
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
		builder.Append("TUtcMicros = ");
		builder.Append(TUtcMicros.ToString());
		builder.Append(", Set = ");
		builder.Append(Set.ToString());
		builder.Append(", Racers = ");
		builder.Append(Racers);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PositionFrame? left, PositionFrame? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PositionFrame? left, PositionFrame? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TUtcMicros__BackingField)) * -1521134295 + EqualityComparer<CoordinateSet>.Default.GetHashCode(Set__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.GetHashCode(Racers__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PositionFrame);
	}

	[CompilerGenerated]
	public bool Equals(PositionFrame? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(TUtcMicros__BackingField, other.TUtcMicros__BackingField) && EqualityComparer<CoordinateSet>.Default.Equals(Set__BackingField, other.Set__BackingField))
			{
				return EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.Equals(Racers__BackingField, other.Racers__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private PositionFrame(PositionFrame original)
	{
		TUtcMicros__BackingField = original.TUtcMicros__BackingField;
		Set__BackingField = original.Set__BackingField;
		Racers__BackingField = original.Racers__BackingField;
	}

	public PositionFrame()
	{
	}
}
