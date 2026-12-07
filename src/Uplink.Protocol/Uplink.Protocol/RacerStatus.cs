using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RacerStatus : IEquatable<RacerStatus>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly RacerActivity Activity__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly ClockQuality Clock__BackingField;

	[CompilerGenerated]
	private readonly long ClockUncertaintyMicros__BackingField;

	[CompilerGenerated]
	private readonly string? RunId__BackingField;

	[CompilerGenerated]
	private readonly long SamplesRecorded__BackingField;

	[CompilerGenerated]
	private readonly bool Replayed__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RacerStatus);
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

	public required RacerActivity Activity
	{
		[CompilerGenerated]
		get
		{
			return Activity__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Activity__BackingField = value;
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

	public required ClockQuality Clock
	{
		[CompilerGenerated]
		get
		{
			return Clock__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Clock__BackingField = value;
		}
	}

	public long ClockUncertaintyMicros
	{
		[CompilerGenerated]
		get
		{
			return ClockUncertaintyMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ClockUncertaintyMicros__BackingField = value;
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

	public long SamplesRecorded
	{
		[CompilerGenerated]
		get
		{
			return SamplesRecorded__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SamplesRecorded__BackingField = value;
		}
	}

	public bool Replayed
	{
		[CompilerGenerated]
		get
		{
			return Replayed__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Replayed__BackingField = value;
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
		stringBuilder.Append("RacerStatus");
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
		builder.Append(", Activity = ");
		builder.Append(Activity.ToString());
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", Clock = ");
		builder.Append(Clock.ToString());
		builder.Append(", ClockUncertaintyMicros = ");
		builder.Append(ClockUncertaintyMicros.ToString());
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", SamplesRecorded = ");
		builder.Append(SamplesRecorded.ToString());
		builder.Append(", Replayed = ");
		builder.Append(Replayed.ToString());
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RacerStatus? left, RacerStatus? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RacerStatus? left, RacerStatus? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<RacerActivity>.Default.GetHashCode(Activity__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<ClockQuality>.Default.GetHashCode(Clock__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ClockUncertaintyMicros__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SamplesRecorded__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Replayed__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RacerStatus);
	}

	[CompilerGenerated]
	public bool Equals(RacerStatus? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<RacerActivity>.Default.Equals(Activity__BackingField, other.Activity__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<ClockQuality>.Default.Equals(Clock__BackingField, other.Clock__BackingField) && EqualityComparer<long>.Default.Equals(ClockUncertaintyMicros__BackingField, other.ClockUncertaintyMicros__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<long>.Default.Equals(SamplesRecorded__BackingField, other.SamplesRecorded__BackingField) && EqualityComparer<bool>.Default.Equals(Replayed__BackingField, other.Replayed__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RacerStatus(RacerStatus original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Activity__BackingField = original.Activity__BackingField;
		Container__BackingField = original.Container__BackingField;
		Clock__BackingField = original.Clock__BackingField;
		ClockUncertaintyMicros__BackingField = original.ClockUncertaintyMicros__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		SamplesRecorded__BackingField = original.SamplesRecorded__BackingField;
		Replayed__BackingField = original.Replayed__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public RacerStatus()
	{
	}
}
