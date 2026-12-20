using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Navigation;
using Uplink.Panel.RallyCards;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel;

/// <summary>Where a status panel (party or team) sits on the game, and whether it is shown.</summary>
public sealed record GroupPanelPlace
{
	public bool Shown { get; init; }
	public ScreenAnchor Anchor { get; init; } = ScreenAnchor.MiddleLeft;
	public int PadX { get; init; } = 30;
	public int PadY { get; init; }
	/// <summary>1 = 280 pixels wide.</summary>
	public double Scale { get; init; } = 1.0;
}

/// <summary>The Party status and Team status panels on the game, kept in group-panels.json beside the app.</summary>
public sealed record GroupPanelsSettings
{
	public GroupPanelPlace Party { get; init; } = new() { Anchor = ScreenAnchor.MiddleLeft, PadX = 30, PadY = 0 };
	public GroupPanelPlace Team { get; init; } = new() { Anchor = ScreenAnchor.MiddleLeft, PadX = 30, PadY = 260 };

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "group-panels.json");

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true, Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } };

	public static GroupPanelsSettings Current { get; private set; } = Load();

	public static event Action? Changed;

	private static GroupPanelPlace Clean(GroupPanelPlace p) => p with { Scale = Math.Clamp(p.Scale, 0.6, 2.5), PadX = Math.Clamp(p.PadX, 0, 5000), PadY = Math.Clamp(p.PadY, 0, 5000) };

	private static GroupPanelsSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<GroupPanelsSettings>(File.ReadAllText(FilePath), Json) is { } s)
				return s with { Party = Clean(s.Party ?? new()), Team = Clean(s.Team ?? new()) };
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new GroupPanelsSettings();
	}

	public static void Set(GroupPanelsSettings settings)
	{
		Current = settings with { Party = Clean(settings.Party), Team = Clean(settings.Team) };
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}

/// <summary>A rectangle on the game, in pixels from the game window's top-left corner.</summary>
public readonly record struct OverlayRect(double X, double Y, double W, double H)
{
	public double Right => X + W;
	public double Bottom => Y + H;
}

/// <summary>
/// One panel Co-Driver draws on the game (Game HUD, route bar, Nav Map, race panel, Rally Cards, party and team status):
/// whether it is on, where it sits, its size, and what it is missing to work. Used by Panels / HUD and by Configure Screen Overlay.
/// </summary>
public sealed class OverlayPanel
{
	public required string Id { get; init; }
	public required string Name { get; init; }
	public required string What { get; init; }
	public required Func<bool> GetShown { get; init; }
	public required Action<bool> SetShown { get; init; }
	/// <summary>Where it sits now, on the game.</summary>
	public required Func<OverlayRect> GetRect { get; init; }
	/// <summary>Puts its top-left corner here (pixels from the game's top-left), at the scale given.</summary>
	public required Action<double, double, double> Place { get; init; }
	public required Func<double> GetScale { get; init; }
	public double MinScale { get; init; } = 0.5;
	public double MaxScale { get; init; } = 2.5;
	/// <summary>Its width and height in pixels at scale 1.</summary>
	public required Func<(double W, double H)> BaseSize { get; init; }
	/// <summary>What it needs to show anything, or null when it has it all.</summary>
	public required Func<string?> Problem { get; set; }
	/// <summary>False for the full-screen marker overlay: it is on or off, but not placed.</summary>
	public bool Placeable { get; init; } = true;
}

/// <summary>The panels Co-Driver can put on the game, and the joins between them (overlay-layout.json).</summary>
public static class OverlayPanels
{
	/// <summary>Real sizes of the open panel windows, in pixels, as the main window last saw them.</summary>
	private static readonly Dictionary<string, (double W, double H)> Seen = new(StringComparer.Ordinal);

	/// <summary>The main window reports each open panel's real size, so the layout editor draws it true.</summary>
	public static void Report(string id, double w, double h)
	{
		if (w > 4 && h > 4) Seen[id] = (w, h);
	}

