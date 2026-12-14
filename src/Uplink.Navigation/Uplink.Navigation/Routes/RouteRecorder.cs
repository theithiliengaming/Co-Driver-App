using System;
using System.Collections.Generic;
using System.Globalization;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>How the recorder spaces its points.</summary>
public enum RecordEvery
{
	/// <summary>A point each time the path flown since the last point reaches the distance.</summary>
	Distance,

	/// <summary>A point each time the interval has passed (and the ship has moved).</summary>
	Time,
}

/// <summary>A point the recorder kept: where, when, and whether it was a mark the pilot asked for.</summary>
public sealed record RecordedPoint(double X, double Y, double Z, DateTime Utc, bool Marked, string Name);

public enum RecorderState
{
	Idle,
	Recording,
	Paused,
	Stopped,
}

/// <summary>
/// Records a route while it is flown. It is fed the position samples Uplink already reads from the
/// game's debug text (r_DisplayInfo), and keeps a point at the start, then every
/// <see cref="Every"/> (distance flown along the path, or time), plus a point wherever the pilot
/// presses the mark key, and one at the end. Points are local to the planet or moon, like a track's
/// points, so the route turns with the body. Pause stops recording without ending the route.
/// </summary>
public sealed class RouteRecorder
{
	/// <summary>A time-spaced point is skipped while the ship has moved less than this (metres): no pile of points while parked.</summary>
	public const double MinimumMoveMetres = 10.0;

	/// <summary>Jumps longer than this (km) between two samples are not counted as flown distance (a quantum jump, a bad read).</summary>
	public const double MaxStepKm = 5.0;

	private readonly List<RecordedPoint> _points = new List<RecordedPoint>();

	private Vec3? _lastSample;

	private DateTime _lastSampleUtc;

	private Vec3? _lastKept;

	private DateTime _lastKeptUtc;

	private double _sinceKeptKm;

	public RecordEvery Mode { get; set; } = RecordEvery.Distance;

	/// <summary>Spacing in metres (distance mode).</summary>
	public double EveryMetres { get; set; } = 500.0;

	/// <summary>Spacing in seconds (time mode).</summary>
	public double EverySeconds { get; set; } = 30.0;

	public RecorderState State { get; private set; } = RecorderState.Idle;

	/// <summary>The planet or moon the route is on, set by the first usable sample.</summary>
	public string Container { get; private set; } = "";

	public IReadOnlyList<RecordedPoint> Points => _points;

	/// <summary>Distance flown while recording (km), along the path.</summary>
	public double FlownKm { get; private set; }

	public TimeSpan Elapsed { get; private set; }

	/// <summary>Why the last sample was not used (no local position, another moon...), or null.</summary>
	public string? Problem { get; private set; }

	public bool Full => _points.Count >= RouteLayer.MaxPoints;

	public void Start()
	{
		_points.Clear();
		Container = "";
		FlownKm = 0.0;
		Elapsed = TimeSpan.Zero;
		_lastSample = null;
		_lastKept = null;
		_sinceKeptKm = 0.0;
		Problem = null;
		State = RecorderState.Recording;
	}

	public void Pause()
	{
		if (State == RecorderState.Recording)
		{
			State = RecorderState.Paused;
		}
	}

	/// <summary>Carries on after a pause. The path flown while paused is not counted.</summary>
	public void Resume()
	{
		if (State == RecorderState.Paused)
		{
			_lastSample = null;
			State = RecorderState.Recording;
		}
	}

	/// <summary>Ends the recording, keeping a last point where the ship is (if it moved since the last one).</summary>
	public void Stop()
	{
		if (State is RecorderState.Recording or RecorderState.Paused)
		{
			if (_lastSample is { } at && _lastKept is { } kept && Metres(at, kept) >= MinimumMoveMetres && !Full)
			{
				Keep(at, _lastSampleUtc, marked: false, "");
			}
			State = RecorderState.Stopped;
		}
	}

	/// <summary>Uses one position sample. Returns true when it kept a point.</summary>
	public bool Feed(PositionSample? sample)
	{
		if (State != RecorderState.Recording || !TryLocal(sample, out var at, out var utc))
		{
			return false;
		}
		if (_lastSample is { } previous)
		{
			var stepKm = Metres(previous, at) / 1000.0;
			if (utc <= _lastSampleUtc)
			{
				return false;
			}
			if (stepKm <= MaxStepKm)
			{
				FlownKm += stepKm;
				_sinceKeptKm += stepKm;
			}
			Elapsed += utc - _lastSampleUtc;
		}
		_lastSample = at;
		_lastSampleUtc = utc;
		if (_lastKept == null)
		{
			Keep(at, utc, marked: false, "");
			return true;
		}
		if (Full)
		{
			Problem = $"the route is full ({RouteLayer.MaxPoints} points) - stop and save, or space the points further apart";
			return false;
		}
		var due = Mode == RecordEvery.Distance
			? _sinceKeptKm * 1000.0 >= Math.Max(EveryMetres, MinimumMoveMetres)
			: (utc - _lastKeptUtc).TotalSeconds >= Math.Max(EverySeconds, 1.0) && Metres(at, _lastKept.Value) >= MinimumMoveMetres;
		if (due)
		{
			Keep(at, utc, marked: false, "");
			return true;
		}
		return false;
	}

