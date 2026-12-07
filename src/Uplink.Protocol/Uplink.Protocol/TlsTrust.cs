using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Uplink.Protocol;

public static class TlsTrust
{
	public static string FingerprintOf(X509Certificate certificate)
	{
		return Convert.ToHexString(SHA256.HashData(certificate.GetRawCertData()));
	}

	public static string? Normalise(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		string text2 = text.Trim();
		if (text2.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
		{
			text2 = text2.Substring("sha256:".Length);
		}
		Span<char> span = stackalloc char[64];
		int num = 0;
		string text3 = text2;
		foreach (char c in text3)
		{
			bool flag;
			switch (c)
			{
			case '\t':
			case ' ':
			case '-':
			case ':':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				if (!Uri.IsHexDigit(c))
				{
					return null;
				}
				if (num == 64)
				{
					return null;
				}
				span[num++] = char.ToUpperInvariant(c);
			}
		}
		if (num != 64)
		{
			return null;
		}
		return new string(span);
	}

	public static bool Matches(X509Certificate? certificate, string? pinned)
	{
		if (certificate == null)
		{
			return false;
		}
		string text = Normalise(pinned);
		if (text == null)
		{
			return false;
		}
		string s = FingerprintOf(certificate);
		return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(s), Encoding.ASCII.GetBytes(text));
	}

	public static string ForDisplay(string fingerprint)
	{
		string text = Normalise(fingerprint);
		if (text == null)
		{
			return fingerprint;
		}
		char[] array = new char[text.Length + text.Length / 2 - 1];
		int num = 0;
		for (int i = 0; i < text.Length; i += 2)
		{
			if (num > 0)
			{
				array[num++] = ':';
			}
			array[num++] = text[i];
			array[num++] = text[i + 1];
		}
		return new string(array);
	}
}
