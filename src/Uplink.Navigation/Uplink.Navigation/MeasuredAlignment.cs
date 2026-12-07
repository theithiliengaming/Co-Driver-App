using System;

namespace Uplink.Navigation;

public sealed record MeasuredAlignment
{
	public required string Container { get; init; }

	public int Samples { get; init; }

	public double ResidualMetres { get; init; }

	public double CentreXKm { get; init; }

	public double CentreYKm { get; init; }

	public double CentreZKm { get; init; }

	public double CentreOffsetMetres { get; init; }

	public double CentreSpreadMetres { get; init; }

	public double PhaseOffsetDegrees { get; init; }

	public double ThirdsAgreeMetres { get; init; }

	public double DriftDegrees { get; init; }

	public DateTime MeasuredUtc { get; init; }

	public string DataVersion { get; init; } = "";

	public static MeasuredAlignment From(string container, AlignmentReport report, DateTime measuredUtc, string dataVersion)
	{
		return new MeasuredAlignment
		{
			Container = container,
			Samples = report.Samples,
			ResidualMetres = report.ResidualMetres,
			CentreXKm = report.CentreKm.X,
			CentreYKm = report.CentreKm.Y,
			CentreZKm = report.CentreKm.Z,
			CentreOffsetMetres = report.CentreOffsetMetres,
			CentreSpreadMetres = report.CentreSpreadMetres,
			PhaseOffsetDegrees = report.PhaseOffsetDegrees,
			ThirdsAgreeMetres = report.CentreAgreementMetres,
			DriftDegrees = report.DriftDegrees,
			MeasuredUtc = measuredUtc,
			DataVersion = dataVersion
		};
	}
}
