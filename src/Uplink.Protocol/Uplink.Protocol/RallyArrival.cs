using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyArrival : IEquatable<RallyArrival>
{
	[CompilerGenerated]
	private readonly string Id__BackingField;

	[CompilerGenerated]
	private readonly string RaceId__BackingField;

	[CompilerGenerated]
	private readonly string PlaceId__BackingField;

	[CompilerGenerated]
	private readonly int Session__BackingField;

	[CompilerGenerated]
	private readonly long TUtcMicros__BackingField;

	private readonly IReadOnlyList<double>? _p;

	[CompilerGenerated]
	private readonly double? SpeedMps__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyArrival);
		}
	}

	public required string Id
	{
		[CompilerGenerated]
		get
		{
			return Id__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Id__BackingField = value;
		}
	}

	public required string RaceId
	{
		[CompilerGenerated]
		get
		{
			return RaceId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RaceId__BackingField = value;
		}
	}

	public required string PlaceId
	{
		[CompilerGenerated]
		get
		{
			return PlaceId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PlaceId__BackingField = value;
		}
	}

	public int Session
	{
		[CompilerGenerated]
		get
		{
			return Session__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Session__BackingField = value;
		}
	}

	public long TUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return TUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TUtcMicros__BackingField = value;
		}
	}

	public IReadOnlyList<double> P
	{
		get
		{
			return _p ?? Array.Empty<double>();
		}
		init
		{
			_p = value;
		}
	}

	public double? SpeedMps
	{
		[CompilerGenerated]
		get
		{
			return SpeedMps__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SpeedMps__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyArrival");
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
		builder.Append("Id = ");
		builder.Append((object?)Id);
		builder.Append(", RaceId = ");
		builder.Append((object?)RaceId);
		builder.Append(", PlaceId = ");
		builder.Append((object?)PlaceId);
		builder.Append(", Session = ");
		builder.Append(Session.ToString());
		builder.Append(", TUtcMicros = ");
		builder.Append(TUtcMicros.ToString());
		builder.Append(", P = ");
		builder.Append(P);
		builder.Append(", SpeedMps = ");
		builder.Append(SpeedMps.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyArrival? left, RallyArrival? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyArrival? left, RallyArrival? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RaceId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PlaceId__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Session__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TUtcMicros__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(_p)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(SpeedMps__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyArrival);
	}

	[CompilerGenerated]
	public bool Equals(RallyArrival? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<string>.Default.Equals(RaceId__BackingField, other.RaceId__BackingField) && EqualityComparer<string>.Default.Equals(PlaceId__BackingField, other.PlaceId__BackingField) && EqualityComparer<int>.Default.Equals(Session__BackingField, other.Session__BackingField) && EqualityComparer<long>.Default.Equals(TUtcMicros__BackingField, other.TUtcMicros__BackingField) && EqualityComparer<IReadOnlyList<double>>.Default.Equals(_p, other._p))
			{
				return EqualityComparer<double?>.Default.Equals(SpeedMps__BackingField, other.SpeedMps__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyArrival(RallyArrival original)
	{
		Id__BackingField = original.Id__BackingField;
		RaceId__BackingField = original.RaceId__BackingField;
		PlaceId__BackingField = original.PlaceId__BackingField;
		Session__BackingField = original.Session__BackingField;
		TUtcMicros__BackingField = original.TUtcMicros__BackingField;
		_p = original._p;
		SpeedMps__BackingField = original.SpeedMps__BackingField;
	}

	public RallyArrival()
	{
	}
}
