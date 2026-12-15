using System.Security.Cryptography;
using System.Text;
using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.Events;

/// <summary>A coordinator key: used once, by whoever enters it first, to become a coordinator. Only its hash is kept.</summary>
public sealed class CoordinatorKeyRecord
{
	public string Hash { get; set; } = "";
	/// <summary>The last four characters, so a key can be recognised in a list without being stored.</summary>
	public string Ends { get; set; } = "";
	public bool Lead { get; set; }
	/// <summary>Makes whoever uses it the server's owner (only the admin API makes these).</summary>
	public bool Owner { get; set; }
	public DateTime? RevokedUtc { get; set; }
	public string Id => Hash.Length >= 10 ? new string(Hash.Where(char.IsLetterOrDigit).Take(10).ToArray()) : Hash;
	public string MadeBy { get; set; } = "";
	public DateTime MadeUtc { get; set; }
	public string? UsedBy { get; set; }
	public DateTime? UsedUtc { get; set; }
}

public sealed class CoordinatorKeyFile
{
	public List<CoordinatorKeyRecord> Keys { get; set; } = [];
}

/// <summary>
/// Coordinator keys on disk (coordinator-keys.json). The first one - a lead key, for the server's owner - is made when
/// the server starts with no coordinators, and written to first-coordinator-key.txt in the data folder.
/// </summary>
public sealed class CoordinatorKeyStore
{
	public const string FirstKeyFile = "first-coordinator-key.txt";
	public static readonly TimeSpan Lifetime = TimeSpan.FromDays(30);

	private readonly JsonFile<CoordinatorKeyFile> _file;
	private readonly List<CoordinatorKeyRecord> _keys;
	private readonly CoreOptions _options;
	private readonly object _gate = new();

	public CoordinatorKeyStore(CoreOptions options)
	{
		_options = options;
		_file = new JsonFile<CoordinatorKeyFile>(options.PathIn("coordinator-keys.json"));
		_keys = _file.Load().Keys;
	}

	public string FirstKeyPath => _options.PathIn(FirstKeyFile);

	/// <summary>Makes a key; returns it formatted (CO-XXXX-XXXX-XXXX). It is not kept, only its hash.</summary>
	public string Make(bool lead, string madeBy, bool owner = false)
	{
		var key = CoordinatorKeys.New();
		lock (_gate)
		{
			_keys.Add(new CoordinatorKeyRecord { Hash = HashOf(key), Ends = key[^4..], Lead = lead || owner, Owner = owner, MadeBy = madeBy, MadeUtc = DateTime.UtcNow });
			Save();
		}
		return CoordinatorKeys.Format(key);
	}

	/// <summary>The unused key that was typed, without using it (null when it would not work).</summary>
	public CoordinatorKeyRecord? Peek(string? typed)
	{
		var key = CoordinatorKeys.Normalise(typed);
		if (key == null) return null;
		var hash = HashOf(key);
		lock (_gate) return _keys.FirstOrDefault(k => k.Hash == hash && k.UsedBy == null && k.RevokedUtc == null && DateTime.UtcNow - k.MadeUtc <= Lifetime);
	}

	/// <summary>Whether a key would work (without using it).</summary>
	public bool Usable(string? typed)
	{
		var key = CoordinatorKeys.Normalise(typed);
		if (key == null) return false;
		var hash = HashOf(key);
		lock (_gate) return _keys.Any(k => k.Hash == hash && k.UsedBy == null && k.RevokedUtc == null && DateTime.UtcNow - k.MadeUtc <= Lifetime);
	}

	/// <summary>Uses a key up for someone; null when it is not a key, already used, or too old.</summary>
	public CoordinatorKeyRecord? Redeem(string? typed, string uuid)
	{
		var key = CoordinatorKeys.Normalise(typed);
		if (key == null) return null;
		var hash = HashOf(key);
		lock (_gate)
		{
			var record = _keys.FirstOrDefault(k => CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(k.Hash), Encoding.ASCII.GetBytes(hash)));
			if (record == null || record.UsedBy != null || record.RevokedUtc != null || DateTime.UtcNow - record.MadeUtc > Lifetime) return null;
			record.UsedBy = uuid;
			record.UsedUtc = DateTime.UtcNow;
			Save();
			if (record.Lead && File.Exists(FirstKeyPath)) File.Delete(FirstKeyPath);
			return record;
		}
	}

	/// <summary>With no lead coordinator yet and no unused lead key, makes the first lead key and writes it to <see cref="FirstKeyFile"/>.</summary>
	public string? EnsureFirst(bool anyLead)
	{
		lock (_gate)
		{
			if (anyLead) return null;
			if (_keys.Any(k => k.Lead && k.UsedBy == null && DateTime.UtcNow - k.MadeUtc <= Lifetime) && File.Exists(FirstKeyPath)) return null;
		}
		var key = Make(lead: true, madeBy: "server");
		File.WriteAllText(FirstKeyPath, key + "\n");
		try { File.SetUnixFileMode(FirstKeyPath, UnixFileMode.UserRead | UnixFileMode.UserWrite); } catch (Exception) { /* not on Unix */ }
		return key;
	}

	/// <summary>The keys handed out, newest first.</summary>
	public List<CoordinatorKeyRecord> List(int max = 40)
	{
		lock (_gate) return _keys.OrderByDescending(k => k.MadeUtc).Take(max).ToList();
	}

	/// <summary>Stops an unused key working. False when there is no such unused key.</summary>
	public bool Revoke(string id)
	{
		lock (_gate)
		{
			var record = _keys.FirstOrDefault(k => k.Id == id && k.UsedBy == null && k.RevokedUtc == null);
			if (record == null) return false;
			record.RevokedUtc = DateTime.UtcNow;
			Save();
			return true;
		}
	}

	private static string HashOf(string key) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes("coordinator:" + key)));

	private void Save() => _file.Save(new CoordinatorKeyFile { Keys = _keys });
}
