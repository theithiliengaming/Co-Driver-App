using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel.ViewModels;

/// <summary>
/// What the My Routes window works with: the racer's route layers, the track being navigated, and the
/// current position for marking. Plain class (the recovered project runs no MVVM generators); the
/// window redraws on <see cref="RouteStore.Changed"/>.
/// </summary>
public sealed class RoutesViewModel
{
	private readonly Func<MapDefinition?> _track;

	private readonly Func<PositionSample?> _latest;

	private readonly Action<string> _report;

	/// <summary>The game's container for a moon or planet as a file names it ("Daymar", "Stanton2b", "OOC_Stanton_2b_Daymar"); null if unknown. Set by the shell.</summary>
	public Func<string, string?> ContainerFor { get; set; } = _ => null;

	/// <summary>
	/// Routes from a spreadsheet (v1.5.4): a new route per moon or planet in the file (named after the file), or - with
	/// <paramref name="into"/> - the rows for that route's moon or planet added to its end. Rows with no moon or planet column
	/// go to the route being added to, or to where you are in the game now.
	/// </summary>
	public (List<RouteLayer> Made, string Message) ImportCsv(string text, string fileName, RouteLayer? into)
	{
		List<CsvPoint>? rows = RouteCsv.Read(text, out string? problem, out List<string> notes);
		if (rows == null) return (new(), fileName + " was not imported: " + problem);
		string here = _latest()?.ContainerClassification ?? "";
		string ContainerOf(CsvPoint p) => p.Body.Length == 0 ? (into?.Container ?? here) : ContainerFor(p.Body) ?? "?" + p.Body;
		var groups = rows.GroupBy(ContainerOf).ToList();
		var unknown = groups.Where(g => g.Key.StartsWith('?')).Select(g => g.Key[1..]).ToList();
		var made = new List<RouteLayer>();
		int added = 0, over = 0;
		void Fill(RouteLayer layer, IEnumerable<CsvPoint> points)
		{
			foreach (CsvPoint p in points)
			{
				if (layer.Points.Count >= RouteLayer.MaxPoints) { over++; continue; }
				layer.Points.Add(new RoutePoint
				{
					Id = layer.NewPointId(),
					Name = p.Name.Length > 60 ? p.Name[..60] : p.Name,
					Note = p.Note,
					Icon = p.Icon ?? RouteIcons.Default,
					Colour = p.Colour ?? RouteColours.Default,
					Shown = p.Shown,
					X = p.X,
					Y = p.Y,
					Z = p.Z,
					MarkedUtc = DateTime.UtcNow
				});
				added++;
			}
		}
		string baseName = System.IO.Path.GetFileNameWithoutExtension(fileName);
		if (into != null)
		{
			string want = into.Container;
			var mine = groups.Where(g => want.Length == 0 || string.Equals(g.Key, want, StringComparison.Ordinal)).SelectMany(g => g).ToList();
			int others = rows.Count - mine.Count;
			Fill(into, mine);
			Save(into);
			string msg = $"{added} point{(added == 1 ? "" : "s")} added to '{into.Name}' from {fileName}";
			if (others > 0) msg += $"; {others} on other moons or planets left out (import the file from the Route List to make routes for them)";
			if (over > 0) msg += $"; {over} more than a route can hold ({RouteLayer.MaxPoints}) left out";
			return (made, msg + (notes.Count > 0 ? "; " + string.Join("; ", notes) : ""));
		}
		foreach (var g in groups.Where(g => !g.Key.StartsWith('?')))
		{
			string body = NavMapNotes.BodyName(g.Key);
			string name = groups.Count(x => !x.Key.StartsWith('?')) > 1 && body.Length > 0 ? $"{baseName} · {body}" : baseName;
			RouteLayer layer = Store.Create(name, null, body, g.Key, save: false);
			Fill(layer, g);
			made.Add(layer);
		}
		string text2 = made.Count == 0 ? $"{fileName} was not imported" : $"{fileName}: {added} point{(added == 1 ? "" : "s")} in {made.Count} new route{(made.Count == 1 ? "" : "s")} ({string.Join(", ", made.Select(m => m.Name))}) - press Save to keep {(made.Count == 1 ? "it" : "them")}";
		if (unknown.Count > 0) text2 += $"; rows on {string.Join(", ", unknown.Distinct())} skipped - Uplink doesn't know that moon or planet";
		if (over > 0) text2 += $"; {over} more than a route can hold ({RouteLayer.MaxPoints}) left out - filter the sheet first";
		if (notes.Count > 0) text2 += "; " + string.Join("; ", notes);
		return (made, text2);
	}

