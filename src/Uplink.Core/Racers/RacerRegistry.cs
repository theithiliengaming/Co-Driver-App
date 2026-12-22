using System.Security.Cryptography;
using System.Text;
using Uplink.Core.Storage;

namespace Uplink.Core.Racers;

public sealed class Racer
{
	public string Uuid { get; set; } = "";
	public string RsiHandle { get; set; } = "";
	public string DisplayName { get; set; } = "";
	public string DiscordHandle { get; set; } = "";
	/// <summary>The member id from the website, so the site can find a racer again.</summary>
	public string? WebsiteMemberId { get; set; }
	public string KeySalt { get; set; } = "";
	public string KeyHash { get; set; } = "";
	public bool Enabled { get; set; } = true;
	public DateTime CreatedUtc { get; set; }
	public DateTime? LastSeenUtc { get; set; }
	/// <summary>Joined a party with its key, without signing up: may only be in that party. Removed when they leave it.</summary>
	public bool Guest { get; set; }
	/// <summary>May make and run events from Co-Driver (set by a coordinator key).</summary>
	public bool Coordinator { get; set; }
	/// <summary>A coordinator who may also hand out coordinator keys and remove coordinators.</summary>
	public bool LeadCoordinator { get; set; }
	/// <summary>The owner of this server's Race Control: the highest admin. One at most; can't be removed by anyone else.</summary>
	public bool Owner { get; set; }
	public string? LastVersion { get; set; }
	/// <summary>Extra logins for this account, one per PC that signed in with a coordinator key (so signing in elsewhere doesn't sign the others out).</summary>
	public List<DeviceLogin> Devices { get; set; } = [];
	/// <summary>Moderators and the owner: their passphrase, as PBKDF2-SHA256 (never the passphrase itself).</summary>
	public string? PassphraseSalt { get; set; }
	public string? PassphraseHash { get; set; }
	public bool HasPassphrase => !string.IsNullOrEmpty(PassphraseHash);
}

public sealed class DeviceLogin
{
	public string Salt { get; set; } = "";
	public string Hash { get; set; } = "";
	public DateTime CreatedUtc { get; set; }
	/// <summary>The coordinator key it was signed in with.</summary>
	public string? ViaKey { get; set; }
}

public sealed class RacerFile
{
	public List<Racer> Racers { get; set; } = [];
}

public sealed record Registration(Racer Racer, string Key, string Pairing);

/// <summary>
/// Who may connect. Each racer has a UUID and a random key; the Core keeps only a salted hash of
/// the key. The key is shown once, inside the pairing string the racer pastes into Uplink.
/// The keys are 256 random bits, so one SHA-256 round is enough - there is nothing to guess.
/// </summary>
public sealed class RacerRegistry
{
	private readonly JsonFile<RacerFile> _file;
	private readonly Dictionary<string, Racer> _byUuid = new(StringComparer.OrdinalIgnoreCase);
	private readonly object _gate = new();
	private readonly Func<string> _fingerprint;

	public RacerRegistry(CoreOptions options, Func<string> fingerprint)
	{
		_fingerprint = fingerprint;
		_file = new JsonFile<RacerFile>(options.PathIn("racers.json"));
		foreach (var racer in _file.Load().Racers) _byUuid[racer.Uuid] = racer;
	}

	public event Action<Racer>? Changed;

	/// <summary>
	/// Raises <see cref="Changed"/> - always after this list's own lock is let go. The hub takes its lock and then this one, so
	/// calling the hub from inside this lock could leave each waiting for the other, and the whole server stuck.
	/// </summary>
	private void Tell(Racer? racer) { if (racer != null) Changed?.Invoke(racer); }

	public IReadOnlyList<Racer> All { get { lock (_gate) return _byUuid.Values.ToList(); } }

	public Racer? Find(string? uuid)
	{
		if (uuid == null) return null;
		lock (_gate) return _byUuid.GetValueOrDefault(uuid);
	}

	public Racer? FindByHandle(string? handle)
	{
		if (string.IsNullOrWhiteSpace(handle)) return null;
		lock (_gate) return _byUuid.Values.FirstOrDefault(r => string.Equals(r.RsiHandle, handle.Trim(), StringComparison.OrdinalIgnoreCase));
	}

	public Racer? FindByMember(string? memberId)
	{
		if (string.IsNullOrWhiteSpace(memberId)) return null;
		lock (_gate) return _byUuid.Values.FirstOrDefault(r => r.WebsiteMemberId == memberId);
	}

