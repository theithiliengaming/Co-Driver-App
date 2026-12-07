using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class ArrivalSeen : IEquatable<ArrivalSeen>
{
	[CompilerGenerated]
	private readonly RallyArrival Arrival__BackingField;

	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? Handle__BackingField;

	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly string? GroupId__BackingField;

	[CompilerGenerated]
	private readonly long ReceivedUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArrivalSeen);
		}
	}

	public required RallyArrival Arrival
	{
		[CompilerGenerated]
		get
		{
			return Arrival__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Arrival__BackingField = value;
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

	public long ReceivedUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return ReceivedUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ReceivedUtcMicros__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArrivalSeen");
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
		builder.Append("Arrival = ");
		builder.Append(Arrival);
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", Handle = ");
		builder.Append((object?)Handle);
		builder.Append(", TeamId = ");
		builder.Append((object?)TeamId);
		builder.Append(", GroupId = ");
		builder.Append((object?)GroupId);
		builder.Append(", ReceivedUtcMicros = ");
		builder.Append(ReceivedUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ArrivalSeen? left, ArrivalSeen? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ArrivalSeen? left, ArrivalSeen? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<RallyArrival>.Default.GetHashCode(Arrival__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Handle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ReceivedUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ArrivalSeen);
	}

	[CompilerGenerated]
	public bool Equals(ArrivalSeen? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<RallyArrival>.Default.Equals(Arrival__BackingField, other.Arrival__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Handle__BackingField, other.Handle__BackingField) && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(ReceivedUtcMicros__BackingField, other.ReceivedUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private ArrivalSeen(ArrivalSeen original)
	{
		Arrival__BackingField = original.Arrival__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		Handle__BackingField = original.Handle__BackingField;
		TeamId__BackingField = original.TeamId__BackingField;
		GroupId__BackingField = original.GroupId__BackingField;
		ReceivedUtcMicros__BackingField = original.ReceivedUtcMicros__BackingField;
	}

	public ArrivalSeen()
	{
	}
}
