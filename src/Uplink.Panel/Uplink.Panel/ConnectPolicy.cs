namespace Uplink.Panel;

/// <summary>
/// When Co-Driver opens its live link to the server, and how a failed link is explained.
/// Kept free of UI so the route checks can test it.
/// </summary>
public static class ConnectPolicy
{
	/// <summary>
	/// At startup: connect when this PC has a login and either the racer mode talks to the server (Race or
	/// Lobby) or a race-control key is saved here. Before v1.1 only the mode counted, so staff on a Navigate or Practice
	/// install signed in once and then never connected again.
	/// </summary>
	/// From v1.1.1 a racer who was in a party when Co-Driver closed connects too, in any mode, so their party (and its races)
	/// keep working from Navigate or Practice.
	public static bool AtStartup(bool modeUsesServer, bool hasLogin, bool hasStaffKey, bool inParty = false) => hasLogin && (modeUsesServer || hasStaffKey || inParty);

	/// <summary>Race Control (opening it, signing in, Check Server Uplink): connect whenever there is a login and no link, whatever the mode.</summary>
	public static bool ForRaceControl(bool hasLogin, bool connected) => hasLogin && !connected;

	/// <summary>The server's name for people: "Interstellar Core" from the build's label; never the address or port.</summary>
	public static string CoreName(string? label) => string.IsNullOrWhiteSpace(label) ? "the server" : label.Trim().EndsWith(" Core", System.StringComparison.OrdinalIgnoreCase) ? label.Trim() : label.Trim() + " Core";

	/// <summary>The one-line link status shown in the app (Home, SETUP, Settings ▸ Server). The address is in Settings ▸ Server ▸ Details only.</summary>
	public static string LinkLine(string? label, bool connected, bool connecting, bool rejected)
	{
		string name = CoreName(label);
		if (connected) return "Connected to " + name;
		if (rejected) return name + " refused this login - sign in again (Account)";
		if (connecting) return "Connecting to " + name + "…";
		return "Not connected";
	}

	/// <summary>The live-link line of Check Server Uplink, from what was found. Never includes a key or a login.</summary>
	public static (bool Ok, string Text) LiveLink(int port, bool portOpen, bool connected, bool rejected)
	{
		if (connected) return (true, $"Live link (MQTT, port {port}): connected");
		if (!portOpen) return (false, $"Live link (MQTT, port {port}): this PC can't reach the port - a firewall, VPN or network is blocking it");
		if (rejected) return (false, $"Live link (MQTT, port {port}): the server refused this login - the key may be revoked; sign in again with your key");
		return (false, $"Live link (MQTT, port {port}): the port answers but the link didn't come up - press Check Server Uplink again");
	}
}

/// <summary>Whether this PC was in a party last time it heard (party-memory.json beside the app), so it reconnects at startup.</summary>
public static class PartyMemory
{
	private static string FilePath => System.IO.Path.Combine(Uplink.Contracts.UserData.Folder, "party-memory.json");

	private static bool? _was;

	public static bool WasInParty
	{
		get
		{
			if (_was is { } w) return w;
			try { _was = System.IO.File.Exists(FilePath) && System.IO.File.ReadAllText(FilePath).Contains("true"); }
			catch (System.Exception ex) when (ex is System.IO.IOException or System.UnauthorizedAccessException) { _was = false; }
			return _was.Value;
		}
	}

	public static void Remember(bool inParty)
	{
		if (_was == inParty) return;
		_was = inParty;
		try { System.IO.File.WriteAllText(FilePath, inParty ? "{ \"inParty\": true }" : "{ \"inParty\": false }"); }
		catch (System.Exception ex) when (ex is System.IO.IOException or System.UnauthorizedAccessException) { }
	}
}
