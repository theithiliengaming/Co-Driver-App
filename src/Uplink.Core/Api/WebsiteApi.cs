using Uplink.Core.Sheets;
using Uplink.Core.Broadcast;
using System.Security.Cryptography;
using System.Text;
using Uplink.Core.Broker;
using Uplink.Core.Events;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Core.Standings;
using Uplink.Protocol;

namespace Uplink.Core.Api;

/// <summary>
/// The HTTPS API the Interstellar website calls.
///
/// Public (a browser may call these directly): core info, tracks, events and their start lists,
/// results, leaderboards, season standings, live feed.
/// Admin (the website's backend only, with header X-Api-Key): racers and pairing strings, creating and
/// running events (registration, start list, prepare, start, finish, DNF and penalties, live board),
/// hiding results, reloading tracks, who is online. The admin key must never be put in page code a
/// visitor can read - keep it in the website's secrets.
/// </summary>
public static class WebsiteApi
{
	public sealed record RegisterRequest(string RsiHandle, string? DisplayName, string? MemberId);
	public sealed record EventRegistration(string MemberId, string RsiHandle, string DiscordHandle, string? DisplayName);
	public sealed record StartOrderRequest(List<string>? Order, bool Shuffle);
	public sealed record StartRequest(DateTime? FirstStartUtc);
	/// <summary>The caller's address: Caddy's X-Forwarded-For when the request came through it, else the connection's.</summary>
	private static string ClientAddress(HttpContext http)
	{
		var remote = http.Connection.RemoteIpAddress;
		if (remote != null && System.Net.IPAddress.IsLoopback(remote) && http.Request.Headers.TryGetValue("X-Forwarded-For", out var forwarded))
		{
			var first = forwarded.ToString().Split(',')[0].Trim();
			if (first.Length > 0) return first;
		}
		return remote?.ToString() ?? "?";
	}

	public sealed record CoordinatorKeyRequest(bool Lead, bool Owner = false);
	public sealed record PassphraseResetRequest(string? Name);
	public sealed record RulingRequest(string Driver, RacerRaceState? State, double? PenaltySeconds, string? Reason);
	public sealed record PairingResponse(string Uuid, string RsiHandle, string DisplayName, string Pairing, string Note);

