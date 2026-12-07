using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Recording;

public sealed class RunInfo : IEquatable<RunInfo>
{
	[CompilerGenerated]
	private readonly string RunId__BackingField;

	[CompilerGenerated]
	private readonly RunVisibility Visibility__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly DateTime FirstSampleUtc__BackingField;

	[CompilerGenerated]
	private readonly DateTime LastSampleUtc__BackingField;

	[CompilerGenerated]
	private readonly long Samples__BackingField;

	[CompilerGenerated]
	private readonly long Bytes__BackingField;

	[CompilerGenerated]
	private readonly int Files__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunInfo);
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

	public required RunVisibility Visibility
	{
		[CompilerGenerated]
		get
		{
			return Visibility__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Visibility__BackingField = value;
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

	public required DateTime FirstSampleUtc
	{
		[CompilerGenerated]
		get
		{
			return FirstSampleUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FirstSampleUtc__BackingField = value;
		}
	}

	public required DateTime LastSampleUtc
	{
		[CompilerGenerated]
		get
		{
			return LastSampleUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LastSampleUtc__BackingField = value;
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

	public required long Bytes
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

	public required int Files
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

	public TimeSpan Duration => LastSampleUtc - FirstSampleUtc;

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RunInfo");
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
		builder.Append("RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", Visibility = ");
		builder.Append(Visibility.ToString());
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", FirstSampleUtc = ");
		builder.Append(FirstSampleUtc.ToString());
		builder.Append(", LastSampleUtc = ");
		builder.Append(LastSampleUtc.ToString());
		builder.Append(", Samples = ");
		builder.Append(Samples.ToString());
		builder.Append(", Bytes = ");
		builder.Append(Bytes.ToString());
		builder.Append(", Files = ");
		builder.Append(Files.ToString());
		builder.Append(", Duration = ");
		builder.Append(Duration.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunInfo? left, RunInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunInfo? left, RunInfo? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<RunVisibility>.Default.GetHashCode(Visibility__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(FirstSampleUtc__BackingField)) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(LastSampleUtc__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Bytes__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Files__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunInfo);
	}

	[CompilerGenerated]
	public bool Equals(RunInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<RunVisibility>.Default.Equals(Visibility__BackingField, other.Visibility__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<DateTime>.Default.Equals(FirstSampleUtc__BackingField, other.FirstSampleUtc__BackingField) && EqualityComparer<DateTime>.Default.Equals(LastSampleUtc__BackingField, other.LastSampleUtc__BackingField) && EqualityComparer<long>.Default.Equals(Samples__BackingField, other.Samples__BackingField) && EqualityComparer<long>.Default.Equals(Bytes__BackingField, other.Bytes__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(Files__BackingField, other.Files__BackingField);
			}
			return false;
		}
		return true;
	}
}
