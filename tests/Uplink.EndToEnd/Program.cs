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

var http = new HttpClient { BaseAddress = new Uri(args[0]) };
var adminKey = args[1];
var host = args[2];
var port = int.Parse(args[3]);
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

Console.WriteLine(failures == 0 ? "\nALL CHECKS PASSED" : $"\n{failures} CHECK(S) FAILED");
return failures == 0 ? 0 : 1;
