using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Uplink.Capture;

/// <summary>
/// Uplink for Linux (v2.0): the X11 calls Uplink needs to find Star Citizen's window (Wine, Lutris or Proton) and read the
/// r_DisplayInfo corner. Uplink keeps its own display connection, used under one lock (Avalonia has its own). X errors
/// (a window closing between two calls) are caught by a handler that records them, so they never end the app.
/// </summary>
public static class X11
{
	private const string Lib = "libX11.so.6";

	[DllImport(Lib)] private static extern int XInitThreads();
	[DllImport(Lib)] private static extern nint XOpenDisplay(nint name);
	[DllImport(Lib)] private static extern nint XDefaultRootWindow(nint display);
	[DllImport(Lib)] private static extern nint XInternAtom(nint display, string name, bool onlyIfExists);
	[DllImport(Lib)] private static extern int XGetWindowProperty(nint display, nint window, nint property, nint offset, nint length, bool delete, nint reqType,
		out nint actualType, out int actualFormat, out nint items, out nint bytesAfter, out nint prop);
	[DllImport(Lib)] private static extern int XFree(nint data);
	[DllImport(Lib)] private static extern int XGetWindowAttributes(nint display, nint window, nint attributes);
	[DllImport(Lib)] private static extern bool XTranslateCoordinates(nint display, nint src, nint dest, int x, int y, out int destX, out int destY, out nint child);
	[DllImport(Lib)] private static extern nint XGetImage(nint display, nint drawable, int x, int y, uint width, uint height, nuint planeMask, int format);
	[DllImport(Lib)] private static extern int XSync(nint display, bool discard);
	[DllImport(Lib)] private static extern nint XSetErrorHandler(ErrorHandler handler);

	private delegate int ErrorHandler(nint display, nint error);

	private const int ZPixmap = 2;
	private const int IsViewable = 2;
	private static readonly nuint AllPlanes = nuint.MaxValue;

	private static readonly object Gate = new();
	private static nint _display;
	private static bool _tried;
	private static int _errors;
	private static readonly ErrorHandler OnError = (_, _) => { _errors++; return 0; };

	/// <summary>Whether Uplink can talk to an X server (an X11 desktop, or XWayland).</summary>
	public static bool Available { get { lock (Gate) return Open(); } }

	private static bool Open()
	{
		if (_display != 0) return true;
		if (_tried || !OperatingSystem.IsLinux()) return false;
		_tried = true;
		try
		{
			XInitThreads();
			XSetErrorHandler(OnError);
			_display = XOpenDisplay(0);
		}
		catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { _display = 0; }
		return _display != 0;
	}

	[DllImport(Lib)] private static extern int XQueryKeymap(nint display, byte[] keys);
	[DllImport(Lib)] private static extern byte XKeysymToKeycode(nint display, nint keysym);
	[DllImport(Lib)] private static extern bool XQueryPointer(nint display, nint window, out nint root, out nint child, out int rootX, out int rootY, out int winX, out int winY, out uint mask);

	private static readonly byte[] _keys = new byte[32];
	private static long _keysAt = -1;
	private static uint _buttons;
	private static readonly Dictionary<int, byte[]> _codes = new();

	/// <summary>
	/// Whether a key is held now, anywhere on the desktop, named by its Windows virtual-key code (so hotkeys saved on Windows
	/// work unchanged). The keyboard is read at most every 10 ms. Mouse middle button is VK 4; thumb buttons and
	/// joysticks aren't read on Linux yet.
	/// </summary>
	public static bool KeyDown(int virtualKey)
	{
		lock (Gate)
		{
			if (!Open()) return false;
			long now = Environment.TickCount64;
			if (now - _keysAt >= 10)
			{
				XQueryKeymap(_display, _keys);
				_buttons = XQueryPointer(_display, XDefaultRootWindow(_display), out _, out _, out _, out _, out _, out _, out uint mask) ? mask : 0;
				_keysAt = now;
			}
			if (virtualKey == 4) return (_buttons & (1u << 9)) != 0;
			if (!_codes.TryGetValue(virtualKey, out byte[]? codes))
			{
				List<byte> found = new();
				foreach (int sym in KeysymsOf(virtualKey)) if (XKeysymToKeycode(_display, sym) is byte code and > 0) found.Add(code);
				_codes[virtualKey] = codes = found.ToArray();
			}
			foreach (byte code in codes) if ((_keys[code >> 3] & (1 << (code & 7))) != 0) return true;
			return false;
		}
	}

