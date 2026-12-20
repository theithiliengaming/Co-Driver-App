using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// The ground map of one moon or planet: every ground point you've driven (or captured) adds to a grid of cells about
/// <see cref="CellM"/> metres across, so the more you drive an area the fuller its ground gets. Each cell keeps the
/// sum of its points (for the mean position and height), how many there were, and where they came from.
/// Cells are on a cube wrapped round the body (6 faces), so they stay about the same size everywhere and the poles
/// are fine. This is the plain storage Surveyor will fill later too.
/// </summary>
public sealed class GroundGrid
{
	/// <summary>Cell came from driving (your own position) - can be shared.</summary>
	public const int Driven = 1;
	/// <summary>Cell came from flying (game telemetry) - stays on this PC.</summary>
	public const int Flown = 2;
	/// <summary>Cell was set by Mark My Location: you stood on it, so it's taken as exact.</summary>
	public const int Marked = 4;

	public string Container { get; }
	public double CellM { get; }

	/// <summary>A cell is settled once it has this many points…</summary>
	public int SettleCount { get; init; } = 20;
	/// <summary>…that agree to within this (metres, spread). Settled cells ignore readings that match them.</summary>
	public double SettleSpreadM { get; init; } = 1.5;
	/// <summary>A reading this far (metres) from a settled cell's height disagrees with it…</summary>
	public double ChangeM { get; init; } = 3;
	/// <summary>…and this many disagreeing readings in a row (that agree with each other) replace the cell: the ground changed.</summary>
	public int ChangeCount { get; init; } = 5;

	/// <summary>Readings ignored because their cell was settled and they matched it.</summary>
	public long Ignored { get; private set; }
	/// <summary>Cells replaced because the ground changed.</summary>
	public int Replaced { get; private set; }
	/// <summary>The radius the cells are measured on (km): the first point's, fixed so cells never move.</summary>
	public double RadiusKm { get; private set; }
	/// <summary>
	/// The body's fixed export frame: its origin (body-local km, the first point mapped). Every export and the live
	/// points file use it, so files from different days line up.
	/// </summary>
	public Vec3? Anchor { get; private set; }
	public GroundFrame Frame => GroundFrame.At(Anchor ?? (_cells.Count > 0 ? _cells.Values.First().Mean : new Vec3(RadiusKm, 0, 0)));

	private readonly Dictionary<string, GroundCell> _cells = new();
	public IReadOnlyDictionary<string, GroundCell> Cells => _cells;
	public int Count => _cells.Count;
	public bool Changed { get; set; }

	public GroundGrid(string container, double cellM = 10, double radiusKm = 0)
	{
		Container = container;
		CellM = cellM;
		RadiusKm = radiusKm;
	}

	/// <summary>Adds a ground point (body-local km). Returns the cell's key.</summary>
	public string Add(Vec3 groundKm, int source)
	{
		double r = Vec.Length(groundKm);
		if (r < 1e-6) return "";
		if (RadiusKm <= 0) RadiusKm = r;
		Anchor ??= groundKm;
		string key = Key(groundKm);
		if (!_cells.TryGetValue(key, out GroundCell? c)) _cells[key] = c = new GroundCell();
		double rm = r * 1000;
		if (Settled(c))
		{
			if (Math.Abs(rm - c.RadiusM) <= ChangeM)
			{
				// Matches: nothing to learn. Any run of disagreeing readings is over.
				c.Challenge = null;
				Ignored++;
				return key;
			}
			// Disagrees: collect a run; if it holds together, the ground has changed - the run becomes the cell.
			c.Challenge ??= new GroundCell();
			if (c.Challenge.N > 0 && Math.Abs(rm - c.Challenge.RadiusM) > ChangeM) c.Challenge = new GroundCell();
			Put(c.Challenge, groundKm, rm, source);
			if (c.Challenge.N >= ChangeCount)
			{
				GroundCell fresh = c.Challenge;
				fresh.Challenge = null;
				_cells[key] = fresh;
				Replaced++;
				Changed = true;
			}
			return key;
		}
		Put(c, groundKm, rm, source);
		Changed = true;
		return key;
	}

