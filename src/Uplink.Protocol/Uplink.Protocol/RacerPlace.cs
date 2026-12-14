using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

namespace Uplink.Protocol;

/// <summary>
/// One racer's place in the field, sent by the Core to that racer about once a second while an event is live
/// (topic <see cref="Topics.Place"/>). Real time, not held back by the broadcast delay: it only tells the racer
/// about themselves and the one driver they are measured against.
/// </summary>
public sealed class RacerPlace
{
	public string EventId { get; set; } = "";

	public string EventName { get; set; } = "";

	/// <summary>"Staggered" or "PointToPoint".</summary>
	public string Type { get; set; } = "";

	/// <summary>The racer's state: Entered, Ready, Racing, Finished, DidNotFinish, …</summary>
	public string State { get; set; } = "";

	/// <summary>Place in the field; null before the start, before the first checkpoint (staggered) and when out.</summary>
	public int? Position { get; set; }

	/// <summary>Drivers in the field (withdrawn drivers and non-starters left out).</summary>
	public int Field { get; set; }

	/// <summary>Staggered, on the stage: the place is by time at the racer's latest checkpoint, so it can still change.</summary>
	public bool Estimated { get; set; }

	/// <summary>Checkpoints passed.</summary>
	public int AtCheckpoint { get; set; }

	public int Checkpoints { get; set; }

	/// <summary>Time behind: staggered on the stage, the fastest at the same checkpoint; finished, the leader. 0 = fastest.</summary>
	public long? GapMs { get; set; }

	/// <summary>Point-to-point on the stage: km behind the car one place up (positive), or ahead of P2 when leading (negative).</summary>
	public double? GapKm { get; set; }

	/// <summary>Who the gap is measured to (null when that is the racer themselves).</summary>
	public string? RefName { get; set; }

	public int? RefPosition { get; set; }

	public double? RemainingKm { get; set; }

	public int StartOrder { get; set; }

	public double? StartsInSeconds { get; set; }

	public long SentUtcMicros { get; set; }

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

	public byte[] ToBytes() => JsonSerializer.SerializeToUtf8Bytes(this, Json);

	public static RacerPlace? FromBytes(ReadOnlySpan<byte> bytes)
	{
		if (bytes.Length == 0) return null;
		try { return JsonSerializer.Deserialize<RacerPlace>(bytes, Json); }
		catch (JsonException) { return null; }
	}
}

/// <summary>One driver as the Core sees them this second, for <see cref="PlaceBoard"/>.</summary>
public sealed record PlaceRow(
	string Key,
	string Name,
	string State,
	int? Position,
	int StartOrder,
	double? StartsInSeconds,
	IReadOnlyList<long> SplitsMs,
	int Checkpoints,
	double? RemainingKm,
	long? GapToLeaderMs);

/// <summary>Works out every driver's <see cref="RacerPlace"/> from the standings the Core builds each second.</summary>
public static class PlaceBoard
{
	private static bool InField(PlaceRow r) => r.State is not ("Withdrawn" or "DidNotStart");

	/// <summary>
	/// Rows: the standings (positions already filled in for finished drivers and, point-to-point, drivers on the stage).
	/// Returns one place per row, keyed by <see cref="PlaceRow.Key"/>.
	/// </summary>
	public static Dictionary<string, RacerPlace> Build(string eventId, string eventName, string type, IReadOnlyList<PlaceRow> rows, long sentUtcMicros)
	{
		bool p2p = type == "PointToPoint";
		int field = rows.Count(InField);
		var byPosition = rows.Where(r => r.Position != null).GroupBy(r => r.Position!.Value).ToDictionary(g => g.Key, g => g.First());
		var places = new Dictionary<string, RacerPlace>(StringComparer.Ordinal);
		foreach (PlaceRow r in rows)
		{
			var place = new RacerPlace
			{
				EventId = eventId,
				EventName = eventName,
				Type = type,
				State = r.State,
				Field = field,
				AtCheckpoint = r.SplitsMs.Count,
				Checkpoints = r.Checkpoints,
				RemainingKm = r.RemainingKm,
				StartOrder = r.StartOrder,
				StartsInSeconds = r.StartsInSeconds,
				SentUtcMicros = sentUtcMicros
			};
			if (r.State == "Finished" && r.Position is int fp)
			{
				place.Position = fp;
				place.GapMs = r.GapToLeaderMs ?? 0;
				if (fp > 1 && byPosition.TryGetValue(1, out var leader))
				{
					place.RefName = leader.Name;
					place.RefPosition = 1;
				}
			}
			else if (r.State == "Racing" && p2p && r.Position is int pp)
			{
				place.Position = pp;
				if (pp > 1 && byPosition.TryGetValue(pp - 1, out var ahead))
				{
					double aheadLeft = ahead.State == "Finished" ? 0 : ahead.RemainingKm ?? double.NaN;
					if (r.RemainingKm is double mine && !double.IsNaN(aheadLeft)) place.GapKm = Math.Round(Math.Max(0, mine - aheadLeft), 3);
					place.RefName = ahead.Name;
					place.RefPosition = pp - 1;
				}
				else if (pp == 1 && byPosition.TryGetValue(2, out var behind) && behind.State == "Racing")
				{
					if (r.RemainingKm is double mine && behind.RemainingKm is double theirs) place.GapKm = Math.Round(Math.Min(0, mine - theirs), 3);
					place.RefName = behind.Name;
					place.RefPosition = 2;
				}
			}
			else if (r.State == "Racing" && !p2p && r.SplitsMs.Count > 0)
			{
				// Staggered: drivers start apart, so compare times at the same checkpoint.
				int k = r.SplitsMs.Count - 1;
				long mine = r.SplitsMs[k];
				var there = rows.Where(o => InField(o) && o.SplitsMs.Count > k).ToList();
				place.Position = 1 + there.Count(o => o.SplitsMs[k] < mine);
				place.Estimated = true;
				PlaceRow fastest = there.OrderBy(o => o.SplitsMs[k]).ThenBy(o => o.StartOrder).First();
				place.GapMs = mine - fastest.SplitsMs[k];
				if (fastest.Key != r.Key && place.GapMs > 0) place.RefName = fastest.Name;
			}
			places[r.Key] = place;
		}
		return places;
	}
}

