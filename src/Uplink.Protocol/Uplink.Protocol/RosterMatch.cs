using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RosterMatch : IEquatable<RosterMatch>
{
	[CompilerGenerated]
	private readonly string MatchId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	private readonly IReadOnlyList<string>? _teams;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RosterMatch);
		}
	}

	public required string MatchId
	{
		[CompilerGenerated]
		get
		{
			return MatchId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MatchId__BackingField = value;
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

	public IReadOnlyList<string> Teams
	{
		get
		{
			return _teams ?? Array.Empty<string>();
		}
		init
		{
			_teams = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RosterMatch");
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
		builder.Append("MatchId = ");
		builder.Append((object?)MatchId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Teams = ");
		builder.Append(Teams);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RosterMatch? left, RosterMatch? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RosterMatch? left, RosterMatch? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MatchId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_teams);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RosterMatch);
	}

	[CompilerGenerated]
	public bool Equals(RosterMatch? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(MatchId__BackingField, other.MatchId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(_teams, other._teams);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RosterMatch(RosterMatch original)
	{
		MatchId__BackingField = original.MatchId__BackingField;
		Name__BackingField = original.Name__BackingField;
		_teams = original._teams;
	}

	public RosterMatch()
	{
	}
}
