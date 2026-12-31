using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Telemetry;

namespace Uplink.Panel.Views;

/// <summary>One look at the game's telemetry for the panels: every field by path, the snapshot and the event log.</summary>
public sealed class TelemetryData
{
	public static readonly TelemetryData Empty = new(new Dictionary<string, TelemetryField>(), null, Array.Empty<TelemetryEvent>(), TelemetryStatus.Off);

	public IReadOnlyDictionary<string, TelemetryField> Fields { get; }
	public TelemetrySnapshot? Snapshot { get; }
	public IReadOnlyList<TelemetryEvent> Events { get; }
	public TelemetryStatus Status { get; }

	private TelemetryData(IReadOnlyDictionary<string, TelemetryField> fields, TelemetrySnapshot? snapshot, IReadOnlyList<TelemetryEvent> events, TelemetryStatus status)
	{
		Fields = fields;
		Snapshot = snapshot;
		Events = events;
		Status = status;
	}

	public static TelemetryData From(GameTelemetryHub hub)
	{
		var map = new Dictionary<string, TelemetryField>();
		foreach (TelemetryField f in hub.Fields()) map[f.Path] = f;
		return new TelemetryData(map, hub.Latest, hub.Events(), hub.Status);
	}

	/// <summary>The sample frame as data (to measure a panel's real size before the game sends anything).</summary>
	public static TelemetryData Sample()
	{
		var (fields, snapshot) = GameTelemetryClient.SampleFrame();
		var map = new Dictionary<string, TelemetryField>();
		foreach (TelemetryField f in fields) map[f.Path] = f;
		return new TelemetryData(map, snapshot, Array.Empty<TelemetryEvent>(), TelemetryStatus.Sample);
	}

	public bool Live => Status is TelemetryStatus.Connected or TelemetryStatus.Stale or TelemetryStatus.Sample;

	/// <summary>The field's text, or "-".</summary>
	public string T(string path) => Fields.TryGetValue(path, out TelemetryField f) ? f.Text : "-";
	public double? N(string path) => Fields.TryGetValue(path, out TelemetryField f) ? f.Number : null;
	public bool Has(string prefix) => prefix.Length == 0 ? Live : Fields.Keys.Any(k => k.StartsWith(prefix, StringComparison.Ordinal));
}

/// <summary>
/// A telemetry panel: a title, readings, and "no data" when its part of the frame is missing. The same panel shows in
/// the Telemetry tab and on the game (a <see cref="TelemetryOverlayWindow"/>).
/// </summary>
public sealed class TelemetryModuleView : Border
{
	public const double PanelWidth = 320;

	private static readonly IBrush Orange = new ImmutableSolidColorBrush(Color.FromRgb(255, 145, 77));
	private static readonly IBrush Dim = new ImmutableSolidColorBrush(Color.FromArgb(190, 207, 233, 245));
	// v2.0.8 Glass look: cyan accents, hairline edges, a cut corner.
	internal static readonly Color GlassCyan = Color.FromRgb(95, 216, 245);
	private static readonly IBrush GlassTitle = new ImmutableSolidColorBrush(GlassCyan);
	private static readonly IBrush GlassEdge = new ImmutableSolidColorBrush(Color.FromArgb(87, 95, 216, 245));
	private static readonly IPen GlassCut = new ImmutablePen(new ImmutableSolidColorBrush(Color.FromArgb(150, 95, 216, 245)), 1);
	private const double Cut = 13;
	private readonly bool _glass;

	private readonly TelemetryPanelInfo _info;
	private readonly bool _plugin;
	private readonly StackPanel _body = new StackPanel { Spacing = 6 };
	private readonly TextBlock _missing = new TextBlock { FontSize = 11, Foreground = Dim, TextWrapping = TextWrapping.Wrap, IsVisible = false };
	private readonly List<Action<TelemetryData>> _updates = new();

	public string Id => _info.Id;

