using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapModel : IEquatable<MapModel>
{
	[CompilerGenerated]
	private readonly string File__BackingField;

	[CompilerGenerated]
	private readonly string[] Meshes__BackingField;

	[CompilerGenerated]
	private readonly double[] PositionKm__BackingField;

	[CompilerGenerated]
	private readonly double ScaleKmPerUnit__BackingField;

	[CompilerGenerated]
	private readonly double[] ModelUpToLocal__BackingField;

	[CompilerGenerated]
	private readonly double SpinDeg__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapModel);
		}
	}

	public string File
	{
		[CompilerGenerated]
		get
		{
			return File__BackingField;
		}
		[CompilerGenerated]
		init
		{
			File__BackingField = value;
		}
	}

	public string[] Meshes
	{
		[CompilerGenerated]
		get
		{
			return Meshes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Meshes__BackingField = value;
		}
	}

	public double[] PositionKm
	{
		[CompilerGenerated]
		get
		{
			return PositionKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PositionKm__BackingField = value;
		}
	}

	public double ScaleKmPerUnit
	{
		[CompilerGenerated]
		get
		{
			return ScaleKmPerUnit__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ScaleKmPerUnit__BackingField = value;
		}
	}

	public double[] ModelUpToLocal
	{
		[CompilerGenerated]
		get
		{
			return ModelUpToLocal__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ModelUpToLocal__BackingField = value;
		}
	}

	public double SpinDeg
	{
		[CompilerGenerated]
		get
		{
			return SpinDeg__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SpinDeg__BackingField = value;
		}
	}

	public MapModel(string File, string[] Meshes, double[] PositionKm, double ScaleKmPerUnit, double[] ModelUpToLocal, double SpinDeg)
	{
		this.File__BackingField = File;
		this.Meshes__BackingField = Meshes;
		this.PositionKm__BackingField = PositionKm;
		this.ScaleKmPerUnit__BackingField = ScaleKmPerUnit;
		this.ModelUpToLocal__BackingField = ModelUpToLocal;
		this.SpinDeg__BackingField = SpinDeg;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapModel");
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
		builder.Append("File = ");
		builder.Append((object?)File);
		builder.Append(", Meshes = ");
		builder.Append(Meshes);
		builder.Append(", PositionKm = ");
		builder.Append(PositionKm);
		builder.Append(", ScaleKmPerUnit = ");
		builder.Append(ScaleKmPerUnit.ToString());
		builder.Append(", ModelUpToLocal = ");
		builder.Append(ModelUpToLocal);
		builder.Append(", SpinDeg = ");
		builder.Append(SpinDeg.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapModel? left, MapModel? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapModel? left, MapModel? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(File__BackingField)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(Meshes__BackingField)) * -1521134295 + EqualityComparer<double[]>.Default.GetHashCode(PositionKm__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(ScaleKmPerUnit__BackingField)) * -1521134295 + EqualityComparer<double[]>.Default.GetHashCode(ModelUpToLocal__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(SpinDeg__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapModel);
	}

	[CompilerGenerated]
	public bool Equals(MapModel? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(File__BackingField, other.File__BackingField) && EqualityComparer<string[]>.Default.Equals(Meshes__BackingField, other.Meshes__BackingField) && EqualityComparer<double[]>.Default.Equals(PositionKm__BackingField, other.PositionKm__BackingField) && EqualityComparer<double>.Default.Equals(ScaleKmPerUnit__BackingField, other.ScaleKmPerUnit__BackingField) && EqualityComparer<double[]>.Default.Equals(ModelUpToLocal__BackingField, other.ModelUpToLocal__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(SpinDeg__BackingField, other.SpinDeg__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapModel(MapModel original)
	{
		File__BackingField = original.File__BackingField;
		Meshes__BackingField = original.Meshes__BackingField;
		PositionKm__BackingField = original.PositionKm__BackingField;
		ScaleKmPerUnit__BackingField = original.ScaleKmPerUnit__BackingField;
		ModelUpToLocal__BackingField = original.ModelUpToLocal__BackingField;
		SpinDeg__BackingField = original.SpinDeg__BackingField;
	}
}
