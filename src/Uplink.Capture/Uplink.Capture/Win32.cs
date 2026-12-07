using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Uplink.Capture;

internal static class Win32
{
	internal struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;

		public int Width => Right - Left;

		public int Height => Bottom - Top;
	}

	internal struct BitmapInfoHeader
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

	internal struct BitmapInfo
	{
		public BitmapInfoHeader Header;

		public uint Colour0;

		public uint Colour1;

		public uint Colour2;
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	internal unsafe static nint FindWindow(string? className, string? windowName)
	{
		nint result;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(windowName))
		{
			void* _windowName_native = ptr;
			fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(className))
			{
				void* _className_native = ptr2;
				result = __PInvoke((ushort*)_className_native, (ushort*)_windowName_native);
			}
		}
		return result;
		[DllImport("user32.dll", EntryPoint = "FindWindowW", ExactSpelling = true)]
		unsafe static extern nint __PInvoke(ushort* __className_native, ushort* __windowName_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool IsWindow(nint hWnd)
	{
		return __PInvoke(hWnd) != 0;
		[DllImport("user32.dll", EntryPoint = "IsWindow", ExactSpelling = true)]
		static extern int __PInvoke(nint __hWnd_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool IsWindowVisible(nint hWnd)
	{
		return __PInvoke(hWnd) != 0;
		[DllImport("user32.dll", EntryPoint = "IsWindowVisible", ExactSpelling = true)]
		static extern int __PInvoke(nint __hWnd_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal unsafe static bool GetWindowRect(nint hWnd, out Rect rect)
	{
		rect = default;
		int num;
		fixed (Rect* _rect_native = &rect)
		{
			num = __PInvoke(hWnd, _rect_native);
		}
		return num != 0;
		[DllImport("user32.dll", EntryPoint = "GetWindowRect", ExactSpelling = true)]
		unsafe static extern int __PInvoke(nint __hWnd_native, Rect* __rect_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal unsafe static bool GetClientRect(nint hWnd, out Rect rect)
	{
		rect = default;
		int num;
		fixed (Rect* _rect_native = &rect)
		{
			num = __PInvoke(hWnd, _rect_native);
		}
		return num != 0;
		[DllImport("user32.dll", EntryPoint = "GetClientRect", ExactSpelling = true)]
		unsafe static extern int __PInvoke(nint __hWnd_native, Rect* __rect_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	internal unsafe static uint GetWindowThreadProcessId(nint hWnd, out uint processId)
	{
		processId = 0u;
		uint result;
		fixed (uint* _processId_native = &processId)
		{
			result = __PInvoke(hWnd, _processId_native);
		}
		return result;
		[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId", ExactSpelling = true)]
		unsafe static extern uint __PInvoke(nint __hWnd_native, uint* __processId_native);
	}

	[DllImport("user32.dll", ExactSpelling = true)]
	internal static extern nint GetForegroundWindow();

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool SetForegroundWindow(nint hWnd)
	{
		return __PInvoke(hWnd) != 0;
		[DllImport("user32.dll", EntryPoint = "SetForegroundWindow", ExactSpelling = true)]
		static extern int __PInvoke(nint __hWnd_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool IsIconic(nint hWnd)
	{
		return __PInvoke(hWnd) != 0;
		[DllImport("user32.dll", EntryPoint = "IsIconic", ExactSpelling = true)]
		static extern int __PInvoke(nint __hWnd_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool ShowWindow(nint hWnd, int command)
	{
		return __PInvoke(hWnd, command) != 0;
		[DllImport("user32.dll", EntryPoint = "ShowWindow", ExactSpelling = true)]
		static extern int __PInvoke(nint __hWnd_native, int __command_native);
	}

	[DllImport("user32.dll", ExactSpelling = true)]
	internal static extern nint GetWindow(nint hWnd, uint command);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", ExactSpelling = true)]
	internal static extern nint GetWindowLongPtr(nint hWnd, int index);

	[DllImport("user32.dll", EntryPoint = "GetWindowTextW", ExactSpelling = true)]
	internal unsafe static extern int GetWindowText(nint hWnd, char* text, int max);

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	internal unsafe static int DwmGetWindowAttributeRect(nint hWnd, int attribute, out Rect value, int size)
	{
		value = default;
		int result;
		fixed (Rect* _value_native = &value)
		{
			result = __PInvoke(hWnd, attribute, _value_native, size);
		}
		return result;
		[DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute", ExactSpelling = true)]
		unsafe static extern int __PInvoke(nint __hWnd_native, int __attribute_native, Rect* __value_native, int __size_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	internal unsafe static int DwmGetWindowAttributeInt(nint hWnd, int attribute, out int value, int size)
	{
		value = 0;
		int result;
		fixed (int* _value_native = &value)
		{
			result = __PInvoke(hWnd, attribute, _value_native, size);
		}
		return result;
		[DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute", ExactSpelling = true)]
		unsafe static extern int __PInvoke(nint __hWnd_native, int __attribute_native, int* __value_native, int __size_native);
	}

	[DllImport("user32.dll", ExactSpelling = true)]
	internal static extern nint GetDC(nint hWnd);

	[DllImport("user32.dll", ExactSpelling = true)]
	internal static extern int ReleaseDC(nint hWnd, nint hdc);

	[DllImport("gdi32.dll", ExactSpelling = true)]
	internal static extern nint CreateCompatibleDC(nint hdc);

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool DeleteDC(nint hdc)
	{
		return __PInvoke(hdc) != 0;
		[DllImport("gdi32.dll", EntryPoint = "DeleteDC", ExactSpelling = true)]
		static extern int __PInvoke(nint __hdc_native);
	}

	[DllImport("gdi32.dll", ExactSpelling = true)]
	internal static extern nint SelectObject(nint hdc, nint hObject);

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool DeleteObject(nint hObject)
	{
		return __PInvoke(hObject) != 0;
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject", ExactSpelling = true)]
		static extern int __PInvoke(nint __hObject_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	internal unsafe static nint CreateDIBSection(nint hdc, ref BitmapInfo bmi, uint usage, out nint bits, nint section, uint offset)
	{
		bits = 0;
		nint result;
		fixed (nint* _bits_native = &bits)
		{
			fixed (BitmapInfo* _bmi_native = &bmi)
			{
				result = __PInvoke(hdc, _bmi_native, usage, _bits_native, section, offset);
			}
		}
		return result;
		[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection", ExactSpelling = true)]
		unsafe static extern nint __PInvoke(nint __hdc_native, BitmapInfo* __bmi_native, uint __usage_native, nint* __bits_native, nint __section_native, uint __offset_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static bool BitBlt(nint dest, int xDest, int yDest, int w, int h, nint src, int xSrc, int ySrc, uint rop)
	{
		Marshal.SetLastSystemError(0);
		int num = __PInvoke(dest, xDest, yDest, w, h, src, xSrc, ySrc, rop);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
		[DllImport("gdi32.dll", EntryPoint = "BitBlt", ExactSpelling = true)]
		static extern int __PInvoke(nint __dest_native, int __xDest_native, int __yDest_native, int __w_native, int __h_native, nint __src_native, int __xSrc_native, int __ySrc_native, uint __rop_native);
	}
}
