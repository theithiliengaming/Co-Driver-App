using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class SnapshotRequest : IEquatable<SnapshotRequest>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? RunId__BackingField;

	[CompilerGenerated]
	private readonly long FromUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly long ToUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly CoordinateSet Set__BackingField;

	[CompilerGenerated]
	private readonly string? Reason__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SnapshotRequest);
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

	public required long FromUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return FromUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FromUtcMicros__BackingField = value;
		}
	}

	public required long ToUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return ToUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ToUtcMicros__BackingField = value;
		}
	}

	public CoordinateSet Set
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

	public string? Reason
	{
		[CompilerGenerated]
		get
		{
			return Reason__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Reason__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SnapshotRequest");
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
		builder.Append(", FromUtcMicros = ");
		builder.Append(FromUtcMicros.ToString());
		builder.Append(", ToUtcMicros = ");
		builder.Append(ToUtcMicros.ToString());
		builder.Append(", Set = ");
		builder.Append(Set.ToString());
		builder.Append(", Reason = ");
		builder.Append((object?)Reason);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SnapshotRequest? left, SnapshotRequest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SnapshotRequest? left, SnapshotRequest? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FromUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ToUtcMicros__BackingField)) * -1521134295 + EqualityComparer<CoordinateSet>.Default.GetHashCode(Set__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Reason__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SnapshotRequest);
	}

	[CompilerGenerated]
	public bool Equals(SnapshotRequest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<long>.Default.Equals(FromUtcMicros__BackingField, other.FromUtcMicros__BackingField) && EqualityComparer<long>.Default.Equals(ToUtcMicros__BackingField, other.ToUtcMicros__BackingField) && EqualityComparer<CoordinateSet>.Default.Equals(Set__BackingField, other.Set__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Reason__BackingField, other.Reason__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private SnapshotRequest(SnapshotRequest original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		FromUtcMicros__BackingField = original.FromUtcMicros__BackingField;
		ToUtcMicros__BackingField = original.ToUtcMicros__BackingField;
		Set__BackingField = original.Set__BackingField;
		Reason__BackingField = original.Reason__BackingField;
	}

	public SnapshotRequest()
	{
	}
}
