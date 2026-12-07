using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace Uplink.Panel;

public static class FolderLauncher
{
	public static RevealResult Plan(string? path, bool create, string what)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return new RevealResult(Opened: false, "No " + what + " yet.");
		}
		if (Directory.Exists(path))
		{
			return new RevealResult(Opened: true, null);
		}
		if (!create)
		{
			return new RevealResult(Opened: false, "The " + what + " does not exist yet: " + path);
		}
		try
		{
			Directory.CreateDirectory(path);
			return new RevealResult(Opened: true, null);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) ? true : false)
		{
			return new RevealResult(Opened: false, "Could not create " + path + ": " + ex.Message);
		}
	}

	public static RevealResult Reveal(string? path, bool create, string what)
	{
		RevealResult revealResult = Plan(path, create, what);
		if (!revealResult.Opened)
		{
			return revealResult;
		}
		try
		{
			Process.Start(new ProcessStartInfo(path)
			{
				UseShellExecute = true
			});
			return revealResult;
		}
		catch (Exception ex) when ((ex is Win32Exception || ex is FileNotFoundException || ex is InvalidOperationException) ? true : false)
		{
			return new RevealResult(Opened: false, "Could not open " + path + ": " + ex.Message);
		}
	}
}
