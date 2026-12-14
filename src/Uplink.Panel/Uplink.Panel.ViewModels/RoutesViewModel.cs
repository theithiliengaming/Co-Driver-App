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
		if (!Store.Save(layer, out string problem))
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
		if (!Store.Save(layer, out string problem))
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
		string name = (track == null) ? "My route" : ("My " + track.Name + " line");
		RouteLayer layer = Store.Create(UniqueName(name), track?.Id, track?.Name ?? "", track?.Frame.Container ?? "");
		if (Store.ActiveId == null)
		{
			Store.SetActive(layer.Id);
		}
		return layer;
	}

	/// <summary>Adds the current position to <paramref name="layer"/>. Returns what happened, for the status line.</summary>
	public string MarkInto(RouteLayer layer, string? name)
	{
		if (!layer.TryMark(_latest(), name, out RoutePoint point, out string problem))
		{
			return problem ?? "could not mark";
		}
		// Where it goes: at the end, unless My Routes ▸ "New points go" picked a place in the list.
		string? after = Store.InsertAfter(layer.Id);
		Store.PlaceMarked(layer, point);
		if (!Store.Save(layer, out string saveProblem))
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
		if (track == null)
		{
			return "No track is chosen on SETUP - the layer is drawn once one is.";
		}
		if (RouteTargets.AppliesTo(layer, track) || layer.Container.Length == 0)
		{
			return "";
		}
		string forWhat = (layer.ForMapName.Length > 0) ? layer.ForMapName : layer.Container;
		return "Made for " + forWhat + "; the track now is " + track.Name + ", so this layer is not drawn.";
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
