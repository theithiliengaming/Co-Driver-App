using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;

/// <summary>v2.1 map tools: measure, rings, profiles, sight lines, road book, simplify, snap, heatmap, segments, codes, GPX/KML, routes, flight checks.</summary>
internal static class MapToolChecks
{
	public static void Run(Action<bool, string> Check)
	{
		const double R = 295; // Daymar-sized
		Vec3 P(double lat, double lon, double h = 0) => Geodetic.ToLocal(new Geographic(lat, lon, h), R);
		bool Near(double a, double b, double tol) => Math.Abs(a - b) <= tol;
		double quarter = Math.PI * R / 2;

		// Measure
		Check(Near(MapTools.PathKm([P(0, 0), P(0, 45), P(0, 90)], R), quarter, 1e-6), "measure: a path follows the ground (a quarter of the way round)");
		double octant = Math.PI / 2 * R * R; // one eighth of the sphere
		Check(Near(MapTools.AreaKm2([P(0, 0), P(0, 90), P(90, 0)], R), octant, octant * 1e-6), "measure: the area of an eighth of the body");
		var square = new[] { P(0, 0), P(0, 0.1), P(0.1, 0.1), P(0.1, 0) };
		double side = Math.PI * R * 0.1 / 180;
		Check(Near(MapTools.AreaKm2(square, R), side * side, side * side * 0.01), "measure: a small square's area, either way round");
		Check(MapTools.AreaKm2([P(0, 0), P(1, 1)], R) == 0, "measure: two points have no area");
		Check(Near(MapTools.AreaKm2([P(0, 179.9), P(0, -179.9), P(0.1, -179.9), P(0.1, 179.9)], R), 2 * side * side, side * side * 0.04), "measure: a shape across the date line isn't the rest of the world");

		// Bearing, destination, rings
		var (east, eastKm) = MapTools.BearingTo(P(0, 0), P(0, 1), R);
		Check(Near(east, 90, 1e-6) && Near(eastKm, Math.PI * R / 180, 1e-6), "bearing: due east, one degree away");
		Vec3 there = MapTools.Destination(P(10, 20, 150), 45, 12, R);
		var back = MapTools.BearingTo(P(10, 20, 150), there, R);
		Check(Near(back.Km, 12, 1e-6) && Near(back.BearingDeg, 45, 1e-6) && Near(Geodetic.ToGeographic(there, R).HeightMetres, 150, 1e-6), "destination: 12 km on 045 lands 12 km on 045, at the same height");
		var ring = MapTools.Ring(P(-30, 60), 5, R, 36);
		Check(ring.Count == 37 && ring.All(p => Near(MapTools.BearingTo(P(-30, 60), p, R).Km, 5, 1e-6)) && Vec.Distance(ring[0], ring[^1]) < 1e-9, "rings: every point is 5 km out, and the ring closes");

		// Everyday names for bodies (owner, 28 Dec: "Bloom is not in the list")
		var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["pyro3"] = "Bloom", ["pyro5c"] = "Adir", ["Stanton1a"] = "Arial" };
		NavMapNotes.CommonName = c => names.GetValueOrDefault(c);
		Check(NavMapNotes.BodyName("pyro3") == "Bloom" && NavMapNotes.BodyName("Pyro5c") == "Adir" && NavMapNotes.BodyName("OOC_Stanton_1a_Ariel") == "Ariel" && NavMapNotes.BodyName("somewhere") == "somewhere", "body names: Pyro's moons by their everyday names; Stanton's from their OOC names (the list's \"Arial\" typo doesn't win)");
		NavMapNotes.CommonName = null;

