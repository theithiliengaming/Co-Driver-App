using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;

namespace Uplink.Panel.Interop;

/// <summary>
/// Keeps the panels above the game. In borderless (windowed fullscreen) mode Star Citizen's window can come in front of
/// other always-on-top windows when it's clicked or regains focus, so the panels are put back on top now and then.
/// </summary>
public static class Win32Topmost
{
	private static readonly nint HwndTopmost = new nint(-1);
	private const uint SwpNoSize = 0x0001, SwpNoMove = 0x0002, SwpNoActivate = 0x0010, SwpNoOwnerZOrder = 0x0200;

	[DllImport("user32.dll", SetLastError = false)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

	/// <summary>Puts the window back at the top of the always-on-top windows, without taking focus or moving it.</summary>
	public static void Raise(Window? window)
	{
		if (window is not { IsVisible: true } || !OperatingSystem.IsWindows()) return;
		nint h = window.TryGetPlatformHandle()?.Handle ?? 0;
		if (h == 0) return;
		try { SetWindowPos(h, HwndTopmost, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate | SwpNoOwnerZOrder); }
		catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { }
	}
}
