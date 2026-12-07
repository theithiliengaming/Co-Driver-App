namespace Uplink.Capture;

public readonly record struct ResolvedArea(int X, int Y, int Width, int Height, int OffsetX, string? Problem)
{
	public bool Ok => Problem == null;
}
