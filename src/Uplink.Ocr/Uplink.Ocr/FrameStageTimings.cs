namespace Uplink.Ocr;

public struct FrameStageTimings
{
	public double ExtractMs { get; private set; }

	public double BackgroundMs { get; private set; }

	public double DecodeMs { get; private set; }

	public void AddExtract(double ms)
	{
		ExtractMs += ms;
	}

	public void AddBackground(double ms)
	{
		BackgroundMs += ms;
	}

	public void AddDecode(double ms)
	{
		DecodeMs += ms;
	}
}
