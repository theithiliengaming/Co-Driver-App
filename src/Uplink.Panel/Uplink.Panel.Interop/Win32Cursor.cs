using System;
using System.Runtime.InteropServices;

namespace Uplink.Panel.Interop;

/// <summary>Where the mouse cursor is on the screen (in screen pixels), for things that react to it while their windows are click-through.</summary>
public static class Win32Cursor
{
	[StructLayout(LayoutKind.Sequential)]
	private struct POINT
	{
		public int X;
		public int Y;
	}

	[DllImport("user32.dll", SetLastError = false)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetCursorPos(out POINT point);

	/// <summary>The cursor's screen position, or null when it can't be read (not on Windows).</summary>
	public static (int X, int Y)? Position()
	{
		if (!OperatingSystem.IsWindows()) return Uplink.Capture.X11.Pointer();
		try { return GetCursorPos(out POINT p) ? (p.X, p.Y) : null; }
		catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { return null; }
	}
}
