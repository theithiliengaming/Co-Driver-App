using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class RadarRow(string Team, string What, string Distance) : IEquatable<RadarRow>
{
	[CompilerGenerated]
	private readonly string Team__BackingField = Team;

	[CompilerGenerated]
	private readonly string What__BackingField = What;

	[CompilerGenerated]
	private readonly string Distance__BackingField = Distance;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RadarRow);
		}
	}

	public string Team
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

	public string What
	{
		[CompilerGenerated]
		get
		{
			return What__BackingField;
		}
		[CompilerGenerated]
		init
		{
			What__BackingField = value;
		}
	}

	public string Distance
	{
		[CompilerGenerated]
		get
		{
			return Distance__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Distance__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RadarRow");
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
		builder.Append("Team = ");
		builder.Append((object?)Team);
		builder.Append(", What = ");
		builder.Append((object?)What);
		builder.Append(", Distance = ");
		builder.Append((object?)Distance);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RadarRow? left, RadarRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RadarRow? left, RadarRow? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Team__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(What__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Distance__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RadarRow);
	}

	[CompilerGenerated]
	public bool Equals(RadarRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Team__BackingField, other.Team__BackingField) && EqualityComparer<string>.Default.Equals(What__BackingField, other.What__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Distance__BackingField, other.Distance__BackingField);
			}
			return false;
		}
		return true;
	}
}
