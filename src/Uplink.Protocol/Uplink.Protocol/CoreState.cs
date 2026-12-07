using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CoreState : IEquatable<CoreState>
{
	[CompilerGenerated]
	private readonly RosterDocument? Roster__BackingField;

	[CompilerGenerated]
	private readonly bool RosterInHorizon__BackingField;

	[CompilerGenerated]
	private readonly string? RallyId__BackingField;

	[CompilerGenerated]
	private readonly bool RallyInHorizon__BackingField;

	[CompilerGenerated]
	private readonly string? CoreVersion__BackingField;

	private readonly IReadOnlyList<RecordingCollection>? _collections;

	private readonly IReadOnlyList<MapSummary>? _maps;

	private readonly IReadOnlyList<CourseLink>? _courseLinks;

	private readonly IReadOnlyList<RaceState>? _races;

	[CompilerGenerated]
	private readonly IReadOnlyList<PresenceEntry> Racers__BackingField;

	private readonly IReadOnlyList<RacerInfo>? _registered;

	[CompilerGenerated]
	private readonly ClockQuality Clock__BackingField;

	[CompilerGenerated]
	private readonly bool RacerReplays__BackingField;

	[CompilerGenerated]
	private readonly bool DebugUploadForced__BackingField;

	private readonly IReadOnlyList<LobbyDescriptor>? _lobbies;

	[CompilerGenerated]
	private readonly long ClockUncertaintyMicros__BackingField;

	[CompilerGenerated]
	private readonly string ClockDetail__BackingField;

	[CompilerGenerated]
	private readonly int Panels__BackingField;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CoreState);
		}
	}

	public RosterDocument? Roster
	{
		[CompilerGenerated]
		get
		{
			return Roster__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Roster__BackingField = value;
		}
	}

	public bool RosterInHorizon
	{
		[CompilerGenerated]
		get
		{
			return RosterInHorizon__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RosterInHorizon__BackingField = value;
		}
	}

	public string? RallyId
	{
		[CompilerGenerated]
		get
		{
			return RallyId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RallyId__BackingField = value;
		}
	}

	public bool RallyInHorizon
	{
		[CompilerGenerated]
		get
		{
			return RallyInHorizon__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RallyInHorizon__BackingField = value;
		}
	}

	public string? CoreVersion
	{
		[CompilerGenerated]
		get
		{
			return CoreVersion__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CoreVersion__BackingField = value;
		}
	}

	public IReadOnlyList<RecordingCollection> Collections
	{
		get
		{
			return _collections ?? Array.Empty<RecordingCollection>();
		}
		init
		{
			_collections = value;
		}
	}

	public IReadOnlyList<MapSummary> Maps
	{
		get
		{
			return _maps ?? Array.Empty<MapSummary>();
		}
		init
		{
			_maps = value;
		}
	}

	public IReadOnlyList<CourseLink> CourseLinks
	{
		get
		{
			return _courseLinks ?? Array.Empty<CourseLink>();
		}
		init
		{
			_courseLinks = value;
		}
	}

	public IReadOnlyList<RaceState> Races
	{
		get
		{
			return _races ?? Array.Empty<RaceState>();
		}
		init
		{
			_races = value;
		}
	}

	public required IReadOnlyList<PresenceEntry> Racers
	{
		[CompilerGenerated]
		get
		{
			return Racers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Racers__BackingField = value;
		}
	}

	public IReadOnlyList<RacerInfo> Registered
	{
		get
		{
			return _registered ?? Array.Empty<RacerInfo>();
		}
		init
		{
			_registered = value;
		}
	}

	public required ClockQuality Clock
	{
		[CompilerGenerated]
		get
		{
			return Clock__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Clock__BackingField = value;
		}
	}

	public bool RacerReplays
	{
		[CompilerGenerated]
		get
		{
			return RacerReplays__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RacerReplays__BackingField = value;
		}
	}

	public bool DebugUploadForced
	{
		[CompilerGenerated]
		get
		{
			return DebugUploadForced__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DebugUploadForced__BackingField = value;
		}
	}

	public IReadOnlyList<LobbyDescriptor> Lobbies
	{
		get
		{
			return _lobbies ?? Array.Empty<LobbyDescriptor>();
		}
		init
		{
			_lobbies = value;
		}
	}

	public long ClockUncertaintyMicros
	{
		[CompilerGenerated]
		get
		{
			return ClockUncertaintyMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ClockUncertaintyMicros__BackingField = value;
		}
	}

	public string ClockDetail
	{
		[CompilerGenerated]
		get
		{
			return ClockDetail__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ClockDetail__BackingField = value;
		}
	}

	public int Panels
	{
		[CompilerGenerated]
		get
		{
			return Panels__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Panels__BackingField = value;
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
		stringBuilder.Append("CoreState");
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
		builder.Append("Roster = ");
		builder.Append(Roster);
		builder.Append(", RosterInHorizon = ");
		builder.Append(RosterInHorizon.ToString());
		builder.Append(", RallyId = ");
		builder.Append((object?)RallyId);
		builder.Append(", RallyInHorizon = ");
		builder.Append(RallyInHorizon.ToString());
		builder.Append(", CoreVersion = ");
		builder.Append((object?)CoreVersion);
		builder.Append(", Collections = ");
		builder.Append(Collections);
		builder.Append(", Maps = ");
		builder.Append(Maps);
		builder.Append(", CourseLinks = ");
		builder.Append(CourseLinks);
		builder.Append(", Races = ");
		builder.Append(Races);
		builder.Append(", Racers = ");
		builder.Append(Racers);
		builder.Append(", Registered = ");
		builder.Append(Registered);
		builder.Append(", Clock = ");
		builder.Append(Clock.ToString());
		builder.Append(", RacerReplays = ");
		builder.Append(RacerReplays.ToString());
		builder.Append(", DebugUploadForced = ");
		builder.Append(DebugUploadForced.ToString());
		builder.Append(", Lobbies = ");
		builder.Append(Lobbies);
		builder.Append(", ClockUncertaintyMicros = ");
		builder.Append(ClockUncertaintyMicros.ToString());
		builder.Append(", ClockDetail = ");
		builder.Append((object?)ClockDetail);
		builder.Append(", Panels = ");
		builder.Append(Panels.ToString());
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CoreState? left, CoreState? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CoreState? left, CoreState? right)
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
		return ((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<RosterDocument>.Default.GetHashCode(Roster__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RosterInHorizon__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RallyId__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RallyInHorizon__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CoreVersion__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RecordingCollection>>.Default.GetHashCode(_collections)) * -1521134295 + EqualityComparer<IReadOnlyList<MapSummary>>.Default.GetHashCode(_maps)) * -1521134295 + EqualityComparer<IReadOnlyList<CourseLink>>.Default.GetHashCode(_courseLinks)) * -1521134295 + EqualityComparer<IReadOnlyList<RaceState>>.Default.GetHashCode(_races)) * -1521134295 + EqualityComparer<IReadOnlyList<PresenceEntry>>.Default.GetHashCode(Racers__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RacerInfo>>.Default.GetHashCode(_registered)) * -1521134295 + EqualityComparer<ClockQuality>.Default.GetHashCode(Clock__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RacerReplays__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(DebugUploadForced__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<LobbyDescriptor>>.Default.GetHashCode(_lobbies)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ClockUncertaintyMicros__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ClockDetail__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Panels__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CoreState);
	}

	[CompilerGenerated]
	public bool Equals(CoreState? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<RosterDocument>.Default.Equals(Roster__BackingField, other.Roster__BackingField) && EqualityComparer<bool>.Default.Equals(RosterInHorizon__BackingField, other.RosterInHorizon__BackingField) && EqualityComparer<string>.Default.Equals(RallyId__BackingField, other.RallyId__BackingField) && EqualityComparer<bool>.Default.Equals(RallyInHorizon__BackingField, other.RallyInHorizon__BackingField) && EqualityComparer<string>.Default.Equals(CoreVersion__BackingField, other.CoreVersion__BackingField) && EqualityComparer<IReadOnlyList<RecordingCollection>>.Default.Equals(_collections, other._collections) && EqualityComparer<IReadOnlyList<MapSummary>>.Default.Equals(_maps, other._maps) && EqualityComparer<IReadOnlyList<CourseLink>>.Default.Equals(_courseLinks, other._courseLinks) && EqualityComparer<IReadOnlyList<RaceState>>.Default.Equals(_races, other._races) && EqualityComparer<IReadOnlyList<PresenceEntry>>.Default.Equals(Racers__BackingField, other.Racers__BackingField) && EqualityComparer<IReadOnlyList<RacerInfo>>.Default.Equals(_registered, other._registered) && EqualityComparer<ClockQuality>.Default.Equals(Clock__BackingField, other.Clock__BackingField) && EqualityComparer<bool>.Default.Equals(RacerReplays__BackingField, other.RacerReplays__BackingField) && EqualityComparer<bool>.Default.Equals(DebugUploadForced__BackingField, other.DebugUploadForced__BackingField) && EqualityComparer<IReadOnlyList<LobbyDescriptor>>.Default.Equals(_lobbies, other._lobbies) && EqualityComparer<long>.Default.Equals(ClockUncertaintyMicros__BackingField, other.ClockUncertaintyMicros__BackingField) && EqualityComparer<string>.Default.Equals(ClockDetail__BackingField, other.ClockDetail__BackingField) && EqualityComparer<int>.Default.Equals(Panels__BackingField, other.Panels__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CoreState(CoreState original)
	{
		Roster__BackingField = original.Roster__BackingField;
		RosterInHorizon__BackingField = original.RosterInHorizon__BackingField;
		RallyId__BackingField = original.RallyId__BackingField;
		RallyInHorizon__BackingField = original.RallyInHorizon__BackingField;
		CoreVersion__BackingField = original.CoreVersion__BackingField;
		_collections = original._collections;
		_maps = original._maps;
		_courseLinks = original._courseLinks;
		_races = original._races;
		Racers__BackingField = original.Racers__BackingField;
		_registered = original._registered;
		Clock__BackingField = original.Clock__BackingField;
		RacerReplays__BackingField = original.RacerReplays__BackingField;
		DebugUploadForced__BackingField = original.DebugUploadForced__BackingField;
		_lobbies = original._lobbies;
		ClockUncertaintyMicros__BackingField = original.ClockUncertaintyMicros__BackingField;
		ClockDetail__BackingField = original.ClockDetail__BackingField;
		Panels__BackingField = original.Panels__BackingField;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public CoreState()
	{
		ClockDetail__BackingField = "";
	}
}