	/// <summary>
	/// The mark key while recording (or paused): keeps a point at the ship's position now, marked, so it
	/// survives whatever the spacing. False, with <see cref="Problem"/>, when there is no position.
	/// </summary>
	public bool Mark(PositionSample? sample, string? name)
	{
		if (State is not (RecorderState.Recording or RecorderState.Paused))
		{
			Problem = "not recording";
			return false;
		}
		if (Full)
		{
			Problem = $"the route is full ({RouteLayer.MaxPoints} points)";
			return false;
		}
		if (!TryLocal(sample, out var at, out var utc))
		{
			return false;
		}
		var label = string.IsNullOrWhiteSpace(name) ? "Mark " + (MarkCount + 1).ToString(CultureInfo.InvariantCulture) : name.Trim();
		if (State == RecorderState.Recording)
		{
			if (_lastSample is { } previous && utc > _lastSampleUtc)
			{
				var stepKm = Metres(previous, at) / 1000.0;
				if (stepKm <= MaxStepKm)
				{
					FlownKm += stepKm;
				}
				Elapsed += utc - _lastSampleUtc;
			}
			_lastSample = at;
			_lastSampleUtc = utc;
		}
		Keep(at, utc, marked: true, label);
		return true;
	}

	public int MarkCount
	{
		get
		{
			var n = 0;
			foreach (var p in _points)
			{
				if (p.Marked) n++;
			}
			return n;
		}
	}

	/// <summary>
	/// The recording as a route layer: Start, then numbered waypoints, the pilot's marks as checkpoints,
	/// and Finish. It is a normal route afterwards: icons, colours, notes and order can all be changed.
	/// </summary>
	public RouteLayer ToLayer(string name, Guid? mapId, string mapName)
	{
		var layer = new RouteLayer
		{
			Name = RouteLayer.Trimmed(string.IsNullOrWhiteSpace(name) ? "Recorded route" : name),
			ForMapId = mapId,
			ForMapName = mapName ?? "",
			Container = Container,
		};
		for (var i = 0; i < _points.Count; i++)
		{
			var p = _points[i];
			var first = i == 0;
			var last = i == _points.Count - 1 && _points.Count > 1;
			var icon = p.Marked ? "checkpoint" : first ? "start" : last ? "finish" : RouteIcons.Default;
			var label = p.Marked ? p.Name : first ? "Start" : last ? "Finish" : "";
			layer.Points.Add(new RoutePoint
			{
				Id = layer.NewPointId(),
				Name = RouteLayer.Trimmed(label),
				Icon = icon,
				Colour = RouteColours.Normalise(RouteIcons.Find(icon).SuggestedColour) ?? RouteColours.Default,
				X = p.X,
				Y = p.Y,
				Z = p.Z,
				MarkedUtc = p.Utc,
			});
		}
		return layer;
	}

	private void Keep(Vec3 at, DateTime utc, bool marked, string name)
	{
		_points.Add(new RecordedPoint(at.X, at.Y, at.Z, utc, marked, name));
		_lastKept = at;
		_lastKeptUtc = utc;
		_sinceKeptKm = 0.0;
	}

	private bool TryLocal(PositionSample? sample, out Vec3 at, out DateTime utc)
	{
		at = default;
		utc = default;
		if (sample is null || !LocalFix.HasReadLocal(sample) || sample.Local is not { } local)
		{
			Problem = "no local position - the debug text must show you on a planet or moon (r_DisplayInfo 3)";
			return false;
		}
		var container = sample.ContainerClassification!;
		if (Container.Length == 0)
		{
			Container = container;
		}
		else if (container != Container)
		{
			Problem = $"recording on {Container}; you are on {container}";
			return false;
		}
		Problem = null;
		at = local;
		utc = sample.TimestampUtc;
		return true;
	}

	private static double Metres(Vec3 a, Vec3 b)
	{
		var dx = a.X - b.X;
		var dy = a.Y - b.Y;
		var dz = a.Z - b.Z;
		return Math.Sqrt(dx * dx + dy * dy + dz * dz) * 1000.0;
	}
}