	/// <summary>Asks the main window to close and remake one panel (its Refresh button).</summary>
	public static event Action<string>? RefreshRequested;

	public static void Refresh(string id) => RefreshRequested?.Invoke(id);

	/// <summary>The Game HUD was moved by the layout editor: the main window moves its window.</summary>
	public static event Action? HudMoved;

	/// <summary>The game's area on screen (the whole primary screen when the game isn't running).</summary>
	public static (double X, double Y, double W, double H, bool Found) Game(ShellViewModel shell, (double W, double H) screen)
	{
		var g = shell.GameRect;
		if (!g.Found) PanelScreen.MainDisplay = screen;
		var s = PanelScreen.Screen(g);
		return (s.X, s.Y, s.W, s.H, g.Found);
	}

	/// <summary>
	/// Moves every shown panel that is partly or wholly off the screen (or the game's window) back onto it, keeping its
	/// size. Returns how many moved.
	/// </summary>
	public static int BringOnScreen(ShellViewModel shell, (double W, double H) screen)
	{
		var game = Game(shell, screen);
		int moved = 0;
		foreach (OverlayPanel p in All(shell, screen).Where(p => p.Placeable && p.GetShown()))
		{
			OverlayRect r = p.GetRect();
			var area = AreaOf(game);
			var (left, top) = ScreenArea.KeepInside(new ScreenBox(area.X, area.Y, area.W, area.H), r.X, r.Y, r.W, r.H);
			if (Math.Abs(left - r.X) < 0.5 && Math.Abs(top - r.Y) < 0.5) continue;
			p.Place(Math.Round(left), Math.Round(top), Math.Clamp(p.GetScale(), p.MinScale, p.MaxScale));
			moved++;
		}
		return moved;
	}

	private static (double W, double H) SizeOf(string id, double scale, (double W, double H) at1)
	{
		if (Seen.TryGetValue(id, out var s)) return s;
		return (at1.W * scale, at1.H * scale);
	}

	/// <summary>The corner of the screen nearest a panel, so its pads stay positive.</summary>
	public static ScreenAnchor NearestAnchor(double left, double top, double w, double h, double gameW, double gameH)
	{
		double cx = left + w / 2, cy = top + h / 2;
		int col = cx < gameW / 3 ? 0 : cx > gameW * 2 / 3 ? 2 : 1;
		int row = cy < gameH / 3 ? 0 : cy > gameH * 2 / 3 ? 2 : 1;
		return (row, col) switch
		{
			(0, 0) => ScreenAnchor.TopLeft,
			(0, 1) => ScreenAnchor.TopCentre,
			(0, 2) => ScreenAnchor.TopRight,
			(1, 0) => ScreenAnchor.MiddleLeft,
			(1, 2) => ScreenAnchor.MiddleRight,
			(1, 1) => cy < gameH / 2 ? ScreenAnchor.TopCentre : ScreenAnchor.BottomCentre,
			(2, 0) => ScreenAnchor.BottomLeft,
			(2, 1) => ScreenAnchor.BottomCentre,
			_ => ScreenAnchor.BottomRight
		};
	}

	/// <summary>The panel area relative to the screen's top-left: inside the edge buffer.</summary>
	public static OverlayRect AreaOf((double X, double Y, double W, double H, bool Found) game)
	{
		var a = new ScreenBox(0, 0, game.W, game.H).Inset(OverlayExtras.Current.Buffer);
		return new OverlayRect(a.X, a.Y, a.W, a.H);
	}

	// Anchors and paddings are measured from the panel area's edges (inside the edge buffer), not the screen's.
	private static OverlayRect Anchored(ScreenAnchor anchor, int padX, int padY, (double X, double Y, double W, double H, bool Found) game, (double W, double H) size)
	{
		var a = AreaOf(game);
		var (left, top) = ScreenPlacement.Place(anchor, padX, padY, a.X, a.Y, a.W, a.H, size.W, size.H);
		return new OverlayRect(left, top, size.W, size.H);
	}

