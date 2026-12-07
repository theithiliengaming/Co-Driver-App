using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyCutoff : IEquatable<RallyCutoff>
{
	[CompilerGenerated]
	private readonly string? Division__BackingField;

	[CompilerGenerated]
	private readonly long AtUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyCutoff);
		}
	}

	public string? Division
	{
		[CompilerGenerated]
		get
		{
			return Division__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Division__BackingField = value;
		}
	}

	public long AtUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return AtUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AtUtcMicros__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyCutoff");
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
		builder.Append("Division = ");
		builder.Append((object?)Division);
		builder.Append(", AtUtcMicros = ");
		builder.Append(AtUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyCutoff? left, RallyCutoff? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyCutoff? left, RallyCutoff? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Division__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(AtUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyCutoff);
	}

	[CompilerGenerated]
	public bool Equals(RallyCutoff? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Division__BackingField, other.Division__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(AtUtcMicros__BackingField, other.AtUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RallyCutoff(RallyCutoff original)
	{
		Division__BackingField = original.Division__BackingField;
		AtUtcMicros__BackingField = original.AtUtcMicros__BackingField;
	}

	public RallyCutoff()
	{
	}
}
