using Uplink.Core.Events;
using Uplink.Protocol;

namespace Uplink.Core;

/// <summary>
/// News from Interstellar eSports (v1.5.3): the owner's posts for every racer (or staff, or one event's racers), scheduled
/// posts going out when their time comes, the copy in the news Discord channel, and the automatic post when an event's
/// registration opens. News ▸ Settings (owner) turns the automatic parts on and off.
/// </summary>
public sealed partial class CoreHub
{
	/// <summary>A post went out and belongs in the news Discord channel.</summary>
	public event Action<NewsPost>? NewsWentOut;
	/// <summary>A post already in Discord was changed: (post, its Discord message id).</summary>
	public event Action<NewsPost, string>? NewsEdited;
	/// <summary>A post was taken down: its Discord message id.</summary>
	public event Action<string>? NewsRemoved;

	/// <summary>Set by the Discord notifier: the server's own news webhook (Core__DiscordNewsWebhookUrl), "" when none.</summary>
	public string NewsEnvWebhook { get; set; } = "";

	/// <summary>The news channel webhook in use: the one linked in the app, else the server's own.</summary>
	public string NewsWebhook => _news.DiscordWebhook is { Length: > 0 } linked ? linked : NewsEnvWebhook ?? "";

	/// <summary>Whether news can be copied to Discord.</summary>
	public bool NewsDiscordReady => NewsWebhook.Length > 0;

	/// <summary>The owner linked the news channel: say hello there, so they can see it worked.</summary>
	public event Action<string>? NewsDiscordLinked;

	/// <summary>The Discord notifier made the copy of a post: remember its message, to edit or delete it later.</summary>
	public void NewsDiscordPosted(string postId, string messageId) => _news.SetDiscordMessage(postId, messageId);

	private bool ToDiscord(NewsPost p) => NewsDiscordReady && p.Audience == NewsAudiences.Everyone && (p.Discord ?? _news.Settings.PostToDiscord);

	private EventReply? NewsRequest(Racers.Racer racer, EventRequest r)
	{
		static EventReply Fail(string error) => new() { Ok = false, Error = error };
		switch (r.Action)
		{
			case EventRequest.NewsPost:
			{
				if (!racer.Owner) return Fail("only the owner publishes news");
				var (post, problem) = NewsPost.Clean(r.News);
				if (post == null) return Fail(problem!);
				if (post.Audience == NewsAudiences.Event && (_events.Find(post.EventId) is not { } ev || !IsDeskEvent(ev))) return Fail("no such event for the audience");
				bool replacing = post.Id.Length > 0 && _news.Has(post.Id);
				if (!replacing) post.Id = "";
				var made = _news.Publish(post, Now);
				_log.LogInformation("{Owner} {Did} news {Id}: {Title}", racer.DisplayName, replacing ? "updated" : "published", made.Id, made.Title);
				// A post already in Discord: change it there too (or take it off, if it shouldn't be there any more).
				if (replacing && _news.DiscordMessage(made.Id) is { } message)
				{
					if (ToDiscord(made)) NewsEdited?.Invoke(made, message);
					else NewsRemoved?.Invoke(message);
				}
				string who = NewsAudiences.Label(made.Audience).ToLowerInvariant();
				string when = made.PublishAtUtc is { } at && at > Now ? $"It goes out {at:ddd d MMM HH:mm} UTC" : "It shows in racers' Home ▸ News within a few minutes";
				return new EventReply { Ok = true, Key = made.Id, Detail = (replacing ? $"Updated \"{made.Title}\". " : $"Published \"{made.Title}\" for {who}. ") + when + (ToDiscord(made) ? ", and in the Discord news channel." : ".") };
			}
			case EventRequest.NewsRemove:
			{
				if (!racer.Owner) return Fail("only the owner takes news down");
				var (removed, message) = _news.Remove(r.NewsId);
				if (!removed) return Fail("no such post");
				if (message != null) NewsRemoved?.Invoke(message);
				return new EventReply { Ok = true, Detail = "Taken down - it leaves racers' Home ▸ News within a few minutes" + (message != null ? ", and the Discord copy is deleted." : ".") };
			}
			case EventRequest.NewsDiscord:
			{
				if (!racer.Owner) return Fail("only the owner links the news channel");
				string url = (r.NewsWebhook ?? "").Trim();
				if (url.Length == 0)
				{
					_news.SetDiscordWebhook("");
					_deskSent.Remove(racer.Uuid);
					_log.LogInformation("{Owner} unlinked the news Discord channel", racer.DisplayName);
					return new EventReply { Ok = true, Detail = NewsEnvWebhook.Length > 0 ? "Unlinked - news goes to the server's own news channel (Core__DiscordNewsWebhookUrl)." : "Unlinked - news isn't copied to Discord now." };
				}
				if (DiscordWebhooks.IdOf(url) is not { } id) return Fail("that isn't a Discord webhook link - in Discord: the channel's settings ▸ Integrations ▸ Webhooks ▸ Copy Webhook URL");
				_news.SetDiscordWebhook(url);
				_deskSent.Remove(racer.Uuid);
				_log.LogInformation("{Owner} linked the news Discord channel (webhook {Id})", racer.DisplayName, id);
				NewsDiscordLinked?.Invoke(racer.DisplayName);
				return new EventReply { Ok = true, Detail = "Linked - a short hello is posting in that channel now. Posts for everyone are copied there from now on." };
			}
			case EventRequest.NewsSetup:
			{
				if (!racer.Owner) return Fail("only the owner changes News settings");
				if (r.NewsSettings == null) return Fail("no settings");
				_news.SetSettings(r.NewsSettings);
				_deskSent.Remove(racer.Uuid);
				return new EventReply { Ok = true, Detail = "News settings saved." };
			}
			default:
				return null;
		}
	}

