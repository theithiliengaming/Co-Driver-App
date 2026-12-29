using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace Uplink.Panel.Interop;

/// <summary>
/// v2.0.6: every stick, throttle, pedal set and gamepad, read through Windows Raw Input on a thread of its own, with the
/// game in front (input sink). Each device's newest report is kept as it comes and read through the HID parser only when
/// asked (about 30 times a second), not on every report. Nothing is written down here. The approach follows
/// CitizenSpooner's Spooner Systems; the code is Uplink's own. Windows only: elsewhere it finds no devices.
/// </summary>
public sealed class StickReader : IDisposable
{
	/// <summary>One device: its name (with its USB vendor and product ids), and its axes and buttons now.</summary>
	public sealed class Device
	{
		public string Name = "";
		public int Vendor, Product;
		public IntPtr Parsed;
		public byte[]? Report;
		public byte[] Caps = Array.Empty<byte>();
		public int ValueCaps;
		public readonly Dictionary<string, double> Axes = new();
		public readonly HashSet<string> Buttons = new();
		public DateTime LastUtc;
	}

	private readonly object _gate = new();
	private readonly Dictionary<IntPtr, Device> _devices = new();
	private Thread? _thread;
	private IntPtr _window;
	private uint _threadId;
	private WndProc? _proc;
	private volatile bool _running;

	public string? Problem { get; private set; }

	public void Start()
	{
		if (_running || !OperatingSystem.IsWindows()) return;
		_running = true;
		_thread = new Thread(Loop) { IsBackground = true, Name = "Uplink stick reader" };
		_thread.Start();
	}

	public void Stop()
	{
		if (!_running) return;
		_running = false;
		if (_threadId != 0) PostThreadMessageW(_threadId, 0x0012, IntPtr.Zero, IntPtr.Zero); // WM_QUIT
		_thread?.Join(1000);
		lock (_gate)
		{
			foreach (Device d in _devices.Values) if (d.Parsed != IntPtr.Zero) Marshal.FreeHGlobal(d.Parsed);
			_devices.Clear();
		}
	}

	public void Dispose() => Stop();