	/// <summary>The X keysyms for a Windows virtual-key code (both sides for Shift, Ctrl, Alt and the Windows key).</summary>
	public static int[] KeysymsOf(int vk) => vk switch
	{
		>= 0x41 and <= 0x5A => new[] { vk + 0x20 },                // A-Z: keysyms are the lower-case letters
		>= 0x30 and <= 0x39 => new[] { vk },                       // 0-9
		>= 0x70 and <= 0x87 => new[] { 0xFFBE + (vk - 0x70) },     // F1-F24
		>= 0x60 and <= 0x69 => new[] { 0xFFB0 + (vk - 0x60) },     // numpad 0-9
		0x10 or 0xA0 or 0xA1 => vk == 0xA0 ? new[] { 0xFFE1 } : vk == 0xA1 ? new[] { 0xFFE2 } : new[] { 0xFFE1, 0xFFE2 },
		0x11 or 0xA2 or 0xA3 => vk == 0xA2 ? new[] { 0xFFE3 } : vk == 0xA3 ? new[] { 0xFFE4 } : new[] { 0xFFE3, 0xFFE4 },
		0x12 or 0xA4 or 0xA5 => vk == 0xA4 ? new[] { 0xFFE9 } : vk == 0xA5 ? new[] { 0xFFEA, 0xFE03 } : new[] { 0xFFE9, 0xFFEA, 0xFE03 },
		0x5B => new[] { 0xFFEB }, 0x5C => new[] { 0xFFEC },
		0x08 => new[] { 0xFF08 }, 0x09 => new[] { 0xFF09 }, 0x0D => new[] { 0xFF0D, 0xFF8D }, 0x13 => new[] { 0xFF13 }, 0x1B => new[] { 0xFF1B }, 0x20 => new[] { 0x20 },
		0x21 => new[] { 0xFF55 }, 0x22 => new[] { 0xFF56 }, 0x23 => new[] { 0xFF57 }, 0x24 => new[] { 0xFF50 },
		0x25 => new[] { 0xFF51 }, 0x26 => new[] { 0xFF52 }, 0x27 => new[] { 0xFF53 }, 0x28 => new[] { 0xFF54 },
		0x2C => new[] { 0xFF61 }, 0x2D => new[] { 0xFF63 }, 0x2E => new[] { 0xFFFF }, 0x91 => new[] { 0xFF14 },
		0x6A => new[] { 0xFFAA }, 0x6B => new[] { 0xFFAB }, 0x6D => new[] { 0xFFAD }, 0x6E => new[] { 0xFFAE }, 0x6F => new[] { 0xFFAF },
		0xBA => new[] { 0x3B }, 0xBB => new[] { 0x3D }, 0xBC => new[] { 0x2C }, 0xBD => new[] { 0x2D }, 0xBE => new[] { 0x2E }, 0xBF => new[] { 0x2F },
		0xC0 => new[] { 0x60 }, 0xDB => new[] { 0x5B }, 0xDC => new[] { 0x5C }, 0xDD => new[] { 0x5D }, 0xDE => new[] { 0x27 },
		_ => Array.Empty<int>()
	};

	[DllImport("libXext.so.6")] private static extern void XShapeCombineRectangles(nint display, nint window, int kind, int x, int y, nint rects, int count, int op, int ordering);
	[DllImport("libXext.so.6")] private static extern void XShapeCombineMask(nint display, nint window, int kind, int x, int y, nint mask, int op);
	[DllImport(Lib)] private static extern int XFlush(nint display);

	/// <summary>Where the mouse is on the screen, or null without X11.</summary>
	public static (int X, int Y)? Pointer()
	{
		lock (Gate)
		{
			if (!Open()) return null;
			return XQueryPointer(_display, XDefaultRootWindow(_display), out _, out _, out int x, out int y, out _, out _, out _) ? (x, y) : null;
		}
	}

	/// <summary>
	/// Makes a window let the mouse through (an empty input shape) or take it again, for Uplink's panels on the game.
	/// </summary>
	public static void ClickThrough(nint window, bool through)
	{
		lock (Gate)
		{
			if (!Open() || window == 0) return;
			const int ShapeInput = 2, ShapeSet = 0;
			try
			{
				if (through) XShapeCombineRectangles(_display, window, ShapeInput, 0, 0, 0, 0, ShapeSet, 0);
				else XShapeCombineMask(_display, window, ShapeInput, 0, 0, 0, ShapeSet);
				XFlush(_display);
			}
			catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { }
		}
	}

	/// <summary>One top-level window: its id, title, class, process id, place on the screen and size.</summary>
	public readonly record struct Window(nint Id, string Title, string Class, int ProcessId, int X, int Y, int Width, int Height, bool Viewable);

	/// <summary>Every top-level window the window manager lists (_NET_CLIENT_LIST), bottom to top.</summary>
	public static List<Window> Windows()
	{
		List<Window> list = new();
		lock (Gate)
		{
			if (!Open()) return list;
			nint root = XDefaultRootWindow(_display);
			foreach (nint id in Ids(root, "_NET_CLIENT_LIST_STACKING") is { Count: > 0 } stack ? stack : Ids(root, "_NET_CLIENT_LIST"))
				if (Describe(id) is { } w) list.Add(w);
		}
		return list;
	}

