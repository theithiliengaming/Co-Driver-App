using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Editing;
using Uplink.Navigation.Flight;

namespace Uplink.Panel.Views;

/// <summary>
/// Flight Course's and 3D (Terrain)'s side of the shared map toolbar (v2.1): the shared commands these views have run their
/// tools - gates, ceiling and floor, save and files, the view - and the rest are greyed out. Each view's own tools (capture,
/// ground map, CAD exports, Test the Route...) follow as extra groups.
/// </summary>
public sealed partial class FlightCourseView : IMapCommandHost
{
	private MapToolbar? _bar;

	bool IMapCommandHost.Can(string id)
	{
		bool course = _course != null;
		if (_groundOnly)
			return id switch
			{
				"import" or "fit" or "toggle3d" or "names" or "esc" => true,
				"export" or "exportas" or "markhere" => _survey,
				_ => false
			};
		return id switch
		{
			"load" or "import" or "fit" or "toggle3d" or "names" or "esc" => true,
			"save" or "saveas" or "export" or "exportas" or "planegate" or "spheregate" or "ceiling" or "floor" or "markhere" => course,
			"profile" => course && _course!.Gates.Count >= 2,
			_ => false
		};
	}

	private static readonly HashSet<string> TerrainCommands = new(StringComparer.Ordinal) { "import", "export", "exportas", "markhere", "fit", "toggle3d", "names", "esc" };
	private static readonly HashSet<string> CourseCommands = new(StringComparer.Ordinal)
		{ "load", "save", "saveas", "import", "export", "exportas", "planegate", "spheregate", "ceiling", "floor", "markhere", "profile", "fit", "toggle3d", "names", "esc" };

	/// <summary>Only the commands these views have are shown (owner: don't show what can't be used).</summary>
	bool IMapCommandHost.Supports(string id) => (_groundOnly ? TerrainCommands : CourseCommands).Contains(id);

	bool IMapCommandHost.IsOn(string id) => id == "names" && GroundMapSettings.Current.ShowNames;

	void IMapCommandHost.Run(string id)
	{
		if (_groundOnly)
		{
			switch (id)
			{
				case "import": _ = _terrain.ImportCaptureAsync(); break;
				case "export": _ = _terrain.ExportGroundAsync(); break;
				case "exportas": _ = _terrain.ExportAnyAsync(); break;
				case "markhere": _terrain.MarkMyLocation(); break;
				case "fit": _view.ResetCamera(); break;
				case "toggle3d": AppNavigator.Go("maps", "routemap"); break;
				case "names": ToggleNames(); break;
				case "esc": Say(""); break;
			}
			return;
		}
		var c = _course;
		switch (id)
		{
			case "load": _pick.IsDropDownOpen = true; break;
			case "save": if (c != null) { Save(); if (_path != null) Say("Saved as " + System.IO.Path.GetFileName(_path) + " in your flight courses folder (Settings ▸ My files)."); } break;
			case "saveas": SaveCopy(); break;
			case "import": _ = ImportAsync(); break;
			case "export": _ = ExportAsync(); break;
			case "exportas": _ = ExportTrackFileAsync(); break;
			case "spheregate": case "markhere": if (c != null) AddGateHere(c); break;
			case "planegate":
				if (c != null && Here(c) is { } p)
				{
					string gid = c.NewId("g");
					c.Gates.Add(new FlightGate { Id = gid, Name = "Gate " + (c.Gates.Count + 1).ToString(CultureInfo.InvariantCulture), Shape = GateShapes.Plane, X = p.X, Y = p.Y, Z = p.Z });
					c.Steps.Add(gid);
					Selected = gid;
					Save();
					Say("A plane gate where you are - set its heading, width and height in its card.");
				}
				break;
			case "ceiling": if (c != null) CeilingHere(c); break;
			case "floor":
				if (c != null && Here(c) is { } f)
				{
					c.Limits.Add(new HeightLimit { Id = c.NewId("h"), Name = "Floor", Kind = LimitKinds.Floor, X = f.X, Y = f.Y, Z = f.Z, OffsetM = 0, RadiusM = 1500 });
					Save();
					Say("A floor at your height (1.5 km across): racers stay above it.");
				}
				break;
			case "profile":
				if (c != null)
				{
					var gates = FlightChecks.InOrder(c);
					var asRoute = new RouteLayer { Name = c.Name, Container = c.Container };
					foreach (var g in gates) asRoute.Points.Add(new RoutePoint { Id = asRoute.NewPointId(), Name = g.Name, X = g.X, Y = g.Y, Z = g.Z });
					double radius = gates.Average(g => Vec.Length(new Vec3(g.X, g.Y, g.Z)));
					RouteProfileWindow.Open(TopLevel.GetTopLevel(this) as Window, asRoute, radius);
				}
				break;
			case "fit": _view.ResetCamera(); break;
			case "toggle3d": AppNavigator.Go("maps", "routemap"); break;
			case "names": ToggleNames(); break;
			case "esc": Say(""); break;
		}
		_bar?.Refresh();
	}

	private void ToggleNames()
	{
		GroundMapSettings.Set(GroundMapSettings.Current with { ShowNames = !GroundMapSettings.Current.ShowNames });
		_view.InvalidateVisual();
	}
}
