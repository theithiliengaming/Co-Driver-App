using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Uplink.Panel.FeedCheck;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race Control ▸ Feed check (beta): watches drivers' VDO.Ninja feeds on this PC for r_DisplayInfo, for drivers racing without
/// Co-Driver. Open a driver's feed, put a box round the corner where r_DisplayInfo draws, calibrate with the driver (off, then on
/// for about 5 s), and switch the check on. Each feed is sampled in turn; the driver's light (green / yellow / grey) moves on the
/// board and every yellow and grey is logged with its length. Nothing is installed on the driver's PC, and nothing is decided
/// automatically. The feed windows must stay visible on screen (a second monitor works well).
/// </summary>
public sealed class FeedCheckView : UserControl
{
	private sealed class Watch
	{
		public PixelRect? Box;
		public double? Off;
		public double? On;
		public double? Threshold;
		public bool Enabled;
		public bool Showing;
		public int Streak;
		public double LastScore;
		public bool LastOk;
		public bool? SentShowing;
		public bool? SentWatching;
		public DateTime SentUtc;
		public string? LastStill;
	}

	private static readonly IBrush Accent = UiTheme.Brush(0xFF03B4C9u);
	private static readonly IBrush Muted = UiTheme.Brush(0xBECFE9F5u);
	private static readonly IBrush Green = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Yellow = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Grey = UiTheme.Brush(0xFF908C80u);

	private readonly IEventDeskSource _desk;
	private readonly Func<DeskEvent?> _event;
	private readonly Dictionary<string, Watch> _watches = new();
	private readonly StackPanel _rows = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _title = new TextBlock { FontSize = 14.0, FontWeight = FontWeight.SemiBold };
	private readonly TextBlock _status = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
	private readonly DispatcherTimer _tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
	private int _turn;
	private bool _busy;
	private readonly List<Action> _painters = new();
	private string _shape = "";

