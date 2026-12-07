using Uplink.Core.Storage;

namespace Uplink.Core.Events;

/// <summary>An Interstellar eSports event as the website shows it: when, where, which tracks.</summary>
public sealed class RaceEvent
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string? Description { get; set; }
	public DateTime StartsUtc { get; set; }
	public DateTime? EndsUtc { get; set; }
	/// <summary>Star system, e.g. "Nyx", "Stanton", "Pyro".</summary>
	public string? System { get; set; }
	public List<Guid> MapIds { get; set; } = [];
	public string? SignupUrl { get; set; }
	public string? StreamUrl { get; set; }
	public bool Published { get; set; } = true;
	public DateTime CreatedUtc { get; set; }
}

public sealed class EventFile
{
	public List<RaceEvent> Events { get; set; } = [];
}

public sealed class EventStore
{
	private readonly JsonFile<EventFile> _file;
	private readonly List<RaceEvent> _events;
	private readonly object _gate = new();

	public EventStore(CoreOptions options)
	{
		_file = new JsonFile<EventFile>(options.PathIn("events.json"));
		_events = _file.Load().Events;
	}

	public IReadOnlyList<RaceEvent> List(bool includeUnpublished)
	{
		lock (_gate) return _events.Where(e => includeUnpublished || e.Published).OrderBy(e => e.StartsUtc).ToList();
	}

	public RaceEvent? Find(string id)
	{
		lock (_gate) return _events.FirstOrDefault(e => e.Id == id);
	}

	public RaceEvent Upsert(RaceEvent incoming)
	{
		lock (_gate)
		{
			var existing = string.IsNullOrEmpty(incoming.Id) ? null : _events.FirstOrDefault(e => e.Id == incoming.Id);
			if (existing != null) _events.Remove(existing);
			if (string.IsNullOrEmpty(incoming.Id)) incoming.Id = Guid.NewGuid().ToString("N")[..12];
			incoming.CreatedUtc = existing?.CreatedUtc ?? DateTime.UtcNow;
			_events.Add(incoming);
			_file.Save(new EventFile { Events = _events });
			return incoming;
		}
	}

	public bool Delete(string id)
	{
		lock (_gate)
		{
			var removed = _events.RemoveAll(e => e.Id == id) > 0;
			if (removed) _file.Save(new EventFile { Events = _events });
			return removed;
		}
	}
}
