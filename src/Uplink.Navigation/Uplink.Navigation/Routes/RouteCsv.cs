using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Uplink.Navigation;

/// <summary>One row of a route spreadsheet.</summary>
public sealed class CsvPoint
{
	public string Name { get; set; } = "";
	/// <summary>Local to the moon or planet, in km (like the game's debug text and Starmap's XCoord/YCoord/ZCoord).</summary>
	public double X { get; set; }
	public double Y { get; set; }
	public double Z { get; set; }
	/// <summary>The moon or planet as the file names it ("Daymar", "Stanton2b", "OOC_Stanton_2b_Daymar"); empty when it has no column.</summary>
	public string Body { get; set; } = "";
	public string? Icon { get; set; }
	public string? Colour { get; set; }
	public string Note { get; set; } = "";
	public bool Shown { get; set; } = true;
}

/// <summary>
/// Routes as spreadsheets (v1.5.4): reads a CSV (or tab- or semicolon-separated) file of points - a Starmap.space location
/// sheet, or one Uplink exported - and writes a route back out the same way, so it can be edited in Excel or Google Sheets.
/// <para>Columns are found by their header, in any order. Name: Name, PoiName, Location, Title. Position: X/Y/Z or
/// XCoord/YCoord/ZCoord, in km (a header saying "(m)" means metres). Moon or planet: Planet, Body, Container, Moon,
/// ObjectContainer. Optional: Icon, Color/Colour, Note/Comment/Description, Type (kept in the note), Shown.</para>
/// </summary>
public static class RouteCsv
{
	public const int MaxRows = 20000;

	private static readonly string[] NameHeads = { "name", "poiname", "poi", "location", "title", "label", "place" };
	private static readonly string[] XHeads = { "x", "xcoord", "xkm", "x(km)", "xcoordkm", "localx", "xm", "x(m)", "xcoordm" };
	private static readonly string[] YHeads = { "y", "ycoord", "ykm", "y(km)", "ycoordkm", "localy", "ym", "y(m)", "ycoordm" };
	private static readonly string[] ZHeads = { "z", "zcoord", "zkm", "z(km)", "zcoordkm", "localz", "zm", "z(m)", "zcoordm" };
	private static readonly string[] BodyHeads = { "planet", "body", "container", "moon", "objectcontainer", "planetmoon", "location body" };
	private static readonly string[] IconHeads = { "icon", "marker", "symbol", "kind", "pointkind", "markertype" };

	/// <summary>Short marker codes some rally sheets use in a Kind column (st / cp / fi).</summary>
	private static readonly Dictionary<string, string> IconCodes = new(StringComparer.OrdinalIgnoreCase)
	{
		["st"] = "start", ["s"] = "start", ["sl"] = "start", ["startline"] = "start",
		["cp"] = "checkpoint", ["chk"] = "checkpoint", ["check"] = "checkpoint",
		["fi"] = "finish", ["fin"] = "finish", ["f"] = "finish", ["finishline"] = "finish",
		["wp"] = "waypoint", ["hz"] = "hazard", ["haz"] = "hazard", ["c"] = "caution-1"
	};

	/// <summary>An icon id from an Icon or Kind cell: its id, its name or a short code; null when blank or unknown.</summary>
	public static string? IconFor(string cell)
	{
		string c = cell.Trim();
		if (c.Length == 0) return null;
		RouteIcon? hit = RouteIcons.All.FirstOrDefault(ic => string.Equals(ic.Id, c, StringComparison.OrdinalIgnoreCase) || string.Equals(ic.Name, c, StringComparison.OrdinalIgnoreCase));
		if (hit != null) return hit.Id;
		return IconCodes.TryGetValue(Norm(c), out string? id) && RouteIcons.All.Any(ic => ic.Id == id) ? id : null;
	}
	private static readonly string[] ColourHeads = { "color", "colour" };
	private static readonly string[] NoteHeads = { "note", "notes", "comment", "comments", "description" };
	private static readonly string[] TypeHeads = { "type", "poisubtype", "poi_subtype", "classification", "category" };
	private static readonly string[] ShownHeads = { "shown", "visible", "show" };

	private static string Norm(string h) => new string(h.Trim().Trim('\uFEFF').ToLowerInvariant().Where(c => !char.IsWhiteSpace(c) && c != '_' && c != '-' && c != '.').ToArray());

	private static int Find(List<string> heads, string[] names)
	{
		for (int i = 0; i < heads.Count; i++)
		{
			string h = Norm(heads[i]);
			string bare = h.Replace("(km)", "").Replace("(m)", "");
			if (names.Any(n => Norm(n) == h || Norm(n) == bare)) return i;
		}
		return -1;
	}

	private static char Separator(string firstLine)
	{
		int tabs = firstLine.Count(c => c == '\t'), semis = firstLine.Count(c => c == ';'), commas = firstLine.Count(c => c == ',');
		return tabs >= Math.Max(semis, commas) && tabs > 0 ? '\t' : semis > commas ? ';' : ',';
	}

	/// <summary>Splits the text into rows of cells (quotes, doubled quotes and line breaks inside quotes handled).</summary>
	private static List<List<string>> Cells(string text, char sep)
	{
		var rows = new List<List<string>>();
		var row = new List<string>();
		var cell = new StringBuilder();
		bool quoted = false;
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (quoted)
			{
				if (c == '"' && i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
				else if (c == '"') quoted = false;
				else cell.Append(c);
			}
			else if (c == '"' && cell.Length == 0) quoted = true;
			else if (c == sep) { row.Add(cell.ToString()); cell.Clear(); }
			else if (c == '\n' || c == '\r')
			{
				if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
				row.Add(cell.ToString());
				cell.Clear();
				if (row.Any(x => x.Trim().Length > 0)) rows.Add(row);
				row = new List<string>();
				if (rows.Count > MaxRows + 1) break;
			}
			else cell.Append(c);
		}
		row.Add(cell.ToString());
		if (row.Any(x => x.Trim().Length > 0)) rows.Add(row);
		return rows;
	}

