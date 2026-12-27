using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race ▸ Community Tracks (v2.1, owner 27 Dec 2026): the Interstellar Community Leaderboard. Tracks staff publish, to race
/// solo whenever you like: filter by place, race type and prize; see each track's top times; follow a track for alerts on a
/// new record; and Race This Track. A run works through the track's pre-start steps (Start unlocks when every one is met),
/// counts down, and is timed by the server from your positions - so every time on the board is verified.
/// </summary>
public sealed class CommunityTracksView : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Gold = UiTheme.Brush(0xFFFFD45Fu);

	private readonly ShellViewModel _shell;
	private readonly IEventDeskSource _desk;
	private readonly StackPanel _list = new StackPanel { Spacing = 8.0 };
	private readonly Border _runCard = RouteBarLook.Panel();
	private readonly StackPanel _alerts = new StackPanel { Spacing = 4.0 };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Foreground = Muted };
	private readonly ComboBox _type = new ComboBox { MinWidth = 130.0 };
	private readonly ComboBox _place = new ComboBox { MinWidth = 180.0 };
	private readonly TextBox _search = new TextBox { Watermark = "Search tracks", MinWidth = 180.0 };
	private readonly CheckBox _prize = new CheckBox { Content = "With a Prize" };
	private readonly CheckBox _alertsAll = new CheckBox { Content = "Alert Me to Every New Record" };
	private readonly TextBlock _clock = new TextBlock { FontSize = 30.0, FontWeight = FontWeight.Black, HorizontalAlignment = HorizontalAlignment.Left };
	private readonly HashSet<int> _ticked = new();
	private readonly HashSet<Guid> _open = new();
	private readonly DispatcherTimer _tick;
	private string _listShape = "-", _runShape = "-", _sentSteps = "-";
	private bool _filling;

	public CommunityTracksView(ShellViewModel shell, IEventDeskSource desk)
	{
		_shell = shell;
		_desk = desk;
		_runCard.IsVisible = false;
		foreach (var box in new[] { _type, _place }) box.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (!_filling) BuildList(force: true); };
		_search.TextChanged += (object? _, TextChangedEventArgs _) => BuildList(force: true);
		_prize.IsCheckedChanged += (object? _, RoutedEventArgs _) => BuildList(force: true);
		_alertsAll.IsCheckedChanged += async (object? _, RoutedEventArgs _) =>
		{
			if (_filling) return;
			var reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.CommunityFollow, On = _alertsAll.IsChecked == true });
			Say(reply.Ok ? Cap(reply.Detail) : reply.Error);
		};
		ToolTip.SetTip(_alertsAll, "When anyone sets a new record on any community track, you get a note here. Follow one track instead with its Follow switch.");

		var filters = new WrapPanel { Orientation = Orientation.Horizontal, Children = { Pad(_type), Pad(_place), Pad(_search), Pad(_prize), Pad(_alertsAll) } };
		Border libCard = RouteBarLook.Panel();
		libCard.Child = new StackPanel { Spacing = 8.0, Children =
		{
			new TextBlock { Text = "Interstellar Community Leaderboard", Classes = { "section" } },
			new TextBlock { Text = "Tracks published by Interstellar Race Control. Race them solo whenever you like: the server times every run from your position, so every time on the board is verified. Connected to the server and r_DisplayInfo on is all you need.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
			filters,
			_list
		} };
		Border alertCard = RouteBarLook.Panel();
		alertCard.Child = new StackPanel { Spacing = 6.0, Children = { new TextBlock { Text = "New Records", Classes = { "section" } }, _alerts } };
		Content = new ScrollViewer
		{
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			Content = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 6.0), MaxWidth = 1040.0, HorizontalAlignment = HorizontalAlignment.Left, Children = { _status, _runCard, libCard, alertCard } }
		};
		Action changed = () => Dispatcher.UIThread.Post(Build);
		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(250), DispatcherPriority.Background, (object? _, EventArgs _) => Tick());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _desk.Changed += changed; _tick.Start(); _listShape = _runShape = "-"; Build(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _desk.Changed -= changed; _tick.Stop(); };
	}

	private static Control Pad(Control c) { c.Margin = new Thickness(0, 0, 8, 6); c.VerticalAlignment = VerticalAlignment.Center; return c; }

	private static string Cap(string? s) => string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s[1..] + (s.EndsWith('.') || s.EndsWith('!') ? "" : ".");

	private void Say(string? text) => _status.Text = text ?? "";

	private List<CommunityTrackInfo> Tracks => _desk.Desk?.Community ?? new List<CommunityTrackInfo>();

	private void Build()
	{
		BuildFilters();
		BuildList();
		BuildRun();
		BuildAlerts();
	}

	private void BuildFilters()
	{
		_filling = true;
		try
		{
			string? type = (_type.SelectedItem as ComboBoxItem)?.Tag as string, place = (_place.SelectedItem as ComboBoxItem)?.Tag as string;
			var types = new List<(string? Tag, string Text)> { (null, "All Race Types") };
			types.AddRange(CommunityRaceTypes.All.Where(t => Tracks.Any(x => x.Settings.RaceType == t)).Select(t => ((string?)t, CommunityRaceTypes.Words(t))));
			var places = new List<(string? Tag, string Text)> { (null, "All Places") };
			places.AddRange(Tracks.Select(t => t.Location).Where(l => l.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(l => l).Select(l => ((string?)l, l)));
			Fill(_type, types, type);
			Fill(_place, places, place);
			_alertsAll.IsChecked = _desk.Desk?.CommunityAlertsAll == true;
		}
		finally { _filling = false; }

		static void Fill(ComboBox box, List<(string? Tag, string Text)> items, string? keep)
		{
			string now = string.Join("|", items.Select(i => i.Tag));
			if (box.Tag as string == now) return;
			box.Tag = now;
			box.Items.Clear();
			foreach (var (tag, text) in items) box.Items.Add(new ComboBoxItem { Content = text, Tag = tag });
			box.SelectedIndex = Math.Max(0, items.FindIndex(i => i.Tag == keep));
		}
	}

	private IEnumerable<CommunityTrackInfo> Filtered()
	{
		string? type = (_type.SelectedItem as ComboBoxItem)?.Tag as string, place = (_place.SelectedItem as ComboBoxItem)?.Tag as string;
		string search = (_search.Text ?? "").Trim();
		return Tracks.Where(t =>
			(type == null || t.Settings.RaceType == type)
			&& (place == null || string.Equals(t.Location, place, StringComparison.OrdinalIgnoreCase))
			&& (_prize.IsChecked != true || t.Settings.Prize.Length > 0)
			&& (search.Length == 0 || t.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || t.Location.Contains(search, StringComparison.OrdinalIgnoreCase)));
	}

	private void BuildList(bool force = false)
	{
		var shown = Filtered().ToList();
		bool staff = _desk.Desk?.IsCoordinator == true;
		string shape = string.Join(";", shown.Select(t => $"{t.Settings.TrackId}/{t.Settings.UpdatedUtc.Ticks}/{t.Runs}/{t.Following}/{t.MyBest?.TimeMs}/{string.Join(",", t.Board.Select(b => b.Uuid + b.TimeMs))}/{_open.Contains(t.Settings.TrackId)}"))
			+ "|" + _desk.Connected + "|" + string.Join(",", _shell.OfficialTracks.Where(t => t.OnThisPc).Select(t => t.Summary.Id));
		if (!force && shape == _listShape) return;
		_listShape = shape;
		_list.Children.Clear();
		if (!_desk.Connected)
		{
			_list.Children.Add(new TextBlock { Text = "Connect to the server (Settings ▸ Account) to see the community tracks and race them.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
			return;
		}
		if (shown.Count == 0)
		{
			_list.Children.Add(new TextBlock { Text = Tracks.Count == 0 ? "No community tracks yet - Race Control publishes them." : "No tracks match the filters.", Foreground = Muted, FontSize = 12.0 });
			return;
		}
		var onPc = _shell.OfficialTracks.Where(t => t.OnThisPc).Select(t => t.Summary.Id).ToHashSet();
		foreach (var t in shown) _list.Children.Add(Card(t, onPc.Contains(t.Settings.TrackId), staff));
	}

	private Control Card(CommunityTrackInfo t, bool onThisPc, bool staff)
	{
		var body = new StackPanel { Spacing = 3.0 };
		var title = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = t.Name, FontSize = 15.0, FontWeight = FontWeight.SemiBold } } };
		if (!t.Settings.Published) title.Children.Add(new TextBlock { Text = "Not Published (Staff Only)", Foreground = Bad, FontSize = 11.0, VerticalAlignment = VerticalAlignment.Center });
		body.Children.Add(title);
		string what = $"{(t.Location.Length > 0 ? t.Location + " · " : "")}{CommunityRaceTypes.Words(t.Settings.RaceType)} · {t.LengthKm:0.0} km · {t.Gates} checkpoint{(t.Gates == 1 ? "" : "s")} · {t.Racers} racer{(t.Racers == 1 ? "" : "s")}, {t.Runs} run{(t.Runs == 1 ? "" : "s")}";
		body.Children.Add(new TextBlock { Text = what, Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		if (t.Settings.Prize.Length > 0) body.Children.Add(new TextBlock { Text = "🏆 " + t.Settings.Prize, Foreground = Gold, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		string record = t.Board.Count > 0 ? $"Record: {CommunityRules.Clock(t.Board[0].TimeMs)} by {t.Board[0].Name}" : "No times yet - set the first one";
		if (t.MyBest is { } mine) record += $"  ·  Your best: {CommunityRules.Clock(mine.TimeMs)} ({Place(t, mine)})";
		body.Children.Add(new TextBlock { Text = record, FontSize = 12.5, TextWrapping = TextWrapping.Wrap });

		var race = new Button { Content = "Race This Track", Classes = { "accent" } };
		ToolTip.SetTip(race, "Starts the track's pre-start steps. Start unlocks when every one is met, then the countdown.");
		race.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (!await _desk.EnsureConnectedAsync()) { Say("Not connected to the server - check Settings ▸ Account."); return; }
			_ticked.Clear();
			_sentSteps = "-";
			var reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.CommunityPick, TrackId = t.Settings.TrackId });
			Say(reply.Ok ? $"{t.Name}: {Cap(reply.Detail)}" : $"{t.Name}: {reply.Error}");
		};
		var map = Ui.Little(new Button { Content = "Show on the Map" });
		map.IsEnabled = onThisPc;
		ToolTip.SetTip(map, onThisPc ? "Makes this your track and opens the Route Map on it." : "The track is still downloading to this PC.");
		map.Click += (object? _, RoutedEventArgs _) =>
		{
			_shell.Settings.NavigationMap = t.Settings.TrackId.ToString();
			AppNavigator.Go("maps", "routemap");
		};
		bool open = _open.Contains(t.Settings.TrackId);
		var board = Ui.Little(new Button { Content = open ? "Leaderboard ▴" : "Leaderboard ▾" });
		board.Click += (object? _, RoutedEventArgs _) => { if (!_open.Remove(t.Settings.TrackId)) _open.Add(t.Settings.TrackId); BuildList(force: true); };
		var follow = new ToggleButton { Content = t.Following ? "★ Following" : "☆ Follow", IsChecked = t.Following };
		Ui.Little(follow);
		ToolTip.SetTip(follow, "Get a note here when someone sets a new record on this track.");
		follow.Click += async (object? _, RoutedEventArgs _) =>
		{
			var reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.CommunityFollow, TrackId = t.Settings.TrackId, On = !t.Following });
			Say(reply.Ok ? $"{t.Name}: {Cap(reply.Detail)}" : reply.Error);
		};
		body.Children.Add(new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 0), Children = { Pad(race), Pad(map), Pad(board), Pad(follow) } });
		if (open)
		{
			if (t.Settings.Instructions.Length > 0) body.Children.Add(new TextBlock { Text = t.Settings.Instructions, FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 4) });
			if (t.Board.Count == 0) body.Children.Add(new TextBlock { Text = "No times yet.", Foreground = Muted, FontSize = 12.0 });
			for (int i = 0; i < t.Board.Count; i++)
			{
				var b = t.Board[i];
				body.Children.Add(new TextBlock
				{
					Text = $"{i + 1,2}.  {CommunityRules.Clock(b.TimeMs),-11}  {b.Name}  ·  {b.SetUtc.ToLocalTime():d MMM yyyy}{(b.Verified ? "" : "  (unverified)")}",
					FontFamily = new FontFamily("Consolas, DejaVu Sans Mono, monospace"), FontSize = 12.5,
					Foreground = b.Uuid == _desk.Desk?.Uuid ? Good : null
				});
			}
		}
		return new Border { Padding = new Thickness(10.0, 8.0), CornerRadius = new CornerRadius(6.0), Background = UiTheme.Brush(0x14FFFFFFu), Child = body };
	}

	private static string Place(CommunityTrackInfo t, CommunityTime mine)
	{
		int at = t.Board.FindIndex(b => b.Uuid == mine.Uuid);
		return at >= 0 ? $"#{at + 1}" : $"#{CommunityRules.Rank(t.Board, mine.TimeMs)}+";
	}

	// ================================================================ the run

	private void BuildRun()
	{
		var run = _desk.Desk?.MyCommunityRun;
		var track = run == null ? null : Tracks.FirstOrDefault(t => t.Settings.TrackId == run.TrackId);
		string shape = run == null ? "none" : $"{run.TrackId}/{run.Phase}/{string.Join(",", run.StepsMet)}/{run.SplitsMs.Count}/{run.TimeMs}/{run.Note}/{string.Join(",", _ticked)}/{track?.Settings.UpdatedUtc.Ticks}";
		if (shape == _runShape) return;
		_runShape = shape;
		_runCard.IsVisible = run != null;
		if (run == null) return;
		var body = new StackPanel { Spacing = 6.0 };
		body.Children.Add(new TextBlock { Text = "Racing: " + run.TrackName, Classes = { "section" } });
		if (run.Phase == CommunityRunPhases.Steps)
		{
			if (track?.Settings.Instructions is { Length: > 0 } words) body.Children.Add(new TextBlock { Text = words, FontSize = 12.5, TextWrapping = TextWrapping.Wrap });
			var steps = track?.Settings.Steps ?? new List<CommunityStep>();
			if (steps.Count > 0) body.Children.Add(new TextBlock { Text = "Before You Start", FontWeight = FontWeight.SemiBold, FontSize = 13.0 });
			for (int i = 0; i < steps.Count; i++)
			{
				bool met = i < run.StepsMet.Count && run.StepsMet[i];
				var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
				row.Children.Add(new TextBlock { Text = met ? "✓" : "✗", Foreground = met ? Good : Bad, FontWeight = FontWeight.Bold, Width = 16.0 });
				if (steps[i].Kind == CommunityStepKinds.Tick)
				{
					int index = i;
					var box = new CheckBox { Content = steps[i].Text, IsChecked = _ticked.Contains(i) };
					box.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (box.IsChecked == true) _ticked.Add(index); else _ticked.Remove(index); _sentSteps = "-"; };
					row.Children.Add(box);
				}
				else
				{
					row.Children.Add(new TextBlock { Text = steps[i].Text, FontSize = 13.0, VerticalAlignment = VerticalAlignment.Center });
					row.Children.Add(new TextBlock { Text = HowChecked(steps[i].Kind), Foreground = Muted, FontSize = 11.0, VerticalAlignment = VerticalAlignment.Center });
				}
				body.Children.Add(row);
			}
			bool all = run.StepsMet.All(m => m);
			var start = new Button { Content = $"Start ({track?.Settings.CountdownSeconds ?? 30} s Countdown)", Classes = { "accent" }, IsEnabled = all };
			ToolTip.SetTip(start, all ? "Starts the countdown; the clock starts on go." : "Every step must be met first.");
			start.Click += async (object? _, RoutedEventArgs _) =>
			{
				var reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.CommunityStart, StepsDone = AppSteps(track) });
				Say(reply.Ok ? Cap(reply.Detail) : reply.Error);
			};
			body.Children.Add(new TextBlock { Text = run.Note, Foreground = all ? Good : Muted, FontSize = 12.0 });
			body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { start, StopButton("Leave") } });
		}
		else
		{
			if (_clock.Parent is Avalonia.Controls.Panel old) old.Children.Remove(_clock);
			body.Children.Add(_clock);
			_clock.Foreground = run.TrackRecord ? Gold : run.PersonalBest ? Good : null;
			if (run.Checkpoints > 0) body.Children.Add(new TextBlock { Text = $"Checkpoints: {Math.Min(run.SplitsMs.Count, run.Checkpoints)} of {run.Checkpoints}" + (run.SplitsMs.Count > 0 ? "  ·  " + string.Join("  ", run.SplitsMs.Select(CommunityRules.Clock)) : ""), FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
			body.Children.Add(new TextBlock { Text = run.Note + (run.BestMs is { } best && run.Phase != CommunityRunPhases.Finished ? $"  ·  Your best: {CommunityRules.Clock(best)}" : ""), FontSize = 13.0, FontWeight = FontWeight.SemiBold });
			var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
			if (run.Phase == CommunityRunPhases.Finished)
			{
				var again = new Button { Content = "Race It Again", Classes = { "accent" } };
				again.Click += async (object? _, RoutedEventArgs _) =>
				{
					_ticked.Clear();
					_sentSteps = "-";
					var reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.CommunityPick, TrackId = run.TrackId });
					Say(reply.Ok ? Cap(reply.Detail) : reply.Error);
				};
				buttons.Children.Add(again);
				buttons.Children.Add(StopButton("Done"));
			}
			else buttons.Children.Add(StopButton("Stop the Run"));
			body.Children.Add(buttons);
		}
		_runCard.Child = body;
		Tick();
	}

	private static string HowChecked(string kind) => kind switch
	{
		CommunityStepKinds.At or CommunityStepKinds.Zone => "(the server checks your position)",
		CommunityStepKinds.OnFootAt => "(your position, and on foot from game telemetry on this PC)",
		CommunityStepKinds.InVehicle => "(from game telemetry on this PC)",
		_ => ""
	};

	private Button StopButton(string text)
	{
		var stop = new Button { Content = text };
		stop.Click += async (object? _, RoutedEventArgs _) =>
		{
			var reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.CommunityStop });
			Say(reply.Ok ? Cap(reply.Detail) : reply.Error);
		};
		return stop;
	}

	private List<int> AppSteps(CommunityTrackInfo? track) => track == null ? new List<int>() : _shell.CommunityAppSteps(track.Settings, _ticked);

	/// <summary>Four times a second: the clock, and the steps this PC vouches for (sent when they change).</summary>
	private void Tick()
	{
		var run = _desk.Desk?.MyCommunityRun;
		if (run == null) return;
		if (run.Phase == CommunityRunPhases.Steps)
		{
			var track = Tracks.FirstOrDefault(t => t.Settings.TrackId == run.TrackId);
			var steps = AppSteps(track);
			string said = string.Join(",", steps);
			if (said != _sentSteps)
			{
				_sentSteps = said;
				_ = _desk.AskAsync(new EventRequest { Action = EventRequest.CommunitySteps, StepsDone = steps });
			}
			return;
		}
		if (run.Phase == CommunityRunPhases.Finished && run.TimeMs is { } done) _clock.Text = CommunityRules.Clock(done);
		else if (run.StartsUtc is { } go)
		{
			var now = DateTime.UtcNow;
			_clock.Text = now < go ? $"Starting in {Math.Ceiling((go - now).TotalSeconds):0}" : CommunityRules.Clock((long)(now - go).TotalMilliseconds)[..^2];
		}
	}

	private void BuildAlerts()
	{
		_alerts.Children.Clear();
		var alerts = _desk.Desk?.CommunityAlerts ?? new List<CommunityAlert>();
		if (alerts.Count == 0)
		{
			_alerts.Children.Add(new TextBlock { Text = "Follow a track (or turn on alerts for every track) to hear of new records here.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
			return;
		}
		foreach (var a in alerts)
			_alerts.Children.Add(new TextBlock
			{
				Text = $"🏁 {a.TrackName}: {a.Name} set a new record of {CommunityRules.Clock(a.TimeMs)}" + (a.PreviousMs is { } p ? $" (beat {CommunityRules.Clock(p)})" : "") + $"  ·  {a.SetUtc.ToLocalTime():d MMM, HH:mm}",
				FontSize = 12.5, TextWrapping = TextWrapping.Wrap
			});
	}
}
