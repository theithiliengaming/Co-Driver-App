using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Uplink.Protocol;

/// <summary>
/// Parties: a host makes one and shares its key; anyone with Co-Driver and the key joins (as a guest if they have no
/// account), and everyone in it sees everyone else's position, name, role and colour. A party rides on a Core lobby
/// marked as a party. Party messages go on each racer's own topics (<see cref="Topics.PartyRequest"/> and friends) as
/// plain JSON, so the Core decides exactly who sees whom (live events can hide party markers).
/// </summary>
public static class PartyRoles
{
	public const string Driver = "Driver";
	public const string CoDriver = "Co-Driver";
	public const string Support = "Support";
	public const string Security = "Security";
	public const string Media = "Media";
	public const string Spectator = "Spectator";

	public static readonly IReadOnlyList<string> All = new[] { Driver, CoDriver, Support, Security, Media, Spectator };

	/// <summary>The role as written in <see cref="All"/>, or null when it is not one.</summary>
	public static string? Normalise(string? role) =>
		All.FirstOrDefault(r => string.Equals(r, role?.Trim(), StringComparison.OrdinalIgnoreCase));
}

/// <summary>Party keys: 8 letters and digits that are hard to mix up, shown as CD-XXXX-XXXX.</summary>
public static class PartyKeys
{
	public const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

	public const int Length = 8;

	public static string New()
	{
		var chars = new char[Length];
		for (int i = 0; i < Length; i++) chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
		return new string(chars);
	}

	/// <summary>"cd-7kq4 m2xf", "7KQ4M2XF" → "7KQ4M2XF"; null when it cannot be a key.</summary>
	public static string? Normalise(string? text)
	{
		if (string.IsNullOrWhiteSpace(text)) return null;
		var s = new StringBuilder();
		foreach (char c in text.Trim().ToUpperInvariant())
			if (char.IsAsciiLetterOrDigit(c)) s.Append(c);
		var key = s.ToString();
		if (key.StartsWith("CD", StringComparison.Ordinal) && key.Length == Length + 2) key = key[2..];
		// Keys never use 0, 1, O, I or L, so they cannot be mixed up when read out or typed.
		return key.Length == Length && key.All(c => Alphabet.Contains(c)) ? key : null;
	}

	public static string Format(string key) => key.Length == Length ? $"CD-{key[..4]}-{key[4..]}" : key;
}

/// <summary>A request from the app to the Core about parties (topic racer/&lt;uuid&gt;/party/req).</summary>
public sealed class PartyRequest
{
	public const string Create = "create";
	public const string Join = "join";
	public const string Leave = "leave";
	public const string NewKey = "newkey";
	public const string Size = "size";
	public const string Role = "role";
	public const string Kick = "kick";
	/// <summary>Host: end the party for everyone at once.</summary>
	public const string Disband = "disband";
	public const string Name = "name";
	public const string Colour = "colour";
	/// <summary>Host: the party's course (the checkpoints of one of their routes), or null to clear it.</summary>
	public const string SetCourse = "course";
	/// <summary>Host: a ready check for a party race on the course.</summary>
	public const string Prepare = "prepare";
	/// <summary>Anyone in the race: ready (or not).</summary>
	public const string Ready = "ready";
	/// <summary>Host: start the countdown (everyone ready starts together).</summary>
	public const string Go = "go";
	/// <summary>Host: end the race now and log it.</summary>
	public const string Finish = "finish";
	/// <summary>Host: clear the race (back to no race).</summary>
	public const string Reset = "reset";

	public string RequestId { get; set; } = "";

	public string Action { get; set; } = "";

	/// <summary>Join: the party key. Create/Name: the name.</summary>
	public string? Key { get; set; }

	public string? Text { get; set; }

	public int? MaxSize { get; set; }

	/// <summary>Role/Kick: who.</summary>
	public string? Uuid { get; set; }

	public string? RoleName { get; set; }

	/// <summary>Colour: "#RRGGBB" (null = the default).</summary>
	public string? ColourHex { get; set; }

	/// <summary>Course: the course (start, checkpoints, finish) made from the host's route.</summary>
	public EventCourse? Course { get; set; }

	/// <summary>Ready: true = ready.</summary>
	public bool? IsReady { get; set; }

	/// <summary>Go: the countdown in seconds (default 10).</summary>
	public int? Seconds { get; set; }

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, PartyJson.Options);

	public static PartyRequest? FromBytes(ReadOnlySpan<byte> bytes) => PartyJson.Read<PartyRequest>(bytes);
}

/// <summary>The Core's answer to a <see cref="PartyRequest"/> (topic racer/&lt;uuid&gt;/party/ack).</summary>
public sealed class PartyReply
{
	public string RequestId { get; set; } = "";

	public bool Ok { get; set; }

	public string? Error { get; set; }

	public string? Detail { get; set; }

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, PartyJson.Options);

	public static PartyReply? FromBytes(ReadOnlySpan<byte> bytes) => PartyJson.Read<PartyReply>(bytes);
}

