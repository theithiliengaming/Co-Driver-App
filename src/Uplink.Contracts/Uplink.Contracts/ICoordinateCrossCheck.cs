namespace Uplink.Contracts;

public interface ICoordinateCrossCheck
{
	bool Disagrees(PositionSample sample);
}
