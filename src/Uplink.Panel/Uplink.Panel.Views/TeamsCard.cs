using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Account ▸ Teams: make a team (you are its captain), invite people with its key (TM-XXXX-XXXX), join one with a key, and for
/// captains: copy or renew the key, rename, remove members, disband. Team events are entered by the captain under Race ▸ Event.
/// </summary>
public sealed class TeamsCard : UserControl
{
	private static readonly IBrush Accent = new SolidColorBrush(Color.FromRgb(3, 180, 201));
	private static readonly IBrush Muted = new SolidColorBrush(Color.FromArgb(190, 207, 233, 245));
	private static readonly IBrush Orange = new SolidColorBrush(Color.FromRgb(255, 145, 77));
	private static readonly IBrush Good = new SolidColorBrush(Color.FromRgb(95, 224, 160));

	private readonly IEventDeskSource _desk;
	private readonly StackPanel _teams = new StackPanel { Spacing = 10.0 };
	private readonly TextBlock _status = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
	private string _shape = "";

	public TeamsCard(IEventDeskSource desk)
	{
		_desk = desk;
		TextBox name = new TextBox { Width = 220.0, Watermark = "Team name", MaxLength = 32 };
		Button create = new Button { Content = "Make a team" };
		create.Classes.Add("accent");
		create.Click += async (object? _, RoutedEventArgs _) => { await Act(new EventRequest { Action = EventRequest.TeamCreate, Name = name.Text }); name.Text = ""; };
		TextBox key = new TextBox { Width = 160.0, Watermark = "TM-XXXX-XXXX" };
		Button join = new Button { Content = "Join with key" };
		join.Click += async (object? _, RoutedEventArgs _) => { await Act(new EventRequest { Action = EventRequest.TeamJoin, Key = key.Text }); key.Text = ""; };
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel
		{
			Spacing = 10.0,
			Children =
			{
				new TextBlock { Text = "TEAMS", Classes = { "section" } },
				new TextBlock { Text = "Teams race team events together: one clock, any member whose role may drive can take over, and the team's time stops when its driver finishes. The captain enters the team under Race ▸ Event.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
				_teams,
				new WrapPanel { Orientation = Orientation.Horizontal, Children = { Spaced(name), Spaced(create), Spaced(key), Spaced(join) } },
				_status
			}
		};
		Content = card;
		_desk.Changed += () => Dispatcher.UIThread.Post(() => Fill(force: false));
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => Fill(force: true);
	}

	private static Control Spaced(Control c) { c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0); return c; }

	private void Fill(bool force)
	{
		var teams = _desk.Desk?.Teams ?? new();
		string shape = string.Join("|", teams.Select(t => t.Id + t.Name + t.Key + string.Join(",", t.Members.Select(m => m.Uuid + m.Online + m.Captain))));
		if (!force && shape == _shape) return;
		_shape = shape;
		_teams.Children.Clear();
		if (!_desk.Connected) { _teams.Children.Add(new TextBlock { Text = "Connect to the server to see your teams (Settings ▸ Server).", Foreground = Muted }); return; }
		if (teams.Count == 0) _teams.Children.Add(new TextBlock { Text = "You are not in a team yet.", Foreground = Muted });
		foreach (RacingTeamInfo t in teams) _teams.Children.Add(TeamRow(t));
	}