	public static void Map(WebApplication app)
	{
		var options = app.Services.GetRequiredService<CoreOptions>();
		var api = app.MapGroup("/api");

		// ------------------------------------------------------------ public
		api.MapGet("/health", () => Results.Ok(new { ok = true, version = CoreHub.Version }));

		// Co-Driver parties: someone without an account joins with the party key and gets a guest pairing.
		// Few tries per address, so keys cannot be guessed.
		api.MapPost("/party/join", (PartyJoinRequest body, CoreHub hub, HttpContext http) =>
		{
			if (!PartyJoinLimiter.Allow(ClientAddress(http), DateTime.UtcNow))
				return Results.Json(new PartyJoinAnswer { Error = "too many tries - wait a few minutes" }, statusCode: 429);
			var answer = hub.GuestJoin(body.Key, body.Name);
			return answer.Ok ? Results.Ok(answer) : Results.Json(answer, statusCode: 400);
		});

		// Events made in Co-Driver: a driver with no account links with the event key and the name they gave the coordinator.
		api.MapPost("/event/join", (EventJoinRequest body, CoreHub hub, HttpContext http) =>
		{
			if (!PartyJoinLimiter.Allow(ClientAddress(http), DateTime.UtcNow))
				return Results.Json(new EventJoinAnswer { Error = "too many tries - wait a few minutes" }, statusCode: 429);
			var answer = hub.GuestLink(body.Key, body.Name, body.AppVersion);
			return answer.Ok ? Results.Ok(answer) : Results.Json(answer, statusCode: 400);
		});

		// Someone with no account becomes an event coordinator with a coordinator key.
		api.MapPost("/coordinator/claim", (EventJoinRequest body, CoreHub hub, HttpContext http) =>
		{
			if (!PartyJoinLimiter.Allow("coordinator:" + ClientAddress(http), DateTime.UtcNow, 30))
				return Results.Json(new EventJoinAnswer { Error = "too many tries - wait a few minutes" }, statusCode: 429);
			var answer = hub.ClaimCoordinator(body.Key, body.Name, body.Passphrase);
			return answer.Ok ? Results.Ok(answer) : Results.Json(answer, statusCode: 400);
		});

		api.MapGet("/core", (CertificateStore cert, CoreHub hub) => Results.Ok(new
		{
			label = options.Label,
			host = options.PublicHost,
			port = options.MqttTlsPort,
			fingerprint = cert.Fingerprint,
			version = CoreHub.Version,
			online = hub.Online.Count
		}));

		api.MapGet("/tracks", (MapLibrary maps) => Results.Ok(maps.CoreMaps.Select(TrackJson)));
		// v2.1: the Interstellar Community Leaderboard - published community tracks, their top times and the latest records.
		api.MapGet("/community/tracks", (CoreHub hub) => Results.Ok(hub.CommunityPublic()));
		api.MapGet("/community/tracks/{id:guid}", (Guid id, CoreHub hub) => hub.CommunityPublicTrack(id) is { } track ? Results.Ok(track) : Results.NotFound());
		api.MapGet("/community/records", (CoreHub hub) => Results.Ok(hub.CommunityRecords()));

		api.MapGet("/tracks/{id:guid}", (Guid id, MapLibrary maps) =>
			maps.Find(id) is { Lobby: null } m ? Results.Ok(TrackJson(m)) : Results.NotFound());

		api.MapGet("/tracks/{id:guid}/package", (Guid id, MapLibrary maps) =>
			maps.Find(id) is { Lobby: null } m ? Results.File(m.Package, "application/zip", $"{Safe(m.Map.Name)}.zip") : Results.NotFound());

		api.MapGet("/events", (EventStore events, MapLibrary maps) => Results.Ok(events.List(includeUnpublished: false).Select(e => EventJson(e, maps))));

		api.MapGet("/events/{id}", (string id, EventStore events, MapLibrary maps) =>
			events.Find(id) is { Published: true } e ? Results.Ok(EventJson(e, maps)) : Results.NotFound());

		api.MapGet("/events/{id}/entries", (string id, EventStore events) =>
			events.Find(id) is { Published: true } e
				? Results.Ok(e.StartList().Select((x, i) => new { order = x.StartOrder ?? i + 1, x.RsiHandle, x.DisplayName, x.RegisteredUtc }))
				: Results.NotFound());

		api.MapGet("/events/{id}/results", (string id, EventStore events, ResultStore results) =>
			events.Find(id) is { ResultRaceId: { } raceId } && results.Find(raceId) is { Public: true } r ? Results.Ok(PublicResult(r)) : Results.NotFound());

		api.MapGet("/results", (ResultStore results, int? limit, string? eventId, Guid? trackId) =>
			Results.Ok(results.Recent(limit ?? 20, eventId, trackId).Select(PublicResult)));

		api.MapGet("/results/{raceId}", (string raceId, ResultStore results) =>
			results.Find(raceId) is { Public: true } r ? Results.Ok(PublicResult(r)) : Results.NotFound());

		api.MapGet("/leaderboard/{trackId:guid}", (Guid trackId, ResultStore results, int? limit, string? eventId) =>
			Results.Ok(results.Leaderboard(trackId, limit ?? 50, eventId)));

		api.MapGet("/series/{seriesId}", (string seriesId, ResultStore results) =>
		{
			var (events, rows) = results.Series(seriesId);
			return Results.Ok(new
			{
				seriesId,
				events = events.Select(e => new { e.EventId, e.Name, e.MapName, e.StartUtc }),
				standings = rows
			});
		});

		// Stream overlays and embeds: one snapshot per event, about once a second. "current" = the live event.
		// Public callers get the event's broadcast delay; ?key=<Core:OverlayKey> gets real time.
		api.MapGet("/broadcast", (CoreHub hub, BroadcastService feed) => Results.Ok(new
		{
			current = feed.Current(),
			events = hub.BroadcastableEvents().Select(e => new { e.Id, e.Name, type = e.Type.ToString(), status = e.Status.ToString(), e.FirstStartUtc })
		}));

		api.MapGet("/broadcast/{eventId}", (string eventId, string? key, BroadcastService feed) =>
		{
			var id = eventId == "current" ? feed.Current() : eventId;
			return id != null && feed.Snapshot(id, feed.IsRealTime(key, id)) is { } json
				? Results.Content(json, "application/json")
				: Results.NotFound(new { error = "no such event, or nothing live" });
		});

		api.MapGet("/broadcast/{eventId}/stream", async (string eventId, string? key, BroadcastService feed, HttpContext http) =>
		{
			var id = eventId == "current" ? feed.Current() : eventId;
			if (id == null || feed.Snapshot(id, true) == null)
			{
				http.Response.StatusCode = 404;
				return;
			}
			await feed.StreamAsync(id, feed.IsRealTime(key, id), http.Response, http.RequestAborted);
		});

		// The stream kit: each driver's VDO.Ninja view link, for the cam overlay. Needs the event's stream key (or the overlay key).
		api.MapGet("/broadcast/{eventId}/cams", (string eventId, string? key, CoreHub hub, BroadcastService feed) =>
		{
			var id = eventId == "current" ? feed.Current() : eventId;
			if (id == null || !feed.IsRealTime(key, id)) return Results.NotFound(new { error = "no such event, or the key does not match" });
			return hub.Cams(id) is { } cams ? Results.Ok(cams) : Results.NotFound(new { error = "this event has no stream kit" });
		});

		// A coordinator's download of an event's files (log, trails, verification, results); the token comes from the app.
		api.MapGet("/event-files/{token}", (string token, CoreHub hub) =>
			hub.EventFilesZip(token) is { } zip ? Results.File(zip.Zip, "application/zip", zip.FileName) : Results.NotFound(new { error = "that download link has expired - ask for a new one in Co-Driver" }));

		// Industry events: a run's screenshot goes up (and staff view it) with a one-time link the app gets over the live link.
		api.MapPost("/industry-shot/{token}", async (string token, CoreHub hub, HttpContext http) =>
		{
			if (http.Request.ContentLength is > Uplink.Core.Industry.IndustryStore.MaxShotBytes) return Results.Json(new { error = "screenshot too big" }, statusCode: 413);
			using var buffer = new MemoryStream();
			var body = http.Request.Body;
			var chunk = new byte[81920];
			int read;
			while ((read = await body.ReadAsync(chunk)) > 0)
			{
				buffer.Write(chunk, 0, read);
				if (buffer.Length > Uplink.Core.Industry.IndustryStore.MaxShotBytes) return Results.Json(new { error = "screenshot too big" }, statusCode: 413);
			}
			return hub.IndustryShotIn(token, buffer.ToArray()) is { } problem ? Results.Json(new { error = problem }, statusCode: 400) : Results.Ok(new { ok = true });
		});
		api.MapGet("/industry-shot/{token}", (string token, CoreHub hub) =>
			hub.IndustryShotOut(token) is { } shot ? Results.File(shot.Bytes, shot.Type) : Results.NotFound(new { error = "that link has expired - open the screenshot again in Co-Driver" }));
		api.MapGet("/industry", (CoreHub hub) => Results.Ok(hub.IndustryPublic()));
		// Interstellar eSports news (v1.5.3): every racer's Home ▸ News reads this, signed in or not.
		api.MapGet("/news", (CoreHub hub) => Results.Ok(hub.News));

		api.MapGet("/live", (CoreHub hub) => Results.Ok(hub.Lobbies
			.Where(x => hub.PublicLive(x.Lobby.Id, out _))
			.Select(x => new { lobbyId = x.Lobby.Id, name = x.Lobby.Name, eventId = x.Lobby.EventId, phase = x.Race.Phase.ToString(), race = x.Race.MatchName, trackId = x.Race.MapId })));

		api.MapGet("/live/{lobbyId}", async (string lobbyId, CoreHub hub, LiveFeed feed, HttpContext http) =>
		{
			if (!hub.PublicLive(lobbyId, out _))
			{
				http.Response.StatusCode = 404;
				return;
			}
			await feed.StreamAsync(lobbyId, http.Response, http.RequestAborted);
		});

		// ------------------------------------------------------------ admin (website backend)
		var admin = api.MapGroup("/admin").AddEndpointFilter(async (ctx, next) =>
		{
			if (string.IsNullOrEmpty(options.AdminApiKey)) return Results.Problem("the admin API is off - set Core:AdminApiKey", statusCode: 503);
			var given = ctx.HttpContext.Request.Headers["X-Api-Key"].ToString();
			var ok = given.Length > 0 && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given), Encoding.UTF8.GetBytes(options.AdminApiKey));
			return ok ? await next(ctx) : Results.Unauthorized();
		});

		admin.MapPost("/racers", (RegisterRequest body, RacerRegistry racers) =>
		{
			var (done, error) = racers.Register(body.RsiHandle, body.DisplayName, body.MemberId);
			return done == null ? Results.BadRequest(new { error }) : Results.Ok(Pairing(done));
		});

		admin.MapGet("/racers", (RacerRegistry racers) => Results.Ok(racers.All.Select(RacerJson)));

		admin.MapGet("/racers/by-member/{memberId}", (string memberId, RacerRegistry racers) =>
			racers.FindByMember(memberId) is { } r ? Results.Ok(RacerJson(r)) : Results.NotFound());

		admin.MapPost("/racers/{uuid}/rotate-key", (string uuid, RacerRegistry racers) =>
			racers.RotateKey(uuid) is { } done ? Results.Ok(Pairing(done)) : Results.NotFound());

		admin.MapPost("/racers/{uuid}/enable", (string uuid, RacerRegistry racers) =>
			racers.SetEnabled(uuid, true) ? Results.Ok() : Results.NotFound());

		admin.MapPost("/racers/{uuid}/disable", (string uuid, RacerRegistry racers) =>
			racers.SetEnabled(uuid, false) ? Results.Ok() : Results.NotFound());

		// A coordinator key for someone (lead: they may hand out keys too). Shown once.
		admin.MapPost("/coordinator-keys", (CoordinatorKeyRequest? body, CoordinatorKeyStore keys) =>
			Results.Ok(new
			{
				key = keys.Make(body?.Lead ?? false, "admin", body?.Owner ?? false),
				lead = (body?.Lead ?? false) || (body?.Owner ?? false),
				owner = body?.Owner ?? false,
				note = body?.Owner == true
					? "works once, for 30 days: enter it in Co-Driver ▸ Race Control ▸ Unlock to become (or move) the server's owner"
					: "works once, for 30 days - enter it in Co-Driver ▸ Race Control ▸ Unlock"
			}));

		// Forgotten passphrase: clears it for the staff with this name; they set a new one in Co-Driver.
		admin.MapPost("/reset-passphrase", (PassphraseResetRequest body, CoreHub hub) =>
		{
			var who = hub.ResetPassphrase(body.Name ?? "");
			return who.Count == 0 ? Results.NotFound(new { error = "no staff with that name" }) : Results.Ok(new { reset = who, note = "they sign in with their name and key, then set a new passphrase" });
		});

		admin.MapGet("/online", (CoreHub hub) => Results.Ok(hub.Online));

		admin.MapGet("/lobbies", (CoreHub hub) => Results.Ok(hub.Lobbies.Select(x => new { x.Lobby, race = x.Race })));

		// events: set up
		admin.MapGet("/events", (EventStore events, MapLibrary maps) => Results.Ok(events.List(includeUnpublished: true).Select(e => EventJson(e, maps, admin: true))));

		admin.MapGet("/events/{id}", (string id, EventStore events, MapLibrary maps) =>
			events.Find(id) is { } e ? Results.Ok(EventJson(e, maps, admin: true)) : Results.NotFound());

		admin.MapPost("/events", (RaceEvent body, EventStore events, MapLibrary maps) =>
		{
			if (string.IsNullOrWhiteSpace(body.Name)) return Results.BadRequest(new { error = "an event needs a name" });
			if (body.Track is { } t && maps.Find(t) is not { Lobby: null }) return Results.BadRequest(new { error = "that track is not on the Core" });
			if (body.StartGapSeconds is < 1 or > 3600) return Results.BadRequest(new { error = "the start gap is 1 to 3600 seconds" });
			return Results.Ok(EventJson(events.Upsert(body), maps, admin: true));
		});

		admin.MapDelete("/events/{id}", (string id, EventStore events) => events.Delete(id) ? Results.Ok() : Results.BadRequest(new { error = "no such event, or it is running" }));

		// events: entries
		admin.MapPost("/events/{id}/register", (string id, EventRegistration body, CoreHub hub) =>
			Answer(hub.RegisterForEvent(id, body.MemberId, body.RsiHandle, body.DiscordHandle, body.DisplayName)));

		admin.MapPost("/events/{id}/withdraw/{uuid}", (string id, string uuid, CoreHub hub) => Answer(hub.Withdraw(id, uuid)));

		admin.MapPost("/events/{id}/start-order", (string id, StartOrderRequest body, CoreHub hub) => Answer(hub.SetStartOrder(id, body.Order, body.Shuffle)));

		// events: race day
		admin.MapPost("/events/{id}/prepare", (string id, CoreHub hub) => Answer(hub.PrepareEvent(id)));

		admin.MapPost("/events/{id}/start", (string id, StartRequest? body, CoreHub hub) => Answer(hub.StartEvent(id, body?.FirstStartUtc)));

		admin.MapPost("/events/{id}/finish", (string id, CoreHub hub) => Answer(hub.FinishEvent(id)));

		admin.MapPost("/events/{id}/ruling", (string id, RulingRequest body, CoreHub hub) =>
			Answer(hub.RuleOnDriver(id, body.Driver, body.State, body.PenaltySeconds, body.Reason)));

		// Google Sheet copy of the data (website/google-sheets/)
		admin.MapGet("/sheets", (SheetsSync sheets) => Results.Ok(new { enabled = sheets.Enabled, lastSuccessUtc = sheets.LastSuccessUtc, lastError = sheets.LastError }));
		admin.MapPost("/sheets/sync", async (SheetsSync sheets) => await sheets.PushAsync() is { } problem
			? Results.Ok(new { ok = false, error = problem })
			: Results.Ok(new { ok = true, message = "The Google Sheet is up to date." }));
		admin.MapGet("/sheets/preview", (SheetsSync sheets) => Results.Ok(sheets.Tables()));

		admin.MapGet("/events/{id}/live", (string id, CoreHub hub) => Answer(hub.LiveBoard(id)));

		// results and tracks
		admin.MapGet("/results", (ResultStore results, int? limit) => Results.Ok(results.Recent(limit ?? 100, includePrivate: true)));

		admin.MapPost("/results/{raceId}/visibility", (string raceId, bool isPublic, ResultStore results) =>
			results.SetPublic(raceId, isPublic) ? Results.Ok() : Results.NotFound());

		admin.MapPost("/tracks/reload", (MapLibrary maps) =>
		{
			maps.ReloadCore();
			return Results.Ok(new { tracks = maps.CoreMaps.Count });
		});
	}

	private static IResult Answer(AdminOutcome outcome) =>
		outcome.Ok ? Results.Ok(new { ok = true, message = outcome.Message, data = outcome.Data }) : Results.BadRequest(new { ok = false, error = outcome.Message });

	private static PairingResponse Pairing(Registration r) => new(r.Racer.Uuid, r.Racer.RsiHandle, r.Racer.DisplayName, r.Pairing,
		"Shown once. Paste it into Uplink under SETUP. Treat it like a password; a new one replaces it.");

	private static object RacerJson(Racer r) => new { r.Uuid, r.RsiHandle, r.DisplayName, r.DiscordHandle, r.WebsiteMemberId, r.Enabled, r.Guest, r.CreatedUtc, r.LastSeenUtc, r.LastVersion };

	private static object EventJson(RaceEvent e, MapLibrary maps, bool admin = false)
	{
		var track = e.Track is { } t ? maps.Find(t) : null;
		return new
		{
			e.Id, e.Name, e.Description,
			type = e.Type.ToString(),
			status = e.Status.ToString(),
			e.StartsUtc, e.EndsUtc, e.System,
			trackId = e.Track,
			trackName = track?.Map.Name,
			trackLocation = track?.Map.Location,
			checkpoints = track?.Gates().Count,
			e.StartGapSeconds, e.CountdownSeconds, e.BroadcastDelaySeconds, e.Vehicle, e.MaxEntrants, e.RacersSeeEachOther, e.PartyMarkers, e.SeriesId,
			e.SignupUrl, e.StreamUrl, e.FirstStartUtc,
			entrants = e.Field.Count(),
			registrationOpen = e.Status == EventStatus.Registration,
			resultsId = e.ResultRaceId,
			entries = admin ? e.StartList().Select(x => new { x.StartOrder, x.Uuid, x.RsiHandle, x.DiscordHandle, x.RegisteredUtc, x.PenaltyMs, x.PenaltyReason }) : null
		};
	}

	/// <summary>Results as the public sees them: no account ids or Discord handles.</summary>
	private static object PublicResult(RaceResult r) => new
	{
		r.RaceId, r.EventId, r.SeriesId, r.Format, r.Name, r.MapId, r.MapName, r.Location, r.GateCount, r.StartUtc, r.EndUtc,
		entries = r.Entries.Select(e => new { e.Position, e.RsiHandle, e.DisplayName, e.Outcome, e.ElapsedMs, e.SplitsMs, e.PenaltyMs, e.PenaltyReason, e.StartOrder, e.StartUtc })
	};

	private static object TrackJson(HeldMap m) => new
	{
		id = m.Map.Id,
		name = m.Map.Name,
		location = m.Map.Location,
		kind = m.Map.Kind.ToString().ToLowerInvariant(),
		container = m.Map.Frame.Container,
		rangeKm = m.Map.RangeKm,
		gates = m.Map.Points.Count(p => p.Gate != null),
		points = m.Map.Points.Where(p => p.Show != "hidden").Select(p => new { p.Id, p.Name, p.Type, isGate = p.Gate != null }),
		revision = m.Revision
	};

	private static string Safe(string name) => new(name.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '_').ToArray());
}
