// End-to-end check of a running Uplink Core, using the app's own link library (RacerLink).
//
//   dotnet run -- <core http url> <admin api key> <mqtt host> <mqtt tls port>
//
// 1. registers two racers through the website API and receives their pairing strings
// 2. connects both over TLS, pinned to the Core's certificate fingerprint
// 3. the first makes a lobby and invites the second; both see it in their membership
// 4. a race on Daymar: prepare, both confirm ready, countdown, both fly through the Eager Flats gate
// 5. the Core times them and publishes results and a leaderboard on the website API
// 6. permissions: a racer cannot publish as someone else, or watch a lobby they are not in

using System.Net.Http.Json;
using System.Text.Json;
using MQTTnet;
using Uplink.Contracts;
using Uplink.Link;
using Uplink.Protocol;

// v2.0: these test drivers run a development build of Uplink (new events need v2.0 or newer; dev builds meet it).
Uplink.Link.RacerLink.DefaultAppVersion = "dev";
var http = new HttpClient { BaseAddress = new Uri(args[0]) };
var adminKey = args[1];
var host = args[2];
var port = int.Parse(args[3]);
// Optional: a port to play the Google Sheet web app on (the Core is started with Core__SheetsWebhookUrl pointing at it).
var sheetPort = args.Length > 4 ? int.Parse(args[4]) : 0;
var sheetPushes = new List<JsonElement>();
var discordPosts = new List<JsonElement>();
if (sheetPort > 0)
{
	var listener = new System.Net.HttpListener();
	listener.Prefixes.Add($"http://127.0.0.1:{sheetPort}/");
	listener.Start();
	_ = Task.Run(async () =>
	{
		while (listener.IsListening)
		{
			var ctx = await listener.GetContextAsync();
			string body;
			using (var reader = new StreamReader(ctx.Request.InputStream)) body = await reader.ReadToEndAsync();
			var parsed = JsonDocument.Parse(body).RootElement.Clone();
			if (ctx.Request.Url!.AbsolutePath.StartsWith("/discord")) lock (discordPosts) discordPosts.Add(parsed);
			else lock (sheetPushes) sheetPushes.Add(parsed);
			var answer = System.Text.Encoding.UTF8.GetBytes("{\"ok\":true}");
			ctx.Response.ContentType = "application/json";
			await ctx.Response.OutputStream.WriteAsync(answer);
			ctx.Response.Close();
		}
	});
}
var failures = 0;

void Check(bool ok, string what)
{
	Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + what);
	if (!ok) failures++;
}

async Task<T> Eventually<T>(Func<T?> probe, string what, int seconds = 15) where T : class
{
	var until = DateTime.UtcNow.AddSeconds(seconds);
	while (DateTime.UtcNow < until)
	{
		if (probe() is { } value) return value;
		await Task.Delay(100);
	}
	throw new TimeoutException("timed out waiting for " + what);
}

Console.WriteLine("== website API");
var core = await http.GetFromJsonAsync<JsonElement>("api/core");
var fingerprint = core.GetProperty("fingerprint").GetString()!;
Check(fingerprint.Length == 64, $"core reports its certificate fingerprint ({fingerprint[..12]}…)");

async Task<RacerCredential> Register(string handle)
{
	var request = new HttpRequestMessage(HttpMethod.Post, "api/admin/racers") { Content = JsonContent.Create(new { rsiHandle = handle, displayName = handle, memberId = "wix-" + handle }) };
	request.Headers.Add("X-Api-Key", adminKey);
	var response = await http.SendAsync(request);
	var body = await response.Content.ReadFromJsonAsync<JsonElement>();
	var pairing = body.GetProperty("pairing").GetString();
	Check(RacerCredential.TryParsePairingString(pairing, out var credential, out var error), $"pairing string for {handle} parses in the app ({error ?? "ok"})");
	return credential;
}

var unauth = await http.PostAsJsonAsync("api/admin/racers", new { rsiHandle = "Sneaky" });
Check(unauth.StatusCode == System.Net.HttpStatusCode.Unauthorized, "admin API refuses a call without the key");

var suffix = Random.Shared.Next(1000, 9999);
var leadCred = await Register($"Lead_{suffix}");
var guestCred = await Register($"Guest_{suffix}");
var spyCred = await Register($"Spy_{suffix}");
{
	var twin = new HttpRequestMessage(HttpMethod.Post, "api/admin/racers") { Content = JsonContent.Create(new { rsiHandle = $"lead_{suffix}".ToUpperInvariant(), displayName = "Twin" }) };
	twin.Headers.Add("X-Api-Key", adminKey);
	var twinAnswer = await http.SendAsync(twin);
	Check(!twinAnswer.IsSuccessStatusCode, "an RSI handle can only be registered once, whatever its case (one account per RSI name)");
	Check(new[] { leadCred.Key, guestCred.Key, spyCred.Key }.Distinct().Count() == 3 && new[] { leadCred.Uuid, guestCred.Uuid, spyCred.Uuid }.Distinct().Count() == 3, "every account has its own id and key");
}

Console.WriteLine("== connect over pinned TLS");
RacerLink Connect(RacerCredential credential, string name) => new(new LinkOptions
{
	Credential = credential,
	Host = host,
	Port = port,
	DisplayName = name,
	RunsRoot = Path.Combine(Path.GetTempPath(), "uplink-e2e-runs", name)
});
await using var lead = Connect(leadCred, "Lead");
await using var guest = Connect(guestCred, "Guest");
var leadState = LinkState.Disconnected;
lead.StateChanged += s => leadState = s;
lead.Start();
guest.Start();
await Eventually(() => lead.Membership, "lead membership");
await Eventually(() => guest.Membership, "guest membership");
await Eventually(() => leadState == LinkState.Connected ? "yes" : null, "lead connected state");
Check(leadState == LinkState.Connected, "lead connected");
Check(lead.Membership!.RsiHandle == $"Lead_{suffix}", "membership carries the RSI handle");
var daymar = lead.Membership.Maps.FirstOrDefault(m => m.Name == "Daymar");
Check(daymar != null, $"core maps offered to racers: {string.Join(", ", lead.Membership.Maps.Select(m => m.Name))}");

var wrongKey = Connect(new RacerCredential(leadCred.Uuid, "this-is-not-the-right-key-at-all", fingerprint), "Wrong");
var wrongState = LinkState.Connecting;
wrongKey.StateChanged += s => wrongState = s;
wrongKey.Start();
await Task.Delay(2500);
Check(wrongState == LinkState.Rejected, $"a wrong key is refused ({wrongState})");
await wrongKey.DisposeAsync();

var wrongPin = Connect(leadCred with { Fingerprint = new string('A', 64) }, "WrongPin");
var pinState = LinkState.Connecting;
wrongPin.StateChanged += s => pinState = s;
wrongPin.Start();
await Task.Delay(2500);
Check(pinState != LinkState.Connected, $"a mismatched certificate pin does not connect ({pinState})");
await wrongPin.DisposeAsync();

Console.WriteLine("== lobby");
var made = await lead.AskAsync(new OperatorCommand { Action = OperatorAction.CreatePartition, Name = "Interstellar Test" });
Check(made.Ok && made.PartitionId != null, $"lobby created ({made.Detail ?? made.Error})");
var lobby = made.PartitionId!;
var invited = await lead.AskAsync(new OperatorCommand { Action = OperatorAction.Invite, PartitionId = lobby, RsiHandle = $"Guest_{suffix}", Granted = true });
Check(invited.Ok, $"guest invited ({invited.Detail ?? invited.Error})");
var refused = await guest.AskAsync(new OperatorCommand { Action = OperatorAction.Kick, PartitionId = lobby, RsiHandle = $"Lead_{suffix}" });
Check(!refused.Ok, $"a guest cannot kick the host ({refused.Error})");
var noSuch = await lead.AskAsync(new OperatorCommand { Action = OperatorAction.Invite, PartitionId = lobby, RsiHandle = "Nobody_" + suffix });
Check(!noSuch.Ok, $"inviting an unknown handle is refused ({noSuch.Error})");
await lead.AskAsync(new OperatorCommand { Action = OperatorAction.SetPublishConsent, PartitionId = lobby, Granted = true });
await Eventually(() => guest.Membership?.Joined.FirstOrDefault(l => l.PartitionId == lobby), "guest sees the lobby");
Check(guest.Membership!.RaceControlGroup == lobby, "guest follows the lobby's race");
Check(lead.Membership!.Lobbies.Any(l => l.PartitionId == lobby && l.Members.Count == 2), "lead sees two members");

Console.WriteLine("== map transfer");
var (package, revision, mapError) = await lead.FetchMapAsync(daymar!.Id);
MapPackageContent? unpacked = null;
Check(package != null && MapPackage.TryUnpack(package, out unpacked, out _) && unpacked!.Map.Name == "Daymar", $"Daymar map fetched from the Core ({package?.Length ?? 0} bytes{(mapError == null ? "" : ", " + mapError)})");
var gatePoint = unpacked!.Map.Points.First(p => p.Gate != null);
var gate = GateGeometry.From(gatePoint)!;

Console.WriteLine("== race");
var prepared = await lead.AskAsync(new OperatorCommand { Action = OperatorAction.Prepare, PartitionId = lobby, MatchName = "Heat-1", MapId = daymar.Id });
Check(prepared.Ok, $"prepared ({prepared.Detail ?? prepared.Error})");
await Eventually(() => guest.Race is { Phase: RacePhase.Preparing } r ? r : null, "guest hears Preparing");
await lead.ConfirmReadyAsync(true);
await guest.ConfirmReadyAsync(true);
await Eventually(() => lead.Race is { AwaitingReady.Count: 0 } r ? r : null, "both ready");
var counted = await lead.AskAsync(new OperatorCommand { Action = OperatorAction.Countdown, PartitionId = lobby, Seconds = 3 });
Check(counted.Ok, $"countdown ({counted.Detail ?? counted.Error})");
var running = await Eventually(() => guest.Race is { Phase: RacePhase.Running } r ? r : null, "race running", 10);
var startUtc = ProtocolTime.FromMicros(running.StartsAtUtcMicros!.Value);

// Fly each racer along the gate's normal, through its centre: from 300 m before to 300 m after.
lead.LiveHz = 20;
guest.LiveHz = 20;
async Task Fly(RacerLink racer, double secondsToCross)
{
	var steps = 40;
	for (var i = 0; i <= steps; i++)
	{
		var t = i / (double)steps;                                // 0..1
		var alongKm = -0.3 + 0.6 * t;
		var at = DateTime.UtcNow;
		var p = Vec(gate.CentreKm, gate.Normal, alongKm);
		racer.Offer(new PositionUpdate
		{
			Uuid = racer.Uuid, TUtcMicros = ProtocolTime.ToMicros(at), Set = CoordinateSet.Local,
			X = p.X, Y = p.Y, Z = p.Z, Container = "Stanton2b Daymar", Clock = ClockQuality.Synchronised
		});
		await Task.Delay(TimeSpan.FromSeconds(secondsToCross * 2 / steps));
	}
}
static Vec3 Vec(Vec3 c, Vec3 n, double k) => new(c.X + n.X * k, c.Y + n.Y * k, c.Z + n.Z * k);
var liveFrames = 0;
var listen = Task.Run(async () =>
{
	using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(4));
	try
	{
		using var stream = await http.GetStreamAsync($"api/live/{lobby}", cts.Token);
		using var reader = new StreamReader(stream);
		while (await reader.ReadLineAsync(cts.Token) is { } line)
			if (line.StartsWith("data: ") && line.Contains("\"racers\"")) liveFrames++;
	}
	catch (OperationCanceledException) { }
});
await Task.WhenAll(Fly(lead, 1.0), Fly(guest, 2.0), listen);
Check(liveFrames > 3, $"website live feed streamed {liveFrames} position frames during the race");

var ended = await Eventually(() => lead.Race is { Phase: RacePhase.Ended } r ? r : null, "race ended by itself when both finished");
Check(ended.Standings.All(s => s.State == RacerRaceState.Finished), "both racers finished");

Console.WriteLine("== results on the website API");
var results = await http.GetFromJsonAsync<JsonElement>("api/results?limit=1");
var race = results[0];
var entries = race.GetProperty("entries");
Check(race.GetProperty("name").GetString() == "Heat-1" && race.GetProperty("mapName").GetString() == "Daymar", "result stored with race and track name");
Check(entries[0].GetProperty("rsiHandle").GetString() == $"Lead_{suffix}" && entries[0].GetProperty("position").GetInt32() == 1, "the faster racer is first");
var leadMs = entries[0].GetProperty("elapsedMs").GetInt64();
var guestMs = entries[1].GetProperty("elapsedMs").GetInt64();
Check(leadMs is > 500 and < 2500 && guestMs > leadMs, $"times measured from the start signal: {leadMs} ms and {guestMs} ms");
var board = await http.GetFromJsonAsync<JsonElement>($"api/leaderboard/{daymar.Id}");
Check(board.EnumerateArray().Any(r => r.GetProperty("rsiHandle").GetString() == $"Lead_{suffix}"), "leaderboard lists the track's best times");
var tracks = await http.GetFromJsonAsync<JsonElement>("api/tracks");
Check(tracks.GetArrayLength() >= 1, $"tracks listed publicly ({tracks.GetArrayLength()})");

Console.WriteLine("== events: staggered (WRC-style) start");
async Task<JsonElement> Admin(HttpMethod method, string path, object? body = null)
{
	var request = new HttpRequestMessage(method, "api/admin/" + path);
	if (body != null) request.Content = JsonContent.Create(body);
	request.Headers.Add("X-Api-Key", adminKey);
	var response = await http.SendAsync(request);
	var text = await response.Content.ReadAsStringAsync();
	return text.Length == 0 ? default : JsonDocument.Parse(text).RootElement.Clone();
}
bool Ok(JsonElement e) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty("ok", out var ok) && ok.GetBoolean();
string Said(JsonElement e) => e.TryGetProperty("message", out var m) ? m.GetString()! : e.TryGetProperty("error", out var x) ? x.GetString()! : e.ToString();

var leadNotices = new List<string>();
var guestNotices = new List<string>();
lead.NoticeReceived += n => { lock (leadNotices) leadNotices.Add(n.Text); };
guest.NoticeReceived += n => { lock (guestNotices) guestNotices.Add(n.Text); };

async Task<string> MakeEvent(string name, string type, int gap)
{
	var made = await Admin(HttpMethod.Post, "events", new { name, type, status = "Registration", trackId = daymar.Id, startGapSeconds = gap, countdownSeconds = 3, seriesId = "e2e-" + suffix, startsUtc = DateTime.UtcNow, vehicle = "Tumbril Cyclone" });
	var id = made.GetProperty("id").GetString()!;
	Check(made.GetProperty("registrationOpen").GetBoolean(), $"{type} event created with registration open");
	foreach (var (handle, discord) in new[] { ($"Lead_{suffix}", "lead#0001"), ($"Guest_{suffix}", "guest#0002") })
	{
		var reg = await Admin(HttpMethod.Post, $"events/{id}/register", new { memberId = "wix-" + handle, rsiHandle = handle, discordHandle = discord });
		Check(Ok(reg), $"{handle} registered with RSI and Discord handles ({Said(reg)})");
	}
	return id;
}

var staggered = await MakeEvent("Enduro Stage 1", "Staggered", 4);
var publicList = await http.GetFromJsonAsync<JsonElement>($"api/events/{staggered}/entries");
Check(publicList.GetArrayLength() == 2, "the website shows the start list");
var order = await Admin(HttpMethod.Post, $"events/{staggered}/start-order", new { order = new[] { $"Guest_{suffix}", $"Lead_{suffix}" } });
Check(Ok(order), "officials reorder the start list (guest first)");
var prep = await Admin(HttpMethod.Post, $"events/{staggered}/prepare");
Check(Ok(prep), $"event prepared ({Said(prep)})");
await Eventually(() => lead.Membership?.EventMatch == "Enduro Stage 1" ? "y" : null, "lead's app linked to the event");
await Eventually(() => guest.Race?.GroupId != null && guest.Race.GroupId != lead.Race?.GroupId && lead.Race?.Phase == RacePhase.Preparing ? "y" : null, "each driver in their own start group");
Check(guest.Membership!.EventMatch == "Enduro Stage 1" && guest.Race!.GroupId != lead.Race!.GroupId, "both apps switch to the event, each following their own start group");

var liveBoard = await Admin(HttpMethod.Get, $"events/{staggered}/live");
Check(liveBoard.GetProperty("data").GetProperty("summary").GetProperty("ready").GetInt32() == 0, "live board: nobody ready yet");
await lead.ConfirmReadyAsync(true);
await guest.ConfirmReadyAsync(true);
await Task.Delay(700);
liveBoard = await Admin(HttpMethod.Get, $"events/{staggered}/live");
Check(liveBoard.GetProperty("data").GetProperty("summary").GetProperty("ready").GetInt32() == 2, "live board: both drivers show ready");

var started = await Admin(HttpMethod.Post, $"events/{staggered}/start", new { firstStartUtc = DateTime.UtcNow.AddSeconds(4) });
Check(Ok(started), $"start set ({Said(started)})");
await Eventually(() => lead.Race?.Phase == RacePhase.Armed ? "y" : null, "second driver waits armed");
await Eventually(() => { lock (leadNotices) return leadNotices.Any(n => n.StartsWith("Start #2")) ? "y" : null; }, "second driver told their start position", 6);
Check(true, "second driver sees their start position on the HUD");
var guestStart = await Eventually(() => guest.Race is { Phase: RacePhase.Running } r ? r : null, "first driver starts", 15);
await Eventually(() => { lock (leadNotices) return leadNotices.Any(n => n.StartsWith("STANDBY")) ? "y" : null; }, "STANDBY for the next driver", 5);
Check(true, "next driver gets STANDBY when the one ahead goes");
Check(lead.Race!.Phase is RacePhase.Armed or RacePhase.CountingDown, $"second driver has not started yet ({lead.Race.Phase})");
var flyGuest = Fly(guest, 1.0);
JsonElement? onAir = null;
for (var i = 0; i < 30 && onAir == null; i++)
{
	var b = await http.GetFromJsonAsync<JsonElement>("api/broadcast/current");
	var g = b.GetProperty("drivers").EnumerateArray().FirstOrDefault(d => d.GetProperty("rsiHandle").GetString() == $"Guest_{suffix}");
	if (b.GetProperty("eventId").GetString() == staggered && g.ValueKind == JsonValueKind.Object && g.GetProperty("remainingKm").ValueKind == JsonValueKind.Number) onAir = b;
	else await Task.Delay(100);
}
Check(onAir != null, "broadcast feed: \"current\" is the live event, with the driver on the stage and their distance to the finish");
if (onAir is { } air)
{
	var next = air.GetProperty("nextUp");
	Check(next.ValueKind == JsonValueKind.Object && next.GetProperty("rsiHandle").GetString() == $"Lead_{suffix}" && next.GetProperty("startOrder").GetInt32() == 2,
		$"broadcast feed: next to start is #2 Lead_{suffix}");
	Check(air.GetProperty("track").GetProperty("path").GetArrayLength() >= 1 && air.GetProperty("phase").GetString() == "Running", "broadcast feed: track map and phase");
}
var leadStart = await Eventually(() => lead.Race is { Phase: RacePhase.Running } r ? r : null, "second driver starts", 15);
var gapSeconds = (ProtocolTime.FromMicros(leadStart.StartsAtUtcMicros!.Value) - ProtocolTime.FromMicros(guestStart.StartsAtUtcMicros!.Value)).TotalSeconds;
Check(Math.Abs(gapSeconds - 4) < 0.01, $"starts are one gap apart ({gapSeconds:0.000} s)");
await Task.WhenAll(flyGuest, Fly(lead, 2.0));
lock (guestNotices) Check(guestNotices.Any(n => n.StartsWith("GO")), "drivers get GO on their HUD");

