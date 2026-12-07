using System;

namespace Uplink.Protocol;

public readonly record struct RacerCredential(string Uuid, string Key, string? Fingerprint = null)
{
	public static bool TryParsePairingString(string? text, out RacerCredential credential, out string? error)
	{
		credential = default;
		error = null;
		if (string.IsNullOrWhiteSpace(text))
		{
			error = "nothing to parse";
			return false;
		}
		string[] array = text.Trim().Split(':', 3);
		int num = array.Length;
		if ((uint)(num - 2) > 1u)
		{
			error = "expected uuid:key or uuid:key:fingerprint";
			return false;
		}
		if (!Guid.TryParse(array[0], out var result))
		{
			error = "the first part is not a UUID";
			return false;
		}
		if (array[1].Length < 20)
		{
			error = "the key is too short to be one of ours";
			return false;
		}
		string text2 = null;
		if (array.Length == 3)
		{
			text2 = TlsTrust.Normalise(array[2]);
			if (text2 == null)
			{
				error = "the third part is not a SHA-256 fingerprint (64 hex characters)";
				return false;
			}
		}
		credential = new RacerCredential(result.ToString("D"), array[1], text2);
		return true;
	}

	public RacerCredential WithFingerprint(string? fingerprint)
	{
		return this with
		{
			Fingerprint = TlsTrust.Normalise(fingerprint)
		};
	}
}
