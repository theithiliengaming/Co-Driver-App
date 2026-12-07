namespace Uplink.Panel;

public static class LockedPanel
{
	public static string? Refuse(bool locked, bool signedIn)
	{
		if (!locked | signedIn)
		{
			return null;
		}
		if (!DefaultCore.IsConfigured)
		{
			return "This panel is locked and has no Core compiled in, so nothing can sign in. It was published wrong.";
		}
		return "Sign in first - this panel is locked to " + DefaultCore.LabelOrHost + ".";
	}
}
