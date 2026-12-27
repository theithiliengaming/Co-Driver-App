using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Editing;

/// <summary>Where a bearing is measured from, for Point from Distance and Bearing.</summary>
public enum BearingFrom
{
	/// <summary>True bearing: 0° is the body's north.</summary>
	North,
	/// <summary>From the heading you're facing in the game (0° = straight ahead).</summary>
	MyHeading,
	/// <summary>From the route's direction at the point (0° = onward along the route).</summary>
	Route
}

/// <summary>Whether a shape tool makes points on the route or a marked area.</summary>
public enum ShapeMakes { Points, Area }

/// <summary>
/// v2.1 (owner, 27 Dec 2026): the shared editing engine behind the map toolbar. It works on one route: a selection, undo and
/// redo (whole-route snapshots, 100 deep), a clipboard shared by every view, and every edit command. Positions are body-local
/// km on a sphere of the body's radius; moves and turns go over the ground and keep each point's height. Locked points are
/// never moved or erased. Every change is one undo step.
/// </summary>
public sealed class RouteEditor
{
	public const int UndoDepth = 100;

	private readonly List<byte[]> _undo = new();
	private readonly List<byte[]> _redo = new();
	private readonly HashSet<string> _selected = new(StringComparer.Ordinal);

	/// <summary>The clipboard, shared by every view (Copy in the Route Map, Paste in My Routes).</summary>
	public static List<RoutePoint> Clipboard { get; } = new();
	public static string ClipboardContainer { get; private set; } = "";

	public RouteLayer Route { get; }
	public double RadiusKm { get; set; }

	/// <summary>Something changed (points, the selection, or undo/redo).</summary>
	public event Action? Changed;

	public RouteEditor(RouteLayer route, double radiusKm)
	{
		Route = route;
		RadiusKm = radiusKm;
	}

	// ================================================================ selection

	public IReadOnlyCollection<string> Selected => _selected;
	public bool HasSelection => _selected.Count > 0;

	/// <summary>The selected points in list order.</summary>
	public List<RoutePoint> SelectedPoints => Route.Points.Where(p => _selected.Contains(p.Id)).ToList();

	public void Select(string id, bool add = false)
	{
		if (!add) _selected.Clear();
		if (Route.IndexOf(id) >= 0) _selected.Add(id);
		Changed?.Invoke();
	}

	public void Toggle(string id)
	{
		if (!_selected.Remove(id) && Route.IndexOf(id) >= 0) _selected.Add(id);
		Changed?.Invoke();
	}

	public void SelectMany(IEnumerable<string> ids, bool add = false)
	{
		if (!add) _selected.Clear();
		foreach (var id in ids) if (Route.IndexOf(id) >= 0) _selected.Add(id);
		Changed?.Invoke();
	}

	public void SelectAll() => SelectMany(Route.Points.Select(p => p.Id));

	public void Deselect()
	{
		if (_selected.Count == 0) return;
		_selected.Clear();
		Changed?.Invoke();
	}

	/// <summary>Esc: clears the selection (the view also stops its tool).</summary>
	public void Escape() => Deselect();

	// ================================================================ undo and redo

	public bool CanUndo => _undo.Count > 0;
	public bool CanRedo => _redo.Count > 0;

	/// <summary>
	/// Runs one change as an undo step: the route as it was is kept first, and kept only if the change says it changed
	/// something. Returns what the change returned.
	/// </summary>
	public T Do<T>(Func<T> change, Func<T, bool> changed)
	{
		byte[] before = RouteFile.Write(Route);
		T result = change();
		if (changed(result) && !RouteFile.Write(Route).AsSpan().SequenceEqual(before))
		{
			_undo.Add(before);
			if (_undo.Count > UndoDepth) _undo.RemoveAt(0);
			_redo.Clear();
			Route.UpdatedUtc = DateTime.UtcNow;
			_selected.RemoveWhere(id => Route.IndexOf(id) < 0);
			Changed?.Invoke();
		}
		return result;
	}

