using Uplink.Plugins;

namespace Uplink.CoPilot;

/// <summary>
/// Co-Pilot (v2.0 step 3b): brings Uplink's "flight-courses" making tools. Makes flight courses: the Flight Course editor, with sphere and plane gates, ceilings and floors, Save to My Routes and Save as a Track. What it makes stays in Uplink's libraries with
/// the plugin off or removed. Its tools move into this plugin file step by step during 2.x; for now it switches on the
/// ones Uplink carries, through kit 2's Offer.
/// </summary>
public sealed class CoPilotPlugin : IUplinkPlugin
{
	public void Start(IPluginHost host)
	{
		host.Offer("flight-courses");
		host.Log("Co-Pilot started (kit " + host.Api + ", Uplink " + host.AppVersion + ")");
	}

	public void Stop() { }
}
