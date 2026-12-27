using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Uplink.Launcher;

/// <summary>
/// Co-Driver.exe (v2.0): Co-Driver became Interstellar Uplink, and the program is now Uplink.exe. This launcher keeps the
/// old name working - shortcuts, pinned taskbar icons, and the v1.x updater, which restarts Co-Driver.exe after an
/// update - by starting Uplink.exe from the same folder with the same options, then closing.
/// </summary>
internal static class Program
{
	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int MessageBoxW(nint owner, string text, string caption, uint type);

	private static int Main(string[] args)
	{
		string uplink = Path.Combine(AppContext.BaseDirectory, "Uplink.exe");
		if (!File.Exists(uplink))
		{
			MessageBoxW(0, "Uplink.exe isn't in this folder:\n" + AppContext.BaseDirectory + "\n\nCo-Driver is now Interstellar Uplink. Download it again from your server's page.", "Interstellar Uplink", 0x10);
			return 1;
		}
		var start = new ProcessStartInfo(uplink) { UseShellExecute = false, WorkingDirectory = Environment.CurrentDirectory };
		foreach (string a in args) start.ArgumentList.Add(a);
		try
		{
			Process.Start(start);
			return 0;
		}
		catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
		{
			MessageBoxW(0, "Interstellar Uplink couldn't start:\n" + ex.Message, "Interstellar Uplink", 0x10);
			return 1;
		}
	}
}