	/// <summary>Keeps a change the view made itself (dragging a point) as an undo step: the route as it was before.</summary>
	public void Remember(byte[] before)
	{
		if (RouteFile.Write(Route).AsSpan().SequenceEqual(before)) return;
		_undo.Add(before);
		if (_undo.Count > UndoDepth) _undo.RemoveAt(0);
		_redo.Clear();
		Changed?.Invoke();
	}

	public bool Undo() => Step(_undo, _redo);
	public bool Redo() => Step(_redo, _undo);

	private bool Step(List<byte[]> from, List<byte[]> to)
	{
		if (from.Count == 0) return false;
		to.Add(RouteFile.Write(Route));
		byte[] back = from[^1];
		from.RemoveAt(from.Count - 1);
		if (!RouteFile.TryRead(back, out var was, out _) || was == null) return false;
		Route.Points.Clear();
		Route.Points.AddRange(was.Points);
		Route.Areas.Clear();
		Route.Areas.AddRange(was.Areas);
		Route.Name = was.Name;
		_selected.RemoveWhere(id => Route.IndexOf(id) < 0);
		Changed?.Invoke();
		return true;
	}

	// ================================================================ clipboard

	/// <summary>Copies the selected points (with the points attached to them). Returns how many.</summary>
	public int Copy()
	{
		var ids = SelectedPoints.Select(p => p.Id).ToHashSet();
		var copied = Route.Points.Where(p => ids.Contains(p.Id) || (p.AttachedTo.Length > 0 && ids.Contains(p.AttachedTo))).Select(p => p.Clone()).ToList();
		if (copied.Count == 0) return 0;
		Clipboard.Clear();
		Clipboard.AddRange(copied);
		ClipboardContainer = Route.Container;
		return copied.Count;
	}

	/// <summary>Copies the selected points, then erases them. Returns how many were cut.</summary>
	public int Cut() => Copy() == 0 ? 0 : Erase();

	/// <summary>
	/// Pastes the clipboard at the end of the route: in place, or moved so the first pasted point sits at
	/// <paramref name="at"/>. New ids; attachments and groups stay among the pasted points. Refused across bodies unless
	/// placed with <paramref name="at"/>. Returns how many, or a problem.
	/// </summary>
	public (int Count, string? Problem) Paste(Vec3? at = null)
	{
		if (Clipboard.Count == 0) return (0, "nothing has been copied");
		if (at == null && ClipboardContainer.Length > 0 && Route.Container.Length > 0 && !string.Equals(ClipboardContainer, Route.Container, StringComparison.Ordinal))
			return (0, "the copied points are on another moon or planet - click where they go to paste them here");
		if (Route.Points.Count + Clipboard.Count > RouteLayer.MaxPoints) return (0, $"a route holds at most {RouteLayer.MaxPoints} points");
		int n = Do(() =>
		{
			var ids = new Dictionary<string, string>(StringComparer.Ordinal);
			var groups = new Dictionary<string, string>(StringComparer.Ordinal);
			Vec3 first = new(Clipboard[0].X, Clipboard[0].Y, Clipboard[0].Z);
			var pasted = new List<RoutePoint>();
			foreach (var c in Clipboard)
			{
				var p = c.Clone();
				p.Id = Route.NewPointId();
				ids[c.Id] = p.Id;
				p.Locked = false;
				if (at is { } target)
				{
					var (bearing, km) = MapTools.BearingTo(first, new Vec3(c.X, c.Y, c.Z), RadiusKm);
					var moved = km < 1e-9 ? target : MapTools.Destination(target, bearing, km, RadiusKm);
					p.X = moved.X; p.Y = moved.Y; p.Z = moved.Z;
					p.HeightGuessed = true;
				}
				Route.Points.Add(p);
				pasted.Add(p);
			}
			foreach (var p in pasted)
			{
				p.AttachedTo = ids.GetValueOrDefault(p.AttachedTo, "");
				p.TieFrom = ids.GetValueOrDefault(p.TieFrom, "");
				p.TieTo = ids.GetValueOrDefault(p.TieTo, "");
				if (p.Group.Length > 0)
				{
					if (!groups.TryGetValue(p.Group, out var g)) groups[p.Group] = g = NewGroupId();
					p.Group = g;
				}
			}
			_selected.Clear();
			foreach (var p in pasted) _selected.Add(p.Id);
			return pasted.Count;
		}, k => k > 0);
		return (n, null);
	}