/// <summary>One person in a party, as everyone in it sees them.</summary>
public sealed class PartyMemberInfo
{
	public string Uuid { get; set; } = "";

	public string Name { get; set; } = "";

	/// <summary>One of <see cref="PartyRoles.All"/>, set by the host (null = none yet).</summary>
	public string? Role { get; set; }

	/// <summary>The colour they picked for themselves ("#RRGGBB"), or null.</summary>
	public string? Colour { get; set; }

	public bool IsHost { get; set; }

	public bool Guest { get; set; }

	public bool Online { get; set; }

	/// <summary>Racing in a live event that hides party markers: not shown to the party for now.</summary>
	public bool Hidden { get; set; }
}

/// <summary>The party a racer is in, as the Core sends it to them (topic racer/&lt;uuid&gt;/party, retained). Empty PartyId = no party.</summary>
public sealed class PartyState
{
	public string PartyId { get; set; } = "";

	public string Name { get; set; } = "";

	public string HostUuid { get; set; } = "";

	/// <summary>The join key (only sent to the host), as CD-XXXX-XXXX.</summary>
	public string? Key { get; set; }

	public int MaxSize { get; set; }

	public List<PartyMemberInfo> Members { get; set; } = new();

	/// <summary>True when this racer is in a live event that hides party markers: they see no one, and no one sees them.</summary>
	public bool Hidden { get; set; }

	public string? HiddenReason { get; set; }

	public long Revision { get; set; }

	/// <summary>The course the host set for party races (everyone can add it to their own routes), or null.</summary>
	public EventCourse? Course { get; set; }

	/// <summary>The party race, when one is being prepared, run or has just ended; null = none.</summary>
	public PartyRace? Race { get; set; }

	public bool InParty => PartyId.Length > 0;

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, PartyJson.Options);

	public static PartyState? FromBytes(ReadOnlySpan<byte> bytes) => PartyJson.Read<PartyState>(bytes);
}

/// <summary>
/// A party race: the host sets a course, calls a ready check, and starts a countdown; everyone ready starts together and
/// the server times each of them through the course's checkpoints and finish, like an event. The run is logged.
/// </summary>
public sealed class PartyRace
{
	/// <summary>Preparing (ready check), CountingDown, Running or Ended.</summary>
	public string Phase { get; set; } = "";

	public long Generation { get; set; }

	public string Name { get; set; } = "";

	public DateTime? StartUtc { get; set; }

	public DateTime ServerUtc { get; set; }

	/// <summary>Checkpoints and the finish (the finish is the last).</summary>
	public int Gates { get; set; }

	public List<PartyRacer> Racers { get; set; } = new();
}

/// <summary>One racer in a party race.</summary>
public sealed class PartyRacer
{
	public string Uuid { get; set; } = "";

	public string Name { get; set; } = "";

	/// <summary>Entered, Ready, Racing, Finished, DidNotStart, Withdrawn, Stranded...</summary>
	public string State { get; set; } = "";

	/// <summary>Checkpoints passed so far (the finish included).</summary>
	public int Passed { get; set; }

	/// <summary>Time at the last checkpoint passed, from the start.</summary>
	public long? LastSplitMs { get; set; }

	/// <summary>Finish time, from the start.</summary>
	public long? FinishMs { get; set; }

	/// <summary>Place among the finishers (1 = first), or 0.</summary>
	public int Place { get; set; }
}

/// <summary>POST /api/party/join: someone without an account joins a party with its key.</summary>
public sealed class PartyJoinRequest
{
	public string Key { get; set; } = "";

	public string Name { get; set; } = "";
}

public sealed class PartyJoinAnswer
{
	public bool Ok { get; set; }

	public string? Error { get; set; }

	/// <summary>The guest's pairing string (uuid:key:fingerprint): the app connects with it like any racer.</summary>
	public string? Pairing { get; set; }

	public string? Party { get; set; }

	public string? Host { get; set; }
}

public static class PartyJson
{
	public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

	public static T? Read<T>(ReadOnlySpan<byte> bytes) where T : class
	{
		if (bytes.Length == 0) return null;
		try { return JsonSerializer.Deserialize<T>(bytes, Options); }
		catch (JsonException) { return null; }
	}

	/// <summary>"#RRGGBB", or null when it is not one.</summary>
	public static string? Colour(string? text)
	{
		var t = text?.Trim() ?? "";
		if (t.Length == 7 && t[0] == '#' && t.Skip(1).All(Uri.IsHexDigit)) return t.ToUpperInvariant();
		return null;
	}

	/// <summary>A display name: 2-24 characters, no control characters.</summary>
	public static string? Name(string? text)
	{
		var t = new string((text ?? "").Where(c => !char.IsControl(c)).ToArray()).Trim();
		return t.Length is >= 2 and <= 24 ? t : null;
	}
}
