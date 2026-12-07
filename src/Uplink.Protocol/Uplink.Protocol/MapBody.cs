using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MapBody : IEquatable<MapBody>
{
	[CompilerGenerated]
	private readonly string InternalName__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string Type__BackingField;

	[CompilerGenerated]
	private readonly string? System__BackingField;

	[CompilerGenerated]
	private readonly double CentreKmX__BackingField;

	[CompilerGenerated]
	private readonly double CentreKmY__BackingField;

	[CompilerGenerated]
	private readonly double CentreKmZ__BackingField;

	[CompilerGenerated]
	private readonly double RadiusKm__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapBody);
		}
	}

	public required string InternalName
	{
		[CompilerGenerated]
		get
		{
			return InternalName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			InternalName__BackingField = value;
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

	public required string Type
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

	public string? System
	{
		[CompilerGenerated]
		get
		{
			return System__BackingField;
		}
		[CompilerGenerated]
		init
		{
			System__BackingField = value;
		}
	}

	public double CentreKmX
	{
		[CompilerGenerated]
		get
		{
			return CentreKmX__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreKmX__BackingField = value;
		}
	}

	public double CentreKmY
	{
		[CompilerGenerated]
		get
		{
			return CentreKmY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreKmY__BackingField = value;
		}
	}

	public double CentreKmZ
	{
		[CompilerGenerated]
		get
		{
			return CentreKmZ__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreKmZ__BackingField = value;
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
		stringBuilder.Append("MapBody");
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
		builder.Append("InternalName = ");
		builder.Append((object?)InternalName);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Type = ");
		builder.Append((object?)Type);
		builder.Append(", System = ");
		builder.Append((object?)System);
		builder.Append(", CentreKmX = ");
		builder.Append(CentreKmX.ToString());
		builder.Append(", CentreKmY = ");
		builder.Append(CentreKmY.ToString());
		builder.Append(", CentreKmZ = ");
		builder.Append(CentreKmZ.ToString());
		builder.Append(", RadiusKm = ");
		builder.Append(RadiusKm.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapBody? left, MapBody? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapBody? left, MapBody? right)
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
		return (((((((EqualityComparer<global::System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(InternalName__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(System__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CentreKmX__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CentreKmY__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CentreKmZ__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RadiusKm__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapBody);
	}

	[CompilerGenerated]
	public bool Equals(MapBody? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(InternalName__BackingField, other.InternalName__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Type__BackingField, other.Type__BackingField) && EqualityComparer<string>.Default.Equals(System__BackingField, other.System__BackingField) && EqualityComparer<double>.Default.Equals(CentreKmX__BackingField, other.CentreKmX__BackingField) && EqualityComparer<double>.Default.Equals(CentreKmY__BackingField, other.CentreKmY__BackingField) && EqualityComparer<double>.Default.Equals(CentreKmZ__BackingField, other.CentreKmZ__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(RadiusKm__BackingField, other.RadiusKm__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MapBody(MapBody original)
	{
		InternalName__BackingField = original.InternalName__BackingField;
		Name__BackingField = original.Name__BackingField;
		Type__BackingField = original.Type__BackingField;
		System__BackingField = original.System__BackingField;
		CentreKmX__BackingField = original.CentreKmX__BackingField;
		CentreKmY__BackingField = original.CentreKmY__BackingField;
		CentreKmZ__BackingField = original.CentreKmZ__BackingField;
		RadiusKm__BackingField = original.RadiusKm__BackingField;
	}

	public MapBody()
	{
	}
}
