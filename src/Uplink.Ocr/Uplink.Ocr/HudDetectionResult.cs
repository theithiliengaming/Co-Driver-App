using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Ocr;

public sealed class HudDetectionResult(HudDetection? Detection, string Explanation, IReadOnlyList<PitchCandidate> Candidates, int Decodes) : IEquatable<HudDetectionResult>
{
	[CompilerGenerated]
	private readonly HudDetection? Detection__BackingField = Detection;

	[CompilerGenerated]
	private readonly string Explanation__BackingField = Explanation;

	[CompilerGenerated]
	private readonly IReadOnlyList<PitchCandidate> Candidates__BackingField = Candidates;

	[CompilerGenerated]
	private readonly int Decodes__BackingField = Decodes;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HudDetectionResult);
		}
	}

	public HudDetection? Detection
	{
		[CompilerGenerated]
		get
		{
			return Detection__BackingField;
		}
	}

	public string Explanation
	{
		[CompilerGenerated]
		get
		{
			return Explanation__BackingField;
		}
	}

	public IReadOnlyList<PitchCandidate> Candidates
	{
		[CompilerGenerated]
		get
		{
			return Candidates__BackingField;
		}
	}

	public int Decodes
	{
		[CompilerGenerated]
		get
		{
			return Decodes__BackingField;
		}
	}

	public bool Found => (object)Detection != null;

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HudDetectionResult");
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
		builder.Append("Detection = ");
		builder.Append(Detection);
		builder.Append(", Explanation = ");
		builder.Append((object?)Explanation);
		builder.Append(", Candidates = ");
		builder.Append(Candidates);
		builder.Append(", Decodes = ");
		builder.Append(Decodes.ToString());
		builder.Append(", Found = ");
		builder.Append(Found.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HudDetectionResult? left, HudDetectionResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HudDetectionResult? left, HudDetectionResult? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<HudDetection>.Default.GetHashCode(Detection__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Explanation__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PitchCandidate>>.Default.GetHashCode(Candidates__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Decodes__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HudDetectionResult);
	}

	[CompilerGenerated]
	public bool Equals(HudDetectionResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<HudDetection>.Default.Equals(Detection__BackingField, other.Detection__BackingField) && EqualityComparer<string>.Default.Equals(Explanation__BackingField, other.Explanation__BackingField) && EqualityComparer<IReadOnlyList<PitchCandidate>>.Default.Equals(Candidates__BackingField, other.Candidates__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(Decodes__BackingField, other.Decodes__BackingField);
			}
			return false;
		}
		return true;
	}
}
