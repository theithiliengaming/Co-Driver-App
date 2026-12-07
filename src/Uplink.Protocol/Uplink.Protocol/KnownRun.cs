using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class KnownRun : IEquatable<KnownRun>
{
	[CompilerGenerated]
	private readonly string RacerUuid__BackingField;

	[CompilerGenerated]
	private readonly string? RacerName__BackingField;

	[CompilerGenerated]
	private readonly string RunId__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly long FirstUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly long LastUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly long Samples__BackingField;

	[CompilerGenerated]
	private readonly long StoredSamples__BackingField;

	[CompilerGenerated]
	private readonly long Bytes__BackingField;

	[CompilerGenerated]
	private readonly int Files__BackingField;

	[CompilerGenerated]
	private readonly bool NotOffered__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(KnownRun);
		}
	}

	public required string RacerUuid
	{
		[CompilerGenerated]
		get
		{
			return RacerUuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RacerUuid__BackingField = value;
		}
	}

	public string? RacerName
	{
		[CompilerGenerated]
		get
		{
			return RacerName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RacerName__BackingField = value;
		}
	}

	public required string RunId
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

	public required long FirstUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return FirstUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FirstUtcMicros__BackingField = value;
		}
	}

	public required long LastUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return LastUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LastUtcMicros__BackingField = value;
		}
	}

	public required long Samples
	{
		[CompilerGenerated]
		get
		{
			return Samples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Samples__BackingField = value;
		}
	}

	public long StoredSamples
	{
		[CompilerGenerated]
		get
		{
			return StoredSamples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StoredSamples__BackingField = value;
		}
	}

	public long Bytes
	{
		[CompilerGenerated]
		get
		{
			return Bytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Bytes__BackingField = value;
		}
	}

	public int Files
	{
		[CompilerGenerated]
		get
		{
			return Files__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Files__BackingField = value;
		}
	}

	public bool NotOffered
	{
		[CompilerGenerated]
		get
		{
			return NotOffered__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NotOffered__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KnownRun");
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
		builder.Append("RacerUuid = ");
		builder.Append((object?)RacerUuid);
		builder.Append(", RacerName = ");
		builder.Append((object?)RacerName);
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", FirstUtcMicros = ");
		builder.Append(FirstUtcMicros.ToString());
		builder.Append(", LastUtcMicros = ");
		builder.Append(LastUtcMicros.ToString());
		builder.Append(", Samples = ");
		builder.Append(Samples.ToString());
		builder.Append(", StoredSamples = ");
		builder.Append(StoredSamples.ToString());
		builder.Append(", Bytes = ");
		builder.Append(Bytes.ToString());
		builder.Append(", Files = ");
		builder.Append(Files.ToString());
		builder.Append(", NotOffered = ");
		builder.Append(NotOffered.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(KnownRun? left, KnownRun? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(KnownRun? left, KnownRun? right)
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
		return ((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RacerUuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RacerName__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FirstUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(LastUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(StoredSamples__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Bytes__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Files__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NotOffered__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as KnownRun);
	}

	[CompilerGenerated]
	public bool Equals(KnownRun? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RacerUuid__BackingField, other.RacerUuid__BackingField) && EqualityComparer<string>.Default.Equals(RacerName__BackingField, other.RacerName__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<long>.Default.Equals(FirstUtcMicros__BackingField, other.FirstUtcMicros__BackingField) && EqualityComparer<long>.Default.Equals(LastUtcMicros__BackingField, other.LastUtcMicros__BackingField) && EqualityComparer<long>.Default.Equals(Samples__BackingField, other.Samples__BackingField) && EqualityComparer<long>.Default.Equals(StoredSamples__BackingField, other.StoredSamples__BackingField) && EqualityComparer<long>.Default.Equals(Bytes__BackingField, other.Bytes__BackingField) && EqualityComparer<int>.Default.Equals(Files__BackingField, other.Files__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(NotOffered__BackingField, other.NotOffered__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private KnownRun(KnownRun original)
	{
		RacerUuid__BackingField = original.RacerUuid__BackingField;
		RacerName__BackingField = original.RacerName__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		Container__BackingField = original.Container__BackingField;
		FirstUtcMicros__BackingField = original.FirstUtcMicros__BackingField;
		LastUtcMicros__BackingField = original.LastUtcMicros__BackingField;
		Samples__BackingField = original.Samples__BackingField;
		StoredSamples__BackingField = original.StoredSamples__BackingField;
		Bytes__BackingField = original.Bytes__BackingField;
		Files__BackingField = original.Files__BackingField;
		NotOffered__BackingField = original.NotOffered__BackingField;
	}

	public KnownRun()
	{
	}
}
