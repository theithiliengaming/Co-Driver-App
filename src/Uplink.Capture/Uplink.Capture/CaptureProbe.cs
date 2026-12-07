using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Uplink.Contracts;
using Uplink.Ocr;

namespace Uplink.Capture;

public sealed class CaptureProbe
{
	private readonly string _windowTitle;

	private readonly string _processName;

	private readonly string _assetDirectory;

	public Func<CaptureMethod>? Method { get; init; }

	private CaptureMethod MethodNow => Method?.Invoke() ?? CaptureMethod.Gdi;

	public CaptureProbe(string windowTitle = "Star Citizen", string processName = "StarCitizen", string? assetDirectory = null)
	{
		_windowTitle = windowTitle;
		_processName = processName;
		_assetDirectory = assetDirectory ?? Path.Combine(AppContext.BaseDirectory, "Assets");
	}

	public (bool Found, int X, int Y, int Width, int Height, string BoxKey, string Description) Window()
	{
		GameWindowState gameWindowState = new GameWindow(_windowTitle, _processName).Resolve();
		if (!gameWindowState.Found)
		{
			return (Found: false, X: 0, Y: 0, Width: 0, Height: 0, BoxKey: "", Description: $"not found - looking for a window titled \"{_windowTitle}\" or a process \"{_processName}\"");
		}
		return (Found: true, X: gameWindowState.X, Y: gameWindowState.Y, Width: gameWindowState.Width, Height: gameWindowState.Height, BoxKey: gameWindowState.BoxKey, Description: gameWindowState.Description);
	}

	public ProbeFrame Grab(HudLayout layout, int calibrationFrames = 6)
	{
		GameWindow gameWindow = new GameWindow(_windowTitle, _processName);
		GameWindowState gameWindowState = gameWindow.Resolve();
		if (!gameWindowState.Found)
		{
			return Failed("the game window was not found - is Star Citizen running?");
		}
		ResolvedArea resolvedArea = CaptureArea.Resolve(layout, gameWindowState.X, gameWindowState.Y, gameWindowState.Width, gameWindowState.Height);
		if (!resolvedArea.Ok)
		{
			return Failed(resolvedArea.Problem);
		}
		bool flag = calibrationFrames > 0 && MethodNow == CaptureMethod.Gdi;
		nint previous = 0;
		if (flag)
		{
			HudCorner.MakeVisible(gameWindow, out previous);
		}
		try
		{
			return GrabVisible(gameWindow, layout, calibrationFrames);
		}
		finally
		{
			if (flag)
			{
				GameWindow.GiveForegroundBack(previous);
			}
		}
	}

	private ProbeFrame GrabVisible(GameWindow window, HudLayout layout, int calibrationFrames)
	{
		string note;
		using IRoiCapture roiCapture = RoiCaptures.Create(MethodNow, window, layout, out note);
		CaptureResult captureResult = roiCapture.Capture(out var bgra);
		if (!captureResult.Ok)
		{
			return Failed(captureResult.Failure ?? "the capture failed");
		}
		byte[] bgra2 = bgra.ToArray();
		if (calibrationFrames <= 0)
		{
			return new ProbeFrame(bgra2, layout.Width, layout.Height, null, null, new Dictionary<HudLine, string>());
		}
		GlyphAtlas atlas = HudAtlases.LoadFrom(_assetDirectory).ForLayout(layout);
		HudLayout layout2 = layout.Clone();
		Calibration.Run(roiCapture, atlas, layout2, calibrationFrames, out string report);
		Dictionary<HudLine, string> dictionary = new Dictionary<HudLine, string>();
		HudFrameDecoder hudFrameDecoder = new HudFrameDecoder(atlas, layout2);
		CaptureResult captureResult2 = roiCapture.Capture(out var bgra3);
		if (captureResult2.Ok)
		{
			PositionSample positionSample = hudFrameDecoder.Decode(bgra3, captureResult2.Stride, DateTime.UtcNow, out var _);
			dictionary[HudLine.Global] = Describe(positionSample.Global);
			dictionary[HudLine.Local] = Describe(positionSample.Local);
			string value;
			if (positionSample.Pitch.HasValue || positionSample.Yaw.HasValue || positionSample.Roll.HasValue)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
				handler.AppendFormatted(positionSample.Pitch, 4, "0");
				handler.AppendLiteral(" ");
				handler.AppendFormatted(positionSample.Yaw, 4, "0");
				handler.AppendLiteral(" ");
				handler.AppendFormatted(positionSample.Roll, 4, "0");
				value = string.Create(invariantCulture, ref handler);
			}
			else
			{
				value = "";
			}
			dictionary[HudLine.Orientation] = value;
			bgra2 = bgra3.ToArray();
		}
		return new ProbeFrame(bgra2, layout.Width, layout.Height, null, report, dictionary);
	}

	public GameSessionEnvironment.HudScaleDecision FindHud(HudLayout configured, out HudCornerLook look)
	{
		HudAtlases atlases = HudAtlases.LoadFrom(_assetDirectory);
		GameWindow window = new GameWindow(_windowTitle, _processName);
		CaptureMethod methodNow = MethodNow;
		nint previous = 0;
		if (methodNow == CaptureMethod.Gdi)
		{
			HudCorner.MakeVisible(window, out previous);
		}
		try
		{
			look = HudCorner.Look(window, atlases, null, methodNow);
		}
		finally
		{
			if (methodNow == CaptureMethod.Gdi)
			{
				GameWindow.GiveForegroundBack(previous);
			}
		}
		return GameSessionEnvironment.Decide(look.Result, look.Problem, configured, atlases, look.RegionLeft, look.WindowWidth, look.WindowHeight, keepTunedBox: false, look.GameHeight);
	}

	private static string Describe(Vec3? v)
	{
		if (v.HasValue)
		{
			Vec3 valueOrDefault = v.GetValueOrDefault();
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
			handler.AppendFormatted(valueOrDefault.X, "0.00000");
			handler.AppendLiteral(" ");
			handler.AppendFormatted(valueOrDefault.Y, "0.00000");
			handler.AppendLiteral(" ");
			handler.AppendFormatted(valueOrDefault.Z, "0.00000");
			return string.Create(invariantCulture, ref handler);
		}
		return "";
	}

	private static ProbeFrame Failed(string problem)
	{
		return new ProbeFrame(Array.Empty<byte>(), 0, 0, problem, null, new Dictionary<HudLine, string>());
	}
}
