using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Ocr;

public sealed class LineDecode(HudLine Line, string Text, Dictionary<string, string> Fields, string Variant, float Score, int Slots, double X0, int Baseline, double Milliseconds) : IEquatable<LineDecode>
{
	[CompilerGenerated]
	private readonly HudLine Line__BackingField = Line;

	[CompilerGenerated]
	private readonly string Text__BackingField = Text;

	[CompilerGenerated]
	private readonly Dictionary<string, string> Fields__BackingField = Fields;

	[CompilerGenerated]
	private readonly string Variant__BackingField = Variant;

	[CompilerGenerated]
	private readonly float Score__BackingField = Score;

	[CompilerGenerated]
	private readonly int Slots__BackingField = Slots;

	[CompilerGenerated]
	private readonly double X0__BackingField = X0;

	[CompilerGenerated]
	private readonly int Baseline__BackingField = Baseline;

	[CompilerGenerated]
	private readonly double Milliseconds__BackingField = Milliseconds;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LineDecode);
		}
	}

	public HudLine Line
	{
		[CompilerGenerated]
		get
		{
			return Line__BackingField;
		}
	}

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return Text__BackingField;
		}
	}

	public Dictionary<string, string> Fields
	{
		[CompilerGenerated]
		get
		{
			return Fields__BackingField;
		}
	}

	public string Variant
	{
		[CompilerGenerated]
		get
		{
			return Variant__BackingField;
		}
	}

	public float Score
	{
		[CompilerGenerated]
		get
		{
			return Score__BackingField;
		}
	}

	public int Slots
	{
		[CompilerGenerated]
		get
		{
			return Slots__BackingField;
		}
	}

	public double X0
	{
		[CompilerGenerated]
		get
		{
			return X0__BackingField;
		}
	}

	public int Baseline
	{
		[CompilerGenerated]
		get
		{
			return Baseline__BackingField;
		}
	}

	public double Milliseconds
	{
		[CompilerGenerated]
		get
		{
			return Milliseconds__BackingField;
		}
	}

	public bool Parsed
	{
		get
		{
			if (Slots > 0)
			{
				return Fields.Count > 0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LineDecode");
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
		builder.Append("Line = ");
		builder.Append(Line.ToString());
		builder.Append(", Text = ");
		builder.Append((object?)Text);
		builder.Append(", Fields = ");
		builder.Append(Fields);
		builder.Append(", Variant = ");
		builder.Append((object?)Variant);
		builder.Append(", Score = ");
		builder.Append(Score.ToString());
		builder.Append(", Slots = ");
		builder.Append(Slots.ToString());
		builder.Append(", X0 = ");
		builder.Append(X0.ToString());
		builder.Append(", Baseline = ");
		builder.Append(Baseline.ToString());
		builder.Append(", Milliseconds = ");
		builder.Append(Milliseconds.ToString());
		builder.Append(", Parsed = ");
		builder.Append(Parsed.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LineDecode? left, LineDecode? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LineDecode? left, LineDecode? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<HudLine>.Default.GetHashCode(Line__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField)) * -1521134295 + EqualityComparer<Dictionary<string, string>>.Default.GetHashCode(Fields__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Variant__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Score__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Slots__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(X0__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Baseline__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Milliseconds__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LineDecode);
	}

	[CompilerGenerated]
	public bool Equals(LineDecode? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<HudLine>.Default.Equals(Line__BackingField, other.Line__BackingField) && EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField) && EqualityComparer<Dictionary<string, string>>.Default.Equals(Fields__BackingField, other.Fields__BackingField) && EqualityComparer<string>.Default.Equals(Variant__BackingField, other.Variant__BackingField) && EqualityComparer<float>.Default.Equals(Score__BackingField, other.Score__BackingField) && EqualityComparer<int>.Default.Equals(Slots__BackingField, other.Slots__BackingField) && EqualityComparer<double>.Default.Equals(X0__BackingField, other.X0__BackingField) && EqualityComparer<int>.Default.Equals(Baseline__BackingField, other.Baseline__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(Milliseconds__BackingField, other.Milliseconds__BackingField);
			}
			return false;
		}
		return true;
	}
}
