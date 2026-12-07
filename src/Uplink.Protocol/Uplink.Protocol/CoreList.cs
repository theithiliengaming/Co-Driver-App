using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;

namespace Uplink.Protocol;

public static class CoreList
{
	internal sealed class Entry
	{
		public string? Host { get; init; }

		public int? Port { get; init; }

		public string? Fingerprint { get; init; }

		public string? Label { get; init; }
	}

	public static IReadOnlyList<CoreAddress> Compiled(Assembly assembly)
	{
		using Stream stream = assembly.GetManifestResourceStream("Uplink.Cores.json");
		if (stream == null)
		{
			return Array.Empty<CoreAddress>();
		}
		using StreamReader streamReader = new StreamReader(stream);
		return Parse(streamReader.ReadToEnd());
	}

	public static IReadOnlyList<CoreAddress> Parse(string json)
	{
		List<Entry> list;
		try
		{
			list = JsonSerializer.Deserialize(json, CoreListJsonContext.Default.ListEntry);
		}
		catch (JsonException ex)
		{
			throw new FormatException("the Core list is not a JSON array of Cores: " + ex.Message, ex);
		}
		if (list == null)
		{
			throw new FormatException("the Core list is null - write [] for no Cores");
		}
		List<CoreAddress> list2 = new List<CoreAddress>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = "entry " + (i + 1).ToString(CultureInfo.InvariantCulture);
			Entry entry = list[i] ?? throw new FormatException(text + " is null");
			CoreAddress address = new CoreAddress
			{
				Host = (entry.Host?.Trim() ?? ""),
				Port = (entry.Port ?? 1883),
				Fingerprint = TlsTrust.Normalise(entry.Fingerprint),
				Label = (string.IsNullOrWhiteSpace(entry.Label) ? null : entry.Label.Trim())
			};
			if (address.Host.Length == 0)
			{
				throw new FormatException(text + " has no host");
			}
			if (!HandoffRules.IsUsable(address))
			{
				throw new FormatException(text + " (" + address.Describe() + ") is not an address anything could connect to");
			}
			if (address.Fingerprint == null)
			{
				throw new FormatException(text + " (" + address.Describe() + ") has no usable fingerprint - a SHA-256 is 64 hex characters, and a Core nothing pins is one a panel would trust whoever answered for");
			}
			if (list2.Any((CoreAddress already) => HandoffRules.IsSamePlace(already, address)))
			{
				throw new FormatException(text + " (" + address.Describe() + ") is listed twice");
			}
			list2.Add(address);
		}
		return list2;
	}

	public static string Describe(IReadOnlyList<CoreAddress> cores)
	{
		if (cores.Count != 0)
		{
			return string.Join(", then ", cores.Select((CoreAddress c) =>
			{
				string host = c.Host;
				string text = c.Port.ToString(CultureInfo.InvariantCulture);
				string label = c.Label;
				return host + ":" + text + ((label != null && label.Length > 0) ? (" (" + label + ")") : "");
			}));
		}
		return "none compiled in";
	}
}
