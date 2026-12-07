using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class TeamStatus : IEquatable<TeamStatus>
{
	[CompilerGenerated]
	private readonly string State__BackingField;

	[CompilerGenerated]
	private readonly string? Note__BackingField;

	[CompilerGenerated]
	private readonly StateSource Source__BackingField;

	[CompilerGenerated]
	private readonly long AtUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(TeamStatus);
		}
	}

	public required string State
	{
		[CompilerGenerated]
		get
		{
			return State__BackingField;
		}
		[CompilerGenerated]
		init
		{
			State__BackingField = value;
		}
	}

	public string? Note
	{
		[CompilerGenerated]
		get
		{
			return Note__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Note__BackingField = value;
		}
	}

	public StateSource Source
	{
		[CompilerGenerated]
		get
		{
			return Source__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Source__BackingField = value;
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
		stringBuilder.Append("TeamStatus");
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
		builder.Append("State = ");
		builder.Append((object?)State);
		builder.Append(", Note = ");
		builder.Append((object?)Note);
		builder.Append(", Source = ");
		builder.Append(Source.ToString());
		builder.Append(", AtUtcMicros = ");
		builder.Append(AtUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TeamStatus? left, TeamStatus? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TeamStatus? left, TeamStatus? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(State__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Note__BackingField)) * -1521134295 + EqualityComparer<StateSource>.Default.GetHashCode(Source__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(AtUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TeamStatus);
	}

	[CompilerGenerated]
	public bool Equals(TeamStatus? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(State__BackingField, other.State__BackingField) && EqualityComparer<string>.Default.Equals(Note__BackingField, other.Note__BackingField) && EqualityComparer<StateSource>.Default.Equals(Source__BackingField, other.Source__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(AtUtcMicros__BackingField, other.AtUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private TeamStatus(TeamStatus original)
	{
		State__BackingField = original.State__BackingField;
		Note__BackingField = original.Note__BackingField;
		Source__BackingField = original.Source__BackingField;
		AtUtcMicros__BackingField = original.AtUtcMicros__BackingField;
	}

	public TeamStatus()
	{
	}
}
