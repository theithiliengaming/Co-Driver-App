using System.Collections.Generic;
using System.Linq;
using Uplink.Protocol;

namespace Uplink.Panel;

public static class PanelCores
{
	public static bool IsFixedHere => IsFixed(dev: false, DefaultCore.List);

	public static bool IsFixed(bool dev, IReadOnlyList<CoreAddress> compiled)
	{
		if (!dev)
		{
			return compiled.Count > 0;
		}
		return false;
	}

	public static IReadOnlyList<CoreAddress> Addresses(bool isFixed, IReadOnlyList<CoreAddress> compiled, string settingsHost, int settingsPort, string settingsFingerprint)
	{
		if (!isFixed)
		{
			return new _003C_003Ez__ReadOnlySingleElementList<CoreAddress>(new CoreAddress
			{
				Host = settingsHost,
				Port = settingsPort,
				Fingerprint = ((settingsFingerprint.Length > 0) ? settingsFingerprint : null)
			});
		}
		return compiled;
	}

	public static string FixedText(IReadOnlyList<CoreAddress> compiled, bool locked)
	{
		if (compiled.Count == 0)
		{
			return "";
		}
		string value = compiled[0].Describe();
		string value2 = compiled.Count switch
		{
			1 => "", 
			2 => ", and " + compiled[1].Describe() + " if that cannot be reached", 
			_ => ", and " + string.Join(", then ", from c in compiled.Skip(1)
				select c.Describe()) + " in that order if it cannot be reached", 
		};
		string value3 = (locked ? "is locked to" : "connects to");
		return $"This panel {value3} {value}{value2}. Its address cannot be changed here - " + "paste your own pairing string below to sign in.";
	}
}
