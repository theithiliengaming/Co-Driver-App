using Uplink.Plugins;

namespace Uplink.Surveyor;

/// <summary>
/// Surveyor (v2.0 step 3b): brings Uplink's "terrain" making tools. Makes maps of the ground: terrain capture, Map as I Drive, Mark My Location with codes and features, mesh shaping, and ground and CAD exports. What it makes stays in Uplink's libraries with
/// the plugin off or removed. Its tools move into this plugin file step by step during 2.x; for now it switches on the
/// ones Uplink carries, through kit 2's Offer.
/// </summary>
public sealed class SurveyorPlugin : IUplinkPlugin
{
	public void Start(IPluginHost host)
	{
		host.Offer("terrain");
		host.Log("Surveyor started (kit " + host.Api + ", Uplink " + host.AppVersion + ")");
	}

	public void Stop() { }
}
