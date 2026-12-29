using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Protocol;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// `Uplink.Panel.exe --routes-preview` opens My Routes on a made-up Daymar route in a temporary folder,
/// so the window can be looked at (and screenshotted in CI) without the game. Real routes are untouched.
/// </summary>
public static class RoutesPreview
{
	private static readonly IBrush Edge = new SolidColorBrush(Color.FromArgb(230, 4, 10, 16));

	/// <summary>`--turn-preview`: the turn arrow panel for each kind of call, over a made-up scene.</summary>
	public static void ShowTurns(Window? owner)
	{
		Window scene = new Window
		{
			Title = "Uplink · turn preview (made-up scene)",
			Width = 1000.0,
			Height = 740.0,
			Position = new PixelPoint(10, 10),
			WindowStartupLocation = WindowStartupLocation.Manual,
			SystemDecorations = SystemDecorations.None,
			Background = new LinearGradientBrush
			{
				StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
				EndPoint = new RelativePoint(0.0, 1.0, RelativeUnit.Relative),
				GradientStops =
				{
					new GradientStop(Color.FromRgb(200, 212, 220), 0.0),
					new GradientStop(Color.FromRgb(150, 128, 105), 0.6),
					new GradientStop(Color.FromRgb(70, 58, 48), 1.0)
				}
			}
		};
		scene.Show();
		RouteLayer layer = new RouteLayer { Name = "Preview", Container = "OOC_Stanton_2b_Daymar" };
		(string Name, string Icon, string Colour, string Note)[] points = new (string, string, string, string)[6]
		{
			("Rock garden", "caution-2", "#FF8A3D", "Stay left of the big boulder - soft sand on the right"),
			("Canyon drop", "canyon", "#FF4D4D", "Brake before the lip, drop in on the left"),
			("Water crossing", "water", "#4D8BFF", ""),
			("Eager Flats", "checkpoint", "#A97BFF", ""),
			("Ridge", "mountain", "#7FE3FF", ""),
			("Missed turn", "hazard", "#FFB020", "")
		};
		foreach ((string Name, string Icon, string Colour, string Note) p in points)
		{
			layer.Points.Add(new RoutePoint { Id = layer.NewPointId(), Name = p.Name, Icon = p.Icon, Colour = p.Colour, Note = p.Note });
		}
		IReadOnlyList<RouteTarget> targets = RouteTargets.From(layer);
		RacerPlace staggered = new RacerPlace { Type = "Staggered", State = "Racing", Position = 2, Field = 9, Estimated = true, AtCheckpoint = 4, Checkpoints = 9, GapMs = 3800, RefName = "Nova" };
		RacerPlace p2p = new RacerPlace { Type = "PointToPoint", State = "Racing", Position = 3, Field = 12, GapKm = 0.4, RefName = "Kade", RefPosition = 2, RemainingKm = 4.1 };
		// Panel combinations (Settings ▸ ROUTES): Position + Notes + Turn, Position + Notes, Position + Turn,
		// Notes + Turn for a point with no note (the notes panel stays up), then turn cards on their own,
		// then the position on its own (no route followed).
		(int Target, TurnReading? Turn, double Km, string Fix, bool Notes, bool TurnCard, RacerPlace? Place, int Then)[] bars = new (int, TurnReading?, double, string, bool, bool, RacerPlace?, int)[4]
		{
			(0, new TurnReading(TurnCall.Right30, 28.0, FromTravel: true), 0.85, "850 m  ·  034°  ·  -12 m", true, true, staggered, 1),
			(1, new TurnReading(TurnCall.Left60, -63.0, FromTravel: true), 1.4, "1.4 km  ·  301°  ·  -60 m", true, false, p2p, 2),
			(1, new TurnReading(TurnCall.Left60, -63.0, FromTravel: true), 1.4, "", false, true, p2p, -1),
			(3, new TurnReading(TurnCall.Right90, 95.0, FromTravel: true), 6.3, "6.3 km  ·  012°  ·  +4 m", true, true, null, 4)
		};
		for (int i = 0; i < bars.Length; i++)
		{
			var bar = bars[i];
			TurnWindow turn = new TurnWindow();
			RouteTarget then = (bar.Then >= 0) ? targets[bar.Then] : null;
			// The first bar also lists two obstacles tied to its waypoint (obstacles not waypoints).
			IReadOnlyList<(RouteTarget, double?)> tied = (i == 0)
				? new (RouteTarget, double?)[2]
				{
					(new RouteTarget(new NavPoint { Id = "route:o1", Name = "Boulder field", Frame = NavFrame.Local }, "rocks", "#FFB020", 20) { Waypoint = false, Note = "keep right of the big one" }, 0.62),
					(new RouteTarget(new NavPoint { Id = "route:o2", Name = "Soft sand", Frame = NavFrame.Local }, "caution-1", "#FFD23F", 21) { Waypoint = false }, 0.79)
				}
				: null;
			turn.Show(new RouteNext(targets[bar.Target], bar.Km, bar.Target + 1, targets.Count, then, Approaching: bar.Km < 1.5), bar.Turn, bar.Km, bar.Fix, bar.Notes, bar.TurnCard, tied);
			turn.ShowPlace((bar.Place != null) ? PlaceText.Describe(bar.Place) : null);
			turn.Show(scene);
			turn.PlaceAt(510.0, (i == 0) ? 10 : (40 + i * 115));
		}
		(int Target, TurnReading? Turn, double Km)[] cards = new (int, TurnReading?, double)[4]
		{
			(3, new TurnReading(TurnCall.Straight, 3.0, FromTravel: true), 2.4),
			(4, new TurnReading(TurnCall.Right90, 95.0, FromTravel: true), 0.6),
			(5, new TurnReading(TurnCall.TurnAround, -170.0, FromTravel: true), 1.1),
			(2, null, 5.0)
		};
		for (int i = 0; i < cards.Length; i++)
		{
			var card = cards[i];
			TurnWindow turn = new TurnWindow();
			turn.Show(new RouteNext(targets[card.Target], card.Km, card.Target + 1, targets.Count, null, Approaching: true), card.Turn, card.Km, "", false);
			turn.Show(scene);
			turn.PlaceAt(150 + i * 240, 505.0);
		}
		// No route followed: the bar is only the race position (leading, point-to-point).
		TurnWindow only = new TurnWindow();
		only.HideRoute();
		only.ShowPlace(PlaceText.Describe(new RacerPlace { Type = "PointToPoint", State = "Racing", Position = 1, Field = 12, GapKm = -0.3, RefName = "Kade", RefPosition = 2, RemainingKm = 6.2 }));
		only.Show(scene);
		only.PlaceAt(510.0, 625.0);
	}

