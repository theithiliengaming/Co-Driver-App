namespace Uplink.Core;

/// <summary>Settings for the Core, read from the "Core" section of appsettings.json or environment variables (Core__AdminApiKey=...).</summary>
public sealed class CoreOptions
{
	/// <summary>Shown to racers as the Core's name.</summary>
	public string Label { get; set; } = "Interstellar";

	/// <summary>The DNS name racers connect to, e.g. core.interstellaresports.com. Goes into the MQTT certificate and the pairing strings.</summary>
	public string PublicHost { get; set; } = "localhost";

	/// <summary>Where racers, lobbies, maps, results and events are kept.</summary>
	public string DataDirectory { get; set; } = "data";

	/// <summary>The TLS MQTT port the Uplink app connects to.</summary>
	public int MqttTlsPort { get; set; } = 8883;

	/// <summary>An unencrypted MQTT port for local testing only. 0 = off. Never open this on the internet.</summary>
	public int MqttPlainPort { get; set; }

	/// <summary>The MQTT certificate. Created on first start if missing; its fingerprint is pinned by every racer, so keep it.</summary>
	public string CertificatePath { get; set; } = "data/mqtt-certificate.pfx";

	public string? CertificatePassword { get; set; }

	/// <summary>Secret the website's backend sends as "X-Api-Key" for admin calls (registering racers, creating events). Empty = admin API off.</summary>
	public string AdminApiKey { get; set; } = "";

	/// <summary>How often each lobby's live position frame is sent to watchers.</summary>
	public double LiveFrameHz { get; set; } = 4;

	/// <summary>Secret for stream overlays that need real time (?key=...), skipping an event's broadcast delay. Empty = everyone gets the delayed feed.</summary>
	public string OverlayKey { get; set; } = "";

	/// <summary>Google Sheet sync: the Apps Script web app URL (see website/google-sheets/). Empty = off.</summary>
	public string SheetsWebhookUrl { get; set; } = "";

	/// <summary>Shared secret the Apps Script checks.</summary>
	public string SheetsWebhookSecret { get; set; } = "";

	/// <summary>Discord: a channel webhook URL (channel ▸ Edit ▸ Integrations ▸ Webhooks). Event starts, results and season
	/// standings are posted there. Empty = off.</summary>
	public string DiscordWebhookUrl { get; set; } = "";

	/// <summary>Who to ping when an event goes live, e.g. "&lt;@&amp;1437830651234484284&gt;" for a role. Empty = no ping.</summary>
	public string DiscordMention { get; set; } = "";

	/// <summary>Discord: a webhook for a staff-only channel where support requests from Co-Driver are posted (empty = not posted).</summary>
	public string DiscordSupportWebhookUrl { get; set; } = "";

	/// <summary>Who support posts ping, e.g. "&lt;@&amp;123&gt;" for a moderator role (empty = no ping).</summary>
	public string DiscordSupportMention { get; set; } = "";

	/// <summary>Discord: a webhook for the Industry event-log channel (#📒-event-logs): each logged run is posted with its screenshot (empty = not posted).</summary>
	public string DiscordIndustryWebhookUrl { get; set; } = "";

	/// <summary>News (v1.5.3): Interstellar eSports posts for everyone are copied to this channel's webhook (empty: no copy).</summary>
	public string DiscordNewsWebhookUrl { get; set; } = "";

	/// <summary>v2.1: a webhook for the Community Leaderboard channel, where new track records are posted (empty = the main race channel, <see cref="DiscordWebhookUrl"/>).</summary>
	public string DiscordCommunityWebhookUrl { get; set; } = "";

	/// <summary>The public site for links in Discord posts, e.g. the website's Uplink page.</summary>
	public string WebsiteUrl { get; set; } = "";

	/// <summary>Websites allowed to call the public API from a browser.</summary>
	public string[] CorsOrigins { get; set; } = [];

	public string PathIn(params string[] parts) => Path.Combine([Path.GetFullPath(DataDirectory), .. parts]);
}
