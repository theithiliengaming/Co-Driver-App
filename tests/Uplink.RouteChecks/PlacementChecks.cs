using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Terrain;
using Uplink.Panel;

/// <summary>v2.0.5: 3D files land flat and in the right place, wherever on the moon or planet they were made.</summary>
internal static class PlacementChecks
{
	public static void Run(Action<bool, string> Check)
	{
		const double R = 413.9; // Bloom (pyro3)
		Vec3 P(double lat, double lon, double h = 0) => Geodetic.ToLocal(new Geographic(lat, lon, h), R);
		// Ground mapped on the side of the planet (near its equator, a quarter turn round), with 60 m of relief.
		var grid = new GroundGrid("pyro3", 10, R);
		for (double dlat = -0.05; dlat <= 0.05; dlat += 0.004)
			for (double dlon = -0.05; dlon <= 0.05; dlon += 0.004)
			{
				Vec3 v = P(12 + dlat, 97 + dlon, 30 * Math.Sin(dlat * 200));
				for (int rep = 0; rep < 25; rep++) grid.Add(v, GroundGrid.Driven);
			}
		GroundFrame f = grid.Frame;
		GroundSurface? s = GroundSurface.Build(grid.Cells.Values.Select(c => c.Mean), f.OriginKm, f.East, f.North, f.Up, 2000);
		Check(s != null && s.Contours.Count > 0, "placement: ground on the side of Bloom makes topo lines");
		if (s == null) return;

		// Exported topo, read back and placed as the library does: flat on the surface, not on its side.
		ShapeModel m = ShapeReader.Read("pyro3-topo.dxf", System.Text.Encoding.UTF8.GetBytes(TerrainExport.Dxf(s, "pyro3", f)), out _)!;
		var item = new TerrainLibraryItem { Body = "pyro3", OriginX = m.Frame!.Value.OriginKm.X, OriginY = m.Frame.Value.OriginKm.Y, OriginZ = m.Frame.Value.OriginKm.Z, UnitM = 1 };
		var heights = m.AllPoints().Select(p => (Vec.Length(item.OnBody(p, item.Frame)) - R) * 1000).ToList();
		Check(heights.Min() > -45 && heights.Max() < 45, $"placement: Bloom topo from the side of the planet lies on its surface ({heights.Min():0} to {heights.Max():0} m)");
		Check(m.BodyUnit(R) == null && !m.LooksYUp(), "placement: Co-Driver's own topo isn't taken for body X/Y/Z or Y up");

		// The same ground saved with the body's own X/Y/Z in meters (no stamp): it's recognized and placed by its points.
		var whole = new ShapeModel();
		whole.Lines.AddRange(m.Lines.Select(l => (Vec.Scale(item.OnBody(l.A, item.Frame), 1000), Vec.Scale(item.OnBody(l.B, item.Frame), 1000))));
		double? unit = whole.BodyUnit(R);
		Check(unit == 1, $"placement: a file in Bloom's own X/Y/Z (meters) is recognized ({unit})");
		Check(whole.BodyUnit(R, 1000) == 1, "placement: ...even when the file says it's in km");
		Vec3 mid = whole.Middle()!.Value;
		var bodyItem = new TerrainLibraryItem { Body = "pyro3", BodyXyz = true, UnitM = 1, OriginX = mid.X / 1000, OriginY = mid.Y / 1000, OriginZ = mid.Z / 1000 };
		Vec3 a = bodyItem.OnBody(whole.Lines[0].A, bodyItem.Frame), b = item.OnBody(m.Lines[0].A, item.Frame);
		Check(Vec.Distance(a, b) * 1000 < 0.01, "placement: body X/Y/Z lands on the same spot as the stamped file");
		var flat = whole.PlacedFromBody(1, "pyro3", bodyItem.Frame).AllPoints().ToList();
		double span = flat.Max(p => Math.Max(Math.Abs(p.X), Math.Abs(p.Y)));
		Check(flat.All(p => Math.Abs(p.Z) < 300) && span > 300, $"placement: saved again it's east/north/up, flat around its middle (up within ±300 m over {span:0} m)");
		// Read as east/north/up it would stand on its side, hundreds of km away - the bug this fixes.
		Check(Vec.Distance(item.OnBody(whole.Lines[0].A, item.Frame), b) > 100, "placement: (without it the file lands far away)");

		// Ground on its side with Y up (Rhino's usual .obj export) is spotted; a building-like box isn't.
		var side = new ShapeModel();
		for (int i = 0; i < 10; i++) for (int j = 0; j < 10; j++) side.Vertices.Add(new Vec3(i * 100, 20 * Math.Sin(i + j), -j * 100));
		for (int i = 0; i < 9; i++) for (int j = 0; j < 9; j++) side.Faces.Add((i * 10 + j, i * 10 + j + 1, (i + 1) * 10 + j));
		Check(side.LooksYUp(), "placement: ground standing on its side (Y up) is spotted");
		var tower = new ShapeModel();
		foreach (var v in new[] { new Vec3(0, 0, 0), new Vec3(10, 0, 0), new Vec3(10, 10, 0), new Vec3(0, 10, 80) }) tower.Vertices.Add(v);
		tower.Faces.Add((0, 1, 2)); tower.Faces.Add((0, 2, 3));
		Check(!tower.LooksYUp(), "placement: a tall square tower isn't taken for Y up");
	}
}
