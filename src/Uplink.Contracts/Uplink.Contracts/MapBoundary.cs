using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapBoundary : IEquatable<MapBoundary>
{
	[CompilerGenerated]
	private readonly string Type__BackingField;

	[CompilerGenerated]
	private readonly double RadiusKm__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapBoundary);
		}
	}

	public string Type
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

	public MapBoundary(string Type, double RadiusKm)
	{
		this.Type__BackingField = Type;
		this.RadiusKm__BackingField = RadiusKm;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapBoundary");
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
		builder.Append("Type = ");
		builder.Append((object?)Type);
		builder.Append(", RadiusKm = ");
		builder.Append(RadiusKm.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapBoundary? left, MapBoundary? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapBoundary? left, MapBoundary? right)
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
		return (EqualityComparer<System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RadiusKm__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapBoundary);
	}

	[CompilerGenerated]
	public bool Equals(MapBoundary? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Type__BackingField, other.Type__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(RadiusKm__BackingField, other.RadiusKm__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapBoundary(MapBoundary original)
	{
		Type__BackingField = original.Type__BackingField;
		RadiusKm__BackingField = original.RadiusKm__BackingField;
	}
}
