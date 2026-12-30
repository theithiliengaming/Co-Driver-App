using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Protocol;

// v2.1 (owner, 27 Dec 2026): Interstellar Community Tracks and the Community Leaderboard. Staff publish official tracks
// that anyone can race solo, whenever they like; the server times each run from the racer's positions (r_DisplayInfo,
// never telemetry), keeps each racer's best, and tells everyone when a track's record falls. Design in
// claude/uplink-community-tracks.md.

/// <summary>Kinds of community race, for the library's filter.</summary>
public static class CommunityRaceTypes
{
	public const string Ground = "ground";
	public const string Flight = "flight";
	public const string OnFoot = "on-foot";
	public const string Other = "other";
	public static readonly string[] All = [Ground, Flight, OnFoot, Other];

	public static string Words(string? type) => type switch
	{
		Ground => "Ground",
		Flight => "Flight",
		OnFoot => "On Foot",
		_ => "Other"
	};
}

/// <summary>Kinds of pre-start step. Every step must be met before the racer may press Start.</summary>
public static class CommunityStepKinds
{
	/// <summary>Be within the step's radius of its spot (checked by the server from positions).</summary>
	public const string At = "at";
	/// <summary>Be inside the step's zone - a hab, shelter or airlock drawn as a cylinder (checked by the server).</summary>
	public const string Zone = "zone";
	/// <summary>On foot, within the radius of the spot ("leave the vehicle here"). On foot is read on the racer's PC only.</summary>
	public const string OnFootAt = "on-foot-at";
	/// <summary>In a vehicle (read on the racer's PC only; it never leaves the PC).</summary>
	public const string InVehicle = "in-vehicle";
	/// <summary>A box the racer ticks themselves (honor system), e.g. "backpack shown on camera".</summary>
	public const string Tick = "tick";

	/// <summary>True for steps the server checks from positions; the others are confirmed by the racer's app.</summary>
	public static bool ServerChecks(string kind) => kind is At or Zone;

	/// <summary>True for steps that need a spot (and so a position).</summary>
	public static bool HasSpot(string kind) => kind is At or Zone or OnFootAt;
}

/// <summary>
/// A zone on a moon or planet: a cylinder standing on the ground (a hab, shelter or airlock), <see cref="RadiusM"/> across
/// and <see cref="HalfHeightM"/> up and down from its center along the local up. With no height it's a sphere. Coordinates
/// are body-local km, as tracks and r_DisplayInfo use.
/// </summary>
public sealed class CommunityZone
{
	public string Name { get; set; } = "";
	public double X { get; set; }
	public double Y { get; set; }
	public double Z { get; set; }
	public double RadiusM { get; set; } = 10;
	/// <summary>Half the cylinder's height, in meters; 0 makes the zone a sphere of <see cref="RadiusM"/>.</summary>
	public double HalfHeightM { get; set; } = 4;
}

/// <summary>One pre-start step: what the racer reads, and what meets it.</summary>
public sealed class CommunityStep
{
	public string Kind { get; set; } = CommunityStepKinds.Tick;
	public string Text { get; set; } = "";
	public double X { get; set; }
	public double Y { get; set; }
	public double Z { get; set; }
	/// <summary>How close counts for a spot (meters), or the zone's radius.</summary>
	public double RadiusM { get; set; } = 25;
	/// <summary>For a zone step: half the cylinder's height (0 = a sphere).</summary>
	public double HalfHeightM { get; set; } = 4;
}

