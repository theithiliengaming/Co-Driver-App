using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Telemetry;

namespace Uplink.Panel.Views;

/// <summary>
/// Settings ▸ Telemetry: switch on the game's telemetry (Star Citizen 5.0+, Options ▸ Comms, FOIP, VR &amp; Head Tracking),
/// give the passphrase, and watch it live - a dashboard of the main readings, the game's events, and every field the
/// game sends. Everything here stays on this PC.
/// </summary>
public sealed class TelemetryPanel : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Faint = UiTheme.Brush(0xFF908C80u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly IBrush Tile = UiTheme.Brush(0x14CFE9F5u);

	private readonly GameTelemetryHub _hub;
	private readonly Ellipse _dot = new Ellipse { Width = 10, Height = 10, VerticalAlignment = VerticalAlignment.Center };
	private readonly TextBlock _status = new TextBlock { FontSize = 13.0, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
	private readonly TextBlock _detail = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private readonly TextBlock _said = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
	private readonly Dictionary<string, TextBlock> _tiles = new();
	private readonly StackPanel _events = new StackPanel { Spacing = 2.0 };
	private readonly StackPanel _fields = new StackPanel { Spacing = 0.0 };
	private readonly Dictionary<string, TextBlock> _fieldValues = new();
	private readonly TextBox _filter = new TextBox { Watermark = "Filter fields (speed, vehicle, heading…)", MinWidth = 260.0 };
	private readonly ComboBox _part = new ComboBox { MinWidth = 150.0 };
	private readonly DispatcherTimer _tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
	private string _fieldsShape = "";
	private string _eventsShape = "";
	private long _lastFrames;
	private DateTime _lastRateAt = DateTime.UtcNow;
	private double _rate;

	private readonly bool _live, _eventsShown, _fieldsShown;

	/// <summary>Settings ▸ Telemetry shows the connection (and a way to the Telemetry tab); the tab's Raw Data shows the fields.</summary>
	public TelemetryPanel(GameTelemetryHub hub, bool connection = true, bool live = false, bool events = false, bool fields = false, Action? openTab = null)
	{
		_hub = hub;
		_live = live;
		_eventsShown = events;
		_fieldsShown = fields;
		StackPanel body = new StackPanel { Spacing = 12.0, Margin = new Thickness(14.0, 0.0, 14.0, 16.0), MaxWidth = 980.0, HorizontalAlignment = HorizontalAlignment.Left };
		if (connection) body.Children.Add(ConnectCard(openTab));
		if (live) body.Children.Add(DashboardCard());
		if (events) body.Children.Add(EventsCard());
		if (fields) body.Children.Add(FieldsCard());
		Content = new ScrollViewer { Content = body, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
		_tick.Tick += (object? _, EventArgs _) => Refresh();
		Action status = () => Dispatcher.UIThread.Post(ShowStatus);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _hub.StatusChanged += status; ShowStatus(); Refresh(); _tick.Start(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _hub.StatusChanged -= status; _tick.Stop(); };
	}

	// ───────────────────────── connection ─────────────────────────

	private Control ConnectCard(Action? openTab)
	{
		GameTelemetrySettings s = GameTelemetrySettings.Current;
		CheckBox on = new CheckBox { Content = "Read the game's telemetry", IsChecked = s.On, FontWeight = FontWeight.SemiBold };
		on.IsCheckedChanged += (object? _, RoutedEventArgs _) => GameTelemetrySettings.Set(GameTelemetrySettings.Current with { On = on.IsChecked == true });

		TextBox pass = new TextBox { PasswordChar = '•', MinWidth = 300.0, MaxLength = TelemetryText.MaxPassphrase + 8, Watermark = s.HasPassphrase ? "saved (encrypted) - paste a new one to change it" : "paste the Game Telemetry Passphrase" };
		ToggleButton show = new ToggleButton { Content = "Show", VerticalAlignment = VerticalAlignment.Center };
		show.IsCheckedChanged += (object? _, RoutedEventArgs _) => pass.RevealPassword = show.IsChecked == true;
		TextBox address = new TextBox { Text = s.Address, MinWidth = 160.0 };
		ToolTip.SetTip(address, "Where the game listens. Leave it at " + TelemetryText.DefaultAddress + " unless you changed grpc.client.server.port in the game.");
		Button save = new Button { Content = "Save and connect" };
		save.Classes.Add("accent");
		save.Click += (object? _, RoutedEventArgs _) =>
		{
			string? addr = TelemetryText.Address(address.Text, out string? addrProblem);
			if (addr == null) { Say("Address: " + addrProblem, bad: true); return; }
			GameTelemetrySettings now = GameTelemetrySettings.Current;
			string keep = now.Passphrase;
			if (!string.IsNullOrWhiteSpace(pass.Text))
			{
				string? p = TelemetryText.Passphrase(pass.Text, out string? problem);
				if (p == null) { Say("Passphrase: " + problem, bad: true); return; }
				keep = p;
			}
			else if (!now.HasPassphrase) { Say("Paste the passphrase from the game first.", bad: true); return; }
			GameTelemetrySettings.Set(now with { On = true, Address = addr, Passphrase = keep });
			on.IsChecked = true;
			pass.Text = "";
			pass.Watermark = "saved (encrypted) - paste a new one to change it";
			_hub.Reconnect();
			Say("Saved. The passphrase is kept encrypted for your Windows user and never leaves this PC.", bad: false);
		};
		Button sample = new Button { Content = "Show a sample" };
		ToolTip.SetTip(sample, "Fill the telemetry panels with a made-up frame, to see what they look like without the game. Reconnect goes back to the game.");
		sample.Click += (object? _, RoutedEventArgs _) => { _hub.ShowSample(); Say("Showing a made-up sample. Reconnect to read the game again.", bad: false); };
		Button tab = new Button { Content = "Open the Telemetry tab", IsVisible = openTab != null };
		tab.Click += (object? _, RoutedEventArgs _) => openTab?.Invoke();
		Button retry = new Button { Content = "↻ Reconnect" };
		ToolTip.SetTip(retry, "Try again now - after the game refused the passphrase, or after you started the game");
		retry.Click += (object? _, RoutedEventArgs _) => { _hub.Reconnect(); Say("Connecting again…", bad: false); };

		CheckBox heading = Option("Heading Tape and Flight HUD use the vehicle's compass from the game while you're at the controls (smoother; on foot it falls back to Co-Driver's own)", s.HeadingFromGame, (x, v) => x with { HeadingFromGame = v });
		CheckBox instruments = Option("Flight HUD shows the game's altitude above sea level and speed when it sends them", s.InstrumentsFromGame, (x, v) => x with { InstrumentsFromGame = v });
		CheckBox breaks = Option("A practice run doesn't count if you die, are downed or leave the seat during it (it still runs to the finish)", s.BreakRuns, (x, v) => x with { BreakRuns = v });

		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Game Telemetry", Classes = { "section" } },
				Note("Star Citizen 5.0 and later can send its own readings to apps on this PC: game state, your vehicle, heading, speed, altitude, and events like dying or leaving a seat. It doesn't send your position - Co-Driver still reads that from r_DisplayInfo."),
				Note("Everything it sends stays on this PC. Co-Driver shows it to you here and on your panels, and never sends it to the Interstellar server or anyone else. It never sends anything to the game either."),
				on,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0, Children = { _dot, _status } },
				_detail,
				Row("Passphrase", pass, show),
				Row("Address", address, save, retry),
				Row("", sample, tab),
				_said,
				new TextBlock { Text = "Switch It On in the Game", Classes = { "section" }, Margin = new Thickness(0, 6, 0, 0) },
				Note("1. Options ▸ Comms, FOIP, VR & Head Tracking, scroll to the end. 2. Local Services Access: Local Only. 3. Game Telemetry: Yes (leave Game Telemetry Actions off - Co-Driver doesn't use them). 4. Click Game Telemetry Passphrase to copy it, paste it above, and Save and connect. Or put server.game.telemetry.enabled = 1 and server.game.telemetry.passphrase = your-own-passphrase in StarCitizen\\LIVE\\user.cfg. Regenerate in the game cuts Co-Driver off until you paste the new one."),
				new TextBlock { Text = "What It Changes", Classes = { "section" }, Margin = new Thickness(0, 6, 0, 0) },
				heading,
				instruments,
				breaks,
				Note("The top bar also shows whether you're in menus, loading, in game or paused. Co-Driver is unofficial and independent - not endorsed or supported by Roberts Space Industries or Cloud Imperium Games; it's compatible with the Star Citizen SDK.")
			}
		};
		return card;
	}

	private static CheckBox Option(string text, bool now, Func<GameTelemetrySettings, bool, GameTelemetrySettings> change)
	{
		CheckBox c = new CheckBox { Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap }, IsChecked = now };
		c.IsCheckedChanged += (object? _, RoutedEventArgs _) => GameTelemetrySettings.Set(change(GameTelemetrySettings.Current, c.IsChecked == true));
		return c;
	}

	private void ShowStatus()
	{
		TelemetryStatus st = _hub.Status;
		_dot.Fill = st switch
		{
			TelemetryStatus.Connected => Good,
			TelemetryStatus.Off => Faint,
			TelemetryStatus.WrongPassphrase or TelemetryStatus.Error or TelemetryStatus.NoPassphrase => Bad,
			_ => Warn
		};
		_status.Text = _hub.StatusText;
		_detail.Text = st is TelemetryStatus.Connected or TelemetryStatus.Off || string.IsNullOrWhiteSpace(_hub.Detail) ? "" : "The game said: " + _hub.Detail;
		_detail.IsVisible = _detail.Text.Length > 0;
	}

	private void Say(string text, bool bad)
	{
		_said.Text = text;
		_said.Foreground = bad ? Bad : Good;
	}

	// ───────────────────────── live dashboard ─────────────────────────

	private static readonly (string Key, string Label)[] Readings =
	{
		("state", "GAME"), ("player", "PLAYER"), ("where", "LOCATION"), ("moving", "ON FOOT / SEATED"),
		("vehicle", "VEHICLE"), ("type", "TYPE"), ("heading", "HEADING"), ("speed", "SPEED"),
		("alt", "ALTITUDE (SEA LEVEL)"), ("radar", "ABOVE GROUND"), ("vsi", "CLIMB"), ("landed", "LANDED"),
		("health", "VEHICLE HEALTH"), ("mode", "GAME MODE"), ("rate", "FRAMES"), ("clock", "GAME CLOCK")
	};

	private Control DashboardCard()
	{
		WrapPanel tiles = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (var (key, label) in Readings)
		{
			TextBlock value = new TextBlock { Text = "-", FontSize = 17.0, FontWeight = FontWeight.Bold, TextTrimming = TextTrimming.CharacterEllipsis };
			_tiles[key] = value;
			tiles.Children.Add(new Border
			{
				Background = Tile,
				CornerRadius = new CornerRadius(6.0),
				Padding = new Thickness(10.0, 6.0),
				Margin = new Thickness(0, 0, 6, 6),
				Width = 224.0,
				Child = new StackPanel { Spacing = 2.0, Children = { new TextBlock { Text = label, FontSize = 10.0, Foreground = Muted, LetterSpacing = 1.0 }, value } }
			});
		}
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "Live", Classes = { "section" } }, tiles } };
		return card;
	}

	private Control EventsCard()
	{
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel { Spacing = 6.0, Children = { new TextBlock { Text = "Events", Classes = { "section" } }, Note("What the game reported since Co-Driver started, newest first (your local time)."), _events } };
		return card;
	}

	private Control FieldsCard()
	{
		_part.Items.Add("Everything");
		foreach (string p in new[] { "header", "game", "actor", "vehicle", "weapons", "turret", "events", "force_feedback" }) _part.Items.Add(p);
		_part.SelectedIndex = 0;
		_part.SelectionChanged += (object? _, SelectionChangedEventArgs _) => _fieldsShape = "";
		_filter.TextChanged += (object? _, TextChangedEventArgs _) => _fieldsShape = "";
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Every Field", Classes = { "section" } },
				Note("Every value in the game's latest frame, as its schema names it. A part shows only while it applies (vehicle while you're at the controls, weapons while you have weapons)."),
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { _part, _filter } },
				_fields
			}
		};
		return card;
	}

	private void Refresh()
	{
		DateTime now = DateTime.UtcNow;
		TelemetrySnapshot? s = _hub.Latest;
		long frames = _hub.Frames;
		if ((now - _lastRateAt).TotalSeconds >= 1.0)
		{
			_rate = frames >= _lastFrames ? (frames - _lastFrames) / (now - _lastRateAt).TotalSeconds : 0;
			_lastFrames = frames;
			_lastRateAt = now;
		}
		if (_eventsShown) ShowEvents();
		if (_fieldsShown) ShowFields();
		if (!_live) return;
		TelemetryVehicle? v = s?.Vehicle;
		Set("state", s == null ? "-" : TelemetryText.GameWord(s, now)?.ToUpperInvariant() ?? "-");
		Set("player", s?.PlayerName);
		Set("where", s == null || s.Location.Count == 0 ? null : string.Join(" ▸ ", s.Location.Skip(Math.Max(0, s.Location.Count - 3))));
		Set("moving", s == null || !s.HasActor ? null : s.Locomotion switch
		{
			TelemetryLocomotion.OnFoot => "ON FOOT",
			TelemetryLocomotion.Eva => "EVA",
			TelemetryLocomotion.Seated => s.Pilot ? "SEATED · PILOT" : "SEATED",
			_ => null
		});
		Set("vehicle", v?.Name);
		Set("type", v == null ? null : TelemetryText.Words(v.Type.ToString()));
		Set("heading", v?.HeadingDeg is double h ? ((int)Math.Round(h) % 360).ToString("000", CultureInfo.InvariantCulture) + "°" : null);
		Set("speed", v?.SpeedMs is double sp ? $"{sp:0} m/s · {sp * 3.6:0} km/h" : null);
		Set("alt", v?.AltitudeM is double a ? Metres(a) : null);
		Set("radar", v?.RadarAltitudeM is double r ? Metres(r) : null);
		Set("vsi", v?.VerticalSpeedMs is double vs ? $"{vs:+0.0;-0.0;0.0} m/s" : null);
		Set("landed", v?.Landed is bool l ? (l ? "YES" : "NO") : null);
		Set("health", v?.Health is double hp ? $"{hp * 100:0}%" : null);
		Set("mode", string.IsNullOrEmpty(s?.GameMode) ? null : s!.GameMode);
		Set("rate", s == null ? null : $"{_rate:0}/s · #{s.Sequence}");
		Set("clock", s == null || s.GameTimeUnixMs <= 0 ? null : DateTimeOffset.FromUnixTimeMilliseconds(s.GameTimeUnixMs).UtcDateTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " UTC");
	}

	private void Set(string key, string? text)
	{
		if (_tiles.TryGetValue(key, out TextBlock? t)) t.Text = string.IsNullOrWhiteSpace(text) ? "-" : text;
	}

	private void ShowEvents()
	{
		IReadOnlyList<TelemetryEvent> list = _hub.Events();
		string shape = list.Count == 0 ? "" : list.Count + "|" + list[0].ReceivedUtc.Ticks;
		if (shape == _eventsShape) return;
		_eventsShape = shape;
		_events.Children.Clear();
		if (list.Count == 0) { _events.Children.Add(Note("None yet.")); return; }
		foreach (TelemetryEvent e in list.Take(20))
		{
			bool bad = TelemetryText.BreaksRun(e.Kind) != null;
			_events.Children.Add(new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 10.0,
				Children =
				{
					new TextBlock { Text = e.ReceivedUtc.ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture), Foreground = Muted, FontSize = 12.0, Width = 64.0 },
					new TextBlock { Text = TelemetryText.Event(e.Kind), FontSize = 12.0, Foreground = bad ? Orange : UiTheme.Text }
				}
			});
		}
	}

	private void ShowFields()
	{
		IReadOnlyList<TelemetryField> all = _hub.Fields();
		string part = _part.SelectedItem as string ?? "Everything";
		string q = (_filter.Text ?? "").Trim();
		List<TelemetryField> shown = all.Where(f => (part == "Everything" || f.Part == part) && (q.Length == 0 || f.Path.Contains(q, StringComparison.OrdinalIgnoreCase) || f.Text.Contains(q, StringComparison.OrdinalIgnoreCase))).Take(400).ToList();
		string shape = part + "|" + q + "|" + string.Join(",", shown.Select(f => f.Path));
		if (shape != _fieldsShape)
		{
			_fieldsShape = shape;
			_fields.Children.Clear();
			_fieldValues.Clear();
			if (shown.Count == 0) _fields.Children.Add(Note(all.Count == 0 ? "No frame yet - switch it on above and start the game." : "Nothing matches."));
			foreach (TelemetryField f in shown)
			{
				Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,260"), Margin = new Thickness(0, 1, 0, 1) };
				row.Children.Add(new TextBlock { Text = f.Path, FontSize = 12.0, Foreground = Muted, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), TextTrimming = TextTrimming.CharacterEllipsis });
				TextBlock value = new TextBlock { FontSize = 12.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), TextAlignment = TextAlignment.Right, TextTrimming = TextTrimming.CharacterEllipsis };
				Grid.SetColumn(value, 1);
				row.Children.Add(value);
				_fields.Children.Add(row);
				_fieldValues[f.Path] = value;
			}
		}
		foreach (TelemetryField f in shown)
			if (_fieldValues.TryGetValue(f.Path, out TextBlock? t) && t.Text != f.Text) t.Text = f.Text;
	}

	private static string Metres(double m) => Math.Abs(m) >= 10000 ? $"{m / 1000:0.0} km" : $"{m:0} m";

	private static TextBlock Note(string text) => new TextBlock { Text = text, Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };

	private static Control Row(string label, params Control[] items)
	{
		StackPanel r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		r.Children.Add(new TextBlock { Text = label, Width = 90.0, VerticalAlignment = VerticalAlignment.Center });
		foreach (Control c in items) r.Children.Add(c);
		return r;
	}
}
