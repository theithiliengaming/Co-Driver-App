using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation;

public enum NavMapShape
{
	RoundedSquare,
	Round
}

/// <summary>Where on the game window a HUD panel is placed (the padding is measured in from there).</summary>
public enum ScreenAnchor
{
	TopLeft,
	TopCentre,
	TopRight,
	MiddleLeft,
	MiddleRight,
	BottomLeft,
	BottomCentre,
	BottomRight
}

/// <summary>Settings ▸ NAV MAP.</summary>
public sealed record NavMapSettings
{
	/// <summary>The whole Nav Map on or off.</summary>
	public bool Shown { get; init; } = true;

	public NavMapShape Shape { get; init; } = NavMapShape.RoundedSquare;

	public ScreenAnchor Anchor { get; init; } = ScreenAnchor.BottomRight;

	/// <summary>Gap from the chosen side(s) of the game window, pixels (sideways and up/down).</summary>
	public int PadX { get; init; } = 40;

	public int PadY { get; init; } = 40;

	/// <summary>Width and height of the map, pixels.</summary>
	public int Size { get; init; } = 340;

	/// <summary>How far ahead the map reaches (player to the top edge), km, when Auto zoom is off.</summary>
	public double RangeKm { get; init; } = 5.0;

	/// <summary>Zoom so the next waypoint stays on the map.</summary>
	public bool AutoZoom { get; init; }

	/// <summary>Also draw the track's own points (start, gates, landmarks), not only the route.</summary>
	public bool TrackPoints { get; init; } = true;

	/// <summary>How see-through the whole map is: 1 = solid, down to 0.2.</summary>
	public double Opacity { get; init; } = 1.0;

	public string ZoomInKey { get; init; } = "";

	public string ZoomOutKey { get; init; } = "";

	public static readonly double[] Ranges = { 0.5, 1, 2, 3, 5, 10, 15, 25, 50 };

	public static readonly NavMapSettings Default = new();

	public NavMapSettings Clamped() => this with
	{
		PadX = Math.Clamp(PadX, 0, 5000),
		PadY = Math.Clamp(PadY, 0, 5000),
		Size = Math.Clamp(Size, 160, 1200),
		Opacity = double.IsFinite(Opacity) ? Math.Clamp(Math.Round(Opacity, 2), 0.2, 1.0) : 1.0,
		RangeKm = Nearest(RangeKm)
	};

	/// <summary>The listed range closest to <paramref name="km"/>.</summary>
	public static double Nearest(double km) => double.IsFinite(km) ? Ranges.OrderBy(r => Math.Abs(Math.Log(r / Math.Max(km, 0.01)))).First() : 5.0;

	/// <summary>One zoom step: in (by &lt; 0, closer) or out (by &gt; 0, farther).</summary>
	public static double Step(double km, int by)
	{
		int at = Array.IndexOf(Ranges, Nearest(km));
		return Ranges[Math.Clamp(at + Math.Sign(by), 0, Ranges.Length - 1)];
	}

	/// <summary>Auto zoom: the smallest range that keeps the next waypoint well inside the map (1 km at least).</summary>
	public static double AutoRange(double? nextKm)
	{
		if (nextKm is not double km || !double.IsFinite(km)) return 5.0;
		double want = Math.Max(1.0, km * 1.3);
		foreach (double r in Ranges)
			if (r >= want) return r;
		return Ranges[^1];
	}
}

