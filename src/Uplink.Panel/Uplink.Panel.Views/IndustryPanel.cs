using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// The Industry panel: the input and event details for Industry events (Industry Series, Industrial Sprint Series).
/// <list type="bullet">
/// <item>Teams (Race ▸ Industry): register with the event key - solo or a team from Account ▸ Teams; see the clock, the
/// formula and the standings; log a run with the fields its event scores, see what it's worth before sending, and add its
/// screenshot (the newest Star Citizen screenshot, or a file).</item>
/// <item>Staff (Race Control ▸ Industry): make an event from a preset, open registration, staging, start the clock, close,
/// publish; add or disqualify teams; review runs (accept, reject, open the screenshot); log a run for a team.</item>
/// <item>Pop Out: the same panel for one event in a small window that stays on top of the game (the Industry HUD).</item>
/// </list>
/// </summary>
public sealed class IndustryPanel : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly IBrush Teal = UiTheme.Brush(0xFF5CE1E6u);
	private static readonly IBrush Line = UiTheme.Brush(0x28FFFFFFu);
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");
	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	private readonly IEventDeskSource _desk;
	private readonly bool _staffSide;
	/// <summary>The pop-out HUD: only this event, compact.</summary>
	private readonly string? _hudEvent;
	private readonly StackPanel _body = new StackPanel { Spacing = 12.0 };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Foreground = Muted };
	private readonly DispatcherTimer _tick;
	private readonly List<(TextBlock Text, IndustryEvent Event)> _clocks = new();
	private string _shape = "-";
	private TimeSpan _offset;
	private bool _busy;

	// Staff: which event is open, and the editor.
	private string? _selected;
	private IndustryEvent? _draft;
	private string _draftPreset = "";
	private string _reviewFilter = "waiting";
	private bool _autoOpened;

	// Join form.
	private string _joinKey = "";

	/// <summary>Race ▸ Race (v1.5): an Industry key (IN-…) typed into Enter Event or Register goes into the join card here.</summary>
	public string JoinKey { set { _joinKey = value ?? ""; _shape = "-"; Fill(); } }
	private string? _joinTeam;
	private readonly HashSet<string> _joinMembers = new();

	// The log form for each event (kept while the panel redraws), and its screenshot.
	private readonly Dictionary<string, IndustryRun> _forms = new();
	private readonly Dictionary<string, string?> _shots = new();
	private string? _staffLogTeam;

	public IndustryPanel(IEventDeskSource desk, bool staffSide, string? hudEvent = null)
	{
		_desk = desk;
		_staffSide = staffSide;
		_hudEvent = hudEvent;
		StackPanel outer = new StackPanel { Spacing = 10.0, Margin = hudEvent != null ? new Thickness(10.0) : new Thickness(12.0, 10.0, 12.0, 16.0), MaxWidth = 1100.0, HorizontalAlignment = HorizontalAlignment.Stretch };
		outer.Children.Add(_body);
		outer.Children.Add(_status);
		Content = new ScrollViewer { Content = outer, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
		_tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Tick());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _desk.Changed += OnChanged; _tick.Start(); _shape = "-"; Fill(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _desk.Changed -= OnChanged; _tick.Stop(); };
	}

	private DateTime Now => DateTime.UtcNow + _offset;

	private void OnChanged() => Dispatcher.UIThread.Post(() =>
	{
		if (_desk.Desk is { ServerUtc: var at } && at != default)
		{
			_offset = at - DateTime.UtcNow;
			if (Math.Abs(_offset.TotalSeconds) < 0.5) _offset = TimeSpan.Zero;
		}
		Fill();
	});

	private void Tick()
	{
		foreach (var (text, ev) in _clocks) (text.Text, text.Foreground) = Clock(ev);
		if (_shape == "-" || !Typing()) Fill();
	}

	private bool Typing() => TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox or AutoCompleteBox && IsKeyboardFocusWithin;

	private void Say(string text, bool bad = false)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Good;
	}

	private async Task<EventReply> Ask(EventRequest r)
	{
		if (!_desk.Connected && !await _desk.EnsureConnectedAsync()) return new EventReply { Ok = false, Error = "not connected to the server - check Settings ▸ Server" };
		_busy = true;
		try
		{
			EventReply reply = await _desk.AskAsync(r);
			Say(reply.Ok ? reply.Detail ?? "Done." : reply.Error ?? "The server said no.", !reply.Ok);
			return reply;
		}
		finally { _busy = false; }
	}

	private List<IndustryView> Views()
	{
		EventDeskState? d = _desk.Desk;
		if (d == null) return new List<IndustryView>();
		IEnumerable<IndustryView> all = d.Industry;
		if (_hudEvent != null) return all.Where(v => v.Event.Id == _hudEvent).Take(1).ToList();
		return (_staffSide ? all.Where(v => v.Role == "staff") : all.Where(v => v.MyTeamId != null)).ToList();
	}

	private void Fill()
	{
		if (_busy) return;
		EventDeskState? d = _desk.Desk;
		string shape = d == null ? "" : JsonSerializer.Serialize(Views(), PartyJson.Options) + "|" + string.Join(",", d.Teams.Select(t => t.Id + t.Members.Count)) + d.IsCoordinator + _selected + (_draft != null) + _reviewFilter;
		if (shape == _shape) return;
		if (Typing() && _shape != "-") return;
		_shape = shape;
		_clocks.Clear();
		_body.Children.Clear();
		if (d == null)
		{
			_body.Children.Add(Note(_desk.Connected ? "Waiting for the server…" : "Not connected to the server. Industry events need a login - Settings ▸ Server."));
			return;
		}
		if (_hudEvent != null)
		{
			var v = Views().FirstOrDefault();
			if (v == null) { _body.Children.Add(Note("This event is no longer on your desk.")); return; }
			_body.Children.Add(TeamCard(v, compact: true));
			return;
		}
		if (_staffSide) FillStaff(d);
		else FillTeam(d);
	}

	// ───────────────────────────────────────────── teams (Race ▸ Industry)

	private void FillTeam(EventDeskState d)
	{
		var views = Views();
		foreach (var v in views) _body.Children.Add(TeamCard(v, compact: false));
		_body.Children.Add(JoinCard(d, views.Count == 0));
		if (d.Industry.Any(v => v.Role == "staff" && v.MyTeamId == null))
			_body.Children.Add(Note($"You run {d.Industry.Count(v => v.Role == "staff")} Industry event(s): Race Control ▸ Events ▸ Industry Events."));
	}

	private Control JoinCard(EventDeskState d, bool open)
	{
		Border card = RouteBarLook.Panel();
		TextBox key = new TextBox { Text = _joinKey, Watermark = "IN-XXXX-XXXX", Width = 150.0, MaxLength = 14 };
		key.TextChanged += (object? _, TextChangedEventArgs _) => _joinKey = key.Text ?? "";
		ComboBox who = new ComboBox { MinWidth = 200.0 };
		who.Items.Add("Solo (just me)");
		var captainOf = d.Teams.Where(t => t.IAmCaptain).ToList();
		foreach (var t in captainOf) who.Items.Add(t.Name);
		who.SelectedIndex = _joinTeam == null ? 0 : Math.Max(0, captainOf.FindIndex(t => t.Id == _joinTeam) + 1);
		WrapPanel members = new WrapPanel();
		void Members()
		{
			members.Children.Clear();
			var team = captainOf.FirstOrDefault(t => t.Id == _joinTeam);
			if (team == null) return;
			if (_joinMembers.Count == 0) foreach (var m in team.Members.Take(3)) _joinMembers.Add(m.Uuid);
			members.Children.Add(new TextBlock { Text = "Who flies (team size locks at registration):", Foreground = Muted, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
			foreach (var m in team.Members)
			{
				CheckBox box = new CheckBox { Content = m.Name + (m.Captain ? " (captain)" : ""), IsChecked = _joinMembers.Contains(m.Uuid) || m.Captain, IsEnabled = !m.Captain, Margin = new Thickness(0, 0, 12, 0) };
				string id = m.Uuid;
				box.IsCheckedChanged += (object? _, RoutedEventArgs _) => { if (box.IsChecked == true) _joinMembers.Add(id); else _joinMembers.Remove(id); };
				members.Children.Add(box);
			}
		}
		who.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			_joinTeam = who.SelectedIndex <= 0 ? null : captainOf[who.SelectedIndex - 1].Id;
			_joinMembers.Clear();
			Members();
		};
		Members();
		Button register = new Button { Content = "Register" };
		register.Classes.Add("accent");
		register.Click += async (object? _, RoutedEventArgs _) =>
		{
			var team = captainOf.FirstOrDefault(t => t.Id == _joinTeam);
			var reply = await Ask(new EventRequest
			{
				Action = EventRequest.IndustryJoin,
				Key = _joinKey,
				TeamId = _joinTeam,
				Members = team == null ? null : team.Members.Where(m => m.Captain || _joinMembers.Contains(m.Uuid)).Select(m => m.Uuid).ToList()
			});
			if (reply.Ok) { _joinKey = ""; _shape = "-"; }
		};
		StackPanel s = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Join an Industry Event", Classes = { "section" } },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { register, key, who } },
				members,
				Note("Enter the event key from the event's post or staff. Solo, Duo or Trio - your team's captain registers the team (make one in Account ▸ Teams). Everyone registered sees the event here: the clock, the scoring, and where to log runs.")
			}
		};
		card.Child = s;
		return Fold.Card("industry-join", card, open);
	}

	/// <summary>One event for a team: header and clock, the team's score, the log form, its runs, the standings and the brief.</summary>
	private Control TeamCard(IndustryView v, bool compact)
	{
		IndustryEvent ev = v.Event;
		IndustryTeam? team = ev.Teams.FirstOrDefault(t => t.Id == v.MyTeamId);
		IndustryStanding? mine = v.Standings.FirstOrDefault(s => s.TeamId == v.MyTeamId);
		Border card = RouteBarLook.Panel(ev.Phase == IndustryPhases.Running ? Orange : null);
		StackPanel s = new StackPanel { Spacing = 8.0 };
		s.Children.Add(Header(ev, compact));
		if (!compact) s.Children.Add(Note(ev.Rules.Formula() + (ev.Prize != null ? "  ·  Prize: " + ev.Prize : "")));
		if (team != null)
		{
			string size = IndustryTables.TeamSize(team.Size) + (ev.Rules.TeamMultiplier ? $" ×{IndustryTables.TeamWeight(team.Size):0.0}" : "");
			string score = mine == null ? "" : $"  ·  {Score(ev, mine)}  ·  {Ordinal(mine.Place)} of {v.Standings.Count}  ·  {mine.Points:0.##} pts" + (mine.Waiting > 0 ? $"  ·  {mine.Waiting} waiting" : "");
			s.Children.Add(new TextBlock { Text = team.Name + " · " + size + score, FontWeight = FontWeight.SemiBold, FontSize = compact ? 15.0 : 14.0, TextWrapping = TextWrapping.Wrap });
			if (team.Disqualified != null) s.Children.Add(new TextBlock { Text = "Disqualified: " + team.Disqualified, Foreground = Bad, TextWrapping = TextWrapping.Wrap });
			if (!compact && team.Members.Count > 0) s.Children.Add(Note("Flying: " + string.Join(", ", team.Members.Select(m => m.Name)) + (team.CheckedIn ? "  ·  checked in ✓" : "")));
		}
		if (ev.Phase == IndustryPhases.Running && team?.Disqualified == null) s.Children.Add(LogForm(v, team, compact));
		else if (ev.Phase is IndustryPhases.Registration or IndustryPhases.Setup) s.Children.Add(Note("Runs are logged once the clock starts. Be in voice with your screen shared at Start."));
		else if (ev.Phase == IndustryPhases.Staging) s.Children.Add(new TextBlock { Text = "Staging: get in voice, share your screen, and be loaded in at a hangar. The clock starts soon.", Foreground = Warn, TextWrapping = TextWrapping.Wrap });
		s.Children.Add(Runs(v, ev.Runs.Where(r => r.TeamId == v.MyTeamId).OrderByDescending(r => r.Number).ToList(), staff: false, compact));
		if (!compact)
		{
			s.Children.Add(Fold.Section("industry-standings-" + ev.Id, "Standings", true, true, Standings(v)));
			if (ev.Brief != null) s.Children.Add(Fold.Section("industry-brief-" + ev.Id, "Brief & Rules", false, true, new SelectableTextBlock { Text = ev.Brief, TextWrapping = TextWrapping.Wrap, FontSize = 12.5 }));
			StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
			Button pop = new Button { Content = "Pop Out HUD ⧉" };
			ToolTip.SetTip(pop, "This event in a small window that stays on top of the game: the clock, your score and the log form.");
			string id = ev.Id;
			pop.Click += (object? _, RoutedEventArgs _) => IndustryHudWindow.Open(TopLevel.GetTopLevel(this) as Window, _desk, id);
			actions.Children.Add(pop);
			if (team != null && team.CaptainUuid == _desk.Desk?.Uuid && ev.Phase == IndustryPhases.Registration)
			{
				Button leave = new Button { Content = "Withdraw Team" };
				leave.Click += async (object? _, RoutedEventArgs _) =>
				{
					if (!Equals(leave.Tag, "sure")) { leave.Tag = "sure"; leave.Content = "Really withdraw?"; return; }
					await Ask(new EventRequest { Action = EventRequest.IndustryLeave, EventId = id });
				};
				actions.Children.Add(leave);
			}
			s.Children.Add(actions);
		}
		card.Child = s;
		return card;
	}

	private Control Header(IndustryEvent ev, bool compact)
	{
		TextBlock clock = new TextBlock { FontFamily = Mono, FontSize = compact ? 22.0 : 20.0, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center };
		(clock.Text, clock.Foreground) = Clock(ev);
		_clocks.Add((clock, ev));
		StackPanel words = new StackPanel { Spacing = 2.0 };
		words.Children.Add(new TextBlock { Text = $"{IndustryKinds.Icon(ev.Rules.Kind)} {ev.Code} · {ev.Name}", FontSize = compact ? 14.0 : 16.0, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap });
		words.Children.Add(new TextBlock { Text = $"{IndustryPhases.Label(ev.Phase)} · {IndustryKinds.Label(ev.Rules.Kind)} {IndustryFormats.Label(ev.Rules.Format)}" + (ev.Theme != null ? " · " + ev.Theme : "") + (ev.Phase is IndustryPhases.Setup or IndustryPhases.Registration or IndustryPhases.Staging ? $" · starts {ev.StartsUtc.ToLocalTime():ddd d MMM HH:mm}" : ""), Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,16,*") };
		g.Children.Add(clock);
		Grid.SetColumn(words, 2);
		g.Children.Add(words);
		return g;
	}

	private (string, IBrush) Clock(IndustryEvent ev)
	{
		DateTime now = Now;
		static string Span(TimeSpan t) => t.TotalDays >= 1 ? $"{(int)t.TotalDays}d {t.Hours}:{t.Minutes:00}:{t.Seconds:00}" : $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}";
		switch (ev.Phase)
		{
			case IndustryPhases.Running when ev.ClosesUtc is { } c:
				TimeSpan left = c - now;
				return left > TimeSpan.Zero ? (Span(left) + " left", left < TimeSpan.FromMinutes(10) ? Orange : Good) : ("0:00:00", Orange);
			case IndustryPhases.Closed: return ("CLOSED", Warn);
			case IndustryPhases.Final: return ("FINAL", Teal);
			case IndustryPhases.Staging: return ("STAGING", Warn);
			default:
				TimeSpan until = ev.StartsUtc - now;
				return until > TimeSpan.Zero ? ("T-" + Span(until), Muted) : ("SOON", Muted);
		}
	}

	private static string Score(IndustryEvent ev, IndustryStanding s) => ev.Rules.Format == IndustryFormats.Target
		? $"{s.Scu:0.#} / {ev.Rules.TargetScu:0.#} SCU" + (s.ReachedUtc != null ? " ✓" : "")
		: "Score " + IndustryScoring.Show(s.Final);

	private static string Ordinal(int n) => n + (n % 100 is 11 or 12 or 13 ? "th" : (n % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" });

	// ───────────────────────────────────────────── the log form

	private IndustryRun Form(string eventId) => _forms.TryGetValue(eventId, out var f) ? f : _forms[eventId] = new IndustryRun();

	/// <summary>The fields this event scores, what the run is worth, its screenshot, and Log Run.</summary>
	private Control LogForm(IndustryView v, IndustryTeam? team, bool compact, bool staff = false)
	{
		IndustryEvent ev = v.Event;
		IndustryRules rules = ev.Rules;
		IndustryRun f = Form(ev.Id);
		TextBlock worth = new TextBlock { FontSize = 13.0, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap };
		void Worth()
		{
			var (score, why) = IndustryScoring.Score(rules, f);
			double mult = rules.TeamMultiplier && team != null ? IndustryTables.TeamWeight(team.Size) : 1;
			if (why != null) { worth.Text = why.StartsWith("needs ", StringComparison.Ordinal) ? "Fill in " + why[6..] : "Won't count: " + why; worth.Foreground = why.StartsWith("needs ", StringComparison.Ordinal) ? Muted : Bad; return; }
			worth.Text = rules.Format == IndustryFormats.Target ? $"This run: {f.Scu:0.##} SCU toward {rules.TargetScu:0.#}"
				: $"This run: {IndustryScoring.Show(score)}" + (mult != 1 ? $"  →  {IndustryScoring.Show(score * mult)} with your ×{mult:0.0}" : "");
			worth.Foreground = Good;
		}
		WrapPanel fields = new WrapPanel();
		foreach (string field in rules.Fields()) fields.Children.Add(Field(field, f, rules, Worth));
		Worth();

		// Screenshot: the newest one Star Citizen took, or a file.
		_shots.TryGetValue(ev.Id, out string? shot);
		TextBlock shotText = new TextBlock { FontSize = 12.0, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
		Image thumb = new Image { Height = 54.0, Stretch = Stretch.Uniform, IsVisible = false };
		void ShowShot()
		{
			_shots.TryGetValue(ev.Id, out string? p);
			shotText.Text = p == null ? (rules.ScreenshotRequired ? "No screenshot yet - no screenshot, no count." : "Screenshot (optional).") : Path.GetFileName(p) + $" · {new FileInfo(p).LastWriteTime:HH:mm:ss}";
			shotText.Foreground = p == null && rules.ScreenshotRequired ? Warn : Muted;
			thumb.Source = p == null ? null : Thumb(p);
			thumb.IsVisible = thumb.Source != null;
		}
		Button latest = new Button { Content = "Use Latest Screenshot" };
		ToolTip.SetTip(latest, "The newest picture in Star Citizen's ScreenShots folder (Print Screen in the game saves one).");
		latest.Click += (object? _, RoutedEventArgs _) =>
		{
			string? p = IndustryShots.Latest();
			if (p == null) { Say("No Star Citizen screenshots found - press Print Screen in the game, or Choose File… (Co-Driver remembers the folder).", bad: true); return; }
			_shots[ev.Id] = p;
			ShowShot();
		};
		Button choose = new Button { Content = "Choose File…" };
		choose.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (await PickImage() is { } p) { _shots[ev.Id] = p; IndustryShots.Remember(Path.GetDirectoryName(p)); ShowShot(); }
		};
		ShowShot();

		ComboBox? forTeam = null;
		if (staff)
		{
			forTeam = new ComboBox { MinWidth = 180.0, PlaceholderText = "Team" };
			foreach (var t in ev.Teams) forTeam.Items.Add(t.Name);
			int at = ev.Teams.FindIndex(t => t.Id == _staffLogTeam);
			forTeam.SelectedIndex = at;
			forTeam.SelectionChanged += (object? _, SelectionChangedEventArgs _) => _staffLogTeam = forTeam.SelectedIndex >= 0 ? ev.Teams[forTeam.SelectedIndex].Id : null;
		}
		Button log = new Button { Content = "Log Run" };
		log.Classes.Add("accent");
		log.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (staff && _staffLogTeam == null) { Say("Pick the team the run is for.", bad: true); return; }
			_shots.TryGetValue(ev.Id, out string? path);
			EventReply reply = await Ask(new EventRequest { Action = EventRequest.IndustryLog, EventId = ev.Id, TeamId = staff ? _staffLogTeam : null, Run = f });
			if (!reply.Ok) return;
			string said = reply.Detail ?? "Logged.";
			if (path != null && reply.Key != null)
			{
				var (ok, message) = await Upload(reply.Key, path);
				said += ok ? " Screenshot sent ✓" : " Screenshot NOT sent: " + message + " - use Add Screenshot on the run.";
				Say(said, !ok);
			}
			// The ship and the place stay for the next run; the amounts start again.
			_forms[ev.Id] = new IndustryRun { Ship = f.Ship, Location = f.Location, Method = f.Method, Contractor = f.Contractor, Mission = f.Mission, Material = f.Material, FromSystem = f.FromSystem, ToSystem = f.ToSystem };
			_shots.Remove(ev.Id);
			_shape = "-";
			Fill();
		};

		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		buttons.Children.Add(log);
		if (forTeam != null) buttons.Children.Add(forTeam);
		buttons.Children.Add(latest);
		buttons.Children.Add(choose);
		StackPanel body = new StackPanel { Spacing = 6.0, Children = { fields, worth, buttons, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { thumb, shotText } } } };
		return compact ? body : Fold.Section("industry-log-" + (staff ? "staff" : "team"), staff ? "Log a Run for a Team" : "Log a Run", true, false, body);
	}

	/// <summary>One labelled input for a run field.</summary>
	private Control Field(string field, IndustryRun f, IndustryRules rules, Action changed)
	{
		Control input;
		string label;
		ComboBox Pick(IEnumerable<IndustryFactor> table, string? now, Action<string?> set, bool mult = true)
		{
			var list = table.ToList();
			ComboBox c = new ComboBox { MinWidth = 150.0 };
			foreach (var x in list) c.Items.Add(x.Name + (mult ? $"  ×{x.Weight:0.0#}" : ""));
			c.SelectedIndex = list.FindIndex(x => string.Equals(x.Name, now, StringComparison.OrdinalIgnoreCase));
			c.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { set(c.SelectedIndex >= 0 ? list[c.SelectedIndex].Name : null); changed(); };
			return c;
		}
		ComboBox Words(IEnumerable<string> items, string? now, Action<string?> set)
		{
			var list = items.ToList();
			ComboBox c = new ComboBox { MinWidth = 150.0 };
			foreach (var x in list) c.Items.Add(x);
			c.SelectedIndex = list.FindIndex(x => string.Equals(x, now, StringComparison.OrdinalIgnoreCase));
			c.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { set(c.SelectedIndex >= 0 ? list[c.SelectedIndex] : null); changed(); };
			return c;
		}
		AutoCompleteBox Suggest(IEnumerable<string> items, string? now, Action<string?> set, double width = 170.0)
		{
			AutoCompleteBox a = new AutoCompleteBox { ItemsSource = items.ToList(), Text = now ?? "", MinWidth = width, FilterMode = AutoCompleteFilterMode.ContainsOrdinal, MinimumPrefixLength = 0 };
			a.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) => { if (e.Property == AutoCompleteBox.TextProperty) { set(string.IsNullOrWhiteSpace(a.Text) ? null : a.Text.Trim()); changed(); } };
			return a;
		}
		TextBox Text(string? now, Action<string?> set, string hint, double width = 170.0)
		{
			TextBox t = new TextBox { Text = now ?? "", Watermark = hint, MinWidth = width };
			t.TextChanged += (object? _, TextChangedEventArgs _) => { set(string.IsNullOrWhiteSpace(t.Text) ? null : t.Text.Trim()); changed(); };
			return t;
		}
		TextBox Number(double now, Action<double> set, string hint, double width = 110.0)
		{
			TextBox t = new TextBox { Text = now > 0 ? now.ToString("0.###", Inv) : "", Watermark = hint, MinWidth = width };
			t.TextChanged += (object? _, TextChangedEventArgs _) =>
			{
				string s = (t.Text ?? "").Replace(",", "").Replace(" ", "").Trim().ToLowerInvariant();
				double k = s.EndsWith("m") ? 1_000_000 : s.EndsWith("k") ? 1000 : 1;
				set(double.TryParse(s.TrimEnd('m', 'k'), NumberStyles.Float, Inv, out double v) ? v * k : 0);
				changed();
			};
			return t;
		}
		switch (field)
		{
			case "ship": label = "Ship"; input = rules.Ships.Count > 0 ? (Control)Words(rules.Ships, f.Ship, x => f.Ship = x) : Suggest(rules.Kind == IndustryKinds.Salvage ? IndustryTables.SalvageShips : rules.Kind == IndustryKinds.Mining ? new[] { "Prospector", "MOLE", "Arrastra", "Orion", "Golem", "ROC", "Multitool" } : new[] { "C2 Hercules", "Caterpillar", "Hull A", "Hull C", "Freelancer MAX", "Constellation Taurus", "Starlight", "Zeus CL", "RAFT" }, f.Ship, x => f.Ship = x); break;
			case "material": label = "Collected"; input = Words(rules.Format == IndustryFormats.Sprint ? IndustryTables.Materials : IndustryTables.Materials.Take(2), f.Material, x => f.Material = x); break;
			case "mission": label = "Mission"; input = Words(IndustryTables.SalvageMissions, f.Mission, x => f.Mission = x); break;
			case "wreck": label = "Wreck Size"; input = Pick(IndustryTables.WreckSizes, f.Wreck, x => f.Wreck = x); break;
			case "type": label = "Salvage Type"; input = Pick(IndustryTables.SalvageTypes, f.SalvageType, x => f.SalvageType = x); break;
			case "contract": label = "Contract"; input = Text(f.Contract, x => f.Contract = x, "contract name", 220.0); break;
			case "contractor": label = "Contractor"; input = Words(IndustryTables.Contractors, f.Contractor, x => f.Contractor = x); break;
			case "rank": label = "Rank"; input = Pick(IndustryTables.Ranks, f.Rank, x => f.Rank = x); break;
			case "distance": label = "Distance"; input = Pick(IndustryTables.Distances, f.Distance, x => f.Distance = x); break;
			case "size": label = "Size"; input = Pick(IndustryTables.CargoSizes, f.Size, x => f.Size = x); break;
			case "from": label = "From"; input = Text(f.From, x => f.From = x, "pickup"); break;
			case "to": label = "To"; input = Text(f.To, x => f.To = x, "drop-off"); break;
			case "from-system": label = "From System"; input = Words(IndustryTables.Systems, f.FromSystem, x => f.FromSystem = x); break;
			case "to-system": label = "To System"; input = Words(IndustryTables.Systems, f.ToSystem, x => f.ToSystem = x); break;
			case "method": label = "Method"; input = Pick(IndustryTables.Methods, f.Method, x => f.Method = x, mult: rules.Format == IndustryFormats.Series); break;
			case "ore": label = "Ore"; input = Suggest(IndustryTables.Ores.Select(o => o.Ore), f.Ore, x => { f.Ore = x; if (IndustryTables.TierOf(x) is { } tier) f.Tier = tier; }); break;
			case "tier": label = "Ore Tier"; input = Pick(IndustryTables.OreTiers, f.Tier, x => f.Tier = x); break;
			case "quality": label = "Quality (0-1000)"; input = Number(f.Quality ?? 0, x => f.Quality = x > 0 ? (int)Math.Round(x) : null, "e.g. 870"); break;
			case "scu": label = "SCU"; input = Number(f.Scu, x => f.Scu = x, "e.g. 42.5"); break;
			case "value": label = rules.Kind == IndustryKinds.Cargo ? "Payout (aUEC)" : "Sale Value (aUEC)"; input = Number(f.ValueAuec, x => f.ValueAuec = (long)Math.Round(x), "e.g. 315k", 140.0); break;
			case "location": label = "Location"; input = Text(f.Location, x => f.Location = x, rules.Kind == IndustryKinds.Mining ? "planet / moon / belt" : "system · location"); break;
			default: label = field; input = new TextBlock(); break;
		}
		return new StackPanel { Spacing = 2.0, Margin = new Thickness(0, 0, 10, 6), Children = { new TextBlock { Text = label, FontSize = 11.0, Foreground = Muted }, input } };
	}

	// ───────────────────────────────────────────── runs and standings

	/// <summary>Runs, newest first: buttons first (left), then the run.</summary>
	private Control Runs(IndustryView v, List<IndustryRun> runs, bool staff, bool compact)
	{
		IndustryEvent ev = v.Event;
		StackPanel list = new StackPanel { Spacing = 3.0 };
		if (runs.Count == 0) list.Children.Add(Note(staff ? "Nothing to show." : "No runs logged yet."));
		foreach (IndustryRun r in runs.Take(compact ? 5 : 200))
		{
			string teamName = ev.Teams.FirstOrDefault(t => t.Id == r.TeamId)?.Name ?? "?";
			List<Control> buttons = new List<Control>();
			string runId = r.Id;
			if (staff)
			{
				if (r.State != IndustryRunStates.Accepted) buttons.Add(Small("✓ Accept", async () => await Ask(new EventRequest { Action = EventRequest.IndustryReview, EventId = ev.Id, RunId = runId, On = true })));
				if (r.State != IndustryRunStates.Rejected)
				{
					TextBox why = new TextBox { Watermark = "reason", Width = 150.0, FontSize = 11.0, MinHeight = 22.0, Padding = new Thickness(6.0, 1.0) };
					buttons.Add(Small("✗ Reject", async () => await Ask(new EventRequest { Action = EventRequest.IndustryReview, EventId = ev.Id, RunId = runId, On = false, Note = why.Text })));
					buttons.Add(why);
				}
				else buttons.Add(Small("Undo", async () => await Ask(new EventRequest { Action = EventRequest.IndustryReview, EventId = ev.Id, RunId = runId, Mode = "pending" })));
			}
			if (r.Shot) buttons.Add(Small("View Shot", async () => await ViewShot(ev.Id, runId, $"{ev.Code} · {teamName} · run #{r.Number}")));
			else if (ev.Phase is IndustryPhases.Running or IndustryPhases.Closed || staff)
				buttons.Add(Small("Add Screenshot", async () => await AddShot(ev.Id, runId)));
			if ((staff && ev.Phase != IndustryPhases.Final) || (!staff && r.State == IndustryRunStates.Pending && ev.Phase == IndustryPhases.Running))
			{
				Button del = new Button { Content = "Del", FontSize = 11.0, Padding = new Thickness(6.0, 1.0) };
				del.Click += async (object? _, RoutedEventArgs _) =>
				{
					if (!Equals(del.Tag, "sure")) { del.Tag = "sure"; del.Content = "Sure?"; return; }
					await Ask(new EventRequest { Action = EventRequest.IndustryDeleteRun, EventId = ev.Id, RunId = runId });
				};
				buttons.Add(del);
			}
			(string state, IBrush brush) = r.State switch
			{
				IndustryRunStates.Accepted => ("✓ accepted", Good),
				IndustryRunStates.Rejected => ("✗ rejected" + (r.Reason != null ? ": " + r.Reason : ""), Bad),
				_ when r.NotCounted != null => ("won't count: " + r.NotCounted, Bad),
				_ when !r.Shot && ev.Rules.ScreenshotRequired => ("⏳ needs its screenshot", Warn),
				_ => ("⏳ waiting for review", Muted)
			};
			StackPanel words = new StackPanel { Spacing = 1.0, Margin = new Thickness(6, 2, 0, 0) };
			words.Children.Add(new TextBlock
			{
				Text = $"#{r.Number}" + (staff ? " · " + teamName : "") + " · " + r.Summary(ev.Rules.Kind) + (r.Ship != null ? " · " + r.Ship : "") + $" · {IndustryScoring.Show(r.Score)}",
				FontSize = 12.5, TextWrapping = TextWrapping.Wrap
			});
			words.Children.Add(new TextBlock { Text = $"{r.LoggedUtc.ToLocalTime():HH:mm:ss} by {r.ByName} · {state}", FontSize = 11.0, Foreground = brush, TextWrapping = TextWrapping.Wrap });
			list.Children.Add(SettingRow.Make(words, null, buttons.ToArray()));
		}
		if (compact) return list;
		return Fold.Section("industry-runs-" + (staff ? "staff" : "team"), staff ? "Runs" : $"Our Runs ({runs.Count})", true, true, list);
	}

	private Control Standings(IndustryView v)
	{
		IndustryEvent ev = v.Event;
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("40,*,70,60,110,80") };
		int row = 0;
		void Cell(string text, int col, IBrush? brush = null, bool bold = false, HorizontalAlignment align = HorizontalAlignment.Left)
		{
			TextBlock t = new TextBlock { Text = text, FontSize = 12.5, Foreground = brush ?? UiTheme.Brush(0xFFE6E4DEu), FontWeight = bold ? FontWeight.Bold : FontWeight.Normal, HorizontalAlignment = align, Margin = new Thickness(0, 2), TextTrimming = TextTrimming.CharacterEllipsis };
			Grid.SetRow(t, row);
			Grid.SetColumn(t, col);
			g.Children.Add(t);
		}
		g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		Cell("#", 0, Muted); Cell("Team", 1, Muted); Cell("Size", 2, Muted); Cell("Runs", 3, Muted, align: HorizontalAlignment.Right);
		Cell(ev.Rules.Format == IndustryFormats.Target ? "SCU" : "Score", 4, Muted, align: HorizontalAlignment.Right); Cell("Points", 5, Muted, align: HorizontalAlignment.Right);
		foreach (var s in v.Standings.Take(30))
		{
			row++;
			g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			bool me = s.TeamId == v.MyTeamId;
			IBrush? b = s.Disqualified != null ? Bad : me ? Orange : null;
			Cell(s.Disqualified != null ? "DQ" : s.Place.ToString(Inv), 0, b, me);
			Cell(s.Team, 1, b, me);
			Cell(IndustryTables.TeamSize(s.Size), 2, b);
			Cell(s.Runs + (s.Waiting > 0 ? $" ({s.Waiting}⏳)" : ""), 3, b, align: HorizontalAlignment.Right);
			Cell(ev.Rules.Format == IndustryFormats.Target ? $"{s.Scu:0.#}" + (s.ReachedUtc != null ? " ✓" : "") : IndustryScoring.Show(s.Final), 4, b, me, HorizontalAlignment.Right);
			Cell(s.Points.ToString("0.##", Inv), 5, b, me, HorizontalAlignment.Right);
		}
		if (v.Standings.Count == 0) return Note("No teams yet.");
		return g;
	}

	// ───────────────────────────────────────────── staff (Race Control ▸ Industry)

	private void FillStaff(EventDeskState d)
	{
		if (!d.IsCoordinator) { _body.Children.Add(Note("Industry events are run by event staff: unlock Race Control with a coordinator key.")); return; }
		var views = Views();
		if (_selected != null && views.All(v => v.Event.Id != _selected)) _selected = null;
		// The first time, open the event that's live (or the only one).
		if (!_autoOpened && _draft == null && views.Count > 0)
		{
			_autoOpened = true;
			_selected = (views.FirstOrDefault(v => v.Event.Phase == IndustryPhases.Running) ?? (views.Count == 1 ? views[0] : null))?.Event.Id;
		}
		// The list: one line per event, buttons first.
		Border listCard = RouteBarLook.Panel();
		StackPanel list = new StackPanel { Spacing = 4.0 };
		Button make = new Button { Content = "New Industry Event" };
		make.Classes.Add("accent");
		make.Click += (object? _, RoutedEventArgs _) => { _draft = FromPreset(IndustryPresets.All[0]); _draftPreset = IndustryPresets.All[0].Id; _selected = null; _shape = "-"; Fill(); };
		list.Children.Add(new TextBlock { Text = "Industry Events", Classes = { "section" } });
		list.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { make } });
		foreach (var v in views)
		{
			IndustryEvent ev = v.Event;
			Button open = new Button { Content = ev.Id == _selected ? "Open ▾" : "Open", FontSize = 12.0, Padding = new Thickness(8, 2) };
			string id = ev.Id;
			open.Click += (object? _, RoutedEventArgs _) => { _selected = _selected == id ? null : id; _draft = null; _shape = "-"; Fill(); };
			TextBlock clock = new TextBlock { FontFamily = Mono, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center };
			(clock.Text, clock.Foreground) = Clock(ev);
			_clocks.Add((clock, ev));
			int waiting = ev.Runs.Count(r => r.State == IndustryRunStates.Pending);
			StackPanel words = SettingRow.Words($"{IndustryKinds.Icon(ev.Rules.Kind)} {ev.Code} · {ev.Name}", $"{IndustryPhases.Label(ev.Phase)} · {ev.Teams.Count} teams · {ev.Runs.Count} runs" + (waiting > 0 ? $" · {waiting} to review" : "") + $" · {ev.StartsUtc.ToLocalTime():ddd d MMM HH:mm} · by {ev.CoordinatorName}");
			list.Children.Add(SettingRow.Make(words, null, open, clock));
		}
		if (views.Count == 0) list.Children.Add(Note("No Industry events yet. Make one from a preset: the Sprint Series (3 h) or the Industry Series (Freight Frenzy, Mining Mayhem, Salvage Scramble)."));
		listCard.Child = list;
		_body.Children.Add(listCard);
		if (_draft != null) _body.Children.Add(Editor());
		if (views.FirstOrDefault(v => v.Event.Id == _selected) is { } sel) foreach (Control c in StaffEvent(sel)) _body.Children.Add(c);
	}

	/// <summary>A new event from a preset, on the next Saturday at 17:00 UTC (12:00 PM EST), the series' usual start.</summary>
	private static IndustryEvent FromPreset(IndustryPresets.Preset p)
	{
		DateTime today = DateTime.UtcNow.Date;
		int days = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
		if (days == 0) days = 7;
		return new IndustryEvent
		{
			Code = p.Code, Name = p.Name, Theme = p.Theme, Brief = p.Brief, Prize = p.Prize.Length > 0 ? p.Prize : null, Hours = p.Hours,
			StartsUtc = DateTime.SpecifyKind(today.AddDays(days).AddHours(17), DateTimeKind.Utc), StagingMinutes = 30, Rules = p.Rules()
		};
	}

	/// <summary>Making or changing an event: preset, code, name, theme, start, length, prize, brief, and the scoring switches.</summary>
	private Control Editor()
	{
		IndustryEvent e = _draft!;
		bool isNew = string.IsNullOrEmpty(e.Id);
		Border card = RouteBarLook.Panel(Orange);
		StackPanel s = new StackPanel { Spacing = 8.0 };
		s.Children.Add(new TextBlock { Text = isNew ? "New Industry Event" : "Edit " + e.Code, Classes = { "section" } });
		if (isNew)
		{
			ComboBox preset = new ComboBox { MinWidth = 300.0 };
			foreach (var p in IndustryPresets.All) preset.Items.Add(p.Label);
			preset.SelectedIndex = Math.Max(0, Array.FindIndex(IndustryPresets.All, p => p.Id == _draftPreset));
			preset.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
			{
				if (preset.SelectedIndex < 0) return;
				var p = IndustryPresets.All[preset.SelectedIndex];
				_draft = FromPreset(p);
				_draftPreset = p.Id;
				_shape = "-";
				Dispatcher.UIThread.Post(Fill);
			};
			s.Children.Add(Row("Preset", preset, "Fills in the scoring, length and brief from the Industry Series plans. Change anything below."));
		}
		TextBox Box(string? text, Action<string> set, double width = 260.0, string hint = "")
		{
			TextBox t = new TextBox { Text = text ?? "", Width = width, Watermark = hint };
			t.TextChanged += (object? _, TextChangedEventArgs _) => set(t.Text ?? "");
			return t;
		}
		s.Children.Add(Row("Code", Box(e.Code, x => e.Code = x, 160.0, "SS_001"), "Shown on every log, e.g. SS_001, FF_SPRINT_01."));
		s.Children.Add(Row("Name", Box(e.Name, x => e.Name = x), null));
		s.Children.Add(Row("Theme", Box(e.Theme, x => e.Theme = x.Length > 0 ? x : null, 300.0), "One line: the objective or the theme."));
		s.Children.Add(Row("Starts", Box(e.StartsUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm", Inv), x =>
		{
			if (DateTime.TryParseExact(x.Trim(), "yyyy-MM-dd HH:mm", Inv, DateTimeStyles.AssumeLocal, out DateTime at)) e.StartsUtc = at.ToUniversalTime();
		}, 160.0, "yyyy-MM-dd HH:mm"), "Your local time. The clock itself starts when you press Start Clock."));
		s.Children.Add(Row("Hours", Box(e.Hours.ToString("0.##", Inv), x => { if (double.TryParse(x, NumberStyles.Float, Inv, out double h)) e.Hours = h; }, 80.0), "3 for a sprint, 24 for a series event, 48 for the finale."));
		s.Children.Add(Row("Staging", Box(e.StagingMinutes.ToString(Inv), x => { if (int.TryParse(x, out int m)) e.StagingMinutes = m; }, 80.0), "Minutes before the start (T-30)."));
		s.Children.Add(Row("Prize", Box(e.Prize, x => e.Prize = x.Length > 0 ? x : null, 300.0), null));
		s.Children.Add(Row("Series", Box(e.SeriesId, x => e.SeriesId = x.Length > 0 ? x : null, 200.0, "e.g. industry-s1"), "Groups events into a season (optional)."));
		CheckBox teamMult = new CheckBox { IsChecked = e.Rules.TeamMultiplier };
		teamMult.IsCheckedChanged += (object? _, RoutedEventArgs _) => e.Rules.TeamMultiplier = teamMult.IsChecked == true;
		s.Children.Add(SettingRow.Make(SettingRow.Words("Team Size Multiplier", "Solo ×2.0 · Duo ×1.4 · Trio ×1.0 on the team's total (sprints)."), null, teamMult));
		CheckBox shots = new CheckBox { IsChecked = e.Rules.ScreenshotRequired };
		shots.IsCheckedChanged += (object? _, RoutedEventArgs _) => e.Rules.ScreenshotRequired = shots.IsChecked == true;
		s.Children.Add(SettingRow.Make(SettingRow.Words("Screenshot Required", "No screenshot, no count. Staff can still accept a run they saw on stream."), null, shots));
		if (e.Rules.Kind == IndustryKinds.Mining)
		{
			CheckBox quality = new CheckBox { IsChecked = e.Rules.QualityMultiplier };
			quality.IsCheckedChanged += (object? _, RoutedEventArgs _) => e.Rules.QualityMultiplier = quality.IsChecked == true;
			s.Children.Add(SettingRow.Make(SettingRow.Words("Quality Multiplier", "Deposit quality 0-1000: ×0.8 up to ×2.5 (Purity Challenge)."), null, quality));
		}
		if (e.Rules.Format == IndustryFormats.Target)
			s.Children.Add(Row("Target SCU", Box(e.Rules.TargetScu.ToString("0.#", Inv), x => { if (double.TryParse(x, NumberStyles.Float, Inv, out double t)) e.Rules.TargetScu = t; }, 100.0), "First team to log this many SCU wins."));
		s.Children.Add(Note("Scoring: " + e.Rules.Formula()
			+ (e.Rules.Ships.Count > 0 ? " · Ships: " + string.Join(", ", e.Rules.Ships) : "")
			+ (e.Rules.Require.Count > 0 ? " · Only: " + (e.Rules.RequireText ?? "see rules") : "")
			+ string.Concat(e.Rules.Bonuses.Select(b => $" · {b.Label} +{b.Add * 100:0}%"))));
		// Where teams' panels may be while the event stages and runs (v1.4.3); goes with the event key to every team.
		PanelRulesEditor panelRules = new PanelRulesEditor(e.PanelRules, null, EventModes.Full, true);
		panelRules.Changed += () => e.PanelRules = panelRules.Rules is { Count: > 0 } r ? r : null;
		s.Children.Add(Fold.Section("industry-panel-rules", "Panels Teams May Use", false, false,
			Note("Allowed Anywhere: on the game, in the app or in a window. In the App Only: never drawn over the game. Not Allowed: off everywhere. Applies to every registered team from Staging until the event closes."),
			panelRules));
		TextBox brief = new TextBox { Text = e.Brief ?? "", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 90.0, MaxLength = 3000, Watermark = "The brief and rules teams see in the panel" };
		brief.TextChanged += (object? _, TextChangedEventArgs _) => e.Brief = brief.Text;
		s.Children.Add(new TextBlock { Text = "Brief", FontSize = 11.0, Foreground = Muted });
		s.Children.Add(brief);
		Button save = new Button { Content = isNew ? "Make Event" : "Save" };
		save.Classes.Add("accent");
		save.Click += async (object? _, RoutedEventArgs _) =>
		{
			var reply = await Ask(new EventRequest { Action = EventRequest.IndustrySave, EventId = isNew ? null : e.Id, Industry = e });
			if (reply.Ok) { _draft = null; _selected = reply.EventId ?? _selected; _shape = "-"; Fill(); }
		};
		Button cancel = new Button { Content = "Cancel" };
		cancel.Click += (object? _, RoutedEventArgs _) => { _draft = null; _shape = "-"; Fill(); };
		s.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { save, cancel } });
		card.Child = s;
		return card;
	}

	private static Control Row(string label, Control input, string? note)
	{
		StackPanel words = new StackPanel { Spacing = 1.0, Margin = new Thickness(8, 4, 0, 0) };
		words.Children.Add(new TextBlock { Text = label, FontWeight = FontWeight.SemiBold });
		if (note != null) words.Children.Add(new TextBlock { Text = note, FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
		return SettingRow.Make(words, null, input);
	}

	/// <summary>The open event for staff: its steps, key, teams, review, log for a team, standings.</summary>
	private IEnumerable<Control> StaffEvent(IndustryView v)
	{
		IndustryEvent ev = v.Event;
		string id = ev.Id;
		Border head = RouteBarLook.Panel(ev.Phase == IndustryPhases.Running ? Orange : null);
		StackPanel h = new StackPanel { Spacing = 8.0 };
		h.Children.Add(Header(ev, compact: false));
		h.Children.Add(Note(ev.Rules.Formula() + (ev.Prize != null ? " · Prize: " + ev.Prize : "")));
		// The next step first, then the rest.
		StackPanel steps = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		void Step(string text, string to, bool accent = false, string? tip = null)
		{
			Button b = new Button { Content = text };
			if (accent) b.Classes.Add("accent");
			if (tip != null) ToolTip.SetTip(b, tip);
			b.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (to is "close" or "final" && !Equals(b.Tag, "sure")) { b.Tag = "sure"; b.Content = "Really " + text.ToLowerInvariant() + "?"; return; }
				await Ask(new EventRequest { Action = EventRequest.IndustryPhase, EventId = id, Status = to });
			};
			steps.Children.Add(b);
		}
		switch (ev.Phase)
		{
			case IndustryPhases.Setup: Step("Open Registration", "registration", true, "Teams can register with the key."); break;
			case IndustryPhases.Registration: Step("Staging (T-30)", "staging", true, "Closes sign-ups; teams are told to get in voice and share screens."); Step("Back to Setup", "setup"); break;
			case IndustryPhases.Staging: Step("Start Clock", "start", true, $"Starts the {ev.Hours:0.#}-hour clock for everyone."); Step("Reopen Registration", "registration"); break;
			case IndustryPhases.Running: Step("Close Now", "close", false, "Stops logging before the clock runs out (it closes by itself at the end)."); break;
			case IndustryPhases.Closed: Step("Publish Final Results", "final", true, "Locks the results."); Step("Reopen", "reopen", false, "Back to running, if it closed by mistake."); break;
		}
		Button edit = new Button { Content = "Edit" };
		edit.IsEnabled = ev.Phase != IndustryPhases.Final;
		edit.Click += (object? _, RoutedEventArgs _) =>
		{
			_draft = JsonSerializer.Deserialize<IndustryEvent>(JsonSerializer.Serialize(ev, PartyJson.Options), PartyJson.Options);
			_shape = "-";
			Fill();
		};
		steps.Children.Add(edit);
		if (ev.Phase is not (IndustryPhases.Running or IndustryPhases.Closed))
		{
			Button delete = new Button { Content = "Delete" };
			delete.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (!Equals(delete.Tag, "sure")) { delete.Tag = "sure"; delete.Content = "Really delete?"; return; }
				await Ask(new EventRequest { Action = EventRequest.IndustryDelete, EventId = id });
			};
			steps.Children.Add(delete);
		}
		h.Children.Add(steps);
		string shownKey = IndustryEvent.ShowKey(ev.Key);
		Button copy = new Button { Content = "Copy Key" };
		copy.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (TopLevel.GetTopLevel(this)?.Clipboard is { } clip) { await clip.SetTextAsync(shownKey); Say("Key copied: " + shownKey); }
		};
		h.Children.Add(SettingRow.Make(new TextBlock { Text = shownKey, FontFamily = Mono, FontSize = 16.0, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 4, 0, 0) }, null, copy));
		h.Children.Add(Note("Teams register with this key in the app (Race ▸ Race ▸ Register for New Event) while registration is open."));
		head.Child = h;
		yield return head;

		// Teams.
		Border teamsCard = RouteBarLook.Panel();
		StackPanel teams = new StackPanel { Spacing = 4.0 };
		teams.Children.Add(new TextBlock { Text = $"Teams ({ev.Teams.Count})", Classes = { "section" } });
		foreach (var t in ev.Teams.OrderBy(t => t.RegisteredUtc))
		{
			string teamId = t.Id;
			List<Control> buttons = new List<Control>();
			buttons.Add(Small(t.CheckedIn ? "✓ In" : "Check In", async () => await Ask(new EventRequest { Action = EventRequest.IndustryTeam, EventId = id, TeamId = teamId, Mode = "checkin", On = !t.CheckedIn })));
			if (t.Disqualified == null)
			{
				TextBox why = new TextBox { Watermark = "reason", Width = 140.0, FontSize = 11.0, MinHeight = 22.0, Padding = new Thickness(6.0, 1.0) };
				buttons.Add(Small("DQ", async () => await Ask(new EventRequest { Action = EventRequest.IndustryTeam, EventId = id, TeamId = teamId, On = true, Note = why.Text })));
				buttons.Add(why);
			}
			else buttons.Add(Small("Reinstate", async () => await Ask(new EventRequest { Action = EventRequest.IndustryTeam, EventId = id, TeamId = teamId, On = false })));
			Button remove = new Button { Content = "Remove", FontSize = 11.0, Padding = new Thickness(6.0, 1.0) };
			remove.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (!Equals(remove.Tag, "sure")) { remove.Tag = "sure"; remove.Content = "Sure?"; return; }
				await Ask(new EventRequest { Action = EventRequest.IndustryTeam, EventId = id, TeamId = teamId, Mode = "remove" });
			};
			buttons.Add(remove);
			string members = t.ByStaff ? "added by staff - log its runs below" : string.Join(", ", t.Members.Select(m => m.Name));
			StackPanel words = SettingRow.Words(t.Name + " · " + IndustryTables.TeamSize(t.Size) + (t.Disqualified != null ? " · DQ: " + t.Disqualified : ""), members);
			if (t.Disqualified != null) ((TextBlock)words.Children[0]).Foreground = Bad;
			teams.Children.Add(SettingRow.Make(words, null, buttons.ToArray()));
		}
		TextBox newName = new TextBox { Watermark = "team or pilot name", Width = 200.0 };
		ComboBox newSize = new ComboBox { Items = { "Solo", "Duo", "Trio" }, SelectedIndex = 0 };
		Button add = Small("Add Team", async () =>
		{
			var reply = await Ask(new EventRequest { Action = EventRequest.IndustryAddTeam, EventId = id, Name = newName.Text, Count = newSize.SelectedIndex + 1 });
			if (reply.Ok) newName.Text = "";
		});
		teams.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Margin = new Thickness(0, 6, 0, 0), Children = { add, newName, newSize, new TextBlock { Text = "for pilots without Co-Driver", Foreground = Muted, FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center } } });
		teamsCard.Child = teams;
		yield return Fold.Card("industry-staff-teams", teamsCard);

		// Review.
		Border reviewCard = RouteBarLook.Panel();
		StackPanel review = new StackPanel { Spacing = 6.0 };
		int waiting = ev.Runs.Count(r => r.State == IndustryRunStates.Pending);
		review.Children.Add(new TextBlock { Text = $"Review Runs ({waiting} waiting)", Classes = { "section" } });
		ComboBox filter = new ComboBox { Items = { "Waiting for review", "All runs", "Rejected" }, SelectedIndex = _reviewFilter switch { "all" => 1, "rejected" => 2, _ => 0 } };
		filter.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { _reviewFilter = filter.SelectedIndex switch { 1 => "all", 2 => "rejected", _ => "waiting" }; _shape = "-"; Dispatcher.UIThread.Post(Fill); };
		review.Children.Add(filter);
		var shown = ev.Runs.Where(r => _reviewFilter switch { "all" => true, "rejected" => r.State == IndustryRunStates.Rejected, _ => r.State == IndustryRunStates.Pending })
			.OrderByDescending(r => r.LoggedUtc).ToList();
		review.Children.Add(Runs(v, shown, staff: true, compact: true));
		if (shown.Count > 5) review.Children.Add(Note($"…and {shown.Count - 5} more. Accepting or rejecting moves the next ones up."));
		reviewCard.Child = review;
		yield return Fold.Card("industry-staff-review", reviewCard);

		if (ev.Phase is IndustryPhases.Running or IndustryPhases.Closed && ev.Teams.Count > 0)
		{
			Border logCard = RouteBarLook.Panel();
			logCard.Child = new StackPanel { Spacing = 6.0, Children = { LogForm(v, ev.Teams.FirstOrDefault(t => t.Id == _staffLogTeam), compact: false, staff: true) } };
			yield return logCard;
		}

		Border standCard = RouteBarLook.Panel();
		standCard.Child = new StackPanel { Spacing = 6.0, Children = { new TextBlock { Text = "Standings", Classes = { "section" } }, Standings(v) } };
		yield return Fold.Card("industry-staff-standings", standCard);
	}

	// ───────────────────────────────────────────── screenshots

	private async Task<(bool, string)> Upload(string token, string path)
	{
		byte[] bytes;
		try { bytes = await File.ReadAllBytesAsync(path); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return (false, ex.Message); }
		if (bytes.Length > 12 * 1024 * 1024) return (false, "it's over 12 MB - save screenshots as JPEG");
		return await _desk.PostAsync("/api/industry-shot/" + token, bytes);
	}

	private async Task AddShot(string eventId, string runId)
	{
		string? path = IndustryShots.Latest();
		string? picked = await PickImage(path != null ? Path.GetDirectoryName(path) : null);
		if (picked == null) return;
		IndustryShots.Remember(Path.GetDirectoryName(picked));
		EventReply reply = await Ask(new EventRequest { Action = EventRequest.IndustryShot, EventId = eventId, RunId = runId, Mode = "upload" });
		if (!reply.Ok || reply.Key == null) return;
		var (ok, message) = await Upload(reply.Key, picked);
		Say(ok ? "Screenshot sent ✓" : "Screenshot not sent: " + message, !ok);
	}

	private async Task ViewShot(string eventId, string runId, string title)
	{
		EventReply reply = await Ask(new EventRequest { Action = EventRequest.IndustryShot, EventId = eventId, RunId = runId, Mode = "view" });
		if (!reply.Ok || reply.Key == null) return;
		byte[]? bytes = await _desk.GetAsync("/api/industry-shot/" + reply.Key);
		if (bytes == null) { Say("Couldn't fetch the screenshot.", bad: true); return; }
		Bitmap bitmap;
		try { bitmap = new Bitmap(new MemoryStream(bytes)); }
		catch (Exception ex) when (ex is ArgumentException or NotSupportedException or InvalidOperationException) { Say("That screenshot can't be shown: " + ex.Message, bad: true); return; }
		Window w = new Window { Title = title, Width = 1280, Height = 760, Content = new Image { Source = bitmap, Stretch = Stretch.Uniform } };
		if (TopLevel.GetTopLevel(this) is Window owner) w.Show(owner); else w.Show();
	}

	private async Task<string?> PickImage(string? folder = null)
	{
		if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return null;
		IStorageFolder? start = null;
		string? dir = folder ?? IndustryShots.Folder();
		if (dir != null) start = await storage.TryGetFolderFromPathAsync(dir);
		var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "The run's screenshot",
			AllowMultiple = false,
			SuggestedStartLocation = start,
			FileTypeFilter = new[] { new FilePickerFileType("Screenshots") { Patterns = new[] { "*.jpg", "*.jpeg", "*.png" } } }
		});
		return files.Count > 0 ? files[0].TryGetLocalPath() : null;
	}

	private static Bitmap? Thumb(string path)
	{
		try { using var s = File.OpenRead(path); return Bitmap.DecodeToHeight(s, 108); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or InvalidOperationException) { return null; }
	}

	// ───────────────────────────────────────────── bits

	private static TextBlock Note(string text) => new TextBlock { Text = text, Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap };

	private static Button Small(string text, Func<Task> click)
	{
		Button b = new Button { Content = text, FontSize = 11.0, Padding = new Thickness(6.0, 1.0) };
		b.Click += async (object? _, RoutedEventArgs _) => await click();
		return b;
	}
}