var stagResult = await Eventually(() =>
{
	var r = http.GetAsync($"api/events/{staggered}/results").Result;
	return r.IsSuccessStatusCode ? r.Content.ReadFromJsonAsync<JsonElement>().Result.ToString() : null;
}, "event result stored when the last driver finishes", 15);
var stag = JsonDocument.Parse(stagResult).RootElement;
var sEntries = stag.GetProperty("entries");
var gMs = sEntries.EnumerateArray().First(e => e.GetProperty("rsiHandle").GetString() == $"Guest_{suffix}").GetProperty("elapsedMs").GetInt64();
var lMs = sEntries.EnumerateArray().First(e => e.GetProperty("rsiHandle").GetString() == $"Lead_{suffix}").GetProperty("elapsedMs").GetInt64();
Check(stag.GetProperty("format").GetString() == "Staggered" && sEntries[0].GetProperty("rsiHandle").GetString() == $"Guest_{suffix}",
	"staggered result: fastest driver first");
Check(gMs is > 500 and < 2500 && lMs is > 1500 and < 3500, $"each driver timed from their own start: {gMs} ms and {lMs} ms (not from the first start)");

await Task.Delay(1500); // a broadcast step after the finish
var final = await http.GetFromJsonAsync<JsonElement>($"api/broadcast/{staggered}");
var fd = final.GetProperty("drivers");
Check(final.GetProperty("phase").GetString() == "Finished" && fd[0].GetProperty("position").GetInt32() == 1 && fd[0].GetProperty("rsiHandle").GetString() == $"Guest_{suffix}"
	&& fd[1].GetProperty("gapToLeaderMs").GetInt64() > 0, $"broadcast feed: final classification with gaps (+{fd[1].GetProperty("gapToLeaderMs").GetInt64()} ms)");
var ticker = final.GetProperty("ticker").EnumerateArray().Select(t => t.GetProperty("text").GetString()!).ToList();
Check(ticker.Any(t => t.Contains("finishes P1")) && ticker.Any(t => t.Contains("is away")), $"broadcast ticker: {string.Join(" / ", ticker.Take(4))}");
var overlay = await http.GetStringAsync("overlay/overlay.html");
var launcher = await http.GetStringAsync("overlay/");
Check(overlay.Contains("Co-Driver overlay") && launcher.Contains("STREAM OVERLAYS"), "stream overlay pages served by the Core");

Console.WriteLine("== events: point-to-point (everyone starts together)");
var p2p = await MakeEvent("Daymar Rally", "PointToPoint", 60);
Check(Ok(await Admin(HttpMethod.Post, $"events/{p2p}/prepare")), "point-to-point event prepared");
await Eventually(() => lead.Membership?.EventMatch == "Daymar Rally" && lead.Race?.Phase == RacePhase.Preparing && guest.Race?.Phase == RacePhase.Preparing ? "y" : null, "both apps linked to the new event");
Check(lead.Race!.GroupId == guest.Race!.GroupId, "everyone follows one race group");
await lead.ConfirmReadyAsync(true);
await guest.ConfirmReadyAsync(true);
await Task.Delay(500);
var p2pStart = await Admin(HttpMethod.Post, $"events/{p2p}/start");
Check(Ok(p2pStart), $"start pressed ({Said(p2pStart)})");
var countdown = await Eventually(() => lead.Race is { Phase: RacePhase.CountingDown } r ? r : null, "countdown shown", 5);
await Eventually(() => lead.Race?.Phase == RacePhase.Running && guest.Race?.Phase == RacePhase.Running ? "y" : null, "everyone gets GO", 10);
Check(lead.Race!.StartsAtUtcMicros == guest.Race!.StartsAtUtcMicros, "one start time for everyone");
await Task.WhenAll(Fly(lead, 1.0), Fly(guest, 2.0));
var p2pResult = await Eventually(() =>
{
	var r = http.GetAsync($"api/events/{p2p}/results").Result;
	return r.IsSuccessStatusCode ? r.Content.ReadFromJsonAsync<JsonElement>().Result.ToString() : null;
}, "point-to-point result stored", 15);
var pr = JsonDocument.Parse(p2pResult).RootElement;
Check(pr.GetProperty("format").GetString() == "PointToPoint" && pr.GetProperty("entries")[0].GetProperty("rsiHandle").GetString() == $"Lead_{suffix}", "point-to-point result: fastest first");

var series = await http.GetFromJsonAsync<JsonElement>($"api/series/e2e-{suffix}");
var rows = series.GetProperty("standings");
Check(series.GetProperty("events").GetArrayLength() == 2 && rows.GetArrayLength() == 2 && rows[0].GetProperty("eventsFinished").GetInt32() == 2,
	$"season standings add up both events (leader {rows[0].GetProperty("rsiHandle").GetString()}, {rows[0].GetProperty("totalMs").GetInt64()} ms)");

Console.WriteLine("== Google Sheet copy");
if (sheetPort > 0)
{
	var synced = await Admin(HttpMethod.Post, "sheets/sync");
	Check(Ok(synced), $"sync pushed to the sheet web app ({Said(synced)})");
	JsonElement push;
	lock (sheetPushes) push = sheetPushes.LastOrDefault();
	Check(push.ValueKind == JsonValueKind.Object && push.GetProperty("secret").GetString() == "e2e-sheet-secret", "the push carries the shared secret");
	if (push.ValueKind == JsonValueKind.Object)
	{
		var tables = push.GetProperty("tables");
		int Count(string t) => tables.GetProperty(t).GetProperty("rows").GetArrayLength();
		Check(Count("Results") >= 6 && Count("Racers") >= 2 && Count("Events") >= 2 && Count("Entries") >= 4,
			$"tables: Results {Count("Results")}, Racers {Count("Racers")}, Events {Count("Events")}, Entries {Count("Entries")}");
		var standings = tables.GetProperty("Standings").GetProperty("rows").EnumerateArray().Where(r => r[0].GetString() == $"e2e-{suffix}").ToList();
		Check(standings.Count == 2 && standings[0][6].GetString()!.Contains(':'), $"season standings in the sheet, times as text ({standings.FirstOrDefault()[6]})");
		Check(tables.GetProperty("Leaderboards").GetProperty("rows").GetArrayLength() >= 2, "track leaderboards in the sheet");
	}
}
else Console.WriteLine("  (skipped: no sheet port given)");

Console.WriteLine("== Discord posts");
if (sheetPort > 0)
{
	List<string> texts;
	lock (discordPosts) texts = discordPosts.Select(p => p.ToString()).ToList();
	Check(texts.Any(t => t.Contains("Enduro Stage 1 is live")), "Discord: \"event is live\" posted at Start Race");
	Check(texts.Any(t => t.Contains("Enduro Stage 1") && t.Contains("results") && t.Contains($"Guest_{suffix}")), "Discord: event results posted");
	Check(texts.Any(t => t.Contains("Season standings")), $"Discord: season standings posted ({texts.Count} posts)");
}

Console.WriteLine("== Co-Driver party");
{
	var pMade = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Create, Text = "Daymar crew", MaxSize = 3 });
	Check(pMade.Ok, $"the host makes a party ({pMade.Detail ?? pMade.Error})");
	var pHostView = await Eventually(() => lead.Party is { InParty: true, Key: not null } p ? p : null, "the host's party state");
	Check(pHostView.Key!.StartsWith("CD-") && pHostView.MaxSize == 3 && pHostView.Members.Count == 1, $"the host is told the key {pHostView.Key} and the size");

	var pWrong = await http.PostAsJsonAsync("api/party/join", new PartyJoinRequest { Key = "CD-AAAA-AAAA", Name = "Nobody" });
	Check(pWrong.StatusCode == System.Net.HttpStatusCode.BadRequest, "a wrong party key is refused");
	var pJoinResponse = await http.PostAsJsonAsync("api/party/join", new PartyJoinRequest { Key = pHostView.Key!.ToLowerInvariant().Replace("-", " "), Name = "Wren" });
	var pJoin = await pJoinResponse.Content.ReadFromJsonAsync<PartyJoinAnswer>(PartyJson.Options);
	Check(pJoin is { Ok: true, Pairing: not null } && pJoin.Party == "Daymar crew", $"someone with no account joins with the key, typed loosely ({pJoin?.Error ?? "ok"})");
	Check(RacerCredential.TryParsePairingString(pJoin!.Pairing, out var pWrenCred, out _), "the guest's pairing string parses in the app");
	await using var pWren = Connect(pWrenCred, "Wren");
	pWren.Start();
	var pWrenView = await Eventually(() => pWren.Party is { InParty: true } p && p.Members.Count == 2 ? p : null, "the guest's party state");
	Check(pWrenView.Key == null && pWrenView.Members.Any(m => m.IsHost && m.Name == $"Lead_{suffix}") && pWrenView.Members.Any(m => m.Name == "Wren" && m.Guest),
		"the guest sees the host by name, themselves as a guest, and not the key");
	await Eventually(() => lead.Party is { } p && p.Members.Count == 2 ? p : null, "the host sees the guest");

	var pRole = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Role, Uuid = pWren.Uuid, RoleName = "co-driver" });
	Check(pRole.Ok, $"the host gives the guest a role ({pRole.Detail ?? pRole.Error})");
	await Eventually(() => pWren.Party?.Members.FirstOrDefault(m => m.Uuid == pWren.Uuid)?.Role == PartyRoles.CoDriver ? "yes" : null, "the guest sees their role");
	var pColour = await pWren.PartyAsync(new PartyRequest { Action = PartyRequest.Colour, ColourHex = "#33ccff" });
	Check(pColour.Ok, "a member picks their own color");
	await Eventually(() => lead.Party?.Members.FirstOrDefault(m => m.Uuid == pWren.Uuid)?.Colour == "#33CCFF" ? "yes" : null, "the host sees the guest's color");
	var pRenamed = await pWren.PartyAsync(new PartyRequest { Action = PartyRequest.Name, Text = "Wren the Navigator" });
	Check(pRenamed.Ok, "a member changes their name");
	await Eventually(() => lead.Party?.Members.Any(m => m.Name == "Wren the Navigator") == true ? "yes" : null, "the host sees the new name");
	var pNotHost = await pWren.PartyAsync(new PartyRequest { Action = PartyRequest.Role, Uuid = lead.Uuid, RoleName = "Spectator" });
	Check(!pNotHost.Ok, $"only the host sets roles ({pNotHost.Error})");
	var pGuestLobby = await pWren.AskAsync(new OperatorCommand { Action = OperatorAction.CreatePartition, Name = "Sneaky" });
	Check(!pGuestLobby.Ok, $"a guest cannot make racing lobbies ({pGuestLobby.Error})");

	// Both drive a little: each is sent the other's position, on their own topic.
	var pLeadSaw = 0;
	var pWrenSaw = 0;
	lead.PartyPositions += f => { if (f.Racers.Any(r => r.Uuid == pWren.Uuid)) Interlocked.Increment(ref pLeadSaw); };
	pWren.PartyPositions += f => { if (f.Racers.Any(r => r.Uuid == lead.Uuid)) Interlocked.Increment(ref pWrenSaw); };
	pWren.LiveHz = 20;
	lead.LiveHz = 20;
	for (var pi = 0; pi < 20; pi++)
	{
		foreach (var pWho in new[] { lead, pWren })
			pWho.Offer(new PositionUpdate { Uuid = pWho.Uuid, TUtcMicros = ProtocolTime.ToMicros(DateTime.UtcNow), Set = CoordinateSet.Local, X = 120 + pi * 0.01, Y = -150, Z = 221, Container = "Stanton2b Daymar", Clock = ClockQuality.Synchronised });
		await Task.Delay(150);
	}
	await Task.Delay(800);
	Check(pLeadSaw > 1 && pWrenSaw > 1, $"party members see each other move (host got {pLeadSaw} frames with the guest, guest got {pWrenSaw} with the host)");

	// A party race: the host sets a course from a route, calls a ready check, and starts the countdown; the server times both.
	CoursePoint PartyAt(double km, string role, string name) { var v = Vec(gate.CentreKm, gate.Normal, km); return new CoursePoint { Name = name, Role = role, X = v.X, Y = v.Y, Z = v.Z }; }
	var pCourse = new EventCourse
	{
		Container = "OOC_Stanton_2b_Daymar", ContainerId = 2, Location = "Persistent Universe", RangeKm = 320, GateWidthM = 150, GateHeightM = 200, RouteName = "Flats dash",
		Points = [PartyAt(-0.5, CoursePointRoles.Start, "Line"), PartyAt(0, CoursePointRoles.Checkpoint, "Flats"), PartyAt(0.5, CoursePointRoles.Finish, "Beyond")]
	};
	var pCourseByGuest = await pWren.PartyAsync(new PartyRequest { Action = PartyRequest.SetCourse, Course = pCourse });
	Check(!pCourseByGuest.Ok, $"only the host sets the party's course ({pCourseByGuest.Error})");
	var pCourseSet = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.SetCourse, Course = pCourse });
	Check(pCourseSet.Ok, $"the host sets the party's course from a route ({pCourseSet.Detail ?? pCourseSet.Error})");
	await Eventually(() => pWren.Party?.Course is { Points.Count: 3, RouteName: "Flats dash" } ? "y" : null, "everyone in the party gets the course (to add to their routes)");
	var pNoDriver = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Prepare });
	Check(pNoDriver.Ok, $"the host calls a ready check ({pNoDriver.Detail ?? pNoDriver.Error})");
	var pField = await Eventually(() => lead.Party?.Race is { Phase: "Preparing" } r ? r : null, "the ready check in the party state");
	Check(pField.Racers.Count == 1 && pField.Racers[0].Uuid == lead.Uuid, "a co-driver watches: only drivers (or members with no role) race");
	await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Reset });
	await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Role, Uuid = pWren.Uuid, RoleName = PartyRoles.Driver });
	var pPrep = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Prepare });
	Check(pPrep.Ok, $"a new ready check with two drivers ({pPrep.Detail ?? pPrep.Error})");
	await Eventually(() => pWren.Party?.Race is { Phase: "Preparing", Racers.Count: 2 } ? "y" : null, "both drivers are in the ready check");
	var pGoEarly = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Go, Seconds = 3 });
	Check(!pGoEarly.Ok, $"no countdown before anyone is ready ({pGoEarly.Error})");
	Check((await pWren.PartyAsync(new PartyRequest { Action = PartyRequest.Ready, IsReady = true })).Ok, "the guest is ready");
	Check((await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Ready, IsReady = true })).Ok, "the host is ready");
	var pGo = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Go, Seconds = 3 });
	Check(pGo.Ok, $"the host starts the countdown ({pGo.Detail ?? pGo.Error})");
	await Eventually(() => pWren.Party?.Race is { Phase: "CountingDown" } ? "y" : null, "the guest sees the countdown");
	await Task.Delay(3600);
	for (var pi = 0; pi <= 30; pi++)
	{
		foreach (var pWho in new[] { lead, pWren })
		{
			var v = Vec(gate.CentreKm, gate.Normal, -0.6 + 1.2 * pi / 30 + (pWho == lead ? 0.02 : 0));
			pWho.Offer(new PositionUpdate { Uuid = pWho.Uuid, TUtcMicros = ProtocolTime.ToMicros(DateTime.UtcNow), Set = CoordinateSet.Local, X = v.X, Y = v.Y, Z = v.Z, Container = "Stanton2b Daymar", Clock = ClockQuality.Synchronised });
		}
		await Task.Delay(120);
	}
	var pDone = await Eventually(() => lead.Party?.Race is { Phase: "Ended" } r ? r : null, "the party race ends when both have finished");
	Check(pDone.Racers.Count == 2 && pDone.Racers.All(x => x.State == "Finished" && x.FinishMs > 0 && x.Passed == 2), $"both are timed through the checkpoint and the finish ({string.Join(", ", pDone.Racers.Select(x => $"{x.Name} {x.State} {x.Passed} {x.FinishMs}"))})");
	Check(pDone.Racers.Select(x => x.Place).OrderBy(x => x).SequenceEqual([1, 2]) && pDone.Racers[0].Place == 1, "places are given in finishing order");
	var pReset = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Reset });
	Check(pReset.Ok, "the host clears the race");
	await Eventually(() => pWren.Party is { Race: null, Course: not null } ? "y" : null, "the race is gone and the course stays");

	var pSmaller = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Size, MaxSize = 2 });
	Check(pSmaller.Ok, "the host sets the party size");
	var pFull = await http.PostAsJsonAsync("api/party/join", new PartyJoinRequest { Key = pHostView.Key, Name = "Late" });
	var pFullAnswer = await pFull.Content.ReadFromJsonAsync<PartyJoinAnswer>(PartyJson.Options);
	Check(!pFull.IsSuccessStatusCode && pFullAnswer!.Error!.Contains("full"), $"a full party takes no one else ({pFullAnswer?.Error})");
	var pRekey = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.NewKey });
	var pNewKey = (await Eventually(() => lead.Party?.Key is { } k && k != pHostView.Key ? k : null, "a new key"));
	Check(pRekey.Ok && pNewKey != pHostView.Key, "the host makes a new key");
	await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Size, MaxSize = 4 });
	var pOldKey = await http.PostAsJsonAsync("api/party/join", new PartyJoinRequest { Key = pHostView.Key, Name = "Late" });
	Check(pOldKey.StatusCode == System.Net.HttpStatusCode.BadRequest, "the old key no longer works");

	var pKicked = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Kick, Uuid = pWren.Uuid });
	Check(pKicked.Ok, "the host removes the guest");
	await Eventually(() => pWren.Party is { InParty: false } ? "yes" : null, "the removed guest is told");
	var pRacers = await Admin(HttpMethod.Get, "racers");
	Check(!pRacers.EnumerateArray().Any(r => r.GetProperty("uuid").GetString() == pWren.Uuid), "a removed guest's account is gone");
	var pLeft = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Leave });
	Check(pLeft.Ok, "the host leaves, and the empty party ends");
	await Eventually(() => lead.Party is { InParty: false } ? "yes" : null, "the host is out of the party");

	// Disband: the host ends the party for everyone at once.
	await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Create, Text = "Short lived", MaxSize = 4 });
	var dView = await Eventually(() => lead.Party is { InParty: true, Key: not null } p ? p : null, "a new party to disband");
	var dJoin = await http.PostAsJsonAsync("api/party/join", new PartyJoinRequest { Key = dView.Key, Name = "Dropin" });
	Check(dJoin.IsSuccessStatusCode, "a guest joins it");
	await Eventually(() => lead.Party is { Members.Count: 2 } ? "y" : null, "two in the party");
	var dDone = await lead.PartyAsync(new PartyRequest { Action = PartyRequest.Disband });
	Check(dDone.Ok, $"the host disbands it ({dDone.Detail ?? dDone.Error})");
	await Eventually(() => lead.Party is { InParty: false } ? "yes" : null, "the host is out");
	var dRacers = await Admin(HttpMethod.Get, "racers");
	Check(!dRacers.EnumerateArray().Any(r => r.ToString().Contains("Dropin")), "the guest's account is gone with the party");
}

