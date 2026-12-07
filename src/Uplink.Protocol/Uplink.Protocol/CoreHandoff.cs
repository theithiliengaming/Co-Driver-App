using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CoreHandoff : IEquatable<CoreHandoff>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly CoreAddress Target__BackingField;

	[CompilerGenerated]
	private readonly string Reason__BackingField;

	[CompilerGenerated]
	private readonly CoreAddress? ReturnTo__BackingField;

	[CompilerGenerated]
	private readonly long ExpiresAtUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CoreHandoff);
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

	public required CoreAddress Target
	{
		[CompilerGenerated]
		get
		{
			return Target__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Target__BackingField = value;
		}
	}

	public required string Reason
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

	public CoreAddress? ReturnTo
	{
		[CompilerGenerated]
		get
		{
			return ReturnTo__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ReturnTo__BackingField = value;
		}
	}

	public long ExpiresAtUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return ExpiresAtUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ExpiresAtUtcMicros__BackingField = value;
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
		stringBuilder.Append("CoreHandoff");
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
		builder.Append(", Target = ");
		builder.Append(Target);
		builder.Append(", Reason = ");
		builder.Append((object?)Reason);
		builder.Append(", ReturnTo = ");
		builder.Append(ReturnTo);
		builder.Append(", ExpiresAtUtcMicros = ");
		builder.Append(ExpiresAtUtcMicros.ToString());
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CoreHandoff? left, CoreHandoff? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CoreHandoff? left, CoreHandoff? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<CoreAddress>.Default.GetHashCode(Target__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Reason__BackingField)) * -1521134295 + EqualityComparer<CoreAddress>.Default.GetHashCode(ReturnTo__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ExpiresAtUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CoreHandoff);
	}

	[CompilerGenerated]
	public bool Equals(CoreHandoff? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<CoreAddress>.Default.Equals(Target__BackingField, other.Target__BackingField) && EqualityComparer<string>.Default.Equals(Reason__BackingField, other.Reason__BackingField) && EqualityComparer<CoreAddress>.Default.Equals(ReturnTo__BackingField, other.ReturnTo__BackingField) && EqualityComparer<long>.Default.Equals(ExpiresAtUtcMicros__BackingField, other.ExpiresAtUtcMicros__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CoreHandoff(CoreHandoff original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Target__BackingField = original.Target__BackingField;
		Reason__BackingField = original.Reason__BackingField;
		ReturnTo__BackingField = original.ReturnTo__BackingField;
		ExpiresAtUtcMicros__BackingField = original.ExpiresAtUtcMicros__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public CoreHandoff()
	{
	}
}
