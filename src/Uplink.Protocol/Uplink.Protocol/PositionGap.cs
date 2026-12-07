using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PositionGap : IEquatable<PositionGap>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly long FromUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly long ToUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<PositionUpdate> Samples__BackingField;

	[CompilerGenerated]
	private readonly bool Complete__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PositionGap);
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

	public required long FromUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return FromUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FromUtcMicros__BackingField = value;
		}
	}

	public required long ToUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return ToUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ToUtcMicros__BackingField = value;
		}
	}

	public required IReadOnlyList<PositionUpdate> Samples
	{
		[CompilerGenerated]
		get
		{
			return Samples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Samples__BackingField = value;
		}
	}

	public bool Complete
	{
		[CompilerGenerated]
		get
		{
			return Complete__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Complete__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PositionGap");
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
		builder.Append(", FromUtcMicros = ");
		builder.Append(FromUtcMicros.ToString());
		builder.Append(", ToUtcMicros = ");
		builder.Append(ToUtcMicros.ToString());
		builder.Append(", Samples = ");
		builder.Append(Samples);
		builder.Append(", Complete = ");
		builder.Append(Complete.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PositionGap? left, PositionGap? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PositionGap? left, PositionGap? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FromUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ToUtcMicros__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Complete__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PositionGap);
	}

	[CompilerGenerated]
	public bool Equals(PositionGap? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<long>.Default.Equals(FromUtcMicros__BackingField, other.FromUtcMicros__BackingField) && EqualityComparer<long>.Default.Equals(ToUtcMicros__BackingField, other.ToUtcMicros__BackingField) && EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.Equals(Samples__BackingField, other.Samples__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(Complete__BackingField, other.Complete__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private PositionGap(PositionGap original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		FromUtcMicros__BackingField = original.FromUtcMicros__BackingField;
		ToUtcMicros__BackingField = original.ToUtcMicros__BackingField;
		Samples__BackingField = original.Samples__BackingField;
		Complete__BackingField = original.Complete__BackingField;
	}

	public PositionGap()
	{
		Complete__BackingField = true;
	}
}