	private Control TeamRow(RacingTeamInfo t)
	{
		StackPanel box = new StackPanel { Spacing = 6.0 };
		StackPanel head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		head.Children.Add(new TextBlock { Text = t.Name, FontSize = 16.0, FontWeight = FontWeight.Bold });
		if (t.IAmCaptain) head.Children.Add(new Border { Background = new SolidColorBrush(Color.FromArgb(60, 255, 145, 77)), CornerRadius = new CornerRadius(4.0), Padding = new Thickness(6.0, 1.0), Child = new TextBlock { Text = "CAPTAIN", FontSize = 10.0, FontWeight = FontWeight.Bold, Foreground = Orange }, VerticalAlignment = VerticalAlignment.Center });
		box.Children.Add(head);
		WrapPanel members = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (RacingTeamMember m in t.Members)
		{
			StackPanel chip = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5.0, Margin = new Thickness(0.0, 0.0, 14.0, 4.0) };
			chip.Children.Add(new Ellipse { Width = 8.0, Height = 8.0, Fill = m.Online ? Good : Muted, VerticalAlignment = VerticalAlignment.Center });
			chip.Children.Add(new TextBlock { Text = (m.Captain ? "★ " : "") + m.Name, VerticalAlignment = VerticalAlignment.Center });
			if (t.IAmCaptain && !m.Captain)
			{
				Button remove = new Button { Content = "✕", Padding = new Thickness(5.0, 0.0), FontSize = 11.0 };
				ToolTip.SetTip(remove, "Remove " + m.Name + " from the team");
				remove.Click += async (object? _, RoutedEventArgs _) => await Act(new EventRequest { Action = EventRequest.TeamRemove, TeamId = t.Id, Uuid = m.Uuid });
				chip.Children.Add(remove);
			}
			members.Children.Add(chip);
		}
		box.Children.Add(members);
		WrapPanel actions = new WrapPanel { Orientation = Orientation.Horizontal };
		if (t.IAmCaptain)
		{
			actions.Children.Add(Spaced(new TextBlock { Text = "Invite key:", Foreground = Muted, VerticalAlignment = VerticalAlignment.Center }));
			actions.Children.Add(Spaced(new SelectableTextBlock { Text = t.Key, FontFamily = new FontFamily("Consolas"), FontWeight = FontWeight.Bold, Foreground = Accent, VerticalAlignment = VerticalAlignment.Center }));
			Button copy = new Button { Content = "Copy" };
			copy.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (TopLevel.GetTopLevel(this)?.Clipboard is { } clip && t.Key != null) { await clip.SetTextAsync(t.Key); _status.Text = "Key copied - send it to the people you want in the team."; }
			};
			actions.Children.Add(Spaced(copy));
			Button renew = new Button { Content = "New key" };
			ToolTip.SetTip(renew, "Makes a new key; the old one stops working. People already in the team stay.");
			renew.Click += async (object? _, RoutedEventArgs _) => await Act(new EventRequest { Action = EventRequest.TeamNewKey, TeamId = t.Id });
			actions.Children.Add(Spaced(renew));
			TextBox rename = new TextBox { Width = 180.0, Watermark = "New name", MaxLength = 32 };
			Button doRename = new Button { Content = "Rename" };
			doRename.Click += async (object? _, RoutedEventArgs _) => await Act(new EventRequest { Action = EventRequest.TeamRename, TeamId = t.Id, Name = rename.Text });
			actions.Children.Add(Spaced(rename));
			actions.Children.Add(Spaced(doRename));
			Button disband = new Button { Content = "Disband…" };
			disband.Classes.Add("stop");
			disband.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (disband.Tag is not true) { disband.Tag = true; disband.Content = "Press again to disband"; return; }
				await Act(new EventRequest { Action = EventRequest.TeamDisband, TeamId = t.Id });
			};
			actions.Children.Add(Spaced(disband));
		}
		Button leave = new Button { Content = "Leave" };
		ToolTip.SetTip(leave, t.IAmCaptain ? "Leaving passes the captaincy to the next member." : "Leave the team.");
		leave.Click += async (object? _, RoutedEventArgs _) => await Act(new EventRequest { Action = EventRequest.TeamLeave, TeamId = t.Id });
		actions.Children.Add(Spaced(leave));
		box.Children.Add(actions);
		return new Border { Padding = new Thickness(10.0, 8.0), CornerRadius = new CornerRadius(6.0), Background = new SolidColorBrush(Color.FromArgb(40, 3, 180, 201)), Child = box };
	}

	private async Task Act(EventRequest request)
	{
		if (!_desk.Connected && !await _desk.EnsureConnectedAsync()) { _status.Text = "Not connected to the server - Settings ▸ Server."; return; }
		EventReply reply = await _desk.AskAsync(request);
		_status.Text = reply.Ok ? (reply.Detail ?? "Done.") + (reply.Key != null ? " Key: " + reply.Key : "") : reply.Error ?? "The server said no.";
		Fill(force: true);
	}
}
