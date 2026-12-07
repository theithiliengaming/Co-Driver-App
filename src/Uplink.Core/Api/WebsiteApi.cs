using System.Security.Cryptography;
using System.Text;
using Uplink.Protocol;
using Uplink.Core.Broker;
using Uplink.Core.Events;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Core.Standings;

namespace Uplink.Core.Api;

/// <summary>
/// The HTTPS API the Interstellar website calls.
///
/// Public (a browser may call these directly): core info, tracks, events, results, leaderboards, live feed.
/// Admin (the website's backend only, with header X-Api-Key): register racers and issue pairing
/// strings, rotate or disable keys, create events, hide results, reload maps, see who is online.
/// The admin key must never be put in page code a visitor can read - keep it in the website's secrets.
/// </summary>
public static class WebsiteApi
{
	public sealed record RegisterRequest(string RsiHandle, string? DisplayName, string? MemberId);
	public sealed record PairingResponse(string Uuid, string RsiHandle, string DisplayName, string Pairing, string Note);

	public static void Map(WebApplication app)
	{
		var options = app.Services.GetRequiredService<CoreOptions>();
		var api = app.MapGroup("/api");

		// ------------------------------------------------------------ public
		api.MapGet("/health", () => Results.Ok(new { ok = true, version = CoreHub.Version }));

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

		api.MapGet("/tracks/{id:guid}", (Guid id, MapLibrary maps) =>
			maps.Find(id) is { Lobby: null } m ? Results.Ok(TrackJson(m)) : Results.NotFound());

		api.MapGet("/tracks/{id:guid}/package", (Guid id, MapLibrary maps) =>
			maps.Find(id) is { Lobby: null } m ? Results.File(m.Package, "application/zip", $"{Safe(m.Map.Name)}.zip") : Results.NotFound());

		api.MapGet("/events", (EventStore events) => Results.Ok(events.List(includeUnpublished: false)));

		api.MapGet("/events/{id}", (string id, EventStore events) =>
			events.Find(id) is { Published: true } e ? Results.Ok(e) : Results.NotFound());

		api.MapGet("/results", (ResultStore results, int? limit, string? eventId, Guid? trackId) =>
			Results.Ok(results.Recent(limit ?? 20, eventId, trackId)));

		api.MapGet("/results/{raceId}", (string raceId, ResultStore results) =>
			results.Find(raceId) is { Public: true } r ? Results.Ok(r) : Results.NotFound());

		api.MapGet("/leaderboard/{trackId:guid}", (Guid trackId, ResultStore results, int? limit, string? eventId) =>
			Results.Ok(results.Leaderboard(trackId, limit ?? 50, eventId)));

		api.MapGet("/live", (CoreHub hub) => Results.Ok(hub.Lobbies
			.Where(x => x.Lobby.LiveView == LobbyLiveView.Everyone && x.Lobby.PublishConsent)
			.Select(x => new { lobbyId = x.Lobby.Id, name = x.Lobby.Name, phase = x.Race.Phase.ToString(), race = x.Race.MatchName, trackId = x.Race.MapId })));

		api.MapGet("/live/{lobbyId}", async (string lobbyId, CoreHub hub, LiveFeed feed, HttpContext http) =>
		{
			var lobby = hub.Lobbies.FirstOrDefault(x => x.Lobby.Id == lobbyId).Lobby;
			if (lobby == null || lobby.LiveView != LobbyLiveView.Everyone || !lobby.PublishConsent)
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

		admin.MapGet("/online", (CoreHub hub) => Results.Ok(hub.Online));

		admin.MapGet("/lobbies", (CoreHub hub) => Results.Ok(hub.Lobbies.Select(x => new { x.Lobby, race = x.Race })));

		admin.MapGet("/events", (EventStore events) => Results.Ok(events.List(includeUnpublished: true)));

		admin.MapPost("/events", (RaceEvent body, EventStore events) =>
		{
			if (string.IsNullOrWhiteSpace(body.Name)) return Results.BadRequest(new { error = "an event needs a name" });
			return Results.Ok(events.Upsert(body));
		});

		admin.MapDelete("/events/{id}", (string id, EventStore events) => events.Delete(id) ? Results.Ok() : Results.NotFound());

		admin.MapGet("/results", (ResultStore results, int? limit) => Results.Ok(results.Recent(limit ?? 100, includePrivate: true)));

		admin.MapPost("/results/{raceId}/visibility", (string raceId, bool isPublic, ResultStore results) =>
			results.SetPublic(raceId, isPublic) ? Results.Ok() : Results.NotFound());

		admin.MapPost("/tracks/reload", (MapLibrary maps) =>
		{
			maps.ReloadCore();
			return Results.Ok(new { tracks = maps.CoreMaps.Count });
		});
	}

	private static PairingResponse Pairing(Registration r) => new(r.Racer.Uuid, r.Racer.RsiHandle, r.Racer.DisplayName, r.Pairing,
		"Shown once. Paste it into Uplink under SETUP. Treat it like a password; a new one replaces it.");

	private static object RacerJson(Racer r) => new { r.Uuid, r.RsiHandle, r.DisplayName, r.WebsiteMemberId, r.Enabled, r.CreatedUtc, r.LastSeenUtc, r.LastVersion };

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
