using System;
using System.Runtime.CompilerServices;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel;

public static class RaceRecordingRule
{
	public static CaptureWish WishForRace(RaceState? race, bool connected, bool readyForGeneration, DateTime nowUtc, double preRollSeconds = 10.0)
	{
		if (ForRace(race, connected, readyForGeneration, nowUtc, preRollSeconds) != RaceRecordingIntent.Start)
		{
			return CaptureWish.Nothing;
		}
		return CaptureWish.Recording;
	}

	public static CaptureWish Apply(CaptureWish current, RacerControl? control, DateTime nowUtc, double freshSeconds = 30.0)
	{
		if ((object)control == null)
		{
			return current;
		}
		switch (control.Command)
		{
		case RacerCommand.StopRecording:
		{
			CaptureWish result = current;
			result.Record = false;
			return result;
		}
		case RacerCommand.StopPublishing:
		{
			CaptureWish result = current;
			result.Publish = false;
			return result;
		}
		case RacerCommand.StartPublishing:
		{
			if (!IsFresh(control, nowUtc, freshSeconds))
			{
				return current;
			}
			CaptureWish result = current;
			result.Publish = true;
			return result;
		}
		case RacerCommand.StartRecording:
			if (!IsFresh(control, nowUtc, freshSeconds))
			{
				return current;
			}
			return CaptureWish.Recording;
		default:
			return current;
		}
	}

	public static bool ApplyEngine(bool current, RacerControl? control, DateTime nowUtc, double freshSeconds = 30.0)
	{
		if ((object)control == null)
		{
			return current;
		}
		return control.Command switch
		{
			RacerCommand.Disarm => false, 
			RacerCommand.Arm => IsFresh(control, nowUtc, freshSeconds) | current, 
			_ => current, 
		};
	}

	private static bool IsFresh(RacerControl control, DateTime nowUtc, double freshSeconds)
	{
		if (control.SentUtcMicros <= 0)
		{
			return true;
		}
		TimeSpan timeSpan = nowUtc - ProtocolTime.FromMicros(control.SentUtcMicros);
		if (timeSpan <= TimeSpan.FromSeconds(freshSeconds))
		{
			return timeSpan > TimeSpan.FromSeconds(0.0 - freshSeconds);
		}
		return false;
	}

	public static RaceRecordingIntent ForRace(RaceState? race, bool connected, bool readyForGeneration, DateTime nowUtc, double preRollSeconds = 10.0)
	{
		if (!connected)
		{
			return RaceRecordingIntent.Stop;
		}
		if ((object)race == null)
		{
			return RaceRecordingIntent.None;
		}
		RacePhase phase = race.Phase;
		switch (phase)
		{
		case RacePhase.Running:
			if (readyForGeneration)
			{
				return RaceRecordingIntent.Start;
			}
			goto case RacePhase.Preparing;
		case RacePhase.CountingDown:
			if (readyForGeneration)
			{
				return RaceRecordingIntent.Start;
			}
			goto case RacePhase.Preparing;
		case RacePhase.Idle:
		case RacePhase.Ended:
			return RaceRecordingIntent.Stop;
		case RacePhase.Preparing:
		case RacePhase.Armed:
			return RaceRecordingIntent.None;
		default:
			throw new SwitchExpressionException(phase);
		}
	}

	public static bool EngineForRace(RaceState? race, bool connected, bool awaited, bool readyForGeneration)
	{
		if (!connected || (object)race == null)
		{
			return false;
		}
		if (!awaited && !readyForGeneration)
		{
			return false;
		}
		RacePhase phase = race.Phase;
		switch (phase)
		{
		case RacePhase.Preparing:
		case RacePhase.Armed:
		case RacePhase.CountingDown:
		case RacePhase.Running:
			return true;
		case RacePhase.Idle:
		case RacePhase.Ended:
			return false;
		default:
			throw new SwitchExpressionException(phase);
		}
	}
}