	// ================================================================ edits

	/// <summary>
	/// Merge: adds another route's points (and areas) to the end of this one, with new ids; attachments and groups stay among
	/// them. Refused across moons and planets. Returns how many points, or -1 when refused.
	/// </summary>
	public int MergeIn(RouteLayer other)
	{
		if (other.Id == Route.Id || (other.Container.Length > 0 && Route.Container.Length > 0 && other.Container != Route.Container)) return -1;
		if (Route.Points.Count + other.Points.Count > RouteLayer.MaxPoints) return -1;
		return Do(() =>
		{
			var ids = new Dictionary<string, string>(StringComparer.Ordinal);
			var groups = new Dictionary<string, string>(StringComparer.Ordinal);
			var added = new List<RoutePoint>();
			foreach (var o in other.Points)
			{
				var p = o.Clone();
				p.Id = Route.NewPointId();
				ids[o.Id] = p.Id;
				Route.Points.Add(p);
				added.Add(p);
			}
			foreach (var p in added)
			{
				p.AttachedTo = ids.GetValueOrDefault(p.AttachedTo, "");
				p.TieFrom = ids.GetValueOrDefault(p.TieFrom, "");
				p.TieTo = ids.GetValueOrDefault(p.TieTo, "");
				if (p.Group.Length > 0) { if (!groups.TryGetValue(p.Group, out var g)) groups[p.Group] = g = NewGroupId(); p.Group = g; }
			}
			foreach (var a in other.Areas.Take(RouteLayer.MaxAreas - Route.Areas.Count)) { var c = a.Clone(); c.Id = Route.NewAreaId(); Route.Areas.Add(c); }
			if (Route.Container.Length == 0) Route.Container = other.Container;
			return added.Count;
		}, n => n > 0);
	}

	/// <summary>Erases the selected points and those attached to them (locked ones stay). Returns how many went.</summary>
	public int Erase() => Do(() =>
	{
		int gone = 0;
		foreach (var p in SelectedPoints.Where(p => !p.Locked)) gone += Route.RemoveWithAttached(p.Id);
		return gone;
	}, n => n > 0);

	/// <summary>What moves for a selection: each selected point with its attached points (locked ones stay put).</summary>
	private List<RoutePoint> Moving()
	{
		var ids = SelectedPoints.Select(p => p.Id).ToHashSet();
		return Route.Points.Where(p => !p.Locked && (ids.Contains(p.Id) || (p.AttachedTo.Length > 0 && ids.Contains(p.AttachedTo)))).ToList();
	}

	/// <summary>Moves the selected points (and their attached points) over the ground by a distance on a bearing; heights stay.</summary>
	public int Move(double bearingDeg, double metres) => Do(() =>
	{
		var moving = Moving();
		foreach (var p in moving)
		{
			var to = MapTools.Destination(new Vec3(p.X, p.Y, p.Z), bearingDeg, metres / 1000, RadiusKm);
			p.X = to.X; p.Y = to.Y; p.Z = to.Z;
		}
		return moving.Count;
	}, n => n > 0 && metres != 0);

