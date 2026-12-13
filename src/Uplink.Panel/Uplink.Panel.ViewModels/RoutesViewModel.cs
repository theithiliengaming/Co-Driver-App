using System;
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
		if (!Store.Save(layer, out string saveProblem))
		{
			layer.Remove(point.Id);
			return saveProblem ?? "could not save the route";
		}
		return "added " + layer.Points.Count + ". " + point.Name + " to " + layer.Name;
	}

	public void Save(RouteLayer layer)
	{
		if (!Store.Save(layer, out string problem))
		{
			_report(problem ?? "could not save the route");
		}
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
