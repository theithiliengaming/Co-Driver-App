using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// The server owner's dashboard: everyone with a role - moderators, staff, marshals - their keys, passphrases and
/// when they were last on. Changes (add, promote, demote, remove, revoke, new key, take off an event) are queued, then
/// sent together with Update server; everyone's Co-Driver picks up their new permissions at once (or when they next
/// sign in). The server only accepts these from the owner, whatever this window shows.
/// </summary>
public sealed class OwnerDashboardWindow : Window
{
	private static OwnerDashboardWindow? _open;
	private static readonly IBrush Dim = new ImmutableSolidColorBrush(Color.FromArgb(170, 230, 228, 222));
	private static readonly IBrush Good = new ImmutableSolidColorBrush(Color.FromRgb(95, 224, 160));
	private static readonly IBrush Bad = new ImmutableSolidColorBrush(Color.FromRgb(255, 107, 107));
	private static readonly IBrush Warn = new ImmutableSolidColorBrush(Color.FromRgb(255, 214, 102));
	private static readonly IBrush Accent = new ImmutableSolidColorBrush(Color.FromRgb(255, 138, 61));
	private static readonly IBrush Rule = new ImmutableSolidColorBrush(Color.FromArgb(40, 255, 255, 255));
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly IEventDeskSource _source;
	private readonly StackPanel _people = new StackPanel { Spacing = 0.0 };
	private readonly StackPanel _keys = new StackPanel { Spacing = 2.0 };
	private readonly StackPanel _marshals = new StackPanel { Spacing = 2.0 };
	private readonly StackPanel _pending = new StackPanel { Spacing = 2.0 };
	private readonly StackPanel _results = new StackPanel { Spacing = 4.0 };
	private readonly TextBlock _head = new TextBlock { FontSize = 12.0, Foreground = Dim, TextWrapping = TextWrapping.Wrap };
	private readonly Button _apply = new Button { Content = "Update server" };
	private readonly List<(string Text, EventRequest Request)> _queue = new();
	private string _shape = "";

	public static void Open(Window owner, IEventDeskSource source)
	{
		if (source.Desk is not { IsOwner: true })
		{
			return;
		}
		if (_open != null && _open.IsVisible)
		{
			_open.Activate();
			return;
		}
		_open = new OwnerDashboardWindow(source);
		_open.Closed += (object? _, EventArgs _) => _open = null;
		_open.Show(owner);
	}

	public OwnerDashboardWindow(IEventDeskSource source)
	{
		_source = source;
		Title = "Co-Driver · Owner dashboard";
		Width = 1100.0;
		Height = 820.0;
		MinWidth = 900.0;
		_apply.Classes.Add("accent");
		_apply.Click += async (object? _, RoutedEventArgs _) => await ApplyAsync();
		Button discard = new Button { Content = "Discard changes" };
		discard.Click += (object? _, RoutedEventArgs _) => { _queue.Clear(); DrawPending(); };

		StackPanel body = new StackPanel { Spacing = 12.0, Margin = new Thickness(18.0) };
		body.Children.Add(new TextBlock { Text = "OWNER DASHBOARD", FontSize = 20.0, FontWeight = FontWeight.Black, Foreground = Accent });
		body.Children.Add(_head);
		body.Children.Add(Head("PEOPLE"));
		body.Children.Add(Columns("NAME", "ROLE", "KEY", "PASSPHRASE", "LAST ON", ""));
		body.Children.Add(_people);
		body.Children.Add(AddPerson());
		body.Children.Add(Head("KEYS NOT USED YET"));
		body.Children.Add(_keys);
		body.Children.Add(Head("MARSHALS ON EVENTS"));
		body.Children.Add(_marshals);
		body.Children.Add(Head("CHANGES TO SEND"));
		body.Children.Add(_pending);
		body.Children.Add(Row(_apply, discard));
		body.Children.Add(_results);
		Content = new ScrollViewer { Content = body };
		_source.Changed += Refresh;
		Closed += (object? _, EventArgs _) => _source.Changed -= Refresh;
		Refresh();
		DrawPending();
	}

