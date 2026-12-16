using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Core.Events;

/// <summary>
/// Each event's own files, in data/event-files/&lt;event id&gt;/: <c>log.jsonl</c> (every action and every checkpoint the
/// server timed, with who did what and when - the record for disputes) and <c>trails/&lt;driver&gt;.csv</c> (each driver's
/// positions while they raced). Coordinators download them as a zip and can remove them from the server once kept.
/// </summary>
public sealed class EventFiles
{
	public const int RecentLines = 40;
	private readonly string _root;
	private readonly object _gate = new();
	private readonly Dictionary<string, List<EventLogLine>> _recent = new(StringComparer.Ordinal);
	private readonly Dictionary<string, long> _bytes = new(StringComparer.Ordinal);
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = false };

	public EventFiles(CoreOptions options)
	{
		_root = options.PathIn("event-files");
		Directory.CreateDirectory(_root);
	}

	private string Dir(string eventId) => Path.Combine(_root, Safe(eventId));
	private string LogPath(string eventId) => Path.Combine(Dir(eventId), "log.jsonl");
	/// <summary>The event's official Rally Cards deck, kept beside (not inside) its files so a prune never removes it.</summary>
	private string DeckPath(string eventId) => Path.Combine(_root, "..", "official-decks", Safe(eventId) + ".rallydeck");

	public void SaveDeck(string eventId, string? json)
	{
		var path = DeckPath(eventId);
		if (json == null) { if (File.Exists(path)) File.Delete(path); return; }
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path + ".tmp", json);
		File.Move(path + ".tmp", path, overwrite: true);
	}

	public string? LoadDeck(string eventId) => File.Exists(DeckPath(eventId)) ? File.ReadAllText(DeckPath(eventId)) : null;
	private string TrailPath(string eventId, string uuid) => Path.Combine(Dir(eventId), "trails", Safe(uuid) + ".csv");

	private static string Safe(string id) => new(id.Where(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_').ToArray());

	/// <summary>Adds a line to the event's log.</summary>
	public void Log(string eventId, string kind, string text, string? driver = null, string? by = null, object? data = null, DateTime? utc = null)
	{
		var line = new EventLogLine { Utc = utc ?? DateTime.UtcNow, Kind = kind, Text = text, Driver = driver, By = by };
		var json = JsonSerializer.Serialize(new { utc = line.Utc, kind, text, driver, by, data }, Json) + "\n";
		lock (_gate)
		{
			try
			{
				Directory.CreateDirectory(Dir(eventId));
				File.AppendAllText(LogPath(eventId), json);
				Grow(eventId, Encoding.UTF8.GetByteCount(json));
			}
			catch (IOException) { /* the log is a record, not a reason to stop a race */ }
			var recent = RecentLocked(eventId);
			recent.Add(line);
			if (recent.Count > RecentLines) recent.RemoveAt(0);
		}
	}

	/// <summary>The newest lines of the log (oldest first).</summary>
	public List<EventLogLine> Recent(string eventId)
	{
		lock (_gate) return RecentLocked(eventId).ToList();
	}

	private List<EventLogLine> RecentLocked(string eventId)
	{
		if (_recent.TryGetValue(eventId, out var list)) return list;
		list = [];
		var path = LogPath(eventId);
		if (File.Exists(path))
		{
			foreach (var raw in File.ReadLines(path).TakeLast(RecentLines))
			{
				try
				{
					using var doc = JsonDocument.Parse(raw);
					var r = doc.RootElement;
					list.Add(new EventLogLine
					{
						Utc = r.GetProperty("utc").GetDateTime(),
						Kind = r.GetProperty("kind").GetString() ?? "",
						Text = r.GetProperty("text").GetString() ?? "",
						Driver = r.TryGetProperty("driver", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() : null,
						By = r.TryGetProperty("by", out var b) && b.ValueKind == JsonValueKind.String ? b.GetString() : null
					});
				}
				catch (JsonException) { }
			}
		}
		return _recent[eventId] = list;
	}

	/// <summary>Records a driver's position in their trail.</summary>
	public void Trail(string eventId, string uuid, string driverName, DateTime utc, double x, double y, double z, double? speedMps, string? container)
	{
		var path = TrailPath(eventId, uuid);
		var line = string.Create(CultureInfo.InvariantCulture, $"{utc:O},{x:0.######},{y:0.######},{z:0.######},{speedMps?.ToString("0.##", CultureInfo.InvariantCulture) ?? ""},{(container ?? "").Replace(',', ' ')}\n");
		lock (_gate)
		{
			try
			{
				if (!File.Exists(path))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(path)!);
					var head = $"# driver: {driverName.Replace('\n', ' ')}\nutc,x_km,y_km,z_km,speed_mps,container\n";
					File.AppendAllText(path, head);
					Grow(eventId, Encoding.UTF8.GetByteCount(head));
				}
				File.AppendAllText(path, line);
				Grow(eventId, line.Length);
			}
			catch (IOException) { }
		}
	}

	/// <summary>A driver's trail, oldest first (empty when none was kept).</summary>
	public List<TrailSample> ReadTrail(string eventId, string uuid)
	{
		var path = TrailPath(eventId, uuid);
		var samples = new List<TrailSample>();
		lock (_gate)
		{
			if (!File.Exists(path)) return samples;
			foreach (var raw in File.ReadLines(path))
			{
				if (raw.Length == 0 || raw[0] == '#' || raw.StartsWith("utc,", StringComparison.Ordinal)) continue;
				var f = raw.Split(',');
				if (f.Length < 4) continue;
				if (!DateTime.TryParse(f[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var t)) continue;
				if (!double.TryParse(f[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
					|| !double.TryParse(f[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
					|| !double.TryParse(f[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var z)) continue;
				double? speed = f.Length > 4 && double.TryParse(f[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
				samples.Add(new TrailSample(t.ToUniversalTime(), new Vec3(x, y, z), speed));
			}
		}
		return samples;
	}

	/// <summary>Bytes kept on the server for the event.</summary>
	public long Bytes(string eventId)
	{
		lock (_gate)
		{
			if (_bytes.TryGetValue(eventId, out var n)) return n;
			var dir = Dir(eventId);
			n = Directory.Exists(dir) ? new DirectoryInfo(dir).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) : 0;
			return _bytes[eventId] = n;
		}
	}

	private void Grow(string eventId, long by)
	{
		if (_bytes.TryGetValue(eventId, out var n)) _bytes[eventId] = n + by;
	}

	/// <summary>Removes the event's log and trails from the server.</summary>
	public long Remove(string eventId)
	{
		lock (_gate)
		{
			var dir = Dir(eventId);
			long freed = 0;
			if (Directory.Exists(dir))
			{
				freed = new DirectoryInfo(dir).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
				Directory.Delete(dir, recursive: true);
			}
			_recent.Remove(eventId);
			_bytes[eventId] = 0;
			return freed;
		}
	}

	/// <summary>Everything kept for the event, plus the given extra files (name, bytes), as one zip.</summary>
	public byte[] Zip(string eventId, IEnumerable<(string Name, byte[] Bytes)> extra)
	{
		using var stream = new MemoryStream();
		using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
		{
			foreach (var (name, bytes) in extra)
			{
				var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
				using var w = entry.Open();
				w.Write(bytes);
			}
			lock (_gate)
			{
				var dir = Dir(eventId);
				if (Directory.Exists(dir))
				{
					foreach (var file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
					{
						var entry = zip.CreateEntry(Path.GetRelativePath(dir, file).Replace('\\', '/'), CompressionLevel.Optimal);
						using var w = entry.Open();
						using var r = File.OpenRead(file);
						r.CopyTo(w);
					}
				}
			}
		}
		return stream.ToArray();
	}
}
