using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Uplink.Panel.RallyCards;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1.3 Touch Deck race pages (owner, 31 Dec 2026).
/// Racer: the event, Ready and Take Back, the countdown and running time with the checkpoints the server logged, Finish
/// when the event lets drivers end their own run, and the panels the event allows (Turn Arrow, Rally Cards).
/// Race Control (staff): the event's state and drivers, Ping Racers, Start and Stop, Hold, Red Flag and Continue, End,
/// and DNF or a penalty for a driver. Every button that changes the event takes a second tap to confirm, because a
/// dialog would take focus from the game. Nothing here sends anything to the game.
/// </summary>
public sealed class DeckRace : StackPanel
{
	/// <summary>The Turn Arrow for the deck, kept up to date by the main window (it owns the route data).</summary>
	public static Control? TurnContent { get; set; }
	/// <summary>Whether a deck on screen wants the Turn Arrow, so the main window keeps it fed.</summary>
	public static bool WantsTurn => _turnUsers > 0;
	private static int _turnUsers;

	private readonly ShellViewModel _shell;
	private readonly IEventDeskSource? _desk;
	private readonly bool _racer, _control, _turn, _rally;
	private readonly double _size;
	private readonly List<Action> _refresh = new();
	private string _shape = "";
	private string? _picked; // the event Race Control works on
	private string? _driver; // the driver chosen for DNF or a penalty
	private string _said = "";
	private long _saidUntil;

	public DeckRace(ShellViewModel shell, IEventDeskSource? desk, TouchDeckSettings s)
	{
		_shell = shell;
		_desk = desk;
		_racer = s.Race.Contains("racer");
		_control = s.Race.Contains("control");
		_turn = s.RacePanels.Contains("turn");
		_rally = s.RacePanels.Contains("rallycards");
		_size = 64 * s.Scale;
		Spacing = 12;
		if (_racer && _turn)
		{
			AttachedToVisualTree += (_, _) => _turnUsers++;
			DetachedFromVisualTree += (_, _) => _turnUsers = Math.Max(0, _turnUsers - 1);
		}
	}

	private static IBrush B(Color c) => new ImmutableSolidColorBrush(c);
	private static Color Inst => Color.FromUInt32(TelemetryTheme.Current.Instrument);
	private static Color Acc => Color.FromUInt32(TelemetryTheme.Current.Accent);
	private static readonly Color Green = Color.FromRgb(46, 204, 113), Amber = Color.FromRgb(255, 176, 32), Red = Color.FromRgb(230, 57, 70);
	private static IBrush Muted => B(Color.FromUInt32(TelemetryTheme.Muted));
	private DateTime Now => _desk?.Desk is { ServerUtc: var at } && at != default ? at : DateTime.UtcNow;

	private void Say(string text) { _said = text; _saidUntil = Environment.TickCount64 + 6000; }

