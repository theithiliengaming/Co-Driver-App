using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RacerStanding : IEquatable<RacerStanding>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly RacerRaceState State__BackingField;

	[CompilerGenerated]
	private readonly StateSource Source__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RacerStanding);
		}
	}

	public required string Uuid
	{
		[CompilerGenerated]
		get
		{
			return Uuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Uuid__BackingField = value;
		}
	}

	public required RacerRaceState State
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

	public required StateSource Source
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RacerStanding");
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
		builder.Append("Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", State = ");
		builder.Append(State.ToString());
		builder.Append(", Source = ");
		builder.Append(Source.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RacerStanding? left, RacerStanding? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RacerStanding? left, RacerStanding? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<RacerRaceState>.Default.GetHashCode(State__BackingField)) * -1521134295 + EqualityComparer<StateSource>.Default.GetHashCode(Source__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RacerStanding);
	}

	[CompilerGenerated]
	public bool Equals(RacerStanding? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<RacerRaceState>.Default.Equals(State__BackingField, other.State__BackingField))
			{
				return EqualityComparer<StateSource>.Default.Equals(Source__BackingField, other.Source__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RacerStanding(RacerStanding original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		State__BackingField = original.State__BackingField;
		Source__BackingField = original.Source__BackingField;
	}

	public RacerStanding()
	{
	}
}
