using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>What the racer is coming up to on their route.</summary>
/// <param name="Target">The next point.</param>
/// <param name="Km">Straight-line distance to it, if known.</param>
/// <param name="Position">Its place among the shown points (1-based), and <paramref name="Count"/> of them.</param>
/// <param name="Then">The point after it, if any.</param>
/// <param name="Approaching">Within <see cref="RouteProgress.NoteKm"/>: time to show its note.</param>
public sealed record RouteNext(RouteTarget Target, double? Km, int Position, int Count, RouteTarget? Then, bool Approaching);

/// <summary>
/// Follows the racer along their route: the next point is the one after the last point they passed
/// (came within <see cref="PassKm"/> of). Passing a point further on, or going back to an earlier one, moves the count
/// there, so a restart at point 1 or a skipped point sorts itself out. The same spot can be on the route more than once
/// (an out and back, a start that's also the finish): the route's order decides which copy you're at. Edits to the
/// route keep the place, since the last passed point is remembered by id.
/// </summary>
public sealed class RouteProgress
{
	/// <summary>A point counts as passed within this distance (km).</summary>
	public const double PassKm = 0.08;

	/// <summary>The next point's note shows from this distance (km).</summary>
	public const double NoteKm = 1.5;

	private string? _layer;

	private string? _passedId;

	private IReadOnlyList<string> _ids = Array.Empty<string>();

	// After a manual step, a point the racer is sitting at does not count as passed until they leave it.
	private bool _holdUntilClear;

	// Whether the racer has been away from the last passed point since passing it.
	private bool _leftLast;

	public bool Finished { get; private set; }

	/// <summary>
	/// Updates with the route's shown points, in route order, and their current distances. Returns the
	/// next point, or null when there are no points or all have been passed (<see cref="Finished"/>).
	/// </summary>
	public RouteNext? Update(IReadOnlyList<(RouteTarget Target, double? Km)> ordered)
	{
		Finished = false;
		if (ordered.Count == 0)
		{
			return null;
		}
		var layer = LayerOf(ordered[0].Target);
		if (layer != _layer)
		{
			_layer = layer;
			_passedId = null;
		}
		_ids = ordered.Select(o => o.Target.Point.Id).ToArray();
		int lastIndex = IndexOf(ordered, _passedId);
		if (lastIndex < 0 || !(ordered[lastIndex].Km is { } lk && lk <= PassKm)) _leftLast = true;
		int passed = PassedNow(ordered, lastIndex, _leftLast);
		if (passed >= 0 && passed != lastIndex) _leftLast = false;
		if (passed < 0)
		{
			_holdUntilClear = false;
		}
		else if (!_holdUntilClear)
		{
			_passedId = ordered[passed].Target.Point.Id;
		}

		var next = 0;
		if (_passedId != null)
		{
			var at = -1;
			for (var i = 0; i < ordered.Count; i++)
			{
				if (ordered[i].Target.Point.Id == _passedId)
				{
					at = i;
					break;
				}
			}
			next = at + 1; // a passed point that was deleted or hidden: start again from the first
		}
		if (next >= ordered.Count)
		{
			Finished = true;
			return null;
		}
		var (target, distance) = ordered[next];
		return new RouteNext(target, distance, next + 1, ordered.Count, next + 1 < ordered.Count ? ordered[next + 1].Target : null,
			distance is { } d && d <= NoteKm);
	}

	/// <summary>Along the route from point a to point b (km), by the straight lines between the points in order.</summary>
	private static double Along(IReadOnlyList<(RouteTarget Target, double? Km)> ordered, int a, int b)
	{
		double km = 0;
		for (int i = Math.Max(a, 0); i < b; i++)
		{
			NavPoint p = ordered[i].Target.Point, q = ordered[i + 1].Target.Point;
			km += Math.Sqrt((q.X - p.X) * (q.X - p.X) + (q.Y - p.Y) * (q.Y - p.Y) + (q.Z - p.Z) * (q.Z - p.Z));
		}
		return km;
	}

