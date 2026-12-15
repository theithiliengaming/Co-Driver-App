namespace Uplink.Core.Api;

/// <summary>At most <see cref="Tries"/> party joins per address in <see cref="Window"/>: enough for a typo or two, too few to guess keys.</summary>
public static class PartyJoinLimiter
{
	public const int Tries = 10;

	public static readonly TimeSpan Window = TimeSpan.FromMinutes(10);

	private static readonly Dictionary<string, (DateTime Start, int Count)> Seen = new(StringComparer.Ordinal);

	private static readonly object Gate = new();

	public static bool Allow(string address, DateTime now) => Allow(address, now, Tries);

	/// <summary>The same with its own limit (coordinator sign-ins: each key also locks after five wrong tries).</summary>
	public static bool Allow(string address, DateTime now, int tries)
	{
		lock (Gate)
		{
			if (Seen.Count > 10000)
				foreach (var old in Seen.Where(kv => now - kv.Value.Start > Window).Select(kv => kv.Key).ToList()) Seen.Remove(old);
			if (!Seen.TryGetValue(address, out var s) || now - s.Start > Window) s = (now, 0);
			if (s.Count >= tries) { Seen[address] = s; return false; }
			Seen[address] = (s.Start, s.Count + 1);
			return true;
		}
	}

	/// <summary>For tests.</summary>
	public static void Reset()
	{
		lock (Gate) Seen.Clear();
	}
}
