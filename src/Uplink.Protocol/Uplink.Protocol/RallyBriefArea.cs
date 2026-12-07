using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyBriefArea : IEquatable<RallyBriefArea>
{
	[CompilerGenerated]
	private readonly int Order__BackingField;

	private readonly IReadOnlyList<double>? _centre;

	[CompilerGenerated]
	private readonly double RadiusKm__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyBriefArea);
		}
	}

	public int Order
	{
		[CompilerGenerated]
		get
		{
			return Order__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Order__BackingField = value;
		}
	}

	public IReadOnlyList<double> CentreKm
	{
		get
		{
			return _centre ?? Array.Empty<double>();
		}
		init
		{
			_centre = value;
		}
	}

	public double RadiusKm
	{
		[CompilerGenerated]
		get
		{
			return RadiusKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RadiusKm__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyBriefArea");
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
		builder.Append("Order = ");
		builder.Append(Order.ToString());
		builder.Append(", CentreKm = ");
		builder.Append(CentreKm);
		builder.Append(", RadiusKm = ");
		builder.Append(RadiusKm.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyBriefArea? left, RallyBriefArea? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyBriefArea? left, RallyBriefArea? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Order__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(_centre)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RadiusKm__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyBriefArea);
	}

	[CompilerGenerated]
	public bool Equals(RallyBriefArea? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(Order__BackingField, other.Order__BackingField) && EqualityComparer<IReadOnlyList<double>>.Default.Equals(_centre, other._centre))
			{
				return EqualityComparer<double>.Default.Equals(RadiusKm__BackingField, other.RadiusKm__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RallyBriefArea(RallyBriefArea original)
	{
		Order__BackingField = original.Order__BackingField;
		_centre = original._centre;
		RadiusKm__BackingField = original.RadiusKm__BackingField;
	}

	public RallyBriefArea()
	{
	}
}
