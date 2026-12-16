using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Uplink.Protocol;

/// <summary>Team invite keys: TM-XXXX-XXXX (same letters as party keys: no 0, 1, O, I or L).</summary>
public static class TeamKeys
{
	public static string New() => PartyKeys.New();

	public static string? Normalise(string? text)
	{
		if (string.IsNullOrWhiteSpace(text)) return null;
		var s = new StringBuilder();
		foreach (char c in text.Trim().ToUpperInvariant()) if (char.IsAsciiLetterOrDigit(c)) s.Append(c);
		var key = s.ToString();
		if (key.StartsWith("TM", StringComparison.Ordinal) && key.Length == PartyKeys.Length + 2) key = key[2..];
		return key.Length == PartyKeys.Length && key.All(c => PartyKeys.Alphabet.Contains(c)) ? key : null;
	}

	public static string Format(string key) => key.Length == PartyKeys.Length ? $"TM-{key[..4]}-{key[4..]}" : key;
}

/// <summary>One of my teams, as the server sends it (Account ▸ Teams).</summary>
public sealed class RacingTeamInfo
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public bool IAmCaptain { get; set; }
	/// <summary>The invite key (captain only).</summary>
	public string? Key { get; set; }
	public List<RacingTeamMember> Members { get; set; } = new();
}

public sealed class RacingTeamMember
{
	public string Uuid { get; set; } = "";
	public string Name { get; set; } = "";
	public bool Captain { get; set; }
	public bool Online { get; set; }
}

/// <summary>A team event's rules, set by the coordinator.</summary>
public sealed class TeamRules
{
	public int MinMembers { get; set; } = 2;
	public int MaxMembers { get; set; } = 4;
	public List<TeamRole> Roles { get; set; } = new();
	/// <summary>Once the ready check starts, nobody changes role (the captain can't re-seat the team).</summary>
	public bool RolesLocked { get; set; } = true;
	public List<string> Vehicles { get; set; } = new();
	public List<string> Classes { get; set; } = new();

	public static TeamRules Defaults() => new()
	{
		Roles = new() { new TeamRole { Name = "Driver", Count = 1, MayDrive = true }, new TeamRole { Name = "Co-Driver", Count = 1, MayDrive = true } }
	};

	/// <summary>Cleans rules from the editor; null with a reason when they can't work.</summary>
	public static (TeamRules? Rules, string? Problem) Clean(TeamRules? r)
	{
		if (r == null) return (null, null);
		var roles = (r.Roles ?? new()).Where(x => x != null && !string.IsNullOrWhiteSpace(x.Name)).Take(8)
			.Select(x => new TeamRole { Name = new string(x.Name.Trim().Where(c => !char.IsControl(c)).Take(24).ToArray()), Count = Math.Clamp(x.Count, 0, 8), MayDrive = x.MayDrive }).ToList();
		if (roles.Count == 0) return (null, "add at least one role");
		if (roles.Select(x => x.Name.ToUpperInvariant()).Distinct().Count() != roles.Count) return (null, "two roles have the same name");
		if (!roles.Any(x => x.MayDrive)) return (null, "at least one role must be allowed to drive");
		int min = Math.Clamp(r.MinMembers, 1, 12), max = Math.Clamp(r.MaxMembers, 1, 12);
		if (min > max) return (null, "the smallest team is bigger than the largest");
		int fixedSeats = roles.Sum(x => x.Count);
		if (fixedSeats > max) return (null, $"the roles need {fixedSeats} people, more than the largest team ({max})");
		static List<string> List(IEnumerable<string>? items) => (items ?? Enumerable.Empty<string>()).Select(v => new string((v ?? "").Trim().Where(c => !char.IsControl(c)).Take(40).ToArray())).Where(v => v.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Take(40).ToList();
		return (new TeamRules { MinMembers = min, MaxMembers = max, Roles = roles, RolesLocked = r.RolesLocked, Vehicles = List(r.Vehicles), Classes = List(r.Classes) }, null);
	}

	/// <summary>Checks a captain's seating against the rules; the problem, or null when it fits.</summary>
	public string? Check(IReadOnlyList<TeamSeat> seats, string? raceClass)
	{
		if (seats.Count < MinMembers) return $"this event needs at least {MinMembers} team members";
		if (seats.Count > MaxMembers) return $"this event allows at most {MaxMembers} team members";
		if (seats.Select(s => s.Uuid).Distinct().Count() != seats.Count) return "someone is seated twice";
		foreach (var s in seats)
			if (!Roles.Any(r => string.Equals(r.Name, s.Role, StringComparison.OrdinalIgnoreCase))) return $"'{s.Role}' is not a role in this event";
		foreach (var r in Roles.Where(r => r.Count > 0))
		{
			int n = seats.Count(s => string.Equals(s.Role, r.Name, StringComparison.OrdinalIgnoreCase));
			if (n < r.Count) return $"this event needs {r.Count} × {r.Name}";
		}
		if (!seats.Any(s => MayDrive(s.Role))) return "nobody in the team may drive";
		if (Classes.Count > 0 && !Classes.Any(c => string.Equals(c, raceClass, StringComparison.OrdinalIgnoreCase))) return "pick one of the event's race classes";
		return null;
	}

	public bool MayDrive(string? role) => Roles.Any(r => r.MayDrive && string.Equals(r.Name, role, StringComparison.OrdinalIgnoreCase));
}

public sealed class TeamRole
{
	public string Name { get; set; } = "";
	/// <summary>How many of the team must take this role (0: optional).</summary>
	public int Count { get; set; } = 1;
	public bool MayDrive { get; set; }
}

/// <summary>A team member's seat in a team event.</summary>
public sealed class TeamSeat
{
	public string Uuid { get; set; } = "";
	public string Name { get; set; } = "";
	public string Role { get; set; } = "";
}
