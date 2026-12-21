using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// The v2.0 left-menu icons (owner's mockups, Dec 2026): solid shapes on a 24 × 24 grid, drawn here so they need no image
/// files and take the menu's colors (muted, orange when the page is open). Some have a line part (the pulse, the headset band).
/// </summary>
public static class RailIcons
{
	/// <summary>One part of an icon: its path, and whether it's filled (else drawn as a 1.8 px line).</summary>
	public readonly record struct Part(string Data, bool Fill);

	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
	private static string N(double v) => Math.Round(v, 2).ToString(Inv);

	private static string Circle(double cx, double cy, double r) => $"M{N(cx - r)},{N(cy)} A{N(r)},{N(r)} 0 1 0 {N(cx + r)},{N(cy)} A{N(r)},{N(r)} 0 1 0 {N(cx - r)},{N(cy)} Z ";

	private static string Rect(double x, double y, double w, double h, double r = 0)
	{
		if (r <= 0) return $"M{N(x)},{N(y)} H{N(x + w)} V{N(y + h)} H{N(x)} Z ";
		return $"M{N(x + r)},{N(y)} H{N(x + w - r)} A{N(r)},{N(r)} 0 0 1 {N(x + w)},{N(y + r)} V{N(y + h - r)} A{N(r)},{N(r)} 0 0 1 {N(x + w - r)},{N(y + h)} H{N(x + r)} A{N(r)},{N(r)} 0 0 1 {N(x)},{N(y + h - r)} V{N(y + r)} A{N(r)},{N(r)} 0 0 1 {N(x + r)},{N(y)} Z ";
	}

	/// <summary>A cog: <paramref name="teeth"/> teeth around a ring, with a hole.</summary>
	private static string Cog(double cx, double cy, double outer, double inner, double hole, int teeth)
	{
		var sb = new StringBuilder();
		int steps = teeth * 4;
		for (int i = 0; i < steps; i++)
		{
			double a = (i + 0.5) * Math.PI * 2 / steps;
			double r = (i % 4) is 0 or 1 ? outer : inner;
			double x = cx + r * Math.Cos(a), y = cy + r * Math.Sin(a);
			sb.Append(i == 0 ? "M" : "L").Append(N(x)).Append(',').Append(N(y)).Append(' ');
		}
		sb.Append("Z ");
		sb.Append(Circle(cx, cy, hole));
		return sb.ToString();
	}

	private static string Checker()
	{
		var sb = new StringBuilder();
		const double x0 = 3, y0 = 3, cell = 4.5;
		for (int r = 0; r < 4; r++)
			for (int c = 0; c < 4; c++)
				if ((r + c) % 2 == 0) sb.Append(Rect(x0 + c * cell, y0 + r * cell, cell, cell));
		return sb.ToString();
	}

	private static string Chip()
	{
		var sb = new StringBuilder(Rect(6, 6, 12, 12, 1.5) + Rect(9, 9, 6, 6, 0.8));
		foreach (double p in new[] { 7.6, 11.2, 14.8 })
		{
			sb.Append(Rect(p - 0.8, 2.5, 1.6, 3)).Append(Rect(p - 0.8, 18.5, 1.6, 3));
			sb.Append(Rect(2.5, p - 0.8, 3, 1.6)).Append(Rect(18.5, p - 0.8, 3, 1.6));
		}
		return sb.ToString();
	}