	/// <summary>The middle of the selection (the average position, put back at the average height).</summary>
	public Vec3? Middle()
	{
		var pts = SelectedPoints;
		if (pts.Count == 0) return null;
		var mean = new Vec3(pts.Average(p => p.X), pts.Average(p => p.Y), pts.Average(p => p.Z));
		double r = pts.Average(p => Vec.Length(new Vec3(p.X, p.Y, p.Z)));
		double l = Vec.Length(mean);
		return l < 1e-9 ? mean : new Vec3(mean.X * r / l, mean.Y * r / l, mean.Z * r / l);
	}

	/// <summary>Turns the selected points around their middle (degrees clockwise seen from above); heights stay.</summary>
	public int Rotate(double degrees) => Do(() =>
	{
		if (Middle() is not { } mid) return 0;
		var moving = Moving();
		foreach (var p in moving)
		{
			var here = new Vec3(p.X, p.Y, p.Z);
			var (bearing, km) = MapTools.BearingTo(mid, here, RadiusKm);
			if (km < 1e-9) continue;
			var to = MapTools.Destination(mid, bearing + degrees, km, RadiusKm);
			// Keep the point's own height.
			double h = Vec.Length(here), l = Vec.Length(to);
			p.X = to.X * h / l; p.Y = to.Y * h / l; p.Z = to.Z * h / l;
		}
		return moving.Count;
	}, n => n > 0 && degrees % 360 != 0);

	/// <summary>Sets one coordinate (km) of every selected point: axis 'X', 'Y' or 'Z'.</summary>
	public int SetAxis(char axis, double km) => Do(() =>
	{
		int n = 0;
		foreach (var p in SelectedPoints.Where(p => !p.Locked))
		{
			switch (char.ToUpperInvariant(axis))
			{
				case 'X': p.X = km; break;
				case 'Y': p.Y = km; break;
				case 'Z': p.Z = km; break;
				default: return 0;
			}
			n++;
		}
		return n;
	}, n => n > 0);

	/// <summary>Makes the selected points (not attached ones) one group.</summary>
	public bool Group() => Do(() =>
	{
		var heads = SelectedPoints.Where(p => !Route.IsAttached(p)).ToList();
		if (heads.Count < 2) return false;
		bool ok = true;
		for (int i = 1; i < heads.Count; i++) ok &= Route.GroupWith(heads[i].Id, heads[0].Id);
		return ok;
	}, ok => ok);

	/// <summary>Takes the selected points out of their groups. Returns how many.</summary>
	public int Ungroup() => Do(() => SelectedPoints.Count(p => Route.Ungroup(p.Id)), n => n > 0);

	/// <summary>Moves the selected points up (negative) or down the list, keeping their order.</summary>
	public int Reorder(int by) => Do(() =>
	{
		var pts = SelectedPoints.Where(p => !p.Locked).ToList();
		if (by > 0) pts.Reverse();
		return pts.Count(p => Route.Move(p.Id, by));
	}, n => n > 0);

	/// <summary>Reverses the whole route (attached points stay with theirs).</summary>
	public bool Reverse() => Do(() => { RouteEdits.Reverse(Route); return Route.Points.Count > 1; }, ok => ok);

	/// <summary>
	/// Clears duplicates: a point within <paramref name="withinM"/> of an earlier kept one is removed (not locked or
	/// attached points, and not points others are attached to). Returns how many went.
	/// </summary>
	public int ClearDuplicates(double withinM = 3) => Do(() =>
	{
		var kept = new List<RoutePoint>();
		var gone = new List<RoutePoint>();
		foreach (var p in Route.Points)
		{
			bool protectedPoint = p.Locked || Route.IsAttached(p) || Route.Points.Any(o => o.AttachedTo == p.Id && o.Id != p.Id);
			if (!protectedPoint && kept.Any(k => Vec.Distance(new Vec3(k.X, k.Y, k.Z), new Vec3(p.X, p.Y, p.Z)) * 1000 <= withinM)) gone.Add(p);
			else if (!Route.IsAttached(p)) kept.Add(p);
		}
		foreach (var g in gone) Route.Points.Remove(g);
		return gone.Count;
	}, n => n > 0);

