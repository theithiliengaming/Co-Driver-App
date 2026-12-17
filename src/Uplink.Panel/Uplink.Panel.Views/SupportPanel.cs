using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Settings ▸ Support: ask Interstellar for help from inside Co-Driver. The request goes to the server with who sent it;
/// moderators and the owner are told at once (in Co-Driver, and in the staff Discord channel), or when they next sign in,
/// and mark it handled here. Also the Interstellar Discord invite.
/// </summary>
public sealed class SupportPanel : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Orange = UiTheme.Brush(0xFFFF914Du);

	private readonly IEventDeskSource _desk;
	private readonly StackPanel _mine = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _staff = new StackPanel { Spacing = 10.0 };
	private readonly Border _staffCard;
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Foreground = Muted };
	private string _shape = "-";

	public SupportPanel(IEventDeskSource desk)
	{
		_desk = desk;
		ComboBox topic = new ComboBox { MinWidth = 260.0 };
		foreach (string t in SupportTicket.Subjects) topic.Items.Add(t);
		topic.SelectedIndex = 0;
		TextBox message = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 110.0, MaxLength = SupportTicket.MaxMessage, Watermark = "What happened? Which event or race, roughly when, and what you expected. Don't include passwords or keys." };
		Button send = new Button { Content = "Send to Interstellar" };
		send.Classes.Add("accent");
		send.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (!_desk.Connected && !await _desk.EnsureConnectedAsync()) { Say("Not connected to the server - check Settings ▸ Server, or ask in the Discord.", bad: true); return; }
			send.IsEnabled = false;
			try
			{
				EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.Support, Status = topic.SelectedItem as string, Note = message.Text });
				Say(reply.Ok ? reply.Detail ?? "Sent." : reply.Error ?? "The server said no.", !reply.Ok);
				if (reply.Ok) message.Text = "";
			}
			finally { send.IsEnabled = true; }
		};

		Border ask = RouteBarLook.Panel();
		ask.Child = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				new TextBlock { Text = "CONTACT SUPPORT", Classes = { "section" } },
				new TextBlock { Text = "Something wrong with Co-Driver, your timing, an event or your login? Tell us here. Your RSI handle is sent with it, and Interstellar's moderators are told straight away.", TextWrapping = TextWrapping.Wrap, Foreground = Muted, FontSize = 12.0 },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = "Topic", VerticalAlignment = VerticalAlignment.Center, Width = 50.0 }, topic } },
				message,
				send,
				_status,
				new TextBlock { Text = "YOUR REQUESTS", FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Muted, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) },
				_mine,
				DiscordInvite.Compact("We encourage you to use the Discord ticket system in our server as well.")
			}
		};
		_staffCard = RouteBarLook.Panel(Orange);
		_staffCard.Child = new StackPanel { Spacing = 8.0, Children = { new TextBlock { Text = "OPEN SUPPORT REQUESTS (MODERATORS)", Classes = { "section" } }, _staff } };
		Content = new ScrollViewer
		{
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
			Content = new StackPanel { Spacing = 12.0, Margin = new Thickness(0.0, 0.0, 12.0, 12.0), MaxWidth = 900.0, HorizontalAlignment = HorizontalAlignment.Left, Children = { _staffCard, ask } }
		};
		_desk.Changed += () => Dispatcher.UIThread.Post(Fill);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _shape = "-"; Fill(); };
	}

	private void Say(string text, bool bad)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Good;
	}

	private void Fill()
	{
		EventDeskState? d = _desk.Desk;
		string shape = d == null ? "" : string.Join("|", d.MySupport.Select(t => t.Id + t.Open)) + "#" + string.Join("|", d.Support.Select(t => t.Id)) + d.IsLead + d.IsOwner;
		if (shape == _shape) return;
		_shape = shape;
		_mine.Children.Clear();
		if (d == null || d.MySupport.Count == 0) _mine.Children.Add(new TextBlock { Text = "None yet.", Foreground = Muted, FontSize = 12.0 });
		else
			foreach (SupportTicket t in d.MySupport)
				_mine.Children.Add(new TextBlock
				{
					Text = $"{t.CreatedUtc.ToLocalTime():ddd d MMM HH:mm} · {t.Topic} · " + (t.Open ? "waiting for staff" : $"handled by {t.ClosedBy}"),
					Foreground = t.Open ? Orange : Good,
					FontSize = 12.0,
					TextWrapping = TextWrapping.Wrap
				});

		bool staff = d is { IsLead: true } or { IsOwner: true };
		_staffCard.IsVisible = staff;
		_staff.Children.Clear();
		if (!staff) return;
		if (d!.Support.Count == 0) { _staff.Children.Add(new TextBlock { Text = "Nothing open. 🎉", Foreground = Muted }); return; }
		foreach (SupportTicket t in d.Support)
		{
			Button done = new Button { Content = "Mark handled" };
			string id = t.Id;
			done.Click += async (object? _, RoutedEventArgs _) =>
			{
				EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.SupportClose, TicketId = id });
				Say(reply.Ok ? reply.Detail ?? "Done." : reply.Error ?? "The server said no.", !reply.Ok);
			};
			_staff.Children.Add(new StackPanel
			{
				Spacing = 3.0,
				Children =
				{
					new TextBlock { Text = $"{t.RsiHandle} ({t.Name}) · {t.Topic}", FontWeight = FontWeight.SemiBold },
					new TextBlock { Text = $"{t.CreatedUtc.ToLocalTime():ddd d MMM HH:mm} · request {t.Id}", FontSize = 11.0, Foreground = Muted },
					new SelectableTextBlock { Text = t.Message, TextWrapping = TextWrapping.Wrap, FontSize = 12.5 },
					done
				}
			});
		}
	}
}
