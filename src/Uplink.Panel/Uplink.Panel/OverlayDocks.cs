using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Uplink.Panel;

/// <summary>
/// One spot in an overlay group's layout: a panel, or a row ("h") or column ("v") of spots.
/// In a row every spot has the same height; in a column every spot has the same width - so panels joined side by side share
/// their height and panels stacked share their width. A panel may keep a width of its own (<see cref="CustomW"/>).
/// </summary>
public sealed class DockNode
{
	public string? Panel { get; set; }
	/// <summary>"h" (side by side) or "v" (stacked), for rows and columns.</summary>
	public string Dir { get; set; } = OverlayDocks.Vertical;
	public List<DockNode>? Children { get; set; }
	/// <summary>A panel's own width (game px) instead of the group's.</summary>
	public double? CustomW { get; set; }

	[JsonIgnore] public bool IsPanel => Panel != null;

	public static DockNode Leaf(string id) => new() { Panel = id };
	public static DockNode Box(string dir, params DockNode[] children) => new() { Dir = dir, Children = children.ToList() };

	public IEnumerable<string> Panels() => IsPanel ? new[] { Panel! } : (Children ?? new()).SelectMany(c => c.Panels());
}

/// <summary>An overlay group (a "docking window"): panels laid out together that move and size as one.</summary>
public sealed class OverlayDock
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "Group";
	/// <summary>Top-left corner and width of the whole group, in game pixels.</summary>
	public double X { get; set; }
	public double Y { get; set; }
	public double Width { get; set; } = 300;
	public DockNode? Root { get; set; }

	public IEnumerable<string> Panels() => Root?.Panels() ?? Enumerable.Empty<string>();
	public bool Has(string id) => Panels().Contains(id);
}

public enum DockSide { Left, Right, Top, Bottom }

/// <summary>Laying out, changing and saving overlay groups (overlay-layout.json, "docks").</summary>
public static class OverlayDocks
{
	public const string Horizontal = "h";
	public const string Vertical = "v";

	/// <summary>Width ÷ height of a spot, from the panels' sizes at 100 %.</summary>
	public static double Aspect(DockNode n, Func<string, (double W, double H)> baseSize)
	{
		if (n.IsPanel)
		{
			var (w, h) = baseSize(n.Panel!);
			return w > 0 && h > 0 ? w / h : 1;
		}
		var kids = n.Children ?? new();
		if (kids.Count == 0) return 1;
		return n.Dir == Horizontal ? kids.Sum(c => Aspect(c, baseSize)) : 1 / kids.Sum(c => 1 / Aspect(c, baseSize));
	}

	/// <summary>Where each panel of the group goes (game px), for the group's width.</summary>
	public static Dictionary<string, (double X, double Y, double W, double H)> Layout(OverlayDock d, Func<string, (double W, double H)> baseSize)
	{
		var at = new Dictionary<string, (double X, double Y, double W, double H)>(StringComparer.Ordinal);
		if (d.Root != null) Place(d.Root, d.X, d.Y, Math.Max(20, d.Width), baseSize, at);
		return at;
	}

	/// <summary>Lays a spot out at (x, y) with width w; returns its size.</summary>
	private static (double W, double H) Place(DockNode n, double x, double y, double w, Func<string, (double W, double H)> baseSize, Dictionary<string, (double X, double Y, double W, double H)> at)
	{
		if (n.IsPanel)
		{
			double pw = n.CustomW is > 0 ? n.CustomW.Value : w;
			double ph = pw / Aspect(n, baseSize);
			at[n.Panel!] = (x, y, pw, ph);
			return (pw, ph);
		}
		var kids = n.Children ?? new();
		if (n.Dir == Vertical)
		{
			double cy = y, maxW = 0;
			foreach (var c in kids)
			{
				var (cw, ch) = Place(c, x, cy, w, baseSize, at);
				cy += ch;
				maxW = Math.Max(maxW, cw);
			}
			return (Math.Max(w, maxW), cy - y);
		}
		// A row: the panels with a width of their own take it; the rest share what's left at one height.
		double fixedW = kids.Where(c => c.IsPanel && c.CustomW is > 0).Sum(c => c.CustomW!.Value);
		double flexAspect = kids.Where(c => !(c.IsPanel && c.CustomW is > 0)).Sum(c => Aspect(c, baseSize));
		double rowH = flexAspect > 0 ? Math.Max(10, (w - fixedW) / flexAspect) : kids.Select(c => c.CustomW!.Value / Aspect(c, baseSize)).DefaultIfEmpty(10).Max();
		double cx = x, maxH = 0;
		foreach (var c in kids)
		{
			double cw = c.IsPanel && c.CustomW is > 0 ? c.CustomW.Value : Aspect(c, baseSize) * rowH;
			var (pw, ph) = Place(c, cx, y, cw, baseSize, at);
			cx += pw;
			maxH = Math.Max(maxH, ph);
		}
		return (cx - x, maxH);
	}

