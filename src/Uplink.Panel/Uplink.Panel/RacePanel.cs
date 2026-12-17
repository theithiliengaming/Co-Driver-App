using System;
using System.Globalization;
using System.Linq;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>What the race panel shows: a small line above, the big text, a line below, and its tone.</summary>
public sealed record RacePanelView(string Top, string Big, string Bottom, RaceTone Tone, bool Flash = false);

public enum RaceTone
{
	Calm,
	Ready,
	Standby,
	Count,
	Go,
	Running,
	Confirmed,
	Done,
	Out
}

/// <summary>
/// The race panel on the game, worked out from the server's word on the racer's run (RacerRun): their start number,
/// STANDBY, the 3·2·1 count, GO, their running time, each checkpoint the server has logged, and the finish.
/// All times come from the server's start and checkpoint times, so what the racer sees is what is on the record.
/// </summary>
public static class RacePanel
{
	/// <summary>A checkpoint the server has just logged is shown for this long.</summary>
	public static readonly TimeSpan ConfirmFor = TimeSpan.FromSeconds(5);
	/// <summary>GO stays up this long after the start.</summary>
	public static readonly TimeSpan GoFor = TimeSpan.FromSeconds(2);
	/// <summary>The result stays up this long after the finish.</summary>
	public static readonly TimeSpan DoneFor = TimeSpan.FromMinutes(3);

