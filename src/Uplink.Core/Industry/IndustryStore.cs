using Uplink.Core.Storage;
using Uplink.Protocol;

namespace Uplink.Core.Industry;

public sealed class IndustryFile
{
	public List<IndustryEvent> Events { get; set; } = [];
}

/// <summary>Industry events (teams, runs, review) in industry.json; screenshots under industry/&lt;event&gt;/ in the data folder.
/// Callers hold <see cref="CoreHub"/>'s lock and call <see cref="Save"/> after a change.</summary>
public sealed class IndustryStore
{
	/// <summary>Biggest screenshot accepted (Star Citizen's 4K JPEGs are 2-4 MB).</summary>
	public const int MaxShotBytes = 12 * 1024 * 1024;
	public const int MaxRunsPerTeam = 500;
	public const int MaxTeams = 200;

	private readonly JsonFile<IndustryFile> _file;
	private readonly List<IndustryEvent> _events;
	private readonly CoreOptions _options;

	public IndustryStore(CoreOptions options)
	{
		_options = options;
		_file = new JsonFile<IndustryFile>(options.PathIn("industry.json"));
		_events = _file.Load().Events;
	}

	public IReadOnlyList<IndustryEvent> All => _events;

	public IndustryEvent? Find(string? id) => id == null ? null : _events.FirstOrDefault(e => e.Id == id);

	public IndustryEvent? ByKey(string? typed) => IndustryEvent.NormaliseKey(typed) is { } key ? _events.FirstOrDefault(e => e.Key == key && e.Phase != IndustryPhases.Final) : null;

	public void Add(IndustryEvent ev) { _events.Add(ev); Save(); }

	public void Remove(IndustryEvent ev)
	{
		_events.Remove(ev);
		try { var dir = ShotFolder(ev.Id); if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Save();
	}

	public void Save() => _file.Save(new IndustryFile { Events = _events });

	private string ShotFolder(string eventId) => _options.PathIn("industry", Safe(eventId));

	private static string Safe(string id) => new string(id.Where(char.IsAsciiLetterOrDigit).ToArray());

	/// <summary>The screenshot file for a run, if there is one.</summary>
	public string? ShotPath(string eventId, string runId)
	{
		foreach (var ext in new[] { ".jpg", ".png" })
		{
			var p = Path.Combine(ShotFolder(eventId), Safe(runId) + ext);
			if (File.Exists(p)) return p;
		}
		return null;
	}

	/// <summary>PNG or JPEG by its first bytes; null for anything else.</summary>
	public static string? KindOf(ReadOnlySpan<byte> bytes)
	{
		if (bytes.Length > 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47) return ".png";
		if (bytes.Length > 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return ".jpg";
		return null;
	}

	public string SaveShot(string eventId, string runId, byte[] bytes, string ext)
	{
		var dir = ShotFolder(eventId);
		Directory.CreateDirectory(dir);
		foreach (var old in new[] { ".jpg", ".png" }) { var o = Path.Combine(dir, Safe(runId) + old); if (File.Exists(o)) File.Delete(o); }
		var path = Path.Combine(dir, Safe(runId) + ext);
		File.WriteAllBytes(path, bytes);
		return path;
	}

	public void DeleteShot(string eventId, string runId)
	{
		try { if (ShotPath(eventId, runId) is { } p) File.Delete(p); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
