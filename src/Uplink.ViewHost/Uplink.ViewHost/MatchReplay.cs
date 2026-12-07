using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Protocol;

namespace Uplink.ViewHost;

public sealed class MatchReplay : IEquatable<MatchReplay>
{
	[CompilerGenerated]
	private readonly string RunId__BackingField;

	private readonly IReadOnlyList<MatchRacer>? _racers;

	[CompilerGenerated]
	private readonly long? StartsAtUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly PresentationDocument? Presentation__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MatchReplay);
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

	public IReadOnlyList<MatchRacer> Racers
	{
		get
		{
			return _racers ?? Array.Empty<MatchRacer>();
		}
		init
		{
			_racers = value;
		}
	}

	public long? StartsAtUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return StartsAtUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StartsAtUtcMicros__BackingField = value;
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchReplay");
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
		builder.Append(", Racers = ");
		builder.Append(Racers);
		builder.Append(", StartsAtUtcMicros = ");
		builder.Append(StartsAtUtcMicros.ToString());
		builder.Append(", Presentation = ");
		builder.Append(Presentation);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MatchReplay? left, MatchReplay? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MatchReplay? left, MatchReplay? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<MatchRacer>>.Default.GetHashCode(_racers)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(StartsAtUtcMicros__BackingField)) * -1521134295 + EqualityComparer<PresentationDocument>.Default.GetHashCode(Presentation__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MatchReplay);
	}

	[CompilerGenerated]
	public bool Equals(MatchReplay? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<IReadOnlyList<MatchRacer>>.Default.Equals(_racers, other._racers) && EqualityComparer<long?>.Default.Equals(StartsAtUtcMicros__BackingField, other.StartsAtUtcMicros__BackingField))
			{
				return EqualityComparer<PresentationDocument>.Default.Equals(Presentation__BackingField, other.Presentation__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MatchReplay(MatchReplay original)
	{
		RunId__BackingField = original.RunId__BackingField;
		_racers = original._racers;
		StartsAtUtcMicros__BackingField = original.StartsAtUtcMicros__BackingField;
		Presentation__BackingField = original.Presentation__BackingField;
	}

	public MatchReplay()
	{
	}
}
