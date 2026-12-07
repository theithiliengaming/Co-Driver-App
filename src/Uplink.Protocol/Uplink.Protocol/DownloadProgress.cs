using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class DownloadProgress : IEquatable<DownloadProgress>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string RacerUuid__BackingField;

	[CompilerGenerated]
	private readonly string? RunId__BackingField;

	[CompilerGenerated]
	private readonly long RequestedUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly long Expected__BackingField;

	[CompilerGenerated]
	private readonly long Received__BackingField;

	[CompilerGenerated]
	private readonly bool Complete__BackingField;

	[CompilerGenerated]
	private readonly string? Error__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(DownloadProgress);
		}
	}

	public required string RequestId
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

	public required long RequestedUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return RequestedUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RequestedUtcMicros__BackingField = value;
		}
	}

	public long Expected
	{
		[CompilerGenerated]
		get
		{
			return Expected__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Expected__BackingField = value;
		}
	}

	public long Received
	{
		[CompilerGenerated]
		get
		{
			return Received__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Received__BackingField = value;
		}
	}

	public bool Complete
	{
		[CompilerGenerated]
		get
		{
			return Complete__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Complete__BackingField = value;
		}
	}

	public string? Error
	{
		[CompilerGenerated]
		get
		{
			return Error__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Error__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DownloadProgress");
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
		builder.Append("RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", RacerUuid = ");
		builder.Append((object?)RacerUuid);
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", RequestedUtcMicros = ");
		builder.Append(RequestedUtcMicros.ToString());
		builder.Append(", Expected = ");
		builder.Append(Expected.ToString());
		builder.Append(", Received = ");
		builder.Append(Received.ToString());
		builder.Append(", Complete = ");
		builder.Append(Complete.ToString());
		builder.Append(", Error = ");
		builder.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(DownloadProgress? left, DownloadProgress? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(DownloadProgress? left, DownloadProgress? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RacerUuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(RequestedUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Expected__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Received__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Complete__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as DownloadProgress);
	}

	[CompilerGenerated]
	public bool Equals(DownloadProgress? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(RacerUuid__BackingField, other.RacerUuid__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<long>.Default.Equals(RequestedUtcMicros__BackingField, other.RequestedUtcMicros__BackingField) && EqualityComparer<long>.Default.Equals(Expected__BackingField, other.Expected__BackingField) && EqualityComparer<long>.Default.Equals(Received__BackingField, other.Received__BackingField) && EqualityComparer<bool>.Default.Equals(Complete__BackingField, other.Complete__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private DownloadProgress(DownloadProgress original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		RacerUuid__BackingField = original.RacerUuid__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		RequestedUtcMicros__BackingField = original.RequestedUtcMicros__BackingField;
		Expected__BackingField = original.Expected__BackingField;
		Received__BackingField = original.Received__BackingField;
		Complete__BackingField = original.Complete__BackingField;
		Error__BackingField = original.Error__BackingField;
	}

	public DownloadProgress()
	{
	}
}
