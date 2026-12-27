using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Uplink.Panel;

public sealed class StartSignal : IDisposable
{
	public static readonly TimeSpan Late = TimeSpan.FromMilliseconds(150L);

	private static readonly (TimeSpan BeforeStart, StartTone Tone)[] Schedule = new (TimeSpan, StartTone)[4]
	{
		(TimeSpan.FromSeconds(3L), StartTone.Low),
		(TimeSpan.FromSeconds(2L), StartTone.Low),
		(TimeSpan.FromSeconds(1L), StartTone.Low),
		(TimeSpan.Zero, StartTone.High)
	};

	private readonly Func<DateTime> _now;

	private CancellationTokenSource? _armed;

	private static readonly byte[] LowWave = Build(StartTone.Low);

	private static readonly byte[] HighWave = Build(StartTone.High);

	private static readonly GCHandle LowPinned = GCHandle.Alloc(LowWave, GCHandleType.Pinned);

	private static readonly GCHandle HighPinned = GCHandle.Alloc(HighWave, GCHandleType.Pinned);

	public StartSignal(Func<DateTime> now)
	{
		_now = now;
	}

	public void Arm(DateTime startUtc)
	{
		Cancel();
		CancellationTokenSource cts = new CancellationTokenSource();
		_armed = cts;
		Thread thread = new Thread(() =>
		{
			try
			{
				Sound(startUtc, _now, (TimeSpan span, CancellationToken token) =>
				{
					token.WaitHandle.WaitOne(span);
				}, Play, cts.Token);
			}
			finally
			{
				cts.Dispose();
			}
		});
		thread.IsBackground = true;
		thread.Name = "start signal";
		thread.Priority = ThreadPriority.AboveNormal;
		thread.Start();
	}

	public void Cancel()
	{
		CancellationTokenSource cancellationTokenSource = Interlocked.Exchange(ref _armed, null);
		try
		{
			cancellationTokenSource?.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public void Dispose()
	{
		Cancel();
	}

	public static void Sound(DateTime startUtc, Func<DateTime> now, Action<TimeSpan, CancellationToken> wait, Action<StartTone> play, CancellationToken token)
	{
		(TimeSpan, StartTone)[] schedule = Schedule;
		for (int i = 0; i < schedule.Length; i++)
		{
			(TimeSpan, StartTone) tuple = schedule[i];
			TimeSpan item = tuple.Item1;
			StartTone item2 = tuple.Item2;
			DateTime dateTime = startUtc - item;
			while (true)
			{
				if (token.IsCancellationRequested)
				{
					return;
				}
				TimeSpan timeSpan = dateTime - now();
				if (timeSpan <= TimeSpan.Zero)
				{
					break;
				}
				wait((timeSpan > TimeSpan.FromMilliseconds(50L)) ? (timeSpan - TimeSpan.FromMilliseconds(20L)) : timeSpan, token);
			}
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (!(now() - dateTime > Late))
			{
				play(item2);
			}
		}
	}

	public static double FrequencyHz(StartTone tone)
	{
		if (tone != StartTone.High)
		{
			return 660.0;
		}
		return 1320.0;
	}

	private static TimeSpan Length(StartTone tone)
	{
		if (tone != StartTone.High)
		{
			return TimeSpan.FromMilliseconds(220L);
		}
		return TimeSpan.FromMilliseconds(600L);
	}

	private static byte[] Build(StartTone tone)
	{
		int num = (int)(44100.0 * Length(tone).TotalSeconds);
		int num2 = 441;
		byte[] wav = new byte[44 + num * 2];
		Ascii(0, "RIFF");
		BitConverter.TryWriteBytes(wav.AsSpan(4), wav.Length - 8);
		Ascii(8, "WAVE");
		Ascii(12, "fmt ");
		BitConverter.TryWriteBytes(wav.AsSpan(16), 16);
		BitConverter.TryWriteBytes(wav.AsSpan(20), (short)1);
		BitConverter.TryWriteBytes(wav.AsSpan(22), (short)1);
		BitConverter.TryWriteBytes(wav.AsSpan(24), 44100);
		BitConverter.TryWriteBytes(wav.AsSpan(28), 88200);
		BitConverter.TryWriteBytes(wav.AsSpan(32), (short)2);
		BitConverter.TryWriteBytes(wav.AsSpan(34), (short)16);
		Ascii(36, "data");
		BitConverter.TryWriteBytes(wav.AsSpan(40), num * 2);
		double num3 = Math.PI * 2.0 * FrequencyHz(tone) / 44100.0;
		for (int i = 0; i < num; i++)
		{
			double num4 = Math.Min(1.0, (double)Math.Min(i, num - 1 - i) / (double)num2);
			short value = (short)(Math.Sin(num3 * (double)i) * num4 * 0.6 * 32767.0);
			BitConverter.TryWriteBytes(wav.AsSpan(44 + i * 2), value);
		}
		return wav;
		void Ascii(int at, string text)
		{
			for (int j = 0; j < text.Length; j++)
			{
				wav[at + j] = (byte)text[j];
			}
		}
	}

	private static readonly string?[] LinuxFiles = new string?[2];

	/// <summary>
	/// Uplink for Linux (v2.0): the same tone, written once as a WAV file and played with the desktop's player (paplay for
	/// PulseAudio and PipeWire, else aplay for ALSA). Starting a player takes a few milliseconds, well inside the start lights.
	/// </summary>
	private static void PlayOnLinux(StartTone tone)
	{
		int i = tone == StartTone.High ? 1 : 0;
		try
		{
			string file = LinuxFiles[i] ??= WriteTone(tone);
			foreach (string player in new[] { "paplay", "pw-play", "aplay" })
			{
				try
				{
					var info = new System.Diagnostics.ProcessStartInfo(player) { UseShellExecute = false, RedirectStandardError = true, RedirectStandardOutput = true };
					if (player == "aplay") info.ArgumentList.Add("-q");
					info.ArgumentList.Add(file);
					System.Diagnostics.Process.Start(info)?.Dispose();
					return;
				}
				catch (System.ComponentModel.Win32Exception) { }
			}
		}
		catch (System.IO.IOException) { }
	}

	private static string WriteTone(StartTone tone)
	{
		string file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"uplink-start-{tone.ToString().ToLowerInvariant()}.wav");
		System.IO.File.WriteAllBytes(file, tone == StartTone.High ? HighWave : LowWave);
		return file;
	}

	private static void Play(StartTone tone)
	{
		if (!OperatingSystem.IsWindows())
		{
			PlayOnLinux(tone);
			return;
		}
		PlaySoundW(((tone == StartTone.High) ? HighPinned : LowPinned).AddrOfPinnedObject(), 0, 7u);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "10.0.15.2326")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static bool PlaySoundW(nint sound, nint module, uint flags)
	{
		return __PInvoke(sound, module, flags) != 0;
		[DllImport("winmm.dll", EntryPoint = "PlaySoundW", ExactSpelling = true)]
		static extern int __PInvoke(nint __sound_native, nint __module_native, uint __flags_native);
	}
}
