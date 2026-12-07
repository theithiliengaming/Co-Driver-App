using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Recording;

public static class CsvSampleFormat
{
	public sealed class FieldRangeException : Exception
	{
		public FieldRangeException(string field, double value, int width)
			: base($"value {value.ToString("0.#####", Inv)} does not fit field '{field}' ({width} characters); recording it would shift every later column")
		{
		}
	}

	private static readonly int[] Widths = new int[17]
	{
		25, 15, 15, 15, 15, 15, 15, 4, 4, 4,
		3, 5, 5, 4, 2, 5, 44
	};

	public static readonly int LineWidth = Widths.Sum() + (Widths.Length - 1) + 2;

	public static readonly int LineLength = Widths.Sum() + (Widths.Length - 1);

	public static readonly int LengthWithoutContainer = LineLength - 6 - 45;

	public static readonly int LengthWithoutDepth = LengthWithoutContainer - 3;

	public static readonly int LegacyLineLength = LengthWithoutDepth - 6;

	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	private static readonly string TimestampFormat = "yyyy-MM-ddTHH:mm:ss." + new string('f', 4) + "'Z'";

	public static bool TryFormatLine(PositionSample s, out string line, out string? reason)
	{
		try
		{
			line = FormatLine(s);
			reason = null;
			return true;
		}
		catch (FieldRangeException ex)
		{
			line = "";
			reason = ex.Message;
			return false;
		}
	}

	public static string FormatLine(PositionSample s)
	{
		StringBuilder stringBuilder = new StringBuilder(LineLength);
		AppendTimestamp(stringBuilder, s.TimestampUtc);
		AppendVec(stringBuilder, s.Global, 15, "g");
		AppendVec(stringBuilder, s.Local, 15, "l");
		AppendAngle(stringBuilder, s.Pitch, "pitch");
		AppendAngle(stringBuilder, s.Yaw, "yaw");
		AppendAngle(stringBuilder, s.Roll, "roll");
		AppendFixed(stringBuilder, s.Fov, 0, 3, "fov");
		AppendFixed(stringBuilder, s.Focal, 2, 5, "focal");
		AppendFixed(stringBuilder, s.FStop, 1, 5, "fstop");
		stringBuilder.Append(',').Append(((int)s.Flags).ToString("X4", Inv));
		stringBuilder.Append(',').Append((s.ContainerDepth?.ToString(Inv) ?? "").PadLeft(2));
		stringBuilder.Append(',').Append((s.ContainerId?.ToString(Inv) ?? "").PadLeft(5));
		AppendText(stringBuilder, s.ContainerClassification, 44);
		if (stringBuilder.Length != LineLength)
		{
			throw new InvalidOperationException($"formatted line is {stringBuilder.Length} characters, expected {LineLength}; " + "the width table and the writer disagree");
		}
		return stringBuilder.ToString();
	}

	private static void AppendTimestamp(StringBuilder sb, DateTime utc)
	{
		sb.Append(utc.ToUniversalTime().ToString(TimestampFormat, Inv));
	}

	private static void AppendVec(StringBuilder sb, Vec3? v, int width, string prefix)
	{
		if (!v.HasValue)
		{
			for (int i = 0; i < 3; i++)
			{
				sb.Append(',').Append(' ', width);
			}
		}
		else
		{
			AppendCoordinate(sb, v.Value.X, width, prefix + "x");
			AppendCoordinate(sb, v.Value.Y, width, prefix + "y");
			AppendCoordinate(sb, v.Value.Z, width, prefix + "z");
		}
	}

	private static void AppendCoordinate(StringBuilder sb, double km, int width, string field)
	{
		string text = km.ToString("0." + new string('0', 5), Inv);
		if (text.Length > width)
		{
			throw new FieldRangeException(field, km, width);
		}
		sb.Append(',').Append(' ', width - text.Length).Append(text);
	}

	private static void AppendAngle(StringBuilder sb, double? deg, string field)
	{
		if (!deg.HasValue)
		{
			sb.Append(',').Append(' ', 4);
			return;
		}
		string text = Math.Round(deg.Value).ToString("0", Inv);
		if (text.Length > 4)
		{
			throw new FieldRangeException(field, deg.Value, 4);
		}
		sb.Append(',').Append(' ', 4 - text.Length).Append(text);
	}

	private static void AppendFixed(StringBuilder sb, double? value, int decimals, int width, string field)
	{
		if (!value.HasValue)
		{
			sb.Append(',').Append(' ', width);
			return;
		}
		string text = ((decimals == 0) ? "0" : ("0." + new string('0', decimals)));
		string text2 = value.Value.ToString(text, Inv);
		if (text2.Length > width)
		{
			throw new FieldRangeException(field, value.Value, width);
		}
		sb.Append(',').Append(' ', width - text2.Length).Append(text2);
	}

