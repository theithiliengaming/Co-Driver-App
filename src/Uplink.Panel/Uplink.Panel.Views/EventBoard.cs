using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// The coordinator's Events board (Race Control ▸ Events): pick the event from a dropdown; one panel with the event's
/// buttons (Ping racers, Start / Stop, Pause / Continue, End), the line-up buttons, how the list is sorted and the event
/// key; then the phase, the time now and the time since the first start; then the drivers: status pills, place, gates,
/// start, time, a −/+ counter per penalty type, and VERIFY (check the run, then confirm).
/// </summary>
public sealed partial class EventDeskView
{
	private static readonly IBrush Teal = UiTheme.Brush(0xFF5CE1E6u);
	private static readonly IBrush Red = UiTheme.Brush(0xFFFF5F6Du);
	private static readonly IBrush White = UiTheme.Text;
	private static readonly IBrush RedFill = UiTheme.Brush(0xFFA0202Cu);
	/// <summary>A disconnected driver's row: lightly shaded, so the hand-logged rows stand out.</summary>
	private static readonly IBrush DisconnectedRow = UiTheme.Brush(0x22A0AFBEu);

	private string _sort = "order";
	private ScrollViewer? _tableScroll;

	private bool _keepRight;

	private static void ToRight(ScrollViewer scroll) => scroll.Offset = new Vector(Math.Max(0.0, scroll.Extent.Width - scroll.Viewport.Width), scroll.Offset.Y);

	/// <summary>Previews: keep the drivers' table scrolled to its right-hand columns (checkpoints, verify).</summary>
	public void ScrollTableRight()
	{
		_keepRight = true;
		if (_tableScroll is { } scroll) ToRight(scroll);
	}
	/// <summary>Transponder events: the station this marshal is at (-1: none, marks off).</summary>
	private int _station = -1;

	private static readonly (string Id, string Text)[] Sorts =
	{
		("order", "Start order"),
		("racing", "Racing on top"),
		("active", "Only active"),
		("finished", "Only finished")
	};

	// ───────────────────────── teams (racer side)

	private EventReply? _teamLookup;
	private string? _teamKey;
	private readonly Dictionary<string, string> _teamRoles = new();
	private string? _teamPick;
	private string? _teamClass;

	/// <summary>On a team's linked event: the team, its seats, who is driving, and "I'm driving" for members whose role may drive.</summary>
	private Control TeamBlock(LinkedEvent l)
	{
		StackPanel box = new StackPanel { Spacing = 4.0, Margin = new Thickness(0.0, 4.0, 0.0, 4.0) };
		box.Children.Add(new TextBlock { Text = $"TEAM {l.TeamName}" + (l.Class != null ? $" · class {l.Class}" : "") + (l.MyRole != null ? $" · you: {l.MyRole}" : ""), FontSize = 12.0, FontWeight = FontWeight.Bold, Foreground = Accent });
		foreach (TeamSeat s in l.Seats)
			box.Children.Add(new TextBlock { Text = (s.Uuid == l.DriverUuid ? "▶ " : "   ") + $"{s.Name} · {s.Role}" + (s.Uuid == l.DriverUuid ? " - driving" : ""), FontSize = 12.0, Foreground = s.Uuid == l.DriverUuid ? Good : Dim });
		string me = _source.Desk?.Uuid ?? "";
		if (l.MayDrive && l.DriverUuid != me && l.Phase is EventPhases.ReadyCheck or EventPhases.Started)
		{
			Button drive = new Button { Content = "I'm driving" };
			drive.Classes.Add("accent");
			ToolTip.SetTip(drive, "You take over the team's race vehicle: from now on your positions time the team. Logged with the time and place.");
			drive.Click += async (object? _, RoutedEventArgs _) => await Ask(new EventRequest { Action = EventRequest.TeamDrive, EventId = l.EventId });
			box.Children.Add(Row(drive, Note("Driver swap: press it as you take the wheel. The clock keeps running.")));
		}
		box.Children.Add(Note("Every member's position is logged; the team is timed from whoever is driving. Any member can mark the team ready and send status reports."));
		return box;
	}

	/// <summary>ENTER A TEAM (captains): look up a team event by its key, seat members in its roles, pick a class, enter or withdraw.</summary>
	private Control TeamEntryForm(EventDeskState desk)
	{
		StackPanel box = new StackPanel { Spacing = 6.0, Margin = new Thickness(0.0, 12.0, 0.0, 0.0) };
		box.Children.Add(new TextBlock { Text = "ENTER A TEAM (captains)", FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Accent });
		TextBox key = new TextBox { Width = 170.0, Watermark = "EV-XXXX-XXXX", FontFamily = Mono, Text = _teamKey };
		Button look = new Button { Content = "Look up" };
		look.Click += async (object? _, RoutedEventArgs _) =>
		{
			_teamKey = key.Text;
			EventReply reply = await _source.AskAsync(new EventRequest { Action = EventRequest.TeamLookup, Key = key.Text });
			if (!reply.Ok) { Say(reply.Error ?? "Not found.", bad: true); _teamLookup = null; }
			else _teamLookup = reply;
			Redraw(force: true);
		};
		box.Children.Add(Row(Label("Event key"), key, look));
		if (_teamLookup is not { Rules: { } rules } found) return box;
		List<RacingTeamInfo> mine = desk.Teams.Where(t => t.IAmCaptain).ToList();
		RacingTeamInfo team = mine.FirstOrDefault(t => t.Id == _teamPick) ?? mine[0];
		_teamPick = team.Id;
		box.Children.Add(new TextBlock { Text = $"{found.EventName}: teams of {rules.MinMembers}-{rules.MaxMembers}. Roles: " + string.Join(", ", rules.Roles.Select(r => $"{r.Name}{(r.Count > 0 ? $" ×{r.Count}" : " (optional)")}{(r.MayDrive ? ", may drive" : "")}"))
			+ (rules.Vehicles.Count > 0 ? ". Vehicles: " + string.Join(", ", rules.Vehicles) : "") + (rules.RolesLocked ? ". Roles lock at the ready check." : ""), TextWrapping = TextWrapping.Wrap, FontSize = 12.0 });
		ComboBox pick = new ComboBox { MinWidth = 220.0 };
		foreach (RacingTeamInfo t in mine) pick.Items.Add(new ComboBoxItem { Content = t.Name, Tag = t.Id });
		pick.SelectedIndex = mine.IndexOf(team);
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { _teamPick = (pick.SelectedItem as ComboBoxItem)?.Tag as string; _teamRoles.Clear(); Redraw(force: true); };
		box.Children.Add(Row(Label("Team"), pick));
		foreach (RacingTeamMember m in team.Members)
		{
			ComboBox role = new ComboBox { MinWidth = 180.0 };
			role.Items.Add(new ComboBoxItem { Content = "- not seated -", Tag = "" });
			foreach (TeamRole r in rules.Roles) role.Items.Add(new ComboBoxItem { Content = r.Name + (r.MayDrive ? " (may drive)" : ""), Tag = r.Name });
			string current = _teamRoles.GetValueOrDefault(m.Uuid, "");
			role.SelectedIndex = Math.Max(0, rules.Roles.FindIndex(r => r.Name == current) + 1);
			string uuid = m.Uuid;
			role.SelectionChanged += (object? _, SelectionChangedEventArgs _) => _teamRoles[uuid] = (role.SelectedItem as ComboBoxItem)?.Tag as string ?? "";
			box.Children.Add(Row(new TextBlock { Text = (m.Captain ? "★ " : "") + m.Name, Width = 160.0, VerticalAlignment = VerticalAlignment.Center }, role));
		}
		if (rules.Classes.Count > 0)
		{
			ComboBox cls = new ComboBox { MinWidth = 180.0, PlaceholderText = "Race class" };
			foreach (string c in rules.Classes) cls.Items.Add(new ComboBoxItem { Content = c, Tag = c });
			cls.SelectedIndex = rules.Classes.IndexOf(_teamClass ?? "");
			cls.SelectionChanged += (object? _, SelectionChangedEventArgs _) => _teamClass = (cls.SelectedItem as ComboBoxItem)?.Tag as string;
			box.Children.Add(Row(Label("Class"), cls));
		}
		Button enter = new Button { Content = "Enter team" };
		enter.Classes.Add("accent");
		enter.Click += async (object? _, RoutedEventArgs _) =>
		{
			List<TeamSeat> seats = team.Members.Where(m => _teamRoles.GetValueOrDefault(m.Uuid, "").Length > 0).Select(m => new TeamSeat { Uuid = m.Uuid, Name = m.Name, Role = _teamRoles[m.Uuid] }).ToList();
			await Ask(new EventRequest { Action = EventRequest.TeamRegister, Key = _teamKey, TeamId = team.Id, Seats = seats, Class = _teamClass });
		};
		Button withdraw = new Button { Content = "Withdraw team" };
		withdraw.Click += async (object? _, RoutedEventArgs _) => await Confirm($"Withdraw {team.Name} from {found.EventName}?", new EventRequest { Action = EventRequest.TeamRegister, Key = _teamKey, TeamId = team.Id, Seats = new List<TeamSeat>() });
		box.Children.Add(Row(enter, withdraw, Note("Seat each member in a role. Members see the event under Race ▸ Event once entered.")));
		return box;
	}