/// <summary>A community track's settings, kept by the server. The track itself (its gates) is an official track.</summary>
public sealed class CommunityTrackSettings
{
	public Guid TrackId { get; set; }
	/// <summary>Listed for everyone (true) or only for staff while it's being set up.</summary>
	public bool Published { get; set; }
	public string RaceType { get; set; } = CommunityRaceTypes.Ground;
	/// <summary>Where it is, for the filter: the system, body or area ("Stanton · Daymar"). Blank uses the track's own location.</summary>
	public string Region { get; set; } = "";
	/// <summary>The event it belongs to, if any.</summary>
	public string? EventId { get; set; }
	/// <summary>A prize note, if any ("Top time on 1 Feb wins a Cyclone").</summary>
	public string Prize { get; set; } = "";
	/// <summary>Instructions shown before the start.</summary>
	public string Instructions { get; set; } = "";
	public List<CommunityStep> Steps { get; set; } = [];
	/// <summary>When set, the run finishes on entering this zone instead of at the track's finish gate (e.g. a shelter through its airlock).</summary>
	public CommunityZone? FinishZone { get; set; }
	public int CountdownSeconds { get; set; } = 30;
	/// <summary>For a track made from a route (no gates): how close counts as reaching each point after the first (meters).</summary>
	public double CheckpointRadiusM { get; set; } = 50;
	/// <summary>Post a new track record to the community Discord channel.</summary>
	public bool DiscordPosts { get; set; } = true;
	public string AddedBy { get; set; } = "";
	public string AddedByName { get; set; } = "";
	public DateTime UpdatedUtc { get; set; }
}

/// <summary>One time on a community leaderboard: a racer's best on a track.</summary>
public sealed class CommunityTime
{
	public string Uuid { get; set; } = "";
	public string Name { get; set; } = "";
	public long TimeMs { get; set; }
	/// <summary>Each checkpoint's time from the start (ms), the finish last.</summary>
	public List<long> SplitsMs { get; set; } = [];
	public DateTime SetUtc { get; set; }
	/// <summary>Timed by the server from positions (true), or sent later from the PC and not yet checked (false).</summary>
	public bool Verified { get; set; } = true;
}

/// <summary>A community track as listed in the library and on the leaderboard.</summary>
public sealed class CommunityTrackInfo
{
	public CommunityTrackSettings Settings { get; set; } = new();
	public string Name { get; set; } = "";
	public string Location { get; set; } = "";
	public string Container { get; set; } = "";
	public int Gates { get; set; }
	public double LengthKm { get; set; }
	/// <summary>The top times, best first.</summary>
	public List<CommunityTime> Board { get; set; } = [];
	public int Runs { get; set; }
	public int Racers { get; set; }
	/// <summary>This person's own best, when they have one.</summary>
	public CommunityTime? MyBest { get; set; }
	/// <summary>This person follows the track (alerts on a new record).</summary>
	public bool Following { get; set; }
}

/// <summary>Where a racer's community run is.</summary>
public static class CommunityRunPhases
{
	/// <summary>Picked the track; working through the pre-start steps.</summary>
	public const string Steps = "steps";
	public const string Countdown = "countdown";
	public const string Running = "running";
	public const string Finished = "finished";
}

/// <summary>A racer's community run, on their own desk.</summary>
public sealed class CommunityRunState
{
	public Guid TrackId { get; set; }
	public string TrackName { get; set; } = "";
	public string Phase { get; set; } = CommunityRunPhases.Steps;
	/// <summary>For each pre-start step, whether it's met now (server-checked steps by position; the others as the app said).</summary>
	public List<bool> StepsMet { get; set; } = [];
	public DateTime? StartsUtc { get; set; }
	public List<long> SplitsMs { get; set; } = [];
	public int Checkpoints { get; set; }
	public long? TimeMs { get; set; }
	public long? BestMs { get; set; }
	public bool PersonalBest { get; set; }
	public bool TrackRecord { get; set; }
	/// <summary>A line to show: what to do next, or why it can't start.</summary>
	public string Note { get; set; } = "";
}

/// <summary>A new track record, for racers who follow the track (or all tracks).</summary>
public sealed class CommunityAlert
{
	public Guid TrackId { get; set; }
	public string TrackName { get; set; } = "";
	public string Name { get; set; } = "";
	public long TimeMs { get; set; }
	public long? PreviousMs { get; set; }
	public DateTime SetUtc { get; set; }
}

/// <summary>The pure rules of community runs, shared by the server and the app (and tested by the route checks).</summary>
public static class CommunityRules
{
	public const int MaxSteps = 12;
	public const int BoardSize = 10;