	public RoutesViewModel(RouteStore store, Func<MapDefinition?> track, Func<PositionSample?> latest, Action<string> report)
	{
		Store = store;
		_track = track;
		_latest = latest;
		_report = report;
	}

	public RouteStore Store { get; }

	/// <summary>The route recorder (one for the app, so the mark key can reach it while a recording runs).</summary>
	public RouteRecorder Recorder { get; init; } = new RouteRecorder();

	/// <summary>The current position with a local fix, or null.</summary>
	public PositionSample? Latest()
	{
		return _latest();
	}

	/// <summary>Saves a finished recording as a route for <paramref name="track"/> and makes it the overlay layer.</summary>
	public RouteLayer? SaveRecording(string name, out string message)
	{
		if (Recorder.Points.Count < 2)
		{
			message = "a route needs at least two points - fly a little further";
			return null;
		}
		MapDefinition track = Track;
		bool sameMoon = track != null && track.Frame.Container == Recorder.Container;
		RouteLayer layer = Recorder.ToLayer(UniqueName(string.IsNullOrWhiteSpace(name) ? "Recorded route" : name.Trim()), sameMoon ? track.Id : null, sameMoon ? track.Name : "");
		if (!Store.Edited(layer, out string problem))
		{
			message = problem ?? "could not save the route";
			return null;
		}
		Store.SetActive(layer.Id);
		message = "'" + layer.Name + "' saved: " + layer.Points.Count + " points";
		return layer;
	}

	/// <summary>The racer's saved places (navigation card ▸ Saved places).</summary>
	public Func<IReadOnlyList<NavPoint>> SavedPlaces { get; init; } = () => Array.Empty<NavPoint>();

	/// <summary>The tracks (maps) installed here, for choosing which one a route is for.</summary>
	public Func<IReadOnlyList<MapDefinition>> Tracks { get; init; } = () => Array.Empty<MapDefinition>();

	/// <summary>The container list's id for a moon or planet (v2.1.5: a route makes a track file where no track is yet).</summary>
	public Func<string, int?> ContainerIdOf { get; init; } = _ => null;

	/// <summary>v2.1: true when this account has a staff key (only staff send routes to Race Control).</summary>
	public Func<bool> IsStaff { get; init; } = () => false;

	/// <summary>v2.1: sends a route to Race Control's Track Library as an official track; null when done, else the problem.</summary>
	public Func<RouteLayer, Task<string?>> SendToRaceControl { get; init; } = _ => Task.FromResult<string?>("not connected to the server");

	/// <summary>Planet and moon frames, for placing lat/long and global places.</summary>
	public Func<IReadOnlyDictionary<string, ContainerFrame>> Frames { get; init; } = () => new Dictionary<string, ContainerFrame>();