/// <summary>What the place section of the route bar shows.</summary>
/// <param name="Big">"P2", or "—" with no place yet.</param>
/// <param name="Of">"/ 9".</param>
/// <param name="Gap">"+3.8 s", "−0.4 km", or "".</param>
/// <param name="Tone">0 plain, 1 behind (orange), 2 leading / fastest (green).</param>
/// <param name="Detail">"at CP 4 · fastest: Nova", "to P2 · 4.1 km to go", ….</param>
public sealed record PlaceView(string Big, string Of, string Gap, int Tone, string Detail);

public static class PlaceText
{
	private static readonly CultureInfo C = CultureInfo.InvariantCulture;

	public static PlaceView Describe(RacerPlace p)
	{
		string big = p.Position is int n ? "P" + n.ToString(C) : "—";
		string of = p.Field > 0 ? "/ " + p.Field.ToString(C) : "";
		string gap = "";
		int tone = 0;
		if (p.GapMs is long ms)
		{
			gap = "+" + Seconds(ms);
			tone = ms <= 0 ? 2 : 1;
		}
		else if (p.GapKm is double km)
		{
			gap = (km > 0 ? "−" : "+") + Km(Math.Abs(km));
			tone = km > 0 ? 1 : 2;
		}
		string toGo = p.RemainingKm is double rem && rem > 0 ? Km(rem) + " to go" : "";
		string detail;
		switch (p.State)
		{
			case "Entered":
			case "Ready":
				detail = "start #" + p.StartOrder.ToString(C) + (p.StartsInSeconds is double s && s > 0 ? " · in " + Clock(s) : "");
				break;
			case "Finished":
				detail = p.Position == 1 ? "finished · fastest" : p.RefName != null ? "finished · leader: " + p.RefName : "finished";
				break;
			case "Racing" when p.Type == "PointToPoint":
				detail = Join(p.RefPosition is int rp ? (p.Position == 1 ? "over P" : "to P") + rp.ToString(C) : p.Position == 1 ? "leading" : "", toGo);
				break;
			case "Racing":
				detail = p.AtCheckpoint == 0 ? "on stage · first checkpoint ahead"
					: "at CP " + p.AtCheckpoint.ToString(C) + (p.RefName != null ? " · fastest: " + p.RefName : " · fastest so far");
				break;
			case "DidNotFinish":
				detail = "did not finish";
				break;
			default:
				detail = p.State.ToLowerInvariant();
				break;
		}
		return new PlaceView(big, of, gap, tone, detail);
	}

	private static string Join(string a, string b) => a.Length == 0 ? b : b.Length == 0 ? a : a + " · " + b;

	private static string Seconds(long ms)
	{
		double s = Math.Max(0, ms) / 1000.0;
		if (s < 60) return s.ToString("0.0", C) + " s";
		int m = (int)(s / 60);
		return m.ToString(C) + ":" + (s - m * 60).ToString("00.0", C);
	}

	private static string Km(double km) => km < 0.1 ? Math.Round(km * 1000).ToString("0", C) + " m" : km.ToString("0.0", C) + " km";

	private static string Clock(double seconds)
	{
		int t = (int)Math.Ceiling(seconds);
		return (t / 60).ToString(C) + ":" + (t % 60).ToString("00", C);
	}
}
