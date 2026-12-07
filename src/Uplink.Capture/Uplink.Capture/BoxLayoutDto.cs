using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Capture;

public sealed class BoxLayoutDto : IEquatable<BoxLayoutDto>
{
	[CompilerGenerated]
	private readonly int? OffsetX__BackingField;

	[CompilerGenerated]
	private readonly int? OffsetY__BackingField;

	[CompilerGenerated]
	private readonly int? Width__BackingField;

	[CompilerGenerated]
	private readonly int? Height__BackingField;

	[CompilerGenerated]
	private readonly double? Scale__BackingField;

	[CompilerGenerated]
	private readonly double? CharPitch__BackingField;

	[CompilerGenerated]
	private readonly int? OrientationY__BackingField;

	[CompilerGenerated]
	private readonly int? LocalY__BackingField;

	[CompilerGenerated]
	private readonly int? GlobalY__BackingField;

	[CompilerGenerated]
	private readonly int? LineHeight__BackingField;

	[CompilerGenerated]
	private readonly double? LinePitch__BackingField;

	[CompilerGenerated]
	private readonly int? FirstLineY__BackingField;

	[CompilerGenerated]
	private readonly double? OrientationX0__BackingField;

	[CompilerGenerated]
	private readonly double? LocalX0__BackingField;

	[CompilerGenerated]
	private readonly double? GlobalX0__BackingField;

	[CompilerGenerated]
	private readonly int? OrientationBaseline__BackingField;

	[CompilerGenerated]
	private readonly int? LocalBaseline__BackingField;

	[CompilerGenerated]
	private readonly int? GlobalBaseline__BackingField;

	[CompilerGenerated]
	private readonly double? GlobalRefine__BackingField;

	[CompilerGenerated]
	private readonly double? LocalRefine__BackingField;

	[CompilerGenerated]
	private readonly double? OrientationRefine__BackingField;

