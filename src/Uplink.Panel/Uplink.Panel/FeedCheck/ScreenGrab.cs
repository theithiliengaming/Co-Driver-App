using System;
using System.Runtime.InteropServices;

namespace Uplink.Panel.FeedCheck;

/// <summary>Copies a rectangle of the desktop (screen pixels) as BGRA. Windows only; used by race control's feed check.</summary>
public static class ScreenGrab
{
	public static byte[]? Grab(int x, int y, int width, int height)
	{
		if (width < 2 || height < 2 || width > 4000 || height > 4000) return null;
		if (!OperatingSystem.IsWindows())
		{
			// Uplink for Linux (v2.0): the same rectangle of the screen, from X11.
			byte[] x11 = new byte[width * height * 4];
			return Uplink.Capture.X11.Grab(0, x, y, width, height, x11) ? x11 : null;
		}
		nint screen = GetDC(0);
		if (screen == 0) return null;
		nint memory = CreateCompatibleDC(screen);
		nint bitmap = CreateCompatibleBitmap(screen, width, height);
		nint old = SelectObject(memory, bitmap);
		try
		{
			if (!BitBlt(memory, 0, 0, width, height, screen, x, y, 0x00CC0020 /* SRCCOPY */)) return null;
			BitmapInfoHeader header = new BitmapInfoHeader { Size = (uint)Marshal.SizeOf<BitmapInfoHeader>(), Width = width, Height = -height, Planes = 1, BitCount = 32 };
			byte[] pixels = new byte[width * height * 4];
			int lines = GetDIBits(memory, bitmap, 0, (uint)height, pixels, ref header, 0);
			return lines == height ? pixels : null;
		}
		finally
		{
			SelectObject(memory, old);
			DeleteObject(bitmap);
			DeleteDC(memory);
			ReleaseDC(0, screen);
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct BitmapInfoHeader
	{
		public uint Size;
		public int Width;
		public int Height;
		public ushort Planes;
		public ushort BitCount;
		public uint Compression;
		public uint SizeImage;
		public int XPelsPerMeter;
		public int YPelsPerMeter;
		public uint ClrUsed;
		public uint ClrImportant;
	}

	[DllImport("user32.dll")] private static extern nint GetDC(nint hwnd);
	[DllImport("user32.dll")] private static extern int ReleaseDC(nint hwnd, nint dc);
	[DllImport("gdi32.dll")] private static extern nint CreateCompatibleDC(nint dc);
	[DllImport("gdi32.dll")] private static extern nint CreateCompatibleBitmap(nint dc, int width, int height);
	[DllImport("gdi32.dll")] private static extern nint SelectObject(nint dc, nint obj);
	[DllImport("gdi32.dll")] private static extern bool DeleteObject(nint obj);
	[DllImport("gdi32.dll")] private static extern bool DeleteDC(nint dc);
	[DllImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool BitBlt(nint dest, int x, int y, int width, int height, nint source, int sx, int sy, uint rop);
	[DllImport("gdi32.dll")] private static extern int GetDIBits(nint dc, nint bitmap, uint start, uint lines, [Out] byte[] bits, ref BitmapInfoHeader header, uint usage);
}
