using System;
using Avalonia;
using Avalonia.Logging;

namespace Uplink.Panel;

internal static class Program
{
	[STAThread]
	/// <summary>What was brought over from an old Uplink folder at this start (shown once in Settings), if anything.</summary>
	public static string? CarryOverNote { get; private set; }

	public static void Main(string[] args)
	{
		// Uplink is now Co-Driver: a fresh Co-Driver folder beside an old Uplink one takes its settings, routes and places.
		CarryOverNote = UplinkCarryOver.OnStart(AppContext.BaseDirectory);
		BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
	}

	public static AppBuilder BuildAvaloniaApp()
	{
		return AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont()
			.LogToTrace(LogEventLevel.Warning);
	}
}
