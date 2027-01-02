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

	/// <summary>
	/// Attached to another mark (its id): a hazard or obstacle that belongs to that mark. It is never a waypoint, shows
	/// with that mark, sits indented under it in the editor and moves with it. Empty: a mark of its own.
	/// </summary>
	public string AttachedTo { get; set; } = "";

	/// <summary>A group of marks (its id) that move together as one bundle. Empty: not in a group.</summary>
	public string Group { get; set; } = "";

	/// <summary>Locked: the mark keeps its place in the list and its position - it can't be moved, dragged, re-logged or deleted until unlocked.</summary>
	public bool Locked { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public double Z { get; set; }

	public DateTime MarkedUtc { get; set; }
	/// <summary>
	/// Placed on the Route Map, not marked in the game: its height is a guess from the points around it. Re-log it (fly
	/// there and press the mark key) to make it exact.
	/// </summary>
	public bool HeightGuessed { get; set; }
	/// <summary>
	/// Not marked yet (v1.5): an attached hazard or obstacle made with + sits at its mark until Mark puts it where it really
	/// is in the game. Saving still works, with a warning that its location is undefined.
	/// </summary>
	public bool Unmarked { get; set; }

	/// <summary>
	/// v2.1.4: a timing gate at this point (owner, 1 Jan 2027), or null. A route with a start/finish gate is a lap
	/// circuit: practice times a lap each time you go through it, and its checkpoint gates split the lap into sectors.
	/// </summary>
	public RouteGate? Gate { get; set; }

	public RoutePoint Clone()
	{
		var c = (RoutePoint)MemberwiseClone();
		c.Gate = Gate?.Clone();
		return c;
	}
}

/// <summary>
/// v2.1.4: a timing gate on a route point. A line (a flat gate across the road, like a Flight Course plane gate, as wide
/// and tall as set, passed in the direction of travel) or a ring (a ball round the point, passed by going inside it).
/// </summary>
public sealed class RouteGate
{
	public const string Start = "start", Checkpoint = "checkpoint";
	public const string Line = "line", Ring = "ring";

	/// <summary><see cref="Start"/> (start and finish of every lap) or <see cref="Checkpoint"/> (a sector split).</summary>
	public string Kind { get; set; } = Checkpoint;
	/// <summary><see cref="Line"/> or <see cref="Ring"/>.</summary>
	public string Shape { get; set; } = Line;
	public double WidthM { get; set; } = 40;
	public double HeightM { get; set; } = 20;
	public double RadiusM { get; set; } = 25;
	/// <summary>Which way a line faces (compass degrees, the way you drive through it); null: along the route.</summary>
	public double? HeadingDeg { get; set; }

	public RouteGate Clone() => (RouteGate)MemberwiseClone();
}

/// <summary>
/// v2.1: a marked area on a route (a no-go zone, a staging area): a closed outline on the route's moon or planet, drawn with
/// the Arc, Circle, Square and Rectangle tools when they make an area rather than points. It isn't driven through.
/// </summary>
public sealed class RouteArea
{
	public required string Id { get; set; }
	public string Name { get; set; } = "";
	/// <summary>How it was drawn: arc, circle, square, rectangle or outline.</summary>
	public string Kind { get; set; } = "outline";
	public string Colour { get; set; } = "#FF5F6D";
	public string Note { get; set; } = "";
	/// <summary>The outline's corners (body-local km), in order; the last joins back to the first.</summary>
	public List<Vec3> Outline { get; set; } = new();

	public RouteArea Clone() => new() { Id = Id, Name = Name, Kind = Kind, Colour = Colour, Note = Note, Outline = Outline.ToList() };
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

	/// <summary>
	/// v2.1.4: where the route is, in words - for an Arena Commander map, which all read as "planet" (e.g. "Hathor
	/// Highlands · Crossroads of Crime"). Empty for a moon or planet of the universe, which its container names.
	/// </summary>
	public string Place { get; set; } = "";

	/// <summary>
	/// v2.1.4: the route's own Lap Timing switch (on a route with a start/finish gate). Used in practice when the racer
	/// leaves the choice to the route (Settings ▸ Race Panel ▸ Lap Board ▸ Lap timing is set by: The route).
	/// </summary>
	public bool LapsEnabled { get; set; } = true;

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

	/// <summary>v2.1: marked areas (no-go zones, staging areas), drawn with the shape tools.</summary>
	public List<RouteArea> Areas { get; } = new();

	public const int MaxAreas = 50;

	public string NewAreaId()
	{
		int n = Areas.Count + 1;
		while (Areas.Any(a => a.Id == "a" + n.ToString(CultureInfo.InvariantCulture))) n++;
		return "a" + n.ToString(CultureInfo.InvariantCulture);
	}

