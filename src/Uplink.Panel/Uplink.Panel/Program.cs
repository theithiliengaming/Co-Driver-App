using System;
using Avalonia;
using Avalonia.Logging;

namespace Uplink.Panel;

internal static class Program
{
	/// <summary>What was brought over from an old Uplink folder at this start (shown once in Settings), if anything.</summary>
	public static string? CarryOverNote { get; private set; }

	[STAThread]
	public static void Main(string[] args)
	{
		// Uplink is now Co-Driver: a fresh Co-Driver folder beside an old Uplink one takes its settings, routes and places.
		CarryOverNote = UplinkCarryOver.OnStart(AppContext.BaseDirectory);
		AppDomain.CurrentDomain.UnhandledException += (object _, UnhandledExceptionEventArgs e) => CrashLog.Write("crash", e.ExceptionObject as Exception);
		try
		{
			BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
		}
		catch (Exception ex)
		{
			CrashLog.Write("crash", ex);
			throw;
		}
	}

	public static AppBuilder BuildAvaloniaApp()
	{
		return AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont()
			.LogToTrace(LogEventLevel.Warning);
	}
}

/// <summary>
/// crash.log beside the app: what went wrong, when, and in which version, so a crash report can say exactly where.
/// A fault in the window code is logged and Co-Driver keeps running where it safely can (see App).
/// </summary>
public static class CrashLog
{
	public static string FilePath => System.IO.Path.Combine(AppContext.BaseDirectory, "crash.log");

	public static void Write(string kind, Exception? ex)
	{
		try
		{
			string text = $"==== {DateTime.Now:yyyy-MM-dd HH:mm:ss} · {kind} · Co-Driver {AppUpdate.Current.Label}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}";
			if (System.IO.File.Exists(FilePath) && new System.IO.FileInfo(FilePath).Length > 512 * 1024) System.IO.File.Delete(FilePath);
			System.IO.File.AppendAllText(FilePath, text);
		}
		catch (Exception) { }
	}
}
