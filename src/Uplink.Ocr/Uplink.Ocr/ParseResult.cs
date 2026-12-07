using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Ocr;

public sealed class ParseResult(string Text, float NormalisedScore, Dictionary<string, string> Fields, string Tag, int[] Indices) : IEquatable<ParseResult>
{
	[CompilerGenerated]
	private readonly string Text__BackingField = Text;

	[CompilerGenerated]
	private readonly float NormalisedScore__BackingField = NormalisedScore;

	[CompilerGenerated]
	private readonly Dictionary<string, string> Fields__BackingField = Fields;

	[CompilerGenerated]
	private readonly string Tag__BackingField = Tag;

	[CompilerGenerated]
	private readonly int[] Indices__BackingField = Indices;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ParseResult);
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

	public float NormalisedScore
	{
		[CompilerGenerated]
		get
		{
			return NormalisedScore__BackingField;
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

	public string Tag
	{
		[CompilerGenerated]
		get
		{
			return Tag__BackingField;
		}
	}

	public int[] Indices
	{
		[CompilerGenerated]
		get
		{
			return Indices__BackingField;
		}
	}

	public float RawScore(float[] rawScores, int nChars)
	{
		if (Indices.Length == 0)
		{
			return -1f / 0f;
		}
		double num = 0.0;
		for (int i = 0; i < Indices.Length; i++)
		{
			num += (double)rawScores[i * nChars + Indices[i]];
		}
		return (float)(num / (double)Indices.Length);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ParseResult");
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
		builder.Append("Text = ");
		builder.Append((object?)Text);
		builder.Append(", NormalisedScore = ");
		builder.Append(NormalisedScore.ToString());
		builder.Append(", Fields = ");
		builder.Append(Fields);
		builder.Append(", Tag = ");
		builder.Append((object?)Tag);
		builder.Append(", Indices = ");
		builder.Append(Indices);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ParseResult? left, ParseResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ParseResult? left, ParseResult? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(NormalisedScore__BackingField)) * -1521134295 + EqualityComparer<Dictionary<string, string>>.Default.GetHashCode(Fields__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Tag__BackingField)) * -1521134295 + EqualityComparer<int[]>.Default.GetHashCode(Indices__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ParseResult);
	}

	[CompilerGenerated]
	public bool Equals(ParseResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField) && EqualityComparer<float>.Default.Equals(NormalisedScore__BackingField, other.NormalisedScore__BackingField) && EqualityComparer<Dictionary<string, string>>.Default.Equals(Fields__BackingField, other.Fields__BackingField) && EqualityComparer<string>.Default.Equals(Tag__BackingField, other.Tag__BackingField))
			{
				return EqualityComparer<int[]>.Default.Equals(Indices__BackingField, other.Indices__BackingField);
			}
			return false;
		}
		return true;
	}
}
