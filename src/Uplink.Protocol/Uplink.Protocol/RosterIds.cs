namespace Uplink.Protocol;

public static class RosterIds
{
	public static string PartitionFor(string teamId)
	{
		return "team-" + teamId;
	}
}