	/// <summary>
	/// Makes a route from places (new, or added to <paramref name="into"/>), for <paramref name="track"/>.
	/// Returns the route, or null with the reason.
	/// </summary>
	public RouteLayer? RouteFromPlaces(MapDefinition track, IReadOnlyList<PlaceOnTrack> chosen, string name, RouteLayer? into, out string message)
	{
		RouteLayer layer = into ?? new RouteLayer
		{
			Name = UniqueName(string.IsNullOrWhiteSpace(name) ? ("My " + track.Name + " line") : name.Trim()),
			ForMapId = track.Id,
			ForMapName = track.Name,
			Container = track.Frame.Container
		};
		if (into != null && into.Container.Length > 0 && into.Container != track.Frame.Container)
		{
			message = "'" + into.Name + "' is on " + into.Container + ", not on " + track.Name + "'s moon";
			return null;
		}
		int added = Uplink.Navigation.RouteFromPlaces.AddTo(layer, chosen, track.Frame.Container);
		if (added == 0)
		{
			message = "none of the ticked places are on " + track.Name + "'s moon";
			return null;
		}
		if (!Store.Edited(layer, out string problem))
		{
			message = problem ?? "could not save the route";
			return null;
		}
		if (into == null || Store.ActiveId == null)
		{
			Store.SetActive(layer.Id);
		}
		message = added + " places " + ((into == null) ? "made into '" : "added to '") + layer.Name + "'";
		return layer;
	}

	/// <summary>Starts following the route again from its first point (the overlay's NEXT banner).</summary>
	public Action ResetProgress { get; init; } = () => { };

	public MapDefinition? Track => _track();

	/// <summary>A new, empty route for the track being navigated (or for wherever the first mark is made).</summary>
	public RouteLayer NewRoute()
	{
		MapDefinition track = Track;
		// No track: the route is for the moon or planet you're on (owner, v2.1.5: routes belong to their body).
		string here = track == null && _latest() is { Local: not null } s && !string.IsNullOrEmpty(s.ContainerClassification) ? s.ContainerClassification : "";
		string body = NavMapNotes.BodyName(here);
		string name = track != null ? "My " + track.Name + " line" : body.Length > 0 ? "My " + body + " route" : "My route";
		RouteLayer layer = Store.Create(UniqueName(name), track?.Id, track?.Name ?? "", track?.Frame.Container ?? here, save: false);
		if (Store.ActiveId == null)
		{
			Store.SetActive(layer.Id);
		}
		return layer;
	}

	/// <summary>Adds the current position to <paramref name="layer"/>. Returns what happened, for the status line.</summary>
	/// <summary>Where your party members are now (set by the shell; empty when you're not in a party).</summary>
	public Func<IReadOnlyList<PartySpot>> PartySpots { get; set; } = () => Array.Empty<PartySpot>();

	/// <summary>Adds a party member's spot to a route, like the mark key does for yours.</summary>
	public string AddSpot(RouteLayer layer, PartySpot spot, string? name)
	{
		if (layer.Points.Count >= RouteLayer.MaxPoints) return $"a route holds at most {RouteLayer.MaxPoints} points";
		if (layer.Container.Length > 0 && !string.Equals(layer.Container, spot.Container, StringComparison.Ordinal))
			return $"this route is on {layer.Container}; {spot.Name} is on {spot.Container}";
		layer.Container = spot.Container;
		RoutePoint point = new RoutePoint
		{
			Id = layer.NewPointId(),
			Name = RouteLayer.Trimmed(string.IsNullOrWhiteSpace(name) ? spot.Name + "'s spot" : name.Trim()),
			Icon = "flag",
			X = spot.X,
			Y = spot.Y,
			Z = spot.Z,
			MarkedUtc = DateTime.UtcNow
		};
		layer.Points.Add(point);
		Store.PlaceMarked(layer, point);
		if (!Store.Edited(layer, out string? problem))
		{
			layer.Remove(point.Id);
			return problem ?? "could not save the route";
		}
		return $"added {point.Name} to {layer.Name}";
	}

