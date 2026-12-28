using Uplink.Contracts;
using Uplink.Navigation.Terrain;

/// <summary>v2.0.5: layers from 3D files (Rhino, DXF, OBJ), for showing, hiding and coloring them like CAD xrefs.</summary>
internal static class LayerChecks
{
	public static void Run(Action<bool, string> Check)
	{
		string files = Path.Combine(AppContext.BaseDirectory, "files");
		// Made with rhino3dm: a mesh on "Terrain Mesh" (green), a line and a point on "Contours" (red).
		foreach (string v in new[] { "layers8.3dm", "layers4.3dm" })
		{
			var m = ShapeReader.Read(v, File.ReadAllBytes(Path.Combine(files, v)), out string? why);
			Check(m != null && m.HasLayers && m.Layers.SequenceEqual(new[] { "Terrain Mesh", "Contours" }), $"layers: {v} has its layers ({(m == null ? why : string.Join(", ", m.Layers))})");
			if (m == null || !m.HasLayers) continue;
			Check(m.FaceLayer.All(l => m.Layers[l] == "Terrain Mesh") && m.LineLayer.All(l => m.Layers[l] == "Contours") && m.PointLayer.All(l => m.Layers[l] == "Contours"), $"layers: {v} - each object is on its own layer");
			Check(m.LayerColours[0] == "#28a03c" && m.LayerColours[1] == "#c81e1e", $"layers: {v} - Rhino's layer colors come too ({string.Join(" ", m.LayerColours)})");
		}

		string dxf = "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\nTOPO_MAJOR\n10\n0\n20\n0\n30\n5\n11\n1\n21\n0\n31\n5\n0\nLINE\n8\nTOPO_MINOR\n10\n0\n20\n1\n30\n6\n11\n1\n21\n1\n31\n6\n0\nPOINT\n8\nROCKS\n10\n3\n20\n3\n30\n1\n0\nENDSEC\n0\nEOF\n";
		var d = ShapeReader.Read("t.dxf", System.Text.Encoding.UTF8.GetBytes(dxf), out _)!;
		Check(d.HasLayers && d.Layers.SequenceEqual(new[] { "TOPO_MAJOR", "TOPO_MINOR", "ROCKS" }) && d.LineLayer.SequenceEqual(new[] { 0, 1 }) && d.PointLayer[0] == 2, $"layers: DXF layers ({string.Join(", ", d.Layers)})");
		var again = ShapeReader.Read("t.dxf", ShapeWriter.Write(".dxf", d, out _, out _)!, out _)!;
		Check(again.HasLayers && again.Layers.SequenceEqual(d.Layers) && again.LineLayer.SequenceEqual(d.LineLayer), "layers: exported as DXF, the layers are kept");

		string obj = "v 0 0 0\nv 1 0 0\nv 1 1 0\nv 0 1 0\ng ground\nf 1 2 3\ng rocks\nf 1 3 4\n";
		var o = ShapeReader.Read("t.obj", System.Text.Encoding.UTF8.GetBytes(obj), out _)!;
		Check(o.HasLayers && o.Layers.SequenceEqual(new[] { "ground", "rocks" }) && o.FaceLayer.SequenceEqual(new[] { 0, 1 }), "layers: OBJ groups are layers");
		var thin = o.Lighter(1, 10, 10);
		Check(!thin.HasLayers || thin.FaceLayer.Count == thin.Faces.Count, "layers: thinning keeps each face's layer");
		var plain = ShapeReader.Read("p.obj", System.Text.Encoding.UTF8.GetBytes("v 0 0 0\nv 1 0 0\nv 1 1 0\nf 1 2 3\n"), out _)!;
		Check(!plain.HasLayers && plain.Layers.Count == 0, "layers: a file without layers has none");
	}
}