	// ───────────────────────── Rally Cards deck (racer side)

	/// <summary>RALLY CARDS DECK: which of their decks the driver uses (race control sees its name only). Locked once ready.</summary>
	private Control DeckPicker(LinkedEvent l)
	{
		StackPanel box = new StackPanel { Spacing = 4.0, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		box.Children.Add(new TextBlock { Text = "Rally Cards Deck", FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Accent });
		ComboBox decks = new ComboBox { MinWidth = 260.0, IsEnabled = !l.Ready, PlaceholderText = "No deck" };
		decks.Items.Add(new ComboBoxItem { Content = "No deck", Tag = "" });
		foreach (RallyCards.RallyDeck d in RallyCards.RallyDeckStore.List()) decks.Items.Add(new ComboBoxItem { Content = $"{d.Name} · {d.Cards.Count} cards", Tag = d.Id });
		string? current = RallyCards.RallyCardsSettings.Current.DeckId;
		int at = 0;
		for (int i = 1; i < decks.Items.Count; i++) if ((decks.Items[i] as ComboBoxItem)?.Tag as string == current && l.DeckName != null) at = i;
		decks.SelectedIndex = at;
		decks.SelectionChanged += async (object? _, SelectionChangedEventArgs _) =>
		{
			string id = (decks.SelectedItem as ComboBoxItem)?.Tag as string ?? "";
			RallyCards.RallyDeck? deck = id.Length == 0 ? null : RallyCards.RallyDeckStore.Find(id);
			if (deck != null) RallyCards.RallyCardsSettings.Set(RallyCards.RallyCardsSettings.Current with { DeckId = deck.Id, Card = 0, WindowShown = true });
			await Ask(new EventRequest { Action = EventRequest.Deck, EventId = l.EventId, Name = deck?.Name ?? "" });
		};
		box.Children.Add(decks);
		box.Children.Add(Note(l.Ready ? $"Locked while you are ready: {l.DeckName ?? "no deck"}. Flip cards with the Rally Cards keys."
			: "Pick the deck you'll flip through in the Rally Cards window. Race control sees its name, not your cards. It locks when you mark ready. Make decks under Routes ▸ Rally Cards."));
		return box;
	}

	// ───────────────────────── a driver's status report (racer side)

	/// <summary>REPORT STATUS: stuck, destroyed, repairing... logged with the race time and where they are. Race control rules on it.</summary>
	private Control ReportBox(LinkedEvent l)
	{
		StackPanel box = new StackPanel { Spacing = 6.0, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		box.Children.Add(new TextBlock { Text = "Report Status", FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Accent });
		WrapPanel buttons = new WrapPanel { Orientation = Orientation.Horizontal };
		TextBox note = new TextBox { Watermark = "Note for race control (optional)", MaxLength = 120, Width = 330.0 };
		foreach ((string id, string label, string _) in RacerStatuses.All)
		{
			string status = id;
			Button b = new Button { Content = label, Margin = new Thickness(0.0, 0.0, 6.0, 6.0) };
			if (id is RacerStatuses.Destroyed or RacerStatuses.Retiring) b.Classes.Add("stop");
			if (id == RacerStatuses.Racing) b.Classes.Add("accent");
			b.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (status == RacerStatuses.Retiring && !await AreYouSure("Tell race control you are retiring from this race?")) return;
				await Ask(new EventRequest { Action = EventRequest.Report, EventId = l.EventId, Status = status, Note = string.IsNullOrWhiteSpace(note.Text) ? null : note.Text });
				note.Text = "";
			};
			buttons.Children.Add(b);
		}
		box.Children.Add(buttons);
		box.Children.Add(note);
		string last = l.Report != null && l.ReportUtc is { } at ? $"Last report: {RacerStatuses.Label(l.Report)} at {at.ToLocalTime():HH:mm:ss}. " : "";
		box.Children.Add(Note(last + "Each report logs the race time and where you are. Your clock keeps running; race control makes any ruling."));
		return box;
	}

	// ───────────────────────── the event picker

	private Control CoordinatorList(EventDeskState desk)
	{
		// Wraps on a narrow window instead of running off its edge.
		WrapPanel head = new WrapPanel { Orientation = Orientation.Horizontal };
		head.Children.Add(new TextBlock { Text = "Events", FontSize = 17.0, FontWeight = FontWeight.Bold, Foreground = Accent, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 0.0, 16.0, 4.0) });
		ComboBox pick = new ComboBox { Width = 300.0, Margin = new Thickness(0.0, 0.0, 12.0, 4.0), VerticalAlignment = VerticalAlignment.Center, PlaceholderText = "Select from my events" };
		foreach (DeskEvent e in desk.Events)
		{
			pick.Items.Add(new ComboBoxItem { Content = $"{e.Name}  ·  {PhaseText(e)}  ·  {e.LinkedCount}/{e.Entrants.Count} linked" + (e.Mine ? "" : "  ·  " + e.Coordinator), Tag = e.Id });
		}
		pick.SelectedIndex = _editing ? -1 : desk.Events.FindIndex(e => e.Id == _selectedId);
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((pick.SelectedItem as ComboBoxItem)?.Tag is string id && id != _selectedId)
			{
				_selectedId = id;
				_editing = false;
				Redraw(force: true);
			}
		};
		head.Children.Add(pick);
		Button add = new Button { Content = "+ New Event", Margin = new Thickness(0.0, 0.0, 16.0, 4.0), VerticalAlignment = VerticalAlignment.Center };
		add.Classes.Add("accent");
		add.Click += (object? _, RoutedEventArgs _) => OpenKindPicker();
		head.Children.Add(add);
		// Industry Series events are made and run in the Industry editor (v1.5: here, in place of a tab of their own).
		Button industry = new Button { Content = "Industry Events", Margin = new Thickness(0.0, 0.0, 16.0, 4.0), VerticalAlignment = VerticalAlignment.Center };
		ToolTip.SetTip(industry, "Make and run Industry Series events: mining, salvage and freight runs");
		industry.Click += (object? _, RoutedEventArgs _) => OpenIndustry();
		head.Children.Add(industry);