	private static int IndexOf(IReadOnlyList<(RouteTarget Target, double? Km)> ordered, string? id)
	{
		if (id == null) return -1;
		for (int i = 0; i < ordered.Count; i++)
			if (ordered[i].Target.Point.Id == id) return i;
		return -1;
	}

	/// <summary>A cluster of points this close together along the route is one place: the nearest of them counts.</summary>
	public const double ClusterKm = 0.25;

	/// <summary>
	/// Which point counts as passed now (its index), or -1 for none. v2.1.5 (owner, 2 Jan 2027): a route can come back the
	/// way it went (an out and back) and its start can be its finish, so the same spot can be on the route more than once
	/// under different names. The route's order settles which of them you're at:
	/// <list type="bullet">
	/// <item>still at the point you last passed: it stays, unless the next points right after it are nearer (points close together);</item>
	/// <item>otherwise the first point within reach ahead of the last one passed (and the nearest of a close cluster there), not a copy of the spot further on or one already done;</item>
	/// <item>only when nothing ahead is within reach: a point earlier on the route (a restart), the nearest - or, back at the start after the finish, the start.</item>
	/// </list>
	/// </summary>
	private static int PassedNow(IReadOnlyList<(RouteTarget Target, double? Km)> ordered, int last, bool cameBack)
	{
		var reach = new List<int>();
		for (int i = 0; i < ordered.Count; i++)
			if (ordered[i].Km is { } km && km <= PassKm) reach.Add(i);
		if (reach.Count == 0) return -1;
		double Km(int i) => ordered[i].Km ?? double.MaxValue;
		int Nearest(IEnumerable<int> ids) => ids.OrderBy(Km).ThenBy(i => i).First();
		var ahead = reach.Where(i => i > last).ToList();
		// Back at the finish after leaving it: if the start is the same spot, that's a new run from the start.
		bool finishAgain = last == ordered.Count - 1 && cameBack;
		if (last >= 0 && reach.Contains(last) && !finishAgain)
		{
			// Still at it: move on only to the points that follow it closely along the route.
			var close = ahead.Where(i => Along(ordered, last, i) <= ClusterKm).ToList();
			if (close.Count == 0 || last == ordered.Count - 1 && ahead.Count == 0) return last;
			return Nearest(close.Append(last));
		}
		if (ahead.Count > 0)
		{
			int first = ahead[0];
			return Nearest(ahead.Where(i => Along(ordered, first, i) <= ClusterKm));
		}
		// Nothing ahead within reach: a restart, or going back. The earliest copy of the nearest spot (so back at a
		// start that's also the finish, the start).
		var behind = reach.Where(i => i < last || last < 0).ToList();
		if (finishAgain && behind.Count == 0) return last;
		if (behind.Count == 0) return last;
		double nearest = behind.Min(Km);
		return behind.Where(i => Km(i) <= nearest + 0.005).Min();
	}

	public void Reset()
	{
		_passedId = null;
		Finished = false;
		_holdUntilClear = true;
	}

	/// <summary>
	/// Moves the NEXT point on (positive) or back (negative) by hand, for the hotkeys. Works on the points
	/// seen at the last <see cref="Update"/>. False when it cannot move further.
	/// </summary>
	public bool Step(int by)
	{
		if (_ids.Count == 0 || by == 0)
		{
			return false;
		}
		var next = 0;
		if (_passedId != null)
		{
			var at = -1;
			for (var i = 0; i < _ids.Count; i++)
			{
				if (_ids[i] == _passedId)
				{
					at = i;
					break;
				}
			}
			next = at + 1;
		}
		var to = Math.Clamp(next + by, 0, _ids.Count - 1);
		if (to == next)
		{
			return false;
		}
		_passedId = to == 0 ? null : _ids[to - 1];
		_holdUntilClear = true;
		return true;
	}

	private static string LayerOf(RouteTarget target)
	{
		var id = target.Point.Id;
		var end = id.LastIndexOf(':');
		return end > 0 ? id[..end] : id;
	}
}
