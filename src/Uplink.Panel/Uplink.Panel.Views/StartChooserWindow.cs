using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>How Co-Driver opens: the choice at start (start-mode.json beside the app).</summary>
public sealed record StartMode
{
	public const string Racer = "racer";
	public const string Control = "control";

	public bool Remember { get; init; }
	public string Mode { get; init; } = Racer;

	private static string FilePath => Path.Combine(AppContext.BaseDirectory, "start-mode.json");

	public static StartMode Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<StartMode>(File.ReadAllText(FilePath), PartyJson.Options) is { } m) return m;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new StartMode();
	}

	public static void Save(StartMode mode)
	{
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(mode, PartyJson.Options)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}

/// <summary>
/// The first thing Co-Driver shows: RACER (drive; join an event with its key and your name, right here) or RACE CONTROL
/// (the coordinators' big window). "Remember my choice" skips it next time (Settings ▸ APPEARANCE brings it back).
/// </summary>
public sealed class StartChooserWindow : Window
{
	private static readonly IBrush Dim = new ImmutableSolidColorBrush(Color.FromArgb(170, 230, 228, 222));
	private static readonly IBrush Accent = new ImmutableSolidColorBrush(Color.FromRgb(255, 138, 61));
	private static readonly IBrush Bad = new ImmutableSolidColorBrush(Color.FromRgb(255, 107, 107));
	private static readonly IBrush Good = new ImmutableSolidColorBrush(Color.FromRgb(95, 224, 160));
	private readonly IEventDeskSource _source;
	private readonly Window? _main;
	private readonly CheckBox _remember = new CheckBox { Content = "Remember my choice (change it in Settings ▸ APPEARANCE)" };
	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0 };

	/// <summary>At start: opens what was remembered, or shows the choice.</summary>
	public static void AtStart(Window main, ShellViewModel shell)
	{
		StartMode mode = StartMode.Load();
		if (mode.Remember)
		{
			if (mode.Mode == StartMode.Control) RaceControlWindow.Open(main, new ShellEventDeskSource(shell));
			UpdatePanel.OfferQuietly(main, shell.Core.ServerWebAddress);
			return;
		}
		new StartChooserWindow(new ShellEventDeskSource(shell), main).Show(main);
	}

	public StartChooserWindow(IEventDeskSource source, Window? main)
	{
		_source = source;
		_main = main;
		Title = "Co-Driver";
		Width = 860.0;
		SizeToContent = SizeToContent.Height;
		CanResize = false;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		StackPanel body = new StackPanel { Margin = new Thickness(24.0), Spacing = 16.0 };
		body.Children.Add(new TextBlock { Text = "CO-DRIVER", FontSize = 22.0, FontWeight = FontWeight.Black, Foreground = Accent });
		body.Children.Add(UpdatePanel.StartLine(source.ServerAddress));
		body.Children.Add(new TextBlock { Text = "How are you joining today?", FontSize = 15.0 });
		Grid cards = new Grid { ColumnDefinitions = new ColumnDefinitions("*,16,*") };
		Border racer = RacerCard();
		Border control = ControlCard();
		Grid.SetColumn(control, 2);
		cards.Children.Add(racer);
		cards.Children.Add(control);
		body.Children.Add(cards);
		body.Children.Add(_remember);
		body.Children.Add(_status);
		Content = body;
	}

	private Border RacerCard()
	{
		StackPanel p = new StackPanel { Spacing = 10.0 };
		p.Children.Add(new TextBlock { Text = "RACER", FontSize = 18.0, FontWeight = FontWeight.Bold });
		p.Children.Add(Note("Drive with your routes, Nav Map, party and race panel. Racing an event? Log in to it here with the event key and the name you gave the coordinator."));
		p.Children.Add(new TextBlock { Text = "LOG IN TO AN EVENT", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.85, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
		TextBox key = new TextBox { Watermark = "Event key  EV-XXXX-XXXX", FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace") };
		TextBox name = new TextBox { Watermark = "Your name, as you gave it to the coordinator" };
		Button join = new Button { Content = "Log in to the event", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
		join.Classes.Add("accent");
		join.Click += async (object? _, RoutedEventArgs _) => await JoinAsync(key.Text, name.Text);
		Button plain = new Button { Content = "Start as a racer (no event)", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
		plain.Click += (object? _, RoutedEventArgs _) => Done(StartMode.Racer);
		p.Children.Add(key);
		p.Children.Add(name);
		p.Children.Add(join);
		p.Children.Add(plain);
		p.Children.Add(Note("You can also log in later: Events… in the main window."));
		return Card(p);
	}

	private Border ControlCard()
	{
		StackPanel p = new StackPanel { Spacing = 10.0 };
		p.Children.Add(new TextBlock { Text = "RACE CONTROL", FontSize = 18.0, FontWeight = FontWeight.Bold });
		p.Children.Add(Note("For event coordinators and marshals: make and edit events, the driver list, the ready check and the start; the live board and map; penalties; the stream kit for OBS and VDO.Ninja; checking each driver's course; downloading the event files."));
		p.Children.Add(Note("Needs a coordinator key the first time (Race Control ▸ Unlock)."));
		Button open = new Button { Content = "Open Race Control", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		open.Classes.Add("accent");
		open.Click += (object? _, RoutedEventArgs _) => Done(StartMode.Control);
		p.Children.Add(open);
		return Card(p);
	}

	private async Task JoinAsync(string? keyText, string? nameText)
	{
		if (EventKeys.Normalise(keyText) == null)
		{
			Say("That is not an event key - it looks like EV-XXXX-XXXX.", bad: true);
			return;
		}
		if (EventNames.Clean(nameText) == null)
		{
			Say("Type the name you gave the event's coordinator.", bad: true);
			return;
		}
		Say("Logging in…", bad: false);
		if (!_source.Connected && _source.HasAccount)
		{
			for (int i = 0; i < 20 && !_source.Connected; i++) await Task.Delay(500);
		}
		(bool ok, string message) = _source.Connected
			? await Reply(_source.AskAsync(new EventRequest { Action = EventRequest.Link, Key = keyText, Name = nameText }))
			: _source.HasAccount
				? (false, "Co-Driver can't reach the server yet - check your internet, or SETUP.")
				: await _source.LinkWithoutAccountAsync(keyText ?? "", nameText ?? "");
		if (!ok)
		{
			Say(message, bad: true);
			return;
		}
		Say(message, bad: false);
		Done(StartMode.Racer);
		if (_main != null) EventsWindow.Open(_main);
	}

	private static async Task<(bool, string)> Reply(Task<EventReply> ask)
	{
		EventReply r = await ask;
		return (r.Ok, r.Ok ? (r.Detail ?? "Linked.") : (r.Error ?? "The server said no."));
	}

	private void Done(string mode)
	{
		StartMode.Save(new StartMode { Remember = _remember.IsChecked == true, Mode = mode });
		if (mode == StartMode.Control && _main != null) RaceControlWindow.Open(_main, _source);
		Close();
	}

	private void Say(string text, bool bad)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Good;
	}

	private static TextBlock Note(string text) => new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.5, Foreground = Dim };

	private static Border Card(Control child) => new Border
	{
		Background = new ImmutableSolidColorBrush(Color.FromArgb(22, 255, 255, 255)),
		BorderBrush = new ImmutableSolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
		BorderThickness = new Thickness(1.0),
		CornerRadius = new CornerRadius(8.0),
		Padding = new Thickness(18.0),
		Child = child
	};
}
