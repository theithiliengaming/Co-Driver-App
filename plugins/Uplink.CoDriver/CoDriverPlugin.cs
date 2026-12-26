using Uplink.Plugins;

namespace Uplink.CoDriver;

/// <summary>
/// Co-Driver (v2.0 step 3b): brings Uplink's "routes" making tools. Makes ground routes: the route editor, Record a Route, New from Places and from Points, Merge, Copy Points and Route Map editing. What it makes stays in Uplink's libraries with
/// the plugin off or removed. Its tools move into this plugin file step by step during 2.x; for now it switches on the
/// ones Uplink carries, through kit 2's Offer.
/// </summary>
public sealed class CoDriverPlugin : IUplinkPlugin
{
	public void Start(IPluginHost host)
	{
		host.Offer("routes");
		host.Log("Co-Driver started (kit " + host.Api + ", Uplink " + host.AppVersion + ")");
	}

	public void Stop() { }
}
