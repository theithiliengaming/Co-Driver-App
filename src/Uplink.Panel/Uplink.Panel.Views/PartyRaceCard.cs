using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race ▸ Lobby: racing your party. The host picks one of their routes as the course (everyone can add it to their own
/// routes), calls a ready check, and starts the countdown; everyone ready starts together and the server times each of them
/// through the checkpoints and the finish. Standings show live, and the run is logged when the race ends.
/// </summary>
public sealed class PartyRaceCard : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly IBrush Yellow = UiTheme.Brush(0xFFFFD666u);
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly ShellViewModel _shell;
	private readonly StackPanel _body = new StackPanel { Spacing = 12.0 };
	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = Muted, IsVisible = false };
	private readonly TextBlock _clock = new TextBlock { FontFamily = Mono, FontSize = 30.0, FontWeight = FontWeight.Bold };
	private readonly DispatcherTimer _tick;
	private string _shape = "-";
	private bool _busy;

	public PartyRaceCard(ShellViewModel shell)
	{
		_shell = shell;
		Content = _body;
		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(200.0), DispatcherPriority.Background, (object? _, EventArgs _) => Draw(force: false));
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _shell.PartyChanged += OnParty; _tick.Start(); Draw(force: true); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _shell.PartyChanged -= OnParty; _tick.Stop(); };
	}

	private void OnParty() => Dispatcher.UIThread.Post(() => Draw(force: false));

	private PartyState? Party => _shell.Core.Party;

	private string Me => _shell.Core.Uuid;

	private void Draw(bool force)
	{
		PartyState? p = Party;
		string shape = _shell.Core.IsConnected + "|" + (p?.Revision ?? -1) + "|" + _shell.Routes.All.Count;
		bool typing = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox or ComboBox or NumericUpDown;
		if (!force && (shape == _shape || typing))
		{
			UpdateClock();
			return;
		}
		_shape = shape;
		_body.Children.Clear();
		if (!_shell.Core.IsConnected)
		{
			_body.Children.Add(Card("Party Race", Note("A party race needs Co-Driver connected to the server. You can stay in Navigate or Practice: being in a party keeps you connected."),
				Btn("Connect", async () => { bool ok = await _shell.Core.EnsureConnectedAsync(); Say(ok ? "Connected." : "Couldn't connect - check Settings ▸ Server.", !ok); }, accent: true)));
			_body.Children.Add(_status);
			return;
		}
		if (p is not { InParty: true })
		{
			WrapPanel start = new WrapPanel { Orientation = Orientation.Horizontal };
			start.Children.Add(Spaced(Btn("Race on my own (test)", () => Ask(new PartyRequest { Action = PartyRequest.Create, Text = "Solo test", MaxSize = 2 }), accent: true)));
			start.Children.Add(Spaced(Btn("Open Teams & Party", () => { AppNavigator.Go("teams"); return Task.CompletedTask; })));
			_body.Children.Add(Card("Party Race", Note("Race your friends: join or host a party under Teams & Party, then the host sets a course from one of their routes and starts the race here. Everyone ready starts together on a countdown, and the server times each driver through the checkpoints."),
				Note("On your own? \"Race on my own\" hosts a party just for you, so you can try the whole thing - course, ready check, countdown, timing - alone. Leave it under Teams & Party when you're done."),
				start));
			_body.Children.Add(_status);
			return;
		}
		bool host = p.HostUuid == Me;
		_body.Children.Add(CourseCard(p, host));
		_body.Children.Add(RaceCard(p, host));
		_body.Children.Add(_status);
		UpdateClock();
	}

	// ───────────────────────── course

	private Control CourseCard(PartyState p, bool host)
	{
		StackPanel box = new StackPanel { Spacing = 8.0 };
		box.Children.Add(new TextBlock { Text = p.Course == null ? "No course yet." : EventCourseFromRoute.Describe(p.Course), FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
		if (host)
		{
			ComboBox route = new ComboBox { MinWidth = 260.0, PlaceholderText = "one of your routes" };
			foreach (RouteLayer r in _shell.Routes.All) route.Items.Add(new ComboBoxItem { Content = $"{r.Name}  ·  {r.ForMapName}  ·  {r.Points.Count} points", Tag = r });
			if (_shell.Routes.Active is { } active) route.SelectedIndex = _shell.Routes.All.ToList().FindIndex(r => r.Id == active.Id);
			NumericUpDown width = new NumericUpDown { Minimum = 20, Maximum = 2000, Value = (decimal)(p.Course?.GateWidthM ?? 150), Increment = 10, FormatString = "0", Width = 130.0 };
			Button set = Btn("Set course", async () =>
			{
				if ((route.SelectedItem as ComboBoxItem)?.Tag is not RouteLayer r) { Say("Pick one of your routes first.", bad: true); return; }
				var (course, problem) = EventCourseFromRoute.Build(r, EventCourseFromRoute.DefaultRoles(r), EventCourseFromRoute.TrackFor(r, _shell.TracksForEvents), (double)(width.Value ?? 150), 200);
				if (course == null) { Say(problem ?? "That route can't be a course.", bad: true); return; }
				await Ask(new PartyRequest { Action = PartyRequest.SetCourse, Course = course });
			}, accent: true);
			box.Children.Add(Row(Label("Route"), route, set));
			box.Children.Add(Row(Label("Gates"), width, Note("metres wide - how close to each checkpoint and the finish a driver must pass")));
			box.Children.Add(Note("The first point is the start, the last the finish, and every waypoint between is a checkpoint (cautions are just guides). Everyone in the party gets the course and can add it to their own routes."));
			if (p.Course != null) box.Children.Add(Btn("Clear the course", () => Ask(new PartyRequest { Action = PartyRequest.SetCourse, Course = null })));
		}
		else if (p.Course == null)
		{
			box.Children.Add(Note("Your host hasn't set a course yet. When they do, you can add it to your routes here."));
		}
		if (p.Course != null)
		{
			WrapPanel add = new WrapPanel { Orientation = Orientation.Horizontal };
			add.Children.Add(Spaced(Btn("Add to my routes", () => { AddCourse(p.Course, use: false); return Task.CompletedTask; })));
			add.Children.Add(Spaced(Btn("Add and use it", () => { AddCourse(p.Course, use: true); return Task.CompletedTask; }, accent: !host)));
			box.Children.Add(add);
		}
		return Card("Course", box);
	}

	/// <summary>Makes the party's course into one of your routes (a new route; yours to edit or add notes to).</summary>
	private void AddCourse(EventCourse course, bool use)
	{
		MapDefinition? track = _shell.TracksForEvents.FirstOrDefault(t => t.Kind == MapKind.Body && string.Equals(t.Frame.Container, course.Container, StringComparison.OrdinalIgnoreCase));
		string name = (course.RouteName.Length > 0 ? course.RouteName : "Party course") + " (party)";
		RouteLayer layer = _shell.Routes.Create(name, track?.Id, track?.Name ?? course.Location, course.Container);
		int cp = 0;
		foreach (CoursePoint c in course.Points)
		{
			string role = CoursePointRoles.Normalise(c.Role);
			layer.Points.Add(new RoutePoint
			{
				Id = layer.NewPointId(),
				Name = c.Name.Length > 0 ? c.Name : role == CoursePointRoles.Start ? "Start" : role == CoursePointRoles.Finish ? "Finish" : role == CoursePointRoles.Checkpoint ? "CP" + (++cp).ToString(CultureInfo.InvariantCulture) : "Guide",
				Icon = role == CoursePointRoles.Start ? "start" : role == CoursePointRoles.Finish ? "finish" : role == CoursePointRoles.Checkpoint ? "checkpoint" : "flag",
				X = c.X,
				Y = c.Y,
				Z = c.Z,
				MarkedUtc = DateTime.UtcNow
			});
		}
		if (!_shell.Routes.Edited(layer, out string? problem)) { Say(problem ?? "Couldn't add the route.", bad: true); return; }
		if (use) _shell.Routes.SetActive(layer.Id);
		Say((use ? $"Added \"{layer.Name}\" to My Routes and made it your route." : $"Added \"{layer.Name}\" to My Routes.") + " It isn't saved yet - Routes ▸ Save route… keeps it.", bad: false);
	}

	// ───────────────────────── race

	private Control RaceCard(PartyState p, bool host)
	{
		StackPanel box = new StackPanel { Spacing = 8.0 };
		PartyRace? race = p.Race;
		string phase = race?.Phase ?? "";
		box.Children.Add(new TextBlock { Text = race == null ? "No race yet." : $"{race.Name} · {PhaseText(phase)}", FontWeight = FontWeight.SemiBold });
		box.Children.Add(_clock);
		if (race != null) box.Children.Add(Standings(p, race));
		else box.Children.Add(Note("Drivers (and members with no role) race; co-drivers, support and spectators watch. The host sets roles under Teams & Party."));

		PartyRacer? mine = race?.Racers.FirstOrDefault(r => r.Uuid == Me);
		WrapPanel actions = new WrapPanel { Orientation = Orientation.Horizontal };
		if (mine != null && phase is "Preparing" or "CountingDown" && mine.State is "Entered" or "Ready")
		{
			bool ready = mine.State == "Ready";
			actions.Children.Add(Spaced(Btn(ready ? "Not ready" : "I'm ready", () => Ask(new PartyRequest { Action = PartyRequest.Ready, IsReady = !ready }), accent: !ready)));
		}
		if (host)
		{
			if (race == null || phase == "Ended")
			{
				Button prep = Btn(race == null ? "Ready check" : "New ready check", () => Ask(new PartyRequest { Action = PartyRequest.Prepare }), accent: true);
				prep.IsEnabled = p.Course != null;
				actions.Children.Add(Spaced(prep));
				if (race != null) actions.Children.Add(Spaced(Btn("Clear", () => Ask(new PartyRequest { Action = PartyRequest.Reset }))));
			}
			else if (phase == "Preparing")
			{
				int readyCount = race.Racers.Count(r => r.State == "Ready");
				Button go = Btn($"Start · 10 s countdown ({readyCount} ready)", () => Ask(new PartyRequest { Action = PartyRequest.Go, Seconds = 10 }), accent: true);
				go.IsEnabled = readyCount > 0;
				actions.Children.Add(Spaced(go));
				actions.Children.Add(Spaced(Btn("Cancel", () => Ask(new PartyRequest { Action = PartyRequest.Reset }))));
			}
			else
			{
				actions.Children.Add(Spaced(Btn("End race", () => Ask(new PartyRequest { Action = PartyRequest.Finish }))));
			}
		}
		if (actions.Children.Count > 0) box.Children.Add(actions);
		box.Children.Add(Note(host
			? "Ready check → everyone goes to the start and presses ready (or Ctrl+" + _shell.CurrentSettings.ReadyHotkey + ") → Start. Anyone not ready at GO doesn't start. The race ends by itself when everyone is done, and is logged."
			: "When the host calls a ready check, go to the start and press I'm ready (or Ctrl+" + _shell.CurrentSettings.ReadyHotkey + "). Your race panel shows the countdown, GO and each checkpoint."));
		return Card("Party Race", box);
	}

	private Control Standings(PartyState p, PartyRace race)
	{
		Grid grid = new Grid { ColumnDefinitions = new ColumnDefinitions("32,*,120,90,110") };
		int row = 0;
		void Cell(Control c, int col)
		{
			Grid.SetRow(c, row);
			Grid.SetColumn(c, col);
			c.VerticalAlignment = VerticalAlignment.Center;
			c.Margin = new Thickness(0.0, 2.0);
			grid.Children.Add(c);
		}
		grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		foreach ((string h, int col) in new[] { ("#", 0), ("DRIVER", 1), ("STATUS", 2), ("GATES", 3), ("TIME", 4) })
			Cell(new TextBlock { Text = h, FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Muted }, col);
		foreach (PartyRacer r in race.Racers)
		{
			row++;
			grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			Cell(new TextBlock { Text = r.Place > 0 ? r.Place.ToString(CultureInfo.InvariantCulture) : "", FontWeight = FontWeight.Bold }, 0);
			Cell(new TextBlock { Text = r.Name + (r.Uuid == Me ? "  (you)" : ""), FontWeight = FontWeight.SemiBold }, 1);
			Cell(new TextBlock { Text = StateText(r.State), Foreground = StateBrush(r.State) }, 2);
			Cell(new TextBlock { Text = $"{r.Passed}/{race.Gates}", FontFamily = Mono }, 3);
			Cell(new TextBlock { Text = r.FinishMs is { } f ? RacePanel.Clock(f) : r.LastSplitMs is { } s ? RacePanel.Clock(s) : "—", FontFamily = Mono }, 4);
		}
		return grid;
	}

	private void UpdateClock()
	{
		PartyRace? race = Party?.Race;
		if (race?.StartUtc is not { } start || race.Phase is not ("CountingDown" or "Running"))
		{
			_clock.Text = race?.Phase == "Preparing" ? "READY CHECK" : race?.Phase == "Ended" ? "FINISHED" : "";
			_clock.IsVisible = _clock.Text.Length > 0;
			return;
		}
		_clock.IsVisible = true;
		DateTime now = DateTime.UtcNow + (race.ServerUtc != default ? race.ServerUtc - _shell.Core.PartyReceivedUtc : TimeSpan.Zero);
		double secs = (now - start).TotalSeconds;
		_clock.Text = secs < 0 ? "GO IN " + Math.Ceiling(-secs).ToString(CultureInfo.InvariantCulture) : RacePanel.Clock((long)(secs * 1000));
		_clock.Foreground = secs < 0 ? Yellow : Good;
	}

	private static string PhaseText(string phase) => phase switch
	{
		"Preparing" => "ready check",
		"CountingDown" => "countdown",
		"Running" => "racing",
		"Ended" => "finished",
		_ => phase.ToLowerInvariant()
	};

	private static string StateText(string state) => state switch
	{
		"Entered" => "not ready",
		"Ready" => "ready ✓",
		"Racing" => "racing",
		"Finished" => "finished",
		"DidNotStart" => "DNS",
		"Withdrawn" or "Dead" or "Stranded" => "DNF",
		_ => state
	};

	private static IBrush StateBrush(string state) => state switch
	{
		"Ready" or "Finished" => Good,
		"Racing" => Yellow,
		"DidNotStart" or "Withdrawn" or "Dead" or "Stranded" => Bad,
		_ => Muted
	};

	// ───────────────────────── helpers

	private async Task Ask(PartyRequest request)
	{
		if (_busy) return;
		_busy = true;
		try
		{
			Say("…", bad: false);
			PartyReply reply = await _shell.Core.PartyAsync(request);
			Say(reply.Ok ? (reply.Detail ?? "Done.") : (reply.Error ?? "The server said no."), !reply.Ok);
		}
		finally { _busy = false; }
	}

	private void Say(string text, bool bad)
	{
		_status.Text = text;
		_status.IsVisible = !string.IsNullOrEmpty(text); // no empty line (and gap) under the card
		_status.Foreground = bad ? Bad : Muted;
	}

	internal static Border Card(string title, params Control[] content)
	{
		Border card = RouteBarLook.Panel();
		StackPanel s = new StackPanel { Spacing = 12.0 };
		s.Children.Add(new TextBlock { Text = title, Classes = { "section" } });
		foreach (Control c in content) s.Children.Add(c);
		card.Child = s;
		return card;
	}

	internal static Button Btn(string text, Func<Task> act, bool accent = false)
	{
		Button b = new Button { Content = text };
		if (accent) b.Classes.Add("accent");
		b.Click += async (object? _, RoutedEventArgs _) => await act();
		return b;
	}

	private static Control Spaced(Control c) { c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0); return c; }

	internal static TextBlock Note(string text) => new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center };

	private static TextBlock Label(string text) => new TextBlock { Text = text, Width = 70.0, VerticalAlignment = VerticalAlignment.Center };

	private static StackPanel Row(params Control[] items)
	{
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		foreach (Control c in items) { c.VerticalAlignment = VerticalAlignment.Center; row.Children.Add(c); }
		return row;
	}
}
