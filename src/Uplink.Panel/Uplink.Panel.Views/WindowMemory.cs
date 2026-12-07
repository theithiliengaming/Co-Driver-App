using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public static class WindowMemory
{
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
