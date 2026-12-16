using System;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Teams &amp; Party: everything about racing with other people in one place - your racer ID (RSI handle) to give organisers,
/// the party (host, join, members, roles, key), your teams (make, join, keys, members), and the Party status and Team status
/// panels on the game. A party or team set up here works from the Race page in any mode.
/// </summary>
public static class TeamsPartyPage
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Accent = UiTheme.Brush(0xFF03B4C9u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);

	public const string DiscordInvite = "https://discord.gg/ADH2KP4Akp";

	public static Control Build(ShellViewModel shell, IEventDeskSource desk)
	{
		StackPanel body = new StackPanel { Spacing = 12.0 };
		body.Children.Add(RacerId(shell, desk));
		Border party = RouteBarLook.Panel();
		party.Child = new PartyPanel(new ShellPartySource(shell));
		body.Children.Add(party);
		body.Children.Add(new TeamsCard(desk));
		body.Children.Add(StatusPanels(shell));
		return AppShell.Page("Teams & Party", "Your racer ID, your party and your teams. Set them up here; they work from the Race page in any mode.", body);
	}

	/// <summary>The racer ID line: the RSI handle this Co-Driver is signed in as, to give organisers.</summary>
	private static Control RacerId(ShellViewModel shell, IEventDeskSource desk)
	{
		Border card = RouteBarLook.Panel(Accent);
		TextBlock handle = new TextBlock { FontSize = 20.0, FontWeight = FontWeight.Bold, Foreground = Accent, VerticalAlignment = VerticalAlignment.Center };
		TextBlock detail = new TextBlock { FontSize = 12.0, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
		Button copy = new Button { Content = "Copy", VerticalAlignment = VerticalAlignment.Center };
		Button connect = new Button { Content = "Connect", VerticalAlignment = VerticalAlignment.Center };
		connect.Classes.Add("accent");
		connect.Click += async (object? _, RoutedEventArgs _) => await shell.Core.EnsureConnectedAsync();
		copy.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (TopLevel.GetTopLevel(copy)?.Clipboard is { } clip && handle.Text is { Length: > 0 } text && (shell.Core.SignedInAs ?? "").Length > 0)
			{
				await clip.SetTextAsync(text);
				detail.Text = "Copied - paste it when you enter an event or a team.";
			}
		};
		void Fill()
		{
			string who = shell.Core.SignedInAs ?? "";
			bool on = shell.Core.IsConnected && who.Length > 0;
			handle.Text = who.Length > 0 ? who : "Not signed in";
			copy.IsVisible = who.Length > 0;
			connect.IsVisible = !shell.Core.IsConnected && shell.Core.HasKey;
			detail.Text = on
				? "Your racer ID is your RSI handle - one account per RSI name on the Interstellar server. Give it to organisers when you enter an event or join a team."
				: shell.Core.HasKey ? "Not connected to the server right now - your ID shows once you are." : "No login on this PC yet: sign in under Account (or join a party with its key - no account needed).";
		}
		StackPanel line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12.0, Children = { handle, copy, connect } };
		card.Child = new StackPanel { Spacing = 6.0, Children = { new TextBlock { Text = "YOUR RACER ID", Classes = { "section" } }, line, detail, DiscordLine() } };
		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Fill());
		card.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Fill(); tick.Start(); };
		card.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => tick.Stop();
		return card;
	}

	/// <summary>"Find people to race with": the Interstellar Discord invite.</summary>
	public static Control DiscordLine()
	{
		Button join = new Button { Content = "Join the Interstellar Discord" };
		ToolTip.SetTip(join, DiscordInvite);
		join.Click += (object? _, RoutedEventArgs _) => OpenLink(DiscordInvite);
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 10.0,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			Children = { join, new TextBlock { Text = "Find people to race with, events, and help.", Foreground = Muted, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center } }
		};
	}

	public static void OpenLink(string url)
	{
		try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
		catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
	}

	/// <summary>The Party status and Team status panels on the game.</summary>
	private static Control StatusPanels(ShellViewModel shell)
	{
		Border card = RouteBarLook.Panel();
		CheckBox party = new CheckBox { Content = "Party status on the game", IsChecked = GroupPanelsSettings.Current.Party.Shown };
		party.IsCheckedChanged += (object? _, RoutedEventArgs _) => GroupPanelsSettings.Set(GroupPanelsSettings.Current with { Party = GroupPanelsSettings.Current.Party with { Shown = party.IsChecked == true } });
		CheckBox team = new CheckBox { Content = "Team status on the game", IsChecked = GroupPanelsSettings.Current.Team.Shown };
		team.IsCheckedChanged += (object? _, RoutedEventArgs _) => GroupPanelsSettings.Set(GroupPanelsSettings.Current with { Team = GroupPanelsSettings.Current.Team with { Shown = team.IsChecked == true } });
		Button place = new Button { Content = "Place them… (Configure Screen Overlay)" };
		place.Click += (object? _, RoutedEventArgs _) => OverlayLayoutWindow.Open(place, shell);
		card.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "ON THE GAME", Classes = { "section" } },
				new TextBlock { Text = "Small panels over the game. Party status: who's online, roles, how far away, and party race standings. Team status: in a team event, who's driving and each member's role.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				party,
				team,
				place
			}
		};
		return card;
	}
}
