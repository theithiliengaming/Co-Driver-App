using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Core.Events;

/// <summary>One recorded position of a driver during an event (local km on the course's moon or planet).</summary>
public readonly record struct TrailSample(DateTime Utc, Vec3 Km, double? SpeedMps);

/// <summary>
/// Checks a driver's recorded trail against the course, so a result can be backed up if it is disputed:
/// which checkpoints the server timed them through, how close the trail came to each, gaps in the data,
/// impossible moves (a teleport or quantum jump), and how far it strayed from the course.
/// </summary>
public static class EventVerify
{
	public const double GapSeconds = 10;
	public const double DefaultMaxKph = 1000;
	public const double OffCourseNoteKm = 3;
	public const double OffCourseCheckKm = 5;

	public static DriverCheck Check(string name, string state, IReadOnlyList<GateGeometry> gates, IReadOnlyList<Vec3> course,
		IReadOnlyList<DateTime>? splits, DateTime? startUtc, IReadOnlyList<TrailSample> trail, double maxKph = DefaultMaxKph)
	{
		var check = new DriverCheck { Name = name, State = state };
		var samples = trail.OrderBy(t => t.Utc).ToList();
		check.Samples = samples.Count;
		for (int i = 0; i < gates.Count; i++)
		{
			var gate = gates[i];
			bool logged = splits != null && splits.Count > i;
			check.Checkpoints.Add(new CheckpointCheck
			{
				Name = gate.Name,
				Logged = logged,
				SplitMs = logged && startUtc is { } s ? (long)(splits![i] - s).TotalMilliseconds : null,
				ClosestM = samples.Count == 0 ? null : Math.Round(samples.Min(x => Km(x.Km, gate.CentreKm)) * 1000, 0)
			});
		}
		if (samples.Count == 0)
		{
			check.Verdict = "no data";
			check.Notes.Add("No positions recorded - Co-Driver was not sending them, or the trail was removed from the server.");
			return check;
		}
		check.CoveredSeconds = Math.Round((samples[^1].Utc - samples[0].Utc).TotalSeconds, 1);
		for (int i = 1; i < samples.Count; i++)
		{
			double dt = (samples[i].Utc - samples[i - 1].Utc).TotalSeconds;
			if (dt <= 0) continue;
			check.MaxGapSeconds = Math.Max(check.MaxGapSeconds, dt);
			if (dt > GapSeconds) check.Gaps++;
			double km = Km(samples[i].Km, samples[i - 1].Km);
			if (dt >= 0.5)
			{
				double kph = km / dt * 3600;
				if (dt <= GapSeconds) check.MaxSpeedKph = Math.Max(check.MaxSpeedKph, kph);
				if (kph > maxKph && km > 0.5) check.Jumps++;
			}
		}
		check.MaxGapSeconds = Math.Round(check.MaxGapSeconds, 1);
		check.MaxSpeedKph = Math.Round(check.MaxSpeedKph, 0);
		if (course.Count >= 2) check.MaxOffCourseKm = Math.Round(samples.Max(x => ToCourse(x.Km, course)), 2);

		bool missing = false;
		foreach (var cp in check.Checkpoints.Where(c => !c.Logged))
		{
			missing = true;
			check.Notes.Add($"{cp.Name}: not timed" + (cp.ClosestM is { } m ? $" - closest approach {Distance(m)}" : ""));
		}
		if (check.Gaps > 0) check.Notes.Add($"{check.Gaps} gap(s) of more than {GapSeconds:0} s with no position (longest {check.MaxGapSeconds:0} s)");
		if (check.Jumps > 0) check.Notes.Add($"{check.Jumps} move(s) faster than {maxKph:0} km/h between two positions - a teleport or quantum jump?");
		if (check.MaxOffCourseKm > OffCourseNoteKm) check.Notes.Add($"strayed up to {check.MaxOffCourseKm:0.0} km from the straight line between course points");
		bool finished = state == nameof(RacerRaceState.Finished);
		if (!finished) check.Notes.Add($"standing: {state}");
		check.Verdict = finished && !missing && check.Gaps == 0 && check.Jumps == 0 && check.MaxOffCourseKm <= OffCourseCheckKm ? "clean" : "check";
		return check;
	}

	private static string Distance(double metres) => metres >= 1000 ? $"{metres / 1000:0.0} km" : $"{metres:0} m";

	public static double Km(Vec3 a, Vec3 b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));

	/// <summary>Distance (km) from a point to the course: the straight segments between its points, in order.</summary>
	public static double ToCourse(Vec3 p, IReadOnlyList<Vec3> course)
	{
		double best = double.MaxValue;
		for (int i = 0; i + 1 < course.Count; i++)
		{
			Vec3 a = course[i], b = course[i + 1];
			double abx = b.X - a.X, aby = b.Y - a.Y, abz = b.Z - a.Z;
			double len2 = abx * abx + aby * aby + abz * abz;
			double t = len2 <= 0 ? 0 : Math.Clamp(((p.X - a.X) * abx + (p.Y - a.Y) * aby + (p.Z - a.Z) * abz) / len2, 0, 1);
			best = Math.Min(best, Km(p, new Vec3(a.X + abx * t, a.Y + aby * t, a.Z + abz * t)));
		}
		return best == double.MaxValue ? 0 : best;
	}
}