	/// <param name="across">v2.1.2: laid out for a bar across the screen (the Side Bar along the top or bottom).</param>
	public TelemetryModuleView(TelemetryPanelInfo info, bool onGame, bool across = false)
	{
		_info = info;
		if (PluginRuntime.Panel(info.Id) is { } plugin)
		{
			// A plugin's panel (the Dash, ...) draws itself, rim and all, and reads the game on its own clock.
			_plugin = true;
			Width = plugin.Width;
			Child = PluginRuntime.Make(plugin.View, info.Id);
			return;
		}
		Width = PanelWidth;
		TelemetryPanelsSettings settings = TelemetryPanelsSettings.Current;
		if (TelemetryPanelsSettings.Instruments)
		{
			// v2.1 Instruments look: dark glass in the theme's tint, a hairline edge, an accent tick, icon and title.
			TelemetryTheme t = TelemetryTheme.Current;
			Width = 300;
			CornerRadius = new CornerRadius(3);
			Color top = Color.FromUInt32(t.GlassTop), bottom = Color.FromUInt32(t.GlassBottom);
			if (!onGame) { top = Color.FromArgb(244, top.R, top.G, top.B); bottom = Color.FromArgb(250, bottom.R, bottom.G, bottom.B); }
			Background = new LinearGradientBrush
			{
				StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
				EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
				GradientStops = { new GradientStop(top, 0), new GradientStop(bottom, 1) }
			};
			BorderBrush = new ImmutableSolidColorBrush(Color.FromUInt32(t.Edge));
			BorderThickness = new Thickness(1);
			Padding = new Thickness(12, 10, 12, 12);
			_body.Spacing = 9;
			var title = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 7,
				Children =
				{
					new Border { Width = 3, Height = 12, Background = new ImmutableSolidColorBrush(Color.FromUInt32(t.Accent)), VerticalAlignment = VerticalAlignment.Center },
					new IconView(Instruments.IconOf(info.Id), 14, new ImmutableSolidColorBrush(Color.FromUInt32(t.Instrument))),
					new TextBlock { Text = info.Name.ToUpperInvariant(), FontSize = 11.5, FontWeight = FontWeight.SemiBold, LetterSpacing = 2.2, Foreground = new ImmutableSolidColorBrush(Color.FromUInt32(t.Title)), VerticalAlignment = VerticalAlignment.Center }
				}
			};
			Child = new StackPanel { Spacing = 9, Children = { title, _missing, _body } };
			if (info.Id.StartsWith("tele-i-", StringComparison.Ordinal))
				Instruments.Fill(this, info.Id, settings.LevelOf(info.Id), withVector: settings.ShowVector && !settings.VectorApart(onGame), across);
			else TelemetryModules.Fill(this, info.Id);
			return;
		}
		_glass = TelemetryPanelsSettings.Glass;
		if (_glass)
		{
			// See-through dark glass with a hairline edge; on the game its window blurs what's behind (Windows acrylic).
			CornerRadius = new CornerRadius(0);
			Background = new ImmutableSolidColorBrush(onGame ? Color.FromArgb(150, 8, 17, 26) : Color.FromArgb(240, 8, 17, 26));
			BorderBrush = GlassEdge;
			BorderThickness = new Thickness(1);
			Padding = new Thickness(12, 9, 12, 11);
		}
		else
		{
			CornerRadius = new CornerRadius(6);
			Background = new ImmutableSolidColorBrush(onGame ? Color.FromArgb(204, 5, 12, 13) : Color.FromArgb(255, 9, 17, 19));
			BorderBrush = Orange;
			BorderThickness = new Thickness(0, 3, 0, 0);
			Padding = new Thickness(12, 8, 12, 10);
		}
		ClipToBounds = true;
		var content = new StackPanel
		{
			Spacing = 6,
			Children =
			{
				new TextBlock { Text = info.Name.ToUpperInvariant(), FontSize = _glass ? 11.5 : 12, FontWeight = FontWeight.Bold, Foreground = _glass ? GlassTitle : Orange, LetterSpacing = _glass ? 2.2 : 1.2 },
				_missing,
				_body
			}
		};
		if (_glass)
		{
			// The edge line along the cut corner, top right (over the padding and the border).
			var grid = new Grid();
			grid.Children.Add(content);
			grid.Children.Add(new CutLine { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -(Padding.Top + 1), -(Padding.Right + 1), 0) });
			Child = grid;
		}
		else Child = content;
		TelemetryModules.Fill(this, info.Id);
	}

	protected override void OnSizeChanged(SizeChangedEventArgs e)
	{
		base.OnSizeChanged(e);
		if (!_glass) return;
		// The cut corner, top right.
		double w = e.NewSize.Width, h = e.NewSize.Height;
		var g = new StreamGeometry();
		using (var c = g.Open())
		{
			c.BeginFigure(new Point(0, 0), true);
			c.LineTo(new Point(w - Cut, 0));
			c.LineTo(new Point(w, Cut));
			c.LineTo(new Point(w, h));
			c.LineTo(new Point(0, h));
			c.EndFigure(true);
		}
		Clip = g;
	}

	/// <summary>The cut corner's edge line (Border.Render can't be overridden, so a small control draws it).</summary>
	private sealed class CutLine : Control
	{
		public CutLine() { Width = Cut + 1; Height = Cut + 1; IsHitTestVisible = false; }
		public override void Render(DrawingContext ctx) => ctx.DrawLine(GlassCut, new Point(0.5, 0.5), new Point(Cut + 0.5, Cut + 0.5));
	}

	private (bool L, bool T, bool R, bool B) _joined;

	/// <summary>
	/// v2.1 Instruments: panels that touch on the game read as one glass frame - the shared edge
	/// is drawn once, a hairline, and the corners there are square.
	/// </summary>
	public void SetJoined(bool left, bool top, bool right, bool bottom)
	{
		if (!TelemetryPanelsSettings.Instruments || _plugin || _joined == (left, top, right, bottom)) return;
		_joined = (left, top, right, bottom);
		BorderThickness = new Thickness(left ? 0 : 1, top ? 0 : 1, 1, 1);
		const double r = 3;
		CornerRadius = new CornerRadius(left || top ? 0 : r, right || top ? 0 : r, right || bottom ? 0 : r, left || bottom ? 0 : r);
	}

	internal void Add(Control view, Action<TelemetryData> update)
	{
		_body.Children.Add(view);
		_updates.Add(update);
	}

	public void Update(TelemetryData d)
	{
		if (_plugin) return;
		// Vector reads your stick and keys, not the game.
		bool has = _info.Part == "inputs" || d.Has(_info.Part);
		_missing.IsVisible = !has;
		_missing.Text = !d.Live ? "No telemetry - " + (d.Status == TelemetryStatus.Off ? "switch it on in the Telemetry tab ▸ Connection" : TelemetryText.Status(d.Status)) : "No data now · shows " + _info.Missing.ToLowerInvariant();
		_body.Opacity = has ? 1.0 : 0.35;
		if (!has && _info.Part.Length > 0 && !TelemetryPanelsSettings.Instruments) return;
		foreach (Action<TelemetryData> u in _updates) u(d);
	}
}

/// <summary>What each telemetry panel holds. Paths are CIG's schema (sc.game.telemetry.v1).</summary>
internal static class TelemetryModules
{
	private const string V = "vehicle.state.";
	private const string FI = V + "flight.instruments.";
	private const string FS = V + "flight.settings.";
	private const string FSt = V + "flight.state.";
	private const string A = "actor.state.";
	private const string AV = "actor.vitals.";
	private const string AE = "actor.environment.";
	private const string C = A + "tracked_contract.details.";
	private const string GD = "game.debug.";
	private const string Q = V + "quantum_travel.";