	public FeedCheckView(IEventDeskSource desk, Func<DeskEvent?> selected)
	{
		_desk = desk;
		_event = selected;
		StackPanel page = new StackPanel { Spacing = 10.0, Margin = new Thickness(14.0, 6.0) };
		page.Children.Add(_title);
		page.Children.Add(new TextBlock
		{
			Text = "For drivers racing without Co-Driver (or any driver, on request): race control checks their VDO.Ninja feed for r_DisplayInfo. 1) Open feed (keep the window visible). "
				+ "2) Set box… round the top-right corner where r_DisplayInfo draws. 3) In voice, ask the driver for r_DisplayInfo off: press Off. Then on for 5 s: press On. "
				+ "4) Switch Check on. If On isn't clearly different from Off, the feed is too poor to check (grey) - the driver raises their share quality or crops less. "
				+ "Calibrate… walks you through step 3. Boxes and calibrations are kept for the event, and a still of the feed is saved each time a light turns yellow (Stills). "
				+ "Not yet proven on real feeds: test with a few drivers first (resolutions, snowy backgrounds, share quality).",
			Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap
		});
		Button openAll = new Button { Content = "Open all feeds" };
		openAll.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (_event() is not { VdoPassword: { } pw } ev || TopLevel.GetTopLevel(this) is not { } top) return;
			foreach (DeskEntrant x in ev.Entrants.Where(x => x.StreamId != null)) await top.Launcher.LaunchUriAsync(new Uri(StreamLinks.View(x.StreamId!, pw)));
		};
		Button checkAll = new Button { Content = "Check every calibrated feed" };
		checkAll.Click += (object? _, RoutedEventArgs _) =>
		{
			int n = 0;
			foreach (Watch w in _watches.Values.Where(w => w.Threshold != null && !w.Enabled)) { w.Enabled = true; w.Streak = 0; n++; }
			_status.Text = n == 0 ? "No calibrated feeds waiting." : $"Checking {n} more feed{(n == 1 ? "" : "s")}.";
			Rebuild(force: true);
		};
		page.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { openAll, checkAll } });
		page.Children.Add(_rows);
		page.Children.Add(_status);
		Content = new ScrollViewer { Content = page };
		_tick.Tick += (object? _, EventArgs _) => Tick();
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Rebuild(force: true); _tick.Start(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
	}

	private Watch Of(string name)
	{
		if (_watches.TryGetValue(name, out Watch? w)) return w;
		w = new Watch();
		// A box and calibration saved for this event and driver come back after a restart.
		if (_event() is { } e && FeedCheckMemory.Find(e.Id, name) is { } saved)
		{
			w.Box = new PixelRect(saved.X, saved.Y, saved.W, saved.H);
			w.Off = saved.Off;
			w.On = saved.On;
			w.Threshold = saved.Off is { } o && saved.On is { } n ? FeedDetector.Threshold(o, n) : null;
		}
		return _watches[name] = w;
	}

	private void Remember(string name, Watch w)
	{
		if (_event() is { } e && w.Box is { } b) FeedCheckMemory.Save(e.Id, name, new FeedCheckMemory.Setup(b.X, b.Y, b.Width, b.Height, w.Off, w.On));
	}

	/// <summary>
	/// Evidence for a dispute: when a driver's light turns yellow, a still of their feed's box (and a wider frame round it)
	/// is saved on this PC, in feed-check-stills beside the app. It's their own broadcast.
	/// </summary>
	private void SaveStill(DeskEvent e, string name, Watch w)
	{
		if (w.Box is not { } b) return;
		try
		{
			int pad = Math.Max(b.Width, b.Height);
			int x = b.X - pad, y = b.Y - pad / 2, width = b.Width + pad * 2, height = b.Height + pad;
			byte[]? pixels = ScreenGrab.Grab(x, y, width, height) ?? ScreenGrab.Grab(b.X, b.Y, b.Width, b.Height);
			if (pixels == null) return;
			if (pixels.Length < width * height * 4) { width = b.Width; height = b.Height; }
			string folder = System.IO.Path.Combine(Uplink.Contracts.UserData.Folder, "feed-check-stills", Safe(e.Name));
			System.IO.Directory.CreateDirectory(folder);
			string file = System.IO.Path.Combine(folder, $"{Safe(name)} {DateTime.Now:yyyy-MM-dd HHmmss}.png");
			var bitmap = new Avalonia.Media.Imaging.WriteableBitmap(new PixelSize(width, height), new Vector(96, 96), Avalonia.Platform.PixelFormat.Bgra8888, Avalonia.Platform.AlphaFormat.Opaque);
			using (var fb = bitmap.Lock())
				System.Runtime.InteropServices.Marshal.Copy(pixels, 0, fb.Address, Math.Min(pixels.Length, fb.RowBytes * height));
			bitmap.Save(file);
			w.LastStill = file;
			_status.Text = $"{name}: yellow - a still of their feed is saved ({System.IO.Path.GetFileName(file)}).";
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException) { }
	}

	private static string Safe(string text) => new string(text.Select(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : '_').ToArray()).Trim();

	/// <summary>
	/// Calibrate with the driver, guided: the steps show on screen to read out in voice; each takes a few samples a second
	/// apart and keeps the steadiest. Off for 4 s, then on for 5 s.
	/// </summary>
	private async Task GuidedCalibrate(string name, Watch w, Action paint)
	{
		if (w.Box == null) { _status.Text = "Set the box first."; return; }
		async Task<double?> Steady(string say, int seconds)
		{
			var samples = new List<double>();
			for (int i = seconds; i > 0; i--)
			{
				_status.Text = $"{name}: {say} - {i}…";
				await Task.Delay(1000);
				if (Sample(w) is { } s) samples.Add(s);
			}
			if (samples.Count == 0) return null;
			samples.Sort();
			return samples[samples.Count / 2];
		}
		_status.Text = $"Ask {name} in voice: \"r_DisplayInfo OFF, please.\"";
		await Task.Delay(2500);
		w.Off = await Steady("r_DisplayInfo OFF", 4);
		_status.Text = $"Ask {name} in voice: \"r_DisplayInfo ON for five seconds.\"";
		await Task.Delay(2500);
		w.On = await Steady("r_DisplayInfo ON", 5);
		Calibrate(w);
		Remember(name, w);
		_status.Text = w.Threshold != null
			? $"{name}: calibrated ({Quality(w)}). Ask them to turn r_DisplayInfo off again, then switch Check on."
			: $"{name}: on and off look the same in that box - check the box sits on r_DisplayInfo, and ask them to raise their share quality (or race grey, marshal's call).";
		paint();
	}

	/// <summary>How clearly on and off differ: clear, fair or weak.</summary>
	private static string Quality(Watch w)
	{
		if (w.Off is not { } off || w.On is not { } on) return "-";
		double ratio = on / Math.Max(off, 0.001);
		return ratio >= 4 ? "clear" : ratio >= 2.4 ? "fair" : "weak - watch it";
	}

	private void Rebuild(bool force)
	{
		DeskEvent? e = _event();
		string shape = e == null ? "" : e.Id + string.Join(",", e.Entrants.Select(x => x.Name + x.StreamId));
		if (!force && shape == _shape) return;
		_shape = shape;
		_rows.Children.Clear();
		_painters.Clear();
		_title.Text = e == null ? "Pick an event under Events first." : "For: " + e.Name;
		if (e == null) return;
		if (e.VdoPassword == null) { _rows.Children.Add(new TextBlock { Text = "This event has no stream kit (VDO.Ninja links) yet - see Overlays.", Foreground = Muted }); return; }
		foreach (DeskEntrant x in e.Entrants.Where(x => x.StreamId != null).OrderBy(x => x.Order)) _rows.Children.Add(Row(e, x));
		if (_rows.Children.Count == 0) _rows.Children.Add(new TextBlock { Text = "No drivers with a VDO.Ninja stream id yet.", Foreground = Muted });
	}

	private Control Row(DeskEvent e, DeskEntrant x)
	{
		Watch w = Of(x.Name);
		Ellipse dot = new Ellipse { Width = 12.0, Height = 12.0, VerticalAlignment = VerticalAlignment.Center };
		TextBlock state = new TextBlock { FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, MinWidth = 260.0 };
		Button open = new Button { Content = "Open feed" };
		open.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (TopLevel.GetTopLevel(this) is { } top && x.StreamId != null && e.VdoPassword != null)
				await top.Launcher.LaunchUriAsync(new Uri(StreamLinks.View(x.StreamId, e.VdoPassword)));
		};
		Button box = new Button { Content = w.Box == null ? "Set box…" : "Box ✓" };
		box.Click += async (object? _, RoutedEventArgs _) =>
		{
			PixelRect? picked = await RegionPicker.PickAsync(TopLevel.GetTopLevel(this) as Window, $"Drag a box round the corner of {x.Name}'s feed where r_DisplayInfo draws (Esc cancels)");
			if (picked == null) return;
			w.Box = picked;
			w.Off = w.On = w.Threshold = null;
			box.Content = "Box ✓";
			Remember(x.Name, w);
		};
		Button off = new Button { Content = "Off" };
		ToolTip.SetTip(off, "Sample now, with the driver's r_DisplayInfo OFF.");
		off.Click += (object? _, RoutedEventArgs _) => { if (Sample(w) is { } s) { w.Off = s; Calibrate(w); Remember(x.Name, w); } };
		Button on = new Button { Content = "On" };
		ToolTip.SetTip(on, "Sample now, while the driver has r_DisplayInfo ON (ask them for about 5 seconds).");
		on.Click += (object? _, RoutedEventArgs _) => { if (Sample(w) is { } s) { w.On = s; Calibrate(w); Remember(x.Name, w); } };
		Button guided = new Button { Content = "Calibrate…" };
		ToolTip.SetTip(guided, "Guided: shows what to ask the driver in voice (off, then on for 5 s) and samples each step for you.");
		CheckBox check = new CheckBox { Content = "Check", IsChecked = w.Enabled };
		check.IsCheckedChanged += async (object? _, RoutedEventArgs _) =>
		{
			w.Enabled = check.IsChecked == true;
			w.Streak = 0;
			w.SentShowing = w.SentWatching = null;
			if (!w.Enabled) await Report(e, x.Name, w, force: true);
		};
		void Paint()
		{
			bool usable = w.Box != null && w.Threshold != null;
			IBrush ink = !w.Enabled ? Muted : !usable || !w.LastOk ? Grey : w.Showing ? Yellow : Green;
			dot.Fill = ink;
			state.Foreground = ink;
			state.Text = w.Box == null ? "no box yet"
				: w.Threshold == null ? (w.Off == null || w.On == null ? $"calibrate: off {(w.Off is { } o ? o.ToString("0.000") : "-")}, on {(w.On is { } n ? n.ToString("0.000") : "-")}" : "on and off look the same - feed too poor (grey)")
				: !w.Enabled ? $"ready · {Quality(w)} · line {w.Threshold:0.000}"
				: !w.LastOk ? "GREY · can't read the box (window hidden or moved?)"
				: (w.Showing ? "YELLOW · r_DisplayInfo seen" : "GREEN") + $" · {w.LastScore:0.000} / {w.Threshold:0.000}";
		}
		_painters.Add(Paint);
		Paint();
		guided.Click += async (object? _, RoutedEventArgs _) => await GuidedCalibrate(x.Name, w, Paint);
		Button still = new Button { Content = "Stills", IsVisible = true };
		ToolTip.SetTip(still, "Open the folder of stills saved when this event's lights turned yellow");
		still.Click += (object? _, RoutedEventArgs _) =>
		{
			string folder = System.IO.Path.Combine(Uplink.Contracts.UserData.Folder, "feed-check-stills", Safe(e.Name));
			System.IO.Directory.CreateDirectory(folder);
			try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = folder, UseShellExecute = true }); }
			catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
		};
		WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in new Control[] { dot, new TextBlock { Text = x.Name, FontWeight = FontWeight.SemiBold, Width = 170.0, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis }, open, box, guided, off, on, check, still, state })
		{
			c.Margin = new Thickness(0.0, 0.0, 8.0, 4.0);
			row.Children.Add(c);
		}
		return new Border { Padding = new Thickness(10.0, 6.0), CornerRadius = new CornerRadius(6.0), Background = UiTheme.Brush(0xFF0A1618u), Child = row, Tag = x.Name };
	}

	private void Calibrate(Watch w)
	{
		w.Threshold = w.Off is { } off && w.On is { } on ? FeedDetector.Threshold(off, on) : null;
		_status.Text = w.Threshold == null && w.Off != null && w.On != null
			? "Off and on look the same in this box: check the box sits on r_DisplayInfo, and ask the driver to raise their share quality."
			: w.Threshold != null ? "Calibrated. Switch Check on." : "One more sample needed.";
		PaintAll();
	}

	private static double? Sample(Watch w)
	{
		if (w.Box is not { } b) return null;
		byte[]? pixels = ScreenGrab.Grab(b.X, b.Y, b.Width, b.Height);
		return pixels == null ? null : FeedDetector.EdgeScore(pixels, b.Width, b.Height);
	}

	/// <summary>Samples the next feed being checked (in turn), folds it into that driver's verdict, and tells the server on change.</summary>
	private async void Tick()
	{
		if (_busy) return;
		_busy = true;
		try { await TickAsync(); }
		finally { _busy = false; }
	}

	private async Task TickAsync()
	{
		Rebuild(force: false);
		DeskEvent? e = _event();
		if (e == null) return;
		List<(string Name, Watch W)> on = _watches.Where(kv => kv.Value.Enabled && e.Entrants.Any(x => x.Name == kv.Key)).Select(kv => (kv.Key, kv.Value)).ToList();
		if (on.Count > 0)
		{
			(string name, Watch w) = on[_turn++ % on.Count];
			double? score = w.Threshold != null ? Sample(w) : null;
			w.LastOk = score != null;
			if (score is { } s)
			{
				w.LastScore = s;
				bool was = w.Showing;
				(w.Showing, w.Streak) = FeedDetector.Step(w.Showing, w.Streak, s >= w.Threshold!.Value);
				if (w.Showing && !was) SaveStill(e, name, w);
			}
			await Report(e, name, w, force: false);
		}
		PaintAll();
	}

	private async Task Report(DeskEvent e, string name, Watch w, bool force)
	{
		if (e.Phase is not (EventPhases.ReadyCheck or EventPhases.Started)) return;
		bool watching = w.Enabled && w.Threshold != null && w.LastOk;
		bool showing = watching && w.Showing;
		if (!force && showing == w.SentShowing && watching == w.SentWatching && DateTime.UtcNow - w.SentUtc < TimeSpan.FromSeconds(20)) return;
		w.SentShowing = showing;
		w.SentWatching = watching;
		w.SentUtc = DateTime.UtcNow;
		EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.FeedLight, EventId = e.Id, Name = name, On = showing, Watching = watching });
		if (!reply.Ok) _status.Text = name + ": " + (reply.Error ?? "the server said no");
	}

	private void PaintAll()
	{
		foreach (Action paint in _painters) paint();
	}
}

