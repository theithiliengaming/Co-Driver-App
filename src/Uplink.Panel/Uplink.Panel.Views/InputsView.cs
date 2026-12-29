using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.0.6: Telemetry ▸ Inputs - your sticks, throttles, pedals and bound keys: what your ship is being told to do,
/// live here, over the game (the input overlay, for OBS), and kept with each flight run for Flight Course ▸ Replay.
/// Read on this PC only, never from the game's memory or telemetry, and never sent anywhere.
/// </summary>
public sealed class InputsView : UserControl
{
	private readonly ShellViewModel _shell;
	private readonly InputBoxes _live = new() { Back = 0.5 };
	private readonly TextBlock _status = new() { FontSize = 12, TextWrapping = TextWrapping.Wrap };
	private readonly StackPanel _devices = new() { Spacing = 2 };
	private readonly TextBlock _said = new() { FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = Good };
	private DateTime _drawn;
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	public InputsView(ShellViewModel shell)
	{
		_shell = shell;
		_live.Width = 450;
		_live.Height = 138;
		_live.HorizontalAlignment = HorizontalAlignment.Left;
		Content = new ScrollViewer { Content = Build() };
		Action changed = () => Dispatcher.UIThread.Post(Refresh);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _shell.Inputs.Changed += changed; InputSettings.Changed += Rebuild; Refresh(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _shell.Inputs.Changed -= changed; InputSettings.Changed -= Rebuild; };
	}

	private void Rebuild() => Dispatcher.UIThread.Post(() => { if (Content is ScrollViewer sv) sv.Content = Build(); Refresh(); });

	private Control Build()
	{
		var s = InputSettings.Current;
		CheckBox on = new CheckBox { Content = "Read my sticks and bound keys", IsChecked = s.On, FontWeight = FontWeight.SemiBold };
		on.IsCheckedChanged += (object? _, RoutedEventArgs _) => InputSettings.Set(InputSettings.Current with { On = on.IsChecked == true });
		CheckBox record = new CheckBox { Content = "Keep them with each flight run (for Flight Course ▸ Replay)", IsChecked = s.RecordWithRuns };
		record.IsCheckedChanged += (object? _, RoutedEventArgs _) => InputSettings.Set(InputSettings.Current with { RecordWithRuns = record.IsChecked == true });

		Button calibrate = new Button { Content = "Calibrate" };
		ToolTip.SetTip(calibrate, "Let go of your sticks and pedals, then press: each axis resting near its middle is taken as its middle");
		calibrate.Click += (object? _, RoutedEventArgs _) => { int n = _shell.Inputs.Calibrate(); _said.Text = n > 0 ? $"Calibrated {n} axes." : "No axes to calibrate - are the sticks plugged in, and Inputs on?"; };
		Button browse = new Button { Content = "Pick actionmaps.xml…" };
		ToolTip.SetTip(browse, "Your Star Citizen binds: …\\StarCitizen\\LIVE\\user\\client\\0\\Profiles\\default\\actionmaps.xml");
		browse.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (TopLevel.GetTopLevel(this) is not { } top) return;
			var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Your Star Citizen actionmaps.xml", AllowMultiple = false, FileTypeFilter = new[] { new FilePickerFileType("actionmaps.xml") { Patterns = new[] { "actionmaps.xml", "*.xml" } } } });
			if (files.Count > 0 && files[0].TryGetLocalPath() is { } path) { InputSettings.Set(InputSettings.Current with { ActionmapsPath = path }); _shell.Inputs.ReloadBinds(); }
		};
		Button reload = new Button { Content = "Read Binds Again" };
		reload.Click += (object? _, RoutedEventArgs _) => { _shell.Inputs.ReloadBinds(); Refresh(); };

