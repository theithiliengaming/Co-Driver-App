using System.Security.Cryptography;
using System.Text;
using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.Events;

/// <summary>
/// A coordinator key: the first person to enter it becomes a coordinator (staff), a moderator (lead) or the owner, and
/// the key stays theirs - entering it again, on any PC, signs them back in as the same person. It works until the
/// owner (or, for staff, a moderator) revokes it. An unused key lapses after 30 days. Only its hash is kept.
/// </summary>
public sealed class CoordinatorKeyRecord
{
	public string Hash { get; set; } = "";
	/// <summary>The last four characters, so a key can be recognised in a list without being stored.</summary>
	public string Ends { get; set; } = "";
	public bool Lead { get; set; }
	/// <summary>Makes whoever uses it the server's owner (only the admin API makes these).</summary>
	public bool Owner { get; set; }
	public DateTime? RevokedUtc { get; set; }
	/// <summary>Who it was made for (a note), until it is used.</summary>
	public string? Label { get; set; }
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
	/// <param name="forUuid">A new key for someone who already has an account: it is theirs from the start.</param>
	public string Make(bool lead, string madeBy, bool owner = false, string? label = null, string? forUuid = null)
	{
		var key = CoordinatorKeys.New();
		lock (_gate)
		{
			_keys.Add(new CoordinatorKeyRecord
			{
				Hash = HashOf(key), Ends = key[^4..], Lead = lead || owner, Owner = owner, MadeBy = madeBy, MadeUtc = DateTime.UtcNow, Label = label,
				UsedBy = forUuid, UsedUtc = forUuid == null ? null : DateTime.UtcNow
			});
			Save();
		}
		return CoordinatorKeys.Format(key);
	}

	/// <summary>The key that was typed, if it works: unused (and under 30 days old) or already someone's, and not revoked.</summary>
	public CoordinatorKeyRecord? Find(string? typed)
	{
		var key = CoordinatorKeys.Normalise(typed);
		if (key == null) return null;
		var hash = HashOf(key);
		lock (_gate)
			return _keys.FirstOrDefault(k => k.Hash == hash && k.RevokedUtc == null && (k.UsedBy != null || DateTime.UtcNow - k.MadeUtc <= Lifetime));
	}

	/// <summary>Whether a key would work.</summary>
	public bool Usable(string? typed) => Find(typed) != null;

	/// <summary>Makes an unused key someone's.</summary>
	public bool Bind(CoordinatorKeyRecord record, string uuid)
	{
		lock (_gate)
		{
			if (record.UsedBy != null || record.RevokedUtc != null) return false;
			record.UsedBy = uuid;
			record.UsedUtc = DateTime.UtcNow;
			Save();
			if (record.Lead && File.Exists(FirstKeyPath)) File.Delete(FirstKeyPath);
			return true;
		}
	}

	/// <summary>The keys that belong to someone.</summary>
	public List<CoordinatorKeyRecord> Of(string uuid)
	{
		lock (_gate) return _keys.Where(k => k.UsedBy == uuid && k.RevokedUtc == null).ToList();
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

	/// <summary>Stops a key working (used or not). False when there is no such active key.</summary>
	public bool Revoke(string id)
	{
		lock (_gate)
		{
			var record = _keys.FirstOrDefault(k => k.Id == id && k.RevokedUtc == null);
			if (record == null) return false;
			record.RevokedUtc = DateTime.UtcNow;
			Save();
			return true;
		}
	}

	private static string HashOf(string key) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes("coordinator:" + key)));

	private void Save() => _file.Save(new CoordinatorKeyFile { Keys = _keys });
}
