using System;
using System.IO;
using System.Linq;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;
using Uplink.Navigation.Terrain;
using Uplink.Panel.RallyCards;

namespace Uplink.Panel;

/// <summary>
/// One example of each kind, all on Daymar by Shubin Mining Facility SCD-1, so anyone can try the modes without making their own first:
/// a ground route (the dune sprint), a figure-8 flight course with laps, a ceiling and a floor, made-up terrain under both
/// (Maps ▸ 3D (Terrain)) and a Rally Cards deck written for the route.
/// They're put in once (examples-installed.txt remembers), so deleting one keeps it deleted; Settings ▸ Routes can remove them all
/// or put them back. Heights of the route's points are a guess (the facility's height) until re-logged in the game.
/// </summary>
public static class ExampleContent
{
	private static string Marker => Path.Combine(Uplink.Contracts.UserData.Folder, "examples-installed.txt");

	public const string Container = "OOC_Stanton_2b_Daymar";
	/// <summary>Shubin Mining Facility SCD-1, from the shipped Daymar track.</summary>
	public static readonly Vec3 Shubin = new Vec3(126.025172, -149.581469, 221.253344);

	private static string Marker142 => Path.Combine(Uplink.Contracts.UserData.Folder, "examples-1.4.2.txt");
	private static string Marker143 => Path.Combine(Uplink.Contracts.UserData.Folder, "examples-1.4.3.txt");

	public const string SprintName = "Example · Daymar dune sprint";
	public const string Figure8Name = "Example · Shubin figure 8";
	public const string TerrainName = "Example · Shubin terrain";
	public const string DeckName = "Interstellar Rally Deck - Example";
	/// <summary>Examples of earlier versions, taken out in v1.4.3 (one of each kind is enough).</summary>
	public static readonly string[] OldRouteNames = { "Example · Shubin loop", "Example · Daymar crater circuit" };
	public const string OldKareahName = "Example · Kareah ring";

	/// <summary>The examples, for Settings and the help text.</summary>
	public static string Names => $"'{SprintName}' (Routes and the Route Map), '{Figure8Name}' (Routes ▸ Flight Course), '{TerrainName}' (Maps ▸ 3D (Terrain)) and '{DeckName}' (Routes ▸ Rally Cards)";

	public static void InstallOnce(RouteStore routes)
	{
		if (!File.Exists(Marker))
		{
			Install(routes);
			Mark(Marker);
		}
		else if (!File.Exists(Marker142))
		{
			// v1.4.2's new examples, for anyone who already had the first ones.
			InstallNew(routes);
		}
		Mark(Marker142);
		if (!File.Exists(Marker143))
		{
			// v1.4.3: one example of each kind - the extra routes and the Kareah ring go.
			RemoveOld(routes);
			Mark(Marker143);
		}
	}

