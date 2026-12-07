using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RacerControl : IEquatable<RacerControl>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly RacerCommand Command__BackingField;

	[CompilerGenerated]
	private readonly long Generation__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly double? LiveHz__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RacerControl);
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

	public required RacerCommand Command
	{
		[CompilerGenerated]
		get
		{
			return Command__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Command__BackingField = value;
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

	public string? Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Container__BackingField = value;
		}
	}

	public double? LiveHz
	{
		[CompilerGenerated]
		get
		{
			return LiveHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LiveHz__BackingField = value;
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
		stringBuilder.Append("RacerControl");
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
		builder.Append(", Command = ");
		builder.Append(Command.ToString());
		builder.Append(", Generation = ");
		builder.Append(Generation.ToString());
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", LiveHz = ");
		builder.Append(LiveHz.ToString());
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RacerControl? left, RacerControl? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RacerControl? left, RacerControl? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<RacerCommand>.Default.GetHashCode(Command__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Generation__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(LiveHz__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RacerControl);
	}

	[CompilerGenerated]
	public bool Equals(RacerControl? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<RacerCommand>.Default.Equals(Command__BackingField, other.Command__BackingField) && EqualityComparer<long>.Default.Equals(Generation__BackingField, other.Generation__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<double?>.Default.Equals(LiveHz__BackingField, other.LiveHz__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RacerControl(RacerControl original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Command__BackingField = original.Command__BackingField;
		Generation__BackingField = original.Generation__BackingField;
		Container__BackingField = original.Container__BackingField;
		LiveHz__BackingField = original.LiveHz__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public RacerControl()
	{
	}
}
