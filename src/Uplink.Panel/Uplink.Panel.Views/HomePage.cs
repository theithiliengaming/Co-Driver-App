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
/// drawn on the game, a waiting update, the racer's linked events, and shortcuts to the other pages.
/// </summary>
public sealed class HomePage : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Faint = UiTheme.Brush(0xFF908C80u);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);

	private readonly ShellViewModel _shell;
	private readonly IEventDeskSource _desk;
	private readonly Button _big = new Button { HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(18.0, 12.0) };
	private readonly TextBlock _bigText = new TextBlock { FontSize = 18.0, FontWeight = FontWeight.Bold };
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
		_game = Tile("GAME");
		_reader = Tile("SCREEN READER");
		_server = Tile("SERVER");
		_mode = Tile("MODE");

		_big.Content = new StackPanel { Spacing = 3.0, Children = { _bigText, _bigDetail } };
		_big.Click += (object? _, RoutedEventArgs _) => _shell.PressBigButtonCommand.Execute(null);

		Grid tiles = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*,*") };
		Border[] cards = { _game.Card, _reader.Card, _server.Card, _mode.Card };
		for (int i = 0; i < cards.Length; i++)
		{
			cards[i].Margin = new Thickness(i == 0 ? 0.0 : 6.0, 0.0, i == cards.Length - 1 ? 0.0 : 6.0, 0.0);
			Grid.SetColumn(cards[i], i);
			tiles.Children.Add(cards[i]);
		}

		StackPanel body = new StackPanel { Spacing = 14.0, MaxWidth = 1100.0, HorizontalAlignment = HorizontalAlignment.Stretch };
		body.Children.Add(UpdatePanel.StartLine(desk.ServerAddress));
		body.Children.Add(_big);
		body.Children.Add(tiles);
		body.Children.Add(Switches());
		body.Children.Add(EventsCard());
		body.Children.Add(Shortcuts());
		Content = AppShell.Page("Home", "Start Co-Driver, see what it's doing, and jump to what you need.", body);

		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(250.0), DispatcherPriority.Background, (object? _, EventArgs _) => Refresh());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tick.Start(); Refresh(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
		Refresh();
	}

	private static (TextBlock, TextBlock, Border) Tile(string label)
	{
		TextBlock value = new TextBlock { FontSize = 15.0, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap, MaxLines = 2, TextTrimming = TextTrimming.CharacterEllipsis };
		TextBlock detail = new TextBlock { FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxHeight = 48.0 };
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
		card.Child = new StackPanel { Spacing = 10.0, Children = { new TextBlock { Text = "ON THE GAME", Classes = { "section" } }, row } };
		return card;
	}

	private static Control Switch(string name, string note, string path)
	{
		CheckBox toggle = new CheckBox { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(10.0, 0.0, 0.0, 0.0) };
		toggle[!ToggleButton.IsCheckedProperty] = new Binding(path) { Mode = BindingMode.TwoWay };
		return new Grid
		{
			Width = 250.0,
			Margin = new Thickness(0.0, 0.0, 18.0, 6.0),
			ColumnDefinitions = new ColumnDefinitions("*,Auto"),
			Children =
			{
				new StackPanel { Spacing = 2.0, Children = { new TextBlock { Text = name, FontWeight = FontWeight.SemiBold }, new TextBlock { Text = note, FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap } } },
				Place(toggle, 1)
			}
		};
	}

	private static Control Place(Control c, int column)
	{
		Grid.SetColumn(c, column);
		return c;
	}

	private Control EventsCard()
	{
		Border card = RouteBarLook.Panel(Orange);
		Button open = new Button { Content = "Go to Race ▸ Event" };
		open.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go("race", "event");
		card.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "YOUR EVENTS", Classes = { "section" } }, _events, open } };
		return card;
	}

	private Control Shortcuts()
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*,*") };
		(string Page, string Title, string Note)[] items =
		{
			("routes", "Routes", "Make, edit and share your routes."),
			("hud", "Panels / HUD", "Choose what is drawn on the game."),
			("activity", "Activity", "Your runs and replays."),
			("racecontrol", "Race Control", "Events and stream tools (staff).")
		};
		for (int i = 0; i < items.Length; i++)
		{
			(string page, string title, string note) = items[i];
			Button b = new Button { HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(14.0, 10.0), Margin = new Thickness(i == 0 ? 0.0 : 6.0, 0.0, i == items.Length - 1 ? 0.0 : 6.0, 0.0) };
			b.Content = new StackPanel { Spacing = 2.0, Children = { new TextBlock { Text = title + "  ▸", FontWeight = FontWeight.SemiBold }, new TextBlock { Text = note, FontSize = 11.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap } } };
			b.Click += (object? _, RoutedEventArgs _) => AppNavigator.Go(page);
			Grid.SetColumn(b, i);
			g.Children.Add(b);
		}
		return g;
	}

	private void Refresh()
	{
		_bigText.Text = _shell.StartText;
		_bigDetail.Text = _shell.StartDetail;
		_big.IsEnabled = !_shell.StartIsBusy;
		_big.Classes.Set("stop", _shell.StartIsStop);
		_big.Classes.Set("accent", _shell.StartIsConnect);
		_big.Classes.Set("primary", !_shell.StartIsStop && !_shell.StartIsConnect);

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
		string shape = desk == null ? "" : string.Join(";", desk.Linked.Select(l => l.EventId + l.Phase + l.Order + l.Of + l.StartUtc));
		if (shape == _eventsShape) return;
		_eventsShape = shape;
		_events.Children.Clear();
		if (desk == null || desk.Linked.Count == 0)
		{
			_events.Children.Add(new TextBlock { Text = "You're not linked to an event. Got an event key from a coordinator? Log in under Race ▸ Event with the key and the name you gave them.", TextWrapping = TextWrapping.Wrap, Foreground = Muted });
			return;
		}
		foreach (LinkedEvent l in desk.Linked)
		{
			string when = l.StartUtc is { } at ? "starts " + at.ToLocalTime().ToString("ddd d MMM, HH:mm") : "start time not set";
			_events.Children.Add(new StackPanel
			{
				Spacing = 1.0,
				Children =
				{
					new TextBlock { Text = l.EventName, FontSize = 15.0, FontWeight = FontWeight.SemiBold },
					new TextBlock { Text = $"as {l.Name} · {l.Phase.ToLowerInvariant()} · start #{l.Order} of {l.Of} · {when} · run by {l.Coordinator}", FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap }
				}
			});
		}
	}
}
