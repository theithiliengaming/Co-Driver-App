using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class SnapshotChunk : IEquatable<SnapshotChunk>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? RunId__BackingField;

	[CompilerGenerated]
	private readonly int Sequence__BackingField;

	[CompilerGenerated]
	private readonly bool Final__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<PositionUpdate> Samples__BackingField;

	[CompilerGenerated]
	private readonly long TotalSamples__BackingField;

	[CompilerGenerated]
	private readonly string? Error__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SnapshotChunk);
		}
	}

	public required string RequestId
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

	public string? RunId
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

	public required int Sequence
	{
		[CompilerGenerated]
		get
		{
			return Sequence__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Sequence__BackingField = value;
		}
	}

	public required bool Final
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

	public long TotalSamples
	{
		[CompilerGenerated]
		get
		{
			return TotalSamples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TotalSamples__BackingField = value;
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
		stringBuilder.Append("SnapshotChunk");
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
		builder.Append("RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", Sequence = ");
		builder.Append(Sequence.ToString());
		builder.Append(", Final = ");
		builder.Append(Final.ToString());
		builder.Append(", Samples = ");
		builder.Append(Samples);
		builder.Append(", TotalSamples = ");
		builder.Append(TotalSamples.ToString());
		builder.Append(", Error = ");
		builder.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SnapshotChunk? left, SnapshotChunk? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SnapshotChunk? left, SnapshotChunk? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Sequence__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Final__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TotalSamples__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SnapshotChunk);
	}

	[CompilerGenerated]
	public bool Equals(SnapshotChunk? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<int>.Default.Equals(Sequence__BackingField, other.Sequence__BackingField) && EqualityComparer<bool>.Default.Equals(Final__BackingField, other.Final__BackingField) && EqualityComparer<IReadOnlyList<PositionUpdate>>.Default.Equals(Samples__BackingField, other.Samples__BackingField) && EqualityComparer<long>.Default.Equals(TotalSamples__BackingField, other.TotalSamples__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private SnapshotChunk(SnapshotChunk original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		Sequence__BackingField = original.Sequence__BackingField;
		Final__BackingField = original.Final__BackingField;
		Samples__BackingField = original.Samples__BackingField;
		TotalSamples__BackingField = original.TotalSamples__BackingField;
		Error__BackingField = original.Error__BackingField;
	}

	public SnapshotChunk()
	{
	}
}
