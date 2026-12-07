namespace Uplink.Ocr;

public readonly record struct PitchCandidate(double Scale, double Power)
{
	public double Pitch => 7.5 * Scale;
}
