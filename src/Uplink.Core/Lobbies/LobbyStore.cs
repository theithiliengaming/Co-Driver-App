using Uplink.Protocol;
using Uplink.Core.Storage;

namespace Uplink.Core.Lobbies;

public sealed class LobbyMemberRecord
{
	public string Uuid { get; set; } = "";
	public bool MayPublish { get; set; } = true;
	/// <summary>Party: the role the host gave them (Driver, Co-Driver, Support, Security, Media, Spectator).</summary>
	public string? Role { get; set; }
	/// <summary>Party: the name they go by in the party (their account name when empty).</summary>
	public string? Nickname { get; set; }
	public string? Colour { get; set; }
	public MarkerShape? Shape { get; set; }
	public DateTime JoinedUtc { get; set; }
}

/// <summary>A driver's start in a staggered event: their own race group and start position.</summary>
public sealed class StartSlot
{
	public string Uuid { get; set; } = "";
	public string GroupId { get; set; } = "";
	public int Order { get; set; }
	public DateTime? StartUtc { get; set; }
	/// <summary>Team events: the team's members (Uuid is the team's stand-in), so they follow this start group.</summary>
	public List<string> Members { get; set; } = [];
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
	/// <summary>Staggered events only: one race group per driver.</summary>
	public List<StartSlot> Slots { get; set; } = [];
	public DateTime CreatedUtc { get; set; }
	/// <summary>A party (made from the app, joined with its key) rather than a racing lobby.</summary>
	public bool Party { get; set; }
	/// <summary>Party: the join key (8 characters, see PartyKeys).</summary>
	public string? PartyKey { get; set; }
	/// <summary>Party: how many people it may hold, host included.</summary>
	public int MaxSize { get; set; } = 8;
	/// <summary>Party: the course the host set for party races (null = none).</summary>
	public EventCourse? PartyCourse { get; set; }

	/// <summary>The race group this racer follows in this lobby.</summary>
	public string GroupFor(string uuid) => Slots.FirstOrDefault(s => s.Uuid == uuid || s.Members.Contains(uuid))?.GroupId ?? Id;

	public IEnumerable<string> Groups() => Slots.Count > 0 ? Slots.Select(s => s.GroupId) : [Id];

	public bool Has(string uuid) => LeadUuid == uuid || Members.Any(m => m.Uuid == uuid);
	public LobbyMemberRecord? Member(string uuid) => Members.FirstOrDefault(m => m.Uuid == uuid);
	public IEnumerable<string> Everyone() => Members.Select(m => m.Uuid).Prepend(LeadUuid).Where(u => u.Length > 0).Distinct();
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

	/// <summary>The lobby a race group belongs to.</summary>
	public Lobby? OfGroup(string groupId) => _lobbies.GetValueOrDefault(groupId) ?? _lobbies.Values.FirstOrDefault(l => l.Slots.Any(s => s.GroupId == groupId));

	public Lobby Create(string leadUuid, string name, string? eventId = null)
	{
		var lobby = new Lobby
		{
			Id = Guid.NewGuid().ToString("N"),
			Name = name,
			LeadUuid = leadUuid,
			EventId = eventId,
			LiveView = eventId == null ? LobbyLiveView.Everyone : LobbyLiveView.Nobody,
			PublishConsent = eventId != null,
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
