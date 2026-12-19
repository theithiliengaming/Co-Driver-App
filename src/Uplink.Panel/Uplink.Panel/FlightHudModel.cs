using System;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;
using Uplink.Panel.ViewModels;
using Uplink.Panel.Views;

namespace Uplink.Panel;

/// <summary>Works out what the flight HUD shows from the flight practice run and where you are.</summary>
public static class FlightHudModel
{
	/// <summary>How long a gate's split stays on the HUD.</summary>
	public const double SplitSeconds = 5;

	public static FlightHudView Build(ShellViewModel shell, DateTime utc)
	{
		FlightPracticeRun run = shell.Flight;
		double? heading = shell.TapeHeading();
		double? alt = null;
		if (shell.Nav.HereLocal is Vec3 here && shell.BodyRadiusKm(shell.Nav.HereContainer) is double r && r > 0)
			alt = (Vec.Length(here) - r) * 1000.0;
		double? speed = null;
		// The game's own instruments (Settings ▸ Telemetry), when it sends them: sea-level altitude and speed.
		if (GameTelemetrySettings.Current.InstrumentsFromGame && shell.Telemetry.Fresh(utc)?.Vehicle is { } v)
		{
			alt = v.AltitudeM ?? alt;
			speed = v.SpeedMs;
		}
		return Build(run, utc, heading, alt, speed);
	}

	public static FlightHudView Build(FlightPracticeRun run, DateTime utc, double? headingDeg, double? altitudeM, double? speedMs = null)
	{
		string clock = run.ElapsedMs(utc) is long ms ? FlightPracticeRun.Clock(ms) : run.State == FlightRunState.Armed ? "0.0" : "-:--";
		string status = run.State switch
		{
			FlightRunState.Off => "No course armed - Race ▸ Practice ▸ Flight course",
			FlightRunState.Armed => run.Waiting ?? "ARMED - fly through the start gate",
			FlightRunState.Finished when run.Broken != null => "FINISH - doesn't count (" + run.Broken + ")",
			FlightRunState.Running when run.Broken != null => "Doesn't count - " + run.Broken + " · restart to go again",
			FlightRunState.Finished => run.NewBest ? "FINISH - NEW BEST" : "FINISH",
			_ => run.Waiting ?? ""
		};
		string? lap = null, gate = null;
		if (run.Progress is { } p && run.State != FlightRunState.Off)
		{
			if (p.LapCount > 0) lap = run.State == FlightRunState.Finished ? $"LAPS {p.LapCount}" : p.Lap > 0 ? $"LAP {p.Lap}/{p.LapCount}" : null;
			gate = run.State == FlightRunState.Finished ? (run.Best is { } b && !run.NewBest ? "best " + FlightPracticeRun.Clock(b.TotalMs) : "") : $"GATE {Math.Min(p.Next + 1, p.Sequence.Count)}/{p.Sequence.Count}";
		}
		FlightNextGate? next = run.State is FlightRunState.Armed or FlightRunState.Running ? run.Next() : null;
		double? turn = next?.BearingDeg is double bd && headingDeg is double hd ? ((bd - hd) % 360 + 540) % 360 - 180 : null;
		string? split = null;
		bool faster = false;
		if (run.State == FlightRunState.Finished && run.FinishMs is long fin && run.Best is { } best && !run.NewBest)
		{
			split = FlightPracticeRun.Delta(fin - best.TotalMs);
			faster = fin < best.TotalMs;
		}
		else if (run.State == FlightRunState.Finished && run.NewBest && run.Best is { } oldBest && run.FinishMs is long nb)
		{
			split = FlightPracticeRun.Delta(nb - oldBest.TotalMs);
			faster = true;
		}
		else if (run.LastPassUtc is { } at && (utc - at).TotalSeconds < SplitSeconds && run.LastDeltaMs() is long d)
		{
			split = FlightPracticeRun.Delta(d);
			faster = d <= 0;
		}
		return new FlightHudView(clock, status, string.IsNullOrEmpty(lap) ? null : lap, string.IsNullOrEmpty(gate) ? null : gate, next, turn, split, faster,
			run.HeightWarning(utc), altitudeM, headingDeg, speedMs, run.State is FlightRunState.Running or FlightRunState.Finished ? run.Broken : null);
	}
}
