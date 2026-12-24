using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>Draws one news post the same way everywhere: Home ▸ News and the owner's preview.</summary>
public static class NewsCards
{
	private static readonly IBrush Muted = UiTheme.Brush(0xFFB4AFA1u);
	private static readonly IBrush Text = UiTheme.Brush(0xFFE6E4DEu);
	private static readonly IBrush Fill = UiTheme.Brush(0xFF0A1618u);

	private static IBrush EdgeOf(NewsPost p)
	{
		string hex = (p.Color ?? NewsKinds.Color(p.Kind)).TrimStart('#');
		return UiTheme.Brush(0xFF000000u | Convert.ToUInt32(hex, 16));
	}

	public static Control Card(NewsPost p, bool unread, Action? onOpen = null)
	{
		IBrush edge = EdgeOf(p);
		StackPanel box = new StackPanel { Spacing = Ui.S6 };
		Border tag = new Border { CornerRadius = new CornerRadius(Ui.RadiusInner), Padding = new Thickness(Ui.S6, Ui.S2), Background = edge, Child = new TextBlock { Text = NewsKinds.Label(p.Kind).ToUpperInvariant(), FontSize = Ui.TextSmall, FontWeight = FontWeight.Bold, Foreground = UiTheme.Brush(0xFF050C0Du) } };
		StackPanel head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { tag } };
		if (p.Pinned) head.Children.Add(new TextBlock { Text = "📌 Pinned", FontSize = Ui.TextSmall, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center });
		if (unread) head.Children.Add(new Border { Width = 8.0, Height = 8.0, CornerRadius = new CornerRadius(4.0), Background = UiTheme.Brush(0xFFFD904Cu), VerticalAlignment = VerticalAlignment.Center });
		head.Children.Add(new TextBlock { Text = $"{p.Author} · {(p.PostedUtc == default ? "now" : p.PostedUtc.ToLocalTime().ToString("ddd d MMM yyyy, HH:mm"))}", FontSize = Ui.TextSmall, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center });
		box.Children.Add(head);
		box.Children.Add(new TextBlock { Text = p.Title, FontSize = Ui.TextTab, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap });
		foreach (string para in p.Body.Split("\n\n", StringSplitOptions.RemoveEmptyEntries))
			box.Children.Add(new TextBlock { Text = para.Trim(), FontSize = Ui.TextBody, Foreground = Text, TextWrapping = TextWrapping.Wrap });
		if (p.Fields.Count > 0)
		{
			WrapPanel fields = new WrapPanel();
			foreach (NewsField f in p.Fields)
				fields.Children.Add(new StackPanel { Margin = new Thickness(0.0, 0.0, Ui.S24, Ui.S6), MinWidth = 140.0, Children =
				{
					new TextBlock { Text = f.Name, FontSize = Ui.TextSmall, FontWeight = FontWeight.Bold, Foreground = edge },
					new TextBlock { Text = f.Value, FontSize = Ui.TextNote, TextWrapping = TextWrapping.Wrap, MaxWidth = 260.0 }
				} });
			box.Children.Add(fields);
		}
		if (p.Url is { } url)
		{
			Button link = Ui.Little(new Button { Content = (p.UrlLabel ?? "Open") + " ↗", HorizontalAlignment = HorizontalAlignment.Left });
			ToolTip.SetTip(link, url);
			link.Click += (object? _, RoutedEventArgs _) =>
			{
				try { Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true }); } catch (Exception) { }
				onOpen?.Invoke();
			};
			box.Children.Add(link);
		}
		return new Border
		{
			Background = Fill,
			CornerRadius = new CornerRadius(Ui.Radius),
			BorderBrush = edge,
			BorderThickness = new Thickness(3.0, 0.0, 0.0, 0.0),
			Padding = new Thickness(Ui.CardInset),
			Child = box
		};
	}
}

/// <summary>Home ▸ News (v1.5.3): Interstellar eSports posts for every racer, newest first, with an unread mark.</summary>
public sealed class NewsPanel : UserControl
{
	private readonly StackPanel _list = new StackPanel { Spacing = Ui.S8 };
	private readonly TextBlock _title = new TextBlock { Text = "News", Classes = { "section" }, VerticalAlignment = VerticalAlignment.Center };
	private readonly Button _readAll = Ui.Little(new Button { Content = "Mark All Read" });
	private bool _showAll;
	private string _shape = "-";