/// <summary>
/// The map projection: azimuthal equidistant, centered on the racer. Distances and directions from the racer are
/// true (unlike Mercator, which stretches by 1/cos(latitude): 1.3-1.5x around Daymar's race areas), and over a
/// few tens of km the shapes are as good as flat.
/// </summary>
public static class NavMapProjection
{
	/// <summary>Where <paramref name="point"/> is seen from <paramref name="here"/> (both local to the same body, km): km east and km north.</summary>
	public static (double East, double North) Project(Vec3 here, Vec3 point)
	{
		double hl = Vec.Length(here);
		double pl = Vec.Length(point);
		if (hl <= 0 || pl <= 0) return (0, 0);
		var up = new Vec3(here.X / hl, here.Y / hl, here.Z / hl);
		var q = new Vec3(point.X / pl, point.Y / pl, point.Z / pl);
		(Vec3 east, Vec3 north) = Axes(up);
		double cos = Math.Clamp(Dot(up, q), -1.0, 1.0);
		double c = Math.Acos(cos);
		var t = new Vec3(q.X - cos * up.X, q.Y - cos * up.Y, q.Z - cos * up.Z);
		double az = Math.Atan2(Dot(t, east), Dot(t, north));
		double r = hl * c;
		return (r * Math.Sin(az), r * Math.Cos(az));
	}

	/// <summary>
	/// The other way: the point <paramref name="east"/> / <paramref name="north"/> km from <paramref name="center"/> on the
	/// map, at <paramref name="radiusKm"/> from the body's middle (its height, which a flat map doesn't know).
	/// </summary>
	public static Vec3 Unproject(Vec3 centre, double east, double north, double radiusKm)
	{
		double hl = Vec.Length(centre);
		if (hl <= 0) return centre;
		var up = new Vec3(centre.X / hl, centre.Y / hl, centre.Z / hl);
		(Vec3 e, Vec3 n) = Axes(up);
		double dist = Math.Sqrt(east * east + north * north);
		double c = dist / hl;
		if (dist < 1e-12) return new Vec3(up.X * radiusKm, up.Y * radiusKm, up.Z * radiusKm);
		double se = east / dist, sn = north / dist;
		var dir = new Vec3(se * e.X + sn * n.X, se * e.Y + sn * n.Y, se * e.Z + sn * n.Z);
		double cc = Math.Cos(c), sc = Math.Sin(c);
		return new Vec3((cc * up.X + sc * dir.X) * radiusKm, (cc * up.Y + sc * dir.Y) * radiusKm, (cc * up.Z + sc * dir.Z) * radiusKm);
	}

	/// <summary>
	/// A best guess at the height (distance from the body's middle, km) of a spot: the nearby points' heights, nearer
	/// ones counting more. Null when there are none.
	/// </summary>
	public static double? GuessRadius(Vec3 spot, IEnumerable<Vec3> known, int take = 4)
	{
		var near = known.Select(k => (k, d: Vec.Distance(k, spot))).OrderBy(x => x.d).Take(take).ToList();
		if (near.Count == 0) return null;
		if (near[0].d < 1e-6) return Vec.Length(near[0].k);
		double w = 0, sum = 0;
		foreach (var (k, d) in near)
		{
			double wi = 1.0 / (d * d);
			w += wi;
			sum += wi * Vec.Length(k);
		}
		return sum / w;
	}

	/// <summary>Compass bearing (degrees, 0 = north, 90 = east) from <paramref name="here"/> to <paramref name="point"/>.</summary>
	public static double BearingDeg(Vec3 here, Vec3 point)
	{
		(double e, double n) = Project(here, point);
		return Vec.Normalise360(Math.Atan2(e, n) * 180.0 / Math.PI);
	}

	/// <summary>Turns east/north km so the heading points up: km to the right and km ahead of the racer.</summary>
	public static (double Right, double Ahead) HeadingUp(double east, double north, double headingDeg)
	{
		double h = headingDeg * Math.PI / 180.0;
		return (east * Math.Cos(h) - north * Math.Sin(h), east * Math.Sin(h) + north * Math.Cos(h));
	}

