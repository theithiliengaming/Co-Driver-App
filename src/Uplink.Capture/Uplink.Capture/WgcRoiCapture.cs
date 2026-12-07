using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Uplink.Ocr;

namespace Uplink.Capture;

public sealed class WgcRoiCapture : IRoiCapture, IDisposable
{
	public static readonly TimeSpan StaleAfter = TimeSpan.FromSeconds(1L);

	private readonly GameWindow _window;

	private readonly HudLayout _layout;

	private WgcSession? _session;

	private byte[] _buffer = Array.Empty<byte>();

	private readonly PresentationStamps _stamps = new PresentationStamps();

	public string Name => "Windows.Graphics.Capture";

	public bool StampsAtPresentation => true;

	public WgcRoiCapture(GameWindow window, HudLayout layout)
	{
		_window = window;
		_layout = layout;
		GameWindowState gameWindowState = window.Resolve();
		if (gameWindowState.Found)
		{
			_session = WgcSession.Acquire(gameWindowState.Handle);
		}
	}

	public CaptureResult Capture(out ReadOnlySpan<byte> bgra)
	{
		bgra = default;
		long began = QpcNow();
		GameWindowState gameWindowState = _window.Resolve();
		if (!gameWindowState.Found)
		{
			return CaptureResult.Failed("window '" + _window.Title + "' not found");
		}
		if (Win32.IsIconic(gameWindowState.Handle))
		{
			return CaptureResult.Failed("the game is minimised");
		}
		if (_session == null || _session.Hwnd != gameWindowState.Handle)
		{
			_session?.ReleaseUse();
			_session = null;
			try
			{
				_session = WgcSession.Acquire(gameWindowState.Handle);
			}
			catch (InvalidOperationException ex)
			{
				return CaptureResult.Failed(ex.Message);
			}
		}
		ResolvedArea resolvedArea = CaptureArea.Resolve(_layout, gameWindowState.X, gameWindowState.Y, gameWindowState.Width, gameWindowState.Height);
		if (!resolvedArea.Ok)
		{
			return CaptureResult.Failed("base box " + resolvedArea.Problem);
		}
		int width = _layout.Width;
		int height = _layout.Height;
		if (_buffer.Length != width * height * 4)
		{
			_buffer = new byte[width * height * 4];
		}
		if (Win32.DwmGetWindowAttributeRect(gameWindowState.Handle, 9, out var value, Marshal.SizeOf<Win32.Rect>()) != 0)
		{
			value = new Win32.Rect
			{
				Left = gameWindowState.X,
				Top = gameWindowState.Y,
				Right = gameWindowState.X + gameWindowState.Width,
				Bottom = gameWindowState.Y + gameWindowState.Height
			};
		}
		try
		{
			WgcSession session = _session;
			if (!WgcFirstFrame.Await(session.Update, () => session.SinceFreshFrame, WgcFirstFrame.Limit, () =>
			{
				Thread.Sleep(5);
			}))
			{
				return CaptureResult.Failed("no frame from the game yet - is it drawing?");
			}
			string text = WgcGeometry.FrameRegion(resolvedArea.X, resolvedArea.Y, width, height, value.Left, value.Top, _session.ContentWidth, _session.ContentHeight, out var frameX, out var frameY);
			if (text != null)
			{
				return CaptureResult.Failed(text);
			}
			if (_session.SinceFreshFrame > StaleAfter)
			{
				return CaptureResult.Failed($"the game has not drawn a frame for {_session.SinceFreshFrame.TotalMilliseconds:0} ms");
			}
			_session.TryRead(frameX, frameY, width, height, _buffer);
		}
		catch (InvalidOperationException ex2)
		{
			return CaptureResult.Failed(ex2.Message);
		}
		if (GdiRoiCapture.IsBlack(_buffer))
		{
			return CaptureResult.Failed("captured ROI is uniformly black");
		}
		bgra = _buffer;
		return new CaptureResult(Ok: true, width, height, width * 4, null, _stamps.Next(began, _session.FramePresentedAt));
	}

	private static long QpcNow()
	{
		return (long)((double)Stopwatch.GetTimestamp() * (10000000.0 / (double)Stopwatch.Frequency));
	}

	public void Dispose()
	{
		_session?.ReleaseUse();
		_session = null;
	}
}
