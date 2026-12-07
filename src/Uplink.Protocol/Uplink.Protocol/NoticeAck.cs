using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class NoticeAck : IEquatable<NoticeAck>
{
	[CompilerGenerated]
	private readonly string NoticeId__BackingField;

	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly AckState State__BackingField;

	[CompilerGenerated]
	private readonly string? Reason__BackingField;

	[CompilerGenerated]
	private readonly long AtUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(NoticeAck);
		}
	}

	public required string NoticeId
	{
		[CompilerGenerated]
		get
		{
			return NoticeId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NoticeId__BackingField = value;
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

	public required AckState State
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
		stringBuilder.Append("NoticeAck");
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
		builder.Append("NoticeId = ");
		builder.Append((object?)NoticeId);
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", State = ");
		builder.Append(State.ToString());
		builder.Append(", Reason = ");
		builder.Append((object?)Reason);
		builder.Append(", AtUtcMicros = ");
		builder.Append(AtUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(NoticeAck? left, NoticeAck? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(NoticeAck? left, NoticeAck? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(NoticeId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<AckState>.Default.GetHashCode(State__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Reason__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(AtUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as NoticeAck);
	}

	[CompilerGenerated]
	public bool Equals(NoticeAck? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(NoticeId__BackingField, other.NoticeId__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<AckState>.Default.Equals(State__BackingField, other.State__BackingField) && EqualityComparer<string>.Default.Equals(Reason__BackingField, other.Reason__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(AtUtcMicros__BackingField, other.AtUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private NoticeAck(NoticeAck original)
	{
		NoticeId__BackingField = original.NoticeId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		State__BackingField = original.State__BackingField;
		Reason__BackingField = original.Reason__BackingField;
		AtUtcMicros__BackingField = original.AtUtcMicros__BackingField;
	}

	public NoticeAck()
	{
	}
}
