using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;

/// <summary>v2.0.5: replays from recorded runs - positions between readings, speed, gates, out of bounds, into the ground.</summary>
internal static class ReplayChecks
{
	public static void Run(Action<bool, string> Check)
	{
		const double R = 413.9;
		Vec3 P(double eM, double nM, double upM)
		{
			double lat = 12 + nM / 1000 / R * 180 / Math.PI, lon = 97 + eM / 1000 / (R * Math.Cos(12 * Math.PI / 180)) * 180 / Math.PI;
			return Geodetic.ToLocal(new Geographic(lat, lon, upM), R);
		}
		// Flying north at 100 m/s, 50 m up, a reading every 250 ms (as display info comes), from 1 s in.
		ReplayTrack Fly(string id, double speed, double upM, long from = 1000)
		{
			var t = new ReplayTrack { Id = id, Name = id };
			for (int i = 0; i <= 120; i++) { var p = P(0, -1000 + speed * i * 0.25, upM); t.Samples.Add(new[] { from + i * 250.0, p.X, p.Y, p.Z }); }
			return t;
		}
		var a = Fly("a", 100, 50);
		Check(a.At(500) == null && a.At(1125) is Vec3 mid && Math.Abs(Vec.Distance(mid, P(0, -987.5, 50)) * 1000) < 0.5, "replay: between readings it's where it was in between");
		Check(a.Speed(10_000) is double v && Math.Abs(v - 100) < 0.5, $"replay: speed from positions ({a.Speed(10_000):0.0} m/s)");
		Check(a.Load(10_000) is double g && g < 0.05, "replay: flying straight, no turning load");

		var course = new FlightCourse { Container = "pyro3" };
		var s = P(0, 0, 50); var f = P(0, 1500, 50);
		course.Gates.Add(new FlightGate { Id = "s", Name = "Start", X = s.X, Y = s.Y, Z = s.Z, RadiusM = 40 });
		course.Gates.Add(new FlightGate { Id = "f", Name = "Finish", X = f.X, Y = f.Y, Z = f.Z, RadiusM = 40 });
		course.Steps.Add("s"); course.Steps.Add("f");
		course.Limits.Add(new HeightLimit { Id = "h1", Name = "Ceiling", Kind = LimitKinds.Ceiling, X = s.X, Y = s.Y, Z = s.Z, OffsetM = 20, RadiusM = 3000 });
		var moments = ReplayAnalysis.Course(a, course);
		Check(moments.Count(m => m.Kind == ReplayMoment.Gate) == 1 && moments.Count(m => m.Kind == ReplayMoment.Finish) == 1, $"replay: the start and the finish are moments ({moments.Count})");
		var high = Fly("b", 100, 90);
		Check(ReplayAnalysis.Course(high, course).Any(m => m.Kind == ReplayMoment.OutOfBounds), "replay: above the ceiling is an out-of-bounds moment");

		// Lined up at the start gate: a run that started its clock 3 s later still crosses the start at 0.
		var late = Fly("c", 100, 50, from: 4000);
		ReplayAnalysis.AlignAtStart(new[] { a, late }, course);
		var sa = ReplayAnalysis.Course(a, course).First(); var sc = ReplayAnalysis.Course(late, course).First();
		Check(Math.Abs(sa.Ms) <= 1 && Math.Abs(sc.Ms) <= 1, $"replay: lined up at the start gate ({sa.Ms}, {sc.Ms} ms)");

		// Into the ground: flat ground at 60 m, a run at 50 m is 10 m under it.
		var dips = ReplayAnalysis.Ground(a, p => R + 0.060);
		Check(dips.Count == 1 && dips[0].Metres is > 9 and < 11, $"replay: a path under the ground is one moment ({dips.Count}, {dips.FirstOrDefault()?.Metres:0.0} m)");
		Check(ReplayAnalysis.Ground(a, p => null).Count == 0 && ReplayAnalysis.Ground(a, p => R).Count == 0, "replay: above the ground (or where it isn't known), nothing");
		Check(ReplayAnalysis.FormatMs(83_456) == "1:23.4", "replay: times read m:ss.t");
	}
}

internal static class ReplayFileChecks
{
	public static void Run(Action<bool, string> Check)
	{
		using var ms = new MemoryStream();
		using (var zip = new System.IO.Compression.ZipArchive(ms, System.IO.Compression.ZipArchiveMode.Create, true))
		{
			void Put(string name, string text) { using var w = new StreamWriter(zip.CreateEntry(name).Open()); w.Write(text); }
			Put("drivers.csv", "name,uuid,trail\nAce Pilot,u1,trails/u1.csv\nSlow Joe,u2,trails/u2.csv\n");
			Put("trails/u1.csv", "# driver: Ace Pilot\nutc,x_km,y_km,z_km,speed_mps,container\n2026-12-28T15:00:01.0000000Z,100,0,400,50,pyro3\n2026-12-28T15:00:02.0000000Z,100.05,0,400,50,pyro3\n2026-12-28T15:00:03.0000000Z,1,2,3,,Stanton\n");
			Put("trails/u2.csv", "# driver: Slow Joe\nutc,x_km,y_km,z_km,speed_mps,container\n2026-12-28T15:00:00.0000000Z,100,1,400,20,pyro3\n2026-12-28T15:00:04.0000000Z,100.08,1,400,20,pyro3\n");
			Put("log.csv", "nothing\n");
		}
		var trails = ReplayFiles.ReadEventZip(ms.ToArray(), out string? problem);
		Check(problem == null && trails.Count == 2 && trails[0].Name == "Ace Pilot" && trails[1].Name == "Slow Joe", $"replay: an event's files give each driver's trail ({trails.Count}, {problem})");
		Check(trails.Count == 2 && trails[0].Samples.Count == 2 && trails[0].Container == "pyro3", "replay: readings off the moon or planet are left out");
		Check(trails.Count == 2 && trails[1].Samples[0][0] == 0 && trails[0].Samples[0][0] == 1000, "replay: event trails play in real time from the earliest reading");
		ReplayFiles.ReadEventZip(new byte[] { 1, 2, 3 }, out string? bad);
		Check(bad != null, "replay: a file that isn't event files says so");
	}
}
