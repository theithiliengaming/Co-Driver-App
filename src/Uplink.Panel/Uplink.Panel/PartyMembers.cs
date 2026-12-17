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

	public static bool IsParty(NavPoint point) => point.Id.StartsWith(Prefix, StringComparison.Ordinal);

	public static string UuidOf(NavPoint point) => IsParty(point) ? point.Id.Substring(Prefix.Length) : "";

	public void Observe(PositionFrame frame)
	{
		lock (_gate)
		{
			foreach (PositionUpdate member in frame.Racers)
			{
				if (!_latest.TryGetValue(member.Uuid, out PositionUpdate? had) || had.TUtcMicros < member.TUtcMicros)
				{
					_latest[member.Uuid] = member;
				}
			}
		}
	}

	public void Clear()
	{
		lock (_gate)
		{
			_latest.Clear();
		}
	}

	/// <summary>When each member was last heard of (for "last seen" in the Party window).</summary>
	public DateTime? LastHeard(string uuid)
	{
		lock (_gate)
		{
			return _latest.TryGetValue(uuid, out PositionUpdate? u) ? ProtocolTime.FromMicros(u.TUtcMicros) : null;
		}
	}

	/// <summary>Where each party member is now (fresh positions only, never yourself): to add their spot to a route.</summary>
	public IReadOnlyList<PartySpot> Spots(DateTime nowUtc, string selfUuid, PartyState? party, Func<string?, string?> classificationOf)
	{
		List<PartySpot> list = new List<PartySpot>();
		if (party == null || !party.InParty) return list;
		Dictionary<string, PartyMemberInfo> members = party.Members.ToDictionary((PartyMemberInfo m) => m.Uuid, StringComparer.OrdinalIgnoreCase);
		long fresh = ProtocolTime.ToMicros(nowUtc - TimeSpan.FromSeconds(30));
		lock (_gate)
		{
			foreach (PositionUpdate u in _latest.Values)
			{
				if (u.TUtcMicros < fresh || string.Equals(u.Uuid, selfUuid, StringComparison.OrdinalIgnoreCase) || u.Set != CoordinateSet.Local || !members.TryGetValue(u.Uuid, out PartyMemberInfo? m)) continue;
				string? container = classificationOf(u.Container) ?? u.Container;
				if (string.IsNullOrEmpty(container)) continue;
				list.Add(new PartySpot(u.Uuid, m.Name, container, u.X, u.Y, u.Z));
			}
		}
		return list.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	/// <summary>The party's members with a fresh position, as targets; never yourself, never someone who left.</summary>
	public IReadOnlyList<NavPoint> Targets(DateTime nowUtc, string selfUuid, PartyState? party, Func<string?, string?> classificationOf)
	{
		List<NavPoint> list = new List<NavPoint>();
		if (party == null || !party.InParty || party.Hidden)
		{
			return list;
		}
		Dictionary<string, PartyMemberInfo> members = party.Members.ToDictionary((PartyMemberInfo m) => m.Uuid, StringComparer.OrdinalIgnoreCase);
		long fresh = ProtocolTime.ToMicros(nowUtc - Stale);
		lock (_gate)
		{
			foreach (PositionUpdate u in _latest.Values)
			{
				if (u.TUtcMicros < fresh || string.Equals(u.Uuid, selfUuid, StringComparison.OrdinalIgnoreCase) || !members.TryGetValue(u.Uuid, out PartyMemberInfo? m) || m.Hidden)
				{
					continue;
				}
				bool local = u.Set == CoordinateSet.Local;
				list.Add(new NavPoint
				{
					Id = Prefix + u.Uuid,
					Name = m.Name,
					Comment = m.Role ?? "party",
					Kind = NavPointKind.Target,
					Frame = local ? NavFrame.Local : NavFrame.Global,
					Container = local ? (classificationOf(u.Container) ?? u.Container ?? "") : "",
					X = u.X,
					Y = u.Y,
					Z = u.Z
				});
			}
		}
		return list;
	}
}