	/// <summary>Gives every selected point the same icon (Make Type, and Make Checkpoint with "checkpoint").</summary>
	public int MakeType(string icon) => Do(() =>
	{
		if (!RouteIcons.IsKnown(icon)) return 0;
		string id = RouteIcons.Find(icon).Id;
		int n = 0;
		foreach (var p in SelectedPoints.Where(p => p.Icon != id)) { p.Icon = id; n++; }
		return n;
	}, n => n > 0);

	public int MakeCheckpoint() => MakeType("checkpoint");

	/// <summary>Makes the one selected point the start: the start icon, first in the list.</summary>
	public string? DefineStart() => StartOrFinish(start: true);

	/// <summary>Makes the one selected point the finish: the finish icon, last in the list.</summary>
	public string? DefineFinish() => StartOrFinish(start: false);

	private string? StartOrFinish(bool start)
	{
		var pts = SelectedPoints;
		if (pts.Count != 1) return "select one point";
		var p = pts[0];
		if (Route.IsAttached(p)) return "an attached point can't be the " + (start ? "start" : "finish");
		bool ok = Do(() =>
		{
			p.Icon = start ? "start" : "finish";
			if (!p.Locked && Route.Bundle(p.Id).All(b => !b.Locked))
			{
				if (start) Route.MoveBundle(p.Id, Route.Points.FirstOrDefault(o => !Route.Bundle(p.Id).Contains(o))?.Id);
				else Route.MoveBundle(p.Id, null);
			}
			return true;
		}, ok => ok);
		return ok ? null : "nothing changed";
	}

	/// <summary>The icons Attach treats as hazards and obstacles (not waypoints).</summary>
	public static bool IsHazard(RoutePoint p) => RouteIcons.Find(p.Icon).Group is RouteIcons.Cautions or RouteIcons.Terrain;

	/// <summary>
	/// Attaches each selected hazard or obstacle (or every one on the route when none are selected) to its nearest waypoint.
	/// Returns how many were attached.
	/// </summary>
	public int AttachHazards() => Do(() =>
	{
		var pool = HasSelection ? SelectedPoints : Route.Points.ToList();
		var hazards = pool.Where(p => IsHazard(p) && !Route.IsAttached(p) && !p.Locked && !Route.Points.Any(o => o.AttachedTo == p.Id)).ToList();
		var waypoints = Route.Points.Where(p => !IsHazard(p) && !Route.IsAttached(p)).ToList();
		if (waypoints.Count == 0) return 0;
		int n = 0;
		foreach (var h in hazards)
		{
			var here = new Vec3(h.X, h.Y, h.Z);
			var near = waypoints.OrderBy(w => Vec.Distance(here, new Vec3(w.X, w.Y, w.Z))).First();
			Route.Points.Remove(h);
			if (Route.Attach(near.Id, h)) n++;
			else Route.Points.Add(h);
		}
		return n;
	}, n => n > 0);

	/// <summary>Detaches the selected points from their waypoints. Returns how many.</summary>
	public int Detach() => Do(() =>
	{
		int n = 0;
		foreach (var p in SelectedPoints.Where(p => p.AttachedTo.Length > 0)) { p.AttachedTo = ""; n++; }
		return n;
	}, n => n > 0);

