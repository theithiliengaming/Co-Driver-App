using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Capture;

public sealed class RecorderOptions : IEquatable<RecorderOptions>
{
	[CompilerGenerated]
	private readonly int RateHz__BackingField = 30;

	[CompilerGenerated]
	private readonly string RunsRoot__BackingField;

	[CompilerGenerated]
	private readonly string DecoderVersion__BackingField = "1.0.0";

	[CompilerGenerated]
	private readonly MissDecodePolicy MissDecodes__BackingField;

	[CompilerGenerated]
	private readonly int Seconds__BackingField;

	[CompilerGenerated]
	private readonly int ReportEverySeconds__BackingField = 10;

	[CompilerGenerated]
	private readonly ITimeSource Time__BackingField = SystemTimeSource.Instance;

	[CompilerGenerated]
	private readonly ICoordinateCrossCheck? CrossCheck__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RecorderOptions);
		}
	}

	public int RateHz
	{
		[CompilerGenerated]
		get
		{
			return RateHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RateHz__BackingField = value;
		}
	}

	public required string RunsRoot
	{
		[CompilerGenerated]
		get
		{
			return RunsRoot__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunsRoot__BackingField = value;
		}
	}

	public string DecoderVersion
	{
		[CompilerGenerated]
		get
		{
			return DecoderVersion__BackingField;
		}
	}

	public MissDecodePolicy MissDecodes
	{
		[CompilerGenerated]
		get
		{
			return MissDecodes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MissDecodes__BackingField = value;
		}
	}

	public int Seconds
	{
		[CompilerGenerated]
		get
		{
			return Seconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Seconds__BackingField = value;
		}
	}

	public int ReportEverySeconds
	{
		[CompilerGenerated]
		get
		{
			return ReportEverySeconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ReportEverySeconds__BackingField = value;
		}
	}

	public ITimeSource Time
	{
		[CompilerGenerated]
		get
		{
			return Time__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Time__BackingField = value;
		}
	}

	public ICoordinateCrossCheck? CrossCheck
	{
		[CompilerGenerated]
		get
		{
			return CrossCheck__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CrossCheck__BackingField = value;
		}
	}

	public static string NewRunId(DateTime nowUtc)
	{
		return "run_" + nowUtc.ToLocalTime().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RecorderOptions");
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
		builder.Append("RateHz = ");
		builder.Append(RateHz.ToString());
		builder.Append(", RunsRoot = ");
		builder.Append((object?)RunsRoot);
		builder.Append(", DecoderVersion = ");
		builder.Append((object?)DecoderVersion);
		builder.Append(", MissDecodes = ");
		builder.Append(MissDecodes.ToString());
		builder.Append(", Seconds = ");
		builder.Append(Seconds.ToString());
		builder.Append(", ReportEverySeconds = ");
		builder.Append(ReportEverySeconds.ToString());
		builder.Append(", Time = ");
		builder.Append(Time);
		builder.Append(", CrossCheck = ");
		builder.Append(CrossCheck);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RecorderOptions? left, RecorderOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RecorderOptions? left, RecorderOptions? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RateHz__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunsRoot__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DecoderVersion__BackingField)) * -1521134295 + EqualityComparer<MissDecodePolicy>.Default.GetHashCode(MissDecodes__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Seconds__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ReportEverySeconds__BackingField)) * -1521134295 + EqualityComparer<ITimeSource>.Default.GetHashCode(Time__BackingField)) * -1521134295 + EqualityComparer<ICoordinateCrossCheck>.Default.GetHashCode(CrossCheck__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RecorderOptions);
	}

	[CompilerGenerated]
	public bool Equals(RecorderOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(RateHz__BackingField, other.RateHz__BackingField) && EqualityComparer<string>.Default.Equals(RunsRoot__BackingField, other.RunsRoot__BackingField) && EqualityComparer<string>.Default.Equals(DecoderVersion__BackingField, other.DecoderVersion__BackingField) && EqualityComparer<MissDecodePolicy>.Default.Equals(MissDecodes__BackingField, other.MissDecodes__BackingField) && EqualityComparer<int>.Default.Equals(Seconds__BackingField, other.Seconds__BackingField) && EqualityComparer<int>.Default.Equals(ReportEverySeconds__BackingField, other.ReportEverySeconds__BackingField) && EqualityComparer<ITimeSource>.Default.Equals(Time__BackingField, other.Time__BackingField))
			{
				return EqualityComparer<ICoordinateCrossCheck>.Default.Equals(CrossCheck__BackingField, other.CrossCheck__BackingField);
			}
			return false;
		}
		return true;
	}
}
