using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PartitionAssignment : IEquatable<PartitionAssignment>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? CoreVersion__BackingField;

	private readonly IReadOnlyList<string>? _partitions;

	private readonly IReadOnlyList<string>? _publishesIn;

	private readonly IReadOnlyList<string>? _leads;

	private readonly IReadOnlyList<string>? _watches;

	[CompilerGenerated]
	private readonly string? RaceControlGroup__BackingField;

	[CompilerGenerated]
	private readonly string? EventMatch__BackingField;

	[CompilerGenerated]
	private readonly long Revision__BackingField;

	[CompilerGenerated]
	private readonly bool DebugUploadForced__BackingField;

	[CompilerGenerated]
	private readonly string? RsiHandle__BackingField;

	[CompilerGenerated]
	private readonly string? DisplayName__BackingField;

	[CompilerGenerated]
	private readonly bool MayWatchRecords__BackingField;

	[CompilerGenerated]
	private readonly string DebugUploadNotice__BackingField;

	private readonly IReadOnlyList<LobbyDescriptor>? _lobbies;

	private readonly IReadOnlyList<LobbyDescriptor>? _joined;

	private readonly IReadOnlyList<MapSummary>? _maps;

	[CompilerGenerated]
	private readonly long SentUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PartitionAssignment);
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

	public IReadOnlyList<string> Partitions
	{
		get
		{
			return _partitions ?? Array.Empty<string>();
		}
		init
		{
			_partitions = value;
		}
	}

	public IReadOnlyList<string> PublishesIn
	{
		get
		{
			return _publishesIn ?? Array.Empty<string>();
		}
		init
		{
			_publishesIn = value;
		}
	}

	public IReadOnlyList<string> Leads
	{
		get
		{
			return _leads ?? Array.Empty<string>();
		}
		init
		{
			_leads = value;
		}
	}

	public IReadOnlyList<string> Watches
	{
		get
		{
			return _watches ?? Array.Empty<string>();
		}
		init
		{
			_watches = value;
		}
	}

	public string? RaceControlGroup
	{
		[CompilerGenerated]
		get
		{
			return RaceControlGroup__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RaceControlGroup__BackingField = value;
		}
	}

	public string? EventMatch
	{
		[CompilerGenerated]
		get
		{
			return EventMatch__BackingField;
		}
		[CompilerGenerated]
		init
		{
			EventMatch__BackingField = value;
		}
	}

	public required long Revision
	{
		[CompilerGenerated]
		get
		{
			return Revision__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Revision__BackingField = value;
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

	public string? RsiHandle
	{
		[CompilerGenerated]
		get
		{
			return RsiHandle__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RsiHandle__BackingField = value;
		}
	}

	public string? DisplayName
	{
		[CompilerGenerated]
		get
		{
			return DisplayName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DisplayName__BackingField = value;
		}
	}

	public bool MayWatchRecords
	{
		[CompilerGenerated]
		get
		{
			return MayWatchRecords__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MayWatchRecords__BackingField = value;
		}
	}

	public string DebugUploadNotice
	{
		[CompilerGenerated]
		get
		{
			return DebugUploadNotice__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DebugUploadNotice__BackingField = value;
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

	public IReadOnlyList<LobbyDescriptor> Joined
	{
		get
		{
			return _joined ?? Array.Empty<LobbyDescriptor>();
		}
		init
		{
			_joined = value;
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
		stringBuilder.Append("PartitionAssignment");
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
		builder.Append("Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", CoreVersion = ");
		builder.Append((object?)CoreVersion);
		builder.Append(", Partitions = ");
		builder.Append(Partitions);
		builder.Append(", PublishesIn = ");
		builder.Append(PublishesIn);
		builder.Append(", Leads = ");
		builder.Append(Leads);
		builder.Append(", Watches = ");
		builder.Append(Watches);
		builder.Append(", RaceControlGroup = ");
		builder.Append((object?)RaceControlGroup);
		builder.Append(", EventMatch = ");
		builder.Append((object?)EventMatch);
		builder.Append(", Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", DebugUploadForced = ");
		builder.Append(DebugUploadForced.ToString());
		builder.Append(", RsiHandle = ");
		builder.Append((object?)RsiHandle);
		builder.Append(", DisplayName = ");
		builder.Append((object?)DisplayName);
		builder.Append(", MayWatchRecords = ");
		builder.Append(MayWatchRecords.ToString());
		builder.Append(", DebugUploadNotice = ");
		builder.Append((object?)DebugUploadNotice);
		builder.Append(", Lobbies = ");
		builder.Append(Lobbies);
		builder.Append(", Joined = ");
		builder.Append(Joined);
		builder.Append(", Maps = ");
		builder.Append(Maps);
		builder.Append(", SentUtcMicros = ");
		builder.Append(SentUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PartitionAssignment? left, PartitionAssignment? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PartitionAssignment? left, PartitionAssignment? right)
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
		return (((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CoreVersion__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_partitions)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_publishesIn)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_leads)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_watches)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RaceControlGroup__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EventMatch__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(DebugUploadForced__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RsiHandle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DisplayName__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(MayWatchRecords__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DebugUploadNotice__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<LobbyDescriptor>>.Default.GetHashCode(_lobbies)) * -1521134295 + EqualityComparer<IReadOnlyList<LobbyDescriptor>>.Default.GetHashCode(_joined)) * -1521134295 + EqualityComparer<IReadOnlyList<MapSummary>>.Default.GetHashCode(_maps)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SentUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PartitionAssignment);
	}

	[CompilerGenerated]
	public bool Equals(PartitionAssignment? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(CoreVersion__BackingField, other.CoreVersion__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_partitions, other._partitions) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_publishesIn, other._publishesIn) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_leads, other._leads) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_watches, other._watches) && EqualityComparer<string>.Default.Equals(RaceControlGroup__BackingField, other.RaceControlGroup__BackingField) && EqualityComparer<string>.Default.Equals(EventMatch__BackingField, other.EventMatch__BackingField) && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<bool>.Default.Equals(DebugUploadForced__BackingField, other.DebugUploadForced__BackingField) && EqualityComparer<string>.Default.Equals(RsiHandle__BackingField, other.RsiHandle__BackingField) && EqualityComparer<string>.Default.Equals(DisplayName__BackingField, other.DisplayName__BackingField) && EqualityComparer<bool>.Default.Equals(MayWatchRecords__BackingField, other.MayWatchRecords__BackingField) && EqualityComparer<string>.Default.Equals(DebugUploadNotice__BackingField, other.DebugUploadNotice__BackingField) && EqualityComparer<IReadOnlyList<LobbyDescriptor>>.Default.Equals(_lobbies, other._lobbies) && EqualityComparer<IReadOnlyList<LobbyDescriptor>>.Default.Equals(_joined, other._joined) && EqualityComparer<IReadOnlyList<MapSummary>>.Default.Equals(_maps, other._maps))
			{
				return EqualityComparer<long>.Default.Equals(SentUtcMicros__BackingField, other.SentUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private PartitionAssignment(PartitionAssignment original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		CoreVersion__BackingField = original.CoreVersion__BackingField;
		_partitions = original._partitions;
		_publishesIn = original._publishesIn;
		_leads = original._leads;
		_watches = original._watches;
		RaceControlGroup__BackingField = original.RaceControlGroup__BackingField;
		EventMatch__BackingField = original.EventMatch__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		DebugUploadForced__BackingField = original.DebugUploadForced__BackingField;
		RsiHandle__BackingField = original.RsiHandle__BackingField;
		DisplayName__BackingField = original.DisplayName__BackingField;
		MayWatchRecords__BackingField = original.MayWatchRecords__BackingField;
		DebugUploadNotice__BackingField = original.DebugUploadNotice__BackingField;
		_lobbies = original._lobbies;
		_joined = original._joined;
		_maps = original._maps;
		SentUtcMicros__BackingField = original.SentUtcMicros__BackingField;
	}

	public PartitionAssignment()
	{
		DebugUploadNotice__BackingField = "";
	}
}
