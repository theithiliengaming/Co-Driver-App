using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Terrain;
using Uplink.Panel;

/// <summary>3D files: Rhino, OBJ, STL, DXF and points, and the terrain library.</summary>
internal static class ShapeChecks
{
	public static void Run(Action<bool, string> Check)
	{
		string files = Path.Combine(AppContext.BaseDirectory, "files");
		ShapeModel? Shape(string name, string text, out string? why) => ShapeReader.Read(name, System.Text.Encoding.UTF8.GetBytes(text), out why);
		// Made with Rhino's own library (rhino3dm), in feet: a 5 x 4 mesh, a point cloud of 7, a point, a line, a polyline of 5,
		// an arc-like curve, a solid with a mesh in it, and a sphere without one.
		foreach (string v in new[] { "rhino4.3dm", "rhino8.3dm" })
		{
			// Rhino 4 had no such solids: saving for it turns the solid into plain surfaces and drops the mesh in it.
			int solids = v == "rhino4.3dm" ? 0 : 1;
			byte[] raw = File.ReadAllBytes(Path.Combine(files, v));
			var m = ShapeReader.Read(v, raw, out string? why);
			Check(m != null && m.UnitM == 0.3048 && m.Faces.Count == 24 + 2 * solids && m.Points.Count == 8 && m.Points[^1] == new Vec3(100, 200, 300), v + ": meshes (also one saved in a solid), points and feet are read (" + why + ")");
			Check(m!.Lines.Contains((new Vec3(0, 0, 0), new Vec3(5, 6, 7))) && m.Lines.Any(l => Vec.Distance(l.B, new Vec3(50, -8.630318471968247, 5)) < 1e-9), v + ": lines and curves end where Rhino says");
			Check(m.Notes.Count == 1 && m.Notes[0].StartsWith($"{2 - solids} surface"), v + ": a surface with no mesh is counted, not lost silently");
			var rnd = new Random(5);
			bool calm = true;
			for (int i = 0; i < 400; i++)
			{
				byte[] bad = (byte[])raw.Clone();
				for (int k = 0; k < 6; k++) bad[rnd.Next(32, bad.Length)] = (byte)rnd.Next(256);
				if (i % 3 == 0) bad = bad[..rnd.Next(40, bad.Length)];
				try { ShapeReader.Read(v, bad, out _)?.Lighter(10, 5, 5); } catch (Exception ex) { calm = false; Console.WriteLine("  damaged file: " + ex.GetType().Name + " " + ex.StackTrace?.Split('\n')[0]); break; }
			}
			Check(calm, v + ": damaged copies are refused, never a crash");
		}
		var o = Shape("a.obj", "v 0 0 0\nv 1 0 0\nv 1 1 0\nv 0 1 0\nvn 0 0 1\nf 1//1 2//1 3//1 4//1\nf -4 -3 -2\nl 1 3 4\n", out _);
		Check(o is { Faces.Count: 3, Lines.Count: 2, UnitM: null }, "obj: four-sided faces, counting back, and lines");
		var stl = Shape("a.stl", "solid x\nfacet normal 0 0 1\nouter loop\nvertex 0 0 0\nvertex 1 0 0\nvertex 0 1 0\nendloop\nendfacet\nendsolid\n", out _);
		byte[] bin = new byte[134]; bin[80] = 1; BitConverter.GetBytes(2f).CopyTo(bin, 108); BitConverter.GetBytes(3f).CopyTo(bin, 124);
		Check(stl is { Faces.Count: 1 } && ShapeReader.Read("b.stl", bin, out _) is { Faces.Count: 1, Vertices.Count: 3 }, "stl: text and binary");
		var dxf = Shape("a.dxf", "0\nSECTION\n2\nHEADER\n9\n$INSUNITS\n70\n4\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\n3DFACE\n10\n0\n20\n0\n30\n0\n11\n1\n21\n0\n31\n0\n12\n1\n22\n1\n32\n0\n13\n0\n23\n1\n33\n0\n0\nLWPOLYLINE\n70\n1\n38\n5\n10\n0\n20\n0\n10\n1\n20\n0\n10\n1\n20\n1\n0\nPOLYLINE\n70\n64\n0\nVERTEX\n70\n192\n10\n0\n20\n0\n30\n0\n0\nVERTEX\n70\n192\n10\n1\n20\n0\n30\n0\n0\nVERTEX\n70\n192\n10\n0\n20\n1\n30\n0\n0\nVERTEX\n70\n128\n71\n1\n72\n2\n73\n3\n0\nSEQEND\n0\nTEXT\n1\nhi\n0\nENDSEC\n0\nEOF\n", out _);
		Check(dxf is { Faces.Count: 3, Lines.Count: 3, UnitM: 0.001 } && dxf.Lines[0].A.Z == 5 && dxf.Notes[0] == "Not shown: 1 TEXT.", "dxf: faces, flat polylines at their height, meshes, millimetres, and what was left out");
		Check(Shape("a.csv", "x,y,z\n1,2,3\n4;5;6\n", out _) is { Points.Count: 2 }, "points: with a heading, commas or semicolons");
		Check(Shape("a.obj", "hello", out string? nothing) == null && nothing != null && Shape("a.3dm", "hello", out string? notRhino) == null && notRhino == "that isn't a Rhino file", "a file with nothing to show says so");

		// Every kind that can be written reads back the same, with its place when the kind can hold it.
		var whole = ShapeReader.Read("rhino8.3dm", File.ReadAllBytes(Path.Combine(files, "rhino8.3dm")), out _)!.Placed(0.3048, false, "nyx1", GroundFrame.At(new Vec3(996.7593, 61.9027, -72.788)));
		foreach (var kind in ShapeWriter.Kinds)
		{
			byte[]? made = ShapeWriter.Write(kind.Ext, whole, out string? why, out string? left);
			var again = made == null ? null : ShapeReader.Read("x" + kind.Ext, made, out why);
			Check(again != null && (!kind.Faces || again.Faces.Count == whole.Faces.Count) && (!kind.Lines || again.Lines.Count == whole.Lines.Count) && (kind.Faces ? !kind.Points || kind.Ext == ".ply" || again.Points.Count == 8 : again.Points.Count > 8), $"{kind.Ext}: written and read back whole ({why})");
			Check((kind.Ext == ".stl" ? again?.Body == null : again?.Body == "nyx1" && again.Frame is { } fr && Vec.Distance(fr.OriginKm, whole.Frame!.Value.OriginKm) < 1e-6) && (again!.UnitM ?? 1) == 1 && (left != null) == (kind.Faces && !(kind.Lines && kind.Points)), $"{kind.Ext}: keeps its place, in metres, and says what it left out");
			Vec3 far = again!.Points.Concat(again.Vertices).OrderByDescending(p => p.X).First(), want = (kind.Faces && !kind.Points ? whole.Vertices : whole.Points.Concat(whole.Vertices)).OrderByDescending(p => p.X).First();
			Check(Math.Abs(far.X - want.X) < 0.001 && Math.Abs(far.Z - want.Z) < 0.01, $"{kind.Ext}: the right way up");
			var rnd = new Random(9);
			bool calm = true;
			for (int i = 0; i < 150; i++)
			{
				byte[] bad = (byte[])made!.Clone();
				for (int k = 0; k < 5; k++) bad[rnd.Next(bad.Length)] = (byte)rnd.Next(256);
				if (i % 3 == 0) bad = bad[..rnd.Next(1, bad.Length)];
				try { ShapeReader.Read("x" + kind.Ext, bad, out _); } catch (Exception ex) { calm = false; Console.WriteLine("  damaged file: " + ex.GetType().Name + " " + ex.StackTrace?.Split('\n')[0]); break; }
			}
			Check(calm, $"{kind.Ext}: damaged copies never crash it");
		}
		Check(ShapeWriter.Write(".stl", Shape("p.xyz", "1 2 3", out _)!, out string? noMesh, out _) == null && noMesh != null, "points alone can't be a 3D print mesh, and it says so");
		Check(Shape("s.csv", "name,z,\"x\",note,y\na,3,1,,2\nb,,1,,2\n", out _) is { Points.Count: 1 } named && named.Points[0] == new Vec3(1, 2, 3), "csv: columns are found by name, in any order, and rows with a gap are skipped");
		Check(Shape("a.off", "OFF\n# c\n4 1 0\n0 0 0\n1 0 0\n1 1 0\n0 1 0\n4 0 1 2 3\n", out _) is { Faces.Count: 2 }, "off: a mesh");
		Check(Shape("a.step", "ISO-10303-21;", out string? step) == null && step!.Contains("Rhino"), "STEP and the like: says to save it from Rhino");
		using (var zipped = new MemoryStream())
		{
			using (var zip = new System.IO.Compression.ZipArchive(zipped, System.IO.Compression.ZipArchiveMode.Create, true))
			using (var w = new StreamWriter(zip.CreateEntry("3D/3dmodel.model").Open()))
				w.Write("<model unit=\"millimeter\" xmlns=\"http://schemas.microsoft.com/3dmanufacturing/core/2015/02\"><resources><object id=\"1\"><mesh><vertices><vertex x=\"0\" y=\"0\" z=\"0\"/><vertex x=\"1\" y=\"0\" z=\"0\"/><vertex x=\"0\" y=\"1\" z=\"0\"/></vertices><triangles><triangle v1=\"0\" v2=\"1\" v3=\"2\"/></triangles></mesh></object><object id=\"2\"><components><component objectid=\"1\"/><component objectid=\"1\" transform=\"1 0 0 0 1 0 0 0 1 10 0 0\"/></components></object></resources><build><item objectid=\"2\" transform=\"1 0 0 0 1 0 0 0 1 0 0 5\"/></build></model>");
			Check(ShapeReader.Read("a.3mf", zipped.ToArray(), out _) is { Faces.Count: 2, UnitM: 0.001 } mf && mf.Vertices[4] == new Vec3(11, 0, 5), "3mf: parts placed where the file puts them, in millimetres");
		}

		// What Co-Driver exports comes back to the same place on the body.
		string home = Directory.CreateTempSubdirectory("library").FullName;
		var before = StorageFolders.Current;
		const string Moon = "OOC_Stanton_2b_Daymar";
		Vec3 ground = GlobeProjection.Place(30, 60, 295);
		GroundFrame gf = GroundFrame.At(ground);
		string xyz = TerrainExport.Xyz(new[] { (10.0, 20.0, 5.0), (0.0, 0.0, 0.0) }, Moon, gf, "ground points");
		var back = Shape("g.xyz", xyz, out _)!;
		Check(back.Body == Moon && back.UnitM == 1 && back.Frame is { } bf && Vec.Distance(bf.OriginKm, ground) < 1e-6 && back.Points.Count == 2, "an export's header is read back: body, metres and place");
		try
		{
			StorageFolders.Set(before with { Terrain = home });
			var (kept, problem) = TerrainLibrary.Add("g.xyz", System.Text.Encoding.UTF8.GetBytes(xyz), "somewhere else", new Vec3(1, 2, 3));
			Check(kept != null && problem == null && kept.Body == Moon && gf.Local(kept.OnBody(back.Points[0], kept.Frame)) is var l && Math.Abs(l.E - 10) < 0.01 && Math.Abs(l.N - 20) < 0.01 && Math.Abs(l.U - 5) < 0.01, "library: an export goes back exactly where it came from, whatever is in view");
			var (second, _) = TerrainLibrary.Add("g.xyz", System.Text.Encoding.UTF8.GetBytes("1 2 3\n"), Moon, ground);
			Check(second != null && second.File == "g (2).xyz" && TerrainLibrary.Add("h.xyz", System.Text.Encoding.UTF8.GetBytes("1 2 3\n"), null, null).Item == null, "library: same names are kept apart, and a file with nowhere to go is refused");
			var up = second! with { YUp = true, UnitM = 0.01 };
			var turned = gf.Local(up.OnBody(new Vec3(100, 500, -200), up.Frame));
			Check(Math.Abs(turned.E - 1) < 1e-6 && Math.Abs(turned.N - 2) < 1e-6 && Math.Abs(turned.U - 5) < 1e-6, "library: Y Up and centimetres");
			TerrainLibrary.Update(up with { Name = "New name", Shown = false });
			StorageFolders.Set(before);
			_ = TerrainLibrary.All;
			StorageFolders.Set(before with { Terrain = home });
			Check(TerrainLibrary.All.Count == 2 && TerrainLibrary.All[0] is { Name: "New name", Shown: false, YUp: true } && TerrainLibrary.Model(TerrainLibrary.All[0]) is { Points.Count: 1 }, "library: read back from its folder");
			TerrainLibrary.Remove(TerrainLibrary.All[0]);
			Check(TerrainLibrary.All.Count == 1 && !File.Exists(Path.Combine(home, "library", "g (2).xyz")) && File.Exists(Path.Combine(home, "library", "g.xyz")), "library: removing deletes only its copy");
		}
		finally { StorageFolders.Set(before); Directory.Delete(home, true); }
	}
}
