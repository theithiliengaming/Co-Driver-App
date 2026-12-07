using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class NearObject : IEquatable<NearObject>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? TeamId__BackingField;

	[CompilerGenerated]
	private readonly string? TeamName__BackingField;

	private readonly IReadOnlyList<double>? _p;

	[CompilerGenerated]
	private readonly double DistKm__BackingField;

	[CompilerGenerated]
	private readonly long PositionUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(NearObject);
		}
	}

	public required string Uuid
	{
		[CompilerGenerated]
		get
		{
			return Uuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Uuid__BackingField = value;
		}
	}

	public string? TeamId
	{
		[CompilerGenerated]
		get
		{
			return TeamId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TeamId__BackingField = value;
		}
	}

	public string? TeamName
	{
		[CompilerGenerated]
		get
		{
			return TeamName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TeamName__BackingField = value;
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

	public double DistKm
	{
		[CompilerGenerated]
		get
		{
			return DistKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DistKm__BackingField = value;
		}
	}

	public long PositionUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return PositionUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PositionUtcMicros__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("NearObject");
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
		builder.Append("Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", TeamId = ");
		builder.Append((object?)TeamId);
		builder.Append(", TeamName = ");
		builder.Append((object?)TeamName);
		builder.Append(", P = ");
		builder.Append(P);
		builder.Append(", DistKm = ");
		builder.Append(DistKm.ToString());
		builder.Append(", PositionUtcMicros = ");
		builder.Append(PositionUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(NearObject? left, NearObject? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(NearObject? left, NearObject? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamName__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(_p)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(DistKm__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(PositionUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as NearObject);
	}

	[CompilerGenerated]
	public bool Equals(NearObject? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<string>.Default.Equals(TeamName__BackingField, other.TeamName__BackingField) && EqualityComparer<IReadOnlyList<double>>.Default.Equals(_p, other._p) && EqualityComparer<double>.Default.Equals(DistKm__BackingField, other.DistKm__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(PositionUtcMicros__BackingField, other.PositionUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private NearObject(NearObject original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		TeamId__BackingField = original.TeamId__BackingField;
		TeamName__BackingField = original.TeamName__BackingField;
		_p = original._p;
		DistKm__BackingField = original.DistKm__BackingField;
		PositionUtcMicros__BackingField = original.PositionUtcMicros__BackingField;
	}

	public NearObject()
	{
	}
}