	/// <summary>
	/// `--navmap-preview`: the Nav Map from real Daymar coordinates - a made-up route from Shubin SCD-1 to the Eager
	/// Flats checkpoint (92 km), the racer part-way along it with Rock garden next: a rounded square at 3 km, a round
	/// map at 15 km, and the NAV MAP settings.
	/// </summary>
	public static void ShowNavMap(Window? owner)
	{
		Vec3 shubin = new Vec3(126.025172, -149.581469, 221.253344);
		Vec3 eager = new Vec3(200.5458, -104.924, 190.0979);
		const double R = 295.0;
		Vec3 a = Vec.Normalise(shubin), b = Vec.Normalise(eager);
		double ang = Math.Acos(Vec.Dot(a, b));
		Vec3 axis = Vec.Normalise(new Vec3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X));
		Vec3 perp = new Vec3(axis.Y * a.Z - axis.Z * a.Y, axis.Z * a.X - axis.X * a.Z, axis.X * a.Y - axis.Y * a.X);
		Vec3 Along(double f, double sideKm)
		{
			double t = ang * f;
			Vec3 p = Vec.Add(Vec.Scale(a, Math.Cos(t)), Vec.Scale(perp, Math.Sin(t)));
			double sd = sideKm / R;
			return Vec.Scale(Vec.Add(Vec.Scale(p, Math.Cos(sd)), Vec.Scale(axis, Math.Sin(sd))), R);
		}
		(double F, double Side, string Name, string Icon, string Colour)[] route =
		{
			(0.0, 0, "Shubin", "start", "#5BE37D"), (0.08, 1.2, "North gate", "waypoint", "#7FE3FF"), (0.18, -0.8, "Dune line", "waypoint", "#7FE3FF"),
			(0.28, 1.5, "Old wreck", "checkpoint", "#A97BFF"), (0.36, 0.4, "Ridge", "waypoint", "#7FE3FF"), (0.395, -0.9, "Saddle", "waypoint", "#7FE3FF"),
			(0.42, 0.3, "Rock garden", "waypoint", "#7FE3FF"), (0.445, 1.1, "Canyon drop", "waypoint", "#7FE3FF"), (0.47, 0.2, "Valley floor", "checkpoint", "#A97BFF"),
			(0.52, -1.0, "Flat run", "waypoint", "#7FE3FF"), (0.62, 0.6, "Crater rim", "waypoint", "#7FE3FF"), (0.74, -0.5, "Long straight", "waypoint", "#7FE3FF"),
			(0.86, 0.9, "Last climb", "waypoint", "#7FE3FF"), (1.0, 0, "Eager Flats", "finish", "#5BE37D")
		};
		(double F, double Side, string Name, string Icon, string Colour, int Tie)[] obstacles =
		{
			(0.415, 0.9, "Boulder field", "rocks", "#FFB020", 6), (0.425, -0.4, "Soft sand", "caution-1", "#FFD23F", 6), (0.44, 1.6, "Cliff edge", "cliff", "#FF4D4D", 7),
			(0.465, 0.5, "Water", "water", "#4D8BFF", 8), (0.40, -1.6, "Steep bank", "steep", "#FF8A3D", 5)
		};
		const int next = 6;
		Vec3 here = Along(0.408, -0.2);
		double heading = NavMapProjection.BearingDeg(here, Along(0.425, 0.3));
		NavMapFrame Frame(double rangeKm, bool auto)
		{
			List<NavMapMark> marks = new List<NavMapMark>();
			NavMapMark Mark(string id, string name, string icon, string colour, Vec3 at, bool waypoint, int order, bool isNext, bool tiedToNext, double opacity)
			{
				(double e, double n) = NavMapProjection.Project(here, at);
				(double r, double f) = NavMapProjection.HeadingUp(e, n, heading);
				bool onScreen = f > 0 && Math.Abs(Math.Atan2(r, f) * 180.0 / Math.PI) <= 45.0;
				return new NavMapMark(id, name, icon, colour, r, f, opacity, isNext, waypoint, onScreen, true, order, tiedToNext);
			}
			for (int i = 0; i < route.Length; i++)
			{
				var w = route[i];
				double op = (i >= next && i - next < 3) ? 1.0 : 0.3;
				marks.Add(Mark("w" + i, w.Name, w.Icon, w.Colour, Along(w.F, w.Side), true, i, i == next, false, op));
			}
			for (int i = 0; i < obstacles.Length; i++)
			{
				var o = obstacles[i];
				double op = (o.Tie >= next && o.Tie - next < 3) ? 1.0 : 0.3;
				marks.Add(Mark("o" + i, o.Name, o.Icon, o.Colour, Along(o.F, o.Side), false, 100 + i, false, o.Tie == next, op));
			}
			(double se, double sn) = NavMapProjection.Project(here, shubin);
			(double sr, double sf) = NavMapProjection.HeadingUp(se, sn, heading);
			marks.Add(new NavMapMark("t-shubin", "Shubin SCD-1", "", "#7FE3FF", sr, sf, 1.0, false, false, false, false, 0, false));
			double nextKm = Vec.Distance(here, Along(route[next].F, route[next].Side));
			return new NavMapFrame(rangeKm, auto, heading, marks, "w" + next, nextKm);
		}
		NavMapWindow square = new NavMapWindow();
		square.SetLook(340, NavMapShape.RoundedSquare);
		square.Show();
		square.Position = new PixelPoint(20, 20);
		square.Draw(Frame(3.0, false));
		NavMapWindow round = new NavMapWindow();
		round.SetLook(340, NavMapShape.Round);
		round.Show();
		round.Position = new PixelPoint(380, 20);
		round.Draw(Frame(15.0, true));
		// Not on the track's moon yet: the map says where to go.
		NavMapWindow waiting = new NavMapWindow();
		waiting.SetLook(260, NavMapShape.RoundedSquare);
		waiting.Show();
		waiting.Position = new PixelPoint(20, 380);
		waiting.Draw(NavMapFrame.Message(5.0, false, NavMapNotes.Note(true, "Daymar Dash", "OOC_Stanton_2b_Daymar", false, null, 0, true) ?? ""));
		string folder = Path.Combine(Path.GetTempPath(), "uplink-navmap-preview");
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}
		RouteStore store = new RouteStore(folder);
		store.Load();
		store.SetNavMap(NavMapSettings.Default with { AutoZoom = true, ZoomInKey = "Joy2-B5", ZoomOutKey = "Joy2-B6" });
		Window settings = new Window
		{
			Title = "Uplink · NAV MAP settings preview",
			Width = 560.0,
			Height = 720.0,
			Position = new PixelPoint(740, 10),
			WindowStartupLocation = WindowStartupLocation.Manual,
			Content = new ScrollViewer { Content = new Border { Padding = new Thickness(16.0), Child = RouteSettingsPanels.NavMap(store, () => "map rebuilt from 'Preview' - 19 points") } }
		};
		if (owner != null)
		{
			settings.Show(owner);
		}
		else
		{
			settings.Show();
		}
	}

	/// <summary>
	/// `--route-settings-preview`: Settings ▸ ROUTES (keys, route bar placement) beside My Routes' marker brightness,
	/// with made-up choices (a mouse thumb button and a HOSAS button as keys), over a fake 1600-wide game window with
	/// the route bar placed top centre, 40 px down.
	/// </summary>
	public static void ShowRouteSettings(Window? owner)
	{
		string folder = Path.Combine(Path.GetTempPath(), "uplink-route-settings-preview");
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}
		RouteStore store = new RouteStore(folder);
		store.Load();
		store.SetKeys("Mouse5", "Joy2-B14", out _);
		store.SetBrightness(MarkerBrightness.Default with { BrightNext = 2, FarOn = true, MidOn = true, CheckpointsOn = true, CheckpointOpacity = 0.8 });
		Window game = new Window
		{
			Title = "Uplink · fake game window",
			Width = 1000.0,
			Height = 170.0,
			Position = new PixelPoint(10, 10),
			WindowStartupLocation = WindowStartupLocation.Manual,
			SystemDecorations = SystemDecorations.None,
			Background = new SolidColorBrush(Color.FromRgb(160, 140, 115))
		};
		game.Show();
		TurnWindow bar = new TurnWindow();
		RouteLayer layer = new RouteLayer { Name = "Preview", Container = "OOC_Stanton_2b_Daymar" };
		layer.Points.Add(new RoutePoint { Id = "a", Name = "Shubin", Icon = "start", Colour = "#5BE37D" });
		layer.Points.Add(new RoutePoint { Id = "b", Name = "1", Icon = "caution-2", Colour = "#FF8A3D", Note = "Labels show the point's own name, not its order" });
		IReadOnlyList<RouteTarget> targets = RouteTargets.From(layer);
		bar.Show(new RouteNext(targets[1], 0.9, 2, 2, null, Approaching: true), new TurnReading(TurnCall.Right30, 28.0, FromTravel: true), 0.9, "900 m  ·  034°  ·  -12 m", true);
		bar.Show(game);
		bar.PlaceIn(10.0, 10.0, 1000.0, store.BarAnchor, store.BarOffsetX, store.BarPadTop);
		ScrollViewer keysAndBar = new ScrollViewer { Content = RouteSettingsPanels.KeysAndBar(store) };
		ScrollViewer brightness = new ScrollViewer { Content = RouteSettingsPanels.Brightness(store) };
		Grid.SetColumn(brightness, 1);
		Window window = new Window
		{
			Title = "Uplink · route settings preview",
			Width = 1000.0,
			Height = 560.0,
			Position = new PixelPoint(10, 190),
			WindowStartupLocation = WindowStartupLocation.Manual,
			Content = new Grid
			{
				ColumnDefinitions = new ColumnDefinitions("*,300"),
				Margin = new Thickness(16.0),
				Children = { (Control)keysAndBar, (Control)brightness }
			}
		};
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
	}

	/// <summary>`--recorder-preview`: the route recorder, paused part-way through a made-up flight.</summary>
	public static void ShowRecorder(Window? owner)
	{
		string folder = Path.Combine(Path.GetTempPath(), "uplink-routes-preview-recorder");
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}
		RouteStore store = new RouteStore(folder);
		store.Load();
		RouteRecorder recorder = new RouteRecorder { Mode = RecordEvery.Distance, EveryMetres = 500.0 };
		DateTime t0 = new DateTime(2026, 12, 13, 20, 0, 0, DateTimeKind.Utc);
		recorder.Start();
		for (int i = 0; i <= 420; i++)
		{
			recorder.Feed(new PositionSample
			{
				TimestampUtc = t0.AddSeconds(i),
				Global = new Vec3(1.0, 2.0, 3.0),
				Local = new Vec3(126.0 + i * 0.06, -149.0 + Math.Sin(i / 40.0) * 2.0, 221.0),
				ContainerClassification = "OOC_Stanton_2b_Daymar"
			});
			if (i == 200)
			{
				recorder.Mark(new PositionSample
				{
					TimestampUtc = t0.AddSeconds(i),
					Global = new Vec3(1.0, 2.0, 3.0),
					Local = new Vec3(126.0 + i * 0.06, -149.0 + Math.Sin(i / 40.0) * 2.0, 221.0),
					ContainerClassification = "OOC_Stanton_2b_Daymar"
				}, "Canyon entry");
			}
		}
		recorder.Pause();
		RoutesViewModel vm = new RoutesViewModel(store, () => null, () => null, (string _) =>
		{
		})
		{
			Recorder = recorder
		};
		RouteRecorderWindow window = new RouteRecorderWindow(vm, (RouteLayer _) =>
		{
		});
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
	}

	/// <summary>`--from-places-preview`: the "New route from places" window over made-up saved places.</summary>
	public static void ShowFromPlaces(Window? owner)
	{
		string folder = Path.Combine(Path.GetTempPath(), "uplink-routes-preview-places");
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
		string daymar = track?.Frame.Container ?? "OOC_Stanton_2b_Daymar";
		DateTime t0 = new DateTime(2026, 12, 10, 19, 0, 0, DateTimeKind.Utc);
		List<NavPoint> places = new List<NavPoint>
		{
			new NavPoint { Id = "p1", Name = "Start - Shubin north gate", Frame = NavFrame.Local, Container = daymar, X = 126, Y = -149, Z = 221, SavedUtc = t0 },
			new NavPoint { Id = "p2", Name = "Rock garden", Comment = "stay left of the boulder", Kind = NavPointKind.Caution, Frame = NavFrame.Local, Container = daymar, X = 140, Y = -140, Z = 215, SavedUtc = t0.AddMinutes(6) },
			new NavPoint { Id = "p3", Name = "Canyon drop", Frame = NavFrame.Local, Container = daymar, X = 160, Y = -128, Z = 205, SavedUtc = t0.AddMinutes(11) },
			new NavPoint { Id = "p4", Name = "Wreck on Cellin", Frame = NavFrame.Local, Container = "OOC_Stanton_2a_Cellin", X = 1, Y = 2, Z = 3, SavedUtc = t0.AddMinutes(20) },
			new NavPoint { Id = "p5", Name = "Eager Flats approach", Frame = NavFrame.Local, Container = daymar, X = 198, Y = -106, Z = 191, SavedUtc = t0.AddMinutes(25) }
		};
		RoutesViewModel vm = new RoutesViewModel(store, () => track, () => null, (string _) =>
		{
		})
		{
			SavedPlaces = () => places,
			Tracks = () => (track == null) ? Array.Empty<MapDefinition>() : new MapDefinition[1] { track }
		};
		RouteFromPlacesWindow window = new RouteFromPlacesWindow(vm, null, (RouteLayer _) =>
		{
		});
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
	}

	/// <summary>
	/// `--overlay-preview`: the navigation overlay over a made-up scene, with short route labels and the NEXT
	/// banner showing a note, so the drawing can be checked without the game.
	/// </summary>
	public static void ShowOverlay(Window? owner)
	{
		Window scene = new Window
		{
			Title = "Uplink · overlay preview (made-up scene)",
			Width = 1000.0,
			Height = 640.0,
			Position = new PixelPoint(10, 10),
			WindowStartupLocation = WindowStartupLocation.Manual,
			SystemDecorations = SystemDecorations.None,
			Background = new LinearGradientBrush
			{
				StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
				EndPoint = new RelativePoint(0.0, 1.0, RelativeUnit.Relative),
				GradientStops =
				{
					new GradientStop(Color.FromRgb(120, 150, 175), 0.0),
					new GradientStop(Color.FromRgb(200, 212, 220), 0.45),
					new GradientStop(Color.FromRgb(150, 128, 105), 0.55),
					new GradientStop(Color.FromRgb(70, 58, 48), 1.0)
				}
			}
		};
		scene.Show();
		RouteLayer layer = new RouteLayer
		{
			Name = "My Daymar line",
			Container = "OOC_Stanton_2b_Daymar"
		};
		(string Name, string Icon, string Colour, string Note)[] points = new (string, string, string, string)[5]
		{
			("Leave Shubin north", "start", "#5BE37D", ""),
			("Drop into canyon", "canyon", "#FF4D4D", "Brake before the lip, stay left of the boulders"),
			("Rock garden", "caution-2", "#FF8A3D", ""),
			("Water at the valley floor", "water", "#4D8BFF", ""),
			("Eager Flats", "checkpoint", "#A97BFF", "")
		};
		for (int i = 0; i < points.Length; i++)
		{
			layer.Points.Add(new RoutePoint
			{
				Id = "p" + (i + 1),
				Name = points[i].Name,
				Icon = points[i].Icon,
				Colour = points[i].Colour,
				Note = points[i].Note
			});
		}
		IReadOnlyList<RouteTarget> route = RouteTargets.From(layer);
		(double X, double Y, string Fix)[] places = new (double, double, string)[5]
		{
			(-1.0, -1.0, "2.4 km  ·  190°  ·  -40 m"),
			(470.0, 330.0, "900 m  ·  012°  ·  -85 m"),
			(640.0, 300.0, "2.1 km  ·  034°  ·  -60 m"),
			(760.0, 315.0, "4.8 km  ·  041°  ·  -95 m"),
			(860.0, 290.0, "6.2 km  ·  048°  ·  +10 m")
		};
		List<NavTargetViewModel> targets = new List<NavTargetViewModel>();
		for (int i = 0; i < route.Count; i++)
		{
			NavTargetViewModel vm = new NavTargetViewModel
			{
				Point = route[i].Point,
				Route = route[i]
			};
			vm.Fix = places[i].Fix;
			vm.StraightKm = new double[5] { 2.4, 0.9, 2.1, 4.8, 6.2 }[i];
			// As while driving with "Next + points within 4 km", checkpoints at 80%: point 2 is next, 3 is near,
			// the checkpoint is 80%, the rest faint.
			vm.IsNext = i == 1;
			vm.Opacity = (MarkerBrightness.Default with { CheckpointsOn = true, CheckpointOpacity = 0.8 }).OpacityOf(RouteFocus.NextAndNear, 4.0, (i >= 1) ? (i - 1) : null, vm.StraightKm, route[i].Icon);
			vm.Screen = (places[i].X < 0.0) ? new ScreenPoint(-200.0, 400.0, 2.4, OnScreen: false) : new ScreenPoint(places[i].X, places[i].Y, 1.0, OnScreen: true);
			targets.Add(vm);
		}
		NavTargetViewModel trackPoint = new NavTargetViewModel
		{
			Point = new NavPoint
			{
				Id = "map:preview:kudre",
				Name = "Kudre Ore",
				Comment = "Daymar"
			}
		};
		trackPoint.Fix = "14.0 km  ·  300°";
		trackPoint.Screen = new ScreenPoint(200.0, 280.0, 14.0, OnScreen: true);
		targets.Add(trackPoint);
		// Party members: one in view, one off to the right, one behind on the left.
		NavTargetViewModel Member(string uuid, string name, string role, string colour, ScreenPoint at, double km, double? viewAngle)
		{
			NavTargetViewModel m = new NavTargetViewModel
			{
				Point = new NavPoint { Id = PartyMembers.Prefix + uuid, Name = name, Comment = role },
				Party = new PartyLook(uuid, name, colour, role, IsHost: false),
				ViewAngleDeg = viewAngle
			};
			m.StraightKm = km;
			m.Screen = at;
			return m;
		}
		targets.Add(Member("w", "Wren", PartyRoles.CoDriver, "#33CCFF", new ScreenPoint(640.0, 330.0, 0.6, OnScreen: true), 0.62, 4.0));
		targets.Add(Member("k", "Kade", PartyRoles.Support, "#5BE37D", new ScreenPoint(1400.0, 260.0, 3.1, OnScreen: false), 3.1, 58.0));
		targets.Add(Member("m", "Mia", PartyRoles.Media, "#FF5FA2", new ScreenPoint(double.NaN, double.NaN, -1.2, OnScreen: false), 1.2, -150.0));
		NavOverlayWindow overlay = new NavOverlayWindow
		{
			Position = new PixelPoint(10, 10),
			WindowStartupLocation = WindowStartupLocation.Manual,
			Width = 1000.0,
			Height = 640.0
		};
		overlay.Show(scene);
		RouteNext next = new RouteNext(route[1], 0.9, 2, route.Count, route[2], Approaching: true);
		Avalonia.Threading.DispatcherTimer.RunOnce(() =>
		{
			overlay.Draw(targets, next, shortLabels: true);
		}, TimeSpan.FromSeconds(1.0));
	}

	/// <summary>`--party-preview`: the Party window as a host sees it, with made-up members (one a guest, one hidden by an event).</summary>
	public static void ShowParty(Window? owner)
	{
		string folder = Path.Combine(Path.GetTempPath(), "uplink-party-preview");
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}
		Directory.CreateDirectory(folder);
		PartyLocal local = new PartyLocal(folder);
		local.SetMe("Ithilien", "#FF8A3D");
		local.SetColour("k", "#5BE37D");
		PartyState state = new PartyState
		{
			PartyId = "p",
			Name = "Daymar crew",
			HostUuid = "me",
			Key = "CD-7KQ4-M2XF",
			MaxSize = 6,
			Revision = 1,
			Members =
			{
				new PartyMemberInfo { Uuid = "me", Name = "Ithilien", Role = PartyRoles.Driver, Colour = "#FF8A3D", IsHost = true, Online = true },
				new PartyMemberInfo { Uuid = "w", Name = "Wren", Role = PartyRoles.CoDriver, Colour = "#33CCFF", Online = true, Guest = true },
				new PartyMemberInfo { Uuid = "k", Name = "Kade", Role = PartyRoles.Support, Online = true },
				new PartyMemberInfo { Uuid = "m", Name = "Mia", Role = PartyRoles.Media, Colour = "#FF5FA2", Online = false, Hidden = true }
			}
		};
		Dictionary<string, double> km = new Dictionary<string, double> { ["w"] = 0.62, ["k"] = 3.1, ["m"] = 1.2 };
		PartyWindow window = new PartyWindow(new PreviewPartySource(state, local, km))
		{
			Position = new PixelPoint(10, 10),
			WindowStartupLocation = WindowStartupLocation.Manual,
			Height = 740.0
		};
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
	}

	/// <summary>The Events window with made-up data: a lead coordinator's live board (or, with driver, a driver's view in a ready check).</summary>
	public static void ShowEvents(Window? owner, bool driver, bool editor = false, bool voiceGrid = false, bool lineup = false)
	{
		DateTime now = DateTime.UtcNow;
		EventCourse course = new EventCourse { Container = "OOC_Stanton_2b_Daymar", ContainerId = 2, Location = "Persistent Universe", GateWidthM = 150, RouteName = "Flats loop" };
		course.Points.Add(new CoursePoint { Name = "Shubin", Role = CoursePointRoles.Start });
		for (int i = 1; i <= 3; i++) course.Points.Add(new CoursePoint { Name = "CP" + i, Role = CoursePointRoles.Checkpoint });
		course.Points.Add(new CoursePoint { Name = "Eager Flats", Role = CoursePointRoles.Finish });
		EventDeskState desk = new EventDeskState { Name = "Ithilien", ServerUtc = now };
		if (driver)
		{
			desk.Linked.Add(new LinkedEvent { EventId = "e1", EventName = "Daymar Flats Sprint", Name = "Nova Prime", Format = EventFormats.Staggered, Phase = EventPhases.ReadyCheck, Order = 3, Of = 6, Coordinator = "Ithilien" });
		}
		else
		{
			desk.IsCoordinator = true;
			desk.IsLead = true;
			DeskEvent live = new DeskEvent
			{
				Id = "e1", Name = "Daymar Flats Sprint", Key = "EV-7KQ4-M2XF", Format = EventFormats.Staggered, GapSeconds = 60, CountdownSeconds = 30,
				Phase = EventPhases.Started, Coordinator = "Ithilien", Mine = true, Course = course, TrackName = "Daymar Flats Sprint", FirstStartUtc = now.AddSeconds(-335)
			};
			live.Entrants.Add(new DeskEntrant { Order = 1, Name = "Kade Ryder", Linked = true, Online = true, State = "Finished", Phase = "Ended", StartUtc = now.AddSeconds(-335), Gates = 4, GateCount = 4, ElapsedMs = 312_400, Position = 1 });
			// Wren and Mia race disconnected (no app): race control ticks their checkpoints from voice calls.
			live.Entrants.Add(new DeskEntrant { Order = 2, Name = "Wren Vale", Linked = true, Online = false, Disconnected = true, State = "Racing", Phase = "Running", StartUtc = now.AddSeconds(-275), Gates = 2, GateCount = 4, ElapsedMs = 275_000, PenaltyMs = 5000,
				Marked = new List<int> { 0, 1 }, MarkedBy = new List<string> { "Ithilien", "Ithilien" }, MarkedMs = new List<long?> { 98_400, 201_700 } });
			live.Entrants.Add(new DeskEntrant { Order = 3, Name = "Nova Prime", Linked = true, Online = true, State = "Ready", Phase = "Armed", StartUtc = now.AddSeconds(25), GateCount = 4, Next = true });
			live.Entrants.Add(new DeskEntrant { Order = 4, Name = "Mia Thorne", Linked = true, Online = false, Disconnected = true, State = "Entered", Phase = "Armed", StartUtc = now.AddSeconds(85), GateCount = 4 });
			live.Entrants.Add(new DeskEntrant { Order = 5, Name = "Ash Calder", Linked = true, Online = false, State = "Entered", Phase = "Armed", StartUtc = now.AddSeconds(145), GateCount = 4 });
			live.Entrants.Add(new DeskEntrant { Order = 6, Name = "Jax", Linked = true, Online = true, State = "DidNotStart", Phase = "Ended" });
			live.Stations = new List<string> { "CP1", "CP2", "CP3", "Finish" };
			desk.Events.Add(live);
			DeskEvent setup = new DeskEvent { Id = "e2", Name = "Yela Night Run", Key = "EV-Q9RT-4HXC", Phase = EventPhases.Setup, Coordinator = "Ithilien", Mine = true, Course = course, GapSeconds = 90, CountdownSeconds = 30 };
			foreach (string n in new[] { "Kade Ryder", "Wren Vale", "Nova Prime", "Mia Thorne", "Rook" }) setup.Entrants.Add(new DeskEntrant { Name = n, Linked = n.Length < 6 || n == "Wren Vale", Disconnected = n == "Wren Vale", State = n.Length < 6 ? "Entered" : "Unlinked" });
			setup.Stations = new List<string> { "CP1", "CP2", "CP3", "Finish" };
			desk.Events.Add(setup);
			desk.Events.Add(new DeskEvent { Id = "e3", Name = "Cellin Enduro", Key = "EV-HH2K-PW7N", Phase = EventPhases.ReadyCheck, Coordinator = "Rook", Mine = false, Course = course });
			desk.Coordinators.Add(new DeskCoordinator { Uuid = "me", Name = "Ithilien", Lead = true, Online = true });
			desk.Coordinators.Add(new DeskCoordinator { Uuid = "r", Name = "Rook", Online = false });
		}
		List<RouteLayer> routes = new List<RouteLayer>();
		RouteLayer flats = new RouteLayer { Name = "Flats loop", ForMapName = "Daymar", Container = "Stanton2b Daymar" };
		string[] names = { "Shubin SCD-1", "Dry lake", "Boulder field", "Canyon mouth", "Eager Flats" };
		string[] icons = { "flag", "pin", "rocks", "pin", "flag" };
		for (int i = 0; i < names.Length; i++) flats.Points.Add(new RoutePoint { Id = "p" + i, Name = names[i], Icon = icons[i], X = 126 + i, Y = -149, Z = 221 });
		routes.Add(flats);
		EventsWindow window = new EventsWindow(new PreviewEventDeskSource(desk, routes), driver ? null : "e1")
		{
			Position = new PixelPoint(10, 10),
			WindowStartupLocation = WindowStartupLocation.Manual,
			Height = 740.0
		};
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
		if (editor)
		{
			window.ShowNewEvent();
		}
		if (lineup)
		{
			// The setup event's lineup: who races disconnected (voice calls).
			window.ShowEditor("e2");
		}
		if (voiceGrid) Avalonia.Threading.DispatcherTimer.RunOnce(() => { window.ScrollTo(380.0); window.ScrollTableRight(); }, TimeSpan.FromSeconds(3));
		if (lineup) Avalonia.Threading.DispatcherTimer.RunOnce(() => window.ScrollTo(470.0), TimeSpan.FromSeconds(3));
	}

	/// <summary>A made-up desk for previews of the main window's pages: an owner with events and a linked event.</summary>
	public static IEventDeskSource DemoDeskSource(bool staff)
	{
		EventDeskState desk = PreviewDesk(DateTime.UtcNow);
		desk.Name = "Ithi1ien";
		if (desk.Linked.Count == 0)
			desk.Linked.Add(new LinkedEvent { EventId = "e9", EventName = "Enduro Rally · Stage 2", Name = "Ithi1ien", Phase = EventPhases.Setup, Order = 7, Of = 24, Coordinator = "Rook", StartUtc = DateTime.UtcNow.Date.AddDays(3).AddHours(20) });
		desk.Industry = DemoIndustry(DateTime.UtcNow, staff);
		// Home ▸ My Events (v1.5): a solo registration that can still change, a team entry and a finished event.
		DateTime t0 = DateTime.UtcNow;
		desk.Mine.Add(new MyEvent { EventId = "e2", EventName = "Yela Night Run", Kind = EventKinds.Rally, Key = "EV-Q9RT-4HXC", Coordinator = "Ithilien", Name = "Ithi1ien", RegisteredUtc = t0.AddHours(-3), Class = "Ursa", SelfRegistered = true, Registration = RegistrationStates.Open, ClosesUtc = t0.Date.AddDays(5).AddHours(20) });
		desk.Mine.Add(new MyEvent { EventId = "e9", EventName = "Enduro Rally · Stage 2", Kind = EventKinds.Ultra, Key = "EV-HX4M-9QPT", Coordinator = "Rook", Name = "Night Owls", TeamId = "t1", TeamName = "Night Owls", Captain = true, SelfRegistered = true, RegisteredUtc = t0.AddDays(-2),
			Seats = new List<TeamSeat> { new TeamSeat { Uuid = "me", Name = "Ithi1ien", Role = "Driver" }, new TeamSeat { Uuid = "w", Name = "Wren", Role = "Navigator" } }, Class = "Pro", Entered = true, Registration = RegistrationStates.Closed });
		desk.Mine.Add(new MyEvent { EventId = "e0", EventName = "Pyro Gauntlet", Kind = EventKinds.FlightPyro, Key = "EV-2PZ7-KD4R", Coordinator = "Sable", Name = "Ithi1ien", RegisteredUtc = t0.AddDays(-12), Entered = true, Phase = EventPhases.Finished, Registration = RegistrationStates.Closed, Position = 3, ElapsedMs = 412_300 });
		if (!staff)
		{
			desk.IsCoordinator = desk.IsLead = desk.IsOwner = false;
			desk.Events.Clear();
		}
		return new PreviewEventDeskSource(desk, new List<RouteLayer>());
	}

	/// <summary>Made-up Industry events: a live Salvage Sprint race control runs, and a Cargo Sprint the racer's duo is in.</summary>
	public static List<IndustryView> DemoIndustry(DateTime now, bool staff)
	{
		IndustryEvent Make(string presetId, string id, string code, double hoursIn, string[] teams, int[] sizes, double[][] runs)
		{
			var p = IndustryPresets.All.First(x => x.Id == presetId);
			var ev = new IndustryEvent
			{
				Id = id, Key = "K7MPQ2RD", Code = code, Name = p.Name, Theme = p.Theme, Brief = p.Brief, Prize = p.Prize, Hours = p.Hours,
				StartsUtc = now.AddHours(-hoursIn), StartedUtc = now.AddHours(-hoursIn), ClosesUtc = now.AddHours(p.Hours - hoursIn),
				Phase = IndustryPhases.Running, Rules = p.Rules(), CoordinatorName = "Ithi1ien", CreatedUtc = now.AddDays(-5)
			};
			for (int i = 0; i < teams.Length; i++)
			{
				var team = new IndustryTeam { Id = "t" + i, Name = teams[i], Size = sizes[i], CheckedIn = true, RegisteredUtc = now.AddDays(-2).AddMinutes(i) };
				for (int m = 0; m < sizes[i]; m++) team.Members.Add(new IndustryMember { Uuid = i == 0 && m == 0 ? "me" : $"u{i}{m}", Name = i == 0 && m == 0 ? "Ithi1ien" : new[] { "Wren", "Kestrel", "Sable", "Rook", "Moth", "Finch" }[(i + m) % 6] });
				team.CaptainUuid = team.Members[0].Uuid;
				ev.Teams.Add(team);
				int n = 0;
				foreach (double amount in runs[i])
				{
					n++;
					var r = presetId.StartsWith("ff", StringComparison.Ordinal)
						? new IndustryRun { Contract = new[] { "Covalex Direct Haul", "Red Wind Bulk Freight", "Ling Family Interstellar" }[n % 3], Contractor = IndustryTables.Contractors[n % 3], Rank = IndustryTables.Ranks[(n + i) % 7].Name, Distance = IndustryTables.Distances[n % 3].Name, Size = IndustryTables.CargoSizes[(n + 1) % 4].Name, ValueAuec = (long)amount, From = "Lorville", FromSystem = "Stanton", To = n % 3 == 2 ? "Ruin Station" : "Area18", ToSystem = n % 3 == 2 ? "Pyro" : "Stanton", Ship = "C2 Hercules" }
						: new IndustryRun { Ship = n % 2 == 0 ? "Vulture" : "Salvation", Material = n == 3 && i == 1 ? IndustryTables.ConstructionMaterials : IndustryTables.Rmc, Scu = amount, Location = "Yela · OM-3" };
					r.Id = $"r{i}{n}"; r.TeamId = team.Id; r.Number = n; r.ByUuid = team.Members[n % sizes[i]].Uuid; r.ByName = team.Members[n % sizes[i]].Name;
					r.LoggedUtc = now.AddMinutes(-hoursIn * 60 + n * 23 + i * 4);
					r.Shot = !(i == 2 && n == runs[i].Length);
					r.State = n <= 1 ? IndustryRunStates.Accepted : i == 3 && n == 2 ? IndustryRunStates.Rejected : IndustryRunStates.Pending;
					if (r.State == IndustryRunStates.Rejected) r.Reason = "screenshot shows a different ship";
					(r.Score, r.NotCounted) = IndustryScoring.Score(ev.Rules, r);
					ev.Runs.Add(r);
				}
			}
			return ev;
		}
		var salvage = Make("ss-sprint", "in1", "SS_002", 1.3, new[] { "Quantum Industries", "Scrap Rats", "Solo Steel", "Hull Hounds", "Night Shift" }, new[] { 3, 2, 1, 2, 3 },
			new[] { new[] { 64.0, 58, 71 }, new[] { 40.0, 52, 30 }, new[] { 38.0, 44 }, new[] { 61.0, 47 }, new[] { 55.0 } });
		var cargo = Make("ff-sprint", "in2", "FF_SPRINT_02", 2.1, new[] { "Dust Devils", "Covalex Crew", "Long Haul Larry" }, new[] { 2, 3, 1 },
			new[] { new[] { 315_000.0, 2_100_000, 640_000 }, new[] { 1_200_000.0, 480_000 }, new[] { 820_000.0 } });
		var list = new List<IndustryView>();
		if (staff) list.Add(new IndustryView { Event = salvage, Standings = IndustryScoring.Standings(salvage), Role = "staff" });
		list.Add(new IndustryView { Event = cargo, Standings = IndustryScoring.Standings(cargo), Role = "team", MyTeamId = "t0" });
		return list;
	}

	/// <summary>Race Control with the made-up live event, its log and stream kit.</summary>
	public static void ShowRaceControl(Window? owner, int rightTab = -1)
	{
		EventDeskState desk = PreviewDesk(DateTime.UtcNow);
		var window = new RaceControlWindow(new PreviewEventDeskSource(desk, new List<RouteLayer>()), "e1")
		{
			WindowStartupLocation = WindowStartupLocation.Manual,
			Position = new PixelPoint(rightTab >= 0 ? -560 : 0, 0),
			Width = 1500,
			Height = 740
		};
		if (owner != null) window.Show(owner); else window.Show();
		if (rightTab >= 0) window.ShowTab(rightTab);
	}

	/// <summary>The owner dashboard with made-up staff and a few queued changes.</summary>
	public static void ShowOwnerDashboard(Window? owner)
	{
		EventDeskState desk = PreviewDesk(DateTime.UtcNow);
		desk.IsOwner = true;
		desk.HasOwner = true;
		desk.Uuid = "me";
		desk.Coordinators.Clear();
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "me", Name = "Ithi1ien", Lead = true, Owner = true, Online = true, HasPassphrase = true });
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "r", Name = "Rook", Lead = true, Online = true, HasPassphrase = true, LastSeenUtc = DateTime.UtcNow });
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "s", Name = "Sable", Lead = true, Online = false, HasPassphrase = false, LastSeenUtc = DateTime.UtcNow.AddDays(-2) });
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "t", Name = "Tarn", Online = false, LastSeenUtc = DateTime.UtcNow.AddHours(-5) });
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "u", Name = "Ithi1ien", Lead = true, Online = false, LastSeenUtc = DateTime.UtcNow.AddDays(-1) });
		desk.Keys.Add(new DeskKey { Id = "k1", Ends = "6HRG", Lead = true, HolderUuid = "me", UsedBy = "Ithi1ien", MadeBy = "admin", MadeUtc = DateTime.UtcNow.AddHours(-3) });
		desk.Keys.Add(new DeskKey { Id = "k2", Ends = "Q7PD", Lead = true, HolderUuid = "r", UsedBy = "Rook", MadeBy = "Ithi1ien", MadeUtc = DateTime.UtcNow.AddDays(-1) });
		desk.Keys.Add(new DeskKey { Id = "k3", Ends = "M2KX", HolderUuid = "t", UsedBy = "Tarn", MadeBy = "Rook", MadeUtc = DateTime.UtcNow.AddDays(-1) });
		desk.Keys.Add(new DeskKey { Id = "k4", Ends = "W9HB", Label = "Nova (new marshal)", MadeBy = "Ithi1ien", MadeUtc = DateTime.UtcNow.AddHours(-1) });
		var window = new OwnerDashboardWindow(new PreviewEventDeskSource(desk, new List<RouteLayer>())) { WindowStartupLocation = WindowStartupLocation.Manual, Position = new PixelPoint(0, 0), Height = 740 };
		if (owner != null) window.Show(owner); else window.Show();
	}

	/// <summary>Three race panels as the racer sees them: STANDBY, a logged checkpoint, the finish.</summary>
	public static void ShowRaceHud()
	{
		DateTime now = DateTime.UtcNow;
		RacerRun standby = new RacerRun { EventName = "Daymar Flats Sprint", Phase = "Armed", State = "Ready", StartUtc = now.AddSeconds(42), Order = 3, Of = 6, GateCount = 4 };
		RacerRun cp = new RacerRun { EventName = "Daymar Flats Sprint", Phase = "Running", State = "Racing", StartUtc = now.AddSeconds(-81.6), Order = 3, Of = 6, GateCount = 4 };
		cp.Passed.Add(new RunGate { Number = 1, Name = "CP1 · Dry lake", AtUtc = now.AddSeconds(-1), SplitMs = 80_600 });
		RacerRun fin = new RacerRun { EventName = "Daymar Flats Sprint", Phase = "Running", State = "Finished", StartUtc = now.AddSeconds(-320), GateCount = 4, ElapsedMs = 317_400, PenaltyMs = 5000 };
		fin.Passed.Add(new RunGate { Number = 4, Name = "FINISH · Eager Flats", AtUtc = now.AddSeconds(-2), SplitMs = 312_400, Finish = true });
		int y = 40;
		foreach (RacerRun run in new[] { standby, cp, fin })
		{
			RacePanelView? view = RacePanel.For(run, now, DateTime.MinValue);
			if (view == null) continue;
			var hud = new RaceHudWindow { Position = new PixelPoint(40, y), WindowStartupLocation = WindowStartupLocation.Manual };
			hud.Show();
			hud.Show(view, now.Date.AddMilliseconds(700));
			y += 175;
		}
	}

	private static EventDeskState PreviewDesk(DateTime now)
	{
		EventCourse course = new EventCourse { Container = "OOC_Stanton_2b_Daymar", ContainerId = 2, Location = "Persistent Universe", GateWidthM = 150, RouteName = "Flats loop" };
		course.Points.Add(new CoursePoint { Name = "Shubin", Role = CoursePointRoles.Start });
		for (int i = 1; i <= 3; i++) course.Points.Add(new CoursePoint { Name = "CP" + i, Role = CoursePointRoles.Checkpoint });
		course.Points.Add(new CoursePoint { Name = "Eager Flats", Role = CoursePointRoles.Finish });
		EventDeskState desk = new EventDeskState { Name = "Ithilien", ServerUtc = now, IsCoordinator = true, IsLead = true };
		DeskEvent live = new DeskEvent
		{
			Id = "e1", Name = "Daymar Flats Sprint", Key = "EV-7KQ4-M2XF", Format = EventFormats.Staggered, GapSeconds = 60, CountdownSeconds = 30,
			Phase = EventPhases.Started, Coordinator = "Ithilien", Mine = true, Course = course, TrackName = "Daymar Flats Sprint", FirstStartUtc = now.AddSeconds(-335),
			StreamKey = "a1b2c3d4e5f6a7b8c9d0e1f2", VdoPassword = "9f8e7d6c5b", BroadcastDelaySeconds = 60, FilesBytes = 412_000
		};
		string[] names = { "Kade Ryder", "Wren Vale", "Nova Prime", "Mia Thorne", "Ash Calder", "Jax" };
		live.Entrants.Add(new DeskEntrant { Order = 1, Name = names[0], Linked = true, Online = true, State = "Finished", Phase = "Ended", StartUtc = now.AddSeconds(-335), Gates = 4, GateCount = 4, ElapsedMs = 312_400, Position = 1 });
		live.Entrants.Add(new DeskEntrant { Order = 2, Name = names[1], Linked = true, Online = false, Disconnected = true, State = "Racing", Phase = "Running", StartUtc = now.AddSeconds(-275), Gates = 2, GateCount = 4, ElapsedMs = 275_000, PenaltyMs = 5000,
			Marked = new List<int> { 0, 1 }, MarkedBy = new List<string> { "Ithilien", "Ithilien" }, MarkedMs = new List<long?> { 98_400, 201_700 } });
		live.Entrants.Add(new DeskEntrant { Order = 3, Name = names[2], Linked = true, Online = true, State = "Ready", Phase = "Armed", StartUtc = now.AddSeconds(25), GateCount = 4, Next = true });
		live.Entrants.Add(new DeskEntrant { Order = 4, Name = names[3], Linked = true, Online = false, Disconnected = true, State = "Ready", Phase = "Armed", StartUtc = now.AddSeconds(85), GateCount = 4 });
		live.Stations = new List<string> { "CP1", "CP2", "CP3", "Finish" };
		live.Entrants.Add(new DeskEntrant { Order = 5, Name = names[4], Linked = true, Online = false, State = "Entered", Phase = "Armed", StartUtc = now.AddSeconds(145), GateCount = 4 });
		live.Entrants.Add(new DeskEntrant { Order = 6, Name = names[5], Linked = true, Online = true, State = "DidNotStart", Phase = "Ended" });
		for (int i = 0; i < live.Entrants.Count; i++) live.Entrants[i].StreamId = "cd" + (1000 + i);
		live.PenaltyTypes = PenaltyType.Defaults();
		foreach (DeskEntrant x in live.Entrants) x.PenaltyCounts = new List<int> { 0, 0, 0 };
		live.Entrants[1].PenaltyCounts[0] = 1;
		live.Entrants[0].Verified = true;
		live.Entrants[0].VerifiedBy = "Ithilien";
		live.Staff.Add(new DeskCoordinator { Uuid = "r", Name = "Rook", Online = true });
		live.Log.AddRange(new[]
		{
			new EventLogLine { Utc = now.AddSeconds(-400), Kind = "ready-check", Text = "ready check sent to 6 driver(s)", By = "Ithilien" },
			new EventLogLine { Utc = now.AddSeconds(-360), Kind = "start", Text = "Start race: first start, one every 60 s", By = "Ithilien" },
			new EventLogLine { Utc = now.AddSeconds(-335), Kind = "go", Text = "started", Driver = names[0], By = "server" },
			new EventLogLine { Utc = now.AddSeconds(-255), Kind = "checkpoint", Text = "CP1/3 CP1 · Dry lake at 1:20.6", Driver = names[0], By = "server" },
			new EventLogLine { Utc = now.AddSeconds(-30), Kind = "ruling", Text = "penalty 5 s (cut the canyon)", Driver = names[1], By = "Rook" },
			new EventLogLine { Utc = now.AddSeconds(-23), Kind = "finish", Text = "FINISH Eager Flats at 5:12.4", Driver = names[0], By = "server" }
		});
		desk.Events.Add(live);
		desk.Events.Add(new DeskEvent { Id = "e2", Name = "Yela Night Run", Key = "EV-Q9RT-4HXC", Phase = EventPhases.Setup, Coordinator = "Ithilien", Mine = true, Course = course,
			SelfRegister = true, RegistrationOpen = true, RegistrationClosesUtc = now.Date.AddDays(5).AddHours(20), EntryOpensUtc = now.Date.AddDays(6).AddHours(19), Classes = new List<string> { "Ursa", "Cyclone", "Open" } });
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "me", Name = "Ithilien", Lead = true, Online = true });
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "r", Name = "Rook", Online = true });
		desk.Coordinators.Add(new DeskCoordinator { Uuid = "s", Name = "Sable", Online = false });
		return desk;
	}

	private sealed class PreviewEventDeskSource : IEventDeskSource
	{
		public PreviewEventDeskSource(EventDeskState desk, IReadOnlyList<RouteLayer> routes)
		{
			Desk = desk;
			Routes = routes;
		}

		public EventDeskState? Desk { get; }
		public bool Connected => true;
		public bool HasAccount => true;
		public IReadOnlyList<RouteLayer> Routes { get; }
		public IReadOnlyList<MapDefinition> Tracks => Array.Empty<MapDefinition>();
		public event Action? Changed { add { } remove { } }
		public Task<EventReply> AskAsync(EventRequest request) => Task.FromResult(request.Action == EventRequest.RegLookup
			? new EventReply
			{
				Ok = true, EventId = "e2", EventName = "Yela Night Run",
				Registration = new RegistrationInfo
				{
					EventId = "e2", EventName = "Yela Night Run", Kind = EventKinds.Rally, Coordinator = "Ithilien", State = RegistrationStates.Open,
					ClosesUtc = DateTime.UtcNow.Date.AddDays(5).AddHours(20), EntryOpensUtc = DateTime.UtcNow.Date.AddDays(6).AddHours(19),
					Classes = new List<string> { "Ursa", "Cyclone", "Open" }, Registered = 14, MaxEntrants = 40
				}
			}
			: new EventReply { Ok = true, Detail = "(preview)" });
		public Task<(bool Ok, string Message)> LinkWithoutAccountAsync(string key, string name) => Task.FromResult((true, "(preview)"));
		public Task<(bool Ok, string Message)> ClaimWithoutAccountAsync(string key, string name, string? passphrase = null) => Task.FromResult((true, "(preview)"));
		public Task ConfirmReadyAsync() => Task.CompletedTask;
		public string? ServerAddress => "https://164-92-114-108.sslip.io";
		public Task<byte[]?> GetAsync(string path) => Task.FromResult<byte[]?>(null);
		public Task<(bool Ok, string Message)> PostAsync(string path, byte[] body) => Task.FromResult((true, "(preview)"));
		public string? LoginKey => "5b1c0e2a-1f4d-4c7e-9a1b-7d2e3f4a5b6c:preview-key:D8F7414B3239";
		public Task<(bool Ok, string Message)> UseLoginKeyAsync(string pairing) => Task.FromResult((true, "(preview)"));
		public Task<bool> EnsureConnectedAsync() => Task.FromResult(true);
		public Task<IReadOnlyList<(bool Ok, string Text)>> CheckUplinkAsync() => Task.FromResult<IReadOnlyList<(bool Ok, string Text)>>(new List<(bool, string)>
		{
			(true, "Server: https://164-92-114-108.sslip.io"), (true, "Web (HTTPS): answering in 84 ms"), (true, "Certificate: matches the one your login trusts"),
			(true, "Live link (MQTT, port 8883): connected"), (true, "Round trip: 61 ms"), (true, "Clock: in step with the server"), (true, "Signed in as Ithilien - lead coordinator")
		});
	}

	/// <summary>Previews: two news posts for Home ▸ News.</summary>
	public static List<NewsPost> DemoNews() => new()
	{
		new NewsPost { Id = "n1", Kind = NewsKinds.Event, Title = "Enduro Rally 2957: Round 1 entries are open", Body = "Six rounds across Stanton in Tumbril Cyclones. Register in the app with the event key from Discord.\n\nRound 1 runs on Daymar.",
			Fields = new List<NewsField> { new NewsField { Name = "Entries close", Value = "Fri 6 Feb, 18:00 UTC" }, new NewsField { Name = "Race day", Value = "Sat 7 Feb, 18:00 UTC" } },
			Url = "https://discord.gg/example", UrlLabel = "Rulebook on Discord", Pinned = true, PostedUtc = DateTime.UtcNow.AddHours(-2) },
		new NewsPost { Id = "n2", Kind = NewsKinds.Update, Title = "Uplink v1.5.2 is out", Body = "Race Control is for staff only now, and racers get one key box on Race for every event.", PostedUtc = DateTime.UtcNow.AddDays(-1) }
	};

	private sealed class PreviewPartySource : IPartySource
	{
		private readonly Dictionary<string, double> _km;

		public PreviewPartySource(PartyState state, PartyLocal local, Dictionary<string, double> km)
		{
			Party = state;
			Local = local;
			_km = km;
		}

		public PartyState? Party { get; }

		public bool Connected => true;

		public bool IsGuest => false;

		public string SelfUuid => "me";

		public PartyLocal Local { get; }

		public event Action? Changed;

		public Task<PartyReply> AskAsync(PartyRequest request)
		{
			Changed?.Invoke();
			return Task.FromResult(new PartyReply { Ok = true, Detail = "(preview)" });
		}

		public Task<(bool Ok, string Message)> JoinAsGuestAsync(string key, string name) => Task.FromResult((true, "(preview)"));

		public double? DistanceKm(string uuid) => _km.TryGetValue(uuid, out double k) ? k : null;
	}

	/// <summary>`--icons-preview`: every route icon, on dark ground and on bright (snow) ground, for checking how they read.</summary>
	public static void ShowIcons(Window? owner)
	{
		StackPanel all = new StackPanel
		{
			Spacing = 4.0,
			Margin = new Thickness(12.0)
		};
		foreach (string group in RouteIcons.Groups)
		{
			all.Children.Add(new TextBlock
			{
				Text = group.ToUpperInvariant(),
				FontSize = 11.0,
				FontWeight = FontWeight.Bold,
				Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
			});
			WrapPanel tiles = new WrapPanel();
			foreach (RouteIcon icon in RouteIcons.InGroup(group))
			{
				(byte r, byte g, byte b) = RouteColours.Rgb(icon.SuggestedColour ?? RouteColours.Default);
				IBrush fill = new SolidColorBrush(Color.FromRgb(r, g, b));
				StackPanel tile = new StackPanel
				{
					Width = 92.0,
					Spacing = 2.0,
					Margin = new Thickness(0.0, 0.0, 4.0, 4.0)
				};
				StackPanel pair = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					HorizontalAlignment = HorizontalAlignment.Center
				};
				pair.Children.Add(new Border
				{
					Background = new SolidColorBrush(Color.FromRgb(20, 26, 30)),
					Padding = new Thickness(4.0),
					Child = RouteIconControl.Create(icon, fill, Edge, 30.0)
				});
				pair.Children.Add(new Border
				{
					Background = new SolidColorBrush(Color.FromRgb(222, 230, 234)),
					Padding = new Thickness(4.0),
					Child = RouteIconControl.Create(icon, fill, Edge, 30.0)
				});
				tile.Children.Add(pair);
				tile.Children.Add(new TextBlock
				{
					Text = icon.Name,
					FontSize = 9.5,
					TextAlignment = TextAlignment.Center,
					TextWrapping = TextWrapping.Wrap
				});
				tiles.Children.Add(tile);
			}
			all.Children.Add(tiles);
		}
		Window window = new Window
		{
			Title = "Uplink · route icons",
			Width = 1000.0,
			Height = 720.0,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Content = new ScrollViewer
			{
				Content = all
			}
		};
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
	}

	/// <summary>CI: a figure-8 flight course in 3D, with a flown run checked against it (one breach in lap 2).</summary>
	public static void ShowFlight(Window? owner, Uplink.Panel.ViewModels.ShellViewModel shell, bool groundOnly = false, bool replay = false, bool stream = false)
	{
		var c0 = new Uplink.Contracts.Vec3(200, -105, 190);
		double r0 = Vec.Length(c0);
		Uplink.Contracts.Vec3 At(double e, double n, double upM) => NavMapProjection.Unproject(c0, e, n, r0 + upM / 1000.0);
		Uplink.Navigation.Flight.FlightGate G(string id, string name, double e, double n, double up = 50) { var p = At(e, n, up); return new Uplink.Navigation.Flight.FlightGate { Id = id, Name = name, X = p.X, Y = p.Y, Z = p.Z, RadiusM = 80 }; }
		var course = new Uplink.Navigation.Flight.FlightCourse
		{
			Name = "Figure 8 preview", Container = "OOC_Stanton_2b_Daymar",
			Gates = { G("S", "Start", 0, -3), G("M", "Crossover", 0, 0), G("A", "Loop 1", -2, 0, 120), G("B", "Loop 2", 2, 0, 20) },
			Steps = { "S", "M", "A", "M", "B", "M", "S" },
			Laps = new Uplink.Navigation.Flight.FlightLaps { From = 2, To = 5, Count = 3 }
		};
		course.Gates[0].Shape = "plane"; course.Gates[0].WidthM = 300; course.Gates[0].HeightM = 150;
		var ceiling = At(0, 0, 0);
		course.Limits.Add(new Uplink.Navigation.Flight.HeightLimit { Id = "h1", Name = "Ceiling", Kind = "ceiling", X = ceiling.X, Y = ceiling.Y, Z = ceiling.Z, OffsetM = 150, RadiusM = 2600 });
		course.Limits.Add(new Uplink.Navigation.Flight.HeightLimit { Id = "h2", Name = "Floor", Kind = "floor", X = ceiling.X, Y = ceiling.Y, Z = ceiling.Z, OffsetM = 0, RadiusM = 2600 });
		// v2.0.5: a fitted wall east of the course and a net over loop 1.
		Uplink.Navigation.Flight.BoundaryMark Mk(double e, double n, double up) { var p = At(e, n, up); return new Uplink.Navigation.Flight.BoundaryMark { X = p.X, Y = p.Y, Z = p.Z }; }
		course.Boundaries.Add(new Uplink.Navigation.Flight.FlightBoundary
		{
			Id = "b1", Name = "East Wall", Shape = "wall", Method = "points", Rule = "keep-out",
			Marks = { Mk(3.4, -2, 0), Mk(3.4, -2, 250), Mk(3.6, 0, 30), Mk(3.6, 0, 140), Mk(3.6, 0, 260), Mk(3.4, 2, 0), Mk(3.4, 2, 250) }
		});
		course.Boundaries.Add(new Uplink.Navigation.Flight.FlightBoundary
		{
			Id = "b2", Name = "Loop Net", Shape = "net", Rule = "stay-below", LevelKm = r0 + 0.3,
			Marks = { Mk(-3.4, -1.4, 200), Mk(-0.8, -1.4, 220), Mk(-0.8, 1.4, 260), Mk(-2, 0.6, 240), Mk(-3.4, 1.4, 230) }
		});
		var (path, _) = FlightCourseStore.Save(course);
		var run = new GhostRun { Name = "Figure 8 test run", Container = course.Container, Driver = "Preview", CreatedUtc = DateTime.UtcNow };
		var pts = new List<(double E, double N)>();
		void Ln(double e0, double n0, double e1, double n1) { int k = 60; for (int i = 0; i < k; i++) pts.Add((e0 + (e1 - e0) * i / k, n0 + (n1 - n0) * i / k)); }
		void Lp(double ce, bool left) { int k = 84; for (int i = 0; i < k; i++) { double a = 2 * Math.PI * i / k; pts.Add(left ? (ce + Math.Cos(a), Math.Sin(a)) : (ce - Math.Cos(a), Math.Sin(a))); } }
		Ln(0, -4, 0, 0);
		int lap2 = 0;
		for (int lap = 0; lap < 3; lap++) { if (lap == 1) lap2 = pts.Count; Lp(-1, true); Lp(1, false); }
		Ln(0, 0, 0, -4);
		for (int i = 0; i < pts.Count; i++)
		{
			double up = 60 + 40 * Math.Sin(i / 15.0) + (i >= lap2 + 20 && i < lap2 + 32 ? 140 : 0);
			var p = At(pts[i].E, pts[i].N, up);
			run.Samples.Add(new[] { i * 500.0, p.X, p.Y, p.Z });
		}
		run.FinishMs = (pts.Count - 1) * 500;
		// Made-up ground: a small area (about 1.2 km) with a 22 m hill, a 9 m hollow and a gentle slope, so the 1 m topo
		// lines and the 10 m majors are easy to see. Put in once per run (the preview runs twice: Flight Course and Maps).
		double Ground(double e, double n) => 22 * Math.Exp(-((e + 0.15) * (e + 0.15) + (n - 0.2) * (n - 0.2)) / 0.02) - 9 * Math.Exp(-((e - 0.3) * (e - 0.3) + (n + 0.25) * (n + 0.25)) / 0.012) + 6 * e;
		var grid = shell.Ground.Grid(course.Container);
		if (grid.Count == 0)
			for (double e = -0.6; e <= 0.6; e += 0.01)
				for (double n = -0.6; n <= 0.6; n += 0.01)
					if (Math.Abs(n - 0.45) > 0.06) grid.Add(At(e, n, Ground(e, n)), Uplink.Navigation.Terrain.GroundGrid.Driven);
		foreach (var (oldPath, old) in Uplink.Panel.TerrainStore.All().Where(x => x.Layer.Name == "Preview ridge pass").ToList()) Uplink.Panel.TerrainStore.Delete(oldPath);
		var rec = new Uplink.Navigation.Terrain.TerrainRecorder(Uplink.Navigation.Terrain.TerrainSource.Flown, course.Container, new Uplink.Navigation.Terrain.TerrainCaptureOptions { Peaks = false, Valleys = false, Edges = false });
		long t = 0;
		foreach (double n in new[] { 0.45, 0.48, 0.42 })
			for (double e = -0.6; e <= 0.6; e += 0.004)
				rec.Add(At(e, n, 120), course.Container, 120 - Ground(e, n), t += 50);
		Uplink.Panel.TerrainStore.Save(rec.ToLayer("Preview ridge pass"));
		// The installed example terrain is elsewhere on Daymar: leave it out of this small preview.
		foreach (var (_, ex) in Uplink.Panel.TerrainStore.All().Where(x => x.Layer.Name == Uplink.Panel.ExampleContent.TerrainName)) Uplink.Panel.TerrainStore.Hidden.Add(ex.Id);
		if (!Uplink.Panel.TerrainMarks.On(course.Container).Any())
		{
			var top = At(-0.15, 0.2, Ground(-0.15, 0.2));
			var low = At(0.3, -0.25, Ground(0.3, -0.25));
			var me = At(-0.45, -0.4, Ground(-0.45, -0.4));
			var hill = Uplink.Panel.TerrainMarks.Add(new Uplink.Panel.TerrainMark { Body = course.Container, Name = "Hill top", Kind = Uplink.Panel.TerrainMarkKinds.Peak, X = top.X, Y = top.Y, Z = top.Z });
			Uplink.Panel.TerrainMarks.Add(new Uplink.Panel.TerrainMark { Body = course.Container, Name = "Hollow", Kind = Uplink.Panel.TerrainMarkKinds.Valley, X = low.X, Y = low.Y, Z = low.Z });
			var stood = Uplink.Panel.TerrainMarks.Add(new Uplink.Panel.TerrainMark { Body = course.Container, Name = "Stood here", Kind = Uplink.Panel.TerrainMarkKinds.Point, X = me.X, Y = me.Y, Z = me.Z });
			// v1.5.4: a ridge feature through two of them, to show features in the preview.
			var ridge = Uplink.Panel.TerrainFeatures.Create(course.Container, Uplink.Panel.TerrainFeatureKinds.Ridge, "West ridge");
			Uplink.Panel.TerrainFeatures.Append(ridge.Id, stood.Id);
			Uplink.Panel.TerrainFeatures.Append(ridge.Id, hill.Id);
		}
		var view = new FlightCourseView(shell, groundOnly);
		Window window = new Window { Title = groundOnly ? "Uplink · Maps ▸ 3D (Terrain) preview" : "Uplink · Flight course preview", Width = 1280, Height = 800, Content = view };
		window.Opened += (object? _, EventArgs _) => Dispatcher.UIThread.Post(() => { if (path != null && !groundOnly) view.PreviewOpen(path, run, "M"); if (replay && path != null && !groundOnly) { Inputs(run); view.PreviewReplay(new[] { run, Rival(run) }, stream); } }, DispatcherPriority.Background);
		if (owner != null) window.Show(owner); else window.Show();
	}

	/// <summary>
	/// CI (Co-Pilot): flight practice on a figure 8 - one run flown in full (kept as the best), a second, faster one
	/// part-way round with a ceiling breach going on. Race ▸ Practice shows the card; the Flight HUD shows on its own.
	/// </summary>
	/// <summary>CI: made-up inputs for the preview run (a weave of pitch, yaw and strafe, boost on the straights).</summary>
	private static void Inputs(GhostRun run)
	{
		if (run.Samples.Count == 0) return;
		for (double ms = run.Samples[0][0]; ms <= run.Samples[^1][0]; ms += 50)
		{
			double t = ms / 1000;
			run.Inputs.Add(new Uplink.Navigation.Inputs.InputState(0.6 * Math.Sin(t / 3), 0.5 * Math.Cos(t / 4), 0.3 * Math.Sin(t / 2), 0.4 * Math.Sin(t / 5), 0.2 * Math.Cos(t / 6), 0.8, Math.Sin(t / 7) > 0.5 ? 1 : 0, 0).Row((long)ms));
		}
	}

	/// <summary>CI: a second run of the same course for the replay - a wider line, a little slower.</summary>
	private static GhostRun Rival(GhostRun run)
	{
		var other = new GhostRun { Name = "Earlier run", Container = run.Container, Driver = "Preview (earlier)", CreatedUtc = run.CreatedUtc.AddDays(-1), FinishMs = run.FinishMs + 6000 };
		for (int i = 0; i < run.Samples.Count; i++)
		{
			double[] s = run.Samples[i];
			double r = Math.Sqrt(s[1] * s[1] + s[2] * s[2] + s[3] * s[3]), k = (r + 0.03 * Math.Sin(i / 9.0)) / r;
			other.Samples.Add(new[] { s[0] * 1.04, s[1] * k + 0.04 * Math.Sin(i / 23.0), s[2] * k, s[3] * k });
		}
		return other;
	}

	public static void ShowFlightPractice(Window? owner, Uplink.Panel.ViewModels.ShellViewModel shell)
	{
		var c0 = new Uplink.Contracts.Vec3(200, -105, 190);
		double r0 = Vec.Length(c0);
		Uplink.Contracts.Vec3 At(double e, double n, double upM) => NavMapProjection.Unproject(c0, e, n, r0 + upM / 1000.0);
		Uplink.Navigation.Flight.FlightGate G(string id, string name, double e, double n, double up = 50) { var p = At(e, n, up); return new Uplink.Navigation.Flight.FlightGate { Id = id, Name = name, X = p.X, Y = p.Y, Z = p.Z, RadiusM = 120 }; }
		var course = new Uplink.Navigation.Flight.FlightCourse
		{
			Name = "Figure 8 practice preview", Container = "OOC_Stanton_2b_Daymar",
			Gates = { G("S", "Start / finish", 0, -3), G("M", "Crossover", 0, 0), G("A", "West loop", -2, 0, 80), G("B", "East loop", 2, 0, 60) },
			Steps = { "S", "M", "A", "M", "B", "M", "S" },
			Laps = new Uplink.Navigation.Flight.FlightLaps { From = 1, To = 4, Count = 3 }
		};
		var mid = At(0, 0, 0);
		course.Limits.Add(new Uplink.Navigation.Flight.HeightLimit { Id = "h1", Name = "Ceiling", Kind = "ceiling", X = mid.X, Y = mid.Y, Z = mid.Z, OffsetM = 150, RadiusM = 4000 });
		var (path, _) = FlightCourseStore.Save(course);
		var pts = new List<(double E, double N)>();
		void Ln(double e0, double n0, double e1, double n1) { int k = 60; for (int i = 0; i < k; i++) pts.Add((e0 + (e1 - e0) * i / k, n0 + (n1 - n0) * i / k)); }
		void Lp(double ce, bool left) { int k = 84; for (int i = 0; i < k; i++) { double a = 2 * Math.PI * i / k; pts.Add(left ? (ce + Math.Cos(a), Math.Sin(a)) : (ce - Math.Cos(a), Math.Sin(a))); } }
		Ln(0, -4, 0, 0);
		for (int lap = 0; lap < 3; lap++) { Lp(-1, true); Lp(1, false); }
		pts.Add((0, 0));
		Ln(0, 0, 0, -4);
		int breachFrom = 60 + 168 + 40;
		double Up(int i, bool breach) => 60 + 30 * Math.Sin(i / 15.0) + (breach && i >= breachFrom && i < breachFrom + 14 ? 160 : 0);
		DateTime t0 = DateTime.UtcNow.AddMinutes(-10);
		var run = shell.Flight;
		shell.ArmFlight(course, path);
		for (int i = 0; i < pts.Count; i++) { var p = At(pts[i].E, pts[i].N, Up(i, false)); run.Feed(p, course.Container, null, t0.AddMilliseconds(i * 500)); }
		if (run.AsBest() is { } best) FlightBests.Offer(course.Name, best);
		// The second run: 4% faster, stopped part-way round lap 2, above the ceiling right now.
		int upTo = breachFrom + 8;
		DateTime t1 = DateTime.UtcNow.AddMilliseconds(-upTo * 480);
		shell.ArmFlight(course, path);
		for (int i = 0; i <= upTo; i++) { var p = At(pts[i].E, pts[i].N, Up(i, true)); run.Feed(p, course.Container, null, t1.AddMilliseconds(i * 480)); }
		AppNavigator.Go("race", "practice");
		var hud = new FlightHudWindow { WindowStartupLocation = WindowStartupLocation.Manual, Position = new PixelPoint(560, 520) };
		DispatcherTimer tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
		tick.Tick += (object? _, EventArgs _) => hud.Display(FlightHudModel.Build(run, DateTime.UtcNow, 245, Up(upTo, true)));
		tick.Start();
		hud.Show();
	}

	/// <summary>CI: a mesh, contour lines and points in the terrain library.</summary>
	public static void SeedLibrary(Uplink.Panel.ViewModels.ShellViewModel? shell = null)
	{
		// In a window of its own, turned to the hill.
		if (shell != null)
			Dispatcher.UIThread.Post(() =>
			{
				FlightCourseView view = new FlightCourseView(shell, groundOnly: true);
				Window window = new Window { Title = "Co-Driver · Library preview", Width = 1010, Height = 700, Position = new PixelPoint(0, 0), Content = view };
				window.Opened += (object? _, EventArgs _) => Dispatcher.UIThread.Post(view.PreviewLibrary, DispatcherPriority.Background);
				window.Show();
			}, DispatcherPriority.Background);
		foreach (TerrainLibraryItem i in TerrainLibrary.All.ToList()) TerrainLibrary.Remove(i);
		var c = System.Globalization.CultureInfo.InvariantCulture;
		static double Hill(double x, double y) => 160 * Math.Exp(-(x * x + y * y) / 90000) + 25 * Math.Sin(x / 90) * Math.Cos(y / 70);
		var obj = new System.Text.StringBuilder();
		var dxf = new System.Text.StringBuilder("0\nSECTION\n2\nENTITIES\n");
		var xyz = new System.Text.StringBuilder();
		for (int r = 0; r <= 40; r++)
			for (int k = 0; k <= 40; k++)
			{
				double x = k * 25 - 500, y = r * 25 - 500;
				obj.Append(string.Format(c, "v {0} {1} {2:0.##}\n", x, y, Hill(x, y)));
				xyz.Append(string.Format(c, "{0} {1} {2:0.##}\n", x + 1100, y, Hill(x, y)));
				if (k > 0 && r % 4 == 0) dxf.Append(string.Format(c, "0\nLINE\n8\n0\n10\n{0}\n20\n{1}\n30\n{2:0.##}\n11\n{3}\n21\n{1}\n31\n{4:0.##}\n", x - 1125, y, Hill(x - 25, y), x - 1100, Hill(x, y)));
			}
		for (int r = 0; r < 40; r++)
			for (int k = 1; k <= 40; k++) obj.Append($"f {r * 41 + k} {r * 41 + k + 1} {r * 41 + k + 42} {r * 41 + k + 41}\n");
		Vec3 at = GlobeProjection.Place(40, -30, 295);
		TerrainLibrary.Add("Scan points.xyz", System.Text.Encoding.UTF8.GetBytes(xyz.ToString()), "OOC_Stanton_2b_Daymar", at);
		TerrainLibrary.Add("Topo lines.dxf", System.Text.Encoding.UTF8.GetBytes(dxf + "0\nENDSEC\n0\nEOF\n"), "OOC_Stanton_2b_Daymar", at);
		TerrainLibrary.Add("North hill.obj", System.Text.Encoding.UTF8.GetBytes(obj.ToString()), "OOC_Stanton_2b_Daymar", at);
	}

	/// <summary>CI: the Route Map with two demo routes as layers, editing on and a point selected.</summary>
	public static void ShowRouteMap(Window? owner) => ShowRouteMap(owner, false);

	/// <param name="globe">The globe with the lines on and one point on the far side.</param>
	public static void ShowRouteMap(Window? owner, bool globe)
	{
		string folder = Path.Combine(Path.GetTempPath(), "uplink-routemap-preview");
		if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
		RouteStore store = new RouteStore(folder);
		store.Load();
		RouteLayer a = store.Create("Daymar line A", null, "Daymar", "OOC_Stanton_2b_Daymar");
		RouteLayer b = store.Create("Daymar line B", null, "Daymar", "OOC_Stanton_2b_Daymar");
		string[] icons = { "start", "caution-2", "crest", "left", "water", "right", "finish" };
		for (int i = 0; i < icons.Length; i++)
		{
			double t = i * 0.6;
			a.Points.Add(new RoutePoint { Id = a.NewPointId(), Name = "A" + (i + 1) + " " + icons[i], Icon = icons[i], Colour = i == 1 ? "#FF8A3D" : "#7FE3FF", X = 200.0 + t, Y = -105.0 - t * 0.6, Z = 190.0 - t * 0.9, MarkedUtc = DateTime.UtcNow, HeightGuessed = i == 3 });
			b.Points.Add(new RoutePoint { Id = b.NewPointId(), Name = "B" + (i + 1), Icon = icons[i], X = 200.3 + t, Y = -105.2 - t * 0.5, Z = 189.8 - t * 0.95, MarkedUtc = DateTime.UtcNow });
		}
		if (globe)
		{
			// Spread over the moon: line A round it (the last points on the far side), line B near the pole.
			for (int i = 0; i < icons.Length; i++)
			{
				Vec3 pa = GlobeProjection.Place(-10 + i * 7, -60 + i * 32, 295), pb = GlobeProjection.Place(55 + (i % 2) * 8, -40 + i * 15, 295);
				(a.Points[i].X, a.Points[i].Y, a.Points[i].Z) = (pa.X, pa.Y, pa.Z);
				(b.Points[i].X, b.Points[i].Y, b.Points[i].Z) = (pb.X, pb.Y, pb.Z);
			}
		}
		store.Save(a, out string _);
		store.Save(b, out string _);
		RouteMapSettings.Set(new RouteMapSettings { Globe = globe, Layers = new() { new RouteMapLayer { RouteId = a.Id }, new RouteMapLayer { RouteId = b.Id, Opacity = 0.7 } }, Selected = 0 });
		RouteMapView view = new RouteMapView(new RoutesViewModel(store, () => null, () => null, (string _) => { }));
		Window window = new Window { Title = "Uplink · Route Map preview", Width = 1280, Height = 800, Content = view };
		window.Opened += (object? _, EventArgs _) => Dispatcher.UIThread.Post(() => view.PreviewSelect(a.Points[3].Id), DispatcherPriority.Background);
		if (owner != null) window.Show(owner); else window.Show();
	}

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
			("Leave Shubin north", "start", "#5BE37D", true, ""),
			("Rock garden", "caution-2", "#FF8A3D", true, "stay left of the big boulder"),
			("Blind crest", "crest", "#7FE3FF", true, ""),
			("Drop into canyon", "canyon", "#FF4D4D", true, "brake before the lip"),
			("Water at the valley floor", "water", "#4D8BFF", true, ""),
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
		// The v1.5 editor: a hazard attached to the crest (indented under it), two marks grouped, one locked.
		layer.Attach("p3", new RoutePoint { Id = "h1", Name = "Loose gravel past the crest", Icon = "hazard", Colour = "#FFB020", Note = "ease off the throttle", X = 202.2, Y = -107.1, Z = 188.0, MarkedUtc = DateTime.UtcNow, Unmarked = true });
		layer.GroupWith("p5", "p6");
		layer.Points[0].Locked = true;
		store.Save(layer, out string _);
		store.SetActive(layer.Id);
		// Obstacles not waypoints: the canyon shows with waypoints 1 through 2; then one unsaved edit, auto-save off.
		store.SetAutoSave(true);
		layer.ObstaclesAreWaypoints = false;
		layer.Points[layer.IndexOf("p4")].TieFrom = "p1";
		layer.Points[layer.IndexOf("p4")].TieTo = "p6";
		store.Save(layer, out string _);
		store.SetAutoSave(false);
		layer.Points[layer.IndexOf("p6")].Name = "Hard left at the ridge (edited)";
		store.Edited(layer, out string _);
		// A second route, so CI can click from one to the other (the v1.1.1 crash).
		RouteLayer second = store.Create("Shubin sprint", track?.Id, track?.Name ?? "Daymar", "OOC_Stanton_2b_Daymar");
		second.Points.Add(new RoutePoint { Id = second.NewPointId(), Name = "Start", Icon = "start", X = 126, Y = -149, Z = 221, MarkedUtc = DateTime.UtcNow });
		second.Points.Add(new RoutePoint { Id = second.NewPointId(), Name = "Finish", Icon = "finish", X = 127, Y = -150, Z = 222, MarkedUtc = DateTime.UtcNow });
		store.Save(second, out string _);
		if (Environment.GetCommandLineArgs().Contains("--select-route"))
		{
			int clicks = 0;
			DispatcherTimer click = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.0) };
			click.Tick += (object? _, EventArgs _) =>
			{
				// Click the other route in the list, back and forth, as a racer would.
				RoutesView.LastMade?.SelectForTest(clicks % 2 == 0 ? 1 : 0);
				if (++clicks >= 4) click.Stop();
			};
			click.Start();
		}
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