	private static void Mark(string path)
	{
		try { File.WriteAllText(path, DateTime.UtcNow.ToString("o")); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>Puts the examples in (again), replacing any with the same names.</summary>
	public static string Install(RouteStore routes)
	{
		int made = 0;
		if (FlightCourseStore.Save(Figure8()).Path != null) made++;
		made += InstallNew(routes);
		return $"{made} examples put in: {Names}";
	}

	/// <summary>Takes every example out: the route, the flight course, the terrain and the deck (and older examples). Your own files stay.</summary>
	public static string RemoveAll(RouteStore routes)
	{
		int gone = RemoveOld(routes);
		foreach (RouteLayer r in routes.All.Where(r => r.Name == SprintName).ToList()) if (routes.Delete(r.Id, out _)) gone++;
		try
		{
			foreach (var (path, _) in FlightCourseStore.All().Where(x => x.Course.Name == Figure8Name).ToList()) { FlightCourseStore.Delete(path); gone++; }
			foreach (var (path, _) in TerrainStore.All().Where(x => x.Layer.Name == TerrainName).ToList()) { TerrainStore.Delete(path); gone++; }
			foreach (RallyDeck d in RallyDeckStore.List().Where(d => d.Name == DeckName).ToList()) { RallyDeckStore.Delete(d.Id); gone++; }
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return $"Removed {gone}; some files couldn't be deleted ({ex.Message})"; }
		return gone == 0 ? "No examples to remove" : $"Removed {gone} example{(gone == 1 ? "" : "s")}. Put them back any time here";
	}

	/// <summary>The examples earlier versions put in that v1.4.3 no longer ships (by name).</summary>
	private static int RemoveOld(RouteStore routes)
	{
		int gone = 0;
		foreach (RouteLayer r in routes.All.Where(r => OldRouteNames.Contains(r.Name)).ToList()) if (routes.Delete(r.Id, out _)) gone++;
		try { foreach (var (path, _) in FlightCourseStore.All().Where(x => x.Course.Name == OldKareahName).ToList()) { FlightCourseStore.Delete(path); gone++; } }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return gone;
	}

	/// <summary>The route, the terrain and the Rally Cards deck (v1.4.2's examples).</summary>
	public static int InstallNew(RouteStore routes)
	{
		int made = 0;
		if (routes.All.FirstOrDefault(r => r.Name == SprintName) is { } old) routes.Delete(old.Id, out _);
		RouteLayer layer = routes.Create(SprintName, null, "Daymar", Container);
		AddPoints(layer, SprintSpots);
		if (routes.Save(layer, out string _)) made++;
		try
		{
			foreach (var (oldPath, _) in TerrainStore.All().Where(x => x.Layer.Name == TerrainName).ToList()) TerrainStore.Delete(oldPath);
			if (TerrainStore.Save(ShubinTerrain()).Path != null) made++;
			foreach (RallyDeck oldDeck in RallyDeckStore.List().Where(d => d.Name == DeckName).ToList()) RallyDeckStore.Delete(oldDeck.Id);
			RallyDeckStore.Save(ExampleDeck());
			made++;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return made;
	}

	private static readonly (string Name, string Icon, string Colour, double E, double N, string Note)[] SprintSpots =
	{
		("Start - Shubin east", "start", "#5BE37D", 1.0, -0.6, "Example route: heights are a guess until you re-log the points"),
		("Flat out", "waypoint", "#7FE3FF", 2.4, -0.9, ""),
		("Dune crest", "crest", "#FFB020", 3.6, -1.4, "blind - stay in it"),
		("Easy right", "right", "#5BE37D", 4.7, -1.6, ""),
		("Soft sand", "caution-1", "#FFB020", 5.8, -2.3, "keep momentum"),
		("Double crest", "crest", "#FFB020", 6.9, -2.6, "second one kicks"),
		("Finish - east flats", "finish", "#5BE37D", 8.0, -2.8, "")
	};

	/// <summary>The example route's points.</summary>
	public static void AddSprintPoints(RouteLayer layer) => AddPoints(layer, SprintSpots);

	private static void AddPoints(RouteLayer layer, (string Name, string Icon, string Colour, double E, double N, string Note)[] spots)
	{
		foreach (var s in spots)
		{
			Vec3 p = At(Shubin, s.E, s.N, 0);
			layer.Points.Add(new RoutePoint { Id = layer.NewPointId(), Name = s.Name, Icon = s.Icon, Colour = s.Colour, Note = s.Note, X = p.X, Y = p.Y, Z = p.Z, MarkedUtc = DateTime.UtcNow, HeightGuessed = true });
		}
	}

	/// <summary>
	/// Made-up ground under the figure 8 (4 km east of Shubin), laid down the way driving it would: north-south passes
	/// 200 m apart, a point every 20 m - so Maps ▸ 3D (Terrain) builds a mesh with topo lines from it, as from real
	/// mapping. Dunes, a 40 m rise and a 30 m bowl. It's an example: re-map the area in the game for the real ground.
	/// </summary>
	public static TerrainLayer ShubinTerrain()
	{
		Vec3 c = At(Shubin, 4.0, -1.0, 0);
		static double Ground(double e, double n) =>
			12 * Math.Sin(e * 1.6) * Math.Cos(n * 1.1) + 40 * Math.Exp(-((e - 1.2) * (e - 1.2) + (n - 0.8) * (n - 0.8)) / 1.2)
			- 30 * Math.Exp(-((e + 2.0) * (e + 2.0) + (n + 0.6) * (n + 0.6)) / 0.7);
		var layer = new TerrainLayer { Name = TerrainName, Container = Container, Source = TerrainSource.Driven, Notes = "Example terrain - made up, not the real ground." };
		double t = 0;
		for (double e = -4.0; e <= 4.0001; e += 0.2)
			for (double n = -3.5; n <= 3.5001; n += 0.02)
			{
				Vec3 p = At(c, e, n, Ground(e, n));
				layer.Samples.Add(new[] { Math.Round(p.X, 6), Math.Round(p.Y, 6), Math.Round(p.Z, 6), t += 1000 });
			}
		return layer;
	}

	/// <summary>A Dakar-style roadbook in Rally Cards: box number, total and partial distance, heading, the tulip and a note.</summary>
	public static RallyDeck ExampleDeck()
	{
		var deck = new RallyDeck { Name = DeckName, For = SprintName };
		(string Total, string Partial, string Cap, string Icon, double Rotate, string Note, string NoteColour)[] boxes =
		{
			("0.00", "0.00", "CAP 095°", "straight", 0, "START · Shubin east. Reset trip.", "#111111"),
			("1.40", "+1.40", "CAP 100°", "right-easy", 0, "Flat out on hard pack", "#111111"),
			("2.65", "+1.25", "CAP 110°", "crest", 0, "Blind crest - stay in it!", "#D62828"),
			("3.80", "+1.15", "CAP 120°", "right-medium", 0, "Into soft sand after", "#111111"),
			("4.90", "+1.10", "CAP 125°", "double-caution", 0, "!! Rocks both sides - keep middle", "#D62828"),
			("6.05", "+1.15", "CAP 115°", "jump", 0, "Double crest - second one kicks", "#D62828"),
			("7.10", "+1.05", "CAP 105°", "keep-left", 0, "Keep left of the outcrop", "#111111"),
			("8.00", "+0.90", "CAP 100°", "finish", 0, "FINISH · east flats. Stop the clock.", "#111111")
		};
		for (int i = 0; i < boxes.Length; i++)
		{
			var b = boxes[i];
			var card = new RallyCard();
			// The roadbook grid: a top band, and two columns under it.
			card.Items.Add(new CardItem { Kind = CardItem.Pen, Color = "#111111", Width = 6, Points = { 30, 230, 970, 230 } });
			card.Items.Add(new CardItem { Kind = CardItem.Pen, Color = "#111111", Width = 6, Points = { 300, 30, 300, 230 } });
			card.Items.Add(new CardItem { Kind = CardItem.Pen, Color = "#111111", Width = 6, Points = { 680, 30, 680, 230 } });
			card.Items.Add(new CardItem { Kind = CardItem.Text, X = 50, Y = 50, W = 230, Words = (i + 1).ToString(), Size = "XL", Color = "#111111" });
			card.Items.Add(new CardItem { Kind = CardItem.Text, X = 320, Y = 50, W = 350, Words = b.Total, Size = "L", Color = "#111111" });
			card.Items.Add(new CardItem { Kind = CardItem.Text, X = 320, Y = 150, W = 350, Words = b.Partial, Size = "S", Bold = false, Color = "#444444" });
			card.Items.Add(new CardItem { Kind = CardItem.Text, X = 700, Y = 70, W = 270, Words = b.Cap, Size = "M", Color = "#1B5FA8" });
			card.Items.Add(new CardItem { Kind = CardItem.Icon, X = 290, Y = 270, W = 420, IconId = b.Icon, Rotate = b.Rotate, Color = "#111111" });
			card.Items.Add(new CardItem { Kind = CardItem.Marker, Color = "#FFD166", Width = 40, Points = { 60, 790, 940, 790 } });
			card.Items.Add(new CardItem { Kind = CardItem.Text, X = 60, Y = 740, W = 880, Words = b.Note, Size = "M", Color = b.NoteColour });
			deck.Cards.Add(card);
		}
		return deck;
	}

	private static Vec3 At(Vec3 centre, double eastKm, double northKm, double upM) =>
		NavMapProjection.Unproject(centre, eastKm, northKm, Vec.Length(centre) + upM / 1000.0);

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
}