	/// <summary>
	/// A new route made of this route's points followed by the others' (in that order), with their names, notes, icons,
	/// colors and ties. Points on another moon or planet than the first are left out.
	/// </summary>
	public (RouteLayer? Made, string Message) Merge(RouteLayer first, IReadOnlyList<RouteLayer> others, string name)
	{
		RouteLayer made = Store.Create(RouteLayer.Trimmed(string.IsNullOrWhiteSpace(name) ? first.Name + " (merged)" : name), first.ForMapId, first.ForMapName, first.Container, save: false);
		made.ObstaclesAreWaypoints = first.ObstaclesAreWaypoints;
		int skipped = 0, added = 0;
		foreach (RouteLayer from in new[] { first }.Concat(others))
		{
			if (made.Container.Length > 0 && from.Container.Length > 0 && !string.Equals(made.Container, from.Container, StringComparison.Ordinal))
			{
				skipped += from.Points.Count;
				continue;
			}
			if (made.Container.Length == 0) made.Container = from.Container;
			Dictionary<string, string> ids = new Dictionary<string, string>(StringComparer.Ordinal);
			List<RoutePoint> copies = new List<RoutePoint>();
			foreach (RoutePoint p in from.Points)
			{
				if (made.Points.Count + copies.Count >= RouteLayer.MaxPoints) { skipped++; continue; }
				RoutePoint c = p.Clone();
				c.Id = made.NewPointId();
				ids[p.Id] = c.Id;
				copies.Add(c);
				made.Points.Add(c);
			}
			// v1.5.4: attachments follow too (they used to keep the old route's point ids).
			foreach (RoutePoint c in copies) RoutePicks.Relink(c, o => ids.GetValueOrDefault(o, ""));
			added += copies.Count;
		}
		if (!Store.Edited(made, out string? problem)) return (null, problem ?? "could not save the merged route");
		return (made, $"'{made.Name}' made from {1 + others.Count} routes: {added} points" + (skipped > 0 ? $" ({skipped} on another moon or planet, or over {RouteLayer.MaxPoints}, left out)" : "") + ". Reorder and edit them below.");
	}

	/// <summary>
	/// Copies the picked points of another route onto the end of this one (in the other route's order). Ties between
	/// copied points come along; ties to points left behind are dropped. Points on another moon or planet are skipped.
	/// </summary>
	public string CopyPoints(RouteLayer into, RouteLayer from, IReadOnlyList<RoutePoint> picked)
	{
		if (into.Container.Length > 0 && from.Container.Length > 0 && !string.Equals(into.Container, from.Container, StringComparison.Ordinal))
			return $"'{from.Name}' is on another moon or planet - nothing copied";
		if (into.Container.Length == 0) into.Container = from.Container;
		Dictionary<string, string> ids = new Dictionary<string, string>(StringComparer.Ordinal);
		List<RoutePoint> copies = new List<RoutePoint>();
		int skipped = 0;
		HashSet<string> wanted = new HashSet<string>(picked.Select(p => p.Id), StringComparer.Ordinal);
		foreach (RoutePoint p in from.Points.Where(p => wanted.Contains(p.Id)))
		{
			if (into.Points.Count >= RouteLayer.MaxPoints) { skipped++; continue; }
			RoutePoint c = p.Clone();
			c.Id = into.NewPointId();
			ids[p.Id] = c.Id;
			copies.Add(c);
			into.Points.Add(c);
		}
		foreach (RoutePoint c in copies) RoutePicks.Relink(c, o => ids.GetValueOrDefault(o, ""));
		Save(into);
		return $"copied {copies.Count} point{(copies.Count == 1 ? "" : "s")} from '{from.Name}' to the end of '{into.Name}'" + (skipped > 0 ? $" ({skipped} over the {RouteLayer.MaxPoints}-point limit left out)" : "");
	}

