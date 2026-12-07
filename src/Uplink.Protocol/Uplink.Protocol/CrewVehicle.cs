using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CrewVehicle : IEquatable<CrewVehicle>
{
	[CompilerGenerated]
	private readonly string VehicleId__BackingField;

	private readonly IReadOnlyList<string>? _aboard;

	[CompilerGenerated]
	private readonly string? Driver__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CrewVehicle);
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

	public IReadOnlyList<string> Aboard
	{
		get
		{
			return _aboard ?? Array.Empty<string>();
		}
		init
		{
			_aboard = value;
		}
	}

	public string? Driver
	{
		[CompilerGenerated]
		get
		{
			return Driver__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Driver__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CrewVehicle");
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
		builder.Append(", Aboard = ");
		builder.Append(Aboard);
		builder.Append(", Driver = ");
		builder.Append((object?)Driver);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CrewVehicle? left, CrewVehicle? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CrewVehicle? left, CrewVehicle? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(VehicleId__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_aboard)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Driver__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CrewVehicle);
	}

	[CompilerGenerated]
	public bool Equals(CrewVehicle? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(VehicleId__BackingField, other.VehicleId__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_aboard, other._aboard))
			{
				return EqualityComparer<string>.Default.Equals(Driver__BackingField, other.Driver__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CrewVehicle(CrewVehicle original)
	{
		VehicleId__BackingField = original.VehicleId__BackingField;
		_aboard = original._aboard;
		Driver__BackingField = original.Driver__BackingField;
	}

	public CrewVehicle()
	{
	}
}
