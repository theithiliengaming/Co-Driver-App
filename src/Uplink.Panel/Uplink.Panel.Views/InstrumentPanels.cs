using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Navigation.Inputs;
using Uplink.Telemetry;
using static Uplink.Panel.Views.TelemetryModules;

namespace Uplink.Panel.Views;

/// <summary>
/// The Instruments look's panels (v2.1, owner 29 Dec 2026): Flight, Vector, Ship, Fuel &amp; Quantum, Combat, Pilot
/// and Mission - rings, icons and lit tiles in a color theme, at a level of detail: 1 Labeled (icon, value and label),
/// 2 Icons (icon and value), 3 Graphic (shapes and color; numbers only where they matter).
/// </summary>
internal static class Instruments
{
	private const string V = "vehicle.state.";
	private const string FI = V + "flight.instruments.";
	private const string FS = V + "flight.settings.";
	private const string FSt = V + "flight.state.";
	private const string A = "actor.state.";
	private const string AV = "actor.vitals.";
	private const string AE = "actor.environment.";
	private const string C = A + "tracked_contract.details.";
	private const string Q = V + "quantum_travel.";

	/// <summary>Your inputs now (the shell's Inputs hub), for Vector.</summary>
	public static Func<InputState>? InputNow;

	/// <summary>The shell, for Mission's places (your routes and saved points) and Nav to.</summary>
	public static ViewModels.ShellViewModel? Shell;

	/// <summary>The icon by each panel's title.</summary>
	public static string IconOf(string id) => id switch
	{
		"tele-i-flight" => "flight",
		"tele-i-vector" => "nav",
		"tele-i-ship" => "ship",
		"tele-i-fuel" => "quantum",
		"tele-i-combat" => "cross",
		"tele-i-compact" => "flight",
		"tele-i-loadout" => "missile",
		"tele-i-pilot" => "user",
		"tele-i-mission" => "clip",
		_ => "gauge"
	};

	private sealed class Kit
	{
		public required TelemetryTheme Theme;
		public int L;
		public Color Inst => Color.FromUInt32(Theme.Instrument);
		public Color Sec => Color.FromUInt32(Theme.Secondary);
		public Color Acc => Color.FromUInt32(Theme.Accent);
		public IBrush InstB => Draw.Brush(Inst);
		public IBrush SecB => Draw.Brush(Sec);
		public IBrush AccB => Draw.Brush(Acc);
		public static readonly IBrush White = Brushes.White;
		public static readonly IBrush Muted = Draw.Brush(Color.FromUInt32(TelemetryTheme.Muted));
		public static readonly IBrush Off = Draw.Brush(Color.FromUInt32(TelemetryTheme.Off));
		public static readonly Color Good = Color.FromUInt32(TelemetryTheme.Good);
		public static readonly Color Minor = Color.FromUInt32(TelemetryTheme.Minor);
		public static readonly Color Major = Color.FromUInt32(TelemetryTheme.Major);
	}

	public static void Fill(TelemetryModuleView m, string id, int level, bool withVector)
	{
		var k = new Kit { Theme = TelemetryTheme.Current, L = Math.Clamp(level, 1, 3) };
		switch (id)
		{
			case "tele-i-flight": Flight(m, k, withVector); break;
			case "tele-i-vector": Vector(m, k, alone: true); break;
			case "tele-i-ship": Ship(m, k); break;
			case "tele-i-fuel": Fuel(m, k); break;
			case "tele-i-combat": Combat(m, k); break;
			case "tele-i-pilot": Pilot(m, k); break;
			case "tele-i-mission": Mission(m, k); break;
			case "tele-i-compact": Compact(m, k); break;
			case "tele-i-loadout": Loadout(m, k); break;
		}
	}

	// ───────────────────────── small pieces

	private static TextBlock Label(string text, IBrush? brush = null, double size = 9) =>
		new() { Text = text.ToUpperInvariant(), FontSize = size, FontWeight = FontWeight.SemiBold, LetterSpacing = 1.0, Foreground = brush ?? Kit.Muted, VerticalAlignment = VerticalAlignment.Center };

	private static TextBlock Num(double size = 15, IBrush? brush = null, FontWeight weight = FontWeight.SemiBold) =>
		new() { FontSize = size, FontWeight = weight, Foreground = brush ?? Kit.White, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };

	private static StackPanel Row(double spacing, params Control[] children)
	{
		var s = new StackPanel { Orientation = Orientation.Horizontal, Spacing = spacing, VerticalAlignment = VerticalAlignment.Center };
		foreach (Control c in children) s.Children.Add(c);
		return s;
	}

	/// <summary>A row with something at its right end.</summary>
	private static Grid Spread(Control left, Control right)
	{
		var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		g.Children.Add(left);
		Grid.SetColumn(right, 1);
		g.Children.Add(right);
		return g;
	}

