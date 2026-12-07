using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyBrief : IEquatable<RallyBrief>
{
	[CompilerGenerated]
	private readonly string RaceId__BackingField;

	[CompilerGenerated]
	private readonly long Revision__BackingField;

	[CompilerGenerated]
	private readonly string Race__BackingField;

	[CompilerGenerated]
	private readonly RallyBriefTeam? Team__BackingField;

	[CompilerGenerated]
	private readonly string Role__BackingField;

	[CompilerGenerated]
	private readonly RallyBriefGroup? Group__BackingField;

	private readonly IReadOnlyList<RallyVehicle>? _vehicles;

	[CompilerGenerated]
	private readonly RadarSettings Radar__BackingField;

	private readonly IReadOnlyList<RallyRequestType>? _requestTypes;

	private readonly IReadOnlyList<RallyBriefPlace>? _places;

	private readonly IReadOnlyList<RallyBriefArea>? _hiddenAreas;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyBrief);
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

	public string Race
	{
		[CompilerGenerated]
		get
		{
			return Race__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Race__BackingField = value;
		}
	}

	public RallyBriefTeam? Team
	{
		[CompilerGenerated]
		get
		{
			return Team__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Team__BackingField = value;
		}
	}

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return Role__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Role__BackingField = value;
		}
	}

	public RallyBriefGroup? Group
	{
		[CompilerGenerated]
		get
		{
			return Group__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Group__BackingField = value;
		}
	}

	public IReadOnlyList<RallyVehicle> Vehicles
	{
		get
		{
			return _vehicles ?? Array.Empty<RallyVehicle>();
		}
		init
		{
			_vehicles = value;
		}
	}

	public RadarSettings Radar
	{
		[CompilerGenerated]
		get
		{
			return Radar__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Radar__BackingField = value;
		}
	}

	public IReadOnlyList<RallyBriefPlace> Places
	{
		get
		{
			return _places ?? Array.Empty<RallyBriefPlace>();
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

	public IReadOnlyList<RallyBriefArea> HiddenAreas
	{
		get
		{
			return _hiddenAreas ?? Array.Empty<RallyBriefArea>();
		}
		init
		{
			_hiddenAreas = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyBrief");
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
		builder.Append(", Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", Race = ");
		builder.Append((object?)Race);
		builder.Append(", Team = ");
		builder.Append(Team);
		builder.Append(", Role = ");
		builder.Append((object?)Role);
		builder.Append(", Group = ");
		builder.Append(Group);
		builder.Append(", Vehicles = ");
		builder.Append(Vehicles);
		builder.Append(", Radar = ");
		builder.Append(Radar);
		builder.Append(", Places = ");
		builder.Append(Places);
		builder.Append(", RequestTypes = ");
		builder.Append(RequestTypes);
		builder.Append(", HiddenAreas = ");
		builder.Append(HiddenAreas);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyBrief? left, RallyBrief? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyBrief? left, RallyBrief? right)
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
		return ((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RaceId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Race__BackingField)) * -1521134295 + EqualityComparer<RallyBriefTeam>.Default.GetHashCode(Team__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Role__BackingField)) * -1521134295 + EqualityComparer<RallyBriefGroup>.Default.GetHashCode(Group__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyVehicle>>.Default.GetHashCode(_vehicles)) * -1521134295 + EqualityComparer<RadarSettings>.Default.GetHashCode(Radar__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyRequestType>>.Default.GetHashCode(_requestTypes)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyBriefPlace>>.Default.GetHashCode(_places)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyBriefArea>>.Default.GetHashCode(_hiddenAreas);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyBrief);
	}

	[CompilerGenerated]
	public bool Equals(RallyBrief? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RaceId__BackingField, other.RaceId__BackingField) && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<string>.Default.Equals(Race__BackingField, other.Race__BackingField) && EqualityComparer<RallyBriefTeam>.Default.Equals(Team__BackingField, other.Team__BackingField) && EqualityComparer<string>.Default.Equals(Role__BackingField, other.Role__BackingField) && EqualityComparer<RallyBriefGroup>.Default.Equals(Group__BackingField, other.Group__BackingField) && EqualityComparer<IReadOnlyList<RallyVehicle>>.Default.Equals(_vehicles, other._vehicles) && EqualityComparer<RadarSettings>.Default.Equals(Radar__BackingField, other.Radar__BackingField) && EqualityComparer<IReadOnlyList<RallyRequestType>>.Default.Equals(_requestTypes, other._requestTypes) && EqualityComparer<IReadOnlyList<RallyBriefPlace>>.Default.Equals(_places, other._places))
			{
				return EqualityComparer<IReadOnlyList<RallyBriefArea>>.Default.Equals(_hiddenAreas, other._hiddenAreas);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyBrief(RallyBrief original)
	{
		RaceId__BackingField = original.RaceId__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		Race__BackingField = original.Race__BackingField;
		Team__BackingField = original.Team__BackingField;
		Role__BackingField = original.Role__BackingField;
		Group__BackingField = original.Group__BackingField;
		_vehicles = original._vehicles;
		Radar__BackingField = original.Radar__BackingField;
		_requestTypes = original._requestTypes;
		_places = original._places;
		_hiddenAreas = original._hiddenAreas;
	}

	public RallyBrief()
	{
		Race__BackingField = "";
		Role__BackingField = "";
		Radar__BackingField = new RadarSettings();
	}
}
