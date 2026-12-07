using Uplink.Protocol;
using Uplink.Core.Storage;

namespace Uplink.Core.Lobbies;

public sealed class LobbyMemberRecord
{
	public string Uuid { get; set; } = "";
	public bool MayPublish { get; set; } = true;
	public string? Colour { get; set; }
	public MarkerShape? Shape { get; set; }
	public DateTime JoinedUtc { get; set; }
}

public sealed class Lobby
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string LeadUuid { get; set; } = "";
	public List<LobbyMemberRecord> Members { get; set; } = [];
	public LobbyLiveView LiveView { get; set; } = LobbyLiveView.Everyone;
	public bool CollectRuns { get; set; }
	public bool PublishConsent { get; set; }
	/// <summary>Set when the lobby belongs to an Interstellar event, so the website can group its races.</summary>
	public string? EventId { get; set; }
	public DateTime CreatedUtc { get; set; }

	public bool Has(string uuid) => LeadUuid == uuid || Members.Any(m => m.Uuid == uuid);
	public LobbyMemberRecord? Member(string uuid) => Members.FirstOrDefault(m => m.Uuid == uuid);
	public IEnumerable<string> Everyone() => Members.Select(m => m.Uuid).Prepend(LeadUuid).Distinct();
}

public sealed class LobbyFile
{
	public List<Lobby> Lobbies { get; set; } = [];
}

/// <summary>Lobbies ("partitions" on the wire): a lead and the racers they invited, racing each other.</summary>
public sealed class LobbyStore
{
	public const int MaxLobbiesPerLead = 5;
	public const int MaxMembers = 64;
	private readonly JsonFile<LobbyFile> _file;
	private readonly Dictionary<string, Lobby> _lobbies = new(StringComparer.Ordinal);

	public LobbyStore(CoreOptions options)
	{
		_file = new JsonFile<LobbyFile>(options.PathIn("lobbies.json"));
		foreach (var lobby in _file.Load().Lobbies) _lobbies[lobby.Id] = lobby;
	}

	/// <summary>Callers hold <see cref="CoreHub"/>'s lock; this type is not thread-safe on its own.</summary>
	public IEnumerable<Lobby> All => _lobbies.Values;

	public Lobby? Find(string? id) => id == null ? null : _lobbies.GetValueOrDefault(id);

	public IEnumerable<Lobby> Of(string uuid) => _lobbies.Values.Where(l => l.Has(uuid));

	public Lobby Create(string leadUuid, string name)
	{
		var lobby = new Lobby
		{
			Id = Guid.NewGuid().ToString("N"),
			Name = name,
			LeadUuid = leadUuid,
			CreatedUtc = DateTime.UtcNow
		};
		_lobbies[lobby.Id] = lobby;
		Save();
		return lobby;
	}

	public void Remove(string id)
	{
		_lobbies.Remove(id);
		Save();
	}

	public void Save() => _file.Save(new LobbyFile { Lobbies = _lobbies.Values.OrderBy(l => l.CreatedUtc).ToList() });
}
