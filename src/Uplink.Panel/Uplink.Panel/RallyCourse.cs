using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Panel;

public sealed class RallyCourse(string RaceId, int Session, DateTime StartsUtc, string Container, IReadOnlyList<GateGeometry> Gates) : IEquatable<RallyCourse>
{
	[CompilerGenerated]
	private readonly string RaceId__BackingField = RaceId;

	[CompilerGenerated]
	private readonly int Session__BackingField = Session;

	[CompilerGenerated]
	private readonly DateTime StartsUtc__BackingField = StartsUtc;

	[CompilerGenerated]
	private readonly string Container__BackingField = Container;

	[CompilerGenerated]
	private readonly IReadOnlyList<GateGeometry> Gates__BackingField = Gates;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyCourse);
		}
	}

	public string RaceId
	{
		[CompilerGenerated]
		get
		{
			return RaceId__BackingField;
		}
	}

	public int Session
	{
		[CompilerGenerated]
		get
		{
			return Session__BackingField;
		}
	}

	public DateTime StartsUtc
	{
		[CompilerGenerated]
		get
		{
			return StartsUtc__BackingField;
		}
	}

	public string Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
	}

	public IReadOnlyList<GateGeometry> Gates
	{
		[CompilerGenerated]
		get
		{
			return Gates__BackingField;
		}
	}

	internal string Key => $"{RaceId}|{Session}|{StartsUtc.Ticks}|{Container}|{string.Join(',', Gates.Select((GateGeometry g) => g.Id))}";

	public static RallyCourse? For(RaceState? race, RallyBrief? brief, bool ready, MapDefinition? map)
	{
		if ((object)race == null || !race.ReadyAnyTime || (object)brief == null || !ready || (object)map == null)
		{
			return null;
		}
		RacePhase phase = race.Phase;
		if ((uint)(phase - 3) > 1u)
		{
			return null;
		}
		if (!(race.MapId != map.Id))
		{
			long? startsAtUtcMicros = race.StartsAtUtcMicros;
			if (startsAtUtcMicros.HasValue)
			{
				long valueOrDefault = startsAtUtcMicros.GetValueOrDefault();
				List<GateGeometry> list = map.Points.Where((MapPoint p) => !MapPoints.IsHidden(p)).Select(GateGeometry.From).OfType<GateGeometry>()
					.ToList();
				if (list.Count == 0)
				{
					return null;
				}
				return new RallyCourse(brief.RaceId, race.Round.GetValueOrDefault(), ProtocolTime.FromMicros(valueOrDefault), map.Frame.Container, list);
			}
		}
		return null;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyCourse");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("RaceId = ");
		builder.Append((object?)RaceId);
		builder.Append(", Session = ");
		builder.Append(Session.ToString());
		builder.Append(", StartsUtc = ");
		builder.Append(StartsUtc.ToString());
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", Gates = ");
		builder.Append(Gates);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyCourse? left, RallyCourse? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyCourse? left, RallyCourse? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RaceId__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Session__BackingField)) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(StartsUtc__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<GateGeometry>>.Default.GetHashCode(Gates__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyCourse);
	}

	[CompilerGenerated]
	public bool Equals(RallyCourse? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RaceId__BackingField, other.RaceId__BackingField) && EqualityComparer<int>.Default.Equals(Session__BackingField, other.Session__BackingField) && EqualityComparer<DateTime>.Default.Equals(StartsUtc__BackingField, other.StartsUtc__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField))
			{
				return EqualityComparer<IReadOnlyList<GateGeometry>>.Default.Equals(Gates__BackingField, other.Gates__BackingField);
			}
			return false;
		}
		return true;
	}
}
