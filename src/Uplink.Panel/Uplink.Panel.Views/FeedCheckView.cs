using System;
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
	}

	private static readonly IBrush Accent = new SolidColorBrush(Color.FromRgb(3, 180, 201));
	private static readonly IBrush Muted = new SolidColorBrush(Color.FromArgb(190, 207, 233, 245));
	private static readonly IBrush Green = new SolidColorBrush(Color.FromRgb(95, 224, 160));
	private static readonly IBrush Yellow = new SolidColorBrush(Color.FromRgb(255, 214, 102));
	private static readonly IBrush Grey = new SolidColorBrush(Color.FromRgb(144, 140, 128));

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
			Text = "BETA. For drivers racing without Co-Driver: race control checks their VDO.Ninja feed for r_DisplayInfo. 1) Open feed (keep the window visible). "
				+ "2) Set box… round the top-right corner where r_DisplayInfo draws. 3) In voice, ask the driver for r_DisplayInfo off: press Off. Then on for 5 s: press On. "
				+ "4) Switch Check on. If On isn't clearly different from Off, the feed is too poor to check (grey) - the driver raises their share quality or crops less.",
			Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap
		});
		page.Children.Add(_rows);
		page.Children.Add(_status);
		Content = new ScrollViewer { Content = page };
		_tick.Tick += (object? _, EventArgs _) => Tick();
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Rebuild(force: true); _tick.Start(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
	}

	private Watch Of(string name) => _watches.TryGetValue(name, out Watch? w) ? w : _watches[name] = new Watch();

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
		};
		Button off = new Button { Content = "Off" };
		ToolTip.SetTip(off, "Sample now, with the driver's r_DisplayInfo OFF.");
		off.Click += (object? _, RoutedEventArgs _) => { if (Sample(w) is { } s) { w.Off = s; Calibrate(w); } };
		Button on = new Button { Content = "On" };
		ToolTip.SetTip(on, "Sample now, while the driver has r_DisplayInfo ON (ask them for about 5 seconds).");
		on.Click += (object? _, RoutedEventArgs _) => { if (Sample(w) is { } s) { w.On = s; Calibrate(w); } };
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
				: !w.Enabled ? $"ready · line {w.Threshold:0.000}"
				: !w.LastOk ? "GREY · can't read the box (window hidden or moved?)"
				: (w.Showing ? "YELLOW · r_DisplayInfo seen" : "GREEN") + $" · {w.LastScore:0.000} / {w.Threshold:0.000}";
		}
		_painters.Add(Paint);
		Paint();
		WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in new Control[] { dot, new TextBlock { Text = x.Name, FontWeight = FontWeight.SemiBold, Width = 170.0, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis }, open, box, off, on, check, state })
		{
			c.Margin = new Thickness(0.0, 0.0, 8.0, 4.0);
			row.Children.Add(c);
		}
		return new Border { Padding = new Thickness(10.0, 6.0), CornerRadius = new CornerRadius(6.0), Background = new SolidColorBrush(Color.FromRgb(10, 22, 24)), Child = row, Tag = x.Name };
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
				(w.Showing, w.Streak) = FeedDetector.Step(w.Showing, w.Streak, s >= w.Threshold!.Value);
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
	private readonly Rectangle _rect = new Rectangle { Stroke = new SolidColorBrush(Color.FromRgb(255, 145, 77)), StrokeThickness = 2, Fill = new SolidColorBrush(Color.FromArgb(40, 255, 145, 77)), IsVisible = false };
	private Point? _from;

	private RegionPicker(string hint, Screen? screen)
	{
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowInTaskbar = false;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Background = new SolidColorBrush(Color.FromArgb(70, 0, 0, 0));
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
		Border tip = new Border { Background = new SolidColorBrush(Color.FromRgb(10, 22, 24)), Padding = new Thickness(12.0, 6.0), CornerRadius = new CornerRadius(6.0), Child = new TextBlock { Text = hint, Foreground = Brushes.White } };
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