		// Measure: from the start over the curve, headings out and on arrival
		var m = MapTools.Measure([P(0, 0), P(0, 90)], R)!;
		Check(Near(m.FromStartKm, quarter, 1e-6) && Near(m.ThroughKm, R * Math.Sqrt(2), 1e-6) && Near(m.StartHeadingDeg, 90, 1e-6) && Near(m.ArriveHeadingDeg, 90, 1e-6), "measure: a quarter of the way round - over the ground, straight through, due east all the way");
		var diag = MapTools.Measure([P(0, 0, 0), P(40, 60, 250)], R)!;
		Check(diag.StartHeadingDeg < diag.ArriveHeadingDeg - 5 && Near(diag.ClimbM, 250, 1e-6) && diag.FromStartKm > diag.ThroughKm, "measure: on a sphere you arrive on another heading than you set off on, and the ground is longer than the line through");
		var three = MapTools.Measure([P(0, 0), P(0, 0.01), P(0.01, 0.01)], R)!;
		Check(Near(three.PathKm, 2 * Math.PI * R * 0.01 / 180, 1e-4) && Near(three.LegHeadingDeg, 0, 0.01) && Near(three.StartHeadingDeg, 45, 0.05) && three.AreaKm2 > 0, "measure: path, last leg (north), heading from the start (north-east), area");
		Check(MapTools.Measure([P(0, 0)], R) == null && Near(MapTools.RadiusOf([P(1, 2, 0), P(3, 4, 0)])!.Value, R, 1e-9), "measure: needs two points; the radius comes from the clicked points");
		var arc = MapTools.Curve(P(0, 0), P(0, 90), R, 4);
		Check(arc.Count == 5 && arc.All(c => Near(Vec.Length(c), R, 1e-9)) && Near(Geodetic.ToGeographic(arc[2], R).LongitudeDegrees, 45, 1e-6), "measure: the drawn line follows the curve of the body");

		// Profile, cross-section
		var climb = MapTools.Profile([P(0, 0, 0), P(0, 0.01, 100), P(0, 0.02, 40)], R, stepKm: 0.1);
		Check(Near(climb.ClimbM, 100, 1e-3) && Near(climb.DescentM, 60, 1e-3) && Near(climb.LengthKm, MapTools.PathKm([P(0, 0), P(0, 0.01), P(0, 0.02)], R), 1e-6), "profile: climb, descent and length");
		double legM = Math.PI * R * 0.01 / 180 * 1000;
		Check(Near(climb.SteepestGradePct, 100 / legM * 100, 0.5), "profile: the steepest grade");
		Check(climb.Samples.Zip(climb.Samples.Skip(1)).All(s => s.Second.AlongKm > s.First.AlongKm), "profile: samples go forward along the route");
		GroundHeight hill = p => { var g = Geodetic.ToGeographic(p, R); return 500 * Math.Exp(-Math.Pow((g.LongitudeDegrees - 0.5) / 0.1, 2)); };
		var section = MapTools.Profile([P(0, 0), P(0, 1)], R, hill, useGround: true, stepKm: 0.2);
		Check(Near(section.Samples.Max(s => s.HeightM), 500, 5) && section.Samples.All(s => s.GroundM != null), "cross-section: the hill's top shows from the ground under it");
		Vec3 mid = MapTools.Along(P(0, 0, 0), P(0, 90, 1000), 0.5, R);
		Check(Near(Geodetic.ToGeographic(mid, R).LongitudeDegrees, 45, 1e-6) && Near(Geodetic.ToGeographic(mid, R).HeightMetres, 500, 1e-6), "along: halfway is halfway round, halfway up");

		// Line of sight, viewshed
		Check(!MapTools.CanSee(P(0, 0), P(0, 1), R, hill), "sight: a 500 m hill between hides the far side");
		Check(MapTools.CanSee(P(0, 0), P(0, 0.2), R, hill), "sight: the near slope can be seen");
		Check(MapTools.CanSee(P(0, 0.5, 600), P(0, 0.9), R, hill, eyeM: 2), "sight: from the top you see down (allowing for the body's curve)");
		Check(MapTools.CanSee(P(0, 0), P(0, 1), R, _ => null), "sight: no ground known counts as clear");
		var shed = MapTools.Visible(P(0, 0), [P(0, 0.2), P(0, 1), P(0, -0.2)], R, hill);
		Check(shed.SequenceEqual(new[] { 0, 2 }), "viewshed: the places behind the hill are left out");

		// Slope, sun
		Check(Near(MapTools.SlopeDeg(0, 100, 100), 45, 1e-9) && MapTools.SlopeColour(10) == "#5FE0A0" && MapTools.SlopeColour(40) == "#FF5F6D" && MapTools.SlopeColour(30) == "#FD904C", "slope: 45° and its shading");
		Check(Near(MapTools.Sunlight(0, 0, 1, 0, 90), 1, 1e-9) && MapTools.Sunlight(1, 0, 0, 270, 0) == 0 && Near(MapTools.Sunlight(1, 0, 0, 90, 0), 1, 1e-9), "sun: overhead lights flat ground, a slope facing away is dark");

