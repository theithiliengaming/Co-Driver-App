using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class TrackSegment : IEquatable<TrackSegment>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly CoordinateSet Set__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<PositionUpdate> Samples__BackingField;

	[CompilerGenerated]
	private readonly bool Final__BackingField;

	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string? Error__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(TrackSegment);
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

	public required CoordinateSet Set
	{
		[CompilerGenerated]
		get
		{
			return Set__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Set__BackingField = value;
		}
	}

	public required IReadOnlyList<PositionUpdate> Samples
	{
		[CompilerGenerated]
		get
		{
			return Samples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Samples__BackingField = value;
		}
	}

	public bool Final
	{
		[CompilerGenerated]
		get
		{
			return Final__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Final__BackingField = value;
		}
	}

	public string RequestId
	{
		[CompilerGenerated]
		get
		{
			return RequestId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RequestId__BackingField = value;
		}
	}

	public string? Error
	{
		[CompilerGenerated]
		get
		{
			return Error__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Error__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TrackSegment");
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
		builder.Append(", Set = ");
		builder.Append(Set.ToString());
		builder.Append(", Samples = ");
		builder.Append(Samples);
		builder.Append(", Final = ");
		builder.Append(Final.ToString());
		builder.Append(", RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", Error = ");
		builder.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TrackSegment? left, TrackSegment? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TrackSegment? left, TrackSegment? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<CoordinateSet>.Default.GetHashCode(Set__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Final__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TrackSegment);
	}

	[CompilerGenerated]
	public bool Equals(TrackSegment? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<CoordinateSet>.Default.Equals(Set__BackingField, other.Set__BackingField) && EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.Equals(Samples__BackingField, other.Samples__BackingField) && EqualityComparer<bool>.Default.Equals(Final__BackingField, other.Final__BackingField) && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private TrackSegment(TrackSegment original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Set__BackingField = original.Set__BackingField;
		Samples__BackingField = original.Samples__BackingField;
		Final__BackingField = original.Final__BackingField;
		RequestId__BackingField = original.RequestId__BackingField;
		Error__BackingField = original.Error__BackingField;
	}

	public TrackSegment()
	{
		RequestId__BackingField = "";
	}
}
