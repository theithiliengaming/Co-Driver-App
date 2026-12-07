using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class TeamCrew : IEquatable<TeamCrew>
{
	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly long Revision__BackingField;

	[CompilerGenerated]
	private readonly TeamReadiness? Ready__BackingField;

	[CompilerGenerated]
	private readonly TeamStatus? Status__BackingField;

	private readonly IReadOnlyList<CrewVehicle>? _vehicles;

	[CompilerGenerated]
	private readonly TrackedVehicle? Tracked__BackingField;

	private readonly IReadOnlyList<CrewPerson>? _people;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(TeamCrew);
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

	public TeamReadiness? Ready
	{
		[CompilerGenerated]
		get
		{
			return Ready__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Ready__BackingField = value;
		}
	}

	public TeamStatus? Status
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

	public IReadOnlyList<CrewVehicle> Vehicles
	{
		get
		{
			return _vehicles ?? Array.Empty<CrewVehicle>();
		}
		init
		{
			_vehicles = value;
		}
	}

	public TrackedVehicle? Tracked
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

	public IReadOnlyList<CrewPerson> People
	{
		get
		{
			return _people ?? Array.Empty<CrewPerson>();
		}
		init
		{
			_people = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamCrew");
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
		builder.Append(", Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", Ready = ");
		builder.Append(Ready);
		builder.Append(", Status = ");
		builder.Append(Status);
		builder.Append(", Vehicles = ");
		builder.Append(Vehicles);
		builder.Append(", Tracked = ");
		builder.Append(Tracked);
		builder.Append(", People = ");
		builder.Append(People);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TeamCrew? left, TeamCrew? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TeamCrew? left, TeamCrew? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<TeamReadiness>.Default.GetHashCode(Ready__BackingField)) * -1521134295 + EqualityComparer<TeamStatus>.Default.GetHashCode(Status__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<CrewVehicle>>.Default.GetHashCode(_vehicles)) * -1521134295 + EqualityComparer<TrackedVehicle>.Default.GetHashCode(Tracked__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<CrewPerson>>.Default.GetHashCode(_people);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TeamCrew);
	}

	[CompilerGenerated]
	public bool Equals(TeamCrew? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<TeamReadiness>.Default.Equals(Ready__BackingField, other.Ready__BackingField) && EqualityComparer<TeamStatus>.Default.Equals(Status__BackingField, other.Status__BackingField) && EqualityComparer<IReadOnlyList<CrewVehicle>>.Default.Equals(_vehicles, other._vehicles) && EqualityComparer<TrackedVehicle>.Default.Equals(Tracked__BackingField, other.Tracked__BackingField))
			{
				return EqualityComparer<IReadOnlyList<CrewPerson>>.Default.Equals(_people, other._people);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private TeamCrew(TeamCrew original)
	{
		TeamId__BackingField = original.TeamId__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		Ready__BackingField = original.Ready__BackingField;
		Status__BackingField = original.Status__BackingField;
		_vehicles = original._vehicles;
		Tracked__BackingField = original.Tracked__BackingField;
		_people = original._people;
	}

	public TeamCrew()
	{
	}
}
