using System;
using System.Collections.Generic;

namespace Uplink.Protocol;

public sealed record OperatorCommand
{
	public required OperatorAction Action { get; init; }

	public string RequestId { get; init; } = "";

	private readonly IReadOnlyList<string>? _racers;

	public IReadOnlyList<string> Racers
	{
		get
		{
			return _racers ?? Array.Empty<string>();
		}
		init
		{
			_racers = value;
		}
	}

	public string? Uuid { get; init; }

	public string? RunId { get; init; }

	public string? Name { get; init; }

	public string? Container { get; init; }

	public string? SessionName { get; init; }

	public double? Seconds { get; init; }

	public long? StartAtUtcMicros { get; init; }

	public long? FromUtcMicros { get; init; }

	public long? ToUtcMicros { get; init; }

	public string? Reason { get; init; }

	public double? LiveHz { get; init; }

	public ReportingPolicy? Reporting { get; init; }

	public PresentationDocument? Presentation { get; init; }

	public string? PartitionId { get; init; }

	public string? GroupId { get; init; }

	public string? RsiHandle { get; init; }

	public string? ProfileId { get; init; }

	public string? Key { get; init; }

	public RallyDelivery? Delivery { get; init; }

	public string? RallyRequestId { get; init; }

	public string? Text { get; init; }

	public NoticeKind? Kind { get; init; }

	public RacerRaceState? RacerState { get; init; }

	public RosterDocument? Roster { get; init; }

	public RallyRace? Rally { get; init; }

	private readonly IReadOnlyList<CourseLink>? _courseLinks;

	public IReadOnlyList<CourseLink> CourseLinks
	{
		get
		{
			return _courseLinks ?? Array.Empty<CourseLink>();
		}
		init
		{
			_courseLinks = value;
		}
	}

	public bool FromHorizon { get; init; }

	public CoreAddress? Target { get; init; }

	public CoreAddress? ReturnTo { get; init; }

	public string? MatchName { get; init; }

	public int? Round { get; init; }

	public Guid? MapId { get; init; }

	public bool CollectRunsWhenFinished { get; init; }

	public bool? Granted { get; init; }

	public string? Colour { get; init; }

	public MarkerShape? Shape { get; init; }

	public LobbyLiveView? LiveView { get; init; }

	public bool? CollectRuns { get; init; }
}
