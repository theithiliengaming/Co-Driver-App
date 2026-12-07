namespace Uplink.Capture;

public interface ISessionEnvironment
{
	PreparedSession Prepare(SessionRequest request);

	bool IsGamePresent(out string description);

	bool? LookForHud()
	{
		return null;
	}
}
