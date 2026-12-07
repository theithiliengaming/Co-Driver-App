using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RunFileChunk : IEquatable<RunFileChunk>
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
	private readonly string Data__BackingField;

	[CompilerGenerated]
	private readonly long TotalBytes__BackingField;

	[CompilerGenerated]
	private readonly string? Error__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunFileChunk);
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

	public required long Offset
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

	public string Data
	{
		[CompilerGenerated]
		get
		{
			return Data__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Data__BackingField = value;
		}
	}

	public required long TotalBytes
	{
		[CompilerGenerated]
		get
		{
			return TotalBytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TotalBytes__BackingField = value;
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
		stringBuilder.Append("RunFileChunk");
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
		builder.Append(", Data = ");
		builder.Append((object?)Data);
		builder.Append(", TotalBytes = ");
		builder.Append(TotalBytes.ToString());
		builder.Append(", Error = ");
		builder.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunFileChunk? left, RunFileChunk? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunFileChunk? left, RunFileChunk? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(FileName__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Offset__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Data__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TotalBytes__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunFileChunk);
	}

	[CompilerGenerated]
	public bool Equals(RunFileChunk? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<string>.Default.Equals(FileName__BackingField, other.FileName__BackingField) && EqualityComparer<long>.Default.Equals(Offset__BackingField, other.Offset__BackingField) && EqualityComparer<string>.Default.Equals(Data__BackingField, other.Data__BackingField) && EqualityComparer<long>.Default.Equals(TotalBytes__BackingField, other.TotalBytes__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RunFileChunk(RunFileChunk original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		FileName__BackingField = original.FileName__BackingField;
		Offset__BackingField = original.Offset__BackingField;
		Data__BackingField = original.Data__BackingField;
		TotalBytes__BackingField = original.TotalBytes__BackingField;
		Error__BackingField = original.Error__BackingField;
	}

	public RunFileChunk()
	{
		Data__BackingField = "";
	}
}
