// Checks Co-Driver's game telemetry client (Uplink.Telemetry) against a fake game built from CIG's schema.
using System.Net;
using System.Net.Sockets;
using Grpc.Core;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Sc.Game.Telemetry.V1;
using Uplink.Telemetry;

int passed = 0, failed = 0;
void Check(bool ok, string what)
{
	if (ok) passed++;
	else { failed++; Console.WriteLine("FAIL: " + what); }
}

// ── Plain rules ──
Check(TelemetryText.Passphrase("  canal-iris-diamond  ", out _) == "canal-iris-diamond", "passphrase is trimmed");
Check(TelemetryText.Passphrase("", out string? p1) == null && p1 != null, "empty passphrase refused");
Check(TelemetryText.Passphrase(new string('a', 129), out _) == null, "129 characters refused");
Check(TelemetryText.Passphrase(new string('a', 128), out _) != null, "128 characters allowed");
Check(TelemetryText.Passphrase("héllo", out _) == null, "non-ASCII refused");
Check(TelemetryText.Address("", out _) == TelemetryText.DefaultAddress, "empty address is the default");
Check(TelemetryText.Address("http://127.0.0.1:2942/", out _) == "127.0.0.1:2942", "address loses http:// and /");
Check(TelemetryText.Address("127.0.0.1", out _) == null, "address needs a port");
Check(TelemetryFailure.Classify(16, false) == TelemetryStatus.WrongPassphrase, "UNAUTHENTICATED is a wrong passphrase");
Check(TelemetryFailure.Classify(8, false) == TelemetryStatus.Locked, "RESOURCE_EXHAUSTED is locked");
Check(TelemetryFailure.Classify(14, false) == TelemetryStatus.NoGamePassphrase, "UNAVAILABLE from the game: no passphrase in the game");
Check(TelemetryFailure.Classify(14, true) == TelemetryStatus.GameNotRunning, "UNAVAILABLE, unreachable: game not running");
Check(TelemetryFailure.RetryAfter(TelemetryStatus.WrongPassphrase, 1) == null, "a wrong passphrase isn't retried");
Check(TelemetryText.Words("GAME_STATE_IN_GAME", "GAME_STATE_") == "IN GAME", "enum words");
Check(TelemetryText.BreaksRun(TelemetryEventKind.Dead) != null && TelemetryText.BreaksRun(TelemetryEventKind.EnterSeat) == null, "which events break a run");

// ── A fake game on a free loopback port ──
int port = FreePort();
var builder = WebApplication.CreateSlimBuilder();
builder.Logging.ClearProviders();
builder.Services.AddGrpc();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, port, l => l.Protocols = HttpProtocols.Http2));
var app = builder.Build();
app.MapGrpcService<FakeGame>();
await app.StartAsync();
string address = "127.0.0.1:" + port;