	/// <summary>One window, or null when it's gone.</summary>
	public static Window? Find(nint id)
	{
		lock (Gate) return Open() ? Describe(id) : null;
	}

	/// <summary>The window in front (_NET_ACTIVE_WINDOW), or 0.</summary>
	public static nint Active()
	{
		lock (Gate)
		{
			if (!Open()) return 0;
			List<nint> ids = Ids(XDefaultRootWindow(_display), "_NET_ACTIVE_WINDOW");
			return ids.Count > 0 ? ids[0] : 0;
		}
	}

	private static Window? Describe(nint id)
	{
		int before = _errors;
		nint attrs = Marshal.AllocHGlobal(256);
		try
		{
			if (XGetWindowAttributes(_display, id, attrs) == 0 || _errors != before) return null;
			// XWindowAttributes (LP64): x 0, y 4, width 8, height 12, ..., map_state 92.
			int width = Marshal.ReadInt32(attrs, 8), height = Marshal.ReadInt32(attrs, 12), mapState = Marshal.ReadInt32(attrs, 92);
			if (!XTranslateCoordinates(_display, id, XDefaultRootWindow(_display), 0, 0, out int x, out int y, out _) || _errors != before) return null;
			List<nint> pid = Ids(id, "_NET_WM_PID", cardinal: true);
			return new Window(id, Text(id, "_NET_WM_NAME") ?? Text(id, "WM_NAME") ?? "", Text(id, "WM_CLASS") ?? "", pid.Count > 0 ? (int)pid[0] : 0, x, y, width, height, mapState == IsViewable);
		}
		finally { Marshal.FreeHGlobal(attrs); }
	}

	/// <summary>A list of window ids (or numbers) from a 32-bit property.</summary>
	private static List<nint> Ids(nint window, string property, bool cardinal = false)
	{
		List<nint> ids = new();
		if (XGetWindowProperty(_display, window, XInternAtom(_display, property, false), 0, 4096, false, 0, out _, out int format, out nint items, out _, out nint prop) != 0 || prop == 0)
			return ids;
		try
		{
			// Format 32 properties come as C longs (8 bytes on 64-bit Linux).
			if (format == 32)
				for (int i = 0; i < (int)items; i++) ids.Add(Marshal.ReadIntPtr(prop, i * IntPtr.Size));
		}
		finally { XFree(prop); }
		return ids;
	}

	/// <summary>A text property (UTF-8 or Latin-1); WM_CLASS's two parts are joined with a dot.</summary>
	private static string? Text(nint window, string property)
	{
		if (XGetWindowProperty(_display, window, XInternAtom(_display, property, false), 0, 1024, false, 0, out _, out int format, out nint items, out _, out nint prop) != 0 || prop == 0)
			return null;
		try
		{
			if (format != 8 || items == 0) return null;
			byte[] bytes = new byte[(int)items];
			Marshal.Copy(prop, bytes, 0, bytes.Length);
			return Encoding.UTF8.GetString(bytes).TrimEnd('\0').Replace('\0', '.');
		}
		finally { XFree(prop); }
	}

	/// <summary>The process name for a process id (/proc/&lt;pid&gt;/comm; Wine shows the .exe name).</summary>
	public static string ProcessName(int pid)
	{
		try { return pid > 0 ? File.ReadAllText($"/proc/{pid}/comm").Trim() : ""; }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; }
	}

	/// <summary>
	/// Copies part of a window (or, with window 0, of the screen) into a BGRA buffer, alpha set. False when the window is
	/// gone, the area falls outside it, or the X server can't give 32-bit pixels.
	/// </summary>
	public static bool Grab(nint window, int x, int y, int width, int height, byte[] bgra)
	{
		lock (Gate)
		{
			if (!Open()) return false;
			int before = _errors;
			nint drawable = window != 0 ? window : XDefaultRootWindow(_display);
			nint image = XGetImage(_display, drawable, x, y, (uint)width, (uint)height, AllPlanes, ZPixmap);
			XSync(_display, false);
			if (image == 0 || _errors != before) { if (image != 0) Destroy(image); return false; }
			try
			{
				// XImage (LP64): width 0, height 4, ..., data 16, ..., bytes_per_line 44, bits_per_pixel 48.
				nint data = Marshal.ReadIntPtr(image, 16);
				int stride = Marshal.ReadInt32(image, 44), bits = Marshal.ReadInt32(image, 48);
				if (data == 0 || bits != 32) return false;
				for (int row = 0; row < height; row++)
				{
					Marshal.Copy(data + row * stride, bgra, row * width * 4, width * 4);
					for (int i = row * width * 4 + 3; i < (row + 1) * width * 4; i += 4) bgra[i] = 255;
				}
				return true;
			}
			finally { Destroy(image); }
		}
	}

	private static void Destroy(nint image)
	{
		nint data = Marshal.ReadIntPtr(image, 16);
		if (data != 0) XFree(data);
		XFree(image);
	}
}
