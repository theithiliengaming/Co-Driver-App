using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MatchRecord : IEquatable<MatchRecord>
{
	[CompilerGenerated]
	private readonly string GroupId__BackingField;

	[CompilerGenerated]
	private readonly string RunId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly bool Lobby__BackingField;

	[CompilerGenerated]
	private readonly string? MatchName__BackingField;

	[CompilerGenerated]
	private readonly int? Round__BackingField;

	[CompilerGenerated]
	private readonly long StartsAtUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly long? EndedUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly Guid? MapId__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	private readonly IReadOnlyList<MatchParticipant>? _field;

	[CompilerGenerated]
	private readonly PresentationDocument Look__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MatchRecord);
		}
	}

	public required string GroupId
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

	public required string Name
	{
		[CompilerGenerated]
		get
		{
			return Name__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Name__BackingField = value;
		}
	}

	public bool Lobby
	{
		[CompilerGenerated]
		get
		{
			return Lobby__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Lobby__BackingField = value;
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

	public required long StartsAtUtcMicros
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

	public long? EndedUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return EndedUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			EndedUtcMicros__BackingField = value;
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

	public IReadOnlyList<MatchParticipant> Field
	{
		get
		{
			return _field ?? Array.Empty<MatchParticipant>();
		}
		init
		{
			_field = value;
		}
	}

	public PresentationDocument Look
	{
		[CompilerGenerated]
		get
		{
			return Look__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Look__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchRecord");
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
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Lobby = ");
		builder.Append(Lobby.ToString());
		builder.Append(", MatchName = ");
		builder.Append((object?)MatchName);
		builder.Append(", Round = ");
		builder.Append(Round.ToString());
		builder.Append(", StartsAtUtcMicros = ");
		builder.Append(StartsAtUtcMicros.ToString());
		builder.Append(", EndedUtcMicros = ");
		builder.Append(EndedUtcMicros.ToString());
		builder.Append(", MapId = ");
		builder.Append(MapId.ToString());
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", Field = ");
		builder.Append(Field);
		builder.Append(", Look = ");
		builder.Append(Look);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MatchRecord? left, MatchRecord? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MatchRecord? left, MatchRecord? right)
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
		return (((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Lobby__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MatchName__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Round__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(StartsAtUtcMicros__BackingField)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(EndedUtcMicros__BackingField)) * -1521134295 + EqualityComparer<Guid?>.Default.GetHashCode(MapId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<MatchParticipant>>.Default.GetHashCode(_field)) * -1521134295 + EqualityComparer<PresentationDocument>.Default.GetHashCode(Look__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MatchRecord);
	}

	[CompilerGenerated]
	public bool Equals(MatchRecord? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<bool>.Default.Equals(Lobby__BackingField, other.Lobby__BackingField) && EqualityComparer<string>.Default.Equals(MatchName__BackingField, other.MatchName__BackingField) && EqualityComparer<int?>.Default.Equals(Round__BackingField, other.Round__BackingField) && EqualityComparer<long>.Default.Equals(StartsAtUtcMicros__BackingField, other.StartsAtUtcMicros__BackingField) && EqualityComparer<long?>.Default.Equals(EndedUtcMicros__BackingField, other.EndedUtcMicros__BackingField) && EqualityComparer<Guid?>.Default.Equals(MapId__BackingField, other.MapId__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<IReadOnlyList<MatchParticipant>>.Default.Equals(_field, other._field))
			{
				return EqualityComparer<PresentationDocument>.Default.Equals(Look__BackingField, other.Look__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MatchRecord(MatchRecord original)
	{
		GroupId__BackingField = original.GroupId__BackingField;
		RunId__BackingField = original.RunId__BackingField;
		Name__BackingField = original.Name__BackingField;
		Lobby__BackingField = original.Lobby__BackingField;
		MatchName__BackingField = original.MatchName__BackingField;
		Round__BackingField = original.Round__BackingField;
		StartsAtUtcMicros__BackingField = original.StartsAtUtcMicros__BackingField;
		EndedUtcMicros__BackingField = original.EndedUtcMicros__BackingField;
		MapId__BackingField = original.MapId__BackingField;
		Container__BackingField = original.Container__BackingField;
		_field = original._field;
		Look__BackingField = original.Look__BackingField;
	}

	public MatchRecord()
	{
		Look__BackingField = new PresentationDocument();
	}
}
