using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class FlowPush : IEquatable<FlowPush>
{
	[CompilerGenerated]
	private readonly EventFlow? Flow__BackingField;

	private readonly IReadOnlyList<string>? _horizonStates;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(FlowPush);
		}
	}

	public EventFlow? Flow
	{
		[CompilerGenerated]
		get
		{
			return Flow__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Flow__BackingField = value;
		}
	}

	public IReadOnlyList<string> HorizonStates
	{
		get
		{
			return _horizonStates ?? Array.Empty<string>();
		}
		init
		{
			_horizonStates = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FlowPush");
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
		builder.Append("Flow = ");
		builder.Append(Flow);
		builder.Append(", HorizonStates = ");
		builder.Append(HorizonStates);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FlowPush? left, FlowPush? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(FlowPush? left, FlowPush? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<EventFlow>.Default.GetHashCode(Flow__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_horizonStates);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as FlowPush);
	}

	[CompilerGenerated]
	public bool Equals(FlowPush? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<EventFlow>.Default.Equals(Flow__BackingField, other.Flow__BackingField))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(_horizonStates, other._horizonStates);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private FlowPush(FlowPush original)
	{
		Flow__BackingField = original.Flow__BackingField;
		_horizonStates = original._horizonStates;
	}

	public FlowPush()
	{
	}
}
