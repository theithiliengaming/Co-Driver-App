using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Contracts.Plugins;

/// <summary>
/// The keys whose signatures Uplink trusts (v2.0 plugin kit): only Interstellar eSports' own, so only first-party plugins
/// load. These are PUBLIC keys and are safe in the code; the private key that signs plugins is kept by the owner (and as a
/// GitHub Actions secret for plugin builds) and never goes into any repo.
/// </summary>
public static class PluginTrust
{
	/// <summary>
	/// Interstellar eSports' plugin signing keys (base64 SubjectPublicKeyInfo, as `Uplink.PluginSign keygen` prints them).
	/// Add a new key here before retiring an old one, so plugins signed with either keep loading.
	/// </summary>
	public static readonly IReadOnlyList<string> Interstellar = new[]
	{
		// Interstellar eSports plugin signing key 1 (P-256, key id 748cb167e733ed8d), made by the owner on 25 Dec 2026.
		"MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEgX/o0pcigtgRiWiRPvChPVC+q0t7uUZ9DqCrZ1dHaRQXgyD2DDPAF8Ye0b1ngv7Llt6mJCGuzpLdq8HC/cKGzA=="
	};

	/// <summary>
	/// A development build only (never a release): extra keys from the UPLINK_DEV_PLUGIN_KEYS environment variable
	/// (comma-separated), so CI and plugin authors can try a plugin signed with a test key.
	/// </summary>
	public const string DevKeysVariable = "UPLINK_DEV_PLUGIN_KEYS";

	/// <summary>The keys to trust: Interstellar's, plus the development keys in a development build.</summary>
	public static IReadOnlyList<string> Keys(bool developmentBuild)
	{
		if (!developmentBuild) return Interstellar;
		string extra = Environment.GetEnvironmentVariable(DevKeysVariable) ?? "";
		return Interstellar.Concat(extra.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).ToList();
	}
}