	public static bool TryParseLine(ReadOnlySpan<char> line, out PositionSample sample)
	{
		sample = null;
		line = line.TrimEnd('\r');
		if (line.Length != LineLength && line.Length != LengthWithoutContainer && line.Length != LengthWithoutDepth && line.Length != LegacyLineLength)
		{
			return false;
		}
		if (line[0] == '#')
		{
			return false;
		}
		Span<Range> span = stackalloc Range[Widths.Length];
		int num = 0;
		int num2 = 0;
		for (int i = 0; i <= line.Length; i++)
		{
			if (num >= Widths.Length)
			{
				break;
			}
			if (i == line.Length || line[i] == ',')
			{
				span[num++] = num2..i;
				num2 = i + 1;
			}
		}
		if (num < Widths.Length - 3 || num > Widths.Length)
		{
			return false;
		}
		bool flag = num >= Widths.Length - 2;
		bool flag2 = num == Widths.Length;
		Range range = span[0];
		if (!DateTime.TryParseExact(line[range.Start..range.End], TimestampFormat, Inv, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return false;
		}
		Vec3? global = ReadVec(line, span, 1);
		Vec3? local = ReadVec(line, span, 4);
		PositionSample positionSample = new PositionSample
		{
			TimestampUtc = result,
			Global = global,
			Local = local,
			Pitch = ReadNullable(line[span[7]]),
			Yaw = ReadNullable(line[span[8]]),
			Roll = ReadNullable(line[span[9]]),
			Fov = ReadNullable(line[span[10]]),
			Focal = ReadNullable(line[span[11]]),
			FStop = ReadNullable(line[span[12]]),
			Flags = ParseFlags(line[span[13]]),
		};
		int? containerDepth;
		if (!flag)
		{
			containerDepth = null;
		}
		else
		{
			range = span[14];
			containerDepth = ReadNullableInt(line[range.Start..range.End]);
		}
		int? containerId;
		if (!flag2)
		{
			containerId = null;
		}
		else
		{
			range = span[15];
			containerId = ReadNullableInt(line[range.Start..range.End]);
		}
		object containerClassification;
		if (!flag2)
		{
			containerClassification = null;
		}
		else
		{
			range = span[16];
			containerClassification = Trimmed(line[range.Start..range.End]);
		}
		sample = positionSample with { ContainerDepth = containerDepth, ContainerId = containerId, ContainerClassification = (string?)containerClassification };
		return true;
	}

	private static Vec3? ReadVec(ReadOnlySpan<char> line, ReadOnlySpan<Range> parts, int first)
	{
		Range range = parts[first];
		double? num = ReadNullable(line[range.Start..range.End]);
		range = parts[first + 1];
		double? num2 = ReadNullable(line[range.Start..range.End]);
		range = parts[first + 2];
		double? num3 = ReadNullable(line[range.Start..range.End]);
		if (num.HasValue && num2.HasValue && num3.HasValue)
		{
			return new Vec3(num.Value, num2.Value, num3.Value);
		}
		return null;
	}

	private static double? ReadNullable(ReadOnlySpan<char> field)
	{
		field = field.Trim();
		if (field.IsEmpty)
		{
			return null;
		}
		if (!double.TryParse(field, NumberStyles.Float, Inv, out var result))
		{
			return null;
		}
		return result;
	}

	private static void AppendText(StringBuilder sb, string? value, int width)
	{
		string text = (value ?? "").Replace(',', ' ');
		if (text.Length > width)
		{
			text = text.Substring(0, width);
		}
		sb.Append(',').Append(text.PadRight(width));
	}

	private static string? Trimmed(ReadOnlySpan<char> field)
	{
		ReadOnlySpan<char> readOnlySpan = field.Trim();
		if (!readOnlySpan.IsEmpty)
		{
			return readOnlySpan.ToString();
		}
		return null;
	}

	private static int? ReadNullableInt(ReadOnlySpan<char> field)
	{
		field = field.Trim();
		if (field.IsEmpty)
		{
			return null;
		}
		if (!int.TryParse(field, NumberStyles.Integer, Inv, out var result))
		{
			return null;
		}
		return result;
	}

	private static SampleFlags ParseFlags(ReadOnlySpan<char> field)
	{
		field = field.Trim();
		if (!int.TryParse(field, NumberStyles.HexNumber, Inv, out var result))
		{
			return SampleFlags.None;
		}
		return (SampleFlags)result;
	}
}
