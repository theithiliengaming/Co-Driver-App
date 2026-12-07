using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RunFileRequest : IEquatable<RunFileRequest>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string RunId__BackingField;

	[CompilerGenerated]
	private readonly string FileName__BackingField;

	[CompilerGenerated]
	private readonly long Offset__BackingField;

	[CompilerGenerated]
	private readonly int MaxBytes__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunFileRequest);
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

	public required string FileName
	{
		[CompilerGenerated]
		get
		{
			return FileName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FileName__BackingField = value;
		}
	}

	public long Offset
	{
		[CompilerGenerated]
		get
		{
			return Offset__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Offset__BackingField = value;
		}
	}

	public int MaxBytes
	{
		[CompilerGenerated]
		get
		{
			return MaxBytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MaxBytes__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RunFileRequest");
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
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", FileName = ");
		builder.Append((object?)FileName);
		builder.Append(", Offset = ");
		builder.Append(Offset.ToString());
		builder.Append(", MaxBytes = ");
		builder.Append(MaxBytes.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunFileRequest? left, RunFileRequest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunFileRequest? left, RunFileRequest? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(FileName__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Offset__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(MaxBytes__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunFileRequest);
	}

	[CompilerGenerated]
	public bool Equals(RunFileRequest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<string>.Default.Equals(FileName__BackingField, other.FileName__BackingField) && EqualityComparer<long>.Default.Equals(Offset__BackingField, other.Offset__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(MaxBytes__BackingField, other.MaxBytes__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RunFileRequest(RunFileRequest original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		FileName__BackingField = original.FileName__BackingField;
		Offset__BackingField = original.Offset__BackingField;
		MaxBytes__BackingField = original.MaxBytes__BackingField;
	}

	public RunFileRequest()
	{
		MaxBytes__BackingField = 32768;
	}
}