	/// <summary>
	/// Regenerate Route: names every unnamed point ("Point 7"), mends links to points that are gone (attached-to and ties),
	/// and dissolves groups of one. Returns how many fixes.
	/// </summary>
	public int Regenerate() => Do(() =>
	{
		int fixes = 0;
		var ids = Route.Points.Select(p => p.Id).ToHashSet(StringComparer.Ordinal);
		for (int i = 0; i < Route.Points.Count; i++)
		{
			var p = Route.Points[i];
			if (p.Name.Trim().Length == 0) { p.Name = "Point " + (i + 1).ToString(CultureInfo.InvariantCulture); fixes++; }
			if (p.AttachedTo.Length > 0 && (p.AttachedTo == p.Id || !ids.Contains(p.AttachedTo))) { p.AttachedTo = ""; fixes++; }
			if (p.TieFrom.Length > 0 && !ids.Contains(p.TieFrom)) { p.TieFrom = ""; fixes++; }
			if (p.TieTo.Length > 0 && !ids.Contains(p.TieTo)) { p.TieTo = ""; fixes++; }
		}
		foreach (var lonely in Route.Points.Where(p => p.Group.Length > 0).GroupBy(p => p.Group).Where(g => g.Count() == 1).SelectMany(g => g))
		{
			lonely.Group = "";
			fixes++;
		}
		return fixes;
	}, n => n > 0);

	// ================================================================ placing points

	/// <summary>
	/// Point from Distance and Bearing: the spot <paramref name="metres"/> away from <paramref name="from"/>, on a bearing
	/// measured from north, from your heading (<paramref name="headingDeg"/>), or from the route's direction at the point
	/// (<paramref name="routeHeadingDeg"/>). Height: the start point's.
	/// </summary>
	public Vec3 SpotFrom(Vec3 from, double bearingDeg, double metres, BearingFrom reference = BearingFrom.North, double headingDeg = 0, double routeHeadingDeg = 0)
	{
		double bearing = reference switch
		{
			BearingFrom.MyHeading => headingDeg + bearingDeg,
			BearingFrom.Route => routeHeadingDeg + bearingDeg,
			_ => bearingDeg
		};
		return MapTools.Destination(from, bearing, metres / 1000, RadiusKm);
	}

	/// <summary>The route's heading at a point: toward the next point (or from the one before, at the end). Null alone.</summary>
	public double? RouteHeadingAt(string pointId)
	{
		var main = Route.Points.Where(p => !Route.IsAttached(p)).ToList();
		int i = main.FindIndex(p => p.Id == pointId);
		if (i < 0 || main.Count < 2) return null;
		var (a, b) = i + 1 < main.Count ? (main[i], main[i + 1]) : (main[i - 1], main[i]);
		return MapTools.BearingTo(new Vec3(a.X, a.Y, a.Z), new Vec3(b.X, b.Y, b.Z), RadiusKm).BearingDeg;
	}

	/// <summary>Adds points at the end of the route (selected afterwards). Heights are a guess until re-logged. Returns how many.</summary>
	public int AddPoints(IReadOnlyList<Vec3> spots, string baseName, string icon = RouteIcons.Default, bool heightGuessed = true) => Do(() =>
	{
		if (Route.Points.Count + spots.Count > RouteLayer.MaxPoints) return 0;
		_selected.Clear();
		for (int i = 0; i < spots.Count; i++)
		{
			var p = new RoutePoint
			{
				Id = Route.NewPointId(),
				Name = spots.Count == 1 ? baseName : $"{baseName} {i + 1}",
				Icon = RouteIcons.IsKnown(icon) ? RouteIcons.Find(icon).Id : RouteIcons.Default,
				X = spots[i].X, Y = spots[i].Y, Z = spots[i].Z,
				HeightGuessed = heightGuessed,
				MarkedUtc = DateTime.UtcNow
			};
			Route.Points.Add(p);
			_selected.Add(p.Id);
		}
		return spots.Count;
	}, n => n > 0);

	/// <summary>Adds a marked area (a no-go zone or staging area). Returns its id, or null when it couldn't.</summary>
	public string? AddArea(IReadOnlyList<Vec3> outline, string kind, string name) => Do(() =>
	{
		if (outline.Count < 2 || Route.Areas.Count >= RouteLayer.MaxAreas) return null;
		var area = new RouteArea { Id = Route.NewAreaId(), Name = name, Kind = kind, Outline = outline.ToList() };
		Route.Areas.Add(area);
		return area.Id;
	}, id => id != null);

