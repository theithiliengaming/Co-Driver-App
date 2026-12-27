using System;
using System.Security.Cryptography;
using System.Text;

namespace Uplink.Panel;

public static class ProtectedSecret
{
	private static readonly byte[] Purpose = Encoding.UTF8.GetBytes("uplink-panel-settings-v1");

	public static string? LastFailure { get; private set; }

	public static bool IsProtected(string? stored)
	{
		if (stored != null && stored.Length > 0)
		{
			return stored.StartsWith("dpapi:", StringComparison.Ordinal) || stored.StartsWith(LinuxPrefix, StringComparison.Ordinal);
		}
		return false;
	}

	public static string Protect(string? plain)
	{
		LastFailure = null;
		if (plain == null || plain.Length <= 0)
		{
			return "";
		}
		if (IsProtected(plain))
		{
			return plain;
		}
		if (!OperatingSystem.IsWindows())
		{
			try { return LinuxPrefix + Convert.ToBase64String(LinuxSeal(Encoding.UTF8.GetBytes(plain))); }
			catch (Exception ex) when (ex is CryptographicException or System.IO.IOException or UnauthorizedAccessException)
			{
				LastFailure = "could not protect the stored key (" + ex.Message + "); it is saved in plain text";
				return plain;
			}
		}
		try
		{
			byte[] inArray = ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), Purpose, DataProtectionScope.CurrentUser);
			return "dpapi:" + Convert.ToBase64String(inArray);
		}
		catch (Exception ex) when ((ex is CryptographicException || ex is PlatformNotSupportedException || ex is NotSupportedException) ? true : false)
		{
			LastFailure = "could not protect the stored key (" + ex.Message + "); it is saved in plain text";
			return plain;
		}
	}

	public static string Reveal(string? stored)
	{
		if (stored == null || stored.Length <= 0)
		{
			return "";
		}
		if (!IsProtected(stored))
		{
			return stored;
		}
		if (stored.StartsWith(LinuxPrefix, StringComparison.Ordinal))
		{
			try { return Encoding.UTF8.GetString(LinuxOpen(Convert.FromBase64String(stored.Substring(LinuxPrefix.Length)))); }
			catch (Exception ex) when (ex is CryptographicException or FormatException or System.IO.IOException or UnauthorizedAccessException) { return ""; }
		}
		try
		{
			byte[] encryptedData = Convert.FromBase64String(stored.Substring("dpapi:".Length));
			return Encoding.UTF8.GetString(ProtectedData.Unprotect(encryptedData, Purpose, DataProtectionScope.CurrentUser));
		}
		catch (Exception ex) when ((ex is CryptographicException || ex is FormatException || ex is PlatformNotSupportedException || ex is NotSupportedException) ? true : false)
		{
			return "";
		}
	}

	// Uplink for Linux (v2.0), where there is no DPAPI: AES-GCM with a random 256-bit key kept in a file only this user can
	// read (~/.config/Interstellar/Uplink/secret.key, mode 600). Like DPAPI, it keeps keys and passphrases out of plain text
	// in settings files; another program running as the same user could still read it, as with DPAPI.
	private const string LinuxPrefix = "aesgcm1:";

	private static byte[] LinuxKey()
	{
		string folder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Interstellar", "Uplink");
		string file = System.IO.Path.Combine(folder, "secret.key");
		if (System.IO.File.Exists(file)) { byte[] k = System.IO.File.ReadAllBytes(file); if (k.Length == 32) return k; }
		System.IO.Directory.CreateDirectory(folder);
		byte[] key = RandomNumberGenerator.GetBytes(32);
		using (var stream = new System.IO.FileStream(file, new System.IO.FileStreamOptions { Mode = System.IO.FileMode.Create, Access = System.IO.FileAccess.Write, UnixCreateMode = System.IO.UnixFileMode.UserRead | System.IO.UnixFileMode.UserWrite }))
			stream.Write(key);
		return key;
	}

	private static readonly byte[] LinuxPurpose = Encoding.UTF8.GetBytes("uplink-dashes-settings-linux-v1");

	private static byte[] LinuxSeal(byte[] plain)
	{
		byte[] nonce = RandomNumberGenerator.GetBytes(12), tag = new byte[16], sealedBytes = new byte[plain.Length];
		using (var aes = new AesGcm(LinuxKey(), 16)) aes.Encrypt(nonce, plain, sealedBytes, tag, LinuxPurpose);
		byte[] all = new byte[12 + 16 + plain.Length];
		nonce.CopyTo(all, 0); tag.CopyTo(all, 12); sealedBytes.CopyTo(all, 28);
		return all;
	}

	private static byte[] LinuxOpen(byte[] all)
	{
		if (all.Length < 28) throw new CryptographicException("too short");
		byte[] plain = new byte[all.Length - 28];
		using (var aes = new AesGcm(LinuxKey(), 16)) aes.Decrypt(all.AsSpan(0, 12), all.AsSpan(28), all.AsSpan(12, 16), plain, LinuxPurpose);
		return plain;
	}
}
