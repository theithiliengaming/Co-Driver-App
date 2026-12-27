using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Uplink.Capture;

public sealed class GameWindow
{
	private sealed class NamedWindow(nint Handle, string Name) : IEquatable<NamedWindow>
	{
		[CompilerGenerated]
		private readonly nint Handle__BackingField = Handle;

		[CompilerGenerated]
		private readonly string Name__BackingField = Name;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(NamedWindow);
			}
		}

		public nint Handle
		{
			[CompilerGenerated]
			get
			{
				return Handle__BackingField;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return Name__BackingField;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("NamedWindow");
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
			builder.Append("Handle = ");
			builder.Append(((object)Handle/*cast due to constrained. prefix*/).ToString());
			builder.Append(", Name = ");
			builder.Append((object?)Name);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(NamedWindow? left, NamedWindow? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(NamedWindow? left, NamedWindow? right)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(Handle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as NamedWindow);
		}

		[CompilerGenerated]
		public bool Equals(NamedWindow? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<nint>.Default.Equals(Handle__BackingField, other.Handle__BackingField))
				{
					return EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField);
				}
				return false;
			}
			return true;
		}
	}

	private nint _handle;

	private NamedWindow? _lastCover;

	public string Title { get; }

	public string ProcessName { get; }

	/// <summary>
	/// The game is in front: its window, or any other window of the same game process (Star Citizen can put other
	/// top-level windows in front of its main one, and then the plain handle check said "not in front" while playing).
	/// </summary>
	public bool IsForeground
	{
		get
		{
			if (_handle == 0) return false;
			if (!OperatingSystem.IsWindows()) return X11.Active() == _handle;
			nint fg = Win32.GetForegroundWindow();
			if (fg == 0) return false;
			if (fg == _handle) return true;
			Win32.GetWindowThreadProcessId(_handle, out uint game);
			Win32.GetWindowThreadProcessId(fg, out uint front);
			return game != 0 && game == front;
		}
	}

	public bool IsMinimised
	{
		get
		{
			if (_handle != 0)
			{
				return OperatingSystem.IsWindows() ? Win32.IsIconic(_handle) : X11.Find(_handle) is not { Viewable: true };
			}
			return false;
		}
	}

	public GameWindow(string title = "Star Citizen", string processName = "StarCitizen")
	{
		Title = title;
		ProcessName = processName;
	}

	private long _nextDetect;

	public GameWindowState Resolve()
	{
		if (_handle != 0)
		{
			GameWindowState result = Describe(_handle);
			if (result.Found)
			{
				return result;
			}
			_handle = 0;
		}
		// Looking for the game lists every process; when it is not running, look at most twice a second.
		long now = Environment.TickCount64;
		if (now < _nextDetect)
		{
			return default;
		}
		GameWindowState result2 = Detect();
		_handle = result2.Handle;
		_nextDetect = result2.Found ? 0 : now + 500;
		return result2;
	}

	public List<GameWindowState> Candidates()
	{
		List<GameWindowState> found = new List<GameWindowState>();
		if (!OperatingSystem.IsWindows())
		{
			// Linux (X11 / XWayland): Wine names the window "Star Citizen" and its class after StarCitizen.exe.
			foreach (X11.Window w in X11.Windows())
				if (w.Viewable && w.Width > 0 && w.Height > 0
					&& (w.Title == Title || w.Class.Contains(ProcessName, StringComparison.OrdinalIgnoreCase) || X11.ProcessName(w.ProcessId).StartsWith(ProcessName, StringComparison.OrdinalIgnoreCase)))
					found.Add(Describe(w.Id));
			found.RemoveAll(c => !c.Found);
			found.Sort((GameWindowState l, GameWindowState r) => r.Area.CompareTo(l.Area));
			return found;
		}
		Add(Win32.FindWindow(null, Title));
		try
		{
			Process[] processesByName = Process.GetProcessesByName(ProcessName);
			foreach (Process process in processesByName)
			{
				using (process)
				{
					Add(process.MainWindowHandle);
				}
			}
		}
		catch (InvalidOperationException)
		{
		}
		found.Sort((GameWindowState l, GameWindowState r) => r.Area.CompareTo(l.Area));
		return found;
		void Add(nint handle)
		{
			if (handle != 0 && !found.Any((GameWindowState c) => c.Handle == handle))
			{
				GameWindowState item = Describe(handle);
				if (item.Found)
				{
					found.Add(item);
				}
			}
		}
	}

	private GameWindowState Detect()
	{
		List<GameWindowState> list = Candidates();
		if (list.Count <= 0)
		{
			return default;
		}
		return list[0];
	}

	private GameWindowState Describe(nint handle)
	{
		if (!OperatingSystem.IsWindows())
		{
			return handle != 0 && X11.Find(handle) is { Viewable: true, Width: > 0, Height: > 0 } x
				? new GameWindowState(handle, x.X, x.Y, x.Width, x.Height, x.ProcessId, X11.ProcessName(x.ProcessId), x.Width, x.Height)
				: default;
		}
		if (handle == 0 || !Win32.IsWindow(handle) || !Win32.IsWindowVisible(handle))
		{
			return default;
		}
		if (!Win32.GetWindowRect(handle, out var rect))
		{
			return default;
		}
		if (rect.Width <= 0 || rect.Height <= 0)
		{
			return default;
		}
		Win32.GetWindowThreadProcessId(handle, out var processId);
		Win32.Rect rect2 = (Win32.GetClientRect(handle, out var rect3) ? rect3 : default(Win32.Rect));
		return new GameWindowState(handle, rect.Left, rect.Top, rect.Width, rect.Height, (int)processId, ProcessNameOf((int)processId), rect2.Width, rect2.Height);
	}

	// Process.GetProcessById walks every process on the PC; the window is looked up for every captured frame,
	// so the name of a process id is remembered (a game window keeps its process for its whole life).
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, string> _processNames = new();

	private static string ProcessNameOf(int processId)
	{
		if (_processNames.TryGetValue(processId, out string? known))
		{
			return known;
		}
		string name;
		try
		{
			using Process process = Process.GetProcessById(processId);
			name = process.ProcessName;
		}
		catch (Exception)
		{
			return string.Empty;
		}
		if (_processNames.Count > 256)
		{
			_processNames.Clear();
		}
		_processNames[processId] = name;
		return name;
	}

	public IEnumerable<WindowAbove> WindowsAbove()
	{
		// Linux: the X11 capture reads the game window itself, so windows in front don't spoil it.
		if (!OperatingSystem.IsWindows()) yield break;
		nint h = _handle;
		for (int i = 0; i < 1024; i++)
		{
			if (h == 0)
			{
				break;
			}
			h = Win32.GetWindow(h, 3u);
			if (h == 0)
			{
				break;
			}
			bool flag = Win32.IsWindowVisible(h);
			if (flag && (Win32.DwmGetWindowAttributeRect(h, 9, out var value, Marshal.SizeOf<Win32.Rect>()) == 0 || Win32.GetWindowRect(h, out value)))
			{
				bool cloaked = Win32.DwmGetWindowAttributeInt(h, 14, out var value2, 4) == 0 && value2 != 0;
				long num = Win32.GetWindowLongPtr(h, -20);
				yield return new WindowAbove(h, value.Left, value.Top, value.Right, value.Bottom, flag, Win32.IsIconic(h), cloaked, (num & 0x80020) == 524320);
			}
		}
	}

	public string? CoveredBy(int x, int y, int width, int height)
	{
		if (_handle == 0)
		{
			return null;
		}
		WindowAbove? windowAbove = Occlusion.FirstCovering(WindowsAbove(), x, y, width, height);
		if (windowAbove.HasValue)
		{
			WindowAbove valueOrDefault = windowAbove.GetValueOrDefault();
			NamedWindow lastCover = _lastCover;
			if ((object)lastCover != null && lastCover.Handle == valueOrDefault.Handle)
			{
				return lastCover.Name;
			}
			return (_lastCover = new NamedWindow(valueOrDefault.Handle, Name(valueOrDefault.Handle))).Name;
		}
		return null;
	}

	private unsafe static string Name(nint handle)
	{
		Win32.GetWindowThreadProcessId(handle, out var processId);
		string text = ProcessNameOf((int)processId);
		char* ptr = stackalloc char[80];
		int windowText = Win32.GetWindowText(handle, ptr, 80);
		string text2 = ((windowText > 0) ? new string(ptr, 0, windowText) : "");
		if (text2.Length > 48)
		{
			text2 = text2.Substring(0, 47) + "…";
		}
		if (text2.Length <= 0)
		{
			if (text.Length <= 0)
			{
				return "another window";
			}
			return text;
		}
		return text + " \"" + text2 + "\"";
	}

	public bool BringToFront(out nint previous, int timeoutMs = 1500)
	{
		if (!OperatingSystem.IsWindows())
		{
			// Linux: Uplink doesn't move the game in front; it reads the game window wherever it is.
			previous = 0;
			return Resolve().Found;
		}
		previous = Win32.GetForegroundWindow();
		GameWindowState gameWindowState = Resolve();
		if (!gameWindowState.Found)
		{
			return false;
		}
		if (previous == gameWindowState.Handle)
		{
			return true;
		}
		if (Win32.IsIconic(gameWindowState.Handle))
		{
			Win32.ShowWindow(gameWindowState.Handle, 9);
		}
		Win32.SetForegroundWindow(gameWindowState.Handle);
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (Win32.GetForegroundWindow() != gameWindowState.Handle)
		{
			if (stopwatch.ElapsedMilliseconds > timeoutMs)
			{
				return false;
			}
			Thread.Sleep(20);
		}
		Thread.Sleep(120);
		return true;
	}

	public static void GiveForegroundBack(nint previous)
	{
		if (OperatingSystem.IsWindows() && previous != 0 && Win32.IsWindow(previous))
		{
			Win32.SetForegroundWindow(previous);
		}
	}
}
