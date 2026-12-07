using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyStaff : IEquatable<RallyStaff>
{
	[CompilerGenerated]
	private readonly string RsiHandle__BackingField;

	[CompilerGenerated]
	private readonly string Function__BackingField;

	[CompilerGenerated]
	private readonly string? GroupId__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyStaff);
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

	public required string Function
	{
		[CompilerGenerated]
		get
		{
			return Function__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Function__BackingField = value;
		}
	}

	public string? GroupId
	{
		[CompilerGenerated]
		get
		{
			return GroupId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			GroupId__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyStaff");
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
		builder.Append(", Function = ");
		builder.Append((object?)Function);
		builder.Append(", GroupId = ");
		builder.Append((object?)GroupId);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyStaff? left, RallyStaff? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyStaff? left, RallyStaff? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RsiHandle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Function__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyStaff);
	}

	[CompilerGenerated]
	public bool Equals(RallyStaff? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RsiHandle__BackingField, other.RsiHandle__BackingField) && EqualityComparer<string>.Default.Equals(Function__BackingField, other.Function__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyStaff(RallyStaff original)
	{
		RsiHandle__BackingField = original.RsiHandle__BackingField;
		Function__BackingField = original.Function__BackingField;
		GroupId__BackingField = original.GroupId__BackingField;
	}

	public RallyStaff()
	{
	}
}
