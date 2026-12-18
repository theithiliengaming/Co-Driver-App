using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>The party: your name and colour, host or join, members, roles and the key. Lives on Teams & Party, and in the Party window.</summary>

/// <summary>
/// The Party window: host a party (size, key), join one with a key (no account needed), and - in a party - everyone's
/// name, role (set by the host), colour (theirs, or yours for them on this screen), whether they are online, and how far.
/// </summary>
public sealed class PartyPanel : UserControl
{

	private static readonly IBrush Dim = UiTheme.Brush(0xAAE6E4DEu);

	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);

	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	private static readonly IBrush Accent = UiTheme.Brush(0xFFFF8A3Du);

	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly IPartySource _source;

	private readonly StackPanel _body = new StackPanel { Spacing = 10.0 };

	private string? _typedName;

	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0 };

	private readonly DispatcherTimer _tick;

	private string _drawnKey = "";

	private bool _busy;

	public PartyPanel(IPartySource source)
	{
		_source = source;
		Content = _body;
		_tick = new DispatcherTimer(TimeSpan.FromSeconds(1.0), DispatcherPriority.Background, (object? _, EventArgs _) => Redraw());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_source.Changed += Redraw;
			_tick.Start();
			Redraw(force: true);
		};
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_tick.Stop();
			_source.Changed -= Redraw;
		};
	}

	private void Redraw() => Redraw(force: false);

	/// <summary>Rebuilds the window when the party changed (not while the racer is typing in it); distances refresh each second.</summary>
	private void Redraw(bool force)
	{
		PartyState? party = _source.Party;
		string key = (party?.Revision ?? -1) + "|" + _source.Connected + "|" + _source.Local.Shown + "|" + _source.Local.MyColour + "|" + string.Join(",", (party?.Members ?? new List<PartyMemberInfo>()).Select((PartyMemberInfo m) => m.Uuid + _source.Local.ColourFor(m.Uuid, m.Colour)));
		bool typing = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox;
		if (!force && (key == _drawnKey || typing))
		{
			UpdateDistances();
			return;
		}
		_drawnKey = key;
		_distances.Clear();
		_body.Children.Clear();
		_body.Children.Add(new TextBlock { Text = "PARTY", Classes = { "section" } });
		_body.Children.Add(Note("See your friends on your overlay and Nav Map, and they see you: names, roles and colours, wherever you are on a moon or planet. Positions go through your Co-Driver server about once a second."));
		_body.Children.Add(YouSection(party));
		if (party is { InParty: true } && _source.Connected)
		{
			_body.Children.Add(InPartySection(party));
		}
		else
		{
			_body.Children.Add(HostSection());
			_body.Children.Add(JoinSection());
		}
		_body.Children.Add(_status);
	}

	// ───────────────────────── you

	private Control YouSection(PartyState? party)
	{
		StackPanel box = Section("YOU");
		PartyMemberInfo? me = party?.Members.FirstOrDefault((PartyMemberInfo m) => m.Uuid == _source.SelfUuid);
		// What you've typed survives a redraw (picking a colour redraws the panel), until it is saved or you leave the page.
		TextBox name = new TextBox { Text = _typedName ?? me?.Name ?? _source.Local.MyName, Width = 220.0, Watermark = "your name (2-24 characters)" };
		name.TextChanged += (object? _, TextChangedEventArgs _) => _typedName = name.Text;
		Button saveName = new Button { Content = "Save name" };
		saveName.Click += async (object? _, RoutedEventArgs _) =>
		{
			string? n = PartyJson.Name(name.Text);
			if (n == null)
			{
				Say("A name is 2 to 24 characters.", bad: true);
				return;
			}
			_source.Local.SetMe(n, null);
			_typedName = null;
			if (party is { InParty: true })
			{
				await Ask(new PartyRequest { Action = PartyRequest.Name, Text = n });
			}
			else
			{
				Say("Saved - your party will see you as " + n + ".", bad: false);
			}
		};
		// Saves when you click away too (a valid, changed name), like everything else.
		name.LostFocus += async (object? _, RoutedEventArgs _) =>
		{
			string? n = PartyJson.Name(name.Text);
			if (n == null || n == (me?.Name ?? _source.Local.MyName)) return;
			_source.Local.SetMe(n, null);
			_typedName = null;
			if (party is { InParty: true }) await Ask(new PartyRequest { Action = PartyRequest.Name, Text = n });
			else Say("Saved - your party will see you as " + n + ".", bad: false);
		};
		box.Children.Add(Row(Label("Name"), name, saveName));
		ComboBox colour = ColourChoice(_source.Local.MyColour ?? me?.Colour, "No colour of my own");
		colour.SelectionChanged += async (object? _, SelectionChangedEventArgs _) =>
		{
			string? hex = ChosenColour(colour);
			// Keep the name: a typed (valid) name is saved with the colour, so picking a colour never loses it.
			string? typed = PartyJson.Name(name.Text);
			string keep = typed ?? me?.Name ?? _source.Local.MyName;
			_source.Local.SetMe(keep, hex);
			if (party is { InParty: true })
			{
				if (typed != null && typed != me?.Name) await Ask(new PartyRequest { Action = PartyRequest.Name, Text = typed });
				await Ask(new PartyRequest { Action = PartyRequest.Colour, ColourHex = hex });
			}
			_typedName = null;
		};
		box.Children.Add(Row(Label("My colour"), colour, Note("how your party sees you, unless they change it")));
		CheckBox shown = new CheckBox { Content = "Party markers on", IsChecked = _source.Local.Shown };
		ToolTip.SetTip(shown, "On: your position goes to your party and theirs show on your overlay, Nav Map and HUD - in every mode, Nav included. Off: neither. In a live event the event decides.");
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => _source.Local.SetShown(shown.IsChecked == true);
		box.Children.Add(shown);
		// Party markers a little high or low on your screen? Shift them all up or down (only on your screen).
		Slider lift = new Slider { Minimum = -10, Maximum = 10, Value = _source.Local.MarkerLiftM, Width = 200.0, TickFrequency = 0.5, IsSnapToTickEnabled = true };
		TextBlock liftText = new TextBlock { Text = LiftText(_source.Local.MarkerLiftM), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, Width = 90.0 };
		lift.ValueChanged += (object? _, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e) => liftText.Text = LiftText(e.NewValue);
		lift.PointerCaptureLost += (object? _, Avalonia.Input.PointerCaptureLostEventArgs _) => _source.Local.SetMarkerLift(lift.Value);
		lift.LostFocus += (object? _, RoutedEventArgs _) => _source.Local.SetMarkerLift(lift.Value);
		Button liftReset = new Button { Content = "0" };
		liftReset.Click += (object? _, RoutedEventArgs _) => { lift.Value = 0; _source.Local.SetMarkerLift(0); };
		box.Children.Add(Row(Label("Marker height"), lift, liftText, liftReset, Note("moves every party marker up or down on your screen")));
		if (party is { Hidden: true })
		{
			box.Children.Add(new TextBlock { Text = (party.HiddenReason ?? "Party markers are off for this event") + " - they come back when it ends.", Foreground = Accent, TextWrapping = TextWrapping.Wrap });
		}
		return box;
	}

	private static string LiftText(double m) => Math.Abs(m) < 0.05 ? "as sent" : (m > 0 ? "+" : "") + m.ToString("0.0") + " m";

	// ───────────────────────── not in a party

	private Control HostSection()
	{
		StackPanel box = Section("HOST A PARTY");
		if (!_source.Connected)
		{
			box.Children.Add(Note("Hosting needs Co-Driver connected to your server with your own key (SETUP). To join a friend's party you need no key - use Join below."));
			return box;
		}
		if (_source.IsGuest)
		{
			box.Children.Add(Note("You joined with a party key as a guest: guests can join parties but not host them."));
			return box;
		}
		TextBox name = new TextBox { Width = 220.0, Watermark = "party name (optional)" };
		NumericUpDown size = new NumericUpDown { Minimum = 2, Maximum = 32, Value = 8, Increment = 1, FormatString = "0", Width = 120.0 };
		Button host = new Button { Content = "Host party" };
		host.Classes.Add("accent");
		host.Click += async (object? _, RoutedEventArgs _) =>
		{
			await Ask(new PartyRequest { Action = PartyRequest.Create, Text = string.IsNullOrWhiteSpace(name.Text) ? null : name.Text, MaxSize = (int)(size.Value ?? 8) });
		};
		box.Children.Add(Row(Label("Name"), name));
		box.Children.Add(Row(Label("Up to"), size, Note("people, you included (2-32)")));
		box.Children.Add(host);
		box.Children.Add(Note("You get a key like CD-7KQ4-M2XF to share. Anyone with Co-Driver and the key can join - no sign-up."));
		return box;
	}

	private Control JoinSection()
	{
		StackPanel box = Section("JOIN A PARTY");
		TextBox key = new TextBox { Width = 220.0, Watermark = "CD-XXXX-XXXX", FontFamily = Mono };
		Button join = new Button { Content = "Join" };
		join.Classes.Add("accent");
		join.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (PartyKeys.Normalise(key.Text) == null)
			{
				Say("That is not a party key - it looks like CD-XXXX-XXXX.", bad: true);
				return;
			}
			if (_source.Connected)
			{
				await Ask(new PartyRequest { Action = PartyRequest.Join, Key = key.Text });
				return;
			}
			string? name = PartyJson.Name(_source.Local.MyName);
			if (name == null)
			{
				Say("Put your name in first (YOU ▸ Name ▸ Save name) - your party sees you by it.", bad: true);
				return;
			}
			await Busy(async () =>
			{
				(bool ok, string message) = await _source.JoinAsGuestAsync(key.Text ?? "", name);
				Say(message, !ok);
			});
		};
		box.Children.Add(Row(Label("Party key"), key, join));
		box.Children.Add(Note(_source.Connected
			? "Paste the key your host shared."
			: "No key of your own? That's fine: Co-Driver joins as a guest with the name above, and connects to the server by itself."));
		return box;
	}

	// ───────────────────────── in a party

	private Control InPartySection(PartyState party)
	{
		bool isHost = party.HostUuid == _source.SelfUuid;
		StackPanel box = Section(party.Name.ToUpperInvariant());
		PartyMemberInfo? host = party.Members.FirstOrDefault((PartyMemberInfo m) => m.IsHost);
		box.Children.Add(Note((isHost ? "You host this party" : ("Host: " + (host?.Name ?? "?"))) + "  ·  " + party.Members.Count + " of " + party.MaxSize + " people  ·  " + party.Members.Count((PartyMemberInfo m) => m.Online) + " online"));
		if (isHost && party.Key != null)
		{
			TextBlock keyText = new TextBlock { Text = party.Key, FontFamily = Mono, FontSize = 22.0, FontWeight = FontWeight.Bold, Foreground = Accent, VerticalAlignment = VerticalAlignment.Center };
			Button copy = new Button { Content = "Copy" };
			copy.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
				{
					await clipboard.SetTextAsync(party.Key);
					Say("Key copied - send it to your friends.", bad: false);
				}
			};
			Button newKey = new Button { Content = "New key" };
			ToolTip.SetTip(newKey, "Makes a new key; the old one stops working (people already in stay in).");
			newKey.Click += async (object? _, RoutedEventArgs _) => await Ask(new PartyRequest { Action = PartyRequest.NewKey });
			box.Children.Add(Row(Label("Party key"), keyText, copy, newKey));
			NumericUpDown size = new NumericUpDown { Minimum = 2, Maximum = 32, Value = party.MaxSize, Increment = 1, FormatString = "0", Width = 120.0 };
			Button setSize = new Button { Content = "Set" };
			setSize.Click += async (object? _, RoutedEventArgs _) => await Ask(new PartyRequest { Action = PartyRequest.Size, MaxSize = (int)(size.Value ?? party.MaxSize) });
			box.Children.Add(Row(Label("Up to"), size, Note("people"), setSize));
		}
		box.Children.Add(new TextBlock { Text = "MEMBERS", FontSize = 11.0, FontWeight = FontWeight.Bold, Opacity = 0.8, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) });
		foreach (PartyMemberInfo m in party.Members)
		{
			box.Children.Add(MemberRow(party, m, isHost));
		}
		box.Children.Add(Note("Colours here are what YOU see: pick one for anyone, or keep theirs. Roles are set by the host and everyone sees them under the name."));
		Button leave = new Button { Content = isHost ? "Leave party (hands it to the next person)" : "Leave party" };
		leave.Click += async (object? _, RoutedEventArgs _) => await Ask(new PartyRequest { Action = PartyRequest.Leave });
		box.Children.Add(leave);
		if (isHost)
		{
			Button disband = new Button { Content = "Disband party (everyone leaves)" };
			ToolTip.SetTip(disband, "End the party for everyone at once, instead of each person leaving");
			disband.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (!Equals(disband.Tag, "sure")) { disband.Tag = "sure"; disband.Content = "Really disband for everyone?"; return; }
				await Ask(new PartyRequest { Action = PartyRequest.Disband });
			};
			box.Children.Add(disband);
		}
		if (_source.IsGuest)
		{
			box.Children.Add(Note("You are a guest: leaving the party also ends your guest login on this server."));
		}
		return box;
	}

	private readonly List<(TextBlock Text, string Uuid)> _distances = new List<(TextBlock, string)>();

	private Control MemberRow(PartyState party, PartyMemberInfo m, bool isHost)
	{
		bool me = m.Uuid == _source.SelfUuid;
		string colourNow = _source.Local.ColourFor(m.Uuid, m.Colour);
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("14,*,150,140,80,Auto"), Margin = new Thickness(0.0, 2.0) };
		Ellipse online = new Ellipse { Width = 9.0, Height = 9.0, Fill = m.Online ? Good : Dim, VerticalAlignment = VerticalAlignment.Center };
		ToolTip.SetTip(online, m.Online ? "online" : "not connected");
		Place(row, online, 0);
		StackPanel who = new StackPanel { Spacing = 0.0, VerticalAlignment = VerticalAlignment.Center };
		who.Children.Add(new TextBlock { Text = m.Name + (me ? "  (you)" : ""), FontWeight = FontWeight.SemiBold, Foreground = Brush(colourNow) });
		string tags = string.Join("  ·  ", new[] { m.IsHost ? "host" : null, m.Guest ? "guest" : null, m.Hidden ? "hidden by an event" : null }.Where((string? t) => t != null));
		if (tags.Length > 0)
		{
			who.Children.Add(new TextBlock { Text = tags, FontSize = 11.0, Foreground = Dim });
		}
		Place(row, who, 1);
		if (isHost)
		{
			ComboBox role = new ComboBox { MinWidth = 140.0, FontSize = 12.0 };
			role.Items.Add(new ComboBoxItem { Content = "no role" });
			foreach (string r in PartyRoles.All)
			{
				role.Items.Add(new ComboBoxItem { Content = r });
			}
			role.SelectedIndex = (m.Role == null) ? 0 : (PartyRoles.All.ToList().IndexOf(m.Role) + 1);
			role.SelectionChanged += async (object? _, SelectionChangedEventArgs _) =>
			{
				string? chosen = (role.SelectedIndex <= 0) ? "" : PartyRoles.All[role.SelectedIndex - 1];
				await Ask(new PartyRequest { Action = PartyRequest.Role, Uuid = m.Uuid, RoleName = chosen });
			};
			Place(row, role, 2);
		}
		else
		{
			Place(row, new TextBlock { Text = m.Role ?? "—", VerticalAlignment = VerticalAlignment.Center, Foreground = (m.Role == null) ? Dim : UiTheme.Text }, 2);
		}
		if (!me)
		{
			ComboBox colour = ColourChoice(_source.Local.HasOverride(m.Uuid) ? colourNow : null, "Their colour");
			colour.SelectionChanged += (object? _, SelectionChangedEventArgs _) => _source.Local.SetColour(m.Uuid, ChosenColour(colour));
			Place(row, colour, 3);
		}
		TextBlock distance = new TextBlock { FontFamily = Mono, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0.0, 0.0, 8.0, 0.0) };
		_distances.Add((distance, m.Uuid));
		Place(row, distance, 4);
		if (isHost && !me)
		{
			Button remove = new Button { Content = "Remove", FontSize = 12.0 };
			remove.Click += async (object? _, RoutedEventArgs _) => await Ask(new PartyRequest { Action = PartyRequest.Kick, Uuid = m.Uuid });
			Place(row, remove, 5);
		}
		UpdateDistances();
		return row;
	}

	private void UpdateDistances()
	{
		foreach ((TextBlock text, string uuid) in _distances)
		{
			double? km = _source.DistanceKm(uuid);
			text.Text = (km is double k) ? RouteFormat.ShortDistance(k) : "";
		}
	}

	// ───────────────────────── helpers

	private async Task Ask(PartyRequest request)
	{
		await Busy(async () =>
		{
			PartyReply reply = await _source.AskAsync(request);
			Say(reply.Ok ? (reply.Detail ?? "Done.") : (reply.Error ?? "The server said no."), !reply.Ok);
		});
	}

	private async Task Busy(Func<Task> work)
	{
		if (_busy)
		{
			return;
		}
		_busy = true;
		try
		{
			Say("…", bad: false);
			await work();
		}
		finally
		{
			_busy = false;
		}
	}

	private void Say(string text, bool bad)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Dim;
	}

	private static ComboBox ColourChoice(string? current, string noneText)
	{
		ComboBox box = new ComboBox { MinWidth = 140.0, FontSize = 12.0 };
		box.Items.Add(new ComboBoxItem { Content = noneText, Tag = null });
		foreach (string hex in PartyLocal.Palette)
		{
			box.Items.Add(new ComboBoxItem
			{
				Tag = hex,
				Content = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 6.0,
					Children =
					{
						(Control)new Rectangle { Width = 14.0, Height = 14.0, Fill = Brush(hex), RadiusX = 3.0, RadiusY = 3.0 },
						(Control)new TextBlock { Text = hex, FontFamily = Mono, FontSize = 11.0, VerticalAlignment = VerticalAlignment.Center }
					}
				}
			});
		}
		int at = (current == null) ? 0 : (Array.IndexOf(PartyLocal.Palette, current.ToUpperInvariant()) + 1);
		box.SelectedIndex = Math.Max(0, at);
		return box;
	}

	private static string? ChosenColour(ComboBox box) => (box.SelectedItem as ComboBoxItem)?.Tag as string;

	private static IBrush Brush(string hex)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(hex);
		return new ImmutableSolidColorBrush(Color.FromRgb(r, g, b));
	}

	private static StackPanel Section(string title)
	{
		StackPanel box = new StackPanel { Spacing = 6.0, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };
		box.Children.Add(new TextBlock { Text = title, FontSize = 12.0, FontWeight = FontWeight.Bold, Opacity = 0.9 });
		return box;
	}

	private static TextBlock Label(string text) => new TextBlock { Text = text, Width = 90.0, VerticalAlignment = VerticalAlignment.Center };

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

	private static void Place(Grid grid, Control control, int column)
	{
		Grid.SetColumn(control, column);
		grid.Children.Add(control);
	}
}