	internal static (Vec3 East, Vec3 North) Axes(Vec3 up)
	{
		// East is along the body's spin; at a pole any direction will do.
		var east = new Vec3(-up.Y, up.X, 0.0);
		double el = Math.Sqrt(east.X * east.X + east.Y * east.Y);
		east = el < 1e-9 ? new Vec3(1, 0, 0) : new Vec3(east.X / el, east.Y / el, 0.0);
		var north = new Vec3(up.Y * east.Z - up.Z * east.Y, up.Z * east.X - up.X * east.Z, up.X * east.Y - up.Y * east.X);
		return (east, north);
	}

	private static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
}

/// <summary>Which way is "up" on the map: the direction of travel when moving, else the way the camera faces.</summary>
public sealed class NavMapHeading
{
	public const double MinTravelMetres = 8.0;

	/// <summary>How far back travel is looked at (long enough for slow position readings).</summary>
	public const double HistorySeconds = 8.0;

	private readonly LinkedList<(Vec3 At, DateTime Utc)> _history = new();

	private string? _container;

	public double? HeadingDeg { get; private set; }

	public bool FromTravel { get; private set; }

	/// <param name="cameraHeadingDeg">Compass heading of the camera, when known (see <see cref="CameraHeading"/>).</param>
	public double? Update(Vec3 here, string container, DateTime utc, double? cameraHeadingDeg)
	{
		if (container != _container)
		{
			_container = container;
			_history.Clear();
		}
		while (_history.First != null && (utc - _history.First.Value.Utc).TotalSeconds > HistorySeconds)
			_history.RemoveFirst();
		if (_history.Last == null || utc > _history.Last.Value.Utc)
			_history.AddLast((here, utc));
		// The newest earlier position at least MinTravelMetres away: recent travel, even when readings are slow.
		Vec3? from = null;
		for (var node = _history.Last?.Previous; node != null; node = node.Previous)
		{
			if (Vec.Distance(node.Value.At, here) * 1000.0 >= MinTravelMetres)
			{
				from = node.Value.At;
				break;
			}
		}
		if (from is Vec3 oldest)
		{
			HeadingDeg = NavMapProjection.BearingDeg(oldest, here);
			FromTravel = true;
		}
		else if (cameraHeadingDeg is double cam && double.IsFinite(cam))
		{
			HeadingDeg = Vec.Normalise360(cam);
			FromTravel = false;
		}
		return HeadingDeg;
	}

	/// <summary>
	/// The camera's compass heading, from any point whose camera angle is known: its bearing minus how far right of
	/// the view it is.
	/// </summary>
	public static double? CameraHeading(Vec3 here, Vec3 point, double? viewAngleDeg) =>
		viewAngleDeg is double v && double.IsFinite(v) ? Vec.Normalise360(NavMapProjection.BearingDeg(here, point) - v) : null;
}

/// <summary>Places a panel of a given size against the game window: a corner, an edge's middle, with padding in from there.</summary>
public static class ScreenPlacement
{
	public static (double Left, double Top) Place(ScreenAnchor anchor, int padX, int padY, double gameX, double gameY, double gameWidth, double gameHeight, double width, double height)
	{
		double left = anchor switch
		{
			ScreenAnchor.TopLeft or ScreenAnchor.MiddleLeft or ScreenAnchor.BottomLeft => gameX + padX,
			ScreenAnchor.TopRight or ScreenAnchor.MiddleRight or ScreenAnchor.BottomRight => gameX + gameWidth - width - padX,
			_ => gameX + (gameWidth - width) / 2.0 + padX
		};
		double top = anchor switch
		{
			ScreenAnchor.TopLeft or ScreenAnchor.TopCentre or ScreenAnchor.TopRight => gameY + padY,
			ScreenAnchor.BottomLeft or ScreenAnchor.BottomCentre or ScreenAnchor.BottomRight => gameY + gameHeight - height - padY,
			_ => gameY + (gameHeight - height) / 2.0 + padY
		};
		return (left, top);
	}

