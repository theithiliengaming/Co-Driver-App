namespace Uplink.Protocol;

public enum AckState
{
	Sent,
	Delivered,
	Acknowledged,
	Declined,
	Undelivered
}