/// <summary>A see-through window over the whole screen: drag a box, get it back in screen pixels.</summary>
public sealed class RegionPicker : Window
{
	private readonly TaskCompletionSource<PixelRect?> _done = new();
	private readonly Rectangle _rect = new Rectangle { Stroke = UiTheme.Brush(0xFFFF914Du), StrokeThickness = 2, Fill = UiTheme.Brush(0x28FF914Du), IsVisible = false };
	private Point? _from;

	private RegionPicker(string hint, Screen? screen)
	{
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowInTaskbar = false;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Background = UiTheme.Brush(0x46000000u);
		Cursor = new Cursor(StandardCursorType.Cross);
		if (screen != null)
		{
			WindowStartupLocation = WindowStartupLocation.Manual;
			Position = screen.Bounds.Position;
			Width = screen.Bounds.Width / screen.Scaling;
			Height = screen.Bounds.Height / screen.Scaling;
		}
		else WindowState = WindowState.FullScreen;
		Canvas canvas = new Canvas();
		canvas.Children.Add(_rect);
		Border tip = new Border { Background = UiTheme.Brush(0xFF0A1618u), Padding = new Thickness(12.0, 6.0), CornerRadius = new CornerRadius(6.0), Child = new TextBlock { Text = hint, Foreground = UiTheme.Text } };
		Canvas.SetLeft(tip, 20);
		Canvas.SetTop(tip, 20);
		canvas.Children.Add(tip);
		Content = canvas;
		PointerPressed += (object? _, PointerPressedEventArgs e) => { _from = e.GetPosition(this); _rect.IsVisible = true; };
		PointerMoved += (object? _, PointerEventArgs e) =>
		{
			if (_from is not { } a) return;
			Point b = e.GetPosition(this);
			Canvas.SetLeft(_rect, Math.Min(a.X, b.X));
			Canvas.SetTop(_rect, Math.Min(a.Y, b.Y));
			_rect.Width = Math.Abs(a.X - b.X);
			_rect.Height = Math.Abs(a.Y - b.Y);
		};
		PointerReleased += (object? _, PointerReleasedEventArgs e) =>
		{
			if (_from is not { } a) return;
			Point b = e.GetPosition(this);
			PixelPoint p1 = this.PointToScreen(new Point(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y)));
			PixelPoint p2 = this.PointToScreen(new Point(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y)));
			PixelRect r = new PixelRect(p1, p2);
			_done.TrySetResult(r.Width >= 8 && r.Height >= 8 ? r : null);
			Close();
		};
		KeyDown += (object? _, KeyEventArgs e) => { if (e.Key == Key.Escape) { _done.TrySetResult(null); Close(); } };
		Closed += (object? _, EventArgs _) => _done.TrySetResult(null);
	}

	/// <summary>Covers every screen; the box dragged on any of them comes back in screen pixels (Esc on any cancels).</summary>
	public static async Task<PixelRect?> PickAsync(Window? owner, string hint)
	{
		IReadOnlyList<Screen> screens = owner?.Screens.All ?? Array.Empty<Screen>();
		List<RegionPicker> pickers = screens.Count == 0 ? new() { new RegionPicker(hint, null) } : screens.Select(sc => new RegionPicker(hint, sc)).ToList();
		foreach (RegionPicker p in pickers) p.Show();
		pickers[0].Activate();
		PixelRect? result = (await Task.WhenAny(pickers.Select(p => p._done.Task))).Result;
		foreach (RegionPicker p in pickers) if (p.IsVisible) p.Close();
		return result;
	}
}
