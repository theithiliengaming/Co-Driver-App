using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class TeamStanding : IEquatable<TeamStanding>
{
	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly string? GroupId__BackingField;

	[CompilerGenerated]
	private readonly string? Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? Handle__BackingField;

	private readonly IReadOnlyList<double>? _p;

	[CompilerGenerated]
	private readonly long? PositionUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly double? DistanceKm__BackingField;

	[CompilerGenerated]
	private readonly double? OffCourseKm__BackingField;

	[CompilerGenerated]
	private readonly string? LastPlace__BackingField;

	[CompilerGenerated]
	private readonly string? Status__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(TeamStanding);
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

	public string? Uuid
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

	public string? Handle
	{
		[CompilerGenerated]
		get
		{
			return Handle__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Handle__BackingField = value;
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

	public long? PositionUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return PositionUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PositionUtcMicros__BackingField = value;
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

	public double? OffCourseKm
	{
		[CompilerGenerated]
		get
		{
			return OffCourseKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OffCourseKm__BackingField = value;
		}
	}

	public string? LastPlace
	{
		[CompilerGenerated]
		get
		{
			return LastPlace__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LastPlace__BackingField = value;
		}
	}

	public string? Status
	{
		[CompilerGenerated]
		get
		{
			return Status__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Status__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamStanding");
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
		builder.Append("TeamId = ");
		builder.Append((object?)TeamId);
		builder.Append(", GroupId = ");
		builder.Append((object?)GroupId);
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", Handle = ");
		builder.Append((object?)Handle);
		builder.Append(", P = ");
		builder.Append(P);
		builder.Append(", PositionUtcMicros = ");
		builder.Append(PositionUtcMicros.ToString());
		builder.Append(", DistanceKm = ");
		builder.Append(DistanceKm.ToString());
		builder.Append(", OffCourseKm = ");
		builder.Append(OffCourseKm.ToString());
		builder.Append(", LastPlace = ");
		builder.Append((object?)LastPlace);
		builder.Append(", Status = ");
		builder.Append((object?)Status);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TeamStanding? left, TeamStanding? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TeamStanding? left, TeamStanding? right)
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
		return (((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Handle__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(_p)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(PositionUtcMicros__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(DistanceKm__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(OffCourseKm__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LastPlace__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Status__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TeamStanding);
	}

	[CompilerGenerated]
	public bool Equals(TeamStanding? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Handle__BackingField, other.Handle__BackingField) && EqualityComparer<IReadOnlyList<double>>.Default.Equals(_p, other._p) && EqualityComparer<long?>.Default.Equals(PositionUtcMicros__BackingField, other.PositionUtcMicros__BackingField) && EqualityComparer<double?>.Default.Equals(DistanceKm__BackingField, other.DistanceKm__BackingField) && EqualityComparer<double?>.Default.Equals(OffCourseKm__BackingField, other.OffCourseKm__BackingField) && EqualityComparer<string>.Default.Equals(LastPlace__BackingField, other.LastPlace__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Status__BackingField, other.Status__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private TeamStanding(TeamStanding original)
	{
		TeamId__BackingField = original.TeamId__BackingField;
		GroupId__BackingField = original.GroupId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		Handle__BackingField = original.Handle__BackingField;
		_p = original._p;
		PositionUtcMicros__BackingField = original.PositionUtcMicros__BackingField;
		DistanceKm__BackingField = original.DistanceKm__BackingField;
		OffCourseKm__BackingField = original.OffCourseKm__BackingField;
		LastPlace__BackingField = original.LastPlace__BackingField;
		Status__BackingField = original.Status__BackingField;
	}

	public TeamStanding()
	{
	}
}
