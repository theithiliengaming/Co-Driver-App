using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyBriefTeam : IEquatable<RallyBriefTeam>
{
	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyBriefTeam);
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyBriefTeam");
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
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyBriefTeam? left, RallyBriefTeam? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyBriefTeam? left, RallyBriefTeam? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyBriefTeam);
	}

	[CompilerGenerated]
	public bool Equals(RallyBriefTeam? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyBriefTeam(RallyBriefTeam original)
	{
		TeamId__BackingField = original.TeamId__BackingField;
		Name__BackingField = original.Name__BackingField;
	}

	public RallyBriefTeam()
	{
		Name__BackingField = "";
	}
}