	public static string? ProblemWithHandle(string? handle)
	{
		if (string.IsNullOrWhiteSpace(handle)) return "an RSI handle is required";
		var h = handle.Trim();
		if (h.Length is < 3 or > 60) return "an RSI handle is 3 to 60 characters";
		if (!h.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-')) return "an RSI handle is letters, digits, '_' and '-'";
		return null;
	}

	public (Registration? Done, string? Error) Register(string rsiHandle, string? displayName, string? memberId)
	{
		var problem = ProblemWithHandle(rsiHandle);
		if (problem != null) return (null, problem);
		Racer? changed = null;
		try { lock (_gate)
		{
			if (FindByHandle(rsiHandle) is { } existing) return (null, $"{existing.RsiHandle} is already registered");
			if (memberId != null && FindByMember(memberId) != null) return (null, "this website member already has a racer");
			var racer = new Racer
			{
				Uuid = Guid.NewGuid().ToString("D"),
				RsiHandle = rsiHandle.Trim(),
				DisplayName = string.IsNullOrWhiteSpace(displayName) ? rsiHandle.Trim() : displayName.Trim(),
				WebsiteMemberId = memberId,
				CreatedUtc = DateTime.UtcNow
			};
			var key = NewKey(racer);
			_byUuid[racer.Uuid] = racer;
			SaveLocked();
			changed = racer;
			return (new Registration(racer, key, PairingFor(racer, key)), null);
		} }
		finally { Tell(changed); }
	}

	/// <summary>
	/// A guest account for someone joining a party with its key: a made-up handle, their chosen name, and a key.
	/// </summary>
	public Registration RegisterGuest(string displayName)
	{
		Racer? changed = null;
		try { lock (_gate)
		{
			string handle;
			do handle = "guest-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(3)).ToLowerInvariant();
			while (_byUuid.Values.Any(r => string.Equals(r.RsiHandle, handle, StringComparison.OrdinalIgnoreCase)));
			var racer = new Racer
			{
				Uuid = Guid.NewGuid().ToString("D"),
				RsiHandle = handle,
				DisplayName = displayName.Trim(),
				Guest = true,
				CreatedUtc = DateTime.UtcNow
			};
			var key = NewKey(racer);
			_byUuid[racer.Uuid] = racer;
			SaveLocked();
			changed = racer;
			return new Registration(racer, key, PairingFor(racer, key));
		} }
		finally { Tell(changed); }
	}

	/// <summary>Removes a guest account (they left their party). Racers with a real account are never removed here.</summary>
	/// <summary>
	/// An account for someone who has none yet and is not a website member (a coordinator, from their key): a handle made
	/// from their name, kept unique.
	/// </summary>
	public Registration RegisterNamed(string displayName)
	{
		Racer? changed = null;
		try { lock (_gate)
		{
			var stem = new string(displayName.Trim().Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' ? c : '_').ToArray()).Trim('_');
			if (stem.Length < 3) stem = "coordinator";
			if (stem.Length > 50) stem = stem[..50];
			var handle = stem;
			while (_byUuid.Values.Any(r => string.Equals(r.RsiHandle, handle, StringComparison.OrdinalIgnoreCase)))
				handle = stem + "-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(2)).ToLowerInvariant();
			var racer = new Racer
			{
				Uuid = Guid.NewGuid().ToString("D"),
				RsiHandle = handle,
				DisplayName = displayName.Trim(),
				CreatedUtc = DateTime.UtcNow
			};
			var key = NewKey(racer);
			_byUuid[racer.Uuid] = racer;
			SaveLocked();
			changed = racer;
			return new Registration(racer, key, PairingFor(racer, key));
		} }
		finally { Tell(changed); }
	}

	/// <summary>Makes someone the server's owner (a lead coordinator above the rest); whoever held it before stays a lead.</summary>
	public bool SetOwner(string uuid)
	{
		Racer? changed = null;
		try { lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return false;
			foreach (var other in _byUuid.Values.Where(r => r.Owner && r.Uuid != uuid)) other.Owner = false;
			racer.Owner = true;
			racer.Coordinator = true;
			racer.LeadCoordinator = true;
			racer.Guest = false;
			SaveLocked();
			changed = racer;
			return true;
		} }
		finally { Tell(changed); }
	}

	/// <summary>Makes someone a coordinator (or a lead coordinator), or takes it away. A guest becomes a full account.</summary>
	public bool SetCoordinator(string uuid, bool coordinator, bool lead)
	{
		Racer? changed = null;
		try { lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return false;
			racer.Coordinator = coordinator;
			racer.LeadCoordinator = coordinator && (lead || racer.Owner);
			if (!coordinator) racer.Owner = false;
			if (coordinator) racer.Guest = false;
			SaveLocked();
			changed = racer;
			return true;
		} }
		finally { Tell(changed); }
	}

