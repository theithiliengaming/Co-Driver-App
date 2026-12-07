using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class NearFrame : IEquatable<NearFrame>
{
	[CompilerGenerated]
	private readonly long TUtcMicros__BackingField;

	private readonly IReadOnlyList<NearObject>? _objects;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(NearFrame);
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

	public IReadOnlyList<NearObject> Objects
	{
		get
		{
			return _objects ?? Array.Empty<NearObject>();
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
		stringBuilder.Append("NearFrame");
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
		builder.Append("TUtcMicros = ");
		builder.Append(TUtcMicros.ToString());
		builder.Append(", Objects = ");
		builder.Append(Objects);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(NearFrame? left, NearFrame? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(NearFrame? left, NearFrame? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TUtcMicros__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<NearObject>>.Default.GetHashCode(_objects);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as NearFrame);
	}

	[CompilerGenerated]
	public bool Equals(NearFrame? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(TUtcMicros__BackingField, other.TUtcMicros__BackingField))
			{
				return EqualityComparer<IReadOnlyList<NearObject>>.Default.Equals(_objects, other._objects);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private NearFrame(NearFrame original)
	{
		TUtcMicros__BackingField = original.TUtcMicros__BackingField;
		_objects = original._objects;
	}

	public NearFrame()
	{
	}
}
