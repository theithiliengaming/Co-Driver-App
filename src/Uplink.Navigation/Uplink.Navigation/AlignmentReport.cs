using Uplink.Contracts;

namespace Uplink.Navigation;

public readonly record struct AlignmentReport(int Samples, double ResidualMetres, Vec3 CentreKm, double CentreSpreadMetres, double CentreOffsetMetres, double PhaseOffsetDegrees, double PhaseSpreadDegrees, double DriftDegrees, double CentreAgreementMetres, int Rejected)
{
	public bool CentreExplainsIt
	{
		get
		{
			if (Samples > 0)
			{
				return CentreAgreementMetres < 25.0;
			}
			return false;
		}
	}

	public bool AlreadyGood
	{
		get
		{
			if (Samples > 0)
			{
				return ResidualMetres < 10.0;
			}
			return false;
		}
	}
}