	public static readonly IReadOnlyDictionary<string, Part[]> All = new Dictionary<string, Part[]>
	{
		["home"] = new[] { new Part("M12,2.6 L22,11.2 H19 V21 H14.4 V14.8 H9.6 V21 H5 V11.2 H2 Z", true) },
		["telemetry"] = new[] { new Part("F0 " + Chip(), true) },
		["race"] = new[] { new Part(Rect(3, 3, 18, 18, 0.5), false), new Part(Checker(), true) },
		["teams"] = new[]
		{
			new Part(Circle(9, 7.6, 3.4) + "M2.6,20.5 C2.6,15.4 5.4,12.8 9,12.8 C12.6,12.8 15.4,15.4 15.4,20.5 Z", true),
			new Part(Circle(16.8, 6.8, 2.7) + "M14.2,12.2 C15,11.8 15.9,11.6 16.8,11.6 C19.8,11.6 21.6,13.6 21.6,18 H16.6 C16.4,15.6 15.6,13.6 14.2,12.2 Z", true)
		},
		["hud"] = new[] { new Part(Rect(3, 3, 8, 18, 2) + Rect(13, 3, 8, 8, 2) + Rect(13, 13, 8, 8, 2), true) },
		["maps"] = new[] { new Part("M2.5,6.2 L8.4,4 V19.6 L2.5,21.8 Z M9.8,4 L14.2,6.2 V21.8 L9.8,19.6 Z M15.6,6.2 L21.5,4 V19.6 L15.6,21.8 Z", true) },
		["tracks"] = new[]
		{
			new Part(Rect(2.8, 2.8, 18.4, 18.4, 3.2), false),
			new Part("M7.5,8 H16.5 A4,4 0 0 1 16.5,16 H7.5 A4,4 0 0 1 7.5,8 Z", false),
			new Part(Rect(13.4, 6.4, 3.6, 3.2, 0.8), true)
		},
		["routes"] = new[] { new Part("F0 M12,2 C8,2 5,5 5,9 C5,14.2 12,22 12,22 C12,22 19,14.2 19,9 C19,5 16,2 12,2 Z " + Circle(12, 9, 2.7), true) },
		["activity"] = new[] { new Part("M2.5,12.5 H6.5 L9,6 L13,19 L15.6,10.5 L17.2,12.5 H21.5", false) },
		["racecontrol"] = new[]
		{
			new Part("M4,14 V11.5 A8,8 0 0 1 20,11.5 V14", false),
			new Part(Rect(2.6, 12.4, 4.2, 7.4, 1.4) + Rect(17.2, 12.4, 4.2, 7.4, 1.4), true),
			new Part("M8.4,16.4 H10 L11,14 L12.8,19 L14,16.4 H15.6", false)
		},
		["plugins"] = new[]
		{
			new Part("F0 " + Circle(12, 12, 10.2) + Circle(12, 12, 8.4), true),
			new Part(Rect(9.2, 5.8, 1.7, 3.6, 0.5) + Rect(13.1, 5.8, 1.7, 3.6, 0.5) + "M7.6,9.6 H16.4 V12.6 C16.4,15 14.4,16.8 12,16.8 C9.6,16.8 7.6,15 7.6,12.6 Z" + Rect(11.15, 16.5, 1.7, 3.6), true)
		},
		["account"] = new[] { new Part(Circle(12, 7.6, 4.4) + "M3.6,21.4 C3.6,16.4 7.4,13.6 12,13.6 C16.6,13.6 20.4,16.4 20.4,21.4 Z", true) },
		["settings"] = new[] { new Part("F0 " + Cog(9.6, 14, 7.4, 5.6, 2.4, 8) + Cog(17.6, 6.6, 4.6, 3.4, 1.4, 6), true) }
	};

	/// <summary>
	/// The icon for a menu item at <paramref name="size"/> px in <paramref name="brush"/>: the owner's artwork (Brand/icon-*.png,
	/// cut from the v2.0 icon sheets as masks so any color can fill them), else the drawn shape.
	/// </summary>
	public static Control Make(string id, IBrush brush, double size = 24.0)
	{
		if (AppShell.Brand("icon-" + id) is { } art)
			return new Border
			{
				Width = size, Height = size, Background = brush, HorizontalAlignment = HorizontalAlignment.Center,
				OpacityMask = new ImageBrush(art) { Stretch = Stretch.Uniform }
			};
		Canvas canvas = new Canvas { Width = 24, Height = 24 };
		if (All.TryGetValue(id, out Part[]? parts))
			foreach (Part p in parts)
				canvas.Children.Add(p.Fill
					? new Path { Data = Geometry.Parse(p.Data), Fill = brush }
					: new Path { Data = Geometry.Parse(p.Data), Stroke = brush, StrokeThickness = 1.8, StrokeLineCap = PenLineCap.Round, StrokeJoin = PenLineJoin.Round });
		return new Viewbox { Width = size, Height = size, Child = canvas, HorizontalAlignment = HorizontalAlignment.Center };
	}

	/// <summary>Recolors an icon made by <see cref="Make"/>.</summary>
	public static void Paint(Control icon, IBrush brush)
	{
		if (icon is Border { OpacityMask: not null } art) { art.Background = brush; return; }
		if (icon is not Viewbox { Child: Canvas c }) return;
		foreach (Path p in c.Children.OfType<Path>())
		{
			if (p.Fill != null) p.Fill = brush;
			if (p.Stroke != null) p.Stroke = brush;
		}
	}
}
