using System;
using System.Threading.Tasks;
using Uplink.Protocol;
using Uplink.ViewHost;

namespace Uplink.Panel.ViewModels;

public interface ILobbyViewSurface
{
	event Action<ViewerReport>? ReportReceived;

	Task<string> StartAsync();

	Task StopAsync();

	Task WatchAsync(bool watching);

	void Show(string partitionId, PositionFrame frame);

	void ShowRace(RaceState race);

	void ShowLook(PresentationDocument look);

	void ShowSettings(ViewSettings settings);

	void WatchBack(MatchReplay match);

	Task<ReplayLibrary?> AskReplaysAsync();

	ViewLaunchResult Launch(string url);
}
