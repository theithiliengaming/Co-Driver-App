using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Avalonia.Controls;

namespace Uplink.Panel.Interop;

public static class Win32ClickThrough
{
	public static nint Style(nint ex, bool clickThrough)
	{
		if (!clickThrough)
		{
			return (ex | 0x80000) & ~(nint)134217760;
		}
		return ex | 0x80000 | 0x20 | 0x8000000;
	}

	public static void Apply(Window window, bool clickThrough)
	{
		if (1 == 0)
		{
		}
		nint num = window.TryGetPlatformHandle()?.Handle ?? 0;
		if (num == 0)
		{
			return;
		}
		if (!System.OperatingSystem.IsWindows())
		{
			// Uplink for Linux (v2.0): an empty X11 input shape lets the mouse through to the game.
			Uplink.Capture.X11.ClickThrough(num, clickThrough);
			return;
		}
		nint windowLongPtrW = GetWindowLongPtrW(num, -20);
		if (windowLongPtrW != 0 || Marshal.GetLastWin32Error() == 0)
		{
			nint num2 = Style(windowLongPtrW, clickThrough);
			if (num2 != windowLongPtrW)
			{
				SetWindowLongPtrW(num, -20, num2);
			}
		}
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	private static nint GetWindowLongPtrW(nint hWnd, int nIndex)
	{
		Marshal.SetLastSystemError(0);
		nint result = __PInvoke(hWnd, nIndex);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
		[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", ExactSpelling = true)]
		static extern nint __PInvoke(nint __hWnd_native, int __nIndex_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	private static nint SetWindowLongPtrW(nint hWnd, int nIndex, nint dwNewLong)
	{
		Marshal.SetLastSystemError(0);
		nint result = __PInvoke(hWnd, nIndex, dwNewLong);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
		[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", ExactSpelling = true)]
		static extern nint __PInvoke(nint __hWnd_native, int __nIndex_native, nint __dwNewLong_native);
	}
}