	public bool RemoveGuest(string uuid)
	{
		lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer) || !racer.Guest) return false;
			_byUuid.Remove(uuid);
			SaveLocked();
			return true;
		}
	}

	/// <summary>Issues a new key; the old one stops working at the next connection.</summary>
	public Registration? RotateKey(string uuid)
	{
		lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return null;
			var key = NewKey(racer);
			SaveLocked();
			return new Registration(racer, key, PairingFor(racer, key));
		}
	}

	public bool SetEnabled(string uuid, bool enabled)
	{
		Racer? changed = null;
		try { lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return false;
			racer.Enabled = enabled;
			SaveLocked();
			changed = racer;
			return true;
		} }
		finally { Tell(changed); }
	}

	public bool SetDiscord(string uuid, string discordHandle)
	{
		lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return false;
			racer.DiscordHandle = discordHandle.Trim();
			SaveLocked();
			return true;
		}
	}

	public bool Rename(string uuid, string displayName)
	{
		Racer? changed = null;
		try { lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer) || string.IsNullOrWhiteSpace(displayName)) return false;
			racer.DisplayName = displayName.Trim();
			SaveLocked();
			changed = racer;
			return true;
		} }
		finally { Tell(changed); }
	}

	public bool Verify(string? uuid, string? key)
	{
		if (uuid == null || key == null) return false;
		Racer? racer;
		lock (_gate) racer = _byUuid.GetValueOrDefault(uuid);
		if (racer == null || !racer.Enabled) return false;
		var expected = Convert.FromBase64String(racer.KeyHash);
		if (CryptographicOperations.FixedTimeEquals(expected, Hash(racer.KeySalt, key))) return true;
		List<DeviceLogin> devices;
		lock (_gate) devices = racer.Devices.ToList();
		return devices.Any(d => CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(d.Hash), Hash(d.Salt, key)));
	}

	public const int PassphraseIterations = 210_000;

	/// <summary>Sets someone's passphrase (null clears it: the server owner's reset).</summary>
	public bool SetPassphrase(string uuid, string? passphrase)
	{
		lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return false;
			if (passphrase == null)
			{
				racer.PassphraseSalt = null;
				racer.PassphraseHash = null;
			}
			else
			{
				var salt = RandomNumberGenerator.GetBytes(16);
				racer.PassphraseSalt = Convert.ToBase64String(salt);
				racer.PassphraseHash = Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(passphrase), salt, PassphraseIterations, HashAlgorithmName.SHA256, 32));
			}
			SaveLocked();
			return true;
		}
	}

	/// <summary>Whether this is their passphrase (true when they have none).</summary>
	public bool CheckPassphrase(string uuid, string? passphrase)
	{
		Racer? racer;
		lock (_gate) racer = _byUuid.GetValueOrDefault(uuid);
		if (racer == null) return false;
		if (!racer.HasPassphrase) return true;
		if (string.IsNullOrEmpty(passphrase)) return false;
		var got = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(passphrase), Convert.FromBase64String(racer.PassphraseSalt!), PassphraseIterations, HashAlgorithmName.SHA256, 32);
		return CryptographicOperations.FixedTimeEquals(got, Convert.FromBase64String(racer.PassphraseHash!));
	}

	/// <summary>A new login for this account on another PC (its other logins keep working). Returns the pairing string.</summary>
	public string? AddDevice(string uuid, string? viaKey)
	{
		lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return null;
			var key = Base64Url(RandomNumberGenerator.GetBytes(32));
			var salt = Base64Url(RandomNumberGenerator.GetBytes(16));
			racer.Devices.Add(new DeviceLogin { Salt = salt, Hash = Convert.ToBase64String(Hash(salt, key)), CreatedUtc = DateTime.UtcNow, ViaKey = viaKey });
			if (racer.Devices.Count > 20) racer.Devices.RemoveAt(0);
			SaveLocked();
			return PairingFor(racer, key);
		}
	}

	public void Seen(string uuid, string? version)
	{
		lock (_gate)
		{
			if (!_byUuid.TryGetValue(uuid, out var racer)) return;
			racer.LastSeenUtc = DateTime.UtcNow;
			if (version != null) racer.LastVersion = version;
			SaveLocked();
		}
	}

	public string PairingFor(Racer racer, string key) => $"{racer.Uuid}:{key}:{_fingerprint()}";

	private static string NewKey(Racer racer)
	{
		var key = Base64Url(RandomNumberGenerator.GetBytes(32));
		racer.KeySalt = Base64Url(RandomNumberGenerator.GetBytes(16));
		racer.KeyHash = Convert.ToBase64String(Hash(racer.KeySalt, key));
		return key;
	}

	private static byte[] Hash(string salt, string key) => SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + key));

	private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

	private void SaveLocked() => _file.Save(new RacerFile { Racers = _byUuid.Values.OrderBy(r => r.CreatedUtc).ToList() });
}
