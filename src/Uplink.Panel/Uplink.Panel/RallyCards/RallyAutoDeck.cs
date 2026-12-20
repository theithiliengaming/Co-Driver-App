using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Navigation.Terrain;

namespace Uplink.Panel.RallyCards;

/// <summary>
/// Rally Cards ▸ Auto Generate (v1.4.2): a roadbook deck made from a recorded route - one Dakar-style card per point,
/// with its box number, total and partial distance, the heading on to the next point (CAP), a tulip for the turn (from
/// the point's own icon, or worked out from how much the route bends there) and its note. A starting point to edit,
/// not a finished roadbook.
/// </summary>
public static class RallyAutoDeck
{
	public static RallyDeck FromRoute(RouteLayer route)
	{
		var deck = new RallyDeck { Name = RouteLayer.Trimmed(route.Name + " - roadbook"), For = route.Name };
		var pts = route.Points.Where(p => p.Shown).ToList();
		double total = 0;
		for (int i = 0; i < pts.Count && deck.Cards.Count < RallyDeckStore.MaxCards; i++)
		{
			RoutePoint p = pts[i];
			double partial = i == 0 ? 0 : Vec.Distance(At(pts[i - 1]), At(p));
			total += partial;
			double? cap = i + 1 < pts.Count ? Bearing(p, pts[i + 1]) : i > 0 ? Bearing(pts[i - 1], p) : null;
			double? turn = i > 0 && i + 1 < pts.Count ? Turn(Bearing(pts[i - 1], p), Bearing(p, pts[i + 1])) : null;
			string icon = Tulip(p.Icon, turn, i == 0, i == pts.Count - 1);
			string note = p.Note.Length > 0 ? p.Note : p.Name;
			deck.Cards.Add(Card(i + 1, total, partial, cap, icon, note, Danger(p.Icon)));
		}
		if (deck.Cards.Count == 0) deck.Cards.Add(new RallyCard());
		return deck;
	}

	private static Vec3 At(RoutePoint p) => new Vec3(p.X, p.Y, p.Z);

	/// <summary>Compass bearing (degrees, 0 = north) from one point to the next, on the body's surface.</summary>
	public static double Bearing(RoutePoint from, RoutePoint to)
	{
		var (e, n, _) = GroundFrame.At(At(from)).Local(At(to));
		return (Math.Atan2(e, n) * 180 / Math.PI + 360) % 360;
	}

	/// <summary>How much the route turns at a point: −180…180, right positive.</summary>
	public static double Turn(double inDeg, double outDeg) => ((outDeg - inDeg) % 360 + 540) % 360 - 180;

	/// <summary>The tulip: the point's own icon when it says what to do, otherwise from how much the route bends.</summary>
	public static string Tulip(string routeIcon, double? turn, bool first, bool last)
	{
		if (last) return "finish";
		string? own = routeIcon switch
		{
			"left" => "left-medium",
			"right" => "right-medium",
			"crest" => "crest",
			"jump" => "jump",
			"canyon" => "dip",
			"caution-1" => "caution",
			"caution-2" or "caution-3" => "double-caution",
			"checkpoint" => "checkpoint",
			"finish" => "finish",
			"bridge" => "bridge",
			"cave" => "cave",
			_ => null
		};
		if (own != null) return own;
		if (first || turn is not double t) return "straight";
		double a = Math.Abs(t);
		string side = t < 0 ? "left" : "right";
		return a < 12 ? "straight" : a < 35 ? side + "-easy" : a < 80 ? side + "-medium" : a < 135 ? side + "-hard" : side + "-hairpin";
	}

	private static bool Danger(string routeIcon) => routeIcon is "caution-2" or "caution-3" or "canyon" or "crest" or "jump";

	public static RallyCard Card(int box, double totalKm, double partialKm, double? capDeg, string icon, string note, bool danger)
	{
		var card = new RallyCard();
		card.Items.Add(new CardItem { Kind = CardItem.Pen, Color = "#111111", Width = 6, Points = { 30, 230, 970, 230 } });
		card.Items.Add(new CardItem { Kind = CardItem.Pen, Color = "#111111", Width = 6, Points = { 300, 30, 300, 230 } });
		card.Items.Add(new CardItem { Kind = CardItem.Pen, Color = "#111111", Width = 6, Points = { 680, 30, 680, 230 } });
		card.Items.Add(new CardItem { Kind = CardItem.Text, X = 50, Y = 50, W = 230, Words = box.ToString(CultureInfo.InvariantCulture), Size = "XL", Color = "#111111" });
		card.Items.Add(new CardItem { Kind = CardItem.Text, X = 320, Y = 50, W = 350, Words = totalKm.ToString("0.00", CultureInfo.InvariantCulture), Size = "L", Color = "#111111" });
		card.Items.Add(new CardItem { Kind = CardItem.Text, X = 320, Y = 150, W = 350, Words = "+" + partialKm.ToString("0.00", CultureInfo.InvariantCulture), Size = "S", Bold = false, Color = "#444444" });
		card.Items.Add(new CardItem { Kind = CardItem.Text, X = 700, Y = 70, W = 270, Words = capDeg is double c ? "CAP " + Math.Round(c).ToString("000", CultureInfo.InvariantCulture) + "°" : "", Size = "M", Color = "#1B5FA8" });
		card.Items.Add(new CardItem { Kind = CardItem.Icon, X = 290, Y = 270, W = 420, IconId = icon, Color = "#111111" });
		if (note.Length > 0)
		{
			card.Items.Add(new CardItem { Kind = CardItem.Marker, Color = "#FFD166", Width = 40, Points = { 60, 790, 940, 790 } });
			card.Items.Add(new CardItem { Kind = CardItem.Text, X = 60, Y = 740, W = 880, Words = note.Length > RallyDeckStore.MaxWords ? note[..RallyDeckStore.MaxWords] : note, Size = "M", Color = danger ? "#D62828" : "#111111" });
		}
		return card;
	}
}