	/// <summary>
	/// Mark My Location: you're standing on the ground here, so the cell is set to exactly this point and settled -
	/// whatever it held before. Readings that match it are then ignored; a run that disagrees can still replace it.
	/// Returns the cell's key and how far (metres, up or down) the cell's height moved (null for a new cell).
	/// </summary>
	public (string Key, double? MovedM) Pin(Vec3 groundKm, int source = Driven)
	{
		double r = Vec.Length(groundKm);
		if (r < 1e-6) return ("", null);
		if (RadiusKm <= 0) RadiusKm = r;
		Anchor ??= groundKm;
		string key = Key(groundKm);
		double rm = r * 1000;
		double? moved = _cells.TryGetValue(key, out GroundCell? old) && old.N > 0 ? rm - old.RadiusM : null;
		GroundCell pinned = new GroundCell();
		for (int i = 0; i < SettleCount; i++) Put(pinned, groundKm, rm, source | Marked);
		_cells[key] = pinned;
		Changed = true;
		return (key, moved);
	}

	/// <summary>Enough agreeing points: the cell is as good as this grid gets.</summary>
	public bool Settled(GroundCell c) => c.N >= SettleCount && c.SpreadM <= SettleSpreadM;

	public int SettledCount => _cells.Values.Count(Settled);

	private static void Put(GroundCell c, Vec3 p, double rm, int source)
	{
		c.Sx += p.X;
		c.Sy += p.Y;
		c.Sz += p.Z;
		c.Sr += rm;
		c.Srr += rm * rm;
		c.N++;
		c.From |= source;
	}

	/// <summary>Adds every point of a terrain layer.</summary>
	public int AddLayer(TerrainLayer layer)
	{
		int source = layer.Source == TerrainSource.Driven ? Driven : Flown;
		int n = 0;
		foreach (double[] s in layer.Samples)
			if (s.Length >= 3 && Add(new Vec3(s[0], s[1], s[2]), source).Length > 0) n++;
		return n;
	}

	/// <summary>The cell a point falls in: "face:i:j".</summary>
	public string Key(Vec3 p)
	{
		double ax = Math.Abs(p.X), ay = Math.Abs(p.Y), az = Math.Abs(p.Z);
		int face;
		double a, b, m;
		if (ax >= ay && ax >= az) { face = p.X >= 0 ? 0 : 1; m = ax; a = p.Y; b = p.Z; }
		else if (ay >= az) { face = p.Y >= 0 ? 2 : 3; m = ay; a = p.X; b = p.Z; }
		else { face = p.Z >= 0 ? 4 : 5; m = az; a = p.X; b = p.Y; }
		double arc = RadiusKm * 1000 / CellM;
		long i = (long)Math.Floor(Math.Atan(a / m) * arc);
		long j = (long)Math.Floor(Math.Atan(b / m) * arc);
		return face + ":" + i + ":" + j;
	}

	/// <summary>Only the cells that came from driving (for sharing): a copy.</summary>
	public GroundGrid DrivenOnly()
	{
		var g = new GroundGrid(Container, CellM, RadiusKm);
		foreach (var (k, c) in _cells)
			if ((c.From & Driven) != 0 && (c.From & Flown) == 0) g._cells[k] = c.Copy();
		return g;
	}

	/// <summary>Adds another grid's cells into this one (same body and cell size).</summary>
	public void Merge(GroundGrid other)
	{
		if (!string.Equals(other.Container, Container, StringComparison.OrdinalIgnoreCase) || Math.Abs(other.CellM - CellM) > 1e-9) return;
		if (RadiusKm <= 0) RadiusKm = other.RadiusKm;
		foreach (var (k, oc) in other._cells)
		{
			// Keys depend on the radius: re-key by the cell's mean position.
			string key = Math.Abs(other.RadiusKm - RadiusKm) < 1e-9 ? k : Key(oc.Mean);
			if (!_cells.TryGetValue(key, out GroundCell? c)) { _cells[key] = oc.Copy(); continue; }
			// A settled cell keeps its height unless the other agrees with it; otherwise the two are pooled.
			if (Settled(c) && Math.Abs(oc.RadiusM - c.RadiusM) > ChangeM) continue;
			if (Settled(c)) { c.From |= oc.From; continue; }
			c.Sx += oc.Sx; c.Sy += oc.Sy; c.Sz += oc.Sz; c.Sr += oc.Sr; c.Srr += oc.Srr; c.N += oc.N; c.From |= oc.From;
		}
		Changed = true;
	}

	/// <summary>Area covered, square kilometres.</summary>
	public double AreaKm2 => Count * CellM * CellM / 1e6;

	// ── storage: a plain record of arrays, so the file stays small

	public GroundGridFile ToFile() => new()
	{
		Container = Container,
		CellM = CellM,
		RadiusKm = RadiusKm,
		Anchor = Anchor is Vec3 a ? new[] { a.X, a.Y, a.Z } : null,
		Keys = _cells.Keys.ToList(),
		Cells = _cells.Values.Select(c => new[] { c.Sx, c.Sy, c.Sz, c.Sr, c.Srr, c.N, c.From }).ToList()
	};

