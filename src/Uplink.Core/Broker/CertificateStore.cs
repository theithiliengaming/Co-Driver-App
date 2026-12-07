using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Uplink.Protocol;

namespace Uplink.Core.Broker;

/// <summary>
/// The certificate the MQTT port presents. Uplink does not trust it through a certificate authority;
/// it pins its SHA-256 fingerprint, which travels inside every pairing string and in the app's Cores
/// list. So the certificate is made once, kept for ten years, and never replaced by a renewal - a new
/// certificate means every racer needs a new pairing string.
/// </summary>
public sealed class CertificateStore
{
	public X509Certificate2 Certificate { get; }

	/// <summary>64 hex characters, as the app's pairing strings carry it.</summary>
	public string Fingerprint { get; }

	public CertificateStore(CoreOptions options, ILogger<CertificateStore> log)
	{
		var path = Path.GetFullPath(options.CertificatePath);
		if (!File.Exists(path))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
			var request = new CertificateRequest($"CN={options.PublicHost}", key, HashAlgorithmName.SHA256);
			var san = new SubjectAlternativeNameBuilder();
			san.AddDnsName(options.PublicHost);
			request.CertificateExtensions.Add(san.Build());
			request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, critical: true));
			request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension([new Oid("1.3.6.1.5.5.7.3.1")], critical: false));
			using var made = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(10));
			File.WriteAllBytes(path, made.Export(X509ContentType.Pfx, options.CertificatePassword));
			log.LogWarning("Made a new MQTT certificate at {Path}. Back it up: racers' pairing strings pin it.", path);
		}
		Certificate = X509CertificateLoader.LoadPkcs12FromFile(path, options.CertificatePassword, X509KeyStorageFlags.Exportable);
		Fingerprint = TlsTrust.FingerprintOf(Certificate);
		log.LogInformation("MQTT certificate fingerprint {Fingerprint}", Fingerprint);
	}
}
