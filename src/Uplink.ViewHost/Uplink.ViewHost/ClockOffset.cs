using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.ViewHost;

public sealed class ClockOffset : IEquatable<ClockOffset>
{
	[CompilerGenerated]
	private readonly double OffsetMs__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ClockOffset);
		}
	}

	public double OffsetMs
	{
		[CompilerGenerated]
		get
		{
			return OffsetMs__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OffsetMs__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClockOffset");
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
		builder.Append("OffsetMs = ");
		builder.Append(OffsetMs.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ClockOffset? left, ClockOffset? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ClockOffset? left, ClockOffset? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(OffsetMs__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ClockOffset);
	}

	[CompilerGenerated]
	public bool Equals(ClockOffset? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<double>.Default.Equals(OffsetMs__BackingField, other.OffsetMs__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ClockOffset(ClockOffset original)
	{
		OffsetMs__BackingField = original.OffsetMs__BackingField;
	}

	public ClockOffset()
	{
	}
}
