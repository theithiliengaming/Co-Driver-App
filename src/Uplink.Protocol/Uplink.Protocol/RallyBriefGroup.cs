using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyBriefGroup : IEquatable<RallyBriefGroup>
{
	[CompilerGenerated]
	private readonly string GroupId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	private readonly IReadOnlyList<string>? _leaders;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyBriefGroup);
		}
	}

	public required string GroupId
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

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Name__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Name__BackingField = value;
		}
	}

	public IReadOnlyList<string> Leaders
	{
		get
		{
			return _leaders ?? Array.Empty<string>();
		}
		init
		{
			_leaders = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyBriefGroup");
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
		builder.Append("GroupId = ");
		builder.Append((object?)GroupId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Leaders = ");
		builder.Append(Leaders);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyBriefGroup? left, RallyBriefGroup? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyBriefGroup? left, RallyBriefGroup? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_leaders);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyBriefGroup);
	}

	[CompilerGenerated]
	public bool Equals(RallyBriefGroup? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(_leaders, other._leaders);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyBriefGroup(RallyBriefGroup original)
	{
		GroupId__BackingField = original.GroupId__BackingField;
		Name__BackingField = original.Name__BackingField;
		_leaders = original._leaders;
	}

	public RallyBriefGroup()
	{
		Name__BackingField = "";
	}
}
