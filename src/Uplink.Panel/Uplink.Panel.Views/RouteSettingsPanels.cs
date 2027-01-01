using System;
using System.Linq;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Capture;
using Uplink.Navigation;

namespace Uplink.Panel.Views;

/// <summary>
/// Route settings shared by the windows: the route keys and the route bar's place (Settings ▸ ROUTES), and which
/// route markers are bright while driving (My Routes ▸ WHILE DRIVING).
/// </summary>
public static class RouteSettingsPanels
{
	private static readonly CultureInfo C = CultureInfo.InvariantCulture;

	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	// ───────────────────────── Settings ▸ ROUTES ─────────────────────────

	/// <summary>Route keys (keyboard, mouse or joystick buttons, set by pressing them) and where the route bar sits.</summary>
	/// <summary>
	/// A settings panel that redraws itself when its settings are changed somewhere else (Configure Screen Overlay, a
	/// drag on the game), so the numbers shown always match where the panel is. Not while you're typing in it.
	/// </summary>
	public static Control Live(Action<Action> subscribe, Action<Action> unsubscribe, Func<object> state, Func<Control> build)
	{
		ContentControl host = new ContentControl { Content = build() };
		object last = state();
		void OnChanged() => Dispatcher.UIThread.Post(() =>
		{
			object now = state();
			if (Equals(now, last)) return;
			last = now;
			if (host.IsKeyboardFocusWithin) return;
			host.Content = build();
		});
		host.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			subscribe(OnChanged);
			object now = state();
			if (!Equals(now, last)) { last = now; host.Content = build(); }
		};
		host.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => unsubscribe(OnChanged);
		return host;
	}

	public static Control Live(RouteStore store, Func<object> state, Func<Control> build) =>
		Live(a => store.Changed += a, a => store.Changed -= a, state, build);

	/// <summary>A pick-list of what to compare against: nothing, the Route Map's layers, or one saved route. Saves on pick.</summary>
	public static ComboBox CompareCombo(RouteStore store, Func<string> get, Action<string> set)
	{
		ComboBox box = new ComboBox { MinWidth = 240.0 };
		box.Items.Add(new ComboBoxItem { Content = "Nothing", Tag = CompareSource.None });
		box.Items.Add(new ComboBoxItem { Content = "The Route Map's layers (as set up there)", Tag = CompareSource.RouteMap });
		foreach (RouteLayer l in store.All) box.Items.Add(new ComboBoxItem { Content = "Route: " + l.Name, Tag = l.Id.ToString() });
		string now = get();
		box.SelectedItem = box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == now) ?? box.Items[0];
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (box.SelectedItem is ComboBoxItem { Tag: string tag }) set(tag); };
		return box;
	}

	/// <summary>
	/// v1.5.4: Settings ▸ More Hotkeys - every hotkey that belongs to a feature, in one place (each is also beside its feature):
	/// route points, the route overlay, Nav Map zoom, Rally Cards, the trip meter, the flight course and Mark My Location.
	/// </summary>
	public static Control AllFeatureKeys(RouteStore store)
	{
		TextBlock status = Note("");
		StackPanel panel = new StackPanel { Spacing = 8.0, Margin = new Thickness(0.0, 0.0, 0.0, 16.0) };
		panel.Children.Add(Note("The keys for each feature, in one place. They work while the game is in front. Press Set…, then the key, mouse button or joystick / HOSAS button you want; Clear turns one off. The main keys (start/stop, mark, HUD, ready) are under Hotkeys."));
		(bool, string?) Keyed(string key, Action<string> save)
		{
			string normal = "";
			if (key.Length > 0 && !RouteHotkeys.TryNormalise(key, out normal, out string? problem)) return (false, problem);
			save(normal);
			return (true, null);
		}
		panel.Children.Add(Sub("ROUTES"));
		panel.Children.Add(KeyRow("Next point", () => store.NextKey, (string key) => (store.SetKeys(key, store.PreviousKey, out string problem), problem), status));
		panel.Children.Add(KeyRow("Previous point", () => store.PreviousKey, (string key) => (store.SetKeys(store.NextKey, key, out string problem), problem), status));
		panel.Children.Add(KeyRow("Hide or show the route overlay", () => store.TurnKey, (string key) => (store.SetTurnKey(key, out string problem), problem), status));
		panel.Children.Add(Sub("NAV MAP"));
		panel.Children.Add(KeyRow("Zoom in", () => store.NavMap.ZoomInKey, (string key) => Keyed(key, k => store.SetNavMap(store.NavMap with { ZoomInKey = k })), status));
		panel.Children.Add(KeyRow("Zoom out", () => store.NavMap.ZoomOutKey, (string key) => Keyed(key, k => store.SetNavMap(store.NavMap with { ZoomOutKey = k })), status));
		panel.Children.Add(Sub("RALLY CARDS"));
		panel.Children.Add(KeyRow("Next card", () => RallyCards.RallyCardsSettings.Current.NextKey, k => RallyDeckEditor.SetKey(k, (r, n) => r with { NextKey = n }), status));
		panel.Children.Add(KeyRow("Previous card", () => RallyCards.RallyCardsSettings.Current.PreviousKey, k => RallyDeckEditor.SetKey(k, (r, n) => r with { PreviousKey = n }), status));
		panel.Children.Add(KeyRow("First card", () => RallyCards.RallyCardsSettings.Current.FirstKey, k => RallyDeckEditor.SetKey(k, (r, n) => r with { FirstKey = n }), status));
		panel.Children.Add(Sub("TRIP METER"));
		panel.Children.Add(KeyRow("Reset Trip A", () => TripMeterSettings.Current.ResetAKey, (string key) => Keyed(key, k => TripMeterSettings.Set(TripMeterSettings.Current with { ResetAKey = k })), status));
		panel.Children.Add(KeyRow("Reset Trip B", () => TripMeterSettings.Current.ResetBKey, (string key) => Keyed(key, k => TripMeterSettings.Set(TripMeterSettings.Current with { ResetBKey = k })), status));
		panel.Children.Add(KeyRow("Reset both", () => TripMeterSettings.Current.ResetBothKey, (string key) => Keyed(key, k => TripMeterSettings.Set(TripMeterSettings.Current with { ResetBothKey = k })), status));
		panel.Children.Add(Sub("FLIGHT COURSE"));
		panel.Children.Add(KeyRow("Restart course", () => FlightHudSettings.Current.RestartKey, (string key) => Keyed(key, k => FlightHudSettings.Set(FlightHudSettings.Current with { RestartKey = k })), status));
		panel.Children.Add(Sub("3D TERRAIN"));
		panel.Children.Add(KeyRow("Mark My Location", () => GroundMapSettings.Current.MarkKey, (string key) => Keyed(key, k => GroundMapSettings.Set(GroundMapSettings.Current with { MarkKey = k })), status));
		panel.Children.Add(status);
		return new ScrollViewer { Content = panel, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
	}

	public static Control KeysAndBar(RouteStore store)
	{
		TextBlock status = Note("");
		StackPanel panel = new StackPanel { Spacing = 8.0 };
		panel.Children.Add(Sub("ROUTE KEYS"));
		panel.Children.Add(Note("Step the NEXT point of whichever route is your overlay layer (it also moves on by itself as you pass each point). Press Set…, then the key, mouse button or joystick / HOSAS button you want. Mouse and joystick buttons need no Ctrl or Alt."));
		panel.Children.Add(KeyRow("Next point", () => store.NextKey, (string key) => (store.SetKeys(key, store.PreviousKey, out string problem), problem), status));
		panel.Children.Add(KeyRow("Previous point", () => store.PreviousKey, (string key) => (store.SetKeys(store.NextKey, key, out string problem), problem), status));
		panel.Children.Add(KeyRow("Hide or show the route overlay", () => store.TurnKey, (string key) => (store.SetTurnKey(key, out string problem), problem), status));
		panel.Children.Add(status);

		panel.Children.Add(Sub("ROUTE BAR ON THE GAME"));
		panel.Children.Add(Note("One bar at the top of the game, made of up to three panels, left to right: Position | Notes | Turn. Switch on any combination; they all share the placement below. The show/hide key above hides or shows the whole bar."));
		panel.Children.Add(Toggle("Position panel", "During a live event: your place in the field (P2 / 9), your gap and who it is to. It comes from the event server about once a second, and shows even without a route.", store.PlaceShown, store.SetPlace));
		panel.Children.Add(Toggle("Notes panel", "The next route point: its icon, name, distance, heading and climb, the point after it, and its note in large type from 1.5 km out. Stays up for every point.", store.NotesShown, store.SetNotes));
		panel.Children.Add(Toggle("Turn panel", "A rally pace-note card for the rough way to the next point (straight, 30, 60, 90 left or right, hairpin) with the distance.", store.TurnShown, store.SetTurn));
		panel.Children.Add(Note("Placement: it is lined up with the Star Citizen window. Dragging the bar on the HUD changes the offset and gap below."));
		ComboBox anchor = new ComboBox { MinWidth = 160.0 };
		anchor.Items.Add(new ComboBoxItem { Content = "Left of the game" });
		anchor.Items.Add(new ComboBoxItem { Content = "Center of the game" });
		anchor.Items.Add(new ComboBoxItem { Content = "Right of the game" });
		anchor.SelectedIndex = (int)store.BarAnchor;
		TextBox offset = NumberBox(store.BarOffsetX.ToString(C), 70.0);
		TextBlock offsetUnit = Unit(OffsetHint(store.BarAnchor));
		TextBox pad = NumberBox(store.BarPadTop.ToString(C), 70.0);
		TextBox size = NumberBox(Math.Round(store.TurnScale * 100.0).ToString(C), 70.0);
		void SavePlace()
		{
			RouteBarAnchor a = (RouteBarAnchor)Math.Clamp(anchor.SelectedIndex, 0, 2);
			int x = int.TryParse(offset.Text, NumberStyles.Integer, C, out int ox) ? ox : store.BarOffsetX;
			int y = int.TryParse(pad.Text, NumberStyles.Integer, C, out int py) ? py : store.BarPadTop;
			store.SetBarPlacement(a, x, y);
			offset.Text = store.BarOffsetX.ToString(C);
			pad.Text = store.BarPadTop.ToString(C);
			offsetUnit.Text = OffsetHint(store.BarAnchor);
		}
		anchor.SelectionChanged += (object? _, SelectionChangedEventArgs _) => SavePlace();
		OnCommit(offset, SavePlace);
		OnCommit(pad, SavePlace);
		OnCommit(size, () =>
		{
			if (double.TryParse(size.Text, NumberStyles.Float, C, out double pct))
			{
				store.SetBarScale(pct / 100.0);
			}
			size.Text = Math.Round(store.TurnScale * 100.0).ToString(C);
		});
		panel.Children.Add(Line("Line up with", anchor));
		panel.Children.Add(Line("Sideways offset", offset, offsetUnit));
		panel.Children.Add(Line("Down from top", pad, Unit("px below the top of the game")));
		panel.Children.Add(Line("Size", size, Unit("% (50-300; mouse wheel over the bar too)")));
		Button reset = new Button { Content = "Back to top center" };
		reset.Click += (object? _, RoutedEventArgs _) =>
		{
			store.SetBarPlacement(RouteBarAnchor.Centre, 0, RouteStore.DefaultBarPadTop);
			store.SetBarScale(1.0);
			anchor.SelectedIndex = 1;
			offset.Text = "0";
			pad.Text = RouteStore.DefaultBarPadTop.ToString(C);
			size.Text = "100";
			offsetUnit.Text = OffsetHint(RouteBarAnchor.Centre);
		};
		panel.Children.Add(reset);
		return panel;
	}

	// ───────────────────────── Settings ▸ NAV MAP ─────────────────────────

	private static readonly (ScreenAnchor Anchor, string Text)[] Anchors =
	{
		(ScreenAnchor.TopLeft, "Top left"), (ScreenAnchor.TopCentre, "Top center"), (ScreenAnchor.TopRight, "Top right"),
		(ScreenAnchor.MiddleLeft, "Middle left"), (ScreenAnchor.MiddleRight, "Middle right"),
		(ScreenAnchor.BottomLeft, "Bottom left"), (ScreenAnchor.BottomCentre, "Bottom center"), (ScreenAnchor.BottomRight, "Bottom right")
	};

	/// <summary>The Nav Map: on/off, shape, where on the game and the padding, size, zoom, keys, and Rebuild map from route.</summary>
	public static Control NavMap(RouteStore store, Func<string> rebuild)
	{
		TextBlock status = Note("");
		StackPanel panel = new StackPanel { Spacing = 8.0 };
		panel.Children.Add(Note("A heading-up map of your route around your vehicle: the top is the way you are going (the camera's way when you stand still). The route line, its points and your vehicle keep their size at every zoom. Points in your game view glow; the next one has an orange ring."));
		panel.Children.Add(Note("When it shows: once you are on the moon or planet of the route on the game - no track needed - or of the track chosen on SETUP. A route belongs to the moon or planet it was made on, so it shows there whatever track is chosen. Until then the map shows a short note saying where to go (\"Fly to Daymar to use the map\")."));
		void Save(Func<NavMapSettings, NavMapSettings> change) => store.SetNavMap(change(store.NavMap));
		NavMapSettings m = store.NavMap;
		panel.Children.Add(Toggle("Show the Nav Map", "The whole map on or off.", m.Shown, (bool on) => Save((NavMapSettings x) => x with { Shown = on })));

		ComboBox shape = new ComboBox { MinWidth = 160.0 };
		shape.Items.Add(new ComboBoxItem { Content = "Rounded square" });
		shape.Items.Add(new ComboBoxItem { Content = "Round" });
		shape.SelectedIndex = (int)m.Shape;
		shape.SelectionChanged += (object? _, SelectionChangedEventArgs _) => Save((NavMapSettings x) => x with { Shape = (NavMapShape)Math.Max(0, shape.SelectedIndex) });
		panel.Children.Add(Line("Shape", shape));

		ComboBox anchor = new ComboBox { MinWidth = 160.0 };
		foreach (var a in Anchors) anchor.Items.Add(new ComboBoxItem { Content = a.Text });
		anchor.SelectedIndex = Array.FindIndex(Anchors, ((ScreenAnchor Anchor, string Text) a) => a.Anchor == m.Anchor);
		anchor.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (anchor.SelectedIndex >= 0) Save((NavMapSettings x) => x with { Anchor = Anchors[anchor.SelectedIndex].Anchor });
		};
		panel.Children.Add(Line("Place on the game", anchor));

		TextBox padX = NumberBox(m.PadX.ToString(C), 70.0);
		TextBox padY = NumberBox(m.PadY.ToString(C), 70.0);
		TextBox size = NumberBox(m.Size.ToString(C), 70.0);
		void SaveNumbers()
		{
			int x = int.TryParse(padX.Text, NumberStyles.Integer, C, out int px) ? px : store.NavMap.PadX;
			int y = int.TryParse(padY.Text, NumberStyles.Integer, C, out int py) ? py : store.NavMap.PadY;
			int z = int.TryParse(size.Text, NumberStyles.Integer, C, out int sz) ? sz : store.NavMap.Size;
			Save((NavMapSettings n) => n with { PadX = x, PadY = y, Size = z });
			padX.Text = store.NavMap.PadX.ToString(C);
			padY.Text = store.NavMap.PadY.ToString(C);
			size.Text = store.NavMap.Size.ToString(C);
		}
		OnCommit(padX, SaveNumbers);
		OnCommit(padY, SaveNumbers);
		OnCommit(size, SaveNumbers);
		panel.Children.Add(Line("Padding sideways", padX, Unit("px in from that side (center: + right, − left)")));
		panel.Children.Add(Line("Padding up / down", padY, Unit("px in from the top or bottom (middle: + down, − up)")));
		panel.Children.Add(Line("Size", size, Unit("px wide and high (160-1200)")));
		Slider opacity = new Slider { Minimum = 20, Maximum = 100, Value = m.Opacity * 100, Width = 200.0, VerticalAlignment = VerticalAlignment.Center };
		TextBlock opacityText = Unit($"{m.Opacity * 100:0}%");
		opacity.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) =>
		{
			opacityText.Text = $"{e.NewValue:0}%";
			Save((NavMapSettings x) => x with { Opacity = Math.Round(e.NewValue / 100.0, 2) });
		};
		panel.Children.Add(Line("Opacity", opacity, opacityText));
		ComboBox underlay = CompareCombo(store, () => RouteMapSettings.Current.NavMapUnderlay, v => RouteMapSettings.Set(RouteMapSettings.Current with { NavMapUnderlay = v }));
		ToolTip.SetTip(underlay, "Draw another route faintly underneath, in gray, to compare lines. The Route Map's layers use their own opacities there.");
		panel.Children.Add(Line("Underlay", underlay, Unit("gray, under your route")));

		ComboBox range = new ComboBox { MinWidth = 120.0 };
		foreach (double r in NavMapSettings.Ranges) range.Items.Add(new ComboBoxItem { Content = r.ToString("0.#", C) + " km" });
		range.SelectedIndex = Array.IndexOf(NavMapSettings.Ranges, m.RangeKm);
		range.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (range.SelectedIndex >= 0) Save((NavMapSettings x) => x with { RangeKm = NavMapSettings.Ranges[range.SelectedIndex] });
		};
		panel.Children.Add(Line("Shows ahead", range, Unit("(mouse wheel over the map, or the zoom keys)")));
		panel.Children.Add(Toggle("Auto zoom", "Zooms by itself so the next waypoint stays on the map (1 km at least). Zooming by hand switches it off.", m.AutoZoom, (bool on) => Save((NavMapSettings x) => x with { AutoZoom = on })));
		panel.Children.Add(Toggle("Show the track's own points", "Also draw the track's start, gates and landmarks, not only your route.", m.TrackPoints, (bool on) => Save((NavMapSettings x) => x with { TrackPoints = on })));

		(bool, string?) SaveKey(string key, bool zoomIn)
		{
			if (!RouteHotkeys.TryNormalise(key, out string normal, out string? problem)) return (false, problem);
			Save((NavMapSettings x) => zoomIn ? x with { ZoomInKey = normal } : x with { ZoomOutKey = normal });
			return (true, null);
		}
		panel.Children.Add(KeyRow("Zoom in", () => store.NavMap.ZoomInKey, (string key) => SaveKey(key, zoomIn: true), status));
		panel.Children.Add(KeyRow("Zoom out", () => store.NavMap.ZoomOutKey, (string key) => SaveKey(key, zoomIn: false), status));

		Button rebuildButton = new Button { Content = "Rebuild map from route" };
		ToolTip.SetTip(rebuildButton, "Draws the map again from your overlay route and the track, so no point is left out. It also does this by itself whenever the route changes.");
		rebuildButton.Click += (object? _, RoutedEventArgs _) => status.Text = rebuild();
		panel.Children.Add(rebuildButton);
		panel.Children.Add(status);
		return panel;
	}

	private static CheckBox Toggle(string text, string tip, bool on, Action<bool> set)
	{
		CheckBox box = new CheckBox { Content = text, IsChecked = on };
		ToolTip.SetTip(box, tip);
		box.IsCheckedChanged += (object? _, RoutedEventArgs _) => set(box.IsChecked == true);
		return box;
	}

	private static string OffsetHint(RouteBarAnchor anchor) => anchor switch
	{
		RouteBarAnchor.Left => "px in from the game's left edge",
		RouteBarAnchor.Right => "px in from the game's right edge",
		_ => "px (+ right, − left of center)"
	};

	internal static Control KeyRow(string label, Func<string> current, Func<string, (bool Ok, string? Problem)> save, TextBlock status)
	{
		TextBlock shown = new TextBlock
		{
			Text = Shown(current()),
			FontFamily = Mono,
			FontWeight = FontWeight.Bold,
			MinWidth = 150.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Button set = new Button { Content = "Set…" };
		Button clear = new Button { Content = "Clear" };
		ToolTip.SetTip(set, "Then press the key (with Ctrl / Alt / Shift if you like), mouse thumb button or joystick button. Esc cancels.");
		set.Click += async (object? _, RoutedEventArgs _) =>
		{
			set.IsEnabled = false;
			shown.Text = "press a key or button…";
			status.Text = "Waiting 10 s for " + label.ToLowerInvariant() + " - Esc cancels.";
			string? pressed;
			try
			{
				pressed = await HotkeyService.CaptureNextAsync(TimeSpan.FromSeconds(10.0));
			}
			catch (Exception ex)
			{
				pressed = null;
				status.Text = "Could not read keys and buttons: " + ex.Message;
			}
			set.IsEnabled = true;
			if (string.IsNullOrEmpty(pressed))
			{
				shown.Text = Shown(current());
				status.Text = pressed == null ? "Nothing pressed - " + label.ToLowerInvariant() + " not changed." : label + " not changed.";
				return;
			}
			(bool ok, string? problem) = save(pressed);
			shown.Text = Shown(current());
			status.Text = ok ? label + ": " + Shown(current()) : label + " not changed (" + pressed + "): " + problem;
		};
		clear.Click += (object? _, RoutedEventArgs _) =>
		{
			(bool ok, string? problem) = save("");
			shown.Text = Shown(current());
			status.Text = ok ? label + ": none" : problem ?? "";
		};
		return Line(label, shown, set, clear);
	}

	private static string Shown(string key) => key.Length == 0 ? "none" : key;

	// ───────────────────────── My Routes ▸ WHILE DRIVING ─────────────────────────

	/// <summary>Which route markers are bright: the focus choice, then the brightness rules.</summary>
	public static Control Brightness(RouteStore store)
	{
		StackPanel panel = new StackPanel { Spacing = 6.0 };

		ComboBox focus = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch };
		focus.Items.Add(new ComboBoxItem { Content = "All points bright" });
		focus.Items.Add(new ComboBoxItem { Content = "Next points only" });
		focus.Items.Add(new ComboBoxItem { Content = "Next + points within a distance" });
		focus.SelectedIndex = store.Focus switch { RouteFocus.All => 0, RouteFocus.NextOnly => 1, _ => 2 };
		TextBox within = NumberBox(store.FocusKm.ToString("0.#", C), BoxWidth);
		Control withinRow = Rule(null, "Within", within, "km");
		withinRow.IsVisible = focus.SelectedIndex == 2;
		void SaveFocus()
		{
			RouteFocus f = focus.SelectedIndex switch { 0 => RouteFocus.All, 1 => RouteFocus.NextOnly, _ => RouteFocus.NextAndNear };
			double km = double.TryParse(within.Text, NumberStyles.Float, C, out double k) ? k : store.FocusKm;
			store.SetFocus(f, km);
			within.Text = store.FocusKm.ToString("0.#", C);
			withinRow.IsVisible = f == RouteFocus.NextAndNear;
		}
		focus.SelectionChanged += (object? _, SelectionChangedEventArgs _) => SaveFocus();
		OnCommit(within, SaveFocus);
		panel.Children.Add(focus);
		panel.Children.Add(withinRow);

		MarkerBrightness b = store.Brightness;
		void Save(Func<MarkerBrightness, MarkerBrightness> change) => store.SetBrightness(change(store.Brightness));

		TextBox next = NumberBox(b.BrightNext.ToString(C), BoxWidth);
		OnCommit(next, () =>
		{
			if (int.TryParse(next.Text, NumberStyles.Integer, C, out int n)) Save((MarkerBrightness m) => m with { BrightNext = n });
			next.Text = store.Brightness.BrightNext.ToString(C);
		});
		ToolTip.SetTip(next, "How many points from the next one on are drawn full (1 = only the next point).");
		panel.Children.Add(Rule(null, "Bright next", next, "points"));

		panel.Children.Add(PercentRule(null, "Other points at", () => store.Brightness.OtherOpacity, (MarkerBrightness m, double v) => m with { OtherOpacity = v }, store, "Points no rule below covers."));

		CheckBox farOn = new CheckBox { IsChecked = b.FarOn };
		TextBox farKm = NumberBox(b.FarKm.ToString("0.#", C), BoxWidth);
		TextBox farPct = NumberBox(Pct(b.FarOpacity), BoxWidth);
		farOn.IsCheckedChanged += (object? _, RoutedEventArgs _) => Save((MarkerBrightness m) => m with { FarOn = farOn.IsChecked == true });
		OnCommit(farKm, () => { if (double.TryParse(farKm.Text, NumberStyles.Float, C, out double v)) Save((MarkerBrightness m) => m with { FarKm = v }); farKm.Text = store.Brightness.FarKm.ToString("0.#", C); });
		OnCommit(farPct, () => { if (TryPct(farPct.Text, out double v)) Save((MarkerBrightness m) => m with { FarOpacity = v }); farPct.Text = Pct(store.Brightness.FarOpacity); });
		ToolTip.SetTip(farOn, "Far points drawn fainter (default: beyond 50 km at 20%).");
		panel.Children.Add(Rule(farOn, "Beyond", farKm, "km"));
		panel.Children.Add(Rule(null, "at", farPct, "%", indent: true));

		CheckBox midOn = new CheckBox { IsChecked = b.MidOn };
		TextBox midFrom = NumberBox(b.MidFromKm.ToString("0.#", C), BoxWidth);
		TextBox midTo = NumberBox(b.MidToKm.ToString("0.#", C), BoxWidth);
		TextBox midPct = NumberBox(Pct(b.MidOpacity), BoxWidth);
		midOn.IsCheckedChanged += (object? _, RoutedEventArgs _) => Save((MarkerBrightness m) => m with { MidOn = midOn.IsChecked == true });
		void SaveMid()
		{
			double from = double.TryParse(midFrom.Text, NumberStyles.Float, C, out double f) ? f : store.Brightness.MidFromKm;
			double to = double.TryParse(midTo.Text, NumberStyles.Float, C, out double t) ? t : store.Brightness.MidToKm;
			Save((MarkerBrightness m) => m with { MidFromKm = from, MidToKm = to });
			midFrom.Text = store.Brightness.MidFromKm.ToString("0.#", C);
			midTo.Text = store.Brightness.MidToKm.ToString("0.#", C);
		}
		OnCommit(midFrom, SaveMid);
		OnCommit(midTo, SaveMid);
		OnCommit(midPct, () => { if (TryPct(midPct.Text, out double v)) Save((MarkerBrightness m) => m with { MidOpacity = v }); midPct.Text = Pct(store.Brightness.MidOpacity); });
		ToolTip.SetTip(midOn, "Points at middle distance (default 10 to 50 km) drawn brighter (or fainter) than other points.");
		panel.Children.Add(Rule(midOn, "Middle, from", midFrom, "km"));
		panel.Children.Add(Rule(null, "to", midTo, "km", indent: true));
		panel.Children.Add(Rule(null, "at", midPct, "%", indent: true));

		panel.Children.Add(PercentRule((MarkerBrightness m) => m.CheckpointsOn, "Checkpoints at", () => store.Brightness.CheckpointOpacity, (MarkerBrightness m, double v) => m with { CheckpointOpacity = v }, store,
			"CP, C, N, Start and Finish points at their own brightness, whatever the distance.", (MarkerBrightness m, bool on) => m with { CheckpointsOn = on }));
		panel.Children.Add(PercentRule((MarkerBrightness m) => m.ObstaclesOn, "Obstacles at", () => store.Brightness.ObstacleOpacity, (MarkerBrightness m, double v) => m with { ObstacleOpacity = v }, store,
			"Cautions, hazards and terrain (rocks, steep, canyon, water…) at their own brightness, whatever the distance.", (MarkerBrightness m, bool on) => m with { ObstaclesOn = on }));
		panel.Children.Add(Note("Order: next points, then near points, then checkpoints and obstacles, then the distance rules, then other points. The next point is always full."));
		return panel;
	}

	private static Control PercentRule(Func<MarkerBrightness, bool>? isOn, string text, Func<double> value, Func<MarkerBrightness, double, MarkerBrightness> setValue, RouteStore store, string tip, Func<MarkerBrightness, bool, MarkerBrightness>? setOn = null)
	{
		TextBox pct = NumberBox(Pct(value()), BoxWidth);
		OnCommit(pct, () =>
		{
			if (TryPct(pct.Text, out double v)) store.SetBrightness(setValue(store.Brightness, v));
			pct.Text = Pct(value());
		});
		CheckBox? on = null;
		if (isOn != null && setOn != null)
		{
			on = new CheckBox { IsChecked = isOn(store.Brightness) };
			on.IsCheckedChanged += (object? _, RoutedEventArgs _) => store.SetBrightness(setOn(store.Brightness, on.IsChecked == true));
		}
		Control row = Rule(on, text, pct, "%");
		ToolTip.SetTip(row, tip);
		return row;
	}

	private static string Pct(double opacity) => Math.Round(opacity * 100.0).ToString(C);

	private static bool TryPct(string? text, out double opacity)
	{
		opacity = 0.0;
		if (!double.TryParse((text ?? "").Replace("%", "").Trim(), NumberStyles.Float, C, out double pct)) return false;
		opacity = Math.Clamp(pct, 0.0, 100.0) / 100.0;
		return true;
	}

	// ───────────────────────── small helpers ─────────────────────────

	private static TextBox NumberBox(string text, double width) => new TextBox { Text = text, Width = width, FontSize = 12.0, Padding = new Thickness(4.0, 2.0), VerticalAlignment = VerticalAlignment.Center, HorizontalContentAlignment = HorizontalAlignment.Right };

	/// <summary>Runs <paramref name="commit"/> when the box loses focus or Enter is pressed.</summary>
	private static void OnCommit(TextBox box, Action commit)
	{
		box.LostFocus += (object? _, RoutedEventArgs _) => commit();
		box.KeyDown += (object? _, KeyEventArgs e) =>
		{
			if (e.Key == Key.Enter)
			{
				commit();
				e.Handled = true;
			}
		};
	}

	private static TextBlock Unit(string text) => new TextBlock { Text = text, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center };

	private static TextBlock Note(string text)
	{
		TextBlock t = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Opacity = 0.75 };
		return t;
	}

	private static TextBlock Sub(string text) => new TextBlock { Text = text, FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };

	private const double BoxWidth = 52.0;

	/// <summary>
	/// A brightness row in fixed columns - switch, label, one box, unit - so every box sits in the same column and
	/// nothing runs off a narrow panel. A rule with two or three values (Beyond, Middle) takes one row per value, the
	/// later ones indented under the first (<paramref name="indent"/>).
	/// </summary>
	private static Control Rule(CheckBox? toggle, string label, TextBox box, string unit, bool indent = false)
	{
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("48,104,Auto,*"), Margin = new Thickness(0.0, 2.0) };
		if (toggle != null)
		{
			toggle.Content = null;
			toggle.MinWidth = 0.0;
			toggle.VerticalAlignment = VerticalAlignment.Center;
			ToolTip.SetTip(toggle, ToolTip.GetTip(toggle) ?? label);
			row.Children.Add(toggle);
		}
		TextBlock name = new TextBlock
		{
			Text = label, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap,
			HorizontalAlignment = indent ? HorizontalAlignment.Right : HorizontalAlignment.Left, Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		Grid.SetColumn(name, 1);
		row.Children.Add(name);
		box.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(box, 2);
		row.Children.Add(box);
		TextBlock u = Unit(unit);
		u.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		Grid.SetColumn(u, 3);
		row.Children.Add(u);
		return row;
	}

	private static WrapPanel Wrap(params Control[] items)
	{
		WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control item in items)
		{
			item.Margin = new Thickness(0.0, 2.0, 6.0, 2.0);
			row.Children.Add(item);
		}
		return row;
	}

	private static Control Line(string label, params Control[] items)
	{
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		row.Children.Add(new TextBlock { Text = label, Width = 150.0, VerticalAlignment = VerticalAlignment.Center, FontSize = 12.0 });
		foreach (Control item in items)
		{
			item.VerticalAlignment = VerticalAlignment.Center;
			row.Children.Add(item);
		}
		return row;
	}
}
