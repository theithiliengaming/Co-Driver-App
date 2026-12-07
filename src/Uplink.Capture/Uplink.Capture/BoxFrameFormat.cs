using System;
using System.Buffers.Binary;

namespace Uplink.Capture;

public static class BoxFrameFormat
{
	public readonly record struct Header(int Index, DateTime StampedAtUtc, int Width, int Height, int Stride, byte PixelFormat, int HeaderLength)
	{
		public int RecordLength => HeaderLength + Stride * Height;
	}

	public static int RecordSize(int stride, int height)
	{
		return 32 + stride * height;
	}

	public static void Write(Span<byte> destination, ReadOnlySpan<byte> bgra, int width, int height, int stride, DateTime stampedAtUtc, int index)
	{
		int num = RecordSize(stride, height);
		if (destination.Length < num)
		{
			throw new ArgumentException($"need {num} bytes for a {width}x{height} frame, got {destination.Length}", "destination");
		}
		if (bgra.Length < stride * height)
		{
			throw new ArgumentException($"pixels are {bgra.Length} bytes, need {stride * height}", "bgra");
		}
		BinaryPrimitives.WriteUInt32LittleEndian(destination, 1480737618u);
		BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(4), 1);
		BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(6), 32);
		BinaryPrimitives.WriteUInt32LittleEndian(destination.Slice(8), (uint)index);
		BinaryPrimitives.WriteInt64LittleEndian(destination.Slice(12), stampedAtUtc.Ticks);
		BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(20), (ushort)width);
		BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(22), (ushort)height);
		BinaryPrimitives.WriteUInt32LittleEndian(destination.Slice(24), (uint)stride);
		destination[28] = 1;
		destination[29] = 0;
		destination[30] = 0;
		destination[31] = 0;
		bgra.Slice(0, stride * height).CopyTo(destination.Slice(32));
	}

	public static bool TryReadHeader(ReadOnlySpan<byte> record, out Header header, out string? problem)
	{
		header = default;
		if (record.Length < 32)
		{
			problem = $"a box record is at least {32} bytes, this is {record.Length}";
			return false;
		}
		if (BinaryPrimitives.ReadUInt32LittleEndian(record) != 1480737618)
		{
			problem = "not a box frame: the first four bytes are not \"RCBX\"";
			return false;
		}
		int num = BinaryPrimitives.ReadUInt16LittleEndian(record.Slice(6));
		if (num < 32)
		{
			problem = $"the record claims a {num}-byte header, which is shorter than version 1's {32}";
			return false;
		}
		int num2 = BinaryPrimitives.ReadUInt16LittleEndian(record.Slice(20));
		int num3 = BinaryPrimitives.ReadUInt16LittleEndian(record.Slice(22));
		int num4 = (int)BinaryPrimitives.ReadUInt32LittleEndian(record.Slice(24));
		if (num2 <= 0 || num3 <= 0 || num4 < num2 * 4)
		{
			problem = $"implausible geometry: {num2}x{num3} stride {num4}";
			return false;
		}
		header = new Header((int)BinaryPrimitives.ReadUInt32LittleEndian(record.Slice(8)), new DateTime(BinaryPrimitives.ReadInt64LittleEndian(record.Slice(12)), DateTimeKind.Utc), num2, num3, num4, record[28], num);
		problem = null;
		return true;
	}
}