	/// <summary>The group's outline (game px).</summary>
	public static (double X, double Y, double W, double H) Bounds(OverlayDock d, Func<string, (double W, double H)> baseSize)
	{
		var at = Layout(d, baseSize);
		if (at.Count == 0) return (d.X, d.Y, 0, 0);
		double minX = at.Values.Min(r => r.X), minY = at.Values.Min(r => r.Y);
		return (minX, minY, at.Values.Max(r => r.X + r.W) - minX, at.Values.Max(r => r.Y + r.H) - minY);
	}

	/// <summary>
	/// Takes a panel out of the group. Rows or columns left with one spot fold away. With the panels' sizes, a row keeps its
	/// height (it gets narrower) rather than growing to fill its old width.
	/// </summary>
	public static bool Remove(OverlayDock d, string id, Func<string, (double W, double H)>? baseSize = null)
	{
		if (d.Root == null) return false;
		var old = baseSize != null ? Bounds(d, baseSize) : default;
		bool removed = RemoveOnly(d, id);
		if (removed && baseSize != null && d.Root is { IsPanel: false, Dir: Horizontal } && old.H > 0) d.Width = old.H * Aspect(d.Root, baseSize);
		else if (removed && baseSize != null && d.Root is { IsPanel: true } && old.H > 0 && old.W > 0)
		{
			// One panel left: it keeps the size it had in the group.
			var (w, h) = baseSize(d.Root.Panel!);
			d.Width = d.Root.CustomW ?? Math.Min(old.W, old.H * (h > 0 ? w / h : 1));
		}
		return removed;
	}

	private static bool RemoveOnly(OverlayDock d, string id)
	{
		if (d.Root == null) return false;
		if (d.Root.IsPanel)
		{
			if (d.Root.Panel != id) return false;
			d.Root = null;
			return true;
		}
		bool gone = RemoveFrom(d.Root, id);
		d.Root = Tidy(d.Root);
		return gone;
	}

	private static bool RemoveFrom(DockNode n, string id)
	{
		if (n.Children == null) return false;
		int i = n.Children.FindIndex(c => c.Panel == id);
		if (i >= 0) { n.Children.RemoveAt(i); return true; }
		return n.Children.Any(c => RemoveFrom(c, id));
	}

	/// <summary>Folds rows and columns with one spot, drops empty ones, and merges a row inside a row (or column in a column).</summary>
	public static DockNode? Tidy(DockNode? n)
	{
		if (n == null || n.IsPanel) return n;
		var kids = new List<DockNode>();
		foreach (var c in n.Children ?? new())
		{
			var t = Tidy(c);
			if (t == null) continue;
			if (!t.IsPanel && t.Dir == n.Dir) kids.AddRange(t.Children!);
			else kids.Add(t);
		}
		if (kids.Count == 0) return null;
		if (kids.Count == 1) return kids[0];
		n.Children = kids;
		return n;
	}

