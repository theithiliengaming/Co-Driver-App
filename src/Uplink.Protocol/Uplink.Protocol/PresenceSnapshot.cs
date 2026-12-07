using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PresenceSnapshot : IEquatable<PresenceSnapshot>
{
	[CompilerGenerated]
	private readonly string Epoch__BackingField;

	[CompilerGenerated]
	private readonly long Revision__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<PresenceEntry> Racers__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PresenceSnapshot);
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

	public required IReadOnlyList<PresenceEntry> Racers
	{
		[CompilerGenerated]
		get
		{
			return Racers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Racers__BackingField = value;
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
		stringBuilder.Append("PresenceSnapshot");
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
		builder.Append(", Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", Racers = ");
		builder.Append(Racers);
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PresenceSnapshot? left, PresenceSnapshot? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PresenceSnapshot? left, PresenceSnapshot? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Epoch__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PresenceEntry>>.Default.GetHashCode(Racers__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PresenceSnapshot);
	}

	[CompilerGenerated]
	public bool Equals(PresenceSnapshot? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Epoch__BackingField, other.Epoch__BackingField) && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<IReadOnlyList<PresenceEntry>>.Default.Equals(Racers__BackingField, other.Racers__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private PresenceSnapshot(PresenceSnapshot original)
	{
		Epoch__BackingField = original.Epoch__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		Racers__BackingField = original.Racers__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public PresenceSnapshot()
	{
	}
}