	public NewsPanel()
	{
		_readAll.Click += (object? _, RoutedEventArgs _) => NewsFeed.MarkRead(NewsFeed.Posts);
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel { Spacing = Ui.S8, Children = { new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S12, Children = { _title, _readAll } }, _list } };
		Content = card;
		void Changed() => Dispatcher.UIThread.Post(Draw);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { NewsFeed.Changed += Changed; _shape = "-"; Draw(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => NewsFeed.Changed -= Changed;
	}

	private void Draw()
	{
		IReadOnlyList<NewsPost> posts = NewsFeed.Posts;
		string shape = string.Join(";", posts.Select(p => p.Id + p.Title.Length + p.Body.Length + p.Pinned + NewsFeed.IsRead(p))) + _showAll;
		if (shape == _shape) return;
		_shape = shape;
		int unread = NewsFeed.Unread;
		_title.Text = unread > 0 ? $"News · {unread} new" : "News";
		_readAll.IsVisible = unread > 0;
		IsVisible = posts.Count > 0;
		_list.Children.Clear();
		// The newest three (and every pinned or unread one); the rest behind Show All.
		List<NewsPost> shown = _showAll ? posts.ToList() : posts.Where((p, i) => i < 3 || p.Pinned || !NewsFeed.IsRead(p)).ToList();
		foreach (NewsPost p in shown)
		{
			NewsPost post = p;
			Control c = NewsCards.Card(post, !NewsFeed.IsRead(post), () => NewsFeed.MarkRead(new[] { post }));
			c.PointerPressed += (object? _, Avalonia.Input.PointerPressedEventArgs _) => NewsFeed.MarkRead(new[] { post });
			_list.Children.Add(c);
		}
		if (posts.Count > shown.Count || _showAll)
		{
			Button more = Ui.Little(new Button { Content = _showAll ? "Show Fewer" : $"Show All ({posts.Count})" });
			more.Click += (object? _, RoutedEventArgs _) => { _showAll = !_showAll; Draw(); };
			_list.Children.Add(more);
		}
	}
}

/// <summary>
/// Race Control ▸ News (owner, v1.5.3): the post's JSON (pasted, opened, or a saved draft), who it's for, when it goes out and
/// whether it goes to Discord, a preview exactly as racers see it, then Publish. Settings switch the automatic parts on and
/// off. Posted Now lists every post (scheduled and ended too) with Edit and Take Down.
/// </summary>
public sealed class NewsComposer : UserControl
{
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
	private static readonly IBrush Muted = UiTheme.Brush(0xFFB4AFA1u);
	private readonly IEventDeskSource _desk;
	private readonly TextBox _json = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 220.0, MaxHeight = 420.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), FontSize = Ui.TextNote };
	private readonly ContentControl _preview = new ContentControl();
	private readonly TextBlock _said = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = Ui.TextNote };
	private readonly StackPanel _live = new StackPanel { Spacing = Ui.S4 };
	private readonly StackPanel _drafts = new StackPanel { Spacing = Ui.S4 };
	private readonly ComboBox _audience = new ComboBox { Width = Ui.DropdownNarrow };
	private readonly ComboBox _event = new ComboBox { Width = Ui.DropdownMid, PlaceholderText = "Pick the event" };
	private readonly CheckBox _later = new CheckBox { Content = "Send Later" };
	private readonly CalendarDatePicker _date = new CalendarDatePicker { Width = 150.0 };
	private readonly TimePicker _time = new TimePicker { ClockIdentifier = "24HourClock" };
	private readonly CheckBox _discord = new CheckBox { Content = "Also Post to Discord" };
	private readonly CheckBox _sDiscord = new CheckBox { Content = "Posts for everyone go to the Discord news channel" };
	private readonly CheckBox _sAuto = new CheckBox { Content = "Post by itself when an event's registration opens" };
	private readonly CheckBox _sKey = new CheckBox { Content = "Those posts show the event key" };
	private readonly CheckBox _sPop = new CheckBox { Content = "Important posts open by themselves once in each racer's app" };
	private readonly TextBlock _discordNote = new TextBlock { FontSize = Ui.TextSmall, Foreground = Muted, TextWrapping = TextWrapping.Wrap, IsVisible = false };
	// v1.5.4: link the news channel from here. The link is sent once to the server and kept only there - the box empties
	// after Link, nothing is saved on this PC, and the server never sends it back.
	private readonly TextBox _hook = new TextBox { PasswordChar = '•', Watermark = "Paste the channel's webhook link (Discord: channel settings ▸ Integrations ▸ Webhooks ▸ Copy Webhook URL)", Width = 460.0, MaxLength = 300 };
	private readonly Button _link = Ui.Little(new Button { Content = "Link" });
	private readonly Button _unlink = Ui.Little(new Button { Content = "Unlink" });
	private readonly TextBlock _hookState = new TextBlock { Text = "Connect to the server to see whether a channel is linked.", FontSize = Ui.TextNote, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap };
	private NewsPost? _parsed;
	private bool _quiet;
	private string _adminShape = "-";

	public const string Sample = """
{
  "kind": "event",
  "title": "Enduro Rally 2957: Round 1 entries are open",
  "body": "Six rounds across Stanton in Tumbril Cyclones. Register in the app with the event key from Discord.\n\nRound 1 runs on Daymar.",
  "fields": [
    { "name": "Entries close", "value": "Fri 6 Feb, 18:00 UTC" },
    { "name": "Race day", "value": "Sat 7 Feb, 18:00 UTC" }
  ],
  "url": "https://discord.gg/your-invite",
  "urlLabel": "Rulebook on Discord",
  "pinned": false,
  "expiresUtc": null
}
""";

	private static string DraftFolder => Path.Combine(Uplink.Contracts.UserData.Folder, "news-drafts");

	public NewsComposer(IEventDeskSource desk)
	{
		_desk = desk;
		_json.Text = Sample;
		foreach (string a in NewsAudiences.All) _audience.Items.Add(new ComboBoxItem { Content = NewsAudiences.Label(a), Tag = a });
		_audience.SelectedIndex = 0;
		_event.IsVisible = false;
		DateTime soon = DateTime.Now.AddHours(1);
		_date.SelectedDate = soon.Date;
		_time.SelectedTime = new TimeSpan(soon.Hour, 0, 0);
		_discord.IsChecked = true;
		_json.TextChanged += (object? _, TextChangedEventArgs _) => { if (!_quiet) Parse(fromJson: true); };
		_audience.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { _event.IsVisible = Audience == NewsAudiences.Event; _discord.IsEnabled = Audience == NewsAudiences.Everyone; Parse(); };
		_event.SelectionChanged += (object? _, SelectionChangedEventArgs _) => Parse();
		_later.IsCheckedChanged += (object? _, RoutedEventArgs _) => { _date.IsEnabled = _time.IsEnabled = _later.IsChecked == true; Parse(); };
		_date.SelectedDateChanged += (object? _, SelectionChangedEventArgs _) => Parse();
		_time.SelectedTimeChanged += (object? _, TimePickerSelectedValueChangedEventArgs _) => Parse();
		_discord.IsCheckedChanged += (object? _, RoutedEventArgs _) => Parse();
		_date.IsEnabled = _time.IsEnabled = false;
		foreach (CheckBox c in new[] { _sDiscord, _sAuto, _sKey, _sPop })
			c.IsCheckedChanged += async (object? _, RoutedEventArgs _) => await SaveSettingsAsync();

		Button open = Ui.Little(new Button { Content = "Open a .json File" });
		open.Click += async (object? _, RoutedEventArgs _) => await OpenAsync();
		Button draft = Ui.Little(new Button { Content = "Save Draft" });
		draft.Click += (object? _, RoutedEventArgs _) => SaveDraft();
		Button publish = Ui.Little(new Button { Content = "Publish" });
		publish.Classes.Add("accent");
		publish.Click += async (object? _, RoutedEventArgs _) => await PublishAsync();
		Button refresh = Ui.Little(new Button { Content = "Refresh" });
		refresh.Click += async (object? _, RoutedEventArgs _) => { await NewsFeed.RefreshAsync(); _adminShape = "-"; DrawLive(); };

		StackPanel box = new StackPanel { Spacing = Ui.S8 };
		box.Children.Add(new TextBlock { Text = "News", FontSize = Ui.TextGroup, FontWeight = FontWeight.Bold });
		box.Children.Add(new TextBlock { Text = "Write the post as JSON (or open the file we drafted, or a saved draft), pick who it's for and when it goes out, check the preview - exactly what racers see in Home ▸ News - then Publish. Racers' apps pick it up within 10 minutes, signed in or not. Only the owner can publish.", TextWrapping = TextWrapping.Wrap, FontSize = Ui.TextNote });

		Grid split = new Grid { ColumnDefinitions = new ColumnDefinitions("*,16,*") };
		StackPanel left = new StackPanel { Spacing = Ui.S6 };
		left.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { open, draft } });
		left.Children.Add(_json);
		// v1.5.4: the rows under the box keep a gap between their parts.
		left.Children.Add(new WrapPanel { ItemSpacing = Ui.S8, LineSpacing = Ui.S4, Children = { Labeled("For", _audience), _event } });
		left.Children.Add(new WrapPanel { ItemSpacing = Ui.S12, LineSpacing = Ui.S4, Children = { _later, _date, _time } });
		left.Children.Add(new WrapPanel { ItemSpacing = Ui.S16, LineSpacing = Ui.S4, Children = { _discord, publish } });
		left.Children.Add(_said);
		split.Children.Add(left);
		StackPanel right = new StackPanel { Spacing = Ui.S6, Children = { new TextBlock { Text = "Preview", Classes = { "section" } }, _preview } };
		Grid.SetColumn(right, 2);
		split.Children.Add(right);
		box.Children.Add(split);

		// v1.5.4: every switch on one left edge and one row height; the notes sit under the switch text.
		_sKey.Content = "Show the event key in those automatic posts";
		Grid switches = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto"), RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto,Auto") };
		Control[] rows = { _sDiscord, Note(_discordNote), _sAuto, _sKey, _sPop, Note(new TextBlock { Text = "Each event can also opt out of its automatic post (event settings ▸ Registration).", FontSize = Ui.TextSmall, Foreground = Muted, TextWrapping = TextWrapping.Wrap }) };
		for (int i = 0; i < rows.Length; i++)
		{
			if (rows[i] is CheckBox cb) { cb.MinHeight = Ui.Small; cb.VerticalContentAlignment = VerticalAlignment.Center; cb.HorizontalAlignment = HorizontalAlignment.Left; cb.Margin = new Thickness(0.0); }
			Grid.SetRow(rows[i], i);
			switches.Children.Add(rows[i]);
		}
		box.Children.Add(Section("Automatic", switches));
		_link.Classes.Add("accent");
		_link.Click += async (object? _, RoutedEventArgs _) => await LinkAsync(_hook.Text ?? "");
		_unlink.Click += async (object? _, RoutedEventArgs _) => await LinkAsync("");
		_hook.VerticalContentAlignment = VerticalAlignment.Center;
		_hook.MinHeight = Ui.Small;
		box.Children.Add(Section("Discord Channel", new StackPanel { Spacing = Ui.S6, Children =
		{
			_hookState,
			new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { _hook, _link, _unlink } },
			new TextBlock { Text = "The link goes to the server once and stays there: it isn't saved on this PC or shown again. Treat it like a password - anyone with it can post in that channel. Linking here replaces the server's own Core__DiscordNewsWebhookUrl; Unlink goes back to it.", FontSize = Ui.TextSmall, Foreground = Muted, TextWrapping = TextWrapping.Wrap, MaxWidth = 640.0, HorizontalAlignment = HorizontalAlignment.Left }
		} }));
		box.Children.Add(Section("Drafts on This PC", _drafts));
		box.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Margin = new Thickness(0.0, Ui.S12, 0.0, 0.0), Children = { new TextBlock { Text = "Posts", Classes = { "section" }, VerticalAlignment = VerticalAlignment.Center }, refresh } });
		box.Children.Add(_live);
		Content = box;
		void Changed() => Dispatcher.UIThread.Post(DrawLive);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _desk.Changed += Changed; NewsFeed.Changed += Changed; _adminShape = "-"; DrawLive(); DrawDrafts(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _desk.Changed -= Changed; NewsFeed.Changed -= Changed; };
		Parse(fromJson: true);
	}

	/// <summary>A note under a switch, lined up with the switch's text.</summary>
	private static Control Note(TextBlock t) { t.Margin = new Thickness(28.0, 0.0, 0.0, Ui.S4); t.MaxWidth = 640.0; t.HorizontalAlignment = HorizontalAlignment.Left; return t; }

	private async Task LinkAsync(string url)
	{
		url = url.Trim();
		_hook.Text = "";
		if (url.Length > 0 && DiscordWebhooks.IdOf(url) == null) { Say("That isn't a Discord webhook link - in Discord: the channel's settings ▸ Integrations ▸ Webhooks ▸ Copy Webhook URL.", 0xFFFF5F6Du); return; }
		if (url.Length > 0 && !(_desk.ServerAddress ?? "").StartsWith("https://", StringComparison.OrdinalIgnoreCase)) { Say("Not sent: the server connection isn't https.", 0xFFFF5F6Du); return; }
		EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.NewsDiscord, NewsWebhook = url });
		Say(reply.Ok ? reply.Detail : "Not linked: " + reply.Error, reply.Ok ? 0xFF5FE0A0u : 0xFFFF5F6Du);
		_adminShape = "-";
		DrawLive();
	}

	private static Control Labeled(string label, Control c) => new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S6, Margin = new Thickness(0.0, 0.0, Ui.S8, Ui.S4), Children = { new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, FontSize = Ui.TextNote }, c } };

	private static Control Section(string title, Control body) => new StackPanel { Spacing = Ui.S6, Margin = new Thickness(0.0, Ui.S12, 0.0, 0.0), Children = { new TextBlock { Text = title, Classes = { "section" } }, body } };

	private string Audience => (_audience.SelectedItem as ComboBoxItem)?.Tag as string ?? NewsAudiences.Everyone;

	/// <summary>Reads the JSON, then the controls (who, when, Discord), into the post to publish, and draws the preview.</summary>
	private void Parse(bool fromJson = false)
	{
		NewsPost? raw;
		try { raw = JsonSerializer.Deserialize<NewsPost>(_json.Text ?? "", Json); }
		catch (JsonException ex)
		{
			_parsed = null;
			Say("Not valid JSON yet: " + ex.Message, 0xFFFFE55Fu);
			return;
		}
		if (raw == null) return;
		if (fromJson)
		{
			// A loaded post (Edit, a draft, a file) sets the controls; after that they win.
			_quiet = true;
			_audience.SelectedIndex = Math.Max(0, Array.IndexOf(NewsAudiences.All, NewsAudiences.Normalise(raw.Audience)));
			FillEvents(raw.EventId);
			_later.IsChecked = raw.PublishAtUtc is { } at && at > DateTime.UtcNow;
			if (raw.PublishAtUtc is { } when) { DateTime local = when.ToLocalTime(); _date.SelectedDate = local.Date; _time.SelectedTime = local.TimeOfDay; }
			if (raw.Discord is { } d) _discord.IsChecked = d;
			_quiet = false;
		}
		raw.Audience = Audience;
		raw.EventId = Audience == NewsAudiences.Event ? (_event.SelectedItem as ComboBoxItem)?.Tag as string : null;
		raw.PublishAtUtc = _later.IsChecked == true && _date.SelectedDate is { } day ? (day.Date + (_time.SelectedTime ?? TimeSpan.Zero)).ToUniversalTime() : null;
		raw.Discord = Audience == NewsAudiences.Everyone ? _discord.IsChecked == true : false;
		var (post, problem) = NewsPost.Clean(raw);
		_parsed = post;
		if (problem == null && post!.PublishAtUtc is { } goes && goes <= DateTime.UtcNow) problem = "Send Later is in the past";
		Say(problem == null ? "Looks good." + (post!.PublishAtUtc is { } t ? $" It goes out {t.ToLocalTime():ddd d MMM, HH:mm}." : "") : "Can't publish yet: " + problem + ".", problem == null ? 0xFF5FE0A0u : 0xFFFFE55Fu);
		if (problem != null) _parsed = null;
		if (post != null) _preview.Content = NewsCards.Card(post, unread: true);
	}

	private void FillEvents(string? pick)
	{
		_event.Items.Clear();
		foreach (DeskEvent e in _desk.Desk?.Events ?? new List<DeskEvent>())
			_event.Items.Add(new ComboBoxItem { Content = $"{e.Name} ({e.Key})", Tag = e.Id });
		_event.SelectedIndex = _event.Items.Cast<ComboBoxItem>().ToList().FindIndex(i => (string?)i.Tag == pick);
	}

	private void Say(string? text, uint color)
	{
		_said.Text = text;
		_said.Foreground = UiTheme.Brush(color);
	}

	private async Task OpenAsync()
	{
		if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return;
		IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Open a news post", AllowMultiple = false, FileTypeFilter = new[] { new FilePickerFileType("News post (JSON)") { Patterns = new[] { "*.json" } } } });
		if (files.Count == 0) return;
		await using Stream s = await files[0].OpenReadAsync();
		using StreamReader r = new StreamReader(s);
		string text = await r.ReadToEndAsync();
		_json.Text = text.Length > 20000 ? text[..20000] : text;
	}

	private void SaveDraft()
	{
		try
		{
			Directory.CreateDirectory(DraftFolder);
			string title = _parsed?.Title ?? "draft";
			string safe = new string(title.Select(c => char.IsLetterOrDigit(c) || c is ' ' or '-' ? c : ' ').ToArray()).Trim();
			if (safe.Length > 50) safe = safe[..50];
			File.WriteAllText(Path.Combine(DraftFolder, $"{DateTime.Now:yyyy-MM-dd HHmm} {safe}.json"), _json.Text ?? "");
			Say("Draft saved on this PC.", 0xFF5FE0A0u);
			DrawDrafts();
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Say("Couldn't save the draft: " + ex.Message, 0xFFFF5F6Du); }
	}

	private void DrawDrafts()
	{
		_drafts.Children.Clear();
		string[] files = Directory.Exists(DraftFolder) ? Directory.GetFiles(DraftFolder, "*.json").OrderByDescending(f => f).ToArray() : Array.Empty<string>();
		if (files.Length == 0) { _drafts.Children.Add(new TextBlock { Text = "No drafts. Save Draft keeps the box above as a file here.", FontSize = Ui.TextSmall, Foreground = Muted }); return; }
		foreach (string f in files.Take(20))
		{
			string path = f;
			Button load = Ui.Little(new Button { Content = "Load" });
			load.Click += (object? _, RoutedEventArgs _) => { try { _json.Text = File.ReadAllText(path); } catch (IOException) { } };
			Button del = Ui.Little(new Button { Content = "Delete" });
			del.Click += (object? _, RoutedEventArgs _) => { try { File.Delete(path); } catch (IOException) { } DrawDrafts(); };
			_drafts.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { load, del, new TextBlock { Text = Path.GetFileNameWithoutExtension(path), VerticalAlignment = VerticalAlignment.Center, FontSize = Ui.TextNote } } });
		}
	}

	private async Task SaveSettingsAsync()
	{
		if (_quiet) return;
		NewsSettings s = new NewsSettings { PostToDiscord = _sDiscord.IsChecked == true, AutoRegistration = _sAuto.IsChecked == true, AutoIncludesKey = _sKey.IsChecked == true, PopUpImportant = _sPop.IsChecked == true };
		_sKey.IsEnabled = s.AutoRegistration;
		EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.NewsSetup, NewsSettings = s });
		Say(reply.Ok ? reply.Detail : reply.Error, reply.Ok ? 0xFF5FE0A0u : 0xFFFF5F6Du);
	}

	private async Task PublishAsync()
	{
		Parse();
		if (_parsed == null) return;
		EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.NewsPost, News = _parsed });
		Say(reply.Ok ? reply.Detail : "Not published: " + reply.Error, reply.Ok ? 0xFF5FE0A0u : 0xFFFF5F6Du);
		if (reply.Ok) await NewsFeed.RefreshAsync();
	}

	private static string Status(NewsPost p)
	{
		DateTime now = DateTime.UtcNow;
		if (p.PublishAtUtc is { } at && at > now) return $"goes out {at.ToLocalTime():ddd d MMM HH:mm}";
		if (p.ExpiresUtc is { } e && e <= now) return "ended";
		return "showing" + (p.ExpiresUtc is { } until ? $" until {until.ToLocalTime():d MMM HH:mm}" : "");
	}

	private void DrawLive()
	{
		NewsAdmin? admin = _desk.Desk?.NewsAdmin;
		string shape = admin == null ? "none" : string.Join(";", admin.Posts.Select(p => p.Id + p.Title + Status(p))) + admin.Settings.PostToDiscord + admin.Settings.AutoRegistration + admin.Settings.AutoIncludesKey + admin.Settings.PopUpImportant + admin.DiscordReady + admin.DiscordFrom + admin.DiscordHook;
		if (shape == _adminShape) return;
		_adminShape = shape;
		if (admin != null)
		{
			_quiet = true;
			_sDiscord.IsChecked = admin.Settings.PostToDiscord;
			_sAuto.IsChecked = admin.Settings.AutoRegistration;
			_sKey.IsChecked = admin.Settings.AutoIncludesKey;
			_sKey.IsEnabled = admin.Settings.AutoRegistration;
			_sPop.IsChecked = admin.Settings.PopUpImportant;
			_quiet = false;
			_discordNote.Text = admin.DiscordReady ? "Copies go to the linked channel (Discord Channel below)." : "No channel is linked yet - link one under Discord Channel below.";
			_discord.IsVisible = admin.DiscordReady;
			_discordNote.IsVisible = true;
			_hookState.Text = admin.DiscordFrom switch
			{
				"app" => "● Linked here (webhook " + admin.DiscordHook + ")",
				"server" => "● Linked by the server's settings (webhook " + admin.DiscordHook + ")",
				_ => "○ Not linked"
			};
			_hookState.Foreground = admin.DiscordReady ? UiTheme.Brush(0xFF5FE0A0u) : Muted;
			_unlink.IsVisible = admin.DiscordFrom == "app";
			_link.Content = admin.DiscordReady ? "Replace" : "Link";
		}
		_live.Children.Clear();
		IReadOnlyList<NewsPost> posts = admin?.Posts ?? (IReadOnlyList<NewsPost>)NewsFeed.Posts;
		if (posts.Count == 0) { _live.Children.Add(new TextBlock { Text = "No posts yet.", FontSize = Ui.TextNote }); return; }
		foreach (NewsPost p in posts)
		{
			string id = p.Id;
			NewsPost copy = p;
			Button edit = Ui.Little(new Button { Content = "Edit" });
			ToolTip.SetTip(edit, "Load it into the box above (with its id, so Publish replaces it - in Discord too)");
			edit.Click += (object? _, RoutedEventArgs _) =>
			{
				NewsPost again = JsonSerializer.Deserialize<NewsPost>(JsonSerializer.Serialize(copy, Json), Json)!;
				again.PopUp = false;
				_json.Text = JsonSerializer.Serialize(again, Json);
			};
			Button down = Ui.Little(new Button { Content = "Take Down" });
			bool sure = false;
			down.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (!sure) { sure = true; down.Content = "Really take down?"; return; }
				EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.NewsRemove, NewsId = id });
				Say(reply.Ok ? reply.Detail : reply.Error, reply.Ok ? 0xFF5FE0A0u : 0xFFFF5F6Du);
				await NewsFeed.RefreshAsync();
			};
			string what = $"{p.Title} · {NewsKinds.Label(p.Kind)} · {NewsAudiences.Label(p.Audience)} · {Status(p)}" + (p.Pinned ? " · pinned" : "") + (p.Auto ? " · automatic" : "");
			_live.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { edit, down, new TextBlock { Text = what, VerticalAlignment = VerticalAlignment.Center, FontSize = Ui.TextNote } } });
		}
	}
}
