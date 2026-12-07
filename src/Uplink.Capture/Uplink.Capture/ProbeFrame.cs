using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Ocr;

namespace Uplink.Capture;

public sealed class ProbeFrame(byte[] Bgra, int Width, int Height, string? Problem, string? Calibration, IReadOnlyDictionary<HudLine, string> Lines) : IEquatable<ProbeFrame>
{
	[CompilerGenerated]
	private readonly byte[] Bgra__BackingField = Bgra;

	[CompilerGenerated]
	private readonly int Width__BackingField = Width;

	[CompilerGenerated]
	private readonly int Height__BackingField = Height;

	[CompilerGenerated]
	private readonly string? Problem__BackingField = Problem;

	[CompilerGenerated]
	private readonly string? Calibration__BackingField = Calibration;

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<HudLine, string> Lines__BackingField = Lines;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ProbeFrame);
		}
	}

	public byte[] Bgra
	{
		[CompilerGenerated]
		get
		{
			return Bgra__BackingField;
		}
	}

	public int Width
	{
		[CompilerGenerated]
		get
		{
			return Width__BackingField;
		}
	}

	public int Height
	{
		[CompilerGenerated]
		get
		{
			return Height__BackingField;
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

	public string? Calibration
	{
		[CompilerGenerated]
		get
		{
			return Calibration__BackingField;
		}
	}

	public IReadOnlyDictionary<HudLine, string> Lines
	{
		[CompilerGenerated]
		get
		{
			return Lines__BackingField;
		}
	}

	public bool Ok => Problem == null;

	public bool AllLinesDecoded
	{
		get
		{
			if (Lines.Count == 3)
			{
				return Lines.Values.All((string v) => v.Length > 0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProbeFrame");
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
		builder.Append("Bgra = ");
		builder.Append(Bgra);
		builder.Append(", Width = ");
		builder.Append(Width.ToString());
		builder.Append(", Height = ");
		builder.Append(Height.ToString());
		builder.Append(", Problem = ");
		builder.Append((object?)Problem);
		builder.Append(", Calibration = ");
		builder.Append((object?)Calibration);
		builder.Append(", Lines = ");
		builder.Append(Lines);
		builder.Append(", Ok = ");
		builder.Append(Ok.ToString());
		builder.Append(", AllLinesDecoded = ");
		builder.Append(AllLinesDecoded.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ProbeFrame? left, ProbeFrame? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ProbeFrame? left, ProbeFrame? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Bgra__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Width__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Height__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Problem__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Calibration__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<HudLine, string>>.Default.GetHashCode(Lines__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ProbeFrame);
	}

	[CompilerGenerated]
	public bool Equals(ProbeFrame? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(Bgra__BackingField, other.Bgra__BackingField) && EqualityComparer<int>.Default.Equals(Width__BackingField, other.Width__BackingField) && EqualityComparer<int>.Default.Equals(Height__BackingField, other.Height__BackingField) && EqualityComparer<string>.Default.Equals(Problem__BackingField, other.Problem__BackingField) && EqualityComparer<string>.Default.Equals(Calibration__BackingField, other.Calibration__BackingField))
			{
				return EqualityComparer<IReadOnlyDictionary<HudLine, string>>.Default.Equals(Lines__BackingField, other.Lines__BackingField);
			}
			return false;
		}
		return true;
	}
}