	private static readonly IBrush Text = new ImmutableSolidColorBrush(Color.FromRgb(232, 236, 238));
	private static readonly IBrush Dim = new ImmutableSolidColorBrush(Color.FromArgb(190, 207, 233, 245));
	private static readonly IBrush Faint = new ImmutableSolidColorBrush(Color.FromArgb(110, 207, 233, 245));
	private static readonly IBrush OrangeAccent = new ImmutableSolidColorBrush(Color.FromRgb(255, 145, 77));
	private static readonly IBrush CyanAccent = new ImmutableSolidColorBrush(Color.FromRgb(95, 216, 245));
	/// <summary>The panels' accent: orange, or cyan in the Glass look.</summary>
	private static IBrush Accent => TelemetryPanelsSettings.Glass ? CyanAccent : OrangeAccent;
	private static readonly IBrush Good = new ImmutableSolidColorBrush(Color.FromRgb(95, 224, 160));
	private static readonly IBrush Warn = new ImmutableSolidColorBrush(Color.FromRgb(255, 214, 102));
	private static readonly IBrush Bad = new ImmutableSolidColorBrush(Color.FromRgb(255, 107, 107));
	private static readonly IBrush Inset = new ImmutableSolidColorBrush(Color.FromArgb(40, 207, 233, 245));
	private static readonly IBrush Track = new ImmutableSolidColorBrush(Color.FromArgb(50, 207, 233, 245));