	/// <param name="now">Server time (local clock corrected by the offset seen when the run arrived).</param>
	/// <param name="lastStandby">When the server last said STANDBY.</param>
	/// <param name="readyKey">The racer's ready key, for the hint.</param>
	public static RacePanelView? For(RacerRun? run, DateTime now, DateTime lastStandby, string readyKey = "Ctrl+F6")
	{
		if (run == null) return null;
		// A team: the team's name, and who is driving now (the rest of the members are on the Race ▸ Event card).
		string name = run.TeamName != null ? $"{run.EventName} · {run.TeamName}" + (run.DriverName != null ? $" · {run.DriverName} driving" : "") : run.EventName;
		string startNo = run.Order > 0 && run.Of > 1 ? $"START #{run.Order} OF {run.Of}" : "";
		var last = run.Passed.LastOrDefault();
		switch (run.State)
		{
			case "Finished":
			{
				var at = last?.AtUtc ?? now;
				if (now - at > DoneFor) return null;
				string penalty = run.PenaltyMs > 0 ? $" · +{run.PenaltyMs / 1000.0:0.#} s penalty" : "";
				return new RacePanelView("FINISH ✓ LOGGED", Clock(run.ElapsedMs ?? last?.SplitMs ?? 0), name + penalty, RaceTone.Done, now - at < ConfirmFor);
			}
			case "Withdrawn":
			case "Dead":
			case "Stranded":
				return new RacePanelView(name, run.State == "Stranded" ? "STRANDED" : "DNF", "did not finish", RaceTone.Out);
			case "DidNotStart":
				return new RacePanelView(name, "DNS", "did not start - not ready at the start", RaceTone.Out);
		}
		// Race control paused the event.
		if (run.Pause == PauseModes.Freeze && run.State == "Racing")
		{
			if (run.MovingUtc is { } moving && now - moving < TimeSpan.FromSeconds(4))
				return new RacePanelView("RED FLAG", "STOP!", "you are moving - stop where you are (race control can see it)", RaceTone.Out, true);
			long frozenMs = run.StartUtc is { } st && run.FrozenUtc is { } fz ? (long)Math.Round((fz - st).TotalMilliseconds) : 0;
			if (run.ResumeUtc is { } resume && resume > now)
			{
				double left = (resume - now).TotalSeconds;
				return new RacePanelView("RED FLAG LIFTED · CLOCK RESUMES IN", Math.Ceiling(left).ToString(CultureInfo.InvariantCulture), $"your clock: {Clock(frozenMs)} - get ready to go", left <= 5 ? RaceTone.Count : RaceTone.Standby);
			}
			return new RacePanelView("RED FLAG · CLOCK STOPPED", Clock(frozenMs), "stop where you are and wait for race control", RaceTone.Out, now.Second % 2 == 0);
		}
		if (run.Pause == PauseModes.Hold && run.Phase == "Armed" && run.State is "Ready" or "Entered")
			return new RacePanelView(name, "HOLD", "race control has held the starts - stay at the start line", RaceTone.Standby);
		switch (run.Phase)
		{
			case "Preparing":
				return run.State == "Ready"
					? new RacePanelView("READY CHECK", "READY ✓", name + (startNo.Length > 0 ? " · " + startNo.ToLowerInvariant() : ""), RaceTone.Ready)
					: new RacePanelView("READY CHECK", "GET READY", $"go to the start, then press {readyKey}", RaceTone.Standby);
			case "Armed":
			{
				var until = run.StartUtc is { } s ? s - now : (TimeSpan?)null;
				bool standby = now - lastStandby < TimeSpan.FromSeconds(30) || until is { TotalSeconds: <= 60 };
				string ready = run.State == "Ready" ? "ready ✓" : $"not ready - press {readyKey}";
				string when = until is { } u && u > TimeSpan.Zero ? "starts in " + Clock((long)u.TotalMilliseconds, tenths: false) : "starting";
				return standby
					? new RacePanelView(startNo.Length > 0 ? startNo : name, "STANDBY", $"you are next · {when} · {ready}", RaceTone.Standby)
					: new RacePanelView(startNo.Length > 0 ? startNo : name, until is { } w && w > TimeSpan.Zero ? Clock((long)w.TotalMilliseconds, tenths: false) : "WAIT", $"{when} · {ready}", RaceTone.Calm);
			}
			case "CountingDown":
			{
				if (run.StartUtc is not { } s) return new RacePanelView(name, "GET READY", "", RaceTone.Count);
				double secs = (s - now).TotalSeconds;
				if (secs <= 0) return new RacePanelView(name, "GO", "", RaceTone.Go);
				string big = secs <= 5 ? Math.Ceiling(secs).ToString(CultureInfo.InvariantCulture) : Clock((long)(secs * 1000), tenths: false);
				return new RacePanelView(startNo.Length > 0 ? startNo : name, big, run.State == "Ready" ? "countdown" : $"press {readyKey} now or you won't start", secs <= 5 ? RaceTone.Count : RaceTone.Standby);
			}
			case "Running":
			{
				if (run.StartUtc is not { } go) return null;
				if (now < go) return new RacePanelView(name, "GET READY", "", RaceTone.Count);
				// The clock starts at a checkpoint, not at GO: say GO, then where the clock starts.
				if (run.ClockStartsAt != null && run.ClockStartUtc == null && run.State == "Racing")
					return now - go < GoFor
						? new RacePanelView(name, "GO", "your clock starts at " + run.ClockStartsAt, RaceTone.Go)
						: new RacePanelView(name, Clock(0), "clock starts at " + run.ClockStartsAt, RaceTone.Running);
				var s = run.ClockStartUtc ?? go;
				var elapsed = now - s;
				if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
				if (now - go < GoFor && run.Passed.Count == 0) return new RacePanelView(name, "GO", "stage clock running", RaceTone.Go);
				string clock = Clock((long)Math.Round(elapsed.TotalMilliseconds));
				// Transponder events: the clock only - marshals time the stations, Co-Driver gives no course information.
				if (run.Transponder) return new RacePanelView(name, clock, "transponder · self-navigated", RaceTone.Running);
				int checkpoints = Math.Max(0, run.GateCount - 1);
				if (last != null && now - last.AtUtc < ConfirmFor)
					return new RacePanelView($"CP{last.Number}/{checkpoints} ✓ LOGGED · {Clock(last.SplitMs)}", clock, last.Name, RaceTone.Confirmed, true);
				string next = run.Passed.Count < checkpoints ? $"next: CP{run.Passed.Count + 1} of {checkpoints}"
					: run.FinishBy == EventClock.EndRacer ? "press FINISH when you're done (Race ▸ Event)"
					: run.FinishBy == EventClock.EndStaff ? "race control ends your run"
					: "next: FINISH";
				string done = last != null ? $"CP{last.Number} ✓ {Clock(last.SplitMs)} · " : "";
				return new RacePanelView(name, clock, done + next, RaceTone.Running);
			}
		}
		return null;
	}

	public static string Clock(long ms, bool tenths = true)
	{
		var t = TimeSpan.FromMilliseconds(Math.Max(0, ms));
		string main = t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{(int)t.TotalMinutes}:{t.Seconds:00}";
		return tenths ? $"{main}.{t.Milliseconds / 100}" : main;
	}
}
