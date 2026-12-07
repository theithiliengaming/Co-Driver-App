using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyRequest : IEquatable<RallyRequest>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly string? GroupId__BackingField;

	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string Type__BackingField;

	[CompilerGenerated]
	private readonly string? Note__BackingField;

	[CompilerGenerated]
	private readonly string? PlaceId__BackingField;

	[CompilerGenerated]
	private readonly string? Member__BackingField;

	[CompilerGenerated]
	private readonly string State__BackingField;

	private readonly IReadOnlyList<double>? _p;

	[CompilerGenerated]
	private readonly double? DistanceKm__BackingField;

	[CompilerGenerated]
	private readonly long RaisedUtcMicros__BackingField;

	private readonly IReadOnlyList<RequestEntry>? _history;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyRequest);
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

	public required string TeamId
	{
		[CompilerGenerated]
		get
		{
			return TeamId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TeamId__BackingField = value;
		}
	}

	public string? GroupId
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

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return Type__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Type__BackingField = value;
		}
	}

	public string? Note
	{
		[CompilerGenerated]
		get
		{
			return Note__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Note__BackingField = value;
		}
	}

	public string? PlaceId
	{
		[CompilerGenerated]
		get
		{
			return PlaceId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PlaceId__BackingField = value;
		}
	}

	public string? Member
	{
		[CompilerGenerated]
		get
		{
			return Member__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Member__BackingField = value;
		}
	}

	public string State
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

	public IReadOnlyList<double> P
	{
		get
		{
			return _p ?? Array.Empty<double>();
		}
		init
		{
			_p = value;
		}
	}

	public double? DistanceKm
	{
		[CompilerGenerated]
		get
		{
			return DistanceKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DistanceKm__BackingField = value;
		}
	}

	public long RaisedUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return RaisedUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RaisedUtcMicros__BackingField = value;
		}
	}

	public IReadOnlyList<RequestEntry> History
	{
		get
		{
			return _history ?? Array.Empty<RequestEntry>();
		}
		init
		{
			_history = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyRequest");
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
		builder.Append(", TeamId = ");
		builder.Append((object?)TeamId);
		builder.Append(", GroupId = ");
		builder.Append((object?)GroupId);
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", Type = ");
		builder.Append((object?)Type);
		builder.Append(", Note = ");
		builder.Append((object?)Note);
		builder.Append(", PlaceId = ");
		builder.Append((object?)PlaceId);
		builder.Append(", Member = ");
		builder.Append((object?)Member);
		builder.Append(", State = ");
		builder.Append((object?)State);
		builder.Append(", P = ");
		builder.Append(P);
		builder.Append(", DistanceKm = ");
		builder.Append(DistanceKm.ToString());
		builder.Append(", RaisedUtcMicros = ");
		builder.Append(RaisedUtcMicros.ToString());
		builder.Append(", History = ");
		builder.Append(History);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyRequest? left, RallyRequest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyRequest? left, RallyRequest? right)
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
		return ((((((((((((EqualityComparer<System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Note__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PlaceId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Member__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(State__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(_p)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(DistanceKm__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(RaisedUtcMicros__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RequestEntry>>.Default.GetHashCode(_history);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyRequest);
	}

	[CompilerGenerated]
	public bool Equals(RallyRequest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Type__BackingField, other.Type__BackingField) && EqualityComparer<string>.Default.Equals(Note__BackingField, other.Note__BackingField) && EqualityComparer<string>.Default.Equals(PlaceId__BackingField, other.PlaceId__BackingField) && EqualityComparer<string>.Default.Equals(Member__BackingField, other.Member__BackingField) && EqualityComparer<string>.Default.Equals(State__BackingField, other.State__BackingField) && EqualityComparer<IReadOnlyList<double>>.Default.Equals(_p, other._p) && EqualityComparer<double?>.Default.Equals(DistanceKm__BackingField, other.DistanceKm__BackingField) && EqualityComparer<long>.Default.Equals(RaisedUtcMicros__BackingField, other.RaisedUtcMicros__BackingField))
			{
				return EqualityComparer<IReadOnlyList<RequestEntry>>.Default.Equals(_history, other._history);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyRequest(RallyRequest original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		TeamId__BackingField = original.TeamId__BackingField;
		GroupId__BackingField = original.GroupId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		Type__BackingField = original.Type__BackingField;
		Note__BackingField = original.Note__BackingField;
		PlaceId__BackingField = original.PlaceId__BackingField;
		Member__BackingField = original.Member__BackingField;
		State__BackingField = original.State__BackingField;
		_p = original._p;
		DistanceKm__BackingField = original.DistanceKm__BackingField;
		RaisedUtcMicros__BackingField = original.RaisedUtcMicros__BackingField;
		_history = original._history;
	}

	public RallyRequest()
	{
		Type__BackingField = "";
		State__BackingField = "open";
	}
}
