using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class OperatorResult : IEquatable<OperatorResult>
{
	[CompilerGenerated]
	private readonly bool Ok__BackingField;

	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string? Error__BackingField;

	[CompilerGenerated]
	private readonly string? Detail__BackingField;

	[CompilerGenerated]
	private readonly string? Secret__BackingField;

	[CompilerGenerated]
	private readonly string? PartitionId__BackingField;

	[CompilerGenerated]
	private readonly CoreState? State__BackingField;

	[CompilerGenerated]
	private readonly PresentationDocument? Presentation__BackingField;

	[CompilerGenerated]
	private readonly CoreMetricsReading? Metrics__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(OperatorResult);
		}
	}

	public required bool Ok
	{
		[CompilerGenerated]
		get
		{
			return Ok__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Ok__BackingField = value;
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

	public string? Detail
	{
		[CompilerGenerated]
		get
		{
			return Detail__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Detail__BackingField = value;
		}
	}

	public string? Secret
	{
		[CompilerGenerated]
		get
		{
			return Secret__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Secret__BackingField = value;
		}
	}

	public string? PartitionId
	{
		[CompilerGenerated]
		get
		{
			return PartitionId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PartitionId__BackingField = value;
		}
	}

	public CoreState? State
	{
		[CompilerGenerated]
		get
		{
			return State__BackingField;
		}
		[CompilerGenerated]
		init
		{
			State__BackingField = value;
		}
	}

	public PresentationDocument? Presentation
	{
		[CompilerGenerated]
		get
		{
			return Presentation__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Presentation__BackingField = value;
		}
	}

	public CoreMetricsReading? Metrics
	{
		[CompilerGenerated]
		get
		{
			return Metrics__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Metrics__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OperatorResult");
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
		builder.Append("Ok = ");
		builder.Append(Ok.ToString());
		builder.Append(", RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", Error = ");
		builder.Append((object?)Error);
		builder.Append(", Detail = ");
		builder.Append((object?)Detail);
		builder.Append(", Secret = ");
		builder.Append((object?)Secret);
		builder.Append(", PartitionId = ");
		builder.Append((object?)PartitionId);
		builder.Append(", State = ");
		builder.Append(State);
		builder.Append(", Presentation = ");
		builder.Append(Presentation);
		builder.Append(", Metrics = ");
		builder.Append(Metrics);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(OperatorResult? left, OperatorResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(OperatorResult? left, OperatorResult? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ok__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Detail__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Secret__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PartitionId__BackingField)) * -1521134295 + EqualityComparer<CoreState>.Default.GetHashCode(State__BackingField)) * -1521134295 + EqualityComparer<PresentationDocument>.Default.GetHashCode(Presentation__BackingField)) * -1521134295 + EqualityComparer<CoreMetricsReading>.Default.GetHashCode(Metrics__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as OperatorResult);
	}

	[CompilerGenerated]
	public bool Equals(OperatorResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(Ok__BackingField, other.Ok__BackingField) && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField) && EqualityComparer<string>.Default.Equals(Detail__BackingField, other.Detail__BackingField) && EqualityComparer<string>.Default.Equals(Secret__BackingField, other.Secret__BackingField) && EqualityComparer<string>.Default.Equals(PartitionId__BackingField, other.PartitionId__BackingField) && EqualityComparer<CoreState>.Default.Equals(State__BackingField, other.State__BackingField) && EqualityComparer<PresentationDocument>.Default.Equals(Presentation__BackingField, other.Presentation__BackingField))
			{
				return EqualityComparer<CoreMetricsReading>.Default.Equals(Metrics__BackingField, other.Metrics__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private OperatorResult(OperatorResult original)
	{
		Ok__BackingField = original.Ok__BackingField;
		RequestId__BackingField = original.RequestId__BackingField;
		Error__BackingField = original.Error__BackingField;
		Detail__BackingField = original.Detail__BackingField;
		Secret__BackingField = original.Secret__BackingField;
		PartitionId__BackingField = original.PartitionId__BackingField;
		State__BackingField = original.State__BackingField;
		Presentation__BackingField = original.Presentation__BackingField;
		Metrics__BackingField = original.Metrics__BackingField;
	}

	public OperatorResult()
	{
		RequestId__BackingField = "";
	}
}
