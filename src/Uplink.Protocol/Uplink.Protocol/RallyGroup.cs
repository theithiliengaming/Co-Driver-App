using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyGroup : IEquatable<RallyGroup>
{
	[CompilerGenerated]
	private readonly string GroupId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	private readonly IReadOnlyList<string>? _leaders;

	[CompilerGenerated]
	private readonly long? StartsAtUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly bool Closed__BackingField;

	private readonly IReadOnlyList<RallyCutoff>? _cutoffs;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyGroup);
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

	public required string Name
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

	public long? StartsAtUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return StartsAtUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StartsAtUtcMicros__BackingField = value;
		}
	}

	public bool Closed
	{
		[CompilerGenerated]
		get
		{
			return Closed__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Closed__BackingField = value;
		}
	}

	public IReadOnlyList<RallyCutoff> Cutoffs
	{
		get
		{
			return _cutoffs ?? Array.Empty<RallyCutoff>();
		}
		init
		{
			_cutoffs = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyGroup");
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
		builder.Append(", StartsAtUtcMicros = ");
		builder.Append(StartsAtUtcMicros.ToString());
		builder.Append(", Closed = ");
		builder.Append(Closed.ToString());
		builder.Append(", Cutoffs = ");
		builder.Append(Cutoffs);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyGroup? left, RallyGroup? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyGroup? left, RallyGroup? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_leaders)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(StartsAtUtcMicros__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Closed__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyCutoff>>.Default.GetHashCode(_cutoffs);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyGroup);
	}

	[CompilerGenerated]
	public bool Equals(RallyGroup? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_leaders, other._leaders) && EqualityComparer<long?>.Default.Equals(StartsAtUtcMicros__BackingField, other.StartsAtUtcMicros__BackingField) && EqualityComparer<bool>.Default.Equals(Closed__BackingField, other.Closed__BackingField))
			{
				return EqualityComparer<IReadOnlyList<RallyCutoff>>.Default.Equals(_cutoffs, other._cutoffs);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyGroup(RallyGroup original)
	{
		GroupId__BackingField = original.GroupId__BackingField;
		Name__BackingField = original.Name__BackingField;
		_leaders = original._leaders;
		StartsAtUtcMicros__BackingField = original.StartsAtUtcMicros__BackingField;
		Closed__BackingField = original.Closed__BackingField;
		_cutoffs = original._cutoffs;
	}

	public RallyGroup()
	{
	}
}