// Right passphrase: frames, the snapshot, events, the viewer's fields.
using (var client = new GameTelemetryClient())
{
	var events = new List<TelemetryEvent>();
	client.GameEvent += e => { lock (events) events.Add(e); };
	client.Start(address, FakeGame.Passphrase);
	bool got = await Until(() => client.Latest is { Sequence: >= 5 }, 8000);
	Check(got, "frames arrive with the right passphrase");
	Check(client.Status == TelemetryStatus.Connected, "status Connected, was " + client.Status + " " + client.Detail);
	TelemetrySnapshot? s = client.Latest;
	Check(s?.GameState == TelemetryGameState.InGame, "game state in game");
	Check(s?.Pilot == true && s.Locomotion == TelemetryLocomotion.Seated, "seated as pilot");
	Check(s?.PlayerName == "Ithi1ien", "player handle");
	Check(s?.Location.SequenceEqual(new[] { "Stanton", "Crusader", "Daymar" }) == true, "location names outermost first");
	Check(s?.Vehicle?.Name == "Greycat ROC" && s.Vehicle.Type == TelemetryVehicleType.Ground, "vehicle name and type");
	Check(Math.Abs((s?.Vehicle?.HeadingDeg ?? -1) - 123.5) < 1e-3, "heading");
	Check(Math.Abs((s?.Vehicle?.SpeedMs ?? -1) - 42) < 1e-3, "speed");
	Check(s?.Vehicle?.AltitudeM is double a && Math.Abs(a - 1234) < 1e-3, "altitude above sea level");
	Check(s?.Vehicle?.Health is double h && Math.Abs(h - 0.75) < 1e-6, "health");
	Check(s?.DrivingHeading(DateTime.UtcNow) is double, "driving heading while fresh");
	Check(s?.DrivingHeading(DateTime.UtcNow.AddSeconds(5)) == null, "no driving heading when old");
	Check(await Until(() => { lock (events) return events.Any(e => e.Kind == TelemetryEventKind.Dead); }, 4000), "death event raised");
	var fields = client.LatestFields();
	Check(fields.Any(f => f.Path == "vehicle.state.flight.instruments.speed" && f.Text == "42 m/s"), "viewer field: speed with unit");
	Check(fields.Any(f => f.Path == "game.state" && f.Text == "IN GAME"), "viewer field: game state in words");
	Check(fields.Any(f => f.Path == "actor.state.location.hierarchy[2].display_name" && f.Text == "Daymar"), "viewer field: repeated message");
	Check(fields.Any(f => f.Path == "header.game_time_unix_ms" && f.Text.EndsWith(" UTC")), "viewer field: game time as a date");
	Check(!fields.Any(f => f.Path.StartsWith("vehicle.state.flight.instruments.quantum_fuel")), "unset optional field left out");
	Check(fields.All(f => f.Part.Length > 0), "every field has a part");
	Check(fields.Any(f => f.Path == "actor.state.tracked_contract.details.title" && f.Text == "Race to Daymar"), "contract details kept after the frame that carried them");
	Check(fields.Any(f => f.Path == "vehicle.state.flight.instruments.speed" && f.Number is double n && Math.Abs(n - 42) < 1e-3), "fields carry their number");
	Check(fields.Any(f => f.Path == "vehicle.state.flight.state.is_landed" && f.Number == 1), "bools as 1/0");
	client.Stop();
	Check(client.Status == TelemetryStatus.Off && client.Latest == null, "stop clears");
}

// The sample frame: no game needed.
using (var client = new GameTelemetryClient())
{
	client.ShowSample();
	var fields = client.LatestFields();
	Check(client.Status == TelemetryStatus.Sample && client.Latest?.Vehicle?.Name == "Drake Cutlass Black", "sample shows");
	Check(fields.Any(f => f.Path == "vehicle.state.flight.settings.ifcs_coupled.active" && f.Text == "yes"), "sample: flight assists");
	Check(fields.Any(f => f.Path == "vehicle.state.annunciators.prox" && f.Text == "MINOR FLASHING"), "sample: warning lights in words");
	Check(fields.Any(f => f.Path == "weapons.weapons[1].name"), "sample: weapons list");
	Check(fields.Any(f => f.Path == "actor.state.tracked_contract.details.current_objective.text"), "sample: contract");
	Check(fields.Any(f => f.Path == "game.debug.vram.used_mb"), "sample: debug");
}

// Wrong passphrase: refused, and not retried.
using (var client = new GameTelemetryClient())
{
	client.Start(address, "not-the-passphrase");
	Check(await Until(() => client.Status == TelemetryStatus.WrongPassphrase, 8000), "wrong passphrase reported, was " + client.Status + " " + client.Detail);
	long calls = FakeGame.Calls;
	await Task.Delay(2500);
	Check(FakeGame.Calls == calls, "no retry with a wrong passphrase");
}

// Nothing listening: waiting for the game.
using (var client = new GameTelemetryClient())
{
	client.Start("127.0.0.1:" + FreePort(), "whatever");
	Check(await Until(() => client.Status == TelemetryStatus.GameNotRunning, 10000), "nothing listening reads as game not running, was " + client.Status + " " + client.Detail);
}