		// Road book
		var book = MapTools.RoadBook([P(0, 0), P(0, 0.01), P(0.01, 0.01), P(0.01, 0.02), P(0, 0.02)], R);
		Check(book.Count == 5 && book[0].TurnDeg == null && book[^1].HeadingDeg == null, "road book: no turn at the start, no heading at the finish");
		Check(Near(book[1].TurnDeg!.Value, -90, 0.1) && book[1].TurnWords == "sharp left" && Near(book[2].TurnDeg!.Value, 90, 0.1) && book[3].TurnWords == "sharp right", "road book: east then north is a left, north then east a right");
		Check(Near(book[^1].TotalKm, MapTools.PathKm([P(0, 0), P(0, 0.01), P(0.01, 0.01), P(0.01, 0.02), P(0, 0.02)], R), 1e-9), "road book: the total is the route's length");
		Check(MapTools.TurnWords(5) == "straight" && MapTools.TurnWords(-20) == "slight left" && MapTools.TurnWords(170) == "hairpin right" && Near(MapTools.Signed(350), -10, 1e-9), "road book: turn words and folded turns");

		// Simplify
		var wiggle = Enumerable.Range(0, 101).Select(i => P(0.00001 * Math.Sin(i), i * 0.001)).ToList();
		var kept = MapTools.Simplify(wiggle, 5);
		Check(kept.SequenceEqual(new[] { 0, 100 }), "simplify: a straight line with tiny wobbles is two points");
		var corner = new List<Vec3> { P(0, 0), P(0, 0.01), P(0, 0.02), P(0.01, 0.02), P(0.02, 0.02) };
		Check(MapTools.Simplify(corner, 5).SequenceEqual(new[] { 0, 2, 4 }), "simplify: a corner is kept");
		Check(MapTools.Simplify(wiggle, 5, new HashSet<int> { 50 }).SequenceEqual(new[] { 0, 50, 100 }), "simplify: a marked point is always kept");

		// Snap
		var driven = new List<IReadOnlyList<Vec3>> { new[] { P(0, 0), P(0, 0.1) } };
		Vec3? snapped = MapTools.Snap(P(0.0002, 0.05), driven, 50);
		Check(snapped is { } s1 && Near(Geodetic.ToGeographic(s1, R).LatitudeDegrees, 0, 1e-4), "snap: a point 1 m off the driven line snaps onto it");
		Check(MapTools.Snap(P(0.01, 0.05), driven, 50) == null, "snap: a point 50 m+ off doesn't");

		// Heatmap
		var runs = new List<IReadOnlyList<Vec3>> { new[] { new Vec3(0.01, 0.01, 0), new Vec3(0.02, 0.01, 0), new Vec3(0.15, 0, 0) }, new[] { new Vec3(0.05, 0.05, 0) } };
		var heat = MapTools.Heatmap(runs, 100);
		Check(heat[(0, 0, 0)] == 2 && heat[(1, 0, 0)] == 1 && heat.Count == 2, "heatmap: a run counts once per cell, runs add up");

		// Segments
		var run = new List<(double, Vec3)> { (0, P(0, -0.01)), (10, P(0, 0)), (12, P(0, 0.0001)), (40, P(0, 0.05)), (75, P(0, 0.1)), (80, P(0, 0.11)) };
		Check(MapTools.SegmentSeconds(run, P(0, 0), P(0, 0.1)) is { } seg && Near(seg, 63, 1e-9), "segments: timed from the last pass through the start to the end");
		Check(MapTools.SegmentSeconds(run, P(0, 0.1), P(0, 0)) == null, "segments: done backwards doesn't count");

		// Coordinates, share codes
		Vec3 spot = P(-12.345678, 98.765432, 812);
		string code = MapTools.ShareCode("Daymar", spot, R);
		Check(code == "uplink:daymar/-12.34568/98.76543/812", "share code: body, latitude, longitude, height");
		var read = MapTools.ParseShareCode(code, R);
		Check(read is { Body: "daymar" } r1 && Vec.Distance(r1.At, spot) < 0.001, "share code: reads back to within a metre");
		Check(MapTools.ParseShareCode("uplink:daymar/95/0/0", R) == null && MapTools.ParseShareCode("hello", R) == null && MapTools.ParseShareCode("uplink:x/1/2", R) == null, "share code: nonsense is refused");
		Check(MapTools.LatLonWords(spot, R) == "12.34568° S, 98.76543° E, 812 m" && MapTools.LocalWords(new Vec3(1, -2.5, 3.25)) == "1.000, -2.500, 3.250 km", "coordinates: as words");

