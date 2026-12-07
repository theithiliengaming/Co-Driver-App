using System;
using System.IO;
using Uplink.Ocr;
using Uplink.Protocol;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class CapturePlayEnvironment : ISessionEnvironment
{
	private readonly string _assetDirectory;

	private string? LastCalibrationReport { get; set; }

	public CapturePlayEnvironment(string? assetDirectory = null)
	{
		_assetDirectory = assetDirectory ?? Path.Combine(AppContext.BaseDirectory, "Assets");
	}

	public bool IsGamePresent(out string description)
	{
		description = "not needed - frames come from a stored capture";
		return true;
	}

	public PreparedSession Prepare(SessionRequest request)
	{
		CapturePlayRequest playBoxes = request.PlayBoxes;
		if ((object)playBoxes == null)
		{
			throw new InvalidOperationException("this environment only plays stored boxes; nothing was named");
		}
		if (!CapturePlayCapture.TryOpen(playBoxes.Folder, playBoxes.Loop, out CapturePlayCapture capture, out string problem))
		{
			throw new InvalidOperationException(problem);
		}
		CapturePlayCapture capturePlayCapture = capture;
		try
		{
			HudLayout layout = capturePlayCapture.Manifest.Layout.ToLayout();
			LastCalibrationReport = null;
			GlyphAtlas atlas = HudAtlases.LoadFrom(_assetDirectory).ForLayout(layout);
			if (playBoxes.Recalibrate)
			{
				capturePlayCapture.Calibrating = true;
				bool flag = Calibration.Run(capturePlayCapture, atlas, layout, 6, out string report);
				capturePlayCapture.Calibrating = false;
				LastCalibrationReport = report;
				if (!flag)
				{
					layout = capturePlayCapture.Manifest.Layout.ToLayout();
				}
			}
			capturePlayCapture.Rewind();
			int num = (int)Math.Clamp(Math.Round(capturePlayCapture.Manifest.BoxRateHz * ((playBoxes.Speed > 0.0) ? playBoxes.Speed : 1.0)), 1.0, 240.0);
			ITimeSource time = playBoxes.KeepRecordedTimestamps ? new CapturePlayTimeSource(capturePlayCapture) : request.Time;
			RecorderOptions options = new RecorderOptions
			{
				RateHz = num,
				RunsRoot = request.RunsRoot,
				Time = time,
				MissDecodes = request.MissDecodes,
				ReportEverySeconds = 0,
				CrossCheck = request.CrossCheck,
				Seconds = (int)Math.Ceiling((double)capturePlayCapture.FrameCount / (double)num) + 1
			};
			return new PreparedSession
			{
				Capture = capturePlayCapture,
				Decoder = new HudFrameDecoder(atlas, layout)
				{
					Containers = request.Containers
				},
				NewRunWriter = (RunRequest run) =>
				{
					string runsRoot = options.RunsRoot;
					string runId = run.RunId;
					return new CsvRunWriter(runsRoot, (runId != null && runId.Length > 0) ? runId : RecorderOptions.NewRunId(options.Time.UtcNow), run.Visibility, options.RateHz, options.DecoderVersion);
				},
				NewBoxWriter = null,
				RunRefusal = (((object)playBoxes != null && playBoxes.Loop && playBoxes.KeepRecordedTimestamps) ? "A looping playback repeats its timestamps, so it cannot write a run. Turn looping off." : null),
				Options = options
			};
		}
		catch
		{
			capturePlayCapture.Dispose();
			throw;
		}
	}
}
