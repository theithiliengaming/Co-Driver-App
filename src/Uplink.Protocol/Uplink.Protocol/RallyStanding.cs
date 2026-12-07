using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyStanding : IEquatable<RallyStanding>
{
	[CompilerGenerated]
	private readonly string RaceId__BackingField;

	[CompilerGenerated]
	private readonly long TUtcMicros__BackingField;

	private readonly IReadOnlyList<TeamStanding>? _teams;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyStanding);
		}
	}

	public string RaceId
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

	public IReadOnlyList<TeamStanding> Teams
	{
		get
		{
			return _teams ?? Array.Empty<TeamStanding>();
		}
		init
		{
			_teams = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyStanding");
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
		builder.Append(", TUtcMicros = ");
		builder.Append(TUtcMicros.ToString());
		builder.Append(", Teams = ");
		builder.Append(Teams);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyStanding? left, RallyStanding? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyStanding? left, RallyStanding? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RaceId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TUtcMicros__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<TeamStanding>>.Default.GetHashCode(_teams);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyStanding);
	}

	[CompilerGenerated]
	public bool Equals(RallyStanding? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RaceId__BackingField, other.RaceId__BackingField) && EqualityComparer<long>.Default.Equals(TUtcMicros__BackingField, other.TUtcMicros__BackingField))
			{
				return EqualityComparer<IReadOnlyList<TeamStanding>>.Default.Equals(_teams, other._teams);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RallyStanding(RallyStanding original)
	{
		RaceId__BackingField = original.RaceId__BackingField;
		TUtcMicros__BackingField = original.TUtcMicros__BackingField;
		_teams = original._teams;
	}

	public RallyStanding()
	{
		RaceId__BackingField = "";
	}
}
