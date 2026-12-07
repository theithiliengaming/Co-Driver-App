using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RacerHello : IEquatable<RacerHello>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string DisplayName__BackingField;

	[CompilerGenerated]
	private readonly string Version__BackingField;

	[CompilerGenerated]
	private readonly int RecordRateHz__BackingField;

	[CompilerGenerated]
	private readonly int LiveRateHz__BackingField;

	[CompilerGenerated]
	private readonly bool SupportsSnapshot__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RacerHello);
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

	public required string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return DisplayName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DisplayName__BackingField = value;
		}
	}

	public required string Version
	{
		[CompilerGenerated]
		get
		{
			return Version__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Version__BackingField = value;
		}
	}

	public required int RecordRateHz
	{
		[CompilerGenerated]
		get
		{
			return RecordRateHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RecordRateHz__BackingField = value;
		}
	}

	public required int LiveRateHz
	{
		[CompilerGenerated]
		get
		{
			return LiveRateHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LiveRateHz__BackingField = value;
		}
	}

	public bool SupportsSnapshot
	{
		[CompilerGenerated]
		get
		{
			return SupportsSnapshot__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SupportsSnapshot__BackingField = value;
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
		stringBuilder.Append("RacerHello");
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
		builder.Append(", DisplayName = ");
		builder.Append((object?)DisplayName);
		builder.Append(", Version = ");
		builder.Append((object?)Version);
		builder.Append(", RecordRateHz = ");
		builder.Append(RecordRateHz.ToString());
		builder.Append(", LiveRateHz = ");
		builder.Append(LiveRateHz.ToString());
		builder.Append(", SupportsSnapshot = ");
		builder.Append(SupportsSnapshot.ToString());
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RacerHello? left, RacerHello? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RacerHello? left, RacerHello? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DisplayName__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Version__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RecordRateHz__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LiveRateHz__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(SupportsSnapshot__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RacerHello);
	}

	[CompilerGenerated]
	public bool Equals(RacerHello? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(DisplayName__BackingField, other.DisplayName__BackingField) && EqualityComparer<string>.Default.Equals(Version__BackingField, other.Version__BackingField) && EqualityComparer<int>.Default.Equals(RecordRateHz__BackingField, other.RecordRateHz__BackingField) && EqualityComparer<int>.Default.Equals(LiveRateHz__BackingField, other.LiveRateHz__BackingField) && EqualityComparer<bool>.Default.Equals(SupportsSnapshot__BackingField, other.SupportsSnapshot__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RacerHello(RacerHello original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		DisplayName__BackingField = original.DisplayName__BackingField;
		Version__BackingField = original.Version__BackingField;
		RecordRateHz__BackingField = original.RecordRateHz__BackingField;
		LiveRateHz__BackingField = original.LiveRateHz__BackingField;
		SupportsSnapshot__BackingField = original.SupportsSnapshot__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public RacerHello()
	{
		SupportsSnapshot__BackingField = true;
	}
}
