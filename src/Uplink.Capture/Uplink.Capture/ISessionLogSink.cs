namespace Uplink.Capture;

public interface ISessionLogSink
{
	void Write(SessionMessage message);
}
