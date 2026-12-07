using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyVehicle : IEquatable<RallyVehicle>
{
	[CompilerGenerated]
	private readonly string VehicleId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly bool Tracked__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyVehicle);
		}
	}

	public required string VehicleId
	{
		[CompilerGenerated]
		get
		{
			return VehicleId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			VehicleId__BackingField = value;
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyVehicle");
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
		builder.Append("VehicleId = ");
		builder.Append((object?)VehicleId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Tracked = ");
		builder.Append(Tracked.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyVehicle? left, RallyVehicle? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyVehicle? left, RallyVehicle? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(VehicleId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Tracked__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyVehicle);
	}

	[CompilerGenerated]
	public bool Equals(RallyVehicle? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(VehicleId__BackingField, other.VehicleId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(Tracked__BackingField, other.Tracked__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyVehicle(RallyVehicle original)
	{
		VehicleId__BackingField = original.VehicleId__BackingField;
		Name__BackingField = original.Name__BackingField;
		Tracked__BackingField = original.Tracked__BackingField;
	}

	public RallyVehicle()
	{
	}
}
