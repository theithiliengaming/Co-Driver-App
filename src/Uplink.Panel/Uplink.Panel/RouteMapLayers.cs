using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>One layer on the Route Map: a saved route, drawn at its own opacity.</summary>
public sealed record RouteMapLayer
{
	public Guid RouteId { get; init; }
	public bool Shown { get; init; } = true;
	public double Opacity { get; init; } = 1.0;
}

/// <summary>What the Nav Map draws under the route, and what the game overlay shows beside it, to compare routes.</summary>
public static class CompareSource
{
	/// <summary>Nothing.</summary>
	public const string None = "";
	/// <summary>The Route Map's shown layers, as set up there.</summary>
	public const string RouteMap = "routemap";
	/// <summary>Otherwise: a route's id.</summary>
	public static Guid? Route(string? source) => Guid.TryParse(source, out Guid id) ? id : null;
}

/// <summary>
/// The Route Map's layers (up to 5, top first), which one is selected (in colour and the one you edit), and what the
/// Nav Map and game overlay compare against. One layer system for the Route Map, the Nav Map underlay and the second
/// route on the game. Kept in route-map.json beside the app; saved on every change.
/// </summary>
public sealed record RouteMapSettings
{
	public const int MaxLayers = 5;

	public List<RouteMapLayer> Layers { get; init; } = new();
	public int Selected { get; init; }
	/// <summary>Nav Map underlay: <see cref="CompareSource"/>.</summary>
	public string NavMapUnderlay { get; init; } = CompareSource.None;
	/// <summary>Second route on the game overlay: <see cref="CompareSource"/>.</summary>
	public string OverlayCompare { get; init; } = CompareSource.None;
	public double UnderlayOpacity { get; init; } = 0.55;
	/// <summary>Route Map: each point's name beside its icon (on by default).</summary>
	public bool ShowNames { get; init; } = true;

	private static string FilePath => Path.Combine(AppContext.BaseDirectory, "route-map.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static RouteMapSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static RouteMapSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<RouteMapSettings>(File.ReadAllText(FilePath), Json) is { } s) return Fix(s);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new RouteMapSettings();
	}

	public static RouteMapSettings Fix(RouteMapSettings s)
	{
		var layers = (s.Layers ?? new()).Where(l => l.RouteId != Guid.Empty)
			.GroupBy(l => l.RouteId).Select(g => g.First())
			.Take(MaxLayers)
			.Select(l => l with { Opacity = double.IsFinite(l.Opacity) ? Math.Clamp(l.Opacity, 0.1, 1.0) : 1.0 })
			.ToList();
		return s with
		{
			Layers = layers,
			Selected = layers.Count == 0 ? 0 : Math.Clamp(s.Selected, 0, layers.Count - 1),
			NavMapUnderlay = s.NavMapUnderlay ?? "",
			OverlayCompare = s.OverlayCompare ?? "",
			UnderlayOpacity = double.IsFinite(s.UnderlayOpacity) ? Math.Clamp(s.UnderlayOpacity, 0.1, 1.0) : 0.55
		};
	}

	public static void Set(RouteMapSettings settings)
	{
		Current = Fix(settings);
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	public RouteMapLayer? SelectedLayer => Layers.Count == 0 ? null : Layers[Math.Clamp(Selected, 0, Layers.Count - 1)];

	/// <summary>The routes a compare source stands for (never <paramref name="except"/>, the route already drawn).</summary>
	public IEnumerable<(Guid Route, double Opacity)> RoutesFor(string? source, Guid? except)
	{
		if (source == CompareSource.RouteMap)
		{
			foreach (RouteMapLayer l in Layers.Where(l => l.Shown && l.RouteId != except)) yield return (l.RouteId, l.Opacity);
		}
		else if (CompareSource.Route(source) is Guid id && id != except)
		{
			yield return (id, 1.0);
		}
	}
}
