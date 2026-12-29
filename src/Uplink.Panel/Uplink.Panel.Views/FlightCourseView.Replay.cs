using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.0.5: Replay - recorded runs flown again in 3D over the course and the ground: each racer's line, an icon with
/// its speed and direction, gates passed, time out of bounds and dips into the ground. Your own runs stack up against
/// each other for practice; an event's runs for a debrief. The Stream Window is a clean view to capture in OBS.
/// Positions come from the game's display info (r_DisplayInfo), never telemetry.
/// </summary>
public sealed partial class FlightCourseView
{
	private sealed class ReplayState
	{
		public readonly List<(ReplayTrack Track, GhostRun Run)> Tracks = new();
		public readonly List<ReplayMoment> Moments = new();
		public long Ms;
		public bool Playing;
		public double Speed = 1;
		public string? Follow;
		/// <summary>Seconds of line behind each racer; 0: the whole line.</summary>
		public double TrailS;
		public bool Vectors = true;
		public bool LineUp = true;
		public bool Orbit;
		public long First => Tracks.Count == 0 ? 0 : Tracks.Min(t => t.Track.FirstMs);
		public long Last => Tracks.Count == 0 ? 0 : Tracks.Max(t => t.Track.LastMs);
	}

	private static readonly string[] ReplayColours = { "#7fe3ff", "#ffc43d", "#ff6b6b", "#5be37d", "#e85ad6", "#ff8a3d", "#9b6bff", "#f2f2f2" };
	private readonly ReplayState _replay = new();
	private readonly HashSet<string> _replayPicked = new();
	private DispatcherTimer? _replayTick;
	private DateTime _replayWall;
	private readonly List<Viewport> _streamViews = new();
	private Slider? _replaySlider;
	private TextBlock? _replayClock;
	private bool _sliding;

	/// <summary>The runs that can be replayed here: saved runs on this course's moon or planet (or any, with no course).</summary>
	private List<(string Path, GhostRun Run)> ReplayRuns() =>
		GhostStore.All().Where(r => r.Run.Samples.Count > 1 && (_course is not { } c || !c.IsLocal || string.Equals(r.Run.Container, c.Container, StringComparison.OrdinalIgnoreCase)))
			.OrderByDescending(r => r.Run.CreatedUtc).Select(r => (r.Path, r.Run)).ToList();

	/// <summary>Builds the replay from the picked runs (lined up at the start gate when asked) and works out its moments.</summary>
	private void ReplayLoad() => ReplayLoad(_eventRuns ?? ReplayRuns().Where(r => _replayPicked.Contains(r.Path)).ToList());

	/// <summary>An event's runs, from its files (race control's download); null: your saved runs.</summary>
	private List<(string Path, GhostRun Run)>? _eventRuns;
	private string _eventName = "";

