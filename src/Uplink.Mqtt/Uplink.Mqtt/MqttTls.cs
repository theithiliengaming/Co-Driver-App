using System;
using System.Security.Authentication;
using MQTTnet;
using Uplink.Protocol;

namespace Uplink.Mqtt;

public static class MqttTls
{
	public static MqttClientOptionsBuilder WithPolicy(this MqttClientOptionsBuilder builder, TlsPolicy policy)
	{
		if (!policy.Enabled)
		{
			return builder;
		}
		return builder.WithTlsOptions((MqttClientTlsOptionsBuilder options) =>
		{
			options.UseTls();
			options.WithSslProtocols(SslProtocols.Tls12 | SslProtocols.Tls13);
			options.WithAllowUntrustedCertificates();
			options.WithIgnoreCertificateChainErrors();
			options.WithIgnoreCertificateRevocationErrors();
			string pinned = policy.Fingerprint;
			options.WithCertificateValidationHandler((pinned != null && pinned.Length > 0) ? ((Func<MqttClientCertificateValidationEventArgs, bool>)((MqttClientCertificateValidationEventArgs args) => TlsTrust.Matches(args.Certificate, pinned))) : ((Func<MqttClientCertificateValidationEventArgs, bool>)((MqttClientCertificateValidationEventArgs _) => true)));
		});
	}
}