	private static (ScreenAnchor Anchor, int PadX, int PadY) PadsFor(double left, double top, (double W, double H) size, (double X, double Y, double W, double H, bool Found) game)
	{
		var a = AreaOf(game);
		var anchor = NearestAnchor(left - a.X, top - a.Y, size.W, size.H, a.W, a.H);
		var (padX, padY) = ScreenPlacement.PadFor(anchor, left, top, a.X, a.Y, a.W, a.H, size.W, size.H);
		return (anchor, Math.Max(0, padX), Math.Max(0, padY));
	}

	/// <summary>Every panel, wired to this Co-Driver's settings.</summary>
	public static IReadOnlyList<OverlayPanel> All(ShellViewModel shell, (double W, double H) screen)
	{
		var game = Game(shell, screen);
		var list = new List<OverlayPanel>();
		SettingsViewModel settings = shell.Settings;

		string? NoGame() => !shell.GameRect.Found ? "Star Citizen isn't running (or Co-Driver can't find its window)" : null;
		string? NoReader() => !shell.ReaderRunning ? "The screen reader is off - press START (Race page) so Co-Driver reads your position" : null;

		list.Add(new OverlayPanel
		{
			Id = "hud",
			Name = "Game HUD",
			What = "Time, next place, messages and the keys that work now",
			GetShown = () => settings.HudVisible,
			SetShown = on => settings.HudVisible = on,
			BaseSize = () => (360, 190),
			GetScale = () => settings.HudScale <= 0 ? 1.0 : settings.HudScale,
			MinScale = 0.5,
			MaxScale = 2.0,
			GetRect = () =>
			{
				var size = SizeOf("hud", settings.HudScale <= 0 ? 1 : settings.HudScale, (360, 190));
				var s = shell.CurrentSettings;
				return new OverlayRect(s.HudX - game.X, s.HudY - game.Y, size.W, size.H);
			},
			Place = (left, top, scale) =>
			{
				settings.HudScale = Math.Round(Math.Clamp(scale, 0.5, 2.0), 2);
				shell.RememberHudPosition(game.X + left, game.Y + top);
				HudMoved?.Invoke();
			},
			Problem = () => NoGame() ?? (shell.Core.TransponderLocked ? "Off for this transponder event" : null)
		});

		list.Add(new OverlayPanel
		{
			Id = "overlay",
			Name = "Game Overlay",
			What = "Markers over the game: your route, the track's places, your party",
			GetShown = () => settings.NavOverlayVisible,
			SetShown = on => settings.NavOverlayVisible = on,
			BaseSize = () => (game.W, game.H),
			GetScale = () => 1.0,
			GetRect = () => new OverlayRect(0, 0, game.W, game.H),
			Place = (_, _, _) => { },
			Placeable = false,
			Problem = () => NoGame() ?? NoReader() ?? (shell.Core.TransponderLocked ? "Off for this transponder event" : null)
		});

		RouteStore routes = shell.Routes;
		list.Add(new OverlayPanel
		{
			Id = "routebar",
			Name = "Route Bar",
			What = "Next route point: turn card, notes, and your place in a race",
			GetShown = () => routes.BarShown,
			SetShown = on => routes.SetBarShown(on),
			BaseSize = () => (620, 120),
			GetScale = () => routes.TurnScale,
			MinScale = 0.6,
			MaxScale = 2.0,
			GetRect = () =>
			{
				var size = SizeOf("routebar", routes.TurnScale, (620, 120));
				var a = AreaOf(game);
				double left = RouteBarPlacement.BarLeft(routes.BarAnchor, routes.BarOffsetX, a.X, a.W, size.W);
				return new OverlayRect(left, a.Y + routes.BarPadTop, size.W, size.H);
			},
			Place = (left, top, scale) =>
			{
				routes.SetBarScale(Math.Round(Math.Clamp(scale, 0.6, 2.0), 2));
				var size = SizeOf("routebar", routes.TurnScale, (620, 120));
				var a = AreaOf(game);
				double cx = left + size.W / 2 - a.X;
				RouteBarAnchor anchor = cx < a.W / 3 ? RouteBarAnchor.Left : cx > a.W * 2 / 3 ? RouteBarAnchor.Right : RouteBarAnchor.Centre;
				routes.SetBarPlacement(anchor, RouteBarPlacement.OffsetFor(anchor, left, a.X, a.W, size.W), (int)Math.Round(Math.Max(0, top - a.Y)));
			},
			Problem = () => NoGame() ?? (shell.Core.TransponderLocked ? "Off for this transponder event"
				: routes.Active == null ? "No route chosen - pick one under Routes ▸ My Routes (or Race ▸ Navigate)"
				: routes.Active.Points.Count == 0 ? "Your route has no points yet - mark some with the mark key"
				: NoReader())
		});

		// The route bar's three sections, each on or off by itself (they sit in the route bar, so they move with it).
		foreach (var (id, name, what, get, set) in new (string, string, string, Func<bool>, Action<bool>)[]
		{
			("position", "Route Bar · Position", "Your place: P1 of 1 on your own, against a saved run, in a party race or an event", () => routes.PlaceShown, on => routes.SetPlace(on)),
			("notes", "Route Bar · Notes", "The next point's note, in large type, from 1.5 km out", () => routes.NotesShown, on => routes.SetNotes(on)),
			("turn", "Route Bar · Turn Card", "The next point's turn card: direction and distance", () => routes.TurnShown, on => routes.SetTurn(on))
		})
		{
			list.Add(new OverlayPanel
			{
				Id = id,
				Name = name,
				What = what,
				GetShown = get,
				SetShown = set,
				BaseSize = () => (0, 0),
				GetScale = () => 1.0,
				GetRect = () => new OverlayRect(0, 0, 0, 0),
				Place = (_, _, _) => { },
				Placeable = false,
				Problem = () => !routes.BarShown ? "The route bar is off - switch Route Bar on" : NoGame() ?? (id != "position" && routes.Active == null ? "No route chosen - pick one under Race ▸ Navigate" : null)
			});
		}

		list.Add(new OverlayPanel
		{
			Id = "navmap",
			Name = "Nav Map",
			What = "A heading-up map of your route around you",
			GetShown = () => routes.NavMap.Shown,
			SetShown = on => routes.SetNavMap(routes.NavMap with { Shown = on }),
			BaseSize = () => (340, 340),
			GetScale = () => routes.NavMap.Size / 340.0,
			MinScale = 160 / 340.0,
			MaxScale = 1200 / 340.0,
			GetRect = () => Anchored(routes.NavMap.Anchor, routes.NavMap.PadX, routes.NavMap.PadY, game, (routes.NavMap.Size, routes.NavMap.Size)),
			Place = (left, top, scale) =>
			{
				int size = (int)Math.Round(Math.Clamp(scale * 340.0, 160, 1200));
				var (anchor, padX, padY) = PadsFor(left, top, (size, size), game);
				routes.SetNavMap(routes.NavMap with { Size = size, Anchor = anchor, PadX = padX, PadY = padY });
			},
			Problem = () => NoGame() ?? (shell.Core.TransponderLocked ? "Off for this transponder event"
				: shell.NavigationMap == null ? "No track chosen to navigate by - pick a track under Race ▸ Navigate"
				: NoReader())
		});

		list.Add(new OverlayPanel
		{
			Id = "racepanel",
			Name = "Race Panel",
			What = "Start number, STANDBY, 3·2·1·GO, your race clock and logged checkpoints",
			GetShown = () => RaceHudSettings.Current.Shown,
			SetShown = on => RaceHudSettings.Set(RaceHudSettings.Current with { Shown = on }),
			BaseSize = () => (460, 150),
			GetScale = () => RaceHudSettings.Current.Scale,
			MinScale = 0.5,
			MaxScale = 3.0,
			GetRect = () =>
			{
				var r = RaceHudSettings.Current;
				return Anchored(r.Anchor, r.PadX, r.PadY, game, SizeOf("racepanel", r.Scale, (460, 150)));
			},
			Place = (left, top, scale) =>
			{
				double sc = Math.Round(Math.Clamp(scale, 0.5, 3.0), 2);
				var (anchor, padX, padY) = PadsFor(left, top, (460 * sc, 150 * sc), game);
				RaceHudSettings.Set(RaceHudSettings.Current with { Scale = sc, Anchor = anchor, PadX = padX, PadY = padY });
			},
			Problem = () => NoGame() ?? (!shell.Core.IsConnected ? "Shows during an event, lobby or party race - you're not connected to the server"
				: shell.Core.Run == null ? "Shows during an event, lobby or party race - nothing to show right now" : null)
		});

		list.Add(new OverlayPanel
		{
			Id = "rallycards",
			Name = "Rally Cards",
			What = "Your own pace-note cards, flipped with hotkeys",
			GetShown = () => RallyCardsSettings.Current.WindowShown,
			SetShown = on => RallyCardsSettings.Set(RallyCardsSettings.Current with { WindowShown = on }),
			BaseSize = () => (320, 353),
			GetScale = () => RallyCardsSettings.Current.WindowSize / 320.0,
			MinScale = 0.5,
			MaxScale = 3.0,
			GetRect = () =>
			{
				var r = RallyCardsSettings.Current;
				var size = SizeOf("rallycards", r.WindowSize / 320.0, (320, 353));
				return new OverlayRect((r.WindowX ?? (int)(game.X + 40)) - game.X, (r.WindowY ?? (int)(game.Y + 120)) - game.Y, size.W, size.H);
			},
			Place = (left, top, scale) =>
			{
				RallyCardsSettings.Set(RallyCardsSettings.Current with
				{
					WindowSize = Math.Round(Math.Clamp(scale, 0.5, 3.0) * 320.0),
					WindowX = (int)Math.Round(game.X + left),
					WindowY = (int)Math.Round(game.Y + top)
				});
			},
			Problem = () =>
			{
				var r = RallyCardsSettings.Current;
				if (shell.Core.TransponderLocked && shell.Core.TransponderEvent is { RallyCards: false }) return "This event doesn't allow Rally Cards";
				var deck = r.DeckId == null ? null : RallyDeckStore.Find(r.DeckId);
				if (deck == null) return "No deck chosen - make one under Routes ▸ Rally Cards, then pick it";
				if (deck.Cards.Count == 0) return $"Your deck \"{deck.Name}\" has no cards yet";
				return null;
			}
		});

		list.Add(new OverlayPanel
		{
			Id = "tripmeter",
			Name = "Trip Meter",
			What = "Trip A and Trip B: distance driven, each reset to 0 when you like (allowed in blind and transponder events)",
			GetShown = () => TripMeterSettings.Current.Shown,
			SetShown = on => TripMeterSettings.Set(TripMeterSettings.Current with { Shown = on }),
			BaseSize = () => (Views.TripMeterWindow.BaseW, Views.TripMeterWindow.BaseH),
			GetScale = () => TripMeterSettings.Current.Scale,
			MinScale = 0.6,
			MaxScale = 3.0,
			GetRect = () =>
			{
				var t = TripMeterSettings.Current;
				var size = SizeOf("tripmeter", t.Scale, (Views.TripMeterWindow.BaseW, Views.TripMeterWindow.BaseH));
				return new OverlayRect((t.WindowX ?? (int)(game.X + 40)) - game.X, (t.WindowY ?? (int)(game.Y + game.H - 200)) - game.Y, size.W, size.H);
			},
			Place = (left, top, scale) => TripMeterSettings.Set(TripMeterSettings.Current with
			{
				Scale = Math.Round(Math.Clamp(scale, 0.6, 3.0), 2),
				WindowX = (int)Math.Round(game.X + left),
				WindowY = (int)Math.Round(game.Y + top)
			}),
			Problem = () => NoGame() ?? NoReader()
		});

		list.Add(new OverlayPanel
		{
			Id = "speedo",
			Name = "Speedometer",
			What = "A round speedometer in the Interstellar colours - the game's speed when telemetry sends it, otherwise worked out from your position",
			GetShown = () => SpeedometerSettings.Current.Shown,
			SetShown = on => SpeedometerSettings.Set(SpeedometerSettings.Current with { Shown = on }),
			BaseSize = () => (SpeedometerSettings.BaseSize, SpeedometerSettings.BaseSize),
			GetScale = () => SpeedometerSettings.Current.Scale,
			MinScale = 0.5,
			MaxScale = 3.0,
			GetRect = () =>
			{
				var t = SpeedometerSettings.Current;
				double size = SpeedometerSettings.BaseSize * t.Scale;
				return new OverlayRect((t.WindowX ?? (int)(game.X + game.W - size - 40)) - game.X, (t.WindowY ?? (int)(game.Y + game.H - size - 60)) - game.Y, size, size);
			},
			Place = (left, top, scale) => SpeedometerSettings.Set(SpeedometerSettings.Current with
			{
				Scale = Math.Round(Math.Clamp(scale, 0.5, 3.0), 2),
				WindowX = (int)Math.Round(game.X + left),
				WindowY = (int)Math.Round(game.Y + top)
			}),
			Problem = () => NoGame() ?? NoReader()
		});

		list.Add(new OverlayPanel
		{
			Id = "heading",
			Name = "Heading Tape",
			What = "A wide compass strip with your heading - ground vehicles lose the game's own",
			GetShown = () => HeadingTapeSettings.Current.Shown,
			SetShown = on => HeadingTapeSettings.Set(HeadingTapeSettings.Current with { Shown = on }),
			BaseSize = () => (HeadingTapeSettings.Current.Width / HeadingTapeSettings.Current.Scale, HeadingTapeSettings.BaseHeight),
			GetScale = () => HeadingTapeSettings.Current.Scale,
			MinScale = 0.6,
			MaxScale = 3.0,
			GetRect = () =>
			{
				var t = HeadingTapeSettings.Current;
				double h = HeadingTapeSettings.BaseHeight * t.Scale;
				return new OverlayRect((t.WindowX ?? (int)(game.X + (game.W - t.Width) / 2)) - game.X, (t.WindowY ?? (int)(game.Y + 12)) - game.Y, t.Width, h);
			},
			Place = (left, top, scale) =>
			{
				var t = HeadingTapeSettings.Current;
				double s = Math.Round(Math.Clamp(scale, 0.6, 3.0), 2);
				// Sizing in the editor keeps the tape's shape: width grows with the size.
				HeadingTapeSettings.Set(t with { Scale = s, Width = Math.Round(t.Width / t.Scale * s), WindowX = (int)Math.Round(game.X + left), WindowY = (int)Math.Round(game.Y + top) });
			},
			Problem = () => NoGame() ?? NoReader() ?? (shell.Nav.MapHeadingDeg == null ? "No heading yet - it shows once you're on a moon or planet and moving (or near a known point)" : null)
		});

		list.Add(new OverlayPanel
		{
			Id = "flighthud",
			Name = "Flight HUD",
			What = "Co-Pilot: flight practice clock, next gate (distance, up or down, turn), splits, altitude, TOO HIGH / TOO LOW",
			GetShown = () => FlightHudSettings.Current.Shown,
			SetShown = on => FlightHudSettings.Set(FlightHudSettings.Current with { Shown = on }),
			BaseSize = () => (FlightHudSettings.BaseWidth, FlightHudSettings.BaseHeight),
			GetScale = () => FlightHudSettings.Current.Scale,
			MinScale = 0.6,
			MaxScale = 3.0,
			GetRect = () =>
			{
				var f = FlightHudSettings.Current;
				double fw = FlightHudSettings.BaseWidth * f.Scale, fh = FlightHudSettings.BaseHeight * f.Scale;
				return new OverlayRect((f.WindowX ?? (int)(game.X + (game.W - fw) / 2)) - game.X, (f.WindowY ?? (int)(game.Y + game.H - fh - 140)) - game.Y, fw, fh);
			},
			Place = (left, top, scale) =>
				FlightHudSettings.Set(FlightHudSettings.Current with { Scale = Math.Round(Math.Clamp(scale, 0.6, 3.0), 2), WindowX = (int)Math.Round(game.X + left), WindowY = (int)Math.Round(game.Y + top) }),
			Problem = () => NoGame() ?? NoReader() ?? (shell.Flight.State == Uplink.Navigation.Flight.FlightRunState.Off ? "No flight course armed - Race ▸ Practice ▸ Flight course (it still shows altitude and heading)" : null)
		});

		list.Add(GroupPanel(shell, "party", "Party Status", "Your party: who's online, roles, distance, and party race standings",
			() => GroupPanelsSettings.Current.Party, p => GroupPanelsSettings.Set(GroupPanelsSettings.Current with { Party = p }), game,
			() => !shell.Core.IsConnected ? "Not connected to the server (Teams & Party connects you)"
				: shell.Core.Party is not { InParty: true } ? "You're not in a party - host or join one under Teams & Party" : null));

		list.Add(GroupPanel(shell, "team", "Team Status", "Your team in a team event: who's driving, members and roles, status reports",
			() => GroupPanelsSettings.Current.Team, p => GroupPanelsSettings.Set(GroupPanelsSettings.Current with { Team = p }), game,
			() => !shell.Core.IsConnected ? "Not connected to the server (Teams & Party connects you)"
				: (shell.Core.EventDesk?.Teams.Count ?? 0) == 0 ? "You're not in a team - make or join one under Teams & Party" : null));

		// The telemetry panels (Telemetry tab ▸ Dashboard): the player's own game telemetry, from this PC.
		foreach (TelemetryPanelInfo info in TelemetryPanelsSettings.All)
		{
			string tid = info.Id;
			list.Add(GroupPanel(shell, tid, "Telemetry · " + info.Name, info.What,
				() => TelemetryPanelsSettings.Current.Place(tid), p => TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current.WithPlace(tid, p)), game,
				() => shell.Telemetry.Status switch
				{
					Uplink.Telemetry.TelemetryStatus.Off => "Game telemetry is off - switch it on in the Telemetry tab ▸ Connection",
					Uplink.Telemetry.TelemetryStatus.Connected or Uplink.Telemetry.TelemetryStatus.Sample => null,
					_ => shell.Telemetry.StatusText
				}));
		}

