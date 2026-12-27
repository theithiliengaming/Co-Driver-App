using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>
/// v2.1 map tools: split and reverse a route (Gaia GPS, CalTopo); joining is Merge. Attached points (hazards hung on a
/// waypoint) always travel with the point they're attached to.
/// </summary>
public static class RouteEdits
{
	/// <summary>The route's own points (not attached ones), in order, each with the points attached to it.</summary>
	private static List<(RoutePoint Main, List<RoutePoint> Attached)> Groups(RouteLayer layer)
	{
		var groups = new List<(RoutePoint, List<RoutePoint>)>();
		var byId = new Dictionary<string, List<RoutePoint>>();
		foreach (RoutePoint p in layer.Points.Where(p => p.AttachedTo.Length == 0))
		{
			var attached = new List<RoutePoint>();
			byId[p.Id] = attached;
			groups.Add((p, attached));
		}
		foreach (RoutePoint p in layer.Points.Where(p => p.AttachedTo.Length > 0))
			if (byId.TryGetValue(p.AttachedTo, out var list)) list.Add(p);
		return groups;
	}

	/// <summary>Runs the route the other way: its points in reverse order, attached points still with theirs.</summary>
	public static void Reverse(RouteLayer layer)
	{
		var groups = Groups(layer);
		var orphans = layer.Points.Where(p => p.AttachedTo.Length > 0 && !groups.Any(g => g.Main.Id == p.AttachedTo)).ToList();
		layer.Points.Clear();
		for (int i = groups.Count - 1; i >= 0; i--)
		{
			layer.Points.Add(groups[i].Main);
			layer.Points.AddRange(groups[i].Attached);
		}
		layer.Points.AddRange(orphans);
		layer.UpdatedUtc = DateTime.UtcNow;
	}

	/// <summary>
	/// Splits a route at one of its own points (counting only its own points, 0-based): the first part ends there and the
	/// new second part starts there (that point is in both). Returns the second part, a new route named "… (2)", or null
	/// when the point is the first or last (nothing to split).
	/// </summary>
	public static RouteLayer? Split(RouteLayer layer, int atMain)
	{
		var groups = Groups(layer);
		if (atMain <= 0 || atMain >= groups.Count - 1) return null;
		RouteLayer second = layer.Clone();
		second.Id = Guid.NewGuid();
		second.Name = (layer.Name.Length > 0 ? layer.Name : "Route") + " (2)";
		second.Points.Clear();
		var ids = new Dictionary<string, string>();
		for (int i = atMain; i < groups.Count; i++)
		{
			RoutePoint m = groups[i].Main.Clone();
			ids[m.Id] = m.Id = second.NewPointId();
			second.Points.Add(m);
			foreach (RoutePoint a in groups[i].Attached)
			{
				RoutePoint c = a.Clone();
				c.Id = second.NewPointId();
				c.AttachedTo = ids[a.AttachedTo];
				second.Points.Add(c);
			}
		}
		// The first part keeps the split point but not what came after it.
		var keep = new HashSet<RoutePoint>();
		for (int i = 0; i <= atMain; i++) { keep.Add(groups[i].Main); foreach (var a in groups[i].Attached) keep.Add(a); }
		layer.Points.RemoveAll(p => !keep.Contains(p));
		layer.UpdatedUtc = second.UpdatedUtc = DateTime.UtcNow;
		return second;
	}
}
