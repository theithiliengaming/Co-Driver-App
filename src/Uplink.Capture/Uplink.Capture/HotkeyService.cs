using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Uplink.Capture;

public sealed class HotkeyService : IDisposable
{
	private sealed class Registration(int VirtualKey, HotkeyModifiers Modifiers, Action Callback) : IEquatable<Registration>
	{
		[CompilerGenerated]
		private readonly int VirtualKey__BackingField = VirtualKey;

		[CompilerGenerated]
		private readonly HotkeyModifiers Modifiers__BackingField = Modifiers;

		[CompilerGenerated]
		private readonly Action Callback__BackingField = Callback;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Registration);
			}
		}

		public int VirtualKey
		{
			[CompilerGenerated]
			get
			{
				return VirtualKey__BackingField;
			}
		}

		public HotkeyModifiers Modifiers
		{
			[CompilerGenerated]
			get
			{
				return Modifiers__BackingField;
			}
		}

		public Action Callback
		{
			[CompilerGenerated]
			get
			{
				return Callback__BackingField;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Registration");
			stringBuilder.Append(" { ");
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append("VirtualKey = ");
			builder.Append(VirtualKey.ToString());
			builder.Append(", Modifiers = ");
			builder.Append(Modifiers.ToString());
			builder.Append(", Callback = ");
			builder.Append(Callback);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Registration? left, Registration? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Registration? left, Registration? right)
		{
			if ((object)left != right)
			{
				return left?.Equals(right) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(VirtualKey__BackingField)) * -1521134295 + EqualityComparer<HotkeyModifiers>.Default.GetHashCode(Modifiers__BackingField)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(Callback__BackingField);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Registration);
		}

		[CompilerGenerated]
		public bool Equals(Registration? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(VirtualKey__BackingField, other.VirtualKey__BackingField) && EqualityComparer<HotkeyModifiers>.Default.Equals(Modifiers__BackingField, other.Modifiers__BackingField))
				{
					return EqualityComparer<Action>.Default.Equals(Callback__BackingField, other.Callback__BackingField);
				}
				return false;
			}
			return true;
		}
	}

	private readonly ConcurrentDictionary<string, Registration> _registered = new ConcurrentDictionary<string, Registration>(StringComparer.OrdinalIgnoreCase);

	private CancellationTokenSource? _cts;

	private Task? _loop;

	[DllImport("user32.dll", ExactSpelling = true)]
	private static extern short GetAsyncKeyState(int vKey);

	public void Register(string id, HotkeyBinding binding, Action callback)
	{
		ArgumentNullException.ThrowIfNull(binding, "binding");
		ArgumentNullException.ThrowIfNull(callback, "callback");
		_registered[id] = new Registration(ParseVirtualKey(binding.Key), binding.Modifiers, callback);
	}

	public void Start()
	{
		if (_loop == null)
		{
			_cts = new CancellationTokenSource();
			_loop = Task.Run(() => LoopAsync(_cts.Token));
		}
	}

	public void Stop()
	{
		if (_loop != null)
		{
			_cts.Cancel();
			try
			{
				_loop.Wait(TimeSpan.FromSeconds(1L));
			}
			catch (AggregateException)
			{
			}
			_cts.Dispose();
			_cts = null;
			_loop = null;
		}
	}

	private async Task LoopAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				await Task.Delay(50, token).ConfigureAwait(continueOnCapturedContext: false);
				HotkeyModifiers modifiers = CurrentModifiers();
				foreach (var (_, r) in _registered)
				{
					// A mouse or joystick button with no modifier fires whatever keys are held (throttle, strafe…).
					bool anyModifiers = r.Modifiers == HotkeyModifiers.None && IsButton(r.VirtualKey);
					if (IsPressed(r.VirtualKey) && (anyModifiers || modifiers == r.Modifiers))
					{
						try
						{
							r.Callback();
						}
						catch (Exception)
						{
						}
						while (IsPressed(r.VirtualKey) && !token.IsCancellationRequested)
						{
							await Task.Delay(50, token).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
				}
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private static HotkeyModifiers CurrentModifiers()
	{
		HotkeyModifiers hotkeyModifiers = HotkeyModifiers.None;
		if (IsPressed(17))
		{
			hotkeyModifiers |= HotkeyModifiers.Control;
		}
		if (IsPressed(18))
		{
			hotkeyModifiers |= HotkeyModifiers.Alt;
		}
		if (IsPressed(16))
		{
			hotkeyModifiers |= HotkeyModifiers.Shift;
		}
		if (IsPressed(91) || IsPressed(92))
		{
			hotkeyModifiers |= HotkeyModifiers.Windows;
		}
		return hotkeyModifiers;
	}

	private static bool IsPressed(int virtualKey)
	{
		if (virtualKey < 0)
		{
			// Joystick button: -(device * 100 + button), device 1-16, button 1-32.
			int code = -virtualKey;
			return JoystickButtons(code / 100 - 1) is uint buttons && (buttons & (1u << (code % 100 - 1))) != 0;
		}
		// Uplink for Linux (v2.0): the keyboard from X11, named by the same Windows key codes.
		if (!OperatingSystem.IsWindows()) return X11.KeyDown(virtualKey);
		return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
	}

	/// <summary>Mouse middle / thumb buttons (VK 4-6) and joystick buttons.</summary>
	private static bool IsButton(int virtualKey) => virtualKey < 0 || virtualKey is 4 or 5 or 6;

	[StructLayout(LayoutKind.Sequential)]
	private struct JoyInfoEx
	{
		public uint Size;
		public uint Flags;
		public uint X, Y, Z, R, U, V;
		public uint Buttons;
		public uint ButtonNumber;
		public uint Pov;
		public uint Reserved1, Reserved2;
	}

	[DllImport("winmm.dll")]
	private static extern uint joyGetPosEx(uint id, ref JoyInfoEx info);

	/// <summary>Buttons 1-32 held on joystick <paramref name="id"/> (0-15) as bits, or null if there is no such joystick.</summary>
	private static uint? JoystickButtons(int id)
	{
		if (id < 0 || id > 15 || !OperatingSystem.IsWindows()) return null;
		try
		{
			JoyInfoEx info = new JoyInfoEx { Size = (uint)Marshal.SizeOf<JoyInfoEx>(), Flags = 0x80 /* JOY_RETURNBUTTONS */ };
			return joyGetPosEx((uint)id, ref info) == 0 ? info.Buttons : null;
		}
		catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
		{
			return null;
		}
	}

	/// <summary>
	/// Waits for the next key, mouse button or joystick button pressed anywhere (keys and buttons already held when it
	/// starts are ignored) and names it the way the route settings write it: "Ctrl+Shift+F11", "Mouse4", "Joy2-B14",
	/// "Alt+VK109". Escape cancels (""). Null when nothing is pressed in time. Left and right mouse buttons are ignored.
	/// </summary>
	public static async Task<string?> CaptureNextAsync(TimeSpan timeout, CancellationToken token = default)
	{
		HashSet<int> held = new HashSet<int>(PressedNow());
		DateTime until = DateTime.UtcNow + timeout;
		while (DateTime.UtcNow < until && !token.IsCancellationRequested)
		{
			await Task.Delay(30, token).ConfigureAwait(continueOnCapturedContext: false);
			List<int> now = PressedNow();
			held.IntersectWith(now);
			foreach (int code in now)
			{
				if (held.Contains(code))
				{
					continue;
				}
				if (code == 27)
				{
					return "";
				}
				return NameOf(code, CurrentModifiers());
			}
		}
		return null;
	}

	private static readonly int[] ModifierKeys = new int[] { 16, 17, 18, 91, 92, 160, 161, 162, 163, 164, 165 };

	private static List<int> PressedNow()
	{
		List<int> list = new List<int>();
		for (int vk = 3; vk <= 254; vk++)
		{
			if (Array.IndexOf(ModifierKeys, vk) < 0 && IsPressed(vk))
			{
				list.Add(vk);
			}
		}
		for (int device = 0; device < 16; device++)
		{
			if (JoystickButtons(device) is uint buttons && buttons != 0)
			{
				for (int b = 0; b < 32; b++)
				{
					if ((buttons & (1u << b)) != 0)
					{
						list.Add(-((device + 1) * 100 + b + 1));
					}
				}
			}
		}
		return list;
	}

	private static string NameOf(int code, HotkeyModifiers modifiers)
	{
		string key;
		if (code < 0)
		{
			int c = -code;
			return "Joy" + (c / 100).ToString(CultureInfo.InvariantCulture) + "-B" + (c % 100).ToString(CultureInfo.InvariantCulture);
		}
		key = code switch
		{
			4 => "Mouse3",
			5 => "Mouse4",
			6 => "Mouse5",
			32 => "Space",
			9 => "Tab",
			13 => "Enter",
			38 => "Up",
			40 => "Down",
			37 => "Left",
			39 => "Right",
			45 => "Insert",
			46 => "Delete",
			36 => "Home",
			35 => "End",
			33 => "PageUp",
			34 => "PageDown",
			>= 112 and <= 135 => "F" + (code - 111).ToString(CultureInfo.InvariantCulture),
			>= 48 and <= 57 or >= 65 and <= 90 => ((char)code).ToString(),
			_ => "VK" + code.ToString(CultureInfo.InvariantCulture)
		};
		StringBuilder name = new StringBuilder();
		if (modifiers.HasFlag(HotkeyModifiers.Control)) name.Append("Ctrl+");
		if (modifiers.HasFlag(HotkeyModifiers.Alt)) name.Append("Alt+");
		if (modifiers.HasFlag(HotkeyModifiers.Shift)) name.Append("Shift+");
		return name.Append(key).ToString();
	}

	public static HotkeyBinding Parse(string? key, string? modifiers)
	{
		return new HotkeyBinding
		{
			Key = (string.IsNullOrWhiteSpace(key) ? "F9" : key.Trim()),
			Modifiers = ParseModifiers(modifiers)
		};
	}

	public static HotkeyModifiers ParseModifiers(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return HotkeyModifiers.None;
		}
		HotkeyModifiers hotkeyModifiers = HotkeyModifiers.None;
		string[] array = value.Split(new char[2] { ',', '+' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string obj in array)
		{
			HotkeyModifiers hotkeyModifiers2 = hotkeyModifiers;
			HotkeyModifiers hotkeyModifiers3;
			switch (obj.ToLowerInvariant())
			{
			case "ctrl":
			case "control":
				hotkeyModifiers3 = HotkeyModifiers.Control;
				break;
			case "alt":
				hotkeyModifiers3 = HotkeyModifiers.Alt;
				break;
			case "shift":
				hotkeyModifiers3 = HotkeyModifiers.Shift;
				break;
			case "win":
			case "windows":
				hotkeyModifiers3 = HotkeyModifiers.Windows;
				break;
			default:
				hotkeyModifiers3 = HotkeyModifiers.None;
				break;
			}
			hotkeyModifiers = hotkeyModifiers2 | hotkeyModifiers3;
		}
		return hotkeyModifiers;
	}

	public static string Format(HotkeyBinding binding)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (binding.Modifiers.HasFlag(HotkeyModifiers.Control))
		{
			stringBuilder.Append("Ctrl + ");
		}
		if (binding.Modifiers.HasFlag(HotkeyModifiers.Alt))
		{
			stringBuilder.Append("Alt + ");
		}
		if (binding.Modifiers.HasFlag(HotkeyModifiers.Shift))
		{
			stringBuilder.Append("Shift + ");
		}
		if (binding.Modifiers.HasFlag(HotkeyModifiers.Windows))
		{
			stringBuilder.Append("Win + ");
		}
		stringBuilder.Append(binding.Key.ToUpperInvariant());
		return stringBuilder.ToString();
	}

	public static int ParseVirtualKey(string? key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			return 120;
		}
		string text = key.Trim().ToUpperInvariant().Replace(" ", "");
		switch (text)
		{
		case "MOUSE3":
		case "MIDDLE":
			return 4;
		case "MOUSE4":
		case "XBUTTON1":
			return 5;
		case "MOUSE5":
		case "XBUTTON2":
			return 6;
		}
		if (text.StartsWith("JOY", StringComparison.Ordinal))
		{
			// "JOY2-B14": joystick 2, button 14.
			string rest = text.Substring(3).Replace("BUTTON", "B").Replace("-", "");
			int at = rest.IndexOf('B');
			if (at > 0 && int.TryParse(rest.AsSpan(0, at), NumberStyles.None, CultureInfo.InvariantCulture, out int device) && int.TryParse(rest.AsSpan(at + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int button) && device >= 1 && device <= 16 && button >= 1 && button <= 32)
			{
				return -(device * 100 + button);
			}
		}
		if (text.Length > 2 && text.StartsWith("VK", StringComparison.Ordinal) && int.TryParse(text.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out int vk) && vk >= 3 && vk <= 254)
		{
			return vk;
		}
		if (text.Length == 1 && (char.IsAsciiLetter(text[0]) || char.IsAsciiDigit(text[0])))
		{
			return text[0];
		}
		if (text.Length > 1 && text[0] == 'F' && int.TryParse(text.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result >= 1 && result <= 24)
		{
			return 111 + result;
		}
		switch (text)
		{
		case "SPACE":
			return 32;
		case "TAB":
			return 9;
		case "ENTER":
			return 13;
		case "ESC":
		case "ESCAPE":
			return 27;
		case "UP":
			return 38;
		case "DOWN":
			return 40;
		case "LEFT":
			return 37;
		case "RIGHT":
			return 39;
		case "INSERT":
			return 45;
		case "DELETE":
			return 46;
		case "HOME":
			return 36;
		case "END":
			return 35;
		case "PAGEUP":
			return 33;
		case "PAGEDOWN":
			return 34;
		default:
			return 120;
		}
	}

	public void Dispose()
	{
		Stop();
	}
}
