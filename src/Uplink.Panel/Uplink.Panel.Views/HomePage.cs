using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Home: the big start button and what Co-Driver is doing (game, reader, server, mode), the switches for what is
/// drawn on the game, a waiting update, the racer's linked events.
/// </summary>
public sealed class HomePage : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Faint = UiTheme.Brush(0xFF908C80u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);

	private readonly ShellViewModel _shell;
	private readonly IEventDeskSource _desk;
	private readonly Button _big = new Button { HorizontalAlignment = HorizontalAlignment.Left, HorizontalContentAlignment = HorizontalAlignment.Left, MinWidth = 220.0, Padding = new Thickness(16.0, 8.0) };
	private readonly TextBlock _bigText = new TextBlock { FontSize = 15.5, FontWeight = FontWeight.Bold };
	private readonly TextBlock _bigDetail = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Opacity = 0.85 };
	private readonly (TextBlock Value, TextBlock Detail, Border Card) _game, _reader, _server, _mode;
	private readonly StackPanel _events = new StackPanel { Spacing = 8.0 };
	private readonly DispatcherTimer _tick;
	private string _eventsShape = "-";

	public HomePage(ShellViewModel shell, IEventDeskSource desk)
	{
		_shell = shell;
		_desk = desk;
		DataContext = shell;
		_game = Tile("Game");
		_reader = Tile("Screen Reader");
		_server = Tile("Server");
		_mode = Tile("Mode");


		// v1.5.3: two columns on the desktop. The status tiles sit two by two in the first column.
		Grid tiles = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*"), RowDefinitions = new RowDefinitions("Auto,Auto") };
		Border[] cards = { _game.Card, _reader.Card, _server.Card, _mode.Card };
		for (int i = 0; i < cards.Length; i++)
		{
			int col = i % 2, row = i / 2;
			cards[i].Margin = new Thickness(col == 0 ? 0.0 : Ui.S6, row == 0 ? 0.0 : Ui.S6, col == 0 ? Ui.S6 : 0.0, row == 0 ? Ui.S6 : 0.0);
			Grid.SetColumn(cards[i], col);
			Grid.SetRow(cards[i], row);
			tiles.Children.Add(cards[i]);
		}

		// First column: Race, the status tiles, the switches and My Events. Second column: News. On a narrow window News
		// moves under the first column.
		StackPanel main = new StackPanel { Spacing = Ui.S16, MaxWidth = 760.0, HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Top };
		main.Children.Add(UpdatePanel.StartLine(desk.ServerAddress));
		main.Children.Add(GoRace());
		main.Children.Add(tiles);
		main.Children.Add(Switches());
		main.Children.Add(EventsCard());
		NewsPanel news = new NewsPanel { VerticalAlignment = VerticalAlignment.Top };
		Grid body = new Grid { ColumnDefinitions = new ColumnDefinitions("*,16,Auto"), RowDefinitions = new RowDefinitions("Auto,Auto"), HorizontalAlignment = HorizontalAlignment.Left };
		body.Children.Add(main);
		body.Children.Add(news);
		void Lay(double width)
		{
			bool wide = width >= 1000.0;
			news.Width = wide ? Math.Clamp(width * 0.38, 380.0, 520.0) : double.NaN;
			news.MaxWidth = wide ? 520.0 : 760.0;
			news.Margin = wide ? new Thickness(0.0) : new Thickness(0.0, Ui.S16, 0.0, 0.0);
			Grid.SetColumn(news, wide ? 2 : 0);
			Grid.SetRow(news, wide ? 0 : 1);
			body.ColumnDefinitions[1].Width = new GridLength(wide ? 16.0 : 0.0);
			main.Width = wide ? Math.Min(760.0, Math.Max(420.0, width - news.Width - 16.0)) : Math.Min(760.0, width);
		}
		SizeChanged += (object? _, SizeChangedEventArgs e) => Lay(e.NewSize.Width - 40.0);
		Lay(1200.0);
		Content = AppShell.Page("Home", "Start " + AppLook.Current.Name + ", see what it's doing, and jump to what you need.", body);

		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(250.0), DispatcherPriority.Background, (object? _, EventArgs _) => Refresh());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tick.Start(); Refresh(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
		Refresh();
	}

	/// <summary>The start button lives on the Race page now (v1.1.1): Home says which mode is on and takes you there.</summary>
	private Control GoRace()
	{
		Border card = RouteBarLook.Panel(Orange);
		Button go = new Button { Padding = new Thickness(16.0, 8.0), MinWidth = 220.0, HorizontalContentAlignment = HorizontalAlignment.Left, Content = new StackPanel { Spacing = 4.0, Children = { _bigText, _bigDetail } } };
		go.Classes.Add("primary");
		go.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("race");
		_bigText.Text = "Go to Race";
		card.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "Race", Classes = { "section" } },
				new TextBlock { Text = "Start, practise, race your party or an event from the Race page: one tab per mode, each with its own start button.", TextWrapping = TextWrapping.Wrap, Foreground = Muted, FontSize = 12.0 },
				go
			}
		};
		return card;
	}

	private static (TextBlock, TextBlock, Border) Tile(string label)
	{
		TextBlock value = new TextBlock { FontSize = 15.5, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap, MaxLines = 2, TextTrimming = TextTrimming.CharacterEllipsis };
		TextBlock detail = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxHeight = 48.0 };
		Border card = RouteBarLook.Panel(null, 12.0);
		card.Child = new StackPanel { Spacing = 4.0, Children = { new TextBlock { Text = label, Classes = { "section" } }, value, detail } };
		return (value, detail, card);
	}

	private Control Switches()
	{
		Border card = RouteBarLook.Panel();
		WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal };
		row.Children.Add(Switch("Screen reader", "Reads your position from the game's debug text (r_DisplayInfo 3).", "Control.EngineOn"));
		row.Children.Add(Switch("Game HUD", "Time, next place and messages over the game.", "Settings.HudVisible"));
		row.Children.Add(Switch("Game overlay", "Markers on your route, places and party.", "Settings.NavOverlayVisible"));
		if (_shell.CaptureToolsVisible) row.Children.Add(Switch("Capture", "Saves the debug text for checking the reader.", "CaptureOn"));
		card.Child = new StackPanel { Spacing = 12.0, Children = { new TextBlock { Text = "On the Game", Classes = { "section" } }, row } };
		return card;
	}

	private static Control Switch(string name, string note, string path)
	{
		CheckBox toggle = new CheckBox { VerticalAlignment = VerticalAlignment.Top, MinWidth = 0.0 };
		toggle[!ToggleButton.IsCheckedProperty] = new Binding(path) { Mode = BindingMode.TwoWay };
		Grid row = SettingRow.Make(SettingRow.Words(name, note), null, toggle);
		row.Width = 270.0;
		row.Margin = new Thickness(0.0, 0.0, 16.0, 6.0);
		return row;
	}

	/// <summary>Home ▸ My Events (v1.5): every event you're registered or entered in, newest registration first.</summary>
	private Control EventsCard()
	{
		Border card = RouteBarLook.Panel(Orange);
		Button open = new Button { Content = "Enter or Register (Race ▸ Race)" };
		open.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("race", "event");
		card.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "My Events", Classes = { "section" } }, _events, open } };
		return card;
	}

	private void Refresh()
	{
		_bigText.Text = "Go to Race ▸ " + PanelModes.Name(_shell.CurrentMode);
		_bigDetail.Text = _shell.StartText + " is on that tab";

		ControlViewModel c = _shell.Control;
		_game.Value.Text = c.GameStatus;
		_game.Value.Foreground = c.GameStatusBrush;
		_game.Detail.Text = c.ModeDetail;
		_reader.Value.Text = c.EngineText;
		_reader.Value.Foreground = c.EngineBrush;
		_reader.Detail.Text = c.EngineDetail;
		CoreLinkViewModel core = _shell.Core;
		if (!_shell.CoreVisible)
		{
			_server.Value.Text = "Not used";
			_server.Value.Foreground = Faint;
			_server.Detail.Text = "This mode runs on your PC alone. Lobbies, events and parties use the server.";
		}
		else
		{
		_server.Value.Text = core.IsConnected ? "Connected" : core.Status;
		_server.Value.Foreground = core.IsConnected ? Good : core.IsRejected ? UiTheme.Brush(0xFFFF5F6Du) : UiTheme.Brush(0xFFFFD666u);
		_server.Detail.Text = core.SignedInAs is { Length: > 0 } who ? "Signed in as " + who : core.LinkText;
		}
		_mode.Value.Text = _shell.DeckMode;
		_mode.Value.Foreground = _shell.DeckModeBrush;
		_mode.Detail.Text = _shell.DeckModeDescription;
		DrawEvents();
	}

	private void DrawEvents()
	{
		EventDeskState? desk = _desk.Desk;
		string shape = desk == null ? "" : string.Join(";", desk.Mine.Select(m => m.EventId + m.Phase + m.Registration + m.Class + m.Entered + m.TeamName + m.Seats.Count + m.Position))
			+ "|" + string.Join(";", desk.Linked.Select(l => l.EventId + l.Order + l.Of + l.StartUtc));
		if (shape == _eventsShape) return;
		_eventsShape = shape;
		_events.Children.Clear();
		if (desk == null || desk.Mine.Count == 0)
		{
			_events.Children.Add(new TextBlock { Text = "You're not registered for an event. Got an event key? Register under Race ▸ Race ▸ Register for New Event, or Enter Event if race control listed you.", TextWrapping = TextWrapping.Wrap, Foreground = Muted });
			return;
		}
		foreach (MyEvent m in desk.Mine) _events.Children.Add(MyEventRow(m, desk.Linked.FirstOrDefault(l => l.EventId == m.EventId)));
	}

	private Control MyEventRow(MyEvent m, LinkedEvent? linked)
	{
		string state = m.Phase switch
		{
			EventPhases.Finished => m.Position is { } p ? $"finished · P{p}" + (m.ElapsedMs is { } ms ? " · " + TimeSpan.FromMilliseconds(ms).ToString(@"h\:mm\:ss\.f") : "") : "finished",
			EventPhases.Started or EventPhases.Stopped => "racing",
			EventPhases.ReadyCheck => "ready check",
			_ => m.Entered ? "entered - ready for the start" : "registered"
		};
		string who = m.TeamName != null ? $"{m.TeamName} ({string.Join(", ", m.Seats.Select(x => x.Name + " · " + x.Role))})" : "as " + m.Name;
		string when = linked?.StartUtc is { } at ? " · starts " + at.ToLocalTime().ToString("ddd d MMM, HH:mm") : "";
		string reg = m.Registration switch
		{
			RegistrationStates.Open => m.ClosesUtc is { } c ? " · registration open until " + c.ToLocalTime().ToString("ddd d MMM, HH:mm") : " · registration open",
			RegistrationStates.Closed when m.Phase == EventPhases.Setup => m.EntryOpensUtc is { } e && e > DateTime.UtcNow ? " · enter from " + e.ToLocalTime().ToString("ddd d MMM, HH:mm") : " · registration closed - enter with the key",
			_ => ""
		};
		StackPanel words = new StackPanel
		{
			Spacing = 2.0,
			Children =
			{
				new TextBlock { Text = m.EventName, FontSize = 15.5, FontWeight = FontWeight.SemiBold },
				new TextBlock { Text = $"{EventKinds.Label(m.Kind)} · {who}" + (m.Class != null ? $" · class {m.Class}" : "") + $" · {state}{when}", FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				new TextBlock { Text = $"Registered {m.RegisteredUtc.ToLocalTime():ddd d MMM yyyy, HH:mm} · run by {m.Coordinator}{reg}", FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap }
			}
		};
		// A registration changes or goes only while it's open (a team's, by its captain).
		bool mayChange = m.Registration == RegistrationStates.Open && m.Phase is EventPhases.Setup or EventPhases.ReadyCheck && (m.TeamId == null ? m.SelfRegistered : m.Captain);
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, VerticalAlignment = VerticalAlignment.Top };
		if (mayChange)
		{
			Button edit = new Button { Content = m.TeamId != null ? "Edit Team" : "Edit", FontSize = 12.0, Padding = new Thickness(8.0, 2.0) };
			ToolTip.SetTip(edit, m.TeamId != null ? "Change who's in the team, their roles and the class (not the name or the key)" : "Change your class (not the name or the key)");
			edit.Click += (object? _, RoutedEventArgs _) =>
			{
				EventDeskView.PendingRegistrationKey = m.Key;
				AppNavigator.Go("race", "event");
			};
			Button delete = new Button { Content = "Delete", FontSize = 12.0, Padding = new Thickness(8.0, 2.0) };
			delete.Click += async (object? _, RoutedEventArgs _) =>
			{
				string what = m.TeamName != null ? $"{m.TeamName}'s registration" : "your registration";
				if (!await AreYouSure($"Are you sure? This deletes {what} for {m.EventName}. You can register again while registration is open.")) return;
				EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.Unregister, EventId = m.EventId, TeamId = m.TeamId });
				_eventsShape = "-";
				if (!reply.Ok) _events.Children.Insert(0, new TextBlock { Text = reply.Error ?? "The server said no.", Foreground = UiTheme.Brush(0xFFFF5F6Du), TextWrapping = TextWrapping.Wrap });
			};
			buttons.Children.Add(edit);
			buttons.Children.Add(delete);
		}
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(0.0, 0.0, 0.0, 4.0) };
		buttons.Margin = new Thickness(0.0, 2.0, 12.0, 0.0);
		row.Children.Add(buttons);
		Grid.SetColumn(words, 1);
		row.Children.Add(words);
		return row;
	}

	private async System.Threading.Tasks.Task<bool> AreYouSure(string question)
	{
		Window dialog = new Window { Title = "Interstellar Uplink", Width = 420.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
		bool answer = false;
		Button yes = new Button { Content = "Yes, Delete" };
		yes.Classes.Add("accent");
		Button no = new Button { Content = "Cancel" };
		yes.Click += (object? _, RoutedEventArgs _) => { answer = true; dialog.Close(); };
		no.Click += (object? _, RoutedEventArgs _) => dialog.Close();
		dialog.Content = new StackPanel { Margin = new Thickness(16.0), Spacing = 12.0, Children = { new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap }, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { yes, no } } } };
		if (TopLevel.GetTopLevel(this) is not Window owner) return false;
		await dialog.ShowDialog(owner);
		return answer;
	}
}
