using System.Buffers;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;
using Uplink.Protocol;
using Uplink.Core.Racers;

namespace Uplink.Core.Broker;

/// <summary>
/// The MQTT broker Uplink connects to, running inside the Core. It decides three things:
/// who may connect (UUID + key from the registry), what each racer may publish (only their own
/// racer/&lt;uuid&gt;/... topics the app actually sends), and what each racer may subscribe to (their
/// own topics, and the race and position topics of lobbies they are in). Everything a racer
/// publishes on their own topics is handed to <see cref="CoreHub"/>.
/// </summary>
public sealed class BrokerHost : IHostedService
{
	/// <summary>Topics under racer/&lt;uuid&gt;/ a racer may publish. Anything else is dropped.</summary>
	private static readonly HashSet<string> RacerPublishes = new(StringComparer.Ordinal)
	{
		"hello", "status", "pos", "posgap", "ready", "snapshot/res", "file/res", "runs", "cmd", "ack",
		"replays/req", "track/req", "arrival", "crew", "radar/req", "map/req", "map/up", "party/req", "event/req"
	};

	/// <summary>Topics the Core handles itself; these are consumed, not forwarded to subscribers.</summary>
	private static readonly HashSet<string> CoreConsumes = new(StringComparer.Ordinal)
	{
		"pos", "posgap", "ready", "cmd", "map/req", "map/up", "replays/req", "track/req", "radar/req", "arrival", "crew", "ack", "party/req", "event/req"
	};

	private readonly CoreOptions _options;
	private readonly RacerRegistry _racers;
	private readonly CoreHub _hub;
	private readonly X509Certificate2 _certificate;
	private readonly ILogger<BrokerHost> _log;
	private MqttServer? _server;
	private Timer? _tick;

	public BrokerHost(CoreOptions options, RacerRegistry racers, CoreHub hub, CertificateStore certificates, ILogger<BrokerHost> log)
	{
		_options = options;
		_racers = racers;
		_hub = hub;
		_certificate = certificates.Certificate;
		_log = log;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		var builder = new MqttServerOptionsBuilder()
			.WithEncryptedEndpoint()
			.WithEncryptedEndpointPort(_options.MqttTlsPort)
			.WithEncryptionCertificate(_certificate)
			.WithEncryptionSslProtocol(System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13)
			.WithMaxPendingMessagesPerClient(2000);
		builder = _options.MqttPlainPort > 0
			? builder.WithDefaultEndpoint().WithDefaultEndpointPort(_options.MqttPlainPort).WithDefaultEndpointBoundIPAddress(IPAddress.Loopback)
			: builder.WithoutDefaultEndpoint();
		if (!System.Net.Sockets.Socket.OSSupportsIPv6)
		{
			// Some VPS images have IPv6 switched off; listening on it would stop the Core from starting.
			builder = builder.WithEncryptedEndpointBoundIPV6Address(IPAddress.None).WithDefaultEndpointBoundIPV6Address(IPAddress.None);
		}

		_server = new MqttServerFactory().CreateMqttServer(builder.Build());
		_server.ValidatingConnectionAsync += ValidateAsync;
		_server.ClientConnectedAsync += e => { _hub.Connected(e.UserName); return Task.CompletedTask; };
		_server.ClientDisconnectedAsync += e => { if (e.UserName != null) _hub.Disconnected(e.UserName); return Task.CompletedTask; };
		_server.InterceptingPublishAsync += InterceptPublishAsync;
		_server.InterceptingSubscriptionAsync += InterceptSubscriptionAsync;
		_hub.Deliver = DeliverAsync;
		await _server.StartAsync();

		var period = TimeSpan.FromSeconds(1.0 / Math.Clamp(_options.LiveFrameHz, 1, 20));
		_tick = new Timer(_ => SafeTick(), null, period, period);
		_log.LogInformation("MQTT listening on TLS port {Port}{Plain}", _options.MqttTlsPort,
			_options.MqttPlainPort > 0 ? $" and plain port {_options.MqttPlainPort} (loopback only)" : "");
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		_tick?.Dispose();
		if (_server != null) await _server.StopAsync();
	}

	private void SafeTick()
	{
		try { _hub.Tick(); }
		catch (Exception ex) { _log.LogError(ex, "tick failed"); }
	}

	private Task ValidateAsync(ValidatingConnectionEventArgs e)
	{
		// The app connects with client id = username = its UUID, and its key as the password.
		if (!string.Equals(e.ClientId, e.UserName, StringComparison.OrdinalIgnoreCase) || !_racers.Verify(e.UserName, e.Password))
		{
			e.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
			_log.LogInformation("refused a connection for {User}", e.UserName ?? "(nobody)");
			return Task.CompletedTask;
		}
		e.ReasonCode = MqttConnectReasonCode.Success;
		return Task.CompletedTask;
	}

	private Task InterceptPublishAsync(InterceptingPublishEventArgs e)
	{
		if (e.ClientId == "" || e.ClientId == null) return Task.CompletedTask; // injected by the Core itself
		var topic = e.ApplicationMessage.Topic;
		var prefix = "racer/" + e.UserName + "/";
		if (!topic.StartsWith(prefix, StringComparison.Ordinal) || !RacerPublishes.Contains(topic[prefix.Length..]))
		{
			e.ProcessPublish = false;
			_log.LogDebug("{User} may not publish on {Topic}", e.UserName, topic);
			return Task.CompletedTask;
		}
		var kind = topic[prefix.Length..];
		var payload = e.ApplicationMessage.Payload;
		_hub.Inbound(e.UserName, kind, payload.IsSingleSegment ? payload.FirstSpan : payload.ToArray());
		if (CoreConsumes.Contains(kind)) e.ProcessPublish = false;
		return Task.CompletedTask;
	}

	private Task InterceptSubscriptionAsync(InterceptingSubscriptionEventArgs e)
	{
		var filter = e.TopicFilter.Topic;
		var uuid = e.UserName;
		bool allowed;
		if (filter.StartsWith("racer/" + uuid + "/", StringComparison.Ordinal) && !filter.Contains('+') && !filter.Contains('#'))
		{
			allowed = true;
		}
		else
		{
			var parts = filter.Split('/');
			allowed = parts.Length == 4 && parts[0] == "race" && Topics.IsValidScopeId(parts[2]) && (parts[1], parts[3]) switch
			{
				("p", "positions") => _hub.MayWatch(uuid, parts[2]),
				("g", "state") => _hub.MayFollow(uuid, parts[2]),
				_ => false
			};
		}
		if (!allowed)
		{
			e.ProcessSubscription = false;
			e.Response.ReasonCode = MqttSubscribeReasonCode.NotAuthorized;
			_log.LogDebug("{User} may not subscribe to {Filter}", uuid, filter);
		}
		return Task.CompletedTask;
	}

	private async Task DeliverAsync(IReadOnlyList<Outbound> messages)
	{
		if (_server == null) return;
		foreach (var m in messages)
		{
			var message = new MqttApplicationMessageBuilder()
				.WithTopic(m.Topic)
				.WithPayload(m.Payload)
				.WithRetainFlag(m.Retain)
				.WithQualityOfServiceLevel(m.Reliable ? MqttQualityOfServiceLevel.AtLeastOnce : MqttQualityOfServiceLevel.AtMostOnce)
				.Build();
			await _server.InjectApplicationMessage(new InjectedMqttApplicationMessage(message) { SenderClientId = "" });
		}
	}
}
