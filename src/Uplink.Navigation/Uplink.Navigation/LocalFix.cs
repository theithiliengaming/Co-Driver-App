using System;
using System.Collections.Generic;
using Uplink.Contracts;

namespace Uplink.Navigation;

/// <summary>
/// Makes a mark local to the planet or moon the racer is on, even when the HUD's local line could not be read.
/// A mark held in system (global) coordinates stays put while the body turns under it, so its distance keeps
/// growing. When the sample has no usable local position but its global position lies on or near a known
/// rotating body, the local position is worked out from the global one with the same body frame the app uses
/// to draw local places, so the mark turns with the body.
/// </summary>
public static class LocalFix
{
	/// <summary>How far above a body's surface (km) a position still counts as "on" it.</summary>
	public const double MaxAltitudeKm = 100.0;

	/// <summary>True when the sample carries its own local position and container, read from the HUD.</summary>
	public static bool HasReadLocal(PositionSample sample)
	{
		return sample.Local.HasValue
			&& !string.IsNullOrEmpty(sample.ContainerClassification)
			&& !sample.Flags.HasFlag(SampleFlags.NoContainer)
			&& !sample.Flags.HasFlag(SampleFlags.LayoutUnresolved);
	}

	/// <summary>
	/// Returns the sample unchanged when it already has a local position read from the HUD. Otherwise, when the
	/// global position is on or near a known rotating body, returns a copy with that body's local position and
	/// container filled in (and <paramref name="inferred"/> set). Returns the sample unchanged when neither
	/// applies, e.g. in open space.
	/// </summary>
	/// <param name="best">Optional: swaps a stored frame for a better one (the live alignment's solved centre).</param>
	public static PositionSample Apply(PositionSample sample, IReadOnlyDictionary<string, ContainerFrame> frames,
		Func<ContainerFrame, ContainerFrame>? best, out bool inferred)
	{
		inferred = false;
		if (HasReadLocal(sample) || sample.Global is not { } global)
		{
			return sample;
		}
		var frame = NearestBody(global, frames);
		if (frame is null)
		{
			return sample;
		}
		if (best is not null)
		{
			frame = best(frame) ?? frame;
		}
		inferred = true;
		return sample with
		{
			Local = frame.GlobalToLocal(global, sample.TimestampUtc),
			ContainerClassification = frame.Classification,
			ContainerName = string.IsNullOrEmpty(frame.Name) ? sample.ContainerName : frame.Name,
			ContainerId = null,
			Flags = sample.Flags & ~(SampleFlags.NoContainer | SampleFlags.LayoutUnresolved),
		};
	}

	/// <summary>The rotating body whose surface is closest to <paramref name="globalKm"/>, if within <see cref="MaxAltitudeKm"/>.</summary>
	public static ContainerFrame? NearestBody(Vec3 globalKm, IReadOnlyDictionary<string, ContainerFrame> frames)
	{
		ContainerFrame? found = null;
		var bestAltitude = double.MaxValue;
		foreach (var frame in frames.Values)
		{
			if (!frame.FacingKnown || frame.RadiusKm <= 0.0)
			{
				continue;
			}
			var altitude = Vec.Distance(globalKm, frame.CentreKm) - frame.RadiusKm;
			if (altitude <= MaxAltitudeKm && altitude > -frame.RadiusKm * 0.5 && altitude < bestAltitude)
			{
				bestAltitude = altitude;
				found = frame;
			}
		}
		return found;
	}
}
