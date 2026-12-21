using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Uplink.Panel.Views;

/// <summary>
/// Interstellar's Discord invite in Co-Driver: a compact line (Interstellar and Discord logos over an "Interstellar
/// Discord" button, with a note beside it) and the full invite card for Settings ▸ About.
/// </summary>
public static class DiscordInvite
{
	public const string Url = "https://discord.gg/ADH2KP4Akp";

	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	// The invite artwork's own slate: fixed, so the white Discord logo reads in the light look too.
	private static readonly IBrush Slate = new ImmutableSolidColorBrush(Color.FromRgb(67, 78, 82));

	public static void Open()
	{
		try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Url) { UseShellExecute = true }); }
		catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
	}

	private static Image? Picture(string name, double size)
	{
		var bitmap = AppShell.Brand(name);
		return bitmap == null ? null : new Image { Source = bitmap, Width = size, Height = size, Stretch = Stretch.Uniform };
	}

	/// <summary>The Interstellar logo and the Discord logo side by side on the invite's slate.</summary>
	private static Control Logos(double size)
	{
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		if (Picture("interstellar-rounded", size) is { } i) row.Children.Add(i);
		if (Picture("discord-white", size * 0.9) is { } d) { d.VerticalAlignment = VerticalAlignment.Center; row.Children.Add(d); }
		return new Border { Background = Slate, CornerRadius = new CornerRadius(10.0), Padding = new Thickness(8.0, 6.0), HorizontalAlignment = HorizontalAlignment.Left, Child = row };
	}

	/// <summary>Logos above an "Interstellar Discord" button, with a note beside the button.</summary>
	public static Control Compact(string note)
	{
		Button join = new Button { Content = "Interstellar Discord" };
		join.Classes.Add("accent");
		ToolTip.SetTip(join, Url);
		join.Click += (object? _, RoutedEventArgs _) => Open();
		return new StackPanel
		{
			Spacing = 8.0,
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0),
			Children =
			{
				Logos(36.0),
				new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 10.0,
					Children = { join, new TextBlock { Text = note, Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap, MaxWidth = 520.0, VerticalAlignment = VerticalAlignment.Center } }
				}
			}
		};
	}

	/// <summary>The full invite: the racer by the crate on the left; the Interstellar logo, Discord, the message and Accept Invite! on the right.</summary>
	public static Control Card()
	{
		Grid g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(18.0) };
		if (AppShell.Brand("invite-racer") is { } racer)
			g.Children.Add(new Image { Source = racer, Width = 230.0, Stretch = Stretch.Uniform, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 0.0, 18.0, 0.0) });

		StackPanel right = new StackPanel { Spacing = 12.0, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
		if (Picture("interstellar-rounded", 64.0) is { } logo) { logo.HorizontalAlignment = HorizontalAlignment.Center; right.Children.Add(logo); }
		StackPanel word = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0, HorizontalAlignment = HorizontalAlignment.Center };
		if (Picture("discord-white", 44.0) is { } discord) word.Children.Add(discord);
		word.Children.Add(new TextBlock { Text = "Discord", FontSize = 30.0, FontWeight = FontWeight.Black, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center });
		right.Children.Add(word);
		right.Children.Add(new TextBlock
		{
			Text = "Find people to race with,\nparticipate in our events,\nhelp and volunteer!",
			FontSize = 15.0,
			Foreground = new ImmutableSolidColorBrush(Color.FromRgb(236, 240, 242)),
			TextAlignment = TextAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		});
		Button accept = new Button
		{
			Content = new TextBlock { Text = "Accept Invite!", FontSize = 18.0, FontWeight = FontWeight.Black, Foreground = Brushes.White },
			Padding = new Thickness(36.0, 10.0),
			CornerRadius = new CornerRadius(14.0),
			HorizontalAlignment = HorizontalAlignment.Center,
			BorderThickness = new Thickness(0.0),
			Background = new LinearGradientBrush
			{
				StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
				EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
				GradientStops = { new GradientStop(Color.FromRgb(255, 130, 70), 0), new GradientStop(Color.FromRgb(255, 196, 128), 1) }
			}
		};
		ToolTip.SetTip(accept, Url);
		accept.Click += (object? _, RoutedEventArgs _) => Open();
		right.Children.Add(accept);
		Grid.SetColumn(right, 1);
		g.Children.Add(right);
		return new Border { Background = Slate, CornerRadius = new CornerRadius(12.0), Child = g };
	}
}

