using System.Runtime.CompilerServices;

namespace Uplink.Protocol;

public static class RacePhases
{
	public static bool CollectsReadiness(RacePhase phase)
	{
		switch (phase)
		{
		case RacePhase.Preparing:
		case RacePhase.Armed:
			return true;
		case RacePhase.Idle:
		case RacePhase.CountingDown:
		case RacePhase.Running:
		case RacePhase.Ended:
			return false;
		default:
			throw new SwitchExpressionException(phase);
		}
	}

	public static bool CollectsReadiness(RaceState race)
	{
		return CollectsReadiness(race.Phase, race.ReadyAnyTime);
	}

	public static bool CollectsReadiness(RacePhase phase, bool readyAnyTime)
	{
		if (readyAnyTime)
		{
			return (uint)(phase - 1) <= 3u;
		}
		return CollectsReadiness(phase);
	}
}