	/// <summary>A number written either way: "12.5", "12,5" (in a semicolon file), "1 234.5".</summary>
	private static bool Number(string s, char sep, out double value)
	{
		string t = s.Trim().Replace(" ", "").Replace("\u00A0", "");
		if (sep != ',' && t.Count(c => c == ',') == 1 && !t.Contains('.')) t = t.Replace(',', '.');
		return double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);
	}

	/// <summary>Reads the file's points; the reason when it can't, and notes on rows it skipped.</summary>
	public static List<CsvPoint>? Read(string text, out string? problem, out List<string> notes)
	{
		notes = new List<string>();
		problem = null;
		text = text.TrimStart('\uFEFF');
		int firstBreak = text.IndexOfAny(new[] { '\r', '\n' });
		char sep = Separator(firstBreak < 0 ? text : text[..firstBreak]);
		List<List<string>> rows = Cells(text, sep);
		if (rows.Count < 2) { problem = "the file needs a header row and at least one point"; return null; }
		List<string> heads = rows[0];
		int name = Find(heads, NameHeads), x = Find(heads, XHeads), y = Find(heads, YHeads), z = Find(heads, ZHeads);
		int body = Find(heads, BodyHeads), icon = Find(heads, IconHeads), colour = Find(heads, ColourHeads), note = Find(heads, NoteHeads), type = Find(heads, TypeHeads), shown = Find(heads, ShownHeads);
		if (x < 0 || y < 0 || z < 0)
		{
			bool latLong = heads.Any(h => Norm(h) is "latitude" or "lat") && heads.Any(h => Norm(h) is "longitude" or "long" or "lon");
			problem = latLong
				? "the file has latitude and longitude but no X / Y / Z columns - add Starmap's XCoord, YCoord and ZCoord columns (km)"
				: "no X, Y and Z columns found (X / Y / Z or XCoord / YCoord / ZCoord, in km)";
			return null;
		}
		// km unless the header says metres ("X (m)", "x_m", "XCoord (m)").
		string xh = Norm(heads[x]);
		double scale = xh.EndsWith("(m)", StringComparison.Ordinal) || xh is "xm" or "xcoordm" ? 0.001 : 1.0;
		string Cell(List<string> r, int i) => i >= 0 && i < r.Count ? r[i].Trim() : "";
		var points = new List<CsvPoint>();
		int skipped = 0;
		for (int i = 1; i < rows.Count && points.Count < MaxRows; i++)
		{
			List<string> r = rows[i];
			if (!Number(Cell(r, x), sep, out double px) || !Number(Cell(r, y), sep, out double py) || !Number(Cell(r, z), sep, out double pz)) { skipped++; continue; }
			string n = Cell(r, name);
			string t = Cell(r, type);
			string nt = Cell(r, note);
			if (t.Length > 0 && !nt.Contains(t, StringComparison.OrdinalIgnoreCase)) nt = nt.Length > 0 ? t + " · " + nt : t;
			string sh = Cell(r, shown).ToLowerInvariant();
			points.Add(new CsvPoint
			{
				Name = n.Length > 0 ? n : "Point " + (points.Count + 1),
				X = px * scale,
				Y = py * scale,
				Z = pz * scale,
				Body = Cell(r, body),
				// v2.0.1: no icon column (or none for this row), but a place type (Outpost, Facility, Fort...): its place icon.
				Icon = IconFor(Cell(r, icon)) ?? RouteIcons.ForPlaceType(Cell(r, type)),
				Colour = RouteColours.Normalise(Cell(r, colour)),
				Note = nt.Length > 200 ? nt[..200] : nt,
				Shown = sh is not ("false" or "no" or "0" or "hidden")
			});
		}
		if (skipped > 0) notes.Add($"{skipped} row{(skipped == 1 ? "" : "s")} without a usable X / Y / Z skipped");
		if (points.Count == 0) { problem = "no rows with a usable X / Y / Z"; return null; }
		return points;
	}

	private static string Quote(string s) => s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

	/// <summary>The route as a spreadsheet, Starmap-style headings, one row per point in route order (km, 3 decimals = 1 m).</summary>
	public static string Write(RouteLayer layer, string bodyName)
	{
		var sb = new StringBuilder();
		sb.Append("Order,Name,XCoord,YCoord,ZCoord,Planet,Container,Icon,Color,Note,Shown,AttachedTo\r\n");
		int order = 0;
		foreach (RoutePoint p in layer.Points)
		{
			order++;
			string attached = p.AttachedTo.Length > 0 ? layer.Points.FirstOrDefault(q => q.Id == p.AttachedTo)?.Name ?? "" : "";
			sb.Append(string.Join(",", new[]
			{
				order.ToString(CultureInfo.InvariantCulture), Quote(p.Name),
				p.X.ToString("0.000", CultureInfo.InvariantCulture), p.Y.ToString("0.000", CultureInfo.InvariantCulture), p.Z.ToString("0.000", CultureInfo.InvariantCulture),
				Quote(bodyName), Quote(layer.Container), Quote(p.Icon), Quote(p.Colour), Quote(p.Note), p.Shown ? "true" : "false", Quote(attached)
			}));
			sb.Append("\r\n");
		}
		return sb.ToString();
	}
}