/// <summary>Where Star Citizen keeps its screenshots, and the newest one there.</summary>
public static class IndustryShots
{
	private static string MemoryFile => Path.Combine(Uplink.Contracts.UserData.Folder, "screenshots-folder.txt");

	/// <summary>The folder: the one the racer last picked from, else the usual install places (LIVE, then PTU).</summary>
	public static string? Folder()
	{
		try { if (File.Exists(MemoryFile) && File.ReadAllText(MemoryFile).Trim() is { Length: > 0 } saved && Directory.Exists(saved)) return saved; }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		var roots = new List<string>();
		string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		if (pf.Length > 0) roots.Add(Path.Combine(pf, "Roberts Space Industries", "StarCitizen"));
		foreach (char d in "CDEFGH") { roots.Add($"{d}:\\Roberts Space Industries\\StarCitizen"); roots.Add($"{d}:\\StarCitizen"); roots.Add($"{d}:\\Games\\Roberts Space Industries\\StarCitizen"); }
		foreach (string root in roots)
			foreach (string channel in new[] { "LIVE", "PTU", "EPTU", "HOTFIX" })
			{
				string p = Path.Combine(root, channel, "ScreenShots");
				try { if (Directory.Exists(p)) return p; }
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
			}
		return null;
	}

	public static void Remember(string? folder)
	{
		if (string.IsNullOrEmpty(folder)) return;
		try { File.WriteAllText(MemoryFile, folder); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>The newest .jpg / .png in the screenshots folder (taken in the last 12 hours), or null.</summary>
	public static string? Latest()
	{
		string? dir = Folder();
		if (dir == null) return null;
		try
		{
			return new DirectoryInfo(dir).EnumerateFiles()
				.Where(f => f.Extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || f.Extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) || f.Extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
				.Where(f => DateTime.Now - f.LastWriteTime < TimeSpan.FromHours(12))
				.OrderByDescending(f => f.LastWriteTimeUtc).FirstOrDefault()?.FullName;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
	}
}

/// <summary>The Industry HUD: one event's panel in a small window that stays on top of the game.</summary>
public sealed class IndustryHudWindow : Window
{
	private static readonly Dictionary<string, IndustryHudWindow> Open1 = new();

	private IndustryHudWindow(IEventDeskSource desk, string eventId)
	{
		Title = "Industry HUD · Co-Driver";
		Width = 560;
		Height = 620;
		Topmost = true;
		Background = UiTheme.Brush(0xF2071012u);
		CheckBox top = new CheckBox { Content = "Keep on Top", IsChecked = true, Margin = new Thickness(10, 6, 10, 0) };
		top.IsCheckedChanged += (object? _, RoutedEventArgs _) => Topmost = top.IsChecked == true;
		DockPanel dock = new DockPanel();
		DockPanel.SetDock(top, Dock.Top);
		dock.Children.Add(top);
		dock.Children.Add(new IndustryPanel(desk, staffSide: false, hudEvent: eventId));
		Content = dock;
		Closed += (object? _, EventArgs _) => Open1.Remove(eventId);
	}

	public static void Open(Window? owner, IEventDeskSource desk, string eventId)
	{
		if (Open1.TryGetValue(eventId, out var w)) { w.Activate(); return; }
		w = new IndustryHudWindow(desk, eventId);
		Open1[eventId] = w;
		w.Show();
	}
}
