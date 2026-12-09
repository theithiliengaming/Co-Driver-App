using System;
using System.Buffers;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Channels;
using Uplink.Contracts;
using Uplink.Ocr;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class RecorderLoop
{
	private readonly record struct Frame(byte[] Buffer, int Length, int Stride, DateTime StampedAt, double CaptureMs);

	private readonly IRoiCapture _capture;

	private readonly IFrameDecoder _decoder;

	private readonly DecodeQuality _quality;

	private readonly RecorderOptions _options;

	private readonly IRecorderObserver _observer;

	private readonly FrameTimings _timings = new FrameTimings();

	private readonly object _runGate = new object();

	private CsvRunWriter? _run;

	private Func<PositionSample, string?>? _nameRun;

	private long _consecutiveFailures;

	private int _disagreements;

	private volatile Exception? _decodeFailure;

	private long _queueFull;

	private long _lateSlots;

	private double _lastCaptureMs;

	private readonly Stopwatch _flush = Stopwatch.StartNew();

	public FrameTimings Timings => _timings;

	public DecodeErrorCounts DecodeErrors => _quality.Counts;

	public CsvRunWriter? CurrentRun
	{
		get
		{
			lock (_runGate)
			{
				return _run;
			}
		}
	}

	public bool CaptureFailing => Volatile.Read(in _consecutiveFailures) > 0;

	public void AttachRun(CsvRunWriter writer, Func<PositionSample, string?>? nameIt = null)
	{
		lock (_runGate)
		{
			_run = writer;
			_nameRun = nameIt;
		}
	}

	public CsvRunWriter? DetachRun()
	{
		lock (_runGate)
		{
			CsvRunWriter? run = _run;
			_run = null;
			_nameRun = null;
			return run;
		}
	}

	public RecorderLoop(IRoiCapture capture, IFrameDecoder decoder, RecorderOptions options, IRecorderObserver? observer = null)
	{
		_capture = capture;
		_decoder = decoder;
		_options = options;
		_observer = observer ?? NullRecorderObserver.Instance;
		_quality = new DecodeQuality(options.MissDecodes);
	}

	public void Run(CancellationToken token)
	{
		double num = 1000.0 / (double)_options.RateHz;
		Stopwatch stopwatch = Stopwatch.StartNew();
		double num2 = num;
		double num3 = ((_options.Seconds > 0) ? ((double)_options.Seconds * 1000.0) : 1.7976931348623157E+308);
		double num4 = ((_options.ReportEverySeconds > 0) ? ((double)_options.ReportEverySeconds * 1000.0) : 1.7976931348623157E+308);
		Volatile.Write(ref _consecutiveFailures, 0L);
		Channel<Frame> frames = Channel.CreateBounded<Frame>(new BoundedChannelOptions(4)
		{
			FullMode = BoundedChannelFullMode.Wait,
			SingleReader = true,
			SingleWriter = true
		});
		CancellationTokenSource stopping = CancellationTokenSource.CreateLinkedTokenSource(token);
		try
		{
			Thread thread = new Thread(() =>
			{
				DecodeLoop(frames.Reader, stopping.Token);
			})
			{
				IsBackground = true,
				Name = "uplink-decode",
				// Below the game's threads: Star Citizen keeps its frame rate; a late decode only drops a sample.
				Priority = ThreadPriority.BelowNormal
			};
			thread.Start();
			try
			{
				while (!token.IsCancellationRequested && stopwatch.Elapsed.TotalMilliseconds < num3 && _decodeFailure == null)
				{
					WaitUntil(stopwatch, num2, token);
					if (token.IsCancellationRequested)
					{
						break;
					}
					double totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
					if (totalMilliseconds > num2 + num)
					{
						int num5 = (int)((totalMilliseconds - num2) / num);
						_timings.AddDropped(DropReason.Late, num5);
						_lateSlots += num5;
						if (_lateSlots == num5 || _lateSlots / (_options.RateHz * 10) != (_lateSlots - num5) / (_options.RateHz * 10))
						{
							IRecorderObserver observer = _observer;
							IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
							DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(86, 3, invariantCulture);
							handler.AppendLiteral("capture is late: ");
							handler.AppendFormatted(_lateSlots);
							handler.AppendLiteral(" slot(s) skipped so far - the last grab took ");
							handler.AppendFormatted(_lastCaptureMs, "0.0");
							handler.AppendLiteral(" ms against a ");
							handler.AppendFormatted(num, "0.0");
							handler.AppendLiteral(" ms period");
							observer.Notice(RecorderNotice.CaptureLate, string.Create(invariantCulture, ref handler));
						}
						num2 += (double)num5 * num;
					}
					num2 += num;
					DateTime utcNow = _options.Time.UtcNow;
					Stopwatch stopwatch2 = Stopwatch.StartNew();
					CaptureResult captureResult = _capture.Capture(out var bgra);
					double captureMs = (_lastCaptureMs = stopwatch2.Elapsed.TotalMilliseconds);
					utcNow = captureResult.StampOf(utcNow);
					if (!captureResult.Ok)
					{
						long num6 = Interlocked.Increment(ref _consecutiveFailures);
						_timings.AddDropped(DropReason.CaptureFailed);
						if (num6 == 1 || num6 % (_options.RateHz * 10) == 0L)
						{
							_observer.Notice(RecorderNotice.CaptureLost, $"capture unavailable: {captureResult.Failure} ({num6} frames)");
						}
						continue;
					}
					long num7 = Volatile.Read(in _consecutiveFailures);
					if (num7 > 0)
					{
						Volatile.Write(ref _consecutiveFailures, 0L);
						_observer.Notice(RecorderNotice.CaptureRecovered, $"capture recovered after {num7} frames");
					}
					byte[] array = ArrayPool<byte>.Shared.Rent(bgra.Length);
					bgra.CopyTo(array);
					if (!frames.Writer.TryWrite(new Frame(array, bgra.Length, captureResult.Stride, utcNow, captureMs)))
					{
						ArrayPool<byte>.Shared.Return(array);
						_timings.AddDropped(DropReason.QueueFull);
						if (++_queueFull == 1 || _queueFull % (_options.RateHz * 10) == 0L)
						{
							_observer.Notice(RecorderNotice.DecodeBehind, $"decode cannot keep up; {_queueFull} frame(s) dropped at the queue");
						}
					}
					totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
					if (totalMilliseconds >= num4)
					{
						_observer.Timing(_timings.Report(num));
						num4 = totalMilliseconds + (double)_options.ReportEverySeconds * 1000.0;
					}
				}
			}
			finally
			{
				frames.Writer.TryComplete();
				thread.Join(TimeSpan.FromSeconds(5L));
				stopping.Cancel();
				lock (_runGate)
				{
					_run?.Flush();
				}
			}
			if (_decodeFailure != null)
			{
				ExceptionDispatchInfo.Capture(_decodeFailure).Throw();
			}
		}
		finally
		{
			if (stopping != null)
			{
				((IDisposable)stopping).Dispose();
			}
		}
	}

	private void DecodeLoop(ChannelReader<Frame> frames, CancellationToken token)
	{
		try
		{
			while (frames.WaitToReadAsync(token).AsTask().GetAwaiter()
				.GetResult())
			{
				Frame item;
				while (frames.TryRead(out item))
				{
					try
					{
						ReadOnlySpan<byte> bgra = new ReadOnlySpan<byte>(item.Buffer, 0, item.Length);
						PositionSample positionSample = _decoder.Decode(bgra, item.Stride, item.StampedAt, out var timings);
						ICoordinateCrossCheck crossCheck = _options.CrossCheck;
						if (crossCheck != null && crossCheck.Disagrees(positionSample))
						{
							positionSample = positionSample with
							{
								Flags = (positionSample.Flags | SampleFlags.CoordinatesDisagree)
							};
							Interlocked.Increment(ref _disagreements);
						}
						bool flag = _quality.Accept(positionSample, out var _);
						Stopwatch stopwatch = Stopwatch.StartNew();
						bool flag2 = false;
						string reason = null;
						if (flag)
						{
							lock (_runGate)
							{
								if (_run != null)
								{
									if (_nameRun != null && _run.SamplesWritten == 0L)
									{
										string text = _nameRun(positionSample);
										if (text != null && text.Length > 0)
										{
											_run.SetZoneLabel(text);
										}
									}
									flag2 = _run.TryAppend(positionSample, out reason);
								}
							}
						}
						if (reason != null && !flag2)
						{
							_observer.Notice(RecorderNotice.SampleRejected, "sample rejected: " + reason);
						}
						double totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
						_timings.Add(item.CaptureMs, timings.ExtractMs, timings.BackgroundMs, timings.DecodeMs, totalMilliseconds, positionSample.HasPosition);
						_observer.Sample(positionSample, flag2);
					}
					finally
					{
						ArrayPool<byte>.Shared.Return(item.Buffer);
					}
				}
				if (_flush.ElapsedMilliseconds >= 1000)
				{
					lock (_runGate)
					{
						_run?.Flush();
					}
					_flush.Restart();
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (ChannelClosedException)
		{
		}
		catch (Exception decodeFailure)
		{
			Exception ex3 = (_decodeFailure = decodeFailure);
			_observer.Notice(RecorderNotice.DecodeFailed, "decode thread failed: " + ex3.Message);
		}
	}

	private static void WaitUntil(Stopwatch clock, double deadlineMs, CancellationToken token)
	{
		while (true)
		{
			double num = deadlineMs - clock.Elapsed.TotalMilliseconds;
			if (num <= 0.0 || token.IsCancellationRequested)
			{
				break;
			}
			if (num > 2.0)
			{
				Thread.Sleep((int)(num - 1.0));
			}
			else
			{
				Thread.SpinWait(50);
			}
		}
	}
}
