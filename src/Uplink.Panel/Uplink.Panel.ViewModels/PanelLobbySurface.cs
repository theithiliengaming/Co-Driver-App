using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Protocol;
using Uplink.ViewHost;

namespace Uplink.Panel.ViewModels;

public sealed class PanelLobbySurface(CoreLinkViewModel core) : ILobbyViewSurface, IAsyncDisposable
{
	private ViewerHost? _host;

	private int _lastPort;

	private RaceState? _race;

	private PresentationDocument? _look;

	private ViewSettings _settings = new ViewSettings();

	private IReadOnlyList<MapDefinition> _maps = Array.Empty<MapDefinition>();

	public event Action<ViewerReport>? ReportReceived;

	public Task<string> StartAsync()
	{
		ViewerHost viewerHost;
		try
		{
			viewerHost = Build(_lastPort);
			viewerHost.Start();
		}
		catch (HttpListenerException) when (_lastPort > 0)
		{
			viewerHost = Build(0);
			viewerHost.Start();
		}
		_host = viewerHost;
		_lastPort = viewerHost.Port;
		return Task.FromResult(viewerHost.Url);
	}

	private ViewerHost Build(int port)
	{
		ViewerHost viewerHost = new ViewerHost(new ViewerHostOptions
		{
			Port = port
		});
		viewerHost.RaceSource = () => _race;
		viewerHost.PresentationSource = () => _look;
		viewerHost.SelfSource = () => core.Uuid;
		viewerHost.ViewSettings = _settings;
		viewerHost.ClockOffsetMs = CorrectionMs();
		viewerHost.TrackSource = (TrackRequest request, CancellationToken token) => core.GetReplayTrackAsync(request, token);
		viewerHost.UseMaps(_maps);
		viewerHost.ReportReceived += (ViewerReport report) =>
		{
			Dispatcher.UIThread.Post(() =>
			{
				ReportReceived?.Invoke(report);
			});
		};
		return viewerHost;
	}

	public async Task StopAsync()
	{
		ViewerHost host = _host;
		_host = null;
		if (host != null)
		{
			await host.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public Task WatchAsync(bool watching)
	{
		return core.WatchPartitionsAsync(watching);
	}

	public void UseMaps(IReadOnlyList<MapDefinition> maps)
	{
		_maps = maps;
		_host?.UseMaps(maps);
	}

	public void Show(string partitionId, PositionFrame frame)
	{
		_host?.Broadcast(partitionId, frame);
	}

	public void ShowRace(RaceState race)
	{
		_race = race;
		if (_host != null)
		{
			_host.ClockOffsetMs = CorrectionMs();
			_host.BroadcastRace(race);
		}
	}

	private double CorrectionMs()
	{
		return (core.Time.UtcNow - DateTime.UtcNow).TotalMilliseconds;
	}

	public void ShowLook(PresentationDocument look)
	{
		_look = look;
		_host?.BroadcastPresentation(look);
	}

	public void ShowSettings(ViewSettings settings)
	{
		_settings = settings;
		if (_host != null)
		{
			_host.ViewSettings = settings;
		}
	}

	public void WatchBack(MatchReplay match)
	{
		_host?.BroadcastMatch(match);
	}

	public Task<ReplayLibrary?> AskReplaysAsync()
	{
		return core.AskReplaysAsync();
	}

	public ViewLaunchResult Launch(string url)
	{
		return ViewLauncher.Launch(url);
	}

	public ValueTask DisposeAsync()
	{
		return new ValueTask(StopAsync());
	}
}
