using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class TrackedVehicle : IEquatable<TrackedVehicle>
{
	[CompilerGenerated]
	private readonly string VehicleId__BackingField;

	[CompilerGenerated]
	private readonly string? Uuid__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(TrackedVehicle);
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

	public string? Uuid
	{
		[CompilerGenerated]
		get
		{
			return Uuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Uuid__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TrackedVehicle");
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
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TrackedVehicle? left, TrackedVehicle? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TrackedVehicle? left, TrackedVehicle? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(VehicleId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TrackedVehicle);
	}

	[CompilerGenerated]
	public bool Equals(TrackedVehicle? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(VehicleId__BackingField, other.VehicleId__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private TrackedVehicle(TrackedVehicle original)
	{
		VehicleId__BackingField = original.VehicleId__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
	}

	public TrackedVehicle()
	{
	}
}