	/// <summary>Opens an event's files (.zip from race control: every driver's trail) to replay.</summary>
	private async System.Threading.Tasks.Task OpenEventFilesAsync()
	{
		if (TopLevel.GetTopLevel(this) is not { } top) return;
		var files = await top.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
		{
			Title = "Open an event's files",
			AllowMultiple = false,
			FileTypeFilter = new[] { new Avalonia.Platform.Storage.FilePickerFileType("Event files") { Patterns = new[] { "*.zip" } } }
		});
		if (files.Count == 0) return;
		try
		{
			await using var stream = await files[0].OpenReadAsync();
			if (stream.Length > ReplayFiles.MaxBytes) { Say("That file is too big to replay.", bad: true); return; }
			using var buffer = new System.IO.MemoryStream();
			await stream.CopyToAsync(buffer);
			var trails = ReplayFiles.ReadEventZip(buffer.ToArray(), out string? problem);
			if (trails.Count == 0) { Say("Couldn't replay it: " + problem, bad: true); return; }
			_eventRuns = trails.Take(24).Select(t => ("event:" + t.Uuid, new GhostRun { Name = t.Name, Driver = t.Name, Container = t.Container, CreatedUtc = t.StartUtc, Samples = t.Samples })).ToList();
			_eventName = System.IO.Path.GetFileNameWithoutExtension(files[0].Name);
			_replay.LineUp = false;
			ReplayLoad();
			DrawSide();
			string elsewhere = _course is { IsLocal: true } c && trails.Any(t => !string.Equals(t.Container, c.Container, StringComparison.OrdinalIgnoreCase)) ? " Some trails are on another moon or planet than this course." : "";
			Say($"{_eventRuns.Count} drivers' runs from {_eventName}, in real time." + (trails.Count > 24 ? " (The first 24.)" : "") + elsewhere);
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException) { Say("Couldn't open it: " + ex.Message, bad: true); }
	}

	/// <summary>CI: replays these runs (not from the runs folder), halfway through; with the Stream Window open when asked.</summary>
	public void PreviewReplay(IEnumerable<GhostRun> runs, bool stream)
	{
		ReplayLoad(runs.Select((r, i) => ("preview-" + i, r)));
		// Halfway through the first run that has inputs (so they show), else 2/5 of the way.
		var withInputs = _replay.Tracks.FirstOrDefault(t => t.Run.Inputs.Count > 0).Track;
		_replay.Ms = withInputs != null ? (withInputs.FirstMs + withInputs.LastMs) / 2 : _replay.First + (_replay.Last - _replay.First) * 2 / 5;
		DrawSide();
		ReplayRedraw();
		if (stream) OpenStreamWindow();
	}

	private void ReplayLoad(IEnumerable<(string Path, GhostRun Run)> picked)
	{
		_replay.Tracks.Clear();
		_replay.Moments.Clear();
		int i = 0;
		foreach (var (path, run) in picked.OrderBy(r => r.Run.CreatedUtc))
		{
			string name = run.Driver.Length > 0 ? run.Driver : run.Name;
			if (_replay.Tracks.Any(t => t.Track.Name == name)) name = run.Name.Length > 0 ? run.Name : name + " " + (i + 1);
			var track = new ReplayTrack { Id = path, Name = name, Colour = ReplayColours[i % ReplayColours.Length], Samples = run.Samples.Where(s => s.Length >= 4).ToList() };
			_replay.Tracks.Add((track, run));
			i++;
		}
		var tracks = _replay.Tracks.Select(t => t.Track).ToList();
		if (_replay.LineUp) ReplayAnalysis.AlignAtStart(tracks, _course);
		else
		{
			// Real time: each run where it was in the day, from the earliest.
			DateTime first = _replay.Tracks.Count == 0 ? default : _replay.Tracks.Min(t => t.Run.CreatedUtc);
			foreach (var (t, run) in _replay.Tracks) t.OffsetMs = (long)(run.CreatedUtc - first).TotalMilliseconds;
		}
		var grid = _course is { } c && c.IsLocal && c.Container.Length > 0 ? _shell.Ground.Grid(c.Container) : null;
		Func<Vec3, double?> ground = p => grid != null && grid.Cells.TryGetValue(grid.Key(p), out var cell) ? Vec.Length(cell.Mean) : null;
		foreach (ReplayTrack t in tracks)
		{
			if (_course != null) _replay.Moments.AddRange(ReplayAnalysis.Course(t, _course));
			if (grid is { Count: > 0 }) _replay.Moments.AddRange(ReplayAnalysis.Ground(t, ground));
		}
		_replay.Moments.Sort((a, b) => a.Ms.CompareTo(b.Ms));
		_replay.Ms = _replay.First;
		_replay.Playing = false;
		if (_replay.Follow != null && tracks.All(t => t.Id != _replay.Follow)) _replay.Follow = null;
		ReplayRedraw();
	}

	internal IReadOnlyList<(ReplayTrack Track, GhostRun Run)> ReplayTracks => _replay.Tracks;

	private void ReplayPlay(bool on)
	{
		if (_replay.Tracks.Count == 0) { Say("Pick one or more runs to replay first.", bad: true); return; }
		if (on && _replay.Ms >= _replay.Last) _replay.Ms = _replay.First;
		_replay.Playing = on;
		_replayWall = DateTime.UtcNow;
		_replayTick ??= new DispatcherTimer(TimeSpan.FromMilliseconds(33), DispatcherPriority.Render, (_, _) => ReplayStep());
		if (on) _replayTick.Start(); else _replayTick.Stop();
		DrawSide();
	}

	private void ReplayStep()
	{
		DateTime now = DateTime.UtcNow;
		double dt = (now - _replayWall).TotalMilliseconds;
		_replayWall = now;
		if (!_replay.Playing) return;
		_replay.Ms += (long)(dt * _replay.Speed);
		if (_replay.Ms >= _replay.Last) { _replay.Ms = _replay.Last; _replay.Playing = false; _replayTick?.Stop(); DrawSide(); }
		ReplayRedraw();
	}

	private void ReplayRedraw()
	{
		if (_replaySlider != null && !_sliding)
		{
			_replaySlider.Minimum = _replay.First;
			_replaySlider.Maximum = Math.Max(_replay.First + 1, _replay.Last);
			_replaySlider.Value = _replay.Ms;
		}
		if (_replayClock != null) _replayClock.Text = ReplayAnalysis.FormatMs(_replay.Ms) + " / " + ReplayAnalysis.FormatMs(_replay.Last);
		_view.InvalidateVisual();
		foreach (Viewport v in _streamViews) v.InvalidateVisual();
	}

	private void ReplayJump(long ms)
	{
		_replay.Ms = Math.Clamp(ms, _replay.First, _replay.Last);
		ReplayRedraw();
	}

	/// <summary>The Replay card on the right.</summary>
	private Control ReplayCard()
	{
		var runs = _eventRuns ?? ReplayRuns();
		StackPanel pick = new StackPanel { Spacing = 2 };
		if (_eventRuns != null)
		{
			Button mine = Small("Back to My Runs", "Replay your own saved runs instead", true, () => { _eventRuns = null; _replay.LineUp = true; ReplayLoad(); DrawSide(); });
			pick.Children.Add(new WrapPanel { Children = { new TextBlock { Text = "Event: " + _eventName + "  ", FontSize = 12, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center }, mine } });
			foreach (var (t, _) in _replay.Tracks)
				pick.Children.Add(new TextBlock { Text = t.Name, FontSize = 12, Foreground = Color.TryParse(t.Colour, out Color ec) ? new SolidColorBrush(ec) : Muted });
		}
		foreach (var (path, run) in (_eventRuns != null ? new List<(string, GhostRun)>() : runs).Take(40))
		{
			string when = run.CreatedUtc == default ? "" : run.CreatedUtc.ToLocalTime().ToString("MMM d, HH:mm", CultureInfo.InvariantCulture);
			string time = run.FinishMs is long f ? ReplayAnalysis.FormatMs(f) : "not finished";
			CheckBox on = new CheckBox { IsChecked = _replayPicked.Contains(path), FontSize = 12, Content = $"{(run.Driver.Length > 0 ? run.Driver + " · " : "")}{run.Name} · {time} · {when}" };
			int at = _replay.Tracks.FindIndex(t => t.Track.Id == path);
			if (at >= 0 && Color.TryParse(_replay.Tracks[at].Track.Colour, out Color col)) on.Foreground = new SolidColorBrush(col);
			on.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
			{
				if (on.IsChecked == true) { if (_replayPicked.Count >= 8) { on.IsChecked = false; Say("Up to 8 runs at once.", bad: true); return; } _replayPicked.Add(path); }
				else _replayPicked.Remove(path);
				Dispatcher.UIThread.Post(() => { ReplayLoad(); DrawSide(); });
			};
			pick.Children.Add(on);
		}
		if (runs.Count == 0 && _eventRuns == null) pick.Children.Add(Note("No runs here yet. Arm this course in Race ▸ Practice and fly through the start gate: each run is kept by itself for Replay, finished or stopped - with your inputs when Telemetry ▸ Inputs is on."));

		Button play = new Button { Content = _replay.Playing ? "❚❚ Pause" : "▶ Play", MinWidth = 80 };
		play.Click += (object? _, RoutedEventArgs _) => ReplayPlay(!_replay.Playing);
		Button back = Small("⏮", "Back to the start", true, () => ReplayJump(_replay.First));
		ComboBox speed = new ComboBox { MinWidth = 70 };
		double[] speeds = { 0.25, 0.5, 1, 2, 4, 8 };
		foreach (double s in speeds) speed.Items.Add(s.ToString("0.##", CultureInfo.InvariantCulture) + "×");
		speed.SelectedIndex = Math.Max(0, Array.IndexOf(speeds, _replay.Speed));
		speed.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (speed.SelectedIndex >= 0) _replay.Speed = speeds[speed.SelectedIndex]; };
		_replaySlider = new Slider { Minimum = _replay.First, Maximum = Math.Max(_replay.First + 1, _replay.Last), Value = _replay.Ms, HorizontalAlignment = HorizontalAlignment.Stretch };
		_replaySlider.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
		{
			if (e.Property != RangeBase.ValueProperty || _replaySlider == null) return;
			if (Math.Abs(_replaySlider.Value - _replay.Ms) > 40) { _sliding = true; ReplayJump((long)_replaySlider.Value); _sliding = false; }
		};
		_replayClock = new TextBlock { FontSize = 12, FontFamily = new FontFamily("Consolas, Menlo, monospace"), VerticalAlignment = VerticalAlignment.Center, Text = ReplayAnalysis.FormatMs(_replay.Ms) + " / " + ReplayAnalysis.FormatMs(_replay.Last) };

		ComboBox follow = new ComboBox { MinWidth = 140 };
		follow.Items.Add(new ComboBoxItem { Content = "Free camera", Tag = "" });
		foreach (var (t, _) in _replay.Tracks) follow.Items.Add(new ComboBoxItem { Content = "Follow " + t.Name, Tag = t.Id });
		follow.SelectedIndex = Math.Max(0, _replay.Tracks.FindIndex(t => t.Track.Id == _replay.Follow) + 1);
		follow.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { _replay.Follow = (follow.SelectedItem as ComboBoxItem)?.Tag is string id && id.Length > 0 ? id : null; ReplayRedraw(); };
		ComboBox trail = new ComboBox { MinWidth = 110 };
		double[] trails = { 0, 5, 15, 30, -1 };
		foreach (string n in new[] { "Whole line", "Last 5 s", "Last 15 s", "Last 30 s", "No line" }) trail.Items.Add(n);
		trail.SelectedIndex = Math.Max(0, Array.IndexOf(trails, _replay.TrailS));
		trail.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (trail.SelectedIndex >= 0) { _replay.TrailS = trails[trail.SelectedIndex]; ReplayRedraw(); } };
		CheckBox vectors = new CheckBox { Content = "Speed and direction arrows", IsChecked = _replay.Vectors, FontSize = 12 };
		vectors.IsCheckedChanged += (object? _, RoutedEventArgs _) => { _replay.Vectors = vectors.IsChecked == true; ReplayRedraw(); };
		CheckBox lineUp = new CheckBox { Content = "Line runs up at the start gate", IsChecked = _replay.LineUp, FontSize = 12 };
		ToolTip.SetTip(lineUp, "On: every run starts together at the start gate, to compare lines. Off: real time, each run where it was in the day.");
		lineUp.IsCheckedChanged += (object? _, RoutedEventArgs _) => { _replay.LineUp = lineUp.IsChecked == true; Dispatcher.UIThread.Post(() => { ReplayLoad(); DrawSide(); }); };
		Button openEvent = new Button { Content = "Open Event Files…" };
		ToolTip.SetTip(openEvent, "Replay an event: open its files (.zip, from Race Control's event download) - every driver's line, in real time");
		openEvent.Click += (object? _, RoutedEventArgs _) => _ = OpenEventFilesAsync();
		Button stream = new Button { Content = "Stream Window" };
		ToolTip.SetTip(stream, "A clean replay view in its own window, with the clock and standings - add it to OBS as a Window Capture for Twitch or YouTube");
		stream.Click += (object? _, RoutedEventArgs _) => OpenStreamWindow();

		StackPanel moments = new StackPanel { Spacing = 1 };
		foreach (ReplayMoment m in _replay.Moments.Take(60))
		{
			var t = _replay.Tracks.FirstOrDefault(x => x.Track.Id == m.TrackId).Track;
			Button jump = new Button { Background = Brushes.Transparent, Padding = new Thickness(2, 1), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left };
			jump.Content = new TextBlock
			{
				Text = $"{ReplayAnalysis.FormatMs(m.Ms)}  {(t?.Name ?? "")}: {m.Text}", FontSize = 11, TextWrapping = TextWrapping.Wrap,
				Foreground = m.Kind is ReplayMoment.OutOfBounds or ReplayMoment.Ground ? Bad : t != null && Color.TryParse(t.Colour, out Color c) ? new SolidColorBrush(c) : Muted
			};
			jump.Click += (object? _, RoutedEventArgs _) => ReplayJump(m.Ms - 1500);
			moments.Children.Add(jump);
		}

		return Card("Replay · " + _replay.Tracks.Count,
			Note("Fly your saved runs again in 3D: compare your lines with earlier runs, or debrief an event. Pick up to 8."),
			new ScrollViewer { Content = pick, MaxHeight = 180 },
			lineUp,
			new WrapPanel { Children = { Gap(play), Gap(back), Gap(speed), Gap(_replayClock) } },
			_replaySlider,
			new WrapPanel { Children = { Gap(follow), Gap(trail) } },
			vectors,
			new WrapPanel { Children = { Gap(stream), Gap(openEvent) } },
			_replay.Moments.Count > 0 ? new TextBlock { Text = "Moments (click to jump)", FontSize = 11, Foreground = Muted, Margin = new Thickness(0, 4, 0, 0) } : new StackPanel(),
			new ScrollViewer { Content = moments, MaxHeight = 200 });
	}

	/// <summary>A clean replay view in a window of its own, for OBS (Window Capture).</summary>
	private void OpenStreamWindow()
	{
		var view = new Viewport(this) { Stream = true };
		var w = new Window
		{
			Title = "Uplink Replay · " + (_course?.Name ?? "Stream"),
			Width = 1280, Height = 720,
			Background = Brushes.Black,
			Content = view
		};
		_streamViews.Add(view);
		w.Closed += (object? _, EventArgs _) => _streamViews.Remove(view);
		if (TopLevel.GetTopLevel(this) is Window owner) w.Show(owner); else w.Show();
		view.ResetCamera();
		Say("Stream Window open: in OBS add a Window Capture of 'Uplink Replay'. Drag to turn, wheel to zoom; Follow and Play work from here.");
	}
}

