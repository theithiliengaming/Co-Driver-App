using System;
using System.Collections.Generic;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>The rough turn to make for the next route point.</summary>
public enum TurnCall
{
	Straight,
	Right30,
	Left30,
	Right60,
	Left60,
	Right90,
	Left90,
	TurnAround,
}

/// <summary>A turn call: which way, the exact angle (positive = right), and what it was measured against.</summary>
/// <param name="FromTravel">True when measured against the direction of travel, false when against where the camera looks.</param>
public sealed record TurnReading(TurnCall Call, double AngleDeg, bool FromTravel);

/// <summary>
/// Works out which way to turn for the next route point. Against the direction of travel (the last few
/// seconds of positions, on the planet's surface plane) when moving, so free-look does not swing it;
/// against where the camera looks when standing still. The angle is sorted into straight on, 30°, 60°,
/// 90° left or right, or turn around, with a little hysteresis so the call does not flicker on a boundary.
/// </summary>
public sealed class TurnGuide
{
	/// <summary>Moved at least this far (metres) within <see cref="HistorySeconds"/>: travel gives the heading.</summary>
	public const double MinTravelMetres = 15.0;

	public const double HistorySeconds = 4.0;

	/// <summary>Degrees past a boundary before the call changes.</summary>
	public const double Hysteresis = 5.0;

	private readonly LinkedList<(Vec3 Local, DateTime Utc)> _history = new LinkedList<(Vec3, DateTime)>();

	private string _container = "";

	private TurnCall? _last;

	/// <summary>Bucket boundaries (absolute degrees): under 15 straight, under 45 → 30°, under 75 → 60°, under 135 → 90°, else turn around.</summary>
	public static TurnCall Classify(double rightDeg)
	{
		var a = Math.Abs(rightDeg);
		var right = rightDeg >= 0;
		if (a < 15) return TurnCall.Straight;
		if (a < 45) return right ? TurnCall.Right30 : TurnCall.Left30;
		if (a < 75) return right ? TurnCall.Right60 : TurnCall.Left60;
		if (a < 135) return right ? TurnCall.Right90 : TurnCall.Left90;
		return TurnCall.TurnAround;
	}

	/// <summary>The arrow's angle for a call (0 = straight up, positive = clockwise), and its short text.</summary>
	public static (double ArrowDeg, string Text) Describe(TurnCall call) => call switch
	{
		TurnCall.Right30 => (30, "30° R"),
		TurnCall.Left30 => (-30, "30° L"),
		TurnCall.Right60 => (60, "60° R"),
		TurnCall.Left60 => (-60, "60° L"),
		TurnCall.Right90 => (90, "90° R"),
		TurnCall.Left90 => (-90, "90° L"),
		TurnCall.TurnAround => (180, "TURN AROUND"),
		_ => (0, "STRAIGHT"),
	};

	public void Reset()
	{
		_history.Clear();
		_last = null;
	}

	/// <summary>
	/// One update: where the racer is (local to <paramref name="container"/>, km), the next point (same frame),
	/// and the camera's angle to it if known (degrees, positive = right). Null when there is nothing to go on.
	/// </summary>
	public TurnReading? Update(Vec3 hereLocal, string container, DateTime utc, Vec3 targetLocal, double? viewAngleDeg)
	{
		if (container != _container)
		{
			_container = container;
			Reset();
		}
		while (_history.First != null && (utc - _history.First.Value.Utc).TotalSeconds > HistorySeconds)
		{
			_history.RemoveFirst();
		}
		if (_history.Last == null || utc > _history.Last.Value.Utc)
		{
			_history.AddLast((hereLocal, utc));
		}

		double? angle = null;
		var fromTravel = false;
		foreach (var (old, _) in _history)
		{
			var travel = Sub(hereLocal, old);
			if (Length(travel) * 1000.0 < MinTravelMetres)
			{
				break; // the oldest is the farthest back; if it is too close, so are the rest
			}
			angle = RightAngle(hereLocal, travel, Sub(targetLocal, hereLocal));
			fromTravel = angle.HasValue;
			break;
		}
		if (angle == null && viewAngleDeg is { } view && double.IsFinite(view))
		{
			angle = view;
		}
		if (angle is not { } a)
		{
			return null;
		}

		var call = Classify(a);
		if (_last is { } last && last != call && Classify(Nudge(a, last)) == last)
		{
			call = last; // still within the hysteresis band of the previous call
		}
		_last = call;
		return new TurnReading(call, a, fromTravel);
	}

	/// <summary>
	/// Signed angle (degrees, positive = right) from <paramref name="forward"/> to <paramref name="toTarget"/>,
	/// both flattened onto the surface plane at <paramref name="here"/> (up = away from the body's centre).
	/// </summary>
	public static double? RightAngle(Vec3 here, Vec3 forward, Vec3 toTarget)
	{
		var upLength = Length(here);
		if (upLength <= 0)
		{
			return null;
		}
		var up = Scale(here, 1.0 / upLength);
		var f = Flatten(forward, up);
		var t = Flatten(toTarget, up);
		if (Length(f) < 1e-9 || Length(t) < 1e-9)
		{
			return null;
		}
		var cross = Cross(f, t);
		// Right-handed axes: a positive turn about "up" is to the left, so right is negative.
		var left = Math.Atan2(Dot(up, cross), Dot(f, t)) * 180.0 / Math.PI;
		return -left;
	}

	private static double Nudge(double angle, TurnCall towards)
	{
		var (target, _) = Describe(towards);
		var target180 = target == 180 ? Math.Sign(angle == 0 ? 1 : angle) * 180 : target;
		return angle + Math.Sign(target180 - angle) * Hysteresis;
	}

	private static Vec3 Flatten(Vec3 v, Vec3 up) => Sub(v, Scale(up, Dot(v, up)));

	private static Vec3 Sub(Vec3 a, Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

	private static Vec3 Scale(Vec3 a, double k) => new(a.X * k, a.Y * k, a.Z * k);

	private static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

	private static Vec3 Cross(Vec3 a, Vec3 b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

	private static double Length(Vec3 a) => Math.Sqrt(Dot(a, a));
}
