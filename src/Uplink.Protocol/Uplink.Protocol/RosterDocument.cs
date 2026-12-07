using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RosterDocument : IEquatable<RosterDocument>
{
	[CompilerGenerated]
	private readonly string EventId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly long Revision__BackingField;

	private readonly IReadOnlyList<RosterTeam>? _teams;

	private readonly IReadOnlyList<RosterMatch>? _matches;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RosterDocument);
		}
	}

	public required string EventId
	{
		[CompilerGenerated]
		get
		{
			return EventId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			EventId__BackingField = value;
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

	public long Revision
	{
		[CompilerGenerated]
		get
		{
			return Revision__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Revision__BackingField = value;
		}
	}

	public IReadOnlyList<RosterTeam> Teams
	{
		get
		{
			return _teams ?? Array.Empty<RosterTeam>();
		}
		init
		{
			_teams = value;
		}
	}

	public IReadOnlyList<RosterMatch> Matches
	{
		get
		{
			return _matches ?? Array.Empty<RosterMatch>();
		}
		init
		{
			_matches = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RosterDocument");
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
		builder.Append("EventId = ");
		builder.Append((object?)EventId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", Teams = ");
		builder.Append(Teams);
		builder.Append(", Matches = ");
		builder.Append(Matches);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RosterDocument? left, RosterDocument? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RosterDocument? left, RosterDocument? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EventId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RosterTeam>>.Default.GetHashCode(_teams)) * -1521134295 + EqualityComparer<IReadOnlyList<RosterMatch>>.Default.GetHashCode(_matches);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RosterDocument);
	}

	[CompilerGenerated]
	public bool Equals(RosterDocument? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(EventId__BackingField, other.EventId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<IReadOnlyList<RosterTeam>>.Default.Equals(_teams, other._teams))
			{
				return EqualityComparer<IReadOnlyList<RosterMatch>>.Default.Equals(_matches, other._matches);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RosterDocument(RosterDocument original)
	{
		EventId__BackingField = original.EventId__BackingField;
		Name__BackingField = original.Name__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		_teams = original._teams;
		_matches = original._matches;
	}

	public RosterDocument()
	{
		Name__BackingField = "";
	}
}
