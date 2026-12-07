using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyRace : IEquatable<RallyRace>
{
	[CompilerGenerated]
	private readonly string RaceId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly long Revision__BackingField;

	[CompilerGenerated]
	private readonly Guid? MapId__BackingField;

	private readonly IReadOnlyList<string>? _course;

	private readonly IReadOnlyList<CoursePlace>? _places;

	private readonly IReadOnlyList<RallyRequestType>? _requestTypes;

	[CompilerGenerated]
	private readonly RallySettings Settings__BackingField;

	private readonly IReadOnlyList<RallyGroup>? _groups;

	private readonly IReadOnlyList<RallyTeam>? _teams;

	private readonly IReadOnlyList<RallyStaff>? _staff;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyRace);
		}
	}

	public required string RaceId
	{
		[CompilerGenerated]
		get
		{
			return RaceId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RaceId__BackingField = value;
		}
	}

	public string Name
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

	public long Revision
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

	public IReadOnlyList<string> Course
	{
		get
		{
			return _course ?? Array.Empty<string>();
		}
		init
		{
			_course = value;
		}
	}

	public IReadOnlyList<CoursePlace> Places
	{
		get
		{
			return _places ?? Array.Empty<CoursePlace>();
		}
		init
		{
			_places = value;
		}
	}

	public IReadOnlyList<RallyRequestType> RequestTypes
	{
		get
		{
			return _requestTypes ?? Array.Empty<RallyRequestType>();
		}
		init
		{
			_requestTypes = value;
		}
	}

	public RallySettings Settings
	{
		[CompilerGenerated]
		get
		{
			return Settings__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Settings__BackingField = value;
		}
	}

	public IReadOnlyList<RallyGroup> Groups
	{
		get
		{
			return _groups ?? Array.Empty<RallyGroup>();
		}
		init
		{
			_groups = value;
		}
	}

	public IReadOnlyList<RallyTeam> Teams
	{
		get
		{
			return _teams ?? Array.Empty<RallyTeam>();
		}
		init
		{
			_teams = value;
		}
	}

	public IReadOnlyList<RallyStaff> Staff
	{
		get
		{
			return _staff ?? Array.Empty<RallyStaff>();
		}
		init
		{
			_staff = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyRace");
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
		builder.Append("RaceId = ");
		builder.Append((object?)RaceId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", MapId = ");
		builder.Append(MapId.ToString());
		builder.Append(", Course = ");
		builder.Append(Course);
		builder.Append(", Places = ");
		builder.Append(Places);
		builder.Append(", RequestTypes = ");
		builder.Append(RequestTypes);
		builder.Append(", Settings = ");
		builder.Append(Settings);
		builder.Append(", Groups = ");
		builder.Append(Groups);
		builder.Append(", Teams = ");
		builder.Append(Teams);
		builder.Append(", Staff = ");
		builder.Append(Staff);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyRace? left, RallyRace? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyRace? left, RallyRace? right)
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
		return ((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RaceId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<Guid?>.Default.GetHashCode(MapId__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_course)) * -1521134295 + EqualityComparer<IReadOnlyList<CoursePlace>>.Default.GetHashCode(_places)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyRequestType>>.Default.GetHashCode(_requestTypes)) * -1521134295 + EqualityComparer<RallySettings>.Default.GetHashCode(Settings__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyGroup>>.Default.GetHashCode(_groups)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyTeam>>.Default.GetHashCode(_teams)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyStaff>>.Default.GetHashCode(_staff);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyRace);
	}

	[CompilerGenerated]
	public bool Equals(RallyRace? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RaceId__BackingField, other.RaceId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<Guid?>.Default.Equals(MapId__BackingField, other.MapId__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_course, other._course) && EqualityComparer<IReadOnlyList<CoursePlace>>.Default.Equals(_places, other._places) && EqualityComparer<IReadOnlyList<RallyRequestType>>.Default.Equals(_requestTypes, other._requestTypes) && EqualityComparer<RallySettings>.Default.Equals(Settings__BackingField, other.Settings__BackingField) && EqualityComparer<IReadOnlyList<RallyGroup>>.Default.Equals(_groups, other._groups) && EqualityComparer<IReadOnlyList<RallyTeam>>.Default.Equals(_teams, other._teams))
			{
				return EqualityComparer<IReadOnlyList<RallyStaff>>.Default.Equals(_staff, other._staff);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyRace(RallyRace original)
	{
		RaceId__BackingField = original.RaceId__BackingField;
		Name__BackingField = original.Name__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		MapId__BackingField = original.MapId__BackingField;
		_course = original._course;
		_places = original._places;
		_requestTypes = original._requestTypes;
		Settings__BackingField = original.Settings__BackingField;
		_groups = original._groups;
		_teams = original._teams;
		_staff = original._staff;
	}

	public RallyRace()
	{
		Name__BackingField = "";
		Settings__BackingField = new RallySettings();
	}
}