	public static void Fill(TelemetryModuleView m, string id)
	{
		switch (id)
		{
			case "tele-flight":
				Readings(m,
					("SPEED", d => d.N(FI + "speed") is double s ? $"{s:0} m/s" : "-", true),
					("HEADING", d => d.N(FI + "heading") is double h ? ((int)Math.Round(h) % 360).ToString("000", CultureInfo.InvariantCulture) + "°" : "-", true),
					("KM/H", d => d.N(FI + "speed") is double s ? $"{s * 3.6:0}" : "-", false),
					("ALTITUDE", d => d.N(FI + "altitude") is double a ? Metres(a) : "-", false),
					("ABOVE GROUND", d => d.N(FI + "radar_altitude") is double r ? Metres(r) : "-", false),
					("CLIMB", d => d.N(FI + "vertical_speed_indicator") is double v ? $"{v:+0.0;-0.0;0.0} m/s" : "-", false),
					("G", d => d.N(FI + "g_meter.current") is double g ? $"{g:0.0}" : "-", false),
					("PEAK G", d => d.N(FI + "g_meter.max") is double g ? $"{g:0.0}" : "-", false),
					("AIR DENSITY", d => d.N(FI + "atmospheric_density") is double a ? $"{a:0.00}" : "-", false));
				Chips(m,
					("LANDED", d => Bool(d, FSt + "is_landed")),
					("GEAR " + "", d => Deploy(d, FSt + "gear")),
					("VTOL", d => Deploy(d, FSt + "vtol")),
					("TRANSFORM", d => Deploy(d, FSt + "transformation")));
				break;

			case "tele-vehicle":
				Big(m, d => d.T(V + "name"));
				Line(m, "Maker · type", d => d.T(V + "manufacturer") + " · " + d.T(V + "type"));
				Bar(m, "Health", d => d.N(V + "health"), d => d.N(V + "health") is double h ? $"{h * 100:0}%" : "-");
				Line(m, "Master mode", d => d.T(V + "master_mode.mode") + (d.N(V + "master_mode.spooled") == 0 ? " · spooling" : ""));
				Line(m, "Doors", d => d.T(V + "doors.open_state") + " · " + d.T(V + "doors.lock_state"));
				Chips(m, ("LIGHTS", d => Bool(d, V + "lights_enabled")));
				break;

			case "tele-assists":
				Chips(m,
					("COUPLED", d => Avail(d, "ifcs_coupled")), ("ESP", d => Avail(d, "ifcs_esp")), ("GRAV COMP", d => Avail(d, "ifcs_gravity_compensation")),
					("G-SAFE", d => Avail(d, "ifcs_g_safe")), ("CRUISE", d => Avail(d, "ifcs_cruise_mode")), ("SPEED LIMIT", d => Avail(d, "ifcs_speed_limiter")),
					("PROX ASSIST", d => Avail(d, "ifcs_proximity_assist")), ("PROX LANDING", d => Avail(d, "ifcs_proximity_assist_landing")), ("STABILITY", d => Avail(d, "ifcs_stability")),
					("IFCS CORE", d => Avail(d, "ifcs_core")), ("WIND COMP", d => Avail(d, "ifcs_wind_compensation")), ("COMMAND", d => Avail(d, "ifcs_command_behaviour")),
					("NIGHT VISION", d => Bool(d, FS + "flight_light_amplification")), ("ADV HUD NAV", d => Bool(d, FS + "advanced_hud_enabled_nav")), ("ADV HUD SCM", d => Bool(d, FS + "advanced_hud_enabled_scm")));
				Note(m, "Green: on · gray: off · faint: this ship doesn't have it");
				break;

			case "tele-warnings":
				Lights(m, ("PWR", "pwr"), ("WPN", "wpn"), ("THR", "thr"), ("SHLD", "shld"), ("COOL", "cool"), ("QDRV", "qdrv"), ("RADR", "radr"), ("PROX", "prox"), ("HIT", "hit"), ("MISL", "misl"));
				break;

			case "tele-power":
				// v2.0.8: the ship's power at a glance: warning lights, which systems
				// have power, the shields round the ship, boost left.
				Lights(m, ("PWR", "pwr"), ("WPN", "wpn"), ("THR", "thr"), ("SHLD", "shld"), ("COOL", "cool"), ("QTM", "qdrv"), ("RADR", "radr"), ("PROX", "prox"), ("HIT", "hit"), ("MISL", "misl"));
				Tiles(m,
					("POWER PLANT", V + "power.powerplants"), ("ENGINES", V + "power.engines"), ("WEAPONS", V + "power.weapons"),
					("SHIELD GEN", V + "power.shield_generators"), ("EMITTERS", V + "power.shield_emitters"), ("COOLERS", V + "power.coolers"),
					("LIFE SUPPORT", V + "power.life_support"), ("GRAVITY", V + "power.gravity_generators"), ("SENSORS", V + "power.sensors"));
				ShieldRing(m);
				Segments(m, "BOOST", d => d.N(FI + "boost.reserves"), d => d.N(FI + "boost.critical") == 1, d => d.N(FI + "boost.engaged") == 1);
				Bar(m, "Health", d => d.N(V + "health"), d => d.N(V + "health") is double h ? $"{h * 100:0}%" : "-");
				break;

			case "tele-shields":
				Bar(m, "Shields", d => d.N(V + "shields.level"), d => d.N(V + "shields.level") is double s ? $"{s * 100:0}%" : "none");
				for (int i = 0; i < 4; i++)
				{
					int face = i;
					Bar(m, d => FaceName(d, face), d => d.N($"{V}shields.faces[{face}]"), d => Pct(d.N($"{V}shields.faces[{face}]")), hideWhenMissing: true);
				}
				Chips(m,
					("POWER PLANT", d => Bool(d, V + "power.powerplants")), ("ENGINES", d => Bool(d, V + "power.engines")), ("WEAPONS", d => Bool(d, V + "power.weapons")),
					("COOLERS", d => Bool(d, V + "power.coolers")), ("LIFE SUPPORT", d => Bool(d, V + "power.life_support")), ("GRAVITY", d => Bool(d, V + "power.gravity_generators")),
					("SENSORS", d => Bool(d, V + "power.sensors")), ("SHIELD GEN", d => Bool(d, V + "power.shield_generators")), ("EMITTERS", d => Bool(d, V + "power.shield_emitters")));
				break;

			case "tele-fuel":
				Bar(m, "Hydrogen", d => d.N(FI + "hydrogen_fuel"), d => Pct(d.N(FI + "hydrogen_fuel")));
				Bar(m, "Quantum", d => d.N(FI + "quantum_fuel"), d => Pct(d.N(FI + "quantum_fuel")) is "-" ? "none" : Pct(d.N(FI + "quantum_fuel")));
				Bar(m, "Boost left", d => d.N(FI + "boost.reserves"), d => Pct(d.N(FI + "boost.reserves")));
				Bar(m, "Boost now", d => d.N(FI + "boost.output"), d => Pct(d.N(FI + "boost.output")));
				Chips(m, ("BOOSTING", d => Bool(d, FI + "boost.engaged")), ("BOOST CRITICAL", d => d.N(FI + "boost.critical") == 1 ? Chip.Bad : Chip.Off));
				break;

			case "tele-quantum":
				Big(m, d => d.T(Q + "state"));
				Bar(m, "Spool", d => d.N(Q + "spool_ratio"), d => Pct(d.N(Q + "spool_ratio")));
				Bar(m, "Calibration", d => d.N(Q + "calibration_ratio"), d => Pct(d.N(Q + "calibration_ratio")));
				Line(m, "Destination", d => d.T(Q + "destination.display_name"));
				Line(m, "Time left", d => d.N(Q + "eta_seconds") is double s ? Clock(s) : "-");
				Line(m, "Distance left", d => d.N(Q + "remaining_distance_m") is double r ? Distance(r) : "-");
				break;

			case "tele-weapons":
				Line(m, "Group", d => d.T("weapons.preset_name"));
				Weapons(m);
				Chips(m, ("GIMBALS LOCKED", d => Bool(d, "weapons.settings.gimbals_locked")), ("STAGGERED", d => Bool(d, "weapons.settings.staggered_fire")));
				break;

			case "tele-pilot":
				Big(m, d => d.T(A + "player_name"));
				Line(m, "Now", d => d.T(A + "locomotion") + (d.Fields.ContainsKey(A + "crew_role") && d.T(A + "crew_role") != "UNSPECIFIED" ? " · " + d.T(A + "crew_role") : ""));
				Line(m, "Seat · mode", d => d.T(A + "seat_name") + " · " + d.T(A + "operator_mode"));
				Line(m, "Location", d => d.Snapshot is { Location.Count: > 0 } s ? string.Join(" ▸ ", s.Location.Skip(Math.Max(0, s.Location.Count - 3))) : "-");
				Line(m, "Jurisdiction", d => d.T(A + "location.jurisdiction.display_name") + (d.N(A + "location.armistice_zone") == 1 ? " · ARMISTICE" : ""));
				Line(m, "CrimeStat", d => d.T(A + "crime_stat"));
				Line(m, "Credits", d => d.N(A + "uec_balance") is double u ? u.ToString("N0", CultureInfo.InvariantCulture) + " aUEC" : "-");
				break;

			case "tele-vitals":
				Bar(m, "Health", d => Ratio(d, AV + "health"), d => d.T(AV + "health.current"));
				Bar(m, "Oxygen", d => Ratio(d, AV + "oxygen"), d => Ratio(d, AV + "oxygen") is double r ? $"{r * 100:0}%" : "-");
				Bar(m, "Hunger", d => Ratio(d, AV + "hunger"), d => d.T(AV + "hunger.current"));
				Bar(m, "Thirst", d => Ratio(d, AV + "thirst"), d => d.T(AV + "thirst.current"));
				Readings(m,
					("BODY TEMP", d => d.N(AV + "body_temperature.current") is double t ? $"{t:0.0}°C" : "-", false),
					("HEART", d => d.N(AV + "heart_rate") is double h ? $"{h:0} bpm" : "-", false),
					("GRAVITY", d => d.N(AV + "gravity") is double g ? $"{g:0.00} G" : "-", false),
					("PRESSURE", d => d.N(AV + "pressure") is double p ? $"{p:0.00} atm" : "-", false),
					("OUTSIDE", d => d.N(AE + "external_temperature") is double t ? $"{t:0}°C" : "-", false),
					("RADIATION", d => d.N(AE + "ambient_radiation_rate") is double r ? $"{r:0.000}" : "-", false));
				Chips(m, ("BREATHABLE AIR", d => Bool(d, AE + "breathable_atmosphere")), ("INTOXICATED", d => d.N(AV + "intoxication_level") is double x && x > 0 ? (x >= 3 ? Chip.Bad : Chip.Warn) : Chip.Off));
				break;

			case "tele-contract":
				Big(m, d => d.T(C + "title"));
				Line(m, "From", d => d.T(C + "giver_name"));
				Line(m, "Now", d => d.T(C + "current_objective.text"));
				Bar(m, "Objectives", d => d.N(C + "objectives_total") is double t && t > 0 ? (d.N(C + "objectives_completed") ?? 0) / t : null,
					d => $"{d.N(C + "objectives_completed") ?? 0:0} of {d.N(C + "objectives_total") ?? 0:0}");
				Line(m, "Time left", d => d.N(C + "ends_at_unix_ms") is double end ? Clock((end - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 1000.0) : "no limit");
				break;

			case "tele-game":
				Line(m, "Game", d => TelemetryText.GameWord(d.Snapshot, DateTime.UtcNow)?.ToUpperInvariant() ?? d.T("game.state"));
				Line(m, "Mode", d => d.T("game.game_mode"));
				Readings(m,
					("FPS", d => d.N(GD + "fps") is double f ? $"{f:0}" : "-", true),
					("FRAME", d => d.N(GD + "frame_time_ms") is double f ? $"{f:0.0} ms" : "-", false),
					("GPU", d => d.N(GD + "gpu_ms") is double f ? $"{f:0.0} ms" : "-", false),
					("MAIN", d => d.N(GD + "main_thread_ms") is double f ? $"{f:0.0} ms" : "-", false),
					("RENDER", d => d.N(GD + "render_thread_ms") is double f ? $"{f:0.0} ms" : "-", false),
					("VRAM", d => d.N(GD + "vram.used_mb") is double u ? $"{u / 1024:0.0}/{(d.N(GD + "vram.budget_mb") ?? 0) / 1024:0.0} GB" : "-", false),
					("PING", d => d.N(GD + "network.ping_ms") is double p ? $"{p:0} ms" : "-", false),
					("LOSS", d => d.N(GD + "network.packet_loss_percent") is double p ? $"{p:0.0}%" : "-", false),
					("SERVER FPS", d => d.N(GD + "server.fps") is double f ? $"{f:0}" : "-", false));
				Line(m, "Shard", d => d.Fields.ContainsKey(GD + "shard_name") ? d.T(GD + "shard_name") : d.T(GD + "shard_id"));
				Note(m, "FPS, frame times, VRAM, ping and shard need Game Telemetry Debug Info: Yes in the game's options.");
				break;

			case "tele-events":
				Events(m);
				break;
		}
	}

	// ───────────────────────── pieces

	internal enum Chip { None, Off, On, Warn, Bad }

	internal static Chip Bool(TelemetryData d, string path) => d.N(path) is double v ? (v != 0 ? Chip.On : Chip.Off) : Chip.None;

	/// <summary>An IFCS setting: on (active), off (can be switched on), none (this ship doesn't have it).</summary>
	internal static Chip Avail(TelemetryData d, string name) =>
		d.N(FS + name + ".enabled") == 1 ? (d.N(FS + name + ".active") == 1 ? Chip.On : Chip.Off) : Chip.None;

	internal static Chip Deploy(TelemetryData d, string path) => d.T(path) switch
	{
		"DEPLOYED" => Chip.On,
		"DEPLOYING" or "RETRACTING" => Chip.Warn,
		"RETRACTED" => Chip.Off,
		_ => Chip.None
	};

	internal static double? Ratio(TelemetryData d, string gauge) =>
		d.N(gauge + ".current") is double c && d.N(gauge + ".max") is double mx && mx > 0 ? c / mx : null;

	internal static string FaceName(TelemetryData d, int i)
	{
		int count = Enumerable.Range(0, 4).Count(k => d.Fields.ContainsKey($"{V}shields.faces[{k}]"));
		string[] names = count switch { 1 => new[] { "Bubble" }, 2 => new[] { "Front", "Back" }, _ => new[] { "Front", "Back", "Left", "Right" } };
		return i < names.Length ? names[i] : "Face " + (i + 1);
	}

	internal static string Pct(double? r) => r is double v ? $"{v * 100:0}%" : "-";
	internal static string Metres(double m) => Math.Abs(m) >= 10000 ? $"{m / 1000:0.0} km" : $"{m:0} m";
	internal static string Distance(double m) => m >= 1e9 ? $"{m / 1e9:0.00} Gm" : m >= 1e6 ? $"{m / 1e6:0.00} Mm" : m >= 1000 ? $"{m / 1000:0.0} km" : $"{m:0} m";
	internal static string Clock(double seconds)
	{
		if (seconds <= 0) return "0:00";
		var t = TimeSpan.FromSeconds(seconds);
		return t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{t.Minutes}:{t.Seconds:00}";
	}

	private static TextBlock Small(string text, IBrush? brush = null) => new TextBlock { Text = text, FontSize = 10, Foreground = brush ?? Dim, LetterSpacing = 0.8 };

	private static void Note(TelemetryModuleView m, string text) =>
		m.Add(new TextBlock { Text = text, FontSize = 10.5, Foreground = Faint, TextWrapping = TextWrapping.Wrap }, _ => { });

	private static void Big(TelemetryModuleView m, Func<TelemetryData, string> value)
	{
		TextBlock t = new TextBlock { FontSize = 17, FontWeight = FontWeight.Bold, Foreground = Accent, TextTrimming = TextTrimming.CharacterEllipsis };
		m.Add(t, d => t.Text = value(d));
	}

	private static void Line(TelemetryModuleView m, string label, Func<TelemetryData, string> value)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("100,*") };
		g.Children.Add(new TextBlock { Text = label, FontSize = 11.5, Foreground = Dim, VerticalAlignment = VerticalAlignment.Center });
		TextBlock v = new TextBlock { FontSize = 12.5, Foreground = Text, TextAlignment = TextAlignment.Right, TextTrimming = TextTrimming.CharacterEllipsis };
		ToolTip.SetTip(v, null);
		Grid.SetColumn(v, 1);
		g.Children.Add(v);
		m.Add(g, d => { v.Text = value(d); ToolTip.SetTip(v, v.Text); });
	}

	private static void Readings(TelemetryModuleView m, params (string Label, Func<TelemetryData, string> Value, bool Accent)[] items)
	{
		UniformGrid grid = new UniformGrid { Columns = 3 };
		var ups = new List<Action<TelemetryData>>();
		foreach (var (label, value, accent) in items)
		{
			TextBlock v = new TextBlock { FontSize = 16, FontWeight = FontWeight.Bold, Foreground = accent ? Accent : Text, TextTrimming = TextTrimming.CharacterEllipsis };
			grid.Children.Add(new Border
			{
				Background = Inset,
				CornerRadius = new CornerRadius(3),
				Margin = new Thickness(0, 0, 3, 3),
				Padding = new Thickness(6, 4),
				Child = new StackPanel { Spacing = 1, Children = { Small(label), v } }
			});
			ups.Add(d => v.Text = value(d));
		}
		m.Add(grid, d => { foreach (var u in ups) u(d); });
	}

	private static void Bar(TelemetryModuleView m, string label, Func<TelemetryData, double?> ratio, Func<TelemetryData, string> text) =>
		Bar(m, _ => label, ratio, text, hideWhenMissing: false);

	private static void Bar(TelemetryModuleView m, Func<TelemetryData, string> label, Func<TelemetryData, double?> ratio, Func<TelemetryData, string> text, bool hideWhenMissing)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("90,*,90"), Margin = new Thickness(0, 1) };
		TextBlock name = new TextBlock { FontSize = 11.5, Foreground = Dim, VerticalAlignment = VerticalAlignment.Center };
		Border track = new Border { Height = 6, Background = Track, CornerRadius = new CornerRadius(2), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0) };
		Border fill = new Border { Height = 6, CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Left, Background = Good };
		track.Child = fill;
		TextBlock value = new TextBlock { FontSize = 12, Foreground = Text, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
		g.Children.Add(name);
		Grid.SetColumn(track, 1);
		g.Children.Add(track);
		Grid.SetColumn(value, 2);
		g.Children.Add(value);
		m.Add(g, d =>
		{
			double? r = ratio(d);
			if (hideWhenMissing) g.IsVisible = r != null;
			double v = Math.Clamp(r ?? 0, 0, 1);
			double width = Math.Max(0, track.Bounds.Width);
			fill.Width = width * v;
			fill.Background = r == null ? Track : v < 0.2 ? Bad : v < 0.45 ? Warn : Good;
			value.Text = text(d);
			name.Text = label(d);
		});
	}

	private static void Chips(TelemetryModuleView m, params (string Label, Func<TelemetryData, Chip> State)[] items)
	{
		WrapPanel wrap = new WrapPanel();
		var ups = new List<Action<TelemetryData>>();
		foreach (var (label, state) in items)
		{
			TextBlock t = new TextBlock { Text = label.Trim(), FontSize = 9.5, FontWeight = FontWeight.Bold, LetterSpacing = 0.6 };
			Border b = new Border { CornerRadius = new CornerRadius(2), Padding = new Thickness(6, 2), Margin = new Thickness(0, 0, 4, 4), BorderThickness = new Thickness(1), Child = t };
			wrap.Children.Add(b);
			ups.Add(d =>
			{
				Chip c = state(d);
				IBrush fg = c switch { Chip.On => Good, Chip.Warn => Warn, Chip.Bad => Bad, Chip.Off => Dim, _ => Faint };
				t.Foreground = fg;
				b.BorderBrush = c == Chip.None ? Inset : fg;
				b.Background = c is Chip.On or Chip.Warn or Chip.Bad ? new ImmutableSolidColorBrush(((ImmutableSolidColorBrush)fg).Color, 0.12) : Brushes.Transparent;
				b.Opacity = c == Chip.None ? 0.5 : 1;
			});
		}
		m.Add(wrap, d => { foreach (var u in ups) u(d); });
	}

	private static void Lights(TelemetryModuleView m, params (string Label, string Field)[] items)
	{
		UniformGrid grid = new UniformGrid { Columns = 5 };
		var ups = new List<Action<TelemetryData>>();
		foreach (var (label, field) in items)
		{
			TextBlock name = new TextBlock { Text = label, FontSize = 11, FontWeight = FontWeight.Bold, HorizontalAlignment = HorizontalAlignment.Center };
			TextBlock word = new TextBlock { FontSize = 8.5, HorizontalAlignment = HorizontalAlignment.Center };
			Border cell = new Border { Margin = new Thickness(0, 0, 3, 3), Padding = new Thickness(2, 5), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(1), Child = new StackPanel { Children = { name, word } } };
			grid.Children.Add(cell);
			ups.Add(d =>
			{
				string s = d.T(V + "annunciators." + field);
				bool flash = s.EndsWith("FLASHING", StringComparison.Ordinal);
				IBrush c = s.StartsWith("MAJOR", StringComparison.Ordinal) ? Bad : s.StartsWith("MINOR", StringComparison.Ordinal) ? Warn : s == "NOMINAL" ? Good : Faint;
				bool lit = !flash || DateTime.UtcNow.Millisecond < 500;
				name.Foreground = lit ? c : Faint;
				word.Foreground = lit ? c : Faint;
				word.Text = s == "-" ? "" : s.Replace(" FLASHING", "").Replace(" ON", "");
				cell.BorderBrush = lit && c != Faint ? c : Inset;
				cell.Background = lit && c != Faint ? new ImmutableSolidColorBrush(((ImmutableSolidColorBrush)c).Color, 0.12) : Brushes.Transparent;
			});
		}
		m.Add(grid, d => { foreach (var u in ups) u(d); });
	}

	/// <summary>v2.0.8: on/off switches as a grid of tiles: lit when the system has power.</summary>
	private static void Tiles(TelemetryModuleView m, params (string Label, string Path)[] items)
	{
		UniformGrid grid = new UniformGrid { Columns = 3 };
		var ups = new List<Action<TelemetryData>>();
		foreach (var (label, path) in items)
		{
			TextBlock t = new TextBlock { Text = label, FontSize = 9.5, FontWeight = FontWeight.Bold, LetterSpacing = 0.8, HorizontalAlignment = HorizontalAlignment.Center };
			TextBlock word = new TextBlock { FontSize = 8.5, LetterSpacing = 0.6, HorizontalAlignment = HorizontalAlignment.Center };
			Border cell = new Border { Margin = new Thickness(0, 0, 3, 3), Padding = new Thickness(2, 5), BorderThickness = new Thickness(1), Child = new StackPanel { Children = { t, word } } };
			grid.Children.Add(cell);
			ups.Add(d =>
			{
				Chip c = Bool(d, path);
				IBrush fg = c == Chip.On ? Accent : c == Chip.Off ? Dim : Faint;
				t.Foreground = fg;
				word.Foreground = fg;
				word.Text = c == Chip.On ? "ON" : c == Chip.Off ? "OFF" : "";
				cell.BorderBrush = c == Chip.On ? fg : Inset;
				cell.Background = c == Chip.On ? new ImmutableSolidColorBrush(((ImmutableSolidColorBrush)fg).Color, 0.14) : Brushes.Transparent;
				cell.Opacity = c == Chip.None ? 0.5 : 1;
			});
		}
		m.Add(grid, d => { foreach (var u in ups) u(d); });
	}

	/// <summary>v2.0.8: a bar in segments (like the game's), amber; red when critical; brighter while in use.</summary>
	private static void Segments(TelemetryModuleView m, string label, Func<TelemetryData, double?> ratio, Func<TelemetryData, bool> critical, Func<TelemetryData, bool> inUse)
	{
		const int n = 12;
		TextBlock name = Small(label);
		TextBlock value = Small("");
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		head.Children.Add(name);
		Grid.SetColumn(value, 1);
		head.Children.Add(value);
		UniformGrid segs = new UniformGrid { Columns = n, Height = 9, Margin = new Thickness(0, 3, 0, 0) };
		var cells = new List<Border>();
		for (int i = 0; i < n; i++) { var b = new Border { Margin = new Thickness(0, 0, 2, 0), Background = Track }; cells.Add(b); segs.Children.Add(b); }
		m.Add(new StackPanel { Children = { head, segs } }, d =>
		{
			double? r = ratio(d);
			value.Text = Pct(r) + (inUse(d) ? " · BOOSTING" : "");
			IBrush on = critical(d) ? Bad : inUse(d) ? Accent : Warn;
			int lit = r is double v ? (int)Math.Round(Math.Clamp(v, 0, 1) * n) : 0;
			for (int i = 0; i < n; i++) cells[i].Background = i < lit ? on : Track;
		});
	}

	/// <summary>v2.0.8: the shield faces round a little ship: front, back, left, right (or one bubble).</summary>
	private static void ShieldRing(TelemetryModuleView m)
	{
		var ring = new ShieldFaces();
		TextBlock label = Small("SHIELDS");
		m.Add(new StackPanel { Children = { label, ring } }, d =>
		{
			var faces = new List<double>();
			for (int i = 0; i < 4 && d.N($"{V}shields.faces[{i}]") is double f; i++) faces.Add(f);
			ring.Faces = faces;
			ring.Level = d.N(V + "shields.level");
			ring.Accent = ((ImmutableSolidColorBrush)Accent).Color;
			label.Text = d.N(V + "shields.level") is double l ? $"SHIELDS · {l * 100:0}%" : "SHIELDS · NONE";
			ring.InvalidateVisual();
		});
	}

	private sealed class ShieldFaces : Control
	{
		public List<double> Faces = new();
		public double? Level;
		public Color Accent = Color.FromRgb(95, 216, 245);

		protected override Size MeasureOverride(Size available) => new(double.IsInfinity(available.Width) ? 296 : available.Width, 74);

		public override void Render(DrawingContext ctx)
		{
			double cx = Bounds.Width / 2, cy = 37, rx = 56, ry = 30;
			var faint = new Pen(new SolidColorBrush(Color.FromArgb(50, 207, 233, 245)), 6);
			IPen Arc(double v) => new Pen(new SolidColorBrush(v < 0.25 ? Color.FromRgb(255, 107, 107) : v < 0.6 ? Color.FromRgb(255, 214, 102) : Accent, (byte)(90 + 165 * Math.Clamp(v, 0, 1))), 6);
			void Seg(double from, double to, IPen pen)
			{
				var g = new StreamGeometry();
				using (var c = g.Open())
				{
					bool first = true;
					for (double a = from; a <= to + 0.01; a += 4)
					{
						double r = a * Math.PI / 180;
						var p = new Point(cx + rx * Math.Sin(r), cy - ry * Math.Cos(r));
						if (first) { c.BeginFigure(p, false); first = false; } else c.LineTo(p);
					}
					c.EndFigure(false);
				}
				ctx.DrawGeometry(null, pen, g);
			}
			// Front (top), back (bottom), left, right - each a quarter, with a gap between.
			var quarters = new[] { (-40.0, 40.0), (140.0, 220.0), (230.0, 310.0), (50.0, 130.0) };
			if (Faces.Count == 0 && Level == null) { foreach (var (a, b) in quarters) Seg(a, b, faint); }
			else if (Faces.Count <= 1) { double v = Faces.Count == 1 ? Faces[0] : Level ?? 0; Seg(0, 360, faint); Seg(0, 360 * Math.Clamp(v, 0, 1), Arc(v)); }
			else if (Faces.Count == 2) { Seg(-85, 85, Arc(Faces[0])); Seg(95, 265, Arc(Faces[1])); }
			else for (int i = 0; i < 4 && i < Faces.Count; i++) { Seg(quarters[i].Item1, quarters[i].Item2, faint); Seg(quarters[i].Item1, quarters[i].Item1 + (quarters[i].Item2 - quarters[i].Item1) * Math.Clamp(Faces[i], 0, 1), Arc(Faces[i])); }
			// The ship, nose up.
			var ship = new StreamGeometry();
			using (var c = ship.Open())
			{
				c.BeginFigure(new Point(cx, cy - 15), true);
				c.LineTo(new Point(cx + 11, cy + 12));
				c.LineTo(new Point(cx, cy + 6));
				c.LineTo(new Point(cx - 11, cy + 12));
				c.EndFigure(true);
			}
			ctx.DrawGeometry(new SolidColorBrush(Color.FromArgb(70, 207, 233, 245)), new Pen(new SolidColorBrush(Color.FromArgb(160, 207, 233, 245)), 1), ship);
		}
	}

	private static void Weapons(TelemetryModuleView m)
	{
		StackPanel list = new StackPanel { Spacing = 2 };
		string shape = "";
		m.Add(list, d =>
		{
			var weapons = new List<(string Name, bool Pwr, bool Rdy, bool Set)>();
			for (int i = 0; d.Fields.ContainsKey($"weapons.weapons[{i}].name"); i++)
				weapons.Add((d.T($"weapons.weapons[{i}].name"), d.N($"weapons.weapons[{i}].is_powered") == 1, d.N($"weapons.weapons[{i}].ready_to_fire") == 1, d.N($"weapons.weapons[{i}].contained_in_preset") == 1));
			var cms = new List<(string Type, string Amount)>();
			for (int i = 0; d.Fields.ContainsKey($"weapons.countermeasures[{i}].type"); i++)
				cms.Add((d.T($"weapons.countermeasures[{i}].type"), d.T($"weapons.countermeasures[{i}].amount")));
			string now = string.Join(";", weapons) + "|" + string.Join(";", cms);
			if (now == shape) return;
			shape = now;
			list.Children.Clear();
			foreach (var w in weapons)
			{
				Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
				g.Children.Add(new TextBlock { Text = w.Name, FontSize = 11.5, Foreground = Text, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center });
				StackPanel tags = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 3 };
				foreach (var (tag, on) in new[] { ("PWR", w.Pwr), ("RDY", w.Rdy), ("SET", w.Set) })
					tags.Children.Add(new Border { BorderThickness = new Thickness(1), BorderBrush = on ? Good : Inset, Padding = new Thickness(4, 0), Child = new TextBlock { Text = tag, FontSize = 9, FontWeight = FontWeight.Bold, Foreground = on ? Good : Faint } });
				Grid.SetColumn(tags, 1);
				g.Children.Add(tags);
				list.Children.Add(g);
			}
			if (weapons.Count == 0) list.Children.Add(new TextBlock { Text = "No weapons", FontSize = 11.5, Foreground = Dim });
			foreach (var (type, amount) in cms)
				list.Children.Add(new TextBlock { Text = $"{(type == "DECOY" ? "Decoys" : type == "NOISE" ? "Noise" : type)}: {amount}", FontSize = 11.5, Foreground = Dim });
		});
	}

	private static void Events(TelemetryModuleView m)
	{
		StackPanel list = new StackPanel { Spacing = 2 };
		string shape = "";
		m.Add(list, d =>
		{
			string now = d.Events.Count == 0 ? "" : d.Events.Count + "|" + d.Events[0].ReceivedUtc.Ticks;
			if (now == shape) return;
			shape = now;
			list.Children.Clear();
			if (d.Events.Count == 0) list.Children.Add(new TextBlock { Text = "None yet", FontSize = 11.5, Foreground = Dim });
			foreach (TelemetryEvent e in d.Events.Take(8))
			{
				bool bad = TelemetryText.BreaksRun(e.Kind) != null;
				list.Children.Add(new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 8,
					Children =
					{
						new TextBlock { Text = e.ReceivedUtc.ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture), FontSize = 11.5, Foreground = Dim },
						new TextBlock { Text = TelemetryText.Event(e.Kind), FontSize = 11.5, Foreground = bad ? Accent : Text }
					}
				});
			}
		});
	}
}
