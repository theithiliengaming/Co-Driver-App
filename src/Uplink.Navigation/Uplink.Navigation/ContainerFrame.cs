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
		return new ContainerFrame(entry.Classification, entry.Name, new Vec3(entry.CentreKmX, entry.CentreKmY, entry.CentreKmZ), entry.RadiusKm, entry.OrbitalMarkerRadiusKm, entry.RotationSpeedHours, entry.RotationAdjustmentDegrees);
	}

	public ContainerFrame WithCentre(Vec3 centreKm)
	{
		return new ContainerFrame(Classification, Name, centreKm, RadiusKm, OrbitalMarkerRadiusKm, PeriodHours, PhaseAtEpochDegrees);
	}

	public double AngleAt(DateTime utc)
	{
		if (!Rotates)
		{
			return 0.0;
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