	public static GroundGrid FromFile(GroundGridFile f)
	{
		var g = new GroundGrid(f.Container, f.CellM > 0 ? f.CellM : 10, f.RadiusKm);
		if (f.Anchor is { Length: 3 } a) g.Anchor = new Vec3(a[0], a[1], a[2]);
		for (int i = 0; i < Math.Min(f.Keys.Count, f.Cells.Count); i++)
		{
			double[] v = f.Cells[i];
			if (v.Length < 7) continue;
			g._cells[f.Keys[i]] = new GroundCell { Sx = v[0], Sy = v[1], Sz = v[2], Sr = v[3], Srr = v[4], N = (int)v[5], From = (int)v[6] };
		}
		if (g.Anchor == null && g._cells.Count > 0) g.Anchor = g._cells.Values.First().Mean;
		return g;
	}
}

/// <summary>A body's export frame: an origin on the ground and east, north and up there. Metres.</summary>
public readonly record struct GroundFrame(Vec3 OriginKm, Vec3 East, Vec3 North, Vec3 Up)
{
	public static GroundFrame At(Vec3 originKm)
	{
		Vec3 up = Vec.Normalise(originKm);
		Vec3 east = Vec.Normalise(new Vec3(-up.Y, up.X, 0));
		if (Vec.Length(east) < 1e-9) east = new Vec3(1, 0, 0);
		Vec3 north = new Vec3(up.Y * east.Z - up.Z * east.Y, up.Z * east.X - up.X * east.Z, up.X * east.Y - up.Y * east.X);
		return new GroundFrame(originKm, east, north, up);
	}

	/// <summary>Body-local km → (east, north, up) metres from the origin.</summary>
	public (double E, double N, double U) Local(Vec3 km)
	{
		Vec3 d = Vec.Scale(Vec.Sub(km, OriginKm), 1000);
		return (Vec.Dot(d, East), Vec.Dot(d, North), Vec.Dot(d, Up));
	}
}

public sealed class GroundCell
{
	public double Sx, Sy, Sz, Sr, Srr;
	public int N;
	public int From;
	/// <summary>A run of readings that disagree with this settled cell (not saved).</summary>
	public GroundCell? Challenge;

	/// <summary>The cell's mean ground point (body-local km).</summary>
	public Vec3 Mean => N == 0 ? new Vec3(0, 0, 0) : new Vec3(Sx / N, Sy / N, Sz / N);
	/// <summary>Mean distance from the body's middle (metres).</summary>
	public double RadiusM => N == 0 ? 0 : Sr / N;
	/// <summary>How much the points in the cell disagree (metres): low is trustworthy.</summary>
	public double SpreadM => N < 2 ? 0 : Math.Sqrt(Math.Max(0, Srr / N - RadiusM * RadiusM));

	public GroundCell Copy() => new() { Sx = Sx, Sy = Sy, Sz = Sz, Sr = Sr, Srr = Srr, N = N, From = From };
}

/// <summary>The saved form of a <see cref="GroundGrid"/>.</summary>
public sealed record GroundGridFile
{
	public string Container { get; init; } = "";
	public double CellM { get; init; } = 10;
	public double RadiusKm { get; init; }
	/// <summary>The export frame's origin (body-local km), or null in older files.</summary>
	public double[]? Anchor { get; init; }
	public List<string> Keys { get; init; } = new();
	/// <summary>Per cell: sum x, y, z (km), sum radius, sum radius² (m), count, source flags (1 driven, 2 flown).</summary>
	public List<double[]> Cells { get; init; } = new();
}

/// <summary>Decides whether a reading is ground to map: driving a ground vehicle (or on foot, if wanted).</summary>
public static class GroundMapping
{
	/// <summary>
	/// <paramref name="vehicleType"/>: from game telemetry ("Ground", "Spaceship"…), or null without telemetry.
	/// <paramref name="onFoot"/>: telemetry says you're on foot. Without telemetry Co-Driver trusts the switch.
	/// </summary>
	public static bool IsGround(string? vehicleType, bool onFoot, bool onFootToo, bool haveTelemetry)
	{
		if (!haveTelemetry) return true;
		if (vehicleType is string t) return t is "Ground";
		return onFoot && onFootToo;
	}

	/// <summary>How far above the ground your position is (metres): a vehicle's seat, or a person's.</summary>
	public static double HeightAboveGround(bool onFoot) => onFoot ? 0.0 : 1.0;
}
