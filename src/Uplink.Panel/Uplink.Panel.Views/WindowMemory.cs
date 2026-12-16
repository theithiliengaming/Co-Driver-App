using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public static class WindowMemory
{
	/// <summary>
	/// Keeps a window inside the screen it opens on: never wider or taller than the work area (its minimum size gives way on a small
	/// screen), and moved back inside if it would hang off an edge, so no button ends up past the window's or the screen's boundary.
	/// </summary>
	public static void FitToScreen(Window window)
	{
		window.Opened += (object? _, EventArgs _) =>
		{
			if ((window.Screens.ScreenFromWindow(window) ?? window.Screens.Primary) is not { } screen) return;
			double scale = screen.Scaling > 0 ? screen.Scaling : 1.0;
			PixelRect area = screen.WorkingArea;
			double maxW = area.Width / scale, maxH = area.Height / scale;
			if (window.MinWidth > maxW) window.MinWidth = Math.Max(0.0, maxW - 16.0);
			if (window.MinHeight > maxH) window.MinHeight = Math.Max(0.0, maxH - 16.0);
			if (window.WindowState != WindowState.Normal) return;
			if (!double.IsNaN(window.Width) && window.Width > maxW) window.Width = maxW;
			if (!double.IsNaN(window.Height) && window.Height > maxH) window.Height = maxH;
			double w = double.IsNaN(window.Width) ? window.Bounds.Width : window.Width;
			double h = double.IsNaN(window.Height) ? window.Bounds.Height : window.Height;
			PixelPoint at = window.Position;
			int x = Math.Clamp(at.X, area.X, Math.Max(area.X, area.Right - (int)(w * scale)));
			int y = Math.Clamp(at.Y, area.Y, Math.Max(area.Y, area.Bottom - (int)(h * scale)));
			if (x != at.X || y != at.Y) window.Position = new PixelPoint(x, y);
		};
	}

	public static void Track(Window window, ShellViewModel shell, RememberedWindow which)
	{
		Restore(window, shell.PlacementOf(which));
		window.Closing += (object? _, WindowClosingEventArgs _) =>
		{
			shell.RememberWindow(which, Take(window, shell.PlacementOf(which)));
		};
	}

	public static void Restore(Window window, WindowPlacement? saved)
	{
		if ((object)saved == null)
		{
			return;
		}
		List<WindowPlacement.Area> list = window.Screens.All.Select((Screen s) => new WindowPlacement.Area(s.WorkingArea.X, s.WorkingArea.Y, s.WorkingArea.Width, s.WorkingArea.Height)).ToList();
		if (list.Count <= 0 || saved.IsReachableOn(list))
		{
			window.WindowStartupLocation = WindowStartupLocation.Manual;
			window.Position = new PixelPoint(saved.X, saved.Y);
			double? width = saved.Width;
			if (width.HasValue)
			{
				double valueOrDefault = width.GetValueOrDefault();
				window.Width = valueOrDefault;
			}
			width = saved.Height;
			if (width.HasValue)
			{
				double valueOrDefault2 = width.GetValueOrDefault();
				window.Height = valueOrDefault2;
			}
			if (saved.Maximized)
			{
				window.WindowState = WindowState.Maximized;
			}
		}
	}

	public static WindowPlacement Take(Window window, WindowPlacement? previous)
	{
		if (window.WindowState == WindowState.Minimized)
		{
			return previous ?? new WindowPlacement(window.Position.X, window.Position.Y);
		}
		WindowState windowState = window.WindowState;
		if ((uint)(windowState - 2) <= 1u)
		{
			WindowPlacement? obj = previous ?? new WindowPlacement(window.Position.X, window.Position.Y);
			return obj with
			{
				Maximized = true
			};
		}
		bool flag = window.CanResize && window.SizeToContent == SizeToContent.Manual;
		return new WindowPlacement(window.Position.X, window.Position.Y, flag ? new double?(window.ClientSize.Width) : ((double?)null), flag ? new double?(window.ClientSize.Height) : ((double?)null));
	}
}