public sealed partial class FlightCourseView
{
	private sealed partial class Viewport
	{
		/// <summary>The Stream Window's view: no hints, a clock and standings on top.</summary>
		public bool Stream { get; init; }

		/// <summary>Follow: keep the followed racer in the middle (the angle stays yours).</summary>
		private void ReplayCamera((Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f)
		{
			var r = _owner._replay;
			if (r.Follow is string id && r.Tracks.FirstOrDefault(t => t.Track.Id == id).Track is { } t && t.At(r.Ms) is Vec3 p)
				_target = Local(f, p);
		}

		/// <summary>Each racer's line (to now), an icon pointing its way, its speed and direction arrow, and the moments.</summary>
		private void DrawReplay(DrawingContext ctx, (Vec3 Origin, Vec3 East, Vec3 North, Vec3 Up) f)
		{
			var r = _owner._replay;
			if (r.Tracks.Count == 0) return;
			foreach (var (t, _) in r.Tracks)
			{
				Color col = Color.TryParse(t.Colour, out Color c) ? c : Colors.White;
				var pen = new Pen(new SolidColorBrush(Color.FromArgb(200, col.R, col.G, col.B)), 2);
				var faded = new Pen(new SolidColorBrush(Color.FromArgb(55, col.R, col.G, col.B)), 1.2);
				long from = r.TrailS > 0 ? r.Ms - (long)(r.TrailS * 1000) : long.MinValue;
				Point? prev = null, prevAll = null;
				int stepBy = Math.Max(1, t.Samples.Count / 3000);
				for (int i = 0; i < t.Samples.Count; i += stepBy)
				{
					double[] s = t.Samples[i];
					long ms = (long)s[0] + t.OffsetMs;
					var sp = Screen(Local(f, new Vec3(s[1], s[2], s[3])));
					// The whole line, faint (where it's going); the part flown so far, bright.
					if (r.TrailS == 0 && sp is { } a0 && prevAll is { } b0) ctx.DrawLine(faded, b0, a0.P);
					prevAll = sp?.P;
					if (ms > r.Ms || ms < from || r.TrailS < 0) { prev = null; continue; }
					if (sp is { } a && prev is { } b) ctx.DrawLine(pen, b, a.P);
					prev = sp?.P;
				}
				if (t.At(r.Ms) is not Vec3 here || Screen(Local(f, here)) is not { } me)
				{
					continue;
				}
				if (prev is { } last) ctx.DrawLine(pen, last, me.P);
				Vec3? v = t.Velocity(r.Ms);
				double speed = v is Vec3 vv ? Vec.Length(vv) : 0;
				// The icon: a small arrowhead pointing the way it's moving (on screen).
				Point dir = new Point(0, -1);
				if (v is Vec3 vel && speed > 1)
				{
					Vec3 aheadKm = Vec.Add(here, Vec.Scale(vel, 1.0 / 1000));
					if (Screen(Local(f, aheadKm)) is { } ah)
					{
						double dx = ah.P.X - me.P.X, dy = ah.P.Y - me.P.Y, len = Math.Sqrt(dx * dx + dy * dy);
						if (len > 0.01) dir = new Point(dx / len, dy / len);
						if (r.Vectors)
						{
							// Where it'll be in 2 s at this speed and heading: its momentum.
							Vec3 twoS = Vec.Add(here, Vec.Scale(vel, 2.0 / 1000));
							if (Screen(Local(f, twoS)) is { } tip)
							{
								var arrow = new Pen(new SolidColorBrush(col), 1.6);
								ctx.DrawLine(arrow, me.P, tip.P);
								double ax = tip.P.X - me.P.X, ay = tip.P.Y - me.P.Y, al = Math.Sqrt(ax * ax + ay * ay);
								if (al > 8)
								{
									ax /= al; ay /= al;
									ctx.DrawLine(arrow, tip.P, new Point(tip.P.X - ax * 7 - ay * 4, tip.P.Y - ay * 7 + ax * 4));
									ctx.DrawLine(arrow, tip.P, new Point(tip.P.X - ax * 7 + ay * 4, tip.P.Y - ay * 7 - ax * 4));
								}
							}
						}
					}
				}
				double size = Stream ? 11 : 8;
				var head = new StreamGeometry();
				using (var g = head.Open())
				{
					Point nose = new(me.P.X + dir.X * size, me.P.Y + dir.Y * size);
					Point l = new(me.P.X - dir.X * size * 0.6 - dir.Y * size * 0.7, me.P.Y - dir.Y * size * 0.6 + dir.X * size * 0.7);
					Point rr = new(me.P.X - dir.X * size * 0.6 + dir.Y * size * 0.7, me.P.Y - dir.Y * size * 0.6 - dir.X * size * 0.7);
					g.BeginFigure(nose, true);
					g.LineTo(l);
					g.LineTo(new Point(me.P.X - dir.X * size * 0.25, me.P.Y - dir.Y * size * 0.25));
					g.LineTo(rr);
					g.EndFigure(true);
				}
				ctx.DrawGeometry(new SolidColorBrush(col), new Pen(Brushes.Black, 1.2), head);
				double? load = t.Load(r.Ms);
				Text(ctx, $"{t.Name}  {speed * 3.6:0} km/h" + (load is double gl && gl >= 1 ? $"  {gl:0.0} g" : ""), me.P.X + 10, me.P.Y - 18, Stream ? 13 : 11, new SolidColorBrush(col));
			}
			// Moments already passed: out of bounds and into the ground, marked where they happened.
			foreach (ReplayMoment m in r.Moments.Where(m => m.Ms <= r.Ms && m.Kind is ReplayMoment.OutOfBounds or ReplayMoment.Ground))
			{
				if (r.Tracks.FirstOrDefault(x => x.Track.Id == m.TrackId).Track?.At(m.Ms) is not Vec3 at || Screen(Local(f, at)) is not { } sp) continue;
				var red = new Pen(new SolidColorBrush(Color.FromRgb(255, 77, 77)), 2);
				ctx.DrawLine(red, new Point(sp.P.X - 5, sp.P.Y - 5), new Point(sp.P.X + 5, sp.P.Y + 5));
				ctx.DrawLine(red, new Point(sp.P.X - 5, sp.P.Y + 5), new Point(sp.P.X + 5, sp.P.Y - 5));
			}
		}

		/// <summary>
		/// v2.0.6: the inputs of the racer followed (or the first run that has them), bottom right: what they were telling
		/// their ship to do at that moment, next to their speed and direction arrow.
		/// </summary>
		private void DrawReplayInputs(DrawingContext ctx)
		{
			var r = _owner._replay;
			var pick = r.Tracks.FirstOrDefault(t => t.Track.Id == r.Follow && t.Run.Inputs.Count > 0);
			if (pick.Track == null) pick = r.Tracks.FirstOrDefault(t => t.Run.Inputs.Count > 0);
			if (pick.Track is not { } track || pick.Run is not { } run) return;
			long at = r.Ms - track.OffsetMs;
			var rows = run.Inputs;
			if (at < rows[0][0] - 500 || at > rows[^1][0] + 500) return;
			int lo = 0, hi = rows.Count - 1;
			while (hi - lo > 1) { int mid = (lo + hi) / 2; if (rows[mid][0] <= at) lo = mid; else hi = mid; }
			var state = Uplink.Navigation.Inputs.InputState.FromRow(rows[lo]);
			double k = Stream ? 1.3 : 1;
			Size n = InputBoxes.Natural(k);
			var rect = new Rect(Bounds.Width - n.Width - 16, Bounds.Height - n.Height - (Stream ? 16 : 40), n.Width, n.Height);
			Color col = Color.TryParse(track.Colour, out Color c) ? c : Color.FromRgb(127, 227, 255);
			InputBoxes.Draw(ctx, rect, state, 0.55, col);
			Text(ctx, track.Name + " · inputs", rect.X + 4, rect.Y - 16, Stream ? 13 : 11, new SolidColorBrush(col));
		}

		/// <summary>The Stream Window's clock and standings: by gates passed, then who got to the latest first.</summary>
		private void DrawReplayBoard(DrawingContext ctx)
		{
			var r = _owner._replay;
			if (r.Tracks.Count == 0) return;
			var rows = r.Tracks.Select(x =>
			{
				var passed = r.Moments.Where(m => m.TrackId == x.Track.Id && m.Ms <= r.Ms && m.Kind is ReplayMoment.Gate or ReplayMoment.Finish).ToList();
				var done = passed.FirstOrDefault(m => m.Kind == ReplayMoment.Finish);
				return (x.Track, Count: passed.Count, Latest: passed.Count == 0 ? long.MaxValue : passed[^1].Ms, Done: done);
			}).OrderByDescending(x => x.Count).ThenBy(x => x.Latest).ToList();
			double w = 300, h = 40 + rows.Count * 24;
			ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(170, 8, 14, 18)), new Rect(16, 16, w, h), 6);
			Text(ctx, ReplayAnalysis.FormatMs(r.Ms), 28, 22, 18, Brushes.White);
			Text(ctx, _owner._course?.Name ?? "", 120, 26, 12, new SolidColorBrush(Color.FromArgb(200, 230, 228, 222)));
			for (int i = 0; i < rows.Count; i++)
			{
				var (t, count, _, done) = rows[i];
				IBrush b = Color.TryParse(t.Colour, out Color c) ? new SolidColorBrush(c) : Brushes.White;
				double y = 50 + i * 24;
				Text(ctx, $"{i + 1}", 28, y, 14, Brushes.White);
				Text(ctx, t.Name, 50, y, 14, b);
				string right = done != null ? done.Text.Replace("Finish ", "") : t.Speed(r.Ms) is double s ? $"{s * 3.6:0} km/h" : "";
				Text(ctx, right, 230, y, 13, Brushes.White);
			}
		}
	}
}