	/// <summary>The padding that puts a panel's top-left at (<paramref name="left"/>, <paramref name="top"/>): after dragging it.</summary>
	public static (int PadX, int PadY) PadFor(ScreenAnchor anchor, double left, double top, double gameX, double gameY, double gameWidth, double gameHeight, double width, double height)
	{
		double padX = anchor switch
		{
			ScreenAnchor.TopLeft or ScreenAnchor.MiddleLeft or ScreenAnchor.BottomLeft => left - gameX,
			ScreenAnchor.TopRight or ScreenAnchor.MiddleRight or ScreenAnchor.BottomRight => gameX + gameWidth - width - left,
			_ => left - (gameX + (gameWidth - width) / 2.0)
		};
		double padY = anchor switch
		{
			ScreenAnchor.TopLeft or ScreenAnchor.TopCentre or ScreenAnchor.TopRight => top - gameY,
			ScreenAnchor.BottomLeft or ScreenAnchor.BottomCentre or ScreenAnchor.BottomRight => gameY + gameHeight - height - top,
			_ => top - (gameY + (gameHeight - height) / 2.0)
		};
		return ((int)Math.Round(padX), (int)Math.Round(padY));
	}
}

/// <summary>What the Nav Map says when it cannot draw the route (yet), naming the track and its moon or planet.</summary>
public static class NavMapNotes
{
	/// <summary>
	/// The everyday name for a container that isn't an "OOC_System_Id_Name" one ("pyro3" → "Bloom"), from the container list
	/// the app loads (its ObjectContainer column); null when it isn't known. Set by the app; the server leaves it unset.
	/// </summary>
	public static Func<string, string?>? CommonName { get; set; }

	/// <summary>
	/// "OOC_Stanton_2b_Daymar" → "Daymar", "OOC_Stanton_1_Hurston" → "Hurston"; "pyro3" → "Bloom" and "pyro5c" → "Adir" from the
	/// container list (owner, 28 Dec 2026: list the common names); anything else as it is.
	/// </summary>
	public static string BodyName(string? container)
	{
		if (string.IsNullOrWhiteSpace(container)) return "";
		string[] parts = container.Split('_', StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length >= 4 && parts[0].Equals("OOC", StringComparison.OrdinalIgnoreCase))
			return string.Join(" ", parts.Skip(3));
		return CommonName?.Invoke(container) is { Length: > 0 } common ? common : container;
	}

	/// <param name="guidanceOn">Something to navigate by: a track chosen on SETUP, or a route on the game (no track needed).</param>
	/// <param name="trackName">What the map is for: the track (SETUP), e.g. "Daymar Dash", or with no track the route on the game.</param>
	/// <param name="trackContainer">The moon or planet it's on, e.g. "OOC_Stanton_2b_Daymar".</param>
	/// <param name="hereContainer">The body the racer is on now, or null when not on one.</param>
	public static string? Note(bool guidanceOn, string? trackName, string? trackContainer, bool hasPosition, string? hereContainer, int marks, bool northUp)
	{
		string track = string.IsNullOrWhiteSpace(trackName) ? "the track" : "'" + trackName + "'";
		string trackBody = BodyName(trackContainer);
		if (!guidanceOn)
			return "Nothing to show - put a route on the game (Nav Map ⚙ ▸ Route on the Game) or choose a track on SETUP";
		if (!hasPosition || string.IsNullOrEmpty(hereContainer))
			return trackBody.Length > 0
				? "Fly to " + trackBody + " to use the map - " + track + " is there"
				: "No position yet - fly to the moon or planet of " + track;
		if (marks == 0)
		{
			if (trackBody.Length > 0 && !string.Equals(BodyName(hereContainer), trackBody, StringComparison.OrdinalIgnoreCase))
				return "You are on " + BodyName(hereContainer) + " - " + track + " is on " + trackBody + ". Fly to " + trackBody + " to use the map";
			return "No route or track points on " + BodyName(hereContainer);
		}
		return northUp ? "North up - drive a little to turn it heading-up" : null;
	}
}