		// An event in force can switch panels off.
		foreach (OverlayPanel p in list)
		{
			Func<string?> own = p.Problem;
			string id = p.Id;
			p.Problem = () => shell.Core.PanelBlockedBy(id) is { } ev ? $"Off for {ev} (the event's rules)" : own();
		}
		// No panel may sit over the debug text Co-Driver reads: it would hide the numbers from the reader.
		foreach (OverlayPanel p in list.Where(p => p.Placeable))
		{
			Func<string?> own = p.Problem;
			OverlayPanel panel = p;
			p.Problem = () => own() ?? (panel.GetShown() && CaptureZone(shell, game.W, game.H) is { } zone && Overlaps(panel.GetRect(), zone)
				? "It covers the debug text Co-Driver reads - move it (Configure Screen Overlay keeps panels off it)" : null);
		}
		return list;
	}

	/// <summary>
	/// Where the game's debug text (r_DisplayInfo) is read, relative to the game window, with a small margin - or null if
	/// it hasn't been found yet. Panels must stay off it.
	/// </summary>
	public static OverlayRect? CaptureZone(ShellViewModel shell, double gameW, double gameH = 0)
	{
		var s = shell.CurrentSettings;
		if (s.CaptureWidth <= 0 || s.CaptureHeight <= 0)
		{
			// Not found yet: keep panels off where it usually is (top right), sized to the monitor.
			var d = ScreenArea.DefaultDebugText(gameW, gameH > 0 ? gameH : gameW * 9.0 / 16.0);
			return new OverlayRect(d.X, d.Y, d.W, d.H);
		}
		const double margin = 8.0;
		// The box Co-Driver reads may be only the lines it needs; the debug text on screen runs on below them (r_DisplayInfo
		// fills about the top third), so the zone reaches down to the whole block - panels never sit on any of it (v1.4.2).
		double h = gameH > 0 ? gameH : gameW * 9.0 / 16.0;
		double bottom = Math.Max(s.CaptureOffsetY + s.CaptureHeight, ScreenArea.DefaultDebugText(gameW, h).H);
		return new OverlayRect(gameW + s.CaptureOffsetX - margin, s.CaptureOffsetY - margin, s.CaptureWidth + 2 * margin, bottom - s.CaptureOffsetY + 2 * margin);
	}

	public static bool Overlaps(OverlayRect a, OverlayRect b) =>
		a.X < b.X + b.W && b.X < a.X + a.W && a.Y < b.Y + b.H && b.Y < a.Y + a.H;

	private static OverlayPanel GroupPanel(ShellViewModel shell, string id, string name, string what, Func<GroupPanelPlace> get, Action<GroupPanelPlace> set,
		(double X, double Y, double W, double H, bool Found) game, Func<string?> problem) => new()
	{
		Id = id,
		Name = name,
		What = what,
		GetShown = () => get().Shown,
		SetShown = on => set(get() with { Shown = on }),
		BaseSize = () => (280, 200),
		GetScale = () => get().Scale,
		MinScale = 0.6,
		MaxScale = 2.5,
		GetRect = () => { var p = get(); return Anchored(p.Anchor, p.PadX, p.PadY, game, SizeOf(id, p.Scale, (280, 200))); },
		Place = (left, top, scale) =>
		{
			double sc = Math.Round(Math.Clamp(scale, 0.6, 2.5), 2);
			var size = SizeOf(id, sc, (280 * sc, 200 * sc));
			var (anchor, padX, padY) = PadsFor(left, top, size, game);
			set(get() with { Scale = sc, Anchor = anchor, PadX = padX, PadY = padY });
		},
		Problem = () => !shell.GameRect.Found ? "Star Citizen isn't running (or Co-Driver can't find its window)" : problem()
	};

	// ───────────────────────── joins (overlay-layout.json)

	private static string LayoutPath => Path.Combine(Uplink.Contracts.UserData.Folder, "overlay-layout.json");

	private sealed class LayoutFile
	{
		public List<List<string>> Groups { get; set; } = new();
	}

	/// <summary>Groups of panels joined into one (they move together, edge to edge).</summary>
	public static List<List<string>> LoadGroups()
	{
		try
		{
			if (File.Exists(LayoutPath) && JsonSerializer.Deserialize<LayoutFile>(File.ReadAllText(LayoutPath), new JsonSerializerOptions(JsonSerializerDefaults.Web)) is { } f)
				return f.Groups.Where(g => g.Count > 1).Select(g => g.Distinct().ToList()).ToList();
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new();
	}

	public static void SaveGroups(List<List<string>> groups)
	{
		try { File.WriteAllText(LayoutPath, JsonSerializer.Serialize(new LayoutFile { Groups = groups.Where(g => g.Count > 1).ToList() }, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true })); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
