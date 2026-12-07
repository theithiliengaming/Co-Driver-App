using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RadarResult : IEquatable<RadarResult>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly bool Ok__BackingField;

	[CompilerGenerated]
	private readonly string? Reason__BackingField;

	[CompilerGenerated]
	private readonly double ConeDeg__BackingField;

	[CompilerGenerated]
	private readonly double RangeKm__BackingField;

	private readonly IReadOnlyList<RadarObject>? _objects;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RadarResult);
		}
	}

	public required string RequestId
	{
		[CompilerGenerated]
		get
		{
			return RequestId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RequestId__BackingField = value;
		}
	}

	public bool Ok
	{
		[CompilerGenerated]
		get
		{
			return Ok__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Ok__BackingField = value;
		}
	}

	public string? Reason
	{
		[CompilerGenerated]
		get
		{
			return Reason__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Reason__BackingField = value;
		}
	}

	public double ConeDeg
	{
		[CompilerGenerated]
		get
		{
			return ConeDeg__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ConeDeg__BackingField = value;
		}
	}

	public double RangeKm
	{
		[CompilerGenerated]
		get
		{
			return RangeKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RangeKm__BackingField = value;
		}
	}

	public IReadOnlyList<RadarObject> Objects
	{
		get
		{
			return _objects ?? Array.Empty<RadarObject>();
		}
		init
		{
			_objects = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RadarResult");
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
		builder.Append("RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", Ok = ");
		builder.Append(Ok.ToString());
		builder.Append(", Reason = ");
		builder.Append((object?)Reason);
		builder.Append(", ConeDeg = ");
		builder.Append(ConeDeg.ToString());
		builder.Append(", RangeKm = ");
		builder.Append(RangeKm.ToString());
		builder.Append(", Objects = ");
		builder.Append(Objects);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RadarResult? left, RadarResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RadarResult? left, RadarResult? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ok__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Reason__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(ConeDeg__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RangeKm__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RadarObject>>.Default.GetHashCode(_objects);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RadarResult);
	}

	[CompilerGenerated]
	public bool Equals(RadarResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<bool>.Default.Equals(Ok__BackingField, other.Ok__BackingField) && EqualityComparer<string>.Default.Equals(Reason__BackingField, other.Reason__BackingField) && EqualityComparer<double>.Default.Equals(ConeDeg__BackingField, other.ConeDeg__BackingField) && EqualityComparer<double>.Default.Equals(RangeKm__BackingField, other.RangeKm__BackingField))
			{
				return EqualityComparer<IReadOnlyList<RadarObject>>.Default.Equals(_objects, other._objects);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RadarResult(RadarResult original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		Ok__BackingField = original.Ok__BackingField;
		Reason__BackingField = original.Reason__BackingField;
		ConeDeg__BackingField = original.ConeDeg__BackingField;
		RangeKm__BackingField = original.RangeKm__BackingField;
		_objects = original._objects;
	}

	public RadarResult()
	{
	}
}