		StackPanel box = new StackPanel { Spacing = 6.0 };
		box.Children.Add(head);
		if (desk.Events.Count == 0)
		{
			box.Children.Add(Note("No events yet. Make one from a route: record or build the course on the Routes page first (start, checkpoints, finish), then + New event."));
		}
		return box;
	}

	// ───────────────────────── one event

	private void DrawEventArea()
	{
		_eventArea.Children.Clear();
		DeskEvent? e = Selected;
		if (e == null || _source.Desk is not { IsCoordinator: true }) return;
		bool marshal = e.Role == DeskRoles.Marshal;
		Border card = Card();
		card.Padding = new Thickness(16.0, 12.0, 16.0, 12.0);
		StackPanel box = new StackPanel { Spacing = 8.0 };

		WrapPanel groups = new WrapPanel { Orientation = Orientation.Horizontal };
		groups.Children.Add(Group(e.Name.ToUpperInvariant(), EventButtons(e, marshal)));
		if (!marshal) groups.Children.Add(Group("LINE UP / RACERS", LineupButtons(e)));
		groups.Children.Add(Group("SORT LIST BELOW", SortPicker()));
		groups.Children.Add(Group("EVENT KEY", KeyBox(e, marshal)));
		if (e.Mode == EventModes.Transponder) groups.Children.Add(Group("MY STATION", StationPicker(e)));
		box.Children.Add(groups);
		if (RegistrationBar(e) is { } registration) box.Children.Add(registration);
		box.Children.Add(new Border { Height = 1.0, Background = Line });
		box.Children.Add(Clocks(e));
		box.Children.Add(new Border { Height = 1.0, Background = Line });
		if (_table.Parent is Avalonia.Controls.Panel previous) previous.Children.Remove(_table);
		_tableScroll = new ScrollViewer
		{
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
			VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
			Content = new StackPanel { MinWidth = TableWidth(e), Children = { TableHeader(e), _table } }
		};
		box.Children.Add(_tableScroll);
		if (marshal) box.Children.Add(Note($"You are a marshal on this event (run by {e.Coordinator}): set penalties and DNFs, check and verify results, unlink drivers and download files. The coordinator runs the start."));
		if (e.Phase is EventPhases.Started or EventPhases.Stopped or EventPhases.Finished) box.Children.Add(RulingTools(e));
		if (!marshal) box.Children.Add(MarshalsSection(e));
		card.Child = box;
		_eventArea.Children.Add(card);
	}

	private static Control Group(string title, Control body)
	{
		StackPanel g = new StackPanel { Spacing = 4.0, Margin = new Thickness(0.0, 0.0, 24.0, 4.0) };
		if (title.Length > 0) g.Children.Add(new TextBlock { Text = title, FontSize = 12.0, FontWeight = FontWeight.Bold, Foreground = White, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 420.0 });
		g.Children.Add(body);
		return g;
	}

	/// <summary>A compact header button; what it does shows when you hover over it, so the header stays one line.</summary>
	private static Control Captioned(Button b, string caption)
	{
		b.HorizontalContentAlignment = HorizontalAlignment.Center;
		b.FontSize = 12.0;
		b.Padding = new Thickness(12.0, 2.0);
		b.MinWidth = 80.0;
		b.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
		if (ToolTip.GetTip(b) is string tip && tip.Length > 0) caption = tip + " - " + caption;
		ToolTip.SetTip(b, char.ToUpperInvariant(caption[0]) + caption[1..]);
		return b;
	}

	/// <summary>A row of buttons that wraps instead of running off the window's edge.</summary>
	private static WrapPanel ButtonRow() => new WrapPanel { Orientation = Orientation.Horizontal };

	private Control EventButtons(DeskEvent e, bool marshal)
	{
		WrapPanel row = ButtonRow();
		if (marshal)
		{
			row.Children.Add(new TextBlock { Text = PhaseText(e), Foreground = Warn, VerticalAlignment = VerticalAlignment.Center });
			return row;
		}
		bool started = e.Phase is EventPhases.Started;
		// Ping racers: the ready check (again: drivers who are ready stay ready).
		Button ping = Act("Ping Racers", accent: e.Phase == EventPhases.Setup, async () => await Ask(new EventRequest { Action = EventRequest.RequestReady, EventId = e.Id }));
		ping.IsEnabled = e.Phase is EventPhases.Setup or EventPhases.ReadyCheck && e.LinkedCount > 0;
		row.Children.Add(Captioned(ping, "notify racers to select \"ready\""));
		// Start ↔ Stop.
		Button startStop;
		if (started)
		{
			startStop = Act("Stop Event", accent: false, async () => await Confirm("Stop the event now? Nothing more is timed: anyone still on the course is DNF, anyone not started DNS. Then check the results and End Event saves them.",
				new EventRequest { Action = EventRequest.Stop, EventId = e.Id }));
			startStop.Classes.Add("stop");
			row.Children.Add(Captioned(startStop, "stops timing; it also stops by itself after the last driver"));
		}
		else
		{
			bool all = e.ReadyCount == e.LinkedCount && e.LinkedCount > 0;
			startStop = Act("Start Event", accent: e.Phase == EventPhases.ReadyCheck, async () =>
			{
				if (!all && !await AreYouSure($"{e.LinkedCount - e.ReadyCount} driver(s) are not ready. Start anyway?"
					+ (e.Format == EventFormats.Together ? " Anyone not ready at the start does not start (DNS)." : " Each can still mark ready until their own start.")))
					return;
				await Ask(new EventRequest { Action = EventRequest.Start, EventId = e.Id });
			});
			startStop.IsEnabled = e.Phase == EventPhases.ReadyCheck;
			row.Children.Add(Captioned(startStop, "changes to Stop Event, auto stop after last"));
		}
		// Pause (hold or freeze) ↔ Continue.
		Button pause;
		if (e.Paused != null && e.ResumeUtc == null)
		{
			pause = Act("Continue", accent: true, async () => await Ask(new EventRequest { Action = EventRequest.Resume, EventId = e.Id }));
			row.Children.Add(Captioned(pause, e.Paused == PauseModes.Freeze ? "lifts the red flag: 10 s countdown, then clocks run" : "10 s countdown, then the starts carry on"));
		}
		else
		{
			pause = new Button { Content = "Pause Event", IsEnabled = started && e.ResumeUtc == null };
			ToolTip.SetTip(pause, "Click: hold the next starts, or RED FLAG (every clock stops).");
			MenuFlyout menu = new MenuFlyout();
			MenuItem hold = new MenuItem { Header = "Hold next starts - drivers racing carry on" };
			hold.Click += async (object? _, RoutedEventArgs _) => await Ask(new EventRequest { Action = EventRequest.Pause, EventId = e.Id, Mode = PauseModes.Hold });
			MenuItem freeze = new MenuItem { Header = "Freeze everything - RED FLAG: every clock stops" };
			freeze.Click += async (object? _, RoutedEventArgs _) => await Confirm("RED FLAG: stop every running clock and hold the starts? Drivers are told to stop where they are; anyone still moving is warned and it is logged.",
				new EventRequest { Action = EventRequest.Pause, EventId = e.Id, Mode = PauseModes.Freeze });
			menu.Items.Add(hold);
			menu.Items.Add(freeze);
			pause.Flyout = menu;
			row.Children.Add(Captioned(pause, e.ResumeUtc is { } r ? $"continuing in {Math.Max(0, (int)Math.Ceiling((r - Now).TotalSeconds))} s" : "Continue = 10 sec countdown for all"));
		}
		if (e.Paused == PauseModes.Hold && e.ResumeUtc == null)
		{
			Button red = Act("Red flag", accent: false, async () => await Confirm("RED FLAG: also stop every running clock?", new EventRequest { Action = EventRequest.Pause, EventId = e.Id, Mode = PauseModes.Freeze }));
			red.Classes.Add("stop");
			row.Children.Add(Captioned(red, "freeze the drivers racing too"));
		}
		// End: saves the results, once the event is stopped.
		Button end = Act("End Event", accent: e.Phase == EventPhases.Stopped, async () => await Confirm("End the event and save the results? Penalties and verifications can still be changed afterwards.",
			new EventRequest { Action = EventRequest.Finish, EventId = e.Id }));
		end.IsEnabled = e.Phase == EventPhases.Stopped;
		row.Children.Add(Captioned(end, e.Phase == EventPhases.Finished ? "results saved" : "locked until \"Stop Event\". Click to save results."));
		return row;
	}

	private Control LineupButtons(DeskEvent e)
	{
		bool before = e.Phase is EventPhases.Setup or EventPhases.ReadyCheck;
		WrapPanel row = ButtonRow();
		Button edit = Act("Edit Lineup", accent: false, () => { OpenEditor(e); return Task.CompletedTask; });
		edit.IsEnabled = before;
		row.Children.Add(Captioned(edit, "edit the lineup: names, order, connected"));
		Button import = Act("Import", accent: false, () => { OpenEditor(e, importList: true); return Task.CompletedTask; });
		import.IsEnabled = before;
		row.Children.Add(Captioned(import, "import from a .csv or .txt list"));
		Button clear = Act("Clear", accent: false, async () =>
		{
			if (!await AreYouSure($"Clear all {e.Entrants.Count} drivers from {e.Name}? Anyone linked is unlinked. You can Import again.")) return;
			await Ask(new EventRequest { Action = EventRequest.Save, EventId = e.Id, Name = e.Name, Names = new List<string>() });
		});
		clear.IsEnabled = before && e.Entrants.Count > 0 && e.Phase == EventPhases.Setup;
		row.Children.Add(Captioned(clear, "clears the current list - import again"));
		Button refresh = Act("Refresh", accent: false, async () =>
		{
			await Ask(new EventRequest { Action = EventRequest.Ping });
			Redraw(force: true);
		});
		row.Children.Add(Captioned(refresh, "refresh the current list"));
		return row;
	}

	/// <summary>Transponder events: which checkpoint (or the finish) this marshal is at; the board then shows MARK per driver.</summary>
	private Control StationPicker(DeskEvent e)
	{
		ComboBox pick = new ComboBox { Width = 220.0, PlaceholderText = "Pick your station" };
		pick.Items.Add(new ComboBoxItem { Content = "Not marking (watch only)", Tag = -1 });
		for (int i = 0; i < e.Stations.Count; i++) pick.Items.Add(new ComboBoxItem { Content = e.Stations[i], Tag = i });
		pick.SelectedIndex = _station < e.Stations.Count ? _station + 1 : 0;
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((pick.SelectedItem as ComboBoxItem)?.Tag is int i) { _station = i; DrawTable(); }
		};
		ToolTip.SetTip(pick, e.Stations.Count == 0 ? "Stations appear at the ready check." : "Pick your station, then press MARK as each driver passes you.");
		return pick;
	}

	private Control SortPicker()
	{
		ComboBox sort = new ComboBox { Width = 200.0 };
		foreach ((string id, string text) in Sorts) sort.Items.Add(new ComboBoxItem { Content = text, Tag = id });
		sort.SelectedIndex = Array.FindIndex(Sorts, x => x.Id == _sort);
		sort.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((sort.SelectedItem as ComboBoxItem)?.Tag is string id) { _sort = id; DrawTable(); }
		};
		sort.FontSize = 12.0;
		ToolTip.SetTip(sort, "Keep racing on top, by start order, only active, only finished");
		return sort;
	}

	private Control KeyBox(DeskEvent e, bool marshal)
	{
		WrapPanel row = ButtonRow();
		row.Children.Add(new SelectableTextBlock { Text = e.Key, FontSize = 15.5, FontWeight = FontWeight.Bold, Foreground = Accent, FontFamily = Mono, VerticalAlignment = VerticalAlignment.Center });
		Button copy = new Button { Content = "Copy" };
		copy.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (Clipboard != null)
			{
				await Clipboard.SetTextAsync(e.Key);
				Say("Event key copied - send it to your registered drivers with the name each gave you.", bad: false);
			}
		};
		row.Children.Add(copy);
		if (!marshal)
		{
			Button newKey = Act("New Key", accent: false, async () => await Ask(new EventRequest { Action = EventRequest.NewEventKey, EventId = e.Id }));
			newKey.IsEnabled = e.Phase != EventPhases.Finished;
			ToolTip.SetTip(newKey, "Makes a new key; the old one stops working. Drivers already linked stay linked.");
			row.Children.Add(newKey);
			Button edit = Act("Edit Event", accent: false, () => { OpenEditor(e); return Task.CompletedTask; });
			edit.IsEnabled = e.Phase is EventPhases.Setup or EventPhases.ReadyCheck;
			row.Children.Add(edit);
			if (e.Phase is EventPhases.Setup or EventPhases.Finished)
				row.Children.Add(Act("Delete…", accent: false, async () => await Confirm(e.Phase == EventPhases.Finished
					? $"Delete {e.Name} from your list? Its results stay on the server."
					: $"Delete {e.Name}? Drivers are unlinked and the course's track is removed.", new EventRequest { Action = EventRequest.Delete, EventId = e.Id })));
		}
		foreach (Control c in row.Children)
		{
			c.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			if (c is Button b) { b.FontSize = 12.0; b.Padding = new Thickness(12.0, 2.0); }
		}
		return row;
	}

	/// <summary>The phase in big letters, the time now and the time since the first start.</summary>
	private Control Clocks(DeskEvent e)
	{
		(string phase, IBrush colour) = e.Phase switch
		{
			EventPhases.Setup => ("SETUP", Dim),
			EventPhases.ReadyCheck => ($"READY CHECK · {e.ReadyCount}/{e.LinkedCount}", e.ReadyCount == e.LinkedCount && e.LinkedCount > 0 ? Good : Warn),
			EventPhases.Started when e.Paused == PauseModes.Freeze => ("RED FLAG", Red),
			EventPhases.Started when e.Paused == PauseModes.Hold => ("ON HOLD", Warn),
			EventPhases.Started when e.ResumeUtc != null => ("CONTINUING", Warn),
			EventPhases.Started when e.Mode == EventModes.Transponder => ("RACING · TRANSPONDER", Accent),
			EventPhases.Started => ("RACING", Accent),
			EventPhases.Stopped => ("STOPPED", Warn),
			_ => ("FINISHED", Good)
		};
		_clockNow.Text = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
		_clockSince.Text = e.FirstStartUtc is { } first && Now > first && e.Phase != EventPhases.Finished ? Since(Now - first) : "--:--:--";
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Thickness(0.0, 2.0) };
		g.Children.Add(new TextBlock { Text = phase, FontSize = 22.0, FontWeight = FontWeight.Bold, Foreground = colour, VerticalAlignment = VerticalAlignment.Center });
		Place(g, Clock(_clockNow, "current time", Dim), 1);
		Place(g, Clock(_clockSince, "elapsed time", White), 2);
		return g;
	}

	private readonly TextBlock _clockNow = new TextBlock { FontSize = 22.0, FontWeight = FontWeight.Bold };
	private readonly TextBlock _clockSince = new TextBlock { FontSize = 22.0, FontWeight = FontWeight.Bold };

	private static Control Clock(TextBlock big, string caption, IBrush colour)
	{
		big.Foreground = colour;
		if (big.Parent is Avalonia.Controls.Panel old) old.Children.Remove(big);
		return new StackPanel { Margin = new Thickness(40.0, 0.0, 0.0, 0.0), Spacing = -4.0, Children = { big, new TextBlock { Text = caption, FontSize = 11.0, Foreground = Dim } } };
	}

	private static string Since(TimeSpan t) => $"{(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}";

	// ───────────────────────── the drivers

	/// <summary>CHECKPOINTS: wide enough for a box per station, or the "AUTO LOGGED - CONNECTED" line.</summary>
	private static double CheckpointsWidth(DeskEvent e) => Math.Max(180.0, 30.0 * e.Stations.Count + 16.0);

	private static string ColumnsFor(DeskEvent e) => "40,190,104,196,56,60,150,110," + string.Concat(Enumerable.Repeat("104,", e.PenaltyTypes.Count))
		+ CheckpointsWidth(e).ToString(CultureInfo.InvariantCulture) + ",150";

	private static double TableWidth(DeskEvent e) => 40 + 190 + 104 + 196 + 56 + 60 + 150 + 110 + 104 * e.PenaltyTypes.Count + CheckpointsWidth(e) + 150;

	private static Control TableHeader(DeskEvent e)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions(ColumnsFor(e)), Margin = new Thickness(0.0, 4.0, 0.0, 4.0) };
		List<string> heads = new List<string> { "#", "DRIVER/NAME", "TIMED BY", "STATUS", "POS.", "GATES", "START", "TIME" };
		heads.AddRange(e.PenaltyTypes.Select(t => $"{t.Name} {t.Seconds}s"));
		heads.Add("CHECKPOINTS");
		heads.Add("VERIFY");
		for (int i = 0; i < heads.Count; i++)
			Place(g, new TextBlock { Text = heads[i].ToUpperInvariant(), FontSize = 12.0, FontWeight = FontWeight.Bold, Foreground = White, VerticalAlignment = VerticalAlignment.Bottom, TextTrimming = TextTrimming.CharacterEllipsis }, i);
		ToolTip.SetTip(g, "Timed by: Co-Driver (the driver links), or voice calls (disconnected: no app). Penalties: each press adds or takes off one of that penalty type. Checkpoints: auto logged for connected drivers; for disconnected drivers click each box as they call it in voice.");
		return g;
	}

	private IEnumerable<DeskEntrant> Sorted(DeskEvent e)
	{
		static int Rank(DeskEntrant x) => x.State switch
		{
			"Racing" => 0,
			_ when x.Next => 1,
			"Ready" or "Entered" => 2,
			"Finished" => 3,
			_ => 4
		};
		return _sort switch
		{
			"racing" => e.Entrants.OrderBy(Rank).ThenBy(x => x.Order),
			"active" => e.Entrants.Where(x => x.State is "Racing" or "Ready" or "Entered").OrderBy(x => x.Order),
			"finished" => e.Entrants.Where(x => x.State == "Finished").OrderBy(x => x.Position ?? 999),
			_ => e.Entrants.OrderBy(x => x.Order)
		};
	}

	/// <summary>The board's rows: rebuilt every second (times and countdowns move).</summary>
	private void DrawTable()
	{
		_table.Children.Clear();
		DeskEvent? e = Selected;
		if (e == null || _editing) return;
		DateTime now = Now;
		if (_clockNow.Parent != null) _clockNow.Text = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
		if (_clockSince.Parent != null) _clockSince.Text = e.FirstStartUtc is { } first && now > first && e.Phase != EventPhases.Finished ? Since(now - first) : "--:--:--";
		bool timed = e.Phase is EventPhases.Started or EventPhases.Stopped or EventPhases.Finished;
		int columns = 10 + e.PenaltyTypes.Count;
		foreach (DeskEntrant x in Sorted(e))
		{
			Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions(ColumnsFor(e)), MinHeight = 40.0 };
			Border rule = new Border { BorderBrush = Line, BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0) };
			Grid.SetColumnSpan(rule, columns);
			g.Children.Add(rule);
			bool out_ = x.State is "Withdrawn" or "Dead" or "Stranded" or "DidNotStart";
			IBrush rowInk = out_ ? Red : x.State == "Finished" ? Good : x.State == "Racing" ? Teal : White;
			Place(g, Cell(x.Order.ToString(CultureInfo.InvariantCulture) + (e.Format == EventFormats.Heats ? " · H" + x.Heat.ToString(CultureInfo.InvariantCulture) : ""), White, bold: true, size: e.Format == EventFormats.Heats ? 12.0 : 15.0), 0);

			StackPanel who = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, VerticalAlignment = VerticalAlignment.Center };
			Ellipse dot = new Ellipse { Width = 8.0, Height = 8.0, Fill = x.Disconnected ? Accent : x.Online ? Good : x.Linked ? Warn : Dim, VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(dot, x.Disconnected ? "disconnected: no Co-Driver - timed from their voice calls" : x.Online ? "linked, online" : x.Linked ? "linked, Co-Driver not connected" : "not linked yet");
			who.Children.Add(dot);
			TextBlock nameText = new TextBlock { Text = x.Name, FontSize = 15.5, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 160.0 };
			if (x.DeckName != null) ToolTip.SetTip(nameText, "Rally Cards deck: " + x.DeckName);
			StackPanel nameStack = new StackPanel { Spacing = 0.0, VerticalAlignment = VerticalAlignment.Center, Children = { nameText } };
			if (x.Team)
			{
				// A team: its members small under the name, the one driving first.
				foreach (TeamSeat seat in x.Seats.OrderBy(t => t.Name != x.DriverName))
				{
					bool driving = seat.Name == x.DriverName;
					bool mayDrive = e.TeamRules?.MayDrive(seat.Role) == true;
					TextBlock line = new TextBlock { Text = (driving ? "▶ " : "· ") + seat.Name + " · " + seat.Role, FontSize = 9.5, Foreground = driving ? Teal : Dim, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 170.0 };
					if (!driving && mayDrive && e.Phase is not EventPhases.Finished)
					{
						// Race control can change who is driving: click a member whose role may drive.
						line.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);
						line.TextDecorations = TextDecorations.Underline;
						ToolTip.SetTip(line, $"Make {seat.Name} {x.Name}'s driver (logged with the time and place)");
						TeamSeat target = seat;
						line.PointerPressed += async (object? _, Avalonia.Input.PointerPressedEventArgs _) =>
							await Confirm($"Make {target.Name} the driver for {x.Name}? From now on {target.Name}'s positions time the team. The swap is logged.",
								new EventRequest { Action = EventRequest.TeamSetDriver, EventId = e.Id, Name = x.Name, Uuid = target.Uuid });
					}
					nameStack.Children.Add(line);
				}
				if (x.Class != null) nameStack.Children.Add(new TextBlock { Text = "class " + x.Class, FontSize = 9.5, Foreground = Dim });
				if (e.Phase is EventPhases.Setup or EventPhases.ReadyCheck && x.TeamMembers.Count > 0 && e.TeamRules != null)
				{
					// Race control changes who is in the team and their roles (before the team starts).
					TextBlock edit = new TextBlock { Text = "✎ Edit team…", FontSize = 9.5, Foreground = Teal, TextDecorations = TextDecorations.Underline, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
					edit.PointerPressed += (object? _, Avalonia.Input.PointerPressedEventArgs _) => EditTeam(e, x);
					nameStack.Children.Add(edit);
				}
			}
			if (x.DeckName != null) nameStack.Children.Add(new TextBlock { Text = "▦ " + x.DeckName, FontSize = 9.5, Foreground = Dim, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 160.0 });
			if (x.VideoUrl is { } video)
			{
				// The driver sent a video of their run: click to open it.
				TextBlock vid = new TextBlock { Text = "▶ video" + (x.VideoUtc is { } vt ? " · " + vt.ToLocalTime().ToString("MMM d HH:mm", CultureInfo.InvariantCulture) : ""), FontSize = 9.5, Foreground = Teal, TextDecorations = TextDecorations.Underline, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
				ToolTip.SetTip(vid, video);
				vid.PointerPressed += (object? _, Avalonia.Input.PointerPressedEventArgs _) =>
				{
					try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = video, UseShellExecute = true }); }
					catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
				};
				nameStack.Children.Add(vid);
			}
			who.Children.Add(nameStack);
			Place(g, who, 1);
			Place(g, TimedByCell(e, x), 2);
			if (x.Disconnected) g.Background = DisconnectedRow;

			(string status, IBrush colour, bool filled) = Pill(e, x, now);
			Control pill = PillBox(status, colour, filled, flash: x.Moving && now.Second % 2 == 0);
			// The DisplayInfo light (Co-Driver's own check in transponder events, or race control's feed check): green / yellow / grey.
			if (x.Light != null || x.YellowMs > 0 || x.GreyMs > 0)
				pill = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { pill, LightLine(x, now) } };
			// The driver's own report: shown until they report "back racing" (which itself shows for 2 minutes).
			if (timed && x.Report != null && x.ReportUtc is { } reported && (x.Report != RacerStatuses.Racing || now - reported < TimeSpan.FromMinutes(2)))
			{
				TimeSpan ago = now - reported;
				TextBlock line = new TextBlock { Text = $"{RacerStatuses.Board(x.Report)} · {Clock(ago < TimeSpan.Zero ? TimeSpan.Zero : ago)} ago", FontSize = 9.5, FontWeight = FontWeight.Bold, Foreground = x.Report == RacerStatuses.Racing ? Teal : Warn, Margin = new Thickness(2.0, 2.0, 0.0, 4.0) };
				ToolTip.SetTip(line, "The driver's own status report (see the Log tab for the time and place).");
				pill = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { pill, line } };
			}
			Place(g, pill, 3);
			Place(g, Cell(x.Position is { } p ? $"P{p}" : "-", x.Position == 1 ? Good : White, bold: true), 4);
			Control gatesCell = Cell(x.GateCount > 0 ? $"{x.Gates}/{Math.Max(0, x.GateCount)}" : "-", out_ ? Red : x.State == "Finished" ? Good : x.State == "Racing" ? Teal : White, bold: true, mono: true);
			if (e.Mode == EventModes.Transponder && _station >= 0 && _station < e.Stations.Count && x.State is "Racing" or "Finished")
				gatesCell = MarkButton(e, x, _station);
			Place(g, gatesCell, 5);
			string start = "";
			if (x.StartUtc is { } s)
			{
				TimeSpan until = s - now;
				start = s.ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture) + (until.TotalSeconds > 0 ? "   in " + Clock(until) : "");
			}
			IBrush startInk = out_ ? Red : x.State == "Finished" ? Good : !x.Next && x.State == "Entered" && timed ? Warn : White;
			Place(g, Cell(start, startInk, mono: true), 6);
			string time = x.ElapsedMs is { } ms ? Elapsed(ms) : x.State == "DidNotStart" ? "cutoff" : "-";
			Place(g, Cell(time, rowInk, mono: true), 7);

			// Penalties: a − n + counter per type.
			bool counts = x.Linked && timed && x.State is not ("Entered" or "Ready");
			for (int k = 0; k < e.PenaltyTypes.Count; k++)
			{
				int at = k;
				int n = k < x.PenaltyCounts.Count ? x.PenaltyCounts[k] : 0;
				Control cell;
				if (counts)
				{
					cell = Stepper(n, e.PenaltyTypes[k], async next => await Ask(new EventRequest { Action = EventRequest.PenaltyCount, EventId = e.Id, Name = x.Name, Index = at, Count = next }));
				}
				else
				{
					string text = k > 0 ? "" : x.State == "DidNotStart" ? "[CUTOFF] + 00:15:00" : x.Linked && timed ? "NOT STARTED" : "";
					cell = Cell(text, x.State == "DidNotStart" ? Red : Dim, size: 10.5);
				}
				Place(g, cell, 8 + k);
			}
			Place(g, CheckpointsCell(e, x), 8 + e.PenaltyTypes.Count);
			Place(g, VerifyCell(e, x), 9 + e.PenaltyTypes.Count);
			_table.Children.Add(g);
		}
		if (e.Entrants.Count == 0)
		{
			_table.Children.Add(Note("No drivers on the list - Edit Lineup or Import to add their names."));
		}
		else if (_table.Children.Count == 0)
		{
			_table.Children.Add(Note("Nobody matches this filter - pick another under SORT LIST BELOW."));
		}
		if (_keepRight && _tableScroll is { } scroll) Dispatcher.UIThread.Post(() => ToRight(scroll), DispatcherPriority.Background);
	}

	private static TextBlock Cell(string text, IBrush ink, bool bold = false, bool mono = false, double size = 14.0) => new TextBlock
	{
		Text = text,
		Foreground = ink,
		FontSize = size,
		FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
		FontFamily = mono ? Mono : FontFamily.Default,
		VerticalAlignment = VerticalAlignment.Center,
		TextTrimming = TextTrimming.CharacterEllipsis
	};

	/// <summary>A status pill: outlined, or filled for DNS / DNF.</summary>
	private static Control PillBox(string text, IBrush colour, bool filled, bool flash = false) => new Border
	{
		BorderBrush = colour,
		BorderThickness = new Thickness(1.5),
		Background = filled || flash ? (flash ? Red : RedFill) : Brushes.Transparent,
		CornerRadius = new CornerRadius(6.0),
		Padding = new Thickness(8.0, 4.0),
		HorizontalAlignment = HorizontalAlignment.Left,
		VerticalAlignment = VerticalAlignment.Center,
		Child = new TextBlock { Text = text, FontSize = 12.0, Foreground = filled || flash ? White : colour }
	};

	private static (string, IBrush, bool) Pill(DeskEvent e, DeskEntrant x, DateTime now)
	{
		if (x.Disconnected && e.Phase == EventPhases.Setup) return ("DISCONNECTED", Accent, false);
		if (x.Disconnected && x.State == "Racing" && e.Paused != PauseModes.Freeze) return ("RACING - DISCONNECTED", Teal, false);
		if (!x.Linked) return ("NOT LINKED", Dim, false);
		if (x.Moving) return ("MOVING! · RED FLAG", Red, true);
		switch (x.State)
		{
			case "Finished": return ("FINISHED", Good, false);
			case "Racing": return (e.Paused == PauseModes.Freeze ? "FROZEN" + (x.MovedM is > 50 ? $" · moved {x.MovedM:0} m" : "") : "RACING", e.Paused == PauseModes.Freeze ? Red : Teal, false);
			case "Withdrawn": return ("DNF", Red, true);
			case "Dead": return ("CRASHED · DNF", Red, true);
			case "Stranded": return ("STRANDED", Red, true);
			case "DidNotStart": return ("DNS", Red, true);
		}
		bool ready = x.State == "Ready";
		if (e.Phase == EventPhases.Setup) return ("LINKED", Good, false);
		if (e.Phase == EventPhases.ReadyCheck) return ready ? ("READY", Good, false) : ("NOT READY", Warn, false);
		if (e.Paused != null && x.StartUtc == null) return ("HELD" + (ready ? " - READY" : " - NOT READY"), Warn, false);
		if (x.Phase == "CountingDown" && x.StartUtc is { } s) return ($"COUNTDOWN {Math.Max(0, (int)Math.Ceiling((s - now).TotalSeconds))}", Accent, false);
		if (x.Next) return ("STANDBY - NEXT" + (ready ? "" : " - NOT READY"), Accent, false);
		return ready ? ("WAITING - READY", White, false) : ("WAITING - NOT READY", Warn, false);
	}

	private static readonly IBrush LightGreen = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush LightYellow = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush LightGrey = UiTheme.Brush(0xFF908C80u);

	/// <summary>The DisplayInfo light under a driver's status: a dot, the light and how long it has been on (yellow and grey).</summary>
	private static Control LightLine(DeskEntrant x, DateTime now)
	{
		IBrush ink = x.Light switch { WatchLights.Green => LightGreen, WatchLights.Yellow => LightYellow, WatchLights.Grey => LightGrey, _ => Dim };
		string text = x.Light switch
		{
			WatchLights.Green => "GREEN",
			WatchLights.Yellow => "YELLOW",
			WatchLights.Grey => "GREY · NO SIGNAL",
			_ => "CHECK OVER"
		};
		if (x.Light is WatchLights.Yellow or WatchLights.Grey && x.LightSinceUtc is { } since) text += " · " + Clock(now - since < TimeSpan.Zero ? TimeSpan.Zero : now - since);
		bool flash = x.Light == WatchLights.Yellow && now.Second % 2 == 0;
		StackPanel line = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6.0,
			Margin = new Thickness(2.0, 4.0, 0.0, 4.0),
			Children =
			{
				new Ellipse { Width = 10.0, Height = 10.0, Fill = ink, Opacity = flash ? 0.4 : 1.0, VerticalAlignment = VerticalAlignment.Center },
				new TextBlock { Text = text, FontSize = 9.5, FontWeight = FontWeight.Bold, Foreground = ink, VerticalAlignment = VerticalAlignment.Center }
			}
		};
		ToolTip.SetTip(line, (x.LightSource == "feed" ? "Feed check (race control looks at their VDO.Ninja feed). " : "DisplayInfo check (Co-Driver looks at the game window only). ") + " Green: r_DisplayInfo not showing. Yellow: showing. Grey: no signal - Co-Driver not connected, not checking, or the game window can't be seen.\n"
			+ $"So far: yellow {Elapsed(x.YellowMs)}, grey {Elapsed(x.GreyMs)}. Every yellow and grey is in the Log with its length; marshals decide what it means.");
		return line;
	}

	/// <summary>
	/// Race control ▸ Edit team: put each member in a role (or leave them out) and the class, then Save. Checked against the
	/// event's team rules; logged with who changed it. Works up to the team's start, after entries have closed too.
	/// </summary>
	private void EditTeam(DeskEvent e, DeskEntrant x)
	{
		if (e.TeamRules is not { } rules) return;
		Window dialog = new Window { Title = "Co-Driver · Edit team " + x.Name, Width = 460.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel body = new StackPanel { Spacing = 8.0, Margin = new Thickness(16.0) };
		body.Children.Add(new TextBlock { Text = "Edit Team · " + x.Name.ToUpperInvariant(), FontWeight = FontWeight.Bold, Foreground = Teal });
		Dictionary<string, ComboBox> roles = new Dictionary<string, ComboBox>();
		foreach (TeamSeat m in x.TeamMembers)
		{
			ComboBox role = new ComboBox { MinWidth = 180.0 };
			role.Items.Add(new ComboBoxItem { Content = "(not in this event)", Tag = "" });
			foreach (TeamRole r in rules.Roles) role.Items.Add(new ComboBoxItem { Content = r.Name, Tag = r.Name });
			role.SelectedItem = role.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == m.Role) ?? role.Items[0];
			roles[m.Uuid] = role;
			body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = m.Name, Width = 170.0, VerticalAlignment = VerticalAlignment.Center }, role } });
		}
		ComboBox cls = new ComboBox { MinWidth = 180.0, IsVisible = rules.Classes.Count > 0, PlaceholderText = "Race class" };
		foreach (string c in rules.Classes) cls.Items.Add(new ComboBoxItem { Content = c, Tag = c });
		cls.SelectedIndex = rules.Classes.IndexOf(x.Class ?? "");
		body.Children.Add(cls);
		TextBlock said = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Warn };
		Button save = new Button { Content = "Save changes" };
		save.Classes.Add("accent");
		save.Click += async (object? _, RoutedEventArgs _) =>
		{
			List<TeamSeat> seats = x.TeamMembers.Where(m => (roles[m.Uuid].SelectedItem as ComboBoxItem)?.Tag is string r && r.Length > 0)
				.Select(m => new TeamSeat { Uuid = m.Uuid, Name = m.Name, Role = (string)((ComboBoxItem)roles[m.Uuid].SelectedItem!).Tag! }).ToList();
			EventReply reply = await _source.AskAsync(new EventRequest { Action = EventRequest.TeamStaffSeat, EventId = e.Id, Name = x.Name, Seats = seats, Class = (cls.SelectedItem as ComboBoxItem)?.Tag as string });
			if (reply.Ok) dialog.Close();
			else said.Text = reply.Error ?? "the server said no";
		};
		Button cancel = new Button { Content = "Cancel" };
		cancel.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { save, cancel } });
		body.Children.Add(said);
		dialog.Content = body;
		if (TopLevel.GetTopLevel(this) is Window owner) dialog.ShowDialog(owner); else dialog.Show();
	}

	/// <summary>Transponder events: MARK this driver through the marshal's station, or take the mark back.</summary>
	private Control MarkButton(DeskEvent e, DeskEntrant x, int station)
	{
		int at = x.Marked.IndexOf(station);
		if (at >= 0)
		{
			Button undo = new Button { Content = "✓ undo", FontSize = 11.0, Padding = new Thickness(6.0, 2.0), Foreground = Good, VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(undo, $"Marked by {(at < x.MarkedBy.Count ? x.MarkedBy[at] : "?")}. Click to take the mark back.");
			undo.Click += async (object? _, RoutedEventArgs _) => await Confirm($"Take back {x.Name}'s mark at {e.Stations[station]}?", new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = station, On = false });
			return undo;
		}
		Button mark = new Button { Content = "MARK", FontSize = 12.0, FontWeight = FontWeight.Bold, Padding = new Thickness(12.0, 2.0), VerticalAlignment = VerticalAlignment.Center };
		mark.Classes.Add("accent");
		ToolTip.SetTip(mark, $"{x.Name} passes {e.Stations[station]} now");
		mark.Click += async (object? _, RoutedEventArgs _) => await Ask(new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = station });
		return mark;
	}

	/// <summary>TIMED BY: Co-Driver or voice calls. Before the start, a click switches the driver (owner, lead or marshal).</summary>
	private Control TimedByCell(DeskEvent e, DeskEntrant x)
	{
		string text = x.Disconnected ? "Voice calls" : "Co-Driver";
		IBrush ink = x.Disconnected ? Accent : Teal;
		if (e.Phase is not (EventPhases.Setup or EventPhases.ReadyCheck)) return Cell(text, ink, size: 12.5);
		Button b = PillButton(text + " ⇄", ink, filled: false);
		ToolTip.SetTip(b, x.Disconnected
			? $"{x.Name} races disconnected: no app; you click their checkpoint boxes when they call them. Click to make them connected (they link with the event key)."
			: $"{x.Name} races with Co-Driver. Click to make them disconnected: no app needed; you click their checkpoint boxes from their voice calls.");
		b.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (!x.Disconnected && x.Linked && !await AreYouSure($"{x.Name} is linked with Co-Driver. Make them disconnected? Their Co-Driver is unlinked, and you click their checkpoint boxes from their voice calls.")) return;
			await Ask(new EventRequest { Action = EventRequest.Connection, EventId = e.Id, Name = x.Name, On = !x.Disconnected });
		};
		return b;
	}

	/// <summary>
	/// CHECKPOINTS: connected drivers are auto logged by Co-Driver. Drivers marked by hand (disconnected, or any driver in a
	/// transponder event) get a box per station - 1, 2, 3... and F for the finish. Click a box as the driver calls it in voice:
	/// the server logs the time from their start. Click a filled box to take the mark back. Laid out before the start.
	/// </summary>
	private Control CheckpointsCell(DeskEvent e, DeskEntrant x)
	{
		bool byHand = x.Disconnected || e.Mode == EventModes.Transponder;
		bool raced = e.Phase is EventPhases.Started or EventPhases.Stopped or EventPhases.Finished;
		if (!byHand && e.FinishBy == EventClock.EndStaff && x.State == "Racing" && e.Phase == EventPhases.Started)
		{
			// Runs ended by race control: a Finish button on the driver's line.
			Button fin = new Button { Content = "FINISH", FontSize = 12.0, FontWeight = FontWeight.Bold, Padding = new Thickness(12.0, 2.0), VerticalAlignment = VerticalAlignment.Center };
			fin.Classes.Add("accent");
			ToolTip.SetTip(fin, $"End {x.Name}'s run now: their time stops at this moment (checkpoints are still logged by their Co-Driver).");
			fin.Click += async (object? _, RoutedEventArgs _) => await Confirm($"End {x.Name}'s run now?", new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = Math.Max(0, e.Stations.Count - 1) });
			return new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { Cell($"AUTO · {x.Gates}/{Math.Max(0, x.GateCount - 1)} CP", Dim, size: 10.0), fin } };
		}
		if (!byHand)
		{
			string text = x.Linked ? "AUTO LOGGED - CONNECTED" : "AUTO LOGGED - NOT LINKED YET";
			if (!raced || !x.Linked) return Cell(text, Dim, size: 10.0);
			Button review = new Button { Content = new TextBlock { Text = text + "  ✎", FontSize = 9.5, Foreground = Dim }, Background = Brushes.Transparent, BorderThickness = new Thickness(0.0), Padding = new Thickness(0.0), VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(review, "Logged by their Co-Driver. Click to adjust a time after video review.");
			review.Click += async (object? _, RoutedEventArgs _) => await AdjustTimes(e, x);
			return review;
		}
		// Disconnected, before their start: race control sets them ready when they confirm in voice.
		if (x.Disconnected && x.State is "Entered" or "Ready" && e.Phase is EventPhases.ReadyCheck or EventPhases.Started && (x.StartUtc == null || x.StartUtc > Now))
		{
			bool ready = x.State == "Ready";
			Button set = PillButton(ready ? "READY ✓  (undo)" : "SET READY", ready ? Good : Warn, filled: false);
			ToolTip.SetTip(set, ready ? $"{x.Name} is ready. Click to take it back." : $"{x.Name} confirmed ready in voice? Click to mark them ready. Not ready at their start = DNS.");
			set.Click += async (object? _, RoutedEventArgs _) => await Ask(new EventRequest { Action = EventRequest.SetReady, EventId = e.Id, Name = x.Name, On = !ready });
			return set;
		}
		if (e.Stations.Count == 0) return Cell("boxes appear with the course", Dim, size: 10.0);
		bool timed = e.Phase is EventPhases.Started or EventPhases.Stopped;
		bool onCourse = timed && x.State is "Racing" or "Finished";
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4.0, VerticalAlignment = VerticalAlignment.Center };
		for (int i = 0; i < e.Stations.Count; i++)
		{
			int station = i;
			bool finish = i == e.Stations.Count - 1;
			int at = x.Marked.IndexOf(i);
			bool marked = at >= 0;
			string split = marked && at < x.MarkedMs.Count && x.MarkedMs[at] is { } ms ? Elapsed(ms) : "";
			Button box = new Button
			{
				Width = 26.0,
				Height = 24.0,
				Padding = new Thickness(0.0),
				MinWidth = 0.0,
				MinHeight = 0.0,
				CornerRadius = new CornerRadius(Ui.RadiusInner),
				BorderThickness = new Thickness(1.5),
				BorderBrush = marked ? Teal : onCourse ? White : Dim,
				Background = marked ? Teal : Brushes.Transparent,
				IsEnabled = onCourse || marked && raced,
				HorizontalContentAlignment = HorizontalAlignment.Center,
				VerticalContentAlignment = VerticalAlignment.Center,
				Content = new TextBlock { Text = finish ? "F" : (i + 1).ToString(CultureInfo.InvariantCulture), FontSize = 12.0, FontWeight = FontWeight.Bold, Foreground = marked ? Brushes.Black : onCourse ? White : Dim }
			};
			ToolTip.SetTip(box, marked
				? $"{e.Stations[i]} at {split}, marked by {(at < x.MarkedBy.Count ? x.MarkedBy[at] : "?")}" + (x.Adjusted.Contains(i) ? " (adjusted after video review)" : "") + ". Click to adjust the time or take it back."
				: onCourse ? $"{x.Name} calls {e.Stations[i]}: click now to log the time." : $"{e.Stations[i]} - opens once {x.Name} has started.");
			box.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (marked) await AdjustTimes(e, x);
				else await Ask(new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = station });
			};
			row.Children.Add(box);
		}
		return row;
	}

	/// <summary>
	/// Video review: set when a driver passed any station, as race clock from their start (what their video shows). Hand-marked drivers
	/// can also get a station that was never marked, or have a mark taken back. Every change is logged with the old and new time.
	/// </summary>
	private async Task AdjustTimes(DeskEvent e, DeskEntrant x)
	{
		if (TopLevel.GetTopLevel(this) is not Window owner) return;
		bool byHand = x.Disconnected || e.Mode == EventModes.Transponder;
		Window dialog = new Window { Title = "Adjust times · " + x.Name, Width = 600.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		StackPanel p = new StackPanel { Margin = new Thickness(16.0), Spacing = 8.0 };
		p.Children.Add(new TextBlock { Text = $"{x.Name} · checkpoint times", FontSize = 15.5, FontWeight = FontWeight.Bold });
		p.Children.Add(Note("Race clock from their start, as their video shows it (with r_DisplayInfo on, the place can be checked too). Type m:ss.f or h:mm:ss.f, then Save. How close a video must match is the race director's call. Every change is logged with the old and new time and who made it."));
		TextBox reason = new TextBox { Watermark = "Reason (optional), e.g. video review - dispute 3", MaxLength = 120, Width = 520.0 };
		p.Children.Add(reason);
		TextBlock said = Note("");
		for (int i = 0; i < e.Stations.Count; i++)
		{
			int station = i;
			long? logged = i < x.StationMs.Count ? x.StationMs[i] : null;
			int adj = x.Adjusted.IndexOf(i);
			TextBox time = new TextBox { Text = logged is { } ms ? Elapsed(ms) : "", Width = 110.0, Watermark = "m:ss.f", FontFamily = Mono };
			TextBlock was = Note(logged is { } m2
				? "logged " + Elapsed(m2) + (adj >= 0 && adj < x.AdjustedBy.Count ? $" · adjusted by {x.AdjustedBy[adj]}" : "")
				: byHand ? "not logged - you can add it" : "not logged by their Co-Driver");
			Button save = new Button { Content = "Save", IsEnabled = logged != null || byHand };
			save.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (ParseClock(time.Text) is not { } seconds)
				{
					said.Text = "Type the time as m:ss.f, e.g. 4:35.0";
					return;
				}
				EventReply r = await _source.AskAsync(new EventRequest { Action = EventRequest.Adjust, EventId = e.Id, Name = x.Name, Index = station, Seconds = seconds, Note = string.IsNullOrWhiteSpace(reason.Text) ? null : reason.Text });
				said.Text = r.Ok ? (r.Detail ?? "Saved.") : (r.Error ?? "The server said no.");
				said.Foreground = r.Ok ? Good : Bad;
				if (r.Ok) was.Text = "set to " + Elapsed((long)Math.Round(seconds * 1000));
			};
			List<Control> row = new List<Control> { new TextBlock { Text = e.Stations[i], Width = 150.0, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis }, time, save };
			if (byHand && logged != null)
			{
				Button back = new Button { Content = "Take back" };
				ToolTip.SetTip(back, "Removes this mark (as if it was never called).");
				back.Click += async (object? _, RoutedEventArgs _) =>
				{
					EventReply r = await _source.AskAsync(new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = station, On = false });
					said.Text = r.Ok ? $"{e.Stations[station]}: mark taken back." : (r.Error ?? "The server said no.");
					said.Foreground = r.Ok ? Good : Bad;
					if (r.Ok) { was.Text = "mark taken back"; time.Text = ""; }
				};
				row.Add(back);
			}
			row.Add(was);
			p.Children.Add(Row(row.ToArray()));
		}
		if (e.Stations.Count == 0) p.Children.Add(Note("The event has no stations yet."));
		p.Children.Add(said);
		Button close = new Button { Content = "Close" };
		close.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		p.Children.Add(close);
		dialog.Content = new ScrollViewer { Content = p, MaxHeight = 640.0 };
		await dialog.ShowDialog(owner);
	}

	/// <summary>Race clock typed by race control: m:ss.f, h:mm:ss.f or seconds; null if it isn't one.</summary>
	private static double? ParseClock(string? text)
	{
		string t = (text ?? "").Trim().Replace(',', '.');
		if (t.Length == 0) return null;
		string[] parts = t.Split(':');
		if (parts.Length > 3) return null;
		double total = 0;
		for (int i = 0; i < parts.Length; i++)
		{
			if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out double v) || v < 0) return null;
			if (i < parts.Length - 1 && v != Math.Floor(v)) return null;
			if (i > 0 && v >= 60) return null;
			total = total * 60 + v;
		}
		return total > 0 ? total : null;
	}

	/// <summary>A − n + counter for one penalty type.</summary>
	private static Control Stepper(int n, PenaltyType type, Func<int, Task> set)
	{
		Button minus = new Button { Content = "−", Padding = new Thickness(8.0, 0.0), FontSize = 13.0, IsEnabled = n > 0, Background = Brushes.Transparent, BorderThickness = new Thickness(0.0) };
		Button plus = new Button { Content = "+", Padding = new Thickness(8.0, 0.0), FontSize = 13.0, Background = Brushes.Transparent, BorderThickness = new Thickness(0.0) };
		minus.Click += async (object? _, RoutedEventArgs _) => await set(n - 1);
		plus.Click += async (object? _, RoutedEventArgs _) => await set(n + 1);
		ToolTip.SetTip(plus, $"Add one {type.Name} ({type.Seconds} s)");
		ToolTip.SetTip(minus, $"Take one {type.Name} off");
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 2.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { minus, new TextBlock { Text = n.ToString(CultureInfo.InvariantCulture), FontSize = 15.5, FontWeight = FontWeight.Bold, MinWidth = 18.0, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Foreground = n > 0 ? Warn : White }, plus }
		};
	}

	/// <summary>VERIFY: before the race, Unlink; racing, "wait for results"; after, check the run then confirm.</summary>
	private Control VerifyCell(DeskEvent e, DeskEntrant x)
	{
		if (e.Phase is EventPhases.Setup or EventPhases.ReadyCheck)
		{
			if (!x.Linked || x.Disconnected || e.Role == DeskRoles.Marshal && e.Phase == EventPhases.ReadyCheck) return new Border();
			Button unlink = new Button { Content = "Unlink", FontSize = 11.0, Padding = new Thickness(8.0, 2.0), VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(unlink, "Frees the name, so the right person can link with it.");
			unlink.Click += async (object? _, RoutedEventArgs _) => await Ask(new EventRequest { Action = EventRequest.Unlink, EventId = e.Id, Name = x.Name });
			return unlink;
		}
		if (!x.Linked) return new Border();
		if (x.Verified)
		{
			Button done = PillButton("VERIFIED", Good, filled: false);
			ToolTip.SetTip(done, $"Verified by {x.VerifiedBy}. Click to take it back.");
			done.Click += async (object? _, RoutedEventArgs _) => await Confirm($"Take back the verification of {x.Name}'s result?", new EventRequest { Action = EventRequest.Confirm, EventId = e.Id, Name = x.Name, On = false });
			return done;
		}
		bool over = x.State is "Finished" or "Withdrawn" or "Dead" or "Stranded" or "DidNotStart" || e.Phase is EventPhases.Stopped or EventPhases.Finished;
		if (!over)
		{
			Button wait = PillButton("WAIT FOR RESULTS", Teal, filled: false);
			wait.IsEnabled = false;
			return wait;
		}
		bool outcome = x.State is "Withdrawn" or "Dead" or "Stranded" or "DidNotStart";
		Button verify = PillButton(outcome ? "VERIFY AFTER RACE" : "VERIFY RESULT", outcome ? Red : Teal, filled: outcome);
		ToolTip.SetTip(verify, "Checks this driver's run against the course, then you confirm it.");
		verify.Click += async (object? _, RoutedEventArgs _) => await VerifyOne(e, x);
		return verify;
	}

	private static Button PillButton(string text, IBrush colour, bool filled) => new Button
	{
		Content = new TextBlock { Text = text, FontSize = 11.0, Foreground = filled ? White : colour },
		BorderBrush = colour,
		BorderThickness = new Thickness(1.5),
		Background = filled ? RedFill : Brushes.Transparent,
		Padding = new Thickness(8.0, 2.0),
		VerticalAlignment = VerticalAlignment.Center,
		HorizontalAlignment = HorizontalAlignment.Left
	};

	/// <summary>Checks one driver's run, shows what was found, and lets the coordinator confirm it.</summary>
	private async Task VerifyOne(DeskEvent e, DeskEntrant x)
	{
		// Marked by hand (transponder, or a disconnected driver): the marks are the record; there is no position track to check.
		bool transponder = e.Mode == EventModes.Transponder || x.Disconnected;
		EventReply reply = transponder ? new EventReply { Ok = true } : await _source.AskAsync(new EventRequest { Action = EventRequest.VerifyDriver, EventId = e.Id, Name = x.Name });
		if (!reply.Ok)
		{
			Say(reply.Error ?? "The server said no.", bad: true);
			return;
		}
		DriverCheck? c = reply.Checks?.FirstOrDefault();
		StackPanel p = new StackPanel { Margin = new Thickness(16.0), Spacing = 8.0 };
		p.Children.Add(new TextBlock { Text = $"{x.Name} · {x.State}" + (x.ElapsedMs is { } ms ? " · " + Elapsed(ms) : ""), FontSize = 15.5, FontWeight = FontWeight.Bold });
		if (transponder)
		{
			// Transponder: the marshals' marks are the record; there is no position track to check.
			int missing = e.Stations.Count - x.Marked.Count;
			p.Children.Add(new TextBlock { Text = missing == 0 ? "Every station marked" : $"{missing} station(s) not marked", FontWeight = FontWeight.Bold, Foreground = missing == 0 ? Good : Warn });
			for (int i = 0; i < e.Stations.Count; i++)
			{
				int at = x.Marked.IndexOf(i);
				string split = at >= 0 && at < x.MarkedMs.Count && x.MarkedMs[at] is { } ms0 ? " at " + Elapsed(ms0) : "";
				p.Children.Add(Note(at >= 0 ? $"✓ {e.Stations[i]}{split} - marked by {(at < x.MarkedBy.Count ? x.MarkedBy[at] : "?")}" : $"✗ {e.Stations[i]} - not marked"));
			}
			if (x.Disconnected)
				p.Children.Add(Note("Disconnected: these are your marks from their voice calls. If anything looks off, ask for their recording (whole desktop with Discord audio; your release call is time zero) and compare each checkpoint with the times above. Within a few seconds: confirm. Way off, or no recording when asked: leave it unverified."));
			else
				p.Children.Add(Note($"DisplayInfo light: yellow {Elapsed(x.YellowMs)} in all, grey (no signal) {Elapsed(x.GreyMs)}. Each one is in the Log tab with its time and length."));
		}
		else if (c == null)
		{
			p.Children.Add(Note("No run recorded for this driver yet - nothing to check against the course."));
		}
		else
		{
			p.Children.Add(new TextBlock { Text = "Course check: " + c.Verdict.ToUpperInvariant(), FontWeight = FontWeight.Bold, Foreground = c.Verdict == "clean" ? Good : c.Verdict == "check" ? Warn : Dim });
			foreach (CheckpointCheck cp in c.Checkpoints)
				p.Children.Add(Note($"{(cp.Logged ? "✓" : "✗")} {cp.Name} - closest {cp.ClosestM:0} m"));
			p.Children.Add(Note($"{c.Samples} positions · longest gap {c.MaxGapSeconds:0} s · top speed {c.MaxSpeedKph:0} km/h · {c.Jumps} jump(s)"));
			foreach (string n in c.Notes) p.Children.Add(Note("• " + n));
		}
		Window dialog = new Window { Title = "Verify result", Width = 520.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		bool confirm = false;
		Button yes = new Button { Content = "Confirm - mark VERIFIED" };
		yes.Classes.Add("accent");
		Button no = new Button { Content = "Not now" };
		Button adjust = new Button { Content = "Adjust times…" };
		ToolTip.SetTip(adjust, "Video review: set a checkpoint's time to match their recording.");
		bool openAdjust = false;
		yes.Click += (object? _, RoutedEventArgs _) => { confirm = true; dialog.Close(); };
		no.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		adjust.Click += (object? _, RoutedEventArgs _) => { openAdjust = true; dialog.Close(); };
		p.Children.Add(Row(yes, no, adjust));
		dialog.Content = p;
		if (TopLevel.GetTopLevel(this) is not Window owner) return;
		await dialog.ShowDialog(owner);
		if (confirm) await Ask(new EventRequest { Action = EventRequest.Confirm, EventId = e.Id, Name = x.Name, On = true });
		if (openAdjust) await AdjustTimes(e, x);
	}
}