	/// <summary>A big touch button. With <paramref name="confirm"/>, the first tap arms it ("Tap again") for 4 s.</summary>
	private Border Big(string icon, string name, Func<Task> run, Func<bool> enabled, Color color, string? confirm = null)
	{
		var label = new TextBlock { Text = name.ToUpperInvariant(), FontSize = 10.5, FontWeight = FontWeight.Bold, LetterSpacing = 0.6, HorizontalAlignment = HorizontalAlignment.Center, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, MaxWidth = _size * 2 };
		var iv = new IconView(icon, 24, Brushes.White) { HorizontalAlignment = HorizontalAlignment.Center };
		var b = new Border
		{
			MinWidth = _size * 1.3, MinHeight = _size, Padding = new Thickness(10, 6), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1.5),
			Margin = new Thickness(0, 0, 8, 8), Cursor = new Cursor(StandardCursorType.Hand),
			Child = new StackPanel { Spacing = 4, VerticalAlignment = VerticalAlignment.Center, Children = { iv, label } }
		};
		long armedUntil = 0;
		void Paint()
		{
			bool on = enabled();
			bool armed = Environment.TickCount64 < armedUntil;
			b.Opacity = on ? 1 : 0.35;
			b.BorderBrush = B(color);
			b.Background = armed ? B(color) : new SolidColorBrush(Color.FromArgb(30, color.R, color.G, color.B));
			IBrush fg = armed ? Brushes.Black : Brushes.White;
			label.Foreground = fg;
			iv.Brush = armed ? Brushes.Black : B(color);
			label.Text = armed ? "TAP AGAIN TO " + name.ToUpperInvariant() : name.ToUpperInvariant();
		}
		b.PointerPressed += async (_, e) =>
		{
			e.Handled = true;
			if (!enabled()) return;
			if (confirm != null && Environment.TickCount64 >= armedUntil)
			{
				armedUntil = Environment.TickCount64 + 4000;
				Say(confirm);
				Paint();
				return;
			}
			armedUntil = 0;
			Paint();
			try { await run(); }
			catch (Exception ex) { Say(name + ": " + ex.Message); }
		};
		ToolTip.SetTip(b, confirm ?? name);
		_refresh.Add(Paint);
		Paint();
		return b;
	}

	private async Task Ask(EventRequest request, string done)
	{
		if (_desk == null) { Say("Not connected to the server."); return; }
		EventReply reply = await _desk.AskAsync(request);
		Say(reply.Ok ? done : (reply.Error ?? "The server said no."));
	}

	private static Border Card(string title, Control inner, Color edge) => new Border
	{
		Background = new SolidColorBrush(Color.FromArgb(170, 10, 18, 24)), BorderBrush = B(edge), BorderThickness = new Thickness(0, 3, 0, 0), CornerRadius = new CornerRadius(4), Padding = new Thickness(12),
		Child = new StackPanel { Spacing = 8, Children = { new TextBlock { Text = title, FontSize = 11, FontWeight = FontWeight.Bold, LetterSpacing = 1.6, Foreground = B(edge) }, inner } }
	};

	private LinkedEvent? MyEvent() => _desk?.Desk?.Linked.Where(l => l.Phase != EventPhases.Finished).OrderBy(l => l.StartUtc ?? DateTime.MaxValue).FirstOrDefault();

	private List<DeskEvent> StaffEvents() => _desk?.Desk is { IsCoordinator: true } d ? d.Events.Where(e => e.Phase != EventPhases.Finished).ToList() : new();

	private static string PhaseText(string phase) => phase switch
	{
		EventPhases.Setup => "Setup",
		EventPhases.ReadyCheck => "Ready check",
		EventPhases.Started => "Running",
		EventPhases.Stopped => "Stopped",
		EventPhases.Finished => "Finished",
		_ => phase
	};

	/// <summary>Builds again when what's shown changes shape; otherwise only repaints. Called on the deck's tick.</summary>
	public void Refresh()
	{
		LinkedEvent? mine = MyEvent();
		var staff = StaffEvents();
		if (_picked == null || staff.All(e => e.Id != _picked)) _picked = staff.FirstOrDefault()?.Id;
		DeskEvent? pe = staff.FirstOrDefault(e => e.Id == _picked);
		string shape = $"{mine?.EventId}|{mine?.Phase}|{mine?.FinishBy}|{mine?.RallyCards}|{string.Join(",", mine?.HiddenPanels ?? new())}|{_shell.Core.PanelBlockedBy("turn")}|{_shell.Core.PanelBlockedBy("rallycards")}"
			+ $"|{TurnContent != null}|{pe?.Id}|{pe?.Phase}|{pe?.Paused}|{pe?.ResumeUtc}|{staff.Count}|{string.Join(",", pe?.Entrants.Select(x => x.Name + x.State) ?? Array.Empty<string>())}|{_driver}";
		if (shape != _shape) { _shape = shape; Build(mine, pe, staff); }
		foreach (Action a in _refresh) a();
	}

	private void Build(LinkedEvent? mine, DeskEvent? pe, List<DeskEvent> staff)
	{
		_refresh.Clear();
		Children.Clear();
		var said = new TextBlock { FontSize = 12.5, Foreground = B(Acc), TextWrapping = TextWrapping.Wrap };
		_refresh.Add(() => { said.Text = Environment.TickCount64 < _saidUntil ? _said : ""; said.IsVisible = said.Text.Length > 0; });
		Children.Add(said);
		if (_racer) Children.Add(RacerCard(mine));
		if (_control) Children.Add(ControlCard(pe, staff));
	}

	// ───────────────────────── racer

	private Control RacerCard(LinkedEvent? l)
	{
		var inner = new StackPanel { Spacing = 10 };
		// The event.
		var info = new TextBlock { FontSize = 13, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap };
		var sub = new TextBlock { FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
		inner.Children.Add(new StackPanel { Spacing = 2, Children = { info, sub } });
		_refresh.Add(() =>
		{
			if (l == null) { info.Text = "No event linked. Enter one under Race ▸ Event."; sub.Text = ""; return; }
			info.Text = l.EventName + "  ·  " + PhaseText(l.Phase);
			var bits = new List<string>();
			if (l.Of > 0) bits.Add($"Start {l.Order} of {l.Of}");
			if (l.HeatCount > 1) bits.Add($"Heat {l.Heat} of {l.HeatCount}");
			if (l.StartUtc is { } st)
			{
				TimeSpan left = st - Now;
				bits.Add(left <= TimeSpan.Zero ? "started " + st.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture)
					: left.TotalDays >= 1 ? "starts " + st.ToLocalTime().ToString("ddd d MMM, HH:mm", CultureInfo.InvariantCulture)
					: left.TotalHours >= 1 ? $"starts in {(int)left.TotalHours} h {left.Minutes:00} min"
					: $"starts in {(int)left.TotalMinutes}:{left.Seconds:00}");
			}
			if (l.Coordinator.Length > 0) bits.Add("Race control: " + l.Coordinator);
			if (l.TeamName is { Length: > 0 } t) bits.Add("Team " + t);
			if (l.DeckName is { Length: > 0 } dk) bits.Add("Deck " + dk);
			sub.Text = string.Join("  ·  ", bits);
		});
		// The countdown and the running time, as the race panel on the game shows them.
		var top = new TextBlock { FontSize = 13, FontWeight = FontWeight.Bold, LetterSpacing = 1, HorizontalAlignment = HorizontalAlignment.Center };
		var big = new TextBlock { FontSize = 58, FontWeight = FontWeight.ExtraBold, HorizontalAlignment = HorizontalAlignment.Center, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace") };
		var bottom = new TextBlock { FontSize = 13, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center };
		var edge = new Border { Height = 4, CornerRadius = new CornerRadius(2) };
		inner.Children.Add(new Border { Background = new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)), CornerRadius = new CornerRadius(4), Padding = new Thickness(10, 6), Child = new StackPanel { Spacing = 2, Children = { edge, top, big, bottom } } });
		_refresh.Add(() =>
		{
			var core = _shell.Core;
			RacerRun? run = core.IsConnected ? core.Run : null;
			DateTime now = DateTime.UtcNow + (run != null && run.ServerUtc != default ? run.ServerUtc - core.RunReceivedUtc : TimeSpan.Zero);
			RacePanelView? v = RacePanel.For(run, now, core.LastStandbyUtc, "Ctrl+" + _shell.CurrentSettings.ReadyHotkey);
			if (v == null) { top.Text = "NO RACE YET"; big.Text = "--:--"; bottom.Text = core.Countdown; edge.Background = B(Inst); big.Foreground = Muted; top.Foreground = Muted; return; }
			Color tone = v.Tone switch
			{
				RaceTone.Ready or RaceTone.Go or RaceTone.Confirmed or RaceTone.Done => Green,
				RaceTone.Standby => Amber,
				RaceTone.Count or RaceTone.Out => Red,
				_ => Inst
			};
			top.Text = v.Top;
			big.Text = v.Big;
			bottom.Text = v.Bottom;
			top.Foreground = B(tone);
			big.Foreground = v.Tone == RaceTone.Running ? Brushes.White : B(tone);
			edge.Background = v.Flash && now.Millisecond < 500 ? Brushes.White : B(tone);
		});
		// Ready, Take Back, Finish.
		var row = new WrapPanel();
		row.Children.Add(Big("check", "I'm Ready", async () => { await (_desk?.ConfirmReadyAsync() ?? _shell.ConfirmReadyAsync()); Say("Ready sent."); },
			() => _shell.Core.CanConfirmReady && !_shell.Core.HasConfirmedReady, Green));
		row.Children.Add(Big("undo", "Take Back", async () => { await _shell.Core.WithdrawReadyCommand.ExecuteAsync(null); Say("Ready taken back."); },
			() => _shell.Core.HasConfirmedReady, Amber));
		if (l is { Phase: EventPhases.Started, FinishBy: EventClock.EndRacer })
			row.Children.Add(Big("flag", "Finish", () => Ask(new EventRequest { Action = EventRequest.FinishMe, EventId = l.EventId }, "Run ended: your time stopped."),
				() => true, Acc, "End your run now? Your time stops and you can't take it back."));
		inner.Children.Add(row);
		// The panels the event allows.
		var extras = new WrapPanel();
		if (_turn)
		{
			if (_shell.Core.PanelBlockedBy("turn") is { } ev) extras.Children.Add(Note("Turn Arrow is off for " + ev + "."));
			else if (TurnContent is { } turn)
			{
				if (turn.Parent is ContentControl old) old.Content = null;
				extras.Children.Add(new Border { Margin = new Thickness(0, 0, 12, 12), Child = new ContentControl { Content = turn } });
			}
		}
		if (_rally)
		{
			if (_shell.Core.PanelBlockedBy("rallycards") is { } ev) extras.Children.Add(Note("Rally Cards are off for " + ev + "."));
			else if (l is { RallyCards: false }) extras.Children.Add(Note("This event has no Rally Cards."));
			else extras.Children.Add(RallyBox());
		}
		if (extras.Children.Count > 0) inner.Children.Add(extras);
		return Card("RACE", inner, Inst);
	}

	private static TextBlock Note(string text) => new() { Text = text, FontSize = 12, Foreground = Muted, Margin = new Thickness(0, 0, 12, 8), TextWrapping = TextWrapping.Wrap, MaxWidth = 320 };

	private Control RallyBox()
	{
		var canvas = new RallyCardCanvas { Width = 240, Height = 240 };
		var frame = new Border { Background = Brushes.White, CornerRadius = new CornerRadius(4), Padding = new Thickness(4), Child = canvas };
		var empty = Note("No rally deck picked: choose one under Routes ▸ Rally Cards, or the event's deck.");
		var count = new TextBlock { FontSize = 12, FontWeight = FontWeight.Bold, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0) };
		_refresh.Add(() =>
		{
			RallyCardsSettings s = RallyCardsSettings.Current;
			RallyDeck? deck = RallyDeckStore.Find(s.DeckId);
			int n = deck?.Cards.Count ?? 0;
			int at = Math.Clamp(s.Card, 0, Math.Max(0, n - 1));
			var card = n > 0 ? deck!.Cards[at] : null;
			if (!ReferenceEquals(canvas.Card, card)) { canvas.Card = card; canvas.InvalidateVisual(); }
			frame.IsVisible = n > 0;
			empty.IsVisible = n == 0;
			count.Text = n > 0 ? $"{at + 1} / {n}" : "";
		});
		var flip = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Children =
			{
				Big("undo", "Previous", () => { _shell.FlipRallyCard(-1); return Task.CompletedTask; }, () => true, Inst),
				count,
				Big("redo", "Next", () => { _shell.FlipRallyCard(1); return Task.CompletedTask; }, () => true, Inst)
			}
		};
		return new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 12, 12), Children = { frame, empty, flip } };
	}

	// ───────────────────────── race control

	private Control ControlCard(DeskEvent? e, List<DeskEvent> staff)
	{
		var inner = new StackPanel { Spacing = 10 };
		if (_desk?.Desk is not { IsCoordinator: true })
		{
			inner.Children.Add(Note("Race Control is for event staff: sign in with your coordinator key on the Race Control page."));
			inner.Children.Add(Big("flag", "Open Race Control", () => { AppShell.Current?.Show("racecontrol"); return Task.CompletedTask; }, () => true, Inst));
			return Card("RACE CONTROL", inner, Acc);
		}
		// Which event, when there are several.
		var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		if (staff.Count > 1)
		{
			head.Children.Add(Big("exit", "Previous Event", () => { Pick(staff, -1); return Task.CompletedTask; }, () => true, Inst));
			head.Children.Add(Big("cruise", "Next Event", () => { Pick(staff, 1); return Task.CompletedTask; }, () => true, Inst));
		}
		head.Children.Add(Big("flag", "Open Race Control", () => { AppShell.Current?.Show("racecontrol"); return Task.CompletedTask; }, () => true, Inst));
		inner.Children.Add(head);
		if (e == null)
		{
			inner.Children.Add(Note("No event that's running or being set up."));
			return Card("RACE CONTROL", inner, Acc);
		}
		var status = new TextBlock { FontSize = 15, FontWeight = FontWeight.Bold, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap };
		var status2 = new TextBlock { FontSize = 12, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
		inner.Children.Add(new StackPanel { Spacing = 2, Children = { status, status2 } });
		_refresh.Add(() =>
		{
			status.Text = e.Name + "  ·  " + PhaseText(e.Phase) + (e.Paused == PauseModes.Freeze ? "  ·  RED FLAG" : e.Paused == PauseModes.Hold ? "  ·  STARTS HELD" : "");
			status.Foreground = e.Paused == PauseModes.Freeze ? B(Red) : e.Paused != null ? B(Amber) : Brushes.White;
			string resume = e.ResumeUtc is { } r ? $"  ·  continuing in {Math.Max(0, (int)Math.Ceiling((r - Now).TotalSeconds))} s" : "";
			status2.Text = $"{e.ReadyCount} of {e.LinkedCount} ready  ·  {e.Entrants.Count(x => x.State == "Racing")} racing  ·  {e.Entrants.Count(x => x.State == "Finished")} finished" + resume;
		});

		// The event's buttons: the same rules as the Race Control page.
		bool started = e.Phase == EventPhases.Started;
		var row = new WrapPanel();
		row.Children.Add(Big("bell", "Ping Racers", () => Ask(new EventRequest { Action = EventRequest.RequestReady, EventId = e.Id }, "Racers asked to mark ready."),
			() => e.Phase is EventPhases.Setup or EventPhases.ReadyCheck && e.LinkedCount > 0, Inst));
		if (!started)
		{
			bool all = e.ReadyCount == e.LinkedCount && e.LinkedCount > 0;
			row.Children.Add(Big("play", "Start Event", () => Ask(new EventRequest { Action = EventRequest.Start, EventId = e.Id }, "Event started."),
				() => e.Phase == EventPhases.ReadyCheck, Green,
				all ? "Start the event? The countdown begins for the drivers." : $"{e.LinkedCount - e.ReadyCount} driver(s) are not ready. Start anyway?"));
		}
		else
			row.Children.Add(Big("stop", "Stop Event", () => Ask(new EventRequest { Action = EventRequest.Stop, EventId = e.Id }, "Event stopped."),
				() => true, Red, "Stop the event now? Anyone still on the course is DNF, anyone not started DNS."));
		if (e.Paused != null && e.ResumeUtc == null)
			row.Children.Add(Big("play", "Continue", () => Ask(new EventRequest { Action = EventRequest.Resume, EventId = e.Id }, "Continuing: 10 s countdown."),
				() => true, Green, "Continue? A 10 s countdown, then clocks and starts carry on."));
		else
		{
			row.Children.Add(Big("pause", "Hold Starts", () => Ask(new EventRequest { Action = EventRequest.Pause, EventId = e.Id, Mode = PauseModes.Hold }, "Next starts held."),
				() => started && e.ResumeUtc == null, Amber, "Hold the next starts? Drivers racing carry on."));
		}
		if (e.Paused != PauseModes.Freeze)
			row.Children.Add(Big("warn", "Red Flag", () => Ask(new EventRequest { Action = EventRequest.Pause, EventId = e.Id, Mode = PauseModes.Freeze }, "RED FLAG: every clock stopped."),
				() => started && e.ResumeUtc == null, Red, "RED FLAG: stop every running clock and hold the starts?"));
		row.Children.Add(Big("check", "End Event", () => Ask(new EventRequest { Action = EventRequest.Finish, EventId = e.Id }, "Event ended: results saved."),
			() => e.Phase == EventPhases.Stopped, Acc, "End the event and save the results?"));
		inner.Children.Add(row);

		// Drivers: tap one, then DNF or a penalty.
		var list = new WrapPanel();
		foreach (DeskEntrant x in e.Entrants.Where(x => x.Linked).OrderBy(x => x.Order))
		{
			bool chosen = x.Name == _driver;
			string time = x.ElapsedMs is long ms ? RacePanel.Clock(ms) : "";
			var chip = new Border
			{
				Padding = new Thickness(10, 6), Margin = new Thickness(0, 0, 6, 6), CornerRadius = new CornerRadius(4), BorderThickness = new Thickness(1),
				BorderBrush = chosen ? B(Acc) : new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
				Background = chosen ? new SolidColorBrush(Color.FromArgb(60, Acc.R, Acc.G, Acc.B)) : new SolidColorBrush(Color.FromArgb(14, 255, 255, 255)),
				Cursor = new Cursor(StandardCursorType.Hand),
				Child = new StackPanel
				{
					Children =
					{
						new TextBlock { Text = $"{x.Order}. {x.Name}", FontSize = 12.5, FontWeight = FontWeight.SemiBold, Foreground = Brushes.White },
						new TextBlock { Text = x.State + (x.GateCount > 0 ? $"  {x.Gates}/{x.GateCount}" : "") + (time.Length > 0 ? "  " + time : "") + (x.PenaltyMs > 0 ? $"  +{x.PenaltyMs / 1000.0:0.#} s" : ""), FontSize = 11, Foreground = x.State == "Ready" ? B(Green) : Muted }
					}
				}
			};
			string name = x.Name;
			chip.PointerPressed += (_, ev) => { ev.Handled = true; _driver = _driver == name ? null : name; _shape = ""; };
			list.Children.Add(chip);
		}
		if (list.Children.Count == 0) list.Children.Add(Note("No drivers linked yet."));
		inner.Children.Add(list);
		if (_driver is { } d && e.Entrants.Any(x => x.Name == d))
		{
			var act = new WrapPanel();
			act.Children.Add(Big("exit", "DNF " + d, () => Ask(new EventRequest { Action = EventRequest.Dnf, EventId = e.Id, Name = d }, d + " marked DNF."), () => true, Red, $"Mark {d} as did not finish?"));
			// The server sets a driver's penalty (it replaces the one before), so these add to what they have.
			double had = (e.Entrants.First(x => x.Name == d).PenaltyMs) / 1000.0;
			foreach (int sec in new[] { 5, 10, 30 })
			{
				double total = had + sec;
				act.Children.Add(Big("clock", $"+{sec} s", () => Ask(new EventRequest { Action = EventRequest.Penalty, EventId = e.Id, Name = d, Seconds = total }, $"{d}: penalty now {total:0.#} s."),
					() => true, Amber, $"Add {sec} s to {d}'s penalty ({had:0.#} s now, {total:0.#} s after)?"));
			}
			if (had > 0)
				act.Children.Add(Big("undo", "Clear Penalty", () => Ask(new EventRequest { Action = EventRequest.Penalty, EventId = e.Id, Name = d, Seconds = 0 }, $"{d}: penalty cleared."),
					() => true, Inst, $"Clear {d}'s {had:0.#} s penalty?"));
			inner.Children.Add(act);
		}
		else inner.Children.Add(Note("Tap a driver for DNF or a penalty."));
		return Card("RACE CONTROL", inner, Acc);
	}

	private void Pick(List<DeskEvent> staff, int by)
	{
		int i = staff.FindIndex(x => x.Id == _picked);
		_picked = staff[((i < 0 ? 0 : i) + by + staff.Count) % staff.Count].Id;
		_driver = null;
		_shape = "";
	}
}
