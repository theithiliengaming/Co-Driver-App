using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class ContainerEntry : IEquatable<ContainerEntry>
{
	[CompilerGenerated]
	private readonly string System__BackingField;

	[CompilerGenerated]
	private readonly string InternalName__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string Type__BackingField;

	[CompilerGenerated]
	private readonly double CentreX__BackingField;

	[CompilerGenerated]
	private readonly double CentreY__BackingField;

	[CompilerGenerated]
	private readonly double CentreZ__BackingField;

	[CompilerGenerated]
	private readonly double BodyRadius__BackingField;

	[CompilerGenerated]
	private readonly double OrbitalMarkerRadius__BackingField;

	[CompilerGenerated]
	private readonly double RotationSpeedHours__BackingField;

	[CompilerGenerated]
	private readonly double RotationAdjustmentDegrees__BackingField;

	[CompilerGenerated]
	private readonly string Classification__BackingField = "";

	[CompilerGenerated]
	private readonly int? RootId__BackingField;

	[CompilerGenerated]
	private readonly int? Id__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ContainerEntry);
		}
	}

	public required string System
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

	public double CentreX
	{
		[CompilerGenerated]
		get
		{
			return CentreX__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreX__BackingField = value;
		}
	}

	public double CentreY
	{
		[CompilerGenerated]
		get
		{
			return CentreY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreY__BackingField = value;
		}
	}

	public double CentreZ
	{
		[CompilerGenerated]
		get
		{
			return CentreZ__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreZ__BackingField = value;
		}
	}

	public double BodyRadius
	{
		[CompilerGenerated]
		get
		{
			return BodyRadius__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BodyRadius__BackingField = value;
		}
	}

	public double OrbitalMarkerRadius
	{
		[CompilerGenerated]
		get
		{
			return OrbitalMarkerRadius__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OrbitalMarkerRadius__BackingField = value;
		}
	}

	public double RotationSpeedHours
	{
		[CompilerGenerated]
		get
		{
			return RotationSpeedHours__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RotationSpeedHours__BackingField = value;
		}
	}

	public double RotationAdjustmentDegrees
	{
		[CompilerGenerated]
		get
		{
			return RotationAdjustmentDegrees__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RotationAdjustmentDegrees__BackingField = value;
		}
	}

	public double CentreKmX => CentreX / 1000.0;

	public double CentreKmY => CentreY / 1000.0;

	public double CentreKmZ => CentreZ / 1000.0;

	public double RadiusKm => BodyRadius / 1000.0;

	public double OrbitalMarkerRadiusKm => OrbitalMarkerRadius / 1000.0;

	public string Classification
	{
		[CompilerGenerated]
		get
		{
			return Classification__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Classification__BackingField = value;
		}
	}

	public int? RootId
	{
		[CompilerGenerated]
		get
		{
			return RootId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RootId__BackingField = value;
		}
	}

	public int? Id
	{
		[CompilerGenerated]
		get
		{
			return Id__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Id__BackingField = value;
		}
	}

	public string ZoneLabel => InternalName + " " + Name;

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ContainerEntry");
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
		builder.Append("System = ");
		builder.Append((object?)System);
		builder.Append(", InternalName = ");
		builder.Append((object?)InternalName);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Type = ");
		builder.Append((object?)Type);
		builder.Append(", CentreX = ");
		builder.Append(CentreX.ToString());
		builder.Append(", CentreY = ");
		builder.Append(CentreY.ToString());
		builder.Append(", CentreZ = ");
		builder.Append(CentreZ.ToString());
		builder.Append(", BodyRadius = ");
		builder.Append(BodyRadius.ToString());
		builder.Append(", OrbitalMarkerRadius = ");
		builder.Append(OrbitalMarkerRadius.ToString());
		builder.Append(", RotationSpeedHours = ");
		builder.Append(RotationSpeedHours.ToString());
		builder.Append(", RotationAdjustmentDegrees = ");
		builder.Append(RotationAdjustmentDegrees.ToString());
		builder.Append(", CentreKmX = ");
		builder.Append(CentreKmX.ToString());
		builder.Append(", CentreKmY = ");
		builder.Append(CentreKmY.ToString());
		builder.Append(", CentreKmZ = ");
		builder.Append(CentreKmZ.ToString());
		builder.Append(", RadiusKm = ");
		builder.Append(RadiusKm.ToString());
		builder.Append(", OrbitalMarkerRadiusKm = ");
		builder.Append(OrbitalMarkerRadiusKm.ToString());
		builder.Append(", Classification = ");
		builder.Append((object?)Classification);
		builder.Append(", RootId = ");
		builder.Append(RootId.ToString());
		builder.Append(", Id = ");
		builder.Append(Id.ToString());
		builder.Append(", ZoneLabel = ");
		builder.Append((object?)ZoneLabel);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ContainerEntry? left, ContainerEntry? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ContainerEntry? left, ContainerEntry? right)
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
		return (((((((((((((EqualityComparer<global::System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(System__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(InternalName__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CentreX__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CentreY__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CentreZ__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(BodyRadius__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(OrbitalMarkerRadius__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RotationSpeedHours__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RotationAdjustmentDegrees__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Classification__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(RootId__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Id__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ContainerEntry);
	}

	[CompilerGenerated]
	public bool Equals(ContainerEntry? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(System__BackingField, other.System__BackingField) && EqualityComparer<string>.Default.Equals(InternalName__BackingField, other.InternalName__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Type__BackingField, other.Type__BackingField) && EqualityComparer<double>.Default.Equals(CentreX__BackingField, other.CentreX__BackingField) && EqualityComparer<double>.Default.Equals(CentreY__BackingField, other.CentreY__BackingField) && EqualityComparer<double>.Default.Equals(CentreZ__BackingField, other.CentreZ__BackingField) && EqualityComparer<double>.Default.Equals(BodyRadius__BackingField, other.BodyRadius__BackingField) && EqualityComparer<double>.Default.Equals(OrbitalMarkerRadius__BackingField, other.OrbitalMarkerRadius__BackingField) && EqualityComparer<double>.Default.Equals(RotationSpeedHours__BackingField, other.RotationSpeedHours__BackingField) && EqualityComparer<double>.Default.Equals(RotationAdjustmentDegrees__BackingField, other.RotationAdjustmentDegrees__BackingField) && EqualityComparer<string>.Default.Equals(Classification__BackingField, other.Classification__BackingField) && EqualityComparer<int?>.Default.Equals(RootId__BackingField, other.RootId__BackingField))
			{
				return EqualityComparer<int?>.Default.Equals(Id__BackingField, other.Id__BackingField);
			}
			return false;
		}
		return true;
	}
}