	/// <summary>The devices heard from, with their axes (-1..1) and held buttons parsed from their newest reports.</summary>
	public List<Device> Read()
	{
		lock (_gate)
		{
			foreach (Device d in _devices.Values) Parse(d);
			return _devices.Values.OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase).ToList();
		}
	}

	private void Loop()
	{
		try
		{
			_threadId = GetCurrentThreadId();
			_proc = Proc;
			var wc = new WNDCLASSEXW { cbSize = (uint)Marshal.SizeOf<WNDCLASSEXW>(), lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_proc), hInstance = GetModuleHandleW(null), lpszClassName = "UplinkStickReader" };
			RegisterClassExW(ref wc);
			_window = CreateWindowExW(0, "UplinkStickReader", "", 0, 0, 0, 0, 0, new IntPtr(-3), IntPtr.Zero, wc.hInstance, IntPtr.Zero); // HWND_MESSAGE
			if (_window == IntPtr.Zero) { Problem = "couldn't open a window for the sticks"; return; }
			// Joysticks (4), gamepads (5) and multi-axis controllers (8); with the game in front (INPUTSINK), and told of plugging in and out.
			var want = new[] { 4, 5, 8 }.Select(u => new RAWINPUTDEVICE { usUsagePage = 1, usUsage = (ushort)u, dwFlags = 0x100 | 0x2000, hwndTarget = _window }).ToArray();
			if (!RegisterRawInputDevices(want, (uint)want.Length, (uint)Marshal.SizeOf<RAWINPUTDEVICE>())) Problem = "Windows didn't let Uplink listen to the sticks (" + Marshal.GetLastWin32Error() + ")";
			while (_running && GetMessageW(out MSG m, IntPtr.Zero, 0, 0) > 0)
			{
				TranslateMessage(ref m);
				DispatchMessageW(ref m);
			}
		}
		catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or ExternalException) { Problem = "the sticks can't be read here (" + ex.Message + ")"; }
		finally
		{
			if (_window != IntPtr.Zero) DestroyWindow(_window);
			_window = IntPtr.Zero;
		}
	}

	private IntPtr Proc(IntPtr h, uint msg, IntPtr w, IntPtr l)
	{
		if (msg == 0x00FF) Input(l); // WM_INPUT
		else if (msg == 0x00FE && w.ToInt64() == 2) lock (_gate) { if (_devices.Remove(l, out Device? gone) && gone.Parsed != IntPtr.Zero) Marshal.FreeHGlobal(gone.Parsed); } // WM_INPUT_DEVICE_CHANGE: removed
		return DefWindowProcW(h, msg, w, l);
	}

	private void Input(IntPtr handle)
	{
		int header = IntPtr.Size == 8 ? 24 : 16;
		uint size = 0;
		GetRawInputData(handle, 0x10000003, IntPtr.Zero, ref size, (uint)header);
		if (size == 0 || size > 1 << 16) return;
		IntPtr buf = Marshal.AllocHGlobal((int)size);
		try
		{
			if (GetRawInputData(handle, 0x10000003, buf, ref size, (uint)header) != size || Marshal.ReadInt32(buf) != 2) return; // RIM_TYPEHID
			IntPtr device = Marshal.ReadIntPtr(buf, 8);
			int each = Marshal.ReadInt32(buf, header), count = Marshal.ReadInt32(buf, header + 4);
			if (each <= 0 || count <= 0 || header + 8 + each * count > size) return;
			var report = new byte[each];
			Marshal.Copy(buf + header + 8 + each * (count - 1), report, 0, each); // the newest of them
			lock (_gate)
			{
				if (!_devices.TryGetValue(device, out Device? d)) { d = Open(device); if (d == null) return; _devices[device] = d; }
				d.Report = report;
				d.LastUtc = DateTime.UtcNow;
			}
		}
		finally { Marshal.FreeHGlobal(buf); }
	}

	private static Device? Open(IntPtr device)
	{
		var d = new Device();
		uint n = 0;
		GetRawInputDeviceInfoW(device, 0x20000007, IntPtr.Zero, ref n); // RIDI_DEVICENAME (characters)
		if (n > 0 && n < 4096)
		{
			IntPtr nb = Marshal.AllocHGlobal((int)n * 2);
			try { GetRawInputDeviceInfoW(device, 0x20000007, nb, ref n); d.Name = Marshal.PtrToStringUni(nb) ?? ""; }
			finally { Marshal.FreeHGlobal(nb); }
		}
		string up = d.Name.ToUpperInvariant();
		d.Vendor = Hex(up, "VID_");
		d.Product = Hex(up, "PID_");
		uint ps = 0;
		GetRawInputDeviceInfoW(device, 0x20000005, IntPtr.Zero, ref ps); // RIDI_PREPARSEDDATA (bytes)
		if (ps == 0 || ps > 1 << 20) return null;
		d.Parsed = Marshal.AllocHGlobal((int)ps);
		if (GetRawInputDeviceInfoW(device, 0x20000005, d.Parsed, ref ps) == unchecked((uint)-1)) { Marshal.FreeHGlobal(d.Parsed); return null; }
		var caps = new byte[64];
		if (HidP_GetCaps(d.Parsed, caps) != Success) { Marshal.FreeHGlobal(d.Parsed); return null; }
		ushort values = BitConverter.ToUInt16(caps, 2 * (5 + 17 + 2)); // NumberInputValueCaps
		if (values > 0)
		{
			d.Caps = new byte[72 * values];
			ushort len = values;
			if (HidP_GetValueCaps(0, d.Caps, ref len, d.Parsed) == Success) d.ValueCaps = len;
		}
		return d;
	}

	private const int Success = 0x00110000;

	/// <summary>Reads a device's newest report: its axes by Star Citizen's names (x, y, z, rotx, roty, rotz, slider1, slider2), hats, and buttons.</summary>
	private static void Parse(Device d)
	{
		if (d.Report is not { } report || d.Parsed == IntPtr.Zero) return;
		d.Axes.Clear();
		d.Buttons.Clear();
		int sliders = 0, hats = 0;
		for (int i = 0; i < d.ValueCaps; i++)
		{
			int o = i * 72;
			ushort page = BitConverter.ToUInt16(d.Caps, o), link = BitConverter.ToUInt16(d.Caps, o + 6), bits = BitConverter.ToUInt16(d.Caps, o + 18);
			bool range = d.Caps[o + 12] != 0;
			int min = BitConverter.ToInt32(d.Caps, o + 40), max = BitConverter.ToInt32(d.Caps, o + 44);
			ushort first = BitConverter.ToUInt16(d.Caps, o + 56), last = range ? BitConverter.ToUInt16(d.Caps, o + 58) : first;
			if (page != 1) continue;
			if (max <= min && bits is > 0 and < 32) { min = 0; max = (1 << bits) - 1; }
			for (ushort usage = first; usage <= last && usage >= first; usage++)
			{
				if (HidP_GetUsageValue(0, page, link, usage, out uint raw, d.Parsed, report, (uint)report.Length) != Success) continue;
				if (usage == 0x39)
				{
					// A hat: 8 ways (0 = up), anything else is resting.
					long hat = raw - min;
					int n = ++hats;
					if (max - min >= 7 && hat is >= 0 and <= 7)
					{
						if (hat is 7 or 0 or 1) d.Buttons.Add($"hat{n}_up");
						if (hat is 1 or 2 or 3) d.Buttons.Add($"hat{n}_right");
						if (hat is 3 or 4 or 5) d.Buttons.Add($"hat{n}_down");
						if (hat is 5 or 6 or 7) d.Buttons.Add($"hat{n}_left");
					}
					continue;
				}
				string? name = usage switch { 0x30 => "x", 0x31 => "y", 0x32 => "z", 0x33 => "rotx", 0x34 => "roty", 0x35 => "rotz", 0x36 or 0x37 => "slider" + (++sliders), _ => null };
				if (name == null || max <= min) continue;
				long v = raw;
				if (min < 0 && bits is > 0 and < 32 && (v & (1L << (bits - 1))) != 0) v -= 1L << bits; // signed
				d.Axes[name] = Math.Clamp((v - min) * 2.0 / (max - min) - 1, -1, 1);
			}
		}
		var pressed = new ushort[256];
		uint count = (uint)pressed.Length;
		if (HidP_GetUsages(0, 9, 0, pressed, ref count, d.Parsed, report, (uint)report.Length) == Success)
			for (int i = 0; i < count; i++) d.Buttons.Add("button" + pressed[i]);
	}

	private static int Hex(string name, string key)
	{
		int at = name.IndexOf(key, StringComparison.Ordinal);
		return at >= 0 && at + key.Length + 4 <= name.Length && int.TryParse(name.AsSpan(at + key.Length, 4), System.Globalization.NumberStyles.HexNumber, null, out int v) ? v : 0;
	}

	/// <summary>True when a key or mouse button is held (Windows virtual-key code).</summary>
	public static bool Held(int vk) => OperatingSystem.IsWindows() && (GetAsyncKeyState(vk) & 0x8000) != 0;

	private static DateTime _frontChecked;
	private static bool _front;

	/// <summary>True when Star Citizen is the window in front (checked at most twice a second).</summary>
	public static bool GameInFront()
	{
		if (!OperatingSystem.IsWindows()) return false;
		if ((DateTime.UtcNow - _frontChecked).TotalMilliseconds < 500) return _front;
		_frontChecked = DateTime.UtcNow;
		try
		{
			GetWindowThreadProcessId(GetForegroundWindow(), out uint pid);
			using Process p = Process.GetProcessById((int)pid);
			_front = p.ProcessName.StartsWith("StarCitizen", StringComparison.OrdinalIgnoreCase);
		}
		catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { _front = false; }
		return _front;
	}

	private delegate IntPtr WndProc(IntPtr h, uint msg, IntPtr w, IntPtr l);

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WNDCLASSEXW
	{
		public uint cbSize, style;
		public IntPtr lpfnWndProc;
		public int cbClsExtra, cbWndExtra;
		public IntPtr hInstance, hIcon, hCursor, hbrBackground;
		public string? lpszMenuName, lpszClassName;
		public IntPtr hIconSm;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct RAWINPUTDEVICE { public ushort usUsagePage, usUsage; public uint dwFlags; public IntPtr hwndTarget; }

	[StructLayout(LayoutKind.Sequential)]
	private struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam, lParam; public uint time; public int x, y; }

	[DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern ushort RegisterClassExW(ref WNDCLASSEXW wc);
	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern IntPtr CreateWindowExW(uint ex, string cls, string name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param);
	[DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr h);
	[DllImport("user32.dll")] private static extern IntPtr DefWindowProcW(IntPtr h, uint msg, IntPtr w, IntPtr l);
	[DllImport("user32.dll")] private static extern int GetMessageW(out MSG m, IntPtr h, uint min, uint max);
	[DllImport("user32.dll")] private static extern bool TranslateMessage(ref MSG m);
	[DllImport("user32.dll")] private static extern IntPtr DispatchMessageW(ref MSG m);
	[DllImport("user32.dll")] private static extern bool PostThreadMessageW(uint thread, uint msg, IntPtr w, IntPtr l);
	[DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr GetModuleHandleW(string? name);
	[DllImport("user32.dll", SetLastError = true)] private static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] d, uint n, uint size);
	[DllImport("user32.dll")] private static extern uint GetRawInputData(IntPtr h, uint cmd, IntPtr data, ref uint size, uint header);
	[DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern uint GetRawInputDeviceInfoW(IntPtr dev, uint cmd, IntPtr data, ref uint size);
	[DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vk);
	[DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
	[DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
	[DllImport("hid.dll")] private static extern int HidP_GetCaps(IntPtr pp, byte[] caps);
	[DllImport("hid.dll")] private static extern int HidP_GetValueCaps(int type, byte[] caps, ref ushort len, IntPtr pp);
	[DllImport("hid.dll")] private static extern int HidP_GetUsageValue(int type, ushort page, ushort link, ushort usage, out uint value, IntPtr pp, byte[] report, uint len);
	[DllImport("hid.dll")] private static extern int HidP_GetUsages(int type, ushort page, ushort link, ushort[] list, ref uint len, IntPtr pp, byte[] report, uint len2);
}
