using System;
using Uplink.Protocol;

namespace Uplink.Panel;

public static class CoreRaceTiming
{
	public static RaceReadout WithRunningTime(RaceReadout readout, RacePhase? phase, DateTime? startUtc, DateTime nowUtc)
	{
		if (phase == RacePhase.Running && startUtc.HasValue)
		{
			DateTime valueOrDefault = startUtc.GetValueOrDefault();
			if (!(nowUtc < valueOrDefault))
			{
				return readout with
				{
					Countdown = SoloRace.Elapsed(nowUtc - valueOrDefault, exact: false)
				};
			}
		}
		return readout;
	}

	public static bool ShouldArm(RacePhase? phase, DateTime? startUtc, DateTime? armedFor, bool tones, bool racing)
	{
		if ((tones & racing) && phase == RacePhase.CountingDown && startUtc.HasValue)
		{
			return startUtc.GetValueOrDefault() != armedFor;
		}
		return false;
	}

	public static bool ShouldSilence(RacePhase? phase)
	{
		bool flag;
		if (phase.HasValue)
		{
			RacePhase valueOrDefault = phase.GetValueOrDefault();
			if ((uint)(valueOrDefault - 3) <= 1u)
			{
				flag = true;
				goto IL_001d;
			}
		}
		flag = false;
		goto IL_001d;
		IL_001d:
		return !flag;
	}
}