		// GPX, KML
		var pts = new List<(string, string, Vec3)> { ("Start", "Flag & lights", P(1, 2, 100)), ("Cave", "", P(1.01, 2.02, 120.5)), ("Finish", "<end>", P(1.02, 2.05, 90)) };
		string gpx = MapFiles.ToGpx("Daymar Rally", "Daymar", R, pts), kml = MapFiles.ToKml("Daymar Rally", "Daymar", R, pts);
		var fromGpx = MapFiles.Read(gpx, out string? whyGpx);
		var fromKml = MapFiles.Read(kml, out string? whyKml);
		bool SameAs(List<MapFilePoint>? got, int skip) => got != null && got.Count == 3 + skip && got.Skip(skip).Select((g, i) => Vec.Distance(Geodetic.ToLocal(g.At, R), pts[i].Item3) < 0.0001 && g.Name == pts[i].Item1).All(x => x);
		Check(whyGpx == null && SameAs(fromGpx, 0) && fromGpx![0].Note == "Flag & lights" && fromGpx[2].Note == "<end>", "GPX: a route goes out and comes back the same, notes and all");
		Check(whyKml == null && SameAs(fromKml, 3) && fromKml![0].Name == "Daymar Rally 1", "KML: the line and pins come back the same");
		Check(gpx.Contains("not on Earth") && kml.Contains("Daymar") && gpx.StartsWith("<?xml"), "GPX/KML: the file says which body it's on");
		Check(MapFiles.Read("not xml", out var bad) == null && bad != null && MapFiles.Read("<html/>", out var bad2) == null && bad2 != null, "GPX/KML: other files are refused with a reason");
		string trk = "<gpx xmlns=\"http://www.topografix.com/GPX/1/0\"><trk><trkseg><trkpt lat=\"1\" lon=\"2\"/><trkpt lat=\"1.5\" lon=\"2\"><ele>7</ele></trkpt></trkseg></trk></gpx>";
		var t = MapFiles.Read(trk, out _);
		Check(t!.Count == 2 && t[0].Name == "Track 1" && t[1].At.HeightMetres == 7, "GPX: tracks from other apps (GPX 1.0) read too");

		// Route split, reverse
		RouteLayer Layer()
		{
			var l = new RouteLayer { Name = "Stage 1", Container = "Daymar" };
			foreach (var n in new[] { "a", "b", "c", "d" }) l.Points.Add(new RoutePoint { Id = l.NewPointId(), Name = n });
			l.Points.Add(new RoutePoint { Id = l.NewPointId(), Name = "rock", AttachedTo = l.Points[1].Id });
			return l;
		}
		var rev = Layer();
		RouteEdits.Reverse(rev);
		Check(string.Join(",", rev.Points.Select(p => p.Name)) == "d,c,b,rock,a", "reverse: backwards, the hazard still with its waypoint");
		var first = Layer();
		var second = RouteEdits.Split(first, 1);
		Check(second != null && string.Join(",", first.Points.Select(p => p.Name)) == "a,b,rock" && string.Join(",", second.Points.Select(p => p.Name)) == "b,rock,c,d", "split: both parts share the split point, hazards go with it");
		Check(second!.Name == "Stage 1 (2)" && second.Id != first.Id && second.Points[1].AttachedTo == second.Points[0].Id && second.Points.Select(p => p.Id).Distinct().Count() == 4, "split: the new part has its own name, id and point ids");
		Check(RouteEdits.Split(Layer(), 0) == null && RouteEdits.Split(Layer(), 3) == null, "split: nothing to split at the ends");

