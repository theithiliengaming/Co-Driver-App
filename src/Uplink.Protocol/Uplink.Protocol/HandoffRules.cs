using System;

namespace Uplink.Protocol;

public static class HandoffRules
{
	public static readonly TimeSpan DefaultLife = TimeSpan.FromMinutes(5L);

	public static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(5L);

	public static HandoffVerdict Check(CoreHandoff? handoff, DateTime nowUtc, bool pinnedNow, CoreAddress? hereNow = null)
	{
		CoreAddress coreAddress = handoff?.Target;
		if ((object)coreAddress == null || !IsUsable(coreAddress))
		{
			return HandoffVerdict.Unusable;
		}
		if (handoff.ExpiresAtUtcMicros > 0 && ProtocolTime.FromMicros(handoff.ExpiresAtUtcMicros) <= nowUtc)
		{
			return HandoffVerdict.Expired;
		}
		if (pinnedNow)
		{
			string fingerprint = coreAddress.Fingerprint;
			if (fingerprint == null || fingerprint.Length <= 0)
			{
				return HandoffVerdict.WouldStopPinning;
			}
		}
		if ((object)hereNow != null && IsSamePlace(hereNow, coreAddress))
		{
			return HandoffVerdict.AlreadyThere;
		}
		return HandoffVerdict.Offer;
	}

	public static bool IsSamePlace(CoreAddress a, CoreAddress b)
	{
		if (a.Port == b.Port)
		{
			return string.Equals(a.Host, b.Host, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool IsUsable(CoreAddress? address)
	{
		if ((object)address == null)
		{
			return false;
		}
		int port = address.Port;
		if ((port < 1 || port > 65535) ? true : false)
		{
			return false;
		}
		string host = address.Host;
		if (host != null)
		{
			port = host.Length;
			if (port > 0 && port <= 253)
			{
				string text = host;
				foreach (char c in text)
				{
					bool flag = !char.IsAsciiLetterOrDigit(c);
					if (flag)
					{
						bool flag2 = ((c == '-' || c == '.' || c == ':') ? true : false);
						flag = !flag2;
					}
					if (flag)
					{
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	public static string Describe(CoreHandoff handoff)
	{
		return handoff.Reason + " - join " + handoff.Target.Describe() + "?";
	}

	public static string Explain(HandoffVerdict verdict)
	{
		return verdict switch
		{
			HandoffVerdict.Offer => "", 
			HandoffVerdict.Expired => "that invitation has expired", 
			HandoffVerdict.WouldStopPinning => "that Core was offered without a fingerprint, and this connection is pinned - moving would stop checking who answers", 
			HandoffVerdict.Unusable => "that is not an address this panel can connect to", 
			HandoffVerdict.AlreadyThere => "this panel is already on that Core", 
			_ => "refused", 
		};
	}
}
