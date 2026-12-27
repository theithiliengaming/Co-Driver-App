using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Uplink.Contracts.Plugins;

/// <summary>
/// plugin.sig (v2.0 plugin kit): Interstellar's signature over a plugin's folder. It lists every file with its SHA-256 and
/// is signed (ECDSA P-256, SHA-256) by a key whose public half is built into Uplink. A plugin loads only when its
/// signature is good, every file matches, and no file was added: a changed or extra DLL means it isn't loaded. Only
/// Interstellar-signed (first-party) plugins load for now, because a plugin can read the player's telemetry, and the
/// Star Citizen Developer Terms keep that on the player's PC.
/// </summary>
public static class PluginSignature
{
	public const string FileName = "plugin.sig";

	public sealed record Signed
	{
		/// <summary>Which key signed it: the first 16 hex digits of the SHA-256 of its public key.</summary>
		public string KeyId { get; init; } = "";
		public string Signer { get; init; } = "";
		public DateTime SignedUtc { get; init; }
		/// <summary>Every file in the folder but plugin.sig, by its path inside the folder ('/' between folders), and its SHA-256.</summary>
		public SortedDictionary<string, string> Files { get; init; } = new(StringComparer.Ordinal);
		/// <summary>Base64 of the ECDSA signature over <see cref="Payload"/>.</summary>
		public string Signature { get; init; } = "";
	}

	/// <summary>The result of checking a folder.</summary>
	public sealed record Check(bool Ok, string? Problem, string? KeyId, string? Signer);

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	/// <summary>A key id: the first 16 hex digits of the SHA-256 of the public key (SubjectPublicKeyInfo).</summary>
	public static string KeyIdOf(byte[] publicKey) => Convert.ToHexString(SHA256.HashData(publicKey))[..16].ToLowerInvariant();

	/// <summary>Every file under the folder (not plugin.sig), path inside the folder → SHA-256 hex.</summary>
	public static SortedDictionary<string, string> Hashes(string folder)
	{
		var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
		foreach (string path in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
		{
			string rel = Path.GetRelativePath(folder, path).Replace('\\', '/');
			if (rel == FileName) continue;
			using FileStream s = File.OpenRead(path);
			files[rel] = Convert.ToHexString(SHA256.HashData(s)).ToLowerInvariant();
		}
		return files;
	}

	/// <summary>What is signed: the key id, the signer, the time and the file list, one line each, in a fixed order.</summary>
	public static byte[] Payload(Signed s)
	{
		var b = new StringBuilder();
		b.Append("uplink-plugin-signature-1\n");
		b.Append("key ").Append(s.KeyId).Append('\n');
		b.Append("signer ").Append(s.Signer).Append('\n');
		b.Append("signed ").Append(s.SignedUtc.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
		// Always in ordinal order: a list read back from JSON would otherwise sort by culture and sign differently.
		foreach (var (path, hash) in s.Files.OrderBy(kv => kv.Key, StringComparer.Ordinal)) b.Append(hash).Append(' ').Append(path).Append('\n');
		return Encoding.UTF8.GetBytes(b.ToString());
	}

	/// <summary>Makes a new signing key. Returns (private key PKCS#8 PEM, public key as base64 SubjectPublicKeyInfo).</summary>
	public static (string PrivatePem, string PublicKey) NewKey()
	{
		using ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
		return (key.ExportPkcs8PrivateKeyPem(), Convert.ToBase64String(key.ExportSubjectPublicKeyInfo()));
	}

	/// <summary>Signs a plugin's folder with a private key (PEM) and writes plugin.sig into it.</summary>
	public static Signed Sign(string folder, string privatePem, string signer)
	{
		using ECDsa key = ECDsa.Create();
		key.ImportFromPem(privatePem);
		var unsigned = new Signed { KeyId = KeyIdOf(key.ExportSubjectPublicKeyInfo()), Signer = signer, SignedUtc = DateTime.UtcNow, Files = Hashes(folder) };
		Signed signed = unsigned with { Signature = Convert.ToBase64String(key.SignData(Payload(unsigned), HashAlgorithmName.SHA256)) };
		File.WriteAllText(Path.Combine(folder, FileName), JsonSerializer.Serialize(signed, Json));
		return signed;
	}

	/// <summary>
	/// Checks a plugin's folder against the trusted public keys (base64 SubjectPublicKeyInfo): plugin.sig is there, made by
	/// a trusted key, its signature is good, and the files on disk are exactly the files it lists.
	/// </summary>
	public static Check Verify(string folder, IEnumerable<string> trustedKeys)
	{
		string sigPath = Path.Combine(folder, FileName);
		if (!File.Exists(sigPath)) return new Check(false, "it isn't signed (no plugin.sig)", null, null);
		Signed? s;
		try { s = JsonSerializer.Deserialize<Signed>(File.ReadAllText(sigPath), Json); }
		catch (Exception ex) when (ex is JsonException or IOException) { return new Check(false, "its plugin.sig can't be read", null, null); }
		if (s == null || s.Signature.Length == 0) return new Check(false, "its plugin.sig is empty", null, null);
		byte[]? publicKey = trustedKeys.Select(k => { try { return Convert.FromBase64String(k.Trim()); } catch (FormatException) { return null; } })
			.FirstOrDefault(k => k != null && KeyIdOf(k) == s.KeyId);
		if (publicKey == null) return new Check(false, "it isn't signed by Interstellar eSports (unknown key " + s.KeyId + ")", s.KeyId, s.Signer);
		using ECDsa key = ECDsa.Create();
		key.ImportSubjectPublicKeyInfo(publicKey, out _);
		byte[] signature;
		try { signature = Convert.FromBase64String(s.Signature); }
		catch (FormatException) { return new Check(false, "its signature is damaged", s.KeyId, s.Signer); }
		if (!key.VerifyData(Payload(s), signature, HashAlgorithmName.SHA256)) return new Check(false, "its signature doesn't match (plugin.sig was changed)", s.KeyId, s.Signer);
		SortedDictionary<string, string> now = Hashes(folder);
		string? extra = now.Keys.FirstOrDefault(p => !s.Files.ContainsKey(p));
		if (extra != null) return new Check(false, "a file was added after it was signed: " + extra, s.KeyId, s.Signer);
		string? missing = s.Files.Keys.FirstOrDefault(p => !now.ContainsKey(p));
		if (missing != null) return new Check(false, "a signed file is missing: " + missing, s.KeyId, s.Signer);
		string? changed = s.Files.FirstOrDefault(kv => now[kv.Key] != kv.Value).Key;
		if (changed != null) return new Check(false, "a file was changed after it was signed: " + changed, s.KeyId, s.Signer);
		return new Check(true, null, s.KeyId, s.Signer);
	}
}
