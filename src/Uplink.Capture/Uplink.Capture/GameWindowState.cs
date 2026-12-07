using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Uplink.Capture;

public readonly record struct GameWindowState(nint Handle, int X, int Y, int Width, int Height, int ProcessId, string ProcessName, int ClientWidth = 0, int ClientHeight = 0)
{
	public bool Found
	{
		get
		{
			if (Handle != 0 && Width > 0)
			{
				return Height > 0;
			}
			return false;
		}
	}

	public long Area => (long)Width * (long)Height;

	public string GameSize
	{
		get
		{
			if (ClientWidth <= 0 || ClientHeight <= 0)
			{
				return Size(Width, Height);
			}
			return Size(ClientWidth, ClientHeight);
		}
	}

	public string BoxKey
	{
		get
		{
			if (ClientWidth <= 0 || (ClientWidth == Width && ClientHeight == Height))
			{
				return GameSize;
			}
			return GameSize + " in " + Size(Width, Height);
		}
	}

	public string Description
	{
		get
		{
			if (ClientWidth > 0 && (ClientWidth != Width || ClientHeight != Height))
			{
				return $"{GameSize} in a {Size(Width, Height)} window at {X},{Y}";
			}
			return $"{Size(Width, Height)} at {X},{Y}";
		}
	}

	private static string Size(int w, int h)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
		handler.AppendFormatted(w);
		handler.AppendLiteral("x");
		handler.AppendFormatted(h);
		return string.Create(invariantCulture, ref handler);
	}
}