Console.WriteLine("== event desk: an event made and run in Co-Driver");
{
	var deskKeyJson = await Admin(HttpMethod.Post, "coordinator-keys", new { lead = true });
	var deskKey = deskKeyJson.GetProperty("key").GetString()!;
	Check(deskKey.StartsWith("CO-") && deskKey.Length == 17, $"the admin makes a coordinator key ({deskKey[..3]}…)");
	var deskNotYet = await guest.EventAsync(new EventRequest { Action = EventRequest.Save, Name = "Sneaky", Names = ["A1"] });
	Check(!deskNotYet.Ok, $"someone who is not a coordinator cannot make events ({deskNotYet.Error})");
	var deskClaim = await lead.EventAsync(new EventRequest { Action = EventRequest.Claim, Key = deskKey.ToLowerInvariant() });
	Check(deskClaim.Ok, $"the key makes the racer a coordinator ({deskClaim.Detail ?? deskClaim.Error})");
	await Eventually(() => lead.EventDesk is { IsCoordinator: true, IsLead: true } ? "y" : null, "the coordinator's desk");

	// v2.1: Race Control's Track Library - only staff send a route; it becomes an official track every racer is listed.
	{
		var gatePlaces = new List<Uplink.Contracts.MapEditing.Place>
		{
			new("RC Start", new[] { gate.CentreKm.X, gate.CentreKm.Y, gate.CentreKm.Z }),
			new("RC Finish", new[] { gate.CentreKm.X + 0.5, gate.CentreKm.Y, gate.CentreKm.Z })
		};
		var rcTrack = Uplink.Contracts.MapEditing.FromPlaces("RC Library Test", "Stanton", Uplink.Contracts.MapKind.Body, "Daymar", 0, gatePlaces) with { Id = Guid.NewGuid() };
		Check(Uplink.Contracts.MapEditing.TryPack(rcTrack, new Dictionary<string, byte[]>(), null, out byte[] rcPackage, out string? rcProblem), $"a route is packed as a track ({rcProblem})");
		var rcGuest = await guest.ShareMapAsync(rcPackage, MapUpload.RaceControlLibrary);
		Check(!rcGuest.Done && rcGuest.Error?.Contains("staff key") == true, $"a racer without a staff key can't send a route to Race Control ({rcGuest.Error})");
		var rcGuestRefresh = await guest.EventAsync(new EventRequest { Action = EventRequest.TracksReload });
		Check(!rcGuestRefresh.Ok, "nor refresh Race Control's tracks");
		var rcSent = await lead.ShareMapAsync(rcPackage, MapUpload.RaceControlLibrary);
		Check(rcSent.Done && rcSent.MapId == rcTrack.Id, $"staff send a route to Race Control's Track Library ({rcSent.Error})");
		var rcListed = await Eventually(() => guest.Membership?.Maps.FirstOrDefault(m => m.Id == rcTrack.Id), "every racer is listed the new official track");
		Check(rcListed.SharedBy == lead.Uuid && rcListed.Name == "RC Library Test", "with who sent it");
		var rcRefresh = await lead.EventAsync(new EventRequest { Action = EventRequest.TracksReload });
		Check(rcRefresh.Ok, $"staff refresh the library from the server ({rcRefresh.Detail ?? rcRefresh.Error})");
		await Eventually(() => lead.Membership?.Maps.Any(m => m.Id == rcTrack.Id) == true ? "y" : null, "the track is still listed after the server reads its folder again");
		// v2.1: Community Tracks - staff publish a one-gate track with pre-start steps; a racer races it solo, timed by the server.
		{
			var ctTrack = unpacked!.Map with { Id = Guid.NewGuid(), Name = "Community Sprint", Points = [gatePoint] };
			Check(Uplink.Contracts.MapEditing.TryPack(ctTrack, new Dictionary<string, byte[]>(), null, out byte[] ctPackage, out string? ctProblem), $"a one-gate track is packed ({ctProblem})");
			var ctSent = await lead.ShareMapAsync(ctPackage, MapUpload.RaceControlLibrary);
			Check(ctSent.Done, $"staff send it to the Track Library ({ctSent.Error})");
			var startSpot = Vec(gate.CentreKm, gate.Normal, -0.3);
			var ctSettings = new CommunityTrackSettings
			{
				TrackId = ctTrack.Id, Published = true, RaceType = CommunityRaceTypes.Ground, Region = "Stanton · Daymar", Instructions = "Start at the approach, through the gate.",
				Prize = "Bragging rights", CountdownSeconds = 3,
				Steps =
				[
					new CommunityStep { Kind = CommunityStepKinds.Tick, Text = "Screen share on" },
					new CommunityStep { Kind = CommunityStepKinds.At, Text = "Line up at the approach", X = startSpot.X, Y = startSpot.Y, Z = startSpot.Z, RadiusM = 40 }
				]
			};
			var ctNotStaff = await guest.EventAsync(new EventRequest { Action = EventRequest.CommunitySave, Community = ctSettings });
			Check(!ctNotStaff.Ok, $"a racer can't publish a community track ({ctNotStaff.Error})");
			var ctSaved = await lead.EventAsync(new EventRequest { Action = EventRequest.CommunitySave, Community = ctSettings });
			Check(ctSaved.Ok, $"staff publish it on the Community Leaderboard ({ctSaved.Detail ?? ctSaved.Error})");
			var ctListed = await Eventually(() => guest.EventDesk?.Community.FirstOrDefault(t => t.Settings.TrackId == ctTrack.Id), "racers see the community track in their library");
			Check(ctListed.Location == "Stanton · Daymar" && ctListed.Gates == 1 && ctListed.Settings.Steps.Count == 2 && ctListed.Board.Count == 0, "with its place, gate, steps and an empty board");
			var ctFollow = await guest.EventAsync(new EventRequest { Action = EventRequest.CommunityFollow, On = true });
			Check(ctFollow.Ok, "a racer turns on alerts for every track's new records");

			var ctPick = await guest.EventAsync(new EventRequest { Action = EventRequest.CommunityPick, TrackId = ctTrack.Id });
			Check(ctPick.Ok, $"a racer picks the track ({ctPick.Detail ?? ctPick.Error})");
			var ctTooSoon = await guest.EventAsync(new EventRequest { Action = EventRequest.CommunityStart, StepsDone = [0] });
			Check(!ctTooSoon.Ok && ctTooSoon.Error!.Contains("Line up"), $"Start stays locked until every step is met ({ctTooSoon.Error})");
			guest.LiveHz = 20;
			using var ctHold = new CancellationTokenSource();
			var ctAtStart = Task.Run(async () =>
			{
				while (!ctHold.IsCancellationRequested)
				{
					guest.Offer(new PositionUpdate { Uuid = guest.Uuid, TUtcMicros = ProtocolTime.ToMicros(DateTime.UtcNow), Set = CoordinateSet.Local, X = startSpot.X, Y = startSpot.Y, Z = startSpot.Z, Container = "Stanton2b Daymar", Clock = ClockQuality.Synchronised });
					try { await Task.Delay(100, ctHold.Token); } catch (OperationCanceledException) { }
				}
			});
			await guest.EventAsync(new EventRequest { Action = EventRequest.CommunitySteps, StepsDone = [0] });
			await Eventually(() => guest.EventDesk?.MyCommunityRun is { Phase: CommunityRunPhases.Steps } run && run.StepsMet.All(m => m) ? "y" : null, "both steps show as met (the spot by position, the box by the racer's word)");
			var ctStart = await guest.EventAsync(new EventRequest { Action = EventRequest.CommunityStart, StepsDone = [0] });
			Check(ctStart.Ok, $"Start begins the countdown ({ctStart.Detail ?? ctStart.Error})");
			await Eventually(() => guest.EventDesk?.MyCommunityRun is { Phase: CommunityRunPhases.Running } ? "y" : null, "the clock starts on go", 10);
			ctHold.Cancel();
			await ctAtStart;
			for (var i = 0; i <= 30; i++)
			{
				var v = Vec(gate.CentreKm, gate.Normal, -0.3 + 0.6 * i / 30);
				guest.Offer(new PositionUpdate { Uuid = guest.Uuid, TUtcMicros = ProtocolTime.ToMicros(DateTime.UtcNow), Set = CoordinateSet.Local, X = v.X, Y = v.Y, Z = v.Z, Container = "Stanton2b Daymar", Clock = ClockQuality.Synchronised });
				await Task.Delay(50);
			}
			var ctDone = await Eventually(() => guest.EventDesk?.MyCommunityRun is { Phase: CommunityRunPhases.Finished } run ? run : null, "the server times the run to the finish", 10);
			Check(ctDone.TimeMs is > 0 and < 10_000 && ctDone.TrackRecord && ctDone.PersonalBest, $"a verified time and a new track record ({CommunityRules.Clock(ctDone.TimeMs ?? 0)})");
			var ctBoard = await Eventually(() => lead.EventDesk?.Community.FirstOrDefault(t => t.Settings.TrackId == ctTrack.Id) is { Board.Count: 1 } t ? t : null, "the time is on the leaderboard");
			Check(ctBoard.Board[0].Uuid == guest.Uuid && ctBoard.Board[0].Verified && ctBoard.Runs == 1, "the racer leads the board, verified");
			await Eventually(() => guest.EventDesk?.CommunityAlerts.FirstOrDefault(a => a.TrackId == ctTrack.Id), "the racer who turned on alerts hears of the new record");
			var ctApi = await http.GetStringAsync("api/community/tracks");
			Check(ctApi.Contains("Community Sprint") && ctApi.Contains(CommunityRules.Clock(ctDone.TimeMs!.Value)), "the website's leaderboard lists the track and its top time");
			var ctOne = await http.GetAsync($"api/community/tracks/{ctTrack.Id}");
			Check(ctOne.IsSuccessStatusCode && (await http.GetAsync($"api/community/tracks/{Guid.NewGuid()}")).StatusCode == System.Net.HttpStatusCode.NotFound, "one track's board, and none for an unknown track");
			var ctStop = await guest.EventAsync(new EventRequest { Action = EventRequest.CommunityStop });
			Check(ctStop.Ok && (await Eventually(() => guest.EventDesk is { MyCommunityRun: null } ? "y" : null, "the run is put away")) == "y", "the racer puts the finished run away");
		}
		var rcNotTheirs = await guest.UnshareMapAsync(rcTrack.Id, MapUpload.RaceControlLibrary);
		Check(!rcNotTheirs.Done, "a racer can't take a track out");
		var rcGone = await lead.UnshareMapAsync(rcTrack.Id, MapUpload.RaceControlLibrary);
		Check(rcGone.Done, $"staff take it out again ({rcGone.Error})");
		await Eventually(() => guest.Membership?.Maps.All(m => m.Id != rcTrack.Id) == true ? "y" : null, "and it leaves every racer's list");
	}

	// Settings ▸ Support: a racer asks for help; moderators see it (and are pinged), and mark it handled.
	var supShort = await guest.EventAsync(new EventRequest { Action = EventRequest.Support, Status = "Timing or results", Note = "help" });
	Check(!supShort.Ok, $"a support request needs a few words ({supShort.Error})");
	var supSent = await guest.EventAsync(new EventRequest { Action = EventRequest.Support, Status = "Timing or results", Note = "My split at CP2 looks 10 s too long @everyone" });
	Check(supSent.Ok, $"a racer sends a support request ({supSent.Detail ?? supSent.Error})");
	var supSeen = await Eventually(() => lead.EventDesk?.Support.FirstOrDefault(t => t.Uuid == guest.Uuid), "the moderator sees the request on their desk");
	Check(supSeen.Topic == "Timing or results" && supSeen.RsiHandle == $"Guest_{suffix}" && supSeen.Open, "with who sent it and the topic");
	await Eventually(() => guest.EventDesk?.MySupport.FirstOrDefault(t => t.Id == supSeen.Id && t.Open), "the racer sees their own open request");
	var supNotStaff = await guest.EventAsync(new EventRequest { Action = EventRequest.SupportClose, TicketId = supSeen.Id });
	Check(!supNotStaff.Ok, "a racer can't mark requests handled");
	var supClosed = await lead.EventAsync(new EventRequest { Action = EventRequest.SupportClose, TicketId = supSeen.Id });
	Check(supClosed.Ok, $"the moderator marks it handled ({supClosed.Detail ?? supClosed.Error})");
	await Eventually(() => guest.EventDesk?.MySupport.FirstOrDefault(t => t.Id == supSeen.Id && !t.Open && t.ClosedBy != null), "the racer sees it handled, and by whom");
	await Eventually(() => lead.EventDesk?.Support.All(t => t.Id != supSeen.Id) == true ? "y" : null, "it leaves the moderator's open list");
	var deskNoName = await guest.EventAsync(new EventRequest { Action = EventRequest.Claim, Key = deskKey });
	Check(!deskNoName.Ok, $"someone else's key needs their name too ({deskNoName.Error})");
	var deskAgain = await guest.EventAsync(new EventRequest { Action = EventRequest.Claim, Key = deskKey, Name = lead.EventDesk!.Name.ToUpperInvariant() });
	Check(deskAgain.Ok && deskAgain.Pairing?.StartsWith(lead.Uuid + ":") == true && guest.EventDesk?.IsCoordinator != true,
		$"a key that is already someone's signs the other PC in as them - it doesn't make a second coordinator ({deskAgain.Detail ?? deskAgain.Error})");
	Check(RacerCredential.TryParsePairingString(deskAgain.Pairing!, out var secondPc, out _), "that PC gets its own login for the same account");
	Check(secondPc.Uuid == lead.Uuid && secondPc.Key.Length > 20, "the other PC's login is for the same account (one PC online at a time)");
	var deskByHttp = await http.PostAsJsonAsync("api/coordinator/claim", new EventJoinRequest { Key = deskKey, Name = lead.EventDesk!.Name });
	var deskByHttpAnswer = await deskByHttp.Content.ReadFromJsonAsync<EventJoinAnswer>(PartyJson.Options);
	Check(deskByHttpAnswer is { Ok: true } && deskByHttpAnswer.Pairing!.StartsWith(lead.Uuid + ":"), "a fresh install with no login signs in as the same person with their key (no duplicate)");

	// The course: lined up 500 m before Daymar's Eager Flats gate, a checkpoint at the gate, the finish 500 m past it.
	CoursePoint DeskAt(double km, string role, string name) { var v = Vec(gate.CentreKm, gate.Normal, km); return new CoursePoint { Name = name, Role = role, X = v.X, Y = v.Y, Z = v.Z }; }
	var deskCourse = new EventCourse
	{
		Container = "OOC_Stanton_2b_Daymar", ContainerId = 2, Location = "Persistent Universe", RangeKm = 320, GateWidthM = 150, GateHeightM = 200, RouteName = "e2e",
		Points = [DeskAt(-0.5, CoursePointRoles.Start, "Line"), DeskAt(0, CoursePointRoles.Checkpoint, "Flats"), DeskAt(0.5, CoursePointRoles.Finish, "Beyond")]
	};
	var deskSaved = await lead.EventAsync(new EventRequest
	{
		Action = EventRequest.Save, Name = "Flats Sprint " + suffix, Format = EventFormats.Staggered, GapSeconds = 5, CountdownSeconds = 5,
		Names = [$"Guest_{suffix}", "Wren Vale"], Course = deskCourse
	});
	Check(deskSaved.Ok && deskSaved.EventId != null, $"the coordinator makes an event from a course and two names ({deskSaved.Error ?? "ok"})");
	var deskEvent = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskSaved.EventId), "the event on the desk");
	Check(deskEvent.Key.StartsWith("EV-") && deskEvent.Phase == EventPhases.Setup && deskEvent.Entrants.Count == 2 && deskEvent.Entrants.All(e => !e.Linked) && deskEvent.TrackName == "Flats Sprint " + suffix,
		$"the desk shows the key {deskEvent.Key}, the setup phase, two unlinked drivers and the course's track");
	await Eventually(() => lead.Membership?.Maps.FirstOrDefault(m => m.Name == "Flats Sprint " + suffix), "the course's track offered to racers");

	// v2.0: a new event needs Uplink v2.0; an older app (v1.x sends no version, or says 1.5.6) can't enter.
	var deskOldApp = await guest.EventAsync(new EventRequest { Action = EventRequest.Link, Key = deskEvent.Key, Name = $"guest_{suffix}", AppVersion = "1.5.6" });
	Check(!deskOldApp.Ok && deskOldApp.Error?.Contains("needs Interstellar Uplink v2.0.0 or newer - you have v1.5.6") == true,
		$"v2.0: an Uplink older than the event's minimum can't enter, and is told to update ({deskOldApp.Error})");
	var deskWrongName = await guest.EventAsync(new EventRequest { Action = EventRequest.Link, Key = deskEvent.Key, Name = "Somebody Else" });
	Check(!deskWrongName.Ok, $"a name not on the list does not link ({deskWrongName.Error})");
	var deskLinked = await guest.EventAsync(new EventRequest { Action = EventRequest.Link, Key = deskEvent.Key.ToLowerInvariant(), Name = $"guest_{suffix}" });
	Check(deskLinked.Ok, $"a driver links with the key and their name ({deskLinked.Detail ?? deskLinked.Error})");
	await Eventually(() => guest.EventDesk?.Linked.FirstOrDefault(l => l.EventId == deskEvent.Id), "the driver sees the event they are linked to");
	var deskTaken = await lead.EventAsync(new EventRequest { Action = EventRequest.Link, Key = deskEvent.Key, Name = $"Guest_{suffix}" });
	Check(!deskTaken.Ok, $"a name already linked cannot be taken by someone else ({deskTaken.Error})");

	var deskJoinResponse = await http.PostAsJsonAsync("api/event/join", new EventJoinRequest { Key = deskEvent.Key, Name = "wren vale", AppVersion = "dev" });
	var deskJoin = await deskJoinResponse.Content.ReadFromJsonAsync<EventJoinAnswer>(PartyJson.Options);
	Check(deskJoin is { Ok: true, Pairing: not null }, $"a driver with no account links with the key and their name ({deskJoin?.Error ?? deskJoin?.Detail})");
	Check(RacerCredential.TryParsePairingString(deskJoin!.Pairing, out var deskWrenCred, out _), "their pairing string parses");
	await using var deskWren = Connect(deskWrenCred, "WrenVale");
	deskWren.Start();
	await Eventually(() => deskWren.EventDesk?.Linked.FirstOrDefault(l => l.Name == "Wren Vale"), "the no-account driver sees their event");
	await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { } e && e.LinkedCount == 2 && e.Entrants.All(x => x.Online) ? e : null, "both drivers linked and online on the board");
	Check(true, "the coordinator's board shows both drivers linked and online");

	var deskReady = await lead.EventAsync(new EventRequest { Action = EventRequest.RequestReady, EventId = deskEvent.Id });
	Check(deskReady.Ok, $"the coordinator sends the ready check ({deskReady.Detail ?? deskReady.Error})");
	await Eventually(() => guest.Membership?.EventMatch == deskEvent.Name && deskWren.Membership?.EventMatch == deskEvent.Name && guest.Race?.Phase == RacePhase.Preparing && deskWren.Race?.Phase == RacePhase.Preparing ? "y" : null, "drivers' apps switch to the event");
	Check(true, "both drivers' apps switch to the event and ask them to confirm ready");
	await guest.ConfirmReadyAsync(true);
	await deskWren.ConfirmReadyAsync(true);
	await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { ReadyCount: 2, Phase: EventPhases.ReadyCheck } e ? e : null, "the board shows both ready");
	Check(true, "the coordinator's board shows both drivers ready");

	var deskStart = await lead.EventAsync(new EventRequest { Action = EventRequest.Start, EventId = deskEvent.Id });
	Check(deskStart.Ok, $"Start race ({deskStart.Detail ?? deskStart.Error})");
	var deskNext = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { Phase: EventPhases.Started } e && e.Entrants.Any(x => x.Next) ? e : null, "the board shows who starts next");
	Check(deskNext.Entrants[0].StartUtc != null && deskNext.Entrants[1].StartUtc is { } second && Math.Abs((second - deskNext.Entrants[0].StartUtc!.Value).TotalSeconds - 5) < 0.01,
		"staggered: each driver's start time on the board, one gap apart");
	await Eventually(() => guest.Race is { Phase: RacePhase.Running } ? "y" : null, "the first driver starts", 15);

	async Task DeskFly(RacerLink racer)
	{
		for (var i = 0; i <= 50; i++)
		{
			var v = Vec(gate.CentreKm, gate.Normal, -0.2 + 1.0 * i / 50);
			racer.Offer(new PositionUpdate { Uuid = racer.Uuid, TUtcMicros = ProtocolTime.ToMicros(DateTime.UtcNow), Set = CoordinateSet.Local, X = v.X, Y = v.Y, Z = v.Z, Container = "Stanton2b Daymar", Clock = ClockQuality.Synchronised });
			await Task.Delay(40);
		}
	}
	guest.LiveHz = 20;
	deskWren.LiveHz = 20;
	// Race control: hold the starts, then a red flag, then continue.
	// A driver's own status report: logged with the race time and place, shown on the board (no ruling).
	await Eventually(() => guest.Race is { Phase: RacePhase.Running } ? "y" : null, "the first driver is racing");
	var report = await guest.EventAsync(new EventRequest { Action = EventRequest.Report, EventId = deskEvent.Id, Status = RacerStatuses.Repair, Note = "front wheel" });
	Check(report.Ok, $"Report status: a racing driver reports repairing ({report.Detail ?? report.Error})");
	var reportBoard = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { } e
		&& e.Entrants.First(x => x.Name == $"Guest_{suffix}") is { Report: RacerStatuses.Repair, ReportUtc: not null, State: "Racing" } ? e : null, "the report shows on the board");
	Check(reportBoard.Log.Any(l => l.Kind == "report" && l.Text.Contains("Mechanical") && l.Text.Contains("front wheel")), "the report is in the event log with the note; the driver is still racing");
	var badReport = await deskWren.EventAsync(new EventRequest { Action = EventRequest.Report, EventId = deskEvent.Id, Status = "teleported" });
	Check(!badReport.Ok, $"an unknown status is refused ({badReport.Error})");
	var deskHold = await lead.EventAsync(new EventRequest { Action = EventRequest.Pause, EventId = deskEvent.Id, Mode = PauseModes.Hold });
	Check(deskHold.Ok, $"Pause ▸ hold: no more starts ({deskHold.Detail ?? deskHold.Error})");
	await Eventually(() => deskWren.Run is { Pause: PauseModes.Hold } && guest.Race is { Phase: RacePhase.Running } ? "y" : null, "the waiting driver is held, the first keeps racing");
	Check(true, "on hold: the driver still to start is told HOLD; the driver racing carries on");
	var deskFreeze = await lead.EventAsync(new EventRequest { Action = EventRequest.Pause, EventId = deskEvent.Id, Mode = PauseModes.Freeze });
	Check(deskFreeze.Ok, $"Pause ▸ freeze: a red flag stops the running clock ({deskFreeze.Detail ?? deskFreeze.Error})");
	await Eventually(() => guest.Run is { Pause: PauseModes.Freeze, FrozenUtc: not null } ? "y" : null, "the racing driver is told RED FLAG");
	var deskEndEarly = await lead.EventAsync(new EventRequest { Action = EventRequest.Finish, EventId = deskEvent.Id });
	Check(!deskEndEarly.Ok, $"End Event is locked until the event is stopped ({deskEndEarly.Error})");
	await DeskFly(guest); // driving on under the red flag
	var frozenBoard = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { Paused: PauseModes.Freeze } e
		&& e.Entrants.First(x => x.Name == $"Guest_{suffix}") is { Gates: 0, MovedM: > 50 } ? e : null, "no gates under the red flag; the board shows how far they moved");
	Check(guest.Run?.MovingUtc != null && frozenBoard.Log.Any(l => l.Kind == "moving"), "a driver moving under the red flag is warned, and it is logged");
	var frozenMs = frozenBoard.Entrants.First(x => x.Name == $"Guest_{suffix}").ElapsedMs;
	await Task.Delay(1500);
	var stillFrozen = lead.EventDesk!.Events.First(e => e.Id == deskEvent.Id).Entrants.First(x => x.Name == $"Guest_{suffix}").ElapsedMs;
	Check(frozenMs != null && stillFrozen == frozenMs, $"the frozen clock does not move ({frozenMs} ms, then {stillFrozen} ms)");
	var deskResume = await lead.EventAsync(new EventRequest { Action = EventRequest.Resume, EventId = deskEvent.Id });
	Check(deskResume.Ok, $"Continue: 10 s countdown, then clocks run and starts carry on ({deskResume.Detail ?? deskResume.Error})");
	await Eventually(() => guest.Run is { ResumeUtc: not null } ? "y" : null, "the driver gets the resume countdown");
	await Eventually(() => guest.Run is { Pause: null, FrozenUtc: null } ? "y" : null, "the red flag lifts", 20);
	Check(true, "after the countdown the red flag lifts on the driver's panel");
	await DeskFly(guest);
	await Eventually(() => deskWren.Race is { Phase: RacePhase.Running } ? "y" : null, "the held driver starts after the hold", 25);
	await DeskFly(deskWren);
	var deskStopped = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { Phase: EventPhases.Stopped } e ? e : null, "the event stops by itself after the last driver", 20);
	var guestRow = deskStopped.Entrants.First(x => x.Name == $"Guest_{suffix}");
	Check(guestRow.State == "Finished" && guestRow.ElapsedMs is { } gms && gms < 60_000, $"the frozen time is not counted in the driver's time ({guestRow.ElapsedMs} ms)");
	Check(deskStopped.PenaltyTypes.Select(t => t.Seconds).SequenceEqual(new[] { 5, 30, 60 }), "the event has its penalty types (5, 30, 60 s by default)");
	var deskPen = await lead.EventAsync(new EventRequest { Action = EventRequest.PenaltyCount, EventId = deskEvent.Id, Name = $"Guest_{suffix}", Index = 1, Count = 2 });
	Check(deskPen.Ok, $"two of the 30 s penalty ({deskPen.Detail ?? deskPen.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == deskEvent.Id).Entrants.First(x => x.Name == $"Guest_{suffix}") is { PenaltyMs: 60_000 } x && x.PenaltyCounts.SequenceEqual(new[] { 0, 2, 0 }) ? "y" : null, "penalty counts on the board");
	Check(true, "the board shows the counts per type and the penalty time (60 s)");
	await lead.EventAsync(new EventRequest { Action = EventRequest.PenaltyCount, EventId = deskEvent.Id, Name = $"Guest_{suffix}", Index = 1, Count = 0 });
	var checkOne = await lead.EventAsync(new EventRequest { Action = EventRequest.VerifyDriver, EventId = deskEvent.Id, Name = "wren vale" });
	Check(checkOne.Ok && checkOne.Checks is { Count: 1 } one && one[0].Name == "Wren Vale", $"Verify: one driver's run checked against the course ({checkOne.Detail ?? checkOne.Error})");
	var confirmOne = await lead.EventAsync(new EventRequest { Action = EventRequest.Confirm, EventId = deskEvent.Id, Name = "wren vale", On = true });
	Check(confirmOne.Ok, $"then confirmed by the coordinator ({confirmOne.Detail ?? confirmOne.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == deskEvent.Id).Entrants.First(x => x.Name == "Wren Vale") is { Verified: true, VerifiedBy: not null } ? "y" : null, "verified on the board");
	Check(true, "the board shows VERIFIED with who confirmed it");
	var deskEnd = await lead.EventAsync(new EventRequest { Action = EventRequest.Finish, EventId = deskEvent.Id });
	Check(deskEnd.Ok, $"End Event saves the results ({deskEnd.Detail ?? deskEnd.Error})");
	var deskDone = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { Phase: EventPhases.Finished } e ? e : null, "the event is finished", 20);
	Check(deskDone.Entrants.All(e => e.State == "Finished" && e.Gates == 2 && e.Position != null), $"both drivers passed the checkpoint and the finish and are placed ({string.Join(", ", deskDone.Entrants.Select(e => $"{e.Name} {e.State} {e.Gates} gates P{e.Position}"))})");
	var deskResult = await http.GetAsync($"api/events/{deskEvent.Id}/results");
	Check(deskResult.IsSuccessStatusCode, "the result is published like a website event's");

	// Race Control: checkpoint confirmations, the event log, verification, downloads, cameras.
	var guestRun = await Eventually(() => guest.Run is { Passed.Count: 2 } r ? r : null, "the driver's run with both gates");
	Check(guestRun.Passed[0].Name.StartsWith("CP1") && guestRun.Passed[1].Finish && guestRun.ElapsedMs > 0 && guestRun.State == "Finished",
		$"the driver is told each checkpoint the server timed ({string.Join(", ", guestRun.Passed.Select(g => $"{g.Name} {g.SplitMs} ms"))})");
	lock (guestNotices) Check(guestNotices.Any(n => n.StartsWith("CP1/1 ✓ logged")) && guestNotices.Any(n => n.StartsWith("FINISH ✓ logged")), "the HUD gets \"CP1/1 ✓ logged\" and \"FINISH ✓ logged\"");
	var deskLogged = lead.EventDesk!.Events.First(e => e.Id == deskEvent.Id);
	var kinds = deskLogged.Log.Select(l => l.Kind).ToHashSet();
	Check(new[] { "saved", "linked", "ready-check", "ready", "start", "go", "pause", "continue", "resumed", "stop", "verified", "report", "checkpoint", "finish", "result" }.All(kinds.Contains),
		$"the event log has every step ({string.Join(" ", deskLogged.Log.Select(l => l.Kind))})");
	Check(deskLogged.Log.First(l => l.Kind == "start").By == lead.EventDesk.Name && deskLogged.FilesBytes > 0, "the log says who pressed Start race; files are kept on the server");
	Check(deskLogged.StreamKey is { Length: > 10 } && deskLogged.VdoPassword is { Length: > 5 } && deskLogged.Entrants.All(e => e.StreamId != null), "the event has a stream kit: a stream key and a camera id per driver");
	Check(guest.EventDesk?.Linked.First(l => l.EventId == deskEvent.Id).PushUrl?.StartsWith("https://vdo.ninja/?push=") == true, "each driver gets their own 'send my game feed' link");
	var cams = await http.GetAsync($"api/broadcast/{deskEvent.Id}/cams?key={deskLogged.StreamKey}");
	var camsBody = cams.IsSuccessStatusCode ? await cams.Content.ReadFromJsonAsync<JsonElement>() : default;
	Check(cams.IsSuccessStatusCode && camsBody.GetProperty("drivers").GetArrayLength() == 2 && camsBody.GetProperty("drivers")[0].GetProperty("view").GetString()!.StartsWith("https://vdo.ninja/?view="),
		"the cam overlay gets each driver's camera link with the stream key");
	Check((await http.GetAsync($"api/broadcast/{deskEvent.Id}/cams?key=wrong")).StatusCode == System.Net.HttpStatusCode.NotFound, "without the stream key, no camera links");
	var deskVerify = await lead.EventAsync(new EventRequest { Action = EventRequest.Verify, EventId = deskEvent.Id });
	Check(deskVerify.Ok && deskVerify.Checks is { Count: 2 } vc && vc.All(c => c.Checkpoints.All(cp => cp.Logged && cp.ClosestM < 50) && c.Samples > 10),
		$"each driver's trail is checked against the course ({string.Join("; ", deskVerify.Checks?.Select(c => $"{c.Name} {c.Verdict} {c.Samples} samples {string.Join(" ", c.Notes)}") ?? [])})");
	var deskPing = await lead.EventAsync(new EventRequest { Action = EventRequest.Ping });
	Check(deskPing.Ok && deskPing.ServerUtc is { } pingAt && Math.Abs((pingAt - DateTime.UtcNow).TotalSeconds) < 5, "ping: the server answers with its clock");
	var deskDownload = await lead.EventAsync(new EventRequest { Action = EventRequest.Download, EventId = deskEvent.Id });
	var zipResponse = await http.GetAsync($"api/event-files/{deskDownload.Key}");
	var zipNames = new List<string>();
	if (zipResponse.IsSuccessStatusCode)
	{
		using var zip = new System.IO.Compression.ZipArchive(await zipResponse.Content.ReadAsStreamAsync());
		zipNames = zip.Entries.Select(e => e.FullName).ToList();
	}
	Check(new[] { "event.json", "verification.json", "drivers.csv", "results.json", "log.jsonl" }.All(zipNames.Contains) && zipNames.Count(n => n.StartsWith("trails/")) == 2,
		$"the event's files download as one zip ({string.Join(", ", zipNames)})");
	Check((await http.GetAsync($"api/event-files/{deskDownload.Key}")).StatusCode == System.Net.HttpStatusCode.NotFound, "a download link works once");

	// Transponder event: no positions, marshals mark the stations, the driver's Co-Driver reports r_DisplayInfo.
	var tpSaved = await lead.EventAsync(new EventRequest
	{
		Action = EventRequest.Save, Name = "Night Nav " + suffix, Format = EventFormats.Together, CountdownSeconds = 5,
		Names = [$"Guest_{suffix}"], Course = deskCourse, EventMode = EventModes.Transponder
	});
	Check(tpSaved.Ok, $"a transponder event is made ({tpSaved.Error ?? "ok"})");
	var tpEvent = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == tpSaved.EventId && e.Mode == EventModes.Transponder), "the transponder event on the desk");
	var tpLink = await guest.EventAsync(new EventRequest { Action = EventRequest.Link, Key = tpEvent.Key, Name = $"Guest_{suffix}" });
	Check(tpLink.Ok, $"the driver links ({tpLink.Detail ?? tpLink.Error})");
	await Eventually(() => guest.EventDesk?.Linked.FirstOrDefault(l => l.EventId == tpEvent.Id && l.Mode == EventModes.Transponder), "the driver sees it is a transponder event");
	Check(tpEvent.RallyCards, "Rally Cards are allowed by default");
	var deckSet = await guest.EventAsync(new EventRequest { Action = EventRequest.Deck, EventId = tpEvent.Id, Name = "Night Nav notes" });
	Check(deckSet.Ok, $"the driver names their Rally Cards deck ({deckSet.Detail ?? deckSet.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id).Entrants[0] is { DeckName: "Night Nav notes" } ? "y" : null, "deck name on the board");
	Check(true, "race control sees the deck's name (never its cards)");
	await lead.EventAsync(new EventRequest { Action = EventRequest.RequestReady, EventId = tpEvent.Id });
	await Eventually(() => guest.Membership?.EventMatch == tpEvent.Name && guest.Race?.Phase == RacePhase.Preparing ? "y" : null, "the driver's app switches to the transponder event");
	await guest.ConfirmReadyAsync(true);
	await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == tpEvent.Id) is { ReadyCount: 1 } ? "y" : null, "ready");
	var deckLocked = await guest.EventAsync(new EventRequest { Action = EventRequest.Deck, EventId = tpEvent.Id, Name = "Another deck" });
	Check(!deckLocked.Ok, $"the deck locks once the driver is ready ({deckLocked.Error})");
	var tpStart = await lead.EventAsync(new EventRequest { Action = EventRequest.Start, EventId = tpEvent.Id });
	Check(tpStart.Ok, $"Start ({tpStart.Detail ?? tpStart.Error})");
	await Eventually(() => guest.Race is { Phase: RacePhase.Running } && guest.Run is { Transponder: true, State: "Racing" } ? "y" : null, "the driver is racing; their run says transponder", 15);
	Check(true, "the driver's run is marked transponder (the race panel shows only the clock)");
	await DeskFly(guest); // positions offered anyway are ignored: no gates
	var tpBoard = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == tpEvent.Id) is { Stations.Count: 2 } e ? e : null, "stations on the board");
	Check(tpBoard.Entrants[0].Gates == 0 && tpBoard.Stations[1] == "Finish", $"positions are ignored in a transponder event; stations: {string.Join(", ", tpBoard.Stations)}");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id).Entrants[0] is { Light: WatchLights.Grey } ? "y" : null, "grey light while the driver's Co-Driver hasn't checked in");
	Check(true, "light: GREY (no signal) until the driver's Co-Driver checks in");
	await guest.EventAsync(new EventRequest { Action = EventRequest.Watch, EventId = tpEvent.Id, On = false, Watching = true });
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id).Entrants[0] is { Light: WatchLights.Green } ? "y" : null, "green light");
	Check(true, "light: GREEN once the check runs with no r_DisplayInfo");
	var tpWatch = await guest.EventAsync(new EventRequest { Action = EventRequest.Watch, EventId = tpEvent.Id, On = true, Watching = true });
	Check(tpWatch.Ok, "the driver's Co-Driver reports r_DisplayInfo on screen");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id) is { } e && e.Entrants[0].Light == WatchLights.Yellow && e.Log.Any(l => l.Kind == "light" && l.Text.StartsWith("YELLOW")) ? "y" : null, "yellow light");
	Check(true, "light: YELLOW on the board, and logged");
	await Task.Delay(1300);
	await guest.EventAsync(new EventRequest { Action = EventRequest.Watch, EventId = tpEvent.Id, On = false, Watching = true });
	var tpLight = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id) is { } e && e.Entrants[0].Light == WatchLights.Green ? e : null, "back to green");
	Check(tpLight.Entrants[0].YellowMs >= 1000 && tpLight.Entrants[0].GreyMs > 0 && tpLight.Log.Any(l => l.Kind == "light" && l.Text.StartsWith("YELLOW for 0:01")),
		$"the yellow is logged with how long it lasted (yellow {tpLight.Entrants[0].YellowMs} ms, grey {tpLight.Entrants[0].GreyMs} ms in all)");
	// Race control's feed check moves the same light (for drivers without Co-Driver; here on a Co-Driver driver for the test).
	var feedByRacer = await guest.EventAsync(new EventRequest { Action = EventRequest.FeedLight, EventId = tpEvent.Id, Name = $"Guest_{suffix}", On = true, Watching = true });
	Check(!feedByRacer.Ok, "a driver can't set a feed-check light");
	var feedYellow = await lead.EventAsync(new EventRequest { Action = EventRequest.FeedLight, EventId = tpEvent.Id, Name = $"Guest_{suffix}", On = true, Watching = true });
	Check(feedYellow.Ok, $"race control's feed check reports r_DisplayInfo on the driver's feed ({feedYellow.Detail ?? feedYellow.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id) is { } e && e.Entrants[0] is { Light: WatchLights.Yellow, LightSource: "feed" } && e.Log.Any(l => l.Kind == "light" && l.Text.Contains("VDO.Ninja feed")) ? "y" : null, "feed yellow");
	Check(true, "the feed check turns the light yellow, and the log says it came from the feed");
	await lead.EventAsync(new EventRequest { Action = EventRequest.FeedLight, EventId = tpEvent.Id, Name = $"Guest_{suffix}", On = false, Watching = true });
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id).Entrants[0] is { Light: WatchLights.Green } ? "y" : null, "feed green");
	Check(true, "and back to green when it clears");
	var tpByRacer = await guest.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = tpEvent.Id, Name = $"Guest_{suffix}", Index = 1 });
	Check(!tpByRacer.Ok, $"a driver cannot mark themselves ({tpByRacer.Error})");
	var tpFinishFirst = await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = tpEvent.Id, Name = $"Guest_{suffix}", Index = 1, On = true });
	Check(tpFinishFirst.Ok, $"the finish marshal marks the driver ({tpFinishFirst.Detail ?? tpFinishFirst.Error})");
	var tpAfterFinish = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id).Entrants[0] is { State: "Finished" } x ? x : null, "finished by the mark");
	Check(tpAfterFinish.Marked.SequenceEqual(new[] { 1 }) && tpAfterFinish.MarkedBy[0] == lead.EventDesk!.Name, "the board shows the finish marked and by whom; CP1 not marked");
	var tpUndo = await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = tpEvent.Id, Name = $"Guest_{suffix}", Index = 1, On = false });
	Check(tpUndo.Ok, "a mark can be taken back");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id).Entrants[0] is { State: "Racing" } ? "y" : null, "back on the course after the undo");
	await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = tpEvent.Id, Name = $"Guest_{suffix}", Index = 0 });
	await Task.Delay(300);
	await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = tpEvent.Id, Name = $"Guest_{suffix}", Index = 1 });
	var tpDone = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id) is { Phase: EventPhases.Stopped } e && e.Entrants[0] is { State: "Finished", Gates: 2 } ? e : null, "the transponder event is stopped with both marks", 20);
	var tpRow = tpDone.Entrants[0];
	Check(tpRow.State == "Finished" && tpRow.Gates == 2 && tpRow.ElapsedMs > 0, $"CP1 and the finish marked; the time is the finish mark ({tpRow.ElapsedMs} ms)");
	var tpRun = await Eventually(() => guest.Run is { Transponder: true, Passed.Count: 2 } r ? r : null, "the driver's run has both marks");
	Check(tpRun.Passed[1].Finish, "the driver's clock stops at the finish mark");
	var tpEnd = await lead.EventAsync(new EventRequest { Action = EventRequest.Finish, EventId = tpEvent.Id });
	Check(tpEnd.Ok, $"End Event saves the transponder results ({tpEnd.Detail ?? tpEnd.Error})");
	var tpClosed = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == tpEvent.Id) is { } e && e.Entrants[0].Light == null && e.Log.Any(l => l.Kind == "light" && l.Text.StartsWith("Check over")) ? e : null, "the check closes at the end");
	Check(tpClosed.Entrants[0].YellowMs >= 1000, "the check closes when the event stops, with the totals kept and logged");

	// Heats, a clock that starts at CP1, and runs the driver ends with their own Finish button.
	var htSaved = await lead.EventAsync(new EventRequest
	{
		Action = EventRequest.Save, Name = "Heat Trial " + suffix, Format = EventFormats.Heats, GapSeconds = 6, CountdownSeconds = 5,
		Names = [$"Guest_{suffix}", "Wren Vale"], HeatOf = [1, 2], Course = deskCourse, ClockStartGate = 0, FinishBy = EventClock.EndRacer
	});
	Check(htSaved.Ok, $"a heats event is made: two heats, clock from CP1, the driver ends their run ({htSaved.Error ?? "ok"})");
	var htEvent = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == htSaved.EventId), "the heats event on the desk");
	Check(htEvent.Format == EventFormats.Heats && htEvent.ClockStartGate == 0 && htEvent.FinishBy == EventClock.EndRacer && htEvent.Entrants.Select(x => x.Heat).SequenceEqual(new[] { 1, 2 }),
		$"the desk shows heats, the clock start and how runs end ({htEvent.Format}, {string.Join(",", htEvent.Entrants.Select(x => x.Heat))})");
	await guest.EventAsync(new EventRequest { Action = EventRequest.Link, Key = htEvent.Key, Name = $"Guest_{suffix}" });
	await deskWren.EventAsync(new EventRequest { Action = EventRequest.Link, Key = htEvent.Key, Name = "Wren Vale" });
	var htLinked = await Eventually(() => deskWren.EventDesk?.Linked.FirstOrDefault(l => l.EventId == htEvent.Id && l.Heat == 2), "the second driver sees they're in heat 2");
	Check(htLinked.HeatCount == 2 && htLinked.ClockStartsAt != null && htLinked.FinishBy == EventClock.EndRacer, $"drivers see their heat, where the clock starts and how runs end ({htLinked.ClockStartsAt})");
	// Moving a driver to another heat updates their app live, same key.
	await lead.EventAsync(new EventRequest { Action = EventRequest.Save, EventId = htEvent.Id, Name = "Heat Trial " + suffix, Names = [$"Guest_{suffix}", "Wren Vale"], HeatOf = [1, 1] });
	await Eventually(() => deskWren.EventDesk?.Linked.FirstOrDefault(l => l.EventId == htEvent.Id && l.Heat == 1), "the change reaches the driver");
	await lead.EventAsync(new EventRequest { Action = EventRequest.Save, EventId = htEvent.Id, Name = "Heat Trial " + suffix, Names = [$"Guest_{suffix}", "Wren Vale"], HeatOf = [1, 2] });
	await Eventually(() => deskWren.EventDesk?.Linked.FirstOrDefault(l => l.EventId == htEvent.Id && l.Heat == 2), "and back to heat 2");
	Check(true, "a heat change while set up reaches the driver's app without a reload");
	await lead.EventAsync(new EventRequest { Action = EventRequest.RequestReady, EventId = htEvent.Id });
	await Eventually(() => guest.Membership?.EventMatch?.StartsWith("Heat Trial") == true && deskWren.Race?.Phase == RacePhase.Preparing && guest.Race?.Phase == RacePhase.Preparing ? "y" : null, "both drivers' apps switch to the heats event");
	await guest.ConfirmReadyAsync(true);
	await deskWren.ConfirmReadyAsync(true);
	await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == htEvent.Id) is { ReadyCount: 2 } ? "y" : null, "both ready");
	var htStart = await lead.EventAsync(new EventRequest { Action = EventRequest.Start, EventId = htEvent.Id });
	Check(htStart.Ok, $"Start: heat 1, then heat 2 a gap later ({htStart.Detail ?? htStart.Error})");
	var htBoard = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == htEvent.Id) is { Phase: EventPhases.Started } e && e.Entrants.All(x => x.StartUtc != null) ? e : null, "start times on the board");
	Check(Math.Abs((htBoard.Entrants[1].StartUtc!.Value - htBoard.Entrants[0].StartUtc!.Value).TotalSeconds - 6) < 0.01, "heat 2 starts one gap after heat 1");
	await Eventually(() => guest.Race is { Phase: RacePhase.Running } ? "y" : null, "heat 1 starts", 15);
	var waiting = await Eventually(() => guest.Run is { State: "Racing", ClockStartsAt: not null } r ? r : null, "the driver's run before CP1");
	Check(waiting.ClockStartUtc == null, "the clock doesn't run until they pass CP1");
	await Task.Delay(1500);
	await DeskFly(guest);
	var htAfterFly = await Eventually(() => guest.Run is { ClockStartUtc: not null, Passed.Count: >= 1 } r ? r : null, "the clock starts at CP1");
	Check(htAfterFly.State == "Racing" && htAfterFly.ClockStartUtc > htAfterFly.StartUtc, "passing the finish gate doesn't end the run - the driver ends it; the clock started at CP1, after GO");
	var staffNo = await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = htEvent.Id, Name = $"Guest_{suffix}", Index = 1 });
	Check(!staffNo.Ok, $"race control can't end a run the driver ends ({staffNo.Error})");
	var finishMe = await guest.EventAsync(new EventRequest { Action = EventRequest.FinishMe, EventId = htEvent.Id });
	Check(finishMe.Ok, $"the driver presses Finish ({finishMe.Detail ?? finishMe.Error})");
	var htGuest = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == htEvent.Id).Entrants[0] is { State: "Finished", ElapsedMs: { } } x ? x : null, "finished by the driver");
	var sinceGo = (long)(DateTime.UtcNow - htBoard.Entrants[0].StartUtc!.Value).TotalMilliseconds;
	Check(htGuest.ElapsedMs < sinceGo - 1000, $"their time runs from CP1, not GO ({htGuest.ElapsedMs} ms; {sinceGo} ms since GO)");
	await Eventually(() => deskWren.Race is { Phase: RacePhase.Running } ? "y" : null, "heat 2 starts", 20);
	await DeskFly(deskWren);
	await deskWren.EventAsync(new EventRequest { Action = EventRequest.FinishMe, EventId = htEvent.Id });
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == htEvent.Id) is { Phase: EventPhases.Stopped } ? "y" : null, "the heats event stops after the last run", 20);
	Check(true, "the event stops by itself after the last driver finishes");
	var badVideo = await guest.EventAsync(new EventRequest { Action = EventRequest.VideoLink, EventId = htEvent.Id, Note = "not a link" });
	Check(!badVideo.Ok, "a video link must be an https link");
	var video = await guest.EventAsync(new EventRequest { Action = EventRequest.VideoLink, EventId = htEvent.Id, Note = "https://youtu.be/abc123" });
	Check(video.Ok, $"the driver sends a video of their run ({video.Detail ?? video.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == htEvent.Id) is { } e && e.Entrants[0].VideoUrl == "https://youtu.be/abc123" && e.Log.Any(l => l.Kind == "video") ? "y" : null, "race control sees the video link");
	Check(true, "race control sees the link on the driver's line, and it's in the log");
	await lead.EventAsync(new EventRequest { Action = EventRequest.Finish, EventId = htEvent.Id });

	// Teams: made and qJoined with a key; the captain enters the team; one clock; any member readies; "I'm driving" swaps who times it.
	var qCapCred = await Register($"Cap_{suffix}");
	var qMateCred = await Register($"Mate_{suffix}");
	await using var qCap = Connect(qCapCred, "CapPC");
	await using var qMate = Connect(qMateCred, "MatePC");
	qCap.Start();
	qMate.Start();
	await Eventually(() => qCap.Membership, "captain connected");
	await Eventually(() => qMate.Membership, "mate connected");
	qCap.LiveHz = 20;
	qMate.LiveHz = 20;
	var qTeamMade = await qCap.EventAsync(new EventRequest { Action = EventRequest.TeamCreate, Name = "Dust Devils " + suffix });
	Check(qTeamMade.Ok && qTeamMade.Key != null, $"Account ▸ Teams: a captain makes a team and gets its invite key ({qTeamMade.Key})");
	var qBadJoin = await qMate.EventAsync(new EventRequest { Action = EventRequest.TeamJoin, Key = "TM-AAAA-AAAA" });
	Check(!qBadJoin.Ok, "a wrong team key is refused");
	var qJoined = await qMate.EventAsync(new EventRequest { Action = EventRequest.TeamJoin, Key = qTeamMade.Key });
	Check(qJoined.Ok, $"a teammate joins with the key ({qJoined.Detail ?? qJoined.Error})");
	var qCapTeams = await Eventually(() => qCap.EventDesk?.Teams.FirstOrDefault(t => t.Members.Count == 2), "the team on the captain's desk");
	Check(qCapTeams.IAmCaptain && qCapTeams.Key != null && qMate.EventDesk?.Teams.FirstOrDefault()?.Key == null, "the captain sees the key; members don't");
	var qTeamRules = new TeamRules { MinMembers = 2, MaxMembers = 3, RolesLocked = true, Classes = ["Ground"], Roles = [new TeamRole { Name = "Driver", Count = 1, MayDrive = true }, new TeamRole { Name = "Navigator", Count = 1, MayDrive = true }] };
	var qTeamEvent = await lead.EventAsync(new EventRequest { Action = EventRequest.Save, Name = "Team Trial " + suffix, Format = EventFormats.Together, CountdownSeconds = 5, Names = [], Course = deskCourse, TeamEvent = true, Rules = qTeamRules });
	Check(qTeamEvent.Ok, $"a team event is made with roles and a class ({qTeamEvent.Error ?? "ok"})");
	var qTeamDesk = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == qTeamEvent.EventId && e.TeamRules != null), "team event on the desk");
	var qLookup = await qCap.EventAsync(new EventRequest { Action = EventRequest.TeamLookup, Key = qTeamDesk.Key });
	Check(qLookup.Ok && qLookup.Rules?.Roles.Count == 2, "the captain looks the event up by its key and sees its roles");
	var qNotCaptain = await qMate.EventAsync(new EventRequest { Action = EventRequest.TeamRegister, Key = qTeamDesk.Key, TeamId = qCapTeams.Id, Seats = [new TeamSeat { Uuid = qMateCred.Uuid, Role = "Driver" }], Class = "Ground" });
	Check(!qNotCaptain.Ok, "only the captain can enter the team");
	var qShortTeam = await qCap.EventAsync(new EventRequest { Action = EventRequest.TeamRegister, Key = qTeamDesk.Key, TeamId = qCapTeams.Id, Seats = [new TeamSeat { Uuid = qCapCred.Uuid, Role = "Driver" }], Class = "Ground" });
	Check(!qShortTeam.Ok, $"a seating that breaks the rules is refused ({qShortTeam.Error})");
	var qEntered = await qCap.EventAsync(new EventRequest { Action = EventRequest.TeamRegister, Key = qTeamDesk.Key, TeamId = qCapTeams.Id, Class = "Ground",
		Seats = [new TeamSeat { Uuid = qCapCred.Uuid, Role = "Driver" }, new TeamSeat { Uuid = qMateCred.Uuid, Role = "Navigator" }] });
	Check(qEntered.Ok, $"the captain enters the team, seating each member in a role ({qEntered.Detail ?? qEntered.Error})");
	var qTeamRow = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id).Entrants.FirstOrDefault(x => x.Team && x.Seats.Count == 2), "the team on the board");
	Check(qTeamRow.Name.StartsWith("Dust Devils") && qTeamRow.DriverName == $"Cap_{suffix}" && qTeamRow.Class == "Ground", "race control sees the team, its members and roles, its driver and class");
	await Eventually(() => qMate.EventDesk?.Linked.FirstOrDefault(l => l.EventId == qTeamDesk.Id && l.TeamName != null && l.MyRole == "Navigator" && l.MayDrive), "the teammate sees the event, their role, and that they may drive");
	Check(true, "every member sees the team event under Race ▸ Event");
	// Entries close: the captain can't change the team after, race control still can (Edit team on the board).
	var qClose = await lead.EventAsync(new EventRequest { Action = EventRequest.Save, EventId = qTeamDesk.Id, Name = qTeamDesk.Name, RegistrationClosesUtc = DateTime.UtcNow.AddMinutes(-1) });
	Check(qClose.Ok, $"the coordinator sets when entries close ({qClose.Error ?? "ok"})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id).RegistrationClosesUtc != null ? "y" : null, "close time on the desk");
	var qLate = await qCap.EventAsync(new EventRequest { Action = EventRequest.TeamRegister, Key = qTeamDesk.Key, TeamId = qCapTeams.Id, Class = "Ground",
		Seats = [new TeamSeat { Uuid = qCapCred.Uuid, Role = "Navigator" }, new TeamSeat { Uuid = qMateCred.Uuid, Role = "Driver" }] });
	Check(!qLate.Ok, $"after entries close the captain can't change the team ({qLate.Error})");
	var qMembersRow = lead.EventDesk!.Events.First(e => e.Id == qTeamDesk.Id).Entrants.First(x => x.Team);
	Check(qMembersRow.TeamMembers.Count == 2, "race control sees everyone in the team, to re-seat them");
	var qBadStaff = await qMate.EventAsync(new EventRequest { Action = EventRequest.TeamStaffSeat, EventId = qTeamDesk.Id, Name = qTeamRow.Name, Class = "Ground",
		Seats = [new TeamSeat { Uuid = qCapCred.Uuid, Role = "Navigator" }, new TeamSeat { Uuid = qMateCred.Uuid, Role = "Driver" }] });
	Check(!qBadStaff.Ok, "a driver can't use race control's Edit team");
	var qStaffSeat = await lead.EventAsync(new EventRequest { Action = EventRequest.TeamStaffSeat, EventId = qTeamDesk.Id, Name = qTeamRow.Name, Class = "Ground",
		Seats = [new TeamSeat { Uuid = qCapCred.Uuid, Role = "Navigator" }, new TeamSeat { Uuid = qMateCred.Uuid, Role = "Driver" }] });
	Check(qStaffSeat.Ok, $"race control re-seats the team after entries close ({qStaffSeat.Detail ?? qStaffSeat.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id) is { } e && e.Entrants.First(x => x.Team).Seats.Any(t => t.Uuid == qCapCred.Uuid && t.Role == "Navigator")
		&& e.Log.Any(l => l.Kind == "team" && l.Text.Contains("re-seated") && (l.By ?? "").Contains("race control")) ? "y" : null, "staff re-seat on the board and logged");
	Check(true, "the board shows the new roles, logged as changed by race control");
	var qBack = await lead.EventAsync(new EventRequest { Action = EventRequest.TeamStaffSeat, EventId = qTeamDesk.Id, Name = qTeamRow.Name, Class = "Ground",
		Seats = [new TeamSeat { Uuid = qCapCred.Uuid, Role = "Driver" }, new TeamSeat { Uuid = qMateCred.Uuid, Role = "Navigator" }] });
	Check(qBack.Ok, "and back again");
	await lead.EventAsync(new EventRequest { Action = EventRequest.RequestReady, EventId = qTeamDesk.Id });
	await Eventually(() => qMate.Membership?.EventMatch == qTeamDesk.Name && qMate.Race?.Phase == RacePhase.Preparing ? "y" : null, "teammate in the ready check");
	await qMate.ConfirmReadyAsync(true);
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id) is { ReadyCount: 1 } ? "y" : null, "team ready");
	Check(true, "any member marks the team ready");
	var qReseat = await qCap.EventAsync(new EventRequest { Action = EventRequest.TeamRegister, Key = qTeamDesk.Key, TeamId = qCapTeams.Id, Class = "Ground",
		Seats = [new TeamSeat { Uuid = qCapCred.Uuid, Role = "Navigator" }, new TeamSeat { Uuid = qMateCred.Uuid, Role = "Driver" }] });
	Check(!qReseat.Ok, $"roles are locked from the ready check ({qReseat.Error})");
	var qTeamStart = await lead.EventAsync(new EventRequest { Action = EventRequest.Start, EventId = qTeamDesk.Id });
	Check(qTeamStart.Ok, $"Start ({qTeamStart.Detail ?? qTeamStart.Error})");
	var qTeamRun = await Eventually(() => qMate.Run is { TeamName: not null, State: "Racing" } r ? r : null, "the team's run reaches every member", 15);
	Check(qTeamRun.DriverName == $"Cap_{suffix}" && qTeamRun.TeamMembers?.Count == 2 && qCap.Run?.TeamName != null, "both members get the team's run: team name, members, who is driving");
	var qSwap = await qMate.EventAsync(new EventRequest { Action = EventRequest.TeamDrive, EventId = qTeamDesk.Id });
	Check(qSwap.Ok, $"\"I'm driving\": the navigator takes the wheel ({qSwap.Detail ?? qSwap.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id) is { } e && e.Entrants.First(x => x.Team).DriverName == $"Mate_{suffix}" && e.Log.Any(l => l.Kind == "driver" && l.Text.Contains("driver swap")) ? "y" : null, "driver swap logged");
	Check(true, "the swap is logged with the time and place, and the board shows the new driver");
	int qTeamFrames = 0;
	qMate.PartyPositions += f => { if (f.Racers.Any(r => r.Uuid == qCapCred.Uuid)) Interlocked.Increment(ref qTeamFrames); };
	await DeskFly(qCap);
	await Task.Delay(600);
	Check(qTeamFrames > 0, $"team markers: a teammate gets the other member's positions ({qTeamFrames} frames)");
	Check(qMate.Run?.TeamSeats?.Any(t => t.Uuid == qCapCred.Uuid) == true, "the team's run names each member with their id (for team markers)");
	var qNotTimed = lead.EventDesk!.Events.First(e => e.Id == qTeamDesk.Id).Entrants.First(x => x.Team);
	Check(qNotTimed.State == "Racing" && qNotTimed.Gates == 0, "the old driver's positions are logged but don't time the team");
	// Race control can change who is driving too (staff and marshals).
	var qByStaff = await lead.EventAsync(new EventRequest { Action = EventRequest.TeamSetDriver, EventId = qTeamDesk.Id, Name = qTeamRow.Name, Uuid = qCapCred.Uuid });
	Check(qByStaff.Ok, $"race control makes the captain the driver again ({qByStaff.Detail ?? qByStaff.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id).Entrants.First(x => x.Team).DriverName == $"Cap_{suffix}" ? "y" : null, "driver set by race control");
	var qStranger = await lead.EventAsync(new EventRequest { Action = EventRequest.TeamSetDriver, EventId = qTeamDesk.Id, Name = qTeamRow.Name, Uuid = "someone-else" });
	Check(!qStranger.Ok, "race control can only pick a member of the team");
	var qByDriver = await qCap.EventAsync(new EventRequest { Action = EventRequest.TeamSetDriver, EventId = qTeamDesk.Id, Name = qTeamRow.Name, Uuid = qMateCred.Uuid });
	Check(!qByDriver.Ok, "drivers use I'm driving; only staff set another member as driver");
	await qMate.EventAsync(new EventRequest { Action = EventRequest.TeamDrive, EventId = qTeamDesk.Id });
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id).Entrants.First(x => x.Team).DriverName == $"Mate_{suffix}" ? "y" : null, "mate driving again");
	await DeskFly(qMate);
	var qTeamDone = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == qTeamDesk.Id).Entrants.FirstOrDefault(x => x.Team && x.State == "Finished"), "team finished", 20);
	Check(qTeamDone.ElapsedMs > 0, $"the team's time stops when its current driver finishes ({qTeamDone.ElapsedMs} ms)");
	var qLeaveBusy = await qMate.EventAsync(new EventRequest { Action = EventRequest.TeamLeave, TeamId = qCapTeams.Id });
	Check(!qLeaveBusy.Ok, "a member seated in an event that isn't finished can't just leave");
	await lead.EventAsync(new EventRequest { Action = EventRequest.Finish, EventId = qTeamDesk.Id });

	// Disconnected drivers: no Co-Driver at all. They are ready on their own and race control ticks their checkpoints from voice calls.
	var dcSaved = await lead.EventAsync(new EventRequest
	{
		Action = EventRequest.Save, Name = "Voice Rally " + suffix, Format = EventFormats.Staggered, GapSeconds = 5, CountdownSeconds = 5,
		Names = [$"Guest_{suffix}", "Walker One", "Walker Two"], Disconnected = [false, true, false], Course = deskCourse
	});
	Check(dcSaved.Ok, $"an event with a disconnected driver is made ({dcSaved.Error ?? "ok"})");
	var dcEvent = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == dcSaved.EventId) is { Entrants.Count: 3 } e ? e : null, "the voice-call event on the desk");
	Check(dcEvent.Entrants.Single(x => x.Name == "Walker One").Disconnected && !dcEvent.Entrants.Single(x => x.Name == "Walker Two").Disconnected,
		"the board shows who races disconnected");
	Check(dcEvent.Stations.SequenceEqual(new[] { "CP1 · Flats", "Finish" }), $"the checkpoints are laid out before the ready check ({string.Join(", ", dcEvent.Stations)})");
	var dcOff = await lead.EventAsync(new EventRequest { Action = EventRequest.Connection, EventId = dcEvent.Id, Name = "walker two", On = true });
	Check(dcOff.Ok, $"race control switches a driver to disconnected before the start ({dcOff.Detail ?? dcOff.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id).Entrants.Single(x => x.Name == "Walker Two").Disconnected == true ? "y" : null, "Walker Two disconnected");
	var dcOn = await lead.EventAsync(new EventRequest { Action = EventRequest.Connection, EventId = dcEvent.Id, Name = "Walker Two", On = false });
	Check(dcOn.Ok, $"and back to connected ({dcOn.Detail ?? dcOn.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id).Entrants.Single(x => x.Name == "Walker Two") is { Disconnected: false, Linked: false } ? "y" : null, "Walker Two connected, not linked");
	var dcLinkRefused = await guest.EventAsync(new EventRequest { Action = EventRequest.Link, Key = dcEvent.Key, Name = "Walker One" });
	Check(!dcLinkRefused.Ok && dcLinkRefused.Error?.Contains("disconnected") == true, $"nobody links as a disconnected driver ({dcLinkRefused.Error})");
	var dcLinked = await guest.EventAsync(new EventRequest { Action = EventRequest.Link, Key = dcEvent.Key, Name = $"Guest_{suffix}" });
	Check(dcLinked.Ok, $"the connected driver links ({dcLinked.Detail ?? dcLinked.Error})");
	var dcReadyCheck = await lead.EventAsync(new EventRequest { Action = EventRequest.RequestReady, EventId = dcEvent.Id });
	Check(dcReadyCheck.Ok, $"ready check ({dcReadyCheck.Detail ?? dcReadyCheck.Error})");
	await Eventually(() => guest.Membership?.EventMatch == dcEvent.Name && guest.Race?.Phase == RacePhase.Preparing ? "y" : null, "the connected driver's app switches to the event");
	await guest.ConfirmReadyAsync(true);
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id) is { Phase: EventPhases.ReadyCheck } e
		&& e.Entrants.Single(x => x.Name == "Walker One").State == "Entered" && e.Entrants.Single(x => x.Name == $"Guest_{suffix}").State == "Ready" ? "y" : null, "the connected driver ready");
	Check(true, "a disconnected driver is not ready until race control says so");
	var dcSelfReady = await guest.EventAsync(new EventRequest { Action = EventRequest.SetReady, EventId = dcEvent.Id, Name = "Walker One" });
	Check(!dcSelfReady.Ok, $"a driver cannot set someone ready ({dcSelfReady.Error})");
	var dcReadyConnected = await lead.EventAsync(new EventRequest { Action = EventRequest.SetReady, EventId = dcEvent.Id, Name = $"Guest_{suffix}" });
	Check(!dcReadyConnected.Ok, $"connected drivers confirm ready themselves ({dcReadyConnected.Error})");
	var dcSetReady = await lead.EventAsync(new EventRequest { Action = EventRequest.SetReady, EventId = dcEvent.Id, Name = "Walker One" });
	Check(dcSetReady.Ok, $"race control sets the disconnected driver ready after their voice confirmation ({dcSetReady.Detail ?? dcSetReady.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id).Entrants.Single(x => x.Name == "Walker One").State == "Ready" ? "y" : null, "Walker One ready");
	Check(true, "the board shows them ready");
	var dcOffLate = await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = dcEvent.Id, Name = "Walker One", Index = 0 });
	Check(!dcOffLate.Ok, $"no ticks before the start ({dcOffLate.Error})");
	var dcStart = await lead.EventAsync(new EventRequest { Action = EventRequest.Start, EventId = dcEvent.Id });
	Check(dcStart.Ok, $"Start ({dcStart.Detail ?? dcStart.Error})");
	var dcSwitchLate = await lead.EventAsync(new EventRequest { Action = EventRequest.Connection, EventId = dcEvent.Id, Name = "Walker One", On = false });
	Check(!dcSwitchLate.Ok, $"who races disconnected is fixed once the race starts ({dcSwitchLate.Error})");
	await Eventually(() => guest.Race is { Phase: RacePhase.Running } ? "y" : null, "the connected driver starts", 15);
	await DeskFly(guest);
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id).Entrants.Single(x => x.Name == "Walker One") is { State: "Racing" } ? "y" : null, "the disconnected driver goes on their start", 25);
	var dcSelf = await guest.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = dcEvent.Id, Name = "Walker One", Index = 0 });
	Check(!dcSelf.Ok, $"a driver cannot tick someone's checkpoint ({dcSelf.Error})");
	var dcConnectedTick = await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = dcEvent.Id, Name = $"Guest_{suffix}", Index = 0 });
	Check(!dcConnectedTick.Ok, $"a connected driver in a Co-Driver-timed event is not ticked by hand ({dcConnectedTick.Error})");
	var dcCp = await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = dcEvent.Id, Name = "Walker One", Index = 0 });
	Check(dcCp.Ok, $"\"Walker One, checkpoint one\": race control ticks CP1 ({dcCp.Detail ?? dcCp.Error})");
	await Task.Delay(300);
	var dcFin = await lead.EventAsync(new EventRequest { Action = EventRequest.Mark, EventId = dcEvent.Id, Name = "Walker One", Index = 1 });
	Check(dcFin.Ok, $"and the finish ({dcFin.Detail ?? dcFin.Error})");
	var dcStopped = await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id) is { Phase: EventPhases.Stopped } e
		&& e.Entrants.Single(x => x.Name == "Walker One") is { State: "Finished", Gates: 2 } ? e : null, "the event stops after both drivers", 20);
	var walker = dcStopped.Entrants.Single(x => x.Name == "Walker One");
	Check(walker.ElapsedMs > 0 && walker.MarkedMs.Count == 2 && walker.MarkedMs[1] == walker.ElapsedMs && walker.MarkedMs[0] < walker.MarkedMs[1],
		$"the ticks are the splits; the finish tick is their time ({string.Join(", ", walker.MarkedMs)} ms)");
	Check(dcStopped.Entrants.Single(x => x.Name == $"Guest_{suffix}") is { State: "Finished", Gates: 2 }, "the connected driver is still timed by Co-Driver's gates");
	Check(dcStopped.Log.Any(l => l.Kind == "connection" && l.Text.Contains("Walker Two")), "switching drivers is in the event log");
	// Video review: race control sets a checkpoint's time to match a recording, for any driver.
	long walkerCp1 = walker.StationMs[0]!.Value, walkerFin = walker.StationMs[1]!.Value;
	var adjBad = await lead.EventAsync(new EventRequest { Action = EventRequest.Adjust, EventId = dcEvent.Id, Name = "Walker One", Index = 0, Seconds = (walkerFin + 5000) / 1000.0 });
	Check(!adjBad.Ok, $"a checkpoint can't be set after the next one ({adjBad.Error})");
	var adjCp = await lead.EventAsync(new EventRequest { Action = EventRequest.Adjust, EventId = dcEvent.Id, Name = "Walker One", Index = 0, Seconds = (walkerCp1 + 100) / 1000.0, Note = "video review" });
	Check(adjCp.Ok, $"video review: race control sets a disconnected driver's CP1 time ({adjCp.Detail ?? adjCp.Error})");
	var guestRowBefore = dcStopped.Entrants.Single(x => x.Name == $"Guest_{suffix}");
	Check(guestRowBefore.StationMs.Count == 2 && guestRowBefore.StationMs.All(ms => ms > 0), $"the board has every station's time for a connected driver too ({string.Join(", ", guestRowBefore.StationMs)})");
	var adjGuest = await lead.EventAsync(new EventRequest { Action = EventRequest.Adjust, EventId = dcEvent.Id, Name = $"Guest_{suffix}", Index = 0, Seconds = (guestRowBefore.StationMs[0]!.Value + 50) / 1000.0 });
	Check(adjGuest.Ok, $"and a connected driver's gate time ({adjGuest.Detail ?? adjGuest.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id) is { } e
		&& e.Entrants.Single(x => x.Name == "Walker One") is { } w && w.StationMs[0] == walkerCp1 + 100 && w.Adjusted.Contains(0)
		&& e.Log.Any(l => l.Kind == "adjust" && l.Text.Contains("video review")) ? "y" : null, "the adjusted time on the board and in the log");
	Check(true, "the board shows the new time, marked as adjusted, and the log has the old and new time");
	var dcEnd = await lead.EventAsync(new EventRequest { Action = EventRequest.Finish, EventId = dcEvent.Id });
	Check(dcEnd.Ok, $"End Event saves the results ({dcEnd.Detail ?? dcEnd.Error})");
	var adjAfter = await lead.EventAsync(new EventRequest { Action = EventRequest.Adjust, EventId = dcEvent.Id, Name = "Walker One", Index = 1, Seconds = (walkerFin + 2000) / 1000.0, Note = "dispute" });
	Check(adjAfter.Ok, $"after End Event, a finish time can still be set from the video ({adjAfter.Detail ?? adjAfter.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == dcEvent.Id).Entrants.Single(x => x.Name == "Walker One") is { ElapsedMs: { } t } && t == walkerFin + 2000 ? "y" : null, "the saved result follows the new finish time");
	Check(true, "the saved result follows the new finish time");
	var dcResult = await http.GetAsync($"api/events/{dcEvent.Id}/results");
	var dcResultText = dcResult.IsSuccessStatusCode ? await dcResult.Content.ReadAsStringAsync() : "";
	Check(dcResultText.Contains("Walker One"), "the disconnected driver is in the published results under their name");

	var deskTheirs = await guest.EventAsync(new EventRequest { Action = EventRequest.Delete, EventId = deskEvent.Id });
	Check(!deskTheirs.Ok, $"a driver cannot delete the event ({deskTheirs.Error})");
	var deskOwn = await lead.EventAsync(new EventRequest { Action = EventRequest.TakeOwnership });
	Check(deskOwn.Ok, $"a lead takes ownership of a server with no owner ({deskOwn.Detail ?? deskOwn.Error})");
	await Eventually(() => lead.EventDesk is { IsOwner: true, HasOwner: true } d && d.Coordinators.Any(c => c.Uuid == lead.Uuid && c.Owner) && d.Uuid == lead.Uuid ? "y" : null, "the owner on the desk");
	Check(true, "the desk shows the owner, and tells 'you' apart by account");
	var deskOwnAgain = await lead.EventAsync(new EventRequest { Action = EventRequest.TakeOwnership });
	Check(!deskOwnAgain.Ok, $"there is one owner ({deskOwnAgain.Error})");
	var deskSpare = await lead.EventAsync(new EventRequest { Action = EventRequest.MakeCoordinatorKey });
	var deskSpareId = await Eventually(() => lead.EventDesk?.Keys.FirstOrDefault(k => deskSpare.Key != null && k.Ends == deskSpare.Key[^4..] && k.UsedBy == null)?.Id, "the key in the list");
	var deskRevoke = await lead.EventAsync(new EventRequest { Action = EventRequest.RevokeKey, Key = deskSpareId });
	Check(deskRevoke.Ok, $"the owner revokes an unused key ({deskRevoke.Detail ?? deskRevoke.Error})");
	var deskRevokedUse = await guest.EventAsync(new EventRequest { Action = EventRequest.Claim, Key = deskSpare.Key });
	Check(!deskRevokedUse.Ok, "a revoked key no longer works");
	await Eventually(() => lead.EventDesk?.Keys.FirstOrDefault(k => k.Id == deskSpareId)?.Revoked == true ? "y" : null, "the key shows revoked");
	Check(true, "the key list shows it revoked");
	var deskStaffKey = await lead.EventAsync(new EventRequest { Action = EventRequest.MakeCoordinatorKey });
	Check(deskStaffKey.Ok && deskStaffKey.Key?.StartsWith("CO-") == true, "a lead coordinator makes a key for event staff in the app");
	var deskStaff = await deskWren.EventAsync(new EventRequest { Action = EventRequest.Claim, Key = deskStaffKey.Key });
	Check(deskStaff.Ok, $"event staff become coordinators with it ({deskStaff.Detail ?? deskStaff.Error})");
	await Eventually(() => deskWren.EventDesk is { IsCoordinator: true, IsLead: false } d && d.Events.All(e => e.Id != deskEvent.Id) ? "y" : null, "staff see only their own events");
	Check(true, "a (non-lead) coordinator sees only their own events");
	var deskMarshal = await lead.EventAsync(new EventRequest { Action = EventRequest.Staff, EventId = deskEvent.Id, Uuid = deskWren.Uuid, On = true });
	Check(deskMarshal.Ok, $"the coordinator adds staff to the event as a marshal ({deskMarshal.Detail ?? deskMarshal.Error})");
	await Eventually(() => deskWren.EventDesk?.Events.FirstOrDefault(e => e.Id == deskEvent.Id) is { Role: DeskRoles.Marshal } ? "y" : null, "the marshal sees the event");
	var marshalPenalty = await deskWren.EventAsync(new EventRequest { Action = EventRequest.Penalty, EventId = deskEvent.Id, Name = $"Guest_{suffix}", Seconds = 5 });
	Check(marshalPenalty.Ok, $"a marshal sets a penalty ({marshalPenalty.Detail ?? marshalPenalty.Error})");
	var marshalDelete = await deskWren.EventAsync(new EventRequest { Action = EventRequest.Delete, EventId = deskEvent.Id });
	Check(!marshalDelete.Ok, $"a marshal cannot delete the event ({marshalDelete.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == deskEvent.Id).Log.Any(l => l.Kind == "ruling" && l.By == "Wren Vale") == true ? "y" : null, "the log says which marshal ruled");
	Check(true, "the log records the marshal's penalty under their name");
	var deskPrune = await lead.EventAsync(new EventRequest { Action = EventRequest.Prune, EventId = deskEvent.Id });
	Check(deskPrune.Ok, $"the coordinator removes the event's files from the server after downloading ({deskPrune.Detail ?? deskPrune.Error})");
	await Eventually(() => lead.EventDesk?.Events.First(e => e.Id == deskEvent.Id).FilesBytes == 0 ? "y" : null, "files removed");
	// Moderators and the owner: name + key + passphrase on a new PC.
	await Eventually(() => lead.EventDesk is { NeedsPassphrase: true } ? "y" : null, "the owner is asked for a passphrase");
	Check(true, "an owner without a passphrase is asked to set one");
	var shortPass = await lead.EventAsync(new EventRequest { Action = EventRequest.SetPassphrase, Passphrase = "short" });
	Check(!shortPass.Ok, $"a passphrase has a minimum length ({shortPass.Error})");
	var setPass = await lead.EventAsync(new EventRequest { Action = EventRequest.SetPassphrase, Passphrase = "correct horse 42 battery" });
	Check(setPass.Ok, $"the owner sets a passphrase ({setPass.Detail ?? setPass.Error})");
	await Eventually(() => lead.EventDesk is { NeedsPassphrase: false } d && d.Coordinators.First(c => c.Uuid == lead.Uuid).HasPassphrase ? "y" : null, "passphrase on record");
	var changeNoOld = await lead.EventAsync(new EventRequest { Action = EventRequest.SetPassphrase, Passphrase = "another long phrase" });
	Check(!changeNoOld.Ok, "changing it needs the current passphrase");
	var leadName = lead.EventDesk!.Name;
	var noPass = await http.PostAsJsonAsync("api/coordinator/claim", new EventJoinRequest { Key = deskKey, Name = leadName });
	Check(!noPass.IsSuccessStatusCode, "now the owner's key and name alone don't sign in");
	var withPass = await (await http.PostAsJsonAsync("api/coordinator/claim", new EventJoinRequest { Key = deskKey, Name = leadName, Passphrase = "correct horse 42 battery" })).Content.ReadFromJsonAsync<EventJoinAnswer>(PartyJson.Options);
	Check(withPass is { Ok: true } && withPass.Pairing!.StartsWith(lead.Uuid + ":"), "name + key + passphrase sign the owner in on a new PC");
	for (int t = 0; t < 5; t++) await http.PostAsJsonAsync("api/coordinator/claim", new EventJoinRequest { Key = deskKey, Name = leadName, Passphrase = "wrong guess " + t });
	var locked = await (await http.PostAsJsonAsync("api/coordinator/claim", new EventJoinRequest { Key = deskKey, Name = leadName, Passphrase = "correct horse 42 battery" })).Content.ReadFromJsonAsync<EventJoinAnswer>(PartyJson.Options);
	Check(locked is { Ok: false } && locked.Error!.Contains("too many"), $"five wrong tries lock the key for a while ({locked?.Error})");
	var reset = await Admin(HttpMethod.Post, "reset-passphrase", new { name = leadName.ToLowerInvariant() });
	Check(reset.GetProperty("reset").GetArrayLength() == 1, "the server's admin resets a forgotten passphrase (and the lock)");
	var afterReset = await (await http.PostAsJsonAsync("api/coordinator/claim", new EventJoinRequest { Key = deskKey, Name = leadName })).Content.ReadFromJsonAsync<EventJoinAnswer>(PartyJson.Options);
	Check(afterReset is { Ok: true }, "after the reset: name + key, then set a new passphrase");
	await lead.EventAsync(new EventRequest { Action = EventRequest.SetPassphrase, Passphrase = "correct horse 42 battery" });
	var ownerKeyId = lead.EventDesk!.Keys.First(k => k.HolderUuid == lead.Uuid).Id;
	var deskStaffRevokesOwner = await deskWren.EventAsync(new EventRequest { Action = EventRequest.RevokeKey, Key = ownerKeyId });
	Check(!deskStaffRevokesOwner.Ok, $"staff can't revoke the owner's key ({deskStaffRevokesOwner.Error})");
	var deskOwnerRevokesSelf = await lead.EventAsync(new EventRequest { Action = EventRequest.RevokeKey, Key = ownerKeyId });
	Check(!deskOwnerRevokesSelf.Ok, $"the owner's key can't be revoked ({deskOwnerRevokesSelf.Error})");
	// The owner's dashboard: roles and new keys for existing staff.
	var promote = await lead.EventAsync(new EventRequest { Action = EventRequest.SetRole, Uuid = deskWren.Uuid, Lead = true });
	Check(promote.Ok, $"the owner makes staff a moderator ({promote.Detail ?? promote.Error})");
	await Eventually(() => deskWren.EventDesk is { IsLead: true, NeedsPassphrase: true } ? "y" : null, "the new moderator's permissions update live");
	Check(true, "the new moderator's Co-Driver updates live and asks them for a passphrase");
	var modDemotes = await deskWren.EventAsync(new EventRequest { Action = EventRequest.SetRole, Uuid = lead.Uuid, Lead = false });
	Check(!modDemotes.Ok, "only the owner changes roles");
	var demote = await lead.EventAsync(new EventRequest { Action = EventRequest.SetRole, Uuid = deskWren.Uuid, Lead = false });
	await Eventually(() => deskWren.EventDesk is { IsLead: false, IsCoordinator: true } ? "y" : null, "back to staff");
	Check(demote.Ok, "and back to staff");
	var forWren = await lead.EventAsync(new EventRequest { Action = EventRequest.MakeCoordinatorKey, Uuid = deskWren.Uuid });
	var forWrenSignIn = await (await http.PostAsJsonAsync("api/coordinator/claim", new EventJoinRequest { Key = forWren.Key!, Name = "wren vale" })).Content.ReadFromJsonAsync<EventJoinAnswer>(PartyJson.Options);
	Check(forWren.Ok && forWrenSignIn is { Ok: true } && forWrenSignIn.Pairing!.StartsWith(deskWren.Uuid + ":"), "a new key made for existing staff is theirs at once: name + key sign them in");
	var deskStaffRemovesOwner = await deskWren.EventAsync(new EventRequest { Action = EventRequest.RemoveCoordinator, Uuid = lead.Uuid });
	Check(!deskStaffRemovesOwner.Ok, $"staff can't remove the owner ({deskStaffRemovesOwner.Error})");
	var deskStaffLeadKey = await deskWren.EventAsync(new EventRequest { Action = EventRequest.MakeCoordinatorKey, Lead = true });
	Check(!deskStaffLeadKey.Ok, "staff can't hand out keys");
	var deskRemoved = await lead.EventAsync(new EventRequest { Action = EventRequest.RemoveCoordinator, Uuid = deskWren.Uuid });
	Check(deskRemoved.Ok, $"a lead coordinator removes a coordinator ({deskRemoved.Detail ?? deskRemoved.Error})");
	var deskDeleted = await lead.EventAsync(new EventRequest { Action = EventRequest.Delete, EventId = deskEvent.Id });
	Check(deskDeleted.Ok, $"the coordinator deletes the finished event ({deskDeleted.Detail ?? deskDeleted.Error})");
	await Eventually(() => lead.EventDesk?.Events.All(e => e.Id != deskEvent.Id) == true ? "y" : null, "the event leaves the desk");

	// Registration (v1.5): an Ultra event that takes registrations; racers register with its key while it's open, then only enter.
	var regMade = await lead.EventAsync(new EventRequest { Action = EventRequest.Save, Name = "Reg Run " + suffix, Kind = EventKinds.Ultra, SelfRegister = true, RegistrationOpensUtc = DateTime.UtcNow.AddHours(1), Classes = ["Ursa", "Open", "ursa"], Course = deskCourse });
	Check(regMade.Ok && regMade.EventId != null, $"Registration: race control makes an event that takes registrations ({regMade.Detail ?? regMade.Error})");
	var regView = await Eventually(() => lead.EventDesk?.Events.FirstOrDefault(e => e.Id == regMade.EventId), "the registration event on the desk");
	Check(regView.Kind == EventKinds.Ultra && regView.SelfRegister && !regView.RegistrationOpen && regView.Classes.Count == 2, "Registration: the kind and classes are kept (duplicate class dropped); not open before its time");
	var regEarly = await qMate.EventAsync(new EventRequest { Action = EventRequest.Register, Key = regView.Key, Name = "Mate Reg", Class = "Ursa" });
	Check(!regEarly.Ok && regEarly.Error!.Contains("opens"), $"Registration: no registering before it opens ({regEarly.Error})");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.Save, EventId = regMade.EventId, Name = "Reg Run " + suffix, RegistrationOpensUtc = DateTime.MinValue })).Ok, "Registration: race control opens it now");
	var autoNews = await Eventually(() => lead.EventDesk?.NewsAdmin?.Posts.FirstOrDefault(n => n.Auto && n.Title.Contains("Reg Run " + suffix)), "the automatic News post when registration opened");
	Check(autoNews.Kind == NewsKinds.Event && autoNews.Fields.Any(f => f.Name == "Event key"), "News: registration opening posted by itself, with the key");
	await lead.EventAsync(new EventRequest { Action = EventRequest.NewsRemove, NewsId = autoNews.Id });
	var regLook = await qMate.EventAsync(new EventRequest { Action = EventRequest.RegLookup, Key = regView.Key });
	Check(regLook.Ok && regLook.Registration is { State: RegistrationStates.Open, Kind: EventKinds.Ultra, TeamRules: null } && regLook.Registration.Classes.Count == 2, "Registration: the key says what registering asks (solo, its classes, open)");
	var regNoClass = await qMate.EventAsync(new EventRequest { Action = EventRequest.Register, Key = regView.Key, Name = "Mate Reg" });
	Check(!regNoClass.Ok, $"Registration: a class must be picked when the event has classes ({regNoClass.Error})");
	var regOk = await qMate.EventAsync(new EventRequest { Action = EventRequest.Register, Key = regView.Key, Name = "Mate Reg", Class = "ursa" });
	Check(regOk.Ok && regOk.Detail!.Contains("Registered"), $"Registration: a racer registers ({regOk.Detail ?? regOk.Error})");
	await Eventually(() => qMate.EventDesk?.Mine.FirstOrDefault(m => m.EventId == regMade.EventId && m.Class == "Ursa" && m.SelfRegistered && !m.Entered && m.Registration == RegistrationStates.Open), "the registration under My Events");
	var regTaken = await qCap.EventAsync(new EventRequest { Action = EventRequest.Register, Key = regView.Key, Name = "mate reg", Class = "Open" });
	Check(!regTaken.Ok, $"Registration: a name registers once ({regTaken.Error})");
	var regChange = await qMate.EventAsync(new EventRequest { Action = EventRequest.Register, Key = regView.Key, Class = "Open" });
	Check(regChange.Ok, $"Registration: registering again changes the class ({regChange.Detail ?? regChange.Error})");
	await Eventually(() => qMate.EventDesk?.Mine.FirstOrDefault(m => m.EventId == regMade.EventId && m.Class == "Open"), "the new class under My Events");
	var regStealEntry = await qCap.EventAsync(new EventRequest { Action = EventRequest.Link, Key = regView.Key, Name = "Mate Reg" });
	Check(!regStealEntry.Ok, $"Registration: only the account that registered a name enters as it ({regStealEntry.Error})");
	var regCloseByMarshal = await qCap.EventAsync(new EventRequest { Action = EventRequest.RegistrationState, EventId = regMade.EventId, On = false });
	Check(!regCloseByMarshal.Ok, "Registration: only race control closes it");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.RegistrationState, EventId = regMade.EventId, On = false })).Ok, "Registration: race control closes it");
	var regLate = await qCap.EventAsync(new EventRequest { Action = EventRequest.Register, Key = regView.Key, Name = "Cap Late" });
	Check(!regLate.Ok && regLate.Error!.Contains("closed"), $"Registration: once closed the key registers no one ({regLate.Error})");
	var regEnter = await qMate.EventAsync(new EventRequest { Action = EventRequest.Link, Key = regView.Key, Name = "Mate Reg" });
	Check(regEnter.Ok, $"Registration: after it closes the key still enters a registered racer ({regEnter.Detail ?? regEnter.Error})");
	await Eventually(() => qMate.EventDesk?.Mine.FirstOrDefault(m => m.EventId == regMade.EventId && m.Entered && m.Registration == RegistrationStates.Closed), "entered, under My Events");
	var regGone = await qMate.EventAsync(new EventRequest { Action = EventRequest.Unregister, EventId = regMade.EventId });
	Check(regGone.Ok, $"Registration: the racer deletes their registration before the start ({regGone.Detail ?? regGone.Error})");
	await Eventually(() => qMate.EventDesk?.Mine.All(m => m.EventId != regMade.EventId) == true ? "y" : null, "the registration leaves My Events");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.Delete, EventId = regMade.EventId })).Ok, "Registration: the event is deleted");

	// News (v1.5.3): the owner publishes a post; everyone reads it from /api/news; the owner replaces and takes it down.
	var newsByRacer = await qCap.EventAsync(new EventRequest { Action = EventRequest.NewsPost, News = new NewsPost { Title = "Not allowed" } });
	Check(!newsByRacer.Ok, "News: only the owner publishes");
	var newsBad = await lead.EventAsync(new EventRequest { Action = EventRequest.NewsPost, News = new NewsPost { Title = "Bad link", Url = "http://example.com" } });
	Check(!newsBad.Ok, $"News: a plain http link is refused ({newsBad.Error})");
	var newsMade = await lead.EventAsync(new EventRequest { Action = EventRequest.NewsPost, News = new NewsPost { Kind = "event", Title = "Round 1 open " + suffix, Body = "Register in the app.", Fields = [new NewsField { Name = "Race day", Value = "Sat" }], Url = "https://example.com/rules", UrlLabel = "Rules" } });
	Check(newsMade.Ok && newsMade.Key != null, $"News: the owner publishes a post ({newsMade.Detail ?? newsMade.Error})");
	var newsList = await http.GetFromJsonAsync<JsonElement>("api/news");
	Check(newsList.EnumerateArray().Any(n => n.GetProperty("id").GetString() == newsMade.Key && n.GetProperty("kind").GetString() == "event" && n.GetProperty("fields").GetArrayLength() == 1), "News: /api/news shows it to everyone");
	var newsEdit = await lead.EventAsync(new EventRequest { Action = EventRequest.NewsPost, News = new NewsPost { Id = newsMade.Key!, Title = "Round 1 open (updated) " + suffix } });
	Check(newsEdit.Ok && newsEdit.Key == newsMade.Key, "News: the same id replaces the post");
	newsList = await http.GetFromJsonAsync<JsonElement>("api/news");
	Check(newsList.EnumerateArray().Count(n => n.GetProperty("id").GetString() == newsMade.Key) == 1 && newsList.EnumerateArray().Any(n => n.GetProperty("title").GetString()!.Contains("updated")), "News: one post, with the new text");
	// Who it's for: a staff post isn't public but reaches staff on their desk; a scheduled post waits for its time.
	var newsStaff = await lead.EventAsync(new EventRequest { Action = EventRequest.NewsPost, News = new NewsPost { Title = "Staff briefing " + suffix, Audience = NewsAudiences.Staff } });
	Check(newsStaff.Ok, $"News: a staff-only post ({newsStaff.Detail ?? newsStaff.Error})");
	newsList = await http.GetFromJsonAsync<JsonElement>("api/news");
	Check(newsList.EnumerateArray().All(n => n.GetProperty("id").GetString() != newsStaff.Key), "News: a staff post isn't on the public list");
	await Eventually(() => lead.EventDesk?.News.Any(n => n.Id == newsStaff.Key) == true ? "y" : null, "the staff post on a staff member's desk");
	var newsLater = await lead.EventAsync(new EventRequest { Action = EventRequest.NewsPost, News = new NewsPost { Title = "Later " + suffix, PublishAtUtc = DateTime.UtcNow.AddHours(2) } });
	Check(newsLater.Ok && newsLater.Detail!.Contains("goes out"), $"News: a scheduled post ({newsLater.Detail ?? newsLater.Error})");
	newsList = await http.GetFromJsonAsync<JsonElement>("api/news");
	Check(newsList.EnumerateArray().All(n => n.GetProperty("id").GetString() != newsLater.Key), "News: a scheduled post waits for its time");
	await Eventually(() => lead.EventDesk?.NewsAdmin?.Posts.Any(n => n.Id == newsLater.Key) == true ? "y" : null, "the owner sees the scheduled post");
	var newsSettings = await lead.EventAsync(new EventRequest { Action = EventRequest.NewsSetup, NewsSettings = new NewsSettings { AutoRegistration = false, PopUpImportant = false } });
	Check(newsSettings.Ok, "News: the owner changes the settings");
	await Eventually(() => lead.EventDesk?.NewsAdmin?.Settings is { AutoRegistration: false, PopUpImportant: false } ? "y" : null, "the settings on the owner's desk");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.NewsSetup, NewsSettings = new NewsSettings() })).Ok, "News: settings back to the defaults");
	foreach (var k in new[] { newsStaff.Key, newsLater.Key }) await lead.EventAsync(new EventRequest { Action = EventRequest.NewsRemove, NewsId = k });
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.NewsRemove, NewsId = newsMade.Key })).Ok, "News: the owner takes it down");
	newsList = await http.GetFromJsonAsync<JsonElement>("api/news");
	Check(newsList.EnumerateArray().All(n => n.GetProperty("id").GetString() != newsMade.Key), "News: gone from /api/news");
	// News channel link (v1.5.4): the owner links the Discord channel from the app; it's kept on the server and never sent back.
	const string fakeHook = "https://discord.com/api/webhooks/123456789012345678/e2e-not-a-real-token-abcdefghijklmnop";
	Check(!(await qMate.EventAsync(new EventRequest { Action = EventRequest.NewsDiscord, NewsWebhook = fakeHook })).Ok, "News channel: only the owner links it");
	Check(!(await lead.EventAsync(new EventRequest { Action = EventRequest.NewsDiscord, NewsWebhook = "https://example.com/hook" })).Ok, "News channel: a link that isn't a Discord webhook is refused");
	var hookLinked = await lead.EventAsync(new EventRequest { Action = EventRequest.NewsDiscord, NewsWebhook = fakeHook });
	Check(hookLinked.Ok, $"News channel: the owner links it ({hookLinked.Detail ?? hookLinked.Error})");
	await Eventually(() => lead.EventDesk?.NewsAdmin is { DiscordReady: true, DiscordFrom: "app", DiscordHook: "123456789012345678" } ? "y" : null, "the linked channel on the owner's desk (its number only)");
	Check(!System.Text.Json.JsonSerializer.Serialize(lead.EventDesk).Contains("e2e-not-a-real-token"), "News channel: the link's secret part is never sent back");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.NewsDiscord, NewsWebhook = "" })).Ok, "News channel: the owner unlinks it");
	await Eventually(() => lead.EventDesk?.NewsAdmin is { DiscordFrom: not "app" } ? "y" : null, "unlinked on the owner's desk");

	// Staff only (v1.5.2): the owner upgrades a racer's account to staff - no key to hand over - and takes it back.
	Check(qMate.EventDesk is not { IsCoordinator: true }, "Upgrade: a racer isn't staff to begin with");
	var upNobody = await lead.EventAsync(new EventRequest { Action = EventRequest.Promote, Name = "Nobody Here " + suffix });
	Check(!upNobody.Ok, $"Upgrade: an unknown name is refused ({upNobody.Error})");
	var upByRacer = await qCap.EventAsync(new EventRequest { Action = EventRequest.Promote, Uuid = qMate.Uuid });
	Check(!upByRacer.Ok, "Upgrade: only the owner upgrades accounts");
	var upMate = await lead.EventAsync(new EventRequest { Action = EventRequest.Promote, Uuid = qMate.Uuid });
	Check(upMate.Ok, $"Upgrade: the owner upgrades a racer to staff ({upMate.Detail ?? upMate.Error})");
	await Eventually(() => qMate.EventDesk is { IsCoordinator: true, IsLead: false } ? "y" : null, "the upgraded racer is staff");
	await Eventually(() => lead.EventDesk?.Keys.Any(k => k.HolderUuid == qMate.Uuid && !k.Revoked) == true ? "y" : null, "the upgraded racer has a key of their own");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.RemoveCoordinator, Uuid = qMate.Uuid })).Ok, "Upgrade: the owner takes it back");
	await Eventually(() => qMate.EventDesk is not { IsCoordinator: true } ? "y" : null, "back to a racer");

	// Industry events: a Salvage Sprint made from the preset; a duo registers with its key, logs runs with screenshots; staff review.
	var inPreset = IndustryPresets.All.First(p => p.Id == "ss-sprint");
	var inDraft = new IndustryEvent { Code = "SS_E2E", Name = "Salvage Sprint " + suffix, Theme = inPreset.Theme, Brief = inPreset.Brief, Hours = 3, StartsUtc = DateTime.UtcNow.AddHours(1), Rules = inPreset.Rules(), PanelRules = new() { ["plugin:codriver"] = EventPanels.AppOnly, ["bogus"] = "none" } };
	var inNotStaff = await qMate.EventAsync(new EventRequest { Action = EventRequest.IndustrySave, Industry = inDraft });
	Check(!inNotStaff.Ok, $"Industry: only coordinators make events ({inNotStaff.Error})");
	var inMade = await lead.EventAsync(new EventRequest { Action = EventRequest.IndustrySave, Industry = inDraft });
	Check(inMade.Ok && inMade.EventId != null, $"Industry: race control makes a Salvage Sprint from the preset ({inMade.Detail ?? inMade.Error})");
	var inStaffView = await Eventually(() => lead.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId && v.Role == "staff"), "the Industry event on race control's desk");
	string inKey = IndustryEvent.ShowKey(inStaffView.Event.Key);
	var inEarly = await qCap.EventAsync(new EventRequest { Action = EventRequest.IndustryJoin, Key = inKey, TeamId = qCapTeams.Id });
	Check(!inEarly.Ok, $"Industry: no registering before it opens ({inEarly.Error})");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryPhase, EventId = inMade.EventId, Status = "registration" })).Ok, "Industry: registration opens");
	var inNotCaptain = await qMate.EventAsync(new EventRequest { Action = EventRequest.IndustryJoin, Key = inKey, TeamId = qCapTeams.Id });
	Check(!inNotCaptain.Ok, "Industry: only the captain registers a team");
	var inJoined = await qCap.EventAsync(new EventRequest { Action = EventRequest.IndustryJoin, Key = inKey.ToLowerInvariant(), TeamId = qCapTeams.Id, Members = [qCapCred.Uuid, qMateCred.Uuid] });
	Check(inJoined.Ok && inJoined.Detail!.Contains("Duo"), $"Industry: the captain registers the team as a duo ({inJoined.Detail ?? inJoined.Error})");
	var inMateView = await Eventually(() => qMate.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId && v.Role == "team" && v.MyTeamId != null), "the teammate sees the event in their Industry panel");
	Check(inMateView.Event.Staff.Count == 0 && inMateView.Event.Teams.Count == 1, "a team sees the event, not its staff");
	Check(inMateView.Event.PanelRules is { Count: 1 } inRules && inRules["plugin:codriver"] == EventPanels.AppOnly, "Industry: the event's panel rules reach the team (unknown ones dropped)");
	var inTooSoon = await qMate.EventAsync(new EventRequest { Action = EventRequest.IndustryLog, EventId = inMade.EventId, Run = new IndustryRun { Ship = "Vulture", Material = "RMC", Scu = 10 } });
	Check(!inTooSoon.Ok, $"Industry: nothing is logged before the clock starts ({inTooSoon.Error})");
	var inSolo = await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryAddTeam, EventId = inMade.EventId, Name = "Solo Steel", Count = 1 });
	Check(inSolo.Ok, $"Industry: staff add a solo pilot who has no Co-Driver ({inSolo.Detail ?? inSolo.Error})");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryPhase, EventId = inMade.EventId, Status = "staging" })).Ok, "Industry: staging (T-30)");
	var inLate = await qCap.EventAsync(new EventRequest { Action = EventRequest.IndustryJoin, Key = inKey, TeamId = qCapTeams.Id });
	Check(!inLate.Ok, "Industry: sign-ups are closed at staging");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryPhase, EventId = inMade.EventId, Status = "start" })).Ok, "Industry: the clock starts");
	await Eventually(() => qMate.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId && v.Event.Phase == IndustryPhases.Running && v.Event.ClosesUtc != null), "the team sees the clock running");
	var inRun = await qMate.EventAsync(new EventRequest { Action = EventRequest.IndustryLog, EventId = inMade.EventId, Run = new IndustryRun { Ship = "Vulture", Material = "RMC", Scu = 40, Location = "Yela" } });
	Check(inRun.Ok && inRun.RunId != null && inRun.Key != null, $"Industry: a teammate logs a run and gets its screenshot link ({inRun.Detail ?? inRun.Error})");
	var inWaiting = await Eventually(() => qMate.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId)?.Standings.FirstOrDefault(x => x.Waiting == 1), "the run waits for its screenshot");
	Check(inWaiting.Final == 0, "no screenshot, no count");
	var inShot = await http.PostAsync("api/industry-shot/" + inRun.Key, new ByteArrayContent([0xFF, 0xD8, 0xFF, 0xE0, 0, 16, 74, 70, 73, 70, 0, 1]));
	Check(inShot.IsSuccessStatusCode, $"Industry: the screenshot uploads ({(int)inShot.StatusCode})");
	var inAgain = await http.PostAsync("api/industry-shot/" + inRun.Key, new ByteArrayContent([0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3, 4]));
	Check(!inAgain.IsSuccessStatusCode, "the upload link works once");
	var inCounted = await Eventually(() => qMate.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId)?.Standings.FirstOrDefault(x => x.Final > 0), "the run counts once its screenshot is in");
	Check(Math.Abs(inCounted.Final - 56) < 1e-6 && inCounted.Points == 100, $"Industry: 40 SCU of RMC x1.4 (duo) = 56, top team = 100 points ({inCounted.Final})");
	var inCm = await qCap.EventAsync(new EventRequest { Action = EventRequest.IndustryLog, EventId = inMade.EventId, Run = new IndustryRun { Ship = "Vulture", Material = IndustryTables.ConstructionMaterials, Scu = 20 } });
	Check(inCm.Ok && inCm.Detail!.Contains("won't count"), $"Industry: Construction Materials are logged but don't count in a salvage sprint ({inCm.Detail})");
	var inSoloId = (await Eventually(() => lead.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId)?.Event.Teams.FirstOrDefault(t => t.Name == "Solo Steel"), "the solo team")).Id;
	var inStaffRun = await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryLog, EventId = inMade.EventId, TeamId = inSoloId, Run = new IndustryRun { Ship = "Salvation", Material = "RMC", Scu = 30 } });
	Check(inStaffRun.Ok, $"Industry: staff log a run for a team without Co-Driver ({inStaffRun.Detail ?? inStaffRun.Error})");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryReview, EventId = inMade.EventId, RunId = inStaffRun.RunId, On = true })).Ok, "Industry: staff accept it (they saw it on stream)");
	var inTop = await Eventually(() => lead.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId)?.Standings is { Count: 2 } st && st[0].Team == "Solo Steel" && st[0].Final == 60 ? st : null, "solo 30 x2.0 = 60 takes the lead");
	Check(Math.Abs(inTop[1].Points - 93.33) < 0.01, $"the duo is scaled to {inTop[1].Points} points");
	var inView = await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryShot, EventId = inMade.EventId, RunId = inRun.RunId, Mode = "view" });
	var inImage = inView.Ok ? await http.GetByteArrayAsync("api/industry-shot/" + inView.Key) : Array.Empty<byte>();
	Check(inImage.Length == 12 && inImage[0] == 0xFF, "Industry: staff open the run's screenshot");
	var inOther = await qMate.EventAsync(new EventRequest { Action = EventRequest.IndustryShot, EventId = inMade.EventId, RunId = inStaffRun.RunId, Mode = "view" });
	Check(!inOther.Ok, "a team can't open another team's run");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryReview, EventId = inMade.EventId, RunId = inRun.RunId, On = false, Note = "screenshot is the wrong run" })).Ok, "Industry: staff reject a run with a reason");
	await Eventually(() => qMate.EventDesk?.Industry.FirstOrDefault(v => v.Event.Id == inMade.EventId)?.Event.Runs.FirstOrDefault(x => x.Id == inRun.RunId && x.State == IndustryRunStates.Rejected && x.Reason != null), "the team sees the rejection and why");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryPhase, EventId = inMade.EventId, Status = "close" })).Ok, "Industry: the window closes");
	var inAfter = await qMate.EventAsync(new EventRequest { Action = EventRequest.IndustryLog, EventId = inMade.EventId, Run = new IndustryRun { Ship = "Vulture", Material = "RMC", Scu = 5 } });
	Check(!inAfter.Ok, $"no late submissions ({inAfter.Error})");
	Check((await lead.EventAsync(new EventRequest { Action = EventRequest.IndustryPhase, EventId = inMade.EventId, Status = "final" })).Ok, "Industry: results are final");
	var inPublic = await http.GetStringAsync("api/industry");
	Check(inPublic.Contains("Solo Steel") && !inPublic.Contains(qMateCred.Uuid), "Industry: the public standings list teams, not accounts");
}

