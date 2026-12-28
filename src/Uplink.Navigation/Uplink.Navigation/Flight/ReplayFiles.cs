using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace Uplink.Navigation.Flight;

/// <summary>One driver's trail from an event's files.</summary>
public sealed record EventTrail(string Uuid, string Name, string Container, DateTime StartUtc, List<double[]> Samples);

/// <summary>
/// v2.0.5: reads an event's files (the zip race control downloads from the Core: drivers.csv and trails/&lt;uuid&gt;.csv,
/// positions from each driver's display info) for a replay. Every trail's times count from the earliest reading of
/// the event, so runs play in real time against each other.
/// </summary>
public static class ReplayFiles
{
	public const long MaxBytes = 200L * 1024 * 1024;

	public static List<EventTrail> ReadEventZip(byte[] zip, out string? problem)
	{
		problem = null;
		var raw = new List<(string Uuid, string Name, List<(DateTime Utc, double X, double Y, double Z, string Container)> Rows)>();
		try
		{
			using var archive = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read);
			var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			if (archive.GetEntry("drivers.csv") is { } drivers)
				foreach (string line in Lines(drivers).Skip(1))
				{
					var f = line.Split(',');
					if (f.Length >= 2 && f[1].Length > 0) names[f[1]] = f[0].Trim();
				}
			long total = 0;
			foreach (ZipArchiveEntry e in archive.Entries.Where(e => e.FullName.StartsWith("trails/", StringComparison.OrdinalIgnoreCase) && e.FullName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)))
			{
				total += e.Length;
				if (total > MaxBytes) { problem = "the trails are too big to replay (over 200 MB)"; break; }
				string uuid = Path.GetFileNameWithoutExtension(e.FullName);
				string name = names.GetValueOrDefault(uuid, "");
				var rows = new List<(DateTime, double, double, double, string)>();
				foreach (string line in Lines(e))
				{
					if (line.StartsWith("# driver:", StringComparison.Ordinal)) { if (name.Length == 0) name = line[9..].Trim(); continue; }
					if (line.Length == 0 || line[0] == '#' || line.StartsWith("utc,", StringComparison.Ordinal)) continue;
					var f = line.Split(',');
					if (f.Length < 4 || !DateTime.TryParse(f[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime t)) continue;
					if (!double.TryParse(f[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double x) || !double.TryParse(f[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double y)
						|| !double.TryParse(f[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double z)) continue;
					rows.Add((t.ToUniversalTime(), x, y, z, f.Length > 5 ? f[5].Trim() : ""));
				}
				if (rows.Count > 1) raw.Add((uuid, name.Length > 0 ? name : uuid[..Math.Min(8, uuid.Length)], rows));
			}
		}
		catch (Exception ex) when (ex is InvalidDataException or IOException)
		{
			problem = "that isn't an event's files (a .zip from race control)";
			return new List<EventTrail>();
		}
		if (raw.Count == 0) { problem ??= "there are no trails in it"; return new List<EventTrail>(); }
		DateTime first = raw.Min(r => r.Rows.Min(x => x.Utc));
		return raw.Select(r =>
		{
			var rows = r.Rows.OrderBy(x => x.Utc).ToList();
			// The moon or planet most of the trail is on; readings elsewhere (a hangar, space) are left out.
			string body = rows.GroupBy(x => x.Container).OrderByDescending(g => g.Count()).First().Key;
			var samples = rows.Where(x => x.Container == body).Select(x => new[] { (x.Utc - first).TotalMilliseconds, x.X, x.Y, x.Z }).ToList();
			return new EventTrail(r.Uuid, r.Name, body, first, samples);
		}).Where(t => t.Samples.Count > 1).OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static IEnumerable<string> Lines(ZipArchiveEntry e)
	{
		using var reader = new StreamReader(e.Open());
		while (reader.ReadLine() is { } line) yield return line.TrimEnd('\r');
	}
}
