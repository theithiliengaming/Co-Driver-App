using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyTeam : IEquatable<RallyTeam>
{
	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string GroupId__BackingField;

	[CompilerGenerated]
	private readonly string? Division__BackingField;

	[CompilerGenerated]
	private readonly string? Tracked__BackingField;

	[CompilerGenerated]
	private readonly string? State__BackingField;

	private readonly IReadOnlyList<RallyPerson>? _persons;

	private readonly IReadOnlyList<RallyVehicle>? _vehicles;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyTeam);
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

	public string? Division
	{
		[CompilerGenerated]
		get
		{
			return Division__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Division__BackingField = value;
		}
	}

	public string? Tracked
	{
		[CompilerGenerated]
		get
		{
			return Tracked__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Tracked__BackingField = value;
		}
	}

	public string? State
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

	public IReadOnlyList<RallyPerson> Persons
	{
		get
		{
			return _persons ?? Array.Empty<RallyPerson>();
		}
		init
		{
			_persons = value;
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyTeam");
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
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", GroupId = ");
		builder.Append((object?)GroupId);
		builder.Append(", Division = ");
		builder.Append((object?)Division);
		builder.Append(", Tracked = ");
		builder.Append((object?)Tracked);
		builder.Append(", State = ");
		builder.Append((object?)State);
		builder.Append(", Persons = ");
		builder.Append(Persons);
		builder.Append(", Vehicles = ");
		builder.Append(Vehicles);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyTeam? left, RallyTeam? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyTeam? left, RallyTeam? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GroupId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Division__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Tracked__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(State__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyPerson>>.Default.GetHashCode(_persons)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyVehicle>>.Default.GetHashCode(_vehicles);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyTeam);
	}

	[CompilerGenerated]
	public bool Equals(RallyTeam? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(GroupId__BackingField, other.GroupId__BackingField) && EqualityComparer<string>.Default.Equals(Division__BackingField, other.Division__BackingField) && EqualityComparer<string>.Default.Equals(Tracked__BackingField, other.Tracked__BackingField) && EqualityComparer<string>.Default.Equals(State__BackingField, other.State__BackingField) && EqualityComparer<IReadOnlyList<RallyPerson>>.Default.Equals(_persons, other._persons))
			{
				return EqualityComparer<IReadOnlyList<RallyVehicle>>.Default.Equals(_vehicles, other._vehicles);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyTeam(RallyTeam original)
	{
		TeamId__BackingField = original.TeamId__BackingField;
		Name__BackingField = original.Name__BackingField;
		GroupId__BackingField = original.GroupId__BackingField;
		Division__BackingField = original.Division__BackingField;
		Tracked__BackingField = original.Tracked__BackingField;
		State__BackingField = original.State__BackingField;
		_persons = original._persons;
		_vehicles = original._vehicles;
	}

	public RallyTeam()
	{
	}
}
