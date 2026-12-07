using System;
using Uplink.Capture;
using Uplink.Ocr;
using Uplink.Protocol;
using Uplink.ViewHost;

namespace Uplink.Panel;

public sealed record PanelSettings
{
	public PanelView View { get; init; }

	public CaptureMethod CaptureMethod { get; init; }

	public bool NavOverlayVisible { get; init; } = true;

	public double NavOverlayOpacity { get; init; } = 0.85;

	public bool NavOverlayKeepsUp { get; init; }

	public bool NavSurfaceDistance { get; init; }

	public string NavigationMap { get; init; } = "";

	public int RaceCountdownSeconds { get; init; } = 10;

	public string RaceFinish { get; init; } = "";

	public bool RaceTones { get; init; } = true;

	public PanelMode Mode { get; init; } = PanelMode.Race;

	public bool RemoteRecordsLocally { get; init; } = true;

	public int TrackingHz { get; init; } = 30;

	public string RunsRoot { get; init; } = "";

	public string ObjectContainersCsvPath { get; init; } = "";

	public bool HudVisible { get; init; }

	public double HudOpacity { get; init; } = 0.92;

	public bool HudClickThrough { get; init; } = true;

	public double HudX { get; init; } = 48.0;

	public double HudY { get; init; } = 48.0;

	public WindowPlacement? MainWindowPlacement { get; init; }

	public WindowPlacement? PointsWindowPlacement { get; init; }

	public WindowPlacement? CaptureAreaWindowPlacement { get; init; }

	public WindowPlacement? HelpWindowPlacement { get; init; }

	public string CorePairing { get; init; } = "";

	public string CoreFingerprint { get; init; } = DefaultCore.Fingerprint;

	public string CoreHost { get; init; } = DefaultCore.HostOrLoopback;

	public int CorePort { get; init; } = DefaultCore.Port;

	public bool OfferRuns { get; init; } = true;

	public bool KeepMissDecodes { get; init; }

	public int CaptureOffsetX { get; init; } = -540;

	public int CaptureOffsetY { get; init; }

	public int CaptureWidth { get; init; } = 535;

	public int CaptureHeight { get; init; } = 84;

	public int CaptureOrientationY { get; init; } = 4;

	public int CaptureLocalY { get; init; } = 31;

	public int CaptureGlobalY { get; init; } = 56;

	public int CaptureLineHeight { get; init; } = 14;

	public double CaptureScale { get; init; } = 1.0;

	public double CaptureCharPitch { get; init; } = 7.5;

	public int CaptureBaseline { get; init; }

	public string CaptureHudFoundOn { get; init; } = "";

	public string BoxesRoot { get; init; } = "";

	public double BoxCaptureFps { get; init; } = 10.0;

	public bool BoxCaptureLoose { get; init; }

	public bool BoxPlayRecalibrate { get; init; }

	public bool BoxPlayLoop { get; init; }

	public string LastBoxCapture { get; init; } = "";

	public string StartStopHotkey { get; init; } = "F9";

	public string StartStopModifiers { get; init; } = "Control";

	public string OcrHotkey { get; init; } = "";

	public string OcrModifiers { get; init; } = "";

	public string HudToggleHotkey { get; init; } = "F10";

	public string HudToggleModifiers { get; init; } = "Control";

	public string MarkHotkey { get; init; } = "F8";

	public string MarkModifiers { get; init; } = "Control";

	public string ReadyHotkey { get; init; } = "F6";

	public string ReadyModifiers { get; init; } = "Control";

	public string AnswerHotkey { get; init; } = "F7";

	public string AnswerModifiers { get; init; } = "Control";

	public string AttackHotkey { get; init; } = "F4";

	public string AttackModifiers { get; init; } = "Control";

	public string RadarHotkey { get; init; } = "F5";

	public string RadarModifiers { get; init; } = "Control";

	public double HudScale { get; init; } = 1.0;

	public bool HudShowsPosition { get; init; } = true;

	public bool HudShowsKeys { get; init; } = true;

	public string HomeHost { get; init; } = "";

	public int HomePort { get; init; }

	public string HomeFingerprint { get; init; } = "";

	public bool ViewTrails { get; init; } = true;

	public bool ViewTrace { get; init; } = true;

	public double ViewTraceSeconds { get; init; } = 8.0;

	public LabelMode ViewLabels { get; init; } = LabelMode.NameAndSpeed;

	public bool ViewMap { get; init; } = true;

	public bool ViewGlobal { get; init; }

	public bool ViewSkipMisdecoded { get; init; } = true;

	private bool SaneScale
	{
		get
		{
			double captureScale = CaptureScale;
			if (captureScale >= 1.0 && captureScale <= 4.0)
			{
				captureScale = CaptureCharPitch;
				if (captureScale >= 7.0)
				{
					return captureScale <= 30.0;
				}
				return false;
			}
			return false;
		}
	}

	public HudLayout ToLayout()
	{
		return new HudLayout
		{
			OffsetX = CaptureOffsetX,
			OffsetY = CaptureOffsetY,
			Width = CaptureWidth,
			Height = CaptureHeight,
			OrientationY = CaptureOrientationY,
			LocalY = CaptureLocalY,
			GlobalY = CaptureGlobalY,
			LineHeight = CaptureLineHeight
		}.WithScale(CaptureScale, CaptureCharPitch, CaptureBaseline);
	}

