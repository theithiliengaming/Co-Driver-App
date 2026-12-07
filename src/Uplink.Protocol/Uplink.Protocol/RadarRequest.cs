using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RadarRequest : IEquatable<RadarRequest>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	private readonly IReadOnlyList<double>? _look;

	[CompilerGenerated]
	private readonly long TUtcMicros__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RadarRequest);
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

	public IReadOnlyList<double> Look
	{
		get
		{
			return _look ?? Array.Empty<double>();
		}
		init
		{
			_look = value;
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RadarRequest");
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
		builder.Append(", Look = ");
		builder.Append(Look);
		builder.Append(", TUtcMicros = ");
		builder.Append(TUtcMicros.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RadarRequest? left, RadarRequest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RadarRequest? left, RadarRequest? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<double>>.Default.GetHashCode(_look)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TUtcMicros__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RadarRequest);
	}

	[CompilerGenerated]
	public bool Equals(RadarRequest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<IReadOnlyList<double>>.Default.Equals(_look, other._look))
			{
				return EqualityComparer<long>.Default.Equals(TUtcMicros__BackingField, other.TUtcMicros__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RadarRequest(RadarRequest original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		_look = original._look;
		TUtcMicros__BackingField = original.TUtcMicros__BackingField;
	}

	public RadarRequest()
	{
	}
}
