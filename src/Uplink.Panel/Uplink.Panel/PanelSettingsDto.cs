using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Capture;
using Uplink.ViewHost;

namespace Uplink.Panel;

internal sealed class PanelSettingsDto : IEquatable<PanelSettingsDto>
{
	[CompilerGenerated]
	private readonly PanelView? View__BackingField;

	[CompilerGenerated]
	private readonly CaptureMethod? CaptureMethod__BackingField;

	[CompilerGenerated]
	private readonly bool? NavOverlayVisible__BackingField;

	[CompilerGenerated]
	private readonly double? NavOverlayOpacity__BackingField;

	[CompilerGenerated]
	private readonly bool? NavOverlayKeepsUp__BackingField;

	[CompilerGenerated]
	private readonly bool? NavSurfaceDistance__BackingField;

	[CompilerGenerated]
	private readonly string? NavigationMap__BackingField;

	[CompilerGenerated]
	private readonly int? RaceCountdownSeconds__BackingField;

	[CompilerGenerated]
	private readonly string? RaceFinish__BackingField;

	[CompilerGenerated]
	private readonly bool? RaceTones__BackingField;

	[CompilerGenerated]
	private readonly string? Mode__BackingField;

	[CompilerGenerated]
	private readonly bool? RemoteRecordsLocally__BackingField;

	[CompilerGenerated]
	private readonly int? TrackingHz__BackingField;

	[CompilerGenerated]
	private readonly string? RunsRoot__BackingField;

	[CompilerGenerated]
	private readonly string? CorePairing__BackingField;

	[CompilerGenerated]
	private readonly string? CoreFingerprint__BackingField;

	[CompilerGenerated]
	private readonly string? CoreHost__BackingField;

	[CompilerGenerated]
	private readonly int? CorePort__BackingField;

	[CompilerGenerated]
	private readonly bool? OfferRuns__BackingField;

	[CompilerGenerated]
	private readonly bool? KeepMissDecodes__BackingField;

	[CompilerGenerated]
	private readonly string? ObjectContainersCsvPath__BackingField;

	[CompilerGenerated]
	private readonly bool? HudVisible__BackingField;

	[CompilerGenerated]
	private readonly double? HudOpacity__BackingField;

	[CompilerGenerated]
	private readonly bool? HudClickThrough__BackingField;

	[CompilerGenerated]
	private readonly double? HudX__BackingField;

	[CompilerGenerated]
	private readonly double? HudY__BackingField;

	[CompilerGenerated]
	private readonly WindowPlacement? MainWindowPlacement__BackingField;

	[CompilerGenerated]
	private readonly WindowPlacement? PointsWindowPlacement__BackingField;

	[CompilerGenerated]
	private readonly WindowPlacement? CaptureAreaWindowPlacement__BackingField;

	[CompilerGenerated]
	private readonly WindowPlacement? HelpWindowPlacement__BackingField;

	[CompilerGenerated]
	private readonly string? BoxesRoot__BackingField;

	[CompilerGenerated]
	private readonly double? BoxCaptureFps__BackingField;

	[CompilerGenerated]
	private readonly bool? BoxCaptureLoose__BackingField;

	[CompilerGenerated]
	private readonly bool? BoxPlayRecalibrate__BackingField;

	[CompilerGenerated]
	private readonly bool? BoxPlayLoop__BackingField;

	[CompilerGenerated]
	private readonly string? LastBoxCapture__BackingField;

	[CompilerGenerated]
	private readonly string? StartStopHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? StartStopModifiers__BackingField;

	[CompilerGenerated]
	private readonly string? OcrHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? OcrModifiers__BackingField;

	[CompilerGenerated]
	private readonly string? HudToggleHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? HudToggleModifiers__BackingField;

	[CompilerGenerated]
	private readonly string? MarkHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? MarkModifiers__BackingField;

	[CompilerGenerated]
	private readonly string? ReadyHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? ReadyModifiers__BackingField;

	[CompilerGenerated]
	private readonly string? AnswerHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? AnswerModifiers__BackingField;

	[CompilerGenerated]
	private readonly string? AttackHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? AttackModifiers__BackingField;

	[CompilerGenerated]
	private readonly string? RadarHotkey__BackingField;

	[CompilerGenerated]
	private readonly string? RadarModifiers__BackingField;

	[CompilerGenerated]
	private readonly double? HudScale__BackingField;

	[CompilerGenerated]
	private readonly bool? HudShowsPosition__BackingField;

	[CompilerGenerated]
	private readonly bool? HudShowsKeys__BackingField;

	[CompilerGenerated]
	private readonly string? HomeHost__BackingField;

	[CompilerGenerated]
	private readonly int? HomePort__BackingField;

	[CompilerGenerated]
	private readonly string? HomeFingerprint__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureOffsetX__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureOffsetY__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureWidth__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureHeight__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureOrientationY__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureLocalY__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureGlobalY__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureLineHeight__BackingField;

	[CompilerGenerated]
	private readonly double? CaptureScale__BackingField;

	[CompilerGenerated]
	private readonly double? CaptureCharPitch__BackingField;

	[CompilerGenerated]
	private readonly int? CaptureBaseline__BackingField;

	[CompilerGenerated]
	private readonly string? CaptureHudFoundOn__BackingField;

	[CompilerGenerated]
	private readonly bool? ViewTrails__BackingField;

	[CompilerGenerated]
	private readonly bool? ViewTrace__BackingField;

	[CompilerGenerated]
	private readonly double? ViewTraceSeconds__BackingField;

	[CompilerGenerated]
	private readonly LabelMode? ViewLabels__BackingField;

	[CompilerGenerated]
	private readonly bool? ViewMap__BackingField;

	[CompilerGenerated]
	private readonly bool? ViewGlobal__BackingField;

