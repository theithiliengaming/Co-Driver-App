using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapGate : IEquatable<MapGate>
{
	[CompilerGenerated]
	private readonly double WidthM__BackingField;

	[CompilerGenerated]
	private readonly double HeightM__BackingField;

	[CompilerGenerated]
	private readonly double HeadingDeg__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapGate);
		}
	}

	public double WidthM
	{
		[CompilerGenerated]
		get
		{
			return WidthM__BackingField;
		}
		[CompilerGenerated]
		init
		{
			WidthM__BackingField = value;
		}
	}

	public double HeightM
	{
		[CompilerGenerated]
		get
		{
			return HeightM__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HeightM__BackingField = value;
		}
	}

	public double HeadingDeg
	{
		[CompilerGenerated]
		get
		{
			return HeadingDeg__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HeadingDeg__BackingField = value;
		}
	}

	public MapGate(double WidthM, double HeightM, double HeadingDeg)
	{
		this.WidthM__BackingField = WidthM;
		this.HeightM__BackingField = HeightM;
		this.HeadingDeg__BackingField = HeadingDeg;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapGate");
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
		builder.Append("WidthM = ");
		builder.Append(WidthM.ToString());
		builder.Append(", HeightM = ");
		builder.Append(HeightM.ToString());
		builder.Append(", HeadingDeg = ");
		builder.Append(HeadingDeg.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapGate? left, MapGate? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapGate? left, MapGate? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(WidthM__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(HeightM__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(HeadingDeg__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapGate);
	}

	[CompilerGenerated]
	public bool Equals(MapGate? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(WidthM__BackingField, other.WidthM__BackingField) && EqualityComparer<double>.Default.Equals(HeightM__BackingField, other.HeightM__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(HeadingDeg__BackingField, other.HeadingDeg__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapGate(MapGate original)
	{
		WidthM__BackingField = original.WidthM__BackingField;
		HeightM__BackingField = original.HeightM__BackingField;
		HeadingDeg__BackingField = original.HeadingDeg__BackingField;
	}
}
