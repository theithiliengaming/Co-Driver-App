using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace Uplink.ViewHost;

public static class ViewLauncher
{
	private static readonly string[] EdgeCandidates = new string[2] { "C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe", "C:\\Program Files\\Microsoft\\Edge\\Application\\msedge.exe" };

	public static ViewPlan Plan(string url, Func<string, bool>? probe = null)
	{
		if (probe == null)
		{
			probe = File.Exists;
		}
		string[] edgeCandidates = EdgeCandidates;
		foreach (string text in edgeCandidates)
		{
			if (probe(text))
			{
				return new ViewPlan(ViewMode.AppWindow, text, "--app=" + url, "a chromeless Edge window");
			}
		}
		return new ViewPlan(ViewMode.DefaultBrowser, null, url, "the default browser - Edge was not found, so the view opens as an ordinary tab");
	}

	public static ViewLaunchResult Launch(string url, Func<string, bool>? probe = null)
	{
		ViewPlan viewPlan = Plan(url, probe);
		try
		{
			if (viewPlan.Mode == ViewMode.AppWindow)
			{
				Process.Start(new ProcessStartInfo(viewPlan.Executable, viewPlan.Arguments)
				{
					UseShellExecute = false
				});
			}
			else
			{
				Process.Start(new ProcessStartInfo(viewPlan.Arguments)
				{
					UseShellExecute = true
				});
			}
			return new ViewLaunchResult(Opened: true, viewPlan.Mode, "Opened the view in " + viewPlan.Explanation + ".");
		}
		catch (Exception ex) when ((ex is Win32Exception || ex is FileNotFoundException || ex is InvalidOperationException) ? true : false)
		{
			return new ViewLaunchResult(Opened: false, viewPlan.Mode, "Could not open the view (" + ex.Message + "). The address is " + url);
		}
	}
}
