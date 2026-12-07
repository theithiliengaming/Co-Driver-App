using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapGrid : IEquatable<MapGrid>
{
	[CompilerGenerated]
	private readonly double[] NormalLocal__BackingField;

	[CompilerGenerated]
	private readonly double[] ThroughKm__BackingField;

	[CompilerGenerated]
	private readonly double StepKm__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapGrid);
		}
	}

	public double[] NormalLocal
	{
		[CompilerGenerated]
		get
		{
			return NormalLocal__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NormalLocal__BackingField = value;
		}
	}

	public double[] ThroughKm
	{
		[CompilerGenerated]
		get
		{
			return ThroughKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ThroughKm__BackingField = value;
		}
	}

	public double StepKm
	{
		[CompilerGenerated]
		get
		{
			return StepKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StepKm__BackingField = value;
		}
	}

	public MapGrid(double[] NormalLocal, double[] ThroughKm, double StepKm)
	{
		this.NormalLocal__BackingField = NormalLocal;
		this.ThroughKm__BackingField = ThroughKm;
		this.StepKm__BackingField = StepKm;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapGrid");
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
		builder.Append("NormalLocal = ");
		builder.Append(NormalLocal);
		builder.Append(", ThroughKm = ");
		builder.Append(ThroughKm);
		builder.Append(", StepKm = ");
		builder.Append(StepKm.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapGrid? left, MapGrid? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapGrid? left, MapGrid? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double[]>.Default.GetHashCode(NormalLocal__BackingField)) * -1521134295 + EqualityComparer<double[]>.Default.GetHashCode(ThroughKm__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(StepKm__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapGrid);
	}

	[CompilerGenerated]
	public bool Equals(MapGrid? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double[]>.Default.Equals(NormalLocal__BackingField, other.NormalLocal__BackingField) && EqualityComparer<double[]>.Default.Equals(ThroughKm__BackingField, other.ThroughKm__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(StepKm__BackingField, other.StepKm__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapGrid(MapGrid original)
	{
		NormalLocal__BackingField = original.NormalLocal__BackingField;
		ThroughKm__BackingField = original.ThroughKm__BackingField;
		StepKm__BackingField = original.StepKm__BackingField;
	}
}
