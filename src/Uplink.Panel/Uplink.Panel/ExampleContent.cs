using System;
using System.IO;
using System.Linq;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;

namespace Uplink.Panel;

/// <summary>
/// Example tracks that come with the app, so anyone can try the modes without making their own first:
/// a ground route by Shubin Mining Facility SCD-1 on Daymar (Co-Driver), a figure-8 flight course with laps, a ceiling
/// and a floor there too, and a ring of gates around Security Post Kareah (Co-Pilot).
/// They're put in once (examples-installed.txt remembers), so deleting one keeps it deleted; Settings can put them back.
/// Heights of the ground points are a guess (the facility's height) until re-logged in the game.
/// </summary>
public static class ExampleContent
{
	private static string Marker => Path.Combine(Uplink.Contracts.UserData.Folder, "examples-installed.txt");

	public const string Container = "OOC_Stanton_2b_Daymar";
	/// <summary>Shubin Mining Facility SCD-1, from the shipped Daymar track.</summary>
	public static readonly Vec3 Shubin = new Vec3(126.025172, -149.581469, 221.253344);
	public const string KareahContainer = "OOC_Stanton_2a_Cellin";
	/// <summary>Security Post Kareah, from the shipped Kareah track.</summary>
	public static readonly Vec3 Kareah = new Vec3(11.6357, -419.8373, 200.1292);

	public static void InstallOnce(RouteStore routes)
	{
		if (File.Exists(Marker)) return;
		Install(routes);
		try { File.WriteAllText(Marker, DateTime.UtcNow.ToString("o")); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>Puts the examples in (again), replacing any with the same names.</summary>
	public static string Install(RouteStore routes)
	{
		int made = 0;
		if (routes.All.FirstOrDefault(r => r.Name == GroundName) is { } old) routes.Delete(old.Id, out _);
		RouteLayer ground = routes.Create(GroundName, null, "Daymar", Container);
		AddGroundPoints(ground);
		if (routes.Save(ground, out string _)) made++;
		if (FlightCourseStore.Save(Figure8()).Path != null) made++;
		if (FlightCourseStore.Save(KareahRing()).Path != null) made++;
		return $"{made} examples put in: '{GroundName}' (Routes), '{Figure8Name}' and '{KareahName}' (Routes ▸ Flight courses)";
	}

	public const string GroundName = "Example · Shubin loop";
	public const string Figure8Name = "Example · Shubin figure 8";
	public const string KareahName = "Example · Kareah ring";

	private static Vec3 At(Vec3 centre, double eastKm, double northKm, double upM) =>
		NavMapProjection.Unproject(centre, eastKm, northKm, Vec.Length(centre) + upM / 1000.0);

	/// <summary>A loop of about 9 km starting just north of Shubin SCD-1: waypoints, cautions and a few notes.</summary>
	public static void AddGroundPoints(RouteLayer layer)
	{
		(string Name, string Icon, string Colour, double E, double N, string Note)[] spots =
		{
			("Start - Shubin north gate", "start", "#5BE37D", 0.0, 0.4, "Example route: heights are a guess until you re-log the points"),
			("Flat run north", "waypoint", "#7FE3FF", 0.2, 1.6, ""),
			("Dune crest", "crest", "#FFB020", 0.9, 2.6, "blind - lift off"),
			("Hard right", "right", "#5BE37D", 1.8, 3.0, ""),
			("Rock field", "caution-2", "#FF8A3D", 2.6, 2.4, "stay left"),
			("Valley drop", "canyon", "#FF4D4D", 2.9, 1.2, "brake before the lip"),
			("Long left", "left", "#5BE37D", 2.4, 0.1, ""),
			("Back straight", "waypoint", "#7FE3FF", 1.2, -0.3, ""),
			("Finish - Shubin north gate", "finish", "#5BE37D", 0.1, 0.3, "")
		};
		foreach (var s in spots)
		{
			Vec3 p = At(Shubin, s.E, s.N, 0);
			layer.Points.Add(new RoutePoint { Id = layer.NewPointId(), Name = s.Name, Icon = s.Icon, Colour = s.Colour, Note = s.Note, X = p.X, Y = p.Y, Z = p.Z, MarkedUtc = DateTime.UtcNow, HeightGuessed = true });
		}
	}

	private static FlightGate Sphere(string id, string name, Vec3 centre, double e, double n, double upM, double radiusM = 100) =>
		new FlightGate { Id = id, Name = name, Shape = GateShapes.Sphere, X = At(centre, e, n, upM).X, Y = At(centre, e, n, upM).Y, Z = At(centre, e, n, upM).Z, RadiusM = radiusM };

	/// <summary>
	/// The figure-8 from the owner's relay event, 4 km east of Shubin, 500 m up: enter at the crossover, loop 1 (west),
	/// crossover, loop 2 (east), crossover - three laps - then back out to the start. Ceiling 900 m, floor 250 m.
	/// </summary>
	public static FlightCourse Figure8()
	{
		Vec3 c = At(Shubin, 4.0, 0.0, 0);
		var course = new FlightCourse
		{
			Name = Figure8Name,
			Container = Container,
			GraceSeconds = 3,
			Gates =
			{
				new FlightGate { Id = "S", Name = "Start / finish", Shape = GateShapes.Plane, HeadingDeg = 0, WidthM = 300, HeightM = 200 },
				Sphere("M", "Crossover", c, 0, 0, 500),
				Sphere("A", "Loop 1 far turn", c, -3, 0, 600),
				Sphere("B", "Loop 2 far turn", c, 3, 0, 400)
			},
			Steps = { "S", "M", "A", "M", "B", "M", "S" },
			Laps = new FlightLaps { From = 2, To = 5, Count = 3 }
		};
		Vec3 s = At(c, 0, -3.5, 500);
		course.Gates[0].X = s.X; course.Gates[0].Y = s.Y; course.Gates[0].Z = s.Z;
		Vec3 level = At(c, 0, 0, 0);
		course.Limits.Add(new HeightLimit { Id = "h1", Name = "Ceiling", Kind = LimitKinds.Ceiling, X = level.X, Y = level.Y, Z = level.Z, OffsetM = 900, RadiusM = 4500 });
		course.Limits.Add(new HeightLimit { Id = "h2", Name = "Floor", Kind = LimitKinds.Floor, X = level.X, Y = level.Y, Z = level.Z, OffsetM = 250, RadiusM = 4500 });
		return course;
	}

	/// <summary>Eight gates in a ring 2 km around Security Post Kareah, rising and falling, two laps; plane gates at the start.</summary>
	public static FlightCourse KareahRing()
	{
		var course = new FlightCourse { Name = KareahName, Container = KareahContainer, GraceSeconds = 3 };
		for (int i = 0; i < 8; i++)
		{
			double a = i * Math.PI / 4;
			course.Gates.Add(Sphere("r" + (i + 1), "Ring " + (i + 1), Kareah, Math.Sin(a) * 2.0, Math.Cos(a) * 2.0, i % 2 == 0 ? 300 : -100, 120));
		}
		Vec3 start = At(Kareah, -0.6, 2.0, 300);
		course.Gates.Insert(0, new FlightGate { Id = "S", Name = "Start / finish", Shape = GateShapes.Plane, HeadingDeg = 90, WidthM = 250, HeightM = 250, X = start.X, Y = start.Y, Z = start.Z });
		course.Steps.Add("S");
		for (int i = 0; i < 8; i++) course.Steps.Add("r" + (i + 1));
		course.Steps.Add("S");
		course.Laps = new FlightLaps { From = 1, To = 8, Count = 2 };
		return course;
	}
}
