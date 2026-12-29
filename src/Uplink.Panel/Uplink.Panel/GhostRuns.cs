using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>A checkpoint passed on a saved run: which one (by order on the route), its name, and when.</summary>
public sealed record GhostSplit(int Index, string Name, long Ms);

/// <summary>
/// A practice run saved to race against: where you were every fifth of a second (local kilometres on one moon or planet,
/// from the start), the route checkpoints you passed and when, and the finish. Kept as JSON in runs/ghosts beside the app.
/// </summary>
public sealed class GhostRun
{
	public string Name { get; set; } = "";
	public DateTime CreatedUtc { get; set; }
	public string Container { get; set; } = "";
	public string RouteName { get; set; } = "";
	public string Driver { get; set; } = "";
	/// <summary>Finish time from the start; null when the run was stopped before the finish.</summary>
	public long? FinishMs { get; set; }
	public List<GhostSplit> Splits { get; set; } = new();
	/// <summary>[ms from the start, x, y, z] in local kilometres.</summary>
	public List<double[]> Samples { get; set; } = new();
	/// <summary>v2.0.6: the player's inputs through the run (Telemetry ▸ Inputs), same clock as Samples: [ms, pitch, yaw, roll, lateral, vertical, longitudinal, boost, brake].</summary>
	public List<double[]> Inputs { get; set; } = new();

	public long LengthMs => FinishMs ?? (Samples.Count > 0 ? (long)Samples[^1][0] : 0);

	/// <summary>Where the run was at this time from the start (between its two nearest samples), or null outside it.</summary>
	public (double X, double Y, double Z)? At(long ms)
	{
		if (Samples.Count == 0 || ms < 0) return null;
		if (ms >= Samples[^1][0]) { var e = Samples[^1]; return (e[1], e[2], e[3]); }
		int lo = 0, hi = Samples.Count - 1;
		while (hi - lo > 1)
		{
			int mid = (lo + hi) / 2;
			if (Samples[mid][0] <= ms) lo = mid; else hi = mid;
		}
		double[] a = Samples[lo], b = Samples[hi];
		double span = b[0] - a[0];
		double t = span <= 0 ? 0 : (ms - a[0]) / span;
		return (a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t, a[3] + (b[3] - a[3]) * t);
	}
}

/// <summary>Saved runs in runs/ghosts (kept by updates).</summary>
public static class GhostStore
{
	public static string Folder => StorageFolders.RunsFolder;

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = false };

	public static IReadOnlyList<(string Path, GhostRun Run)> All()
	{
		var list = new List<(string, GhostRun)>();
		try
		{
			if (!Directory.Exists(Folder)) return list;
			foreach (string path in Directory.GetFiles(Folder, "*.ghost.json"))
				if (Load(path) is { } run) list.Add((path, run));
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return list.OrderByDescending(r => r.Item2.CreatedUtc).ToList();
	}

	public static GhostRun? Load(string path)
	{
		try
		{
			var run = JsonSerializer.Deserialize<GhostRun>(File.ReadAllText(path), Json);
			return run is { Samples.Count: > 1 } ? run : null;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException or NotSupportedException) { return null; }
	}

	/// <summary>Raised when a run is saved, imported or deleted (any thread).</summary>
	public static event Action? Changed;

	/// <summary>Brings in a shared run file: kept with the saved runs (copied unless it's already there).</summary>
	public static (GhostRun? Run, string? Problem) Import(string path)
	{
		GhostRun? run = Load(path);
		if (run == null) return (null, "that file isn't a saved Uplink run");
		if (!string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), Path.GetFullPath(Folder), StringComparison.OrdinalIgnoreCase))
		{
			var (_, problem) = Save(run);
			if (problem != null) return (null, problem);
		}
		return (run, null);
	}

	public static void Delete(string path)
	{
		try
		{
			if (string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), Path.GetFullPath(Folder), StringComparison.OrdinalIgnoreCase)) File.Delete(path);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	/// <summary>Saves a run under its name; returns the file, or null with why.</summary>
	public static (string? Path, string? Problem) Save(GhostRun run)
	{
		try
		{
			Directory.CreateDirectory(Folder);
			string safe = new string(run.Name.Select(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : '_').ToArray()).Trim();
			if (safe.Length == 0) safe = "run";
			string path = Path.Combine(Folder, safe + ".ghost.json");
			for (int i = 2; File.Exists(path); i++) path = Path.Combine(Folder, $"{safe} ({i}).ghost.json");
			File.WriteAllText(path, JsonSerializer.Serialize(run, Json));
			Changed?.Invoke();
			return (path, null);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return (null, ex.Message); }
	}
}

