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
					if (IsPressed(r.VirtualKey) && modifiers == r.Modifiers)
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
		return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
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
		string text = key.Trim().ToUpperInvariant();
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
