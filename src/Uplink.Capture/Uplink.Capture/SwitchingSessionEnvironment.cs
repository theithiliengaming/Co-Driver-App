namespace Uplink.Capture;

public sealed class SwitchingSessionEnvironment(ISessionEnvironment live, ISessionEnvironment playback) : ISessionEnvironment
{
	private volatile bool _playing;

	public ISessionEnvironment Live { get; } = live;

	public ISessionEnvironment Playback { get; } = playback;

	public PreparedSession Prepare(SessionRequest request)
	{
		_playing = (object)request.PlayBoxes != null;
		if (!_playing)
		{
			return Live.Prepare(request);
		}
		return Playback.Prepare(request);
	}

	public bool IsGamePresent(out string description)
	{
		return Live.IsGamePresent(out description);
	}

	public bool? LookForHud()
	{
		if (!_playing)
		{
			return Live.LookForHud();
		}
		return null;
	}
}