	/// <summary>
	/// Puts a panel into the group beside a panel already in it (<paramref name="target"/>), or - with a null target - along
	/// the whole group's edge (above a row, it spans the whole row).
	/// </summary>
	public static void Insert(OverlayDock d, string? target, DockSide side, string id, Func<string, (double W, double H)> baseSize)
	{
		Remove(d, id);
		string dir = side is DockSide.Left or DockSide.Right ? Horizontal : Vertical;
		bool first = side is DockSide.Left or DockSide.Top;
		var leaf = DockNode.Leaf(id);
		var oldSize = Bounds(d, baseSize);
		if (d.Root == null) { d.Root = leaf; return; }
		if (target == null || d.Root.IsPanel && d.Root.Panel == target)
		{
			if (!d.Root.IsPanel && d.Root.Dir == dir) { if (first) d.Root.Children!.Insert(0, leaf); else d.Root.Children!.Add(leaf); }
			else d.Root = first ? DockNode.Box(dir, leaf, d.Root) : DockNode.Box(dir, d.Root, leaf);
		}
		else
		{
			var (parent, index) = Find(d.Root, target);
			if (parent == null) { Insert(d, null, side, id, baseSize); return; }
			if (parent.Dir == dir) parent.Children!.Insert(first ? index : index + 1, leaf);
			else parent.Children![index] = first ? DockNode.Box(dir, leaf, parent.Children[index]) : DockNode.Box(dir, parent.Children[index], leaf);
		}
		d.Root = Tidy(d.Root);
		// A column keeps its width (the new panel takes it); a row keeps its height (it gets wider).
		if (dir == Horizontal && target == null && oldSize.H > 0) d.Width = oldSize.H * Aspect(d.Root!, baseSize);
		var now = Bounds(d, baseSize);
		// Added above or to the left: the group grows that way, so what was there stays put.
		if (side == DockSide.Top && target == null) d.Y -= now.H - oldSize.H;
		if (side == DockSide.Left && target == null) d.X -= now.W - oldSize.W;
	}

	private static (DockNode? Parent, int Index) Find(DockNode n, string id)
	{
		if (n.Children == null) return (null, -1);
		for (int i = 0; i < n.Children.Count; i++)
		{
			if (n.Children[i].Panel == id) return (n, i);
			var deeper = Find(n.Children[i], id);
			if (deeper.Parent != null) return deeper;
		}
		return (null, -1);
	}

	/// <summary>The panel's spot, to set or clear its own width.</summary>
	public static DockNode? LeafOf(OverlayDock d, string id) => d.Root == null ? null : d.Root.IsPanel ? (d.Root.Panel == id ? d.Root : null) : FindLeaf(d.Root, id);

	private static DockNode? FindLeaf(DockNode n, string id) => n.IsPanel ? (n.Panel == id ? n : null) : (n.Children ?? new()).Select(c => FindLeaf(c, id)).FirstOrDefault(x => x != null);

	/// <summary>Stacks the group's panels the other way: a row becomes a column (keeping their order), and the reverse.</summary>
	public static void SetDirection(OverlayDock d, string dir, Func<string, (double W, double H)> baseSize)
	{
		if (d.Root == null || d.Root.IsPanel) return;
		var old = Bounds(d, baseSize);
		if (d.Root.Dir == dir) return;
		d.Root.Dir = dir;
		d.Root = Tidy(d.Root);
		// Keep it about as big: a column as wide as the widest panel was, a row as tall as the row was.
		if (dir == Vertical) d.Width = Math.Max(60, old.W / Math.Max(1, d.Root!.Children?.Count ?? 1));
		else d.Width = old.H * Aspect(d.Root!, baseSize);
	}

