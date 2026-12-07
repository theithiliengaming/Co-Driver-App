namespace Uplink.Capture;

public readonly record struct CalibrationCost(int Decodes, int Frames)
{
	public double PerFrame
	{
		get
		{
			if (Frames <= 0)
			{
				return 0.0;
			}
			return (double)Decodes / (double)Frames;
		}
	}
}
