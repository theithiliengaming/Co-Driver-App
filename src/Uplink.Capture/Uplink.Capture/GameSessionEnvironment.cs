using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Uplink.Ocr;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class GameSessionEnvironment : ISessionEnvironment
{
	public readonly record struct HudScaleDecision(HudLayout Layout, GlyphAtlas Atlas, string Note, bool Found);

	private readonly Func<HudLayout> _layoutFactory;

	private readonly string _windowTitle;

	private readonly string _processName;

	private readonly string _assetDirectory;

	private HudAtlases? _lookAtlases;

	public int CalibrationFrames { get; } = 6;

	public Func<string>? HudFoundOn { get; init; }

	public Action<HudFound>? Found { get; init; }

	public Func<CaptureMethod>? Method { get; init; }

	public string? LastHudScaleNote { get; private set; }

	private double LastHudScale { get; set; } = 1.0;

	private string? LastCalibrationReport { get; set; }

	public GameSessionEnvironment(Func<HudLayout> layoutFactory, string windowTitle = "Star Citizen", string processName = "StarCitizen", string? assetDirectory = null)
	{
		_layoutFactory = layoutFactory;
		_windowTitle = windowTitle;
		_processName = processName;
		_assetDirectory = assetDirectory ?? Path.Combine(AppContext.BaseDirectory, "Assets");
	}

	// The panel asks about 20 times a second. One GameWindow keeps the window handle between calls, so a running game
	// costs a few window calls instead of listing every process on the PC each time.
	private GameWindow? _presence;

	public bool IsGamePresent(out string description)
	{
		_presence ??= new GameWindow(_windowTitle, _processName);
		GameWindowState gameWindowState = _presence.Resolve();
		if (!gameWindowState.Found)
		{
			description = $"not found - looking for a window titled \"{_windowTitle}\" or a process named \"{_processName}\"";
			return false;
		}
		description = gameWindowState.Description + " \"" + gameWindowState.ProcessName + "\"";
		return true;
	}

	public bool? LookForHud()
	{
		GameWindow gameWindow = new GameWindow(_windowTitle, _processName);
		if (!gameWindow.Resolve().Found)
		{
			return null;
		}
		if (_lookAtlases == null)
		{
			_lookAtlases = HudAtlases.LoadFrom(_assetDirectory);
		}
		return HudCorner.Look(gameWindow, _lookAtlases, null, Method?.Invoke() ?? CaptureMethod.Gdi).Result?.Found ?? false;
	}

	public PreparedSession Prepare(SessionRequest request)
	{
		HudAtlases hudAtlases = HudAtlases.LoadFrom(_assetDirectory);
		HudLayout layout = _layoutFactory();
		GlyphAtlas reference = hudAtlases.Reference;
		GameWindow window = new GameWindow(_windowTitle, _processName);
		LastHudScaleNote = null;
		Step(1, "finding the game window");
		GameWindowState gameWindowState = window.Resolve();
		if (!gameWindowState.Found)
		{
			throw new InvalidOperationException("The game window was not found. Start Star Citizen first.");
		}
		Step(1, "finding the game window", gameWindowState.Description);
		CaptureMethod captureMethod = Method?.Invoke() ?? CaptureMethod.Gdi;
		nint previous;
		if (captureMethod == CaptureMethod.Gdi)
		{
			Step(2, "bringing the game to the front");
			string text = HudCorner.MakeVisible(window, out previous);
			if (text != null)
			{
				throw new InvalidOperationException("Star Citizen is covered by " + text + " where its HUD is, and could not be brought to the front, so there is nothing to calibrate on. Click into the game and start again.");
			}
			gameWindowState = window.Resolve();
			Step(2, "bringing the game to the front", window.IsForeground ? "in front" : "not in front, but nothing covers the HUD's corner");
		}
		else
		{
			Step(2, "reading the game through Windows.Graphics.Capture");
			if (window.IsMinimised)
			{
				window.BringToFront(out previous);
				gameWindowState = window.Resolve();
			}
			Step(2, "reading the game through Windows.Graphics.Capture", "whatever is in front of it");
		}
		string text2 = HudFoundOn?.Invoke();
		if (text2 != null && text2.Length == 0)
		{
			Step(3, "looking for the HUD", "in the top-right corner of the " + gameWindowState.GameSize + " game");
			(layout, reference, LastHudScaleNote) = FindAtStart(window, hudAtlases, layout, captureMethod, (string detail) =>
			{
				Step(3, "looking for the HUD", detail);
			});
		}
		else
		{
			reference = hudAtlases.ForLayout(layout);
			if (text2 != null)
			{
				LastHudScaleNote = SavedBoxNote(layout, text2, gameWindowState.BoxKey);
			}
		}
		LastHudScale = layout.Scale;
		Step(3, (text2 != null && text2.Length == 0) ? "looking for the HUD" : "using the configured box", LastHudScaleNote ?? BoxText(layout));
		IRoiCapture capture = RoiCaptures.Create(captureMethod, window, layout, out string note);
		if (note != null)
		{
			Step(4, "calibrating the glyph grid", note);
			LastHudScaleNote = ((LastHudScaleNote == null) ? note : (note + "\n" + LastHudScaleNote));
		}
		IRoiCapture roiCapture = capture;
		try
		{
			int[] baselines = (HudAtlases.IsReferencePitch(layout.CharPitch) ? null : new int[3]
			{
				layout.OrientationBaseline - 1,
				layout.OrientationBaseline,
				layout.OrientationBaseline + 1
			});
			Step(4, "calibrating the glyph grid", $"{CalibrationFrames} frames of the {BoxText(layout)}");
			if (!Calibration.Run(capture, reference, layout, CalibrationFrames, out string report, out CalibrationCost _, baselines, (string detail) =>
			{
				Step(4, "calibrating the glyph grid", detail);
			}))
			{
				string lastHudScaleNote = LastHudScaleNote;
				throw new InvalidOperationException("Grid calibration failed, so recording would produce plausible wrong numbers rather than obvious ones. Is the HUD visible? If the screen or the game window changed size, find the HUD again: Settings, Advanced, Capture area, Find the HUD.\n\n" + ((lastHudScaleNote != null) ? (lastHudScaleNote + "\n\n") : "") + report);
			}
			string lastHudScaleNote2 = LastHudScaleNote;
			if (lastHudScaleNote2 != null)
			{
				report = lastHudScaleNote2 + "\n" + report;
			}
			LastCalibrationReport = report;
			Step(5, "starting the capture", $"{request.RateHz} Hz from the {BoxText(layout)}");
			StampTrackingTimeSource tracker = new StampTrackingTimeSource(request.Time);
			RecorderOptions options = new RecorderOptions
			{
				RateHz = request.RateHz,
				RunsRoot = request.RunsRoot,
				Time = tracker,
				MissDecodes = request.MissDecodes,
				ReportEverySeconds = 0,
				CrossCheck = request.CrossCheck
			};
			string lastHudScaleNote3 = LastHudScaleNote;
			roiCapture = new RecordingBoxCapture(capture, () => tracker.LastUtc);
			return new PreparedSession
			{
				Capture = roiCapture,
				Decoder = new HudFrameDecoder(reference, layout)
				{
					Containers = request.Containers
				},
				NewRunWriter = (RunRequest run) =>
				{
					string runsRoot = options.RunsRoot;
					string runId = run.RunId;
					return new CsvRunWriter(runsRoot, (runId != null && runId.Length > 0) ? runId : RecorderOptions.NewRunId(request.Time.UtcNow), run.Visibility, options.RateHz, options.DecoderVersion);
				},
				NewBoxWriter = (BoxCaptureRequest ask) => StartBoxCapture(ask, request, options, layout, window, capture, report),
				Options = options,
				HudNote = lastHudScaleNote3
			};
		}
		catch
		{
			roiCapture.Dispose();
			throw;
		}
		void Step(int n, string title, string? detail = null)
		{
			request.Progress?.Invoke(new StartStep(n, 5, title, detail));
		}
	}

	private (HudLayout Layout, GlyphAtlas Atlas, string Note) FindAtStart(GameWindow window, HudAtlases atlases, HudLayout configured, CaptureMethod method, Action<string>? progress)
	{
		HudCornerLook hudCornerLook = HudCorner.Look(window, atlases, progress, method);
		HudScaleDecision hudScaleDecision = Decide(hudCornerLook.Result, hudCornerLook.Problem, configured, atlases, hudCornerLook.RegionLeft, hudCornerLook.WindowWidth, hudCornerLook.WindowHeight, keepTunedBox: true, hudCornerLook.GameHeight);
		if (hudScaleDecision.Found)
		{
			Found?.Invoke(new HudFound(hudScaleDecision.Layout.Clone(), hudCornerLook.BoxKey));
		}
		return (Layout: hudScaleDecision.Layout, Atlas: hudScaleDecision.Atlas, Note: hudScaleDecision.Note);
	}

	private static string BoxText(HudLayout l)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(10, 4, invariantCulture);
		handler.AppendFormatted(l.Width);
		handler.AppendLiteral("x");
		handler.AppendFormatted(l.Height);
		handler.AppendLiteral(" box at ");
		handler.AppendFormatted(l.OffsetX);
		handler.AppendLiteral(",");
		handler.AppendFormatted(l.OffsetY);
		return string.Create(invariantCulture, ref handler);
	}

	public static string SavedBoxNote(HudLayout layout, string foundOn, string size)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string text = layout.Scale.ToString("0.###", invariantCulture);
		if (string.Equals(foundOn, size, StringComparison.Ordinal))
		{
			return "HUD at scale " + text + " - the saved box.";
		}
		return $"HUD at scale {text} - the saved box, found on a {foundOn} window; this one is {size}. If nothing " + "reads, find the HUD again: Settings, Advanced, Capture area, Find the HUD.";
	}

	public static HudScaleDecision Decide(HudDetectionResult? result, string? grabProblem, HudLayout configured, HudAtlases atlases, int regionLeft, int windowWidth, int windowHeight, bool keepTunedBox, int gameHeight = 0)
	{
		HudDetection hudDetection = result?.Detection;
		if ((object)hudDetection == null)
		{
			string text = result?.Explanation ?? grabProblem ?? "nothing was grabbed";
			string text2 = "HUD not found - " + text + ". Using the configured box.";
			if ((double)windowHeight > 1468.8)
			{
				text2 = text2 + $" This window is {windowHeight} px tall, and above 1440 px the game draws the HUD larger " + "than the configured box expects, so the calibration below is likely to fail.";
			}
			return new HudScaleDecision(configured, atlases.ForLayout(configured), text2, Found: false);
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		HudLayout hudLayout = HudLayout.FromDetection(hudDetection, regionLeft, 0, windowWidth, (gameHeight > 0) ? gameHeight : windowHeight);
		if (HudAtlases.IsReferencePitch(hudDetection.Pitch))
		{
			if (keepTunedBox && !configured.IsDefaultBox)
			{
				return new HudScaleDecision(configured, atlases.Reference, "HUD at scale 1 - the box set in settings.", Found: true);
			}
			HudLayout hudLayout2 = new HudLayout
			{
				OffsetX = hudLayout.OffsetX,
				OffsetY = hudLayout.OffsetY
			};
			return new HudScaleDecision(hudLayout2, atlases.Reference, $"HUD at scale 1, box at {hudLayout2.OffsetX.ToString(invariantCulture)},{hudLayout2.OffsetY.ToString(invariantCulture)} - " + "found from the pixels.", Found: true);
		}
		GlyphAtlas glyphAtlas = atlases.ForLayout(hudLayout);
		string note = $"HUD at scale {hudDetection.Scale.ToString("0.###", invariantCulture)} (pitch {hudDetection.Pitch.ToString("0.####", invariantCulture)} px, {glyphAtlas.FontSize.ToString(invariantCulture)} px font), box {hudLayout.Width}x{hudLayout.Height} at {hudLayout.OffsetX},{hudLayout.OffsetY} - found from the pixels.";
		return new HudScaleDecision(hudLayout, glyphAtlas, note, Found: true);
	}

	private static PreparedBoxes StartBoxCapture(BoxCaptureRequest boxes, SessionRequest request, RecorderOptions options, HudLayout layout, GameWindow window, IRoiCapture capture, string calibrationReport)
	{
		GameWindowState gameWindowState = window.Resolve();
		int num = BoxCapture.EveryNthFor(request.RateHz, boxes.Fps);
		string captureId = boxes.CaptureId;
		string text = ((captureId != null && captureId.Length > 0) ? captureId : BoxCapture.NewCaptureId(request.Time.UtcNow));
		BoxCaptureManifest manifest = new BoxCaptureManifest
		{
			CaptureId = text,
			StartedAtUtc = request.Time.UtcNow,
			SessionRateHz = request.RateHz,
			BoxRateHz = (double)request.RateHz / (double)num,
			EveryNth = num,
			Loose = boxes.Loose,
			ClockNote = OcrSession.ClockNote(request.Time.Detail, capture),
			DecoderVersion = options.DecoderVersion,
			CaptureBackend = capture.Name,
			Zone = (boxes.Zone ?? ""),
			WindowWidth = gameWindowState.Width,
			WindowHeight = gameWindowState.Height,
			Layout = BoxLayout.From(layout),
			CalibrationReport = calibrationReport
		};
		return new PreparedBoxes(new BoxCaptureWriter(Path.Combine(boxes.Root, text), manifest, boxes.Loose), num);
	}
}