		CheckBox overlay = new CheckBox { Content = "Show the input overlay over the game", IsChecked = s.Overlay };
		overlay.IsCheckedChanged += (object? _, RoutedEventArgs _) => InputSettings.Set(InputSettings.Current with { Overlay = overlay.IsChecked == true });
		ComboBox size = new ComboBox { MinWidth = 110 };
		foreach (string n in new[] { "Small", "Medium", "Large" }) size.Items.Add(n);
		size.SelectedIndex = s.OverlaySize switch { "small" => 0, "large" => 2, _ => 1 };
		size.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { string v = size.SelectedIndex switch { 0 => "small", 2 => "large", _ => "medium" }; if (v != InputSettings.Current.OverlaySize) InputSettings.Set(InputSettings.Current with { OverlaySize = v }); };
		Slider back = new Slider { Minimum = 0, Maximum = 1, Value = s.OverlayBack, Width = 160 };
		back.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
		{
			if (e.Property == Avalonia.Controls.Primitives.RangeBase.ValueProperty) { InputOverlay.Window?.Apply(); }
		};
		back.AddHandler(PointerReleasedEvent, (object? _, Avalonia.Input.PointerReleasedEventArgs _) => InputSettings.Set(InputSettings.Current with { OverlayBack = Math.Round(back.Value, 2) }), RoutingStrategies.Tunnel | RoutingStrategies.Bubble, handledEventsToo: true);
		ToggleButton move = new ToggleButton { Content = "Move It", IsChecked = InputOverlay.Window?.Moving == true };
		ToolTip.SetTip(move, "While on, drag the overlay where you want it on the screen; off again, it lets the mouse through to the game");
		move.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (InputOverlay.Window is { } w) w.Moving = move.IsChecked == true; else { move.IsChecked = false; _said.Text = "Turn the overlay on first."; } };
		Button resetPlace = new Button { Content = "Back to Bottom Middle" };
		resetPlace.Click += (object? _, RoutedEventArgs _) => InputSettings.Set(InputSettings.Current with { OverlayX = -1, OverlayY = -1 });

		return new StackPanel
		{
			Spacing = 12,
			Margin = new Thickness(16),
			MaxWidth = 900,
			HorizontalAlignment = HorizontalAlignment.Left,
			Children =
			{
				Card("Inputs",
					Note("What your ship is being told to do: your sticks, throttles and pedals, and the keys and mouse buttons you bound to flying, as Star Citizen reads your binds (your actionmaps.xml, plus the game's usual keys). Keys are only checked as held or not, only those bound to these controls, and only while Star Citizen is in front. Read on this PC only - never from the game's memory or telemetry - and never sent anywhere. Mouse steering isn't shown."),
					on, record, _live, _status, _said),
				Card("Your Binds and Devices",
					new WrapPanel { Children = { Gap(calibrate), Gap(reload), Gap(browse) } },
					_devices),
				Card("Input Overlay",
					Note("Your inputs over the game, for you or your stream: OBS can capture it (add it as a Window Capture of 'Uplink Inputs', or use Game Capture with 'Capture third-party overlays'). It never takes the mouse or keyboard from the game, except while you move it. Needs the game in Borderless (Windows lets nothing draw over exclusive Fullscreen)."),
					overlay,
					new WrapPanel { Children = { Gap(new TextBlock { Text = "Size", VerticalAlignment = VerticalAlignment.Center }), Gap(size), Gap(new TextBlock { Text = "Background", VerticalAlignment = VerticalAlignment.Center }), Gap(back) } },
					new WrapPanel { Children = { Gap(move), Gap(resetPlace) } }),
				Note("The input boxes follow CitizenSpooner's Spooner Systems (its Stick Inputs), with his permission; Uplink's are its own code.")
			}
		};
	}

	private void Refresh()
	{
		if ((DateTime.UtcNow - _drawn).TotalMilliseconds < 30) return;
		_drawn = DateTime.UtcNow;
		var hub = _shell.Inputs;
		_live.State = hub.Now;
		_live.InvalidateVisual();
		var s = InputSettings.Current;
		if (!s.On) { _status.Text = "Off. Turn it on to read your sticks and bound keys."; _status.Foreground = Muted; }
		else if (hub.Problem is { } p) { _status.Text = p; _status.Foreground = Bad; }
		else
		{
			_status.Text = $"{hub.Devices.Count} device{(hub.Devices.Count == 1 ? "" : "s")} · {hub.Binds.Count} binds from {(hub.BindsFile ?? "the game's usual keys (no actionmaps.xml found)")} · " + (hub.GameInFront ? "Star Citizen is in front: keys are read" : "keys are read only with Star Citizen in front");
			_status.Foreground = Muted;
		}
		// The device list changes rarely: draw it again only when the names change.
		string names = string.Join("|", hub.Devices.Select(d => d.Name));
		if (_devices.Tag as string != names)
		{
			_devices.Tag = names;
			_devices.Children.Clear();
			if (hub.Devices.Count == 0) _devices.Children.Add(Note(s.On ? "No sticks heard from yet - move one." : "Turn Inputs on to find your sticks."));
			foreach (var (inst, product) in hub.Binds.Sticks.OrderBy(k => k.Key))
				_devices.Children.Add(new TextBlock { FontSize = 12, Text = $"js{inst}: {product.Trim()}" + (Uplink.Navigation.Inputs.FlightBinds.UsbIds(product) is { } ids && hub.Devices.Any(d => d.Vendor == ids.Vendor && d.Product == ids.Product) ? "  · found" : "  · not plugged in") });
			foreach (var d in hub.Devices.Where(d => !hub.Binds.Sticks.Values.Any(p => Uplink.Navigation.Inputs.FlightBinds.UsbIds(p) is { } ids && ids.Vendor == d.Vendor && ids.Product == d.Product)))
				_devices.Children.Add(new TextBlock { FontSize = 12, Foreground = Muted, Text = $"Also plugged in: USB {d.Vendor:X4}:{d.Product:X4} (not in your binds file)" });
		}
	}

	private static Control Gap(Control c) { c.Margin = new Thickness(0, 0, 8, 4); return c; }
	private static TextBlock Note(string text) => new() { Text = text, FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = Muted };

	private static Border Card(string title, params Control[] items)
	{
		var body = new StackPanel { Spacing = 8 };
		body.Children.Add(new TextBlock { Text = title, FontSize = 15, FontWeight = FontWeight.SemiBold });
		foreach (Control c in items) body.Children.Add(c);
		Border b = RouteBarLook.Panel();
		b.Child = body;
		return b;
	}
}
