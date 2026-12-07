using System;
using Uplink.Contracts;

namespace Uplink.Capture;

public sealed class RecordingBoxCapture : IRoiCapture, IDisposable
{
	private readonly IRoiCapture _inner;

	private readonly Func<DateTime> _stamp;

	private readonly object _gate = new object();

	private BoxCaptureWriter? _writer;

	private int _everyNth = 1;

	private int _sessionFrame = -1;

	public string Name
	{
		get
		{
			if (_writer != null)
			{
				return _inner.Name + " + boxes";
			}
			return _inner.Name;
		}
	}

	public bool IsLive => _inner.IsLive;

	public bool StampsAtPresentation => _inner.StampsAtPresentation;

	public BoxCaptureWriter? Writer
	{
		get
		{
			lock (_gate)
			{
				return _writer;
			}
		}
	}

	public RecordingBoxCapture(IRoiCapture inner, Func<DateTime> stamp)
	{
		_inner = inner;
		_stamp = stamp;
	}

	public void Attach(BoxCaptureWriter writer, int everyNth)
	{
		lock (_gate)
		{
			_writer = writer;
			_everyNth = Math.Max(1, everyNth);
			_sessionFrame = -1;
		}
	}

	public BoxCaptureWriter? Detach()
	{
		lock (_gate)
		{
			BoxCaptureWriter? writer = _writer;
			_writer = null;
			return writer;
		}
	}

	public CaptureResult Capture(out ReadOnlySpan<byte> bgra)
	{
		CaptureResult result = _inner.Capture(out bgra);
		if (!result.Ok)
		{
			return result;
		}
		lock (_gate)
		{
			if (_writer == null)
			{
				return result;
			}
			int num = ++_sessionFrame;
			if (num % _everyNth == 0)
			{
				_writer.Offer(bgra, result.Width, result.Height, result.Stride, result.StampOf(_stamp()), num);
			}
		}
		return result;
	}

	public void NoteDecode(PositionSample sample)
	{
		lock (_gate)
		{
			_writer?.NoteDecode(sample);
		}
	}

	public void Dispose()
	{
		Detach()?.Dispose();
		_inner.Dispose();
	}
}
