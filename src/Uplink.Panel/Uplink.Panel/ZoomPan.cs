using System;

namespace Uplink.Panel;

public readonly record struct ZoomPan(double Zoom, double X, double Y)
{
	public static ZoomPan Fit(double viewWidth, double viewHeight, double imageWidth, double imageHeight)
	{
		if (imageWidth <= 0.0 || imageHeight <= 0.0 || viewWidth <= 0.0 || viewHeight <= 0.0)
		{
			return new ZoomPan(1.0, 0.0, 0.0);
		}
		double num = Math.Clamp(Math.Min(viewWidth / imageWidth, viewHeight / imageHeight) * 0.98, 0.25, 32.0);
		return new ZoomPan(num, (viewWidth - imageWidth * num) / 2.0, (viewHeight - imageHeight * num) / 2.0);
	}

	public ZoomPan ZoomTo(double zoom, double atX, double atY)
	{
		zoom = Math.Clamp(zoom, 0.25, 32.0);
		double num = (atX - X) / Zoom;
		double num2 = (atY - Y) / Zoom;
		return new ZoomPan(zoom, atX - num * zoom, atY - num2 * zoom);
	}

	public ZoomPan PanBy(double dx, double dy)
	{
		return this with
		{
			X = X + dx,
			Y = Y + dy
		};
	}

	public static ZoomPan OnLine(double viewWidth, double viewHeight, double imageWidth, int lineY, int lineHeight)
	{
		double num = Math.Clamp(viewHeight / ((double)Math.Max(1, lineHeight) * 1.6), 0.25, 12.0);
		return new ZoomPan(num, viewWidth - imageWidth * num - 10.0, viewHeight / 2.0 - ((double)lineY + (double)lineHeight / 2.0) * num);
	}

	public (int X, int Y)? PixelAt(double screenX, double screenY, int imageWidth, int imageHeight)
	{
		int num = (int)Math.Floor((screenX - X) / Zoom);
		int num2 = (int)Math.Floor((screenY - Y) / Zoom);
		if (num < 0 || num2 < 0 || num >= imageWidth || num2 >= imageHeight)
		{
			return null;
		}
		return (num, num2);
	}
}
