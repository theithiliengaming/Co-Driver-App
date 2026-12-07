using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PresenceDelta : IEquatable<PresenceDelta>
{
	[CompilerGenerated]
	private readonly string Epoch__BackingField;

	[CompilerGenerated]
	private readonly long Previous__BackingField;

	[CompilerGenerated]
	private readonly long Revision__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<PresenceEntry> Changed__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> Gone__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PresenceDelta);
		}
	}

	public required string Epoch
	{
		[CompilerGenerated]
		get
		{
			return Epoch__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Epoch__BackingField = value;
		}
	}

	public required long Previous
	{
		[CompilerGenerated]
		get
		{
			return Previous__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Previous__BackingField = value;
		}
	}

	public required long Revision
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

	public required IReadOnlyList<PresenceEntry> Changed
	{
		[CompilerGenerated]
		get
		{
			return Changed__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Changed__BackingField = value;
		}
	}

	public required IReadOnlyList<string> Gone
	{
		[CompilerGenerated]
		get
		{
			return Gone__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Gone__BackingField = value;
		}
	}

	public long SentUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return SentUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SentUtcMicros__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PresenceDelta");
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
		builder.Append("Epoch = ");
		builder.Append((object?)Epoch);
		builder.Append(", Previous = ");
		builder.Append(Previous.ToString());
		builder.Append(", Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", Changed = ");
		builder.Append(Changed);
		builder.Append(", Gone = ");
		builder.Append(Gone);
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PresenceDelta? left, PresenceDelta? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PresenceDelta? left, PresenceDelta? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Epoch__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Previous__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PresenceEntry>>.Default.GetHashCode(Changed__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Gone__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PresenceDelta);
	}

	[CompilerGenerated]
	public bool Equals(PresenceDelta? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Epoch__BackingField, other.Epoch__BackingField) && EqualityComparer<long>.Default.Equals(Previous__BackingField, other.Previous__BackingField) && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<IReadOnlyList<PresenceEntry>>.Default.Equals(Changed__BackingField, other.Changed__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Gone__BackingField, other.Gone__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private PresenceDelta(PresenceDelta original)
	{
		Epoch__BackingField = original.Epoch__BackingField;
		Previous__BackingField = original.Previous__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		Changed__BackingField = original.Changed__BackingField;
		Gone__BackingField = original.Gone__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public PresenceDelta()
	{
	}
}