	/// <summary>A new group from panels where they are now: side by side if they spread wider than tall, else stacked, in screen order.</summary>
	public static OverlayDock FromPanels(string id, string name, IReadOnlyList<(string Id, double X, double Y, double W, double H)> panels, Func<string, (double W, double H)> baseSize)
	{
		double spreadX = panels.Max(p => p.X + p.W / 2) - panels.Min(p => p.X + p.W / 2);
		double spreadY = panels.Max(p => p.Y + p.H / 2) - panels.Min(p => p.Y + p.H / 2);
		string dir = spreadX > spreadY ? Horizontal : Vertical;
		var ordered = dir == Horizontal ? panels.OrderBy(p => p.X).ToList() : panels.OrderBy(p => p.Y).ToList();
		var d = new OverlayDock { Id = id, Name = name, X = panels.Min(p => p.X), Y = panels.Min(p => p.Y) };
		d.Root = ordered.Count == 1 ? DockNode.Leaf(ordered[0].Id) : DockNode.Box(dir, ordered.Select(p => DockNode.Leaf(p.Id)).ToArray());
		// A column as wide as its widest panel; a row as tall as its tallest.
		d.Width = dir == Vertical ? ordered.Max(p => p.W) : ordered.Max(p => p.H) * Aspect(d.Root, baseSize);
		return d;
	}

	/// <summary>
	/// The layout of panels joined edge to edge by an older version (pairs only): splits them into rows and columns where a
	/// straight line runs between them, so they keep their arrangement as a group.
	/// </summary>
	public static DockNode Infer(IReadOnlyList<(string Id, double X, double Y, double W, double H)> rects)
	{
		if (rects.Count == 1) return DockNode.Leaf(rects[0].Id);
		foreach (var dir in new[] { Horizontal, Vertical })
		{
			var sorted = dir == Horizontal ? rects.OrderBy(r => r.X).ToList() : rects.OrderBy(r => r.Y).ToList();
			var parts = new List<List<(string Id, double X, double Y, double W, double H)>>();
			var current = new List<(string Id, double X, double Y, double W, double H)>();
			double edge = double.MinValue;
			foreach (var r in sorted)
			{
				double start = dir == Horizontal ? r.X : r.Y, end = dir == Horizontal ? r.X + r.W : r.Y + r.H;
				if (current.Count > 0 && start >= edge - 2) { parts.Add(current); current = new(); }
				current.Add(r);
				edge = Math.Max(edge, end);
			}
			parts.Add(current);
			if (parts.Count > 1) return DockNode.Box(dir, parts.Select(Infer).ToArray());
		}
		return DockNode.Box(Vertical, rects.OrderBy(r => r.Y).Select(r => DockNode.Leaf(r.Id)).ToArray());
	}

	/// <summary>Keeps every panel in one group at most, drops unknown panels and empty groups.</summary>
	public static List<OverlayDock> Clean(IEnumerable<OverlayDock> docks, ISet<string> known)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var list = new List<OverlayDock>();
		foreach (var d in docks)
		{
			foreach (var id in d.Panels().ToList()) if (!known.Contains(id) || !seen.Add(id)) Remove(d, id);
			d.Root = Tidy(d.Root);
			if (string.IsNullOrWhiteSpace(d.Id)) d.Id = Guid.NewGuid().ToString("N")[..8];
			d.Name = string.IsNullOrWhiteSpace(d.Name) ? "Group" : d.Name.Trim()[..Math.Min(40, d.Name.Trim().Length)];
			list.Add(d);
		}
		return list;
	}

	// ───────────────────────── overlay-layout.json

	private static string LayoutPath => Path.Combine(Uplink.Contracts.UserData.Folder, "overlay-layout.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

	private sealed class LayoutFile
	{
		/// <summary>Before v1.4.4: pairs of joined panels.</summary>
		public List<List<string>>? Groups { get; set; }
		public List<OverlayDock>? Docks { get; set; }
	}

	/// <summary>The saved groups, and (from older versions) joined pairs still to be turned into groups.</summary>
	public static (List<OverlayDock> Docks, List<List<string>> OldPairs) Load()
	{
		try
		{
			if (File.Exists(LayoutPath) && JsonSerializer.Deserialize<LayoutFile>(File.ReadAllText(LayoutPath), Json) is { } f)
				return (f.Docks ?? new(), f.Docks == null ? (f.Groups ?? new()).Where(g => g.Count > 1).ToList() : new());
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return (new(), new());
	}

	public static void Save(IEnumerable<OverlayDock> docks)
	{
		try { File.WriteAllText(LayoutPath, JsonSerializer.Serialize(new LayoutFile { Docks = docks.ToList() }, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
