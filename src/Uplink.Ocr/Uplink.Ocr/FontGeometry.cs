using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Ocr;

public sealed class FontGeometry(double Scale, int CellHeight, int CellWidth, int Pad, int ShadowDx, int ShadowDy, int AscentAboveBaseline, int ShadowBelowBaseline, IReadOnlyList<int> Baselines) : IEquatable<FontGeometry>
{
	[CompilerGenerated]
	private readonly double Scale__BackingField = Scale;

	[CompilerGenerated]
	private readonly int CellHeight__BackingField = CellHeight;

	[CompilerGenerated]
	private readonly int CellWidth__BackingField = CellWidth;

	[CompilerGenerated]
	private readonly int Pad__BackingField = Pad;

	[CompilerGenerated]
	private readonly int ShadowDx__BackingField = ShadowDx;

	[CompilerGenerated]
	private readonly int ShadowDy__BackingField = ShadowDy;

	[CompilerGenerated]
	private readonly int AscentAboveBaseline__BackingField = AscentAboveBaseline;

	[CompilerGenerated]
	private readonly int ShadowBelowBaseline__BackingField = ShadowBelowBaseline;

	[CompilerGenerated]
	private readonly IReadOnlyList<int> Baselines__BackingField = Baselines;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(FontGeometry);
		}
	}

	public double Scale
	{
		[CompilerGenerated]
		get
		{
			return Scale__BackingField;
		}
	}

	public int CellHeight
	{
		[CompilerGenerated]
		get
		{
			return CellHeight__BackingField;
		}
	}

	public int CellWidth
	{
		[CompilerGenerated]
		get
		{
			return CellWidth__BackingField;
		}
	}

	public int Pad
	{
		[CompilerGenerated]
		get
		{
			return Pad__BackingField;
		}
	}

	public int ShadowDx
	{
		[CompilerGenerated]
		get
		{
			return ShadowDx__BackingField;
		}
	}

	public int ShadowDy
	{
		[CompilerGenerated]
		get
		{
			return ShadowDy__BackingField;
		}
	}

	public int AscentAboveBaseline
	{
		[CompilerGenerated]
		get
		{
			return AscentAboveBaseline__BackingField;
		}
	}

	public int ShadowBelowBaseline
	{
		[CompilerGenerated]
		get
		{
			return ShadowBelowBaseline__BackingField;
		}
	}

	public IReadOnlyList<int> Baselines
	{
		[CompilerGenerated]
		get
		{
			return Baselines__BackingField;
		}
	}

	public static FontGeometry Reference { get; } = new FontGeometry(1.0, 14, 12, 3, 1, 1, 9, 1, new _003C_003Ez__ReadOnlyArray<int>(new int[4] { 9, 10, 11, 12 }));

	public int CellSize => CellHeight * CellWidth;

	public static FontGeometry ForScale(double scale, int ascentAboveBaseline)
	{
		if (!(scale >= 1.0))
		{
			throw new ArgumentOutOfRangeException("scale", scale, "the HUD is never drawn below the reference size; a scale under 1 is a measurement error");
		}
		int cellHeight = (int)Math.Round(13.0 * scale, MidpointRounding.AwayFromZero) + 1;
		int num = (int)Math.Round(3.0 * scale, MidpointRounding.AwayFromZero);
		return new FontGeometry(scale, cellHeight, (int)Math.Ceiling(12.0 * scale - 1E-09), (int)Math.Floor(3.0 * scale + 1E-09), 1, 1, ascentAboveBaseline, 1, Enumerable.Range(ascentAboveBaseline, num + 1).ToArray());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FontGeometry");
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
		builder.Append("Scale = ");
		builder.Append(Scale.ToString());
		builder.Append(", CellHeight = ");
		builder.Append(CellHeight.ToString());
		builder.Append(", CellWidth = ");
		builder.Append(CellWidth.ToString());
		builder.Append(", Pad = ");
		builder.Append(Pad.ToString());
		builder.Append(", ShadowDx = ");
		builder.Append(ShadowDx.ToString());
		builder.Append(", ShadowDy = ");
		builder.Append(ShadowDy.ToString());
		builder.Append(", AscentAboveBaseline = ");
		builder.Append(AscentAboveBaseline.ToString());
		builder.Append(", ShadowBelowBaseline = ");
		builder.Append(ShadowBelowBaseline.ToString());
		builder.Append(", Baselines = ");
		builder.Append(Baselines);
		builder.Append(", CellSize = ");
		builder.Append(CellSize.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FontGeometry? left, FontGeometry? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(FontGeometry? left, FontGeometry? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Scale__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CellHeight__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CellWidth__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Pad__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ShadowDx__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ShadowDy__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(AscentAboveBaseline__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ShadowBelowBaseline__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<int>>.Default.GetHashCode(Baselines__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as FontGeometry);
	}

	[CompilerGenerated]
	public bool Equals(FontGeometry? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(Scale__BackingField, other.Scale__BackingField) && EqualityComparer<int>.Default.Equals(CellHeight__BackingField, other.CellHeight__BackingField) && EqualityComparer<int>.Default.Equals(CellWidth__BackingField, other.CellWidth__BackingField) && EqualityComparer<int>.Default.Equals(Pad__BackingField, other.Pad__BackingField) && EqualityComparer<int>.Default.Equals(ShadowDx__BackingField, other.ShadowDx__BackingField) && EqualityComparer<int>.Default.Equals(ShadowDy__BackingField, other.ShadowDy__BackingField) && EqualityComparer<int>.Default.Equals(AscentAboveBaseline__BackingField, other.AscentAboveBaseline__BackingField) && EqualityComparer<int>.Default.Equals(ShadowBelowBaseline__BackingField, other.ShadowBelowBaseline__BackingField))
			{
				return EqualityComparer<IReadOnlyList<int>>.Default.Equals(Baselines__BackingField, other.Baselines__BackingField);
			}
			return false;
		}
		return true;
	}
}
