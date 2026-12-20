using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Uplink.Panel.FeedCheck;

/// <summary>Each driver's feed-check box and calibration, per event, on race control's PC (feed-check.json), so a restart keeps them.</summary>
public static class FeedCheckMemory
{
	public sealed record Setup(int X, int Y, int W, int H, double? Off, double? On);

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "feed-check.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	private static Dictionary<string, Setup>? _all;

	private static Dictionary<string, Setup> All()
	{
		if (_all != null) return _all;
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<Dictionary<string, Setup>>(File.ReadAllText(FilePath), Json) is { } d) return _all = d;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return _all = new Dictionary<string, Setup>();
	}

	private static string Key(string eventId, string name) => eventId + "|" + name.ToLowerInvariant();

	public static Setup? Find(string eventId, string name) => All().GetValueOrDefault(Key(eventId, name));

	public static void Save(string eventId, string name, Setup setup)
	{
		All()[Key(eventId, name)] = setup;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(_all, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