Console.WriteLine("== permissions");
var spy = new MqttClientFactory().CreateMqttClient();
await spy.ConnectAsync(new MqttClientOptionsBuilder().WithTcpServer(host, port).WithClientId(spyCred.Uuid).WithCredentials(spyCred.Uuid, spyCred.Key)
	.WithTlsOptions(o => o.UseTls().WithCertificateValidationHandler(e => TlsTrust.Matches(e.Certificate, fingerprint))).Build());
var heard = new List<string>();
spy.ApplicationMessageReceivedAsync += e => { lock (heard) heard.Add(e.ApplicationMessage.Topic); return Task.CompletedTask; };
var otherLobby = (await lead.AskAsync(new OperatorCommand { Action = OperatorAction.CreatePartition, Name = "Private" })).PartitionId!;
var sub = await spy.SubscribeAsync(new MqttClientSubscribeOptionsBuilder().WithTopicFilter(Topics.Membership(leadCred.Uuid)).WithTopicFilter(Topics.PartitionPositions(otherLobby)).WithTopicFilter("racer/#").Build());
Check(sub.Items.All(i => (int)i.ResultCode >= 0x80), "a racer cannot subscribe to someone else's topics, a lobby they are not in, or wildcards");
await spy.PublishStringAsync(Topics.Position(leadCred.Uuid), "{}");
await spy.PublishStringAsync("race/g/" + lobby + "/state", "{\"phase\":\"Running\"}");
await Task.Delay(500);
Check(lead.Race?.Phase == RacePhase.Ended, "a racer cannot fake the race state or publish as someone else");
await spy.DisconnectAsync();

