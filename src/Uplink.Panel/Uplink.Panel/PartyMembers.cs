using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Navigation;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>How a party member is drawn on this screen: their colour (yours for them, else theirs), role and name.</summary>
/// <summary>A party member's position now, on a planet or moon (local kilometres, like route points).</summary>
public sealed record PartySpot(string Uuid, string Name, string Container, double X, double Y, double Z);

public sealed record PartyLook(string Uuid, string Name, string Colour, string? Role, bool IsHost);

/// <summary>
/// The rest of the party, from the Core's frames (racer/&lt;uuid&gt;/party/pos): the latest position of each member,
/// turned into navigation targets ("party:&lt;uuid&gt;") so they get distances, headings, overlay markers and edge arrows.
/// </summary>
public sealed class PartyMembers
{
	public static readonly TimeSpan Stale = TimeSpan.FromSeconds(6);

	public const string Prefix = "party:";

	private readonly object _gate = new object();

	private readonly Dictionary<string, PositionUpdate> _latest = new Dictionary<string, PositionUpdate>(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// When each member's latest position arrived, on this app's clock. Freshness is judged by this, not by the time
	/// stamped on their PC: a member whose Windows clock is a few seconds off would otherwise vanish for everyone else.
	/// </summary>
	private readonly Dictionary<string, DateTime> _heard = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	public static bool IsParty(NavPoint point) => point.Id.StartsWith(Prefix, StringComparison.Ordinal);

	public static string UuidOf(NavPoint point) => IsParty(point) ? point.Id.Substring(Prefix.Length) : "";

	/// <param name="receivedUtc">When the frame arrived, on the same clock later passed to <see cref="Targets"/> and <see cref="Spots"/>.</param>
	public void Observe(PositionFrame frame, DateTime receivedUtc)
	{
		lock (_gate)
		{
			foreach (PositionUpdate member in frame.Racers)
			{
				// Newer from the same sender (their own clock, so their stamps compare with each other).
				if (!_latest.TryGetValue(member.Uuid, out PositionUpdate? had) || had.TUtcMicros < member.TUtcMicros)
				{
					_latest[member.Uuid] = member;
					_heard[member.Uuid] = receivedUtc;
				}
			}
		}
	}

	private bool Fresh(PositionUpdate u, DateTime nowUtc, TimeSpan within) =>
		_heard.TryGetValue(u.Uuid, out DateTime heard) && nowUtc - heard <= within;

	public void Clear()
	{
		lock (_gate)
		{
			_latest.Clear();
			_heard.Clear();
		}
	}

	/// <summary>When each member was last heard of (for "last seen" in the Party window).</summary>
	public DateTime? LastHeard(string uuid)
	{
		lock (_gate)
		{
			return _heard.TryGetValue(uuid, out DateTime heard) ? heard : null;
		}
	}

	/// <summary>Where each party member is now (fresh positions only, never yourself): to add their spot to a route.</summary>
	public IReadOnlyList<PartySpot> Spots(DateTime nowUtc, string selfUuid, PartyState? party, Func<string?, string?> classificationOf)
	{
		List<PartySpot> list = new List<PartySpot>();
		if (party == null || !party.InParty) return list;
		Dictionary<string, PartyMemberInfo> members = party.Members.ToDictionary((PartyMemberInfo m) => m.Uuid, StringComparer.OrdinalIgnoreCase);
		lock (_gate)
		{
			foreach (PositionUpdate u in _latest.Values)
			{
				if (!Fresh(u, nowUtc, TimeSpan.FromSeconds(30)) || string.Equals(u.Uuid, selfUuid, StringComparison.OrdinalIgnoreCase) || u.Set != CoordinateSet.Local || !members.TryGetValue(u.Uuid, out PartyMemberInfo? m)) continue;
				string? container = classificationOf(u.Container) ?? u.Container;
				if (string.IsNullOrEmpty(container)) continue;
				list.Add(new PartySpot(u.Uuid, m.Name, container, u.X, u.Y, u.Z));
			}
		}
		return list.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	/// <summary>The party's members with a fresh position, as targets; never yourself, never someone who left.</summary>
	/// <param name="liftM">Draw markers this many metres higher (minus: lower) than the positions say (on a moon or planet).</param>
	/// <param name="team">Your teammates in a team event: shown too, even when not in your party.</param>
	public IReadOnlyList<NavPoint> Targets(DateTime nowUtc, string selfUuid, PartyState? party, Func<string?, string?> classificationOf, double liftM = 0, IReadOnlyList<TeamSeat>? team = null)
	{
		List<NavPoint> list = new List<NavPoint>();
		Dictionary<string, PartyMemberInfo> members = new Dictionary<string, PartyMemberInfo>(StringComparer.OrdinalIgnoreCase);
		if (party is { InParty: true, Hidden: false })
			foreach (PartyMemberInfo pm in party.Members) members[pm.Uuid] = pm;
		if (team != null)
			foreach (TeamSeat seat in team)
				if (!members.ContainsKey(seat.Uuid)) members[seat.Uuid] = new PartyMemberInfo { Uuid = seat.Uuid, Name = seat.Name, Role = seat.Role.Length > 0 ? seat.Role : "team" };
		if (members.Count == 0)
		{
			return list;
		}
		lock (_gate)
		{
			foreach (PositionUpdate u in _latest.Values)
			{
				if (!Fresh(u, nowUtc, Stale) || string.Equals(u.Uuid, selfUuid, StringComparison.OrdinalIgnoreCase) || !members.TryGetValue(u.Uuid, out PartyMemberInfo? m) || m.Hidden)
				{
					continue;
				}
				bool local = u.Set == CoordinateSet.Local;
				double k = 1.0;
				if (local && liftM != 0)
				{
					double r = Math.Sqrt(u.X * u.X + u.Y * u.Y + u.Z * u.Z);
					if (r > 1) k = (r + liftM / 1000.0) / r;
				}
				list.Add(new NavPoint
				{
					Id = Prefix + u.Uuid,
					Name = m.Name,
					Comment = m.Role ?? "party",
					Kind = NavPointKind.Target,
					Frame = local ? NavFrame.Local : NavFrame.Global,
					Container = local ? (classificationOf(u.Container) ?? u.Container ?? "") : "",
					X = u.X * k,
					Y = u.Y * k,
					Z = u.Z * k
				});
			}
		}
		return list;
	}
}