	/// <summary>Once a second: scheduled posts whose time came go out (to Discord too), and opening registrations are announced.</summary>
	private void NewsTick(DateTime now)
	{
		foreach (var p in _news.GoingOut(now))
			if (ToDiscord(p)) NewsWentOut?.Invoke(p);
		var settings = _news.Settings;
		foreach (var ev in _events.List(includeUnpublished: true))
		{
			if (!IsDeskEvent(ev) || ev.RegistrationAnnounced || RegistrationOf(ev) != RegistrationStates.Open) continue;
			ev.RegistrationAnnounced = true;
			_events.Save();
			if (!settings.AutoRegistration || !ev.AnnounceNews) continue;
			var fields = new List<NewsField>();
			if (ev.RegistrationClosesUtc is { } closes) fields.Add(new NewsField { Name = "Registration closes", Value = $"{closes:ddd d MMM, HH:mm} UTC" });
			else fields.Add(new NewsField { Name = "Registration", Value = "Open until race control closes it" });
			if (ev.EntryOpensUtc is { } enter) fields.Add(new NewsField { Name = "Racers enter from", Value = $"{enter:ddd d MMM, HH:mm} UTC" });
			if (ev.Classes.Count > 0) fields.Add(new NewsField { Name = "Classes", Value = string.Join(", ", ev.Classes) });
			if (ev.TeamRules != null) fields.Add(new NewsField { Name = "Entry", Value = "Teams (the captain registers)" });
			if (settings.AutoIncludesKey && ev.EventKey != null) fields.Add(new NewsField { Name = "Event key", Value = EventKeys.Format(ev.EventKey) });
			var (post, _) = NewsPost.Clean(new NewsPost
			{
				Kind = NewsKinds.Event,
				Title = Cut($"{ev.Name}: registration is open", NewsPost.MaxTitle),
				Body = $"{EventKinds.Label(ev.Kind)}, run by {_racers.Find(ev.CoordinatorUuid)?.DisplayName ?? "Interstellar eSports"}. Register in the app: Race ▸ Race ▸ Register for New Event" + (settings.AutoIncludesKey ? " with the key below." : " with the event key from Discord."),
				Fields = fields,
				ExpiresUtc = ev.RegistrationClosesUtc ?? now.AddDays(14),
				Auto = true
			});
			if (post == null) continue;
			var made = _news.Publish(post, now);
			_log.LogInformation("News: announced registration for {Event} ({Id})", ev.Name, made.Id);
		}
	}

	private static string Cut(string s, int max) => s.Length <= max ? s : s[..max];

	/// <summary>The news for one person beyond everyone's, and the owner's admin view.</summary>
	private void NewsFor(Racers.Racer racer, EventDeskState state)
	{
		var events = new HashSet<string>(StringComparer.Ordinal);
		foreach (var ev in _events.List(includeUnpublished: true))
			if (IsDeskEvent(ev) && (MineIn(ev, racer.Uuid) != null || DeskRole(ev, racer) != null)) events.Add(ev.Id);
		state.News = _news.For(racer.Coordinator || racer.Owner, events, Now);
		if (racer.Owner) state.NewsAdmin = new NewsAdmin
		{
			Settings = _news.Settings, Posts = _news.All(), DiscordReady = NewsDiscordReady,
			DiscordFrom = _news.DiscordWebhook.Length > 0 ? "app" : NewsEnvWebhook.Length > 0 ? "server" : "",
			DiscordHook = DiscordWebhooks.IdOf(NewsWebhook) ?? ""
		};
	}
}
