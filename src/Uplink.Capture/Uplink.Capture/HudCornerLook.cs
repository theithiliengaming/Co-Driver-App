using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Ocr;

namespace Uplink.Capture;

public sealed class HudCornerLook(HudDetectionResult? Result, string? Problem, int RegionLeft, int WindowWidth, int WindowHeight, string BoxKey = "", int GameHeight = 0) : IEquatable<HudCornerLook>
{
	[CompilerGenerated]
	private readonly HudDetectionResult? Result__BackingField = Result;

	[CompilerGenerated]
	private readonly string? Problem__BackingField = Problem;

	[CompilerGenerated]
	private readonly int RegionLeft__BackingField = RegionLeft;

	[CompilerGenerated]
	private readonly int WindowWidth__BackingField = WindowWidth;

	[CompilerGenerated]
	private readonly int WindowHeight__BackingField = WindowHeight;

	[CompilerGenerated]
	private readonly string BoxKey__BackingField = BoxKey;

	[CompilerGenerated]
	private readonly int GameHeight__BackingField = GameHeight;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HudCornerLook);
		}
	}

	public HudDetectionResult? Result
	{
		[CompilerGenerated]
		get
		{
			return Result__BackingField;
		}
	}

	public string? Problem
	{
		[CompilerGenerated]
		get
		{
			return Problem__BackingField;
		}
	}

	public int RegionLeft
	{
		[CompilerGenerated]
		get
		{
			return RegionLeft__BackingField;
		}
	}

	public int WindowWidth
	{
		[CompilerGenerated]
		get
		{
			return WindowWidth__BackingField;
		}
	}

	public int WindowHeight
	{
		[CompilerGenerated]
		get
		{
			return WindowHeight__BackingField;
		}
	}

	public string BoxKey
	{
		[CompilerGenerated]
		get
		{
			return BoxKey__BackingField;
		}
	}

	public int GameHeight
	{
		[CompilerGenerated]
		get
		{
			return GameHeight__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HudCornerLook");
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
		builder.Append("Result = ");
		builder.Append(Result);
		builder.Append(", Problem = ");
		builder.Append((object?)Problem);
		builder.Append(", RegionLeft = ");
		builder.Append(RegionLeft.ToString());
		builder.Append(", WindowWidth = ");
		builder.Append(WindowWidth.ToString());
		builder.Append(", WindowHeight = ");
		builder.Append(WindowHeight.ToString());
		builder.Append(", BoxKey = ");
		builder.Append((object?)BoxKey);
		builder.Append(", GameHeight = ");
		builder.Append(GameHeight.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HudCornerLook? left, HudCornerLook? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HudCornerLook? left, HudCornerLook? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<HudDetectionResult>.Default.GetHashCode(Result__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Problem__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RegionLeft__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(WindowWidth__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(WindowHeight__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(BoxKey__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(GameHeight__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HudCornerLook);
	}

	[CompilerGenerated]
	public bool Equals(HudCornerLook? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<HudDetectionResult>.Default.Equals(Result__BackingField, other.Result__BackingField) && EqualityComparer<string>.Default.Equals(Problem__BackingField, other.Problem__BackingField) && EqualityComparer<int>.Default.Equals(RegionLeft__BackingField, other.RegionLeft__BackingField) && EqualityComparer<int>.Default.Equals(WindowWidth__BackingField, other.WindowWidth__BackingField) && EqualityComparer<int>.Default.Equals(WindowHeight__BackingField, other.WindowHeight__BackingField) && EqualityComparer<string>.Default.Equals(BoxKey__BackingField, other.BoxKey__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(GameHeight__BackingField, other.GameHeight__BackingField);
			}
			return false;
		}
		return true;
	}
}
