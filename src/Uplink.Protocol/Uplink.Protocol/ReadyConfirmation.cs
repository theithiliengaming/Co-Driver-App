using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class ReadyConfirmation : IEquatable<ReadyConfirmation>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly long Generation__BackingField;

	[CompilerGenerated]
	private readonly bool Ready__BackingField;

	[CompilerGenerated]
	private readonly string? Reason__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ReadyConfirmation);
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

	public required long Generation
	{
		[CompilerGenerated]
		get
		{
			return Generation__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Generation__BackingField = value;
		}
	}

	public required bool Ready
	{
		[CompilerGenerated]
		get
		{
			return Ready__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Ready__BackingField = value;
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
		stringBuilder.Append("ReadyConfirmation");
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
		builder.Append(", Generation = ");
		builder.Append(Generation.ToString());
		builder.Append(", Ready = ");
		builder.Append(Ready.ToString());
		builder.Append(", Reason = ");
		builder.Append((object?)Reason);
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ReadyConfirmation? left, ReadyConfirmation? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ReadyConfirmation? left, ReadyConfirmation? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Generation__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ready__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Reason__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ReadyConfirmation);
	}

	[CompilerGenerated]
	public bool Equals(ReadyConfirmation? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<long>.Default.Equals(Generation__BackingField, other.Generation__BackingField) && EqualityComparer<bool>.Default.Equals(Ready__BackingField, other.Ready__BackingField) && EqualityComparer<string>.Default.Equals(Reason__BackingField, other.Reason__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private ReadyConfirmation(ReadyConfirmation original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Generation__BackingField = original.Generation__BackingField;
		Ready__BackingField = original.Ready__BackingField;
		Reason__BackingField = original.Reason__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public ReadyConfirmation()
	{
	}
}
