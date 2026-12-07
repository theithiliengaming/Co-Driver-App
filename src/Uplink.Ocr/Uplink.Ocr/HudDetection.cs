using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Ocr;

public sealed class HudDetection(double Scale, double Pitch, int CamDirBandTop, int CamDirBaseline, double CamDirX0, int BoxLeft, int BoxRight, string Reading, GlyphAtlas Atlas) : IEquatable<HudDetection>
{
	[CompilerGenerated]
	private readonly double Scale__BackingField = Scale;

	[CompilerGenerated]
	private readonly double Pitch__BackingField = Pitch;

	[CompilerGenerated]
	private readonly int CamDirBandTop__BackingField = CamDirBandTop;

	[CompilerGenerated]
	private readonly int CamDirBaseline__BackingField = CamDirBaseline;

	[CompilerGenerated]
	private readonly double CamDirX0__BackingField = CamDirX0;

	[CompilerGenerated]
	private readonly int BoxLeft__BackingField = BoxLeft;

	[CompilerGenerated]
	private readonly int BoxRight__BackingField = BoxRight;

	[CompilerGenerated]
	private readonly string Reading__BackingField = Reading;

	[CompilerGenerated]
	private readonly GlyphAtlas Atlas__BackingField = Atlas;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HudDetection);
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

	public double Pitch
	{
		[CompilerGenerated]
		get
		{
			return Pitch__BackingField;
		}
	}

	public int CamDirBandTop
	{
		[CompilerGenerated]
		get
		{
			return CamDirBandTop__BackingField;
		}
	}

	public int CamDirBaseline
	{
		[CompilerGenerated]
		get
		{
			return CamDirBaseline__BackingField;
		}
	}

	public double CamDirX0
	{
		[CompilerGenerated]
		get
		{
			return CamDirX0__BackingField;
		}
	}

	public int BoxLeft
	{
		[CompilerGenerated]
		get
		{
			return BoxLeft__BackingField;
		}
	}

	public int BoxRight
	{
		[CompilerGenerated]
		get
		{
			return BoxRight__BackingField;
		}
	}

	public string Reading
	{
		[CompilerGenerated]
		get
		{
			return Reading__BackingField;
		}
	}

	public GlyphAtlas Atlas
	{
		[CompilerGenerated]
		get
		{
			return Atlas__BackingField;
		}
	}

	public int CamDirAbsoluteBaseline => CamDirBandTop + CamDirBaseline;

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HudDetection");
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
		builder.Append(", Pitch = ");
		builder.Append(Pitch.ToString());
		builder.Append(", CamDirBandTop = ");
		builder.Append(CamDirBandTop.ToString());
		builder.Append(", CamDirBaseline = ");
		builder.Append(CamDirBaseline.ToString());
		builder.Append(", CamDirX0 = ");
		builder.Append(CamDirX0.ToString());
		builder.Append(", BoxLeft = ");
		builder.Append(BoxLeft.ToString());
		builder.Append(", BoxRight = ");
		builder.Append(BoxRight.ToString());
		builder.Append(", Reading = ");
		builder.Append((object?)Reading);
		builder.Append(", Atlas = ");
		builder.Append(Atlas);
		builder.Append(", CamDirAbsoluteBaseline = ");
		builder.Append(CamDirAbsoluteBaseline.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HudDetection? left, HudDetection? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HudDetection? left, HudDetection? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Scale__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Pitch__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CamDirBandTop__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CamDirBaseline__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CamDirX0__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(BoxLeft__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(BoxRight__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Reading__BackingField)) * -1521134295 + EqualityComparer<GlyphAtlas>.Default.GetHashCode(Atlas__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HudDetection);
	}

	[CompilerGenerated]
	public bool Equals(HudDetection? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(Scale__BackingField, other.Scale__BackingField) && EqualityComparer<double>.Default.Equals(Pitch__BackingField, other.Pitch__BackingField) && EqualityComparer<int>.Default.Equals(CamDirBandTop__BackingField, other.CamDirBandTop__BackingField) && EqualityComparer<int>.Default.Equals(CamDirBaseline__BackingField, other.CamDirBaseline__BackingField) && EqualityComparer<double>.Default.Equals(CamDirX0__BackingField, other.CamDirX0__BackingField) && EqualityComparer<int>.Default.Equals(BoxLeft__BackingField, other.BoxLeft__BackingField) && EqualityComparer<int>.Default.Equals(BoxRight__BackingField, other.BoxRight__BackingField) && EqualityComparer<string>.Default.Equals(Reading__BackingField, other.Reading__BackingField))
			{
				return EqualityComparer<GlyphAtlas>.Default.Equals(Atlas__BackingField, other.Atlas__BackingField);
			}
			return false;
		}
		return true;
	}
}