	/// <summary>
	/// v1.5.4: New Route from Points… - a new route (saved) of points picked from your routes, in the order picked, on the
	/// first pick's moon or planet. Returns the route and what happened.
	/// </summary>
	public (RouteLayer? Made, string Message) NewFromPoints(string name, IReadOnlyList<RoutePicks.Pick> picks)
	{
		if (picks.Count == 0) return (null, "tick at least one point");
		RoutePicks.Result built = RoutePicks.Build(name, picks);
		RouteLayer layer = Store.Create(built.Made.Name, built.Made.ForMapId, built.Made.ForMapName, built.Made.Container, save: false);
		layer.ObstaclesAreWaypoints = built.Made.ObstaclesAreWaypoints;
		layer.Points.AddRange(built.Made.Points);
		Save(layer);
		int routes = picks.Select(p => p.From.Id).Distinct().Count();
		string left = (built.OtherBody > 0 ? $" {built.OtherBody} on another moon or planet left out." : "") + (built.OverLimit > 0 ? $" {built.OverLimit} over the {RouteLayer.MaxPoints}-point limit left out." : "");
		return (layer, $"'{layer.Name}' made from {built.Added} point{(built.Added == 1 ? "" : "s")} of {routes} route{(routes == 1 ? "" : "s")}.{left} Reorder and edit them in the editor.");
	}

	/// <summary>A stand-alone route (not saved here) holding just the picked points, for exporting.</summary>
	public static RouteLayer Subset(RouteLayer from, IReadOnlyList<RoutePoint> picked, string name)
	{
		RouteLayer part = new RouteLayer
		{
			Name = RouteLayer.Trimmed(string.IsNullOrWhiteSpace(name) ? from.Name + " (part)" : name),
			ForMapId = from.ForMapId, ForMapName = from.ForMapName, Container = from.Container,
			ObstaclesAreWaypoints = from.ObstaclesAreWaypoints
		};
		HashSet<string> kept = new HashSet<string>(picked.Select(p => p.Id), StringComparer.Ordinal);
		foreach (RoutePoint p in from.Points.Where(p => kept.Contains(p.Id)))
		{
			RoutePoint c = p.Clone();
			if (!kept.Contains(c.TieFrom)) c.TieFrom = "";
			if (!kept.Contains(c.TieTo)) c.TieTo = "";
			part.Points.Add(c);
		}
		return part;
	}

	/// <summary>
	/// A point placed on the Route Map: where you clicked, at a guessed height (the points around it), marked as a guess
	/// until it's re-logged in the game. Styled like the last point; goes where new points go.
	/// </summary>
	public (RoutePoint? Point, string Message) AddOnMap(RouteLayer layer, Vec3 at)
	{
		if (layer.Points.Count >= RouteLayer.MaxPoints) return (null, $"a route holds at most {RouteLayer.MaxPoints} points");
		if (layer.Container.Length == 0) return (null, "this route has no moon or planet yet - mark its first point in the game");
		RoutePoint point = new RoutePoint
		{
			Id = layer.NewPointId(),
			Name = "Map point " + (layer.Points.Count + 1),
			X = at.X, Y = at.Y, Z = at.Z,
			MarkedUtc = DateTime.UtcNow,
			HeightGuessed = true
		};
		layer.Points.Add(point);
		Store.StyleLikeLast(layer, point);
		Store.PlaceMarked(layer, point);
		Save(layer);
		return (point, "added '" + point.Name + "' (height is a guess until you re-log it in the game)");
	}

	/// <summary>Mark (v1.5): puts this point where you are in the game now, on the route's moon or planet (an attached hazard's Mark button).</summary>
	public string MarkPointHere(RouteLayer layer, RoutePoint point)
	{
		if (point.Locked) return (point.Name.Length > 0 ? point.Name : "the point") + " is locked - unlock it to mark it";
		if (_latest() is not { Local: { } here } sample)
			return "mark: no position from the game yet";
		if (layer.Container.Length > 0 && !string.Equals(sample.ContainerClassification, layer.Container, StringComparison.Ordinal))
			return "mark: you're not on " + layer.Container + " (the route's moon or planet)";
		point.X = here.X;
		point.Y = here.Y;
		point.Z = here.Z;
		point.HeightGuessed = false;
		point.Unmarked = false;
		point.MarkedUtc = sample.TimestampUtc;
		Save(layer);
		return "marked " + (point.Name.Length > 0 ? point.Name : "the point") + " where you are";
	}

