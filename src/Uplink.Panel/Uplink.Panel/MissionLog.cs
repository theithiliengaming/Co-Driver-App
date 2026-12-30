using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Navigation;

namespace Uplink.Panel;

/// <summary>A contract as the game last showed it while you tracked it.</summary>
public sealed record MissionSeen(string Key, string Title, string Giver, string Objective, int Done, int Total, double? EndsAtMs, DateTime SeenUtc);

/// <summary>
/// v2.1 Mission panel: the contracts you tracked this session, so you can tab between them (owner, 30 Dec 2026). The
/// game's telemetry sends only the contract you track now; the others show as they were when you last tracked them.
/// Kept on this PC, in memory only; nothing is sent anywhere.
/// </summary>
public static class MissionLog
{
	public const int Keep = 8;
	private static readonly List<MissionSeen> Seen = new();
	private static string? _picked;

	public static string? TrackedKey { get; private set; }
	public static IReadOnlyList<MissionSeen> All => Seen;
	public static event Action? Changed;

	/// <summary>The contract tracked in the latest frame (null: none).</summary>
	public static void Tracked(MissionSeen? now)
	{
		string? before = TrackedKey;
		TrackedKey = now?.Key;
		if (now == null) return;
		int i = Seen.FindIndex(m => m.Key == now.Key);
		if (i >= 0) Seen[i] = now;
		else
		{
			Seen.Insert(0, now);
			if (Seen.Count > Keep) Seen.RemoveAt(Seen.Count - 1);
		}
		// Tracking another contract in the game shows it here too.
		if (before != now.Key) _picked = null;
	}

	/// <summary>The one to show: the one you tabbed to, else the tracked one, else the last seen.</summary>
	public static MissionSeen? Shown =>
		(_picked != null ? Seen.FirstOrDefault(m => m.Key == _picked) : null)
		?? (TrackedKey != null ? Seen.FirstOrDefault(m => m.Key == TrackedKey) : null)
		?? Seen.FirstOrDefault();

	public static int IndexShown => Shown is { } s ? Seen.IndexOf(s) : -1;

	/// <summary>Tab to the next (+1) or previous (-1) contract.</summary>
	public static void Step(int by)
	{
		if (Seen.Count < 2) return;
		int i = Math.Max(0, IndexShown);
		_picked = Seen[((i + by) % Seen.Count + Seen.Count) % Seen.Count].Key;
		Changed?.Invoke();
	}

	public static void Forget()
	{
		Seen.Clear();
		_picked = null;
		TrackedKey = null;
		Changed?.Invoke();
	}
}

/// <summary>
/// Where a contract's objective is, when Uplink knows a place of that name: one of your saved points or route points
/// (longest name that appears in the objective or title; your current moon or planet first). Nav to then marks it on
/// the Game Overlay and the Nav Map. Shown only to you.
/// </summary>
public static class MissionPlaces
{
	public sealed record Match(string Name, string NavTag, string Container);

	public static Match? Find(string text, RouteStore routes, SavedPointStore points, string? here)
	{
		if (string.IsNullOrWhiteSpace(text)) return null;
		var found = new List<(Match M, int Score)>();
		void Try(string name, string tag, string container)
		{
			if (name.Length < 4 || text.IndexOf(name, StringComparison.OrdinalIgnoreCase) < 0) return;
			int score = name.Length * 4 + (here != null && string.Equals(container, here, StringComparison.OrdinalIgnoreCase) ? 2 : 0);
			found.Add((new Match(name, tag, container), score));
		}
		foreach (RouteLayer r in routes.All)
			foreach (RoutePoint p in r.Points)
				Try(p.Name, "route:" + r.Id + "/" + p.Id, r.Container);
		foreach (NavPoint p in points.All.Where(p => p.Frame == NavFrame.Local))
			Try(p.Name, "point:" + p.Id, p.Container);
		return found.OrderByDescending(f => f.Score).Select(f => f.M).FirstOrDefault();
	}
}