/// <summary>
/// Practice against a saved run. While a practice race runs it records your run (to save afterwards), and when a saved run
/// is loaded it moves that run's marker along with your clock, pairs each checkpoint you both pass (^ for the saved run),
/// and works out your place (P1 or P2) and the gap at the last checkpoint you both passed.
/// </summary>
public sealed class GhostRacer
{
	/// <summary>How close to a route checkpoint counts as passing it.</summary>
	public const double CheckpointKm = 0.12;

	private readonly object _gate = new();
	private DateTime? _recordingStart;
	private GhostRun? _recording;
	private int _nextCheckpoint;
	private long _lastSampleMs = -1000;
	private List<(int Index, string Name, double X, double Y, double Z)> _checkpoints = new();
	private string _routeName = "";

	/// <summary>
	/// True when the saved run was on a different route (or one with a different number of checkpoints): then position
	/// goes by how far along each route you are, and the finish times decide it - for testing which route is faster.
	/// </summary>
	public bool OtherRoute
	{
		get
		{
			if (Opponent is not { } g) return false;
			lock (_gate)
				return !string.Equals(g.RouteName, _routeName, StringComparison.Ordinal) || (g.FinishMs != null && _checkpoints.Count > 0 && g.Splits.Count != _checkpoints.Count);
		}
	}

	/// <summary>Your finish time in the run under way (or the last one), if you crossed the line.</summary>
	public long? MyFinishMs { get { lock (_gate) return _recording != null ? null : LastRun?.FinishMs; } }

	/// <summary>The run just finished (or stopped), ready to save.</summary>
	public GhostRun? LastRun { get; private set; }

	/// <summary>The saved run you race against, or null.</summary>
	public GhostRun? Opponent { get; private set; }

	/// <summary>Your splits in the run under way.</summary>
	public IReadOnlyList<GhostSplit> MySplits { get { lock (_gate) return _recording?.Splits.ToList() ?? (IReadOnlyList<GhostSplit>)LastRun?.Splits ?? Array.Empty<GhostSplit>(); } }

	/// <summary>Time from the start of the run under way, or null.</summary>
	public long? ElapsedMs { get; private set; }

	public event Action? Changed;

	public void RaceAgainst(GhostRun? run)
	{
		Opponent = run;
		Changed?.Invoke();
	}

	/// <summary>Called on the panel's tick with the practice race and your latest position (local, on a body).</summary>
	public void Tick(DateTime nowUtc, DateTime? startUtc, DateTime? finishUtc, bool stopped, PositionSample? sample, RouteLayer? route, string driver)
	{
		bool changed = false;
		lock (_gate)
		{
			if (startUtc is not { } start)
			{
				ElapsedMs = null;
				_recording = null;
				_recordingStart = null;
				return;
			}
			if (_recordingStart != start)
			{
				// A new practice race: start recording, with the active route's waypoints as checkpoints.
				_recordingStart = start;
				_recording = new GhostRun { CreatedUtc = DateTime.UtcNow, RouteName = route?.Name ?? "", Container = route?.Container ?? "", Driver = driver };
				_routeName = route?.Name ?? "";
				_checkpoints = route == null ? new() : route.Points.Where(p => RouteTies.IsWaypoint(route, p)).Select((p, i) => (i, p.Name, p.X, p.Y, p.Z)).ToList();
				_nextCheckpoint = 0;
				_lastSampleMs = -1000;
				changed = true;
			}
			long ms = (long)(nowUtc - start).TotalMilliseconds;
			ElapsedMs = ms;
			if (_recording != null && ms >= 0)
			{
				bool done = finishUtc != null || stopped;
				if (sample?.Local is { } local && !string.IsNullOrEmpty(sample.ContainerClassification) && !done)
				{
					if (_recording.Container.Length == 0) _recording.Container = sample.ContainerClassification;
					long at = (long)(sample.TimestampUtc - start).TotalMilliseconds;
					if (at >= 0 && at - _lastSampleMs >= 200 && sample.ContainerClassification == _recording.Container)
					{
						_recording.Samples.Add(new[] { at, Math.Round(local.X, 5), Math.Round(local.Y, 5), Math.Round(local.Z, 5) });
						_lastSampleMs = at;
					}
					if (_nextCheckpoint < _checkpoints.Count)
					{
						var cp = _checkpoints[_nextCheckpoint];
						double d = Math.Sqrt(Sq(local.X - cp.X) + Sq(local.Y - cp.Y) + Sq(local.Z - cp.Z));
						if (d <= CheckpointKm)
						{
							_recording.Splits.Add(new GhostSplit(cp.Index, cp.Name, Math.Max(0, at)));
							_nextCheckpoint++;
							changed = true;
						}
					}
				}
				if (done)
				{
					if (finishUtc is { } f) _recording.FinishMs = (long)(f - start).TotalMilliseconds;
					_recording.Name = (_recording.RouteName.Length > 0 ? _recording.RouteName : "Practice") + " · " + RacePanel.Clock(_recording.LengthMs) + " · " + DateTime.Now.ToString("d MMM HH.mm", CultureInfo.InvariantCulture);
					if (_recording.Samples.Count > 1) LastRun = _recording;
					_recording = null;
					changed = true;
				}
			}
		}
		if (changed) Changed?.Invoke();
	}