	private static Border Divider() => new() { Height = 1, Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)), Margin = new Thickness(0, 2, 0, 0) };

	/// <summary>A switch as an icon tile: lit (on), dim (off), faint (this ship hasn't got it); its name under it at level 1.</summary>
	private sealed class Tile : Border
	{
		private readonly IconView _icon;
		private readonly TextBlock? _name;
		private readonly Color _on;

		public Tile(string icon, string name, Color on, int level, double height = 26)
		{
			_on = on;
			_icon = new IconView(icon, height >= 26 ? 15 : 13, Kit.Off);
			BorderThickness = new Thickness(1);
			Margin = new Thickness(0, 0, 3, 3);
			MinHeight = height;
			ToolTip.SetTip(this, name);
			if (level == 1)
			{
				_name = new TextBlock { Text = name.ToUpperInvariant(), FontSize = 8, FontWeight = FontWeight.SemiBold, LetterSpacing = 0.4, HorizontalAlignment = HorizontalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 68 };
				Child = new StackPanel { Spacing = 2, Margin = new Thickness(1, 3), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Children = { _icon, _name } };
				_icon.HorizontalAlignment = HorizontalAlignment.Center;
			}
			else Child = new Avalonia.Controls.Panel { Children = { _icon }, VerticalAlignment = VerticalAlignment.Center };
			_icon.HorizontalAlignment = HorizontalAlignment.Center;
			_icon.VerticalAlignment = VerticalAlignment.Center;
		}

		public void Set(Chip c)
		{
			bool on = c == Chip.On, warn = c == Chip.Warn;
			Color col = warn ? Kit.Minor : _on;
			IBrush fg = on || warn ? Draw.Brush(col) : c == Chip.Off ? Kit.Off : Draw.Brush(Color.FromArgb(70, 85, 103, 107));
			_icon.Brush = fg;
			if (_name != null) _name.Foreground = on || warn ? fg : Draw.Brush(Color.FromUInt32(0xFF6C7D81));
			BorderBrush = on || warn ? Draw.Brush(Draw.Fade(col, 0.55)) : new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
			Background = on || warn ? Draw.Brush(Draw.Fade(col, 0.15)) : new SolidColorBrush(Color.FromArgb(5, 255, 255, 255));
			Opacity = c == Chip.None ? 0.55 : 1;
		}
	}

	private static UniformGrid Tiles(Kit k, Color on, double height, params (string Icon, string Name, Func<TelemetryData, Chip> State)[] items) => TilesInto(null, k, on, height, items);

	private static UniformGrid TilesInto(TelemetryModuleView? m, Kit k, Color on, double height, (string Icon, string Name, Func<TelemetryData, Chip> State)[] items)
	{
		// Level 1 has names under the icons: two rows of four, so they fit.
		var grid = new UniformGrid { Columns = k.L == 1 && items.Length > 5 ? (items.Length + 1) / 2 : items.Length, Margin = new Thickness(0, 0, -3, -3) };
		var tiles = new List<(Tile T, Func<TelemetryData, Chip> S)>();
		foreach (var (icon, name, state) in items)
		{
			var t = new Tile(icon, name, on, k.L, height);
			grid.Children.Add(t);
			tiles.Add((t, state));
		}
		grid.Tag = (Action<TelemetryData>)(d => { foreach (var (t, s) in tiles) t.Set(s(d)); });
		return grid;
	}

	private static void AddTiles(TelemetryModuleView m, UniformGrid g) => m.Add(g, (Action<TelemetryData>)g.Tag!);

	/// <summary>Legend rows beside stacked rings: color bar, icon, name (level 1), value.</summary>
	private static (Control View, Action<int, string> Set) Legend(Kit k, params (string Icon, Color Color, string Name)[] rows)
	{
		var stack = new StackPanel { Spacing = 7, VerticalAlignment = VerticalAlignment.Center };
		var values = new List<TextBlock>();
		foreach (var (icon, color, name) in rows)
		{
			var left = Row(5, new Border { Width = 3, Height = 14, Background = Draw.Brush(color) }, new IconView(icon, 13, Draw.Brush(color)));
			if (k.L == 1) left.Children.Add(Label(name, Kit.Muted, 8.5));
			TextBlock v = Num(12.5);
			v.IsVisible = k.L < 3;
			values.Add(v);
			stack.Children.Add(Spread(left, v));
		}
		return (stack, (i, text) => values[i].Text = text);
	}

	private static string Percent(double? r) => r is double v ? $"{v * 100:0}%" : "-";

	// ───────────────────────── Flight

	private static void Flight(TelemetryModuleView m, Kit k, bool withVector)
	{
		var dial = new FlightDial { Level = k.L, Instrument = k.Inst, Accent = k.Acc, Margin = new Thickness(-6, 0, 0, 0) };
		Control stats;
		Action<TelemetryData> statsUpdate;
		var rows = new (string Icon, string Name, Func<TelemetryData, double?> Value, Func<double, string> Text, Func<double, double> Fill)[]
		{
			("agl", "Above Ground", d => d.N(FI + "radar_altitude"), v => Metres(v), v => Math.Clamp(v / 500, 0, 1)),
			("climb", "Climb m/s", d => d.N(FI + "vertical_speed_indicator"), v => $"{v:+0.0;-0.0;0.0}", v => Math.Clamp(Math.Abs(v) / 25, 0, 1)),
			("g", "G-Force", d => d.N(FI + "g_meter.current"), v => $"{v:0.0}", v => Math.Clamp(Math.Abs(v) / 6, 0, 1))
		};
		if (k.L == 3)
		{
			var bars = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom };
			var fills = new List<Border>();
			foreach (var r in rows)
			{
				var fill = new Border { VerticalAlignment = VerticalAlignment.Bottom, Background = k.InstB };
				fills.Add(fill);
				ToolTip.SetTip(fill, r.Name);
				bars.Children.Add(new StackPanel { Spacing = 5, Children = { new Border { Width = 9, Height = 60, Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)), Child = fill }, new IconView(r.Icon, 14, Kit.Muted) { HorizontalAlignment = HorizontalAlignment.Center } } });
			}
			stats = bars;
			statsUpdate = d =>
			{
				for (int i = 0; i < rows.Length; i++)
				{
					double? v = rows[i].Value(d);
					fills[i].Height = v is double x ? 60 * rows[i].Fill(x) : 0;
					fills[i].Background = i == 1 && v < 0 ? k.AccB : k.InstB;
				}
			};
		}
		else
		{
			var list = new StackPanel { Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
			var nums = new List<TextBlock>();
			foreach (var r in rows)
			{
				TextBlock n = Num(15);
				nums.Add(n);
				// Level 1: the name under the value (beside it there's no room next to the dial).
				list.Children.Add(k.L == 1
					? Row(7, new IconView(r.Icon, 14, Kit.Muted), new StackPanel { Spacing = 1, Children = { n, Label(r.Name, Kit.Muted, 7.5) } })
					: Row(6, new IconView(r.Icon, 14, Kit.Muted), n));
			}
			stats = list;
			statsUpdate = d =>
			{
				for (int i = 0; i < rows.Length; i++)
				{
					double? v = rows[i].Value(d);
					nums[i].Text = v is double x ? rows[i].Text(x) : "-";
					nums[i].Foreground = i == 1 && v < 0 ? k.AccB : Kit.White;
				}
				if (k.L == 1 && d.N(FI + "g_meter.max") is double peak) nums[2].Text += $"  ·  {peak:0.0}";
			};
		}
		var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		top.Children.Add(dial);
		Grid.SetColumn(stats, 1);
		top.Children.Add(stats);
		m.Add(top, d =>
		{
			// The orange ring is the boost you have left (owner, 30 Dec 2026), not how hard it's in use.
			dial.Set(d.N(FI + "speed"), d.N(FI + "boost.reserves"), d.N(FI + "altitude"));
			statsUpdate(d);
		});
		if (withVector) Vector(m, k, alone: false);
		var tape = new HeadingTape { Level = k.L, Instrument = k.Inst };
		m.Add(tape, d => { tape.Heading = d.N(FI + "heading"); tape.InvalidateVisual(); });
		AddTiles(m, TilesInto(m, k, k.Inst, 24, new (string, string, Func<TelemetryData, Chip>)[]
		{
			("link", "Coupled", d => Avail(d, "ifcs_coupled")), ("esp", "ESP", d => Avail(d, "ifcs_esp")),
			("gravcomp", "Grav Comp", d => Avail(d, "ifcs_gravity_compensation")), ("gsafe", "G-Safe", d => Avail(d, "ifcs_g_safe")),
			("cruise", "Cruise", d => Avail(d, "ifcs_cruise_mode")), ("limit", "Limiter", d => Avail(d, "ifcs_speed_limiter")),
			("prox", "Prox", d => Avail(d, "ifcs_proximity_assist")), ("vtol", "VTOL", d => Deploy(d, FSt + "vtol"))
		}));
		if (k.L < 3)
		{
			var gearIcon = new IconView("wheel", 12, Kit.Muted);
			TextBlock gear = Label("", Kit.Muted, 9);
			var boostIcon = new IconView("flame", 12, k.AccB);
			TextBlock boost = Label("Boosting", k.AccB, 9);
			var boostRow = Row(5, boostIcon, boost);
			m.Add(Spread(Row(5, gearIcon, gear), boostRow), d =>
			{
				Chip g = Deploy(d, FSt + "gear");
				gear.Text = g switch { Chip.On => "GEAR DOWN", Chip.Warn => "GEAR MOVING", Chip.Off => "GEAR UP", _ => d.N(FSt + "is_landed") == 1 ? "LANDED" : "" };
				gear.Foreground = g == Chip.Warn ? Draw.Brush(Kit.Minor) : Kit.Muted;
				boostRow.IsVisible = d.N(FI + "boost.engaged") == 1;
			});
		}
	}

	// ───────────────────────── Vector

	private static void Vector(TelemetryModuleView m, Kit k, bool alone)
	{
		var view = new VectorView { Level = k.L, Instrument = k.Inst, Accent = k.Acc };
		var body = new StackPanel { Spacing = 5 };
		if (!alone)
		{
			body.Margin = new Thickness(0, 2, 0, 0);
			body.Children.Add(Divider());
			body.Children.Add(Spread(Label("Vector", k.InstB), Label(k.L == 1 ? "Your inputs" : "", Kit.Muted, 8)));
		}
		else if (k.L == 1) body.Children.Add(Label("Your stick, throttle and keys", Kit.Muted, 8));
		body.Children.Add(view);
		TextBlock? line = null;
		if (k.L < 3)
		{
			line = new TextBlock { FontSize = 11, Foreground = Kit.White };
			body.Children.Add(line);
		}
		m.Add(body, _ =>
		{
			InputState s = InputNow?.Invoke() ?? InputState.None;
			view.Input = s;
			view.InvalidateVisual();
			if (line != null)
			{
				string side = s.Lateral > 0.02 ? " R" : s.Lateral < -0.02 ? " L" : "";
				line.Text = k.L == 1
					? $"FWD {s.Longitudinal * 100:+0;-0;0}%   STRAFE {Math.Abs(s.Lateral) * 100:0}%{side}   VERT {s.Vertical * 100:+0;-0;0}%"
					: $"{s.Longitudinal * 100:+0;-0;0}%   {Math.Abs(s.Lateral) * 100:0}%{side}   {s.Vertical * 100:+0;-0;0}%";
			}
		});
	}

	// ───────────────────────── Ship

	private static void Ship(TelemetryModuleView m, Kit k)
	{
		var pic = new ShieldShip { Detail = k.L, Instrument = k.Inst, Accent = k.Acc };
		TextBlock name = new TextBlock { FontSize = 16, FontWeight = FontWeight.Bold, Foreground = Kit.White, TextTrimming = TextTrimming.CharacterEllipsis };
		TextBlock maker = Label("", Kit.Muted, 8.5);
		maker.IsVisible = k.L == 1;
		TextBlock hull = Num(15), shields = Num(15);
		var hullRow = Row(6, new IconView("ship", 13, Draw.Brush(Kit.Good)), hull);
		var shieldRow = Row(6, new IconView("shield", 13, k.InstB), shields);
		if (k.L == 1) { hullRow.Children.Add(Label("Hull", Kit.Muted, 8)); shieldRow.Children.Add(Label("Shields", Kit.Muted, 8)); }
		var chips = new (IconView Icon, Border Box, string Tip)[]
		{
			(new IconView("nav", 12, Kit.Off), new Border(), "Mode"), (new IconView("lock", 12, Kit.Off), new Border(), "Doors"),
			(new IconView("bulb", 12, Kit.Off), new Border(), "Lights"), (new IconView("wheel", 12, Kit.Off), new Border(), "Gear")
		};
		var chipRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Margin = new Thickness(0, 2, 0, 0) };
		foreach (var (icon, box, tip) in chips)
		{
			box.Width = 22;
			box.Height = 20;
			box.BorderThickness = new Thickness(1);
			box.Child = icon;
			icon.HorizontalAlignment = HorizontalAlignment.Center;
			icon.VerticalAlignment = VerticalAlignment.Center;
			ToolTip.SetTip(box, tip);
			chipRow.Children.Add(box);
		}
		var head = new StackPanel { Spacing = 5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0), Children = { name, maker, hullRow, shieldRow, chipRow } };
		var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		top.Children.Add(pic);
		Grid.SetColumn(head, 1);
		top.Children.Add(head);
		m.Add(top, d =>
		{
			var faces = new List<double>();
			for (int i = 0; i < 4 && d.N($"{V}shields.faces[{i}]") is double f; i++) faces.Add(f);
			pic.Faces = faces;
			pic.Level = d.N(V + "shields.level");
			pic.Hull = d.N(V + "health");
			pic.InvalidateVisual();
			name.Text = d.T(V + "name");
			maker.Text = d.T(V + "manufacturer") + " · " + d.T(V + "type");
			hull.Text = Percent(d.N(V + "health"));
			shields.Text = d.N(V + "shields.level") is double s ? $"{s * 100:0}%" : "none";
			string mode = d.T(V + "master_mode.mode");
			void Lit(int i, bool on, Color c, string tip)
			{
				chips[i].Icon.Brush = on ? Draw.Brush(c) : Kit.Off;
				chips[i].Box.BorderBrush = on ? Draw.Brush(Draw.Fade(c, 0.5)) : new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
				ToolTip.SetTip(chips[i].Box, tip);
			}
			Lit(0, mode != "-", k.Inst, "Mode: " + mode);
			Lit(1, d.T(V + "doors.lock_state").Contains("LOCK", StringComparison.OrdinalIgnoreCase) && !d.T(V + "doors.lock_state").Contains("UNLOCK", StringComparison.OrdinalIgnoreCase), Colors.White, "Doors: " + d.T(V + "doors.open_state").ToLowerInvariant() + " · " + d.T(V + "doors.lock_state").ToLowerInvariant());
			Lit(2, d.N(V + "lights_enabled") == 1, k.Inst, "Lights");
			Lit(3, Deploy(d, FSt + "gear") is Chip.On or Chip.Warn, k.Inst, "Gear: " + d.T(FSt + "gear").ToLowerInvariant());
		});
		AddTiles(m, TilesInto(m, k, k.Sec, 24, new (string, string, Func<TelemetryData, Chip>)[]
		{
			("bolt", "Plant", d => Bool(d, V + "power.powerplants")), ("engine", "Engines", d => Bool(d, V + "power.engines")),
			("cross", "Weapons", d => Bool(d, V + "power.weapons")), ("shield", "Shield Gen", d => Bool(d, V + "power.shield_generators")),
			("cool", "Coolers", d => Bool(d, V + "power.coolers")), ("life", "Life Support", d => Bool(d, V + "power.life_support")),
			("grav", "Gravity", d => Bool(d, V + "power.gravity_generators")), ("radar", "Sensors", d => Bool(d, V + "power.sensors"))
		}));
		// The warning lights: quiet green outlines while all's well; solid yellow or red when not.
		var lamps = new (string Icon, string Name, string Field)[]
		{
			("bolt", "PWR", "pwr"), ("cross", "WPN", "wpn"), ("engine", "THR", "thr"), ("shield", "SHLD", "shld"), ("cool", "COOL", "cool"),
			("quantum", "QTM", "qdrv"), ("radar", "RADR", "radr"), ("prox", "PROX", "prox"), ("hit", "HIT", "hit"), ("missile", "MISL", "misl")
		};
		var lampGrid = new UniformGrid { Columns = lamps.Length, Margin = new Thickness(0, 0, -2, 0) };
		var cells = new List<(Border Box, IconView Icon, TextBlock? Name, string Field)>();
		foreach (var (icon, nm, field) in lamps)
		{
			var iv = new IconView(icon, k.L == 3 ? 10 : 12, Kit.Off) { HorizontalAlignment = HorizontalAlignment.Center };
			TextBlock? t = k.L == 1 ? new TextBlock { Text = nm, FontSize = 7.5, FontWeight = FontWeight.Bold, HorizontalAlignment = HorizontalAlignment.Center } : null;
			var box = new Border { BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 2, 0), MinHeight = k.L == 1 ? 30 : k.L == 2 ? 20 : 16, Child = t == null ? iv : new StackPanel { Spacing = 1, VerticalAlignment = VerticalAlignment.Center, Children = { iv, t } } };
			iv.VerticalAlignment = VerticalAlignment.Center;
			ToolTip.SetTip(box, nm);
			lampGrid.Children.Add(box);
			cells.Add((box, iv, t, field));
		}
		m.Add(lampGrid, d =>
		{
			foreach (var (box, iv, t, field) in cells)
			{
				string s = d.T(V + "annunciators." + field);
				bool flash = s.EndsWith("FLASHING", StringComparison.Ordinal);
				bool lit = !flash || DateTime.UtcNow.Millisecond < 500;
				bool major = s.StartsWith("MAJOR", StringComparison.Ordinal), minor = s.StartsWith("MINOR", StringComparison.Ordinal), ok = s == "NOMINAL";
				IBrush fg;
				if ((major || minor) && lit)
				{
					Color c = major ? Kit.Major : Kit.Minor;
					box.Background = Draw.Brush(c);
					box.BorderBrush = Draw.Brush(c);
					fg = Draw.Brush(Color.FromRgb(10, 22, 24));
				}
				else
				{
					box.Background = Brushes.Transparent;
					box.BorderBrush = ok ? Draw.Brush(Draw.Fade(Kit.Good, 0.35)) : new SolidColorBrush(Color.FromArgb(18, 255, 255, 255));
					fg = ok ? Draw.Brush(Kit.Good) : Draw.Brush(Color.FromUInt32(0xFF4F6064));
				}
				iv.Brush = fg;
				if (t != null) t.Foreground = fg;
			}
		});
	}

	// ───────────────────────── Fuel & Quantum

	private static readonly Dictionary<string, double> QuantumStart = new();

	private static void Fuel(TelemetryModuleView m, Kit k)
	{
		var ring = new RingView(84, 7, k.L == 3 ? new IconView("drop", 16, Kit.White) : null);
		var (legend, setLegend) = Legend(k, ("drop", k.Sec, "Hydrogen"), ("quantum", k.Inst, "Quantum"), ("flame", k.Acc, "Boost"));
		var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		top.Children.Add(ring);
		legend.Margin = new Thickness(12, 0, 0, 0);
		Grid.SetColumn(legend, 1);
		top.Children.Add(legend);
		m.Add(top, d =>
		{
			double? h = d.N(FI + "hydrogen_fuel"), q = d.N(FI + "quantum_fuel"), b = d.N(FI + "boost.reserves");
			ring.SetStack(new (double?, Color)[] { (h, k.Sec), (q, k.Inst), (b, k.Acc) });
			setLegend(0, Percent(h));
			setLegend(1, q == null ? "none" : Percent(q));
			setLegend(2, Percent(b));
		});

		// The quantum drive: spool (inner: calibration), where to, how far and how long, a route bar.
		TextBlock spoolText = Num(14, Kit.White, FontWeight.Bold);
		var spoolCentre = new StackPanel { Children = { spoolText } };
		spoolText.HorizontalAlignment = HorizontalAlignment.Center;
		if (k.L < 3) spoolCentre.Children.Add(new TextBlock { Text = "SPOOL", FontSize = 7.5, FontWeight = FontWeight.SemiBold, LetterSpacing = 1, Foreground = Kit.Muted, HorizontalAlignment = HorizontalAlignment.Center });
		var spool = new RingView(70, 5, k.L == 3 ? new IconView("quantum", 18, k.InstB) : spoolCentre);
		TextBlock state = Label("", k.InstB, 9), calibrated = Label("", Draw.Brush(Kit.Good), 8);
		var stateRow = Spread(Row(5, new IconView("quantum", 12, k.InstB), state), calibrated);
		stateRow.IsVisible = k.L == 1;
		TextBlock dest = new TextBlock { FontSize = 12.5, FontWeight = FontWeight.SemiBold, Foreground = Kit.White, TextTrimming = TextTrimming.CharacterEllipsis };
		TextBlock dist = Num(11, Kit.Muted, FontWeight.Medium), eta = Num(11);
		dist.IsVisible = k.L < 3;
		var track = new Grid { Height = 14 };
		var line = new Border { Height = 2, Background = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255)), VerticalAlignment = VerticalAlignment.Center };
		var done = new Border { Height = 2, Background = k.InstB, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
		var shipMark = new IconView("ship", 12, Kit.White) { HorizontalAlignment = HorizontalAlignment.Left };
		var pinMark = new IconView("pin", 14, k.AccB) { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, -6, 0) };
		track.Children.Add(line);
		track.Children.Add(done);
		track.Children.Add(shipMark);
		track.Children.Add(pinMark);
		var info = new StackPanel
		{
			Spacing = 5,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(10, 0, 6, 0),
			Children = { stateRow, Row(5, new IconView("pin", 12, k.AccB), dest), Spread(dist, Row(3, new IconView("clock", 11, Kit.Muted), eta)), track }
		};
		var qRow = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		qRow.Children.Add(spool);
		Grid.SetColumn(info, 1);
		qRow.Children.Add(info);
		var quantum = new StackPanel { Spacing = 8, Children = { Divider(), qRow } };
		m.Add(quantum, d =>
		{
			bool any = d.Has(Q);
			quantum.IsVisible = any;
			if (!any) return;
			double? sp = d.N(Q + "spool_ratio"), cal = d.N(Q + "calibration_ratio");
			spool.Set(sp, k.Inst, cal, Colors.White);
			spoolText.Text = Percent(sp);
			state.Text = d.T(Q + "state");
			calibrated.Text = cal >= 0.999 ? "CALIBRATED" : cal is double c ? $"CALIBRATING {c * 100:0}%" : "";
			string to = d.T(Q + "destination.display_name");
			dest.Text = to == "-" ? "No destination" : to;
			double? left = d.N(Q + "remaining_distance_m");
			dist.Text = left is double l ? Distance(l) : "";
			eta.Text = d.N(Q + "eta_seconds") is double s ? Clock(s) : "-";
			double progress = 0;
			if (left is double rem && to != "-")
			{
				if (!QuantumStart.TryGetValue(to, out double start) || rem > start) QuantumStart[to] = start = rem;
				progress = start > 0 ? Math.Clamp(1 - rem / start, 0, 1) : 0;
			}
			double w = Math.Max(0, track.Bounds.Width - 12);
			done.Width = w * progress;
			shipMark.Margin = new Thickness(w * progress - 6, 0, 0, 0);
		});
	}

	// ───────────────────────── Combat

	private static readonly Dictionary<string, int> CountermeasureTop = new();

	private static void Combat(TelemetryModuleView m, Kit k)
	{
		var pips = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, VerticalAlignment = VerticalAlignment.Bottom };
		TextBlock group = new TextBlock { FontSize = 14, FontWeight = FontWeight.Bold, Foreground = Kit.White, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
		group.IsVisible = k.L < 3;
		var gimbal = new IconView("gimbal", 15, Kit.Off);
		TextBlock gimbalWord = Label("", Draw.Brush(Kit.Good), 8.5);
		gimbalWord.IsVisible = k.L == 1;
		var stagger = new Border { BorderThickness = new Thickness(1), Padding = new Thickness(5, 1), Child = Label("Stagger", Kit.Off, 8) };
		TextBlock ready = Num(11, Kit.Muted, FontWeight.Medium);
		ready.IsVisible = k.L == 1;
		var head = new StackPanel { Spacing = 5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0), Children = { Row(6, group, gimbal, gimbalWord), Row(6, stagger, ready) } };
		var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		top.Children.Add(pips);
		Grid.SetColumn(head, 1);
		top.Children.Add(head);
		var list = new StackPanel { Spacing = 2, IsVisible = k.L == 1 };
		var cm = new StackPanel { Spacing = 6 };
		string shape = "";
		m.Add(new StackPanel { Spacing = 8, Children = { top, list, cm } }, d =>
		{
			var weapons = new List<(string Name, bool Pwr, bool Rdy)>();
			for (int i = 0; d.Fields.ContainsKey($"weapons.weapons[{i}].name"); i++)
				weapons.Add((d.T($"weapons.weapons[{i}].name"), d.N($"weapons.weapons[{i}].is_powered") == 1, d.N($"weapons.weapons[{i}].ready_to_fire") == 1));
			var counts = new List<(string Type, int Amount)>();
			for (int i = 0; d.Fields.ContainsKey($"weapons.countermeasures[{i}].type"); i++)
				counts.Add((d.T($"weapons.countermeasures[{i}].type"), (int)(d.N($"weapons.countermeasures[{i}].amount") ?? 0)));
			string preset = d.T("weapons.preset_name");
			group.Text = preset == "-" ? "WEAPONS" : preset.ToUpperInvariant();
			bool locked = d.N("weapons.settings.gimbals_locked") == 1;
			gimbal.Brush = locked ? Draw.Brush(Kit.Good) : Kit.Muted;
			gimbalWord.Text = locked ? "LOCKED" : "";
			bool stag = d.N("weapons.settings.staggered_fire") == 1;
			stagger.BorderBrush = stag ? Draw.Brush(Draw.Fade(k.Inst, 0.5)) : new SolidColorBrush(Color.FromArgb(25, 255, 255, 255));
			((TextBlock)stagger.Child!).Foreground = stag ? k.InstB : Kit.Off;
			ready.Text = $"{weapons.Count(w => w.Rdy)} of {weapons.Count} ready";
			string now = string.Join(";", weapons) + "|" + string.Join(";", counts);
			if (now == shape) return;
			shape = now;
			pips.Children.Clear();
			list.Children.Clear();
			foreach (var w in weapons.Take(10))
			{
				Color col = w.Rdy ? k.Inst : w.Pwr ? k.Acc : Color.FromUInt32(TelemetryTheme.Off);
				var pip = new Border { Width = 14, Height = 30, BorderThickness = new Thickness(1), BorderBrush = Draw.Brush(col), Background = Draw.Brush(Draw.Fade(col, w.Rdy ? 0.35 : 0.15)) };
				ToolTip.SetTip(pip, w.Name + (w.Rdy ? " · ready" : w.Pwr ? " · not ready" : " · no power"));
				pips.Children.Add(pip);
				var row = Row(6, new Border { Width = 7, Height = 7, Background = Draw.Brush(col) }, new TextBlock { Text = w.Name + (w.Rdy ? "" : w.Pwr ? " · not ready" : " · no power"), FontSize = 11, Foreground = w.Rdy ? Kit.White : Draw.Brush(col), TextTrimming = TextTrimming.CharacterEllipsis });
				list.Children.Add(row);
			}
			if (weapons.Count == 0) pips.Children.Add(new TextBlock { Text = "No weapons", FontSize = 11, Foreground = Kit.Muted });
			cm.Children.Clear();
			foreach (var (type, amount) in counts)
			{
				string key = type;
				int topCount = Math.Max(amount, CountermeasureTop.GetValueOrDefault(key));
				CountermeasureTop[key] = topCount;
				int segs = Math.Clamp(topCount, 1, 24);
				var bar = new UniformGrid { Columns = segs, Height = 6, VerticalAlignment = VerticalAlignment.Center };
				int lit = topCount > 0 ? (int)Math.Round(amount / (double)topCount * segs) : 0;
				for (int i = 0; i < segs; i++) bar.Children.Add(new Border { Margin = new Thickness(0, 0, 1, 0), Background = i < lit ? k.InstB : new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)) });
				string label = type == "DECOY" ? "Decoys" : type == "NOISE" ? "Noise" : type;
				var g = new Grid { ColumnDefinitions = new ColumnDefinitions(k.L == 1 ? "Auto,Auto,*,Auto" : "Auto,*,Auto") };
				g.Children.Add(new IconView(type == "NOISE" ? "noise" : "flare", 13, Kit.White) { Margin = new Thickness(0, 0, 6, 0) });
				int col = 1;
				if (k.L == 1) { var lb = Label(label, Kit.Muted, 8.5); lb.Margin = new Thickness(0, 0, 6, 0); Grid.SetColumn(lb, col++); g.Children.Add(lb); }
				Grid.SetColumn(bar, col++);
				g.Children.Add(bar);
				if (k.L < 3) { bar.Margin = new Thickness(0, 0, 6, 0); var n = Num(12); n.Text = amount.ToString(CultureInfo.InvariantCulture); Grid.SetColumn(n, col); g.Children.Add(n); }
				ToolTip.SetTip(g, $"{label}: {amount}");
				cm.Children.Add(g);
			}
		});
	}

	// ───────────────────────── Flight Compact (v2.1.2)

	/// <summary>
	/// One panel for flying (owner, 30 Dec 2026): the big speed and boost dial with altitude round it, and beside it two
	/// small rings - fuel (hydrogen outside, quantum inside) and you (health, hunger, thirst) - then height, climb and G.
	/// </summary>
	private static void Compact(TelemetryModuleView m, Kit k)
	{
		var dial = new FlightDial { Level = k.L, Instrument = k.Inst, Accent = k.Acc, Margin = new Thickness(-6, 0, 0, 0) };
		(RingView Ring, StackPanel Box, List<TextBlock> Values) Small(string icon, string name, params (string Icon, Color Color)[] rows)
		{
			var ring = new RingView(58, 4, new IconView(icon, 15, Kit.White));
			var values = new List<TextBlock>();
			var legend = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
			foreach (var (ic, col) in rows)
			{
				TextBlock v = Num(10.5, Kit.White, FontWeight.Medium);
				values.Add(v);
				legend.Children.Add(Row(3, new IconView(ic, 10, Draw.Brush(col)), v));
			}
			legend.IsVisible = k.L < 3;
			var box = new StackPanel { Spacing = 3, Children = { Row(6, ring, legend) } };
			if (k.L == 1) box.Children.Insert(0, Label(name, Kit.Muted, 7.5));
			return (ring, box, values);
		}
		var fuel = Small("drop", "Fuel", ("drop", k.Sec), ("quantum", k.Inst));
		var you = Small("heart", "You", ("heart", Kit.Good), ("food", k.Acc), ("drop", k.Sec));
		var side = new StackPanel { Spacing = 8, VerticalAlignment = VerticalAlignment.Center, Children = { fuel.Box, you.Box } };
		var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		top.Children.Add(dial);
		Grid.SetColumn(side, 1);
		top.Children.Add(side);
		TextBlock agl = Num(12), climb = Num(12), g = Num(12);
		var stats = new UniformGrid { Columns = 3, IsVisible = k.L < 3, Children = { Row(4, new IconView("agl", 12, Kit.Muted), agl), Row(4, new IconView("climb", 12, Kit.Muted), climb), Row(4, new IconView("g", 12, Kit.Muted), g) } };
		m.Add(new StackPanel { Spacing = 6, Children = { top, stats } }, d =>
		{
			dial.Set(d.N(FI + "speed"), d.N(FI + "boost.reserves"), d.N(FI + "altitude"));
			double? h2 = d.N(FI + "hydrogen_fuel"), qt = d.N(FI + "quantum_fuel");
			fuel.Ring.SetStack(new (double?, Color)[] { (h2, k.Sec), (qt, k.Inst) });
			fuel.Values[0].Text = Percent(h2);
			fuel.Values[1].Text = qt == null ? "none" : Percent(qt);
			double? hp = Ratio(d, AV + "health"), hu = Ratio(d, AV + "hunger"), th = Ratio(d, AV + "thirst");
			you.Ring.SetStack(new (double?, Color)[] { (hp, Kit.Good), (hu, k.Acc), (th, k.Sec) });
			you.Values[0].Text = Percent(hp);
			you.Values[1].Text = Percent(hu);
			you.Values[2].Text = Percent(th);
			agl.Text = d.N(FI + "radar_altitude") is double a ? Metres(a) : "-";
			double? vs = d.N(FI + "vertical_speed_indicator");
			climb.Text = vs is double v ? $"{v:+0.0;-0.0;0.0}" : "-";
			climb.Foreground = vs < 0 ? k.AccB : Kit.White;
			g.Text = d.N(FI + "g_meter.current") is double gv ? $"{gv:0.0} G" : "-";
		});
	}

	// ───────────────────────── Loadout (v2.1.2)

	private static readonly Dictionary<string, int> LoadoutTop = new();

	private static bool IsMissile(string name)
	{
		string n = name.ToLowerInvariant();
		return n.Contains("missile") || n.Contains("torpedo") || n.Contains("rack") || n.Contains("rocket") || n.Contains("bomb");
	}

	/// <summary>
	/// Weapons at a glance (owner, 30 Dec 2026): the guns as a segmented ring (one segment a gun: lit ready, dim not
	/// ready, dark no power), missiles by type as rows of dots, and decoys and noise as rows of dots, one a round.
	/// The game's telemetry gives a count for decoys and noise; for guns and missiles it gives only ready or not.
	/// </summary>
	private static void Loadout(TelemetryModuleView m, Kit k)
	{
		TextBlock readyText = Num(15, Kit.White, FontWeight.Bold);
		readyText.HorizontalAlignment = HorizontalAlignment.Center;
		var centre = new StackPanel { Children = { readyText } };
		if (k.L < 3) centre.Children.Add(new TextBlock { Text = "READY", FontSize = 7, FontWeight = FontWeight.SemiBold, LetterSpacing = 1, Foreground = Kit.Muted, HorizontalAlignment = HorizontalAlignment.Center });
		var guns = new RingView(74, 6, centre);
		TextBlock group = new TextBlock { FontSize = 13, FontWeight = FontWeight.Bold, Foreground = Kit.White, TextTrimming = TextTrimming.CharacterEllipsis };
		group.IsVisible = k.L < 3;
		var rows = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
		var right = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0), Children = { group, rows } };
		var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		top.Children.Add(guns);
		Grid.SetColumn(right, 1);
		top.Children.Add(right);
		string shape = "";
		m.Add(top, d =>
		{
			var all = new List<(string Name, bool Pwr, bool Rdy)>();
			for (int i = 0; d.Fields.ContainsKey($"weapons.weapons[{i}].name"); i++)
				all.Add((d.T($"weapons.weapons[{i}].name"), d.N($"weapons.weapons[{i}].is_powered") == 1, d.N($"weapons.weapons[{i}].ready_to_fire") == 1));
			var gunList = all.Where(w => !IsMissile(w.Name)).ToList();
			var missiles = all.Where(w => IsMissile(w.Name)).GroupBy(w => w.Name).Select(gr => (Name: gr.Key, Count: gr.Count(), Ready: gr.Count(w => w.Rdy))).ToList();
			var counts = new List<(string Type, int Amount)>();
			for (int i = 0; d.Fields.ContainsKey($"weapons.countermeasures[{i}].type"); i++)
				counts.Add((d.T($"weapons.countermeasures[{i}].type"), (int)(d.N($"weapons.countermeasures[{i}].amount") ?? 0)));
			Color off = Color.FromUInt32(TelemetryTheme.Off);
			guns.SetColors(gunList.Count == 0 ? new[] { Color.FromArgb(30, 255, 255, 255) } : gunList.Select(w => w.Rdy ? k.Inst : w.Pwr ? Draw.Fade(k.Acc, 0.8) : off).ToList());
			readyText.Text = gunList.Count == 0 ? "-" : $"{gunList.Count(w => w.Rdy)}/{gunList.Count}";
			ToolTip.SetTip(guns, gunList.Count == 0 ? "No guns" : string.Join("\n", gunList.Select(w => w.Name + (w.Rdy ? " · ready" : w.Pwr ? " · not ready" : " · no power"))));
			string preset = d.T("weapons.preset_name");
			group.Text = preset == "-" ? "WEAPONS" : preset.ToUpperInvariant();
			string now = string.Join(";", missiles) + "|" + string.Join(";", counts);
			if (now == shape) return;
			shape = now;
			rows.Children.Clear();
			foreach (var (name, count, ready) in missiles)
				rows.Children.Add(DotRow(k, "missile", name, count, ready, k.Acc, count, $"{ready} of {count} ready"));
			foreach (var (type, amount) in counts)
			{
				int topCount = Math.Max(amount, LoadoutTop.GetValueOrDefault(type));
				LoadoutTop[type] = topCount;
				string label = type == "DECOY" ? "Decoys" : type == "NOISE" ? "Noise" : type;
				rows.Children.Add(DotRow(k, type == "NOISE" ? "noise" : "flare", label, topCount, amount, type == "NOISE" ? k.Sec : k.Inst, amount, $"{amount} left"));
			}
			if (rows.Children.Count == 0) rows.Children.Add(new TextBlock { Text = "No missiles or countermeasures", FontSize = 11, Foreground = Kit.Muted });
		});
	}

	/// <summary>A row of dots (wrapping, up to 40): lit for what's left, dark for what's used.</summary>
	private static Control DotRow(Kit k, string icon, string name, int total, int lit, Color color, int number, string tip)
	{
		int dots = Math.Clamp(total, 1, 40);
		int on = total > 0 ? (int)Math.Round(Math.Clamp(lit, 0, total) / (double)total * dots) : 0;
		double size = dots > 20 ? 5 : 7;
		var wrap = new WrapPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, MaxWidth = 150 };
		for (int i = 0; i < dots; i++)
			wrap.Children.Add(new Border { Width = size, Height = size, CornerRadius = new CornerRadius(size / 2), Margin = new Thickness(0, 1, 2, 1), Background = i < on ? Draw.Brush(color) : new SolidColorBrush(Color.FromArgb(28, 255, 255, 255)) });
		var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
		var head = Row(4, new IconView(icon, 12, Draw.Brush(color)));
		if (k.L == 1) head.Children.Add(new TextBlock { Text = name, FontSize = 9, Foreground = Kit.Muted, MaxWidth = 70, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center });
		head.Margin = new Thickness(0, 0, 6, 0);
		g.Children.Add(head);
		Grid.SetColumn(wrap, 1);
		g.Children.Add(wrap);
		if (k.L < 3)
		{
			TextBlock n = Num(11.5);
			n.Text = number.ToString(CultureInfo.InvariantCulture);
			n.Margin = new Thickness(6, 0, 0, 0);
			Grid.SetColumn(n, 2);
			g.Children.Add(n);
		}
		ToolTip.SetTip(g, $"{name}: {tip}");
		return g;
	}

	// ───────────────────────── Pilot

	private static void Pilot(TelemetryModuleView m, Kit k)
	{
		TextBlock name = new TextBlock { FontSize = 16, FontWeight = FontWeight.Bold, Foreground = Kit.White, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
		var crime = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
		var boxes = new List<Border>();
		for (int i = 0; i < 5; i++) { var b = new Border { Width = 8, Height = 8, BorderThickness = new Thickness(1), BorderBrush = k.InstB }; boxes.Add(b); crime.Children.Add(b); }
		var crimeRow = Row(4, crime);
		if (k.L == 1) crimeRow.Children.Insert(0, Label("CrimeStat", Kit.Muted, 8));
		ToolTip.SetTip(crimeRow, "CrimeStat");
		TextBlock role = Label("", Kit.Muted, 8.5);
		role.IsVisible = k.L == 1;
		var ring = new RingView(92, 7, k.L == 3 ? new IconView("heart", 15, Kit.White) : null);
		var (legend, setLegend) = Legend(k, ("heart", Kit.Good, "Health"), ("o2", k.Inst, "Oxygen"), ("food", k.Acc, "Hunger"), ("drop", k.Sec, "Thirst"));
		var mid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		mid.Children.Add(ring);
		legend.Margin = new Thickness(12, 0, 0, 0);
		Grid.SetColumn(legend, 1);
		mid.Children.Add(legend);
		TextBlock place = new TextBlock { FontSize = 12, Foreground = Kit.White, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
		TextBlock credits = Num(11, Kit.White, FontWeight.Medium);
		var creditRow = Row(4, new IconView("credits", 12, Kit.Muted), credits);
		creditRow.IsVisible = k.L < 3;
		TextBlock temp = Num(11, Kit.White, FontWeight.Medium), grav = Num(11, Kit.White, FontWeight.Medium), rad = Num(11, Kit.White, FontWeight.Medium);
		var env = Row(12, Row(4, new IconView("thermo", 12, Kit.Muted), temp), Row(4, new IconView("grav", 12, Kit.Muted), grav), Row(4, new IconView("rad", 12, Kit.Muted), rad));
		env.IsVisible = k.L < 3;
		m.Add(new StackPanel
		{
			Spacing = 8,
			Children = { Spread(Row(8, new IconView("user", 14, Kit.White), name), crimeRow), role, mid, Spread(Row(5, new IconView("pin", 12, k.AccB), place), creditRow), env }
		}, d =>
		{
			name.Text = d.T(A + "player_name");
			int cs = int.TryParse(d.T(A + "crime_stat"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int c) ? c : 0;
			for (int i = 0; i < 5; i++)
			{
				boxes[i].Background = i < cs ? Draw.Brush(Kit.Major) : Brushes.Transparent;
				boxes[i].BorderBrush = cs > 0 ? Draw.Brush(Kit.Major) : k.InstB;
			}
			string r = d.T(A + "crew_role");
			role.Text = d.T(A + "locomotion") + (r is "-" or "UNSPECIFIED" ? "" : " · " + r) + (d.N(A + "location.armistice_zone") == 1 ? " · Armistice" : "");
			double? h = Ratio(d, AV + "health"), o = Ratio(d, AV + "oxygen"), hu = Ratio(d, AV + "hunger"), th = Ratio(d, AV + "thirst");
			ring.SetStack(new (double?, Color)[] { (h, Kit.Good), (o, k.Inst), (hu, k.Acc), (th, k.Sec) });
			setLegend(0, h is double hv ? $"{hv * 100:0}" : "-");
			setLegend(1, o is double ov ? $"{ov * 100:0}" : "-");
			setLegend(2, hu is double uv ? $"{uv * 100:0}" : "-");
			setLegend(3, th is double tv ? $"{tv * 100:0}" : "-");
			place.Text = d.Snapshot is { Location.Count: > 0 } s ? string.Join(" · ", s.Location.Skip(Math.Max(0, s.Location.Count - 2))) : d.T(A + "location.jurisdiction.display_name");
			credits.Text = d.N(A + "uec_balance") is double u ? u.ToString("N0", CultureInfo.InvariantCulture) : "-";
			temp.Text = d.N(AV + "body_temperature.current") is double t ? $"{t:0.0}°" : "-";
			grav.Text = d.N(AV + "gravity") is double g ? $"{g:0.00} g" : "-";
			rad.Text = d.N(AE + "ambient_radiation_rate") is double ra ? $"{ra:0.000}" : "-";
		});
	}

	// ───────────────────────── Mission

	/// <summary>A small button inside a panel (works in the app, and on the game while the HUD isn't click-through).</summary>
	private static Border Press(Control content, string tip, Action click)
	{
		var b = new Border { BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), Background = new SolidColorBrush(Color.FromArgb(10, 255, 255, 255)), Padding = new Thickness(6, 2), Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand), Child = content };
		ToolTip.SetTip(b, tip);
		b.PointerPressed += (_, e) => { e.Handled = true; click(); };
		return b;
	}

	private static void Mission(TelemetryModuleView m, Kit k)
	{
		// Tabs between the contracts you tracked this session (owner, 30 Dec 2026).
		TextBlock which = Label("", Kit.Muted, 8.5);
		var dots = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 3, VerticalAlignment = VerticalAlignment.Center };
		var tabs = Spread(Row(6, Press(new IconView("exit", 11, Kit.White), "Previous contract", () => MissionLog.Step(-1)), dots, Press(new IconView("cruise", 11, Kit.White), "Next contract", () => MissionLog.Step(1))), which);
		TextBlock count = Num(13, Kit.White, FontWeight.Bold);
		var ring = new RingView(56, 5, k.L == 3 ? new IconView("clip", 16, Kit.White) : count);
		TextBlock title = new TextBlock { FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Kit.White, TextWrapping = TextWrapping.Wrap, MaxHeight = 36 };
		TextBlock giver = Label("", Kit.Muted, 8.5);
		giver.IsVisible = k.L == 1;
		TextBlock left = Num(11, k.AccB);
		TextBlock status = Label("", k.InstB, 8);
		var text = new StackPanel { Spacing = 3, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0), Children = { title, giver, Row(8, Row(4, new IconView("clock", 11, k.AccB), left), status) } };
		var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
		top.Children.Add(ring);
		Grid.SetColumn(text, 1);
		top.Children.Add(text);
		TextBlock objective = new TextBlock { FontSize = 11.5, Foreground = Draw.Brush(Color.FromRgb(216, 238, 240)), TextWrapping = TextWrapping.Wrap };
		var objRow = new Border { BorderBrush = k.InstB, BorderThickness = new Thickness(2, 0, 0, 0), Padding = new Thickness(7, 0, 0, 0), Child = objective, IsVisible = k.L < 3 };
		// Where: a place of yours the objective names, and Nav to it (the Game Overlay and Nav Map mark it).
		TextBlock placeName = new TextBlock { FontSize = 12, FontWeight = FontWeight.SemiBold, Foreground = Kit.White, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
		TextBlock navWord = Label("Nav To", Kit.White, 8.5);
		MissionPlaces.Match? match = null;
		var navButton = Press(navWord, "Mark this place on the Game Overlay and Nav Map (Nav to). Again to clear it.", () =>
		{
			if (match == null) return;
			NavTo.Set(NavTo.Target == match.NavTag ? null : match.NavTag);
		});
		var placeRow = Spread(Row(5, new IconView("pin", 12, k.AccB), placeName), navButton);
		TextBlock unknown = new TextBlock { FontSize = 10.5, Foreground = Kit.Muted, TextWrapping = TextWrapping.Wrap, IsVisible = false, Text = "Not on your map yet: save a point named after this place to mark it here." };
		TextBlock none = new TextBlock { Text = "No contract tracked", FontSize = 11.5, Foreground = Kit.Muted };
		var contract = new StackPanel { Spacing = 8, Children = { top, objRow, placeRow, unknown } };
		var events = new Avalonia.Controls.Panel();
		string shape = "", placeFor = "";
		m.Add(new StackPanel { Spacing = 8, Children = { tabs, contract, none, Divider(), events } }, d =>
		{
			if (d.Has(C))
			{
				string id = d.T(C + "contract_id"), t = d.T(C + "title");
				string key = id is "-" or "" ? t : id;
				MissionLog.Tracked(new MissionSeen(key, t, d.T(C + "giver_name"), d.T(C + "current_objective.text"),
					(int)(d.N(C + "objectives_completed") ?? 0), (int)(d.N(C + "objectives_total") ?? 0), d.N(C + "ends_at_unix_ms"), DateTime.UtcNow));
			}
			else if (d.Live) MissionLog.Tracked(null);
			MissionSeen? s = MissionLog.Shown;
			int n = MissionLog.All.Count;
			tabs.IsVisible = n > 1;
			if (n > 1)
			{
				int at = MissionLog.IndexShown;
				which.Text = $"{at + 1} of {n}";
				if (dots.Children.Count != n) { dots.Children.Clear(); for (int i = 0; i < n; i++) dots.Children.Add(new Border { Width = 6, Height = 6, CornerRadius = new CornerRadius(3) }); }
				for (int i = 0; i < n; i++)
					((Border)dots.Children[i]).Background = i == at ? k.InstB : MissionLog.All[i].Key == MissionLog.TrackedKey ? Draw.Brush(Draw.Fade(k.Inst, 0.45)) : new SolidColorBrush(Color.FromArgb(50, 255, 255, 255));
			}
			contract.IsVisible = s != null;
			none.IsVisible = s == null;
			if (s != null)
			{
				ring.SetSegments(Math.Max(1, s.Total), s.Done, Kit.Good, k.Inst);
				count.Text = s.Total > 0 ? $"{s.Done}/{s.Total}" : "-";
				title.Text = s.Title;
				giver.Text = s.Giver;
				left.Text = s.EndsAtMs is double end ? Clock((end - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 1000.0) : "no limit";
				bool tracked = s.Key == MissionLog.TrackedKey;
				double ago = (DateTime.UtcNow - s.SeenUtc).TotalMinutes;
				status.Text = tracked ? "Tracked" : ago < 1 ? "Seen just now" : $"Seen {ago:0} min ago";
				status.Foreground = tracked ? k.InstB : Kit.Muted;
				objective.Text = s.Objective;
				objRow.IsVisible = k.L < 3 && s.Objective != "-";
				string want = s.Key + "|" + s.Objective;
				if (want != placeFor && Shell is { } shell)
				{
					placeFor = want;
					match = MissionPlaces.Find(s.Objective + " " + s.Title, shell.Routes, shell.Points, shell.Nav.HereContainer);
				}
				placeRow.IsVisible = match != null;
				unknown.IsVisible = match == null && k.L == 1 && s.Objective != "-";
				if (match != null)
				{
					placeName.Text = match.Name;
					bool on = NavTo.Target == match.NavTag;
					navWord.Text = on ? "NAV ON" : "NAV TO";
					navWord.Foreground = on ? k.AccB : Kit.White;
					navButton.BorderBrush = on ? k.AccB : new SolidColorBrush(Color.FromArgb(60, 255, 255, 255));
				}
			}
			string now = d.Events.Count == 0 ? "" : d.Events.Count + "|" + d.Events[0].ReceivedUtc.Ticks;
			if (now == shape) return;
			shape = now;
			events.Children.Clear();
			if (d.Events.Count == 0) { events.Children.Add(new TextBlock { Text = "No events yet", FontSize = 11, Foreground = Kit.Muted }); return; }
			if (k.L == 3)
			{
				var row = new UniformGrid { Rows = 1 };
				foreach (TelemetryEvent e in d.Events.Take(5))
				{
					var (icon, col) = EventLook(e.Kind, k);
					var cell = new StackPanel { Spacing = 3, HorizontalAlignment = HorizontalAlignment.Center, Children = { new IconView(icon, 15, Draw.Brush(col)) { HorizontalAlignment = HorizontalAlignment.Center }, new TextBlock { Text = e.ReceivedUtc.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture), FontSize = 9, Foreground = Kit.Muted, HorizontalAlignment = HorizontalAlignment.Center } } };
					ToolTip.SetTip(cell, TelemetryText.Event(e.Kind));
					row.Children.Add(cell);
				}
				events.Children.Add(row);
				return;
			}
			var list = new StackPanel { Spacing = 5 };
			foreach (TelemetryEvent e in d.Events.Take(k.L == 1 ? 5 : 4))
			{
				var (icon, col) = EventLook(e.Kind, k);
				list.Children.Add(Row(7,
					new TextBlock { Text = e.ReceivedUtc.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture), FontSize = 10, Foreground = Kit.Muted, VerticalAlignment = VerticalAlignment.Center },
					new IconView(icon, 13, Draw.Brush(col)),
					new TextBlock { Text = TelemetryText.Event(e.Kind), FontSize = 11.5, Foreground = Kit.White, VerticalAlignment = VerticalAlignment.Center }));
			}
			events.Children.Add(list);
		});
	}

	private static (string Icon, Color Color) EventLook(TelemetryEventKind kind, Kit k) => kind switch
	{
		TelemetryEventKind.Spawn or TelemetryEventKind.Respawn => ("spawn", Kit.Good),
		TelemetryEventKind.Dead or TelemetryEventKind.Downed => ("down", Kit.Major),
		TelemetryEventKind.EnterSeat => ("seat", k.Inst),
		TelemetryEventKind.LeaveSeat => ("exit", k.Acc),
		_ => ("star", k.Inst)
	};
}