	public PanelSettings WithLayout(HudLayout layout)
	{
		return this with
		{
			CaptureOffsetX = layout.OffsetX,
			CaptureOffsetY = layout.OffsetY,
			CaptureWidth = layout.Width,
			CaptureHeight = layout.Height,
			CaptureOrientationY = layout.OrientationY,
			CaptureLocalY = layout.LocalY,
			CaptureGlobalY = layout.GlobalY,
			CaptureLineHeight = layout.LineHeight,
			CaptureScale = layout.Scale,
			CaptureCharPitch = layout.CharPitch,
			CaptureBaseline = ((!HudAtlases.IsReferencePitch(layout.CharPitch)) ? layout.OrientationBaseline : 0)
		};
	}

	public PanelSettings WithHudFound(HudFound found)
	{
		return WithLayout(found.Layout) with
		{
			CaptureHudFoundOn = found.WindowSize
		};
	}

	public ViewSettings ToViewSettings()
	{
		return new ViewSettings
		{
			ShowTrails = ViewTrails,
			ShowTrace = ViewTrace,
			TraceSeconds = ViewTraceSeconds,
			Labels = ViewLabels,
			ShowMap = ViewMap,
			Set = (ViewGlobal ? CoordinateSet.Global : CoordinateSet.Local),
			SkipMisdecoded = ViewSkipMisdecoded
		};
	}

	public PanelSettings WithView(ViewSettings view)
	{
		return this with
		{
			ViewTrails = view.ShowTrails,
			ViewTrace = view.ShowTrace,
			ViewTraceSeconds = view.TraceSeconds,
			ViewLabels = view.Labels,
			ViewMap = view.ShowMap,
			ViewGlobal = (view.Set == CoordinateSet.Global),
			ViewSkipMisdecoded = view.SkipMisdecoded
		};
	}

	public PanelSettings Clamp()
	{
		PanelSettings panelSettings = this with { };
		int trackingHz = TrackingHz;
		var __panelSettings_TrackingHz = ((trackingHz >= 5 && trackingHz <= 120) ? TrackingHz : 30);
		double hudOpacity = HudOpacity;
		var __panelSettings_HudOpacity = ((hudOpacity >= 0.05 && hudOpacity <= 1.0) ? HudOpacity : 0.92);
		hudOpacity = HudScale;
		var __panelSettings_HudScale = ((hudOpacity >= 0.8 && hudOpacity <= 1.6) ? HudScale : 1.0);
		hudOpacity = NavOverlayOpacity;
		var __panelSettings_NavOverlayOpacity = ((hudOpacity >= 0.05 && hudOpacity <= 1.0) ? NavOverlayOpacity : 0.85);
		trackingHz = RaceCountdownSeconds;
		var __panelSettings_RaceCountdownSeconds = ((trackingHz >= 0 && trackingHz <= 60) ? RaceCountdownSeconds : 10);
		var __panelSettings_Mode = ((!Enum.IsDefined(Mode)) ? PanelMode.Race : Mode);
		var __panelSettings_CaptureMethod = (Enum.IsDefined(CaptureMethod) ? CaptureMethod : CaptureMethod.Wgc);
		var __panelSettings_StartStopHotkey = (string.IsNullOrWhiteSpace(StartStopHotkey) ? "F9" : StartStopHotkey);
		var __panelSettings_HudToggleHotkey = (string.IsNullOrWhiteSpace(HudToggleHotkey) ? "F10" : HudToggleHotkey);
		var __panelSettings_CoreHost = (string.IsNullOrWhiteSpace(CoreHost) ? "127.0.0.1" : CoreHost.Trim());
		trackingHz = CorePort;
		var __panelSettings_CorePort = ((trackingHz > 0 && trackingHz < 65536) ? CorePort : 1883);
		hudOpacity = BoxCaptureFps;
		var __panelSettings_BoxCaptureFps = ((hudOpacity > 0.0 && hudOpacity <= 120.0) ? BoxCaptureFps : 10.0);
		hudOpacity = ViewTraceSeconds;
		var __panelSettings_ViewTraceSeconds = ((hudOpacity >= 1.0 && hudOpacity <= 120.0) ? ViewTraceSeconds : 8.0);
		var __panelSettings_ViewLabels = (Enum.IsDefined(ViewLabels) ? ViewLabels : LabelMode.NameAndSpeed);
		var __panelSettings_CaptureScale = (SaneScale ? CaptureScale : 1.0);
		var __panelSettings_CaptureCharPitch = (SaneScale ? CaptureCharPitch : 7.5);
		panelSettings = panelSettings with { TrackingHz = __panelSettings_TrackingHz, HudOpacity = __panelSettings_HudOpacity, HudScale = __panelSettings_HudScale, NavOverlayOpacity = __panelSettings_NavOverlayOpacity, RaceCountdownSeconds = __panelSettings_RaceCountdownSeconds, Mode = __panelSettings_Mode, CaptureMethod = __panelSettings_CaptureMethod, StartStopHotkey = __panelSettings_StartStopHotkey, HudToggleHotkey = __panelSettings_HudToggleHotkey, CoreHost = __panelSettings_CoreHost, CorePort = __panelSettings_CorePort, BoxCaptureFps = __panelSettings_BoxCaptureFps, ViewTraceSeconds = __panelSettings_ViewTraceSeconds, ViewLabels = __panelSettings_ViewLabels, CaptureScale = __panelSettings_CaptureScale, CaptureCharPitch = __panelSettings_CaptureCharPitch };
		return panelSettings;
	}
}
