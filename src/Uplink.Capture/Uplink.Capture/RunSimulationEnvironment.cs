using System;
using System.Collections.Generic;
using Uplink.Contracts;
using Uplink.Ocr;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class RunSimulationEnvironment : ISessionEnvironment
{
	private sealed class NoPixels : IRoiCapture, IDisposable
	{
		private readonly byte[] _pixel = new byte[4];

		public string Name => "run playback (no pixels)";

		public bool IsLive => false;

		public CaptureResult Capture(out ReadOnlySpan<byte> bgra)
		{
			bgra = _pixel;
			return new CaptureResult(Ok: true, 1, 1, 4, null);
		}

		public void Dispose()
		{
		}
	}

	private sealed class RunSamples : IFrameDecoder
	{
		private readonly PositionSample[] _samples;

		private readonly bool _loop;

		private int _next;

		public int Count => _samples.Length;

		public RunSamples(RunRef run, bool loop)
		{
			CsvRunReader csvRunReader = new CsvRunReader();
			List<PositionSample> list = new List<PositionSample>();
			foreach (string item in run.Files())
			{
				list.AddRange(csvRunReader.ReadFile(item));
			}
			_samples = list.ToArray();
			_loop = loop;
		}

		public PositionSample Decode(ReadOnlySpan<byte> bgra, int stride, DateTime timestampUtc, out FrameStageTimings timings)
		{
			timings = default;
			if (_next >= _samples.Length)
			{
				if (!_loop)
				{
					return new PositionSample
					{
						TimestampUtc = timestampUtc
					};
				}
				_next = 0;
			}
			PositionSample[] samples = _samples;
			int num = _next++;
			return samples[num] with
			{
				TimestampUtc = timestampUtc
			};
		}
	}

	private readonly RunRef _run;

	private readonly bool _loop;

	public RunSimulationEnvironment(RunRef run, bool loop = true)
	{
		_run = run;
		_loop = loop;
	}

	public string Describe()
	{
		return "replaying " + _run.RunId;
	}

	public bool IsGamePresent(out string description)
	{
		description = "not needed - " + Describe();
		return true;
	}

	public PreparedSession Prepare(SessionRequest request)
	{
		RunSamples runSamples = new RunSamples(_run, _loop);
		if (runSamples.Count == 0)
		{
			throw new InvalidOperationException(_run.RunId + " has no samples in it, so there is nothing to replay. Point --replay at a run recorded from a flight.");
		}
		StampTrackingTimeSource time = new StampTrackingTimeSource(request.Time);
		RecorderOptions options = new RecorderOptions
		{
			RateHz = request.RateHz,
			RunsRoot = request.RunsRoot,
			Time = time,
			MissDecodes = request.MissDecodes,
			ReportEverySeconds = 0,
			CrossCheck = request.CrossCheck
		};
		return new PreparedSession
		{
			Capture = new NoPixels(),
			Decoder = runSamples,
			NewRunWriter = (RunRequest run) =>
			{
				string runsRoot = options.RunsRoot;
				string runId = run.RunId;
				return new CsvRunWriter(runsRoot, (runId != null && runId.Length > 0) ? runId : RecorderOptions.NewRunId(request.Time.UtcNow), run.Visibility, options.RateHz, options.DecoderVersion);
			},
			NewBoxWriter = null,
			Options = options
		};
	}
}