	public RouteLayer Clone()
	{
		var fresh = new RouteLayer
		{
			Id = Id, Name = Name, ForMapId = ForMapId, ForMapName = ForMapName, Container = Container, Place = Place, LapsEnabled = LapsEnabled,
			Shown = Shown, UpdatedUtc = UpdatedUtc, ObstaclesAreWaypoints = ObstaclesAreWaypoints,
		};
		fresh.Points.AddRange(Points.Select(p => p.Clone()));
		fresh.Areas.AddRange(Areas.Select(a => a.Clone()));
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

	/// <summary>The marks attached to <paramref name="pointId"/>, in list order.</summary>
	public List<RoutePoint> AttachedOf(string pointId) => Points.Where(p => p.AttachedTo == pointId && p.Id != pointId).ToList();

	/// <summary>Whether a point is attached to a mark that is still on the route.</summary>
	public bool IsAttached(RoutePoint p) => p.AttachedTo.Length > 0 && p.AttachedTo != p.Id && Points.Any(o => o.Id == p.AttachedTo);

	/// <summary>
	/// Attaches <paramref name="child"/> to the mark <paramref name="parentId"/>: it goes straight after the mark and its other
	/// attached points. False when the mark is unknown, is itself attached, or the route is full.
	/// </summary>
	public bool Attach(string parentId, RoutePoint child)
	{
		int at = IndexOf(parentId);
		if (at < 0 || Points.Count >= MaxPoints || IsAttached(Points[at])) return false;
		child.AttachedTo = parentId;
		child.Group = "";
		int after = at;
		for (int i = 0; i < Points.Count; i++)
			if (Points[i].AttachedTo == parentId) after = Math.Max(after, i);
		Points.Insert(after + 1, child);
		return true;
	}

	/// <summary>
	/// v2.1.5 (owner, 2 Jan 2027): an out and back. Adds the way back from <paramref name="fromId"/>: copies of the marks
	/// from there back to the first one, in reverse, at the same spots, named "… (back)", and a Finish at the start's
	/// spot. Attached hazards come along with their marks. Returns how many points were added, or 0 with a reason.
	/// </summary>
	public int AddWayBack(string fromId, out string? problem)
	{
		problem = null;
		int from = IndexOf(fromId);
		if (from < 0) { problem = "that point isn't on the route"; return 0; }
		if (IsAttached(Points[from])) from = IndexOf(Points[from].AttachedTo);
		var marks = Points.Take(from + 1).Where(p => !IsAttached(p)).ToList();
		if (marks.Count < 2) { problem = "the way back needs at least two points before it"; return 0; }
		int adding = marks.Sum(m => 1 + AttachedOf(m.Id).Count);
		if (Points.Count + adding > MaxPoints) { problem = $"a route holds at most {MaxPoints} points"; return 0; }
		int added = 0;
		for (int k = marks.Count - 1; k >= 0; k--)
		{
			RoutePoint m = marks[k];
			RoutePoint copy = m.Clone();
			copy.Id = NewPointId();
			copy.Group = "";
			copy.AttachedTo = "";
			copy.Locked = false;
			if (k == 0)
			{
				copy.Name = "Finish";
				copy.Icon = "finish";
				copy.Colour = "#F2F6F8";
				copy.Gate = null;
			}
			else
			{
				copy.Name = (m.Name.Length > 0 ? m.Name : "Point") + " (back)";
				if (m.Icon == "start") copy.Icon = "waypoint";
				if (copy.Gate?.Kind == RouteGate.Start) copy.Gate = null;
			}
			Points.Add(copy);
			added++;
			foreach (RoutePoint a in AttachedOf(m.Id))
			{
				RoutePoint ac = a.Clone();
				ac.Id = NewPointId();
				ac.Locked = false;
				Points.Add(ac);
				ac.AttachedTo = copy.Id;
				added++;
			}
		}
		return added;
	}

	/// <summary>v2.1.5: a Finish at the start's spot (a start that's also the finish). False when there's nothing to copy or no room.</summary>
	public bool FinishAtStart()
	{
		RoutePoint? start = Points.FirstOrDefault(p => !IsAttached(p));
		if (start == null || Points.Count >= MaxPoints) return false;
		RoutePoint f = start.Clone();
		f.Id = NewPointId();
		f.Name = "Finish";
		f.Icon = "finish";
		f.Colour = "#F2F6F8";
		f.Gate = null;
		f.Group = "";
		f.AttachedTo = "";
		f.Locked = false;
		Points.Add(f);
		return true;
	}

	/// <summary>Removes every point attached to <paramref name="pointId"/> (locked ones stay). Returns how many went.</summary>
	public int ClearAttached(string pointId) => Points.RemoveAll(p => p.AttachedTo == pointId && p.Id != pointId && !p.Locked);

	/// <summary>
	/// What moves together with <paramref name="pointId"/>: its group (or just it), plus every point attached to them, in
	/// list order. An attached point brings its mark's whole bundle.
	/// </summary>
	public List<RoutePoint> Bundle(string pointId)
	{
		int at = IndexOf(pointId);
		if (at < 0) return new List<RoutePoint>();
		RoutePoint p = Points[at];
		if (IsAttached(p)) return Bundle(p.AttachedTo);
		var heads = p.Group.Length > 0 ? Points.Where(o => o.Group == p.Group && !IsAttached(o)).ToList() : new List<RoutePoint> { p };
		var ids = new HashSet<string>(heads.Select(h => h.Id));
		return Points.Where(o => ids.Contains(o.Id) || (IsAttached(o) && ids.Contains(o.AttachedTo))).ToList();
	}

	/// <summary>
	/// Moves <paramref name="pointId"/>'s bundle (<see cref="Bundle"/>) so it sits just before <paramref name="beforeId"/>
	/// (null or "" = the end). Refused when anything in the bundle is locked, or the target is inside the bundle.
	/// </summary>
	public bool MoveBundle(string pointId, string? beforeId)
	{
		var bundle = Bundle(pointId);
		if (bundle.Count == 0 || bundle.Any(b => b.Locked)) return false;
		if (!string.IsNullOrEmpty(beforeId))
		{
			if (bundle.Any(b => b.Id == beforeId) || IndexOf(beforeId) < 0) return false;
			// Dropping onto an attached point means before its mark's whole bundle.
			if (Points[IndexOf(beforeId)] is { } target && IsAttached(target)) beforeId = Bundle(target.Id)[0].Id;
		}
		var before = Points.ToList();
		foreach (var b in bundle) Points.Remove(b);
		int to = string.IsNullOrEmpty(beforeId) ? Points.Count : IndexOf(beforeId);
		Points.InsertRange(to, bundle);
		return !before.SequenceEqual(Points);
	}

	/// <summary>Removes a mark and its attached points. Nothing is removed when it (or one of them) is locked; returns how many went.</summary>
	public int RemoveWithAttached(string pointId)
	{
		int at = IndexOf(pointId);
		if (at < 0) return 0;
		var gone = new List<RoutePoint> { Points[at] };
		gone.AddRange(AttachedOf(pointId));
		if (gone.Any(g => g.Locked)) return 0;
		foreach (var g in gone) Points.Remove(g);
		return gone.Count;
	}

	/// <summary>
	/// Puts <paramref name="pointId"/> in one group with <paramref name="otherId"/> (joining the other's group if it has one),
	/// and moves it next to them. False when either is unknown, attached, or locked in place.
	/// </summary>
	public bool GroupWith(string pointId, string otherId)
	{
		int a = IndexOf(pointId), b = IndexOf(otherId);
		if (a < 0 || b < 0 || a == b || IsAttached(Points[a]) || IsAttached(Points[b])) return false;
		RoutePoint p = Points[a], other = Points[b];
		if (p.Group.Length > 0 && p.Group == other.Group) return true;
		string group = other.Group.Length > 0 ? other.Group : p.Group.Length > 0 ? p.Group : NewGroupId();
		string oldGroup = p.Group;
		// Keep the bundle together in the list: this mark (and its own group) goes right after the other's bundle, or before it.
		var otherBundle = Bundle(otherId);
		var mine = Bundle(pointId);
		if (!mine.Any(m => m.Locked))
		{
			foreach (var m in mine) Points.Remove(m);
			int otherStart = IndexOf(otherBundle[0].Id), otherEnd = IndexOf(otherBundle[^1].Id);
			Points.InsertRange(a < b ? otherStart : otherEnd + 1, mine);
		}
		foreach (var o in Points.Where(o => !IsAttached(o) && (o.Id == p.Id || o.Id == other.Id || (oldGroup.Length > 0 && o.Group == oldGroup) || (other.Group.Length > 0 && o.Group == other.Group))))
			o.Group = group;
		return true;
	}

	/// <summary>Takes a mark out of its group (a group of one left behind is dissolved). False when it isn't in one.</summary>
	public bool Ungroup(string pointId)
	{
		int at = IndexOf(pointId);
		if (at < 0 || Points[at].Group.Length == 0) return false;
		string group = Points[at].Group;
		Points[at].Group = "";
		var left = Points.Where(o => o.Group == group).ToList();
		if (left.Count == 1) left[0].Group = "";
		return true;
	}

	private string NewGroupId()
	{
		int n = 1;
		while (Points.Any(p => p.Group == "g" + n.ToString(CultureInfo.InvariantCulture))) n++;
		return "g" + n.ToString(CultureInfo.InvariantCulture);
	}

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
			problem = $"this route is on {NavMapNotes.BodyName(Container)}; you are on {NavMapNotes.BodyName(container)}";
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
