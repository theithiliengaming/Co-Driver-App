using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>
/// One point a racer marked on a route: where it is (local to the route's container, in km, like a
/// map point), and how it is drawn.
/// </summary>
public sealed class RoutePoint
{
	public required string Id { get; set; }

	public string Name { get; set; } = "";

	public string Note { get; set; } = "";

	public string Icon { get; set; } = RouteIcons.Default;

	public string Colour { get; set; } = RouteColours.Default;

	public bool Shown { get; set; } = true;

	/// <summary>
	/// For an obstacle when the route's obstacles are not waypoints: the waypoint it shows with, or the first of a
	/// series (<see cref="TieTo"/> the last). Empty: the next waypoint after it in the list. See <see cref="RouteTies"/>.
	/// </summary>
	public string TieFrom { get; set; } = "";

	public string TieTo { get; set; } = "";

	public double X { get; set; }

	public double Y { get; set; }

	public double Z { get; set; }

	public DateTime MarkedUtc { get; set; }
	/// <summary>
	/// Placed on the Route Map, not marked in the game: its height is a guess from the points around it. Re-log it (fly
	/// there and press the mark key) to make it exact.
	/// </summary>
	public bool HeightGuessed { get; set; }

	public RoutePoint Clone() => (RoutePoint)MemberwiseClone();
}

/// <summary>
/// A racer's own layer of points on top of a track: their line, hazards, notes. It names the track it
/// was made for, but is kept in its own file, so the track itself never changes. Points are kept in
/// the racer's order.
/// </summary>
public sealed class RouteLayer
{
	public const int MaxPoints = 500;

	public const int MaxNameLength = 80;

	public Guid Id { get; set; } = Guid.NewGuid();

	public string Name { get; set; } = "";

	/// <summary>The track this layer was made for (its map id), if any.</summary>
	public Guid? ForMapId { get; set; }

	public string ForMapName { get; set; } = "";

	/// <summary>The container every point is local to, as the HUD spells it (e.g. OOC_Stanton_2b_Daymar).</summary>
	public string Container { get; set; } = "";

	/// <summary>Whether the whole layer is drawn.</summary>
	public bool Shown { get; set; } = true;

	/// <summary>
	/// True (the default): every point is a waypoint you drive to in order. False: obstacles (cautions and terrain
	/// icons) are only markers: never the next point, never stepped to, and drawn as bright as the waypoints they
	/// are tied to.
	/// </summary>
	public bool ObstaclesAreWaypoints { get; set; } = true;

	public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

	public List<RoutePoint> Points { get; } = new();

	public RouteLayer Clone()
	{
		var fresh = new RouteLayer
		{
			Id = Id, Name = Name, ForMapId = ForMapId, ForMapName = ForMapName, Container = Container,
			Shown = Shown, UpdatedUtc = UpdatedUtc, ObstaclesAreWaypoints = ObstaclesAreWaypoints,
		};
		fresh.Points.AddRange(Points.Select(p => p.Clone()));
		return fresh;
	}

	public int IndexOf(string pointId) => Points.FindIndex(p => p.Id == pointId);

	/// <summary>Moves a point up (negative) or down (positive) the list. False when it cannot move.</summary>
	public bool Move(string pointId, int by)
	{
		var at = IndexOf(pointId);
		if (at < 0) return false;
		var to = Math.Clamp(at + by, 0, Points.Count - 1);
		if (to == at) return false;
		var p = Points[at];
		Points.RemoveAt(at);
		Points.Insert(to, p);
		return true;
	}

	/// <summary>
	/// Moves a point so it comes straight after <paramref name="afterId"/> ("" = to the start of the list).
	/// False when either point is unknown or the point would move after itself.
	/// </summary>
	public bool MoveAfter(string pointId, string afterId)
	{
		int from = IndexOf(pointId);
		if (from < 0 || pointId == afterId) return false;
		if (afterId.Length > 0 && IndexOf(afterId) < 0) return false;
		var point = Points[from];
		Points.RemoveAt(from);
		int to = afterId.Length == 0 ? 0 : IndexOf(afterId) + 1;
		Points.Insert(to, point);
		return true;
	}

	public bool Remove(string pointId) => Points.RemoveAll(p => p.Id == pointId) > 0;

	public string NewPointId()
	{
		var n = Points.Count + 1;
		while (Points.Any(p => p.Id == Id(n))) n++;
		return Id(n);

		static string Id(int n) => "p" + n.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// Adds the racer's current position as a new point at the end of the route. Needs a position local
	/// to a planet or moon; once the route has a point, every next one must be in the same container.
	/// </summary>
	public bool TryMark(PositionSample? sample, string? name, out RoutePoint? point, out string? problem)
	{
		point = null;
		if (sample is null || !sample.HasPosition)
		{
			problem = "no position to mark";
			return false;
		}
		var container = sample.ContainerClassification;
		if (sample.Local is not { } local || string.IsNullOrEmpty(container)
			|| sample.Flags.HasFlag(SampleFlags.NoContainer) || sample.Flags.HasFlag(SampleFlags.LayoutUnresolved))
		{
			problem = "no local position - a route point needs you on a planet or moon (r_DisplayInfo 3)";
			return false;
		}
		if (Points.Count >= MaxPoints)
		{
			problem = $"a route holds at most {MaxPoints} points";
			return false;
		}
		if (Container.Length > 0 && !string.Equals(Container, container, StringComparison.Ordinal))
		{
			problem = $"this route is on {Container}; you are on {container}";
			return false;
		}
		Container = container;
		var id = NewPointId();
		var label = string.IsNullOrWhiteSpace(name) ? "Point " + (Points.Count + 1).ToString(CultureInfo.InvariantCulture) : name.Trim();
		point = new RoutePoint
		{
			Id = id,
			Name = Trimmed(label),
			X = local.X,
			Y = local.Y,
			Z = local.Z,
			MarkedUtc = sample.TimestampUtc,
		};
		Points.Add(point);
		UpdatedUtc = DateTime.UtcNow;
		problem = null;
		return true;
	}

	public static string Trimmed(string text)
	{
		var t = (text ?? "").Trim();
		return t.Length <= MaxNameLength ? t : t[..MaxNameLength];
	}
}