Console.WriteLine("== staff close Co-Driver and open it again (v1.1)");
{
	var staffCred = await Register($"Staff_{suffix}");
	var first = Connect(staffCred, "StaffPC");
	first.Start();
	await Eventually(() => first.Membership, "staff connected");
	var staffKey = await lead.EventAsync(new EventRequest { Action = EventRequest.MakeCoordinatorKey });
	var claimed = await first.EventAsync(new EventRequest { Action = EventRequest.Claim, Key = staffKey.Key, Name = $"Staff_{suffix}" });
	Check(claimed.Ok, $"staff sign in with a key ({claimed.Detail ?? claimed.Error})");
	await Eventually(() => first.EventDesk is { IsCoordinator: true } ? "y" : null, "staff on the desk");
	await Eventually(() => lead.EventDesk?.Coordinators.FirstOrDefault(c => c.Uuid == staffCred.Uuid) is { Online: true } ? "y" : null, "staff online for the owner");
	await first.DisposeAsync(); // closing Co-Driver: an Offline status, then a clean disconnect
	await Eventually(() => lead.EventDesk?.Coordinators.FirstOrDefault(c => c.Uuid == staffCred.Uuid) is { Online: false } ? "y" : null, "staff shown offline", 15);
	Check(true, "closing Co-Driver tells the server (staff shown offline)");
	var again = Connect(staffCred, "StaffPC");
	again.Start();
	var back = await Eventually(() => again.EventDesk is { IsCoordinator: true } d ? d : null, "staff back after reopening", 20);
	Check(back.IsCoordinator, "reopening connects with the saved login, and the server still knows them as staff - no key or passphrase again");
	var removed = await lead.EventAsync(new EventRequest { Action = EventRequest.RemoveCoordinator, Uuid = staffCred.Uuid });
	Check(removed.Ok, "the owner removes them");
	await Task.Delay(500);
	var afterRemoval = await again.EventAsync(new EventRequest { Action = EventRequest.Save, Name = "Not allowed", Names = ["A"] });
	Check(!afterRemoval.Ok, $"a saved login keeps no staff rights once removed ({afterRemoval.Error})");
	var reuse = await again.EventAsync(new EventRequest { Action = EventRequest.Claim, Key = staffKey.Key, Name = $"Staff_{suffix}" });
	Check(!reuse.Ok, "their old key doesn't bring them back (removing revokes it)");
	await again.DisposeAsync();
}

Console.WriteLine(failures == 0 ? "\nALL CHECKS PASSED" : $"\n{failures} CHECK(S) FAILED");
return failures == 0 ? 0 : 1;
