namespace Uplink.Navigation;

public readonly record struct ScreenPoint(double X, double Y, double DepthKm, bool OnScreen)
{
	public bool InFront => DepthKm > 0.0;
}
