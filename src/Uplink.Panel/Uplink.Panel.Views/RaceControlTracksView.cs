using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Navigation;

namespace Uplink.Panel.Views;

/// <summary>
/// Race Control ▸ Tracks (v2.1, owner 27 Dec 2026): the Track Library. Every official track on the server, with who sent
/// it and whether this PC has it. Staff send a route from here (or from the route's menu in My Routes) and it becomes an
/// official track every racer gets. Refresh asks the server to read its tracks again and downloads what changed; a
/// change on the server comes to every open library by itself.
/// </summary>
public sealed class RaceControlTracksView : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);

	private readonly ITrackLibrarySource _tracks;
	private readonly IEventDeskSource _desk;
	private readonly StackPanel _list = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap, Foreground = Muted };
	private readonly ComboBox _route = new ComboBox { MinWidth = 260.0, PlaceholderText = "Pick one of your routes" };
	private readonly Button _send = new Button { Content = "Send to Race Control" };
	private readonly Button _refresh = new Button { Content = "⟳ Refresh" };
	private string _shape = "-";

	public RaceControlTracksView(ITrackLibrarySource tracks, IEventDeskSource desk)
	{
		_tracks = tracks;
		_desk = desk;
		ToolTip.SetTip(_refresh, "The server reads its tracks again (tracks put on the droplet too) and this PC downloads what changed.");
		ToolTip.SetTip(_send, "Sends the route as an official track. Sending the same route again replaces its track.");
		_refresh.Click += async (object? _, RoutedEventArgs _) =>
		{
			_refresh.IsEnabled = false;
			_status.Text = "Refreshing…";
			try { _status.Text = Cap(await _tracks.RefreshAsync()) + "."; }
			finally { _refresh.IsEnabled = true; }
			Build(force: true);
		};
		_send.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (_route.SelectedItem is not ComboBoxItem { Tag: RouteLayer route }) { _status.Text = "Pick a route to send first."; return; }
			_send.IsEnabled = false;
			_status.Text = "Sending '" + route.Name + "'…";
			try
			{
				string? problem = await _tracks.SendRouteAsync(route);
				_status.Text = problem == null ? "'" + route.Name + "' is in the library; every racer's Uplink is getting it." : "'" + route.Name + "' wasn't sent: " + problem + ".";
			}
			finally { _send.IsEnabled = true; }
		};

		Border sendCard = RouteBarLook.Panel();
		sendCard.Child = new StackPanel { Spacing = 6.0, Children =
		{
			new TextBlock { Text = "Send a Route", Classes = { "section" } },
			new TextBlock { Text = "A route on a track's moon or planet becomes an official track here. Only event staff (with a staff key) can send routes.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
			new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { _route, _send } }
		} };
		Border libCard = RouteBarLook.Panel();
		libCard.Child = new StackPanel { Spacing = 6.0, Children =
		{
			new DockPanel { Children = { Right(_refresh), new TextBlock { Text = "Track Library", Classes = { "section" }, VerticalAlignment = VerticalAlignment.Center } } },
			new TextBlock { Text = "The official tracks on the server. Every racer's Uplink lists them under Tracks and downloads them by itself.", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
			_list
		} };
		Content = new ScrollViewer
		{
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
			Content = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 6.0), MaxWidth = 980.0, HorizontalAlignment = HorizontalAlignment.Left, Children = { _status, sendCard, libCard } }
		};
		Action changed = () => Dispatcher.UIThread.Post(() => Build());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tracks.TracksChanged += changed; _desk.Changed += changed; Build(force: true); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tracks.TracksChanged -= changed; _desk.Changed -= changed; };
	}

	private static void MapSummaryOf(RaceControlTrack t, out Uplink.Protocol.MapSummary summary) => summary = t.Summary;

	private static Control Right(Control c) { DockPanel.SetDock(c, Dock.Right); return c; }

	private static string Cap(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s[1..];

	private void Build(bool force = false)
	{
		var all = _tracks.OfficialTracks;
		bool staff = _tracks.IsStaff;
		string shape = staff + "|" + string.Join(";", all.Select(t => $"{t.Summary.Id}/{t.Summary.Revision}/{t.OnThisPc}")) + "|" + string.Join(";", _desk.Routes.Select(r => r.Id + r.Name)) + "|" + string.Join(";", (_desk.Desk?.Community ?? new()).Select(c => c.Settings.TrackId + "/" + c.Settings.Published));
		if (!force && shape == _shape) return;
		_shape = shape;

		_send.IsEnabled = staff;
		object? was = (_route.SelectedItem as ComboBoxItem)?.Tag;
		_route.Items.Clear();
		foreach (RouteLayer r in _desk.Routes.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase))
		{
			var item = new ComboBoxItem { Content = (r.Name.Length > 0 ? r.Name : "Untitled") + (r.Container.Length > 0 ? " · " + r.Container : ""), Tag = r };
			_route.Items.Add(item);
			if (was is RouteLayer w && w.Id == r.Id) _route.SelectedItem = item;
		}

		_list.Children.Clear();
		if (all.Count == 0)
		{
			_list.Children.Add(new TextBlock { Text = "No official tracks on the server yet.", Foreground = Muted, FontSize = 12.0 });
			return;
		}
		foreach (var t in all.OrderBy(t => t.Summary.Name, StringComparer.OrdinalIgnoreCase))
		{
			int gates = t.Summary.Points.Count(p => p.IsGate);
			var words = new TextBlock
			{
				Text = $"{t.Summary.Location} · {(t.Summary.Kind == "body" ? "Moon or Planet" : "Station or Space")} · {t.Summary.Points.Count} points, {gates} gates · {t.SentBy}",
				Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap
			};
			var here = new TextBlock { Text = t.OnThisPc ? "✓ On This PC" : "Downloading…", Foreground = t.OnThisPc ? Good : Muted, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center };
			var row = new DockPanel { LastChildFill = true };
			var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, VerticalAlignment = VerticalAlignment.Center };
			right.Children.Add(here);
			if (staff)
			{
				// v2.1: put the track on the Community Leaderboard, with its instructions and pre-start steps.
				var community = Ui.Little(new Button { Content = (_desk.Desk?.Community.FirstOrDefault(c => c.Settings.TrackId == t.Summary.Id) is { } c ? (c.Settings.Published ? "★ Community…" : "Community (Hidden)…") : "Community…") });
				ToolTip.SetTip(community, "Publish this track on the Interstellar Community Leaderboard for anyone to race solo, with its instructions, pre-start steps and finish.");
				MapSummaryOf(t, out var summary);
				community.Click += (object? _, RoutedEventArgs _) => CommunityTrackEditor.Open(TopLevel.GetTopLevel(this) as Window, _desk, _tracks, summary);
				right.Children.Add(community);
				var remove = Ui.Little(new Button { Content = "Remove" });
				ToolTip.SetTip(remove, t.SentByMe ? "Takes the track out of the library for everyone." : "Only whoever sent it, or a moderator, can take it out.");
				Guid id = t.Summary.Id;
				string name = t.Summary.Name;
				remove.Click += async (object? _, RoutedEventArgs _) =>
				{
					remove.IsEnabled = false;
					string? problem = await _tracks.RemoveAsync(id);
					_status.Text = problem == null ? "'" + name + "' is out of the library." : "'" + name + "' wasn't removed: " + problem + ".";
					remove.IsEnabled = true;
				};
				right.Children.Add(remove);
			}
			DockPanel.SetDock(right, Dock.Right);
			row.Children.Add(right);
			row.Children.Add(new StackPanel { Spacing = 2.0, Children = { new TextBlock { Text = t.Summary.Name, FontWeight = FontWeight.SemiBold, FontSize = 14.0 }, words } });
			_list.Children.Add(new Border { Padding = new Thickness(8.0, 6.0), CornerRadius = new CornerRadius(6.0), Background = UiTheme.Brush(0x14FFFFFFu), Child = row });
		}
	}
}
