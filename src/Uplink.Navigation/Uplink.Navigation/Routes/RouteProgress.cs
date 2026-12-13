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
/// (came within <see cref="PassKm"/> of). Passing any point, earlier or later, moves the count there, so a
/// restart at point 1 or a skipped point sorts itself out. Edits to the route keep the place, since the
/// last passed point is remembered by id.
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

		// Passing a point: the nearest one inside the pass distance wins.
		var passed = -1;
		var best = double.MaxValue;
		for (var i = 0; i < ordered.Count; i++)
		{
			if (ordered[i].Km is { } km && km <= PassKm && km < best)
			{
				best = km;
				passed = i;
			}
		}
		_ids = ordered.Select(o => o.Target.Point.Id).ToArray();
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
