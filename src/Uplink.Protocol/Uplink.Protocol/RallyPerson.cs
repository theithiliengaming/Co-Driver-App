using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyPerson : IEquatable<RallyPerson>
{
	[CompilerGenerated]
	private readonly string RsiHandle__BackingField;

	[CompilerGenerated]
	private readonly string Role__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyPerson);
		}
	}

	public required string RsiHandle
	{
		[CompilerGenerated]
		get
		{
			return RsiHandle__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RsiHandle__BackingField = value;
		}
	}

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return Role__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Role__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyPerson");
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
		builder.Append("RsiHandle = ");
		builder.Append((object?)RsiHandle);
		builder.Append(", Role = ");
		builder.Append((object?)Role);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyPerson? left, RallyPerson? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyPerson? left, RallyPerson? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RsiHandle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Role__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyPerson);
	}

	[CompilerGenerated]
	public bool Equals(RallyPerson? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RsiHandle__BackingField, other.RsiHandle__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Role__BackingField, other.Role__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyPerson(RallyPerson original)
	{
		RsiHandle__BackingField = original.RsiHandle__BackingField;
		Role__BackingField = original.Role__BackingField;
	}

	public RallyPerson()
	{
		Role__BackingField = "crew";
	}
}
