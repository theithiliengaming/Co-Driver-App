using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RecordingCollection : IEquatable<RecordingCollection>
{
	[CompilerGenerated]
	private readonly string RacerUuid__BackingField;

	[CompilerGenerated]
	private readonly string RunId__BackingField;

	[CompilerGenerated]
	private readonly string GroupId__BackingField;

	[CompilerGenerated]
	private readonly string? MatchName__BackingField;

	[CompilerGenerated]
	private readonly int? Round__BackingField;

	[CompilerGenerated]
	private readonly CollectionState State__BackingField;

	[CompilerGenerated]
	private readonly string? Note__BackingField;

	[CompilerGenerated]
	private readonly long UpdatedUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RecordingCollection);
		}
	}

	public required string RacerUuid
	{
		[CompilerGenerated]
		get
		{
			return RacerUuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RacerUuid__BackingField = value;
		}
	}

	public required string RunId
	{
		[CompilerGenerated]
		get
		{
			return RunId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunId__BackingField = value;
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

	public string? MatchName
	{
		[CompilerGenerated]
		get
		{
			return MatchName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MatchName__BackingField = value;
		}
	}

	public int? Round
	{
		[CompilerGenerated]
		get
		{
			return Round__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Round__BackingField = value;
		}
	}

	public required CollectionState State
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

	public long UpdatedUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return UpdatedUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			UpdatedUtcMicros__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RecordingCollection");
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
		builder.Append("RacerUuid = ");
		builder.Append((object?)RacerUuid);
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", GroupId = ");
		builder.Append((object?)GroupId);
		builder.Append(", MatchName = ");
		builder.Append((object?)MatchName);
		builder.Append(", Round = ");
		builder.Append(Round.ToString());
		builder.Append(", State = ");
		builder.Append(State.ToString());
		builder.Append(", Note = ");
		builder.Append((object?)Note);
		builder.Append(", UpdatedUtcMicros = ");
		builder.Append(UpdatedUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RecordingCollection? left, RecordingCollection? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RecordingCollection? left, RecordingCollection? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RacerUuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MatchName__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Round__BackingField)) * -1521134295 + EqualityComparer<CollectionState>.Default.GetHashCode(State__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Note__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(UpdatedUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RecordingCollection);
	}

	[CompilerGenerated]
	public bool Equals(RecordingCollection? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RacerUuid__BackingField, other.RacerUuid__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<string>.Default.Equals(MatchName__BackingField, other.MatchName__BackingField) && EqualityComparer<int?>.Default.Equals(Round__BackingField, other.Round__BackingField) && EqualityComparer<CollectionState>.Default.Equals(State__BackingField, other.State__BackingField) && EqualityComparer<string>.Default.Equals(Note__BackingField, other.Note__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(UpdatedUtcMicros__BackingField, other.UpdatedUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RecordingCollection(RecordingCollection original)
	{
		RacerUuid__BackingField = original.RacerUuid__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		GroupId__BackingField = original.GroupId__BackingField;
		MatchName__BackingField = original.MatchName__BackingField;
		Round__BackingField = original.Round__BackingField;
		State__BackingField = original.State__BackingField;
		Note__BackingField = original.Note__BackingField;
		UpdatedUtcMicros__BackingField = original.UpdatedUtcMicros__BackingField;
	}

	public RecordingCollection()
	{
	}
}
