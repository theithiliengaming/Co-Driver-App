using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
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
				Margin = new Thickness(14.0),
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

	/// <summary>`--icons-preview`: every route icon, on dark ground and on bright (snow) ground, for checking how they read.</summary>
	public static void ShowIcons(Window? owner)
	{
		StackPanel all = new StackPanel
		{
			Spacing = 4.0,
			Margin = new Thickness(10.0)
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
					Spacing = 1.0,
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
					FontSize = 10.0,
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
		store.Save(layer, out string _);
		store.SetActive(layer.Id);
		// Obstacles not waypoints: the canyon shows with waypoints 1 through 2; then one unsaved edit, auto-save off.
		store.SetAutoSave(true);
		layer.ObstaclesAreWaypoints = false;
		layer.Points[3].TieFrom = "p1";
		layer.Points[3].TieTo = "p6";
		store.Save(layer, out string _);
		store.SetAutoSave(false);
		layer.Points[5].Name = "Hard left at the ridge (edited)";
		store.Edited(layer, out string _);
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
