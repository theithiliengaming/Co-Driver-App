using System;
using System.Runtime.InteropServices;
using Uplink.Ocr;

namespace Uplink.Capture;

public sealed class GdiRoiCapture : IRoiCapture, IDisposable
{
	private readonly GameWindow _window;

	private readonly HudLayout _layout;

	private nint _memoryDc;

	private nint _dib;

	private nint _previous;

	private nint _bits;

	private int _width;

	private int _height;

	private int _stride;

	public string Name => "GDI BitBlt (DIB section)";

	public long BlackFrames { get; private set; }

	public long CoveredFrames { get; private set; }

	public bool UseCaptureBlt { get; }

	public GdiRoiCapture(GameWindow window, HudLayout layout)
	{
		_window = window;
		_layout = layout;
		Allocate(layout.Width, layout.Height);
	}

	private void Allocate(int width, int height)
	{
		Release();
		_width = width;
		_height = height;
		_stride = width * 4;
		nint dC = Win32.GetDC(0);
		try
		{
			_memoryDc = Win32.CreateCompatibleDC(dC);
			Win32.BitmapInfo bmi = new Win32.BitmapInfo
			{
				Header = new Win32.BitmapInfoHeader
				{
					Size = (uint)Marshal.SizeOf<Win32.BitmapInfoHeader>(),
					Width = width,
					Height = -height,
					Planes = 1,
					BitCount = 32,
					Compression = 0u
				}
			};
			_dib = Win32.CreateDIBSection(dC, ref bmi, 0u, out _bits, 0, 0u);
			if (_dib == 0 || _bits == 0)
			{
				throw new InvalidOperationException("CreateDIBSection failed for the base box");
			}
			_previous = Win32.SelectObject(_memoryDc, _dib);
		}
		finally
		{
			Win32.ReleaseDC(0, dC);
		}
	}

	public unsafe CaptureResult Capture(out ReadOnlySpan<byte> bgra)
	{
		bgra = default;
		GameWindowState gameWindowState = _window.Resolve();
		if (!gameWindowState.Found)
		{
			return CaptureResult.Failed("window '" + _window.Title + "' not found");
		}
		ResolvedArea resolvedArea = CaptureArea.Resolve(_layout, gameWindowState.X, gameWindowState.Y, gameWindowState.Width, gameWindowState.Height);
		if (!resolvedArea.Ok)
		{
			return CaptureResult.Failed("base box " + resolvedArea.Problem);
		}
		int x = resolvedArea.X;
		int y = resolvedArea.Y;
		string text = _window.CoveredBy(x, y, _layout.Width, _layout.Height);
		if (text != null)
		{
			CoveredFrames++;
			return CaptureResult.Failed("the game is covered by " + text + " where the HUD is");
		}
		if (_width != _layout.Width || _height != _layout.Height)
		{
			Allocate(_layout.Width, _layout.Height);
		}
		nint dC = Win32.GetDC(0);
		if (dC == 0)
		{
			return CaptureResult.Failed("GetDC(0) returned null");
		}
		try
		{
			uint rop = (UseCaptureBlt ? 1087111200u : 13369376u);
			if (!Win32.BitBlt(_memoryDc, 0, 0, _width, _height, dC, x, y, rop))
			{
				return CaptureResult.Failed("BitBlt failed");
			}
		}
		finally
		{
			Win32.ReleaseDC(0, dC);
		}
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>((void*)_bits, _stride * _height);
		if (IsBlack(readOnlySpan))
		{
			BlackFrames++;
			return CaptureResult.Failed("captured ROI is uniformly black");
		}
		bgra = readOnlySpan;
		return new CaptureResult(Ok: true, _width, _height, _stride, null);
	}

	internal static bool IsBlack(ReadOnlySpan<byte> bgra)
	{
		for (int i = 0; i < bgra.Length; i += 64)
		{
			if (bgra[i] > 8)
			{
				return false;
			}
		}
		return true;
	}

	private void Release()
	{
		if (_memoryDc != 0 && _previous != 0)
		{
			Win32.SelectObject(_memoryDc, _previous);
		}
		if (_dib != 0)
		{
			Win32.DeleteObject(_dib);
		}
		if (_memoryDc != 0)
		{
			Win32.DeleteDC(_memoryDc);
		}
		_dib = (_memoryDc = (_previous = (_bits = 0)));
	}

	public void Dispose()
	{
		Release();
	}
}
