using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Flight;

/// <summary>v2.0.5: walls and nets made from flown marks, and their rules.</summary>
internal static class BoundaryChecks
{
	public static void Run(Action<bool, string> Check)
	{
		const double R = 413.9;
		Vec3 P(double eastM, double northM, double upM)
		{
			// Around lat 12, lon 97 on Bloom, metres east/north/up.
			double lat = 12 + northM / 1000 / R * 180 / Math.PI, lon = 97 + eastM / 1000 / (R * Math.Cos(12 * Math.PI / 180)) * 180 / Math.PI;
			return Geodetic.ToLocal(new Geographic(lat, lon, upM), R);
		}
		BoundaryMark M(double e, double n, double u, string edge = "") { var p = P(e, n, u); return new BoundaryMark { X = p.X, Y = p.Y, Z = p.Z, Edge = edge }; }

		// A wall along north, 0 to 1000 m, between 0 and 200 m up: free marks low, high and in between.
		var free = new FlightBoundary { Id = "b1", Name = "Wall", Method = WallMethods.Points, Marks = { M(0, 0, 0), M(0, 0, 200), M(0, 500, 10), M(0, 500, 120), M(0, 500, 210), M(0, 1000, 0), M(0, 1000, 200) } };
		var tris = BoundaryGeometry.Triangles(free);
		Check(tris.Count >= 5, $"boundaries: a fitted wall makes a surface through its marks ({tris.Count} triangles)");
		Check(BoundaryGeometry.Crosses(tris, P(-50, 400, 100), P(50, 400, 100)), "boundaries: flying through a fitted wall crosses it");
		Check(!BoundaryGeometry.Crosses(tris, P(-50, 400, 400), P(50, 400, 400)), "boundaries: flying over it doesn't");
		Check(!BoundaryGeometry.Crosses(tris, P(-50, 1300, 100), P(50, 1300, 100)), "boundaries: flying round its end doesn't");
		Check(BoundaryGeometry.SideOf(tris, P(-50, 400, 100)) == -BoundaryGeometry.SideOf(tris, P(50, 400, 100)), "boundaries: its two sides are told apart");

		// Edge wall: top and bottom edges flown separately.
		var edges = new FlightBoundary { Id = "b2", Method = WallMethods.Edges, Marks = { M(0, 0, 0, "bottom"), M(0, 500, 0, "bottom"), M(0, 1000, 0, "bottom"), M(0, 0, 150, "top"), M(0, 600, 160, "top"), M(0, 1000, 150, "top") } };
		var et = BoundaryGeometry.Triangles(edges);
		Check(et.Count >= 4 && BoundaryGeometry.Crosses(et, P(-50, 700, 80), P(50, 700, 80)), "boundaries: a wall from top and bottom edges stands between them");
		// Line wall: base marks and a height.
		var line = new FlightBoundary { Id = "b3", Method = WallMethods.Line, HeightM = 300, Marks = { M(0, 0, 0), M(0, 1000, 0) } };
		var lt = BoundaryGeometry.Triangles(line);
		Check(lt.Count == 2 && BoundaryGeometry.Crosses(lt, P(-50, 500, 250), P(50, 500, 250)) && !BoundaryGeometry.Crosses(lt, P(-50, 500, 350), P(50, 500, 350)), "boundaries: a line wall stands its height above its base");

		// The run: an open wall is Keep Out - the start gate's side is allowed.
		var course = new FlightCourse { Container = "pyro3", GraceSeconds = 2 };
		var g1 = P(-300, 500, 100);
		course.Gates.Add(new FlightGate { Id = "g1", Name = "Start", X = g1.X, Y = g1.Y, Z = g1.Z, RadiusM = 50 });
		course.Steps.Add("g1");
		course.Boundaries.Add(line);
		var run = new FlightProgress(course);
		var t0 = new DateTime(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);
		run.Feed(P(-100, 500, 100), t0);
		run.Feed(P(-20, 500, 100), t0.AddSeconds(1));
		Check(!run.OutOfBoundsNow(t0.AddSeconds(1)).Any(), "boundaries: on the start's side of a wall is fine");
		run.Feed(P(40, 500, 100), t0.AddSeconds(2));
		run.Feed(P(60, 500, 100), t0.AddSeconds(4));
		Check(run.OutOfBoundsNow(t0.AddSeconds(4)).Any(), "boundaries: through the wall is out of bounds");
		run.Feed(P(-40, 500, 100), t0.AddSeconds(6));
		Check(run.Breaches.Count == 1 && run.Breaches[0].Kind == BoundaryRules.KeepOut && run.Breaches[0].Seconds >= 2, "boundaries: back through it, the time out of bounds is logged (Out of Bounds Rule)");
		run.Feed(P(-40, 1500, 400), t0.AddSeconds(7));
		run.Feed(P(40, 1500, 400), t0.AddSeconds(8));
		Check(!run.OutOfBoundsNow(t0.AddSeconds(8)).Any(), "boundaries: going round the wall's end to its far side isn't");

		// Nets: an outline of flown marks pulled to one level.
		var net = new FlightBoundary { Id = "b4", Shape = BoundaryShapes.Net, Rule = BoundaryRules.StayBelow, Marks = { M(0, 0, 90), M(800, 0, 140), M(800, 800, 100), M(400, 400, 130), M(0, 800, 110) } };
		net.LevelKm = Vec.Length(P(300, 300, 150));
		var nt = BoundaryGeometry.Triangles(net);
		Check(nt.Count == 3, $"boundaries: a net with a bend in its outline fills it ({nt.Count} triangles)");
		Check(nt.SelectMany(t => new[] { t.A, t.B, t.C }).All(p => Math.Abs(Vec.Length(p) - net.LevelKm) < 1e-9), "boundaries: every corner of a net is at its level");
		double? below = BoundaryGeometry.Outside(net, nt, P(200, 400, 100), 0), above = BoundaryGeometry.Outside(net, nt, P(200, 400, 180), 0), notch = BoundaryGeometry.Outside(net, nt, P(400, 700, 180), 0);
		Check(below is < 0 && above is > 25 and < 35, $"boundaries: Stay Below a net: under it is fine, 30 m over it is out ({below:0}, {above:0})");
		Check(notch == null, "boundaries: ...and it only applies over its outline (not in the bend)");
		net.Rule = BoundaryRules.KeepIn;
		Check(BoundaryGeometry.Outside(net, nt, P(-100, 400, 100), 0) is > 90 and < 110, "boundaries: Keep In a net's outline: 100 m outside is out");
		net.LevelKm = 0;
		Check(Math.Abs((net.Level - R) * 1000 - 114) < 1, $"boundaries: with no height given, a net is at its marks' average ({(net.Level - R) * 1000:0} m)");

		// A closed wall is a zone.
		var zone = new FlightBoundary { Id = "b5", Method = WallMethods.Line, Closed = true, HeightM = 200, Rule = BoundaryRules.KeepOut, Marks = { M(0, 0, 0), M(500, 0, 0), M(500, 500, 0), M(0, 500, 0) } };
		var zt = BoundaryGeometry.Triangles(zone);
		Check(zt.Count == 8 && BoundaryGeometry.Outside(zone, zt, P(250, 250, 100), 0) is > 0 && BoundaryGeometry.Outside(zone, zt, P(250, 250, 400), 0) is < 0, "boundaries: Keep Out of a closed wall: inside it is out, over it isn't");
		zone.Rule = BoundaryRules.KeepIn;
		Check(BoundaryGeometry.Outside(zone, zt, P(700, 250, 100), 0) is > 0, "boundaries: Keep In a closed wall: outside it is out");
		var g2 = P(-300, 900, 100);
		course.Gates.Add(new FlightGate { Id = "g2", Name = "Finish", X = g2.X, Y = g2.Y, Z = g2.Z, RadiusM = 50 });
		course.Steps.Add("g2");
		Check(course.Problem() == null, $"boundaries: a course with a boundary has no problem ({course.Problem()})");
	}
}
