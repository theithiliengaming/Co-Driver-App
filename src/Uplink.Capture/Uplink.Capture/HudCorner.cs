using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using Uplink.Ocr;

namespace Uplink.Capture;

public static class HudCorner
{
	public static HudCornerLook Look(GameWindow window, HudAtlases atlases, Action<string>? progress = null, CaptureMethod method = CaptureMethod.Gdi)
	{
		GameWindowState state = window.Resolve();
		if (!state.Found)
		{
			return new HudCornerLook(null, "the game window was not found - is Star Citizen running?", 0, 0, 0);
		}
		HudLayout hudLayout = Corner(state);
		int width = hudLayout.Width;
		int height = hudLayout.Height;
		HudDetectionResult hudDetectionResult = null;
		string problem = null;
		string note;
		using (IRoiCapture roiCapture = RoiCaptures.Create(method, window, hudLayout, out note))
		{
			if (note != null)
			{
				progress?.Invoke(note);
			}
			for (int i = 0; i < 3; i++)
			{
				if ((object)hudDetectionResult != null && hudDetectionResult.Found)
				{
					break;
				}
				if (i > 0)
				{
					Thread.Sleep(150);
				}
				CaptureResult captureResult = roiCapture.Capture(out var bgra);
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				if (!captureResult.Ok)
				{
					problem = captureResult.Failure;
					progress?.Invoke($"grab {i + 1} of 3 failed: {captureResult.Failure}");
					continue;
				}
				if (progress != null)
				{
					IFormatProvider provider = invariantCulture;
					DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(51, 4, provider);
					handler.AppendLiteral("corner ");
					handler.AppendFormatted(width);
					handler.AppendLiteral("x");
					handler.AppendFormatted(height);
					handler.AppendLiteral(" grabbed at ");
					handler.AppendFormatted(DateTime.Now, "HH:mm:ss.fff");
					handler.AppendLiteral(" (try ");
					handler.AppendFormatted(i + 1);
					handler.AppendLiteral(" of 3), finding the scale");
					progress(string.Create(provider, ref handler));
				}
				hudDetectionResult = HudScaleDetector.Detect(LineImage.LumaFromBgra(bgra, captureResult.Stride, 0, 0, width, height), width, height, atlases.Renderings);
				progress?.Invoke(hudDetectionResult.Found ? $"found at scale {hudDetectionResult.Detection.Scale.ToString("0.###", invariantCulture)} ({hudDetectionResult.Decodes} decodes)" : $"not found on try {i + 1}: {hudDetectionResult.Explanation}");
			}
		}
		return new HudCornerLook(hudDetectionResult, problem, state.Width - width, state.Width, state.Height, state.BoxKey, (state.ClientHeight > 0) ? state.ClientHeight : state.Height);
	}

	public static HudLayout Corner(GameWindowState state)
	{
		double num = Math.Max(1.0, (double)state.Height / 1440.0);
		int num2 = Math.Min(state.Width, (int)Math.Ceiling(700.0 * num) + 100);
		int height = Math.Min(state.Height, (int)Math.Ceiling(160.0 * num) + 60);
		return new HudLayout
		{
			OffsetX = -num2,
			OffsetY = 0,
			Width = num2,
			Height = height
		};
	}

	public static string? MakeVisible(GameWindow window, out nint previous)
	{
		window.BringToFront(out previous);
		GameWindowState state = window.Resolve();
		if (!state.Found)
		{
			return null;
		}
		HudLayout hudLayout = Corner(state);
		ResolvedArea resolvedArea = CaptureArea.Resolve(hudLayout, state.X, state.Y, state.Width, state.Height);
		if (!resolvedArea.Ok)
		{
			return null;
		}
		return window.CoveredBy(resolvedArea.X, resolvedArea.Y, hudLayout.Width, hudLayout.Height);
	}
}
