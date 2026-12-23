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
/// Race Control ▸ Staff ▸ News (owner, v1.5.3): open or paste a post's JSON, see it exactly as racers will, then Publish.
/// The same id again replaces a post; Take Down removes one.
/// </summary>
public sealed class NewsComposer : UserControl
{
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
	private readonly IEventDeskSource _desk;
	private readonly TextBox _json = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 220.0, MaxHeight = 420.0, FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), FontSize = Ui.TextNote };
	private readonly ContentControl _preview = new ContentControl();
	private readonly TextBlock _said = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = Ui.TextNote };
	private readonly StackPanel _live = new StackPanel { Spacing = Ui.S4 };
	private NewsPost? _parsed;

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

	public NewsComposer(IEventDeskSource desk)
	{
		_desk = desk;
		_json.Text = Sample;
		_json.TextChanged += (object? _, TextChangedEventArgs _) => Parse();
		Button open = Ui.Little(new Button { Content = "Open a .json File" });
		open.Click += async (object? _, RoutedEventArgs _) => await OpenAsync();
		Button publish = Ui.Little(new Button { Content = "Publish to All Racers" });
		publish.Classes.Add("accent");
		publish.Click += async (object? _, RoutedEventArgs _) => await PublishAsync();
		Button refresh = Ui.Little(new Button { Content = "Refresh" });
		refresh.Click += async (object? _, RoutedEventArgs _) => { await NewsFeed.RefreshAsync(); DrawLive(); };
		StackPanel box = new StackPanel { Spacing = Ui.S8 };
		box.Children.Add(new TextBlock { Text = "News for Every Racer", FontSize = Ui.TextGroup, FontWeight = FontWeight.Bold });
		box.Children.Add(new TextBlock { Text = "Write the post as JSON (or open the file we drafted), check the preview - it's exactly what racers see in Home ▸ News - then Publish. Racers' apps pick it up within 10 minutes, signed in or not. To change a post, publish it again with its \"id\". Only the owner can publish.", TextWrapping = TextWrapping.Wrap, FontSize = Ui.TextNote });
		Grid split = new Grid { ColumnDefinitions = new ColumnDefinitions("*,16,*") };
		split.Children.Add(new StackPanel { Spacing = Ui.S6, Children = { new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { open, publish } }, _json, _said } });
		StackPanel right = new StackPanel { Spacing = Ui.S6, Children = { new TextBlock { Text = "Preview", Classes = { "section" } }, _preview } };
		Grid.SetColumn(right, 2);
		split.Children.Add(right);
		box.Children.Add(split);
		box.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Margin = new Thickness(0.0, Ui.S12, 0.0, 0.0), Children = { new TextBlock { Text = "Posted Now", Classes = { "section" }, VerticalAlignment = VerticalAlignment.Center }, refresh } });
		box.Children.Add(_live);
		Content = box;
		void Changed() => Dispatcher.UIThread.Post(DrawLive);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { NewsFeed.Changed += Changed; DrawLive(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => NewsFeed.Changed -= Changed;
		Parse();
	}

	private void Parse()
	{
		try
		{
			NewsPost? raw = JsonSerializer.Deserialize<NewsPost>(_json.Text ?? "", Json);
			var (post, problem) = NewsPost.Clean(raw);
			_parsed = post;
			_said.Text = problem == null ? "Looks good." : "Can't publish yet: " + problem + ".";
			_said.Foreground = UiTheme.Brush(problem == null ? 0xFF5FE0A0u : 0xFFFFE55Fu);
			if (post != null) _preview.Content = NewsCards.Card(post, unread: true);
		}
		catch (JsonException ex)
		{
			_parsed = null;
			_said.Text = "Not valid JSON yet: " + ex.Message;
			_said.Foreground = UiTheme.Brush(0xFFFFE55Fu);
		}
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

	private async Task PublishAsync()
	{
		if (_parsed == null) { Parse(); return; }
		EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.NewsPost, News = _parsed });
		_said.Text = reply.Ok ? reply.Detail : "Not published: " + reply.Error;
		_said.Foreground = UiTheme.Brush(reply.Ok ? 0xFF5FE0A0u : 0xFFFF5F6Du);
		if (reply.Ok) { await NewsFeed.RefreshAsync(); DrawLive(); }
	}

	private void DrawLive()
	{
		_live.Children.Clear();
		if (NewsFeed.Posts.Count == 0) { _live.Children.Add(new TextBlock { Text = "No posts showing.", FontSize = Ui.TextNote }); return; }
		foreach (NewsPost p in NewsFeed.Posts)
		{
			string id = p.Id;
			Button edit = Ui.Little(new Button { Content = "Edit" });
			ToolTip.SetTip(edit, "Load it into the box above (with its id, so Publish replaces it)");
			NewsPost copy = p;
			edit.Click += (object? _, RoutedEventArgs _) => _json.Text = JsonSerializer.Serialize(copy, Json);
			Button down = Ui.Little(new Button { Content = "Take Down" });
			bool sure = false;
			down.Click += async (object? _, RoutedEventArgs _) =>
			{
				if (!sure) { sure = true; down.Content = "Really take down?"; return; }
				EventReply reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.NewsRemove, NewsId = id });
				_said.Text = reply.Ok ? reply.Detail : reply.Error;
				await NewsFeed.RefreshAsync();
			};
			_live.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Ui.S8, Children = { edit, down, new TextBlock { Text = $"{p.Title} · {NewsKinds.Label(p.Kind)} · {p.PostedUtc.ToLocalTime():d MMM HH:mm}" + (p.Pinned ? " · pinned" : "") + (p.ExpiresUtc is { } e ? $" · until {e.ToLocalTime():d MMM HH:mm}" : ""), VerticalAlignment = VerticalAlignment.Center, FontSize = Ui.TextNote } } });
		}
	}
}
