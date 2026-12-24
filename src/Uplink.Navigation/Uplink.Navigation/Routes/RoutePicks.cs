using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Navigation;

/// <summary>
/// v1.5.4: a new route made of points picked from your routes (New Route from Points…), in the order picked. Everything
/// about each point comes along - name, note, icon, color, group, lock, height-guessed and shown - and the links between
/// points (ties and attachments) are kept when both ends were picked. All the points must be on one moon or planet: picks
/// on another are left out.
/// </summary>
public static class RoutePicks
{
	public readonly record struct Pick(RouteLayer From, RoutePoint Point);

	public sealed record Result(RouteLayer Made, int Added, int OtherBody, int OverLimit);

	/// <summary>Builds the new route (not saved). Its moon or planet, and the track it's on, come from the first pick.</summary>
	public static Result Build(string name, IReadOnlyList<Pick> picks)
	{
		RouteLayer? first = picks.Count > 0 ? picks[0].From : null;
		RouteLayer made = new RouteLayer
		{
			Name = RouteLayer.Trimmed(string.IsNullOrWhiteSpace(name) ? "My route" : name),
			Container = first?.Container ?? "",
			ForMapId = first?.ForMapId,
			ForMapName = first?.ForMapName ?? "",
			ObstaclesAreWaypoints = first?.ObstaclesAreWaypoints ?? false,
			UpdatedUtc = DateTime.UtcNow
		};
		var ids = new Dictionary<(Guid Route, string Point), string>();
		var copies = new List<(RoutePoint Copy, Guid Route)>();
		int otherBody = 0, overLimit = 0;
		foreach (Pick pick in picks)
		{
			if (ids.ContainsKey((pick.From.Id, pick.Point.Id))) continue;
			if (made.Container.Length > 0 && pick.From.Container.Length > 0 && !string.Equals(made.Container, pick.From.Container, StringComparison.Ordinal)) { otherBody++; continue; }
			if (made.Container.Length == 0) made.Container = pick.From.Container;
			if (made.Points.Count >= RouteLayer.MaxPoints) { overLimit++; continue; }
			RoutePoint c = pick.Point.Clone();
			c.Id = made.NewPointId();
			ids[(pick.From.Id, pick.Point.Id)] = c.Id;
			made.Points.Add(c);
			copies.Add((c, pick.From.Id));
		}
		foreach (var (c, route) in copies) Relink(c, old => ids.GetValueOrDefault((route, old), ""));
		return new Result(made, copies.Count, otherBody, overLimit);
	}

	/// <summary>Points a copy's ties and attachment at the copies of the points they named (or nothing, if those weren't copied).</summary>
	public static void Relink(RoutePoint copy, Func<string, string> newIdOf)
	{
		copy.TieFrom = copy.TieFrom.Length > 0 ? newIdOf(copy.TieFrom) : "";
		copy.TieTo = copy.TieTo.Length > 0 ? newIdOf(copy.TieTo) : "";
		copy.AttachedTo = copy.AttachedTo.Length > 0 ? newIdOf(copy.AttachedTo) : "";
	}
}
