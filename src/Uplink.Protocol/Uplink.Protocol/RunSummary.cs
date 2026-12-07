using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RunSummary : IEquatable<RunSummary>
{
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
	private readonly long Bytes__BackingField;

	[CompilerGenerated]
	private readonly int Files__BackingField;

	private readonly IReadOnlyList<RunFileInfo>? _fileList;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunSummary);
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

	public IReadOnlyList<RunFileInfo> FileList
	{
		get
		{
			return _fileList ?? Array.Empty<RunFileInfo>();
		}
		init
		{
			_fileList = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RunSummary");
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
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", FirstUtcMicros = ");
		builder.Append(FirstUtcMicros.ToString());
		builder.Append(", LastUtcMicros = ");
		builder.Append(LastUtcMicros.ToString());
		builder.Append(", Samples = ");
		builder.Append(Samples.ToString());
		builder.Append(", Bytes = ");
		builder.Append(Bytes.ToString());
		builder.Append(", Files = ");
		builder.Append(Files.ToString());
		builder.Append(", FileList = ");
		builder.Append(FileList);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunSummary? left, RunSummary? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunSummary? left, RunSummary? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FirstUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(LastUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Bytes__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Files__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RunFileInfo>>.Default.GetHashCode(_fileList);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunSummary);
	}

	[CompilerGenerated]
	public bool Equals(RunSummary? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<long>.Default.Equals(FirstUtcMicros__BackingField, other.FirstUtcMicros__BackingField) && EqualityComparer<long>.Default.Equals(LastUtcMicros__BackingField, other.LastUtcMicros__BackingField) && EqualityComparer<long>.Default.Equals(Samples__BackingField, other.Samples__BackingField) && EqualityComparer<long>.Default.Equals(Bytes__BackingField, other.Bytes__BackingField) && EqualityComparer<int>.Default.Equals(Files__BackingField, other.Files__BackingField))
			{
				return EqualityComparer<IReadOnlyList<RunFileInfo>>.Default.Equals(_fileList, other._fileList);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RunSummary(RunSummary original)
	{
		RunId__BackingField = original.RunId__BackingField;
		Container__BackingField = original.Container__BackingField;
		FirstUtcMicros__BackingField = original.FirstUtcMicros__BackingField;
		LastUtcMicros__BackingField = original.LastUtcMicros__BackingField;
		Samples__BackingField = original.Samples__BackingField;
		Bytes__BackingField = original.Bytes__BackingField;
		Files__BackingField = original.Files__BackingField;
		_fileList = original._fileList;
	}

	public RunSummary()
	{
	}
}
