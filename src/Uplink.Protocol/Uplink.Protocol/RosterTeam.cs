using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RosterTeam : IEquatable<RosterTeam>
{
	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	private readonly IReadOnlyList<string>? _members;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RosterTeam);
		}
	}

	public required string TeamId
	{
		[CompilerGenerated]
		get
		{
			return TeamId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TeamId__BackingField = value;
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

	public IReadOnlyList<string> Members
	{
		get
		{
			return _members ?? Array.Empty<string>();
		}
		init
		{
			_members = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RosterTeam");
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
		builder.Append("TeamId = ");
		builder.Append((object?)TeamId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Members = ");
		builder.Append(Members);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RosterTeam? left, RosterTeam? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RosterTeam? left, RosterTeam? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_members);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RosterTeam);
	}

	[CompilerGenerated]
	public bool Equals(RosterTeam? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(_members, other._members);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RosterTeam(RosterTeam original)
	{
		TeamId__BackingField = original.TeamId__BackingField;
		Name__BackingField = original.Name__BackingField;
		_members = original._members;
	}

	public RosterTeam()
	{
	}
}
