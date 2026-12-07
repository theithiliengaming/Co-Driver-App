using System;
using System.Collections.Generic;
using System.IO;
using Uplink.Protocol;

namespace Uplink.Panel;

public static class DefaultCore
{
	/// <summary>Where the list came from, for the log.</summary>
	public static string Source { get; private set; } = "compiled in";

	/// <summary>
	/// The Cores this build connects to: an "Uplink.Cores.json" next to Uplink.Panel.exe if there is a valid one
	/// (the Core's own download page writes it, so one app build serves any Core), else the list compiled in.
	/// </summary>
	public static IReadOnlyList<CoreAddress> List { get; } = Load();

	private static IReadOnlyList<CoreAddress> Load()
	{
		var file = Path.Combine(AppContext.BaseDirectory, "Uplink.Cores.json");
		if (File.Exists(file))
		{
			try
			{
				var beside = CoreList.Parse(File.ReadAllText(file));
				if (beside.Count > 0)
				{
					Source = file;
					return beside;
				}
			}
			catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
			{
				Source = "compiled in (" + file + " ignored: " + ex.Message + ")";
			}
		}
		return CoreList.Compiled(typeof(DefaultCore).Assembly);
	}

	public static bool IsConfigured => List.Count > 0;

	public static string Host
	{
		get
		{
			if (!IsConfigured)
			{
				return "";
			}
			return List[0].Host;
		}
	}

	public static int Port
	{
		get
		{
			if (!IsConfigured)
			{
				return 1883;
			}
			return List[0].Port;
		}
	}

	public static string Fingerprint
	{
		get
		{
			if (!IsConfigured)
			{
				return "";
			}
			return List[0].Fingerprint ?? "";
		}
	}

	public static string HostOrLoopback
	{
		get
		{
			if (!IsConfigured)
			{
				return "127.0.0.1";
			}
			return Host;
		}
	}

	public static string LabelOrHost
	{
		get
		{
			if (!IsConfigured)
			{
				return "";
			}
			return List[0].Label ?? Host;
		}
	}
}
