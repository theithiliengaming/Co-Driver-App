using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// Files for Rhino, Blender, CAD and your own pipelines, all in one body's export frame (metres east, north, up from
/// its anchor - see <see cref="GroundGrid.Frame"/>): the mesh as OBJ, ground points as XYZ text, topo lines as DXF.
/// Everything here is written to your own PC; flown ground comes from game telemetry, so keep files with it to yourself.
/// </summary>
public static class TerrainExport
{
	private static readonly CultureInfo C = CultureInfo.InvariantCulture;

	/// <summary>The header every file starts with: what it is and the frame, so it can be put back on the body.</summary>
	public static string Header(string body, GroundFrame f, string what, string comment = "#")
	{
		string V(Contracts.Vec3 v) => string.Format(C, "{0:0.#########} {1:0.#########} {2:0.#########}", v.X, v.Y, v.Z);
		var b = new StringBuilder();
		b.Append(comment).Append(" Co-Driver terrain export: ").Append(what).Append('\n');
		b.Append(comment).Append(" Body: ").Append(body).Append('\n');
		b.Append(comment).Append(" Units: metres. X = east, Y = north, Z = up, from the origin below.\n");
		b.Append(comment).Append(" Origin (body-local km): ").Append(V(f.OriginKm)).Append('\n');
		b.Append(comment).Append(" East: ").Append(V(f.East)).Append("  North: ").Append(V(f.North)).Append("  Up: ").Append(V(f.Up)).Append('\n');
		return b.ToString();
	}

	/// <summary>The mesh as a Wavefront OBJ: one vertex per known node, one quad per square with four known corners.</summary>
	public static string Obj(GroundSurface s, string body, GroundFrame f)
	{
		var b = new StringBuilder(Header(body, f, $"ground mesh, {s.StepM:0.#} m between nodes"));
		b.Append("o ").Append(Safe(body)).Append("_ground\n");
		int[,] index = new int[s.Columns, s.Rows];
		int n = 0;
		for (int r = 0; r < s.Rows; r++)
			for (int c = 0; c < s.Columns; c++)
			{
				if (double.IsNaN(s.Height[c, r])) continue;
				index[c, r] = ++n;
				b.Append(string.Format(C, "v {0:0.###} {1:0.###} {2:0.###}\n", s.EastOf(c), s.NorthOf(r), s.Height[c, r]));
			}
		for (int r = 0; r + 1 < s.Rows; r++)
			for (int c = 0; c + 1 < s.Columns; c++)
			{
				int a = index[c, r], bb = index[c + 1, r], cc = index[c + 1, r + 1], d = index[c, r + 1];
				if (a == 0 || bb == 0 || cc == 0 || d == 0) continue;
				b.Append("f ").Append(a).Append(' ').Append(bb).Append(' ').Append(cc).Append(' ').Append(d).Append('\n');
			}
		return b.ToString();
	}

	/// <summary>Points as plain text, "east north up" per line (Rhino, CloudCompare, Grasshopper's Read File).</summary>
	public static string Xyz(IEnumerable<(double E, double N, double U)> points, string body, GroundFrame f, string what)
	{
		var b = new StringBuilder(Header(body, f, what));
		foreach (var (e, n, u) in points) b.Append(Line(e, n, u));
		return b.ToString();
	}

	public static string Line(double e, double n, double u) => string.Format(C, "{0:0.###} {1:0.###} {2:0.###}\n", e, n, u);

	/// <summary>Topo lines as DXF (R12 LINE entities at their heights; major lines on their own layer).</summary>
	public static string Dxf(GroundSurface s, string body, GroundFrame f)
	{
		var b = new StringBuilder();
		foreach (string line in Header(body, f, $"topo lines every {s.Interval:0.#} m", "999").Split('\n'))
			if (line.Length > 0) b.Append("999\n").Append(line[4..]).Append('\n');
		b.Append("0\nSECTION\n2\nENTITIES\n");
		foreach (GroundSurface.Contour l in s.Contours)
		{
			b.Append("0\nLINE\n8\n").Append(l.Major ? "TOPO_MAJOR" : "TOPO_MINOR").Append('\n');
			b.Append(string.Format(C, "10\n{0:0.###}\n20\n{1:0.###}\n30\n{2:0.###}\n11\n{3:0.###}\n21\n{4:0.###}\n31\n{2:0.###}\n", l.E1, l.N1, l.Level, l.E2, l.N2));
		}
		b.Append("0\nENDSEC\n0\nEOF\n");
		return b.ToString();
	}

	private static string Safe(string s)
	{
		var b = new StringBuilder();
		foreach (char ch in s) b.Append(char.IsLetterOrDigit(ch) ? ch : '_');
		return b.ToString();
	}
}