// The game stops: the client notices and keeps trying.
using (var client = new GameTelemetryClient())
{
	client.Start(address, FakeGame.Passphrase);
	Check(await Until(() => client.Status == TelemetryStatus.Connected, 8000), "connected again");
	using (var quick = new CancellationTokenSource(2000)) await app.StopAsync(quick.Token);
	Check(await Until(() => client.Status is TelemetryStatus.GameNotRunning or TelemetryStatus.Connecting or TelemetryStatus.Stale or TelemetryStatus.Error, 15000), "game gone, was " + client.Status + " " + client.Detail);
}

Console.WriteLine($"{passed} passed, {failed} failed");
return failed == 0 ? 0 : 1;

static int FreePort()
{
	var l = new TcpListener(IPAddress.Loopback, 0);
	l.Start();
	int p = ((IPEndPoint)l.LocalEndpoint).Port;
	l.Stop();
	return p;
}

static async Task<bool> Until(Func<bool> ok, int ms)
{
	var end = DateTime.UtcNow.AddMilliseconds(ms);
	while (DateTime.UtcNow < end)
	{
		if (ok()) return true;
		await Task.Delay(50);
	}
	return ok();
}

internal sealed class FakeGame : GameTelemetryService.GameTelemetryServiceBase
{
	public const string Passphrase = "canal-iris-diamond";
	private static long _calls;
	public static long Calls => Interlocked.Read(ref _calls);

	public override async Task TelemetryStream(TelemetryStreamRequest request, IServerStreamWriter<TelemetryStreamResponse> responseStream, ServerCallContext context)
	{
		Interlocked.Increment(ref _calls);
		if (context.RequestHeaders.GetValue("authorization") != "Bearer " + Passphrase)
			throw new RpcException(new Status(StatusCode.Unauthenticated, "The passphrase is missing or wrong. Copy it from Options > Comms, FOIP, VR & Head Tracking."));
		for (ulong i = 1; !context.CancellationToken.IsCancellationRequested; i++)
		{
			await responseStream.WriteAsync(Frame(i));
			await Task.Delay(20, context.CancellationToken).ContinueWith(_ => { });
		}
	}

	private static TelemetryStreamResponse Frame(ulong i)
	{
		var f = new TelemetryStreamResponse
		{
			Header = new FrameHeader { Sequence = i, GameTimeUnixMs = 1797600000000 + (long)i * 50 },
			Game = new GameFrame { State = GameState.InGame, GameMode = "SC_Default" },
			Actor = new ActorFrame
			{
				State = new ActorState
				{
					Locomotion = ActorLocomotionState.Seated,
					CrewRole = ActorCrewRole.Pilot,
					PlayerName = "Ithi1ien",
					TrackedContract = new ActorContract { Revision = 1, Details = i == 1 ? new ContractDetails { Title = "Race to Daymar", ObjectivesTotal = 3 } : null },
					Location = new ActorLocation
					{
						Hierarchy =
						{
							new LocationName { Id = "Stanton", DisplayName = "Stanton" },
							new LocationName { Id = "Stanton2", DisplayName = "Crusader" },
							new LocationName { Id = "Stanton2b", DisplayName = "Daymar" }
						}
					}
				}
			},
			Vehicle = new VehicleFrame
			{
				State = new VehicleState
				{
					Name = "Greycat ROC",
					ClassName = "GRIN_ROC",
					Type = VehicleType.Ground,
					Health = 0.75f,
					Flight = new VehicleFlight
					{
						State = new VehicleFlightState { IsLanded = true },
						Instruments = new VehicleFlightInstruments { Heading = 123.5f, Speed = 42f, Altitude = 1234f, RadarAltitude = 1.5f }
					}
				}
			}
		};
		if (i == 3) f.Events = new EventsFrame { Events = { new GameEvent { Type = GameEvent.Types.GameEventType.ActorDead } } };
		return f;
	}
}
