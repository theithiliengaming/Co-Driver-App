using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race ▸ Race (v1.5): Enter Event and Register for New Event. Registering asks the event what it needs (solo or team, classes,
/// the registration window) and answers Registered or Failed with the reason; the event then shows under Home ▸ My Events.
/// Race Control ▸ Events ▸ + New Event asks the kind of event first.
/// </summary>
public sealed partial class EventDeskView
{
	/// <summary>Home ▸ My Events ▸ Edit: the key to open the registration form with on Race ▸ Race.</summary>
	public static string? PendingRegistrationKey;

	/// <summary>Previews (--kinds-preview): open + New Event's kind picker when Race Control first shows.</summary>
	public static bool PreviewKindPicker;

	private string _driverForm = "enter";
	private string? _regKey;
	private EventReply? _regLookup;
	private string? _regClass;
	private string? _regName;
	private (bool Ok, string Text)? _regResult;
	private IndustryPanel? _industryRacer;

	/// <summary>Industry Series keys look like IN-XXXX-XXXX; everything else is a race key (EV-…).</summary>
	internal static bool IsIndustryKey(string? key) => (key ?? "").Trim().StartsWith("IN", StringComparison.OrdinalIgnoreCase) && !(key ?? "").Trim().StartsWith("INV", StringComparison.OrdinalIgnoreCase);

	/// <summary>The Industry side for racers (join, the clock, logging runs), kept between redraws so typing isn't lost.</summary>
	private IndustryPanel IndustryRacer()
	{
		_industryRacer ??= new IndustryPanel(_source, staffSide: false);
		if (_industryRacer.Parent is Avalonia.Controls.Panel old) old.Children.Remove(_industryRacer);
		return _industryRacer;
	}

	/// <summary>An Industry key typed into either form: open the Industry join card with it.</summary>
	private void OpenIndustryKey(string? key)
	{
		_driverForm = "industry";
		IndustryRacer().JoinKey = (key ?? "").Trim().ToUpperInvariant();
		Redraw(force: true);
	}

	/// <summary>The two buttons at the top of the racer's side, and the form picked.</summary>
	private Control DriverForms(EventDeskState? desk, Control enterForm)
	{
		if (PendingRegistrationKey is { } pending)
		{
			PendingRegistrationKey = null;
			_driverForm = "register";
			_regKey = pending;
			_regLookup = null;
			_regResult = null;
			_ = LookUpRegistration();
		}
		Button enter = new Button { Content = "Enter Event" };
		Button register = new Button { Content = "Register for New Event" };
		(_driverForm == "register" ? register : enter).Classes.Add("accent");
		ToolTip.SetTip(enter, "Registered (or on race control's list)? Enter with the key and your name to get ready for the start.");
		ToolTip.SetTip(register, "Sign up for an event with its key while its registration is open.");
		enter.Click += (object? _, RoutedEventArgs _) => { _driverForm = "enter"; Redraw(force: true); };
		register.Click += (object? _, RoutedEventArgs _) => { _driverForm = "register"; Redraw(force: true); };
		StackPanel box = new StackPanel { Spacing = 8.0 };
		box.Children.Add(Row(enter, register));
		box.Children.Add(_driverForm == "register" ? RegisterForm(desk) : enterForm);
		// Industry Series events (v1.5): joined with the same key box; once in one, its card (clock, runs) shows here too.
		bool inIndustry = desk?.Industry.Any(v => v.MyTeamId != null) == true;
		if (_driverForm == "industry" || inIndustry)
		{
			box.Children.Add(new TextBlock { Text = "INDUSTRY SERIES", FontSize = 12.0, FontWeight = FontWeight.Bold, Foreground = Dim, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) });
			IndustryPanel industry = IndustryRacer();
			industry.Margin = new Thickness(-12.0, -6.0, -12.0, 0.0);
			box.Children.Add(industry);
		}
		return box;
	}

	private async Task LookUpRegistration()
	{
		if (EventKeys.Normalise(_regKey) == null) { _regResult = (false, "That is not an event key - it looks like EV-XXXX-XXXX."); Redraw(force: true); return; }
		EventReply reply = await _source.AskAsync(new EventRequest { Action = EventRequest.RegLookup, Key = _regKey });
		_regLookup = reply.Ok ? reply : null;
		_regResult = reply.Ok ? null : (false, reply.Error ?? "No event has that key.");
		_regClass = reply.Registration?.MyClass;
		// Teams use the team form below, looked up with the same key.
		if (reply.Ok && reply.Rules != null) { _teamKey = _regKey; _teamLookup = reply; }
		Redraw(force: true);
	}

	private static string When(DateTime? utc) => utc is { } t ? Uplink.Contracts.EventTime.Both(t) : "";

	/// <summary>Where the event's registration stands, in words.</summary>
	internal static string RegistrationWords(string state, DateTime? opens, DateTime? closes) => state switch
	{
		RegistrationStates.Open => closes is { } c ? $"Registration open until {When(c)}" : "Open registration (until race control closes it)",
		RegistrationStates.NotYet => $"Registration opens {When(opens)}",
		RegistrationStates.Closed => "Registration closed",
		_ => "No registration - race control lists the drivers"
	};

	private Control RegisterForm(EventDeskState? desk)
	{
		StackPanel box = new StackPanel { Spacing = 6.0 };
		TextBox key = new TextBox { Width = 170.0, Watermark = "EV-… or IN-…", FontFamily = Mono, Text = _regKey };
		Button look = new Button { Content = "Next" };
		look.Classes.Add("accent");
		look.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (IsIndustryKey(key.Text)) { OpenIndustryKey(key.Text); return; }
			_regKey = key.Text;
			_regResult = null;
			await Busy(LookUpRegistration);
		};
		box.Children.Add(Row(Label("Event key"), key, look));
		box.Children.Add(Note("Any event's key: races, rallies, flight courses and ultras (EV-…) or Industry Series (IN-…). It comes from race control (Discord, the event page); registering works while the event's registration is open."));

		if (_regLookup?.Registration is { } info)
		{
			Border card = Card();
			StackPanel inner = new StackPanel { Spacing = 6.0 };
			inner.Children.Add(new TextBlock { Text = info.EventName, FontWeight = FontWeight.Bold, FontSize = 15.5 });
			inner.Children.Add(Note($"{EventKinds.Label(info.Kind)} · {(info.TeamRules != null ? "team event" : "solo")} · run by {info.Coordinator} · {info.Registered} registered" + (info.MaxEntrants is { } max ? $" of {max}" : "")));
			bool open = info.State == RegistrationStates.Open;
			inner.Children.Add(new TextBlock { Text = RegistrationWords(info.State, info.OpensUtc, info.ClosesUtc), Foreground = open ? Accent : Warn, FontWeight = FontWeight.SemiBold });
			if (info.EntryOpensUtc is { } entryFrom) inner.Children.Add(Note($"Registered racers can enter from {When(entryFrom)}."));
			if (info.TeamRules != null)
			{
				if (desk?.Teams.Any(t => t.IAmCaptain) == true) inner.Children.Add(TeamEntryForm(desk));
				else inner.Children.Add(Note("A team registers through its captain. Make or join a team under Account ▸ Teams; the captain registers it here with this key."));
			}
			else if (info.MyName != null && (!open || info.Classes.Count == 0))
			{
				inner.Children.Add(Note($"You're registered as {info.MyName}" + (info.MyClass != null ? $" · {info.MyClass}" : "") + ". It's under Home ▸ My Events."));
			}
			else if (open)
			{
				TextBox name = new TextBox { Width = 220.0, Watermark = "your RSI handle", Text = info.MyName ?? _regName ?? desk?.Name, IsEnabled = info.MyName == null };
				name.TextChanged += (object? _, TextChangedEventArgs _) => _regName = name.Text;
				inner.Children.Add(Row(Label("Name"), name, Note(info.MyName == null ? "the same as your RSI handle" : "registered - the name can't change")));
				if (info.Classes.Count > 0)
				{
					ComboBox cls = new ComboBox { MinWidth = 200.0, PlaceholderText = "Pick a class" };
					foreach (string c in info.Classes) cls.Items.Add(new ComboBoxItem { Content = c, Tag = c });
					cls.SelectedIndex = info.Classes.FindIndex(c => string.Equals(c, _regClass, StringComparison.OrdinalIgnoreCase));
					cls.SelectionChanged += (object? _, SelectionChangedEventArgs _) => _regClass = (cls.SelectedItem as ComboBoxItem)?.Tag as string;
					inner.Children.Add(Row(Label("Class"), cls));
				}
				Button go = new Button { Content = info.MyName == null ? "Register" : "Save Changes" };
				go.Classes.Add("accent");
				go.Click += async (object? _, RoutedEventArgs _) => await Busy(async () =>
				{
					EventReply reply = await _source.AskAsync(new EventRequest { Action = EventRequest.Register, Key = _regKey, Name = name.Text, Class = _regClass });
					_regResult = (reply.Ok, reply.Ok ? reply.Detail ?? "Registered." : reply.Error ?? "The server said no.");
					if (reply.Ok) await LookUpRegistration();
					else Redraw(force: true);
				});
				inner.Children.Add(go);
			}
			card.Child = inner;
			box.Children.Add(card);
		}
		if (_regResult is { } result)
		{
			Border said = new Border
			{
				CornerRadius = new CornerRadius(Ui.Radius),
				Padding = new Thickness(12.0, 8.0),
				Background = UiTheme.Brush(result.Ok ? 0x2233D17Au : 0x22FF5F6Du),
				BorderBrush = UiTheme.Brush(result.Ok ? 0xFF33D17Au : 0xFFFF5F6Du),
				BorderThickness = new Thickness(1.0),
				Child = new TextBlock { Text = (result.Ok ? "✓ Registered - " : "✕ Registration Failed - ") + Uplink.Contracts.EventTime.WithMine(result.Text), TextWrapping = TextWrapping.Wrap, FontWeight = FontWeight.SemiBold }
			};
			box.Children.Add(said);
		}
		return box;
	}

	// ───────────────────────── Race Control: the kind of event first

	/// <summary>+ New Event: which kind of event, then its form.</summary>
	private void OpenKindPicker()
	{
		_editing = true;
		_eventArea.Children.Clear();
		_eventArea.Children.Add(KindPicker());
		Redraw(force: true);
	}

	private Control KindPicker()
	{
		Border card = Card();
		StackPanel box = new StackPanel { Spacing = 12.0 };
		box.Children.Add(new TextBlock { Text = "NEW EVENT · WHAT KIND?", FontSize = 13.0, FontWeight = FontWeight.Bold, Foreground = Accent });
		box.Children.Add(Note("Pick the kind of event first; the form for it follows."));
		(string Kind, string Glyph, string Note)[] kinds =
		{
			(EventKinds.Rally, "🏁", "A course of gates driven on the ground, from one of your routes: staggered, together or in heats."),
			(EventKinds.FlightSprint, "✈", "A flight course flown against the clock."),
			(EventKinds.FlightPyro, "🔥", "A Pyromaniac flight course race."),
			(EventKinds.Ultra, "⛰", "Ultra Marathon - the Exo Terra Series: long stages over the ground."),
			(EventKinds.Industry, "⛏", "Industry Series: mining, salvage and freight runs logged by teams, scored by staff.")
		};
		WrapPanel row = new WrapPanel();
		foreach (var (kind, glyph, note) in kinds)
		{
			Button pick = new Button
			{
				Width = 210.0,
				Height = 132.0,
				Margin = new Thickness(0.0, 0.0, 12.0, 12.0),
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Top,
				Content = new StackPanel
				{
					Spacing = 4.0,
					Children =
					{
						new TextBlock { Text = glyph, FontSize = 22.0 },
						new TextBlock { Text = EventKinds.Label(kind), FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
						new TextBlock { Text = note, FontSize = 12.0, Foreground = Dim, TextWrapping = TextWrapping.Wrap }
					}
				}
			};
			string k = kind;
			pick.Click += (object? _, RoutedEventArgs _) =>
			{
				if (k == EventKinds.Industry) { OpenIndustry(); return; }
				_editing = true;
				_eventArea.Children.Clear();
				_eventArea.Children.Add(Editor(null, false, k));
				Redraw(force: true);
			};
			row.Children.Add(pick);
		}
		box.Children.Add(row);
		Button cancel = new Button { Content = "Cancel" };
		cancel.Click += (object? _, RoutedEventArgs _) => { _editing = false; Redraw(force: true); };
		box.Children.Add(cancel);
		card.Child = box;
		return card;
	}

	/// <summary>Industry Series events: made and run in the Industry editor, here under Events.</summary>
	private void OpenIndustry()
	{
		_editing = true;
		_eventArea.Children.Clear();
		Button back = new Button { Content = "← Back to Events" };
		back.Click += (object? _, RoutedEventArgs _) => { _editing = false; Redraw(force: true); };
		_eventArea.Children.Add(back);
		_eventArea.Children.Add(new IndustryPanel(_source, staffSide: true));
		Redraw(force: true);
	}

	/// <summary>The board's registration line: where it stands, how many registered, and Open / Close Registration.</summary>
	private Control? RegistrationBar(DeskEvent e)
	{
		if (!e.SelfRegister) return null;
		int registered = e.Entrants.Count;
		string state = e.RegistrationOpen ? RegistrationStates.Open
			: e.Phase != EventPhases.Setup && e.Phase != EventPhases.ReadyCheck || e.RegistrationClosed || e.RegistrationClosesUtc is { } c && c <= DateTime.UtcNow ? RegistrationStates.Closed
			: RegistrationStates.NotYet;
		TextBlock words = new TextBlock { Text = RegistrationWords(state, e.RegistrationOpensUtc, e.RegistrationClosesUtc) + $" · {registered} registered", FontWeight = FontWeight.SemiBold, Foreground = e.RegistrationOpen ? Accent : Warn, VerticalAlignment = VerticalAlignment.Center };
		List<Control> parts = new List<Control> { words };
		if (e.Role != DeskRoles.Marshal && e.Phase is EventPhases.Setup or EventPhases.ReadyCheck)
		{
			Button toggle = new Button { Content = e.RegistrationOpen ? "Close Registration" : "Open Registration" };
			toggle.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (e.RegistrationOpen) await Confirm($"Close registration for {e.Name}? The key will only enter racers who registered.", new EventRequest { Action = EventRequest.RegistrationState, EventId = e.Id, On = false });
				else await Ask(new EventRequest { Action = EventRequest.RegistrationState, EventId = e.Id, On = true });
			};
			parts.Add(toggle);
		}
		return Row(parts.ToArray());
	}
}