/// <summary>Settings ▸ About: what Interstellar eSports is about, and what Co-Driver is for.</summary>
public sealed class AboutPanel : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);

	/// <summary>The message (paragraphs). Edit here to change what About says.</summary>
	public static readonly (string? Heading, string Text)[] Message =
	{
		("WHO WE ARE", "Interstellar eSports is a community racing organisation for Star Citizen. We run events like the Enduro Rally, the Industrial Sprint Series and the Exoterra Ultra, where what counts is the driver, the vehicle, the terrain and the clock."),
		("OUR GOAL", "The most grassroots style of racing we can pull off - without pushing away anyone who doesn't want to run a tool, or anyone who's happy to. Nobody has to install anything to race: you can race with Co-Driver, or without it, timed from your voice calls and your stream."),
		(null, "We want to make the best quality events for the Star Citizen community, and we know Co-Driver may not be the perfect tool for that goal. For now it is developed by Ithi1ien, purposefully for Interstellar eSports alone."),
		("WHAT CO-DRIVER IS FOR", "Co-Driver is a companion, not an autopilot: a stopwatch, a timing tower and a pit wall in one. It times your runs, helps you learn a route with your own notes and Rally Cards, lets you race your friends, and gives race control what they need to keep results honest."),
		(null, "It has no AI: it reads the game's own on-screen text by matching its font, never touches the game's memory or inputs, and never drives or navigates for you. People make every call, and each event decides how much Co-Driver may do."),
		("GAME TELEMETRY AND YOUR DATA", "Star Citizen 5.0 can send its own readings to apps on your PC (Settings ▸ Telemetry; off until you switch it on). Co-Driver uses them only on your PC - the vehicle's heading, speed and altitude on your panels, whether you're in menus or in game, and events like dying or leaving the seat to tell you a practice run won't count. It never sends them to the Interstellar server or anyone else, never sends anything to the game, and stores your telemetry passphrase encrypted. What the server gets is unchanged: when you connect, your position from r_DisplayInfo for parties, teams and events. Questions about your data: Settings ▸ Support or our Discord."),
		("UNOFFICIAL", "Co-Driver is unofficial and independent. It is neither endorsed nor supported by Roberts Space Industries or Cloud Imperium Games. It is compatible with the Star Citizen SDK; the telemetry schema it uses is Cloud Imperium Games' own, under the Star Citizen Developer Terms. Star Citizen is a trademark of Cloud Imperium Games."),
		("HONESTY, TRUST, FAIRNESS, COMMUNITY", "These come first in everything we build. We always appreciate feedback from the community - tell us what works, what doesn't, and what you'd like to see, in our Discord or under Settings ▸ Support.")
	};

	/// <summary>Co-Driver and Co-Pilot side by side: each logo, who it's for and how it's used. The words live in AppLook.</summary>
	private static Control LooksCard()
	{
		Border card = RouteBarLook.Panel();
		StackPanel s = new StackPanel { Spacing = 10.0 };
		s.Children.Add(new TextBlock { Text = "CO-DRIVER AND CO-PILOT", Classes = { "section" } });
		s.Children.Add(new TextBlock { Text = "One app, two looks. Both have the same tools, files, events and telemetry; the look decides what comes first and the words it uses. Switch at the top of the window any time - nothing is lost.", TextWrapping = TextWrapping.Wrap, FontSize = TypeScale.Body, LineHeight = 19.0 });
		WrapPanel both = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (AppLook look in AppLook.All)
		{
			StackPanel col = new StackPanel { Spacing = 6.0, Width = 380.0, Margin = new Thickness(0.0, 4.0, 18.0, 4.0) };
			StackPanel head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
			if (AppShell.Brand(look.Logo) is { } logo) head.Children.Add(new Image { Source = logo, Width = 56.0, Height = 56.0, Stretch = Stretch.Uniform });
			StackPanel name = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 1.0 };
			name.Children.Add(new TextBlock { Text = look.Name.ToUpperInvariant(), FontSize = 16.0, FontWeight = FontWeight.Black, LetterSpacing = 1.0 });
			if (look == AppLook.Current) name.Children.Add(new TextBlock { Text = "the look you're using", Foreground = Muted, FontSize = TypeScale.Note });
			head.Children.Add(name);
			col.Children.Add(head);
			col.Children.Add(new TextBlock { Text = look.For, TextWrapping = TextWrapping.Wrap, FontSize = TypeScale.Body, FontWeight = FontWeight.SemiBold });
			foreach (string step in look.HowToUse)
				col.Children.Add(new TextBlock { Text = "•  " + step, TextWrapping = TextWrapping.Wrap, FontSize = TypeScale.Body, Foreground = Muted });
			both.Children.Add(col);
		}
		s.Children.Add(both);
		card.Child = s;
		return card;
	}

	public AboutPanel()
	{
		StackPanel body = new StackPanel { Spacing = 12.0, MaxWidth = 860.0, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0.0, 0.0, 12.0, 16.0) };

		StackPanel badges = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14.0 };
		foreach (string name in new[] { "made-by-community", "interstellar-mark" })
			if (AppShell.Brand(name) is { } b) badges.Children.Add(new Image { Source = b, Width = 76.0, Height = 76.0, Stretch = Stretch.Uniform });
		body.Children.Add(badges);

		Border card = RouteBarLook.Panel();
		StackPanel words = new StackPanel { Spacing = 8.0 };
		words.Children.Add(new TextBlock { Text = "INTERSTELLAR ESPORTS", FontSize = 18.0, FontWeight = FontWeight.Black, LetterSpacing = 1.0 });
		foreach (var (heading, text) in Message)
		{
			if (heading != null) words.Children.Add(new TextBlock { Text = heading, Classes = { "section" }, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
			words.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = TypeScale.Body, LineHeight = 19.0 });
		}
		words.Children.Add(new TextBlock { Text = "Interstellar Uplink " + AppUpdate.Current.Short + (AppUpdate.Current.Version == "dev" ? " · development build" : "") + (AppUpdate.Current.Build > 0 ? $" (build {AppUpdate.Current.Build})" : ""), Foreground = Muted, FontSize = TypeScale.Note, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
		card.Child = words;
		body.Children.Add(card);
		body.Children.Add(LooksCard());
		body.Children.Add(DiscordInvite.Card());
		Content = new ScrollViewer { Content = body, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
	}
}
