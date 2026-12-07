using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapArea : IEquatable<MapArea>
{
	[CompilerGenerated]
	private readonly double[] CentreKm__BackingField;

	[CompilerGenerated]
	private readonly double RadiusKm__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapArea);
		}
	}

	public double[] CentreKm
	{
		[CompilerGenerated]
		get
		{
			return CentreKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreKm__BackingField = value;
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

	public MapArea(double[] CentreKm, double RadiusKm)
	{
		this.CentreKm__BackingField = CentreKm;
		this.RadiusKm__BackingField = RadiusKm;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapArea");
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
		builder.Append("CentreKm = ");
		builder.Append(CentreKm);
		builder.Append(", RadiusKm = ");
		builder.Append(RadiusKm.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapArea? left, MapArea? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapArea? left, MapArea? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double[]>.Default.GetHashCode(CentreKm__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RadiusKm__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapArea);
	}

	[CompilerGenerated]
	public bool Equals(MapArea? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double[]>.Default.Equals(CentreKm__BackingField, other.CentreKm__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(RadiusKm__BackingField, other.RadiusKm__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapArea(MapArea original)
	{
		CentreKm__BackingField = original.CentreKm__BackingField;
		RadiusKm__BackingField = original.RadiusKm__BackingField;
	}
}
