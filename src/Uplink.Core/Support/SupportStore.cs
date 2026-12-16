using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.Support;

public sealed class SupportFile
{
	public List<SupportTicket> Tickets { get; set; } = [];
}

/// <summary>Support requests sent from Co-Driver, kept in support.json in the data folder.</summary>
public sealed class SupportStore
{
	/// <summary>One person can have this many open requests at once (a guard against floods).</summary>
	public const int MaxOpenPerRacer = 3;

	private readonly JsonFile<SupportFile> _file;
	private readonly List<SupportTicket> _tickets;

	public SupportStore(CoreOptions options)
	{
		_file = new JsonFile<SupportFile>(options.PathIn("support.json"));
		_tickets = _file.Load().Tickets;
	}

	public IReadOnlyList<SupportTicket> Open => _tickets.Where(t => t.Open).OrderByDescending(t => t.CreatedUtc).ToList();

	public IReadOnlyList<SupportTicket> Of(string uuid) => _tickets.Where(t => t.Uuid == uuid).OrderByDescending(t => t.CreatedUtc).Take(10).ToList();

	public SupportTicket? Find(string? id) => id == null ? null : _tickets.FirstOrDefault(t => t.Id == id);

	public SupportTicket Add(SupportTicket ticket)
	{
		ticket.Id = Guid.NewGuid().ToString("N")[..10];
		_tickets.Add(ticket);
		// Keep the file small: closed requests older than 180 days go.
		_tickets.RemoveAll(t => !t.Open && t.ClosedUtc is { } c && (DateTime.UtcNow - c).TotalDays > 180);
		Save();
		return ticket;
	}

	public void Save() => _file.Save(new SupportFile { Tickets = _tickets });
}
