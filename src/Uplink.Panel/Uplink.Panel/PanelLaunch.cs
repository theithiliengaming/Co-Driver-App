using System.Collections.Generic;
using System.Linq;

namespace Uplink.Panel;

public static class PanelLaunch
{
	public static bool CaptureTools(IReadOnlyList<string> args, bool locked, bool dev, bool corpusGiven = false)
	{
		if (!(args.Contains("--capture") | corpusGiven))
		{
			if (dev && !locked)
			{
				return !args.Contains("--no-capture");
			}
			return false;
		}
		return true;
	}
}
