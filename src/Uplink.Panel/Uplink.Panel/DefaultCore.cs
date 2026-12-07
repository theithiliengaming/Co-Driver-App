using System.Collections.Generic;
using Uplink.Protocol;

namespace Uplink.Panel;

public static class DefaultCore
{
	public static IReadOnlyList<CoreAddress> List { get; } = CoreList.Compiled(typeof(DefaultCore).Assembly);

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
