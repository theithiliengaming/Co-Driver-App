using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RaceState : IEquatable<RaceState>
{
	[CompilerGenerated]
	private readonly string GroupId__BackingField;

	[CompilerGenerated]
	private readonly RacePhase Phase__BackingField;

	[CompilerGenerated]
	private readonly long Generation__BackingField;

	[CompilerGenerated]
	private readonly long? StartsAtUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly string? SessionName__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly string? MatchName__BackingField;

	[CompilerGenerated]
	private readonly int? Round__BackingField;

	[CompilerGenerated]
	private readonly Guid? MapId__BackingField;

	private readonly IReadOnlyList<string>? _awaitingReady;

	private readonly IReadOnlyList<string>? _field;

	private readonly IReadOnlyList<RacerStanding>? _standings;

	[CompilerGenerated]
	private readonly bool CollectsRuns__BackingField;

	[CompilerGenerated]
	private readonly bool ReadyAnyTime__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RaceState);
		}
	}

	public string GroupId
	{
		[CompilerGenerated]
		get
		{
			return GroupId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			GroupId__BackingField = value;
		}
	}

	public required RacePhase Phase
	{
		[CompilerGenerated]
		get
		{
			return Phase__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Phase__BackingField = value;
		}
	}

	public required long Generation
	{
		[CompilerGenerated]
		get
		{
			return Generation__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Generation__BackingField = value;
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

	public string? SessionName
	{
		[CompilerGenerated]
		get
		{
			return SessionName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SessionName__BackingField = value;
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

	public string? MatchName
	{
		[CompilerGenerated]
		get
		{
			return MatchName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MatchName__BackingField = value;
		}
	}

	public int? Round
	{
		[CompilerGenerated]
		get
		{
			return Round__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Round__BackingField = value;
		}
	}

	public Guid? MapId
	{
		[CompilerGenerated]
		get
		{
			return MapId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MapId__BackingField = value;
		}
	}

	public IReadOnlyList<string> AwaitingReady
	{
		get
		{
			return _awaitingReady ?? Array.Empty<string>();
		}
		init
		{
			_awaitingReady = value;
		}
	}

	public IReadOnlyList<string> Field
	{
		get
		{
			return _field ?? Array.Empty<string>();
		}
		init
		{
			_field = value;
		}
	}

	public IReadOnlyList<RacerStanding> Standings
	{
		get
		{
			return _standings ?? Array.Empty<RacerStanding>();
		}
		init
		{
			_standings = value;
		}
	}

	public bool CollectsRuns
	{
		[CompilerGenerated]
		get
		{
			return CollectsRuns__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CollectsRuns__BackingField = value;
		}
	}

	public bool ReadyAnyTime
	{
		[CompilerGenerated]
		get
		{
			return ReadyAnyTime__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ReadyAnyTime__BackingField = value;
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RaceState");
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
		builder.Append("GroupId = ");
		builder.Append((object?)GroupId);
		builder.Append(", Phase = ");
		builder.Append(Phase.ToString());
		builder.Append(", Generation = ");
		builder.Append(Generation.ToString());
		builder.Append(", StartsAtUtcMicros = ");
		builder.Append(StartsAtUtcMicros.ToString());
		builder.Append(", SessionName = ");
		builder.Append((object?)SessionName);
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", MatchName = ");
		builder.Append((object?)MatchName);
		builder.Append(", Round = ");
		builder.Append(Round.ToString());
		builder.Append(", MapId = ");
		builder.Append(MapId.ToString());
		builder.Append(", AwaitingReady = ");
		builder.Append(AwaitingReady);
		builder.Append(", Field = ");
		builder.Append(Field);
		builder.Append(", Standings = ");
		builder.Append(Standings);
		builder.Append(", CollectsRuns = ");
		builder.Append(CollectsRuns.ToString());
		builder.Append(", ReadyAnyTime = ");
		builder.Append(ReadyAnyTime.ToString());
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RaceState? left, RaceState? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RaceState? left, RaceState? right)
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
		return ((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<RacePhase>.Default.GetHashCode(Phase__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Generation__BackingField)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(StartsAtUtcMicros__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(SessionName__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MatchName__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Round__BackingField)) * -1521134295 + EqualityComparer<Guid?>.Default.GetHashCode(MapId__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_awaitingReady)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_field)) * -1521134295 + EqualityComparer<IReadOnlyList<RacerStanding>>.Default.GetHashCode(_standings)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(CollectsRuns__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ReadyAnyTime__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RaceState);
	}

	[CompilerGenerated]
	public bool Equals(RaceState? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<RacePhase>.Default.Equals(Phase__BackingField, other.Phase__BackingField) && EqualityComparer<long>.Default.Equals(Generation__BackingField, other.Generation__BackingField) && EqualityComparer<long?>.Default.Equals(StartsAtUtcMicros__BackingField, other.StartsAtUtcMicros__BackingField) && EqualityComparer<string>.Default.Equals(SessionName__BackingField, other.SessionName__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<string>.Default.Equals(MatchName__BackingField, other.MatchName__BackingField) && EqualityComparer<int?>.Default.Equals(Round__BackingField, other.Round__BackingField) && EqualityComparer<Guid?>.Default.Equals(MapId__BackingField, other.MapId__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_awaitingReady, other._awaitingReady) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_field, other._field) && EqualityComparer<IReadOnlyList<RacerStanding>>.Default.Equals(_standings, other._standings) && EqualityComparer<bool>.Default.Equals(CollectsRuns__BackingField, other.CollectsRuns__BackingField) && EqualityComparer<bool>.Default.Equals(ReadyAnyTime__BackingField, other.ReadyAnyTime__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RaceState(RaceState original)
	{
		GroupId__BackingField = original.GroupId__BackingField;
		Phase__BackingField = original.Phase__BackingField;
		Generation__BackingField = original.Generation__BackingField;
		StartsAtUtcMicros__BackingField = original.StartsAtUtcMicros__BackingField;
		SessionName__BackingField = original.SessionName__BackingField;
		Container__BackingField = original.Container__BackingField;
		MatchName__BackingField = original.MatchName__BackingField;
		Round__BackingField = original.Round__BackingField;
		MapId__BackingField = original.MapId__BackingField;
		_awaitingReady = original._awaitingReady;
		_field = original._field;
		_standings = original._standings;
		CollectsRuns__BackingField = original.CollectsRuns__BackingField;
		ReadyAnyTime__BackingField = original.ReadyAnyTime__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public RaceState()
	{
		GroupId__BackingField = "";
	}
}