	[CompilerGenerated]
	private readonly bool? ViewSkipMisdecoded__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PanelSettingsDto);
		}
	}

	public PanelView? View
	{
		[CompilerGenerated]
		get
		{
			return View__BackingField;
		}
		[CompilerGenerated]
		init
		{
			View__BackingField = value;
		}
	}

	public CaptureMethod? CaptureMethod
	{
		[CompilerGenerated]
		get
		{
			return CaptureMethod__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureMethod__BackingField = value;
		}
	}

	public bool? NavOverlayVisible
	{
		[CompilerGenerated]
		get
		{
			return NavOverlayVisible__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NavOverlayVisible__BackingField = value;
		}
	}

	public double? NavOverlayOpacity
	{
		[CompilerGenerated]
		get
		{
			return NavOverlayOpacity__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NavOverlayOpacity__BackingField = value;
		}
	}

	public bool? NavOverlayKeepsUp
	{
		[CompilerGenerated]
		get
		{
			return NavOverlayKeepsUp__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NavOverlayKeepsUp__BackingField = value;
		}
	}

	public bool? NavSurfaceDistance
	{
		[CompilerGenerated]
		get
		{
			return NavSurfaceDistance__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NavSurfaceDistance__BackingField = value;
		}
	}

	public string? NavigationMap
	{
		[CompilerGenerated]
		get
		{
			return NavigationMap__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NavigationMap__BackingField = value;
		}
	}

	public int? RaceCountdownSeconds
	{
		[CompilerGenerated]
		get
		{
			return RaceCountdownSeconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RaceCountdownSeconds__BackingField = value;
		}
	}

	public string? RaceFinish
	{
		[CompilerGenerated]
		get
		{
			return RaceFinish__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RaceFinish__BackingField = value;
		}
	}

	public bool? RaceTones
	{
		[CompilerGenerated]
		get
		{
			return RaceTones__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RaceTones__BackingField = value;
		}
	}

	public string? Mode
	{
		[CompilerGenerated]
		get
		{
			return Mode__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Mode__BackingField = value;
		}
	}

	public bool? RemoteRecordsLocally
	{
		[CompilerGenerated]
		get
		{
			return RemoteRecordsLocally__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RemoteRecordsLocally__BackingField = value;
		}
	}

	public int? TrackingHz
	{
		[CompilerGenerated]
		get
		{
			return TrackingHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TrackingHz__BackingField = value;
		}
	}

	public string? RunsRoot
	{
		[CompilerGenerated]
		get
		{
			return RunsRoot__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunsRoot__BackingField = value;
		}
	}

	public string? CorePairing
	{
		[CompilerGenerated]
		get
		{
			return CorePairing__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CorePairing__BackingField = value;
		}
	}

	public string? CoreFingerprint
	{
		[CompilerGenerated]
		get
		{
			return CoreFingerprint__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CoreFingerprint__BackingField = value;
		}
	}

	public string? CoreHost
	{
		[CompilerGenerated]
		get
		{
			return CoreHost__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CoreHost__BackingField = value;
		}
	}

	public int? CorePort
	{
		[CompilerGenerated]
		get
		{
			return CorePort__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CorePort__BackingField = value;
		}
	}

	public bool? OfferRuns
	{
		[CompilerGenerated]
		get
		{
			return OfferRuns__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OfferRuns__BackingField = value;
		}
	}

	public bool? KeepMissDecodes
	{
		[CompilerGenerated]
		get
		{
			return KeepMissDecodes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			KeepMissDecodes__BackingField = value;
		}
	}

	public string? ObjectContainersCsvPath
	{
		[CompilerGenerated]
		get
		{
			return ObjectContainersCsvPath__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ObjectContainersCsvPath__BackingField = value;
		}
	}

	public bool? HudVisible
	{
		[CompilerGenerated]
		get
		{
			return HudVisible__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudVisible__BackingField = value;
		}
	}

	public double? HudOpacity
	{
		[CompilerGenerated]
		get
		{
			return HudOpacity__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudOpacity__BackingField = value;
		}
	}

	public bool? HudClickThrough
	{
		[CompilerGenerated]
		get
		{
			return HudClickThrough__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudClickThrough__BackingField = value;
		}
	}

	public double? HudX
	{
		[CompilerGenerated]
		get
		{
			return HudX__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudX__BackingField = value;
		}
	}

	public double? HudY
	{
		[CompilerGenerated]
		get
		{
			return HudY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudY__BackingField = value;
		}
	}

	public WindowPlacement? MainWindowPlacement
	{
		[CompilerGenerated]
		get
		{
			return MainWindowPlacement__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MainWindowPlacement__BackingField = value;
		}
	}

	public WindowPlacement? PointsWindowPlacement
	{
		[CompilerGenerated]
		get
		{
			return PointsWindowPlacement__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PointsWindowPlacement__BackingField = value;
		}
	}

	public WindowPlacement? CaptureAreaWindowPlacement
	{
		[CompilerGenerated]
		get
		{
			return CaptureAreaWindowPlacement__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureAreaWindowPlacement__BackingField = value;
		}
	}

	public WindowPlacement? HelpWindowPlacement
	{
		[CompilerGenerated]
		get
		{
			return HelpWindowPlacement__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HelpWindowPlacement__BackingField = value;
		}
	}

	public string? BoxesRoot
	{
		[CompilerGenerated]
		get
		{
			return BoxesRoot__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BoxesRoot__BackingField = value;
		}
	}

	public double? BoxCaptureFps
	{
		[CompilerGenerated]
		get
		{
			return BoxCaptureFps__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BoxCaptureFps__BackingField = value;
		}
	}

	public bool? BoxCaptureLoose
	{
		[CompilerGenerated]
		get
		{
			return BoxCaptureLoose__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BoxCaptureLoose__BackingField = value;
		}
	}

	public bool? BoxPlayRecalibrate
	{
		[CompilerGenerated]
		get
		{
			return BoxPlayRecalibrate__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BoxPlayRecalibrate__BackingField = value;
		}
	}

	public bool? BoxPlayLoop
	{
		[CompilerGenerated]
		get
		{
			return BoxPlayLoop__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BoxPlayLoop__BackingField = value;
		}
	}

	public string? LastBoxCapture
	{
		[CompilerGenerated]
		get
		{
			return LastBoxCapture__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LastBoxCapture__BackingField = value;
		}
	}

	public string? StartStopHotkey
	{
		[CompilerGenerated]
		get
		{
			return StartStopHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StartStopHotkey__BackingField = value;
		}
	}

	public string? StartStopModifiers
	{
		[CompilerGenerated]
		get
		{
			return StartStopModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StartStopModifiers__BackingField = value;
		}
	}

	public string? OcrHotkey
	{
		[CompilerGenerated]
		get
		{
			return OcrHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OcrHotkey__BackingField = value;
		}
	}

	public string? OcrModifiers
	{
		[CompilerGenerated]
		get
		{
			return OcrModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OcrModifiers__BackingField = value;
		}
	}

	public string? HudToggleHotkey
	{
		[CompilerGenerated]
		get
		{
			return HudToggleHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudToggleHotkey__BackingField = value;
		}
	}

	public string? HudToggleModifiers
	{
		[CompilerGenerated]
		get
		{
			return HudToggleModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudToggleModifiers__BackingField = value;
		}
	}

	public string? MarkHotkey
	{
		[CompilerGenerated]
		get
		{
			return MarkHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MarkHotkey__BackingField = value;
		}
	}

	public string? MarkModifiers
	{
		[CompilerGenerated]
		get
		{
			return MarkModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MarkModifiers__BackingField = value;
		}
	}

	public string? ReadyHotkey
	{
		[CompilerGenerated]
		get
		{
			return ReadyHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ReadyHotkey__BackingField = value;
		}
	}

	public string? ReadyModifiers
	{
		[CompilerGenerated]
		get
		{
			return ReadyModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ReadyModifiers__BackingField = value;
		}
	}

	public string? AnswerHotkey
	{
		[CompilerGenerated]
		get
		{
			return AnswerHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AnswerHotkey__BackingField = value;
		}
	}

	public string? AnswerModifiers
	{
		[CompilerGenerated]
		get
		{
			return AnswerModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AnswerModifiers__BackingField = value;
		}
	}

	public string? AttackHotkey
	{
		[CompilerGenerated]
		get
		{
			return AttackHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AttackHotkey__BackingField = value;
		}
	}

	public string? AttackModifiers
	{
		[CompilerGenerated]
		get
		{
			return AttackModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AttackModifiers__BackingField = value;
		}
	}

	public string? RadarHotkey
	{
		[CompilerGenerated]
		get
		{
			return RadarHotkey__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RadarHotkey__BackingField = value;
		}
	}

	public string? RadarModifiers
	{
		[CompilerGenerated]
		get
		{
			return RadarModifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RadarModifiers__BackingField = value;
		}
	}

	public double? HudScale
	{
		[CompilerGenerated]
		get
		{
			return HudScale__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudScale__BackingField = value;
		}
	}

	public bool? HudShowsPosition
	{
		[CompilerGenerated]
		get
		{
			return HudShowsPosition__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudShowsPosition__BackingField = value;
		}
	}

	public bool? HudShowsKeys
	{
		[CompilerGenerated]
		get
		{
			return HudShowsKeys__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudShowsKeys__BackingField = value;
		}
	}

	public string? HomeHost
	{
		[CompilerGenerated]
		get
		{
			return HomeHost__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HomeHost__BackingField = value;
		}
	}

	public int? HomePort
	{
		[CompilerGenerated]
		get
		{
			return HomePort__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HomePort__BackingField = value;
		}
	}

	public string? HomeFingerprint
	{
		[CompilerGenerated]
		get
		{
			return HomeFingerprint__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HomeFingerprint__BackingField = value;
		}
	}

	public int? CaptureOffsetX
	{
		[CompilerGenerated]
		get
		{
			return CaptureOffsetX__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureOffsetX__BackingField = value;
		}
	}

	public int? CaptureOffsetY
	{
		[CompilerGenerated]
		get
		{
			return CaptureOffsetY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureOffsetY__BackingField = value;
		}
	}

	public int? CaptureWidth
	{
		[CompilerGenerated]
		get
		{
			return CaptureWidth__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureWidth__BackingField = value;
		}
	}

	public int? CaptureHeight
	{
		[CompilerGenerated]
		get
		{
			return CaptureHeight__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureHeight__BackingField = value;
		}
	}

	public int? CaptureOrientationY
	{
		[CompilerGenerated]
		get
		{
			return CaptureOrientationY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureOrientationY__BackingField = value;
		}
	}

	public int? CaptureLocalY
	{
		[CompilerGenerated]
		get
		{
			return CaptureLocalY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureLocalY__BackingField = value;
		}
	}

	public int? CaptureGlobalY
	{
		[CompilerGenerated]
		get
		{
			return CaptureGlobalY__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureGlobalY__BackingField = value;
		}
	}

	public int? CaptureLineHeight
	{
		[CompilerGenerated]
		get
		{
			return CaptureLineHeight__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureLineHeight__BackingField = value;
		}
	}

	public double? CaptureScale
	{
		[CompilerGenerated]
		get
		{
			return CaptureScale__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureScale__BackingField = value;
		}
	}

	public double? CaptureCharPitch
	{
		[CompilerGenerated]
		get
		{
			return CaptureCharPitch__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureCharPitch__BackingField = value;
		}
	}

	public int? CaptureBaseline
	{
		[CompilerGenerated]
		get
		{
			return CaptureBaseline__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureBaseline__BackingField = value;
		}
	}

	public string? CaptureHudFoundOn
	{
		[CompilerGenerated]
		get
		{
			return CaptureHudFoundOn__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureHudFoundOn__BackingField = value;
		}
	}

	public bool? ViewTrails
	{
		[CompilerGenerated]
		get
		{
			return ViewTrails__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ViewTrails__BackingField = value;
		}
	}

	public bool? ViewTrace
	{
		[CompilerGenerated]
		get
		{
			return ViewTrace__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ViewTrace__BackingField = value;
		}
	}

	public double? ViewTraceSeconds
	{
		[CompilerGenerated]
		get
		{
			return ViewTraceSeconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ViewTraceSeconds__BackingField = value;
		}
	}

	public LabelMode? ViewLabels
	{
		[CompilerGenerated]
		get
		{
			return ViewLabels__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ViewLabels__BackingField = value;
		}
	}

	public bool? ViewMap
	{
		[CompilerGenerated]
		get
		{
			return ViewMap__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ViewMap__BackingField = value;
		}
	}

	public bool? ViewGlobal
	{
		[CompilerGenerated]
		get
		{
			return ViewGlobal__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ViewGlobal__BackingField = value;
		}
	}

	public bool? ViewSkipMisdecoded
	{
		[CompilerGenerated]
		get
		{
			return ViewSkipMisdecoded__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ViewSkipMisdecoded__BackingField = value;
		}
	}

	internal static PanelMode? ParseMode(string? text)
	{
		if (text == null)
		{
			return null;
		}
		if (string.Equals(text, "Record", StringComparison.OrdinalIgnoreCase))
		{
			return PanelMode.Race;
		}
		if (string.Equals(text, "OcrOnly", StringComparison.OrdinalIgnoreCase))
		{
			return PanelMode.Nav;
		}
		if (string.Equals(text, "Capture", StringComparison.OrdinalIgnoreCase))
		{
			return PanelMode.Nav;
		}
		PanelMode result;
		return (Enum.TryParse<PanelMode>(text, ignoreCase: true, out result) && Enum.IsDefined(result)) ? new PanelMode?(result) : ((PanelMode?)null);
	}

	public PanelSettings ApplyTo(PanelSettings defaults)
	{
		return defaults with
		{
			View = (View ?? defaults.View),
			CaptureMethod = (CaptureMethod ?? defaults.CaptureMethod),
			NavOverlayVisible = (NavOverlayVisible ?? defaults.NavOverlayVisible),
			NavOverlayOpacity = (NavOverlayOpacity ?? defaults.NavOverlayOpacity),
			NavOverlayKeepsUp = (NavOverlayKeepsUp ?? defaults.NavOverlayKeepsUp),
			NavSurfaceDistance = (NavSurfaceDistance ?? defaults.NavSurfaceDistance),
			NavigationMap = (NavigationMap ?? defaults.NavigationMap),
			RaceCountdownSeconds = (RaceCountdownSeconds ?? defaults.RaceCountdownSeconds),
			RaceFinish = (RaceFinish ?? defaults.RaceFinish),
			RaceTones = (RaceTones ?? defaults.RaceTones),
			Mode = (ParseMode(Mode) ?? defaults.Mode),
			RemoteRecordsLocally = (RemoteRecordsLocally ?? defaults.RemoteRecordsLocally),
			TrackingHz = (TrackingHz ?? defaults.TrackingHz),
			RunsRoot = (RunsRoot ?? defaults.RunsRoot),
			CorePairing = (CorePairing ?? defaults.CorePairing),
			CoreFingerprint = (CoreFingerprint ?? defaults.CoreFingerprint),
			CoreHost = (CoreHost ?? defaults.CoreHost),
			CorePort = (CorePort ?? defaults.CorePort),
			OfferRuns = (OfferRuns ?? defaults.OfferRuns),
			KeepMissDecodes = (KeepMissDecodes ?? defaults.KeepMissDecodes),
			ObjectContainersCsvPath = (ObjectContainersCsvPath ?? defaults.ObjectContainersCsvPath),
			HudVisible = (HudVisible ?? defaults.HudVisible),
			HudOpacity = (HudOpacity ?? defaults.HudOpacity),
			HudClickThrough = (HudClickThrough ?? defaults.HudClickThrough),
			HudX = (HudX ?? defaults.HudX),
			HudY = (HudY ?? defaults.HudY),
			MainWindowPlacement = (MainWindowPlacement ?? defaults.MainWindowPlacement),
			PointsWindowPlacement = (PointsWindowPlacement ?? defaults.PointsWindowPlacement),
			CaptureAreaWindowPlacement = (CaptureAreaWindowPlacement ?? defaults.CaptureAreaWindowPlacement),
			HelpWindowPlacement = (HelpWindowPlacement ?? defaults.HelpWindowPlacement),
			CaptureOffsetX = (CaptureOffsetX ?? defaults.CaptureOffsetX),
			CaptureOffsetY = (CaptureOffsetY ?? defaults.CaptureOffsetY),
			CaptureWidth = (CaptureWidth ?? defaults.CaptureWidth),
			CaptureHeight = (CaptureHeight ?? defaults.CaptureHeight),
			CaptureOrientationY = (CaptureOrientationY ?? defaults.CaptureOrientationY),
			CaptureLocalY = (CaptureLocalY ?? defaults.CaptureLocalY),
			CaptureGlobalY = (CaptureGlobalY ?? defaults.CaptureGlobalY),
			CaptureLineHeight = (CaptureLineHeight ?? defaults.CaptureLineHeight),
			CaptureScale = (CaptureScale ?? defaults.CaptureScale),
			CaptureCharPitch = (CaptureCharPitch ?? defaults.CaptureCharPitch),
			CaptureBaseline = (CaptureBaseline ?? defaults.CaptureBaseline),
			CaptureHudFoundOn = (CaptureHudFoundOn ?? defaults.CaptureHudFoundOn),
			StartStopHotkey = (StartStopHotkey ?? defaults.StartStopHotkey),
			BoxesRoot = (BoxesRoot ?? defaults.BoxesRoot),
			BoxCaptureFps = (BoxCaptureFps ?? defaults.BoxCaptureFps),
			BoxCaptureLoose = (BoxCaptureLoose ?? defaults.BoxCaptureLoose),
			BoxPlayRecalibrate = (BoxPlayRecalibrate ?? defaults.BoxPlayRecalibrate),
			BoxPlayLoop = (BoxPlayLoop ?? defaults.BoxPlayLoop),
			LastBoxCapture = (LastBoxCapture ?? defaults.LastBoxCapture),
			StartStopModifiers = (StartStopModifiers ?? defaults.StartStopModifiers),
			OcrHotkey = (OcrHotkey ?? defaults.OcrHotkey),
			OcrModifiers = (OcrModifiers ?? defaults.OcrModifiers),
			HudToggleHotkey = (HudToggleHotkey ?? defaults.HudToggleHotkey),
			HudToggleModifiers = (HudToggleModifiers ?? defaults.HudToggleModifiers),
			MarkHotkey = (MarkHotkey ?? defaults.MarkHotkey),
			MarkModifiers = (MarkModifiers ?? defaults.MarkModifiers),
			ReadyHotkey = (ReadyHotkey ?? defaults.ReadyHotkey),
			ReadyModifiers = (ReadyModifiers ?? defaults.ReadyModifiers),
			AnswerHotkey = (AnswerHotkey ?? defaults.AnswerHotkey),
			AnswerModifiers = (AnswerModifiers ?? defaults.AnswerModifiers),
			AttackHotkey = (AttackHotkey ?? defaults.AttackHotkey),
			AttackModifiers = (AttackModifiers ?? defaults.AttackModifiers),
			RadarHotkey = (RadarHotkey ?? defaults.RadarHotkey),
			RadarModifiers = (RadarModifiers ?? defaults.RadarModifiers),
			HudScale = (HudScale ?? defaults.HudScale),
			HudShowsPosition = (HudShowsPosition ?? defaults.HudShowsPosition),
			HudShowsKeys = (HudShowsKeys ?? defaults.HudShowsKeys),
			HomeHost = (HomeHost ?? defaults.HomeHost),
			HomePort = (HomePort ?? defaults.HomePort),
			HomeFingerprint = (HomeFingerprint ?? defaults.HomeFingerprint),
			ViewTrails = (ViewTrails ?? defaults.ViewTrails),
			ViewTrace = (ViewTrace ?? defaults.ViewTrace),
			ViewTraceSeconds = (ViewTraceSeconds ?? defaults.ViewTraceSeconds),
			ViewLabels = (ViewLabels ?? defaults.ViewLabels),
			ViewMap = (ViewMap ?? defaults.ViewMap),
			ViewGlobal = (ViewGlobal ?? defaults.ViewGlobal),
			ViewSkipMisdecoded = (ViewSkipMisdecoded ?? defaults.ViewSkipMisdecoded)
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PanelSettingsDto");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("View = ");
		builder.Append(View.ToString());
		builder.Append(", CaptureMethod = ");
		builder.Append(CaptureMethod.ToString());
		builder.Append(", NavOverlayVisible = ");
		builder.Append(NavOverlayVisible.ToString());
		builder.Append(", NavOverlayOpacity = ");
		builder.Append(NavOverlayOpacity.ToString());
		builder.Append(", NavOverlayKeepsUp = ");
		builder.Append(NavOverlayKeepsUp.ToString());
		builder.Append(", NavSurfaceDistance = ");
		builder.Append(NavSurfaceDistance.ToString());
		builder.Append(", NavigationMap = ");
		builder.Append((object?)NavigationMap);
		builder.Append(", RaceCountdownSeconds = ");
		builder.Append(RaceCountdownSeconds.ToString());
		builder.Append(", RaceFinish = ");
		builder.Append((object?)RaceFinish);
		builder.Append(", RaceTones = ");
		builder.Append(RaceTones.ToString());
		builder.Append(", Mode = ");
		builder.Append((object?)Mode);
		builder.Append(", RemoteRecordsLocally = ");
		builder.Append(RemoteRecordsLocally.ToString());
		builder.Append(", TrackingHz = ");
		builder.Append(TrackingHz.ToString());
		builder.Append(", RunsRoot = ");
		builder.Append((object?)RunsRoot);
		builder.Append(", CorePairing = ");
		builder.Append((object?)CorePairing);
		builder.Append(", CoreFingerprint = ");
		builder.Append((object?)CoreFingerprint);
		builder.Append(", CoreHost = ");
		builder.Append((object?)CoreHost);
		builder.Append(", CorePort = ");
		builder.Append(CorePort.ToString());
		builder.Append(", OfferRuns = ");
		builder.Append(OfferRuns.ToString());
		builder.Append(", KeepMissDecodes = ");
		builder.Append(KeepMissDecodes.ToString());
		builder.Append(", ObjectContainersCsvPath = ");
		builder.Append((object?)ObjectContainersCsvPath);
		builder.Append(", HudVisible = ");
		builder.Append(HudVisible.ToString());
		builder.Append(", HudOpacity = ");
		builder.Append(HudOpacity.ToString());
		builder.Append(", HudClickThrough = ");
		builder.Append(HudClickThrough.ToString());
		builder.Append(", HudX = ");
		builder.Append(HudX.ToString());
		builder.Append(", HudY = ");
		builder.Append(HudY.ToString());
		builder.Append(", MainWindowPlacement = ");
		builder.Append(MainWindowPlacement);
		builder.Append(", PointsWindowPlacement = ");
		builder.Append(PointsWindowPlacement);
		builder.Append(", CaptureAreaWindowPlacement = ");
		builder.Append(CaptureAreaWindowPlacement);
		builder.Append(", HelpWindowPlacement = ");
		builder.Append(HelpWindowPlacement);
		builder.Append(", BoxesRoot = ");
		builder.Append((object?)BoxesRoot);
		builder.Append(", BoxCaptureFps = ");
		builder.Append(BoxCaptureFps.ToString());
		builder.Append(", BoxCaptureLoose = ");
		builder.Append(BoxCaptureLoose.ToString());
		builder.Append(", BoxPlayRecalibrate = ");
		builder.Append(BoxPlayRecalibrate.ToString());
		builder.Append(", BoxPlayLoop = ");
		builder.Append(BoxPlayLoop.ToString());
		builder.Append(", LastBoxCapture = ");
		builder.Append((object?)LastBoxCapture);
		builder.Append(", StartStopHotkey = ");
		builder.Append((object?)StartStopHotkey);
		builder.Append(", StartStopModifiers = ");
		builder.Append((object?)StartStopModifiers);
		builder.Append(", OcrHotkey = ");
		builder.Append((object?)OcrHotkey);
		builder.Append(", OcrModifiers = ");
		builder.Append((object?)OcrModifiers);
		builder.Append(", HudToggleHotkey = ");
		builder.Append((object?)HudToggleHotkey);
		builder.Append(", HudToggleModifiers = ");
		builder.Append((object?)HudToggleModifiers);
		builder.Append(", MarkHotkey = ");
		builder.Append((object?)MarkHotkey);
		builder.Append(", MarkModifiers = ");
		builder.Append((object?)MarkModifiers);
		builder.Append(", ReadyHotkey = ");
		builder.Append((object?)ReadyHotkey);
		builder.Append(", ReadyModifiers = ");
		builder.Append((object?)ReadyModifiers);
		builder.Append(", AnswerHotkey = ");
		builder.Append((object?)AnswerHotkey);
		builder.Append(", AnswerModifiers = ");
		builder.Append((object?)AnswerModifiers);
		builder.Append(", AttackHotkey = ");
		builder.Append((object?)AttackHotkey);
		builder.Append(", AttackModifiers = ");
		builder.Append((object?)AttackModifiers);
		builder.Append(", RadarHotkey = ");
		builder.Append((object?)RadarHotkey);
		builder.Append(", RadarModifiers = ");
		builder.Append((object?)RadarModifiers);
		builder.Append(", HudScale = ");
		builder.Append(HudScale.ToString());
		builder.Append(", HudShowsPosition = ");
		builder.Append(HudShowsPosition.ToString());
		builder.Append(", HudShowsKeys = ");
		builder.Append(HudShowsKeys.ToString());
		builder.Append(", HomeHost = ");
		builder.Append((object?)HomeHost);
		builder.Append(", HomePort = ");
		builder.Append(HomePort.ToString());
		builder.Append(", HomeFingerprint = ");
		builder.Append((object?)HomeFingerprint);
		builder.Append(", CaptureOffsetX = ");
		builder.Append(CaptureOffsetX.ToString());
		builder.Append(", CaptureOffsetY = ");
		builder.Append(CaptureOffsetY.ToString());
		builder.Append(", CaptureWidth = ");
		builder.Append(CaptureWidth.ToString());
		builder.Append(", CaptureHeight = ");
		builder.Append(CaptureHeight.ToString());
		builder.Append(", CaptureOrientationY = ");
		builder.Append(CaptureOrientationY.ToString());
		builder.Append(", CaptureLocalY = ");
		builder.Append(CaptureLocalY.ToString());
		builder.Append(", CaptureGlobalY = ");
		builder.Append(CaptureGlobalY.ToString());
		builder.Append(", CaptureLineHeight = ");
		builder.Append(CaptureLineHeight.ToString());
		builder.Append(", CaptureScale = ");
		builder.Append(CaptureScale.ToString());
		builder.Append(", CaptureCharPitch = ");
		builder.Append(CaptureCharPitch.ToString());
		builder.Append(", CaptureBaseline = ");
		builder.Append(CaptureBaseline.ToString());
		builder.Append(", CaptureHudFoundOn = ");
		builder.Append((object?)CaptureHudFoundOn);
		builder.Append(", ViewTrails = ");
		builder.Append(ViewTrails.ToString());
		builder.Append(", ViewTrace = ");
		builder.Append(ViewTrace.ToString());
		builder.Append(", ViewTraceSeconds = ");
		builder.Append(ViewTraceSeconds.ToString());
		builder.Append(", ViewLabels = ");
		builder.Append(ViewLabels.ToString());
		builder.Append(", ViewMap = ");
		builder.Append(ViewMap.ToString());
		builder.Append(", ViewGlobal = ");
		builder.Append(ViewGlobal.ToString());
		builder.Append(", ViewSkipMisdecoded = ");
		builder.Append(ViewSkipMisdecoded.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PanelSettingsDto? left, PanelSettingsDto? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PanelSettingsDto? left, PanelSettingsDto? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<PanelView?>.Default.GetHashCode(View__BackingField)) * -1521134295 + EqualityComparer<Uplink.Capture.CaptureMethod?>.Default.GetHashCode(CaptureMethod__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(NavOverlayVisible__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(NavOverlayOpacity__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(NavOverlayKeepsUp__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(NavSurfaceDistance__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(NavigationMap__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(RaceCountdownSeconds__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RaceFinish__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(RaceTones__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Mode__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(RemoteRecordsLocally__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(TrackingHz__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunsRoot__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CorePairing__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CoreFingerprint__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CoreHost__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CorePort__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(OfferRuns__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(KeepMissDecodes__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ObjectContainersCsvPath__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(HudVisible__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(HudOpacity__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(HudClickThrough__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(HudX__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(HudY__BackingField)) * -1521134295 + EqualityComparer<WindowPlacement>.Default.GetHashCode(MainWindowPlacement__BackingField)) * -1521134295 + EqualityComparer<WindowPlacement>.Default.GetHashCode(PointsWindowPlacement__BackingField)) * -1521134295 + EqualityComparer<WindowPlacement>.Default.GetHashCode(CaptureAreaWindowPlacement__BackingField)) * -1521134295 + EqualityComparer<WindowPlacement>.Default.GetHashCode(HelpWindowPlacement__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(BoxesRoot__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(BoxCaptureFps__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(BoxCaptureLoose__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(BoxPlayRecalibrate__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(BoxPlayLoop__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LastBoxCapture__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(StartStopHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(StartStopModifiers__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(OcrHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(OcrModifiers__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(HudToggleHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(HudToggleModifiers__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MarkHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MarkModifiers__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ReadyHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ReadyModifiers__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AnswerHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AnswerModifiers__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AttackHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AttackModifiers__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RadarHotkey__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RadarModifiers__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(HudScale__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(HudShowsPosition__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(HudShowsKeys__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(HomeHost__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(HomePort__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(HomeFingerprint__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureOffsetX__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureOffsetY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureWidth__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureHeight__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureOrientationY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureLocalY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureGlobalY__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureLineHeight__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CaptureScale__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CaptureCharPitch__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CaptureBaseline__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CaptureHudFoundOn__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(ViewTrails__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(ViewTrace__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(ViewTraceSeconds__BackingField)) * -1521134295 + EqualityComparer<LabelMode?>.Default.GetHashCode(ViewLabels__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(ViewMap__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(ViewGlobal__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(ViewSkipMisdecoded__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PanelSettingsDto);
	}

	[CompilerGenerated]
	public bool Equals(PanelSettingsDto? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<PanelView?>.Default.Equals(View__BackingField, other.View__BackingField) && EqualityComparer<Uplink.Capture.CaptureMethod?>.Default.Equals(CaptureMethod__BackingField, other.CaptureMethod__BackingField) && EqualityComparer<bool?>.Default.Equals(NavOverlayVisible__BackingField, other.NavOverlayVisible__BackingField) && EqualityComparer<double?>.Default.Equals(NavOverlayOpacity__BackingField, other.NavOverlayOpacity__BackingField) && EqualityComparer<bool?>.Default.Equals(NavOverlayKeepsUp__BackingField, other.NavOverlayKeepsUp__BackingField) && EqualityComparer<bool?>.Default.Equals(NavSurfaceDistance__BackingField, other.NavSurfaceDistance__BackingField) && EqualityComparer<string>.Default.Equals(NavigationMap__BackingField, other.NavigationMap__BackingField) && EqualityComparer<int?>.Default.Equals(RaceCountdownSeconds__BackingField, other.RaceCountdownSeconds__BackingField) && EqualityComparer<string>.Default.Equals(RaceFinish__BackingField, other.RaceFinish__BackingField) && EqualityComparer<bool?>.Default.Equals(RaceTones__BackingField, other.RaceTones__BackingField) && EqualityComparer<string>.Default.Equals(Mode__BackingField, other.Mode__BackingField) && EqualityComparer<bool?>.Default.Equals(RemoteRecordsLocally__BackingField, other.RemoteRecordsLocally__BackingField) && EqualityComparer<int?>.Default.Equals(TrackingHz__BackingField, other.TrackingHz__BackingField) && EqualityComparer<string>.Default.Equals(RunsRoot__BackingField, other.RunsRoot__BackingField) && EqualityComparer<string>.Default.Equals(CorePairing__BackingField, other.CorePairing__BackingField) && EqualityComparer<string>.Default.Equals(CoreFingerprint__BackingField, other.CoreFingerprint__BackingField) && EqualityComparer<string>.Default.Equals(CoreHost__BackingField, other.CoreHost__BackingField) && EqualityComparer<int?>.Default.Equals(CorePort__BackingField, other.CorePort__BackingField) && EqualityComparer<bool?>.Default.Equals(OfferRuns__BackingField, other.OfferRuns__BackingField) && EqualityComparer<bool?>.Default.Equals(KeepMissDecodes__BackingField, other.KeepMissDecodes__BackingField) && EqualityComparer<string>.Default.Equals(ObjectContainersCsvPath__BackingField, other.ObjectContainersCsvPath__BackingField) && EqualityComparer<bool?>.Default.Equals(HudVisible__BackingField, other.HudVisible__BackingField) && EqualityComparer<double?>.Default.Equals(HudOpacity__BackingField, other.HudOpacity__BackingField) && EqualityComparer<bool?>.Default.Equals(HudClickThrough__BackingField, other.HudClickThrough__BackingField) && EqualityComparer<double?>.Default.Equals(HudX__BackingField, other.HudX__BackingField) && EqualityComparer<double?>.Default.Equals(HudY__BackingField, other.HudY__BackingField) && EqualityComparer<WindowPlacement>.Default.Equals(MainWindowPlacement__BackingField, other.MainWindowPlacement__BackingField) && EqualityComparer<WindowPlacement>.Default.Equals(PointsWindowPlacement__BackingField, other.PointsWindowPlacement__BackingField) && EqualityComparer<WindowPlacement>.Default.Equals(CaptureAreaWindowPlacement__BackingField, other.CaptureAreaWindowPlacement__BackingField) && EqualityComparer<WindowPlacement>.Default.Equals(HelpWindowPlacement__BackingField, other.HelpWindowPlacement__BackingField) && EqualityComparer<string>.Default.Equals(BoxesRoot__BackingField, other.BoxesRoot__BackingField) && EqualityComparer<double?>.Default.Equals(BoxCaptureFps__BackingField, other.BoxCaptureFps__BackingField) && EqualityComparer<bool?>.Default.Equals(BoxCaptureLoose__BackingField, other.BoxCaptureLoose__BackingField) && EqualityComparer<bool?>.Default.Equals(BoxPlayRecalibrate__BackingField, other.BoxPlayRecalibrate__BackingField) && EqualityComparer<bool?>.Default.Equals(BoxPlayLoop__BackingField, other.BoxPlayLoop__BackingField) && EqualityComparer<string>.Default.Equals(LastBoxCapture__BackingField, other.LastBoxCapture__BackingField) && EqualityComparer<string>.Default.Equals(StartStopHotkey__BackingField, other.StartStopHotkey__BackingField) && EqualityComparer<string>.Default.Equals(StartStopModifiers__BackingField, other.StartStopModifiers__BackingField) && EqualityComparer<string>.Default.Equals(OcrHotkey__BackingField, other.OcrHotkey__BackingField) && EqualityComparer<string>.Default.Equals(OcrModifiers__BackingField, other.OcrModifiers__BackingField) && EqualityComparer<string>.Default.Equals(HudToggleHotkey__BackingField, other.HudToggleHotkey__BackingField) && EqualityComparer<string>.Default.Equals(HudToggleModifiers__BackingField, other.HudToggleModifiers__BackingField) && EqualityComparer<string>.Default.Equals(MarkHotkey__BackingField, other.MarkHotkey__BackingField) && EqualityComparer<string>.Default.Equals(MarkModifiers__BackingField, other.MarkModifiers__BackingField) && EqualityComparer<string>.Default.Equals(ReadyHotkey__BackingField, other.ReadyHotkey__BackingField) && EqualityComparer<string>.Default.Equals(ReadyModifiers__BackingField, other.ReadyModifiers__BackingField) && EqualityComparer<string>.Default.Equals(AnswerHotkey__BackingField, other.AnswerHotkey__BackingField) && EqualityComparer<string>.Default.Equals(AnswerModifiers__BackingField, other.AnswerModifiers__BackingField) && EqualityComparer<string>.Default.Equals(AttackHotkey__BackingField, other.AttackHotkey__BackingField) && EqualityComparer<string>.Default.Equals(AttackModifiers__BackingField, other.AttackModifiers__BackingField) && EqualityComparer<string>.Default.Equals(RadarHotkey__BackingField, other.RadarHotkey__BackingField) && EqualityComparer<string>.Default.Equals(RadarModifiers__BackingField, other.RadarModifiers__BackingField) && EqualityComparer<double?>.Default.Equals(HudScale__BackingField, other.HudScale__BackingField) && EqualityComparer<bool?>.Default.Equals(HudShowsPosition__BackingField, other.HudShowsPosition__BackingField) && EqualityComparer<bool?>.Default.Equals(HudShowsKeys__BackingField, other.HudShowsKeys__BackingField) && EqualityComparer<string>.Default.Equals(HomeHost__BackingField, other.HomeHost__BackingField) && EqualityComparer<int?>.Default.Equals(HomePort__BackingField, other.HomePort__BackingField) && EqualityComparer<string>.Default.Equals(HomeFingerprint__BackingField, other.HomeFingerprint__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureOffsetX__BackingField, other.CaptureOffsetX__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureOffsetY__BackingField, other.CaptureOffsetY__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureWidth__BackingField, other.CaptureWidth__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureHeight__BackingField, other.CaptureHeight__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureOrientationY__BackingField, other.CaptureOrientationY__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureLocalY__BackingField, other.CaptureLocalY__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureGlobalY__BackingField, other.CaptureGlobalY__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureLineHeight__BackingField, other.CaptureLineHeight__BackingField) && EqualityComparer<double?>.Default.Equals(CaptureScale__BackingField, other.CaptureScale__BackingField) && EqualityComparer<double?>.Default.Equals(CaptureCharPitch__BackingField, other.CaptureCharPitch__BackingField) && EqualityComparer<int?>.Default.Equals(CaptureBaseline__BackingField, other.CaptureBaseline__BackingField) && EqualityComparer<string>.Default.Equals(CaptureHudFoundOn__BackingField, other.CaptureHudFoundOn__BackingField) && EqualityComparer<bool?>.Default.Equals(ViewTrails__BackingField, other.ViewTrails__BackingField) && EqualityComparer<bool?>.Default.Equals(ViewTrace__BackingField, other.ViewTrace__BackingField) && EqualityComparer<double?>.Default.Equals(ViewTraceSeconds__BackingField, other.ViewTraceSeconds__BackingField) && EqualityComparer<LabelMode?>.Default.Equals(ViewLabels__BackingField, other.ViewLabels__BackingField) && EqualityComparer<bool?>.Default.Equals(ViewMap__BackingField, other.ViewMap__BackingField) && EqualityComparer<bool?>.Default.Equals(ViewGlobal__BackingField, other.ViewGlobal__BackingField))
			{
				return EqualityComparer<bool?>.Default.Equals(ViewSkipMisdecoded__BackingField, other.ViewSkipMisdecoded__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PanelSettingsDto(PanelSettingsDto original)
	{
		View__BackingField = original.View__BackingField;
		CaptureMethod__BackingField = original.CaptureMethod__BackingField;
		NavOverlayVisible__BackingField = original.NavOverlayVisible__BackingField;
		NavOverlayOpacity__BackingField = original.NavOverlayOpacity__BackingField;
		NavOverlayKeepsUp__BackingField = original.NavOverlayKeepsUp__BackingField;
		NavSurfaceDistance__BackingField = original.NavSurfaceDistance__BackingField;
		NavigationMap__BackingField = original.NavigationMap__BackingField;
		RaceCountdownSeconds__BackingField = original.RaceCountdownSeconds__BackingField;
		RaceFinish__BackingField = original.RaceFinish__BackingField;
		RaceTones__BackingField = original.RaceTones__BackingField;
		Mode__BackingField = original.Mode__BackingField;
		RemoteRecordsLocally__BackingField = original.RemoteRecordsLocally__BackingField;
		TrackingHz__BackingField = original.TrackingHz__BackingField;
		RunsRoot__BackingField = original.RunsRoot__BackingField;
		CorePairing__BackingField = original.CorePairing__BackingField;
		CoreFingerprint__BackingField = original.CoreFingerprint__BackingField;
		CoreHost__BackingField = original.CoreHost__BackingField;
		CorePort__BackingField = original.CorePort__BackingField;
		OfferRuns__BackingField = original.OfferRuns__BackingField;
		KeepMissDecodes__BackingField = original.KeepMissDecodes__BackingField;
		ObjectContainersCsvPath__BackingField = original.ObjectContainersCsvPath__BackingField;
		HudVisible__BackingField = original.HudVisible__BackingField;
		HudOpacity__BackingField = original.HudOpacity__BackingField;
		HudClickThrough__BackingField = original.HudClickThrough__BackingField;
		HudX__BackingField = original.HudX__BackingField;
		HudY__BackingField = original.HudY__BackingField;
		MainWindowPlacement__BackingField = original.MainWindowPlacement__BackingField;
		PointsWindowPlacement__BackingField = original.PointsWindowPlacement__BackingField;
		CaptureAreaWindowPlacement__BackingField = original.CaptureAreaWindowPlacement__BackingField;
		HelpWindowPlacement__BackingField = original.HelpWindowPlacement__BackingField;
		BoxesRoot__BackingField = original.BoxesRoot__BackingField;
		BoxCaptureFps__BackingField = original.BoxCaptureFps__BackingField;
		BoxCaptureLoose__BackingField = original.BoxCaptureLoose__BackingField;
		BoxPlayRecalibrate__BackingField = original.BoxPlayRecalibrate__BackingField;
		BoxPlayLoop__BackingField = original.BoxPlayLoop__BackingField;
		LastBoxCapture__BackingField = original.LastBoxCapture__BackingField;
		StartStopHotkey__BackingField = original.StartStopHotkey__BackingField;
		StartStopModifiers__BackingField = original.StartStopModifiers__BackingField;
		OcrHotkey__BackingField = original.OcrHotkey__BackingField;
		OcrModifiers__BackingField = original.OcrModifiers__BackingField;
		HudToggleHotkey__BackingField = original.HudToggleHotkey__BackingField;
		HudToggleModifiers__BackingField = original.HudToggleModifiers__BackingField;
		MarkHotkey__BackingField = original.MarkHotkey__BackingField;
		MarkModifiers__BackingField = original.MarkModifiers__BackingField;
		ReadyHotkey__BackingField = original.ReadyHotkey__BackingField;
		ReadyModifiers__BackingField = original.ReadyModifiers__BackingField;
		AnswerHotkey__BackingField = original.AnswerHotkey__BackingField;
		AnswerModifiers__BackingField = original.AnswerModifiers__BackingField;
		AttackHotkey__BackingField = original.AttackHotkey__BackingField;
		AttackModifiers__BackingField = original.AttackModifiers__BackingField;
		RadarHotkey__BackingField = original.RadarHotkey__BackingField;
		RadarModifiers__BackingField = original.RadarModifiers__BackingField;
		HudScale__BackingField = original.HudScale__BackingField;
		HudShowsPosition__BackingField = original.HudShowsPosition__BackingField;
		HudShowsKeys__BackingField = original.HudShowsKeys__BackingField;
		HomeHost__BackingField = original.HomeHost__BackingField;
		HomePort__BackingField = original.HomePort__BackingField;
		HomeFingerprint__BackingField = original.HomeFingerprint__BackingField;
		CaptureOffsetX__BackingField = original.CaptureOffsetX__BackingField;
		CaptureOffsetY__BackingField = original.CaptureOffsetY__BackingField;
		CaptureWidth__BackingField = original.CaptureWidth__BackingField;
		CaptureHeight__BackingField = original.CaptureHeight__BackingField;
		CaptureOrientationY__BackingField = original.CaptureOrientationY__BackingField;
		CaptureLocalY__BackingField = original.CaptureLocalY__BackingField;
		CaptureGlobalY__BackingField = original.CaptureGlobalY__BackingField;
		CaptureLineHeight__BackingField = original.CaptureLineHeight__BackingField;
		CaptureScale__BackingField = original.CaptureScale__BackingField;
		CaptureCharPitch__BackingField = original.CaptureCharPitch__BackingField;
		CaptureBaseline__BackingField = original.CaptureBaseline__BackingField;
		CaptureHudFoundOn__BackingField = original.CaptureHudFoundOn__BackingField;
		ViewTrails__BackingField = original.ViewTrails__BackingField;
		ViewTrace__BackingField = original.ViewTrace__BackingField;
		ViewTraceSeconds__BackingField = original.ViewTraceSeconds__BackingField;
		ViewLabels__BackingField = original.ViewLabels__BackingField;
		ViewMap__BackingField = original.ViewMap__BackingField;
		ViewGlobal__BackingField = original.ViewGlobal__BackingField;
		ViewSkipMisdecoded__BackingField = original.ViewSkipMisdecoded__BackingField;
	}

	public PanelSettingsDto()
	{
	}
}