	private void Refresh()
	{
		EventDeskState? desk = _source.Desk;
		if (desk is not { IsOwner: true })
		{
			_head.Text = "Only the server's owner can use this dashboard.";
			_people.Children.Clear();
			return;
		}
		string shape = string.Join("|", desk.Coordinators.Select(c => c.Uuid + c.Lead + c.Online + c.HasPassphrase))
			+ string.Join("|", desk.Keys.Select(k => k.Id + k.Revoked + k.UsedBy))
			+ string.Join("|", desk.Events.Select(e => e.Id + string.Join(",", e.Staff.Select(m => m.Uuid))));
		if (shape == _shape) return;
		_shape = shape;
		int mods = desk.Coordinators.Count(c => c.Lead && !c.Owner), staff = desk.Coordinators.Count(c => !c.Lead);
		_head.Text = $"Signed in as {desk.Name}, the owner. {mods} moderator(s), {staff} staff. Changes below wait in CHANGES TO SEND until you press Update server; then everyone's Co-Driver picks up their new permissions straight away (or when they next sign in).";
		DrawPeople(desk);
		DrawKeys(desk);
		DrawMarshals(desk);
	}

	private void DrawPeople(EventDeskState desk)
	{
		_people.Children.Clear();
		foreach (DeskCoordinator c in desk.Coordinators)
		{
			bool me = c.Uuid == desk.Uuid;
			List<DeskKey> keys = desk.Keys.Where(k => k.HolderUuid == c.Uuid && !k.Revoked).ToList();
			Grid g = Line();
			Place(g, Row(new Ellipse { Width = 8.0, Height = 8.0, Fill = c.Online ? Good : Dim }, new TextBlock { Text = c.Name + (me ? "  (you)" : ""), FontWeight = FontWeight.SemiBold }), 0);
			if (c.Owner)
			{
				Place(g, new TextBlock { Text = "Owner", Foreground = Accent, FontWeight = FontWeight.Bold }, 1);
			}
			else
			{
				ComboBox role = new ComboBox { MinWidth = 130.0, FontSize = 12.0 };
				role.Items.Add(new ComboBoxItem { Content = "Moderator" });
				role.Items.Add(new ComboBoxItem { Content = "Staff" });
				role.SelectedIndex = c.Lead ? 0 : 1;
				string uuid = c.Uuid;
				role.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
				{
					bool toModerator = role.SelectedIndex == 0;
					_queue.RemoveAll(q => q.Request.Action == EventRequest.SetRole && q.Request.Uuid == uuid);
					if (toModerator != c.Lead) Queue($"{c.Name}: make {(toModerator ? "moderator" : "staff")}", new EventRequest { Action = EventRequest.SetRole, Uuid = uuid, Lead = toModerator });
				};
				Place(g, role, 1);
			}
			Place(g, new TextBlock { Text = keys.Count == 0 ? "none" : string.Join(", ", keys.Select(k => "…" + k.Ends)), FontFamily = Mono, FontSize = 12.0 }, 2);
			Place(g, new TextBlock { Text = c.Lead || c.Owner ? (c.HasPassphrase ? "set" : "NOT SET") : "not needed", Foreground = (c.Lead || c.Owner) && !c.HasPassphrase ? Warn : Dim, FontSize = 12.0 }, 3);
			Place(g, new TextBlock { Text = c.Online ? "online now" : c.LastSeenUtc is { } seen ? seen.ToLocalTime().ToString("d MMM HH:mm", CultureInfo.InvariantCulture) : "-", Foreground = Dim, FontSize = 12.0 }, 4);
			StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0 };
			Button newKey = Small("New key");
			ToolTip.SetTip(newKey, "A fresh key that is theirs at once (to replace a lost or leaked one: revoke the old one too).");
			string id = c.Uuid;
			newKey.Click += (object? _, RoutedEventArgs _) => Queue($"{c.Name}: a new key", new EventRequest { Action = EventRequest.MakeCoordinatorKey, Uuid = id });
			actions.Children.Add(newKey);
			foreach (DeskKey k in keys.Where(_ => !c.Owner))
			{
				Button revoke = Small("Revoke …" + k.Ends);
				string keyId = k.Id;
				revoke.Click += (object? _, RoutedEventArgs _) => Queue($"{c.Name}: revoke key …{k.Ends}" + (keys.Count == 1 ? " (their last: they lose access)" : ""), new EventRequest { Action = EventRequest.RevokeKey, Key = keyId });
				actions.Children.Add(revoke);
			}
			if (!me && !c.Owner)
			{
				Button remove = Small("Remove");
				remove.Click += (object? _, RoutedEventArgs _) => Queue($"{c.Name}: remove (keys revoked, off every event)", new EventRequest { Action = EventRequest.RemoveCoordinator, Uuid = id });
				actions.Children.Add(remove);
			}
			Place(g, actions, 5);
			_people.Children.Add(g);
		}
	}

	private Control AddPerson()
	{
		TextBox name = new TextBox { Width = 220.0, Watermark = "who it's for (a note)" };
		ComboBox role = new ComboBox { MinWidth = 130.0 };
		role.Items.Add(new ComboBoxItem { Content = "Staff" });
		role.Items.Add(new ComboBoxItem { Content = "Moderator" });
		role.SelectedIndex = 0;
		Button add = new Button { Content = "Add person" };
		add.Click += (object? _, RoutedEventArgs _) =>
		{
			string who = EventNames.Clean(name.Text) ?? "someone new";
			bool mod = role.SelectedIndex == 1;
			Queue($"New {(mod ? "moderator" : "staff")} key for {who}", new EventRequest { Action = EventRequest.MakeCoordinatorKey, Lead = mod, Name = who });
			name.Text = "";
		};
		StackPanel p = new StackPanel { Spacing = 4.0, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		p.Children.Add(Row(new TextBlock { Text = "Add someone", FontWeight = FontWeight.SemiBold, Width = 110.0 }, name, role, add));
		p.Children.Add(Note("Makes a key for them (shown after Update server). Send it privately with the name they should sign in with; it becomes theirs the first time they use it."));
		return p;
	}

	private void DrawKeys(EventDeskState desk)
	{
		_keys.Children.Clear();
		List<DeskKey> waiting = desk.Keys.Where(k => k.UsedBy == null && !k.Revoked && !k.Expired).ToList();
		if (waiting.Count == 0)
		{
			_keys.Children.Add(Note("None."));
			return;
		}
		foreach (DeskKey k in waiting)
		{
			Button revoke = Small("Revoke");
			string id = k.Id;
			revoke.Click += (object? _, RoutedEventArgs _) => Queue($"Revoke unused key …{k.Ends}" + (k.Label != null ? $" ({k.Label})" : ""), new EventRequest { Action = EventRequest.RevokeKey, Key = id });
			_keys.Children.Add(Row(new TextBlock { Text = "…" + k.Ends, FontFamily = Mono, Width = 80.0 }, new TextBlock { Text = (k.Owner ? "owner" : k.Lead ? "moderator" : "staff") + " key", Width = 120.0, FontSize = 12.0 },
				Note($"for {k.Label ?? "?"} · made {k.MadeUtc.ToLocalTime():d MMM} by {k.MadeBy}"), revoke));
		}
	}

	private void DrawMarshals(EventDeskState desk)
	{
		_marshals.Children.Clear();
		List<DeskEvent> staffed = desk.Events.Where(e => e.Staff.Count > 0).ToList();
		if (staffed.Count == 0)
		{
			_marshals.Children.Add(Note("No marshals on any event. Add them on the event in Race Control (MARSHALS)."));
			return;
		}
		foreach (DeskEvent e in staffed)
		{
			foreach (DeskCoordinator m in e.Staff)
			{
				Button off = Small("Take off");
				string eventId = e.Id, uuid = m.Uuid;
				off.Click += (object? _, RoutedEventArgs _) => Queue($"{m.Name}: no longer a marshal on {e.Name}", new EventRequest { Action = EventRequest.Staff, EventId = eventId, Uuid = uuid, On = false });
				_marshals.Children.Add(Row(new TextBlock { Text = m.Name, Width = 200.0, FontWeight = FontWeight.SemiBold }, Note("marshal on " + e.Name + $" ({e.Phase})"), off));
			}
		}
	}

	private void Queue(string text, EventRequest request)
	{
		if (_queue.Any(q => q.Text == text)) return;
		_queue.Add((text, request));
		DrawPending();
	}

	private void DrawPending()
	{
		_pending.Children.Clear();
		if (_queue.Count == 0)
		{
			_pending.Children.Add(Note("No changes waiting."));
		}
		for (int i = 0; i < _queue.Count; i++)
		{
			int at = i;
			Button undo = Small("✕");
			undo.Click += (object? _, RoutedEventArgs _) => { _queue.RemoveAt(at); DrawPending(); };
			_pending.Children.Add(Row(new TextBlock { Text = $"{i + 1}. {_queue[i].Text}" }, undo));
		}
		_apply.IsEnabled = _queue.Count > 0;
		_apply.Content = _queue.Count > 0 ? $"Update server ({_queue.Count})" : "Update server";
	}

	private async Task ApplyAsync()
	{
		_apply.IsEnabled = false;
		_results.Children.Clear();
		List<(string Text, EventRequest Request)> sending = _queue.ToList();
		_queue.Clear();
		DrawPending();
		foreach ((string text, EventRequest request) in sending)
		{
			EventReply reply = await _source.AskAsync(request);
			IBrush tone = reply.Ok ? Good : Bad;
			StackPanel line = new StackPanel { Spacing = 2.0 };
			line.Children.Add(Row(new TextBlock { Text = reply.Ok ? "✓" : "✗", Foreground = tone, FontWeight = FontWeight.Bold, Width = 16.0 }, new TextBlock { Text = text, FontWeight = FontWeight.SemiBold },
				Note(reply.Ok ? reply.Detail ?? "done" : reply.Error ?? "refused")));
			if (reply.Ok && reply.Key != null)
			{
				string key = reply.Key;
				Button copy = Small("Copy");
				copy.Click += async (object? _, RoutedEventArgs _) =>
				{
					if (Clipboard != null) await Clipboard.SetTextAsync(key);
				};
				line.Children.Add(Row(new TextBlock { Text = "      " + key, FontFamily = Mono, FontSize = 16.0, FontWeight = FontWeight.Bold, Foreground = Accent }, copy, Note("shown once - send it privately")));
			}
			_results.Children.Add(line);
		}
		_results.Children.Insert(0, Note($"Sent {sending.Count} change(s) to the server at {DateTime.Now:HH:mm:ss}. Everyone online has their new permissions now."));
		DrawPending();
	}

	private static Grid Line() => new Grid { ColumnDefinitions = new ColumnDefinitions("240,150,120,110,120,*"), MinHeight = 32.0 };

	private static Control Columns(params string[] heads)
	{
		Grid g = Line();
		for (int i = 0; i < heads.Length; i++) Place(g, new TextBlock { Text = heads[i], FontSize = 11.0, FontWeight = FontWeight.Bold, Foreground = Dim }, i);
		return new Border { BorderBrush = Rule, BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0), Child = g };
	}

	private static void Place(Grid grid, Control control, int column)
	{
		control.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(control, column);
		grid.Children.Add(control);
	}

	private static Button Small(string text) => new Button { Content = text, FontSize = 11.0, Padding = new Thickness(8.0, 2.0) };

	private static TextBlock Head(string text) => new TextBlock { Text = text, FontSize = 12.0, FontWeight = FontWeight.Bold, Opacity = 0.9, Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };

	private static TextBlock Note(string text) => new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = Dim, VerticalAlignment = VerticalAlignment.Center };

	private static StackPanel Row(params Control[] items)
	{
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		foreach (Control c in items)
		{
			c.VerticalAlignment = VerticalAlignment.Center;
			row.Children.Add(c);
		}
		return row;
	}
}