	private static double Sq(double v) => v * v;

	/// <summary>The saved run's marker on the game while racing it (for the overlay and the Nav Map).</summary>
	public NavPoint? Target()
	{
		if (Opponent is not { } ghost || ElapsedMs is not { } ms || ms < 0) return null;
		if (ghost.At(ms) is not { } at) return null;
		return new NavPoint
		{
			Id = "ghost:" + ghost.Name,
			Name = "^ " + (ghost.Driver.Length > 0 ? ghost.Driver : "Saved run"),
			Comment = ghost.FinishMs is { } f && ms >= f ? "finished " + RacePanel.Clock(f) : "saved run",
			Kind = NavPointKind.Target,
			Frame = NavFrame.Local,
			Container = ghost.Container,
			X = at.X,
			Y = at.Y,
			Z = at.Z
		};
	}

	/// <summary>Your place against the saved run (P1 or P2 of 2) and the gap at the last checkpoint you both passed.</summary>
	public RacerPlace? Place()
	{
		if (Opponent is not { } ghost || ElapsedMs is not { } ms || ms < 0) return null;
		var mine = MySplits;
		int ghostPassed = ghost.Splits.Count(s => s.Ms <= ms);
		if (OtherRoute)
		{
			// Different routes: compare how far along each is (checkpoints passed ÷ checkpoints), then the finish.
			int myTotal;
			lock (_gate) myTotal = Math.Max(1, _checkpoints.Count);
			int ghostTotal = Math.Max(1, ghost.Splits.Count);
			long? myFinish = MyFinishMs;
			bool ghostDone = ghost.FinishMs is { } gf && gf <= ms;
			bool ahead;
			long? gapMs = null;
			if (myFinish is { } mf && ghost.FinishMs is { } gf2) { ahead = mf <= gf2; gapMs = Math.Abs(mf - gf2); }
			else if (myFinish != null) ahead = true;
			else if (ghostDone) { ahead = false; gapMs = ms - ghost.FinishMs!.Value; }
			else ahead = (double)mine.Count / myTotal >= (double)ghostPassed / ghostTotal;
			return new RacerPlace
			{
				EventName = "vs " + ghost.Name + " (other route)",
				Type = "Staggered",
				State = "Racing",
				Position = ahead ? 1 : 2,
				Field = 2,
				AtCheckpoint = mine.Count,
				Checkpoints = myTotal,
				GapMs = gapMs,
				RefName = "^ " + (ghost.RouteName.Length > 0 ? ghost.RouteName : "other route")
			};
		}
		int common = Math.Min(mine.Count, ghostPassed);
		long? gap = common > 0 ? mine[common - 1].Ms - ghost.Splits[common - 1].Ms : null;
		bool aheadSame = mine.Count > ghostPassed || (mine.Count == ghostPassed && (gap ?? 0) <= 0);
		return new RacerPlace
		{
			EventName = "vs " + ghost.Name,
			Type = "Staggered",
			State = "Racing",
			Position = aheadSame ? 1 : 2,
			Field = 2,
			AtCheckpoint = mine.Count,
			Checkpoints = Math.Max(ghost.Splits.Count, mine.Count),
			GapMs = gap is { } g ? Math.Abs(g) : null,
			RefName = "^ saved run"
		};
	}

	/// <summary>Each checkpoint with the saved run's time (^) and yours, for the Practice tab and the race panel.</summary>
	public IReadOnlyList<(string Name, long? Ghost, long? You)> Pairs()
	{
		var mine = MySplits;
		var ghost = Opponent?.Splits ?? new List<GhostSplit>();
		if (OtherRoute && Opponent is { } other)
		{
			// Different routes: checkpoints don't pair up, so compare progress and the finish.
			long now = ElapsedMs ?? long.MaxValue;
			return new List<(string, long?, long?)> { ("Finish", other.FinishMs is { } f && f <= now ? f : null, MyFinishMs) };
		}
		int n = Math.Max(mine.Count, ghost.Count(s => ElapsedMs is { } ms && s.Ms <= ms));
		var list = new List<(string, long?, long?)>();
		for (int i = 0; i < n; i++)
		{
			string name = i < mine.Count ? mine[i].Name : ghost[i].Name;
			list.Add((name, i < ghost.Count && ghost[i].Ms <= (ElapsedMs ?? long.MaxValue) ? ghost[i].Ms : null, i < mine.Count ? mine[i].Ms : null));
		}
		return list;
	}
}
