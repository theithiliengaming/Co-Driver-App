using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class CrewVehicleRow(string Name, bool Tracked, IReadOnlyList<CrewPersonRow> People) : IEquatable<CrewVehicleRow>
{
	[CompilerGenerated]
	private readonly string Name__BackingField = Name;

	[CompilerGenerated]
	private readonly bool Tracked__BackingField = Tracked;

	[CompilerGenerated]
	private readonly IReadOnlyList<CrewPersonRow> People__BackingField = People;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CrewVehicleRow);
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

	public bool Tracked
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

	public IReadOnlyList<CrewPersonRow> People
	{
		[CompilerGenerated]
		get
		{
			return People__BackingField;
		}
		[CompilerGenerated]
		init
		{
			People__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CrewVehicleRow");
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
		builder.Append("Name = ");
		builder.Append((object?)Name);
		builder.Append(", Tracked = ");
		builder.Append(Tracked.ToString());
		builder.Append(", People = ");
		builder.Append(People);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CrewVehicleRow? left, CrewVehicleRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CrewVehicleRow? left, CrewVehicleRow? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Tracked__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<CrewPersonRow>>.Default.GetHashCode(People__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CrewVehicleRow);
	}

	[CompilerGenerated]
	public bool Equals(CrewVehicleRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<bool>.Default.Equals(Tracked__BackingField, other.Tracked__BackingField))
			{
				return EqualityComparer<IReadOnlyList<CrewPersonRow>>.Default.Equals(People__BackingField, other.People__BackingField);
			}
			return false;
		}
		return true;
	}
}