	public bool RemoveArea(string id) => Do(() => Route.Areas.RemoveAll(a => a.Id == id) > 0, ok => ok);

	/// <summary>Draws a shape as points or as an area. Returns how many points, or 1 for an area; 0 when it couldn't.</summary>
	public int AddShape(IReadOnlyList<Vec3> outline, string kind, ShapeMakes makes, string name)
	{
		if (makes == ShapeMakes.Area) return AddArea(outline, kind, name) != null ? 1 : 0;
		// As points: a closed shape doesn't repeat its first point at the end.
		var spots = outline.Count > 2 && Vec.Distance(outline[0], outline[^1]) < 1e-9 ? outline.Take(outline.Count - 1).ToList() : outline.ToList();
		return AddPoints(spots, name);
	}

	private string NewGroupId()
	{
		int n = 1;
		while (Route.Points.Any(p => p.Group == "g" + n.ToString(CultureInfo.InvariantCulture))) n++;
		return "g" + n.ToString(CultureInfo.InvariantCulture);
	}
}

/// <summary>Shapes for the Line, Arc, Circle, Square and Rectangle tools, as outlines over the ground (body-local km).</summary>
public static class MapShapes
{
	/// <summary>Points from a to b every <paramref name="everyM"/> metres, both ends included; heights blend straight.</summary>
	public static List<Vec3> Line(Vec3 a, Vec3 b, double everyM, double radiusKm)
	{
		double km = MapTools.PathKm([a, b], radiusKm);
		int steps = Math.Clamp((int)Math.Ceiling(km * 1000 / Math.Max(1, everyM)), 1, 499);
		return Enumerable.Range(0, steps + 1).Select(i => MapTools.Along(a, b, (double)i / steps, radiusKm)).ToList();
	}

	/// <summary>An arc around a center, from one bearing to another (clockwise), with <paramref name="points"/> points.</summary>
	public static List<Vec3> Arc(Vec3 centre, double radiusM, double fromDeg, double toDeg, int points, double radiusKm)
	{
		double sweep = ((toDeg - fromDeg) % 360 + 360) % 360;
		if (sweep == 0) sweep = 360;
		points = Math.Clamp(points, 2, 360);
		return Enumerable.Range(0, points).Select(i => MapTools.Destination(centre, fromDeg + sweep * i / (points - 1), radiusM / 1000, radiusKm)).ToList();
	}

	/// <summary>A circle: <paramref name="points"/> points around a center (closed: the first is repeated at the end).</summary>
	public static List<Vec3> Circle(Vec3 centre, double radiusM, int points, double radiusKm) => MapTools.Ring(centre, radiusM / 1000, radiusKm, Math.Clamp(points, 3, 360));

	/// <summary>A rectangle around a center, <paramref name="widthM"/> east-west and <paramref name="heightM"/> north-south, turned by <paramref name="turnDeg"/> (closed).</summary>
	public static List<Vec3> Rectangle(Vec3 centre, double widthM, double heightM, double turnDeg, double radiusKm)
	{
		double w = widthM / 2, h = heightM / 2;
		var corners = new[] { (-w, h), (w, h), (w, -h), (-w, -h) };
		var outline = corners.Select(c =>
		{
			double metres = Math.Sqrt(c.Item1 * c.Item1 + c.Item2 * c.Item2);
			double bearing = Math.Atan2(c.Item1, c.Item2) * 180 / Math.PI + turnDeg;
			return MapTools.Destination(centre, bearing, metres / 1000, radiusKm);
		}).ToList();
		outline.Add(outline[0]);
		return outline;
	}

	public static List<Vec3> Square(Vec3 centre, double sideM, double turnDeg, double radiusKm) => Rectangle(centre, sideM, sideM, turnDeg, radiusKm);
}
