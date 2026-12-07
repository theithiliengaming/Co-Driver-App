namespace Uplink.Panel;

public static class NavigationOverlay
{
	public static bool Wanted(bool navigationOn, bool overlayShown, bool gameFound, bool gameInFront, bool keepUp)
	{
		if (navigationOn & overlayShown & gameFound)
		{
			return gameInFront | keepUp;
		}
		return false;
	}
}
