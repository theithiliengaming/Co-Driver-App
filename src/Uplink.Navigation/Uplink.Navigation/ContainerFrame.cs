using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public sealed class ContainerFrame
{
	public static readonly DateTime Epoch = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public string Classification { get; }

	public string Name { get; }

	public Vec3 CentreKm { get; }

	public double RadiusKm { get; }

	public double OrbitalMarkerRadiusKm { get; }

	public double PeriodHours { get; }

	public double PhaseAtEpochDegrees { get; }

	public bool Rotates => PeriodHours > 0.0;

	/// <summary>
	/// True when which way the body faces is known: it turns, or it stands still at a known angle (Fuego). False for a
	/// body whose turn hasn't been measured yet (Nyx II and III), which can't be used to place anything on the game.
	/// </summary>
	public bool FacingKnown => Rotates || PhaseAtEpochDegrees != 0.0;

	public ContainerFrame(string classification, string name, Vec3 centreKm, double radiusKm, double orbitalMarkerRadiusKm, double periodHours, double phaseAtEpochDegrees)
	{
		Classification = classification;
		Name = name;
		CentreKm = centreKm;
		RadiusKm = radiusKm;
		OrbitalMarkerRadiusKm = orbitalMarkerRadiusKm;
		PeriodHours = periodHours;
		PhaseAtEpochDegrees = phaseAtEpochDegrees;
	}

	public static ContainerFrame From(ContainerEntry entry)
	{
		// v2.1.5 (owner, 1 Jan 2027): an Arena Commander map is a small planet the game names "planet", at 0,0,0, that
		// never turns (its local position equals the global one). A phase of 360° says "facing known, turned by 0°".
		double phase = ArenaCommander.Is(entry.System) && entry.RotationSpeedHours == 0 && entry.RotationAdjustmentDegrees == 0 ? 360.0 : entry.RotationAdjustmentDegrees;
		return new ContainerFrame(entry.Classification, entry.Name, new Vec3(entry.CentreKmX, entry.CentreKmY, entry.CentreKmZ), entry.RadiusKm, entry.OrbitalMarkerRadiusKm, entry.RotationSpeedHours, phase);
	}

	public ContainerFrame WithCentre(Vec3 centreKm)
	{
		return new ContainerFrame(Classification, Name, centreKm, RadiusKm, OrbitalMarkerRadiusKm, PeriodHours, PhaseAtEpochDegrees);
	}

	public double AngleAt(DateTime utc)
	{
		if (!Rotates)
		{
			return Vec.Normalise360(360.0 - PhaseAtEpochDegrees);
		}
		double num = PeriodHours * 3600.0 / 86400.0;
		double num2 = (utc - Epoch).TotalDays / num;
		double num3 = num2 - Math.Floor(num2);
		return Vec.Normalise360(360.0 - (num3 * 360.0 + PhaseAtEpochDegrees));
	}

	public Vec3 RelativeKm(Vec3 globalKm)
	{
		return Vec.Sub(globalKm, CentreKm);
	}

	public Vec3 GlobalToLocal(Vec3 globalKm, DateTime utc)
	{
		return Vec.RotateZ(RelativeKm(globalKm), AngleAt(utc));
	}

	public Vec3 LocalToGlobal(Vec3 localKm, DateTime utc)
	{
		return Vec.Add(Vec.RotateZ(localKm, 0.0 - AngleAt(utc)), CentreKm);
	}
}
