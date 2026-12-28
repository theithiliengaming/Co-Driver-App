using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Navigation.Flight;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Race ▸ Practice ▸ Flight course (Co-Pilot): arm a flight course, fly through the start gate to start the clock, every
/// gate in order, and the finish. Live clock, next gate, splits against your best at each gate, lap times, and any time
/// spent outside a ceiling or floor. The same numbers show on the game in the Flight HUD.
/// </summary>
public sealed class FlightPracticeCard : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly ShellViewModel _shell;
	private readonly ComboBox _courses = new ComboBox { MinWidth = 300.0, PlaceholderText = "a flight course" };
	private readonly TextBlock _clock = new TextBlock { FontFamily = Mono, FontSize = 34.0, FontWeight = FontWeight.Bold };
	private readonly TextBlock _status = new TextBlock { FontSize = 13.0, TextWrapping = TextWrapping.Wrap };
	private readonly TextBlock _next = new TextBlock { FontSize = 13.0, TextWrapping = TextWrapping.Wrap };
	private readonly TextBlock _warning = new TextBlock { FontSize = 13.0, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap };
	private readonly TextBlock _best = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private readonly Grid _splits = new Grid { ColumnDefinitions = new ColumnDefinitions("40,*,60,100,90") };
	private readonly StackPanel _breaches = new StackPanel { Spacing = 2.0 };
	private readonly DispatcherTimer _tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
	private string _splitShape = "";
	private bool _filling;

	public FlightPracticeCard(ShellViewModel shell)
	{
		_shell = shell;
		Button arm = new Button { Content = "Arm" };
		arm.Classes.Add("accent");
		ToolTip.SetTip(arm, "Get ready: the clock starts when you fly through the start gate");
		arm.Click += (object? _, RoutedEventArgs _) => ArmSelected();
		Button restart = new Button { Content = "Restart" };
		ToolTip.SetTip(restart, "The same course again from the start gate (also: right-click the Flight HUD, or the restart key)");
		restart.Click += (object? _, RoutedEventArgs _) => _shell.RestartFlight();
		Button stop = new Button { Content = "Stop" };
		stop.Click += (object? _, RoutedEventArgs _) => _shell.Flight.Stop();
		Button edit = new Button { Content = "Make or edit courses…" };
		edit.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("routes", "flight");
		Button forget = new Button { Content = "Forget my best" };
		forget.Click += (object? _, RoutedEventArgs _) =>
		{
			if (Selected() is { } c) { FlightBests.Forget(c.Course.Name); if (_shell.Flight.Course?.Name == c.Course.Name) _shell.RestartFlight(); }
			ShowBest();
		};
		CheckBox rearm = new CheckBox { Content = "After the finish, arm the course again by itself (10 s later)", IsChecked = FlightHudSettings.Current.AutoRearm };
		rearm.IsCheckedChanged += (object? _, RoutedEventArgs _) => FlightHudSettings.Set(FlightHudSettings.Current with { AutoRearm = rearm.IsChecked == true });
		CheckBox hud = new CheckBox { Content = "Show the Flight HUD on the game", IsChecked = FlightHudSettings.Current.Shown };
		hud.IsCheckedChanged += (object? _, RoutedEventArgs _) => FlightHudSettings.Set(FlightHudSettings.Current with { Shown = hud.IsChecked == true });
		_courses.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (!_filling) ShowBest(); };

		Border card = RouteBarLook.Panel(Orange);
		card.Child = new StackPanel
		{
			Spacing = 12.0,
			Children =
			{
				new TextBlock { Text = "Flight Course Practice", Classes = { "section" } },
				new TextBlock { Text = "Pick a flight course and Arm it. The clock starts when you fly through the start gate and stops at the finish; every gate in between counts only in order (laps too). Each gate shows your split against your best run on the course, and time spent out of bounds (above a ceiling, below a floor or past a boundary) for longer than the course's Out of Bounds Rule is logged. Make courses in Maps ▸ Flight Course; the example (Shubin figure 8) is there to try.", Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { _courses, arm, restart, stop, edit } },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16.0, Children = { _clock, new StackPanel { Spacing = 2.0, VerticalAlignment = VerticalAlignment.Center, Children = { _status, _next } } } },
				_warning,
				_best,
				_splits,
				_breaches,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16.0, Children = { hud, rearm } },
				forget
			}
		};
		Content = card;
		Fill();
		Action changed = () => Dispatcher.UIThread.Post(Fill);
		_tick.Tick += (object? _, EventArgs _) => Paint();
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { FlightCourseStore.Changed += changed; _tick.Start(); Paint(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { FlightCourseStore.Changed -= changed; _tick.Stop(); };
	}

	private (string Path, FlightCourse Course)? Selected() =>
		(_courses.SelectedItem as ComboBoxItem)?.Tag is ValueTuple<string, FlightCourse> t ? t : null;

	private void Fill()
	{
		_filling = true;
		string? keep = Selected()?.Path ?? FlightHudSettings.Current.LastCourse;
		_courses.Items.Clear();
		foreach (var (path, course) in FlightCourseStore.All())
		{
			string where = course.IsLocal ? _shell.BodyNameOf(course.Container) : "in space";
			ComboBoxItem item = new ComboBoxItem { Content = $"{course.Name}  ·  {where}", Tag = (path, course) };
			_courses.Items.Add(item);
			if (path == keep) _courses.SelectedItem = item;
		}
		if (_courses.SelectedIndex < 0 && _courses.Items.Count > 0) _courses.SelectedIndex = 0;
		_filling = false;
		ShowBest();
	}

	private void ArmSelected()
	{
		if (Selected() is not { } c) { _status.Text = "Pick a flight course first (or make one in Routes ▸ Flight Course)."; return; }
		// Read the file again, so edits made in Maps count.
		FlightCourse course = FlightCourseStore.Load(c.Path) ?? c.Course;
		if (course.Problem() is { } problem) { _status.Text = "That course can't be flown yet: " + problem + "."; _status.Foreground = Bad; return; }
		_shell.ArmFlight(course, c.Path);
		Paint();
	}

	private void ShowBest()
	{
		string? name = _shell.Flight.Course?.Name ?? Selected()?.Course.Name;
		FlightBest? best = name == null ? null : FlightBests.For(name);
		_best.Text = best == null ? "No best on this course yet." : $"Your best: {FlightPracticeRun.Clock(best.TotalMs)}" + (best.BestLapMs is long l ? $"   ·   best lap {FlightPracticeRun.Clock(l)}" : "") + $"   ·   {best.Utc.ToLocalTime():d MMM HH:mm}";
	}

	private void Paint()
	{
		FlightPracticeRun run = _shell.Flight;
		// The picker follows the course that's armed (from here, the restart key, or a preview).
		if (run.Course is { } armed && Selected()?.Course.Name != armed.Name)
		{
			ComboBoxItem? match = _courses.Items.OfType<ComboBoxItem>().FirstOrDefault(i => i.Tag is ValueTuple<string, FlightCourse> t && t.Item2.Name == armed.Name);
			if (match == null && FlightCourseStore.All().Any(c => c.Course.Name == armed.Name)) { Fill(); match = _courses.Items.OfType<ComboBoxItem>().FirstOrDefault(i => i.Tag is ValueTuple<string, FlightCourse> t && t.Item2.Name == armed.Name); }
			if (match != null) { _filling = true; _courses.SelectedItem = match; _filling = false; ShowBest(); }
		}
		DateTime now = DateTime.UtcNow;
		FlightHudView v = FlightHudModel.Build(_shell, now);
		_clock.Text = v.Clock;
		_clock.Foreground = run.State == FlightRunState.Finished ? (run.NewBest ? Good : UiTheme.Text) : run.State == FlightRunState.Running ? UiTheme.Text : Muted;
		_status.Foreground = run.Waiting != null ? Warn : Muted;
		_status.Text = run.State switch
		{
			FlightRunState.Off => "Not armed.",
			FlightRunState.Armed => $"{run.Course!.Name}: armed - " + (run.Waiting ?? "fly through the start gate"),
			FlightRunState.Running => $"{run.Course!.Name}: on the clock" + (v.Lap != null ? " · " + v.Lap : "") + (v.Gate != null ? " · " + v.Gate : "") + (run.Waiting != null ? " · " + run.Waiting : ""),
			_ => $"{run.Course!.Name}: finished in {v.Clock}" + (run.NewBest ? " - a new best!" : v.Split != null ? $" ({v.Split} on your best)" : "")
		};
		_next.Text = v.Next is { } n
			? $"Next: {n.Name}  ·  {Distance(n.DistanceM)}  ·  " + (Math.Abs(n.AboveM) < 15 ? "level" : n.AboveM > 0 ? $"{n.AboveM:0} m above you" : $"{-n.AboveM:0} m below you") + (v.TurnDeg is double t ? $"  ·  turn {(Math.Abs(t) < 8 ? "none" : $"{Math.Abs(t):0}° {(t < 0 ? "left" : "right")}")}" : "")
			: "";
		_next.IsVisible = _next.Text.Length > 0;
		_warning.IsVisible = v.Warning != null;
		if (v.Warning is { } w)
		{
			_warning.Text = w.Outside ? $"{w.Text}: {w.ByM:0} m outside for {w.Seconds:0.0} s (logged after {run.Course?.GraceSeconds:0.#} s)" : w.Text;
			_warning.Foreground = w.Outside ? Bad : Warn;
		}
		ShowSplits(run);
		if (run.State == FlightRunState.Finished) ShowBest();
	}

	private static string Distance(double m) => m >= 1000 ? $"{m / 1000:0.00} km" : $"{m:0} m";

	private void ShowSplits(FlightPracticeRun run)
	{
		FlightProgress? p = run.Progress;
		string shape = p == null ? "" : $"{run.Course?.Name}|{p.Passes.Count}|{p.Breaches.Count}|{run.State}";
		if (shape == _splitShape) return;
		_splitShape = shape;
		_splits.Children.Clear();
		_splits.RowDefinitions.Clear();
		_breaches.Children.Clear();
		if (p == null || p.Passes.Count == 0) return;
		void Cell(int row, int col, string text, IBrush? brush = null, bool mono = false)
		{
			TextBlock t = new TextBlock { Text = text, FontSize = 12.0, Foreground = brush ?? UiTheme.Text, Margin = new Thickness(0, 2) };
			if (mono) t.FontFamily = Mono;
			Grid.SetRow(t, row);
			Grid.SetColumn(t, col);
			_splits.Children.Add(t);
		}
		_splits.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		Cell(0, 0, "#", Muted);
		Cell(0, 1, "Gate", Muted);
		Cell(0, 2, "Lap", Muted);
		Cell(0, 3, "Time", Muted);
		Cell(0, 4, "vs best", Muted);
		// The latest 12 gates, newest at the bottom.
		var shown = p.Passes.Skip(Math.Max(0, p.Passes.Count - 12)).ToList();
		int row = 1;
		foreach (FlightPassLog pass in shown)
		{
			_splits.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			Cell(row, 0, (pass.Index + 1).ToString());
			Cell(row, 1, pass.GateName);
			Cell(row, 2, pass.Lap > 0 ? pass.Lap.ToString() : "");
			Cell(row, 3, FlightPracticeRun.Clock(pass.Ms), mono: true);
			if (run.Best is { } best && pass.Index > 0 && pass.Index < best.Splits.Count)
			{
				long d = pass.Ms - best.Splits[pass.Index];
				Cell(row, 4, FlightPracticeRun.Delta(d), d <= 0 ? Good : Bad, mono: true);
			}
			row++;
		}
		List<long> laps = p.LapTimes();
		if (laps.Count > 0)
			_breaches.Children.Add(new TextBlock { Text = "Laps: " + string.Join("   ", laps.Select((l, i) => $"{i + 1}: {FlightPracticeRun.Clock(l)}")), FontSize = 12.0, FontFamily = Mono, TextWrapping = TextWrapping.Wrap });
		foreach (FlightBreach b in p.Breaches)
			_breaches.Children.Add(new TextBlock { Text = $"{(b.Kind == LimitKinds.Floor ? "Below the floor" : b.Kind == LimitKinds.Ceiling ? "Above the ceiling" : "Out of bounds (" + BoundaryRules.Words(b.Kind) + ")")} '{b.LimitName}'{(b.Lap > 0 ? $" on lap {b.Lap}" : "")}: {b.Seconds:0.0} s, up to {b.WorstM:0} m out", FontSize = 12.0, Foreground = Bad, TextWrapping = TextWrapping.Wrap });
	}
}
