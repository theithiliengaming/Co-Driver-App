using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RadarObject : IEquatable<RadarObject>
{
	[CompilerGenerated]
	private readonly string Kind__BackingField;

	[CompilerGenerated]
	private readonly string TeamId__BackingField;

	[CompilerGenerated]
	private readonly string TeamName__BackingField;

	private readonly IReadOnlyList<double>? _p;

	[CompilerGenerated]
	private readonly double DistKm__BackingField;

	[CompilerGenerated]
	private readonly double AngleDeg__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RadarObject);
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Kind__BackingField = value;
		}
	}

	public required string TeamId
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

	public string TeamName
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

	public double AngleDeg
	{
		[CompilerGenerated]
		get
		{
			return AngleDeg__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AngleDeg__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RadarObject");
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
		builder.Append("Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", TeamId = ");
		builder.Append((object?)TeamId);
		builder.Append(", TeamName = ");
		builder.Append((object?)TeamName);
		builder.Append(", P = ");
		builder.Append(P);
		builder.Append(", DistKm = ");
		builder.Append(DistKm.ToString());
		builder.Append(", AngleDeg = ");
		builder.Append(AngleDeg.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RadarObject? left, RadarObject? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RadarObject? left, RadarObject? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamName__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(_p)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(DistKm__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(AngleDeg__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RadarObject);
	}

	[CompilerGenerated]
	public bool Equals(RadarObject? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<string>.Default.Equals(TeamId__BackingField, other.TeamId__BackingField) && EqualityComparer<string>.Default.Equals(TeamName__BackingField, other.TeamName__BackingField) && EqualityComparer<IReadOnlyList<double>>.Default.Equals(_p, other._p) && EqualityComparer<double>.Default.Equals(DistKm__BackingField, other.DistKm__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(AngleDeg__BackingField, other.AngleDeg__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RadarObject(RadarObject original)
	{
		Kind__BackingField = original.Kind__BackingField;
		TeamId__BackingField = original.TeamId__BackingField;
		TeamName__BackingField = original.TeamName__BackingField;
		_p = original._p;
		DistKm__BackingField = original.DistKm__BackingField;
		AngleDeg__BackingField = original.AngleDeg__BackingField;
	}

	public RadarObject()
	{
		Kind__BackingField = "person";
		TeamName__BackingField = "";
	}
}