	[CompilerGenerated]
	private readonly double? RefineStep__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(BoxLayoutDto);
		}
	}

	public int? OffsetX
	{
		[CompilerGenerated]
		get
		{
			return OffsetX__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OffsetX__BackingField = value;
		}
	}

	public int? OffsetY
	{
		[CompilerGenerated]
		get
		{
			return OffsetY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OffsetY__BackingField = value;
		}
	}

	public int? Width
	{
		[CompilerGenerated]
		get
		{
			return Width__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Width__BackingField = value;
		}
	}

	public int? Height
	{
		[CompilerGenerated]
		get
		{
			return Height__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Height__BackingField = value;
		}
	}

	public double? Scale
	{
		[CompilerGenerated]
		get
		{
			return Scale__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Scale__BackingField = value;
		}
	}

	public double? CharPitch
	{
		[CompilerGenerated]
		get
		{
			return CharPitch__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CharPitch__BackingField = value;
		}
	}

	public int? OrientationY
	{
		[CompilerGenerated]
		get
		{
			return OrientationY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OrientationY__BackingField = value;
		}
	}

	public int? LocalY
	{
		[CompilerGenerated]
		get
		{
			return LocalY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LocalY__BackingField = value;
		}
	}

	public int? GlobalY
	{
		[CompilerGenerated]
		get
		{
			return GlobalY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			GlobalY__BackingField = value;
		}
	}

	public int? LineHeight
	{
		[CompilerGenerated]
		get
		{
			return LineHeight__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LineHeight__BackingField = value;
		}
	}

	public double? LinePitch
	{
		[CompilerGenerated]
		get
		{
			return LinePitch__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LinePitch__BackingField = value;
		}
	}

	public int? FirstLineY
	{
		[CompilerGenerated]
		get
		{
			return FirstLineY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FirstLineY__BackingField = value;
		}
	}

	public double? OrientationX0
	{
		[CompilerGenerated]
		get
		{
			return OrientationX0__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OrientationX0__BackingField = value;
		}
	}

	public double? LocalX0
	{
		[CompilerGenerated]
		get
		{
			return LocalX0__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LocalX0__BackingField = value;
		}
	}

	public double? GlobalX0
	{
		[CompilerGenerated]
		get
		{
			return GlobalX0__BackingField;
		}
		[CompilerGenerated]
		init
		{
			GlobalX0__BackingField = value;
		}
	}

	public int? OrientationBaseline
	{
		[CompilerGenerated]
		get
		{
			return OrientationBaseline__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OrientationBaseline__BackingField = value;
		}
	}

	public int? LocalBaseline
	{
		[CompilerGenerated]
		get
		{
			return LocalBaseline__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LocalBaseline__BackingField = value;
		}
	}

	public int? GlobalBaseline
	{
		[CompilerGenerated]
		get
		{
			return GlobalBaseline__BackingField;
		}
		[CompilerGenerated]
		init
		{
			GlobalBaseline__BackingField = value;
		}
	}

	public double? GlobalRefine
	{
		[CompilerGenerated]
		get
		{
			return GlobalRefine__BackingField;
		}
		[CompilerGenerated]
		init
		{
			GlobalRefine__BackingField = value;
		}
	}

	public double? LocalRefine
	{
		[CompilerGenerated]
		get
		{
			return LocalRefine__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LocalRefine__BackingField = value;
		}
	}

	public double? OrientationRefine
	{
		[CompilerGenerated]
		get
		{
			return OrientationRefine__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OrientationRefine__BackingField = value;
		}
	}

	public double? RefineStep
	{
		[CompilerGenerated]
		get
		{
			return RefineStep__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RefineStep__BackingField = value;
		}
	}

	public BoxLayout ApplyTo(BoxLayout defaults)
	{
		return defaults with
		{
			OffsetX = (OffsetX ?? defaults.OffsetX),
			OffsetY = (OffsetY ?? defaults.OffsetY),
			Width = (Width ?? defaults.Width),
			Height = (Height ?? defaults.Height),
			Scale = (Scale ?? defaults.Scale),
			CharPitch = (CharPitch ?? defaults.CharPitch),
			OrientationY = (OrientationY ?? defaults.OrientationY),
			LocalY = (LocalY ?? defaults.LocalY),
			GlobalY = (GlobalY ?? defaults.GlobalY),
			LineHeight = (LineHeight ?? defaults.LineHeight),
			LinePitch = (LinePitch ?? defaults.LinePitch),
			FirstLineY = (FirstLineY ?? defaults.FirstLineY),
			OrientationX0 = (OrientationX0 ?? defaults.OrientationX0),
			LocalX0 = (LocalX0 ?? defaults.LocalX0),
			GlobalX0 = (GlobalX0 ?? defaults.GlobalX0),
			OrientationBaseline = (OrientationBaseline ?? defaults.OrientationBaseline),
			LocalBaseline = (LocalBaseline ?? defaults.LocalBaseline),
			GlobalBaseline = (GlobalBaseline ?? defaults.GlobalBaseline),
			GlobalRefine = (GlobalRefine ?? defaults.GlobalRefine),
			LocalRefine = (LocalRefine ?? defaults.LocalRefine),
			OrientationRefine = (OrientationRefine ?? defaults.OrientationRefine),
			RefineStep = (RefineStep ?? defaults.RefineStep)
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BoxLayoutDto");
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
		builder.Append("OffsetX = ");
		builder.Append(OffsetX.ToString());
		builder.Append(", OffsetY = ");
		builder.Append(OffsetY.ToString());
		builder.Append(", Width = ");
		builder.Append(Width.ToString());
		builder.Append(", Height = ");
		builder.Append(Height.ToString());
		builder.Append(", Scale = ");
		builder.Append(Scale.ToString());
		builder.Append(", CharPitch = ");
		builder.Append(CharPitch.ToString());
		builder.Append(", OrientationY = ");
		builder.Append(OrientationY.ToString());
		builder.Append(", LocalY = ");
		builder.Append(LocalY.ToString());
		builder.Append(", GlobalY = ");
		builder.Append(GlobalY.ToString());
		builder.Append(", LineHeight = ");
		builder.Append(LineHeight.ToString());
		builder.Append(", LinePitch = ");
		builder.Append(LinePitch.ToString());
		builder.Append(", FirstLineY = ");
		builder.Append(FirstLineY.ToString());
		builder.Append(", OrientationX0 = ");
		builder.Append(OrientationX0.ToString());
		builder.Append(", LocalX0 = ");
		builder.Append(LocalX0.ToString());
		builder.Append(", GlobalX0 = ");
		builder.Append(GlobalX0.ToString());
		builder.Append(", OrientationBaseline = ");
		builder.Append(OrientationBaseline.ToString());
		builder.Append(", LocalBaseline = ");
		builder.Append(LocalBaseline.ToString());
		builder.Append(", GlobalBaseline = ");
		builder.Append(GlobalBaseline.ToString());
		builder.Append(", GlobalRefine = ");
		builder.Append(GlobalRefine.ToString());
		builder.Append(", LocalRefine = ");
		builder.Append(LocalRefine.ToString());
		builder.Append(", OrientationRefine = ");
		builder.Append(OrientationRefine.ToString());
		builder.Append(", RefineStep = ");
		builder.Append(RefineStep.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BoxLayoutDto? left, BoxLayoutDto? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(BoxLayoutDto? left, BoxLayoutDto? right)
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
		return (((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(OffsetX__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(OffsetY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Width__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Height__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Scale__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CharPitch__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(OrientationY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(LocalY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(GlobalY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(LineHeight__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(LinePitch__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(FirstLineY__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(OrientationX0__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(LocalX0__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(GlobalX0__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(OrientationBaseline__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(LocalBaseline__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(GlobalBaseline__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(GlobalRefine__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(LocalRefine__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(OrientationRefine__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(RefineStep__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as BoxLayoutDto);
	}

	[CompilerGenerated]
	public bool Equals(BoxLayoutDto? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int?>.Default.Equals(OffsetX__BackingField, other.OffsetX__BackingField) && EqualityComparer<int?>.Default.Equals(OffsetY__BackingField, other.OffsetY__BackingField) && EqualityComparer<int?>.Default.Equals(Width__BackingField, other.Width__BackingField) && EqualityComparer<int?>.Default.Equals(Height__BackingField, other.Height__BackingField) && EqualityComparer<double?>.Default.Equals(Scale__BackingField, other.Scale__BackingField) && EqualityComparer<double?>.Default.Equals(CharPitch__BackingField, other.CharPitch__BackingField) && EqualityComparer<int?>.Default.Equals(OrientationY__BackingField, other.OrientationY__BackingField) && EqualityComparer<int?>.Default.Equals(LocalY__BackingField, other.LocalY__BackingField) && EqualityComparer<int?>.Default.Equals(GlobalY__BackingField, other.GlobalY__BackingField) && EqualityComparer<int?>.Default.Equals(LineHeight__BackingField, other.LineHeight__BackingField) && EqualityComparer<double?>.Default.Equals(LinePitch__BackingField, other.LinePitch__BackingField) && EqualityComparer<int?>.Default.Equals(FirstLineY__BackingField, other.FirstLineY__BackingField) && EqualityComparer<double?>.Default.Equals(OrientationX0__BackingField, other.OrientationX0__BackingField) && EqualityComparer<double?>.Default.Equals(LocalX0__BackingField, other.LocalX0__BackingField) && EqualityComparer<double?>.Default.Equals(GlobalX0__BackingField, other.GlobalX0__BackingField) && EqualityComparer<int?>.Default.Equals(OrientationBaseline__BackingField, other.OrientationBaseline__BackingField) && EqualityComparer<int?>.Default.Equals(LocalBaseline__BackingField, other.LocalBaseline__BackingField) && EqualityComparer<int?>.Default.Equals(GlobalBaseline__BackingField, other.GlobalBaseline__BackingField) && EqualityComparer<double?>.Default.Equals(GlobalRefine__BackingField, other.GlobalRefine__BackingField) && EqualityComparer<double?>.Default.Equals(LocalRefine__BackingField, other.LocalRefine__BackingField) && EqualityComparer<double?>.Default.Equals(OrientationRefine__BackingField, other.OrientationRefine__BackingField))
			{
				return EqualityComparer<double?>.Default.Equals(RefineStep__BackingField, other.RefineStep__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private BoxLayoutDto(BoxLayoutDto original)
	{
		OffsetX__BackingField = original.OffsetX__BackingField;
		OffsetY__BackingField = original.OffsetY__BackingField;
		Width__BackingField = original.Width__BackingField;
		Height__BackingField = original.Height__BackingField;
		Scale__BackingField = original.Scale__BackingField;
		CharPitch__BackingField = original.CharPitch__BackingField;
		OrientationY__BackingField = original.OrientationY__BackingField;
		LocalY__BackingField = original.LocalY__BackingField;
		GlobalY__BackingField = original.GlobalY__BackingField;
		LineHeight__BackingField = original.LineHeight__BackingField;
		LinePitch__BackingField = original.LinePitch__BackingField;
		FirstLineY__BackingField = original.FirstLineY__BackingField;
		OrientationX0__BackingField = original.OrientationX0__BackingField;
		LocalX0__BackingField = original.LocalX0__BackingField;
		GlobalX0__BackingField = original.GlobalX0__BackingField;
		OrientationBaseline__BackingField = original.OrientationBaseline__BackingField;
		LocalBaseline__BackingField = original.LocalBaseline__BackingField;
		GlobalBaseline__BackingField = original.GlobalBaseline__BackingField;
		GlobalRefine__BackingField = original.GlobalRefine__BackingField;
		LocalRefine__BackingField = original.LocalRefine__BackingField;
		OrientationRefine__BackingField = original.OrientationRefine__BackingField;
		RefineStep__BackingField = original.RefineStep__BackingField;
	}

	public BoxLayoutDto()
	{
	}
}
