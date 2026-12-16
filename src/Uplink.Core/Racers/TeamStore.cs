using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.Racers;

/// <summary>A racing team: a captain and members who joined with its invite key (Account ▸ Teams).</summary>
public sealed class Team
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string CaptainUuid { get; set; } = "";
	public List<string> Members { get; set; } = [];
	/// <summary>The invite key (8 characters, see TeamKeys); a new one stops the old working.</summary>
	public string Key { get; set; } = "";
	public DateTime CreatedUtc { get; set; }

	public bool Has(string uuid) => CaptainUuid == uuid || Members.Contains(uuid);
	public IEnumerable<string> Everyone() => Members.Prepend(CaptainUuid).Distinct();
}

public sealed class TeamFile
{
	public List<Team> Teams { get; set; } = [];
}

/// <summary>Teams, kept in teams.json in the data folder.</summary>
public sealed class TeamStore
{
	public const int MaxMembers = 12;
	public const int MaxTeamsPerRacer = 10;

	private readonly JsonFile<TeamFile> _file;
	private readonly List<Team> _teams;

	public TeamStore(CoreOptions options)
	{
		_file = new JsonFile<TeamFile>(options.PathIn("teams.json"));
		_teams = _file.Load().Teams;
	}

	public IReadOnlyList<Team> All => _teams;
	public Team? Find(string? id) => id == null ? null : _teams.FirstOrDefault(t => t.Id == id);
	public Team? ByKey(string? typed) => TeamKeys.Normalise(typed) is { } key ? _teams.FirstOrDefault(t => t.Key == key) : null;
	public IEnumerable<Team> Of(string uuid) => _teams.Where(t => t.Has(uuid));

	public Team Create(string captain, string name)
	{
		var team = new Team { Id = Guid.NewGuid().ToString("N")[..12], Name = name, CaptainUuid = captain, Key = TeamKeys.New(), CreatedUtc = DateTime.UtcNow };
		_teams.Add(team);
		Save();
		return team;
	}

	public void Remove(Team team)
	{
		_teams.Remove(team);
		Save();
	}

	public void Save() => _file.Save(new TeamFile { Teams = _teams });
}
