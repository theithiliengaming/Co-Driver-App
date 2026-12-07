namespace Uplink.Protocol;

public static class NoticeRules
{
	public static bool MayBeReportedByARacer(AckState state)
	{
		if ((uint)(state - 1) <= 2u)
		{
			return true;
		}
		return false;
	}
}