	/// <summary>The points still to be marked in the game (attached hazards and obstacles made with +).</summary>
	public static List<RoutePoint> Unmarked(RouteLayer layer) => layer.Points.Where(p => p.Unmarked).ToList();

	public string MarkInto(RouteLayer layer, string? name)
	{
		// Re-log waiting: move that point here instead of adding one.
		if (Store.Relog is { } relog && Store.Find(relog.Layer) is { } relogLayer && relogLayer.Points.FirstOrDefault(p => p.Id == relog.Point) is { } moving)
		{
			if (_latest() is not { Local: { } here } sample || !string.Equals(sample.ContainerClassification, relogLayer.Container, StringComparison.Ordinal))
				return "re-log: no position on " + (relogLayer.Container.Length > 0 ? relogLayer.Container : "the route's moon or planet") + " yet";
			moving.X = here.X;
			moving.Y = here.Y;
			moving.Z = here.Z;
			moving.HeightGuessed = false;
			moving.Unmarked = false;
			moving.MarkedUtc = sample.TimestampUtc;
			Store.ClearRelog();
			Save(relogLayer);
			return "re-logged " + (moving.Name.Length > 0 ? moving.Name : "the point") + " where you are (height now exact)";
		}

		if (!layer.TryMark(_latest(), name, out RoutePoint point, out string problem))
		{
			return problem ?? "could not mark";
		}
		// Where it goes: at the end, unless My Routes ▸ "New points go" picked a place in the list.
		string? after = Store.InsertAfter(layer.Id);
		Store.StyleLikeLast(layer, point);
		Store.PlaceMarked(layer, point);
		if (!Store.Edited(layer, out string saveProblem))
		{
			layer.Remove(point.Id);
			return saveProblem ?? "could not save the route";
		}
		int at = layer.IndexOf(point.Id) + 1;
		return "added " + at + ". " + point.Name + " to " + layer.Name + ((after == null) ? "" : " (in place " + at + " of " + layer.Points.Count + ")");
	}

	/// <summary>An edit made in My Routes: saved at once, or kept as unsaved when "Save edits automatically" is off.</summary>
	public void Save(RouteLayer layer)
	{
		if (!Store.Edited(layer, out string problem))
		{
			_report(problem ?? "could not save the route");
		}
	}

	/// <summary>Save route: writes the route now, whatever the auto-save setting.</summary>
	public bool SaveNow(RouteLayer layer, out string message)
	{
		if (!Store.Save(layer, out string problem))
		{
			message = problem ?? "could not save the route";
			return false;
		}
		message = "'" + layer.Name + "' saved";
		return true;
	}

	/// <summary>Empty when the layer goes with the track being navigated; otherwise why it is not drawn.</summary>
	public string TrackWarning(RouteLayer layer)
	{
		MapDefinition track = Track;
		// v1.5: with no navigation track an active route is drawn on its own, so there is nothing to warn about.
		if (track == null || RouteTargets.AppliesTo(layer, track) || layer.Container.Length == 0)
		{
			return "";
		}
		string forWhat = (layer.ForMapName.Length > 0) ? layer.ForMapName : layer.Container;
		return "Made for " + forWhat + ", but the navigation track on SETUP is " + track.Name + ", so the overlay hides this route. Choose " + forWhat + "'s track (or no track) on SETUP to see it.";
	}

	private string UniqueName(string name)
	{
		string candidate = name;
		int n = 2;
		while (Exists(candidate))
		{
			candidate = name + " " + n++;
		}
		return candidate;

		bool Exists(string text)
		{
			foreach (RouteLayer layer in Store.All)
			{
				if (string.Equals(layer.Name, text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
	}
}
