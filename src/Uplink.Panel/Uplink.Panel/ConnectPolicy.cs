namespace Uplink.Panel;

/// <summary>
/// When Co-Driver opens its live link to the server, and how a failed link is explained.
/// Kept free of UI so the route checks can test it.
/// </summary>
public static class ConnectPolicy
{
	/// <summary>
	/// At startup: connect when this PC has a login and either the racer mode talks to the server (Organised event, Race with
	/// friends) or a race-control key is saved here. Before v1.1 only the mode counted, so staff on a Navigate or Race-the-clock
	/// install signed in once and then never connected again.
	/// </summary>
	public static bool AtStartup(bool modeUsesServer, bool hasLogin, bool hasStaffKey) => hasLogin && (modeUsesServer || hasStaffKey);

	/// <summary>Race Control (opening it, signing in, Check Server Uplink): connect whenever there is a login and no link, whatever the mode.</summary>
	public static bool ForRaceControl(bool hasLogin, bool connected) => hasLogin && !connected;

	/// <summary>The live-link line of Check Server Uplink, from what was found. Never includes a key or a login.</summary>
	public static (bool Ok, string Text) LiveLink(int port, bool portOpen, bool connected, bool rejected)
	{
		if (connected) return (true, $"Live link (MQTT, port {port}): connected");
		if (!portOpen) return (false, $"Live link (MQTT, port {port}): this PC can't reach the port - a firewall, VPN or network is blocking it");
		if (rejected) return (false, $"Live link (MQTT, port {port}): the server refused this login - the key may be revoked; sign in again with your key");
		return (false, $"Live link (MQTT, port {port}): the port answers but the link didn't come up - press Check Server Uplink again");
	}
}
