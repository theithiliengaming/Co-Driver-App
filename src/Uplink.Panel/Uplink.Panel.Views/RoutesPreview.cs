using System;
using System.IO;
using Avalonia.Controls;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// `Uplink.Panel.exe --routes-preview` opens My Routes on a made-up Daymar route in a temporary folder,
/// so the window can be looked at (and screenshotted in CI) without the game. Real routes are untouched.
/// </summary>
public static class RoutesPreview
{
	public static void Show(Window? owner)
	{
		string folder = Path.Combine(Path.GetTempPath(), "uplink-routes-preview");
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}
		RouteStore store = new RouteStore(folder);
		store.Load();
		MapDefinition track = null;
		string mapFile = Path.Combine(AppContext.BaseDirectory, "maps", "daymar", "map.json");
		if (File.Exists(mapFile) && MapFile.TryRead(mapFile, out MapDefinition map, out string _))
		{
			track = map;
		}
		RouteLayer layer = new RouteLayer
		{
			Name = "My Daymar line",
			ForMapId = track?.Id,
			ForMapName = track?.Name ?? "Daymar",
			Container = track?.Frame.Container ?? "OOC_Stanton_2b_Daymar"
		};
		(string Name, string Icon, string Colour, bool Shown, string Note)[] points = new (string, string, string, bool, string)[7]
		{
			("Leave Shubin north", "waypoint", "#7FE3FF", true, ""),
			("Rock garden", "rocks", "#FFB020", true, "stay left of the big boulder"),
			("Blind crest", "jump", "#FF8A3D", true, ""),
			("Drop into canyon", "cliff", "#FF4D4D", true, "brake before the lip"),
			("Steep climb out", "steep", "#FFE45C", true, ""),
			("Hard left at the ridge", "left", "#5BE37D", true, ""),
			("Old line (unused)", "flag", "#A97BFF", false, "")
		};
		for (int i = 0; i < points.Length; i++)
		{
			layer.Points.Add(new RoutePoint
			{
				Id = "p" + (i + 1),
				Name = points[i].Name,
				Icon = points[i].Icon,
				Colour = points[i].Colour,
				Shown = points[i].Shown,
				Note = points[i].Note,
				X = 200.0 + i,
				Y = -105.0 - i,
				Z = 190.0 - i,
				MarkedUtc = DateTime.UtcNow
			});
		}
		store.Save(layer, out string _);
		store.SetActive(layer.Id);
		RoutesWindow window = new RoutesWindow(new RoutesViewModel(store, () => track, () => null, (string _) =>
		{
		}));
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
	}
}
