namespace Uplink.Capture;

public static class WgcGeometry
{
	public static string? FrameRegion(int screenX, int screenY, int width, int height, int visibleLeft, int visibleTop, int contentWidth, int contentHeight, out int frameX, out int frameY)
	{
		frameX = screenX - visibleLeft;
		frameY = screenY - visibleTop;
		if (frameX < 0 || frameY < 0 || frameX + width > contentWidth || frameY + height > contentHeight)
		{
			return $"the box ({frameX},{frameY} {width}x{height}) is outside the game's {contentWidth}x{contentHeight} frame";
		}
		return null;
	}
}
