using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RunLibraryView : IEquatable<RunLibraryView>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<KnownRun> Runs__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<DownloadProgress> Downloads__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	private readonly IReadOnlyList<MatchRecord>? _matches;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunLibraryView);
		}
	}

	public required IReadOnlyList<KnownRun> Runs
	{
		[CompilerGenerated]
		get
		{
			return Runs__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Runs__BackingField = value;
		}
	}

	public required IReadOnlyList<DownloadProgress> Downloads
	{
		[CompilerGenerated]
		get
		{
			return Downloads__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Downloads__BackingField = value;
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

	public IReadOnlyList<MatchRecord> Matches
	{
		get
		{
			return _matches ?? Array.Empty<MatchRecord>();
		}
		init
		{
			_matches = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RunLibraryView");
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
		builder.Append("Runs = ");
		builder.Append(Runs);
		builder.Append(", Downloads = ");
		builder.Append(Downloads);
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		builder.Append(", RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", Matches = ");
		builder.Append(Matches);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunLibraryView? left, RunLibraryView? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunLibraryView? left, RunLibraryView? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<KnownRun>>.Default.GetHashCode(Runs__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<DownloadProgress>>.Default.GetHashCode(Downloads__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<MatchRecord>>.Default.GetHashCode(_matches);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunLibraryView);
	}

	[CompilerGenerated]
	public bool Equals(RunLibraryView? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IReadOnlyList<KnownRun>>.Default.Equals(Runs__BackingField, other.Runs__BackingField) && EqualityComparer<IReadOnlyList<DownloadProgress>>.Default.Equals(Downloads__BackingField, other.Downloads__BackingField) && EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField) && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField))
			{
				return EqualityComparer<IReadOnlyList<MatchRecord>>.Default.Equals(_matches, other._matches);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RunLibraryView(RunLibraryView original)
	{
		Runs__BackingField = original.Runs__BackingField;
		Downloads__BackingField = original.Downloads__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
		RequestId__BackingField = original.RequestId__BackingField;
		_matches = original._matches;
	}

	public RunLibraryView()
	{
		RequestId__BackingField = "";
	}
}
