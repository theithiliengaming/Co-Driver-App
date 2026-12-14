using System;

namespace Uplink.Navigation;

/// <summary>
/// How bright each route marker is drawn while driving (My Routes ▸ Marker brightness). In order, the first rule
/// that applies wins:
/// 1. the next <see cref="BrightNext"/> points: full;
/// 2. with "next + points within N km": points that close: full;
/// 3. checkpoints (CP, C, N, Start, Finish) and obstacles (cautions and terrain), each when switched on: their own opacity;
/// 4. beyond <see cref="FarKm"/> (when on): <see cref="FarOpacity"/> (default 20% past 50 km);
/// 5. between <see cref="MidFromKm"/> and <see cref="MidToKm"/> (when on): <see cref="MidOpacity"/>;
/// 6. everything else: <see cref="OtherOpacity"/>.
/// "All points bright" skips all of this: every point full.
/// </summary>
public sealed record MarkerBrightness
{
	/// <summary>How many points from the next one on are drawn full (1 = only the next).</summary>
	public int BrightNext { get; init; } = 1;

	/// <summary>Points no other rule covers.</summary>
	public double OtherOpacity { get; init; } = 0.3;

	public bool MidOn { get; init; }

	public double MidFromKm { get; init; } = 10.0;

	public double MidToKm { get; init; } = 50.0;

	public double MidOpacity { get; init; } = 0.6;

	public bool FarOn { get; init; }

	public double FarKm { get; init; } = 50.0;

	public double FarOpacity { get; init; } = 0.2;

	public bool CheckpointsOn { get; init; }

	public double CheckpointOpacity { get; init; } = 0.8;

	public bool ObstaclesOn { get; init; }

	public double ObstacleOpacity { get; init; } = 0.8;

	public static readonly MarkerBrightness Default = new();

	/// <summary>The same settings with every number kept in range.</summary>
	public MarkerBrightness Clamped()
	{
		double from = Km(MidFromKm), to = Km(MidToKm);
		return this with
		{
			BrightNext = Math.Clamp(BrightNext, 1, 20),
			OtherOpacity = Op(OtherOpacity),
			MidFromKm = Math.Min(from, to),
			MidToKm = Math.Max(from, to),
			MidOpacity = Op(MidOpacity),
			FarKm = Km(FarKm),
			FarOpacity = Op(FarOpacity),
			CheckpointOpacity = Op(CheckpointOpacity),
			ObstacleOpacity = Op(ObstacleOpacity)
		};
	}

	private static double Op(double v) => double.IsFinite(v) ? Math.Clamp(Math.Round(v, 2), 0.0, 1.0) : 0.3;

	private static double Km(double v) => double.IsFinite(v) ? Math.Clamp(Math.Round(v, 1), 0.1, 10000.0) : 50.0;

	/// <summary>Checkpoint-like icons: CP, control (C), navigation (N), Start and Finish.</summary>
	public static bool IsCheckpoint(string icon) => icon is "checkpoint" or "wp-control" or "wp-navigation" or "start" or "finish";

	/// <summary>Obstacle icons: everything in Cautions and Terrain.</summary>
	public static bool IsObstacle(string icon)
	{
		string group = RouteIcons.Find(icon).Group;
		return group == RouteIcons.Cautions || group == RouteIcons.Terrain;
	}

	/// <summary>
	/// Opacity (0..1) of one marker. <paramref name="stepsAhead"/>: 0 for the next point, 1 for the one after, …;
	/// null for points already passed (or when the route is finished).
	/// </summary>
	public double OpacityOf(RouteFocus focus, double focusKm, int? stepsAhead, double? km, string icon)
	{
		if (focus == RouteFocus.All) return 1.0;
		if (stepsAhead is int s && s >= 0 && s < Math.Max(1, BrightNext)) return 1.0;
		if (focus == RouteFocus.NextAndNear && km is double near && near <= focusKm) return 1.0;
		if (CheckpointsOn && IsCheckpoint(icon)) return CheckpointOpacity;
		if (ObstaclesOn && IsObstacle(icon)) return ObstacleOpacity;
		if (FarOn && km is double far && far > FarKm) return FarOpacity;
		if (MidOn && km is double mid && mid >= MidFromKm && mid <= MidToKm) return MidOpacity;
		return OtherOpacity;
	}
}

/// <summary>Which side of the game window the route bar is lined up with.</summary>
public enum RouteBarAnchor
{
	Left,
	Centre,
	Right
}

/// <summary>Where the route bar goes over the game window (Settings ▸ ROUTES ▸ Route bar).</summary>
public static class RouteBarPlacement
{
	/// <summary>
	/// The bar's left edge (pixels). Centre: <paramref name="offset"/> moves it right (negative: left).
	/// Left / Right: <paramref name="offset"/> is the gap from that edge of the game, inwards.
	/// </summary>
	public static double BarLeft(RouteBarAnchor anchor, int offset, double gameX, double gameWidth, double barWidth) => anchor switch
	{
		RouteBarAnchor.Left => gameX + offset,
		RouteBarAnchor.Right => gameX + gameWidth - barWidth - offset,
		_ => gameX + (gameWidth - barWidth) / 2.0 + offset
	};

	/// <summary>The offset that puts the bar's left edge at <paramref name="barLeft"/> (after dragging it).</summary>
	public static int OffsetFor(RouteBarAnchor anchor, double barLeft, double gameX, double gameWidth, double barWidth) => (int)Math.Round(anchor switch
	{
		RouteBarAnchor.Left => barLeft - gameX,
		RouteBarAnchor.Right => gameX + gameWidth - barWidth - barLeft,
		_ => barLeft - (gameX + (gameWidth - barWidth) / 2.0)
	});
}
