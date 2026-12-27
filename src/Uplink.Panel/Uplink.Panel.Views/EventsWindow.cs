using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Link;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// The Events window.
/// <list type="bullet">
/// <item>Drivers: link to an event with its key and the name they gave the coordinator; see their start; mark ready.</item>
/// <item>Coordinators (unlocked with a coordinator key): make an event from one of their routes - start, locked checkpoints,
/// finish - with the drivers' names; hand out the event key; watch who has linked; send the ready check; Start race; follow
/// the live board (STANDBY, countdowns, times); DNF, penalties, Finish.</item>
/// <item>Lead coordinators: hand out coordinator keys to event staff, and remove coordinators.</item>
/// </list>
/// </summary>
public sealed partial class EventDeskView : UserControl
{

	private static readonly IBrush Dim = UiTheme.Brush(0xAAE6E4DEu);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Warn = UiTheme.Brush(0xFFFFD666u);
	private static readonly IBrush Accent = UiTheme.Brush(0xFFFF8A3Du);
	private static readonly IBrush Line = UiTheme.Brush(0x28FFFFFFu);
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly IEventDeskSource _source;
	private readonly StackPanel _top = new StackPanel { Spacing = 12.0 };
	private readonly StackPanel _eventArea = new StackPanel { Spacing = 8.0 };
	private readonly StackPanel _table = new StackPanel { Spacing = 0.0 };
	private readonly StackPanel _staff = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _lower = new StackPanel { Spacing = 12.0 };
	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0 };
	private readonly DispatcherTimer _tick;
	private string _drawnShape = "";
	private string? _selectedId;
	private bool _editing;
	private bool _busy;
	private TimeSpan _serverOffset;
	private string? _madeKey;

	private readonly bool _raceControl;

	/// <summary>The selected event changed (Race Control follows it).</summary>
	public event Action<DeskEvent?>? SelectedChanged;

	public DeskEvent? SelectedEvent => Selected;

	public IEventDeskSource Source => _source;

	private readonly bool _racerOnly;

	/// <param name="racerOnly">The Race page's Event tab: only the racer's side (log in to an event, linked events, ready); coordinators use Race Control.</param>
	public EventDeskView(IEventDeskSource source, string? select = null, bool raceControl = false, bool racerOnly = false)
	{
		_source = source;
		_racerOnly = racerOnly;
		_selectedId = select;
		_raceControl = raceControl;
		StackPanel body = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0) };
		body.Children.Add(_top);
		body.Children.Add(_eventArea);
		body.Children.Add(_lower);
		body.Children.Add(_staff);
		body.Children.Add(_status);
		_scroller = new ScrollViewer { Content = body, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
		Content = _scroller;
		_tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Redraw(force: false));
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_source.Changed += OnChanged;
			_tick.Start();
			Redraw(force: true);
			if (PreviewKindPicker && _raceControl) { PreviewKindPicker = false; OpenKindPicker(); }
			_ = AutoSignInAsync();
		};
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_tick.Stop();
			_source.Changed -= OnChanged;
		};
	}

	/// <summary>Selects an event (Race Control's list).</summary>
	public void Select(string? id)
	{
		_selectedId = id;
		_editing = false;
		Redraw(force: true);
	}

	private IClipboard? Clipboard => TopLevel.GetTopLevel(this)?.Clipboard;

	private IFocusManager? FocusManager => TopLevel.GetTopLevel(this)?.FocusManager;

	private DateTime Now => DateTime.UtcNow + _serverOffset;

	private void OnChanged()
	{
		_ = AutoSignInAsync();
		if (_source.Desk is { ServerUtc: var at } && at != default)
		{
			_serverOffset = at - DateTime.UtcNow;
			if (Math.Abs(_serverOffset.TotalSeconds) < 0.5) _serverOffset = TimeSpan.Zero;
		}
		Redraw(force: false);
	}

	private DeskEvent? Selected => _source.Desk?.Events.FirstOrDefault(e => e.Id == _selectedId);

	private string? _announced = "";

	/// <summary>Rebuilds what changed. The board's rows refresh every second; the rest only when the desk changes, and not while typing.</summary>
	private void Redraw(bool force)
	{
		EventDeskState? desk = _source.Desk;
		if (_selectedId == null && desk?.Events.FirstOrDefault(e => e.Phase != EventPhases.Finished) is { } first) _selectedId = first.Id;
		if (_selectedId != _announced)
		{
			_announced = _selectedId;
			SelectedChanged?.Invoke(Selected);
		}
		if (_racerOnly)
		{
			string racerShape = Shape(desk);
			bool busy = FocusManager?.GetFocusedElement() is TextBox;
			if (force || (racerShape != _drawnShape && !busy))
			{
				_drawnShape = racerShape;
				_top.Children.Clear();
				_lower.Children.Clear();
				_eventArea.Children.Clear();
				_staff.Children.Clear();
				_lower.Children.Add(DriverSection(desk));
			}
			return;
		}
		string shape = Shape(desk);
		bool typing = FocusManager?.GetFocusedElement() is TextBox or NumericUpDown or ComboBox;
		if (force || (shape != _drawnShape && !typing))
		{
			_drawnShape = shape;
			_top.Children.Clear();
			if (desk is not { IsCoordinator: true }) _top.Children.Add(new TextBlock { Text = "Events", FontSize = 13.0, FontWeight = FontWeight.Bold, Foreground = Accent });
			if (desk is { IsCoordinator: true })
			{
				_top.Children.Add(CoordinatorList(desk));
			}
			_lower.Children.Clear();
			if (!_raceControl) _lower.Children.Add(DriverSection(desk));
			if (desk is not { IsCoordinator: true })
			{
				_lower.Children.Add(UnlockSection());
			}
			if (!_editing)
			{
				DrawEventArea();
			}
			DrawStaff(desk);
		}
		DrawTable();
	}

	private static string Shape(EventDeskState? d)
	{
		if (d == null) return "none";
		StringBuilder s = new StringBuilder();
		s.Append(d.IsCoordinator).Append(d.IsLead).Append('|');
		foreach (DeskEvent e in d.Events)
		{
			s.Append(e.SelfRegister).Append(e.RegistrationOpen).Append(e.RegistrationClosed).Append(e.Kind);
			s.Append(e.Id).Append(e.Role).Append(string.Join(",", e.Staff.Select(m => m.Uuid + m.Online))).Append(e.Name).Append(e.Key).Append(e.Phase).Append(e.Format).Append(e.GapSeconds).Append(e.CountdownSeconds).Append(e.TrackName).Append(e.Entrants.Count).Append(e.LinkedCount);
			foreach (DeskEntrant x in e.Entrants) s.Append(x.Name).Append(x.Linked).Append(x.State == "Unlinked" ? 'u' : x.State is "Finished" or "Withdrawn" or "DidNotStart" ? 'f' : 'x');
			s.Append(';');
		}
		foreach (LinkedEvent l in d.Linked) s.Append(l.EventId).Append(l.Phase).Append(l.Order).Append(l.Of).Append(l.StartUtc).Append(l.ReportUtc).Append(l.Ready).Append(l.DeckName).Append(l.RallyCards).Append(l.DriverUuid).Append(string.Join(",", l.Seats.Select(t => t.Uuid + t.Role))).Append(';');
		foreach (MyEvent m in d.Mine) s.Append(m.EventId).Append(m.Registration).Append(m.Class).Append(m.Entered).Append(';');
		foreach (RacingTeamInfo t in d.Teams) s.Append(t.Id).Append(t.IAmCaptain).Append(t.Members.Count).Append(';');
		foreach (DeskCoordinator c in d.Coordinators) s.Append(c.Uuid).Append(c.Lead).Append(c.Owner).Append(c.Online);
		s.Append(d.IsOwner).Append(d.HasOwner);
		foreach (DeskKey k in d.Keys) s.Append(k.Id).Append(k.Revoked).Append(k.UsedBy).Append(k.Expired);
		return s.ToString();
	}

	// ───────────────────────── drivers

	private Control DriverSection(EventDeskState? desk)
	{
		StackPanel box = Section(desk is { IsCoordinator: true } ? "AS A DRIVER" : "JOIN AN EVENT");
		// v1.5: Enter Event and Register for New Event come first; the events you're in follow.
		StackPanel linkedCards = new StackPanel { Spacing = 8.0, Margin = new Thickness(0.0, 12.0, 0.0, 0.0) };
		foreach (LinkedEvent l in desk?.Linked ?? new List<LinkedEvent>())
		{
			linkedCards.Children.Add(LinkedCard(l));
		}
		TextBox key = new TextBox { Width = 170.0, Watermark = "EV-… or IN-…", FontFamily = Mono };
		TextBox name = new TextBox { Width = 200.0, Watermark = "the name you registered with" };
		Button link = new Button { Content = "Enter" };
		link.Classes.Add("accent");
		link.Click += async (object? _, RoutedEventArgs _) =>
		{
			// One key box for every kind of event (v1.5): an Industry key opens the Industry join card.
			if (IsIndustryKey(key.Text)) { OpenIndustryKey(key.Text); return; }
			if (EventKeys.Normalise(key.Text) == null)
			{
				Say("That is not an event key - it looks like EV-XXXX-XXXX.", bad: true);
				return;
			}
			if (EventNames.Clean(name.Text) == null)
			{
				Say("Type the name you gave the event's coordinator when you signed up.", bad: true);
				return;
			}
			if (_source.Connected)
			{
				await Ask(new EventRequest { Action = EventRequest.Link, Key = key.Text, Name = name.Text });
				return;
			}
			if (_source.HasAccount)
			{
				Say("Uplink is not connected to the server yet - wait a moment, or check SETUP.", bad: true);
				return;
			}
			await Busy(async () =>
			{
				(bool ok, string message) = await _source.LinkWithoutAccountAsync(key.Text ?? "", name.Text ?? "");
				Say(message, !ok);
			});
		};
		StackPanel enterForm = new StackPanel { Spacing = 6.0 };
		enterForm.Children.Add(Row(Label("Event key"), key, Note("Your name"), name, link));
		enterForm.Children.Add(Note("Registered, or on race control's list? Enter with the event key and the name you registered with (or gave race control) to get ready for the start - the server checks they match, and race control sees you in."
			+ (_source.HasAccount ? "" : " No Uplink login needed: one is made for you.")));
		box.Children.Add(DriverForms(desk, enterForm));
		if (linkedCards.Children.Count > 0) box.Children.Add(linkedCards);
		return box;
	}

	/// <summary>
	/// VIDEO OF YOUR RUN: record your whole screen (the game and any Co-Driver panels). If race control asks - or the event
	/// wants it by a date - paste the link (an unlisted YouTube link is fine); staff are told and see it on your line.
	/// </summary>
	private Control VideoBox(LinkedEvent l)
	{
		StackPanel box = new StackPanel { Spacing = 4.0, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		box.Children.Add(new TextBlock { Text = "Video of Your Run", FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Accent });
		TextBox url = new TextBox { Text = l.VideoUrl ?? "", Watermark = "https://youtu.be/... (unlisted is fine)", Width = 330.0, MaxLength = 300 };
		Button send = new Button { Content = l.VideoUrl == null ? "Send link" : "Update link" };
		send.Click += async (object? _, RoutedEventArgs _) => await Ask(new EventRequest { Action = EventRequest.VideoLink, EventId = l.EventId, Note = url.Text });
		box.Children.Add(Row(url, send));
		box.Children.Add(Note("Record your whole screen for the run (the game and any Uplink panels), so r_DisplayInfo being off can be confirmed if there's a dispute. Sending a link is encouraged; staff may ask for it, or want it by a date. They're told when you send it."));
		return box;
	}

	private Control LinkedCard(LinkedEvent l)
	{
		Border card = Card();
		StackPanel inner = new StackPanel { Spacing = 4.0 };
		inner.Children.Add(new TextBlock { Text = l.EventName, FontWeight = FontWeight.Bold, FontSize = 13.0 });
		string format = l.Format == EventFormats.Together ? "everyone starts together" : l.Format == EventFormats.Heats ? $"heats · you're in heat {l.Heat} of {l.HeatCount}" : "staggered start";
		inner.Children.Add(Note($"You are \"{l.Name}\" · {format} · run by {l.Coordinator}"));
		string clockRule = (l.ClockStartsAt != null ? $"Your clock starts when you pass {l.ClockStartsAt} (GO is still called)." : "Your clock starts at GO.")
			+ (l.FinishBy == EventClock.EndRacer ? " Your run ends when you press FINISH (below)." : l.FinishBy == EventClock.EndStaff ? " Race control ends your run." : " Your run ends at the finish.");
		inner.Children.Add(Note(clockRule));
		if (l.TeamName != null) inner.Children.Add(TeamBlock(l));
		if (l.Mode == EventModes.Transponder)
			inner.Children.Add(new TextBlock { Text = "TRANSPONDER EVENT - self-navigated. From the ready check to the end, Uplink shows only STANDBY/GO and your clock, sends no position and hides routes, tracks and maps. Turn r_DisplayInfo off: race control is told if it shows over your game. Marshals time the checkpoints and the finish.", TextWrapping = TextWrapping.Wrap, Foreground = Accent, FontSize = 12.0 });
		string where = l.Phase switch
		{
			EventPhases.Setup => $"Linked. On the list: #{l.Order} of {l.Of}. Wait for the coordinator's ready check.",
			EventPhases.ReadyCheck => l.Format == EventFormats.Together ? "READY CHECK - mark yourself ready."
				: l.Format == EventFormats.Heats ? $"READY CHECK - you're in heat {l.Heat} of {l.HeatCount}. Mark yourself ready."
				: $"READY CHECK - you start #{l.Order} of {l.Of}. Mark yourself ready.",
			EventPhases.Started => l.StartUtc is { } s ? $"Started. Your start: {s.ToLocalTime():HH:mm:ss} ({(l.Format == EventFormats.Heats ? $"heat {l.Heat} of {l.HeatCount}" : $"#{l.Order} of {l.Of}")}) - watch the HUD for STANDBY and your countdown." : "Started - watch the HUD.",
			_ => "Finished - results are on the server's site."
		};
		TextBlock state = new TextBlock { Text = where, TextWrapping = TextWrapping.Wrap, Foreground = l.Phase == EventPhases.ReadyCheck ? Warn : Dim };
		inner.Children.Add(state);
		if (l.Phase == EventPhases.ReadyCheck)
		{
			Button ready = new Button { Content = "I'm ready" };
			ready.Classes.Add("accent");
			ToolTip.SetTip(ready, "Same as your Ready key (Ctrl+F6 by default) - press it once you are at the start.");
			ready.Click += async (object? _, RoutedEventArgs _) => await Busy(async () =>
			{
				await _source.ConfirmReadyAsync();
				Say("Ready sent.", bad: false);
			});
			inner.Children.Add(Row(ready, Note("Be at the start (or on your way) - the coordinator sees you ready.")));
		}
		if (l.RallyCards && l.Phase is not EventPhases.Finished) inner.Children.Add(DeckPicker(l));
		if (l.Phase == EventPhases.Started && l.FinishBy == EventClock.EndRacer)
		{
			Button finish = new Button { Content = "FINISH - end my run", FontWeight = FontWeight.Bold };
			finish.Classes.Add("accent");
			ToolTip.SetTip(finish, "In this event you end your own run: press when you're done. Your time stops now.");
			finish.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (!await AreYouSure("End your run now? Your time stops and you can't take it back.")) return;
				await Ask(new EventRequest { Action = EventRequest.FinishMe, EventId = l.EventId });
			};
			inner.Children.Add(Row(finish, Note("Ends your run now - only you can, in this event.")));
		}
		if (l.Phase == EventPhases.Started) inner.Children.Add(ReportBox(l));
		if (l.Phase is EventPhases.Started or EventPhases.Stopped or EventPhases.Finished) inner.Children.Add(VideoBox(l));
		card.Child = inner;
		return card;
	}

	private Control UnlockSection()
	{
		StackPanel box = Section("Event Coordinator · Sign In");
		TextBox key = new TextBox { Width = 210.0, Watermark = "CO-XXXX-XXXX-XXXX", FontFamily = Mono, Text = SavedCoordinatorKey.Get() ?? "" };
		TextBox name = new TextBox { Width = 180.0, Watermark = "your name", Text = SavedCoordinatorKey.Name() ?? "" };
		TextBox pass = new TextBox { Width = 200.0, Watermark = "passphrase (moderators, owner)", PasswordChar = '•' };
		Button unlock = new Button { Content = "Sign In" };
		unlock.Classes.Add("accent");
		unlock.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (CoordinatorKeys.Normalise(key.Text) == null)
			{
				Say("That is not a coordinator key - it looks like CO-XXXX-XXXX-XXXX.", bad: true);
				return;
			}
			if (EventNames.Clean(name.Text) == null)
			{
				Say("Put your name in too - the name the owner knows you by (2 to 32 characters).", bad: true);
				return;
			}
			await Busy(async () =>
			{
				(bool ok, string message) = await SignInWithKeyAsync(key.Text ?? "", name.Text, string.IsNullOrEmpty(pass.Text) ? null : pass.Text);
				pass.Text = "";
				Say(message, !ok);
			});
		};
		box.Children.Add(Row(Label("Coordinator key"), key));
		box.Children.Add(Row(Label("Your name"), name));
		box.Children.Add(Row(Label("Passphrase"), pass, unlock));
		box.Children.Add(Note("Event staff sign in with their name and key; moderators and the owner add their passphrase. A new key becomes yours the first time you use it. After that it signs you in as you on any PC, and Uplink remembers your key and name on this one (never your passphrase)."));
		return box;
	}

	/// <summary>
	/// Signs in with a coordinator key: new keys become this login's; a key that is already someone's signs this PC in as
	/// them. The key is saved on this PC, so Co-Driver signs back in with it by itself.
	/// </summary>
	private async Task<(bool, string)> SignInWithKeyAsync(string key, string? name, string? passphrase = null)
	{
		if (ConnectPolicy.ForRaceControl(_source.HasAccount, _source.Connected)) await _source.EnsureConnectedAsync();
		if (_source.Connected)
		{
			EventReply reply = await _source.AskAsync(new EventRequest { Action = EventRequest.Claim, Key = key, Name = name, Passphrase = passphrase });
			if (!reply.Ok) return (false, reply.Error ?? "The server said no.");
			SavedCoordinatorKey.Set(key, name);
			if (reply.Pairing != null)
			{
				(bool switched, string how) = await _source.UseLoginKeyAsync(reply.Pairing);
				return (switched, switched ? (reply.Detail ?? "Signed in.") : how);
			}
			return (true, reply.Detail ?? "Done.");
		}
		if (_source.HasAccount) return (false, "Uplink can't reach the server - press Check Server Uplink in Race Control to see why.");
		(bool ok, string message) = await _source.ClaimWithoutAccountAsync(key, name ?? "", passphrase);
		if (ok) SavedCoordinatorKey.Set(key, name);
		return (ok, message);
	}

	private bool _autoTried;
	private bool _connectTried;

	/// <summary>Once a window opens with a saved key and this login isn't staff: sign in with the key.</summary>
	private async Task AutoSignInAsync()
	{
		if (_autoTried || SavedCoordinatorKey.Get() is not { } saved) return;
		EventDeskState? desk = _source.Desk;
		if (desk is { IsCoordinator: true }) { _autoTried = true; return; }
		if (ConnectPolicy.ForRaceControl(_source.HasAccount, _source.Connected) && !_connectTried)
		{
			// v1.1: open the link ourselves (the racer mode may be one that doesn't connect at startup).
			_connectTried = true;
			await _source.EnsureConnectedAsync();
			return; // the desk arrives with the connection, and this runs again
		}
		if (_source.HasAccount && (!_source.Connected || desk == null)) return; // wait for the connection and the desk
		_autoTried = true;
		(bool ok, string message) = await SignInWithKeyAsync(saved, SavedCoordinatorKey.Name());
		Say(ok ? "Signed in with your saved key. " + message : "Your saved key didn't sign you in: " + message, !ok);
	}

	// ───────────────────────── coordinator: the list

	private static string PhaseText(DeskEvent e) => e.Phase switch
	{
		EventPhases.Setup => "setting up",
		EventPhases.ReadyCheck => $"ready check · {e.ReadyCount} ready",
		EventPhases.Started => e.Paused == PauseModes.Freeze ? "red flag" : e.Paused == PauseModes.Hold ? "on hold" : "racing",
		EventPhases.Stopped => "stopped - End Event saves results",
		_ => "finished"
	};

	// ───────────────────────── coordinator: one event

	/// <summary>Event staff: coordinators added to this event as marshals.</summary>
	private Control MarshalsSection(DeskEvent e)
	{
		StackPanel box = Section("Marshals");
		foreach (DeskCoordinator m in e.Staff)
		{
			string uuid = m.Uuid;
			box.Children.Add(Row(new Ellipse { Width = 8.0, Height = 8.0, Fill = m.Online ? Good : Dim }, new TextBlock { Text = m.Name, Width = 200.0, FontWeight = FontWeight.SemiBold },
				Act("Remove", accent: false, async () => await Ask(new EventRequest { Action = EventRequest.Staff, EventId = e.Id, Uuid = uuid, On = false }))));
		}
		List<DeskCoordinator> candidates = (_source.Desk?.Coordinators ?? new List<DeskCoordinator>())
			.Where(c => e.Staff.All(m => m.Uuid != c.Uuid) && c.Name != e.Coordinator).ToList();
		if (candidates.Count == 0)
		{
			box.Children.Add(Note(e.Staff.Count == 0
				? "No other coordinators yet. Give event staff a coordinator key (EVENT STAFF below, lead coordinators), then add them here."
				: "Every coordinator is on this event."));
			return box;
		}
		ComboBox pick = new ComboBox { MinWidth = 200.0 };
		foreach (DeskCoordinator c in candidates) pick.Items.Add(new ComboBoxItem { Content = c.Name + (c.Online ? "" : "  (offline)"), Tag = c.Uuid });
		pick.SelectedIndex = 0;
		Button add = new Button { Content = "Add as marshal" };
		ToolTip.SetTip(add, "Marshals see this event's live board and can set penalties and DNFs, unlink drivers, check courses and download the files.");
		add.Click += async (object? _, RoutedEventArgs _) =>
		{
			if ((pick.SelectedItem as ComboBoxItem)?.Tag is string uuid) await Ask(new EventRequest { Action = EventRequest.Staff, EventId = e.Id, Uuid = uuid, On = true });
		};
		box.Children.Add(Row(pick, add));
		return box;
	}

	private Control RulingTools(DeskEvent e)
	{
		List<DeskEntrant> linked = e.Entrants.Where(x => x.Linked).ToList();
		ComboBox who = new ComboBox { MinWidth = 180.0 };
		foreach (DeskEntrant x in linked) who.Items.Add(new ComboBoxItem { Content = x.Name, Tag = x.Name });
		if (linked.Count > 0) who.SelectedIndex = 0;
		NumericUpDown seconds = new NumericUpDown { Minimum = 0, Maximum = 36000, Value = 5, Increment = 1, FormatString = "0.#", Width = 120.0 };
		string? Chosen() => (who.SelectedItem as ComboBoxItem)?.Tag as string;
		Button penalty = new Button { Content = "Set penalty" };
		ToolTip.SetTip(penalty, "Seconds added to their time (replaces any earlier penalty; 0 clears it).");
		penalty.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (Chosen() is { } n) await Ask(new EventRequest { Action = EventRequest.Penalty, EventId = e.Id, Name = n, Seconds = (double)(seconds.Value ?? 0) });
		};
		Button dnf = new Button { Content = "DNF…" };
		dnf.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (Chosen() is { } n) await Confirm($"Mark {n} as did not finish?", new EventRequest { Action = EventRequest.Dnf, EventId = e.Id, Name = n });
		};
		Button adjust = new Button { Content = "Adjust times…" };
		ToolTip.SetTip(adjust, "Video review: set when this driver passed a checkpoint, to match their recording.");
		adjust.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (Chosen() is { } n && linked.FirstOrDefault(x => x.Name == n) is { } driver) await AdjustTimes(e, driver);
		};
		StackPanel box = Section("Rulings");
		box.Children.Add(Row(Label("Driver"), who, Note("seconds"), seconds, penalty, dnf, adjust));
		return box;
	}

	// ───────────────────────── coordinator: make or change an event

	/// <summary>Opens the New event form (the preview uses it).</summary>
	public void ShowNewEvent() => OpenEditor(null);

	private readonly ScrollViewer _scroller;

	/// <summary>Previews: open the lineup editor of an event.</summary>
	public void ShowEditor(string eventId)
	{
		if (_source.Desk?.Events.FirstOrDefault(x => x.Id == eventId) is { } e) OpenEditor(e);
	}

	/// <summary>Previews: scroll down to a point (the editor's driver list).</summary>
	public void ScrollTo(double y) => _scroller.Offset = new Avalonia.Vector(0.0, y);

	private void OpenEditor(DeskEvent? e, bool importList = false)
	{
		_editing = true;
		_eventArea.Children.Clear();
		_eventArea.Children.Add(Editor(e, importList));
		Redraw(force: true);
	}

	private Control Editor(DeskEvent? e, bool importList = false, string? kind = null)
	{
		bool fresh = e == null;
		bool listOnly = e?.Phase == EventPhases.ReadyCheck;
		Border card = Card();
		StackPanel box = new StackPanel { Spacing = 8.0 };
		box.Children.Add(new TextBlock { Text = fresh ? "NEW EVENT" : "EDIT · " + e!.Name.ToUpperInvariant(), FontSize = 13.0, FontWeight = FontWeight.Bold, Foreground = Accent });
		if (listOnly)
		{
			box.Children.Add(Note("The ready check is on: you can change the drivers' list (new names join the ready check when they link; drivers already ready stay ready). For the course and timing, go Back to setup first."));
		}
		TextBox name = new TextBox { Text = e?.Name ?? "", Width = 320.0, Watermark = "e.g. Daymar Flats Sprint", IsEnabled = !listOnly };
		box.Children.Add(Row(Label("Name"), name));
		// The kind of event (v1.5): picked first for a new event; it can change until the start.
		ComboBox kindBox = new ComboBox { Width = 320.0, IsEnabled = !listOnly };
		foreach (string k in EventKinds.All.Where(k => k != EventKinds.Industry)) kindBox.Items.Add(new ComboBoxItem { Content = EventKinds.Label(k), Tag = k });
		string kindNow = EventKinds.Normalise(e?.Kind ?? kind);
		kindBox.SelectedIndex = Math.Max(0, Array.IndexOf(EventKinds.All.Where(k => k != EventKinds.Industry).ToArray(), kindNow));
		box.Children.Add(Row(Label("Type"), kindBox));

		ComboBox format = new ComboBox { Width = 320.0, IsEnabled = !listOnly };
		format.Items.Add(new ComboBoxItem { Content = "Staggered - one at a time", Tag = EventFormats.Staggered });
		format.Items.Add(new ComboBoxItem { Content = "Everyone together", Tag = EventFormats.Together });
		format.Items.Add(new ComboBoxItem { Content = "Heats - one heat at a time (next heat on STANDBY)", Tag = EventFormats.Heats });
		format.SelectedIndex = e?.Format == EventFormats.Together ? 1 : e?.Format == EventFormats.Heats ? 2 : 0;
		box.Children.Add(Row(Label("Start"), format));
		// When each driver's clock starts and how their run ends.
		ComboBox clockStart = new ComboBox { Width = 320.0, IsEnabled = !listOnly };
		clockStart.Items.Add(new ComboBoxItem { Content = "At 3·2·1 GO", Tag = EventClock.StartAtGo });
		int stationCount = Math.Max(e?.Stations.Count ?? 0, e?.Course?.Checkpoints ?? 0);
		for (int k = 0; k < Math.Max(stationCount, 3); k++)
			clockStart.Items.Add(new ComboBoxItem { Content = $"When they pass checkpoint {k + 1}" + (e != null && k < e.Stations.Count ? $" ({e.Stations[k]})" : ""), Tag = k });
		clockStart.SelectedIndex = e?.ClockStartGate is int csg ? Math.Min(csg + 1, clockStart.Items.Count - 1) : 0;
		ToolTip.SetTip(clockStart, "GO is still called; with a checkpoint, each driver's time only starts when they pass it.");
		box.Children.Add(Row(Label("Clock starts"), clockStart));
		ComboBox finishBy = new ComboBox { Width = 320.0, IsEnabled = !listOnly };
		finishBy.Items.Add(new ComboBoxItem { Content = "Passing the finish", Tag = EventClock.EndGate });
		finishBy.Items.Add(new ComboBoxItem { Content = "Race control presses Finish on their line", Tag = EventClock.EndStaff });
		finishBy.Items.Add(new ComboBoxItem { Content = "The driver presses their own Finish", Tag = EventClock.EndRacer });
		finishBy.SelectedIndex = e?.FinishBy == EventClock.EndStaff ? 1 : e?.FinishBy == EventClock.EndRacer ? 2 : 0;
		box.Children.Add(Row(Label("Run ends"), finishBy));
		ComboBox timing = new ComboBox { Width = 320.0, IsEnabled = !listOnly };
		timing.Items.Add(new ComboBoxItem { Content = "Uplink - times each driver's gates", Tag = EventModes.Full });
		timing.Items.Add(new ComboBoxItem { Content = "Transponder - marshals mark the stations", Tag = EventModes.Transponder });
		timing.SelectedIndex = e?.Mode == EventModes.Transponder ? 1 : 0;
		box.Children.Add(Row(Label("Timing"), timing));
		CheckBox rallyCards = new CheckBox { Content = "Rally Cards allowed (drivers' own hand-made pace-note cards; no live data)", IsChecked = e?.RallyCards ?? true, IsEnabled = !listOnly };
		box.Children.Add(rallyCards);
		// Panels on the drivers' screens (v1.4.3): per plugin and per panel, allowed anywhere, only in the app, or not at all.
		// Transponder events start with only the race panel, Rally Cards, the trip meter and the heading tape allowed.
		PanelRulesEditor panelRules = new PanelRulesEditor(e?.PanelRules, e?.HiddenPanels, e?.Mode ?? EventModes.Full, !listOnly, "rallycards");
		timing.SelectionChanged += (object? _, SelectionChangedEventArgs _) => panelRules.Defaults((timing.SelectedItem as ComboBoxItem)?.Tag as string ?? EventModes.Full);
		box.Children.Add(new TextBlock { Text = "Panels Drivers May Use", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
		box.Children.Add(Note("Allowed Anywhere: on the game, in the app or in a window. In the App Only: never drawn over the game (a panel on the game moves into the app). Not Allowed: off everywhere. These go with the event key to every driver and apply from the ready check until the event is over."));
		box.Children.Add(panelRules);
		// v2.0: the oldest Uplink that may enter. New events need v2.0 (the panel and plugin rules above need it); the
		// server refuses entry and the ready check to older ones, and tells the racer to update.
		TextBox minUplink = new TextBox { Text = e == null ? UplinkVersions.Recommended : e.MinUplink ?? "", Watermark = "Any Uplink", Width = 120, IsEnabled = !listOnly, HorizontalAlignment = HorizontalAlignment.Left };
		ToolTip.SetTip(minUplink, $"The oldest Interstellar Uplink that may enter, like {UplinkVersions.Recommended}. Leave it empty for any.");
		box.Children.Add(new TextBlock { Text = "Minimum Uplink Version", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
		box.Children.Add(minUplink);
		box.Children.Add(Note($"Racers with an older Uplink can't enter or pass the ready check, and are told to update under Settings ▸ Updates. {UplinkVersions.Recommended} is recommended: from v2.0 the panel and plugin rules above are kept by every racer's app, and v1.x apps don't know them."));
		// Team event: the rules teams must meet when their captain enters them.
		TeamRules teamRules = e?.TeamRules is { } had0 ? new TeamRules { MinMembers = had0.MinMembers, MaxMembers = had0.MaxMembers, RolesLocked = had0.RolesLocked, Vehicles = had0.Vehicles.ToList(), Classes = had0.Classes.ToList(), Roles = had0.Roles.Select(x => new TeamRole { Name = x.Name, Count = x.Count, MayDrive = x.MayDrive }).ToList() } : TeamRules.Defaults();
		CheckBox teamOn = new CheckBox { Content = "Team event (teams entered by their captain; one clock per team)", IsChecked = e?.TeamRules != null, IsEnabled = !listOnly };
		StackPanel teamBox = new StackPanel { Spacing = 4.0, Margin = new Thickness(16.0, 0.0, 0.0, 0.0), IsVisible = e?.TeamRules != null };
		teamOn.IsCheckedChanged += (object? _, RoutedEventArgs _) => teamBox.IsVisible = teamOn.IsChecked == true;
		NumericUpDown minM = new NumericUpDown { Minimum = 1, Maximum = 12, Value = teamRules.MinMembers, Increment = 1, FormatString = "0", Width = 110.0, IsEnabled = !listOnly };
		NumericUpDown maxM = new NumericUpDown { Minimum = 1, Maximum = 12, Value = teamRules.MaxMembers, Increment = 1, FormatString = "0", Width = 110.0, IsEnabled = !listOnly };
		minM.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs _) => teamRules.MinMembers = (int)(minM.Value ?? 1);
		maxM.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs _) => teamRules.MaxMembers = (int)(maxM.Value ?? 1);
		teamBox.Children.Add(Row(Note("Members"), minM, Note("to"), maxM));
		StackPanel roleRows = new StackPanel { Spacing = 2.0 };
		void DrawRoles()
		{
			roleRows.Children.Clear();
			for (int i = 0; i < teamRules.Roles.Count; i++)
			{
				TeamRole role = teamRules.Roles[i];
				TextBox rname = new TextBox { Text = role.Name, Width = 140.0, FontSize = 12.0, MaxLength = 24, IsEnabled = !listOnly };
				rname.LostFocus += (object? _, RoutedEventArgs _) => role.Name = (rname.Text ?? "").Trim();
				NumericUpDown count = new NumericUpDown { Minimum = 0, Maximum = 8, Value = role.Count, Increment = 1, FormatString = "0", Width = 100.0, IsEnabled = !listOnly };
				ToolTip.SetTip(count, "How many of the team must take this role (0 = optional)");
				count.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs _) => role.Count = (int)(count.Value ?? 0);
				CheckBox drive = new CheckBox { Content = "may drive", IsChecked = role.MayDrive, IsEnabled = !listOnly, HorizontalAlignment = HorizontalAlignment.Left };
				drive.IsCheckedChanged += (object? _, RoutedEventArgs _) => role.MayDrive = drive.IsChecked == true;
				Button rm = new Button { Content = "✕", Padding = new Thickness(6.0, 2.0), IsEnabled = !listOnly && teamRules.Roles.Count > 1 };
				rm.Click += (object? _, RoutedEventArgs _) => { teamRules.Roles.Remove(role); DrawRoles(); };
				roleRows.Children.Add(Row(rname, count, drive, rm));
			}
		}
		DrawRoles();
		Button addRole = new Button { Content = "+ Role", IsEnabled = !listOnly };
		addRole.Click += (object? _, RoutedEventArgs _) => { if (teamRules.Roles.Count < 8) { teamRules.Roles.Add(new TeamRole { Name = "Support", Count = 0 }); DrawRoles(); } };
		teamBox.Children.Add(new TextBlock { Text = "ROLES (name · how many · may drive)", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8 });
		teamBox.Children.Add(roleRows);
		teamBox.Children.Add(addRole);
		CheckBox locked = new CheckBox { Content = "Roles locked from the ready check", IsChecked = teamRules.RolesLocked, IsEnabled = !listOnly };
		locked.IsCheckedChanged += (object? _, RoutedEventArgs _) => teamRules.RolesLocked = locked.IsChecked == true;
		teamBox.Children.Add(locked);
		TextBox vehicles = new TextBox { Text = string.Join(", ", teamRules.Vehicles), Watermark = "Allowed vehicles, comma separated (empty: any)", Width = 420.0, IsEnabled = !listOnly };
		TextBox classes = new TextBox { Text = string.Join(", ", teamRules.Classes), Watermark = "Race classes, comma separated (empty: one class)", Width = 420.0, IsEnabled = !listOnly };
		teamBox.Children.Add(vehicles);
		teamBox.Children.Add(classes);
		teamBox.Children.Add(Note("Captains enter their team and change who's in it until registration closes (Registration, below). After that, race control can still change a team on the board (Edit team…) until it starts."));
		box.Children.Add(teamOn);
		box.Children.Add(teamBox);

		// Registration (v1.5): racers and teams sign up with the key while it's open; afterwards the key only enters them.
		(CheckBox On, CalendarDatePicker Date, TimePicker Time, Control Row) When(string label, DateTime? utc, double addDays)
		{
			CheckBox on = new CheckBox { Content = label, IsChecked = utc != null, IsEnabled = !listOnly, MinWidth = 190.0 };
			DateTime local = (utc ?? DateTime.UtcNow.AddDays(addDays)).ToLocalTime();
			CalendarDatePicker date = new CalendarDatePicker { SelectedDate = local.Date, IsEnabled = !listOnly, Width = 150.0 };
			TimePicker time = new TimePicker { SelectedTime = local.TimeOfDay, ClockIdentifier = "24HourClock", IsEnabled = !listOnly };
			return (on, date, time, Row(on, date, time));
		}
		static DateTime? Picked(CheckBox on, CalendarDatePicker date, TimePicker time) =>
			on.IsChecked == true && date.SelectedDate is { } d ? (d.Date + (time.SelectedTime ?? TimeSpan.Zero)).ToUniversalTime() : DateTime.MinValue;
		box.Children.Add(new TextBlock { Text = "Registration", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
		CheckBox regOn = new CheckBox { Content = "Racers Register With the Event Key (Race ▸ Race ▸ Register for New Event)", IsChecked = e?.SelfRegister ?? false, IsEnabled = !listOnly };
		box.Children.Add(regOn);
		StackPanel regBox = new StackPanel { Spacing = 4.0, Margin = new Thickness(16.0, 0.0, 0.0, 0.0) };
		var opens = When("Registration Opens", e?.RegistrationOpensUtc, 0);
		var closes = When("Registration Closes", e?.RegistrationClosesUtc, 7);
		var enters = When("Racers Can Enter From", e?.EntryOpensUtc, 7);
		regBox.Children.Add(opens.Row);
		regBox.Children.Add(closes.Row);
		regBox.Children.Add(Note("With no close time this is Open Registration: it takes racers until you press Close Registration on the board (or the race starts). Times are your local time."));
		regBox.Children.Add(enters.Row);
		regBox.Children.Add(Note("Registered racers press Enter Event with the key and their name to get ready; before this time the key tells them when. Unticked: any time."));
		TextBox soloClasses = new TextBox { Text = string.Join(", ", e?.Classes ?? new List<string>()), Watermark = "Classes racers pick from, comma separated (empty: no class)", Width = 420.0, IsEnabled = !listOnly, IsVisible = e?.TeamRules == null };
		teamOn.IsCheckedChanged += (object? _, RoutedEventArgs _) => soloClasses.IsVisible = teamOn.IsChecked != true;
		regBox.Children.Add(soloClasses);
		// v1.5.3: an automatic post in every racer's Home ▸ News when registration opens (News settings can switch these off).
		CheckBox announce = new CheckBox { Content = "Announce in News When Registration Opens", IsChecked = e?.AnnounceNews ?? true, IsEnabled = !listOnly };
		regBox.Children.Add(announce);
		regBox.Children.Add(Note("Once registration closes the key registers no one: it only enters registered racers, and you confirm, verify and log results as before. Racers see their registration under Home ▸ My Events."));
		box.Children.Add(regBox);
		regBox.IsVisible = regOn.IsChecked == true;
		regOn.IsCheckedChanged += (object? _, RoutedEventArgs _) => regBox.IsVisible = regOn.IsChecked == true;
		box.Children.Add(Note("Transponder: for self-navigated events. Drivers' Uplink shows only STANDBY/GO and their clock, sends no position, hides routes, tracks and maps, and tells race control if r_DisplayInfo is on screen. Put a marshal at each checkpoint and the finish."));
		NumericUpDown gap = new NumericUpDown { Minimum = 5, Maximum = 3600, Value = e?.GapSeconds ?? 60, Increment = 5, FormatString = "0", Width = 120.0, IsEnabled = !listOnly };
		NumericUpDown countdown = new NumericUpDown { Minimum = 5, Maximum = 600, Value = e?.CountdownSeconds ?? 30, Increment = 5, FormatString = "0", Width = 120.0, IsEnabled = !listOnly };
		box.Children.Add(Row(Label("Gap"), gap, Note("s between starts (staggered)"), countdown, Note("s countdown")));

		// The course: from one of the coordinator's routes.
		box.Children.Add(new TextBlock { Text = "Course", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) });
		ComboBox route = new ComboBox { Width = 420.0, IsEnabled = !listOnly };
		if (!fresh) route.Items.Add(new ComboBoxItem { Content = "Keep the current course (" + EventCourseFromRoute.Describe(e!.Course) + ")", Tag = null });
		foreach (RouteLayer r in _source.Routes)
		{
			route.Items.Add(new ComboBoxItem { Content = $"{r.Name} · {r.Points.Count} points · {r.ForMapName}", Tag = r });
		}
		route.SelectedIndex = route.Items.Count > 0 ? 0 : -1;
		NumericUpDown width = new NumericUpDown { Minimum = 10, Maximum = 5000, Value = (decimal)(e?.Course?.GateWidthM ?? 150), Increment = 10, FormatString = "0", Width = 120.0, IsEnabled = !listOnly };
		StackPanel points = new StackPanel { Spacing = 2.0 };
		List<ComboBox> roleBoxes = new List<ComboBox>();
		void ShowPoints()
		{
			points.Children.Clear();
			roleBoxes.Clear();
			if ((route.SelectedItem as ComboBoxItem)?.Tag is not RouteLayer r) return;
			List<string> defaults = EventCourseFromRoute.DefaultRoles(r);
			for (int i = 0; i < r.Points.Count; i++)
			{
				ComboBox role = new ComboBox { Width = 170.0, FontSize = 12.0 };
				foreach ((string tag, string text) in new[] { (CoursePointRoles.Start, "Start (line up here)"), (CoursePointRoles.Checkpoint, "Checkpoint (locked)"), (CoursePointRoles.Pass, "Guide point"), (CoursePointRoles.Finish, "Finish") })
					role.Items.Add(new ComboBoxItem { Content = text, Tag = tag });
				role.SelectedIndex = Array.IndexOf(new[] { CoursePointRoles.Start, CoursePointRoles.Checkpoint, CoursePointRoles.Pass, CoursePointRoles.Finish }, defaults[i]);
				roleBoxes.Add(role);
				points.Children.Add(Row(new TextBlock { Text = (i + 1).ToString(CultureInfo.InvariantCulture), Width = 24.0, Foreground = Dim }, new TextBlock { Text = r.Points[i].Name, Width = 220.0 }, role));
			}
		}
		route.SelectionChanged += (object? _, SelectionChangedEventArgs _) => ShowPoints();
		ShowPoints();
		box.Children.Add(Row(Label("From route"), route));
		if (_source.Routes.Count == 0)
		{
			box.Children.Add(Note("You have no routes yet. Open My routes and record the course: mark the start, each checkpoint and the finish as waypoints."));
		}
		box.Children.Add(points);
		box.Children.Add(Row(Label("Gates"), width, Note("m wide - how close to each checkpoint and the finish a driver must pass (200 m tall)")));

		box.Children.Add(new TextBlock { Text = "Drivers", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) });
		List<string> roster = e?.Entrants.Select(x => x.Name).ToList() ?? new List<string>();
		Dictionary<string, string?> streamIds = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
		foreach (DeskEntrant x in e?.Entrants ?? new List<DeskEntrant>()) streamIds[x.Name] = x.StreamId;
		Dictionary<string, bool> linkedNow = e?.Entrants.ToDictionary(x => x.Name, x => x.Linked && !x.Disconnected, StringComparer.OrdinalIgnoreCase) ?? new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
		// Who races disconnected: no Co-Driver; race control clicks their checkpoint boxes from their voice calls.
		Dictionary<string, bool> disconnected = e?.Entrants.ToDictionary(x => x.Name, x => x.Disconnected, StringComparer.OrdinalIgnoreCase) ?? new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
		// Heats events: each driver's heat.
		Dictionary<string, int> heatOf = e?.Entrants.ToDictionary(x => x.Name, x => Math.Max(1, x.Heat), StringComparer.OrdinalIgnoreCase) ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		bool Heats() => (format.SelectedItem as ComboBoxItem)?.Tag as string == EventFormats.Heats;
		StackPanel rosterRows = new StackPanel { Spacing = 2.0 };
		TextBlock rosterCount = new TextBlock { Foreground = Dim, FontSize = 12.0 };
		TextBox addName = new TextBox { Width = 260.0, Watermark = "a driver's name, as they gave it to you" };
		void DrawRoster()
		{
			rosterRows.Children.Clear();
			rosterCount.Text = roster.Count == 0 ? "No drivers yet." : $"{roster.Count} driver{(roster.Count == 1 ? "" : "s")} (up to 150) - the order here is the start order.";
			for (int i = 0; i < roster.Count; i++)
			{
				int at = i;
				TextBox nameBox = new TextBox { Text = roster[i], Width = 260.0, FontSize = 12.0 };
				nameBox.LostFocus += (object? _, RoutedEventArgs _) =>
				{
					string? clean = EventNames.Clean(nameBox.Text);
					if (clean != null)
					{
						if (streamIds.Remove(roster[at], out string? kept)) streamIds[clean] = kept;
						if (disconnected.Remove(roster[at], out bool wasOff)) disconnected[clean] = wasOff;
						roster[at] = clean;
					}
					else nameBox.Text = roster[at];
				};
				TextBox vdo = new TextBox { Text = streamIds.GetValueOrDefault(roster[i]) ?? "", Width = 170.0, FontSize = 12.0, Watermark = "VDO.Ninja id (auto)" };
				ToolTip.SetTip(vdo, "This driver's VDO.Ninja stream id for their game feed. Leave empty and the server makes one; type their own id to pair a feed they already use.");
				vdo.LostFocus += (object? _, RoutedEventArgs _) => streamIds[roster[at]] = string.IsNullOrWhiteSpace(vdo.Text) ? null : vdo.Text.Trim();
				Button up = new Button { Content = "▲", Padding = new Thickness(6.0, 2.0), IsEnabled = i > 0 };
				Button down = new Button { Content = "▼", Padding = new Thickness(6.0, 2.0), IsEnabled = i < roster.Count - 1 };
				Button remove = new Button { Content = "✕", Padding = new Thickness(6.0, 2.0) };
				ToolTip.SetTip(remove, "Take this driver off the list (if they had linked, they are unlinked when you save).");
				up.Click += (object? _, RoutedEventArgs _) => { (roster[at - 1], roster[at]) = (roster[at], roster[at - 1]); DrawRoster(); };
				down.Click += (object? _, RoutedEventArgs _) => { (roster[at + 1], roster[at]) = (roster[at], roster[at + 1]); DrawRoster(); };
				remove.Click += (object? _, RoutedEventArgs _) => { disconnected.Remove(roster[at]); roster.RemoveAt(at); DrawRoster(); };
				bool isLinked = linkedNow.TryGetValue(roster[i], out bool l) && l;
				bool isOff = disconnected.TryGetValue(roster[i], out bool d) && d;
				CheckBox off = new CheckBox { Content = "Disconnected", IsChecked = isOff, FontSize = 12.0 };
				ToolTip.SetTip(off, "Races without Uplink: they don't link with the key; race control sets them ready when they confirm in voice and clicks each checkpoint box on the board when they call it in voice."
					+ (isLinked ? " They are linked now: saving unlinks their Uplink." : ""));
				off.IsCheckedChanged += (object? _, RoutedEventArgs _) => { disconnected[roster[at]] = off.IsChecked == true; DrawRoster(); };
				NumericUpDown heat = new NumericUpDown { Minimum = 1, Maximum = 50, Value = heatOf.GetValueOrDefault(roster[i], 1), Increment = 1, FormatString = "0", Width = 105.0, FontSize = 12.0, IsVisible = Heats() };
				ToolTip.SetTip(heat, "Heat: drivers in a heat start together; heats go one at a time, a gap apart.");
				heat.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs ev2) => heatOf[roster[at]] = (int)(ev2.NewValue ?? 1);
				rosterRows.Children.Add(Row(new TextBlock { Text = (i + 1).ToString(CultureInfo.InvariantCulture), Width = 28.0, Foreground = Dim }, nameBox, heat, vdo, off, up, down, remove,
					new TextBlock { Text = isOff ? "voice calls" : isLinked ? "linked" : "", Foreground = isOff ? Accent : Good, FontSize = 11.0 }));
			}
		}
		format.SelectionChanged += (object? _, SelectionChangedEventArgs _) => DrawRoster();
		void AddNames(IEnumerable<string> names, out int added, out int skipped)
		{
			added = 0;
			skipped = 0;
			foreach (string raw in names)
			{
				string? clean = EventNames.Clean(raw);
				if (clean == null || roster.Any(r => EventNames.Same(r, clean)) || roster.Count >= 150)
				{
					if (!string.IsNullOrWhiteSpace(raw)) skipped++;
					continue;
				}
				roster.Add(clean);
				added++;
			}
			DrawRoster();
		}
		Button addOne = new Button { Content = "Add" };
		void AddTyped()
		{
			AddNames(new[] { addName.Text ?? "" }, out int added, out _);
			if (added > 0) addName.Text = "";
			else Say("That name is empty, too long (32 characters), or already on the list.", bad: true);
		}
		addOne.Click += (object? _, RoutedEventArgs _) => AddTyped();
		addName.KeyDown += (object? _, KeyEventArgs k) =>
		{
			if (k.Key == Key.Enter)
			{
				AddTyped();
				k.Handled = true;
			}
		};
		Button fromFile = new Button { Content = "Load from file…" };
		ToolTip.SetTip(fromFile, "A .txt with one name per line, or a .csv (the first column, or a column headed Name, Driver or RSI handle). Names already on the list are skipped.");
		fromFile.Click += async (object? _, RoutedEventArgs _) =>
		{
			TopLevel? top = TopLevel.GetTopLevel(this);
			if (top == null) return;
			var picked = await top.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
			{
				Title = "A list of drivers",
				AllowMultiple = false,
				FileTypeFilter = new[] { new Avalonia.Platform.Storage.FilePickerFileType("Lists") { Patterns = new[] { "*.txt", "*.csv" } } }
			});
			if (picked.Count == 0) return;
			string text;
			await using (var stream = await picked[0].OpenReadAsync())
			using (var reader = new System.IO.StreamReader(stream))
			{
				text = await reader.ReadToEndAsync();
			}
			List<string> names = DriverList.Parse(text);
			AddNames(names, out int added, out int skipped);
			Say($"Loaded {added} name(s) from {picked[0].Name}" + (skipped > 0 ? $"; {skipped} skipped (already listed, too long, or over 150)." : "."), bad: false);
		};
		Button shuffle = new Button { Content = "Shuffle" };
		ToolTip.SetTip(shuffle, "A random start order.");
		shuffle.Click += (object? _, RoutedEventArgs _) =>
		{
			List<string> mixed = roster.OrderBy(_ => Random.Shared.Next()).ToList();
			roster.Clear();
			roster.AddRange(mixed);
			DrawRoster();
		};
		Button allOn = new Button { Content = "All connected" };
		ToolTip.SetTip(allOn, "Every driver links with Uplink.");
		allOn.Click += (object? _, RoutedEventArgs _) => { foreach (string n in roster) disconnected[n] = false; DrawRoster(); };
		Button allOff = new Button { Content = "All disconnected" };
		ToolTip.SetTip(allOff, "Nobody needs Uplink: race control clicks every driver's checkpoint boxes from their voice calls.");
		allOff.Click += (object? _, RoutedEventArgs _) => { foreach (string n in roster) disconnected[n] = true; DrawRoster(); };
		Button clear = new Button { Content = "Clear list…" };
		clear.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (roster.Count > 0 && await AreYouSure($"Clear all {roster.Count} drivers from the list? Nothing changes on the server until you press Save; then anyone linked is unlinked."))
			{
				roster.Clear();
				DrawRoster();
			}
		};
		DrawRoster();
		if (importList) Dispatcher.UIThread.Post(() => fromFile.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)), DispatcherPriority.Background);
		box.Children.Add(rosterCount);
		box.Children.Add(rosterRows);
		box.Children.Add(Row(addName, addOne));
		box.Children.Add(Row(fromFile, shuffle, clear));
		box.Children.Add(Row(Label("Drivers race"), allOn, allOff));
		box.Children.Add(Note("Connected drivers link with the event key and exactly their name here (case and spaces don't matter). Disconnected drivers need no app: they confirm ready in voice (race control clicks SET READY), go on their start time, and call each checkpoint in voice while race control clicks its box in the CHECKPOINTS column. You can switch anyone until the race starts. Press Save to update the event on the server."));

		CheckBox see = new CheckBox { Content = "Drivers see each other on their overlay", IsChecked = e?.SeeEachOther ?? false, IsEnabled = !listOnly };
		CheckBox party = new CheckBox { Content = "Party markers stay on during the event", IsChecked = e?.PartyMarkers ?? false, IsEnabled = !listOnly };
		ToolTip.SetTip(see, "Off protects against stream sniping. You always see everyone on your board.");
		ToolTip.SetTip(party, "Off (fair racing): friends in a Uplink party don't see each other while they race this event.");
		box.Children.Add(see);
		box.Children.Add(party);
		NumericUpDown delay = new NumericUpDown { Minimum = 0, Maximum = 600, Value = e?.BroadcastDelaySeconds ?? 0, Increment = 15, FormatString = "0", Width = 120.0, IsEnabled = !listOnly };
		ToolTip.SetTip(delay, "Stream-sniper protection: public overlays run this far behind. Stream-kit links with the stream key are real time - use them only when OBS delays the stream at least as much.");
		box.Children.Add(Row(Label("Stream delay"), delay, Note("s behind real time for public overlays")));

		box.Children.Add(new TextBlock { Text = "Penalties", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) });
		List<PenaltyType> penalties = (e?.PenaltyTypes is { Count: > 0 } had ? had : PenaltyType.Defaults()).Select(t => new PenaltyType { Name = t.Name, Seconds = t.Seconds }).ToList();
		StackPanel penaltyRows = new StackPanel { Spacing = 2.0 };
		void DrawPenalties()
		{
			penaltyRows.Children.Clear();
			for (int i = 0; i < penalties.Count; i++)
			{
				int at = i;
				TextBox pname = new TextBox { Text = penalties[i].Name, Width = 140.0, FontSize = 12.0, IsEnabled = !listOnly };
				pname.LostFocus += (object? _, RoutedEventArgs _) => penalties[at].Name = string.IsNullOrWhiteSpace(pname.Text) ? $"Pen.{at + 1}" : pname.Text.Trim();
				NumericUpDown psec = new NumericUpDown { Minimum = 1, Maximum = 3600, Value = penalties[i].Seconds, Increment = 5, FormatString = "0", Width = 120.0, IsEnabled = !listOnly };
				psec.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs _) => penalties[at].Seconds = (int)(psec.Value ?? 5);
				Button premove = new Button { Content = "✕", Padding = new Thickness(6.0, 2.0), IsEnabled = !listOnly && penalties.Count > 1 };
				premove.Click += (object? _, RoutedEventArgs _) => { penalties.RemoveAt(at); DrawPenalties(); };
				penaltyRows.Children.Add(Row(new TextBlock { Text = (i + 1).ToString(CultureInfo.InvariantCulture), Width = 28.0, Foreground = Dim }, pname, psec, Note("seconds"), premove));
			}
		}
		DrawPenalties();
		Button addPenalty = new Button { Content = "+ Penalty type", IsEnabled = !listOnly };
		addPenalty.Click += (object? _, RoutedEventArgs _) =>
		{
			if (penalties.Count >= 6) { Say("Up to 6 penalty types.", bad: true); return; }
			penalties.Add(new PenaltyType { Name = $"Pen.{penalties.Count + 1}", Seconds = 10 });
			DrawPenalties();
		};
		box.Children.Add(penaltyRows);
		box.Children.Add(Row(addPenalty, Note("Each type is a column on the board; race control adds or takes off one at a time per driver.")));

		Button save = new Button { Content = fresh ? "Make event" : "Save" };
		save.Classes.Add("accent");
		save.Click += async (object? _, RoutedEventArgs _) =>
		{
			EventCourse? course = null;
			if (!listOnly && (route.SelectedItem as ComboBoxItem)?.Tag is RouteLayer r)
			{
				List<string> roles = roleBoxes.Select(b => (b.SelectedItem as ComboBoxItem)?.Tag as string ?? CoursePointRoles.Pass).ToList();
				(EventCourse? made, string? problem) = EventCourseFromRoute.Build(r, roles, EventCourseFromRoute.TrackFor(r, _source.Tracks), (double)(width.Value ?? 150), 200);
				if (made == null)
				{
					Say("The course: " + problem, bad: true);
					return;
				}
				course = made;
			}
			if (fresh && course == null)
			{
				Say("Pick the route the course comes from.", bad: true);
				return;
			}
			List<string> list = roster.ToList();
			EventRequest request = new EventRequest
			{
				Action = EventRequest.Save,
				EventId = e?.Id,
				Name = name.Text,
				Names = list,
				Format = (format.SelectedItem as ComboBoxItem)?.Tag as string,
				EventMode = listOnly ? null : (timing.SelectedItem as ComboBoxItem)?.Tag as string,
				RallyCards = listOnly ? null : rallyCards.IsChecked == true,
				HeatOf = list.Select(n => heatOf.GetValueOrDefault(n, 1)).ToList(),
				ClockStartGate = listOnly ? null : (clockStart.SelectedItem as ComboBoxItem)?.Tag as int?,
				FinishBy = listOnly ? null : (finishBy.SelectedItem as ComboBoxItem)?.Tag as string,
				HiddenPanels = panelRules.Hidden,
				PanelRules = panelRules.Rules,
				MinUplink = listOnly ? null : minUplink.Text?.Trim() ?? "",
				TeamEvent = listOnly ? null : teamOn.IsChecked == true,
				Kind = listOnly ? null : (kindBox.SelectedItem as ComboBoxItem)?.Tag as string,
				SelfRegister = listOnly ? null : regOn.IsChecked == true,
				AnnounceNews = listOnly ? null : announce.IsChecked == true,
				RegistrationOpensUtc = listOnly ? null : Picked(opens.On, opens.Date, opens.Time),
				RegistrationClosesUtc = listOnly ? null : Picked(closes.On, closes.Date, closes.Time),
				EntryOpensUtc = listOnly ? null : Picked(enters.On, enters.Date, enters.Time),
				Classes = listOnly || teamOn.IsChecked == true ? null : (soloClasses.Text ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList(),
				Rules = listOnly || teamOn.IsChecked != true ? null : new TeamRules
				{
					MinMembers = teamRules.MinMembers, MaxMembers = teamRules.MaxMembers, RolesLocked = teamRules.RolesLocked, Roles = teamRules.Roles,
					Vehicles = (vehicles.Text ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList(),
					Classes = (classes.Text ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList()
				},
				GapSeconds = (int)(gap.Value ?? 60),
				CountdownSeconds = (int)(countdown.Value ?? 30),
				SeeEachOther = see.IsChecked == true,
				PartyMarkers = party.IsChecked == true,
				BroadcastDelaySeconds = (int)(delay.Value ?? 0),
				Course = course,
				StreamIds = list.Select(n => streamIds.GetValueOrDefault(n)).ToList(),
				Disconnected = list.Select(n => disconnected.GetValueOrDefault(n)).ToList(),
				PenaltyTypes = listOnly ? null : penalties
			};
			await Busy(async () =>
			{
				EventReply reply = await _source.AskAsync(request);
				if (reply.Ok)
				{
					_selectedId = reply.EventId ?? _selectedId;
					_editing = false;
					Say(fresh ? "Event made. Copy its key and send it to your drivers." : "Saved.", bad: false);
					Redraw(force: true);
				}
				else
				{
					Say(reply.Error ?? "The server said no.", bad: true);
				}
			});
		};
		Button cancel = new Button { Content = "Cancel" };
		cancel.Click += (object? _, RoutedEventArgs _) =>
		{
			_editing = false;
			Redraw(force: true);
		};
		box.Children.Add(Row(save, cancel));
		card.Child = box;
		return card;
	}

	// ───────────────────────── lead: event staff

	private void DrawStaff(EventDeskState? desk)
	{
		_staff.Children.Clear();
		if (desk is not { IsLead: true }) return;
		StackPanel box = Section(desk.IsOwner ? "EVENT STAFF · YOU ARE THE OWNER" : "EVENT STAFF · YOU ARE A MODERATOR");
		if (!desk.HasOwner)
		{
			Button own = Act("Make me the owner…", accent: true, async () => await Confirm("Become this server's owner? The owner is the highest admin: no one can remove them or revoke their key, and only the owner can remove moderators or hand out moderator keys. There is one owner.",
				new EventRequest { Action = EventRequest.TakeOwnership }));
			box.Children.Add(Row(own, Note("This server has no owner yet.")));
		}
		bool mayLead = desk.IsOwner || !desk.HasOwner;
		CheckBox lead = new CheckBox { Content = "Moderator (may manage staff below them)", IsVisible = mayLead };
		Button make = new Button { Content = "Make a coordinator key" };
		make.Click += async (object? _, RoutedEventArgs _) => await Busy(async () =>
		{
			EventReply reply = await _source.AskAsync(new EventRequest { Action = EventRequest.MakeCoordinatorKey, Lead = lead.IsChecked == true });
			if (reply.Ok && reply.Key != null)
			{
				_madeKey = reply.Key;
				Say("Key made - it is shown once. It becomes theirs when they first use it (within 30 days) and signs them in on any PC until revoked.", bad: false);
				Redraw(force: true);
			}
			else Say(reply.Error ?? "The server said no.", bad: true);
		});
		box.Children.Add(Row(make, lead));
		if (_madeKey != null)
		{
			string shown = _madeKey;
			Button copy = new Button { Content = "Copy" };
			copy.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (Clipboard != null)
				{
					await Clipboard.SetTextAsync(shown);
					Say("Coordinator key copied - send it privately.", bad: false);
				}
			};
			box.Children.Add(Row(new TextBlock { Text = shown, FontFamily = Mono, FontSize = 17.0, FontWeight = FontWeight.Bold, Foreground = Accent }, copy));
		}
		box.Children.Add(new TextBlock { Text = "Coordinators", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
		foreach (DeskCoordinator c in desk.Coordinators)
		{
			bool me = c.Uuid == desk.Uuid;
			Ellipse dot = new Ellipse { Width = 8.0, Height = 8.0, Fill = c.Online ? Good : Dim };
			string role = c.Owner ? "owner" : c.Lead ? "moderator" : "staff";
			List<Control> row = new List<Control> { dot, new TextBlock { Text = c.Name + (me ? "  (you, this Uplink)" : ""), Width = 260.0, FontWeight = FontWeight.SemiBold }, Note(role + (c.Online ? " · online" : "")) };
			bool mayRemove = !me && !c.Owner && (!c.Lead || desk.IsOwner || !desk.HasOwner);
			if (mayRemove)
			{
				string uuid = c.Uuid;
				row.Add(Act("Remove…", accent: false, async () => await Confirm($"Remove {c.Name} ({role})? Their key is revoked and they lose Race Control; they keep their racer login. Their events stay; you can still run them.",
					new EventRequest { Action = EventRequest.RemoveCoordinator, Uuid = uuid })));
			}
			box.Children.Add(Row(row.ToArray()));
		}
		if (desk.Coordinators.Count(c => c.Name == desk.Name) > 1)
		{
			box.Children.Add(Note("Two entries with your name? One is an older login. Keep the one marked (you, this Uplink) and remove the other."));
		}
		List<DeskKey> keys = desk.Keys.Where(k => !k.Revoked && !k.Expired && (!k.Owner || desk.IsOwner)).ToList();
		if (keys.Count > 0)
		{
			box.Children.Add(new TextBlock { Text = "Keys", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
			foreach (DeskKey k in keys.Take(15))
			{
				string state = k.Revoked ? "revoked" : k.UsedBy != null ? $"{k.UsedBy}'s key" + (k.HolderUuid == desk.Uuid ? " (yours)" : "") : k.Expired ? "never used, lapsed" : "not used yet";
				string kind = k.Owner ? "owner key" : k.Lead ? "moderator key" : "staff key";
				List<Control> row = new List<Control>
				{
					new TextBlock { Text = "…" + k.Ends, FontFamily = Mono, Width = 70.0 },
					new TextBlock { Text = kind, Width = 110.0, FontSize = 12.0 },
					Note($"{state} · made {k.MadeUtc.ToLocalTime():d MMM} by {k.MadeBy}")
				};
				bool holderIsOwner = desk.Coordinators.Any(c => c.Owner && c.Uuid == k.HolderUuid);
				bool holderIsModerator = desk.Coordinators.Any(c => c.Lead && c.Uuid == k.HolderUuid);
				bool mayRevoke = !k.Revoked && !k.Expired && !k.Owner && !holderIsOwner && k.HolderUuid != desk.Uuid
					&& (!(k.Lead || holderIsModerator) || desk.IsOwner || !desk.HasOwner);
				if (mayRevoke)
				{
					string id = k.Id;
					string who = k.UsedBy ?? "nobody yet";
					row.Add(Act("Revoke…", accent: false, async () => await Confirm($"Revoke the key ending {k.Ends} ({who})? It stops working everywhere" + (k.UsedBy != null ? $", and {k.UsedBy} is no longer staff." : "."), new EventRequest { Action = EventRequest.RevokeKey, Key = id })));
				}
				box.Children.Add(Row(row.ToArray()));
			}
		}
		_staff.Children.Add(box);
	}

	// ───────────────────────── helpers

	private async Task Ask(EventRequest request)
	{
		await Busy(async () =>
		{
			EventReply reply = await _source.AskAsync(request);
			Say(reply.Ok ? (reply.Detail ?? "Done.") : (reply.Error ?? "The server said no."), !reply.Ok);
		});
	}

	private async Task Confirm(string question, EventRequest request)
	{
		if (await AreYouSure(question)) await Ask(request);
	}

	private async Task<bool> AreYouSure(string question)
	{
		Window dialog = new Window { Title = "Interstellar Uplink", Width = 420.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		bool answer = false;
		Button yes = new Button { Content = "Yes" };
		yes.Classes.Add("accent");
		Button no = new Button { Content = "No" };
		yes.Click += (object? _, RoutedEventArgs _) => { answer = true; dialog.Close(); };
		no.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		StackPanel p = new StackPanel { Margin = new Thickness(16.0), Spacing = 12.0 };
		p.Children.Add(new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap });
		p.Children.Add(Row(yes, no));
		dialog.Content = p;
		if (TopLevel.GetTopLevel(this) is Window owner) await dialog.ShowDialog(owner);
		else return false;
		return answer;
	}

	private async Task Busy(Func<Task> work)
	{
		if (_busy) return;
		_busy = true;
		try
		{
			Say("…", bad: false);
			await work();
		}
		finally
		{
			_busy = false;
		}
	}

	private void Say(string text, bool bad)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Dim;
	}

	private Button Act(string text, bool accent, Func<Task> work)
	{
		Button b = new Button { Content = text };
		if (accent) b.Classes.Add("accent");
		b.Click += async (object? _, RoutedEventArgs _) => await work();
		return b;
	}

	private static string Clock(TimeSpan t) => t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss", CultureInfo.InvariantCulture) : t.ToString(@"m\:ss", CultureInfo.InvariantCulture);

	private static string Elapsed(long ms)
	{
		TimeSpan t = TimeSpan.FromMilliseconds(ms);
		return t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss\.f", CultureInfo.InvariantCulture) : t.ToString(@"m\:ss\.f", CultureInfo.InvariantCulture);
	}

	private static Border Card() => RouteBarLook.Panel();

	private static StackPanel Section(string title)
	{
		StackPanel box = new StackPanel { Spacing = 6.0, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };
		box.Children.Add(new TextBlock { Text = title, FontSize = 12.0, FontWeight = FontWeight.Bold, Opacity = 0.9 });
		return box;
	}

	private static TextBlock Label(string text) => new TextBlock { Text = text, Width = 110.0, VerticalAlignment = VerticalAlignment.Center };

	private static TextBlock Note(string text) => new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = Dim, VerticalAlignment = VerticalAlignment.Center };

	/// <summary>Controls side by side; they wrap onto the next line rather than run off the window's edge.</summary>
	private static WrapPanel Row(params Control[] items)
	{
		WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in items)
		{
			c.VerticalAlignment = VerticalAlignment.Center;
			c.Margin = new Thickness(c.Margin.Left, c.Margin.Top, c.Margin.Right + 8.0, c.Margin.Bottom + 2.0);
			row.Children.Add(c);
		}
		return row;
	}

	private static void Place(Grid grid, Control control, int column)
	{
		Grid.SetColumn(control, column);
		grid.Children.Add(control);
	}
}

/// <summary>The Events window: the event desk on its own (drivers link; coordinators make and run events).</summary>
public sealed class EventsWindow : Window
{
	private static EventsWindow? _open;
	private readonly EventDeskView _view;

	/// <summary>Opens the Events window (or brings it forward) for the panel's window.</summary>
	public static void Open(Control from)
	{
		if (TopLevel.GetTopLevel(from) is not Window { DataContext: ShellViewModel shell } owner)
		{
			return;
		}
		if (_open != null && _open.IsVisible)
		{
			_open.Activate();
			return;
		}
		_open = new EventsWindow(new ShellEventDeskSource(shell));
		_open.Closed += (object? _, EventArgs _) => _open = null;
		_open.Show(owner);
	}

	public EventsWindow(IEventDeskSource source, string? select = null)
	{
		Title = "Uplink · Events";
		Width = 860.0;
		Height = 760.0;
		MinWidth = 700.0;
		WindowMemory.FitToScreen(this);
		Content = _view = new EventDeskView(source, select);
	}

	/// <summary>Opens the New event form (the preview uses it).</summary>
	public void ShowNewEvent() => _view.ShowNewEvent();

	public void ShowEditor(string eventId) => _view.ShowEditor(eventId);

	public void ScrollTo(double y) => _view.ScrollTo(y);

	public void ScrollTableRight() => _view.ScrollTableRight();
}

/// <summary>What the Events window needs (the real panel, or made-up data for the preview).</summary>
public interface IEventDeskSource
{
	EventDeskState? Desk { get; }
	bool Connected { get; }
	/// <summary>Whether this Co-Driver has a login (pairing) for the server.</summary>
	bool HasAccount { get; }
	IReadOnlyList<RouteLayer> Routes { get; }
	IReadOnlyList<MapDefinition> Tracks { get; }
	event Action? Changed;
	Task<EventReply> AskAsync(EventRequest request);
	Task<(bool Ok, string Message)> LinkWithoutAccountAsync(string key, string name);
	Task<(bool Ok, string Message)> ClaimWithoutAccountAsync(string key, string name, string? passphrase = null);
	Task ConfirmReadyAsync();
	/// <summary>The server's web address (https://…), or null.</summary>
	string? ServerAddress { get; }
	/// <summary>Check Server Uplink: each step, passed or not.</summary>
	Task<IReadOnlyList<(bool Ok, string Text)>> CheckUplinkAsync();
	/// <summary>An HTTPS GET on the server (a path like /api/…); null when it fails.</summary>
	Task<byte[]?> GetAsync(string path);
	/// <summary>An HTTPS POST of raw bytes (an Industry run's screenshot); whether it worked and the server's answer.</summary>
	Task<(bool Ok, string Message)> PostAsync(string path, byte[] body);
	/// <summary>This Co-Driver's login as a full pairing string, or null.</summary>
	string? LoginKey { get; }
	/// <summary>Signs in with a login key (a pairing string) from another Co-Driver.</summary>
	Task<(bool Ok, string Message)> UseLoginKeyAsync(string pairing);
	/// <summary>Opens the live link with the saved login if it is down (whatever the racer mode); true once connected.</summary>
	Task<bool> EnsureConnectedAsync();
}

/// <summary>The real panel behind the Events window.</summary>
public sealed class ShellEventDeskSource : IEventDeskSource, ITrackLibrarySource
{
	private readonly ShellViewModel _shell;

	public ShellEventDeskSource(ShellViewModel shell)
	{
		_shell = shell;
		_shell.Core.EventDeskUpdated += () => Changed?.Invoke();
		_shell.TrackLibraryChanged += () => TracksChanged?.Invoke();
	}

	// v2.1: Race Control's Track Library.
	public IReadOnlyList<RaceControlTrack> OfficialTracks => _shell.OfficialTracks;
	public bool IsStaff => _shell.IsStaff;
	public event Action? TracksChanged;
	public Task<string?> SendRouteAsync(RouteLayer route) => _shell.SendRouteToRaceControlAsync(route);
	public Task<string?> RemoveAsync(Guid trackId) => _shell.RemoveRaceControlTrackAsync(trackId);
	public Task<string> RefreshAsync() => _shell.RefreshRaceControlTracksAsync();
	public Vec3? HereKm() => _shell.LatestLocalKm();

	public EventDeskState? Desk => _shell.Core.IsConnected ? _shell.Core.EventDesk : null;
	public bool Connected => _shell.Core.IsConnected;
	/// <summary>A login is kept once Co-Driver has connected with it (the pairing box is emptied then).</summary>
	public bool HasAccount => _shell.Core.StoredPairing.Length > 0 || !string.IsNullOrWhiteSpace(_shell.Core.Pairing);

	/// <summary>This Co-Driver's login as a full pairing string (account:key:certificate), to sign in as the same person elsewhere.</summary>
	public string? LoginKey
	{
		get
		{
			string stored = _shell.Core.StoredPairing;
			if (stored.Length == 0) return null;
			string? fp = _shell.Core.FixedCores.Count > 0 ? _shell.Core.FixedCores[0].Fingerprint : _shell.Core.Fingerprint;
			return string.IsNullOrWhiteSpace(fp) ? stored : stored + ":" + fp;
		}
	}

	public async Task<(bool Ok, string Message)> UseLoginKeyAsync(string pairing)
	{
		if (!RacerCredential.TryParsePairingString(pairing.Trim(), out RacerCredential _, out string error)) return (false, "That isn't a login key: " + error);
		_shell.Core.Pairing = pairing.Trim();
		await _shell.Core.ConnectCommand.ExecuteAsync(null);
		for (int i = 0; i < 20 && !_shell.Core.IsConnected; i++) await Task.Delay(500);
		return _shell.Core.IsConnected ? (true, "Signed in with your login key.") : (false, "Saved, but not connected yet - press Check Server Uplink.");
	}
	public IReadOnlyList<RouteLayer> Routes => _shell.Routes.All;
	public IReadOnlyList<MapDefinition> Tracks => _shell.TracksForEvents;
	public event Action? Changed;
	public Task<EventReply> AskAsync(EventRequest request) => _shell.Core.EventAsync(request);
	public Task<bool> EnsureConnectedAsync() => _shell.Core.EnsureConnectedAsync();
	public Task<(bool Ok, string Message)> LinkWithoutAccountAsync(string key, string name) => _shell.Core.LinkEventWithoutAccountAsync(key, name);
	public Task<(bool Ok, string Message)> ClaimWithoutAccountAsync(string key, string name, string? passphrase = null) => _shell.Core.ClaimCoordinatorWithoutAccountAsync(key, name, passphrase);
	public Task ConfirmReadyAsync() => _shell.ConfirmReadyAsync();
	public string? ServerAddress => _shell.Core.ServerWebAddress;

	private static readonly System.Net.Http.HttpClient Http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(20) };

	public async Task<byte[]?> GetAsync(string path)
	{
		if (ServerAddress is not { } web) return null;
		try
		{
			using var response = await Http.GetAsync(web + path);
			return response.IsSuccessStatusCode ? await response.Content.ReadAsByteArrayAsync() : null;
		}
		catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException)
		{
			return null;
		}
	}

	private static readonly System.Net.Http.HttpClient Upload = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(120) };

	public async Task<(bool Ok, string Message)> PostAsync(string path, byte[] body)
	{
		if (ServerAddress is not { } web) return (false, "no server set up");
		try
		{
			using var content = new System.Net.Http.ByteArrayContent(body);
			content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
			using var response = await Upload.PostAsync(web + path, content);
			string text = await response.Content.ReadAsStringAsync();
			if (response.IsSuccessStatusCode) return (true, "sent");
			try { using var doc = System.Text.Json.JsonDocument.Parse(text); if (doc.RootElement.TryGetProperty("error", out var e)) return (false, e.GetString() ?? "refused"); }
			catch (System.Text.Json.JsonException) { }
			return (false, $"the server answered {(int)response.StatusCode}");
		}
		catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException)
		{
			return (false, ex.Message);
		}
	}

	/// <summary>A plain TCP connect to the live link's port (nothing is sent), to tell a blocked port from a refused login.</summary>
	private static async Task<bool> PortAnswersAsync(string host, int port)
	{
		try
		{
			using var tcp = new System.Net.Sockets.TcpClient();
			using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(4));
			await tcp.ConnectAsync(host, port, cts.Token);
			return tcp.Connected;
		}
		catch (Exception ex) when (ex is System.Net.Sockets.SocketException or OperationCanceledException or ArgumentException)
		{
			return false;
		}
	}

	public async Task<IReadOnlyList<(bool Ok, string Text)>> CheckUplinkAsync()
	{
		var lines = new List<(bool, string)>();
		string? web = ServerAddress;
		if (web == null)
		{
			lines.Add((false, "No server set up in this Uplink - download it from your server's page, or set it on SETUP."));
			return lines;
		}
		lines.Add((true, "Server: " + web));
		var watch = System.Diagnostics.Stopwatch.StartNew();
		string? fingerprint = null;
		try
		{
			using var health = await Http.GetAsync(web + "/api/health");
			long ms = watch.ElapsedMilliseconds;
			string body = await health.Content.ReadAsStringAsync();
			lines.Add((health.IsSuccessStatusCode, health.IsSuccessStatusCode ? $"Web (HTTPS): answering in {ms} ms" : $"Web (HTTPS): the server answered {(int)health.StatusCode}"));
			using var core = await Http.GetAsync(web + "/api/core");
			using var doc = System.Text.Json.JsonDocument.Parse(await core.Content.ReadAsStringAsync());
			fingerprint = doc.RootElement.TryGetProperty("fingerprint", out var f) ? f.GetString() : null;
		}
		catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
		{
			lines.Add((false, "Web (HTTPS): not reachable - " + ex.Message));
		}
		string? pinned = LoginKey?.Split(':') is { Length: 3 } parts ? parts[2] : null;
		if (fingerprint != null && pinned != null)
			lines.Add((string.Equals(fingerprint, pinned, StringComparison.OrdinalIgnoreCase), string.Equals(fingerprint, pinned, StringComparison.OrdinalIgnoreCase)
				? "Certificate: matches the one your login trusts"
				: "Certificate: DIFFERENT from the one your login trusts - is this the right server?"));
		if (!HasAccount)
		{
			lines.Add((false, "Login: none yet - unlock with a coordinator key, or link to an event"));
			return lines;
		}
		// Race Control connects on its own, whatever the racer mode (v1.1); then say why if it still isn't up.
		if (!Connected) await EnsureConnectedAsync();
		(string liveHost, int livePort) = _shell.Core.LiveEndpoint;
		bool portOpen = Connected || await PortAnswersAsync(liveHost, livePort);
		lines.Add(ConnectPolicy.LiveLink(livePort, portOpen, Connected, _shell.Core.IsRejected));
		if (Connected)
		{
			watch.Restart();
			var pong = await AskAsync(new EventRequest { Action = EventRequest.Ping });
			long rtt = watch.ElapsedMilliseconds;
			if (pong.Ok && pong.ServerUtc is { } at)
			{
				double offset = (at - DateTime.UtcNow.AddMilliseconds(-rtt / 2.0)).TotalSeconds;
				lines.Add((rtt < 1500, $"Round trip: {rtt} ms"));
				lines.Add((Math.Abs(offset) < 2, $"Clock: {(Math.Abs(offset) < 0.5 ? "in step with the server" : $"{offset:+0.0;-0.0} s from the server")}"));
			}
			else lines.Add((false, "Round trip: no answer - " + (pong.Error ?? "?")));
			var desk = Desk;
			lines.Add((desk?.IsCoordinator == true, desk?.IsCoordinator == true ? $"Signed in as {desk.Name} - {(desk.IsLead ? "lead coordinator" : "coordinator")}" : "Signed in, not a coordinator yet - unlock with a coordinator key"));
		}
		return lines;
	}
}