	/// <summary>True when a body-local position (km) is inside a zone: within its radius across and its half height up and down.</summary>
	public static bool Inside(double xKm, double yKm, double zKm, double cx, double cy, double cz, double radiusM, double halfHeightM)
	{
		double dx = (xKm - cx) * 1000, dy = (yKm - cy) * 1000, dz = (zKm - cz) * 1000;
		double distance2 = dx * dx + dy * dy + dz * dz;
		double centre = Math.Sqrt(cx * cx + cy * cy + cz * cz);
		if (halfHeightM <= 0 || centre < 1e-6) return distance2 <= radiusM * radiusM;
		// Along the local up (from the body's center through the zone's center), and across it.
		double up = (dx * cx + dy * cy + dz * cz) / centre;
		double across2 = Math.Max(0, distance2 - up * up);
		return Math.Abs(up) <= halfHeightM && across2 <= radiusM * radiusM;
	}

	public static bool Inside(CommunityZone zone, double xKm, double yKm, double zKm) => Inside(xKm, yKm, zKm, zone.X, zone.Y, zone.Z, zone.RadiusM, zone.HalfHeightM);

	/// <summary>
	/// Whether a step is met: by position for the server-checked kinds (null position = not met), by the app's word for the
	/// others. On Foot At needs both: the spot by position, and on foot by the app's word.
	/// </summary>
	public static bool Met(CommunityStep step, (double X, double Y, double Z)? at, bool appSays)
	{
		bool Near() => at is { } p && Inside(p.X, p.Y, p.Z, step.X, step.Y, step.Z, Math.Max(1, step.RadiusM), 0);
		return step.Kind switch
		{
			CommunityStepKinds.At => Near(),
			CommunityStepKinds.Zone => at is { } p && Inside(p.X, p.Y, p.Z, step.X, step.Y, step.Z, Math.Max(1, step.RadiusM), Math.Max(0, step.HalfHeightM)),
			CommunityStepKinds.OnFootAt => appSays && Near(),
			_ => appSays
		};
	}

	/// <summary>Why settings can't be saved, or null.</summary>
	public static string? Problem(CommunityTrackSettings s)
	{
		if (s.TrackId == Guid.Empty) return "pick a track";
		if (!CommunityRaceTypes.All.Contains(s.RaceType)) return "pick a race type";
		if (s.Steps.Count > MaxSteps) return $"at most {MaxSteps} pre-start steps";
		if (s.CountdownSeconds is < 3 or > 120) return "the countdown is 3 to 120 seconds";
		if (s.CheckpointRadiusM is < 5 or > 2000) return "checkpoints are reached within 5 to 2,000 m";
		foreach (var step in s.Steps)
		{
			if (step.Text.Trim().Length == 0) return "every step needs its words";
			if (step.Text.Length > 200) return "a step's words are at most 200 letters";
			if (CommunityStepKinds.HasSpot(step.Kind) && step.X == 0 && step.Y == 0 && step.Z == 0) return $"'{step.Text}' needs its spot";
			if (step.Kind is not (CommunityStepKinds.At or CommunityStepKinds.Zone or CommunityStepKinds.OnFootAt or CommunityStepKinds.InVehicle or CommunityStepKinds.Tick)) return "an unknown kind of step";
		}
		if (s.FinishZone is { } z && (z.RadiusM <= 0 || (z.X == 0 && z.Y == 0 && z.Z == 0))) return "the finish zone needs its spot and size";
		if (s.Instructions.Length > 4000) return "the instructions are at most 4,000 letters";
		if (s.Prize.Length > 300) return "the prize note is at most 300 letters";
		return null;
	}

	/// <summary>A time as m:ss.fff (or h:mm:ss.fff).</summary>
	public static string Clock(long ms)
	{
		var t = TimeSpan.FromMilliseconds(Math.Max(0, ms));
		return t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}.{t.Milliseconds:000}" : $"{t.Minutes}:{t.Seconds:00}.{t.Milliseconds:000}";
	}

	/// <summary>Where a time would rank on a board (1-based; boards are best first).</summary>
	public static int Rank(IEnumerable<CommunityTime> board, long timeMs) => board.Count(t => t.TimeMs < timeMs) + 1;
}
