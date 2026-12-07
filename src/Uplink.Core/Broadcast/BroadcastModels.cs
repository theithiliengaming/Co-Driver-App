namespace Uplink.Core.Broadcast;

/// <summary>
/// Everything a stream overlay needs about one event at one moment: the standings, each driver's state,
/// splits and deltas, distance to the next checkpoint and to the finish, speed, a flat track map, who is
/// next to start, and the season so far. Built by the Core about once a second.
/// </summary>
public sealed class BroadcastSnapshot
{
	public string EventId { get; set; } = "";
	public string Name { get; set; } = "";
	/// <summary>"Staggered" or "PointToPoint".</summary>
	public string Type { get; set; } = "";
	/// <summary>Event status: Draft, Registration, Closed, Live, Finished.</summary>
	public string Status { get; set; } = "";
	/// <summary>What a viewer should be told: "Waiting" (prepared, not started), "Countdown", "Running", "Finished".</summary>
	public string Phase { get; set; } = "Waiting";
	public string? SeriesId { get; set; }
	public string? Vehicle { get; set; }
	public BroadcastTrack Track { get; set; } = new();
	public DateTime NowUtc { get; set; }
	public DateTime? FirstStartUtc { get; set; }
	public int StartGapSeconds { get; set; }
	public int CountdownSeconds { get; set; }
	/// <summary>Point-to-point: time since the start (negative during the countdown). Staggered: time since the first start.</summary>
	public long? ClockMs { get; set; }
	public int Entered { get; set; }
	public int OnStage { get; set; }
	public int Finished { get; set; }
	public BroadcastNext? NextUp { get; set; }
	/// <summary>The standings: finished drivers by time, then drivers on the stage, then those still to start, then those out.</summary>
	public List<BroadcastDriver> Drivers { get; set; } = [];
	/// <summary>The season standings before this event's result is added (top 20), when the event is part of a series.</summary>
	public List<BroadcastSeasonRow> Season { get; set; } = [];
	/// <summary>The latest happenings, newest first: starts, checkpoints, finishes, retirements.</summary>
	public List<BroadcastHappening> Ticker { get; set; } = [];
	/// <summary>Seconds this snapshot is behind real time (the event's broadcast delay).</summary>
	public int DelaySeconds { get; set; }
}

public sealed class BroadcastTrack
{
	public string? Name { get; set; }
	public string? Location { get; set; }
	public int Checkpoints { get; set; }
	/// <summary>Straight-line length through the checkpoints, km (the driven route is longer).</summary>
	public double? LengthKm { get; set; }
	/// <summary>Checkpoints flattened onto a map: x east, y north, km from the middle of the course.</summary>
	public List<BroadcastPoint> Path { get; set; } = [];
}

public sealed record BroadcastPoint(string Name, double X, double Y);

public sealed class BroadcastNext
{
	public string RsiHandle { get; set; } = "";
	public string DisplayName { get; set; } = "";
	public int StartOrder { get; set; }
	public DateTime? StartUtc { get; set; }
	public double? StartsInSeconds { get; set; }
	public bool Ready { get; set; }
}

public sealed class BroadcastDriver
{
	/// <summary>Place in the standings: finished drivers by time; in a point-to-point race, drivers on the stage too (by progress).</summary>
	public int? Position { get; set; }
	public int StartOrder { get; set; }
	public string RsiHandle { get; set; } = "";
	public string DisplayName { get; set; } = "";
	/// <summary>Entered, Ready, Racing, Finished, DidNotFinish, DidNotStart, Withdrawn, Dead, Stranded.</summary>
	public string State { get; set; } = "";
	public DateTime? StartUtc { get; set; }
	public double? StartsInSeconds { get; set; }
	/// <summary>Racing: running time. Finished: final time, penalties included.</summary>
	public long? ElapsedMs { get; set; }
	public long PenaltyMs { get; set; }
	public int Checkpoints { get; set; }
	public int CheckpointsPassed { get; set; }
	/// <summary>Time from this driver's start to each checkpoint passed.</summary>
	public List<long> SplitsMs { get; set; } = [];
	/// <summary>The driver's time at their latest checkpoint against the fastest anyone has been there (0 = fastest).</summary>
	public long? LastSplitDeltaMs { get; set; }
	/// <summary>Finished: behind the leader. Point-to-point racing: not set (use the distances).</summary>
	public long? GapToLeaderMs { get; set; }
	/// <summary>Finished: behind the driver one place up.</summary>
	public long? IntervalMs { get; set; }
	public double? ToNextKm { get; set; }
	public double? RemainingKm { get; set; }
	/// <summary>0..1 along the course (by straight-line distance).</summary>
	public double? Progress { get; set; }
	public double? SpeedKph { get; set; }
	/// <summary>On the flat track map (same frame as Track.Path).</summary>
	public double? MapX { get; set; }
	public double? MapY { get; set; }
	public bool Online { get; set; }
	/// <summary>Staggered: the next driver to start.</summary>
	public bool Standby { get; set; }
}

public sealed record BroadcastSeasonRow(int Rank, string RsiHandle, string DisplayName, int EventsFinished, long TotalMs);

/// <summary>One line for an overlay's ticker: a start, a checkpoint, a finish, a retirement.</summary>
public sealed record BroadcastHappening(DateTime Utc, string Kind, string RsiHandle, string Text);
