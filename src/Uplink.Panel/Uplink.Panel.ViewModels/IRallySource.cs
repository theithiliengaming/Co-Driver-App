using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public interface IRallySource
{
	RallyBrief? Brief { get; }

	TeamCrew? Crew { get; }

	RacePhase? RacePhaseNow { get; }

	DateTime? RaceStartUtc { get; }

	string SignedInAs { get; }

	event Action? RallyChanged;

	event Action<CrewAck>? CrewAnswered;

	event Action<ArrivalAck>? ArrivalAnswered;

	event Action<RadarResult>? RadarAnswered;

	event Action<RacerNotice>? RallyNotice;

	CrewEvent? OfferCrewEvent(CrewEvent change);

	Task<string?> PingRadarAsync(IReadOnlyList<double> look);

	Task ConfirmTeamReadyAsync();
}