		// Flight course checks
		FlightGate G(string id, double lat, double lon, double h, double radius = 60) { var v = P(lat, lon, h); return new FlightGate { Id = id, Name = id.ToUpperInvariant(), X = v.X, Y = v.Y, Z = v.Z, RadiusM = radius }; }
		var course = new FlightCourse();
		course.Gates.AddRange([G("g1", 0, 0, 300, 40), G("g2", 0, 0.02, 300, 40), G("g3", 0, 0.0205, 300), G("g4", 0, 0.01, 300)]);
		var warn = FlightChecks.Check(course, R, minApartM: 100);
		Check(warn.Any(w => w.Kind == "overlap" && w.Where == "G2 → G3") && warn.Any(w => w.Kind == "turn" && w.Where == "G3"), "flight checks: overlapping gates and a turn back on itself");
		Check(!warn.Any(w => w.Where == "G1 → G2"), "flight checks: gates 103 m apart are fine with a 100 m minimum");
		Check(FlightChecks.Check(course, R).Any(w => w.Kind == "close" && w.Where == "G1 → G2"), "flight checks: and too close with the usual 150 m");
		course.Steps.AddRange(["g4", "g1"]);
		Check(FlightChecks.InOrder(course).Select(g => g.Id).SequenceEqual(new[] { "g4", "g1" }), "flight checks: the course's steps set the order");
		course.Steps.Clear();
		Vec3 lp = P(0, 0.01, 0);
		course.Limits.Add(new HeightLimit { Kind = LimitKinds.Floor, Name = "Floor", X = lp.X, Y = lp.Y, Z = lp.Z, OffsetM = 200, RadiusM = 2000 });
		course.Limits.Add(new HeightLimit { Kind = LimitKinds.Ceiling, Name = "Ceiling", X = lp.X, Y = lp.Y, Z = lp.Z, OffsetM = 150, RadiusM = 2000 });
		Check(FlightChecks.Check(course, R).Any(w => w.Kind == "limits"), "flight checks: a ceiling under a floor");
		Check(Near(FlightChecks.LimitHeightM(course.Limits[0], R), 200, 1e-6), "flight checks: a limit's height");

		// Ground clearance
		var low = new FlightCourse();
		low.Gates.AddRange([G("a", 0, 0, 600), G("b", 0, 1, 600), G("c", 0, 2, 600)]);
		var clear = FlightChecks.Clearance(low, R, hill, 120);
		Check(clear.Count == 1 && clear[0].FromGate == 0 && clear[0].ClearanceM < 120 && Near(clear[0].AlongKm, Math.PI * R / 360, 0.6), "clearance: the hill under the first leg is caught, at its top");
		Check(FlightChecks.Clearance(low, R, hill, 30).Count == 0, "clearance: with a smaller margin it's fine");
		Check(FlightChecks.Profile(low, R, hill).Samples.Any(s => s.GroundM > 400), "clearance: the profile shows the ground under the course");

		// Racing line
		Check(double.IsPositiveInfinity(FlightChecks.TurnRadiusKm(new Vec3(0, 0, 0), new Vec3(1, 0, 0), new Vec3(2, 0, 0))) && Near(FlightChecks.TurnRadiusKm(new Vec3(1, 0, 0), new Vec3(0, 1, 0), new Vec3(-1, 0, 0)), 1, 1e-9), "racing line: turn radius through three gates");
		var tight = new FlightCourse();
		var sq = new[] { new Vec3(0, 0, 400), new Vec3(1, 0, 400), new Vec3(1, 1, 400), new Vec3(0, 1, 400) };
		for (int i = 0; i < 4; i++) tight.Gates.Add(new FlightGate { Id = "s" + i, Name = "S" + i, X = sq[i].X, Y = sq[i].Y, Z = sq[i].Z });
		var (lineGates, lap) = FlightChecks.RacingLine(tight, topSpeedMs: 220, maxLateralG: 4);
		double r = Math.Sqrt(2) / 2 * 1000, v = Math.Sqrt(4 * 9.81 * r);
		Check(Near(lineGates[1].TurnRadiusM, r, 1e-6) && Near(lineGates[1].SpeedMs, Math.Min(220, v), 1e-6) && lineGates[0].BankDeg == 0, "racing line: corner speed from the turn and the ship's g");
		Check(Near(lineGates[1].BankDeg, Math.Atan(lineGates[1].SpeedMs * lineGates[1].SpeedMs / (r * 9.81)) * 180 / Math.PI, 1e-9) && lap > 3000 / 220.0, "racing line: bank angle and a lap no faster than flat out");
	}
}
