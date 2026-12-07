using System;
using System.Buffers.Binary;

namespace Uplink.Time;

public static class NtpPacket
{
	private static readonly DateTime Epoch1900 = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static void WriteRequest(Span<byte> buffer, DateTime clientTransmit)
	{
		if (buffer.Length < 48)
		{
			throw new ArgumentException($"need {48} bytes", "buffer");
		}
		buffer.Slice(0, 48).Clear();
		buffer[0] = 35;
		WriteTimestamp(buffer.Slice(40), clientTransmit);
	}

	public static bool TryRead(ReadOnlySpan<byte> buffer, ReadOnlySpan<byte> request, DateTime clientReceive, out NtpSample sample, out string? error)
	{
		sample = default;
		error = null;
		if (buffer.Length < 48)
		{
			error = $"short packet: {buffer.Length} bytes";
			return false;
		}
		int num = (buffer[0] >> 6) & 3;
		int num2 = (buffer[0] >> 3) & 7;
		int num3 = buffer[0] & 7;
		if (num3 != 4)
		{
			error = $"not a server reply (mode {num3})";
			return false;
		}
		if ((num2 < 3 || num2 > 4) ? true : false)
		{
			error = $"unsupported NTP version {num2}";
			return false;
		}
		if (num == 3)
		{
			error = "server reports its own clock unsynchronised";
			return false;
		}
		byte b = buffer[1];
		if (b == 0)
		{
			error = "kiss-of-death packet (stratum 0)";
			return false;
		}
		if (b >= 16)
		{
			error = $"server unsynchronised (stratum {b})";
			return false;
		}
		if (!buffer.Slice(24, 8).SequenceEqual(request.Slice(40, 8)))
		{
			error = "response does not echo the request timestamp";
			return false;
		}
		DateTime clientTransmit = ReadTimestamp(request.Slice(40));
		DateTime dateTime = ReadTimestamp(buffer.Slice(32));
		DateTime dateTime2 = ReadTimestamp(buffer.Slice(40));
		if (IsUnset(buffer.Slice(40)) || IsUnset(buffer.Slice(16)))
		{
			error = "server timestamps are zero";
			return false;
		}
		if (dateTime2 < dateTime)
		{
			error = "server transmit precedes server receive";
			return false;
		}
		sample = new NtpSample(clientTransmit, dateTime, dateTime2, clientReceive);
		return true;
	}

	internal static bool IsUnset(ReadOnlySpan<byte> field)
	{
		if (BinaryPrimitives.ReadUInt32BigEndian(field) == 0)
		{
			return BinaryPrimitives.ReadUInt32BigEndian(field.Slice(4)) == 0;
		}
		return false;
	}

	internal static DateTime ReadTimestamp(ReadOnlySpan<byte> field)
	{
		uint num = BinaryPrimitives.ReadUInt32BigEndian(field);
		uint num2 = BinaryPrimitives.ReadUInt32BigEndian(field.Slice(4));
		DateTime dateTime = (((num & 0x80000000u) != 0) ? Epoch1900 : Epoch1900.AddYears(136));
		long value = (long)num * 10000000L + (long)((double)num2 * 10000000.0 / 4294967296.0);
		return dateTime.AddTicks(value);
	}

	internal static void WriteTimestamp(Span<byte> field, DateTime value)
	{
		DateTime dateTime = ((value.Year >= 2036) ? Epoch1900.AddYears(136) : Epoch1900);
		long ticks = (value - dateTime).Ticks;
		uint value2 = (uint)(ticks / 10000000);
		uint value3 = (uint)((double)(ticks % 10000000) * 4294967296.0 / 10000000.0);
		BinaryPrimitives.WriteUInt32BigEndian(field, value2);
		BinaryPrimitives.WriteUInt32BigEndian(field.Slice(4), value3);
	}
}
