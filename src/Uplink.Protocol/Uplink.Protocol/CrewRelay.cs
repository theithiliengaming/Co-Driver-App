using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CrewRelay : IEquatable<CrewRelay>
{
	[CompilerGenerated]
	private readonly CrewEvent Change__BackingField;

	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? Handle__BackingField;

	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly double? DistanceKm__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CrewRelay);
		}
	}

	public required CrewEvent Change
	{
		[CompilerGenerated]
		get
		{
			return Change__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Change__BackingField = value;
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

	public string? Handle
	{
		[CompilerGenerated]
		get
		{
			return Handle__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Handle__BackingField = value;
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

	public double? DistanceKm
	{
		[CompilerGenerated]
		get
		{
			return DistanceKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DistanceKm__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CrewRelay");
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
		builder.Append("Change = ");
		builder.Append(Change);
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", Handle = ");
		builder.Append((object?)Handle);
		builder.Append(", TeamId = ");
		builder.Append((object?)TeamId);
		builder.Append(", DistanceKm = ");
		builder.Append(DistanceKm.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CrewRelay? left, CrewRelay? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CrewRelay? left, CrewRelay? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<CrewEvent>.Default.GetHashCode(Change__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Handle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(DistanceKm__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CrewRelay);
	}

	[CompilerGenerated]
	public bool Equals(CrewRelay? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<CrewEvent>.Default.Equals(Change__BackingField, other.Change__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Handle__BackingField, other.Handle__BackingField) && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField))
			{
				return EqualityComparer<double?>.Default.Equals(DistanceKm__BackingField, other.DistanceKm__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CrewRelay(CrewRelay original)
	{
		Change__BackingField = original.Change__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		Handle__BackingField = original.Handle__BackingField;
		TeamId__BackingField = original.TeamId__BackingField;
		DistanceKm__BackingField = original.DistanceKm__BackingField;
	}

	public CrewRelay()
	{
	}
}
