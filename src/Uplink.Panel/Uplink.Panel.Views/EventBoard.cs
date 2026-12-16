using System;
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
	private static readonly IBrush Teal = new ImmutableSolidColorBrush(Color.FromRgb(92, 225, 230));
	private static readonly IBrush Red = new ImmutableSolidColorBrush(Color.FromRgb(255, 95, 109));
	private static readonly IBrush White = Brushes.White;
	private static readonly IBrush RedFill = new ImmutableSolidColorBrush(Color.FromRgb(160, 32, 44));

	private string _sort = "order";
	/// <summary>Transponder events: the station this marshal is at (-1: none, marks off).</summary>
	private int _station = -1;
	/// <summary>Disconnected drivers: a box per checkpoint, ticked as each driver calls it in voice (rebuilt with the table).</summary>
	private readonly StackPanel _voiceGrid = new StackPanel { Spacing = 0.0 };

	private static readonly (string Id, string Text)[] Sorts =
	{
		("order", "Start order"),
		("racing", "Racing on top"),
		("active", "Only active"),
		("finished", "Only finished")
	};

	// ───────────────────────── a driver's status report (racer side)

	/// <summary>REPORT STATUS: stuck, destroyed, repairing... logged with the race time and where they are. Race control rules on it.</summary>
	private Control ReportBox(LinkedEvent l)
	{
		StackPanel box = new StackPanel { Spacing = 6.0, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		box.Children.Add(new TextBlock { Text = "REPORT STATUS", FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Accent });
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
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,Auto,*,Auto") };
		head.Children.Add(new TextBlock { Text = "EVENTS", FontSize = 26.0, FontWeight = FontWeight.Bold, Foreground = Accent, VerticalAlignment = VerticalAlignment.Center });
		ComboBox pick = new ComboBox { MinWidth = 320.0, Margin = new Thickness(16.0, 0.0, 0.0, 0.0), VerticalAlignment = VerticalAlignment.Center, PlaceholderText = "Select from my events" };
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
		Place(head, pick, 1);
		Button add = new Button { Content = "+ New event", Margin = new Thickness(10.0, 0.0, 0.0, 0.0), VerticalAlignment = VerticalAlignment.Center };
		add.Classes.Add("accent");
		add.Click += (object? _, RoutedEventArgs _) => OpenEditor(null);
		Place(head, add, 2);
		TextBlock who = new TextBlock { Text = desk.IsOwner ? "OWNER" : desk.IsLead ? "MODERATOR" : "STAFF", FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Dim, VerticalAlignment = VerticalAlignment.Center };
		Place(head, who, 4);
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
		card.Padding = new Thickness(20.0, 14.0, 20.0, 16.0);
		StackPanel box = new StackPanel { Spacing = 10.0 };

		WrapPanel groups = new WrapPanel { Orientation = Orientation.Horizontal };
		groups.Children.Add(Group(e.Name.ToUpperInvariant(), EventButtons(e, marshal)));
		if (!marshal) groups.Children.Add(Group("LINE UP / RACERS", LineupButtons(e)));
		if (e.Mode == EventModes.Transponder) groups.Children.Add(Group("MY STATION", StationPicker(e)));
		groups.Children.Add(Group("SORT LIST BELOW", SortPicker()));
		groups.Children.Add(Group("", KeyBox(e, marshal)));
		box.Children.Add(groups);
		box.Children.Add(new Border { Height = 1.0, Background = Line });
		box.Children.Add(Clocks(e));
		box.Children.Add(new Border { Height = 1.0, Background = Line });
		if (_table.Parent is Avalonia.Controls.Panel previous) previous.Children.Remove(_table);
		box.Children.Add(new ScrollViewer
		{
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
			VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
			Content = new StackPanel { MinWidth = TableWidth(e), Children = { TableHeader(e), _table } }
		});
		if (_voiceGrid.Parent is Avalonia.Controls.Panel previousGrid) previousGrid.Children.Remove(_voiceGrid);
		box.Children.Add(_voiceGrid);
		if (marshal) box.Children.Add(Note($"You are a marshal on this event (run by {e.Coordinator}): set penalties and DNFs, check and verify results, unlink drivers and download files. The coordinator runs the start."));
		if (e.Phase is EventPhases.Started or EventPhases.Stopped or EventPhases.Finished) box.Children.Add(RulingTools(e));
		if (!marshal) box.Children.Add(MarshalsSection(e));
		card.Child = box;
		_eventArea.Children.Add(card);
	}

	private static Control Group(string title, Control body)
	{
		StackPanel g = new StackPanel { Spacing = 8.0, Margin = new Thickness(0.0, 0.0, 40.0, 8.0) };
		if (title.Length > 0) g.Children.Add(new TextBlock { Text = title, FontSize = 17.0, FontWeight = FontWeight.Bold, Foreground = White });
		g.Children.Add(body);
		return g;
	}

	/// <summary>A button with a small line under it saying what it does.</summary>
	private static Control Captioned(Button b, string caption)
	{
		b.HorizontalAlignment = HorizontalAlignment.Stretch;
		b.HorizontalContentAlignment = HorizontalAlignment.Center;
		return new StackPanel
		{
			Spacing = 3.0,
			Width = 108.0,
			Children = { b, new TextBlock { Text = caption, FontSize = 9.5, Foreground = Dim, TextWrapping = TextWrapping.Wrap } }
		};
	}

	private Control EventButtons(DeskEvent e, bool marshal)
	{
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0 };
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
			row.Children.Add(Captioned(startStop, "changes to Stop Event; auto stop after last"));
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
			pause = new Button { Content = "Pause Event ▾", IsEnabled = started && e.ResumeUtc == null };
			MenuFlyout menu = new MenuFlyout();
			MenuItem hold = new MenuItem { Header = "Hold next starts - drivers racing carry on" };
			hold.Click += async (object? _, RoutedEventArgs _) => await Ask(new EventRequest { Action = EventRequest.Pause, EventId = e.Id, Mode = PauseModes.Hold });
			MenuItem freeze = new MenuItem { Header = "Freeze everything - RED FLAG: every clock stops" };
			freeze.Click += async (object? _, RoutedEventArgs _) => await Confirm("RED FLAG: stop every running clock and hold the starts? Drivers are told to stop where they are; anyone still moving is warned and it is logged.",
				new EventRequest { Action = EventRequest.Pause, EventId = e.Id, Mode = PauseModes.Freeze });
			menu.Items.Add(hold);
			menu.Items.Add(freeze);
			pause.Flyout = menu;
			row.Children.Add(Captioned(pause, e.ResumeUtc is { } r ? $"continuing in {Math.Max(0, (int)Math.Ceiling((r - Now).TotalSeconds))} s" : "hold the starts, or freeze all (+10 s countdown to continue)"));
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
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0 };
		Button edit = Act("Edit Lineup", accent: false, () => { OpenEditor(e); return Task.CompletedTask; });
		edit.IsEnabled = before;
		row.Children.Add(Captioned(edit, "names, start order, VDO.Ninja ids"));
		Button import = Act("Import", accent: false, () => { OpenEditor(e, importList: true); return Task.CompletedTask; });
		import.IsEnabled = before;
		row.Children.Add(Captioned(import, "add names from a .csv or .txt list"));
		Button clear = Act("Clear", accent: false, async () =>
		{
			if (!await AreYouSure($"Clear all {e.Entrants.Count} drivers from {e.Name}? Anyone linked is unlinked. You can Import again.")) return;
			await Ask(new EventRequest { Action = EventRequest.Save, EventId = e.Id, Name = e.Name, Names = new List<string>() });
		});
		clear.IsEnabled = before && e.Entrants.Count > 0 && e.Phase == EventPhases.Setup;
		row.Children.Add(Captioned(clear, "clears the current list"));
		Button refresh = Act("Refresh", accent: false, async () =>
		{
			await Ask(new EventRequest { Action = EventRequest.Ping });
			Redraw(force: true);
		});
		row.Children.Add(Captioned(refresh, "refresh the list from the server"));
		return row;
	}

	/// <summary>Transponder events: which checkpoint (or the finish) this marshal is at; the board then shows MARK per driver.</summary>
	private Control StationPicker(DeskEvent e)
	{
		ComboBox pick = new ComboBox { MinWidth = 220.0, PlaceholderText = "Pick your station" };
		pick.Items.Add(new ComboBoxItem { Content = "Not marking (watch only)", Tag = -1 });
		for (int i = 0; i < e.Stations.Count; i++) pick.Items.Add(new ComboBoxItem { Content = e.Stations[i], Tag = i });
		pick.SelectedIndex = _station < e.Stations.Count ? _station + 1 : 0;
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((pick.SelectedItem as ComboBoxItem)?.Tag is int i) { _station = i; DrawTable(); }
		};
		return new StackPanel { Spacing = 3.0, Children = { pick, new TextBlock { Text = e.Stations.Count == 0 ? "stations appear at the ready check" : "press MARK as each driver passes you", FontSize = 9.5, Foreground = Dim } } };
	}

	private Control SortPicker()
	{
		ComboBox sort = new ComboBox { MinWidth = 240.0 };
		foreach ((string id, string text) in Sorts) sort.Items.Add(new ComboBoxItem { Content = text, Tag = id });
		sort.SelectedIndex = Array.FindIndex(Sorts, x => x.Id == _sort);
		sort.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if ((sort.SelectedItem as ComboBoxItem)?.Tag is string id) { _sort = id; DrawTable(); }
		};
		return new StackPanel { Spacing = 3.0, Children = { sort, new TextBlock { Text = "racing on top, by start order, only active, only finished", FontSize = 9.5, Foreground = Dim } } };
	}

	private Control KeyBox(DeskEvent e, bool marshal)
	{
		StackPanel box = new StackPanel { Spacing = 8.0 };
		box.Children.Add(new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "EVENT KEY:", FontSize = 17.0, FontWeight = FontWeight.Bold, Foreground = White },
				new SelectableTextBlock { Text = e.Key, FontSize = 17.0, FontWeight = FontWeight.Bold, Foreground = Accent, FontFamily = Mono }
			}
		});
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0 };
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
		box.Children.Add(row);
		return box;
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
		g.Children.Add(new TextBlock { Text = phase, FontSize = 28.0, FontWeight = FontWeight.Bold, Foreground = colour, VerticalAlignment = VerticalAlignment.Center });
		Place(g, Clock(_clockNow, "current time", Dim), 1);
		Place(g, Clock(_clockSince, "elapsed time", White), 2);
		return g;
	}

	private readonly TextBlock _clockNow = new TextBlock { FontSize = 30.0, FontWeight = FontWeight.Bold };
	private readonly TextBlock _clockSince = new TextBlock { FontSize = 30.0, FontWeight = FontWeight.Bold };

	private static Control Clock(TextBlock big, string caption, IBrush colour)
	{
		big.Foreground = colour;
		if (big.Parent is Avalonia.Controls.Panel old) old.Children.Remove(big);
		return new StackPanel { Margin = new Thickness(40.0, 0.0, 0.0, 0.0), Spacing = -4.0, Children = { big, new TextBlock { Text = caption, FontSize = 10.5, Foreground = Dim } } };
	}

	private static string Since(TimeSpan t) => $"{(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}";

	// ───────────────────────── the drivers

	private static string ColumnsFor(DeskEvent e) => "40,190,104,170,56,60,150,110," + string.Concat(Enumerable.Repeat("104,", e.PenaltyTypes.Count)) + "150";

	private static double TableWidth(DeskEvent e) => 40 + 190 + 104 + 170 + 56 + 60 + 150 + 110 + 104 * e.PenaltyTypes.Count + 150;

	private static Control TableHeader(DeskEvent e)
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions(ColumnsFor(e)), Margin = new Thickness(0.0, 4.0, 0.0, 4.0) };
		List<string> heads = new List<string> { "#", "DRIVER/NAME", "TIMED BY", "STATUS", "POS.", "GATES", "START", "TIME" };
		heads.AddRange(e.PenaltyTypes.Select(t => $"{t.Name} {t.Seconds}s"));
		heads.Add("VERIFY");
		for (int i = 0; i < heads.Count; i++)
			Place(g, new TextBlock { Text = heads[i].ToUpperInvariant(), FontSize = 12.5, FontWeight = FontWeight.Bold, Foreground = White, VerticalAlignment = VerticalAlignment.Bottom, TextTrimming = TextTrimming.CharacterEllipsis }, i);
		ToolTip.SetTip(g, "Timed by: Co-Driver (the driver links), or voice calls (disconnected: no app; tick their checkpoints below). Penalties: each press adds or takes off one of that penalty type for that driver.");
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
		int columns = 9 + e.PenaltyTypes.Count;
		foreach (DeskEntrant x in Sorted(e))
		{
			Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions(ColumnsFor(e)), MinHeight = 40.0 };
			Border rule = new Border { BorderBrush = Line, BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0) };
			Grid.SetColumnSpan(rule, columns);
			g.Children.Add(rule);
			bool out_ = x.State is "Withdrawn" or "Dead" or "Stranded" or "DidNotStart";
			IBrush rowInk = out_ ? Red : x.State == "Finished" ? Good : x.State == "Racing" ? Teal : White;
			Place(g, Cell(x.Order.ToString(CultureInfo.InvariantCulture), White, bold: true, size: 15.0), 0);

			StackPanel who = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7.0, VerticalAlignment = VerticalAlignment.Center };
			Ellipse dot = new Ellipse { Width = 8.0, Height = 8.0, Fill = x.Disconnected ? Accent : x.Online ? Good : x.Linked ? Warn : Dim, VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(dot, x.Disconnected ? "disconnected: no Co-Driver - timed from their voice calls" : x.Online ? "linked, online" : x.Linked ? "linked, Co-Driver not connected" : "not linked yet");
			who.Children.Add(dot);
			who.Children.Add(new TextBlock { Text = x.Name, FontSize = 15.0, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 160.0 });
			Place(g, who, 1);
			Place(g, TimedByCell(e, x), 2);

			(string status, IBrush colour, bool filled) = Pill(e, x, now);
			Control pill = PillBox(status, colour, filled, flash: x.Moving && now.Second % 2 == 0);
			if (e.Mode == EventModes.Transponder && x.Linked && !x.Disconnected && timed && x.State is "Racing" or "Ready" or "Entered" or "Finished")
			{
				string? watchText = null;
				IBrush watchInk = Warn;
				if (x.DisplayInfo) { watchText = "DISPLAYINFO ON!"; watchInk = Red; }
				else if (x.WatchUtc is not { } heard || now - heard > TimeSpan.FromSeconds(60)) watchText = "NO WATCH SIGNAL";
				else if (!x.Watching) watchText = "SCREEN CHECK OFF";
				if (watchText != null && (x.State != "Finished" || x.DisplayInfo))
				{
					TextBlock line = new TextBlock { Text = watchText, FontSize = 10.0, FontWeight = FontWeight.Bold, Foreground = watchInk, Opacity = x.DisplayInfo && now.Second % 2 == 0 ? 0.35 : 1.0, Margin = new Thickness(2.0, 2.0, 0.0, 3.0) };
					ToolTip.SetTip(line, x.DisplayInfo ? "Their Co-Driver reads r_DisplayInfo over the game: this event is self-navigated." : "Their Co-Driver is not confirming the r_DisplayInfo check (screen reader off, or not connected).");
					pill = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { pill, line } };
				}
			}
			// The driver's own report: shown until they report "back racing" (which itself shows for 2 minutes).
			if (timed && x.Report != null && x.ReportUtc is { } reported && (x.Report != RacerStatuses.Racing || now - reported < TimeSpan.FromMinutes(2)))
			{
				TimeSpan ago = now - reported;
				TextBlock line = new TextBlock { Text = $"{RacerStatuses.Board(x.Report)} · {Clock(ago < TimeSpan.Zero ? TimeSpan.Zero : ago)} ago", FontSize = 10.0, FontWeight = FontWeight.Bold, Foreground = x.Report == RacerStatuses.Racing ? Teal : Warn, Margin = new Thickness(2.0, 2.0, 0.0, 3.0) };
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
			Place(g, VerifyCell(e, x), 8 + e.PenaltyTypes.Count);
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
		DrawVoiceGrid(e, now);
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
		Padding = new Thickness(9.0, 3.0),
		HorizontalAlignment = HorizontalAlignment.Left,
		VerticalAlignment = VerticalAlignment.Center,
		Child = new TextBlock { Text = text, FontSize = 12.0, Foreground = filled || flash ? White : colour }
	};

	private static (string, IBrush, bool) Pill(DeskEvent e, DeskEntrant x, DateTime now)
	{
		if (x.Disconnected && e.Phase == EventPhases.Setup) return ("DISCONNECTED", Accent, false);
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

	/// <summary>Transponder events: MARK this driver through the marshal's station, or take the mark back.</summary>
	private Control MarkButton(DeskEvent e, DeskEntrant x, int station)
	{
		int at = x.Marked.IndexOf(station);
		if (at >= 0)
		{
			Button undo = new Button { Content = "✓ undo", FontSize = 11.0, Padding = new Thickness(6.0, 1.0), Foreground = Good, VerticalAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(undo, $"Marked by {(at < x.MarkedBy.Count ? x.MarkedBy[at] : "?")}. Click to take the mark back.");
			undo.Click += async (object? _, RoutedEventArgs _) => await Confirm($"Take back {x.Name}'s mark at {e.Stations[station]}?", new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = station, On = false });
			return undo;
		}
		Button mark = new Button { Content = "MARK", FontSize = 12.0, FontWeight = FontWeight.Bold, Padding = new Thickness(10.0, 2.0), VerticalAlignment = VerticalAlignment.Center };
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
			? $"{x.Name} races disconnected: no app; you tick their checkpoints when they call them. Click to make them connected (they link with the event key)."
			: $"{x.Name} races with Co-Driver. Click to make them disconnected: no app needed; you tick their checkpoints from their voice calls.");
		b.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (!x.Disconnected && x.Linked && !await AreYouSure($"{x.Name} is linked with Co-Driver. Make them disconnected? Their Co-Driver is unlinked, and you tick their checkpoints from their voice calls.")) return;
			await Ask(new EventRequest { Action = EventRequest.Connection, EventId = e.Id, Name = x.Name, On = !x.Disconnected });
		};
		return b;
	}

	/// <summary>
	/// Disconnected drivers (no app): a box per checkpoint and the finish. When a driver calls a checkpoint in voice, race control
	/// ticks its box and the server logs the time; unticking takes the mark back. DNF from their call. Laid out from setup.
	/// </summary>
	private void DrawVoiceGrid(DeskEvent e, DateTime now)
	{
		_voiceGrid.Children.Clear();
		List<DeskEntrant> voice = e.Entrants.Where(x => x.Disconnected).OrderBy(x => x.Order).ToList();
		if (voice.Count == 0) return;
		bool timed = e.Phase is EventPhases.Started or EventPhases.Stopped or EventPhases.Finished;
		int n = e.Stations.Count;
		string cols = "40,190,170,130," + string.Concat(Enumerable.Repeat("118,", n)) + "110,90";
		StackPanel inner = new StackPanel { MinWidth = 40 + 190 + 170 + 130 + 118 * n + 110 + 90 };
		_voiceGrid.Children.Add(new Border { Height = 1.0, Background = Line, Margin = new Thickness(0.0, 10.0, 0.0, 6.0) });
		_voiceGrid.Children.Add(new TextBlock { Text = $"DISCONNECTED · VOICE CALLS ({voice.Count})", FontSize = 17.0, FontWeight = FontWeight.Bold, Foreground = White });
		_voiceGrid.Children.Add(Note(n == 0
			? "The checkpoints appear here once the event has a course."
			: timed
				? "When a driver calls a checkpoint in voice, tick its box: the server logs the time from their start. Untick to take a mark back. Ticking the finish stops their clock."
				: "Laid out for race day. These drivers need no app: they go on their start time (call their release in voice), and you tick each checkpoint as they call it."));
		Grid head = new Grid { ColumnDefinitions = new ColumnDefinitions(cols), Margin = new Thickness(0.0, 8.0, 0.0, 4.0) };
		List<string> heads = new List<string> { "#", "DRIVER", "STATUS", "START" };
		heads.AddRange(e.Stations);
		heads.Add("TIME");
		heads.Add("");
		for (int i = 0; i < heads.Count; i++)
			Place(head, new TextBlock { Text = heads[i].ToUpperInvariant(), FontSize = 12.0, FontWeight = FontWeight.Bold, Foreground = White, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Bottom }, i);
		inner.Children.Add(head);
		foreach (DeskEntrant x in voice)
		{
			Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions(cols), MinHeight = 40.0 };
			Border rule = new Border { BorderBrush = Line, BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0) };
			Grid.SetColumnSpan(rule, heads.Count);
			g.Children.Add(rule);
			Place(g, Cell(x.Order.ToString(CultureInfo.InvariantCulture), White, bold: true, size: 15.0), 0);
			Place(g, Cell(x.Name, White, size: 15.0), 1);
			(string status, IBrush colour, bool filled) = Pill(e, x, now);
			Place(g, PillBox(status, colour, filled), 2);
			string start = x.StartUtc is { } s ? s.ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture) + (s > now ? "  in " + Clock(s - now) : "") : "-";
			Place(g, Cell(start, x.Next ? Accent : White, mono: true, size: 12.5), 3);
			bool onCourse = timed && e.Phase != EventPhases.Finished && x.State is "Racing" or "Finished";
			for (int i = 0; i < n; i++)
			{
				int station = i;
				int at = x.Marked.IndexOf(i);
				bool marked = at >= 0;
				string split = marked && at < x.MarkedMs.Count && x.MarkedMs[at] is { } ms ? Elapsed(ms) : "";
				CheckBox tick = new CheckBox
				{
					IsChecked = marked,
					IsEnabled = onCourse,
					VerticalAlignment = VerticalAlignment.Center,
					Content = new TextBlock { Text = split, FontFamily = Mono, FontSize = 12.5, Foreground = Good }
				};
				ToolTip.SetTip(tick, marked
					? $"{e.Stations[i]} at {split}, marked by {(at < x.MarkedBy.Count ? x.MarkedBy[at] : "?")}. Untick to take it back."
					: onCourse ? $"{x.Name} calls {e.Stations[i]}: tick it now." : "Ticks open once the driver has started.");
				tick.Click += async (object? _, RoutedEventArgs _) =>
				{
					if (marked)
					{
						tick.IsChecked = true;
						await Confirm($"Take back {x.Name}'s mark at {e.Stations[station]}?", new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = station, On = false });
					}
					else
					{
						await Ask(new EventRequest { Action = EventRequest.Mark, EventId = e.Id, Name = x.Name, Index = station });
					}
				};
				Place(g, tick, 4 + i);
			}
			Place(g, Cell(x.ElapsedMs is { } t ? Elapsed(t) : "-", x.State == "Finished" ? Good : x.State == "Racing" ? Teal : White, mono: true), 4 + n);
			if (e.Phase == EventPhases.Started && x.State == "Racing")
			{
				Button dnf = PillButton("DNF", Red, filled: false);
				ToolTip.SetTip(dnf, $"{x.Name} called a DNF (retiring, stuck or destroyed).");
				dnf.Click += async (object? _, RoutedEventArgs _) => await Confirm($"Mark {x.Name} as did not finish?", new EventRequest { Action = EventRequest.Dnf, EventId = e.Id, Name = x.Name });
				Place(g, dnf, 5 + n);
			}
			inner.Children.Add(g);
		}
		_voiceGrid.Children.Add(new ScrollViewer
		{
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
			VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
			Content = inner
		});
	}

	/// <summary>A − n + counter for one penalty type.</summary>
	private static Control Stepper(int n, PenaltyType type, Func<int, Task> set)
	{
		Button minus = new Button { Content = "−", Padding = new Thickness(7.0, 0.0), FontSize = 14.0, IsEnabled = n > 0, Background = Brushes.Transparent, BorderThickness = new Thickness(0.0) };
		Button plus = new Button { Content = "+", Padding = new Thickness(7.0, 0.0), FontSize = 14.0, Background = Brushes.Transparent, BorderThickness = new Thickness(0.0) };
		minus.Click += async (object? _, RoutedEventArgs _) => await set(n - 1);
		plus.Click += async (object? _, RoutedEventArgs _) => await set(n + 1);
		ToolTip.SetTip(plus, $"Add one {type.Name} ({type.Seconds} s)");
		ToolTip.SetTip(minus, $"Take one {type.Name} off");
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 2.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { minus, new TextBlock { Text = n.ToString(CultureInfo.InvariantCulture), FontSize = 15.0, FontWeight = FontWeight.Bold, MinWidth = 18.0, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Foreground = n > 0 ? Warn : White }, plus }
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
		Content = new TextBlock { Text = text, FontSize = 10.5, Foreground = filled ? White : colour },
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
		StackPanel p = new StackPanel { Margin = new Thickness(18.0), Spacing = 8.0 };
		p.Children.Add(new TextBlock { Text = $"{x.Name} · {x.State}" + (x.ElapsedMs is { } ms ? " · " + Elapsed(ms) : ""), FontSize = 16.0, FontWeight = FontWeight.Bold });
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
				p.Children.Add(Note(x.DisplayInfo ? "⚠ r_DisplayInfo was reported on their screen - see the Log tab." : "Screen check: see the Log tab for any r_DisplayInfo reports."));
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
		yes.Click += (object? _, RoutedEventArgs _) => { confirm = true; dialog.Close(); };
		no.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		p.Children.Add(Row(yes, no));
		dialog.Content = p;
		if (TopLevel.GetTopLevel(this) is not Window owner) return;
		await dialog.ShowDialog(owner);
		if (confirm) await Ask(new EventRequest { Action = EventRequest.Confirm, EventId = e.Id, Name = x.Name, On = true });
	}
}
