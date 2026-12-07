using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class ReplayLibrary : IEquatable<ReplayLibrary>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<MatchRecord> Matches__BackingField;

	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ReplayLibrary);
		}
	}

	public required IReadOnlyList<MatchRecord> Matches
	{
		[CompilerGenerated]
		get
		{
			return Matches__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Matches__BackingField = value;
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
		stringBuilder.Append("ReplayLibrary");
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
		builder.Append("Matches = ");
		builder.Append(Matches);
		builder.Append(", RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ReplayLibrary? left, ReplayLibrary? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ReplayLibrary? left, ReplayLibrary? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<MatchRecord>>.Default.GetHashCode(Matches__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ReplayLibrary);
	}

	[CompilerGenerated]
	public bool Equals(ReplayLibrary? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<MatchRecord>>.Default.Equals(Matches__BackingField, other.Matches__BackingField) && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private ReplayLibrary(ReplayLibrary original)
	{
		Matches__BackingField = original.Matches__BackingField;
		RequestId__BackingField = original.RequestId__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public ReplayLibrary()
	{
		RequestId__BackingField = "";
	}
}
