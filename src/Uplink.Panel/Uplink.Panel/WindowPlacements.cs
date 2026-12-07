namespace Uplink.Panel;

public static class WindowPlacements
{
	public static WindowPlacement? Of(this PanelSettings settings, RememberedWindow which)
	{
		return which switch
		{
			RememberedWindow.Main => settings.MainWindowPlacement, 
			RememberedWindow.Points => settings.PointsWindowPlacement, 
			RememberedWindow.CaptureArea => settings.CaptureAreaWindowPlacement, 
			RememberedWindow.Help => settings.HelpWindowPlacement, 
			_ => null, 
		};
	}

	public static PanelSettings With(this PanelSettings settings, RememberedWindow which, WindowPlacement placement)
	{
		return which switch
		{
			RememberedWindow.Main => settings with
			{
				MainWindowPlacement = placement
			}, 
			RememberedWindow.Points => settings with
			{
				PointsWindowPlacement = placement
			}, 
			RememberedWindow.CaptureArea => settings with
			{
				CaptureAreaWindowPlacement = placement
			}, 
			RememberedWindow.Help => settings with
			{
				HelpWindowPlacement = placement
			}, 
			_ => settings, 
		};
	}
}
